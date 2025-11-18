using System;
using System.Collections.Generic;
using System.IO;
using System.Windows.Forms;

namespace CustomLinkedList
{
    /// <summary>
    /// Обрабатывает файлы, читая числа и применяя логику для вычисления статистики по отрицательным числам после положительных.
    /// </summary>
    public class FileProcessor
    {
        /// <summary>
        /// Открывает диалог выбора файлов для выбора нескольких текстовых файлов и обрабатывает каждый из них.
        /// </summary>
        public void ProcessMultipleFiles()
        {
            var openFileDialog = new OpenFileDialog
            {
                Multiselect = true,
                Filter = "Text files (*.txt)|*.txt|All files (*.*)|*.*",
                Title = "Выберите файлы для обработки"
            };

            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                foreach (var filePath in openFileDialog.FileNames)
                {
                    ProcessFile(filePath);
                }
            }
            else
            {
                Console.WriteLine("Файлы не выбраны.");
            }

            Console.WriteLine("Нажмите любую клавишу для выхода...");
            Console.ReadKey();
        }

        /// <summary>
        /// Обрабатывает один файл: читает содержимое, анализирует числа в связный список и вычисляет статистику.
        /// </summary>
        /// <param name="filePath">Путь к файлу.</param>
        private void ProcessFile(string filePath)
        {
            try
            {
                Console.WriteLine($"\n=== Обработка файла: {Path.GetFileName(filePath)} ===");
                var content = File.ReadAllText(filePath);
                Console.WriteLine($"Содержимое файла: {content.Trim()}");

                var list = new LinkedList();
                if (!string.IsNullOrEmpty(content))
                {
                    var numbers = content.Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
                    foreach (var number in numbers)
                    {
                        if (double.TryParse(number, System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out double parsedNumber))
                        {
                            list.AddToBack(parsedNumber);
                        }
                        else
                        {
                            Console.WriteLine($"Ошибка преобразования: '{number}' не является числом");
                        }
                    }
                }

                foreach (var pair in ComputeNegativeStatistics(list))
                {
                    Console.WriteLine($"{pair.Key}: {pair.Value}");
                }

                Console.WriteLine("=== Дополнительно ===\n");

                Console.WriteLine($"Среднее значение списка: {AverageValue(list)}");

                Console.WriteLine("=== Обработка завершена ===\n");
            }
            catch (FileNotFoundException)
            {
                Console.WriteLine($"Ошибка: Файл {filePath} не найден!");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка при обработке файла {filePath}: {ex.Message}");
            }
        }

        /// <summary>
        /// Вычисляет статистику для каждого числа в списке: для положительных показывает количество и список следующих отрицательных;
        /// для отрицательных указывает, что статистика не ведется.
        /// </summary>
        /// <param name="list">Связный список чисел.</param>
        /// <returns>Словарь, сопоставляющий каждое число со строкой статистики.</returns>
        private Dictionary<double, string> ComputeNegativeStatistics(LinkedList list)
        {
            var negativeList = new LinkedList();
            int negativeCount = 0;
            foreach (var number in list)
            {
                if (number < 0)
                {
                    negativeCount++;
                    negativeList.AddToBack(number);
                }
            }

            var result = new Dictionary<double, string>();
            foreach (var number in list)
            {
                if (number < 0)
                {
                    //result[number] = "Отрицательное число, статистика не ведется";
                    negativeCount--;
                    negativeList.RemoveFromFront();
                }
                //else{
                result[number] = $"[количество {negativeCount}] : {negativeList.ToStringRepresentation()}";
                //}
            }

            return result;
        }

        /// <summary>
        /// Вычисляет среднее значение элементов списка.
        /// </summary>
        /// <param name="list">Связный список чисел.</param>
        /// <returns>Среднее значение элемента.</returns>
        private double AverageValue(LinkedList list) 
        { 
            double sum = 0;

            foreach (var number in list)
            {
                sum += number;
            }

            return sum / list.Count;
        }
    }
}