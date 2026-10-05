using System;
using System.Runtime.CompilerServices;

namespace nfPersistence
{
    public static class PersistedParams
    {
        // WR_ArrayOfBytes isn't exposed in managed API; use the value from the runtime header:
        const uint c_ArrayOfBytes = 0x00000004;

        // selector type used to identify this entry (choose a type unique to this usage)
        static readonly Type Selector = typeof(PersistedParams);

        // unique id for this entry
        const uint Id = 1;

        public static void SaveParameters(byte[] blob)
        {
            uint flags = ExtendedWeakReference.c_SurvivePowerdown | c_ArrayOfBytes;

            // recover or create the EWR
            ExtendedWeakReference ewr = ExtendedWeakReference.RecoverOrCreate(Selector, Id, flags);

            // optional: set priority
            ewr.Priority = (int)ExtendedWeakReference.PriorityLevel.Important;

            // set target to the byte[]; runtime will treat it as array-of-bytes when flag set
            ewr.Target = blob;

            // mark for persistence and flush so it gets written promptly
            ewr.PushBackIntoRecoverList();
            ExtendedWeakReference.FlushAll();
        }
    }
}