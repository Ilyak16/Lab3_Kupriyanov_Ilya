using Lab3_Kupriyanov_Ilya.Controller;
using Lab3_Kupriyanov_Ilya.Interfaces;
using Lab3_Kupriyanov_Ilya.Services;

namespace Lab3_Kupriyanov_Ilya
{
    class Program
    {
        static void Main()
        {
            // === Dependency Injection: собираем зависимости ===
            ITriangleDatabase database = new InMemoryDatabase();
            IUserInputProvider userInput = new ConsoleUserInput();
            IExternalNotificationService notifier = new EmailNotificationStub();

            TriangleController controller = new TriangleController(userInput, database, notifier);

            Console.WriteLine("=== Калькулятор треугольников ===");
            Console.WriteLine("Введите длины трёх сторон (положительные вещественные числа).");
            Console.WriteLine("Для завершения программы нажмите Enter или введите 'exit' в любом поле.\n");

            while (true)
            {
                Console.Write("Сторона A: ");
                string inputA = Console.ReadLine()?.Trim();
                if (string.IsNullOrEmpty(inputA) || inputA.Equals("exit", StringComparison.OrdinalIgnoreCase)) break;

                Console.Write("Сторона B: ");
                string inputB = Console.ReadLine()?.Trim();
                if (string.IsNullOrEmpty(inputB) || inputB.Equals("exit", StringComparison.OrdinalIgnoreCase)) break;

                Console.Write("Сторона C: ");
                string inputC = Console.ReadLine()?.Trim();
                if (string.IsNullOrEmpty(inputC) || inputC.Equals("exit", StringComparison.OrdinalIgnoreCase)) break;

                Console.WriteLine("\n--- Результат ---");

                // === ПЕРЕДАЁМ данные в контроллер ===
                string result = controller.Execute(inputA, inputB, inputC);

                Console.WriteLine(result);
                Console.WriteLine("\n" + new string('-', 40));
            }

            Console.WriteLine("\n Программа завершена. Все логи сохранены в файле triangle_project.log");
        }
    }
}
