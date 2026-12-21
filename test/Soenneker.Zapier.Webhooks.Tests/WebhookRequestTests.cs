using System;
using System.Threading;
using System.Threading.Tasks;
using Soenneker.Dtos.HttpClientOptions;
using Soenneker.Utils.HttpClientCache;

namespace Soenneker.Zapier.Webhooks.Tests;

public sealed class WebhookRequestTests
{
    [Test]
    public async Task Concurrent_destinations_remain_isolated(CancellationToken cancellationToken)
    {
        using var cache = new HttpClientCache();
        var handler = new LocalWebhookHandler();
        await cache.Get(nameof(ZapierWebhookUtil), () => new HttpClientOptions { DelegatingHandlerFactories = [() => handler] }, cancellationToken);
        var util = new ZapierWebhookUtil(cache);
        await Parallel.ForAsync(0, 128, cancellationToken, async (index, token) =>
        {
            string url = $"https://example.invalid/hook/{index % 4}";
            if (await util.Trigger(url, "test", token) != url)
                throw new InvalidOperationException("Unexpected destination.");
        });
    }
}
