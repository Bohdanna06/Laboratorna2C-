class EditionComparerByCirculation : IComparer<Edition>
{
    public int Compare(Edition? x, Edition? y)
    {
        if (x == null || y == null) return 0;
        return x.Circulation.CompareTo(y.Circulation);
    }
}