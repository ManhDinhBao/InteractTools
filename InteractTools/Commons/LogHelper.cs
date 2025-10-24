using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DocumentFormat.OpenXml.Office2013.Word;
using InteractTools.Models;

namespace InteractTools.Commons
{
    public static class LogHelper
    {
        public static bool WriteLog(List<MLogger> mLoggers, MLog mLog)
        {
            try
            {
                string folderPath = AppDomain.CurrentDomain.BaseDirectory;
                string baseFileName = DateTime.Now.ToString("yyyyMMdd_HHmmss");
                string filePath = Path.Combine(folderPath, $"{baseFileName}.txt");

                //Check duplicate
                int counter = 1;
                while (File.Exists(filePath))
                {
                    filePath = Path.Combine(folderPath, $"{baseFileName}({counter}).txt");
                    counter++;
                }

                using (StreamWriter writer = new StreamWriter(filePath))
                {
                    writer.WriteLine(mLog.ToString());
                    foreach (var logger in mLoggers)
                    {
                        writer.WriteLine(logger.ToString());
                    }
                }

                Console.WriteLine($"File đã được tạo: {filePath}");

                return true;
            }
            catch(Exception ex)
            {
                Console.WriteLine($"Lỗi khi tạo file: {ex.Message.ToString()}");
                return false;
            }

        }
    }
}
