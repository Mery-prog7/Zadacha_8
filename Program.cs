using System;
using System.Collections.Generic;

public class MyArrayList<T>
{
    private T[] elementData;
    private int size;

    // 1. Конструктор для создания пустого динамического массива
    public MyArrayList()
    {
        elementData = new T[10]; // начальная емкость по умолчанию
        size = 0;
    }
    // 2. Конструктор для создания динамического массива из массива
    public MyArrayList(T[] a)
    {
        if (a == null)
            throw new ArgumentNullException(nameof(a));

        elementData = new T[a.Length * 3 / 2 + 1];
        Array.Copy(a, 0, elementData, 0, a.Length);
        size = a.Length;
    }
    // 3. Конструктор с указанием начальной емкости
    public MyArrayList(int capacity)
    {
        if (capacity < 0)
            throw new ArgumentOutOfRangeException(nameof(capacity), "Емкость не может быть отрицательной");

        elementData = new T[capacity];
        size = 0;
    }
    // 4. Метод для добавления элемента в конец
    public void Add(T e)
    {
        EnsureCapacity(size + 1);
        elementData[size++] = e;
    }
    // 5. Метод для добавления всех элементов из массива
    public void AddAll(T[] a)
    {
        if (a == null)
            throw new ArgumentNullException(nameof(a));

        EnsureCapacity(size + a.Length);
        Array.Copy(a, 0, elementData, size, a.Length);
        size += a.Length;
    }
    // 6. Метод для удаления всех элементов
    public void Clear()
    {
        // Для ссылочных типов обнуляем ссылки для помощи сборщику мусора
        Array.Clear(elementData, 0, size);
        size = 0;
    }
    // 7. Метод для проверки наличия объекта
    public bool Contains(object o)
    {
        return IndexOf(o) != -1;
    }
    // 8. Метод для проверки наличия всех объектов из массива
    public bool ContainsAll(T[] a)
    {
        if (a == null)
            throw new ArgumentNullException(nameof(a));

        foreach (var item in a)
        {
            if (IndexOf(item) == -1)
                return false;
        }
        return true;
    }
    // 9. Метод для проверки, пуст ли массив
    public bool IsEmpty()
    {
        return size == 0;
    }
    // 10. Метод для удаления указанного объекта
    public bool Remove(object o)
    {
        int index = IndexOf(o);
        if (index != -1)
        {
            Remove(index); // Исправлено: было RemoveAt(index)
            return true;
        }
        return false;
    }
    // 11. Метод для удаления всех указанных объектов
    public void RemoveAll(T[] a)
    {
        if (a == null)
            throw new ArgumentNullException(nameof(a));

        foreach (var item in a)
        {
            int index;
            while ((index = IndexOf(item)) != -1)
            {
                Remove(index); // Исправлено: было RemoveAt(index)
            }
        }
    }
    // 12. Метод для оставления только указанных объектов
    public void RetainAll(T[] a)
    {
        if (a == null)
            throw new ArgumentNullException(nameof(a));

        // Создаем временный список для хранения элементов, которые нужно сохранить
        T[] tempArray = new T[size];
        int newSize = 0;

        for (int i = 0; i < size; i++)
        {
            bool found = false;
            foreach (var item in a)
            {
                if (EqualityComparer<T>.Default.Equals(elementData[i], item))
                {
                    found = true;
                    break;
                }
            }

            if (found)
            {
                tempArray[newSize++] = elementData[i];
            }
        }

        // Копируем результат обратно
        Array.Clear(elementData, 0, size);
        Array.Copy(tempArray, 0, elementData, 0, newSize);
        size = newSize;
    }
    // 13. Метод для получения размера массива
    public int Size()
    {
        return size;
    }
    // 14. Метод для возвращения массива объектов
    public object[] ToArray()
    {
        object[] result = new object[size];
        for (int i = 0; i < size; i++)
        {
            result[i] = elementData[i];
        }
        return result;
    }
    // 15. Метод для возвращения типизированного массива
    public T[] ToArray(T[] a)
    {
        if (a == null)
        {
            T[] result = new T[size];
            Array.Copy(elementData, 0, result, 0, size);
            return result;
        }

        if (a.Length < size)
        {
            T[] result = new T[size];
            Array.Copy(elementData, 0, result, 0, size);
            return result;
        }

        Array.Copy(elementData, 0, a, 0, size);
        if (a.Length > size)
        {
            a[size] = default(T);
        }
        return a;
    }
    // 16. Метод для добавления элемента по индексу
    public void Add(int index, T e)
    {
        if (index < 0 || index > size)
            throw new ArgumentOutOfRangeException(nameof(index), "Индекс вне диапазона");

        EnsureCapacity(size + 1);
        if (index < size)
        {
            Array.Copy(elementData, index, elementData, index + 1, size - index);
        }
        elementData[index] = e;
        size++;
    }
    // 17. Метод для добавления элементов по индексу
    public void AddAll(int index, T[] a)
    {
        if (index < 0 || index > size)
            throw new ArgumentOutOfRangeException(nameof(index), "Индекс вне диапазона");
        if (a == null)
            throw new ArgumentNullException(nameof(a));

        EnsureCapacity(size + a.Length);
        if (index < size)
        {
            Array.Copy(elementData, index, elementData, index + a.Length, size - index);
        }
        Array.Copy(a, 0, elementData, index, a.Length);
        size += a.Length;
    }
    // 18. Метод для получения элемента по индексу
    public T Get(int index)
    {
        if (index < 0 || index >= size)
            throw new ArgumentOutOfRangeException(nameof(index), "Индекс вне диапазона");

        return elementData[index];
    }
    // 19. Метод для поиска первого вхождения объекта
    public int IndexOf(object o)
    {
        if (o == null)
        {
            for (int i = 0; i < size; i++)
            {
                if (elementData[i] == null)
                    return i;
            }
        }
        else
        {
            for (int i = 0; i < size; i++)
            {
                if (o.Equals(elementData[i]))
                    return i;
            }
        }
        return -1;
    }
    // 20. Метод для поиска последнего вхождения объекта
    public int LastIndexOf(object o)
    {
        if (o == null)
        {
            for (int i = size - 1; i >= 0; i--)
            {
                if (elementData[i] == null)
                    return i;
            }
        }
        else
        {
            for (int i = size - 1; i >= 0; i--)
            {
                if (o.Equals(elementData[i]))
                    return i;
            }
        }
        return -1;
    }
    // 21. Метод для удаления и возвращения элемента по индексу
    public T Remove(int index)
    {
        if (index < 0 || index >= size)
            throw new ArgumentOutOfRangeException(nameof(index), "Индекс вне диапазона");

        T oldValue = elementData[index];
        int numMoved = size - index - 1;
        if (numMoved > 0)
        {
            Array.Copy(elementData, index + 1, elementData, index, numMoved);
        }
        elementData[--size] = default(T);
        return oldValue;
    }
    // 22. Метод для замены элемента по индексу
    public T Set(int index, T e)
    {
        if (index < 0 || index >= size)
            throw new ArgumentOutOfRangeException(nameof(index), "Индекс вне диапазона");

        T oldValue = elementData[index];
        elementData[index] = e;
        return oldValue;
    }
    // 23. Метод для получения подсписка
    public MyArrayList<T> SubList(int fromIndex, int toIndex)
    {
        if (fromIndex < 0)
            throw new ArgumentOutOfRangeException(nameof(fromIndex), "Индекс начала вне диапазона");
        if (toIndex > size)
            throw new ArgumentOutOfRangeException(nameof(toIndex), "Индекс конца вне диапазона");
        if (fromIndex > toIndex)
            throw new ArgumentException("Индекс начала больше индекса конца");

        MyArrayList<T> subList = new MyArrayList<T>(toIndex - fromIndex);
        for (int i = fromIndex; i < toIndex; i++)
        {
            subList.Add(elementData[i]);
        }
        return subList;
    }

