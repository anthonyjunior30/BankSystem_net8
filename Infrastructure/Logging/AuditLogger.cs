using System;

namespace Infrastructure.Logging
{
    public class AuditLogger
    {
        public void Log(string message)
        {
            Console.WriteLine($"[AUDITORÍA] {DateTime.Now}: {message}");
        }
    }
}
