using FluentAssertions;
using NSubstitute;
using TheAppHost.Api.Services;
using TheAppHost.Data.Repositories;
using TheAppHost.Shared.Constants;
using TheAppHost.Shared.DTOs;
using TheAppHost.Shared.Models;

namespace TheAppHost.Tests.Services;

public class SubmissionsServiceTests
{
    private readonly ISubmissionsRepository _repo = Substitute.For<ISubmissionsRepository>();
    private readonly SubmissionsService _sut;

    public SubmissionsServiceTests()
    {
        _sut = new SubmissionsService(_repo);
    }

    [Fact]
    public async Task SubmitAsync_CreatesPendingSubmission_WithCorrectFields()
    {
        var request = new SubmissionRequestDto
        {
            Title = "Great Aspire post",
            Url = "https://example.com/post",
            Description = "A really useful post about Aspire",
            SubmittedBy = "Luce Carter",
            SubmitterEmail = "luce@example.com",
            SuggestedCategory = LinkCategory.Article
        };

        _repo.CreateAsync(Arg.Any<CommunitySubmission>(), Arg.Any<CancellationToken>())
            .Returns(ci => ci.Arg<CommunitySubmission>());

        var result = await _sut.SubmitAsync(request);

        result.Title.Should().Be("Great Aspire post");
        result.Url.Should().Be("https://example.com/post");
        result.SubmittedBy.Should().Be("Luce Carter");
        result.Status.Should().Be(SubmissionStatus.Pending);
        result.SubmittedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(5));
    }

    [Fact]
    public async Task ApproveAsync_CallsRepository_WithApprovedStatus()
    {
        await _sut.ApproveAsync("abc123");

        await _repo.Received(1)
            .UpdateStatusAsync("abc123", SubmissionStatus.Approved, Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task RejectAsync_CallsRepository_WithRejectedStatus()
    {
        await _sut.RejectAsync("abc123");

        await _repo.Received(1)
            .UpdateStatusAsync("abc123", SubmissionStatus.Rejected, Arg.Any<CancellationToken>());
    }
}
