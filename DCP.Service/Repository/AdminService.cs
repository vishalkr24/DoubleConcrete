using Dapper;
using FormGeneratorDTOs.DTOs;
using DCP.DTO.Common;
using DCP.Service.IRepository;
using DCP.Utility.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Mvc;
using DCP.DTO.Contract;
using System.Reflection;
using Microsoft.IdentityModel.Tokens;
using Newtonsoft.Json;

namespace DCP.Service.Repository
{
    public class AdminService:IAdminService
    {
        private readonly ISqlFunction sqlFunction;
        private readonly IFormAPIRepository formAPIRepository;

        public AdminService(ISqlFunction sqlFunction,IFormAPIRepository formAPIRepository)
        {
            this.sqlFunction = sqlFunction;
            this.formAPIRepository = formAPIRepository;
        }

        

        #region Admin User validation Check

        public async Task<AddUpdateDelete> GetUser(string userName)
        {
            try
            {
                string sqlQuery = $@"select u.*,R.Role_Name 
                                    from  UsersMaster_1938  u inner join RoleMaster_1940 R on  u.Role_Id=R.Id where u.User_Name=N'{userName}'";

                var result = await sqlFunction.ExecuteSqlQuery(sqlQuery);
                if (result.Count() > 0)
                {
                    return new AddUpdateDelete() { Status = true, Message = AppMessage.Success,Data=result.FirstOrDefault() };
                }
                else
                {
                    return new AddUpdateDelete() { Status = false, Message = AppMessage.NotFound };
                }
            }
            catch (Exception ex)
            {

                return new AddUpdateDelete() { Status = false, Message = ex.Message };
            }
        }
        public async Task<AddUpdateDelete> GetUserByEmail(string email)
        {
            try
            {
                string sqlQuery = $@"select user_m.Id,user_m.formId,user_m.formGroupKey,user_m.[created_at],user_m.[updated_at],user_m.[created_by],user_m.[updated_by],[USER_NAME],                [USER_EMAIL],[USER_PHONE],[USER_UID],[USER_SOURCE],[IS_ACTIVE],[IS_EMAIL_VERIFIED],
                                [IS_PHONE_VERIFIED],[USER_ROLE],user_role.[ROLE_NAME],[PROFILE_STATUS]
                                from USER_MASTER_1921 user_m 
                                left join [dbo].[USER_ROLE_1924] user_role on user_role.Id=user_m.[USER_ROLE]
                                where [USER_EMAIL]=N'{email}'";

                var result = await sqlFunction.ExecuteSqlQuery(sqlQuery);
                if (result.Count() > 0)
                {
                    return new AddUpdateDelete() { Status = true, Message = AppMessage.Success , Data = result.FirstOrDefault() };
                }
                else
                {
                    return new AddUpdateDelete() { Status = false, Message = AppMessage.NotFound };
                }
            }
            catch (Exception ex)
            {

                return new AddUpdateDelete() { Status = false, Message = ex.Message };
            }
        }

        public async Task<AddUpdateDelete> GetUserByPhone(string phone)
        {
            try
            {
                string sqlQuery = $@"select user_m.Id,user_m.formId,user_m.formGroupKey,user_m.[created_at],user_m.[updated_at],user_m.[created_by],user_m.[updated_by],[USER_NAME],                [USER_EMAIL],[USER_PHONE],[USER_UID],[USER_SOURCE],[IS_ACTIVE],[IS_EMAIL_VERIFIED],
                                [IS_PHONE_VERIFIED],[USER_ROLE],user_role.[ROLE_NAME],[PROFILE_STATUS]
                                from USER_MASTER_1921 user_m 
                                left join [dbo].[USER_ROLE_1924] user_role on user_role.Id=user_m.[USER_ROLE]
                                where [USER_PHONE]=N'{phone}'";

                var result = await sqlFunction.ExecuteSqlQuery(sqlQuery);
                if (result.Count() > 0)
                {
                    return new AddUpdateDelete() { Status = true, Message = AppMessage.Success,Data = result.FirstOrDefault() };
                }
                else
                {
                    return new AddUpdateDelete() { Status = false, Message = AppMessage.NotFound };
                }
            }
            catch (Exception ex)
            {

                return new AddUpdateDelete() { Status = false, Message = ex.Message };
            }
        }

