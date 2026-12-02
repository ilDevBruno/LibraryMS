using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LibraryMS.Source.Domain.Models;

public class Book
{
    public int Id { get; set; }
    public required string Title { get; set; }
    public string? Isbn { get; set; }
    public string? Description { get; set; }
    public required string Language { get; set; }
    public int PageCount { get; set; }
    public DateOnly PublishedDate { get; set; }
    public int AuthorId { get; set; }
    public Author Author { get; set; } = null!;
    public int GenreId { get; set; }
    public Genre Genre { get; set; } = null!;
    public ICollection<Loan> Loans { get; set; } = [];
}

public class BookConfiguration : IEntityTypeConfiguration<Book>
{
    public void Configure(EntityTypeBuilder<Book> builder)
    {
        builder.HasKey(book => book.Id);
        builder.Property(book => book.Title).HasMaxLength(255).IsRequired();
        builder.HasIndex(book => book.Title).IsUnique();
        builder.Property(book => book.Isbn).HasMaxLength(17);
        builder.HasIndex(book => book.Isbn).IsUnique();
        builder.Property(book => book.Description).HasColumnType("text");
        builder.Property(book => book.Language).HasMaxLength(35).IsRequired();
        builder.Property(book => book.PageCount).IsRequired();
        builder.Property(book => book.PublishedDate).IsRequired();

        builder.HasOne(book => book.Author)
            .WithMany(author => author.Books)
            .HasForeignKey(book => book.AuthorId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(book => book.Genre)
            .WithMany(genre => genre.Books)
            .HasForeignKey(book => book.GenreId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
