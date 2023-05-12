using Dapper;
using DCP.Common;
using DCP.ViewModel.Form;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using RestSharp;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Net.Mail;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;

namespace DCP.Repository.FormGenerator
{
    internal class FormData : IFormData
    {
        int queryTimeoutInSeconds = 240;

        IConfiguration Config;
        private readonly RestClient _client;
        

        public FormData(IConfiguration Config)
        {
            _client = new RestClient(Config.GetSection("AppSettings").GetSection("webapibaseurl").Value);
            this.Config = Config;
        }



        public Task<int> AddAsync(object entity)
        {
            throw new NotImplementedException();
        }

        public Task<int> AddWithParaAsync(object entity)
        {
            throw new NotImplementedException();
        }

        public Task<int> DeleteAsync(int id)
        {
            throw new NotImplementedException();
        }

        public Task<IReadOnlyList<object>> GetAllAsync()
        {
            throw new NotImplementedException();
        }

        public Task<object> GetByIdAsync(int id)
        {
            throw new NotImplementedException();
        }

        public Task<int> GetDataWithParaMeterAsync(object entity)
        {
            throw new NotImplementedException();
        }

        public Task<int> UpdateAsync(object entity)
        {
            throw new NotImplementedException();
        }


        public async Task<AddUpdateDelete<IEnumerable<TabulatorConfigurationsDTO>>> manageTabulatorConfig(TabulatorConfigurationsDTO data)
        {
            try
            {
                
                var request = new RestRequest("api/FormAPI/manageTabulatorConfig", Method.Post) { RequestFormat = DataFormat.Json };
                request.AddBody(data);
                request.AddHeader("content-type", "application/json");
                var response = await _client.ExecuteAsync(request);
                if (response.Content != null)
                {
                    var result = JsonConvert.DeserializeObject<IEnumerable<TabulatorConfigurationsDTO>>(response.Content);
                    if (result != null)
                    {
                        return new AddUpdateDelete<IEnumerable<TabulatorConfigurationsDTO>>() { Status = true, Message ="successs", Data = result };
                    }
                    else
                    {
                        return new AddUpdateDelete<IEnumerable<TabulatorConfigurationsDTO>>() { Status = false, Message = "NotFound" };
                    }
                }
                else
                {
                    return new AddUpdateDelete<IEnumerable<TabulatorConfigurationsDTO>>() { Status = false, Message = "Error" };
                }
            }
            catch (Exception ex)
            {
                return new AddUpdateDelete<IEnumerable<TabulatorConfigurationsDTO>>() { Status = false, Message = ex.Message };
            }
        }

        public async Task<AddUpdateDelete<GetFormRecordListResponseModel>> GetFormRecordList(GenerateDynamicFormData data)
        {
            try
            {
                var request = new RestRequest("api/FormAPI/GetFormRecordList", Method.Post) { RequestFormat = DataFormat.Json };
                request.AddBody(data);
                request.AddHeader("content-type", "application/json");
                var response = await _client.ExecuteAsync(request);
                if (response.Content != null)
                {
                    var result = JsonConvert.DeserializeObject<GetFormRecordListResponseModel>(response.Content);
                    if (result != null)
                    {
                        return new AddUpdateDelete<GetFormRecordListResponseModel>() { Status = true, Message = "Success", Data = result };
                    }
                    else
                    {
                        return new AddUpdateDelete<GetFormRecordListResponseModel>() { Status = false, Message = "NotFound" };
                    }
                }
                else
                {
                    return new AddUpdateDelete<GetFormRecordListResponseModel>() { Status = false, Message = "ErrorMessage" };
                }
            }
            catch (Exception ex)
            {
                return new AddUpdateDelete<GetFormRecordListResponseModel>() { Status = false, Message = ex.Message };
            }
        }

        public async Task<AddUpdateDelete<GenerateDynamicFormData>> GeneratedFormData(Form_DataTable data)
        {
            try
            {
                var request = new RestRequest("api/FormAPI/GeneratedFormData", Method.Post) { RequestFormat = DataFormat.Json };
                request.AddBody(data);
                request.AddHeader("content-type", "application/json");
                var response = await _client.ExecuteAsync(request);
                if (response.Content != null)
                {
                    var result = JsonConvert.DeserializeObject<GenerateDynamicFormData>(response.Content);
                    if (result != null)
                    {
                        return new AddUpdateDelete<GenerateDynamicFormData>() { Status = true, Message = "Success", Data = result };
                    }
                    else
                    {
                        return new AddUpdateDelete<GenerateDynamicFormData>() { Status = false, Message = "NotFound" };
                    }
                }
                else
                {
                    return new AddUpdateDelete<GenerateDynamicFormData>() { Status = false, Message = "ErrorMessage" };
                }
            }
            catch (Exception ex)
            {
                return new AddUpdateDelete<GenerateDynamicFormData>() { Status = false, Message = ex.Message };
            }
        }

        public async Task<AddUpdateDelete<GenerateDynamicFormData>> EditEventData(Form_DataTable data)
        {
            try
            {
                var request = new RestRequest("api/FormAPI/EditEventData", Method.Post) { RequestFormat = DataFormat.Json };
                request.AddBody(data);
                request.AddHeader("content-type", "application/json");
                var response = await _client.ExecuteAsync(request);
                if (response.Content != null)
                {
                    var result = JsonConvert.DeserializeObject<GenerateDynamicFormData>(response.Content);
                    if (result != null)
                    {
                        return new AddUpdateDelete<GenerateDynamicFormData>() { Status = true, Message = "Success", Data = result };
                    }
                    else
                    {
                        return new AddUpdateDelete<GenerateDynamicFormData>() { Status = false, Message = "NotFound" };
                    }
                }
                else
                {
                    return new AddUpdateDelete<GenerateDynamicFormData>() { Status = false, Message = "ErrorMessage" };
                }
            }
            catch (Exception ex)
            {
                return new AddUpdateDelete<GenerateDynamicFormData>() { Status = false, Message = ex.Message };
            }
        }


