using System;
using System.IO;
using System.Text;
using DevForge.Lib.Modern;

namespace MemForge.Lib
{
    public static class MemAbstractL
    {
        public static void FindInSim(int pid)
        {
            var enc = Encoding.ASCII;
            var litPattern = enc.GetBytes("###ML_19");
            var bigPattern = enc.GetBytes("###ML_A0").SwapEndian();
            var mem = new FileStream($"/proc/{pid}/mem", FileMode.Open, FileAccess.Read);
            foreach (var r in MemReaderL.EnumRegions(pid))
            {
                if (r.Size < 0x1000 || r.Size > 0x75C000)
                    continue;
                var buffer = MemReaderL.TryReadRegion(mem, r);
                if (buffer == null)
                    continue;
                var offsetB = buffer.IndexOf(bigPattern);
                var offsetL = buffer.IndexOf(litPattern);
                if (offsetB < 0 && offsetL < 0)
                    continue;
                var offset = Math.Max(offsetB, offsetL);
                var address = new IntPtr(r.Start + offset);
                var pr = new ProcRef(pid);
                var shim = new MemShim(pr, address);
                var order = offsetB == offset ? ByteOrder.BigEndian : ByteOrder.LittleEndian;
                var it = Tuple.Create(shim, order);
                MemoryFactory.Queue.Add(it);
            }
            mem.Dispose();
        }
    }
}