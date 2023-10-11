using FormGeneratorDTOs.DTOs;
using DCP.DTO.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DCP.DTO.Contract;
using DCP.DTO.Calendar;
using DCP.DTO.Invoice;

namespace DCP.Service.IRepository
{
    public interface IInvoiceService
    {
        Task<AddUpdateDelete> GetAllCustomers();
        Task<AddUpdateDelete> GetInvoiceHeaderDetails(InvoicePDFFGModel model);
        Task<AddUpdateDelete> GetInvoiceClientEndorseDetails(string ContractId);
        Task<AddUpdateDelete> GetAllContractsByClient(string ClientId);
        Task<AddUpdateDelete<List<IDictionary<string, object>>>> GetAllPipeDetailItems(GenerateDynamicFormData data, string ContractId);
        Task<AddUpdateDelete<List<IDictionary<string, object>>>> GetAllInvoiceItems(GenerateDynamicFormData data, string customer, DateTime? fromDate, DateTime? toDate);
        Task<AddUpdateDelete<List<IDictionary<string, object>>>> GetAllInvoicePdf(GenerateDynamicFormData data);
        Task<AddUpdateDelete> GetSingleInvoiceItem(string id);
        Task<AddUpdateDelete> GenerateInvoiceNumber();
        Task<AddUpdateDelete> DeleteInvoiceRows(string Ids);
        Task<AddUpdateDelete> DeleteInvoicePdfRows(string Ids);
        Task<AddUpdateDelete> CreateNewInvoicePDf(InvoicePDFFGModel model);
        Task<AddUpdateDelete> UpdateInvoiceStatus(string id, string Status);
        Task<AddUpdateDelete> UpdateInvoiceItem(InvoiceMaster model, string Status, string ItemType);
        Task<AddUpdateDelete> CreateInvoice(List<InvoiceMaster> model);

    }
}
