using Lab3_Kupriyanov_Ilya.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab3_Kupriyanov_Ilya.Services
{
    public class ConsoleUserInput : IUserInputProvider
    {
        public (string A, string B, string C) GetSides()
        {
            Console.Write("Сторона A: ");
            var a = Console.ReadLine()?.Trim();

            Console.Write("Сторона B: ");
            var b = Console.ReadLine()?.Trim();

            Console.Write("Сторона C: ");
            var c = Console.ReadLine()?.Trim();

            return (a, b, c);
        }
    }
}
