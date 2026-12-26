namespace LibrarySystem.Application.Interfaces;

public record IssueLoanRequest(int BookId, string BorrowerId, int LoanDays = 14);

public record LoanOperationResult(
    bool Succeeded,
    string? ErrorCode = null,
    string? ErrorMessage = null,
    int? LoanId = null);

public interface ILoanService
{
    Task<LoanOperationResult> IssueAsync(IssueLoanRequest request, CancellationToken ct = default);
}
