using FluentAssertions;
using NSubstitute;
using TheAppHost.Api.Services;
using TheAppHost.Data.Repositories;
using TheAppHost.Shared.Models;

namespace TheAppHost.Tests.Services;

public class ReleasesServiceTests
{
    private readonly IReleasesRepository _repo = Substitute.For<IReleasesRepository>();
    private readonly ReleasesService _sut;

    public ReleasesServiceTests()
    {
        _sut = new ReleasesService(_repo);
    }

    [Fact]
    public async Task GetAllReleasesAsync_MapsToDto_Correctly()
    {
        var releases = new List<AspireRelease>
        {
            new()
            {
                Id = "1",
                Version = "v13.2.0",
                Name = "Aspire 13.2.0",
                Body = "Release notes here",
                HtmlUrl = "https://github.com/dotnet/aspire/releases/tag/v13.2.0",
                PublishedAt = new DateTime(2026, 3, 23),
                IsPrerelease = false
            }
        };

        _repo.GetAllAsync(Arg.Any<CancellationToken>()).Returns(releases);

        var result = await _sut.GetAllReleasesAsync();

        result.Should().HaveCount(1);
        result[0].Version.Should().Be("v13.2.0");
        result[0].IsPrerelease.Should().BeFalse();
        result[0].HtmlUrl.Should().Be("https://github.com/dotnet/aspire/releases/tag/v13.2.0");
    }

    [Fact]
    public async Task GetReleaseAsync_ReturnsNull_WhenVersionNotFound()
    {
        _repo.GetByVersionAsync("v99.0.0", Arg.Any<CancellationToken>())
            .Returns((AspireRelease?)null);

        var result = await _sut.GetReleaseAsync("v99.0.0");

        result.Should().BeNull();
    }
}
