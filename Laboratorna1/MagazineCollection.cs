using System.Collections.Immutable;
using System.Linq;
class MagazineCollection
{
    private ImmutableList <Magazine> magazines = ImmutableList<Magazine>.Empty;

    public void AddDefaults()
    {
        magazines = magazines.Add(new Magazine("Tech", Frequency.Monthly, DateTime.Now, 1000));
        magazines = magazines.Add(new Magazine("News", Frequency.Weekly, DateTime.Now, 500));
    }

    public void AddMagazines(params Magazine[] mags)
    {
        if (mags != null)
            magazines = magazines.AddRange(mags);
    }

    public override string ToString() => string.Join("\n\n", magazines);


    public string ToShortString() => string.Join("\n", magazines.Select(m => m.ToShortString()));



    public void SortByName() => magazines = magazines.Sort();
    public void SortByDate() => magazines = magazines.Sort(new EditionComparerByDate());
    public void SortByCirculation() => magazines = magazines.Sort(new EditionComparerByCirculation());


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

    public ImmutableList<Magazine> RatingGroup(double value) =>
        magazines.Where(m => m.Rating >= value).ToImmutableList();
}