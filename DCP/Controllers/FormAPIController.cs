using FormGeneratorDTOs.DTOs;
using DCP.Security;
using DCP.Service.IRepository;
using DCP.Utility.Common;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;
using System.Web.Security;

using DCP.DTO.Common;
using Swashbuckle.Swagger;

using Newtonsoft.Json.Linq;
using DocumentFormat.OpenXml.Spreadsheet;
using DCP.Service.Repository;


namespace DCP.Controllers
{
    //[MyAuthorize(Roles = "ADMIN")]
    [Authorize]
    public class FormAPIController : BaseController
    {
        private readonly IFormAPIRepository formAPIRepository;
        private readonly IAdminService adminService;
        private readonly ISqlFunction sqlFunction;

        // GET: FormAPI
        public FormAPIController(IFormAPIRepository formAPIRepository, IAdminService adminService, ISqlFunction sqlFunction)
        {
            this.formAPIRepository = formAPIRepository;
            this.adminService = adminService;
            this.sqlFunction = sqlFunction;
        }

        [HttpPost]
        public async Task<ActionResult> ManageLanguages(Languages data)
        {
            return Json((await formAPIRepository.ManageLanguages(data)).Data);
        }

        [HttpPost]
        public async Task<ActionResult> ManageForm(FormTable data)
        {
            UserIdentity userIdentity = new UserIdentity();
            var UserRole = userIdentity.GetRole();
            if (data.formId == 208484 && !UserRole.Contains("Admin"))
            {

                var UserId = userIdentity.GetUserId();

                if (UserId != data.Id)
                {

                    return Json(new { Status = false, Data = new List<FormTable>(), Message = "Invalied request !" });
                }
            }


            return Json((await formAPIRepository.ManageForm(data)).Data);
        }

        [HttpPost]
        public async Task<ActionResult> ManageOneToManyReferrence(OneToManyFormReferrenceDTO data)
        {
            if (data.formId == (int)FormSetting.ContactPersonMasterForm)
            {
                data.MasterformId = (int)FormSetting.ClientMasterForm;
                var clientMaster = await adminService.GetClientByContactPersonId(data.Id);
                if (clientMaster != null)
                {
                    string formGroupKey = clientMaster["formGroupKey"]?.ToString();
                    data.formGroupKey = formGroupKey;
                    if (data.OneToManyFormReferrenceList != null)
                    {
                        data.OneToManyFormReferrenceList.ForEach(x => { x.MasterformId = (int)FormSetting.ClientMasterForm; x.formGroupKey = formGroupKey; });
                    }
                }
            }
            if (data.formId == (int)FormSetting.SiteContactPersonForm)
            {
                data.MasterformId = (int)FormSetting.ContractForm;
                var contract = await adminService.GetContractBySitePersonId(data.Id);
                if (contract != null)
                {
                    string formGroupKey = contract["formGroupKey"]?.ToString();
                    data.formGroupKey = formGroupKey;
                    if (data.OneToManyFormReferrenceList != null)
                    {
                        data.OneToManyFormReferrenceList.ForEach(x => { x.MasterformId = (int)FormSetting.ContractForm; x.formGroupKey = formGroupKey; });
                    }
                }
            }
            return Json((await formAPIRepository.ManageOneToManyReferrence(data)).Data);
        }

        [HttpPost]
        public async Task<ActionResult> ManageTabOneToMany(Form_Data_OnetomanyTempDTO data)
        {
            return Json(await formAPIRepository.ManageTabOneToMany(data));
        }

        [HttpPost]
        public async Task<ActionResult> ManageFormMultitab(FormTable data)
        {
            return Json((await formAPIRepository.ManageForm(data)).Data);
        }


        [HttpPost]
        public async Task<ActionResult> ManageTicketForm(FormTable data)
        {
            return Json((await formAPIRepository.ManageForm(data)).Data);
        }


