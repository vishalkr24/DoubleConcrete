
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using FormGeneratorDTOs.DTOs;
using DCP.DTO.Common;
using DCP.DTO.FormAPI;

namespace DCP.Service.IRepository
{
    public interface IFormAPIRepository
    {
        Task<AddUpdateDelete<IEnumerable<TabulatorConfigurationsDTO>>> manageTabulatorConfig(TabulatorConfigurationsDTO data);
        Task<AddUpdateDelete<GetFormRecordListResponseModel>> GetFormRecordList(GenerateDynamicFormData data);
        Task<AddUpdateDelete<GenerateDynamicFormData>> GeneratedFormData(Form_DataTable data);
        Task<AddUpdateDelete<List<FormTable>>> ManageForm(FormTable data);
        Task<AddUpdateDelete<List<FormTable>>> ManageMultitabForm(FormTable data);
        Task<AddUpdateDelete<List<Languages>>> ManageLanguages(Languages data);
        Task<AddUpdateDelete<GenerateDynamicFormData>> EditEventData(Form_DataTable data);
        Task<AddUpdateDelete<IEnumerable<FormCalenderReferrenceTable>>> ManageCalenderReferrence(FormCalenderReferrenceTable data);
        Task<IEnumerable<FormCalenderReferrenceTable>> getEventDetails(FormCalenderReferrenceTable data);
        Task<IEnumerable<calenderSettingsFormDetails>> getCalenderSettingsFormData(calenderSettingsFormDetails data);
        Task<formDataHeadersList> getReferralFormFieldsAndData(Form_DataTable data);
        Task<AddUpdateDelete<IEnumerable<OneToManyFormReferrenceDTO>>> ManageOneToManyReferrence(OneToManyFormReferrenceDTO data);
        Task<AddUpdateDelete<GenerateDynamicFormData>> BulkGeneratedFormData(Form_DataTable data);
        Task<IEnumerable<Form_Data_OnetomanyTempDTO>> ManageTabOneToMany(Form_Data_OnetomanyTempDTO data);
        Task<AddUpdateDelete<GenerateDynamicFormData>> ClientEndorseFormData(Form_DataTable data);
    }
}
