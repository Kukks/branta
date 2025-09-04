using BTCPayServer.Plugins.Branta.Enums;
using BTCPayServer.Plugins.Branta.Models;
using System;
using System.Threading.Tasks;

namespace BTCPayServer.Plugins.Branta.Interfaces;

public interface IInvoiceService
{
    Task<InvoiceDataViewModel> GetAsync(string storeId, int pageSize, int page);

    Task<InvoiceDto> GetAsync(string invoiceId);

    Task<InvoiceDto> AddAsync(InvoiceData invoiceData);
}
