using Api.Grpc.IssueBoard.Models;
using IssueBoard.Grpc;

namespace Api.Grpc.IssueBoard.Mapping;

public static class IssueMapper
{
    private const string DateTimeFormat = "yyyy-MM-ddTHH:mm:ss";

    public static IssueSummaryDto ToSummaryDto(Issue issue) => new()
    {
        Id = issue.Id,
        AuthorName = issue.AuthorName,
        CreatedAt = issue.CreatedAt.ToString(DateTimeFormat),
        Category = issue.Category ?? string.Empty,
        Title = issue.Title,
        Status = issue.Status,
        ResolverName = issue.ResolverName ?? string.Empty,
        ResolvedAt = issue.ResolvedAt?.ToString(DateTimeFormat) ?? string.Empty,
    };

    public static IssueDetailDto ToDetailDto(Issue issue) => new()
    {
        Id = issue.Id,
        AuthorName = issue.AuthorName,
        CreatedAt = issue.CreatedAt.ToString(DateTimeFormat),
        Category = issue.Category ?? string.Empty,
        Title = issue.Title,
        Description = issue.Description,
        Status = issue.Status,
        Resolution = issue.Resolution ?? string.Empty,
        ResolverName = issue.ResolverName ?? string.Empty,
        ResolvedAt = issue.ResolvedAt?.ToString(DateTimeFormat) ?? string.Empty,
    };
}
