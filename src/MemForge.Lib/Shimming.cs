using System;
using System.Collections.Generic;
using P = MemForge.Lib.ProcRef;

namespace MemForge.Lib
{
    public static class Shimming
    {
        public static byte[] ReadBytes(this P proc, IntPtr bAddr, int offset, int size)
        {
            if (Env.IsWindows)
            {
                return WinShimming.ReadBytes(proc, bAddr, offset, size);
            }
            return TuxShimming.ReadBytes(proc, bAddr, offset, size);
        }

        public static void WriteBytes(this P proc, IntPtr bAddr, int offset, byte[] buf)
        {
            if (Env.IsWindows)
            {
                WinShimming.WriteBytes(proc, bAddr, offset, buf);
                return;
            }
            TuxShimming.WriteBytes(proc, bAddr, offset, buf);
        }

        public static IDictionary<T, string> ReadUInt16<T>(this byte[] data, IDictionary<int, T> offsets)
        {
            var res = new SortedDictionary<T, string>();
            foreach (var pair in offsets)
                res[pair.Value] = string.Format("{0:X4}",
                    Ends.ToUInt16(data, pair.Key, false));
            return res;
        }

        public static IDictionary<T, string> ReadUInt32<T>(this byte[] data, IDictionary<int, T> offsets)
        {
            var res = new SortedDictionary<T, string>();
            foreach (var pair in offsets)
                res[pair.Value] = string.Format("{0:X8}",
                    Ends.ToUInt32(data, pair.Key, false));
            return res;
        }
    }
}