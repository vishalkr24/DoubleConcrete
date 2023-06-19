using FormGeneratorDTOs.DTOs;
using DCP.DTO.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DCP.Service.IRepository
{
    public interface IAdminService
    {
        Task<IDictionary<string, object>> GetDashboardInfo();
        Task<AddUpdateDelete<List<IDictionary<string, object>>>> GetAllSchedule(Form_DataTable data);
        Task<AddUpdateDelete<List<IDictionary<string, object>>>> GetTransactionTableData(GenerateDynamicFormData data);
        Task<AddUpdateDelete<List<IDictionary<string, object>>>> GetAllTransactionTableData();
        Task<AddUpdateDelete<List<IDictionary<string, object>>>> GetForumMaster(ForumMasterFilterViewModel data);
        Task<AddUpdateDelete<List<IDictionary<string, object>>>> GetCounsellorActivity(CllrActivityFilterViewModel data);
        Task<AddUpdateDelete<List<IDictionary<string, object>>>> GetAllCounsellorActivity();
        Task<AddUpdateDelete<List<IDictionary<string, object>>>> GetPaymentHistory(CllrActivityFilterViewModel data);
        Task<AddUpdateDelete<List<IDictionary<string, object>>>> GetAllPaymentHistory();
        Task<AddUpdateDelete<List<IDictionary<string, object>>>> GetAdminUsers(CllrActivityFilterViewModel data);
        Task<AddUpdateDelete<List<IDictionary<string, object>>>> GetAllAdminUsers();
        #region admin user validation check
        Task<AddUpdateDelete> GetUser(string userName);
        Task<AddUpdateDelete> GetUserByEmail(string email);
        Task<AddUpdateDelete> GetUserByPhone(string phone);

        Task<AddUpdateDelete<List<IDictionary<string, object>>>> GetAllCounsellorActivity(int year, int month);

        #endregion

        Task<AddUpdateDelete> updateContractref(string contractRef, int id);
    }
}