        [HttpPost]
        public async Task<ActionResult> GetFormRecordList(GenerateDynamicFormData data)
        {
            var result = (await formAPIRepository.GetFormRecordList(data)).Data;



            if (data.formId == 208495)
            {
                data.formId = 208506;
                data.topicId = 1941;
                var OrderDetailsData = (await formAPIRepository.GetFormRecordList(data)).Data;

                string query = $"select * from Contract_Quotation_1931";
                var quotationData = await sqlFunction.ExecuteSqlQuery(query);

                if (result.data != null && result.data.Count > 0)
                {
                    foreach (var item in result.data)
                    {
                        if (OrderDetailsData.data != null && OrderDetailsData.data.Count > 0)
                        {
                            if (OrderDetailsData.data.Any(x => x["Ticket_Id_Id"]?.ToString() == item["Id"]?.ToString()))
                            {
                                var order = OrderDetailsData.data.FirstOrDefault(x => x["Ticket_Id_Id"]?.ToString() == item["Id"]?.ToString());
                                var pump_category_contract = order["Pump_category_contract"]?.ToString();
                                if (string.IsNullOrEmpty(pump_category_contract))
                                    item.Add("Pump_Category_Contract", "");
                                else
                                    item.Add("Pump_Category_Contract", quotationData.FirstOrDefault(x => x["Id"]?.ToString() == pump_category_contract)?["Item_number"]);
                            }
                            else
                            {
                                item.Add("Pump_Category_Contract", "");
                            }
                        }
                        else
                        {
                            item.Add("Pump_Category_Contract", "");
                        }
                    }
                }

            }

            return Json(result);
        }


        [HttpPost]
        public async Task<ActionResult> GeneratedFormData(Form_DataTable data)
        {
            // for user master
            if (data.formId == 208484 && (data.action == 1 || data.action == 2))
            {

                UserIdentity userIdentity = new UserIdentity();
                var UserId = userIdentity.GetUserId();

                if (UserId != data.Id && userIdentity.Role != "Admin")
                {
                    return Json(new { Status = false, Message = "Invalid request" });
                }

                var formFieldsDataFrom = JsonConvert.DeserializeObject<IEnumerable<FormFieldList>>(data.formfieldDataListTemp);

                foreach (var item in formFieldsDataFrom)
                {
                    var name = item.name;
                    if (name == "Password_Hash")
                    {
                        item.value = Aes256CbcEncrypter.Encrypt(item.value);
                    }
                }

                var ObjData = JsonConvert.SerializeObject(formFieldsDataFrom);

                data.formfieldDataListTemp = ObjData;

            }

            // for item master
            if (data.formId == 208520 && (data.action == 1 || data.action == 2))
            {
                if (data.action == 1)
                {
                    var formFieldsDataFrom = JsonConvert.DeserializeObject<IEnumerable<FormFieldList>>(data.formfieldDataListTemp);

                    string sqlString = $@"select * from Item_master_1955 where Item_number like '%{formFieldsDataFrom.FirstOrDefault(x => x.name == "Item_number").value}%'";

                    var checkResult = await sqlFunction.ExecuteSqlQuery(sqlString);

                    if (checkResult.Count > 0)
                    {
                        return Json(new AddUpdateDelete() { Status = false, Message = "Item already exist with same item number" });
                    }
                }


            }

            var result = (await formAPIRepository.GeneratedFormData(data)).Data;

            if ((data.formId == 208518 || data.formId == 208519) && (data.action == 1 || data.action == 2))
            {
                var formdata = JsonConvert.DeserializeObject<IEnumerable<FormFieldList>>(data.formfieldDataListTemp);
                string Ticket_Id = "";

                foreach (var item in formdata)
                {
                    var name = item.name;
                    if (name == "Ticket_Id")
                    {
                        Ticket_Id = item.value.ToString();
                        break;
                    }
                }

                string sqlString = $@"declare @GasStatus bit
                                        declare @RepairStatus bit
                                        declare @Ticket_Id int
                                        set @Ticket_Id = {Ticket_Id}

                                        set @GasStatus = (select top 1 case when gsr.Status = 'Completed' then 1 else 0 end from Ticket_Master_1926 ticket
                                        left join Ticket_Gas_refill_1953 gsr on gsr.Ticket_Id = ticket.Id
                                        left join Ticket_repair_1954 tr on tr.Ticket_Id = ticket.Id
                                        where ticket.Id = @Ticket_Id
                                        order by gsr.created_at desc)

                                        set @RepairStatus = (select top 1 case when tr.Status = 'Completed' then 1 else 0 end from Ticket_Master_1926 ticket
                                        left join Ticket_Gas_refill_1953 gsr on gsr.Ticket_Id = ticket.Id
                                        left join Ticket_repair_1954 tr on tr.Ticket_Id = ticket.Id
                                        where ticket.Id = @Ticket_Id
                                        order by tr.created_at desc)


                                        if(@GasStatus=1 and @RepairStatus=1)
                                        begin
	                                        update Ticket_Operator_Report_1947 set Status = 'Completed' where Ticket_Id = @Ticket_Id
                                        end
                                        else
                                        begin
	                                        update Ticket_Operator_Report_1947 set Status = 'In request' where Ticket_Id = @Ticket_Id
                                        end";

                var checkResult = await sqlFunction.ExecuteSqlCommandQuery(sqlString);

            }

            return Json(result);
        }


