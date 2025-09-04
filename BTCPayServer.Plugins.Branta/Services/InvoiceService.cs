using BTCPayServer.Plugins.Branta.Interfaces;
using BTCPayServer.Plugins.Branta.Models;
using System.Threading.Tasks;
using BTCPayServer.Services.Invoices;
using InvoiceData = BTCPayServer.Plugins.Branta.Data.Domain.InvoiceData;

namespace BTCPayServer.Plugins.Branta.Services;

public class InvoiceService(InvoiceRepository invoiceRepository) : IInvoiceService
{
    
    public  const string  SearchText = "branta";
    public async Task<InvoiceDataViewModel> GetAsync(string storeId, int pageSize, int page)
    {
        
         if (page < 1) page = 1;

         var res = await  invoiceRepository.GetInvoices(new InvoiceQuery
         {
             StoreId = [storeId], OrderByDesc = true, TextSearch = SearchText, Skip = (page - 1) * pageSize,
             Take = pageSize
         });
         
         

        return new InvoiceDataViewModel
        {
            Invoices = invoices,
            CurrentPage = page,
            TotalPages = totalPages
        };
    }

    public async Task<InvoiceData> GetAsync(string invoiceId)
    {
        return await context.Invoice
            .FirstOrDefaultAsync(i => i.InvoiceId == invoiceId);
    }

    public async Task<InvoiceData> AddAsync(InvoiceData invoiceData)
    {
        await context.Invoice.AddAsync(invoiceData);
        await context.SaveChangesAsync();
        return invoiceData;
    }
}
