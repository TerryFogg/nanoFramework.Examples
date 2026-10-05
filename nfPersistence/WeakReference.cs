using System;
using System;
using System.Runtime.CompilerServices;
using System.Threading;

namespace nfPersistence
{
    [Serializable()]
    public class WeakReference
    {

        [MethodImplAttribute(MethodImplOptions.InternalCall)]
        public extern WeakReference(Object target);

        public extern virtual bool IsAlive
        {
            [MethodImplAttribute(MethodImplOptions.InternalCall)]
            get;
        }

        public extern virtual Object Target
        {
            [MethodImplAttribute(MethodImplOptions.InternalCall)]
            get;

            [MethodImplAttribute(MethodImplOptions.InternalCall)]
            set;
        }

    }
}
