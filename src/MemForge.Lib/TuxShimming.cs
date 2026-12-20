using System;
using System.Runtime.InteropServices;
using System.ComponentModel;
using P = MemForge.Lib.ProcRef;

namespace MemForge.Lib
{
    internal static class TuxShimming
    {
        [StructLayout(LayoutKind.Sequential)]
        private struct IoVec
        {
            public IntPtr Base;
            public UIntPtr Len;
        }

        [DllImport("libc", SetLastError = true)]
        private static extern IntPtr process_vm_readv(int pid, IoVec[] localIov,
            UIntPtr liovcnt, IoVec[] remoteIov, UIntPtr riovcnt, UIntPtr flags);

        [DllImport("libc", SetLastError = true)]
        private static extern IntPtr process_vm_writev(int pid, IoVec[] localIov,
            UIntPtr liovcnt, IoVec[] remoteIov, UIntPtr riovcnt, UIntPtr flags);

        public static byte[] ReadBytes(P p, IntPtr bAddr, int offset, int size)
        {
            var pid = p.Id ?? -1;
            var buf = new byte[size];
            var addr = IntPtr.Add(bAddr, offset);
            var handle = GCHandle.Alloc(buf, GCHandleType.Pinned);
            try
            {
                var local = new[] { new IoVec { Base = handle.AddrOfPinnedObject(), Len = (UIntPtr)size } };
                var remote = new[] { new IoVec { Base = addr, Len = (UIntPtr)size } };
                var read = (long)process_vm_readv(pid, local, (UIntPtr)1, remote, (UIntPtr)1, UIntPtr.Zero);
                if (read < 0) throw new Win32Exception(Marshal.GetLastWin32Error());
            }
            finally
            {
                handle.Free();
            }
            return buf;
        }

        public static void WriteBytes(P p, IntPtr bAddr, int offset, byte[] buf)
        {
            var pid = p.Id ?? -1;
            var addr = IntPtr.Add(bAddr, offset);
            var handle = GCHandle.Alloc(buf, GCHandleType.Pinned);
            try
            {
                var size = buf.Length;
                var local = new[] { new IoVec { Base = handle.AddrOfPinnedObject(), Len = (UIntPtr)size } };
                var remote = new[] { new IoVec { Base = addr, Len = (UIntPtr)size } };
                var written = (long)process_vm_writev(pid, local, (UIntPtr)1, remote, (UIntPtr)1, UIntPtr.Zero);
                if (written < 0) throw new Win32Exception(Marshal.GetLastWin32Error());
            }
            finally
            {
                handle.Free();
            }
        }
    }
}