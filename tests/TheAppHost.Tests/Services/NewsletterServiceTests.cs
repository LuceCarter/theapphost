using FluentAssertions;
using NSubstitute;
using TheAppHost.Api.Services;
using TheAppHost.Data.Repositories;
using TheAppHost.Shared.Models;

namespace TheAppHost.Tests.Services;

public class NewsletterServiceTests
{
    private readonly INewsletterRepository _repo = Substitute.For<INewsletterRepository>();
    private readonly NewsletterService _sut;

    public NewsletterServiceTests()
    {
        _sut = new NewsletterService(_repo);
    }

    [Fact]
    public async Task GetAllIssuesAsync_ReturnsSummaryDtos_WithCorrectLinkCount()
    {
        var issues = new List<NewsletterIssue>
        {
            new()
            {
                Id = "1",
                IssueNumber = 1,
                Title = "Issue One",
                Intro = "First issue",
                PublishedAt = new DateTime(2026, 1, 1),
                IsPublished = true,
                Links = [new CuratedLink(), new CuratedLink(), new CuratedLink()],
                Tags = ["aspire", "dotnet"]
            }
        };

        _repo.GetAllPublishedAsync(Arg.Any<CancellationToken>())
            .Returns(issues);

        var result = await _sut.GetAllIssuesAsync();

        result.Should().HaveCount(1);
        result[0].IssueNumber.Should().Be(1);
        result[0].Title.Should().Be("Issue One");
        result[0].LinkCount.Should().Be(3);
        result[0].Tags.Should().BeEquivalentTo(["aspire", "dotnet"]);
    }

    [Fact]
    public async Task GetAllIssuesAsync_ReturnsEmpty_WhenNoIssuesPublished()
    {
        _repo.GetAllPublishedAsync(Arg.Any<CancellationToken>())
            .Returns([]);

        var result = await _sut.GetAllIssuesAsync();

        result.Should().BeEmpty();
    }

    [Fact]
    public async Task CreateIssueAsync_SetsPublishedAtToUtcNow()
    {
        var issue = new NewsletterIssue { Title = "New Issue", Links = [] };
        var before = DateTime.UtcNow;

        _repo.CreateAsync(Arg.Any<NewsletterIssue>(), Arg.Any<CancellationToken>())
            .Returns(ci => ci.Arg<NewsletterIssue>());

        var result = await _sut.CreateIssueAsync(issue);

        result.PublishedAt.Should().BeOnOrAfter(before);
        result.PublishedAt.Should().BeOnOrBefore(DateTime.UtcNow);
    }

    [Fact]
    public async Task GetIssueAsync_ReturnsNull_WhenNotFound()
    {
        _repo.GetByIssueNumberAsync(99, Arg.Any<CancellationToken>())
            .Returns((NewsletterIssue?)null);

        var result = await _sut.GetIssueAsync(99);

        result.Should().BeNull();
    }
}
