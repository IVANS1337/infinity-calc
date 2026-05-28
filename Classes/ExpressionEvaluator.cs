using System;
using System.Collections.Generic;
using System.Numerics;

namespace InfinityCalc.Classes
{

    public static class ExpressionEvaluator
    {

        private static readonly Dictionary<string, int> Precedence = new Dictionary<string, int>
        {
            { "+", 1 },
            { "-", 1 },
            { "*", 2 },
            { "/", 2 }
        };

        public static string Evaluate(string expression)
        {
            // Крок 1: Токенізація (розбивка на токени)
            List<string> tokens = Tokenize(expression);

            // Крок 2: Перетворення з інфіксної у постфіксну нотацію (алгоритм Дейкстри)
            List<string> postfix = InfixToPostfix(tokens);

            // Крок 3: Обчислення постфіксного виразу
            decimal result = EvaluatePostfix(postfix);

            // Крок 4: Форматування результату
            return FormatResult(result);
        }


        private static List<string> Tokenize(string expr)
        {
            List<string> tokens = new List<string>();
            int i = 0;

            while (i < expr.Length)
            {
                char c = expr[i];

                // Пропускаємо пробіли
                if (char.IsWhiteSpace(c))
                {
                    i++;
                    continue;
                }

                // Число (цифри та десяткова крапка)
                if (char.IsDigit(c) || c == '.')
                {
                    int start = i;
                    while (i < expr.Length && (char.IsDigit(expr[i]) || expr[i] == '.'))
                        i++;
                    tokens.Add(expr.Substring(start, i - start));
                    continue;
                }

                // Обробка унарного мінуса:
                // "-" є унарним якщо стоїть на початку або після "(" або після оператора
                if (c == '-')
                {
                    bool isUnary = (tokens.Count == 0)
                        || (tokens[tokens.Count - 1] == "(")
                        || IsOperator(tokens[tokens.Count - 1]);

                    if (isUnary)
                    {
                        // Читаємо все число з унарним мінусом разом
                        int start = i;
                        i++; // пропускаємо '-'
                        while (i < expr.Length && (char.IsDigit(expr[i]) || expr[i] == '.'))
                            i++;
                        tokens.Add(expr.Substring(start, i - start));
                        continue;
                    }
                }

                // Оператор або дужка
                tokens.Add(c.ToString());
                i++;
            }

            return tokens;
        }


        private static List<string> InfixToPostfix(List<string> tokens)
        {
            List<string> output = new List<string>();  // Черга виводу
            Stack<string> opStack = new Stack<string>(); // Стек операторів

            foreach (string token in tokens)
            {
                if (IsNumber(token))
                {
                    // Числа одразу йдуть у вихід
                    output.Add(token);
                }
                else if (IsOperator(token))
                {
                    // Поки у стеку є оператор з більшим або рівним пріоритетом —
                    // виштовхуємо його у вихід
                    while (opStack.Count > 0
                           && opStack.Peek() != "("
                           && IsOperator(opStack.Peek())
                           && Precedence[opStack.Peek()] >= Precedence[token])
                    {
                        output.Add(opStack.Pop());
                    }
                    opStack.Push(token); // Поточний оператор — у стек
                }
                else if (token == "(")
                {
                    opStack.Push(token); // Ліва дужка — у стек
                }
                else if (token == ")")
                {
                    // Права дужка: виштовхуємо все до відповідної лівої дужки
                    while (opStack.Count > 0 && opStack.Peek() != "(")
                        output.Add(opStack.Pop());

                    if (opStack.Count == 0)
                        throw new Exception("Незбалансовані дужки у виразі");

                    opStack.Pop(); // Видаляємо "(" зі стеку (без додавання у вихід)
                }
            }

            // Виштовхуємо залишені оператори
            while (opStack.Count > 0)
            {
                string op = opStack.Pop();
                if (op == "(" || op == ")")
                    throw new Exception("Незбалансовані дужки у виразі");
                output.Add(op);
            }

            return output;
        }

        private static decimal EvaluatePostfix(List<string> postfix)
        {
            Stack<decimal> numStack = new Stack<decimal>();

            foreach (string token in postfix)
            {
                if (IsNumber(token))
                {
                    // Парсимо число з максимальною точністю
                    if (!decimal.TryParse(token,
                        System.Globalization.NumberStyles.Any,
                        System.Globalization.CultureInfo.InvariantCulture,
                        out decimal num))
                        throw new Exception($"Не вдалося розпізнати число: {token}");

                    numStack.Push(num);
                }
                else if (IsOperator(token))
                {
                    if (numStack.Count < 2)
                        throw new Exception("Некоректний вираз: не вистачає операндів");

                    decimal b = numStack.Pop(); // Правий операнд
                    decimal a = numStack.Pop(); // Лівий операнд

                    decimal res = ApplyOperation(a, b, token);
                    numStack.Push(res);
                }
            }

            if (numStack.Count != 1)
                throw new Exception("Некоректний вираз");

            return numStack.Pop();
        }

        // ===== ВИКОНАННЯ АРИФМЕТИЧНИХ ОПЕРАЦІЙ =====
        /// <summary>
        /// Виконує одну арифметичну операцію над двома decimal числами.
        /// Тип decimal забезпечує до 28-29 значущих цифр — це "нескінченна точність"
        /// для більшості практичних задач.
        /// </summary>
        private static decimal ApplyOperation(decimal a, decimal b, string op)
        {
            switch (op)
            {
                case "+": return a + b;
                case "-": return a - b;
                case "*": return a * b;
                case "/":
                    if (b == 0)
                        throw new DivideByZeroException("Ділення на нуль!");
                    return a / b;
                default:
                    throw new Exception($"Невідомий оператор: {op}");
            }
        }

        // ===== ФОРМАТУВАННЯ РЕЗУЛЬТАТУ =====
        /// <summary>
        /// Форматує decimal результат у зручний рядок:
        /// - Якщо число ціле — прибирає зайві нулі після коми
        /// - Зберігає до 28 значущих цифр
        /// </summary>
        private static string FormatResult(decimal value)
        {
            // G29 — до 29 значущих цифр, без зайвих нулів
            string result = value.ToString("G29",
                System.Globalization.CultureInfo.InvariantCulture);
            return result;
        }

        // ===== ДОПОМІЖНІ МЕТОДИ =====
        private static bool IsOperator(string token)
            => token == "+" || token == "-" || token == "*" || token == "/";

        private static bool IsNumber(string token)
        {
            return decimal.TryParse(token,
                System.Globalization.NumberStyles.Any,
                System.Globalization.CultureInfo.InvariantCulture, out _);
        }
    }
}
