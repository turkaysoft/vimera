// Managed SHA-3 (FIPS 202), byte-oriented interface.
// Independent implementation of Keccak-p[1600,24] and the SHA-3 sponge.
// https://csrc.nist.gov/pubs/fips/202/final
using System;
using System.Security.Cryptography;

namespace Vimera
{
    internal sealed class TSSha3 : HashAlgorithm
    {
        // State lanes use index x + 5*y. Lane integers are little-endian.
        private readonly ulong[] lanes = new ulong[25];
        private readonly ulong[] shuffled = new ulong[25];
        private readonly ulong[] parity = new ulong[5];
        private readonly byte[] pending;
        private readonly int rate;
        private int used;

        private static readonly int[] rotations =
        {
             0,  1, 62, 28, 27,
            36, 44,  6, 55, 20,
             3, 10, 43, 25, 39,
            41, 45, 15, 21,  8,
            18,  2, 61, 56, 14
        };

        private static readonly int[] permutation = BuildPermutation();

        // Keccak-f[1600] round constants, FIPS 202 section 3.2.5.
        private static readonly ulong[] roundConstants =
        {
            0x0000000000000001UL, 0x0000000000008082UL,
            0x800000000000808AUL, 0x8000000080008000UL,
            0x000000000000808BUL, 0x0000000080000001UL,
            0x8000000080008081UL, 0x8000000000008009UL,
            0x000000000000008AUL, 0x0000000000000088UL,
            0x0000000080008009UL, 0x000000008000000AUL,
            0x000000008000808BUL, 0x800000000000008BUL,
            0x8000000000008089UL, 0x8000000000008003UL,
            0x8000000000008002UL, 0x8000000000000080UL,
            0x000000000000800AUL, 0x800000008000000AUL,
            0x8000000080008081UL, 0x8000000000008080UL,
            0x0000000080000001UL, 0x8000000080008008UL
        };

        internal TSSha3(int bits)
        {
            if (bits != 256 && bits != 384 && bits != 512)
                throw new ArgumentOutOfRangeException(nameof(bits));
            HashSizeValue = bits;
            // Keccak capacity is 2*d; rate is (1600 - 2*d)/8 bytes.
            rate = 200 - bits / 4;
            pending = new byte[rate];
            Initialize();
        }

        public override void Initialize()
        {
            ResetSponge();
            State = 0;
        }

        private void ResetSponge()
        {
            Array.Clear(lanes, 0, lanes.Length);
            Array.Clear(shuffled, 0, shuffled.Length);
            Array.Clear(parity, 0, parity.Length);
            Array.Clear(pending, 0, pending.Length);
            used = 0;
        }

        protected override void HashCore(byte[] array, int ibStart, int cbSize)
        {
            if (used != 0)
            {
                int take = Math.Min(rate - used, cbSize);
                Buffer.BlockCopy(array, ibStart, pending, used, take);
                used += take;
                ibStart += take;
                cbSize -= take;
                if (used != rate) return;
                Absorb(pending, 0);
                used = 0;
            }

            // Consume aligned full-rate blocks directly from the caller.
            while (cbSize >= rate)
            {
                Absorb(array, ibStart);
                ibStart += rate;
                cbSize -= rate;
            }

            if (cbSize != 0)
            {
                Buffer.BlockCopy(array, ibStart, pending, 0, cbSize);
                used = cbSize;
            }
        }

        protected override byte[] HashFinal()
        {
            Array.Clear(pending, used, rate - used);
            // Delimited suffix 01 plus first bit of pad10*1 (low-bit first).
            pending[used] = 0x06;
            pending[rate - 1] |= 0x80;
            Absorb(pending, 0);

            // All supported digest lengths are shorter than one rate block.
            // Serialize least-significant lane byte first, independent of CPU.
            var result = new byte[HashSizeValue / 8];
            for (int i = 0; i < result.Length; i++)
                result[i] = (byte)((lanes[i >> 3] >> ((i & 7) << 3)) & 0xffUL);
            // .NET Framework TransformFinalBlock does not reset the custom
            // sponge. Reset only the internal state, not the returned digest
            // or the base HashAlgorithm.HashValue property.
            ResetSponge();
            return result;
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) Initialize();
            base.Dispose(disposing);
        }

        private void Absorb(byte[] block, int offset)
        {
            int count = rate >> 3;
            for (int i = 0; i < count; i++, offset += 8)
                lanes[i] ^= ReadLane(block, offset);
            Permute();
        }

        private static ulong ReadLane(byte[] block, int offset)
        {
            return (ulong)block[offset]
                | ((ulong)block[offset + 1] << 8)
                | ((ulong)block[offset + 2] << 16)
                | ((ulong)block[offset + 3] << 24)
                | ((ulong)block[offset + 4] << 32)
                | ((ulong)block[offset + 5] << 40)
                | ((ulong)block[offset + 6] << 48)
                | ((ulong)block[offset + 7] << 56);
        }

        private static int[] BuildPermutation()
        {
            var map = new int[25];
            for (int y = 0; y < 5; y++)
                for (int x = 0; x < 5; x++)
                    map[x + 5 * y] = y + 5 * ((2 * x + 3 * y) % 5);
            return map;
        }

        private static ulong RotateLeft(ulong lane, int shift)
        {
            return shift == 0 ? lane : (lane << shift) | (lane >> (64 - shift));
        }

        private void Permute()
        {
            // The 24 rounds are theta, rho, pi, chi, iota.
            for (int round = 0; round < roundConstants.Length; round++)
            {
                for (int x = 0; x < 5; x++)
                    parity[x] = lanes[x] ^ lanes[x + 5] ^ lanes[x + 10] ^
                                lanes[x + 15] ^ lanes[x + 20];

                for (int x = 0; x < 5; x++)
                {
                    ulong delta = parity[(x + 4) % 5] ^ RotateLeft(parity[(x + 1) % 5], 1);
                    for (int i = x; i < 25; i += 5)
                        shuffled[permutation[i]] = RotateLeft(lanes[i] ^ delta, rotations[i]);
                }

                for (int i = 0; i < 25; i += 5)
                {
                    ulong a = shuffled[i], b = shuffled[i + 1], c = shuffled[i + 2],
                          d = shuffled[i + 3], e = shuffled[i + 4];
                    lanes[i] = a ^ (~b & c);
                    lanes[i + 1] = b ^ (~c & d);
                    lanes[i + 2] = c ^ (~d & e);
                    lanes[i + 3] = d ^ (~e & a);
                    lanes[i + 4] = e ^ (~a & b);
                }

                lanes[0] ^= roundConstants[round];
            }
        }
    }
}