        public async Task<AddUpdateDelete<IEnumerable<FormCalenderReferrenceTable>>> ManageCalenderReferrence(FormCalenderReferrenceTable data)
        {
            try
            {
                var request = new RestRequest("api/FormAPI/ManageCalenderReferrenceNew", Method.Post) { RequestFormat = DataFormat.Json };
                request.AddBody(data);
                request.AddHeader("content-type", "application/json");
                var response = await _client.ExecuteAsync(request);
                if (response.Content != null)
                {
                    var result = JsonConvert.DeserializeObject<IEnumerable<FormCalenderReferrenceTable>>(response.Content);
                    if (result != null)
                    {
                        return new AddUpdateDelete<IEnumerable<FormCalenderReferrenceTable>>() { Status = true, Message = "Success", Data = result };
                    }
                    else
                    {
                        return new AddUpdateDelete<IEnumerable<FormCalenderReferrenceTable>>() { Status = false, Message = "NotFound" };
                    }
                }
                else
                {
                    return new AddUpdateDelete<IEnumerable<FormCalenderReferrenceTable>>() { Status = false, Message = "error" };
                }
            }
            catch (Exception ex)
            {
                return new AddUpdateDelete<IEnumerable<FormCalenderReferrenceTable>>() { Status = false, Message = ex.Message };
            }
        }

        public async Task<AddUpdateDelete<List<FormTable>>> ManageForm(FormTable data)
        {
            try
            {
                var request = new RestRequest("api/FormAPI/ManageForm", Method.Post) { RequestFormat = DataFormat.Json };
                request.AddBody(data);
                request.AddHeader("content-type", "application/json");
                var response = await _client.ExecuteAsync(request);
                if (response.Content != null)
                {
                    var result = JsonConvert.DeserializeObject<List<FormTable>>(response.Content);
                    if (result != null)
                    {
                        return new AddUpdateDelete<List<FormTable>>() { Status = true, Data = result };
                    }
                    else
                    {
                        return new AddUpdateDelete<List<FormTable>>() { Status = false, Message = "NotFound" };
                    }
                }
                else
                {
                    return new AddUpdateDelete<List<FormTable>>() { Status = false, Message = "ErrorMessage" };
                }
            }
            catch (Exception ex)
            {
                return new AddUpdateDelete<List<FormTable>>() { Status = false, Data = new List<FormTable>(), Message = ex.Message };
            }
        }


        public async Task<AddUpdateDelete<List<Languages>>> ManageLanguages(Languages data)
        {
            try
            {
                var request = new RestRequest("api/FormAPI/ManageLanguages", Method.Post) { RequestFormat = DataFormat.Json };
                request.AddBody(data);
                request.AddHeader("content-type", "application/json");
                var response = await _client.ExecuteAsync(request);
                if (response.Content != null)
                {
                    var result = JsonConvert.DeserializeObject<List<Languages>>(response.Content);
                    if (result != null)
                    {
                        return new AddUpdateDelete<List<Languages>>() { Status = true, Data = result };
                    }
                    else
                    {
                        return new AddUpdateDelete<List<Languages>>() { Status = false, Message = "NotFound" };
                    }
                }
                else
                {
                    return new AddUpdateDelete<List<Languages>>() { Status = false, Message = "ErrorMessage" };
                }
            }
            catch (Exception ex)
            {
                return new AddUpdateDelete<List<Languages>>() { Status = false, Message = ex.Message };
            }
        }

        public async Task<IEnumerable<FormCalenderReferrenceTable>> getEventDetails(FormCalenderReferrenceTable data)
        {
            try
            {
                var request = new RestRequest("api/FormAPI/getEventDetails", Method.Post) { RequestFormat = DataFormat.Json };
                request.AddBody(data);
                request.AddHeader("content-type", "application/json");
                var response = await _client.ExecuteAsync(request);
                if (response.Content != null)
                {
                    var result = JsonConvert.DeserializeObject<IEnumerable<FormCalenderReferrenceTable>>(response.Content);
                    if (result != null && result.Count() > 0)
                    {
                        return result;
                    }
                }
                else
                {
                    return new List<FormCalenderReferrenceTable>();
                }
                return new List<FormCalenderReferrenceTable>();
            }
            catch (Exception ex)
            {
                return new List<FormCalenderReferrenceTable>();
            }
        }

        public async Task<IEnumerable<calenderSettingsFormDetails>> getCalenderSettingsFormData(calenderSettingsFormDetails data)
        {
            try
            {
                var request = new RestRequest("api/FormAPI/getCalenderSettingsFormData", Method.Post) { RequestFormat = DataFormat.Json };
                request.AddBody(data);
                request.AddHeader("content-type", "application/json");
                var response = await _client.ExecuteAsync(request);
                if (response.Content != null)
                {
                    var result = JsonConvert.DeserializeObject<IEnumerable<calenderSettingsFormDetails>>(response.Content);
                    if (result != null && result.Count() > 0)
                    {
                        return result;
                    }
                }
                else
                {
                    return new List<calenderSettingsFormDetails>();
                }
                return new List<calenderSettingsFormDetails>();
            }
            catch (Exception ex)
            {
                return new List<calenderSettingsFormDetails>();
            }
        }

    }
}
