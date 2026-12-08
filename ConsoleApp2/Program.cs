using System;
using System.Xml.Linq;
using static System.Net.Mime.MediaTypeNames;
//Вариант 1
//•  Создайте класс Phone, который содержит переменные number, model и weight. 
//•  Создайте три экземпляра этого класса.  
//•  Выведите на консоль значения их переменных.  
//•  Добавить в класс Phone методы: receiveCall, имеет один параметр – имя звонящего. Выводит на консоль сообщение “Звонит {name}”. Метод getNumber – возвращает номер телефона. Вызвать эти методы для каждого из объектов. 
//•  Добавить конструктор в класс Phone, который принимает на вход три параметра для инициализации переменных класса - number, model и weight.  
//•  Создать метод sendMessage с аргументами переменной длины. Данный метод принимает на вход номера телефонов, которым будет отправлено сообщение. Метод выводит на консоль номера этих телефонов.

namespace ConsoleApp1
{
    internal static class Program
    {
        /// <summary>
        /// Главная точка входа для приложения.
        /// </summary>
        [STAThread]
        static void Main()
        {
            //Вариант 1
            //Создайте класс Phone
            Phone Phone1 = new Phone();

            Console.WriteLine($"Phone1: Number: {Phone1.Number}"); 
            Console.WriteLine($"Phone1  Model: {Phone1.Model}");
            Console.WriteLine($"Phone1: Weight: {Phone1.Weight}");
            Console.WriteLine($"Phone1: getNumber: {Phone1.getNumber()}");
            Console.WriteLine();

            Phone Phone2 = new Phone("+7914999111", "Xiomi", 30 );

            Console.WriteLine($"Phone2: Number: {Phone2.Number}");
            Console.WriteLine($"Phone2  Model: {Phone2.Model}");
            Console.WriteLine($"Phone2: Weight: {Phone2.Weight}");
            Console.WriteLine($"Phone2: getNumber: {Phone2.getNumber()}");
            Console.WriteLine();

            Phone2.sendMessage("111", "222");

            //Вариант 2. Создать класс Person
            Person Person1 = new Person();
            Person Person2 = new Person("Петров", 30);
            Person1.talk("111");
            Person1.talk("222 ");


            //Вариант 3
            //Создать класс "Матрица".
            // Создание матриц
            Matrix A = new Matrix(2, 2);
            A[0, 0] = 1; A[0, 1] = 2;
            A[1, 0] = 3; A[1, 1] = 4;

            Matrix B = new Matrix(2, 2);
            B[0, 0] = 5; B[0, 1] = 6;
            B[1, 0] = 7; B[1, 1] = 8;

            Console.WriteLine("Матрица A:");
            A.Print();

            Console.WriteLine("\nМатрица B:");
            B.Print();

            // Сложение
            Console.WriteLine("\nA + B:");
            Matrix C = A.Add(B);
            C.Print();

            // Умножение на число
            Console.WriteLine("\nA * 2.5:");
            Matrix D = A.MultiplyByNumber(2.5);
            D.Print();



        }
    }

    public class Phone
    {
        private string number;
        private string model;
        private int weight;
        public string Number
        {
            get => number;
            set => number = value;
        }
        public string Model
        {
            get => model;
            set => model = value;
        }
        public int Weight
        {
            get => weight;
            set => weight = value;
        }

        public Phone()
        {
            number = "+7914999888";
            model = "iPhone";
            weight = 20;
        }
        public Phone(string number, string model, int weight)
        {
            this.number = number;
            this.model = model;
            this.weight = weight;
        }

        public void receiveCall(string name)
        {
            Console.WriteLine($"Звонит {name}");
        }
        public string getNumber()
        {
            return number;
        }
        public void sendMessage(params string[] nums)
        {
            int i = 0;
            foreach (string n in nums)
            {
                i += 1;
                Console.WriteLine($"{i} тел. {n}");
            }
            
        }
    }

//Вариант 2
//Создать класс Person, который содержит

    public class Person
    {
        private string fullName;
        private int age;
        public string FullName
        {
            get => fullName;
            set => fullName = value;
        }
        public int Age
        {
            get => age;
            set => age = value;
        }

        public Person()
        {
            fullName = "Иванов";
            age = 20;
        }
        public Person(string fullName, int age)
        {
            this.fullName = fullName;
            this.age = age;
        }

        public void move(string s)
        {
            
        }
        public void talk(string s)
        {
            Console.WriteLine($"{fullName} говорит {s}");
        }
        
    }
}
