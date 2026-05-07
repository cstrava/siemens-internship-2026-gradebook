namespace Siemens.Internship2026.GradeBook.Models;

public sealed class GradeListResponse
{
    public required IReadOnlyCollection<Grade> Data { get; init; }
    public required GradeStatistics Statistics { get; init; }
}
