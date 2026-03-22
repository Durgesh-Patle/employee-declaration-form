using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Qtr_Lab_Com_Form_Utility
{
    internal class ErrorLogger
    {
        public static void write_log(string message)
        {
            try
            {
                string errorLogPath = ConfigurationManager.AppSettings["Error_log"];

                if (!Directory.Exists(errorLogPath))
                    Directory.CreateDirectory(errorLogPath);

                //  log file (edf_error_log02-Sep-2025.txt)
                string logFile = Path.Combine(
                    errorLogPath,
                    $"edf_error_log{DateTime.Now:dd-MMM-yyyy}.txt"
                );

                using (StreamWriter sw = new StreamWriter(logFile, true))
                {
                    sw.WriteLine($"{DateTime.Now:dd-MMM-yy HH:mm:ss}\t{message}");
                }
            }
            catch
            {
                Console.WriteLine("[FATAL] Could not write error log.");
            }
        }
    }
}
