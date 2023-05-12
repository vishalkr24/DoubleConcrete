using FormGeneratorDTOs.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DCP.Repository.FormGenerator
{
    public interface IFormGeneratorRepository
    {
        Task<IEnumerable<FormTable>> ManageForm(FormTable form);
        Task<MasterRouteViewModel> GetRoute(string alias);
        Task<IEnumerable<object>> ManageFormRoles(Form_Roles form);
        Task<IEnumerable<Form_Roles>> ManageFormRolesResp(string connectionString, Form_Roles data);
        //Task<List<IDictionary<string, object>>> GenerateDynamicFormDataGetDetailsResp(string connectionString, GenerateDynamicFormData data, string connectionString2);
        string GetApprovalStatusRepo(string connectionString, string formId, string Id);
        Task<IEnumerable<TabulatorConfigurationsDTO>> ManageTabulatorConfigResp(string connectionString, TabulatorConfigurationsDTO data);
        Task<IEnumerable<FormTable>> ManageFormResp(string connectionString, FormTable data);
        Task<IEnumerable<Form_FieldsTable>> getFormFields(string connectionString, FormTable data);
        Task<IEnumerable<calenderOverlap>> checkOverlap(string connectionString, Form_DataTable data);

        Task<GenerateDynamicFormData> GenerateDynamicFormDataResp(string connectionString, string GoGreenconnectionString, Form_DataTable data);


        Task<formDataHeadersList> getReferralFormFieldsAndDataResp(string connectionString, Form_DataTable data);

        Task<IEnumerable<FormCalenderReferrenceTable>> ManageFormCalenderReferrenceResp(string connectionString, FormCalenderReferrenceTable data);
    }
}
