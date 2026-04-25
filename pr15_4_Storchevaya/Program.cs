using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pr15_4_Storchevaya
{
    public class MyArray
    {
        private ArrayList list = new ArrayList();
        public MyArray(int size)
        {
            for (int i = 0; i < size; i++)
                list.Add(0);
        }

        //элемент по индексу
        public int Get(int index)
        {
            if (index < 0 || index >= list.Count)
            {
                Console.WriteLine("Ошибка! Индекс за границами массива.");
                return -1;
            }
            return (int)list[index];
        }

        //установка элемент
        public void Set(int index, int value)
        {
            if (index < 0 || index >= list.Count)
            {
                Console.WriteLine("Ошибка! Индекс за границами массива.");
                return;
            }
            list[index] = value;
        }

        //размер массива
        public int Size
        {
            get { return list.Count; }
        }

        //сложение массивов
        public MyArray Add(MyArray other)
        {
            int size = Math.Min(this.Size, other.Size);
            MyArray result = new MyArray(size);

            for (int i = 0; i < size; i++)
                result.Set(i, this.Get(i) + other.Get(i));

            return result;
        }

        //вычитание массивов
        public MyArray Sub(MyArray other)
        {
            int size = Math.Min(this.Size, other.Size);
            MyArray result = new MyArray(size);

            for (int i = 0; i < size; i++)
                result.Set(i, this.Get(i) - other.Get(i));

            return result;
        }

        //умножение на число
        public void Mult(int number)
        {
            for (int i = 0; i < list.Count; i++)
                list[i] = (int)list[i] * number;
        }

        //показ элемента
        public void PrintOne(int index)
        {
            if (index < 0 || index >= list.Count)
            {
                Console.WriteLine("Ошибка! Неверный индекс.");
                return;
            }
            Console.WriteLine("Элемент [" + index + "] = " + list[index]);
        }

        //вывод всего массива
        public void PrintAll()
        {
            for (int i = 0; i < list.Count; i++)
                Console.Write(list[i] + " ");
            Console.WriteLine();
        }

        //из файла
        public void Load(string path)
        {
            list.Clear();
            string text = System.IO.File.ReadAllText(path);
            string[] numbers = text.Split(' ');

            foreach (string n in numbers)
            {
                int value;
                if (int.TryParse(n, out value))
                    list.Add(value);
            }
        }

        //в файл
        public void Save(string path)
        {
            string text = "";
            for (int i = 0; i < list.Count; i++)
            {
                text += list[i];
                if (i < list.Count - 1)
                    text += " ";
            }
            System.IO.File.WriteAllText(path, text);
        }
    }
    class Program
    {
        static MyArray arr1 = null;
        static MyArray arr2 = null;

        static void Main(string[] args)
        {
            bool run = true;

            while (run)
            {
                Console.Clear();
                Console.WriteLine("=== МЕНЮ ===");
                Console.WriteLine("1. Создать массив");
                Console.WriteLine("2. Загрузить из файла");
                Console.WriteLine("3. Показать массив");
                Console.WriteLine("4. Показать элемент");
                Console.WriteLine("5. Изменить элемент");
                Console.WriteLine("6. Умножить на число");
                Console.WriteLine("7. Сложить 2 массива");
                Console.WriteLine("8. Вычесть 2 массива");
                Console.WriteLine("9. Сохранить в файл");
                Console.WriteLine("0. Выход");
                Console.Write("Выбор: ");
                string choice = Console.ReadLine();
                Console.WriteLine();
                if (choice == "1")
                {
                    Console.Write("Размер: ");
                    int size = int.Parse(Console.ReadLine());
                    arr1 = new MyArray(size);
                    Console.Write("Элементы через пробел: ");
                    string[] parts = Console.ReadLine().Split(' ');
                    for (int i = 0; i < size && i < parts.Length; i++)
                        arr1.Set(i, int.Parse(parts[i]));
                    Console.WriteLine("Готово!");
                }
                else if (choice == "2")
                {
                    Console.Write("Имя файла: ");
                    string path = Console.ReadLine();
                    arr1 = new MyArray(0);
                    arr1.Load(path);
                    arr1.PrintAll();
                }
                else if (choice == "3")
                {
                    if (arr1 != null)
                        arr1.PrintAll();
                    else
                        Console.WriteLine("Массив не создан!");
                }
                else if (choice == "4")
                {
                    if (arr1 != null)
                    {
                        Console.Write("Индекс: ");
                        int index = int.Parse(Console.ReadLine());
                        arr1.PrintOne(index);
                    }
                    else
                        Console.WriteLine("Массив не создан!");
                }
                else if (choice == "5")
                {
                    if (arr1 != null)
                    {
                        Console.Write("Индекс: ");
                        int index = int.Parse(Console.ReadLine());
                        Console.Write("Значение: ");
                        int value = int.Parse(Console.ReadLine());
                        arr1.Set(index, value);
                        Console.WriteLine("Готово!");
                    }
                    else
                        Console.WriteLine("Массив не создан!");
                }
                else if (choice == "6")
                {
                    if (arr1 != null)
                    {
                        Console.Write("Число: ");
                        int num = int.Parse(Console.ReadLine());
                        arr1.Mult(num);
                        arr1.PrintAll();
                    }
                    else
                        Console.WriteLine("Массив не создан!");
                }
                else if (choice == "7")
                {
                    Console.Write("Файл второго массива: ");
                    string path = Console.ReadLine();
                    arr2 = new MyArray(0);
                    arr2.Load(path);

                    Console.Write("Массив 1: ");
                    arr1.PrintAll();
                    Console.Write("Массив 2: ");
                    arr2.PrintAll();

                    MyArray sum = arr1.Add(arr2);
                    Console.Write("Сумма: ");
                    sum.PrintAll();
                }
                else if (choice == "8")
                {
                    Console.Write("Файл второго массива: ");
                    string path = Console.ReadLine();
                    arr2 = new MyArray(0);
                    arr2.Load(path);

                    Console.Write("Массив 1: ");
                    arr1.PrintAll();
                    Console.Write("Массив 2: ");
                    arr2.PrintAll();

                    MyArray diff = arr1.Sub(arr2);
                    Console.Write("Разность: ");
                    diff.PrintAll();
                }
                else if (choice == "9")
                {
                    if (arr1 != null)
                    {
                        Console.Write("Имя файла: ");
                        string path = Console.ReadLine();
                        arr1.Save(path);
                        Console.WriteLine("Сохранено!");
                    }
                    else
                        Console.WriteLine("Массив не создан!");
                }
                else if (choice == "0")
                {
                    run = false;
                }

                if (run)
                {
                    Console.WriteLine("\nНажмите Enter...");
                    Console.ReadLine();
                }
            }
        }
    }
}