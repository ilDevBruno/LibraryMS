using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LibraryMS.Source.Domain.Models;

public class Loan
{
    private Loan() { }

    private Loan(int bookId, int customerId, DateOnly loanDate, DateOnly dueDate)
    {
        BookId = bookId;
        CustomerId = customerId;
        LoanDate = loanDate;
        DueDate = dueDate;
    }

    public int Id { get; private set; }
    public int BookId { get; private set; }
    public Book Book { get; private set; } = null!;
    public int CustomerId { get; private set; }
    public Customer Customer { get; private set; } = null!;
    public DateOnly LoanDate { get; private set; }
    public DateOnly DueDate { get; private set; }
    public DateOnly? ReturnedDate { get; private set; }

    public bool IsReturned => ReturnedDate.HasValue;

    public bool IsOverdue(DateOnly asOfDate) =>
        !IsReturned && asOfDate > DueDate;

    public static Loan Issue(int bookId, int customerId, DateOnly loanDate, DateOnly dueDate)
    {
        if (bookId <= 0)
            throw new ArgumentOutOfRangeException(nameof(bookId), "Invalid book id specified.");

        if (customerId <= 0)
            throw new ArgumentOutOfRangeException(nameof(customerId), "Invalid customer id specified.");

        if (loanDate == default)
            throw new ArgumentOutOfRangeException(nameof(loanDate), "Loan date not defined.");

        if (dueDate < loanDate)
            throw new ArgumentOutOfRangeException(nameof(dueDate), "The due date cannot be before the loan date.");

        return new Loan(bookId, customerId, loanDate, dueDate);
    }

    public void Return(DateOnly returnedDate)
    {
        if (IsReturned)
            throw new InvalidOperationException("This loan has already been returned.");

        if (returnedDate < LoanDate)
            throw new ArgumentOutOfRangeException(nameof(returnedDate), "The return date cannot be before the loan date.");

        ReturnedDate = returnedDate;
    }
}

public class LoanConfiguration : IEntityTypeConfiguration<Loan>
{
    public void Configure(EntityTypeBuilder<Loan> builder)
    {
        builder.HasKey(loan => loan.Id);
        builder.Property(loan => loan.LoanDate).IsRequired();
        builder.Property(loan => loan.DueDate).IsRequired();

        builder.HasOne(loan => loan.Book)
            .WithMany(book => book.Loans)
            .HasForeignKey(loan => loan.BookId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(loan => loan.Customer)
            .WithMany(customer => customer.Loans)
            .HasForeignKey(loan => loan.CustomerId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
