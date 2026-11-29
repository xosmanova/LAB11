using System;
using System.Collections.Generic;
using System.Text;


namespace UniversityEventsConsole.Services
{
    public static class EventLogger
    {
        private static readonly string logFile =
            Path.Combine(
                AppContext.BaseDirectory,
                "events-log.txt"
            );

        public static void Log(string operation, string result)
        {
            try
            {
                string logMessage =
                    $"{DateTime.Now:yyyy-MM-dd HH:mm} | {operation} | {result}";

                File.AppendAllText(
                    logFile,
                    logMessage + Environment.NewLine
                );
            }
            catch (Exception ex)
            {
                Console.WriteLine("Log Error: " + ex.Message);
            }
        }
    }
}
