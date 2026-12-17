using System;

namespace DataStorage
{
    // TODO: Создать обобщённый класс Storage<T>
    public class Storage<T>
    {
        // TODO: Объявить закрытый массив типа T для хранения элементов
        private T[] storage;
        // TODO: Создать свойство Count для отслеживания количества хранимых элементов
        public int Count { get; private set; }
        // TODO: Создать конструктор, принимающий параметр capacity
        // и инициализирующий внутренний массив
        public Storage(int capacity)
        {
            storage = new T[capacity];
            Count = 0;
        }
        // TODO: Реализовать метод Add(T item)
        // Добавить элемент, если в хранилище есть место
        public void Add(T item)
        {
            if (Count < storage.Length)
            {
                storage[Count] = item;
                Count++;
            }
        }
        // TODO: Реализовать метод Get(int index)
        // Вернуть элемент по указанному индексу
        public T Get(int index)
        {
            if (index < 0 || index >= Count)
            {
                throw new IndexOutOfRangeException("Нет элемента с таким индексом");

            }
            return storage[index];
        }
        // TODO: Реализовать метод GetAll()
        // Вернуть все хранимые элементы, объединённые через ", "
        public string GetAll()
        {
            string result = "";

            for (int i = 0; i < Count; i++)
            {
                result += storage[i];
                if (i < Count - 1)
                {
                    result += ", ";
                }
            }
            return result;
        }
    }
}