using System;
using P = Vanara.PInvoke.Kernel32.SafeHPROCESS;

// ReSharper disable ArrangeObjectCreationWhenTypeEvident
// ReSharper disable ClassNeverInstantiated.Global

namespace MemForge.Lib
{
    public sealed class ProcRef : IDisposable
    {
        public ProcRef(int id)
        {
            Id = id;
        }

        public ProcRef(P safe)
        {
            Safe = safe;
        }

        public int? Id { get; private set; }
        public P Safe { get; }

        public bool IsNull => Id == null && Safe.IsNull;
        public bool IsInvalid => Id == null && Safe.IsInvalid;
        public bool IsClosed => Id == null && Safe.IsClosed;

        public void Dispose()
        {
            Id = null;
            Safe?.Dispose();
        }

        public static implicit operator ProcRef(P safe) => new ProcRef(safe);
    }
}