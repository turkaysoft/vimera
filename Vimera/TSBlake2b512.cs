using System;
using System.Security.Cryptography;

namespace Vimera
{
    /// <summary>
    /// Incremental, unkeyed BLAKE2b with a 512-bit digest, as specified in RFC 7693.
    /// </summary>
    internal sealed class TSBlake2b512 : HashAlgorithm
    {
        private const int BlockSize = 128;
        private static readonly ulong[] InitialWords =
        {
            0x6a09e667f3bcc908UL, 0xbb67ae8584caa73bUL,
            0x3c6ef372fe94f82bUL, 0xa54ff53a5f1d36f1UL,
            0x510e527fade682d1UL, 0x9b05688c2b3e6c1fUL,
            0x1f83d9abfb41bd6bUL, 0x5be0cd19137e2179UL
        };

        // RFC 7693 §2.7 message word permutations; rounds 10 and 11 repeat 0 and 1.
        private static readonly byte[,] Schedule =
        {
            { 0, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15 },
            { 14, 10, 4, 8, 9, 15, 13, 6, 1, 12, 0, 2, 11, 7, 5, 3 },
            { 11, 8, 12, 0, 5, 2, 15, 13, 10, 14, 3, 6, 7, 1, 9, 4 },
            { 7, 9, 3, 1, 13, 12, 11, 14, 2, 6, 5, 10, 4, 0, 15, 8 },
            { 9, 0, 5, 7, 2, 4, 10, 15, 14, 1, 11, 12, 6, 8, 3, 13 },
            { 2, 12, 6, 10, 0, 11, 8, 3, 4, 13, 7, 5, 15, 14, 1, 9 },
            { 12, 5, 1, 15, 14, 13, 4, 10, 0, 7, 6, 3, 9, 2, 8, 11 },
            { 13, 11, 7, 14, 12, 1, 3, 9, 5, 0, 15, 4, 8, 6, 2, 10 },
            { 6, 15, 14, 9, 11, 3, 0, 8, 12, 2, 13, 7, 1, 4, 10, 5 },
            { 10, 2, 8, 4, 7, 6, 1, 5, 15, 11, 9, 14, 3, 12, 13, 0 }
        };

        private readonly byte[] pendingBlock = new byte[BlockSize];
        private readonly ulong[] chaining = new ulong[8];
        private readonly ulong[] working = new ulong[16];
        private readonly ulong[] words = new ulong[16];
        private int pendingLength;
        private ulong counterLow;
        private ulong counterHigh;

        internal TSBlake2b512()
        {
            HashSizeValue = 512;
            Initialize();
        }

        public override void Initialize()
        {
            Array.Copy(InitialWords, chaining, chaining.Length);
            // Digest length 64, key length 0, fanout 1, depth 1.
            chaining[0] ^= 0x01010040UL;
            Array.Clear(pendingBlock, 0, pendingBlock.Length);
            Array.Clear(working, 0, working.Length);
            Array.Clear(words, 0, words.Length);
            pendingLength = 0;
            counterLow = 0;
            counterHigh = 0;
            State = 0;
        }

        protected override void HashCore(byte[] array, int ibStart, int cbSize)
        {
            if (cbSize == 0)
                return;

            // Keep one full block uncompressed until additional data arrives:
            // the last block must be marked final even when it is exactly full.
            if (pendingLength != 0)
            {
                int available = BlockSize - pendingLength;
                int fill = Math.Min(cbSize, available);
                if (fill > 0)
                {
                    Buffer.BlockCopy(array, ibStart, pendingBlock, pendingLength, fill);
                    pendingLength += fill;
                    ibStart += fill;
                    cbSize -= fill;
                }
                if (cbSize == 0)
                    return;

                IncrementCounter(BlockSize);
                Compress(pendingBlock, 0, false);
                pendingLength = 0;
            }

            // All blocks except the potentially last one can be processed in place.
            while (cbSize > BlockSize)
            {
                IncrementCounter(BlockSize);
                Compress(array, ibStart, false);
                ibStart += BlockSize;
                cbSize -= BlockSize;
            }

            Buffer.BlockCopy(array, ibStart, pendingBlock, 0, cbSize);
            pendingLength = cbSize;
        }

