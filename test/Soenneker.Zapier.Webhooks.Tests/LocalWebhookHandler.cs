using System.Net;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;

namespace Soenneker.Zapier.Webhooks.Tests;

internal sealed class LocalWebhookHandler : DelegatingHandler
{
    internal string? Body { get; private set; }
    internal string? ContentType { get; private set; }

    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        Body = await request.Content!.ReadAsStringAsync(cancellationToken);
        ContentType = request.Content.Headers.ContentType?.ToString();
        return new HttpResponseMessage(HttpStatusCode.OK) { Content = new StringContent(request.RequestUri!.AbsoluteUri) };
    }
}