        [HttpPost]
        public async Task<ActionResult> SaveClaimFormEntry(Form_DataTable data)
        {
            if (!string.IsNullOrEmpty(data.formfieldDataListTemp) && IsJson(data.formfieldDataListTemp))
            {
                if (data.action == (int)FormAction.Save)
                {
                    data.formGroupKey = Guid.NewGuid().ToString();
                    var postDataPairList = JsonConvert.DeserializeObject<List<NameValuePairClass>>(data.formfieldDataListTemp);

                    var result = (await formAPIRepository.GeneratedFormData(data)).Data;

                    if (result.res == 1)
                    {
                        UserIdentity userIdentity = new UserIdentity();
                        var UserId = userIdentity.GetUserId();
                        var updateOrderNoResult = await adminService.updateTicketForm(UserId, result.Id);

                        if (updateOrderNoResult.Status)
                        {
                            return Json(result);
                        }
                    }
                }
                if (data.action == (int)FormAction.Update)
                {


                    var result = (await formAPIRepository.GeneratedFormData(data)).Data;

                    if (result.res == 1)
                    {
                        UserIdentity userIdentity = new UserIdentity();
                        var UserId = userIdentity.GetUserId();
                        var updateOrderNoResult = await adminService.updateTicketForm(UserId, result.Id);

                        if (updateOrderNoResult.Status)
                        {
                            return Json(result);
                        }
                    }




                    //return Json(result);
                }
            }
            return Json(null);
        }

        [HttpPost]
        public async Task<ActionResult> ContractFormEntry(Form_DataTable data)
        {
            if (!string.IsNullOrEmpty(data.formfieldDataListTemp) && IsJson(data.formfieldDataListTemp))
            {
                if (data.action == (int)FormAction.Save)
                {
                    data.formGroupKey = Guid.NewGuid().ToString();
                    var postDataPairList = JsonConvert.DeserializeObject<List<NameValuePairClass>>(data.formfieldDataListTemp);

                    var result = (await formAPIRepository.GeneratedFormData(data)).Data;
                    string orderno = "";
                    int orderId = 0;
                    if (result.res == 1)
                    {
                        orderId = result.Id;
                        orderno = "Q" + DateTime.Now.ToString("yyyyMM") + orderId.ToString().PadLeft(3, '0');
                        var updateOrderNoResult = await adminService.updateContractref(orderno, result.Id);

                        if (updateOrderNoResult.Status)
                        {
                            return Json(result);
                        }
                    }
                }

                if (data.action == (int)FormAction.Update)
                {
                    var postDataPairList = JsonConvert.DeserializeObject<List<NameValuePairClass>>(data.formfieldDataListTemp);

                    string sqlQuery = $@"select Contract_Ref from Contract_1922 where Id <> '{data.Id}' and Contract_Ref = '{postDataPairList.FirstOrDefault(x => x.name == "Contract_Ref").value}'";

                    var ContractCheckResult = await sqlFunction.ExecuteSqlQuery(sqlQuery);

                    if (ContractCheckResult.Count > 0)
                    {
                        sqlQuery = $@"declare @contract int
                                        set @contract = cast(substring((select Contract_Ref from Contract_1922 where Id = '{data.Id}'), 3, 6) as int);
                                        declare @maxCount int
                                        set @maxCount = @contract + 20
                                        declare @initialCount int
                                        set @initialCount = case when @contract < 21 then 1 else @contract-20 end;
                                        WITH NumberSequence AS (
                                            SELECT @initialCount AS Number
                                            UNION ALL
                                            SELECT Number + 1
                                            FROM NumberSequence
                                            WHERE Number < @maxCount
                                        ),
                                        cte2 as (
                                        SELECT Number, 'CR' + REPLACE(STR(Number, 5), SPACE(1), '0') as 'Cols', (select Contract_Ref from Contract_1922 where Id = '{data.Id}') as 'Contract'
                                        FROM NumberSequence)
                                        select cte2.Cols, Number, Contract from cte2
                                        left join Contract_1922 f on cte2.Cols = f.Contract_Ref 
                                        where Id is null
                                        order by cols desc
                                        ";

                        var AvailableContracts = await sqlFunction.ExecuteSqlQuery(sqlQuery);

                        int index = 0;

                        string possibleContract = "No suggestions found.";

                        for (int i = 0; i < AvailableContracts.Count; i++)
                        {
                            var x = AvailableContracts[i];
                            string numericCols = new string(x["Cols"].ToString().Where(char.IsDigit).ToArray());
                            string numericContract = new string(x["Contract"].ToString().Where(char.IsDigit).ToArray());
                            if (Convert.ToInt32(numericCols) < Convert.ToInt32(numericContract))
                            {
                                possibleContract = AvailableContracts[i - 1]["Cols"]?.ToString() + ", " + AvailableContracts[i]["Cols"]?.ToString();
                                break;
                            }
                        };

                        return Json(new AddUpdateDelete() { Status = false, Message = "Contract No. already exists. Suggestions: " + possibleContract });
                    }

                    UserIdentity user = new UserIdentity();

                    if (postDataPairList.FirstOrDefault(x => x.name == "Updated_User_Id") == null)
                    {
                        postDataPairList.Add(new NameValuePairClass() { name = "Updated_User_Id", value = user.GetUserId().ToString() });
                    }
                    else
                    {
                        postDataPairList.FirstOrDefault(x => x.name == "Updated_User_Id").value = user.GetUserId().ToString();
                    }
                    data.formfieldDataListTemp = JsonConvert.SerializeObject(postDataPairList);

                    var result = (await formAPIRepository.GeneratedFormData(data)).Data;
                    return Json(result);
                }
            }
            return Json(null);
        }