        protected override byte[] HashFinal()
        {
            IncrementCounter(pendingLength);
            Array.Clear(pendingBlock, pendingLength, BlockSize - pendingLength);
            Compress(pendingBlock, 0, true);

            var digest = new byte[64];
            for (int i = 0; i < chaining.Length; i++)
            {
                ulong value = chaining[i];
                for (int j = 0; j < 8; j++)
                    digest[i * 8 + j] = unchecked((byte)(value >> (8 * j)));
            }
            // HashAlgorithm.TransformFinalBlock must leave a reusable transform.
            Initialize();
            return digest;
        }

        private void IncrementCounter(int count)
        {
            unchecked
            {
                ulong previous = counterLow;
                counterLow += (ulong)count;
                if (counterLow < previous)
                    counterHigh++;
            }
        }

        private static ulong ReadLittleEndian(byte[] data, int offset)
        {
            return (ulong)data[offset] |
                   ((ulong)data[offset + 1] << 8) |
                   ((ulong)data[offset + 2] << 16) |
                   ((ulong)data[offset + 3] << 24) |
                   ((ulong)data[offset + 4] << 32) |
                   ((ulong)data[offset + 5] << 40) |
                   ((ulong)data[offset + 6] << 48) |
                   ((ulong)data[offset + 7] << 56);
        }

        private static ulong RotateRight(ulong value, int amount)
        {
            return (value >> amount) | (value << (64 - amount));
        }

        private void Mix(int a, int b, int c, int d, ulong first, ulong second)
        {
            unchecked
            {
                working[a] = working[a] + working[b] + first;
                working[d] = RotateRight(working[d] ^ working[a], 32);
                working[c] += working[d];
                working[b] = RotateRight(working[b] ^ working[c], 24);
                working[a] = working[a] + working[b] + second;
                working[d] = RotateRight(working[d] ^ working[a], 16);
                working[c] += working[d];
                working[b] = RotateRight(working[b] ^ working[c], 63);
            }
        }

        private void MixScheduled(int round, int index, int a, int b, int c, int d)
        {
            Mix(a, b, c, d, words[Schedule[round, index]], words[Schedule[round, index + 1]]);
        }

        private void Compress(byte[] input, int offset, bool final)
        {
            for (int i = 0; i < words.Length; i++)
                words[i] = ReadLittleEndian(input, offset + i * 8);

            Array.Copy(chaining, 0, working, 0, chaining.Length);
            Array.Copy(InitialWords, 0, working, 8, InitialWords.Length);
            working[12] ^= counterLow;
            working[13] ^= counterHigh;
            if (final)
                working[14] = ~working[14];

            for (int r = 0; r < 12; r++)
            {
                int row = r % 10;

                // Four columns, followed by the four diagonals.
                MixScheduled(row, 0, 0, 4, 8, 12);
                MixScheduled(row, 2, 1, 5, 9, 13);
                MixScheduled(row, 4, 2, 6, 10, 14);
                MixScheduled(row, 6, 3, 7, 11, 15);
                MixScheduled(row, 8, 0, 5, 10, 15);
                MixScheduled(row, 10, 1, 6, 11, 12);
                MixScheduled(row, 12, 2, 7, 8, 13);
                MixScheduled(row, 14, 3, 4, 9, 14);
            }

            for (int i = 0; i < chaining.Length; i++)
                chaining[i] ^= working[i] ^ working[i + 8];
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                Array.Clear(pendingBlock, 0, pendingBlock.Length);
                Array.Clear(chaining, 0, chaining.Length);
                Array.Clear(working, 0, working.Length);
                Array.Clear(words, 0, words.Length);
            }
            base.Dispose(disposing);
        }
    }
}
