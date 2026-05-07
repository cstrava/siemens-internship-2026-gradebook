using System.Globalization;
using System.Text.Json;
using Microsoft.Extensions.Options;
using Siemens.Internship2026.GradeBook.Interfaces;
using Siemens.Internship2026.GradeBook.Models;

namespace Siemens.Internship2026.GradeBook.Repositories;

public sealed class HttpGradeRepository : IGradeRepository
{
    private readonly HttpClient _httpClient;
    private readonly GradeSourceOptions _options;
    private readonly ILogger<HttpGradeRepository> _logger;

    public HttpGradeRepository(
        HttpClient httpClient,
        IOptions<GradeSourceOptions> options,
        ILogger<HttpGradeRepository> logger)
    {
        _httpClient = httpClient;
        _options = options.Value;
        _logger = logger;
    }

    public async Task<IReadOnlyCollection<Grade>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(_options.Endpoint))
        {
            throw new InvalidOperationException("Grade source endpoint is not configured.");
        }

        using var response = await _httpClient.GetAsync(_options.Endpoint, cancellationToken);
        response.EnsureSuccessStatusCode();

        var json = await response.Content.ReadAsStringAsync(cancellationToken);
        return ParseGrades(json);
    }

    public async Task<Grade?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var grades = await GetAllAsync(cancellationToken);
        return grades.FirstOrDefault(grade => grade.Id == id);
    }

    private IReadOnlyCollection<Grade> ParseGrades(string json)
    {
        try
        {
            using var document = JsonDocument.Parse(json);
            var gradeArray = GetGradeArray(document.RootElement);

            return gradeArray
                .EnumerateArray()
                .Where(element => element.ValueKind == JsonValueKind.Object)
                .Select(MapGrade)
                .ToList()
                .AsReadOnly();
        }
        catch (JsonException exception)
        {
            _logger.LogError(exception, "Failed to parse grade source response.");
            throw;
        }
    }

    private static JsonElement GetGradeArray(JsonElement root)
    {
        if (root.ValueKind == JsonValueKind.Array)
        {
            return root;
        }

        if (root.ValueKind == JsonValueKind.Object)
        {
            foreach (var arrayPropertyName in new[] { "data", "grades", "items" })
            {
                if (TryGetPropertyCaseInsensitive(root, arrayPropertyName, out var property) &&
                    property.ValueKind == JsonValueKind.Array)
                {
                    return property;
                }
            }
        }

        throw new JsonException("The endpoint response must be a JSON array or an object containing a data/grades/items array.");
    }

    private static Grade MapGrade(JsonElement element)
    {
        return new Grade
        {
            Id = ReadInt32(element, "id", "gradeId"),
            Value = ReadDecimal(element, "value", "grade", "score", "mark"),
            IsActive = ReadBoolean(element, true, "isActive", "active")
        };
    }

    private static int ReadInt32(JsonElement element, params string[] names)
    {
        foreach (var name in names)
        {
            if (!TryGetPropertyCaseInsensitive(element, name, out var property))
            {
                continue;
            }

            if (property.ValueKind == JsonValueKind.Number && property.TryGetInt32(out var intValue))
            {
                return intValue;
            }

            if (property.ValueKind == JsonValueKind.String && int.TryParse(property.GetString(), out var parsedValue))
            {
                return parsedValue;
            }
        }

        throw new JsonException($"Missing or invalid integer property. Expected one of: {string.Join(", ", names)}.");
    }

    private static decimal ReadDecimal(JsonElement element, params string[] names)
    {
        foreach (var name in names)
        {
            if (!TryGetPropertyCaseInsensitive(element, name, out var property))
            {
                continue;
            }

            if (property.ValueKind == JsonValueKind.Number && property.TryGetDecimal(out var decimalValue))
            {
                return decimalValue;
            }

            if (property.ValueKind == JsonValueKind.String && decimal.TryParse(property.GetString(), NumberStyles.Number, CultureInfo.InvariantCulture, out var parsedValue))
            {
                return parsedValue;
            }
        }

        throw new JsonException($"Missing or invalid decimal property. Expected one of: {string.Join(", ", names)}.");
    }

    private static bool ReadBoolean(JsonElement element, bool defaultValue, params string[] names)
    {
        foreach (var name in names)
        {
            if (!TryGetPropertyCaseInsensitive(element, name, out var property))
            {
                continue;
            }

            if (property.ValueKind is JsonValueKind.True or JsonValueKind.False)
            {
                return property.GetBoolean();
            }

            if (property.ValueKind == JsonValueKind.String && bool.TryParse(property.GetString(), out var parsedValue))
            {
                return parsedValue;
            }
        }

        return defaultValue;
    }

    private static bool TryGetPropertyCaseInsensitive(JsonElement element, string propertyName, out JsonElement value)
    {
        foreach (var property in element.EnumerateObject())
        {
            if (string.Equals(property.Name, propertyName, StringComparison.OrdinalIgnoreCase))
            {
                value = property.Value;
                return true;
            }
        }

        value = default;
        return false;
    }
}
