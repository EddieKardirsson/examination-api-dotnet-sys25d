using System.Runtime.CompilerServices;

namespace VaporApi.Data.Entities;

public class Game
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string TitleLowerCase { get; set; } = string.Empty; // To make it easier to search
    public string Description { get; set; } = string.Empty;
    public DateOnly ReleaseDate { get; set; }
    public decimal Price { get; set; }
    
    public int DeveloperId { get; set; }
    public int PublisherId { get; set; }
    public int GenreId { get; set; }
    
    public Developer Developer { get; set; } = null!;
    public Publisher Publisher { get; set; } = null!;
    public Genre Genre { get; set; } = null!;

    public Game(int id, string title, string description, DateOnly releaseDate, decimal price, int developerId, int publisherId, int genreId)
    {
        Id = id;
        Title = title;
        TitleLowerCase = title.ToLowerInvariant();
        Description = description;
        ReleaseDate = releaseDate;
        Price = price;
        DeveloperId = developerId;
        PublisherId = publisherId;
        GenreId = genreId;
    }
    
    public Game() { }
}