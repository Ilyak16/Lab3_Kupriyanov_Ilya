using Lab3_Kupriyanov_Ilya.Interfaces;
using Lab3_Kupriyanov_Ilya.Services;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab3_Kupriyanov_Ilya.Controller
{
    public class TriangleController
    {
        private readonly IUserInputProvider _input;
        private readonly ITriangleDatabase _db;
        private readonly IExternalNotificationService _notification;

        public TriangleController(
            IUserInputProvider input,
            ITriangleDatabase db,
            IExternalNotificationService notification)
        {
            _input = input ?? throw new ArgumentNullException(nameof(input));
            _db = db ?? throw new ArgumentNullException(nameof(db));
            _notification = notification ?? throw new ArgumentNullException(nameof(notification));
        }

        /// <summary>
        /// Выполняет полный цикл: запрос → проверка БД → вычисление/кэш → уведомление → возврат.
        /// (Без параметров — для тестов, получает данные из IUserInputProvider)
        /// </summary>
        public string Execute()
        {
            var (strA, strB, strC) = _input.GetSides();
            return Execute(strA, strB, strC);
        }

        /// <summary>
        /// Выполняет полный цикл с переданными данными (для Program.cs)
        /// </summary>
        public string Execute(string strA, string strB, string strC)
        {
            // Попытка парсинга для поиска в БД
            bool parsed = TriangleAdapter.TryParseSides(strA, strB, strC, out float a, out float b, out float c);
            string resultMessage;

            // 1. Проверка БД: если запись есть → берём из кэша
            if (parsed && _db.TryGetRecord(a, b, c, out var cached))
            {
                resultMessage = cached.ErrorMessage is null
                    ? $"[БД] Тип: {cached.Type}"
                    : $"[БД] Ошибка: {cached.ErrorMessage}";
            }
            else
            {
                // 2a. Если записи нет → вычисляем через оригинальный калькулятор
                var (type, error) = TriangleAdapter.Calculate(strA, strB, strC);

                // 2b. Сохраняем результат в БД (даже если ошибка)
                var record = new TriangleRecord(
                    parsed ? a : 0f,
                    parsed ? b : 0f,
                    parsed ? c : 0f,
                    type ?? "некорректные данные",
                    error);
                _db.AddRecord(record);

                resultMessage = error is null
                    ? $"[Вычислено] Тип: {type}"
                    : $"[Вычислено] Ошибка: {error}";
            }

            // 3. Отправка результата сторонней зависимости
            _notification.SendResult(resultMessage);

            // 4. Возврат результата для отображения
            return resultMessage;
        }

        /// <summary>
        /// Выполняет полный цикл: запрос → проверка БД → вычисление/кэш → уведомление → возврат.
        /// (Без параметров — для тестов, получает данные из IUserInputProvider)
        /// </summary>
    }
}
