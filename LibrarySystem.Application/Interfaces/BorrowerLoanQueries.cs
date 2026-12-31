namespace LibrarySystem.Application.Interfaces;

public record BorrowerLoanItemDto(
    int LoanId,
    int BookId,
    string BookTitle,
    DateTime BorrowedAtUtc,
    DateTime DueAtUtc,
    DateTime? ReturnedAtUtc,
    bool IsOverdue);

public interface IBorrowerLoanQueryService
{
    Task<IReadOnlyList<BorrowerLoanItemDto>> GetLoansForBorrowerAsync(
        string borrowerId,
        DateTime nowUtc,
        CancellationToken ct = default);
}
