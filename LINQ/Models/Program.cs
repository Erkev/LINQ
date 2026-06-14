using System.Reflection.PortableExecutable;

class Program
{
    static List<Book> books = new List<Book>();
    static List<Reader> readers = new List<Reader>();
    static List<Rental> rentals = new List<Rental>();

    static void Main()
    {
        GenerateData();

        Console.WriteLine(" Уровень 1 ");

        var romance = books.Where(b => b.Genre == "Роман").ToList();
        Console.WriteLine("1. Книги жанра Роман:");
        foreach (var b in romance) Console.WriteLine($"   {b.Title}");

        var after1950 = books.Where(b => b.Year > 1950).Select(b => new { b.Title, b.Author }).ToList();
        Console.WriteLine("\n2. Книги после 1950:");
        foreach (var b in after1950) Console.WriteLine($"   {b.Title} - {b.Author}");

        var top3 = books.OrderByDescending(b => b.Price).Take(3).ToList();
        Console.WriteLine("\n3. Топ-3 самых дорогих:");
        foreach (var b in top3) Console.WriteLine($"   {b.Title} - {b.Price} руб.");

        var oldReaders = readers.Where(r => r.Age > 30).Select(r => r.Name).ToList();
        Console.WriteLine("\n4. Читатели старше 30:");
        foreach (var r in oldReaders) Console.WriteLine($"   {r}");


        Console.WriteLine("\n Уровень 2 ");

        Console.WriteLine($"1. Всего книг: {books.Count()}");

        var avgPrice = books.GroupBy(b => b.Genre).Select(g => new { Genre = g.Key, Avg = g.Average(b => b.Price) });
        Console.WriteLine("2. Средняя цена по жанрам:");
        foreach (var g in avgPrice) Console.WriteLine($"   {g.Genre}: {g.Avg:F2}");

        var booksByAuthor = books.GroupBy(b => b.Author).Select(g => new { Author = g.Key, Count = g.Count() });
        Console.WriteLine("3. Книг по авторам:");
        foreach (var a in booksByAuthor) Console.WriteLine($"   {a.Author}: {a.Count}");

        var oldest = books.OrderBy(b => b.Year).First();
        Console.WriteLine($"4. Самая старая книга: {oldest.Title} ({oldest.Year})");

        var readerBooksCount = rentals.GroupBy(r => r.ReaderId).Select(g => new { ReaderId = g.Key, Count = g.Count() });
        Console.WriteLine("5. Книг по читателям:");
        foreach (var r in readerBooksCount)
        {
            var reader = readers.First(x => x.Id == r.ReaderId);
            Console.WriteLine($"   {reader.Name}: {r.Count}");
        }

        var unreturned = rentals.Where(r => r.ReturnDate == null).Join(books, r => r.BookId, b => b.Id, (r, b) => b.Price).Sum();
        Console.WriteLine($"6. Стоимость невозвращённых: {unreturned} руб.");


        Console.WriteLine("\n Уровень 3 ");

        var allRentals = rentals.Join(books, r => r.BookId, b => b.Id, (r, b) => new { b.Title, r.ReaderId, r.RentDate })
                                .Join(readers, x => x.ReaderId, rd => rd.Id, (x, rd) => new { x.Title, rd.Name, x.RentDate });

        Console.WriteLine("1. Все выдачи:");
        foreach (var r in allRentals)
            Console.WriteLine($"   {r.Title} - {r.Name} - {r.RentDate:d}");

        var Warhammer = rentals.Where(r => r.BookId == books.First(b => b.Title == "Warhammer 40000").Id)
                                   .Select(r => readers.First(rd => rd.Id == r.ReaderId).Name)
                                   .Distinct();

        Console.WriteLine("\n2. Читатели книги 'Warhammer 40000':");
        foreach (var r in Warhammer)
            Console.WriteLine($"   {r}");

        var rentedBookIds = rentals.Select(r => r.BookId).Distinct();
        var neverRented = books.Where(b => !rentedBookIds.Contains(b.Id)).Select(b => b.Title);

        Console.WriteLine("\n4. Книги, которые не брали:");
        foreach (var b in neverRented)
            Console.WriteLine($"   {b}");


        Console.WriteLine("\n Уровень 4 ");

        Console.WriteLine($"11. Есть книги дороже 1000 руб? {books.Any(b => b.Price > 1000)}");

        var dystopian = books.Where(b => b.Genre == "Антиутопия").ToList();
        bool allExpensive = dystopian.Any() && dystopian.All(b => b.Price > 300);
        Console.WriteLine($"12. Все антиутопии дороже 300 руб? {allExpensive}");

        var genres = books.Select(b => b.Genre).Distinct();
        Console.WriteLine("13. Жанры:");
        foreach (var g in genres) Console.WriteLine($"   {g}");

        var page2 = books.OrderBy(b => b.Id).Skip(5).Take(5);
        Console.WriteLine("14. Вторая страница:");
        foreach (var b in page2) Console.WriteLine($"   {b.Title}");

        var topReader = rentals.GroupBy(r => r.ReaderId)
                              .OrderByDescending(g => g.Count())
                              .First();
        var bestReader = readers.First(r => r.Id == topReader.Key);
        Console.WriteLine($"15. Лучший читатель: {bestReader.Name} ({topReader.Count()} книг)");
    }

    static void GenerateData()
    {
        books = new List<Book>
        {
            new Book { Id = 1, Title = "Война и мир", Author = "Толстой", Year = 1869, Genre = "Роман", Price = 450 },
            new Book { Id = 2, Title = "Warhammer 40000", Author = "Хатюшин", Year = 2004, Genre = "Фэнтези", Price = 320 },
            new Book { Id = 4, Title = "Гарри Поттер", Author = "Роулинг", Year = 1997, Genre = "Фэнтези", Price = 890 },
            new Book { Id = 7, Title = "Игра престолов", Author = "Мартин", Year = 1996, Genre = "Фэнтези", Price = 1200 }
        };

        readers = new List<Reader>
        {
            new Reader { Id = 1, Name = "Иван", Age = 25, Email = "ivan@mail.ru" },
            new Reader { Id = 2, Name = "Мария", Age = 32, Email = "maria@mail.ru" },
            new Reader { Id = 3, Name = "Алексей", Age = 45, Email = "alex@mail.ru" }
        };

        rentals = new List<Rental>
        {
            new Rental { BookId = 2, ReaderId = 2, RentDate = DateTime.Now.AddDays(-10), ReturnDate = null },
            new Rental { BookId = 1, ReaderId = 1, RentDate = DateTime.Now.AddDays(-20), ReturnDate = DateTime.Now.AddDays(-15) },
            new Rental { BookId = 4, ReaderId = 3, RentDate = DateTime.Now.AddDays(-5), ReturnDate = null },
            new Rental { BookId = 5, ReaderId = 2, RentDate = DateTime.Now.AddDays(-8), ReturnDate = DateTime.Now.AddDays(-3) }
        };
    }
}