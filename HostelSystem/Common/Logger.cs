using System;
using System.IO;

namespace HostelSystem
{
    class Logger
    {
        private static string fileName = "log.txt";

        public static void Log(string message)
        {
            StreamWriter writer = new StreamWriter(fileName, true);
            writer.WriteLine(DateTime.Now + " " + message);
            writer.Close();
        }
    }
}
