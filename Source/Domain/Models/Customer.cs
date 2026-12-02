using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LibraryMS.Source.Domain.Models;

public class Customer
{
    public int Id { get; set; }
    public required string Name { get; set; }
    public string? Email { get; set; }
    public required string PhoneNumber { get; set; }
    public DateOnly? Birthday { get; set; }
    public ICollection<Loan> Loans { get; set; } = [];
}

public class CustomerConfiguration : IEntityTypeConfiguration<Customer>
{
    public void Configure(EntityTypeBuilder<Customer> builder)
    {
        builder.HasKey(customer => customer.Id);
        builder.Property(customer => customer.Name).HasMaxLength(150).IsRequired();
        builder.Property(customer => customer.Email).HasMaxLength(254);
        builder.HasIndex(customer => customer.Email).IsUnique();
        builder.Property(customer => customer.PhoneNumber).HasMaxLength(32).IsRequired();
    }
}
