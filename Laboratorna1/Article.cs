using Laboratorna1;

class Article: IRateAndCopy
{
    public Person Author { get; set; }
    public string Title { get; set; }
    public double Rating { get; init; }

    public Article(Person author, string title, double rating)
    {
        Author = author;
        Title = title;
        Rating = rating;
    }

    public Article() : this( new Person(), "Title", 0)
    {
    }
    public object DeepCopy() => new Article((Person)Author.DeepCopy(), Title, Rating);

    public override string ToString() => $"Article: {Title}, Author: {Author.ToShortString()},Rating: {Rating}";

}
