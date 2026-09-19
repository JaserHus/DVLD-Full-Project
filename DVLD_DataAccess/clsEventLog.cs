using System;
using System.Diagnostics;



namespace DVLD_DataAccess
{
    public class clsEventLog
    {
        public static string sourceName = "DVLD";

        public static void LogException(string message, EventLogEntryType EntryType)
        {
            if (!EventLog.SourceExists(sourceName))
            {
                EventLog.CreateEventSource(sourceName, "Application");
            }
            EventLog.WriteEntry(sourceName, message, EntryType);
        }

    }
}
