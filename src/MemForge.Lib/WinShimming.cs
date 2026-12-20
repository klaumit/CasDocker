using System;
using System.Runtime.InteropServices;
using Vanara.PInvoke;
using P = MemForge.Lib.ProcRef;

// ReSharper disable NotAccessedOutParameterVariable

namespace MemForge.Lib
{
    internal static class WinShimming
    {
        internal static byte[] ReadBytes(P p, IntPtr bAddr, int offset, int size)
        {
            var proc = p.Safe;
            var buf = new byte[size];
            var addr = IntPtr.Add(bAddr, offset);
            var handle = GCHandle.Alloc(buf, GCHandleType.Pinned);
            try
            {
                var buff = handle.AddrOfPinnedObject();
                SizeT rs;
                Kernel32.ReadProcessMemory(proc, addr, buff, size, out rs);
            }
            finally
            {
                handle.Free();
            }
            return buf;
        }

        internal static void WriteBytes(P p, IntPtr bAddr, int offset, byte[] buf)
        {
            var proc = p.Safe;
            var addr = IntPtr.Add(bAddr, offset);
            var handle = GCHandle.Alloc(buf, GCHandleType.Pinned);
            try
            {
                var buff = handle.AddrOfPinnedObject();
                var size = buf.Length;
                SizeT ws;
                Kernel32.WriteProcessMemory(proc, addr, buff, size, out ws);
            }
            finally
            {
                handle.Free();
            }
        }
    }
}