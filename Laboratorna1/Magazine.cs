#pragma warning disable SYSLIB0011
using System.Collections;
using System.Text;
using System;
using Laboratorna1;
using System.Runtime.Serialization.Formatters.Binary;
using System.IO;

[Serializable]
class Magazine: Edition, IRateAndCopy, IEnumerable
{
  
    private Frequency _frequency;
    private List<Person> _editors = new();
    private List<Article> _articles = new();
    public Magazine(string name, Frequency frequency, DateTime date, int circulation, List<Person>? editors, List<Article>? articles) 
        : base(name,date,circulation)
    {
      
        Frequency = frequency;
        Editors =  editors ?? new List<Person>();
        Articles = articles ??  new List<Article>();
    }

    public Magazine (string name, Frequency frequency, DateTime date, int circulation) 
        : this(name, frequency, date, circulation, new List<Person>(), new List<Article>())
    { 
    }
    public Magazine() : this( "Magazine", Frequency.Monthly, DateTime.Now,1)
    {
    }

    public Frequency Frequency
    {
        get => _frequency;
        set => _frequency = value;
    }
    public double Rating
    {
        get
        {
            if (Articles == null || Articles.Count == 0) 
                return 0.0;
            double sum = 0;
            foreach (Article a in Articles)
                sum += a.Rating;
            return sum / Articles.Count;
        }
    }
    public List<Article> Articles
    {
        get => _articles;
        set => _articles = value ?? new List<Article>();
    }
    public List<Person> Editors
    {
        get => _editors;
        set => _editors = value ?? new List<Person>();
    }
    public void AddArticles(params Article[] newArticles)
    {
        if (newArticles == null)
            throw new ArgumentNullException(nameof(newArticles));

        foreach (var article in newArticles)
        {
            if (article == null)
                continue;

            if (!_articles.Contains(article))
                _articles.Add(article);
        }
    }
    public void AddEditors(params Person[] newEditors)
    {
        if (newEditors == null)
            throw new ArgumentNullException(nameof(newEditors));

        foreach (var editor in newEditors)
        {
            if (editor == null)
                continue;

            if (!_editors.Contains(editor))
                _editors.Add(editor);
        }
    }

    public override string ToString()
    {
        StringBuilder sb = new();

        sb.AppendLine($"Name: {Name}");
        sb.AppendLine($"Frequency: {Frequency}");
        sb.AppendLine($"ReleaseDate: {ReleaseDate:d}");
        sb.AppendLine($"Circulation: {Circulation}");

        sb.AppendLine("Editors:");
        if (Editors.Count > 0)
        {
            foreach (Person editor in Editors)
                sb.AppendLine(editor.ToString());
        }
        else
        {
            sb.AppendLine("(none)");
        }

        sb.AppendLine("Articles:");
        if (Articles.Count > 0)
        {
            foreach (Article article in Articles)
                sb.AppendLine(article.ToString());
        }
        else
        {
            sb.AppendLine("(none)");
        }

        return sb.ToString();
    }

    public override string ToShortString() => $"Magazine:{Name}, ReleaseDate: {ReleaseDate:d}, Circulation: {Circulation},Rating: {Rating}";

    public override bool Equals(object? obj)
    {
        if (obj == null)
            return false;

        if (obj is not Magazine magazine)
            return false;

        if (!base.Equals(obj) || Frequency != magazine.Frequency)
            return false;

        var editors = Editors;
        var otherEditors = magazine.Editors;
        var articles = Articles;
        var otherArticles = magazine.Articles;

        if (editors.Count != otherEditors.Count || articles.Count != otherArticles.Count)
            return false;

        for (int i = 0; i < editors.Count; i++)
        {
            if (!editors[i]!.Equals(otherEditors[i]))
                return false;
        }

        for (int i = 0; i < articles.Count; i++)
        {
            if (!articles[i]!.Equals(otherArticles[i]))
                return false;
        }

        return true;
    }

    public static bool operator ==(Magazine? m1, Magazine? m2)
    {
        if (ReferenceEquals(m1, m2))
            return true;

        if (m1 is null || m2 is null)
            return false;

        return m1.Equals(m2);
    }

    public static bool operator !=(Magazine? m1, Magazine? m2) => !(m1 == m2);