        [HttpPost]
        public async Task<ActionResult> TicketFormEntry(Form_DataTable data)
        {
            if (!string.IsNullOrEmpty(data.formfieldDataListTemp) && IsJson(data.formfieldDataListTemp))
            {
                if (data.action == (int)FormAction.Save)
                {
                    data.formGroupKey = Guid.NewGuid().ToString();
                    var postDataPairList = JsonConvert.DeserializeObject<List<NameValuePairClass>>(data.formfieldDataListTemp);

                    postDataPairList.Add(new NameValuePairClass() { name = "Status", value = "Draft" });
                    data.formfieldDataListTemp = JsonConvert.SerializeObject(postDataPairList);

                    var result = (await formAPIRepository.GeneratedFormData(data)).Data;
                    string orderno = "";
                    int orderId = 0;
                    if (result.res == 1)
                    {
                        orderId = result.Id;
                        orderno = "T" + orderId.ToString().PadLeft(5, '0');
                        var updateOrderNoResult = await adminService.updateTicketNo(orderno, result.Id);
                        if (updateOrderNoResult.Status)
                        {
                            return Json(result);
                        }
                    }
                }
                if (data.action == (int)FormAction.Update)
                {
                    var result = (await formAPIRepository.GeneratedFormData(data)).Data;
                    return Json(result);
                }
            }
            return Json(null);
        }


        [HttpPost]
        public async Task<ActionResult> ClientFormEntry(Form_DataTable data)
        {
            if (!string.IsNullOrEmpty(data.formfieldDataListTemp) && IsJson(data.formfieldDataListTemp))
            {
                if (data.action == (int)FormAction.Save)
                {
                    data.formGroupKey = Guid.NewGuid().ToString();
                    var postDataPairList = JsonConvert.DeserializeObject<List<NameValuePairClass>>(data.formfieldDataListTemp);

                    var result = (await formAPIRepository.GeneratedFormData(data)).Data;
                    string Customer_No = "";
                    int ClientId = 0;
                    if (result.res == 1)
                    {
                        ClientId = result.Id;
                        Customer_No = ClientId.ToString().PadLeft(5, '0');
                        var updateOrderNoResult = await adminService.updateClientref(Customer_No, result.Id);

                        if (updateOrderNoResult.Status)
                        {
                            return Json(result);
                        }
                    }
                }
                if (data.action == (int)FormAction.Update)
                {


                    var result = (await formAPIRepository.GeneratedFormData(data)).Data;
                    return Json(result);
                }
            }
            return Json(null);
        }


