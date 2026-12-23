
using System;

// Q01: Enum Declaration
enum Genre
{
    Fiction,
    NonFiction,
    Science
}

class Book
{
    // Q01: Private Field
    private string password = "secret";

    // Q02: Internal Field
    internal int copiesInStock = 5;

    // Q03: Public Field
    public string Title;

    // Q04: Genre Property
    public Genre BookGenre { get; set; }
}

class Program
{
    static void Main()
    {
        Book book = new Book();

        // Q01: Private Field
        Console.WriteLine("Q01:");

        // Cannot access password because it is private.
        // Console.WriteLine(book.password);


        // Q02: Internal Field
        Console.WriteLine("\nQ02:");
        Console.WriteLine(book.copiesInStock);


        // Q03: Public Field
        Console.WriteLine("\nQ03:");
        book.Title = "Clean Code";
        Console.WriteLine(book.Title);


        // Q04: Assign and Print Genre
        Console.WriteLine("\nQ04:");
        book.BookGenre = Genre.Science;
        Console.WriteLine(book.BookGenre);


        // Q05: Convert Enum to int
        Console.WriteLine("\nQ05:");
        Console.WriteLine((int)Genre.Fiction);
        Console.WriteLine((int)Genre.NonFiction);
        Console.WriteLine((int)Genre.Science);


        // Q06: Convert int to Enum
        Console.WriteLine("\nQ06:");
        int genreNumber = 1;

        Genre selectedGenre = (Genre)genreNumber;

        Console.WriteLine(selectedGenre);


        // Q07: Convert Enum to string
        Console.WriteLine("\nQ07:");
        Genre genre = Genre.Fiction;

        string genreName = genre.ToString();

        Console.WriteLine(genreName);


        // Q08: Convert string to Enum using Enum.Parse
        Console.WriteLine("\nQ08:");
        string genreText = "Science";

        Genre parsedGenre = (Genre)Enum.Parse(typeof(Genre), genreText);

        Console.WriteLine(parsedGenre);


        // Q09: Convert string to Enum using Enum.TryParse
        Console.WriteLine("\nQ09:");
        string invalidGenreText = "Mystery";

        Genre result;

        bool isValid = Enum.TryParse(invalidGenreText, out result);

        if (isValid)
        {
            Console.WriteLine(result);
        }
        else
        {
            Console.WriteLine("Unknown genre");
        }
    }
}
