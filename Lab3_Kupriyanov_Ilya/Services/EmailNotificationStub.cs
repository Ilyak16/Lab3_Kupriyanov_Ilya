using Lab3_Kupriyanov_Ilya.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab3_Kupriyanov_Ilya.Services
{

    // Имитация сторонней зависимости (например, Email/Telegram бот)
    public class EmailNotificationStub : IExternalNotificationService
    {
        public string LastSentMessage { get; private set; } = string.Empty;

        public void SendResult(string message)
        {
            LastSentMessage = message;
            // Имитация отправки: Console.WriteLine($"[EMAIL SENT]: {message}");
        }
    }
}
