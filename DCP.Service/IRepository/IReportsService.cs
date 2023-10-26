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
    public interface IReportsService
    {
        Task<AddUpdateDelete> GetSingleReportDetails(string id);
        Task<AddUpdateDelete> UpdateClaimStatus(string Claim_Id, string Status);
        Task<AddUpdateDelete<List<IDictionary<string, object>>>> GetClaimTransactionReport(GenerateDynamicFormData data);
        Task<AddUpdateDelete<List<IDictionary<string, object>>>> GetGasRefillTransactionReport(GenerateDynamicFormData data);
        Task<AddUpdateDelete<List<IDictionary<string, object>>>> GetRepairTransactionReport(GenerateDynamicFormData data);
        Task<AddUpdateDelete> GetTicketSummaryReport(string fromDate, string toDate);
        Task<AddUpdateDelete> GetPipePerTicketReport(string fromDate, string toDate, string Ticket_Id);
        Task<AddUpdateDelete> GetPipePerContractReport(string fromDate, string toDate, string Contract_Id);
        Task<AddUpdateDelete> GetStaffWorkloadReport(string fromDate, string toDate);
        Task<AddUpdateDelete> GetPumpMachineReport(string fromDate, string toDate);
        Task<AddUpdateDelete> GetOperatorWorkloadReport(string fromDate, string toDate);
        Task<AddUpdateDelete> GetPipeFixerWorkloadReport(string fromDate, string toDate);
        Task<AddUpdateDelete> GetOilRefillWorkloadReport(string fromDate, string toDate);
        Task<AddUpdateDelete> GetMachineWorkloadReport(string fromDate, string toDate);
    }
}
