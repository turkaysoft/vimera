using Microsoft.Win32;
using Microsoft.Win32.SafeHandles;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.IO.Pipes;
using System.Runtime.InteropServices;
using System.Security.AccessControl;
using System.Security.Principal;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
// TS Modules
using static Vimera.TSModules;

namespace Vimera
{
    internal static class TSContextMenuModule
    {
        // PIPE / MUTEX NAMES (classic right-click integration, HKCU only)
        // ======================================================================================================
        public static string PipeName => "Vimera.HashPipe.v2." + InstanceScope();
        public static string MutexName => @"Local\Vimera.SingleInstance.v2." + InstanceScope();
        public const string CtxRootName = "Vimera";
        // HASH DEFINITIONS (stable file hash IDs; new algorithms are appended)
        // ======================================================================================================
        public struct CtxHashDef
        {
            public string Id;
            public string CliKey;
            public string Display;
            public string Extension;
            public int Mode;
        }
        public static readonly CtxHashDef[] HashDefs = new CtxHashDef[]{
            new CtxHashDef{ Id = "Vimera.CRC32", CliKey = "CRC32", Extension = ".crc32", Display = "CRC-32", Mode = 0 },
            new CtxHashDef{ Id = "Vimera.CRC64", CliKey = "CRC64", Extension = ".crc64", Display = "CRC-64", Mode = 1 },
            new CtxHashDef{ Id = "Vimera.MD5", CliKey = "MD5", Extension = ".md5", Display = "MD5", Mode = 2 },
            new CtxHashDef{ Id = "Vimera.SHA1", CliKey = "SHA1", Extension = ".sha1", Display = "SHA-1", Mode = 3 },
            new CtxHashDef{ Id = "Vimera.SHA256", CliKey = "SHA256", Extension = ".sha256", Display = "SHA-256", Mode = 4 },
            new CtxHashDef{ Id = "Vimera.SHA384", CliKey = "SHA384", Extension = ".sha384", Display = "SHA-384", Mode = 5 },
            new CtxHashDef{ Id = "Vimera.SHA512", CliKey = "SHA512", Extension = ".sha512", Display = "SHA-512", Mode = 6 },
            new CtxHashDef{ Id = "Vimera.SHA3256", CliKey = "SHA3-256", Extension = ".sha3-256", Display = "SHA3-256", Mode = 7 },
            new CtxHashDef{ Id = "Vimera.SHA3384", CliKey = "SHA3-384", Extension = ".sha3-384", Display = "SHA3-384", Mode = 8 },
            new CtxHashDef{ Id = "Vimera.SHA3512", CliKey = "SHA3-512", Extension = ".sha3-512", Display = "SHA3-512", Mode = 9 },
            new CtxHashDef{ Id = "Vimera.XXH64", CliKey = "XXH64", Extension = ".xxh64", Display = "xxHash64", Mode = 10 },
            new CtxHashDef{ Id = "Vimera.BLAKE2B512", CliKey = "BLAKE2b-512", Extension = ".blake2b512", Display = "BLAKE2b-512", Mode = 11 },
        };
        public static int HashKeyToMode(string key)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(key))
                    return -1;
                string n = key.Trim().ToUpperInvariant().Replace("-", "").Replace("_", "").Replace(" ", "");
                if (n == "XXHASH64") n = "XXH64";
                foreach (CtxHashDef def in HashDefs)
                {
                    string cli = def.CliKey.ToUpperInvariant().Replace("-", "");
                    if (n == cli)
                        return def.Mode;
                }
                return -1;
            }
            catch { return -1; }
        }
        // CONTEXT MENU LABELS ([ContextMenu] section of the active language file)
        // ======================================================================================================
        public class CtxLabels
        {
            public string Root = string.Empty;
            public Dictionary<int, string> Subs = new Dictionary<int, string>();
        }
        private static string SafeFormatLabel(string template, string arg, string fallback)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(template) || template == "N/A Langs")
                    return fallback;
                if (template.IndexOf("{0}") < 0)
                    return template.Trim();
                return string.Format(template, arg).Trim();
            }
            catch { return fallback; }
        }
        public static CtxLabels DefaultLabels(string appName)
        {
            CtxLabels labels = new CtxLabels();
            try
            {
                string app = string.IsNullOrWhiteSpace(appName) ? CtxRootName : appName.Trim();
                labels.Root = app;
                for (int i = 0; i < HashDefs.Length; i++)
                    labels.Subs[HashDefs[i].Mode] = HashDefs[i].Display;
            }
            catch { }
            return labels;
        }
        public static CtxLabels BuildLabels(TSGetLangs langs, string appName)
        {
            CtxLabels labels = DefaultLabels(appName);
            try
            {
                if (langs == null)
                    return labels;
                string app = string.IsNullOrWhiteSpace(appName) ? CtxRootName : appName.Trim();
                labels.Root = SafeFormatLabel(langs.TSReadLangs("ContextMenu", "ctx_open_with"), app, app);
                string hashTpl = langs.TSReadLangs("ContextMenu", "ctx_hash_action");
                for (int i = 0; i < HashDefs.Length; i++)
                    labels.Subs[HashDefs[i].Mode] = SafeFormatLabel(hashTpl, HashDefs[i].Display, HashDefs[i].Display);
            }
            catch { }
            return labels;
        }
        private static string LabelFor(CtxLabels labels, int mode, string fallback)
        {
            try
            {
                if (labels != null && labels.Subs != null && labels.Subs.ContainsKey(mode))
                {
                    string label = labels.Subs[mode];
                    if (!string.IsNullOrWhiteSpace(label))
                        return label;
                }
            }
            catch { }
            return fallback;
        }
        // CLI PARSE RESULT
        // ======================================================================================================
        public class CtxLaunchArgs
        {
            public int HashMode = -1;
            public List<string> Files = new List<string>();
        }
        public static CtxLaunchArgs ParseArgs(string[] args)
        {
            CtxLaunchArgs result = new CtxLaunchArgs();
            try
            {
                if (args == null || args.Length == 0)
                    return result;
                var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                for (int i = 0; i < args.Length; i++)
                {
                    string raw = args[i];
                    if (string.IsNullOrWhiteSpace(raw))
                        continue;
                    string t = raw.Trim().Trim('"');
                    if (t.Length == 0)
                        continue;
                    // --hash=VALUE / -hash=VALUE / /hash:VALUE / --hash VALUE
                    string low = t.TrimStart('-', '/');
                    bool isHashFlag = low.Equals("hash", StringComparison.OrdinalIgnoreCase);
                    bool isHashValue = low.StartsWith("hash=", StringComparison.OrdinalIgnoreCase) || low.StartsWith("hash:", StringComparison.OrdinalIgnoreCase);
                    if (isHashValue)
                    {
                        int eq = low.IndexOfAny(new char[] { '=', ':' });
                        if (eq >= 0 && eq + 1 < low.Length)
                        {
                            int m = HashKeyToMode(low.Substring(eq + 1));
                            if (m >= 0)
                                result.HashMode = m;
                        }
                        continue;
                    }
                    if (isHashFlag)
                    {
                        if (i + 1 < args.Length)
                        {
                            int m = HashKeyToMode(args[i + 1].Trim().Trim('"'));
                            if (m >= 0)
                            {
                                result.HashMode = m;
                                i++;
                                continue;
                            }
                        }
                        continue;
                    }
                    // file / directory candidate
                    string candidate = t;
                    try
                    {
                        if (File.Exists(candidate) || Directory.Exists(candidate))
                        {
                            candidate = Path.GetFullPath(candidate);
                            if (!seen.Contains(candidate))
                            {
                                seen.Add(candidate);
                                result.Files.Add(candidate);
                            }
                            continue;
                        }
                        // absolute path look-alike (deleted between click and launch) -> keep, UI filters later
                        bool looksLikePath = candidate.IndexOf('\\') >= 0 || candidate.IndexOf('/') >= 0 || (candidate.Length > 2 && candidate[1] == ':');
                        if (looksLikePath)
                        {
                            candidate = Path.GetFullPath(candidate);
                            if (!seen.Contains(candidate))
                            {
                                seen.Add(candidate);
                                result.Files.Add(candidate);
                            }
                        }
                    }
                    catch { }
                }
            }
            catch { }
            return result;
        }
        // REGISTRY (HKCU only, no admin required)
        // Per-user cascade recipe (MSDN: CommandStore method requires HKLM, HKCU CommandStore is ignored):
        //   AllFilesystemObjects\shell\Vimera (single key covers files AND folders, incl. mixed selection)
        //   <root>                   : MUIVerb, Icon, SubCommands="" (empty!), MultiSelectModel=Player, no (Default), no command
        //   <root>\shell\<Id>        : @=Display, MUIVerb=Display, Icon, MultiSelectModel=Player
        //   <root>\shell\<Id>\command: @="exe" --hash=KEY "%1"
        // ======================================================================================================
        private static string GetExePath()
        {
            try { return Application.ExecutablePath; }
            catch { return string.Empty; }
        }
        private static string[] CtxRoots()
        {
            return new string[]{
                @"Software\Classes\AllFilesystemObjects\shell\" + CtxRootName
            };
        }
        // previous two-key layout (* + Directory), removed on migrate/unregister
        private static string[] LegacyCtxRoots()
        {
            return new string[]{
                @"Software\Classes\*\shell\" + CtxRootName,
                @"Software\Classes\Directory\shell\" + CtxRootName
            };
        }
        private static void DeleteLegacyCtxRoots()
        {
            try
            {
                string[] roots = LegacyCtxRoots();
                for (int i = 0; i < roots.Length; i++)
                {
                    try { Registry.CurrentUser.DeleteSubKeyTree(roots[i], false); } catch { }
                }
            }
            catch { }
        }
        private static void DeleteLegacyCommandStore()
        {
            try
            {
                for (int i = 0; i < HashDefs.Length; i++)
                {
                    try { Registry.CurrentUser.DeleteSubKeyTree(@"Software\Microsoft\Windows\CurrentVersion\Explorer\CommandStore\shell\" + HashDefs[i].Id, false); } catch { }
                }
            }
            catch { }
        }
        public static bool IsRegistered(CtxLabels labels)
        {
            try
            {
                string exe = GetExePath();
                if (string.IsNullOrWhiteSpace(exe))
                    return false;
                string expectedRoot = (labels != null && !string.IsNullOrWhiteSpace(labels.Root)) ? labels.Root : CtxRootName;
                string[] roots = CtxRoots();
                for (int r = 0; r < roots.Length; r++)
                {
                    using (RegistryKey parent = Registry.CurrentUser.OpenSubKey(roots[r], false))
                    {
                        if (parent == null)
                            return false;
                        // cascade marker must exist and be EMPTY (ID list or missing = old/broken -> repair)
                        if (!(parent.GetValue("SubCommands") is string sub) || sub.Length != 0)
                            return false;
                        // parent label must match the active UI language (language switch -> repair)
                        string rootVerb = Convert.ToString(parent.GetValue("MUIVerb"));
                        if (!string.Equals(rootVerb, expectedRoot, StringComparison.Ordinal))
                            return false;
                        // parent must not be a runnable verb
                        object def = parent.GetValue(null);
                        if (def != null && Convert.ToString(def).Length != 0)
                            return false;
                        string icon = Convert.ToString(parent.GetValue("Icon"));
                        if (string.IsNullOrWhiteSpace(icon) || icon.IndexOf(exe, StringComparison.OrdinalIgnoreCase) < 0)
                            return false;
                        // single invocation for multi-select + visible beyond 15 selected files
                        string msm = Convert.ToString(parent.GetValue("MultiSelectModel"));
                        if (!string.Equals(msm, "Player", StringComparison.OrdinalIgnoreCase))
                            return false;
                        // no forced position: Explorer sorts automatically (stale Position -> repair once)
                        try
                        {
                            if (parent.GetValue("Position") != null)
                                return false;
                        }
                        catch { }
                        try
                        {
                            using (RegistryKey legacyCmd = parent.OpenSubKey("command"))
                            {
                                if (legacyCmd != null)
                                    return false;
                            }
                        }
                        catch { }
                    }
                    for (int i = 0; i < HashDefs.Length; i++)
                    {
                        string subPath = roots[r] + @"\shell\" + HashDefs[i].Id;
                        string expectedSub = LabelFor(labels, HashDefs[i].Mode, HashDefs[i].Display);
                        using (RegistryKey sub = Registry.CurrentUser.OpenSubKey(subPath, false))
                        {
                            if (sub == null)
                                return false;
                            string verb = Convert.ToString(sub.GetValue(null));
                            if (!string.Equals(verb, expectedSub, StringComparison.Ordinal))
                                verb = Convert.ToString(sub.GetValue("MUIVerb"));
                            if (!string.Equals(verb, expectedSub, StringComparison.Ordinal))
                                return false;
                            string subMsm = Convert.ToString(sub.GetValue("MultiSelectModel"));
                            if (!string.Equals(subMsm, "Player", StringComparison.OrdinalIgnoreCase))
                                return false;
                        }
                        using (RegistryKey cmd = Registry.CurrentUser.OpenSubKey(subPath + @"\command", false))
                        {
                            if (cmd == null)
                                return false;
                            string cmdLine = Convert.ToString(cmd.GetValue(null));
                            if (string.IsNullOrWhiteSpace(cmdLine) || cmdLine.IndexOf(exe, StringComparison.OrdinalIgnoreCase) < 0)
                                return false;
                            if (cmdLine.IndexOf(HashDefs[i].CliKey, StringComparison.OrdinalIgnoreCase) < 0)
                                return false;
                        }
                    }
                }
                return true;
            }
            catch { return false; }
        }
        public static bool Register(CtxLabels labels)
        {
            try
            {
                string exe = GetExePath();
                if (string.IsNullOrWhiteSpace(exe) || !File.Exists(exe))
                    return false;
                string quotedExe = "\"" + exe + "\"";
                string icon = quotedExe + ",0";
                string rootVerb = (labels != null && !string.IsNullOrWhiteSpace(labels.Root)) ? labels.Root : CtxRootName;
                // clean broken first-generation leftovers (CommandStore + SubCommands ID list)
                // and the previous two-key layout (* + Directory)
                DeleteLegacyCommandStore();
                DeleteLegacyCtxRoots();
                string[] roots = CtxRoots();
                for (int r = 0; r < roots.Length; r++)
                {
                    try
                    {
                        try { Registry.CurrentUser.DeleteSubKeyTree(roots[r], false); } catch { }
                        using (RegistryKey key = Registry.CurrentUser.CreateSubKey(roots[r]))
                        {
                            if (key == null)
                                return false;
                            key.SetValue("MUIVerb", rootVerb, RegistryValueKind.String);
                            key.SetValue("Icon", icon, RegistryValueKind.String);
                            key.SetValue("SubCommands", "", RegistryValueKind.String);
                            key.SetValue("MultiSelectModel", "Player", RegistryValueKind.String);
                        }
                        for (int i = 0; i < HashDefs.Length; i++)
                        {
                            string subPath = roots[r] + @"\shell\" + HashDefs[i].Id;
                            string subVerb = LabelFor(labels, HashDefs[i].Mode, HashDefs[i].Display);
                            using (RegistryKey sub = Registry.CurrentUser.CreateSubKey(subPath))
                            {
                                if (sub == null)
                                    return false;
                                sub.SetValue(null, subVerb, RegistryValueKind.String);
                                sub.SetValue("MUIVerb", subVerb, RegistryValueKind.String);
                                sub.SetValue("Icon", icon, RegistryValueKind.String);
                                sub.SetValue("MultiSelectModel", "Player", RegistryValueKind.String);
                            }
                            using (RegistryKey cmd = Registry.CurrentUser.CreateSubKey(subPath + @"\command"))
                            {
                                if (cmd == null)
                                    return false;
                                cmd.SetValue(null, quotedExe + " --hash=" + HashDefs[i].CliKey + " \"%1\"", RegistryValueKind.String);
                            }
                        }
                    }
                    catch { return false; }
                }
                return IsRegistered(labels);
            }
            catch { return false; }
        }
        private static bool DeleteAndVerify(string path)
        {
            try
            {
                Registry.CurrentUser.DeleteSubKeyTree(path, false);
                using (var key = Registry.CurrentUser.OpenSubKey(path, false)) return key == null;
            }
            catch (Exception ex) { Debug.WriteLine(ex); return false; }
        }
        public static bool Unregister()
        {
            bool success = true;
            foreach (string root in CtxRoots()) success &= DeleteAndVerify(root);
            foreach (string root in LegacyCtxRoots()) success &= DeleteAndVerify(root);
            foreach (var def in HashDefs) success &= DeleteAndVerify(@"Software\Microsoft\Windows\CurrentVersion\Explorer\CommandStore\shell\" + def.Id);
            return success;
        }
        public static bool RepairIfNeeded(bool shouldBeOn, CtxLabels labels)
        {
            return shouldBeOn ? IsRegistered(labels) || Register(labels) : Unregister();
        }
        // SINGLE INSTANCE PIPE
        // ======================================================================================================
        private const int RequestMagic = 0x56494D32; // VIM2
        private const int AcceptedAck = 0x5641434B;
        internal const int MaxForwardFiles = 20000;
        internal const int MaxPathCharacters = 32767;
        internal const int MaxFrameBytes = 4 * 1024 * 1024;
        private const int ConnectTimeoutMs = 5000;
        private const int MessageTimeoutMs = 4000;
        private static readonly UTF8Encoding StrictUtf8 = new UTF8Encoding(false, true);

        private static SecurityIdentifier CurrentSid()
        {
            using (var identity = WindowsIdentity.GetCurrent())
            {
                return identity.User ?? throw new InvalidOperationException("Windows user SID is unavailable.");
            }
        }
        private static uint CurrentSession()
        {
            using (var process = Process.GetCurrentProcess()) return (uint)process.SessionId;
        }
        private static string InstanceScope()
        {
            return CurrentSid().Value + "." + CurrentSession().ToString(CultureInfo.InvariantCulture);
        }
        internal static Mutex CreateInstanceMutex() => CreateInstanceMutex(MutexName);
        internal static Mutex CreateInstanceMutex(string name)
        {
            SecurityIdentifier sid = CurrentSid();
            var acl = new MutexSecurity();
            acl.SetOwner(sid);
            acl.SetAccessRuleProtection(true, false);
            acl.AddAccessRule(new MutexAccessRule(sid, MutexRights.FullControl, AccessControlType.Allow));
            var mutex = new Mutex(false, name, out _, acl);
            try
            {
                if (!sid.Equals(mutex.GetAccessControl().GetOwner(typeof(SecurityIdentifier))))
                    throw new UnauthorizedAccessException("The instance mutex has an unexpected owner.");
                return mutex;
            }
            catch
            {
                mutex.Dispose();
                throw;
            }
        }
        internal static bool TryAcquireInstanceMutex(Mutex mutex)
        {
            if (mutex == null) throw new ArgumentNullException(nameof(mutex));
            try { return mutex.WaitOne(0); }
            catch (AbandonedMutexException) { return true; }
        }
        private static NamedPipeServerStream CreatePipeServer(string pipeName)
        {
            SecurityIdentifier sid = CurrentSid();
            var acl = new PipeSecurity();
            acl.SetOwner(sid);
            acl.SetAccessRuleProtection(true, false);
            acl.AddAccessRule(new PipeAccessRule(sid, PipeAccessRights.FullControl, AccessControlType.Allow));
            return new NamedPipeServerStream(pipeName, PipeDirection.InOut, 1,
                PipeTransmissionMode.Byte, PipeOptions.Asynchronous, 4096, 4096, acl);
        }
        internal static bool IsFileHashMode(int mode) => mode >= 0 && mode < HashDefs.Length;
        private static bool IsValidHashMode(int mode) => mode == -1 || IsFileHashMode(mode);
        private static bool IsValidPath(string path) =>
            !string.IsNullOrWhiteSpace(path) && path.Length <= MaxPathCharacters && path.IndexOf('\0') < 0;

        // One bounded request, explicitly framed. Never acknowledge a partial path list.
        internal static byte[] BuildRequestFrame(int hashMode, IList<string> files)
        {
            if (!IsValidHashMode(hashMode)) throw new InvalidDataException("Invalid hash mode.");
            int count = files == null ? 0 : files.Count;
            if (count > MaxForwardFiles) throw new InvalidDataException("Too many paths.");
            using (var stream = new MemoryStream())
            using (var writer = new BinaryWriter(stream, StrictUtf8, true))
            {
                writer.Write(RequestMagic);
                writer.Write(hashMode);
                writer.Write(count);
                for (int i = 0; i < count; i++)
                {
                    string path = files[i];
                    if (!IsValidPath(path)) throw new InvalidDataException("Invalid forwarded path.");
                    byte[] bytes = StrictUtf8.GetBytes(path);
                    if (stream.Length + 4 + bytes.Length > MaxFrameBytes)
                        throw new InvalidDataException("Forwarded request is too large.");
                    writer.Write(bytes.Length);
                    writer.Write(bytes);
                }
                writer.Flush();
                return stream.ToArray();
            }
        }

        private static async Task<byte[]> ReadExactAsync(Stream stream, int length, CancellationToken token)
        {
            var bytes = new byte[length];
            int offset = 0;
            while (offset < bytes.Length)
            {
                token.ThrowIfCancellationRequested();
                int read = await stream.ReadAsync(bytes, offset, bytes.Length - offset, token).ConfigureAwait(false);
                if (read == 0) throw new EndOfStreamException("Incomplete forwarded request.");
                offset += read;
            }
            return bytes;
        }
        internal static async Task<CtxLaunchArgs> ReadRequestAsync(Stream stream, CancellationToken token)
        {
            byte[] header = await ReadExactAsync(stream, 12, token).ConfigureAwait(false);
            int mode = BitConverter.ToInt32(header, 4);
            int count = BitConverter.ToInt32(header, 8);
            if (BitConverter.ToInt32(header, 0) != RequestMagic || !IsValidHashMode(mode) ||
                count < 0 || count > MaxForwardFiles)
                throw new InvalidDataException("Invalid request header.");
            var request = new CtxLaunchArgs { HashMode = mode };
            int total = header.Length;
            for (int i = 0; i < count; i++)
            {
                byte[] size = await ReadExactAsync(stream, 4, token).ConfigureAwait(false);
                int length = BitConverter.ToInt32(size, 0);
                total += 4;
                if (length <= 0 || length > MaxPathCharacters * 4 || length > MaxFrameBytes - total)
                    throw new InvalidDataException("Invalid forwarded path length.");
                byte[] bytes = await ReadExactAsync(stream, length, token).ConfigureAwait(false);
                total += length;
                string path = StrictUtf8.GetString(bytes);
                if (!IsValidPath(path)) throw new InvalidDataException("Invalid forwarded path.");
                request.Files.Add(path);
            }
            token.ThrowIfCancellationRequested();
            return request;
        }

        [DllImport("kernel32.dll", SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool GetNamedPipeClientSessionId(SafePipeHandle pipe, out uint sessionId);
        [DllImport("kernel32.dll", SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool GetNamedPipeServerSessionId(SafePipeHandle pipe, out uint sessionId);

        public static bool ForwardToFirstInstance(int hashMode, List<string> files) =>
            ForwardToFirstInstance(PipeName, hashMode, files);

        internal static bool ForwardToFirstInstance(string pipeName, int hashMode, List<string> files)
        {
            try
            {
                byte[] frame = BuildRequestFrame(hashMode, files);
                using (var client = new NamedPipeClientStream(".", pipeName,
                    PipeAccessRights.ReadWrite | PipeAccessRights.ReadPermissions,
                    PipeOptions.Asynchronous, TokenImpersonationLevel.Identification, HandleInheritability.None))
                {
                    client.Connect(ConnectTimeoutMs);
                    // A malicious pipe in another user/session must never receive paths.
                    if (!GetNamedPipeServerSessionId(client.SafePipeHandle, out uint session) || session != CurrentSession() ||
                        !CurrentSid().Equals(client.GetAccessControl().GetOwner(typeof(SecurityIdentifier))))
                        return false;
                    using (var deadline = new CancellationTokenSource(MessageTimeoutMs))
                    using (deadline.Token.Register(() => client.Dispose()))
                    {
                        client.WriteAsync(frame, 0, frame.Length, deadline.Token).GetAwaiter().GetResult();
                        client.FlushAsync(deadline.Token).GetAwaiter().GetResult();
                        byte[] ack = ReadExactAsync(client, 4, deadline.Token).GetAwaiter().GetResult();
                        return BitConverter.ToInt32(ack, 0) == AcceptedAck;
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.GetType().Name, "Vimera IPC client");
                return false;
            }
        }

        internal static async Task RunPipeServerAsync(string pipeName, Func<CtxLaunchArgs, bool> accept, CancellationToken token)
        {
            while (!token.IsCancellationRequested)
            {
                try
                {
                    using (var server = CreatePipeServer(pipeName))
                    using (token.Register(() => server.Dispose()))
                    {
                        await server.WaitForConnectionAsync(token).ConfigureAwait(false);
                        if (!GetNamedPipeClientSessionId(server.SafePipeHandle, out uint session) || session != CurrentSession())
                            continue;
                        using (var deadline = CancellationTokenSource.CreateLinkedTokenSource(token))
                        {
                            deadline.CancelAfter(MessageTimeoutMs);
                            using (deadline.Token.Register(() => server.Dispose()))
                            {
                                CtxLaunchArgs request = await ReadRequestAsync(server, deadline.Token).ConfigureAwait(false);
                                // Only ACK after the full request and UI queue acceptance.
                                int response = accept(request) ? AcceptedAck : 0;
                                byte[] bytes = BitConverter.GetBytes(response);
                                await server.WriteAsync(bytes, 0, bytes.Length, deadline.Token).ConfigureAwait(false);
                                await server.FlushAsync(deadline.Token).ConfigureAwait(false);
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    if (token.IsCancellationRequested) break;
                    Debug.WriteLine(ex.GetType().Name, "Vimera IPC server");
                    try { await Task.Delay(150, token).ConfigureAwait(false); }
                    catch (OperationCanceledException) { break; }
                }
            }
        }
    }
}
