namespace VaporApi.Data.Entities;

public class Publisher
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string NameLowerCase { get; set; } = string.Empty;
    public string Country { get; set; } = string.Empty;
    
    public ICollection<Game> Games { get; set; } = new List<Game>();
    
    public Publisher(int id, string name, string country)
    {
        Id = id;
        Name = name;
        NameLowerCase = name.ToLowerInvariant();
        Country = country;
    }

    public Publisher() { }
}