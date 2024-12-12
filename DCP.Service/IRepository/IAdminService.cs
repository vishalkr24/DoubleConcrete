using FormGeneratorDTOs.DTOs;
using DCP.DTO.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DCP.DTO.Contract;
using DCP.DTO.Calendar;

namespace DCP.Service.IRepository
{
    public interface IAdminService
    {
        #region admin user validation check
        Task<AddUpdateDelete> GetUser(string userName);
        Task<AddUpdateDelete> GetUserByEmail(string email);
        Task<AddUpdateDelete> GetUserByPhone(string phone);
        Task<AddUpdateDelete> AddItemsInContract(ContractItemTemplModel data);
        Task<AddUpdateDelete> UpdateQuotationTemplate(string QuoteId, string Id, string group);
        Task<AddUpdateDelete> UpdateMachineStatus(int MachineId, string Status);
        Task<AddUpdateDelete> AddItemsInContractFromItemMaster(ContractItemsMasterModel data);
        Task<AddUpdateDelete> UpdateQuotationFormRecordOrder(List<Form_DataTable> data);
        #endregion
        Task<AddUpdateDelete<List<IDictionary<string, object>>>> GetItemMaster(GenerateDynamicFormData data);
        Task<AddUpdateDelete<List<IDictionary<string, object>>>> GetContractMasterList(GenerateDynamicFormData data);
        Task<AddUpdateDelete> CopyContract(string ContractId);
        Task<AddUpdateDelete> GetSingleContract(string ContractId);
        Task<AddUpdateDelete> GetPipeDetailsByOrderDetailsId(string OrderDetailsId);
        Task<AddUpdateDelete> UpdateContractPdfPath(string ContractId, string path);
        Task<AddUpdateDelete> GetSingleContractDetailsForPdf(string ContractId, List<ContractQuotationItems> QuotationItems = null);
        Task<AddUpdateDelete> UpdateContractStatus(string ContractId, string Status);
        Task<AddUpdateDelete> GetAccessibilityData(string role);
        Task<AddUpdateDelete> GetAllContractList();
        Task<AddUpdateDelete> GetAllTicketList();
        Task<AddUpdateDelete> DeleteContractMasterItems(string Ids);
        Task<AddUpdateDelete> DeleteContactPerson(string Id);
        Task<AddUpdateDelete> GetPermissionsViewData(string Role_Id);
        Task<AddUpdateDelete> SubmitAccessibilityData(List<IDictionary<string, object>> data);
        Task<AddUpdateDelete> updateContractref(string contractRef, int id);
        Task<AddUpdateDelete> updateTicketNo(string ticketno, int id);
        Task<IDictionary<string, object>> GetTicketOtherFormDetails(int id);
        Task<IDictionary<string, object>> GetContractPhoto(int id); 
         Task<IDictionary<string, object>> getHeaderData(int TicketId);
        Task<IDictionary<string, object>> GetContractMaterials(string ContractId, DateTime? startDate = null, DateTime? EndDate = null, bool filterByContactPerson = false);
        Task<AddUpdateDelete> AddItemsmasterTemplate(AddItemMasterTotemplateModel data);
        Task<AddUpdateDelete> updateClientref(string Customer_No, int id);
        Task<AddUpdateDelete> updateUserStaffId(string Staff_Id, int id);
        Task<AddUpdateDelete<List<IDictionary<string, object>>>> GetMachineList(int pumpType);
        Task<AddUpdateDelete<List<IDictionary<string, object>>>> GetMachineList();
        Task<AddUpdateDelete<List<IDictionary<string, object>>>> GetTicketPipeDetailsList(int id);
        Task<AddUpdateDelete> SavePipeDetailsData(List<PipeDetailsViewModel> model, string OrderDetailsId);
        Task<AddUpdateDelete> AddOrderPipeDetails(AddPipeDetailsModel data);
        Task<AddUpdateDelete<List<IDictionary<string, object>>>> GetMachinePreperOperatorList(int machineId);
        Task<AddUpdateDelete<List<IDictionary<string, object>>>> GetCalendarTicketDetails(CalendarTicketRequestModal data);
        Task<AddUpdateDelete> FilterResourcesForCalendar(List<IDictionary<string, object>> users, DateTime startDate);
        Task<AddUpdateDelete> DeleteTicketRecords(string TicketIds);
        Task<AddUpdateDelete> FilterMachineForCalendar(List<IDictionary<string, object>> users, DateTime startDate);
        Task<AddUpdateDelete> CreateDispatchLog(CalendarDipatchModal data);
        Task<AddUpdateDelete> GetDispatchLog(DateTime startDate);
        Task<AddUpdateDelete> UpdateCalendarMasters(CalendarDipatchModal data, int Type);
        Task<AddUpdateDelete<List<IDictionary<string, object>>>> GetCalendarPerMachineView(CalendarPerMachineRequestModal data);
        Task<AddUpdateDelete<List<IDictionary<string, object>>>> GetCalendarPerStaffView(CalendarPerMachineRequestModal data);
        Task<AddUpdateDelete> updateDispatch(CalendarDispatch data);
        Task<AddUpdateDelete> DispatchAll(CalendarDispatchAll data);
        Task<AddUpdateDelete> updateOperatorReport(int id);
        Task<AddUpdateDelete> updateTicketForm(int UserId, int id);
        Task<AddUpdateDelete> GetPumpCategoryFromContract(int id);

        Task<AddUpdateDelete> UpdateTicketStatus(int TicketId, string Status);

        Task<IDictionary<string, object>> GetContractBySitePersonId(int id);

        Task<IDictionary<string, object>> GetClientByContactPersonId(int id);
        Task<AddUpdateDelete<List<IDictionary<string, object>>>> GetAllContractMasterList();
    }
}
