using Laboratorna1;

class MagazineCollection
{
    private List<Magazine> magazines = new();
    public string CollectionName { get; set; }

    public event MagazineListHandler MagazineAdded;
    public event MagazineListHandler MagazineReplaced;


    public MagazineCollection(string name)
    {
        CollectionName = name;
    }

    protected void OnMagazineAdded(int index)
    {
        MagazineAdded?.Invoke(this, new MagazineListHandlerEventArgs(CollectionName, "Added", index));
    }

    protected void OnMagazineReplaced(int index)
    {
        MagazineReplaced?.Invoke(this,  new MagazineListHandlerEventArgs(CollectionName, "Replaced", index));
    }



    public void AddDefaults()
    {
        magazines.Add(new Magazine("Tech", Frequency.Monthly, DateTime.Now, 1000));
        OnMagazineAdded(magazines.Count - 1);

        magazines.Add(new Magazine("News", Frequency.Weekly, DateTime.Now, 500));
        OnMagazineAdded(magazines.Count - 1);
    }

    public void AddMagazines(params Magazine[] mags)
    {
        foreach (var m in mags)
        {
            magazines.Add(m);
            OnMagazineAdded(magazines.Count - 1);
        }
    }

    public bool Replace(int j, Magazine magazine)
    {
        if (j < 0 || j >= magazines.Count)
            return false;

        magazines[j] = magazine;
        OnMagazineReplaced(j);
        return true;
    }

    public Magazine this[int index]
    {
        get => magazines[index];
        set
        {
            magazines[index] = value;
            OnMagazineReplaced(index);
        }
    }

    public override string ToString() => string.Join("\n\n", magazines);


    public string ToShortString() => string.Join("\n", magazines.Select(m => m.ToShortString()));



    public void SortByName() => magazines.Sort();
    public void SortByDate() => magazines.Sort(new EditionComparerByDate());
    public void SortByCirculation() => magazines.Sort(new EditionComparerByCirculation());


    public double MaxRating
    {
        get
        {
            if (magazines.Count == 0)
                return 0;

            return magazines.Max(m => m.Rating);
        }
    }

    public IEnumerable<Magazine> MonthlyMagazines =>
        magazines.Where(m => m.Frequency == Frequency.Monthly);

    public List<Magazine> RatingGroup(double value) =>
        magazines.Where(m => m.Rating >= value).ToList();
}