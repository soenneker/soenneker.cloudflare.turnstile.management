using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Kiota.Abstractions;
using Soenneker.Cloudflare.OpenApiClient.Accounts.Item.Challenges.Widgets;
using Soenneker.Cloudflare.OpenApiClient.Accounts.Item.Challenges.Widgets.Item;
using Soenneker.Cloudflare.OpenApiClient.Models;
using Soenneker.Cloudflare.Turnstile.Management.Abstract;
using Soenneker.Cloudflare.Utils.Client.Abstract;
using Soenneker.Extensions.Task;
using Soenneker.Extensions.ValueTask;

namespace Soenneker.Cloudflare.Turnstile.Management;

public sealed class CloudflareTurnstileManagementUtil(ICloudflareClientUtil clientUtil) : ICloudflareTurnstileManagementUtil
{
    public async ValueTask<AccountsTurnstileWidgetsList200Response?> List(string accountId, string apiKey, int? page = null, int? perPage = null, string? filter = null, AccountsTurnstileWidgetsListOrderParameter? order = null, AccountsTurnstileWidgetsListDirectionParameter? direction = null, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(accountId);
        ArgumentException.ThrowIfNullOrWhiteSpace(apiKey);
        if (page is < 1) throw new ArgumentOutOfRangeException(nameof(page));
        if (perPage is < 1) throw new ArgumentOutOfRangeException(nameof(perPage));
        cancellationToken.ThrowIfCancellationRequested();
        IRequestAdapter adapter = await clientUtil.GetRequestAdapter(apiKey, cancellationToken).NoSync();
        var builder = BuildWidgets(adapter, accountId);

        if (page is null && perPage is null && filter is null && order is null && direction is null)
            return await builder.GetAsync(cancellationToken: cancellationToken).NoSync();

        // Keep the captured query values off the unfiltered path.
        {
            var queryPage = page;
            var queryPerPage = perPage;
            var queryFilter = filter;
            var queryOrder = order;
            var queryDirection = direction;

            return await builder.GetAsync(config =>
            {
                config.QueryParameters.Page = queryPage;
                config.QueryParameters.PerPage = queryPerPage;
                config.QueryParameters.Filter = queryFilter;
                config.QueryParameters.Order = queryOrder;
                config.QueryParameters.Direction = queryDirection;
            }, cancellationToken).NoSync();
        }
    }

    public async ValueTask<AccountsTurnstileWidgetCreate200Response?> Create(string accountId, string apiKey, AccountsTurnstileWidgetCreateRequest body, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(accountId);
        ArgumentException.ThrowIfNullOrWhiteSpace(apiKey);
        ArgumentNullException.ThrowIfNull(body);
        ValidateSettings(body.Name, body.Domains);
        if (body.Mode is null) throw new ArgumentException("A widget mode is required.", nameof(body));
        cancellationToken.ThrowIfCancellationRequested();
        IRequestAdapter adapter = await clientUtil.GetRequestAdapter(apiKey, cancellationToken).NoSync();
        return await BuildWidgets(adapter, accountId).PostAsync(body, cancellationToken: cancellationToken).NoSync();
    }

    public async ValueTask<AccountsTurnstileWidgetGet200Response?> Get(string accountId, string apiKey, string sitekey, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(accountId);
        ArgumentException.ThrowIfNullOrWhiteSpace(apiKey);
        ArgumentException.ThrowIfNullOrWhiteSpace(sitekey);
        cancellationToken.ThrowIfCancellationRequested();
        IRequestAdapter adapter = await clientUtil.GetRequestAdapter(apiKey, cancellationToken).NoSync();
        return await BuildWidget(adapter, accountId, sitekey).GetAsync(cancellationToken: cancellationToken).NoSync();
    }

    public async ValueTask<AccountsTurnstileWidgetUpdate200Response?> Update(string accountId, string apiKey, string sitekey, AccountsTurnstileWidgetUpdateRequest body, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(accountId);
        ArgumentException.ThrowIfNullOrWhiteSpace(apiKey);
        ArgumentException.ThrowIfNullOrWhiteSpace(sitekey);
        ArgumentNullException.ThrowIfNull(body);
        ValidateSettings(body.Name, body.Domains);
        if (body.Mode is null) throw new ArgumentException("A widget mode is required.", nameof(body));
        cancellationToken.ThrowIfCancellationRequested();
        IRequestAdapter adapter = await clientUtil.GetRequestAdapter(apiKey, cancellationToken).NoSync();
        return await BuildWidget(adapter, accountId, sitekey).PutAsync(body, cancellationToken: cancellationToken).NoSync();
    }

    public async ValueTask<AccountsTurnstileWidgetDelete200Response?> Delete(string accountId, string apiKey, string sitekey, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(accountId);
        ArgumentException.ThrowIfNullOrWhiteSpace(apiKey);
        ArgumentException.ThrowIfNullOrWhiteSpace(sitekey);
        cancellationToken.ThrowIfCancellationRequested();
        IRequestAdapter adapter = await clientUtil.GetRequestAdapter(apiKey, cancellationToken).NoSync();
        return await BuildWidget(adapter, accountId, sitekey).DeleteAsync(cancellationToken: cancellationToken).NoSync();
    }

    public async ValueTask<AccountsTurnstileWidgetRotateSecret200Response?> RotateSecret(string accountId, string apiKey, string sitekey, bool invalidateImmediately = false, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(accountId);
        ArgumentException.ThrowIfNullOrWhiteSpace(apiKey);
        ArgumentException.ThrowIfNullOrWhiteSpace(sitekey);
        cancellationToken.ThrowIfCancellationRequested();
        IRequestAdapter adapter = await clientUtil.GetRequestAdapter(apiKey, cancellationToken).NoSync();
        return await BuildWidget(adapter, accountId, sitekey).Rotate_secret.PostAsync(new AccountsTurnstileWidgetRotateSecretRequest { InvalidateImmediately = invalidateImmediately }, cancellationToken: cancellationToken).NoSync();
    }

    private static void ValidateSettings(string? name, List<string>? domains)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        ArgumentNullException.ThrowIfNull(domains);
        foreach (string domain in domains)
            ArgumentException.ThrowIfNullOrWhiteSpace(domain);
    }

    internal static WidgetsRequestBuilder BuildWidgets(IRequestAdapter adapter, string accountId)
    {
        string baseUrl = adapter.BaseUrl ?? throw new InvalidOperationException("The Cloudflare request adapter has no base URL.");
        return new WidgetsRequestBuilder(new Dictionary<string, object> { ["baseurl"] = baseUrl, ["accountId"] = accountId }, adapter);
    }

    internal static WithSitekeyItemRequestBuilder BuildWidget(IRequestAdapter adapter, string accountId, string sitekey)
    {
        string baseUrl = adapter.BaseUrl ?? throw new InvalidOperationException("The Cloudflare request adapter has no base URL.");
        return new WithSitekeyItemRequestBuilder(new Dictionary<string, object> { ["baseurl"] = baseUrl, ["accountId"] = accountId, ["sitekey"] = sitekey }, adapter);
    }
}
