
class Program
{
    static void Main()
{
    MagazineCollection collection = new();

    collection.AddDefaults();

    collection.AddMagazines(
        new Magazine("A", Frequency.Monthly, DateTime.Now, 100),
        new Magazine("B", Frequency.Weekly, DateTime.Now, 200)
    );

    Console.WriteLine("ORIGINAL");
    Console.WriteLine(collection);

    collection.SortByName();
    Console.WriteLine("\nSORT BY NAME");
    Console.WriteLine(collection);

    collection.SortByDate();
    Console.WriteLine("\nSORT BY DATE");
    Console.WriteLine(collection);

    collection.SortByCirculation();
    Console.WriteLine("\nSORT BY CIRCULATION");
    Console.WriteLine(collection);

    Console.WriteLine("\nMAX RATING: " + collection.MaxRating);

    Console.WriteLine("\nMONTHLY:");
    foreach (var m in collection.MonthlyMagazines)
        Console.WriteLine(m.Name);

    Console.WriteLine("\nRATING GROUP:");
    foreach (var m in collection.RatingGroup(0))
        Console.WriteLine(m.Name);

    int n;

    while (true)
    {
        Console.Write("Enter amoun of elements: ");
        if (int.TryParse(Console.ReadLine(), out n) && n > 0)
            break;

        Console.WriteLine("Error enter number which> 0");
    }

    TestCollections test = new TestCollections(n);
    test.TestSearch();

    Console.ReadLine();
}
}