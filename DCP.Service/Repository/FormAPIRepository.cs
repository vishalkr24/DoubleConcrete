using DCP.Service.IRepository;
using Newtonsoft.Json;
using RestSharp;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using FormGeneratorDTOs.DTOs;
using DCP.DTO.Common;
using DCP.DTO.FormAPI;
using System.Web;
using DCP.Utility.Common;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Tab;
using System.Web.UI.WebControls;
using System.Web.Helpers;
using Newtonsoft.Json.Linq;
using Pathoschild.Http.Client.Internal;

namespace DCP.Service.Repository
{
    public class FormAPIRepository : IFormAPIRepository
    {
        private readonly ISqlFunction sqlFunction;
        private readonly RestClient _client;
        private readonly string _url = ConfigurationManager.AppSettings["webapibaseurl"];

        public FormAPIRepository(ISqlFunction sqlFunction)
        {
            _client = new RestClient(_url);
            this.sqlFunction = sqlFunction;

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
                        return new AddUpdateDelete<IEnumerable<TabulatorConfigurationsDTO>>() { Status = true, Message = AppMessage.Success, Data = result };
                    }
                    else
                    {
                        return new AddUpdateDelete<IEnumerable<TabulatorConfigurationsDTO>>() { Status = false, Message = AppMessage.NotFound };
                    }
                }
                else
                {
                    return new AddUpdateDelete<IEnumerable<TabulatorConfigurationsDTO>>() { Status = false, Message = response.ErrorMessage };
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
                        return new AddUpdateDelete<GetFormRecordListResponseModel>() { Status = true, Message = AppMessage.Success, Data = result };
                    }
                    else
                    {
                        return new AddUpdateDelete<GetFormRecordListResponseModel>() { Status = false, Message = AppMessage.NotFound };
                    }
                }
                else
                {
                    return new AddUpdateDelete<GetFormRecordListResponseModel>() { Status = false, Message = response.ErrorMessage };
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
                        return new AddUpdateDelete<GenerateDynamicFormData>() { Status = true, Message = AppMessage.Success, Data = result };
                    }
                    else
                    {
                        return new AddUpdateDelete<GenerateDynamicFormData>() { Status = false, Message = AppMessage.NotFound };
                    }
                }
                else
                {
                    return new AddUpdateDelete<GenerateDynamicFormData>() { Status = false, Message = response.ErrorMessage };
                }
            }
            catch (Exception ex)
            {
                return new AddUpdateDelete<GenerateDynamicFormData>() { Status = false, Message = ex.Message };
            }
        }


        public async Task<AddUpdateDelete<GenerateDynamicFormData>> ClientEndorseFormData(Form_DataTable data)
        {
            try
            {
                  var formFieldsDataFrom = JsonConvert.DeserializeObject<IEnumerable<FormFieldList>>(data.formfieldDataListTemp);


                string sqlQuery = $@"select Text_password from Contract_1922 where Id=28";

                var resultg = await sqlFunction.ExecuteSqlQuery(sqlQuery);


                foreach (var item in formFieldsDataFrom)
                    {
                        var name = item.name;
                        if (name == "Client_password" && item.value == "")
                        {
                            return new AddUpdateDelete<GenerateDynamicFormData>() { Status = false, Message = "Client Password was not correct !" };
                        }
                    }

                  
                    var request = new RestRequest("api/FormAPI/GeneratedFormData", Method.Post) { RequestFormat = DataFormat.Json };
                    request.AddBody(data);
                    request.AddHeader("content-type", "application/json");
                    var response = await _client.ExecuteAsync(request);
                    if (response.Content != null)
                    {
                        var result = JsonConvert.DeserializeObject<GenerateDynamicFormData>(response.Content);
                        if (result != null)
                        {
                            return new AddUpdateDelete<GenerateDynamicFormData>() { Status = true, Message = AppMessage.Success, Data = result };
                        }
                        else
                        {
                            return new AddUpdateDelete<GenerateDynamicFormData>() { Status = false, Message = AppMessage.NotFound };
                        }
                    }
                    else
                    {
                        return new AddUpdateDelete<GenerateDynamicFormData>() { Status = false, Message = response.ErrorMessage };
                    }
                
                
            }
            catch (Exception ex)
            {
                return new AddUpdateDelete<GenerateDynamicFormData>() { Status = false, Message = ex.Message };
            }
        }

        public async Task<AddUpdateDelete<GenerateDynamicFormData>> BulkGeneratedFormData(Form_DataTable data)
        {
            try
            {
                var request = new RestRequest("api/FormAPI/BulkGeneratedFormData", Method.Post) { RequestFormat = DataFormat.Json };
                request.AddBody(data);
                request.AddHeader("content-type", "application/json");
                var response = await _client.ExecuteAsync(request);
                if (response.Content != null)
                {
                    var result = JsonConvert.DeserializeObject<GenerateDynamicFormData>(response.Content);
                    if (result != null)
                    {
                        return new AddUpdateDelete<GenerateDynamicFormData>() { Status = true, Message = AppMessage.Success, Data = result };
                    }
                    else
                    {
                        return new AddUpdateDelete<GenerateDynamicFormData>() { Status = false, Message = AppMessage.NotFound };
                    }
                }
                else
                {
                    return new AddUpdateDelete<GenerateDynamicFormData>() { Status = false, Message = response.ErrorMessage };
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
                        return new AddUpdateDelete<GenerateDynamicFormData>() { Status = true, Message = AppMessage.Success, Data = result };
                    }
                    else
                    {
                        return new AddUpdateDelete<GenerateDynamicFormData>() { Status = false, Message = AppMessage.NotFound };
                    }
                }
                else
                {
                    return new AddUpdateDelete<GenerateDynamicFormData>() { Status = false, Message = response.ErrorMessage };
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
                        return new AddUpdateDelete<IEnumerable<FormCalenderReferrenceTable>>() { Status = true, Message = AppMessage.Success, Data = result };
                    }
                    else
                    {
                        return new AddUpdateDelete<IEnumerable<FormCalenderReferrenceTable>>() { Status = false, Message = AppMessage.NotFound };
                    }
                }
                else
                {
                    return new AddUpdateDelete<IEnumerable<FormCalenderReferrenceTable>>() { Status = false, Message = response.ErrorMessage };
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
                        if (data.formId == 208484 && data.action == 6 && result[0].FormDataToOneListDynamic !=null)
                        {
                            var fromdata = result[0].FormDataToOneListDynamic[0];



                            Dictionary<string, object> dict = new Dictionary<string, object>();

                            foreach (var dataitem in fromdata)
                            {
                                if (dataitem.Key == "Password_Hash")
                                {
                                    var value = Aes256CbcEncrypter.Decrypt(dataitem.Value.ToString());
                                    dict.Add(dataitem.Key, value);
                                }
                                else
                                {
                                    dict.Add(dataitem.Key, dataitem.Value);
                                }
                            }

                            result[0].FormDataToOneListDynamic[0] = dict;

                        }


                        return new AddUpdateDelete<List<FormTable>>() { Status = true, Data = result };
                    }
                    else
                    {
                        return new AddUpdateDelete<List<FormTable>>() { Status = false, Message = AppMessage.NotFound };
                    }
                }
                else
                {
                    return new AddUpdateDelete<List<FormTable>>() { Status = false, Message = response.ErrorMessage };
                }
            }
            catch (Exception ex)
            {
                return new AddUpdateDelete<List<FormTable>>() { Status = false, Data = new List<FormTable>(), Message = ex.Message };
            }
        }


        public async Task<AddUpdateDelete<List<FormTable>>> ManageMultitabForm(FormTable data)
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
                        if (data.formId == 208491 && data.action == 7)
                        {
                            result[0].formContentHTMLTemp = await CreateContractFormAsync(result[0].formContentHTMLTemp);
                        }


                        return new AddUpdateDelete<List<FormTable>>() { Status = true, Data = result };
                    }
                    else
                    {
                        return new AddUpdateDelete<List<FormTable>>() { Status = false, Message = AppMessage.NotFound };
                    }
                }
                else
                {
                    return new AddUpdateDelete<List<FormTable>>() { Status = false, Message = response.ErrorMessage };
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
                        return new AddUpdateDelete<List<Languages>>() { Status = false, Message = AppMessage.NotFound };
                    }
                }
                else
                {
                    return new AddUpdateDelete<List<Languages>>() { Status = false, Message = response.ErrorMessage };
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



        public async Task<AddUpdateDelete<IEnumerable<OneToManyFormReferrenceDTO>>> ManageOneToManyReferrence(OneToManyFormReferrenceDTO data)
        {
            try
            {
                var request = new RestRequest("api/FormAPI/ManageOneToManyReferrence", Method.Post) { RequestFormat = DataFormat.Json };
                request.AddBody(data);
                request.AddHeader("content-type", "application/json");
                var response = await _client.ExecuteAsync(request);
                if (response.Content != null)
                {
                    var result = JsonConvert.DeserializeObject<IEnumerable<OneToManyFormReferrenceDTO>>(response.Content);
                    if (result != null)
                    {
                        return new AddUpdateDelete<IEnumerable<OneToManyFormReferrenceDTO>>() { Status = true, Message = AppMessage.Success, Data = result };
                    }
                    else
                    {
                        return new AddUpdateDelete<IEnumerable<OneToManyFormReferrenceDTO>>() { Status = false, Message = AppMessage.NotFound };
                    }
                }
                else
                {
                    return new AddUpdateDelete<IEnumerable<OneToManyFormReferrenceDTO>>() { Status = false, Message = response.ErrorMessage };
                }
            }
            catch (Exception ex)
            {
                return new AddUpdateDelete<IEnumerable<OneToManyFormReferrenceDTO>>() { Status = false, Message = ex.Message };
            }
        }




        private async Task<string> CreateContractFormAsync(string htmldata)
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("<main class='DCPPagecontent'>");
            sb.Append("<div class='page-breadcrumb d-none d-sm-flex align-items-center mb-3'>");
            sb.Append("		<div class='ms-auto'>");
            sb.Append("			<div class='btn-group'>");
            sb.Append("				<button type = 'button' class='btn btn-info'>Copy Contract</button>");
            sb.Append("			</div>");

            sb.Append("			<div class='btn-group'>");
            sb.Append("				<button type = 'button' class='btn btn-info'>Save</button>");
            sb.Append("			</div>");

            sb.Append("			<div class='btn-group'>");
            sb.Append("				<button type = 'button' class='btn btn-primary'>Submit</button>");
            sb.Append("			</div>");

            sb.Append("		</div>                                                                                                                                                                                                                                                             ");
            sb.Append("	</div>			                                                                                                                                                                                                                                                       ");
            sb.Append("                                                                                                                                                                                                                                                                        ");
            sb.Append("	<div class='row'>                                                                                                                                                                                                                                                      ");
            sb.Append("	<div class='col col-lg-12 tabcont'>                                                                                                                                                                                                                                    ");
            sb.Append("		<h6 class='mb-0 text-uppercase'>Primary Nav Tabs</h6>                                                                                                                                                                                                              ");
            sb.Append("		<hr>                                                                                                                                                                                                                                                               ");
            sb.Append("			<div class='card'>                                                                                                                                                                                                                                             ");
            sb.Append("						<div class='card-body'>                                                                                                                                                                                                                            ");
            sb.Append("							<ul class='nav nav-tabs nav-primary' role='tablist'>                                                                                                                                                                                           ");
            sb.Append("								<li class='nav-item' role='presentation'>                                                                                                                                                                                                  ");
            sb.Append("									<a class='nav-link active' data-bs-toggle='tab' href='#Basic_info' role='tab' aria-selected='true'>                                                                                                                                   ");
            sb.Append("										<div class='d-flex align-items-center'>                                                                                                                                                                                            ");
            //sb.Append("											<div class='tab-icon'><i class='bx bx-home font-18 me-1'></i>                                                                                                                                                                  ");
            //sb.Append("											</div>                                                                                                                                                                                                                         ");
            sb.Append("											<div class='tab-title'>Basic info</div>                                                                                                                                                                                              ");
            sb.Append("										</div>                                                                                                                                                                                                                             ");
            sb.Append("									</a>                                                                                                                                                                                                                                   ");
            sb.Append("								</li>                                                                                                                                                                                                                                      ");
            sb.Append("								<li class='nav-item' role='presentation'>                                                                                                                                                                                                  ");
            sb.Append("									<a class='nav-link' data-bs-toggle='tab' href='#Quotation' role='tab' aria-selected='false' tabindex='-1'>                                                                                                                        ");
            sb.Append("										<div class='d-flex align-items-center'>                                                                                                                                                                                            ");
            //sb.Append("											<div class='tab-icon'><i class='bx bx-user-pin font-18 me-1'></i>                                                                                                                                                              ");
            //sb.Append("											</div>                                                                                                                                                                                                                         ");
            sb.Append("											<div class='tab-title'>Quotation</div>                                                                                                                                                                                           ");
            sb.Append("										</div>                                                                                                                                                                                                                             ");
            sb.Append("									</a>                                                                                                                                                                                                                                   ");
            sb.Append("								</li>                                                                                                                                                                                                                                      ");
            sb.Append("								<li class='nav-item' role='presentation'>                                                                                                                                                                                                  ");
            sb.Append("									<a class='nav-link' data-bs-toggle='tab' href='#Tnc' role='tab' aria-selected='false' tabindex='-1'>                                                                                                                        ");
            sb.Append("										<div class='d-flex align-items-center'>                                                                                                                                                                                            ");
            //sb.Append("											<div class='tab-icon'><i class='bx bx-microphone font-18 me-1'></i>                                                                                                                                                            ");
            //sb.Append("											</div>                                                                                                                                                                                                                         ");
            sb.Append("											<div class='tab-title'>Terms and condition</div>                                                                                                                                                                               ");
            sb.Append("										</div>                                                                                                                                                                                                                             ");
            sb.Append("									</a>                                                                                                                                                                                                                                   ");
            sb.Append("								</li>                                                                                                                                                                                                                                      ");
            sb.Append("								<li class='nav-item' role='presentation'>                                                                                                                                                                                                  ");
            sb.Append("									<a class='nav-link' data-bs-toggle='tab' href='#Material' role='tab' aria-selected='false' tabindex='-1'>                                                                                                                              ");
            sb.Append("										<div class='d-flex align-items-center'>                                                                                                                                                                                            ");
            //sb.Append("											<div class='tab-icon'><i class='bx bx-microphone font-18 me-1'></i>                                                                                                                                                            ");
            // sb.Append("											</div>                                                                                                                                                                                                                         ");
            sb.Append("											<div class='tab-title'>Material</div>                                                                                                                                                                                          ");
            sb.Append("										</div>                                                                                                                                                                                                                             ");
            sb.Append("									</a>                                                                                                                                                                                                                                   ");
            sb.Append("								</li>                                                                                                                                                                                                                                      ");
            sb.Append("							</ul>                                                                                                                                                                                                                                          ");
            sb.Append("							<div class='tab-content py-3'>                                                                                                                                                                                                                 ");
            //Basic Info tab
            sb.Append("<div class='tab-pane fade active show' id='Basic_info' role='tabpanel'>                                                                                                                                                                                                 ");
            sb.Append(htmldata);
            sb.Append("</div>");
            //Quotation tab
            sb.Append("<div class='tab-pane fade' id='Quotation' role='tabpanel'>");
            int FormId = 208500, Action = 4;
            string fromQuo = await GetFormHTmlBYFormId(FormId, Action);
            sb.Append(fromQuo);
            sb.Append("</div>");
            //Terms and confition tab
            sb.Append("<div class='tab-pane fade' id='Tnc' role='tabpanel'>");
            FormId = 208503; Action = 7;
            string fromTNC = await GetFormHTmlBYFormId(FormId, Action);
            sb.Append(fromTNC);
            sb.Append("</div>");
            //Material tab
            sb.Append("<div class='tab-pane fade' id='Material' role='tabpanel'>");
            sb.Append("<p>Etsy mixtape wayfarers, ethical wes anderson tofu before they sold out mcsweeney's organic lomo retro fanny pack lo-fi farm-to-table readymade. Messenger bag gentrify pitchfork tattooed craft beer, iphone skateboard locavore carles etsy salvia banksy hoodie helvetica. DIY synth PBR banksy irony. Leggings gentrify squid 8-bit cred pitchfork. Williamsburg banh mi whatever gluten-free, carles pitchfork biodiesel fixie etsy retro mlkshk vice blog. Scenester cred you probably haven't heard of them, vinyl craft beer blog stumptown.Pitchfork sustainable tofu synth chambray yr.</p>");
            sb.Append("</div>");


            sb.Append("</div>");
            sb.Append("</div>");
            sb.Append("</div>");
            sb.Append("</div>");
            sb.Append("</div>");
            sb.Append("</main>");
            return htmldata = sb.ToString();
        }





        private async Task<string> GetFormHTmlBYFormId(int formId, int action)
        {
            string htmlCont = "";
            FormTable data = new FormTable();
            data.formId = formId;
            data.action = action;
            var request = new RestRequest("api/FormAPI/ManageForm", Method.Post) { RequestFormat = DataFormat.Json };
            request.AddBody(data);
            request.AddHeader("content-type", "application/json");
            var response = await _client.ExecuteAsync(request);
            var result = JsonConvert.DeserializeObject<List<FormTable>>(response.Content);
            if (result != null)
            {

                if (action == 4)
                {
                    StringBuilder Tsb = new StringBuilder();

                    Tsb.Append("<main style='width: 100%;'>");
                    Tsb.Append("<div class='page-breadcrumb d-none d-sm-flex align-items-center mb-3'>");
                    Tsb.Append("<div class='ms-auto'>");
                    Tsb.Append(" <div class='btn-group'>");
                    Tsb.Append(" <button type = 'button' class='btn btn-primary'>PDF</button>");
                    Tsb.Append("</div> ");
                    Tsb.Append(" <div class='btn-group'>");
                    Tsb.Append(" <button type = 'button' class='btn btn-primary'>Add new</button>");
                    Tsb.Append("</div> ");
                    Tsb.Append("</div> ");
                    Tsb.Append("</div> ");
                    Tsb.Append("<div class='card'> ");

                    Tsb.Append("<div class='card-body'>");
                    Tsb.Append("<div class='d-flex align-items-center'>");
                    Tsb.Append("<h5 class='mb-0'>"+ result[0].title + "</h5>");
                    Tsb.Append("<form class='ms-auto position-relative'>");
                    Tsb.Append("<div class='position-absolute top-50 translate-middle-y search-icon px-3'><i class='bi bi-search'></i></div>");
                    Tsb.Append("<input class='form-control ps-5' type='text' placeholder='search'>");
                    Tsb.Append("</form>");
                    Tsb.Append("</div>");
                    Tsb.Append("<div class='table-responsive mt-3'>");
                    Tsb.Append("<table class='table align-middle'>");
                    Tsb.Append("<thead class='table-secondary'>");
                    Tsb.Append("<tr>");
                    Dictionary<string, object> sData = JsonConvert.DeserializeObject<Dictionary<string, object>>(result[0].fields);
                    Dictionary<string, object> sDataTemp = new Dictionary<string, object>();
                    foreach (var pagedata in sData)
                    {
                        Dictionary<string, object>[] fieldClassList1 = JsonConvert.DeserializeObject<Dictionary<string, object>[]>(pagedata.Value.ToString());
                        int colCount = 0;
                        foreach (var field in fieldClassList1)
                        {
                            var FildName = field.Where(x => x.Key == "label").FirstOrDefault().Value.ToString();
                           
                            if(FildName != "Work item Group" && FildName != "Submit" && FildName != "Exit")
                            {
                                if(colCount == 0)
                                {
                                    Tsb.Append("<th>Action</th>");
                                    Tsb.Append("<th>" + FildName + "</th>");
                                }
                                else
                                {
                                    Tsb.Append("<th>" + FildName + "</th>");
                                }
                                
                                colCount++;
                            }
                            
                        }
                    }
                    
                    Tsb.Append("</tr>");
                    Tsb.Append("</thead>");
                    Tsb.Append("<tbody>");
                    Tsb.Append("<tr><td>Empty</td></tr>");
                    //Tsb.Append("<tr><td>1</td><td><div class='d-flex align-items-center gap-3 cursor-pointer'><img src = 'assets/images/avatars/avatar-1.png' class='rounded-circle' width='44' height='44' alt=''><div class=''><p class='mb-0'>Thomas Hardy</p></div></div></td><td>89 Chicago UK</td><td>Chicago</td><td>8574201</td><td>United Kingdom</td><td><div class='table-actions d-flex align-items-center gap-3 fs-6'><a href = 'javascript:;' class='text-primary' data-bs-toggle='tooltip' data-bs-placement='bottom' aria-label='Views'><i class='bi bi-eye-fill'></i></a><a href = 'javascript:;' class='text-warning' data-bs-toggle='tooltip' data-bs-placement='bottom' aria-label='Edit'><i class='bi bi-pencil-fill'></i></a><a href = 'javascript:;' class='text-danger' data-bs-toggle='tooltip' data-bs-placement='bottom' aria-label='Delete'><i class='bi bi-trash-fill'></i></a></div></td></tr>");
                    Tsb.Append("</tbody>");
                    Tsb.Append("</table> ");
                    Tsb.Append("</div>");
                    Tsb.Append("</div>");
                    Tsb.Append("</div>");
                    Tsb.Append("</main>");
                    
                    result[0].formContentHTMLTemp = Tsb.ToString();


                }

                htmlCont = result[0].formContentHTMLTemp;
            }
            return htmlCont;

        }


        public async Task<formDataHeadersList> getReferralFormFieldsAndData(Form_DataTable data)
        {
            try
            {
                var request = new RestRequest("api/FormAPI/getReferralFormFieldsAndData", Method.Post) { RequestFormat = DataFormat.Json };
                request.AddBody(data);
                request.AddHeader("content-type", "application/json");
                var response = await _client.ExecuteAsync(request);
                if (response.Content != null)
                {
                    var result = JsonConvert.DeserializeObject<formDataHeadersList>(response.Content);
                    if (result != null)
                    {
                        return result;
                    }
                }
                else
                {
                    return null;
                }
                return null;
            }
            catch (Exception ex)
            {
                return null;
            }
        }



        public async Task<IEnumerable<Form_Data_OnetomanyTempDTO>> ManageTabOneToMany(Form_Data_OnetomanyTempDTO data)
        {
            try
            {
                var request = new RestRequest("api/FormAPI/ManageTabOneToMany", Method.Post) { RequestFormat = DataFormat.Json };
                request.AddBody(data);
                request.AddHeader("content-type", "application/json");
                var response = await _client.ExecuteAsync(request);
                if (response.Content != null)
                {
                    var result = JsonConvert.DeserializeObject<IEnumerable<Form_Data_OnetomanyTempDTO>>(response.Content);
                    if (result != null)
                    {
                        return result;
                    }
                }
                else
                {
                    return new List<Form_Data_OnetomanyTempDTO>();
                }
                return null;
            }
            catch (Exception ex)
            {
                return new List<Form_Data_OnetomanyTempDTO>();
            }
        }

    }
}
