using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace InfinityCalc.Classes
{
    /// <summary>
    /// Клас для управління історією обчислень.
    /// Відповідає за збереження, завантаження та очищення записів.
    /// </summary>
    public class HistoryManager
    {
        private List<string> _entries = new List<string>();

        /// <summary>
        /// Повертає список усіх записів (тільки для читання).
        /// </summary>
        public IReadOnlyList<string> Entries => _entries.AsReadOnly();

        /// <summary>
        /// Додає новий запис до історії.
        /// </summary>
        public void Add(string expression, string result)
        {
            string entry = $"{expression} = {result}";
            _entries.Add(entry);
        }

        /// <summary>
        /// Очищує всю історію.
        /// </summary>
        public void Clear() => _entries.Clear();

        /// <summary>
        /// Зберігає історію у текстовий файл з UTF-8 кодуванням.
        /// </summary>
        public void SaveToFile(string filePath)
        {
            using (StreamWriter sw = new StreamWriter(filePath, false, Encoding.UTF8))
            {
                sw.WriteLine("========================================");
                sw.WriteLine("   InfinityCalc — Історія обчислень");
                sw.WriteLine("========================================");
                sw.WriteLine($"Дата збереження: {DateTime.Now:dd.MM.yyyy HH:mm:ss}");
                sw.WriteLine(new string('-', 40));

                if (_entries.Count == 0)
                {
                    sw.WriteLine("(Список порожній)");
                }
                else
                {
                    int n = 1;
                    foreach (string entry in _entries)
                    {
                        sw.WriteLine($"{n,3}. {entry}");
                        n++;
                    }
                }

                sw.WriteLine(new string('-', 40));
                sw.WriteLine($"Всього операцій: {_entries.Count}");
                sw.WriteLine("========================================");
            }
        }

        /// <summary>
        /// Кількість записів в історії.
        /// </summary>
        public int Count => _entries.Count;
    }
}