    public override int GetHashCode()
    {
        int hash = HashCode.Combine(base.GetHashCode(), Frequency);

        foreach (Person editor in Editors)
        {
            hash = HashCode.Combine(hash, editor);
        }

        foreach (Article article in Articles)
        {
            hash = HashCode.Combine(hash, article);
        }

        return hash;


    }


    public IEnumerator GetEnumerator() => new MagazineEnumerator(this);

    public class MagazineEnumerator : IEnumerator
    {
        private readonly ArrayList _list;
        private int _position = -1;

        public MagazineEnumerator(Magazine magazine)
        {
            _list = new ArrayList();

            foreach (Article article in magazine.Articles)
            {
                if (!magazine.Editors.Contains(article.Author))
                    _list.Add(article);
            }
        }


        public object Current => _list[_position]!;

        public bool MoveNext()
        {
            _position++;
            return _position < _list.Count;
        }
        public void Reset()
        {
            _position = -1;
        }
    }

    public IEnumerable <Article> GetArticlesByRating(double minRating)
    {
        foreach (Article a in Articles)
            if (a.Rating > minRating)
                yield return a;
    }

    public IEnumerable <Article> GetArticlesByTitle(string word)
    {

        if (string.IsNullOrEmpty(word))
            yield break;
        foreach (Article a in Articles)

            if (!string.IsNullOrEmpty(a.Title) &&
                    a.Title.Contains(word, StringComparison.CurrentCultureIgnoreCase))
            {
                yield return a;
            }
    }


public IEnumerable<Article> GetArticlesByEditors()
{
    foreach (Article a in Articles)
    {
        if (Editors.Contains(a.Author))
            yield return a;
    }
}
    public IEnumerable<Person> GetEditorsWithoutArticles()
    {
        foreach (Person e in Editors)
        {
            bool hasArticle = false;

            foreach (Article a in Articles)
            {
                if (a.Author.Equals(e))
                {
                    hasArticle = true;
                    break;
                }
            }

            if (!hasArticle)
                yield return e;
        }
    }











    public override object DeepCopy()
    {
        using (MemoryStream ms = new MemoryStream())
        {
            BinaryFormatter bf = new BinaryFormatter();
            bf.Serialize(ms, this);
            ms.Position = 0;
            return (Magazine)bf.Deserialize(ms);
        }
    }

    public bool Save(string filename)
    {
        try
        {
            using (FileStream fs = new FileStream(filename, FileMode.Create))
            {
                BinaryFormatter bf = new BinaryFormatter();
                bf.Serialize(fs, this);
            }

            return true;
        }
        catch
        {
            return false;
        }
        finally
        {
            Console.WriteLine("Save finished");
        }
    }

    public bool Load(string filename)
    {
        try
        {
            if (!File.Exists(filename))
                return false;

            using (FileStream fs = new FileStream(filename, FileMode.Open))
            {
                BinaryFormatter bf = new BinaryFormatter();
                Magazine temp = (Magazine)bf.Deserialize(fs);

                Name = temp.Name;
                Frequency = temp.Frequency;
                ReleaseDate = temp.ReleaseDate;
                Circulation = temp.Circulation;
                Editors = temp.Editors;
                Articles = temp.Articles;
            }

            return true;
        }
        catch
        {
            return false;
        }
        finally
        {
            Console.WriteLine("Load finished");
        }
    }

    public static bool Save(string filename, Magazine obj)
    {
        return obj.Save(filename);

    }
    public static bool Load(string filename,  Magazine obj)
    {
        return obj.Load(filename);
    }
    public bool AddFromConsole()
    {
        try
        {
            Console.WriteLine("Enter article: Title, AuthorName, AuthorSurname, Rating, /n use comma for writing words and int number for rating");

            string? input = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(input))
                return false;

            string[] parts = input.Split(',');

            if (parts.Length != 4)
            {
                Console.WriteLine("Wrong format!");
                return false;
            }

            string title = parts[0].Trim();
            string name = parts[1].Trim();
            string surname = parts[2].Trim();
            if (!double.TryParse(parts[3], out double rating))
            {
                Console.WriteLine("Rating error!");
                return false;
            }

            Person author = new Person(name, surname, DateTime.Now);
            Article article = new Article(author, title, rating);

            _articles.Add(article);

            Console.WriteLine("Article added!");

            return true;
        }
        catch
        {
            Console.WriteLine("Error input!");
            return false;
        }
    }
}



