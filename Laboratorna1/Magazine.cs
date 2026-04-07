using System.Collections;
using System.Text;
using System;
using Laboratorna1;
using System.Collections.Immutable;


class Magazine: Edition, IRateAndCopy, IEnumerable
{
  
    private Frequency _frequency;
    private ImmutableList<Person> _editors  = ImmutableList<Person>.Empty;
    private ImmutableList<Article> _articles  = ImmutableList<Article>.Empty;



    public Magazine(string name, Frequency frequency, DateTime date, int circulation, List<Person>? editors,List<Article>? articles) 
        : base(name,date,circulation)
    {
      
        Frequency = frequency;
        Editors =  (editors ?? new List<Person>()).ToImmutableList();
        Articles = (articles ??  new List<Article>()).ToImmutableList();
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
        init => _frequency = value;
    }
    public double Rating
    {
        get
        {
            if (Articles.Count == 0) 
                return 0.0;
            double sum = 0;
            foreach (Article a in Articles)
                sum += a.Rating;
            return sum / Articles.Count;
        }
    }

    public ImmutableList<Article> Articles
    {
        get => _articles;
        init => _articles = value ?? ImmutableList<Article>.Empty;
    }
    public ImmutableList<Person> Editors
    {
        get => _editors;
        init => _editors = value ?? ImmutableList<Person>.Empty;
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
                _articles = _articles.Add(article);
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
               _editors =  _editors.Add(editor);
        }
    }


    public override object DeepCopy()
    {
        var editorsCopy = Editors.Select(e => (Person)e.DeepCopy()).ToList();
        var articlesCopy = Articles.Select(a => (Article)a.DeepCopy()).ToList();


        return new Magazine(Name, Frequency, ReleaseDate, Circulation, editorsCopy, articlesCopy);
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
        private readonly List<Article> _list;
        private int _position = -1;

        public MagazineEnumerator(Magazine magazine)
        {
            _list = new List<Article>();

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
}



