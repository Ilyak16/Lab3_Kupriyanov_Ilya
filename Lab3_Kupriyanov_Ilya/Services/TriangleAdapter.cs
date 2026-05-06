using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab3_Kupriyanov_Ilya.Services
{
    public static class TriangleAdapter
    {
        public static (string Type, string ErrorMessage) Calculate(string strA, string strB, string strC)
        {
            var (type, coordinates) = TriangleCalculator.ProcessTriangle(strA, strB, strC);

            // Определяем ошибку: пустой Type + координаты (-2,-2) = ошибка валидации
            string errorMessage = string.IsNullOrEmpty(type) &&
                                  coordinates.All(c => c.X == -2 && c.Y == -2)
                ? "Некорректные входные данные или ошибка вычисления"
                : null;

            // "не треугольник" — это валидный результат, а не ошибка
            if (type == "не треугольник")
                errorMessage = null;

            return (type, errorMessage);
        }

        public static bool TryParseSides(string a, string b, string c, out float fa, out float fb, out float fc)
        {
            fa = 0f;
            fb = 0f;
            fc = 0f;
            return float.TryParse(a, NumberStyles.Float, CultureInfo.InvariantCulture, out fa) &&
                   float.TryParse(b, NumberStyles.Float, CultureInfo.InvariantCulture, out fb) &&
                   float.TryParse(c, NumberStyles.Float, CultureInfo.InvariantCulture, out fc);
        }
    }
}
