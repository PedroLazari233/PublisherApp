using PublisherData;
using PublisherDomain;

PubContext _context = new();

GetAuthors();
AddAuthor();
GetAuthors();
RetrieveAndUpdateMultipleAuthors();
RetrieveAndUpdateAuthor();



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

void RetrieveAndUpdateAuthor()
{
    var author = _context.Authors
        .FirstOrDefault(a => a.FirstName == "Anakin" && a.LastName == "Skywalker");

    if (author != null)
    {
        author.FirstName = "Vader";
        _context.SaveChanges();
    }
}

// The method below keeps the context alive during the executions.
// DbContext knows about the changes
// No need to call _context.Author.Update because the it is tracking the changes
void RetrieveAndUpdateMultipleAuthors()
{
    var authors = _context.Authors
        .Where(a => a.LastName == "Skywalker").ToList();

    foreach (var author in authors)
    {
        author.LastName = "Vader";
    }

    Console.WriteLine($"Before change\r\n{_context.ChangeTracker.DebugView.LongView}");
    _context.ChangeTracker.DetectChanges();
    Console.WriteLine($"After change\r\n{_context.ChangeTracker.DebugView.LongView}");

    _context.SaveChanges();
}

// The method below doesn't keep the context alive during the executions.
// DbContext doesn't know about the changes
// Need to call _context.Author.Update because the it is not tracking the changes
// It happens because the context is living only inside the methods
CoordinatedRetrieveAndUpdateAuthor();
void CoordinatedRetrieveAndUpdateAuthor()
{
    var author = FindThatAuthor(3);
    if (author?.FirstName == "Anakin")
    {
        author.FirstName = "Darth";
        SaveTahtaAuthor(author);
    }
}
Author FindThatAuthor(int authorId)
{
    using var shortLivedContext = new PubContext();
    return shortLivedContext.Authors.Find(authorId);
}

void SaveTahtaAuthor(Author author)
{
    using var anotherShorLivedContext = new PubContext();
    anotherShorLivedContext.Authors.Update(author);
    anotherShorLivedContext.SaveChanges();
}