        public async Task<AddUpdateDelete> GetAccessibilityData(string role)
        {
            try
            {
                string sqlQuery = $@"select am.*, pm.Form_Id from Page_Accessibility_Master_1957 am
                                        join RoleMaster_1940 role_m on am.Role_Id = role_m.Id
                                        join Page_Master_1958 pm on pm.Id = am.Page_Id
                                        where role_m.Role_Name = '{role}'";

                var result = await sqlFunction.ExecuteSqlQuery(sqlQuery);
                if (result.Count > 0)
                {
                    return new AddUpdateDelete() { Status = true, Message = AppMessage.Success, Data = result };
                }
                else
                {
                    return new AddUpdateDelete() { Status = false, Message = AppMessage.NotFound };
                }
            }
            catch (Exception ex)
            {

                return new AddUpdateDelete() { Status = false, Message = ex.Message };
            }
        }

        public async Task<AddUpdateDelete> updateContractref(string contractRef, int id)
        {
            try
            {
                string sqlQuery = $@"update Contract_1922 set Contract_Ref='{contractRef}' where Id={id}";

                var result = await sqlFunction.ExecuteSqlCommandQuery(sqlQuery);
                if (result> 0)
                {
                    return new AddUpdateDelete() { Status = true, Message = AppMessage.Success };
                }
                else
                {
                    return new AddUpdateDelete() { Status = false, Message = AppMessage.NotFound };
                }
            }
            catch (Exception ex)
            {

                return new AddUpdateDelete() { Status = false, Message = ex.Message };
            }
        }
        public async Task<AddUpdateDelete> updateTicketNo(string ticketno, int id)
        {
            try
            {
                string sqlQuery = $@"update Ticket_Master_1926 set Ticket_No='{ticketno}' where Id={id}";

                var result = await sqlFunction.ExecuteSqlCommandQuery(sqlQuery);
                if (result > 0)
                {
                    return new AddUpdateDelete() { Status = true, Message = AppMessage.Success };
                }
                else
                {
                    return new AddUpdateDelete() { Status = false, Message = AppMessage.NotFound };
                }
            }
            catch (Exception ex)
            {

                return new AddUpdateDelete() { Status = false, Message = ex.Message };
            }
        }

