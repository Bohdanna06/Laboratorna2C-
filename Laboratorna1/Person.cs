using System;

[Serializable]
class Person
{
    private string _name = null!;
    private string _surname = null!;
    private DateTime _birthDate;

    public Person(string name, string surname, DateTime birthDate)
    {
        Name = name;
        Surname = surname;
        BirthDate = birthDate;
    }

    public Person() : this(name: "Name", surname: "Surname", birthDate: DateTime.Now)
    {
    }

    public string Name
    {
        get { return _name; }
        init { _name = value; }
    }

    public string Surname
    {
        get { return _surname; }
        init { _surname = value; }
    }

    public DateTime BirthDate
    {
        get { return _birthDate; }
        init { _birthDate = value; }
    }

    public int Year
    {
        get { return _birthDate.Year; }
        set
        {
            _birthDate = new DateTime(value, _birthDate.Month, _birthDate.Day);
        }
    }

    public override string ToString() => $"Name:{Name} {Surname},BirthDate:{BirthDate}";

    public virtual string ToShortString() => $"{Surname} {Name}";


    public override bool Equals(object obj)
    {
        if (obj == null)
            return false; 

        if (obj is Person p)
            return Name == p.Name && Surname == p.Surname && BirthDate == p.BirthDate;
        return false;
    }

    public override int GetHashCode() => HashCode.Combine(Name, Surname, BirthDate);


    public static bool operator ==(Person? a, Person? b)
    {
        if (ReferenceEquals(a, b)) 
            return true;

        if (a is null || b is null)
            return false;

        return a.Equals(b);
    }

    public static bool operator !=(Person? a, Person? b) => !(a == b);


    public virtual object DeepCopy() => new Person(Name, Surname, BirthDate);

}
