namespace LibrarySystem.Application.Interfaces;

public record IssueLoanRequest(int BookId, string BorrowerId, int LoanDays = 14);

public record ReturnLoanRequest(int LoanId);

public record OverdueLoanDto(
    int LoanId,
    int BookId,
    string BookTitle,
    string BorrowerId,
    DateTime BorrowedAtUtc,
    DateTime DueAtUtc,
    int DaysOverdue);

public record LoanOperationResult(
    bool Succeeded,
    string? ErrorCode = null,
    string? ErrorMessage = null,
    int? LoanId = null);

public interface ILoanService
{
    Task<LoanOperationResult> IssueAsync(IssueLoanRequest request, CancellationToken ct = default);
    Task<LoanOperationResult> ReturnAsync(ReturnLoanRequest request, CancellationToken ct = default);
    Task<IReadOnlyList<OverdueLoanDto>> GetOverdueAsync(CancellationToken ct = default);
}
