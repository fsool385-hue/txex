using System;
using System.IO;

namespace LocalAppDb.Services
{
    /// <summary>
    /// خدمة Logging شاملة
    /// </summary>
    public class LoggingService
    {
        private static readonly string LogPath = "logs";
        private static readonly string LogFile = Path.Combine(LogPath, $"app_{DateTime.Now:yyyy-MM-dd}.log");

        public LoggingService()
        {
            if (!Directory.Exists(LogPath))
                Directory.CreateDirectory(LogPath);
        }

        /// <summary>
        /// تسجيل معلومات عامة
        /// </summary>
        public static void Info(string message)
        {
            LogToFile("INFO", message);
        }

        /// <summary>
        /// تسجيل تحذير
        /// </summary>
        public static void Warning(string message)
        {
            LogToFile("WARNING", message);
        }

        /// <summary>
        /// تسجيل خطأ
        /// </summary>
        public static void Error(string message, Exception ex = null)
        {
            string fullMessage = ex == null ? message : $"{message}\n{ex.GetType()}: {ex.Message}";
            LogToFile("ERROR", fullMessage);
        }

        /// <summary>
        /// تسجيل عملية حساسة (Audit)
        /// </summary>
        public static void Audit(string action, string details)
        {
            LogToFile("AUDIT", $"{action} - {details}");
        }

        private static void LogToFile(string level, string message)
        {
            try
            {
                string logEntry = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] [{level}] {message}";
                File.AppendAllText(LogFile, logEntry + Environment.NewLine);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"خطأ في التسجيل: {ex.Message}");
            }
        }

        /// <summary>
        /// الحصول على جميع السجلات
        /// </summary>
        public static string GetLogs()
        {
            try
            {
                if (File.Exists(LogFile))
                    return File.ReadAllText(LogFile);
                return "لا توجد سجلات";
            }
            catch (Exception ex)
            {
                return $"خطأ في قراءة السجلات: {ex.Message}";
            }
        }
    }
}
