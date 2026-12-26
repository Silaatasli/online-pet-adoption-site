using System.Net;

namespace PetAdoption.Api.Tests;

// PA-22: the API serves three simple pages for applicants (animal list, application form, status).
public class ApplicantPagesTests : IClassFixture<PetAdoptionApiFactory>
{
    private readonly PetAdoptionApiFactory _factory;

    public ApplicantPagesTests(PetAdoptionApiFactory factory)
    {
        _factory = factory;
    }

    [Theory]
    [InlineData("/", "Animals for adoption")]
    [InlineData("/apply.html", "Apply for")]
    [InlineData("/status.html", "My application")]
    public async Task Applicant_page_is_served_and_fits_a_phone_screen(string path, string heading)
    {
        var response = await _factory.CreateClient().GetAsync(path);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("text/html", response.Content.Headers.ContentType?.MediaType);
        var html = await response.Content.ReadAsStringAsync();
        Assert.Contains(heading, html);
        // NFR-4: the page uses the phone's width instead of a desktop width.
        Assert.Contains("width=device-width", html);
    }

    // PA-38: feedback from the final client session (PA-27).
    [Fact]
    public async Task Reason_box_is_bigger_and_the_rejection_reason_has_its_own_style()
    {
        var client = _factory.CreateClient();

        var apply = await client.GetStringAsync("/apply.html");
        var status = await client.GetStringAsync("/status.html");
        var css = await client.GetStringAsync("/style.css");

        Assert.Contains("<textarea id=\"reason\" name=\"reason\" class=\"large\" rows=\"6\">", apply);
        Assert.Contains("textarea.large", css);
        Assert.Contains("rejection-reason", status);
        Assert.Contains(".rejection-reason", css);
    }
}