        public async Task<AddUpdateDelete> AddItemsInContract(ContractItemTemplModel data) {

            try {
                string sqlString = $@"select *from Quotation_Item_templates_1932 where Id={data.TemplateId}";

                var templates = (await sqlFunction.ExecuteSqlQuery(sqlString)).FirstOrDefault();
                if (templates == null)
                {
                    return new AddUpdateDelete() { Status = false, Message = "Template not found" };
                }
                //sqlString = $@"select *from Contract_Template_items_1933 where Quotation_Temp_Id={data.TemplateId}";
                //var templatesItems = await sqlFunction.ExecuteSqlQuery(sqlString);
                //if (templatesItems.Count() == 0)
                //{
                //    return new AddUpdateDelete() { Status = false, Message = "Template items not found" };
                //}

                GenerateDynamicFormData reqRecord = new GenerateDynamicFormData() {
                    action = 32,
                    formId = (int)FormSetting.ContractTemplatesItemsForm,
                    filter = new FilterDTO() { field = "Quotation_Temp_Id", type = "=", value = data.TemplateId.ToString() }
                };
                var templatesItemsResult = (await formAPIRepository.GetFormRecordList(reqRecord)).Data;
                if (templatesItemsResult.data==null || templatesItemsResult.data.Count()==0)
                {
                    return new AddUpdateDelete() { Status = false, Message = "Template items not found" };
                }
                var templatesItems = templatesItemsResult.data;

                List<string> requestList= new List<string>();
                List<string> formGroupKeyListTemp = new List<string>();
                templatesItems.ForEach(template =>
                {
                    var excludeColumns = AppSettings.exclude_columns;
                    IDictionary<string,object> temp= new Dictionary<string,object>();
                    foreach (var key in template.Keys) {
                        if (!excludeColumns.Any(x => x == key)) {
                            temp[key] = template[key];
                        }
                    }
                    temp.Add("Contract_Id", data.ContractId);

                    requestList.Add(CustomMethods.ConvertDicToNameValuePair(temp));
                    formGroupKeyListTemp.Add(Guid.NewGuid().ToString());
                });


                Form_DataTable request = new Form_DataTable();
                request.action = (int)FormAction.Save;
                request.formId = (int)FormSetting.ContractQuotationForm;
                request.MasterFormId = (int)FormSetting.ContractForm;
                request.IsMaxOneRecordPerUser = false;
                request.MasterFormRow = data.ContractId.ToString();
                request.formfieldDataListTempList = requestList.ToArray();
                request.formGroupKeyListTemp= formGroupKeyListTemp.ToArray();
                var formResult = (await formAPIRepository.BulkGeneratedFormData(request)).Data;

                if (formResult.res == 1)
                {
                    return new AddUpdateDelete() { Status = true, Message = formResult.Message };
                }
                else {
                    return new AddUpdateDelete() { Status = false, Message = formResult.Message };
                }
                


            } catch(Exception ex)
            {

                return new AddUpdateDelete() { Status = false, Message = ex.Message };
            }

        }



        public async Task<AddUpdateDelete> AddItemsmasterTemplate(AddItemMasterTotemplateModel data)
        {

            try
            {
                List<IDictionary<string, object>> jsonList = new List<IDictionary<string, object>>(); 
                try {

                    jsonList = JsonConvert.DeserializeObject<List<IDictionary<string, object>>>(data.RequestData);
                } catch(Exception ex)
                {
                    return new AddUpdateDelete() { Status = false, Message = AppMessage.InvaidRequest };
                }
                //Quotation_Temp_Id
                var templatesItems = jsonList;

                List<string> requestList = new List<string>();
                List<string> formGroupKeyListTemp = new List<string>();
                templatesItems.ForEach(template =>
                {
                    //var excludeColumns = AppSettings.exclude_columns;
                    //IDictionary<string, object> temp = new Dictionary<string, object>();
                    //foreach (var key in template.Keys)
                    //{
                    //    if (!excludeColumns.Any(x => x == key))
                    //    {
                    //        temp[key] = template[key];
                    //    }
                    //}
                    //temp.Add("Contract_Id", data.ContractId);
                    IDictionary<string, object> temp = new Dictionary<string, object>();

                    temp.Add("Quotation_Temp_Id", data.TemplateId);
                    temp.Add("Item_Number", template["Item_number"]);
                    temp.Add("Item_Description", template["Item_description"]);
                    temp.Add("Work_Item_Group", template["Item_type"]);
                    temp.Add("Item_Type", template["Item_type"]);
                    temp.Add("Price", 0);
                    temp.Add("Discount", 0);
                    
                    requestList.Add(CustomMethods.ConvertDicToNameValuePair(temp));
                    formGroupKeyListTemp.Add(Guid.NewGuid().ToString());
                });


                Form_DataTable request = new Form_DataTable();
                request.action = (int)FormAction.Save;
                request.formId = (int)FormSetting.ContractTemplatesItemsForm;
                request.MasterFormId = (int)FormSetting.ItemsTemplateForm;
                request.IsMaxOneRecordPerUser = false;
                request.MasterFormRow = data.TemplateId.ToString();
                request.formfieldDataListTempList = requestList.ToArray();
                request.formGroupKeyListTemp = formGroupKeyListTemp.ToArray();
                var formResult = (await formAPIRepository.BulkGeneratedFormData(request)).Data;

                if (formResult.res == 1)
                {
                    return new AddUpdateDelete() { Status = true, Message = formResult.Message };
                }
                else
                {
                    return new AddUpdateDelete() { Status = false, Message = formResult.Message };
                }



            }
            catch (Exception ex)
            {

                return new AddUpdateDelete() { Status = false, Message = ex.Message };
            }

        }

