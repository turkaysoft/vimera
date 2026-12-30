using System;
using System.Security.Cryptography;

namespace Vimera
{
    /// <summary>
    /// Seed-zero XXH64, with canonical most-significant-byte-first digest output.
    /// This is a non-cryptographic checksum, not a security hash.
    /// </summary>
    internal sealed class TSXxHash64 : HashAlgorithm
    {
        // Algorithm constants and stripe mixing defined by the XXH64 specification:
        // https://github.com/Cyan4973/xxHash/blob/dev/doc/xxhash_spec.md#xxh64-algorithm-description
        private const ulong Prime1 = 0x9E3779B185EBCA87UL;
        private const ulong Prime2 = 0xC2B2AE3D27D4EB4FUL;
        private const ulong Prime3 = 0x165667B19E3779F9UL;
        private const ulong Prime4 = 0x85EBCA77C2B2AE63UL;
        private const ulong Prime5 = 0x27D4EB2F165667C5UL;

        private const int StripeSize = 32;
        private readonly byte[] tail = new byte[StripeSize];
        private int tailLength;
        private bool hasStripe;
        private ulong totalLength;
        private ulong lane1, lane2, lane3, lane4;

        internal TSXxHash64()
        {
            HashSizeValue = 64;
            Initialize();
        }

        public override void Initialize()
        {
            tailLength = 0;
            hasStripe = false;
            totalLength = 0;
            lane1 = unchecked(Prime1 + Prime2);
            lane2 = Prime2;
            lane3 = 0;
            lane4 = unchecked(0UL - Prime1);
            Array.Clear(tail, 0, tail.Length);
        }

        private static ulong Rotate(ulong value, int distance)
        {
            return (value << distance) | (value >> (64 - distance));
        }

        private static ulong Read64(byte[] buffer, int offset)
        {
            // Windows x64/ARM64 is little endian; fallback keeps behavior
            // specified independently of host byte order.
            if (BitConverter.IsLittleEndian)
                return BitConverter.ToUInt64(buffer, offset);
            return (ulong)buffer[offset] |
                ((ulong)buffer[offset + 1] << 8) |
                ((ulong)buffer[offset + 2] << 16) |
                ((ulong)buffer[offset + 3] << 24) |
                ((ulong)buffer[offset + 4] << 32) |
                ((ulong)buffer[offset + 5] << 40) |
                ((ulong)buffer[offset + 6] << 48) |
                ((ulong)buffer[offset + 7] << 56);
        }

        private static uint Read32(byte[] buffer, int offset)
        {
            if (BitConverter.IsLittleEndian)
                return BitConverter.ToUInt32(buffer, offset);
            return (uint)buffer[offset] |
                ((uint)buffer[offset + 1] << 8) |
                ((uint)buffer[offset + 2] << 16) |
                ((uint)buffer[offset + 3] << 24);
        }

        private static ulong MixLane(ulong accumulator, ulong word)
        {
            unchecked
            {
                return Rotate(accumulator + word * Prime2, 31) * Prime1;
            }
        }

        private static ulong MergeLane(ulong accumulator, ulong lane)
        {
            unchecked
            {
                return (accumulator ^ MixLane(0, lane)) * Prime1 + Prime4;
            }
        }

        private void AbsorbStripe(byte[] buffer, int offset)
        {
            lane1 = MixLane(lane1, Read64(buffer, offset));
            lane2 = MixLane(lane2, Read64(buffer, offset + 8));
            lane3 = MixLane(lane3, Read64(buffer, offset + 16));
            lane4 = MixLane(lane4, Read64(buffer, offset + 24));
            hasStripe = true;
        }

        protected override void HashCore(byte[] array, int ibStart, int cbSize)
        {
            totalLength = unchecked(totalLength + (ulong)cbSize);
            int offset = ibStart;
            int remaining = cbSize;

            // Complete any stripe carried across successive TransformBlock calls.
            if (tailLength != 0)
            {
                int take = Math.Min(remaining, StripeSize - tailLength);
                Buffer.BlockCopy(array, offset, tail, tailLength, take);
                tailLength += take;
                offset += take;
                remaining -= take;
                if (tailLength != StripeSize)
                    return;

                AbsorbStripe(tail, 0);
                tailLength = 0;
            }

            // Full stripes are consumed directly from the caller's buffer.
            while (remaining >= StripeSize)
            {
                AbsorbStripe(array, offset);
                offset += StripeSize;
                remaining -= StripeSize;
            }

            if (remaining != 0)
            {
                Buffer.BlockCopy(array, offset, tail, 0, remaining);
                tailLength = remaining;
            }
        }

        protected override byte[] HashFinal()
        {
            unchecked
            {
                ulong result = Prime5;
                if (hasStripe)
                {
                    result = Rotate(lane1, 1) + Rotate(lane2, 7) +
                        Rotate(lane3, 12) + Rotate(lane4, 18);
                    result = MergeLane(result, lane1);
                    result = MergeLane(result, lane2);
                    result = MergeLane(result, lane3);
                    result = MergeLane(result, lane4);
                }

                result += totalLength;
                int offset = 0;
                while (tailLength - offset >= 8)
                {
                    result ^= MixLane(0, Read64(tail, offset));
                    result = Rotate(result, 27) * Prime1 + Prime4;
                    offset += 8;
                }

                if (tailLength - offset >= 4)
                {
                    result ^= Read32(tail, offset) * Prime1;
                    result = Rotate(result, 23) * Prime2 + Prime3;
                    offset += 4;
                }

                while (offset < tailLength)
                {
                    result ^= tail[offset++] * Prime5;
                    result = Rotate(result, 11) * Prime1;
                }

                // Final avalanche and canonical big-endian serialization.
                result ^= result >> 33;
                result *= Prime2;
                result ^= result >> 29;
                result *= Prime3;
                result ^= result >> 32;
                byte[] digest = new byte[8];
                for (int i = 0; i < digest.Length; i++)
                    digest[i] = (byte)(result >> (56 - i * 8));
                // .NET Framework's TransformFinalBlock can finalize without
                // resetting algorithm-specific state. The independent digest
                // remains valid when the framework stores it as HashValue.
                Initialize();
                return digest;
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
                Initialize();
            base.Dispose(disposing);
        }
    }
}
