namespace VaporApi.Data.Entities;

public class Genre
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string NameLowerCase { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    
    public ICollection<Game> Games { get; set; } = new List<Game>();
    
    public Genre(int id, string name, string description)
    {
        Id = id;
        Name = name;
        NameLowerCase = name.ToLowerInvariant();
        Description = description;
    }
    
    public Genre() { }
}