using LibraryMS.Source.Domain.Models;
using Xunit;

namespace LibraryMS.Tests.Domain.Models;

public class LoanTests
{
    private static readonly DateOnly LoanDate = new(2026, 1, 1);
    private static readonly DateOnly DueDate = new(2026, 1, 14);

    [Fact]
    public void Issue_CreatesAnUnreturnedLoan()
    {
        var loan = Loan.Issue(1, 2, LoanDate, DueDate);

        Assert.Equal(1, loan.BookId);
        Assert.Equal(2, loan.CustomerId);
        Assert.Equal(LoanDate, loan.LoanDate);
        Assert.Equal(DueDate, loan.DueDate);
        Assert.False(loan.IsReturned);
        Assert.Null(loan.ReturnedDate);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void Issue_RejectsInvalidBookId(int bookId)
    {
        Assert.Throws<ArgumentOutOfRangeException>(
            () => Loan.Issue(bookId, 2, LoanDate, DueDate));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void Issue_RejectsInvalidCustomerId(int customerId)
    {
        Assert.Throws<ArgumentOutOfRangeException>(
            () => Loan.Issue(1, customerId, LoanDate, DueDate));
    }

    [Fact]
    public void Issue_RejectsDefaultLoanDate()
    {
        Assert.Throws<ArgumentOutOfRangeException>(
            () => Loan.Issue(1, 2, default, DueDate));
    }

    [Fact]
    public void Issue_RejectsDueDateBeforeLoanDate()
    {
        Assert.Throws<ArgumentOutOfRangeException>(
            () => Loan.Issue(1, 2, LoanDate, LoanDate.AddDays(-1)));
    }

    [Fact]
    public void Issue_AllowsDueDateOnLoanDate()
    {
        var loan = Loan.Issue(1, 2, LoanDate, LoanDate);

        Assert.Equal(LoanDate, loan.DueDate);
    }

    [Theory]
    [InlineData(13, false)]
    [InlineData(14, false)]
    [InlineData(15, true)]
    public void IsOverdue_UsesDueDateAsExclusiveBoundary(int day, bool expected)
    {
        var loan = Loan.Issue(1, 2, LoanDate, DueDate);

        Assert.Equal(expected, loan.IsOverdue(new DateOnly(2026, 1, day)));
    }

    [Fact]
    public void Return_RecordsReturnDateAndClearsOverdueStatus()
    {
        var loan = Loan.Issue(1, 2, LoanDate, DueDate);
        var returnedDate = DueDate.AddDays(1);

        loan.Return(returnedDate);

        Assert.True(loan.IsReturned);
        Assert.Equal(returnedDate, loan.ReturnedDate);
        Assert.False(loan.IsOverdue(returnedDate.AddDays(1)));
    }

    [Fact]
    public void Return_RejectsDateBeforeLoanDate()
    {
        var loan = Loan.Issue(1, 2, LoanDate, DueDate);

        Assert.Throws<ArgumentOutOfRangeException>(
            () => loan.Return(LoanDate.AddDays(-1)));
    }

    [Fact]
    public void Return_RejectsSecondReturn()
    {
        var loan = Loan.Issue(1, 2, LoanDate, DueDate);
        loan.Return(DueDate);

        Assert.Throws<InvalidOperationException>(() => loan.Return(DueDate.AddDays(1)));
    }
}
