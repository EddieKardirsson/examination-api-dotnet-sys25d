using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using VaporApi.Data.Entities;

namespace VaporApi.Data;

public class VaporDbContext(DbContextOptions<VaporDbContext> options) : 
    IdentityDbContext<ApplicationUser>(options)
{
    public DbSet<Game> Games => Set<Game>();
    public DbSet<Developer> Developers => Set<Developer>();
    public DbSet<Publisher> Publishers => Set<Publisher>();
    public DbSet<Genre> Genres => Set<Genre>();
    
    protected override void OnModelCreating(ModelBuilder mb)
    {
        base.OnModelCreating(mb);
        
        mb.Entity<Game>(game =>
        {
            game.ToTable("games");
            
            game.HasKey(g => g.Id);
            game.Property(g => g.Id).ValueGeneratedOnAdd();
            
            game.Property(g => g.Title)
                .IsRequired()
                .HasMaxLength(256);
            
            game.Property(g => g.TitleLowerCase)
                .IsRequired()
                .HasMaxLength(256);
            
            game.Property(g => g.Description)
                .HasMaxLength(2048);
            
            game.Property(g => g.ReleaseDate)
                .IsRequired();
            
            game.Property(g => g.Price)
                .IsRequired()
                .HasColumnType("decimal(18,2)");
            
            game.Property(g => g.DeveloperId)
                .IsRequired();
            
            game.Property(g => g.PublisherId)
                .IsRequired();
            
            game.Property(g => g.GenreId)
                .IsRequired();
            
            game.HasOne(g => g.Developer)
                .WithMany(d => d.Games)
                .HasForeignKey(g => g.DeveloperId);
            
            game.HasOne(g => g.Publisher)
                .WithMany(p => p.Games)
                .HasForeignKey(g => g.PublisherId);
            
            game.HasOne(g => g.Genre)
                .WithMany(ge => ge.Games)
                .HasForeignKey(g => g.GenreId);
        });
        
        mb.Entity<Developer>(developer =>
        {
            developer.ToTable("developers");
            
            developer.HasKey(d => d.Id);
            developer.Property(d => d.Id).ValueGeneratedOnAdd();
            
            developer.Property(d => d.Name)
                .IsRequired()
                .HasMaxLength(128);
            
            developer.HasIndex(d => d.Name)
                .IsUnique();
            
            developer.Property(d => d.NameLowerCase)
                .IsRequired()
                .HasMaxLength(128);
            
            developer.HasIndex(d => d.NameLowerCase)
                .IsUnique();
            
            developer.Property(d => d.Country)
                .HasMaxLength(32)
                .IsRequired();
        });
        
        mb.Entity<Publisher>(publisher =>
        {
            publisher.ToTable("publishers");
            
            publisher.HasKey(p => p.Id);
            publisher.Property(p => p.Id).ValueGeneratedOnAdd();
            
            publisher.Property(p => p.Name)
                .IsRequired()
                .HasMaxLength(128);
            
            publisher.HasIndex(p => p.Name)
                .IsUnique();
            
            publisher.Property(p => p.NameLowerCase)
                .IsRequired()
                .HasMaxLength(128);
            
            publisher.HasIndex(p => p.NameLowerCase)
                .IsUnique();
            
            publisher.Property(p => p.Country)
                .HasMaxLength(32)
                .IsRequired();
        });
        
        mb.Entity<Genre>(genre =>
        {
            genre.ToTable("genres");
            
            genre.HasKey(ge => ge.Id);
            genre.Property(ge => ge.Id).ValueGeneratedOnAdd();
            
            genre.Property(ge => ge.Name)
                .IsRequired()
                .HasMaxLength(32);
            
            genre.HasIndex(ge => ge.Name)
                .IsUnique();
            
            genre.Property(ge => ge.NameLowerCase)
                .IsRequired()
                .HasMaxLength(32);
            
            genre.HasIndex(ge => ge.NameLowerCase)
                .IsUnique();
            
            genre.Property(ge => ge.Description)
                .IsRequired()
                .HasMaxLength(1024);
        });
    }
}