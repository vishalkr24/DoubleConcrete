using DCP.Common;
using DCP.ViewModel.Form;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DCP.Repository.FormGenerator
{
    public interface IFormData
    {
        Task<object> GetByIdAsync(int id);
        Task<IReadOnlyList<object>> GetAllAsync();
        Task<int> AddAsync(object entity);
        Task<int> UpdateAsync(object entity);
        Task<int> DeleteAsync(int id);
        Task<int> GetDataWithParaMeterAsync(object entity);

        //Task<AddUpdateDelete<IEnumerable<TabulatorConfigurationsDTO>>> manageTabulatorConfig(TabulatorConfigurationsDTO data);
        //Task<AddUpdateDelete<GetFormRecordListResponseModel>> GetFormRecordList(GenerateDynamicFormData data);
        //Task<AddUpdateDelete<GenerateDynamicFormData>> GeneratedFormData(Form_DataTable data);
        //Task<AddUpdateDelete<List<FormTable>>> ManageForm(FormTable data);
        //Task<AddUpdateDelete<List<Languages>>> ManageLanguages(Languages data);
        //Task<AddUpdateDelete<GenerateDynamicFormData>> EditEventData(Form_DataTable data);
        //Task<AddUpdateDelete<IEnumerable<FormCalenderReferrenceTable>>> ManageCalenderReferrence(FormCalenderReferrenceTable data);
        //Task<IEnumerable<FormCalenderReferrenceTable>> getEventDetails(FormCalenderReferrenceTable data);
        //Task<IEnumerable<calenderSettingsFormDetails>> getCalenderSettingsFormData(calenderSettingsFormDetails data);

    }
}
