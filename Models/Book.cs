namespace LearnMicrosoft.Models;

public class Book
{
    public Guid Id { get; set; }
    public string Title { get; set; }
    public DateOnly PublishDate { get; set; }
    public int Copies { get; set; }
    public Guid AuthorId { get; set; } 
    public Guid GenreId { get; set; }
    
    
    public Book(string title, DateOnly publishDate, int copies, Guid authorId, Guid genreId)
    {
        Id = Guid.NewGuid();
        Title = title;
        PublishDate = publishDate;
        Copies = copies;
        AuthorId = authorId;
        GenreId = genreId;
    }
}



