using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace CustomLinkedList
{
    /// <summary>
    /// Представляет односвязный список значений типа double, поддерживающий эффективное добавление в начало и конец.
    /// Реализует IEnumerable<double> для итерации.
    /// </summary>
    public class LinkedList : IEnumerable<double>
    {
        private Node? _head;
        private Node? _tail;

        /// <summary>
        /// Инициализирует новый экземпляр класса <see cref="LinkedList"/>.
        /// </summary>
        public LinkedList()
        {
            _head = null;
            _tail = null;
        }

        /// <summary>
        /// Добавляет новый элемент в начало списка.
        /// </summary>
        /// <param name="value">Значение для добавления.</param>
        public void AddToFront(double value)
        {
            var newNode = new Node(value);
            newNode.Next = _head;
            _head = newNode;
            if (_tail == null)
            {
                _tail = _head;
            }
        }

        /// <summary>
        /// Добавляет новый элемент в конец списка.
        /// </summary>
        /// <param name="value">Значение для добавления.</param>
        public void AddToBack(double value)
        {
            var newNode = new Node(value);
            if (_head == null)
            {
                _head = newNode;
                _tail = newNode;
            }
            else
            {
                _tail!.Next = newNode;
                _tail = newNode;
            }
        }

        /// <summary>
        /// Удаляет элемент из начала списка.
        /// </summary>
        /// <returns>Значение true, если элемент был удален; в противном случае false, если список был пуст.</returns>
        public bool RemoveFromFront()
        {
            if (_head == null)
            {
                return false;
            }
            _head = _head.Next;
            if (_head == null)
            {
                _tail = null;
            }
            return true;
        }

        /// <summary>
        /// Очищает все элементы из списка.
        /// </summary>
        public void Clear()
        {
            _head = null;
            _tail = null;
        }

        /// <summary>
        /// Определяет, содержит ли список указанное значение.
        /// </summary>
        /// <param name="value">Значение для поиска в списке.</param>
        /// <returns>Значение true, если значение найдено; в противном случае false.</returns>
        public bool Contains(double value)
        {
            var current = _head;
            while (current != null)
            {
                if (Math.Abs(current.Value - value) < double.Epsilon)
                {
                    return true;
                }
                current = current.Next;
            }
            return false;
        }

        /// <summary>
        /// Получает значение, указывающее, является ли список пустым.
        /// </summary>
        public bool IsEmpty => _head == null;

        /// <summary>
        /// Получает количество элементов в списке.
        /// </summary>
        public int Count
        {
            get
            {
                int count = 0;
                var current = _head;
                while (current != null)
                {
                    count++;
                    current = current.Next;
                }
                return count;
            }
        }

        /// <summary>
        /// Возвращает строковое представление списка с элементами, разделенными пробелами.
        /// </summary>
        /// <returns>Строка, содержащая элементы списка.</returns>
        public string ToStringRepresentation()
        {
            if (_head == null) return "empty";
            var sb = new StringBuilder();
            var current = _head;
            while (current != null)
            {
                sb.Append(current.Value.ToString(System.Globalization.CultureInfo.InvariantCulture));
                if (current.Next != null)
                {
                    sb.Append(" ");
                }
                current = current.Next;
            }
            return sb.ToString();
        }

        /// <summary>
        /// Обрабатывает строковый ввод, анализируя числа типа double и добавляя их в список с использованием указанного метода добавления.
        /// </summary>
        /// <param name="input">Входная строка, содержащая числа, разделенные пробелами.</param>
        /// <param name="addMethod">Метод для добавления элементов (например, AddToFront или AddToBack).</param>
        /// <returns>Строковое представление результирующего списка.</returns>
        private string ProcessInput(string input, Action<double> addMethod)
        {
            if (string.IsNullOrWhiteSpace(input))
            {
                return string.Empty;
            }

            var numbers = input.Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            foreach (var number in numbers)
            {
                if (double.TryParse(number, System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out double value))
                {
                    addMethod(value);
                }
            }
            return ToStringRepresentation();
        }

        /// <summary>
        /// Обрабатывает ввод как стек (добавляет в начало).
        /// </summary>
        /// <param name="input">Входная строка.</param>
        /// <returns>Строковое представление списка.</returns>
        public string ProcessAsStack(string input) => ProcessInput(input, AddToFront);

        /// <summary>
        /// Обрабатывает ввод как очередь (добавляет в конец).
        /// </summary>
        /// <param name="input">Входная строка.</param>
        /// <returns>Строковое представление списка.</returns>
        public string ProcessAsQueue(string input) => ProcessInput(input, AddToBack);

        /// <summary>
        /// Возвращает перечислитель, который выполняет итерацию по списку.
        /// </summary>
        /// <returns>Перечислитель для списка.</returns>
        public IEnumerator<double> GetEnumerator()
        {
            var current = _head;
            while (current != null)
            {
                yield return current.Value;
                current = current.Next;
            }
        }

        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
    }

    /// <summary>
    /// Представляет узел в связном списке.
    /// </summary>
    internal class Node
    {
        /// <summary>
        /// Получает или задает значение узла.
        /// </summary>
        public double Value { get; set; }

        /// <summary>
        /// Получает или задает следующий узел в списке.
        /// </summary>
        public Node? Next { get; set; }

        /// <summary>
        /// Инициализирует новый экземпляр класса <see cref="Node"/>.
        /// </summary>
        /// <param name="value">Значение для узла.</param>
        public Node(double value)
        {
            Value = value;
            Next = null;
        }
    }
}