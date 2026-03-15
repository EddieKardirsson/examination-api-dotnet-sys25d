namespace VaporApi.Data.Entities;

public class Game
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public DateOnly ReleaseDate { get; set; }
    public decimal Price { get; set; }
    
    public int DeveloperId { get; set; }
    public int PublisherId { get; set; }
    public int GenreId { get; set; }
    
    public Developer Developer { get; set; } = null!;
    public Publisher Publisher { get; set; } = null!;
    public Genre Genre { get; set; } = null!;
}