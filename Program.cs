//// task 1

//using System;

//namespace Top_level_statements
//{
//    internal class Program
//    {
//        static void Main()
//        {
//            Console.WriteLine("Заповнений квадрат:");
//            DrawSquare(5, '*', true);

//            Console.WriteLine("\nПорожній квадрат:");
//            DrawSquare(5, '#', false);


//            Console.ReadLine();
//        }

//        static void DrawSquare(int length, char symbol, bool filled)
//        {
//            if (length <= 0) return;

//            if (filled)
//            {
//                for (int i = 0; i < length; i++)
//                {
//                    Console.WriteLine(new string(symbol, length));
//                }
//            }
//            else
//            {
//                Console.WriteLine(new string(symbol, length));

//                for (int i = 0; i < length - 2; i++)
//                {
//                    string spaces = new string(' ', length - 2);
//                    Console.WriteLine(symbol + spaces + symbol);
//                }

//                if (length > 1)
//                {
//                    Console.WriteLine(new string(symbol, length));
//                }
//            }
//        }
//    }
//}


//// Task 2

//using System;

//namespace WebsiteApp
//{
//    class Website
//    {
//        // Приватні поля класу
//        private string _name;
//        private string _url;
//        private string _description;
//        private string _ip;

//        // Властивості для доступу до окремих полів (Getters/Setters)
//        public string Name
//        {
//            get { return _name; }
//            set { _name = value; }
//        }

//        public string Url
//        {
//            get { return _url; }
//            set { _url = value; }
//        }

//        public string Description
//        {
//            get { return _description; }
//            set { _description = value; }
//        }

//        public string IpAddress
//        {
//            get { return _ip; }
//            set { _ip = value; }
//        }

//        // Метод для введення даних через консоль
//        public void InputData()
//        {
//            Console.WriteLine("--- Введення даних про сайт ---");
//            Console.Write("Введіть назву сайту: ");
//            _name = Console.ReadLine();

//            Console.Write("Введіть URL-шлях сайту: ");
//            _url = Console.ReadLine();

//            Console.Write("Введіть опис сайту: ");
//            _description = Console.ReadLine();

//            Console.Write("Введіть IP-адресу сайту: ");
//            _ip = Console.ReadLine();
//            Console.WriteLine("Дані збережено.\n");
//        }

//        // Метод для виведення всіх даних про сайт
//        public void DisplayData()
//        {
//            Console.WriteLine("--- Інформація про сайт ---");
//            Console.WriteLine($"Назва:       {_name}");
//            Console.WriteLine($"URL:         {_url}");
//            Console.WriteLine($"Опис:        {_description}");
//            Console.WriteLine($"IP-адреса:   {_ip}");
//            Console.WriteLine("---------------------------\n");
//        }
//    }

//    class Program
//    {
//        static void Main(string[] args)
//        {
//            // Створюємо екземпляр класу
//            Website mySite = new Website();

//            // Використовуємо метод для введення даних
//            mySite.InputData();

//            // Використовуємо метод для виведення даних
//            mySite.DisplayData();

//            // Приклад доступу до окремих полів через властивості
//            Console.WriteLine("Зміна назви через властивість...");
//            mySite.Name = "Нова назва сайту";

//            Console.WriteLine($"Оновлена назва: {mySite.Name}");

//            // Затримуємо консоль
//            Console.WriteLine("\nНатисніть будь-яку клавішу для виходу...");
//            Console.ReadKey();
//        }
//    }
//}