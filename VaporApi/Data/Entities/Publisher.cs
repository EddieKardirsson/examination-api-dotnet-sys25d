namespace VaporApi.Data.Entities;

public class Publisher
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string NameLowerCase { get; set; } = string.Empty;
    public string Country { get; set; } = string.Empty;
    
    public ICollection<Game> Games { get; set; } = new List<Game>();
    
    public Publisher(string name, string country)
    {
        Name = name;
        NameLowerCase = name.ToLowerInvariant();
        Country = country;
    }

    public Publisher() { }
}