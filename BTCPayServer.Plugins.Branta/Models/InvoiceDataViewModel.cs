using System;
using System.Collections.Generic;
using BTCPayServer.Plugins.Branta.Services;

namespace BTCPayServer.Plugins.Branta.Models;

public class InvoiceDto
{
    public string InvoiceId { get; }
    public DateTimeOffset InvoiceDate { get; }
    public BrantaInvoiceData Data { get; }

    public InvoiceDto(BrantaInvoiceData invoice, string invoiceId, DateTimeOffset invoiceDate)
    {
        Data = invoice;
        InvoiceId = invoiceId;
        InvoiceDate = invoiceDate;
    }
}

public class InvoiceDataViewModel
{
    public List<InvoiceDto> Invoices { get; set; }

    public int CurrentPage { get; set; }

    public string StoreId { get; set; }
}
