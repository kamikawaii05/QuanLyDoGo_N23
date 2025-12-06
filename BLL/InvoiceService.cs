using FurnitureManagement.DAL;
using FurnitureManagement.DTO;
using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace FurnitureManagement.BLL
{
    public class InvoiceService
    {
        private readonly InvoiceRepo irepo;

        public InvoiceService()
        {
            irepo = new InvoiceRepo();
        }

        public List<Invoices> GetAllInvoices()
        {
            return irepo.getInvoices();
        }

        public List<Invoices> SearchInvoice(string keyword)
        {
            if (string.IsNullOrWhiteSpace(keyword))
            {
                return irepo.getInvoices();
            }
            return irepo.searchInvoice(keyword);
        }


    }
}