using System;
using System.Text.RegularExpressions;

namespace InfinityCalc.Classes
{

    public static class ExpressionValidator
    {

        public static string Validate(string expr)
        {
            if (string.IsNullOrWhiteSpace(expr))
                return "Порожній вираз";

            // 1. Перевірка дозволених символів
            if (!Regex.IsMatch(expr, @"^[\d\+\-\*\/\(\)\.\s]+$"))
                return "Вираз містить недозволені символи";

            // 2. Перевірка балансу дужок
            string bracketError = CheckBrackets(expr);
            if (bracketError != null)
                return bracketError;

            // 3. Перевірка на подвійні оператори підряд (крім унарного мінуса)
            if (Regex.IsMatch(expr, @"[\+\*\/]{2,}"))
                return "Два оператори підряд";
            if (Regex.IsMatch(expr, @"[\+\*\/]-"))
                return "Недозволена комбінація операторів";

            // 4. Вираз не повинен починатись/закінчуватись оператором
            // (крім унарного мінуса на початку)
            string trimmed = expr.Trim();
            if (Regex.IsMatch(trimmed, @"^[\+\*\/]"))
                return "Вираз не може починатися з оператора " + trimmed[0];
            if (Regex.IsMatch(trimmed, @"[\+\-\*\/]$"))
                return "Вираз не може закінчуватися оператором";

            // 5. Перевірка кількості крапок у числі (не більше однієї)
            if (Regex.IsMatch(expr, @"\d*\.\d*\.\d*"))
                return "Некоректне десяткове число (дві крапки)";

            // 6. Порожні дужки заборонені
            if (expr.Contains("()"))
                return "Порожні дужки ()";

            // 7. Не повинно бути оператора одразу перед ')' або після '('
            if (Regex.IsMatch(expr, @"\([\+\*\/]"))
                return "Оператор одразу після дужки (";
            if (Regex.IsMatch(expr, @"[\+\-\*\/]\)"))
                return "Оператор одразу перед дужкою )";

            return null; // Помилок не знайдено!
        }

        private static string CheckBrackets(string expr)
        {
            int depth = 0; // Лічильник відкритих дужок
            for (int i = 0; i < expr.Length; i++)
            {
                if (expr[i] == '(') depth++;
                else if (expr[i] == ')')
                {
                    depth--;
                    if (depth < 0)
                        return $"Зайва ')' на позиції {i + 1}";
                }
            }
            if (depth > 0)
                return $"Не закрита дужка '(' (незакритих: {depth})";
            return null;
        }
    }
}
