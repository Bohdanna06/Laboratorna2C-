
class Program
{
    static void Main()
{
        //MagazineCollection c2 = new("Collection 2");
        //Listener l1 = new();
        Magazine m = new Magazine();

        // вводимо з консолі
        if (!m.AddFromConsole())
        {
            Console.WriteLine("Add failed!");
        }

        // зберігаємо
        m.Save("test.dat");

        // створюємо новий
        Magazine m2 = new Magazine();

        // завантажуємо
        m2.Load("test.dat");

        Console.WriteLine("Loaded object:");
        Console.WriteLine(m2);


        Console.WriteLine("Before Save:");
        Console.WriteLine(m);




        //MagazineCollection c1 = new("Collection 1");
        //MagazineCollection c2 = new("Collection 2");

        //Listener l1 = new();
        //Listener l2 = new();

        //// підписки
        //c1.MagazineAdded += l1.HandleEvent;
        //c1.MagazineReplaced += l1.HandleEvent;

        //c1.MagazineAdded += l2.HandleEvent;
        //c1.MagazineReplaced += l2.HandleEvent;

        //c2.MagazineAdded += l2.HandleEvent;
        //c2.MagazineReplaced += l2.HandleEvent;

        //// зміни
        //c1.AddDefaults();

        //c1.AddMagazines(
        //    new Magazine("A", Frequency.Monthly, DateTime.Now, 100)
        //);

        //c1.Replace(0, new Magazine("Replaced", Frequency.Yearly, DateTime.Now, 999));

        //// другий спосіб заміни (індексатор)
        //c1[1] = new Magazine("IndexReplace", Frequency.Monthly, DateTime.Now, 111);

        //c2.AddDefaults();
            //new Magazine("A", Frequency.Monthly, DateTime.Now, 100)
        //// ВИВІД
        //Console.WriteLine("Listener 1:");
        //Console.WriteLine(l1);
        // підписки
        //Console.WriteLine("\nListener 2:");
        //Console.WriteLine(l2);
        // другий спосіб заміни (індексатор)
        //c1.MagazineReplaced += l2.HandleEvent;





        //    collection.AddDefaults();

        //collection.AddMagazines(
        //    new Magazine("A", Frequency.Monthly, DateTime.Now, 100),
        //    new Magazine("B", Frequency.Weekly, DateTime.Now, 200)
        //);

        //Console.WriteLine("ORIGINAL");
        //Console.WriteLine(collection);

        //collection.SortByName();
        //Console.WriteLine("\nSORT BY NAME");
        //Console.WriteLine(collection);

        //collection.SortByDate();
        //Console.WriteLine("\nSORT BY DATE");
        //Console.WriteLine(collection);

        //collection.SortByCirculation();
        //Console.WriteLine("\nSORT BY CIRCULATION");
        //Console.WriteLine(collection);
    //collection.SortByDate();
        //Console.WriteLine("\nMAX RATING: " + collection.MaxRating);
    //Console.WriteLine(collection);
        //Console.WriteLine("\nMONTHLY:");
        //foreach (var m in collection.MonthlyMagazines)
        //    Console.WriteLine(m.Name);
    //Console.WriteLine(collection);
        //Console.WriteLine("\nRATING GROUP:");
        //foreach (var m in collection.RatingGroup(0))
        //    Console.WriteLine(m.Name);
    //Console.WriteLine("\nMONTHLY:");
    //foreach (var m in collection.MonthlyMagazines)
    //    Console.WriteLine(m.Name);
    //Console.WriteLine("\nSORT BY NAME");
    //Console.WriteLine("\nRATING GROUP:");
    //foreach (var m in collection.RatingGroup(0))
    //    Console.WriteLine(m.Name);
    //Console.WriteLine("\nSORT BY DATE");
    //Console.WriteLine(collection);

    //collection.SortByCirculation();
    //Console.WriteLine("\nSORT BY CIRCULATION");
    //Console.WriteLine(collection);

    //Console.WriteLine("\nMAX RATING: " + collection.MaxRating);

    //Console.WriteLine("\nMONTHLY:");
    //foreach (var m in collection.MonthlyMagazines)
    //    Console.WriteLine(m.Name);

    //Console.WriteLine("\nRATING GROUP:");
    //foreach (var m in collection.RatingGroup(0))
    //    Console.WriteLine(m.Name);

        //    int n;

        //while (true)
        //{
        //    Console.Write("Enter amoun of elements: ");
        //    if (int.TryParse(Console.ReadLine(), out n) && n > 0)
        //        break;

        //    Console.WriteLine("Error enter number which> 0");
        //}

        //TestCollections test = new TestCollections(n);
        //test.TestSearch();

        Console.ReadLine();
}


}