using System;
using Microsoft.Kiota.Abstractions.Authentication;
using Microsoft.Kiota.Http.HttpClientLibrary;

namespace Soenneker.Cloudflare.Turnstile.Management.Tests;

public sealed class RequestPathTests
{
    [Test]
    public void Builders_preserve_the_configured_base_url_and_path_parameters()
    {
        using var adapter = new HttpClientRequestAdapter(new AnonymousAuthenticationProvider()) { BaseUrl = "https://example.invalid/custom" };

        Uri widgets = CloudflareTurnstileManagementUtil.BuildWidgets(adapter, "acc").ToGetRequestInformation().URI;
        if (widgets.AbsoluteUri != "https://example.invalid/custom/accounts/acc/challenges/widgets")
            throw new InvalidOperationException($"Unexpected request URI {widgets}");

        Uri widget = CloudflareTurnstileManagementUtil.BuildWidget(adapter, "acc", "site").ToGetRequestInformation().URI;
        if (widget.AbsoluteUri != "https://example.invalid/custom/accounts/acc/challenges/widgets/site")
            throw new InvalidOperationException($"Unexpected request URI {widget}");
    }
}
