using BTCPayServer.Abstractions.Contracts;
using BTCPayServer.Abstractions.Models;
using BTCPayServer.Plugins.Branta.Classes;
using BTCPayServer.Plugins.Branta.Interfaces;
using BTCPayServer.Plugins.Branta.Services;
using Microsoft.Extensions.DependencyInjection;
using System;

namespace BTCPayServer.Plugins.Branta;

public class BrantaPlugin : BaseBTCPayServerPlugin
{
    public override IBTCPayServerPlugin.PluginDependency[] Dependencies { get; } =
    {
        new() { Identifier = nameof(BTCPayServer), Condition = ">=2.0.0" }
    };

    public override void Execute(IServiceCollection services)
    {
        services.AddUIExtension("header-nav", "BrantaPluginHeaderNav");
        services.AddScoped<IBrantaService, BrantaService>();
        services.AddSingleton<IBrantaSettingsService, BrantaSettingsService>();
        services.AddScoped<IInvoiceService, InvoiceService>();
        services.AddHttpClient();
        services.AddScoped<BrantaClient>();
        services.AddUIExtension("checkout-payment-method", "Branta/VerifyWithBranta");
    }
}
