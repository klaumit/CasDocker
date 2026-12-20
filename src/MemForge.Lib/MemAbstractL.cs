using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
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
            var bigPattern1 = enc.GetBytes("###ML_10").SwapEndian();
            var bigPattern2 = enc.GetBytes("###ML_A0").SwapEndian();
            var mem = new FileStream($"/proc/{pid}/mem", FileMode.Open, FileAccess.Read);
            var found = new List<Tuple<MemShim, ByteOrder, int>>();
            foreach (var r in MemReaderL.EnumRegions(pid))
            {
                if (r.Size < 4096 || r.Size > 67829760)
                    continue;
                var buffer = MemReaderL.TryReadRegion(mem, r);
                if (buffer == null)
                    continue;
                var offsetB1 = buffer.IndexOf(bigPattern1);
                var offsetB2 = buffer.IndexOf(bigPattern2);
                var offsetL = buffer.IndexOf(litPattern);
                if (offsetB1 < 0 && offsetB2 < 0 && offsetL < 0)
                    continue;
                var offsets = new[] { offsetB1, offsetB2, offsetL };
                for (var k = 0; k < offsets.Length; k++)
                {
                    var offset = offsets[k];
                    if (offset < 0)
                        continue;
                    var address = new IntPtr(r.Start + offset);
                    var pr = new ProcRef(pid);
                    var shim = new MemShim(pr, address);
                    if (!shim.IsValid())
                        continue;
                    var order = k < 2 ? ByteOrder.BigEndian : ByteOrder.LittleEndian;
                    found.Add(Tuple.Create(shim, order, shim.Liveness));
                }
            }
            mem.Dispose();
            var tuple = found.OrderByDescending(f => f.Item3).FirstOrDefault();
            if (tuple == null) throw new InvalidOperationException("No one found!");
            MemoryFactory.Queue.Add(Tuple.Create(tuple.Item1, tuple.Item2));
        }
    }
}