class MagazineCollection
{
    private List<Magazine> magazines = new();

    public void AddDefaults()
    {
        magazines.Add(new Magazine("Tech", Frequency.Monthly, DateTime.Now, 1000));
        magazines.Add(new Magazine("News", Frequency.Weekly, DateTime.Now, 500));
    }

    public void AddMagazines(params Magazine[] mags)
    {
        magazines.AddRange(mags);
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