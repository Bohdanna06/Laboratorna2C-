using System.Diagnostics;
using System.Collections.Immutable;
class TestCollections
{
    private List<Edition> list1 = new();
    private List<string> list2 = new();
    private Dictionary<Edition, Magazine> dict1 = new();
    private Dictionary<string, Magazine> dict2 = new();

    private ImmutableList<Edition> imList = ImmutableList<Edition>.Empty ;
    private ImmutableDictionary<Edition, Magazine> imDict = ImmutableDictionary<Edition, Magazine>.Empty;
    private SortedList<Edition,Magazine> sortedList = new();
    private SortedDictionary<Edition,Magazine> sortedDict= new();

    public TestCollections(int n)
    {
        for (int i = 0; i < n; i++)
        {
            var magazine = Generate(i);

            list1.Add(magazine);
            list2.Add(magazine.Name);

            dict1.Add(magazine, magazine);
            dict2.Add(magazine.Name, magazine);

            //imList = imList.Add(magazine);
            imDict = imDict.Add(magazine,magazine);

            sortedList.Add(magazine, magazine);
            sortedDict.Add(magazine, magazine);
        }
        imList = list1.ToImmutableList();
    }

    public static Magazine Generate(int i) => new Magazine($"Mag {i}", Frequency.Monthly, DateTime.Now, i + 1);
 

    public void TestSearch()
    {
        int n = list1.Count;

        var first = Generate(0);
        var middle = Generate(n / 2);
        var last = Generate(n - 1);
        var notExist = Generate (n) ;

        TestElement(first, "FIRST");
        TestElement(middle, "MIDDLE");
        TestElement(last, "LAST");
        TestElement(notExist, "NOT EXIST");
    }


    private void TestElement(Edition element, string label)
    {
        Stopwatch sw = new Stopwatch();

        Console.WriteLine($"\n=== {label} ===");

        // 🔹 List<Edition>
        sw.Start();
        list1.Contains(element);
        sw.Stop();
        Console.WriteLine($"List<Edition>: {sw.ElapsedTicks}");
        sw.Reset();

        // 🔹 List<string>
        sw.Start();
        list2.Contains(element.Name);
        sw.Stop();
        Console.WriteLine($"List<string>: {sw.ElapsedTicks}");
        sw.Reset();

        // 🔹 Dictionary key
        sw.Start();
        dict1.ContainsKey(element);
        sw.Stop();
        Console.WriteLine($"Dict<Edition,Magazine> KEY: {sw.ElapsedTicks}");
        sw.Reset();

        sw.Start();
        dict2.ContainsKey(element.Name);
        sw.Stop();
        Console.WriteLine($"Dict<string,Magazine> KEY: {sw.ElapsedTicks}");
        sw.Reset();

        // Dictionary VALUE
        Magazine? value = dict1.ContainsKey(element) ? dict1[element] : null;

        sw.Start();
        dict1.ContainsValue(value);
        sw.Stop();
        Console.WriteLine($"Dict VALUE: {sw.ElapsedTicks}");
        sw.Reset();

        //  ImmutableList
        sw.Start();
        imList.Contains(element);
        sw.Stop();
        Console.WriteLine($"ImmutableList: {sw.ElapsedTicks}");
        sw.Reset();

        // ImmutableDictionary
        sw.Start();
        imDict.ContainsKey(element);
        sw.Stop();
        Console.WriteLine($"ImmutableDict: {sw.ElapsedTicks}");
        sw.Reset();

        // 🔹 SortedList
        sw.Start();
        sortedList.ContainsKey(element);
        sw.Stop();
        Console.WriteLine($"SortedList: {sw.ElapsedTicks}");
        sw.Reset();

        // 🔹 SortedDictionary
        sw.Start();
        sortedDict.ContainsKey(element);
        sw.Stop();
        Console.WriteLine($"SortedDict: {sw.ElapsedTicks}");
        sw.Reset();
    }
}