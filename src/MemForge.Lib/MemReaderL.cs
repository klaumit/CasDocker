using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;

namespace MemForge.Lib
{
    public static class MemReaderL
    {
        public sealed class MapRegion
        {
            public long Start;
            public long End;
            public string Perms = "";
            public string Path = "";
            public long Size => End - Start;
            public bool IsShared => Perms.Contains("s");
            public bool Readable => Perms.Contains("r");
            public bool Writable => Perms.Contains("w");

            public override string ToString()
            {
                return $"{nameof(Start)}: {Start}, {nameof(End)}: {End}, " +
                       $"{nameof(Perms)}: {Perms}, {nameof(Path)}: {Path}, " +
                       $"{nameof(Size)}: {Size}";
            }
        }

        public static IEnumerable<MapRegion> EnumRegions(int pid)
        {
            var lines = File.ReadLines($"/proc/{pid}/maps");
            foreach (var line in lines)
            {
                var so = StringSplitOptions.RemoveEmptyEntries;
                var parts = line.Split(new[] { ' ' }, 6, so);
                if (parts.Length < 5)
                    continue;
                var range = parts[0].Split('-');
                yield return new MapRegion
                {
                    Start = long.Parse(range[0], NumberStyles.HexNumber),
                    End = long.Parse(range[1], NumberStyles.HexNumber),
                    Perms = parts[1],
                    Path = parts.Length > 5 ? parts[5].Trim() : ""
                };
            }
        }

        public static byte[] TryReadRegion(FileStream mem, MapRegion r)
        {
            try
            {
                var buffer = new byte[r.Size];
                mem.Seek(r.Start, SeekOrigin.Begin);
                var total = 0;
                while (total < buffer.Length)
                {
                    var n = mem.Read(buffer, total, buffer.Length - total);
                    if (n <= 0) break;
                    total += n;
                }
                if (total == buffer.Length) return buffer;
                Array.Resize(ref buffer, total);
                return buffer;
            }
            catch (Exception)
            {
                return null;
            }
        }
    }
}