using System.Net.Http.Headers;
using System.Security.Claims;
using System.Text;
using System.Text.Encodings.Web;
using Microsoft.AspNetCore.Authentication;
using Microsoft.Extensions.Options;

namespace TheAppHost.Admin;

public class BasicAuthSchemeOptions : AuthenticationSchemeOptions { }

public class BasicAuthHandler(
    IOptionsMonitor<BasicAuthSchemeOptions> options,
    ILoggerFactory logger,
    UrlEncoder encoder,
    IConfiguration config)
    : AuthenticationHandler<BasicAuthSchemeOptions>(options, logger, encoder)
{
    protected override Task<AuthenticateResult> HandleAuthenticateAsync()
    {
        if (!Request.Headers.TryGetValue("Authorization", out var authHeader))
            return Task.FromResult(AuthenticateResult.Fail("Missing Authorization header"));

        try
        {
            var header = AuthenticationHeaderValue.Parse(authHeader!);
            if (!"Basic".Equals(header.Scheme, StringComparison.OrdinalIgnoreCase))
                return Task.FromResult(AuthenticateResult.Fail("Invalid scheme"));

            var credentials = Encoding.UTF8
                .GetString(Convert.FromBase64String(header.Parameter!))
                .Split(':', 2);

            var username = credentials[0];
            var password = credentials[1];

            var expectedUsername = config["Admin:Username"];
            var expectedPassword = config["Admin:Password"];

            if (username != expectedUsername || password != expectedPassword)
                return Task.FromResult(AuthenticateResult.Fail("Invalid credentials"));

            var claims = new[] { new Claim(ClaimTypes.Name, username) };
            var identity = new ClaimsIdentity(claims, Scheme.Name);
            var principal = new ClaimsPrincipal(identity);
            var ticket = new AuthenticationTicket(principal, Scheme.Name);

            return Task.FromResult(AuthenticateResult.Success(ticket));
        }
        catch
        {
            return Task.FromResult(AuthenticateResult.Fail("Invalid Authorization header"));
        }
    }

    protected override Task HandleChallengeAsync(AuthenticationProperties properties)
    {
        Response.Headers.WWWAuthenticate = "Basic realm=\"TheAppHost Admin\"";
        Response.StatusCode = 401;
        return Task.CompletedTask;
    }
}
