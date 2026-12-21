using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using Soenneker.Shopify.GraphQlClient;
using Soenneker.Utils.AsyncSingleton;
using Soenneker.Shopify.GraphQlClientUtil.Abstract;
using Soenneker.Shopify.HttpClients.Abstract;

namespace Soenneker.Shopify.GraphQlClientUtil;

/// <inheritdoc cref="IShopifyGraphQlClientUtil" />
public sealed class ShopifyGraphQlClientUtil : IShopifyGraphQlClientUtil
{
    private readonly AsyncSingleton<ShopifyGraphQlClient> _client;

    public ShopifyGraphQlClientUtil(IShopifyGraphQlHttpClient httpClientUtil, IConfiguration _)
    {
        _client = new AsyncSingleton<ShopifyGraphQlClient>(httpClientUtil, static (state, token) =>
        {
            ValueTask<HttpClient> pending = ((IShopifyGraphQlHttpClient)state).Get(token);
            return pending.IsCompletedSuccessfully
                ? new ValueTask<ShopifyGraphQlClient>(new ShopifyGraphQlClient(new GraphQlHttpClient(pending.Result)))
                : AwaitClient(pending);
        });
    }

    private static async ValueTask<ShopifyGraphQlClient> AwaitClient(ValueTask<HttpClient> pending) =>
        new ShopifyGraphQlClient(new GraphQlHttpClient(await pending));

    public ValueTask<ShopifyGraphQlClient> Get(CancellationToken cancellationToken = default)
    {
        return _client.Get(cancellationToken);
    }

    public void Dispose()
    {
        _client.Dispose();
    }

    public ValueTask DisposeAsync()
    {
        return _client.DisposeAsync();
    }
}
