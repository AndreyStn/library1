using System.Text;

class Progrram
{
    static List<string> titles = new List<string>();
    static List<string> authors = new List<string>();
    static List<int> years = new List<int>();

    static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;
        Console.InputEncoding = Encoding.Unicode;
        while (true)
        {
                       Console.WriteLine("Library Management System");
            Console.WriteLine("Избери: ");
            Console.WriteLine("1. Добави книга");
            Console.WriteLine("2. Виж книга");
            Console.WriteLine("3. Изтриване на книга");
            Console.WriteLine("4. Търсене на книга");
            Console.WriteLine("5. Излизане");
            
            string choice = Console.ReadLine();
            switch(choice)
            {
                case "1":
                    AddBook();
                    break;
                case "2":
                    ViewBooks();
                    break;
                case "3":
                    RemoveBook();
                    break;
                case "4":
                    FindBook();
                    break;
                case "5":
                    Console.WriteLine("Излизане от програмата...");
                    return;
                default:
                    Console.WriteLine("Невалиден опит");
                    break;
            }
        }
    }
    static void AddBook()
    {
        Console.Write("Въведи заглавие: ");
        string title = Console.ReadLine();
        Console.Write("Въведи автор: ");
        string author = Console.ReadLine();
        Console.Write("Въведи година на издаване: ");
        int year = int.Parse(Console.ReadLine());
        if (year < 2026)
        {
            titles.Add(title);
            authors.Add(author);
            years.Add(year);
            Console.WriteLine("Книгата е добавена успешно!");
        }
        else
        {
            Console.WriteLine("Годината на издаване трябва да е по-малка от 2026");
        }
    }

    static void ViewBooks()
    {
        if (titles.Count == 0)
        {
            Console.WriteLine("Няма налични книги");
        }
        else
        {
            Console.WriteLine("Списъка с книги");
            for (int i = 0; i < titles.Count; i++)
            {
                Console.Write($": {i + 1}: ");
                Console.WriteLine($"Заглавие: {titles[i]}, Автор: {authors[i]}, Година на издаване: {years[i]}");
            }
        }
    }
    static void RemoveBook()
    {
        Console.Write("Въведи заглавие на книгата за изтриване: ");
        int nomerkniga = int.Parse(Console.ReadLine());

        if (nomerkniga < 1 || nomerkniga > titles.Count)
        {
            Console.WriteLine("Невалиден номер на книга");
            return;
        }
        else;
        {
            titles.RemoveAt(nomerkniga - 1);
            authors.RemoveAt(nomerkniga - 1);
            years.RemoveAt(nomerkniga - 1);
            Console.WriteLine("Книгата е изтрита успешно!");
        }
    }
    static void FindBook()
    { 

    }
}