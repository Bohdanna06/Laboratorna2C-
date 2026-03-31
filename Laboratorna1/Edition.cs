using System.Xml.Linq;

class Edition : IComparable<Edition>
{
    protected string _name = null!;
    protected DateTime _releaseDate;
    protected int _circulation;

    public Edition(string name, DateTime date, int circulation)
    {
        Name = name;
        ReleaseDate = date;
        Circulation = circulation;
    }

    public Edition() : this("Edition", DateTime.Now, 1) { }

    public string Name { get => _name; set => _name = value ?? throw new ArgumentNullException(nameof(value)); }
    public DateTime ReleaseDate { get => _releaseDate; set => _releaseDate = value; }

    public int Circulation
    {
        get => _circulation;
        set
        {
            if (value <= 0)
                throw new ArgumentException("Circulation must be > 0");
            _circulation = value;
        }
    }

    public virtual object DeepCopy() => new Edition(Name, ReleaseDate, Circulation);

 


    public override bool Equals(object obj)
    {
        if (obj is Edition e)
            return Name == e.Name && ReleaseDate == e.ReleaseDate && Circulation == e.Circulation;
        return false;
    }

    public static bool operator ==(Edition? e1, Edition? e2)
    {
        if (ReferenceEquals(e1, e2))
            return true;
        if (e1 is null || e2 is null) 
            return false;
        return e1.Equals(e2);
    }

    public static bool operator !=(Edition? e1, Edition? e2) => !(e1 == e2);

    public override int GetHashCode() => HashCode.Combine(Name, ReleaseDate, Circulation);

    public override string ToString() => $"Name:{Name}, Date:{ReleaseDate}, Circulation:{Circulation}";

    public virtual string ToShortString() => ToString();

    public int CompareTo(Edition? other)
    {
        if (other == null) 
            return 1;
        return string.Compare(Name, other.Name, StringComparison.Ordinal);
    }







}