    // Вспомогательный метод для обеспечения достаточной емкости
    private void EnsureCapacity(int minCapacity)
    {
        if (minCapacity > elementData.Length)
        {
            int newCapacity = elementData.Length * 3 / 2 + 1;
            if (newCapacity < minCapacity)
                newCapacity = minCapacity;

            T[] newArray = new T[newCapacity];
            Array.Copy(elementData, 0, newArray, 0, size);
            elementData = newArray;
        }
    }

    // Дополнительный метод для получения текущей емкости
    public int Capacity()
    {
        return elementData.Length;
    }

    // Переопределение ToString для удобного вывода
    public override string ToString()
    {
        if (size == 0)
            return "[]";

        string result = "[";
        for (int i = 0; i < size - 1; i++)
        {
            result += (elementData[i] == null ? "null" : elementData[i].ToString()) + ", ";
        }
        result += (elementData[size - 1] == null ? "null" : elementData[size - 1].ToString()) + "]";
        return result;
    }
}
// Пример использования
class Program
{
    static void Main()
    {
        Console.WriteLine("=== Тестирование MyArrayList ===");

        // Тест 1: Создание и базовые операции
        Console.WriteLine("\n1. Тест базовых операций:");
        var intList = new MyArrayList<int>();
        intList.Add(1);
        intList.Add(2);
        intList.Add(3);
        Console.WriteLine($"   Список: {intList}, размер: {intList.Size()}");

        // Тест 2: Добавление по индексу
        Console.WriteLine("\n2. Тест добавления по индексу:");
        intList.Add(1, 99);
        Console.WriteLine($"   После добавления 99 по индексу 1: {intList}");

        // Тест 3: Удаление
        Console.WriteLine("\n3. Тест удаления:");
        intList.Remove(2); // Удаление элемента со значением 2
        Console.WriteLine($"   После удаления элемента 2: {intList}");

        int removed = intList.Remove(1); // Удаление по индексу 1
        Console.WriteLine($"   Удален элемент {removed} по индексу 1: {intList}");

        // Тест 4: Создание из массива
        Console.WriteLine("\n4. Тест создания из массива:");
        string[] names = { "Анна", "Борис", "Виктор" };
        var stringList = new MyArrayList<string>(names);
        Console.WriteLine($"   Список строк: {stringList}");

        // Тест 5: Contains и IndexOf
        Console.WriteLine("\n5. Тест поиска:");
        Console.WriteLine($"   Содержит 'Борис': {stringList.Contains("Борис")}");
        Console.WriteLine($"   Индекс 'Виктор': {stringList.IndexOf("Виктор")}");
        Console.WriteLine($"   Содержит 'Олег': {stringList.Contains("Олег")}");

        // Тест 6: Set и Get
        Console.WriteLine("\n6. Тест замены и получения:");
        string oldName = stringList.Set(1, "Богдан");
        Console.WriteLine($"   Заменен '{oldName}' на '{stringList.Get(1)}' по индексу 1");
        Console.WriteLine($"   Обновленный список: {stringList}");

        // Тест 7: Добавление массива
        Console.WriteLine("\n7. Тест добавления массива:");
        string[] moreNames = { "Дарья", "Евгений" };
        stringList.AddAll(moreNames);
        Console.WriteLine($"   После добавления массива: {stringList}");

        // Тест 8: Подсписок
        Console.WriteLine("\n8. Тест подсписка:");
        var subList = stringList.SubList(1, 4);
        Console.WriteLine($"   Подсписок [1,4): {subList}");

        // Тест 9: Преобразование в массив
        Console.WriteLine("\n9. Тест преобразования в массив:");
        string[] array = stringList.ToArray(new string[0]);
        Console.WriteLine($"   Массив: [{string.Join(", ", array)}]");

        // Тест 10: RetainAll
        Console.WriteLine("\n10. Тест RetainAll:");
        string[] retainArray = { "Богдан", "Дарья" };
        stringList.RetainAll(retainArray);
        Console.WriteLine($"   После RetainAll({string.Join(", ", retainArray)}): {stringList}");

        // Тест 11: ContainsAll
        Console.WriteLine("\n11. Тест ContainsAll:");
        string[] checkArray = { "Богдан", "Дарья" };
        Console.WriteLine($"   Содержит все {string.Join(", ", checkArray)}: {stringList.ContainsAll(checkArray)}");

        // Тест 12: Clear и IsEmpty
        Console.WriteLine("\n12. Тест очистки:");
        stringList.Clear();
        Console.WriteLine($"   После Clear: {stringList}, пуст: {stringList.IsEmpty()}");

        // Тест 13: С null значениями
        Console.WriteLine("\n13. Тест с null значениями:");
        var nullableList = new MyArrayList<string>();
        nullableList.Add("А");
        nullableList.Add(null);
        nullableList.Add("Б");
        nullableList.Add(null);
        nullableList.Add("В");
        Console.WriteLine($"   Список с null: {nullableList}");
        Console.WriteLine($"   Индекс первого null: {nullableList.IndexOf(null)}");
        Console.WriteLine($"   Индекс последнего null: {nullableList.LastIndexOf(null)}");

        // Тест 14: Емкость
        Console.WriteLine("\n14. Тест емкости:");
        var capacityList = new MyArrayList<int>(5);
        Console.WriteLine($"   Начальная емкость: {capacityList.Capacity()}");
        for (int i = 0; i < 20; i++) capacityList.Add(i);
        Console.WriteLine($"   После добавления 20 элементов: размер={capacityList.Size()}, емкость={capacityList.Capacity()}");
    }
}