        [HttpPost]
        public async Task<ActionResult> SaveOperatorReport(Form_DataTable data)
        {
            if (!string.IsNullOrEmpty(data.formfieldDataListTemp) && IsJson(data.formfieldDataListTemp))
            {
                if (data.action == (int)FormAction.Save)
                {
                    data.formGroupKey = Guid.NewGuid().ToString();
                    var postDataPairList = JsonConvert.DeserializeObject<List<NameValuePairClass>>(data.formfieldDataListTemp);

                    var result = (await formAPIRepository.GeneratedFormData(data)).Data;

                    if (result.res == 1)
                    {

                        var updateOrderNoResult = await adminService.updateOperatorReport(result.Id);

                        if (updateOrderNoResult.Status)
                        {
                            return Json(result);
                        }
                    }
                }
                if (data.action == (int)FormAction.Update)
                {


                    var result = (await formAPIRepository.GeneratedFormData(data)).Data;

                    if (result.res == 1)
                    {

                        var updateOrderNoResult = await adminService.updateOperatorReport(result.Id);

                        if (updateOrderNoResult.Status)
                        {
                            return Json(result);
                        }
                    }

                    return Json(result);
                }
            }
            return Json(null);
        }


        [HttpPost]
        public async Task<ActionResult> ClientEndorse(Form_DataTable data)
        {
            GenerateDynamicFormData result = null;
            if (!string.IsNullOrEmpty(data.formfieldDataListTemp) && IsJson(data.formfieldDataListTemp))
            {
                if (data.action == (int)FormAction.Save)
                {
                    data.formGroupKey = Guid.NewGuid().ToString();
                    var postDataPairList = JsonConvert.DeserializeObject<List<NameValuePairClass>>(data.formfieldDataListTemp);

                    result = (await formAPIRepository.ClientEndorseFormData(data)).Data;

                }
                if (data.action == (int)FormAction.Update)
                {


                    result = (await formAPIRepository.ClientEndorseFormData(data)).Data;
                    return Json(result);
                }
            }
            return Json(result);
        }


        [HttpPost]
        public async Task<ActionResult> UserFormEntry(Form_DataTable data)
        {
            if (!string.IsNullOrEmpty(data.formfieldDataListTemp) && IsJson(data.formfieldDataListTemp))
            {


                var formFieldsDataFrom = JsonConvert.DeserializeObject<IEnumerable<FormFieldList>>(data.formfieldDataListTemp);

                foreach (var item in formFieldsDataFrom)
                {
                    var name = item.name;
                    if (name == "Password_Hash")
                    {
                        item.value = Aes256CbcEncrypter.Encrypt(item.value);
                    }
                }

                var ObjData = JsonConvert.SerializeObject(formFieldsDataFrom);

                data.formfieldDataListTemp = ObjData;

                if (data.action == (int)FormAction.Save)
                {
                    data.formGroupKey = Guid.NewGuid().ToString();
                    var postDataPairList = JsonConvert.DeserializeObject<List<NameValuePairClass>>(data.formfieldDataListTemp);

                    var result = (await formAPIRepository.GeneratedFormData(data)).Data;
                    string Staff_Id = "";
                    int UserId = 0;
                    if (result.res == 1)
                    {
                        UserId = result.Id;
                        Staff_Id = "DCP" + UserId.ToString().PadLeft(5, '0');
                        var updateOrderNoResult = await adminService.updateUserStaffId(Staff_Id, result.Id);

                        if (updateOrderNoResult.Status)
                        {
                            return Json(result);
                        }
                    }
                }
                if (data.action == (int)FormAction.Update)
                {


                    var result = (await formAPIRepository.GeneratedFormData(data)).Data;
                    return Json(result);
                }
            }
            return Json(null);
        }


        [HttpPost]
        public async Task<ActionResult> manageTabulatorConfig(TabulatorConfigurationsDTO data)
        {
            return Json((await formAPIRepository.manageTabulatorConfig(data)).Data);
        }

        [HttpPost]
        public async Task<ActionResult> getReferralFormFieldsAndData(Form_DataTable data)
        {
            return Json(await formAPIRepository.getReferralFormFieldsAndData(data));
        }

        private static bool IsJson(string str)
        {
            try
            {
                JsonDocument.Parse(str);
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }


        [HttpPost]
        public async Task<ActionResult> GeneratedClientContactPerson(Form_DataTable data)
        {
            var result = (await formAPIRepository.GeneratedFormData(data)).Data;

            if (result.res == 1)
            {

            }
            return Json(result);
        }
    }
    public class NameValuePairClass
    {
        public string name { get; set; }
        public string value { get; set; }
    }
}