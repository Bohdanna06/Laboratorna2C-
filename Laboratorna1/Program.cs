using System;

class Program
{
    static void Main()
    {


        Magazine magazine = new Magazine(
            "Science",
            Frequency.Monthly,
            new DateTime(2026, 1, 3),
            1000
        );

        Article a1 = new Article(
     new Person("Ivan", "Petrenko", new DateTime(1990, 1, 1)),
     "AI future",
     4.5
 );

        Article a2 = new Article(
    new Person("Anna", "Koval", new DateTime(1985, 5, 10)),
    "Quantum computers",
    4.8
);


        magazine.AddArticles(a1, a2);

        magazine.AddEditors(
       new Person("Editor", "One", DateTime.Now)
   );

        Console.WriteLine(magazine);


        DateTime dt = DateTime.Now;

        Edition e1 = new Edition("Test", dt, 100);
        Edition e2 = new Edition("Test", dt, 100);

        Console.WriteLine("Reference equals: " + (e1 == e2));
        Console.WriteLine("Objects equal: " + e1.Equals(e2));
        Console.WriteLine("Hash1: " + e1.GetHashCode());
        Console.WriteLine("Hash2: " + e2.GetHashCode());

        try
        {
            Edition bad = new Edition("Bad", DateTime.Now, -5);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }

       
        Magazine copy = (Magazine)magazine.DeepCopy();

        magazine.Name = "Changed";

        Console.WriteLine("\nOriginal:");
        Console.WriteLine(magazine);

        Console.WriteLine("\nCopy:");
        Console.WriteLine(copy);


        foreach (Article a in magazine.GetArticlesByRating(4.5))
            Console.WriteLine(a);

        foreach (Article a in magazine.GetArticlesByTitle("AI"))
            Console.WriteLine(a);
    }


}