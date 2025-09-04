#nullable enable
using BTCPayServer.Models.InvoicingModels;
using BTCPayServer.Plugins.Branta.Classes;
using BTCPayServer.Plugins.Branta.Interfaces;
using BTCPayServer.Services.Invoices;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using BTCPayServer.Client.Models;
using BTCPayServer.Events;
using BTCPayServer.Plugins.Branta.Enums;
using BTCPayServer.Plugins.Branta.Models;
using Microsoft.Extensions.Hosting;

namespace BTCPayServer.Plugins.Branta.Services;

public class BrantaInvoiceData
{
    public ServerEnvironment Environment { get; set; }

    public InvoiceDataStatus Status { get; set; }

    public string? FailureReason { get; set; }

    public string? GetVerifyLink(InvoiceEntity invoiceEntity, string activePaymentId)
    {
        if (invoiceEntity.Status != InvoiceStatus.New )
        {
            return null;
        }

        var baseUrl = BrantaSettings.GetBrantaServerUrl(Environment);

        return $"{baseUrl}/{BrantaClient.PaymentVersion}/verify/{activePaymentId}";
    }
}


public class BrantaService(
    ILogger<BrantaService> logger,
    IInvoiceService invoiceService,
    InvoiceRepository invoiceRepository,
    IBrantaSettingsService brantaSettingsService,
    EventAggregator eventAggregator,
    BrantaClient brantaClient) : IBrantaService, IHostedService
{
    private IEventAggregatorSubscription _disposable;

    public async Task<string> CreateInvoiceIfNotExistsAsync(CheckoutModel checkoutModel)
    {
        try
        {
            var inv = await invoiceRepository.GetInvoice(checkoutModel.InvoiceId);
            
            var brantaInfo = inv.Metadata.GetAdditionalData<BrantaInvoiceData?>("branta");
            
            
            brantaInfo.GetVerifyLink(inv, checkoutModel.)
            
            var brantaInvoice = await invoiceService.GetAsync(checkoutModel.InvoiceId) ??
                await CreateInvoiceAsync();

            return brantaInvoice?.GetVerifyLink();
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error Code: B01");
            return null;
        }
    }

    private async Task<InvoiceData> CreateInvoiceAsync(InvoiceEntity btcPayInvoice)
    {
        var sw = Stopwatch.StartNew();


        var brantaSettings = await brantaSettingsService.GetAsync(btcPayInvoice.StoreId);

        
        var brantaInfo = btcPayInvoice.Metadata.GetAdditionalData<BrantaInvoiceData?>("branta");

        if (brantaInfo is null)
        {
            await invoiceRepository.AddSearchTerms(btcPayInvoice.Id, new List<string>([InvoiceService.SearchText]));

            if (!brantaSettings.BrantaEnabled)
            {
                brantaInfo = new BrantaInvoiceData()
                {
                    FailureReason = "Branta is Disabled."
                };
                btcPayInvoice.Metadata.SetAdditionalData("branta", brantaInfo);
                await invoiceRepository.UpdateInvoiceMetadata(btcPayInvoice.Id, btcPayInvoice.StoreId,btcPayInvoice.Metadata.ToJObject());
            }

            else
            {
                brantaInfo = new BrantaInvoiceData()
                {
                    Environment = brantaSettings.ProductionEnabled ? ServerEnvironment.Production : ServerEnvironment.Staging,
                    ExpirationDate = 
                }
                
                var paymentDestinations = btcPayInvoice
                    .GetPaymentPrompts()
                    .Where(pp => pp.Destination != null)
                    .Select(pp => pp.Destination)
                    .ToList();
                
                
                try
                {
                    var orderId = btcPayInvoice.Metadata.OrderId;
                    var description = btcPayInvoice.Metadata.ItemDesc;
                    var descPart = string.IsNullOrWhiteSpace(description) ? "" : $" - {description}";

                    var ttl = (btcPayInvoice.ExpirationTime.AddMinutes(30) - btcPayInvoice.InvoiceTime).TotalSeconds;
                    btcPayInvoice.ExpirationDate = now.AddSeconds(ttl);

                    var paymentRequest = new Classes.PaymentRequest()
                    {
                        payment = new Payment
                        {
                            description = $"Order {orderId}{descPart}",
                            payment = paymentDestinations.First(),
                            alt_payments = [.. paymentDestinations.Skip(1)],
                            ttl = ttl.ToString(),
                            btcPayServerPluginVersion = Helper.GetVersion(),
                            value = ToSats(checkoutModel.OrderAmount)
                        }
                    };

                    await brantaClient.PostPaymentAsync(paymentRequest, brantaSettings);

                    invoiceData.Status = Enums.InvoiceDataStatus.Success;
                }
                catch (BrantaPaymentException ex)
                {
                    invoiceData.FailureReason = ex.Message;
                    invoiceData.Status = Enums.InvoiceDataStatus.Failure;
                }
                catch (Exception ex)
                {
                    invoiceData.FailureReason = "An unknown error occurred.";
                    invoiceData.Status = Enums.InvoiceDataStatus.Failure;
                    logger.LogError(ex, "Error Code: B02");
                }
                
            }
        }
        
        
        

        var now = DateTime.UtcNow;

        

        var invoiceData = new InvoiceData()
        {
            DateCreated = now,
            InvoiceId = btcPayInvoice.Id,
            PaymentId = payments.First(),
            Environment = Enums.ServerEnvironment.Production,
            StoreId = btcPayInvoice.StoreId,
        };

        if (!brantaSettings.BrantaEnabled)
        {
            invoiceData.FailureReason = "Branta is Disabled.";

            invoiceData.ProcessingTime = (int)sw.Elapsed.TotalMilliseconds;
            await invoiceService.AddAsync(invoiceData);

            return null;
        }

     

        invoiceData.ProcessingTime = (int)sw.Elapsed.TotalMilliseconds;
        await invoiceService.AddAsync(invoiceData);

        return invoiceData;
    }

    private static long ToSats(string orderAmount)
    {
        decimal btcAmount = decimal.Parse(orderAmount, CultureInfo.InvariantCulture);

        return (long)(btcAmount * 100_000_000m);
    }

    public async Task StartAsync(CancellationToken cancellationToken)
    {
        _disposable = eventAggregator.SubscribeAsync<InvoiceEvent>(OnInvoiceEvent);
    }

    private async Task OnInvoiceEvent(InvoiceEvent arg)
    {
        if (arg.EventCode == InvoiceEventCode.Created)
        {
            await CreateInvoiceAsync(arg.Invoice);
        }
    }

    public async Task StopAsync(CancellationToken cancellationToken)
    {
        _disposable.Dispose();
    }
}
