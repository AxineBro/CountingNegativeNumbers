using System;

namespace CustomLinkedList
{
    /// <summary>
    /// Точка входа в основную программу.
    /// </summary>
    internal class Program
    {
        [STAThread]
        static void Main(string[] args)
        {
            var processor = new FileProcessor();
            processor.ProcessMultipleFiles();
        }
    }
}