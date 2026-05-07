using Siemens.Internship2026.GradeBook.Models;

namespace Siemens.Internship2026.GradeBook.Interfaces;

public interface IGradeService
{
    Task<GradeListResponse> GetAllAsync(CancellationToken cancellationToken = default);
    Task<Grade?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<IReadOnlyCollection<Grade>> GetFirstActivePassingGradesAsync(int count, CancellationToken cancellationToken = default);
}
