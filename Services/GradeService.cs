using Siemens.Internship2026.GradeBook.Interfaces;
using Siemens.Internship2026.GradeBook.Models;

namespace Siemens.Internship2026.GradeBook.Services;

public sealed class GradeService : IGradeService
{
    private const decimal PassingGradeThreshold = 5m;
    private readonly IGradeRepository _gradeRepository;

    public GradeService(IGradeRepository gradeRepository)
    {
        _gradeRepository = gradeRepository;
    }

    public async Task<GradeListResponse> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var grades = await _gradeRepository.GetAllAsync(cancellationToken);
        var average = grades.Count > 0 ? grades.Average(grade => grade.Value) : 0m;

        return new GradeListResponse
        {
            Data = grades,
            Statistics = new GradeStatistics
            {
                TotalCount = grades.Count,
                AverageValue = average,
                RetrievedAtUtc = DateTime.UtcNow
            }
        };
    }

    public Task<Grade?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        if (id <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(id), id, "The grade id must be a positive integer.");
        }

        return _gradeRepository.GetByIdAsync(id, cancellationToken);
    }

    public async Task<IReadOnlyCollection<Grade>> GetFirstActivePassingGradesAsync(int count, CancellationToken cancellationToken = default)
    {
        if (count <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(count), count, "The number of grades must be a positive integer.");
        }

        var grades = await _gradeRepository.GetAllAsync(cancellationToken);

        return grades
            .Where(grade => grade.IsActive && grade.Value >= PassingGradeThreshold)
            .Take(count)
            .ToList()
            .AsReadOnly();
    }
}
