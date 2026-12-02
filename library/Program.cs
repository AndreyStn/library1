using System.Text;

class Progrram
{
    static List<string> titles = new List<string>();
    static List<string> authors = new List<string>();
    static List<string> years = new List<string>();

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
            Console.WriteLine("3. Излизане");
            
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
        string year = Console.ReadLine();
        titles.Add(title);
        authors.Add(author);
        years.Add(year);
        Console.WriteLine("Книгата е добавена успешно!");
    }
    static void ViewBooks()
    {
        if(titles.Count == 0)
        {
            Console.WriteLine("Няма налични книги");
        }
        else
        {
            Console.WriteLine("Списъка с книги");
            for(int i =0; i< titles.Count(); i++)
            {
                               Console.WriteLine($"Заглавие: {titles[i]}, Автор: {authors[i]}, Година на издаване: {years[i]}");
            }
        }
    }
}