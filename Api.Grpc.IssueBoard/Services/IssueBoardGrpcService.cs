using Api.Grpc.IssueBoard.Data;
using Api.Grpc.IssueBoard.Mapping;
using Api.Grpc.IssueBoard.Models;
using Grpc.Core;
using IssueBoard.Grpc;
using Microsoft.EntityFrameworkCore;

namespace Api.Grpc.IssueBoard.Services;

public class IssueBoardGrpcService(IssuesDbContext db, ILogger<IssueBoardGrpcService> logger)
    : IssueBoardService.IssueBoardServiceBase
{
    public override async Task<GetIssuesResponse> GetIssues(
        GetIssuesRequest request, ServerCallContext context)
    {
        var issues = await db.Issues
            .OrderByDescending(i => i.CreatedAt)
            .ToListAsync(context.CancellationToken);

        var response = new GetIssuesResponse();
        response.Issues.AddRange(issues.Select(IssueMapper.ToSummaryDto));
        return response;
    }

    public override async Task<IssueResponse> GetIssue(
        GetIssueRequest request, ServerCallContext context)
    {
        var issue = await db.Issues.FindAsync([request.Id], context.CancellationToken)
            ?? throw new RpcException(new Status(StatusCode.NotFound,
                $"課題 ID={request.Id} が見つかりません。"));

        return new IssueResponse { Issue = IssueMapper.ToDetailDto(issue) };
    }

    public override async Task<IssueResponse> CreateIssue(
        CreateIssueRequest request, ServerCallContext context)
    {
        var issue = new Issue
        {
            AuthorName = request.AuthorName,
            Category = string.IsNullOrWhiteSpace(request.Category) ? null : request.Category,
            Title = request.Title,
            Description = request.Description,
            CreatedAt = DateTime.Now,
            Status = 0,
        };

        db.Issues.Add(issue);
        await db.SaveChangesAsync(context.CancellationToken);

        logger.LogInformation("Issue created: Id={Id}, Title={Title}", issue.Id, issue.Title);
        return new IssueResponse { Issue = IssueMapper.ToDetailDto(issue) };
    }

    public override async Task<IssueResponse> UpdateIssue(
        UpdateIssueRequest request, ServerCallContext context)
    {
        var issue = await db.Issues.FindAsync([request.Id], context.CancellationToken)
            ?? throw new RpcException(new Status(StatusCode.NotFound,
                $"課題 ID={request.Id} が見つかりません。"));

        issue.Category = string.IsNullOrWhiteSpace(request.Category) ? null : request.Category;
        issue.Title = request.Title;
        issue.Description = request.Description;
        issue.Status = request.Status;
        issue.Resolution = string.IsNullOrWhiteSpace(request.Resolution) ? null : request.Resolution;
        issue.ResolverName = string.IsNullOrWhiteSpace(request.ResolverName) ? null : request.ResolverName;
        issue.ResolvedAt = DateTime.Now;

        await db.SaveChangesAsync(context.CancellationToken);

        logger.LogInformation("Issue updated: Id={Id}", issue.Id);
        return new IssueResponse { Issue = IssueMapper.ToDetailDto(issue) };
    }

    public override async Task<DeleteIssueResponse> DeleteIssue(
        DeleteIssueRequest request, ServerCallContext context)
    {
        var issue = await db.Issues.FindAsync([request.Id], context.CancellationToken)
            ?? throw new RpcException(new Status(StatusCode.NotFound,
                $"課題 ID={request.Id} が見つかりません。"));

        db.Issues.Remove(issue);
        await db.SaveChangesAsync(context.CancellationToken);

        logger.LogInformation("Issue deleted: Id={Id}", issue.Id);
        return new DeleteIssueResponse { Success = true };
    }
}
