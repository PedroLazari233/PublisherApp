using PublisherData;
using PublisherDomain;

using PubContext context = new();
context.Database.EnsureCreated();

GetAuthors();
AddAuthor();
GetAuthors();

void GetAuthors()
{
    using var context = new PubContext();
    var authors = context.Authors.ToList();
    foreach (var author in authors)
    {
        Console.WriteLine(author.FirstName + " " + author.LastName);
    }
}

void AddAuthor()
{
    var author = new Author { FirstName = "Anakin", LastName = "Skywalker" };
    using var context = new PubContext();
    context.Authors.Add(author);
    context.SaveChanges();
}