using System.Net.Http;
using System.Threading.Tasks;
using FreshdeskApi.Client.CommonModels;
using FreshdeskApi.Client.Extensions;
using FreshdeskApi.Client.Tickets.Models;
using FreshdeskApi.Client.Tickets.Requests;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Xunit;

namespace FreshdeskApi.Client.UnitTests.Tickets.Requests;

public class UpdateTicketRequestTests
{
    [Fact]
    public async Task PreservesCustomFieldTypesWhenUpdatingATicket()
    {
        const string json = """{"custom_fields":{"cf_count":42,"cf_active":false,"cf_code":"007","cf_note":null}}""";
        var ticket = JsonConvert.DeserializeObject<Ticket>(json);
        Assert.NotNull(ticket);
        var request = new UpdateTicketRequest(customFields: ticket.CustomFields);

        using var content = request.CreateJsonContent();
        var body = await content.ReadAsStringAsync(TestContext.Current.CancellationToken);

        Assert.True(JToken.DeepEquals(JToken.Parse(json), JToken.Parse(body)), $"Expected {json}, got {body}.");
    }

    [Fact]
    public async Task SendsCustomFieldsAsTextWithAttachments()
    {
        var request = new UpdateTicketRequest(
            customFields: new() { ["cf_count"] = 42, ["cf_note"] = null },
            files: [new FileAttachment { Name = "note.txt", MimeType = "text/plain", FileBytes = [65] }]
        );

        using var content = request.CreateMultipartContent();
        var parts = Assert.IsType<MultipartFormDataContent>(content);
        var count = Assert.Single(parts, part => part.Headers.ContentDisposition?.Name == "custom_fields[cf_count]");
        var note = Assert.Single(parts, part => part.Headers.ContentDisposition?.Name == "custom_fields[cf_note]");

        Assert.Equal("42", await count.ReadAsStringAsync(TestContext.Current.CancellationToken));
        Assert.Equal(string.Empty, await note.ReadAsStringAsync(TestContext.Current.CancellationToken));
    }
}