        public async Task<IDictionary<string,object>> GetTicketOtherFormDetails(int id) {

            string sqlString = $@"select *from Ticket_Order_Details_1941 where Ticket_Id={id}";

            var orderDetails=(await sqlFunction.ExecuteSqlQuery(sqlString)).FirstOrDefault();


            sqlString = $@"select *from Operator_1943 where Ticket_Id={id}";

            var operatorDetails = (await sqlFunction.ExecuteSqlQuery(sqlString)).FirstOrDefault();


            sqlString = $@"select *from [Ticket_Operator_Report_1947] where Ticket_Id={id}";

            var ticketOperatorReportDetails = (await sqlFunction.ExecuteSqlQuery(sqlString)).FirstOrDefault();
            

            sqlString = $@"select *from [Trailer_Master_1948] where Ticket_Id={id}";

            var trailerMasterDetails = (await sqlFunction.ExecuteSqlQuery(sqlString)).FirstOrDefault();


            sqlString = $@"select *from [Ticket_part_time_1944] where Ticket_Id={id}";

            var partTimeMasterDetails = (await sqlFunction.ExecuteSqlQuery(sqlString)).FirstOrDefault();


            sqlString = $@"select *from [Ticket_Operator_Report_1947] where Ticket_Id={id}";

            var operatorReportDetails = (await sqlFunction.ExecuteSqlQuery(sqlString)).FirstOrDefault();


            sqlString = $@"select *from [Ticket_Master_1926] where Id={id}";

            var ticketMasterDetails = (await sqlFunction.ExecuteSqlQuery(sqlString)).FirstOrDefault();


            sqlString = $@"select *from [Ticket_Delivery_Master_1950] where Ticket_Id={id}";

            var deliveryMasterDetails = (await sqlFunction.ExecuteSqlQuery(sqlString)).FirstOrDefault();


            sqlString = $@"select *from [Claim_form_1952] where Ticket_Id={id}";

            var claimFormMasterDetails = (await sqlFunction.ExecuteSqlQuery(sqlString)).FirstOrDefault();


            sqlString = $@"select *from [Ticket_Remarks_Master_1945] where Ticket_Id={id}";

            var ticketRemarksMasterDetails = (await sqlFunction.ExecuteSqlQuery(sqlString)).ToList();


            sqlString = $@"select *from [Ticket_Photo_Master_1946] where Ticket_Id={id} order by created_at desc";

            var ticketPhotoMasterDetails = (await sqlFunction.ExecuteSqlQuery(sqlString)).ToList();


            sqlString = $@"select *from [Ticket_Gas_refill_1953] where Ticket_Id={id} order by created_at desc";

            var gasRefillFormMasterDetails = (await sqlFunction.ExecuteSqlQuery(sqlString)).FirstOrDefault();


            sqlString = $@"select *from [Ticket_repair_1954] where Ticket_Id={id} order by created_at desc";

            var repairFormMasterDetails = (await sqlFunction.ExecuteSqlQuery(sqlString)).FirstOrDefault();


            return new { ticketMasterDetails, repairFormMasterDetails, orderDetails, operatorDetails, ticketOperatorReportDetails, trailerMasterDetails, partTimeMasterDetails, operatorReportDetails, deliveryMasterDetails, claimFormMasterDetails, ticketRemarksMasterDetails, ticketPhotoMasterDetails, gasRefillFormMasterDetails }.ToDictionary();
        }

        #endregion
    }
}
