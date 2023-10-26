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
        public FormAPIController(IFormAPIRepository formAPIRepository,IAdminService adminService, ISqlFunction sqlFunction)
        {
            this.formAPIRepository = formAPIRepository;
            this.adminService = adminService;
            this.sqlFunction = sqlFunction;
        }

        [HttpPost]
        public async Task<ActionResult> ManageLanguages(Languages data) {
            return Json( (await formAPIRepository.ManageLanguages(data)).Data);
        }

        [HttpPost]
        public async Task<ActionResult> ManageForm(FormTable data)
        {
            UserIdentity userIdentity = new UserIdentity();
            var UserRole= userIdentity.GetRole();
            if (data.formId == 208484 && !UserRole.Contains("Admin") )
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
                if (clientMaster != null) {
                    string formGroupKey = clientMaster["formGroupKey"]?.ToString();
                    data.formGroupKey = formGroupKey;
                    if (data.OneToManyFormReferrenceList != null)
                    {
                        data.OneToManyFormReferrenceList.ForEach(x => { x.MasterformId = (int)FormSetting.ClientMasterForm;x.formGroupKey = formGroupKey; });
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
            return Json((await formAPIRepository.GetFormRecordList(data)).Data);
        }

        [HttpPost]
        public async Task<ActionResult> GeneratedFormData(Form_DataTable data)
        {
            // for user master
            if (data.formId== 208484 && (data.action==1 || data.action==2))
            {

                UserIdentity userIdentity = new UserIdentity();
                var UserId = userIdentity.GetUserId();

                if(UserId != data.Id && userIdentity.Role != "Admin")
                {
                    return Json(new { Status = false, Message = "Invalid request" });
                }

                var formFieldsDataFrom = JsonConvert.DeserializeObject<IEnumerable<FormFieldList>>(data.formfieldDataListTemp);

                foreach(var item in formFieldsDataFrom)
                {
                    var name=item.name;
                    if(name== "Password_Hash")
                    {
                        item.value = Aes256CbcEncrypter.Encrypt(item.value);
                    }
                }

                var ObjData = JsonConvert.SerializeObject(formFieldsDataFrom);

                data.formfieldDataListTemp=ObjData;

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
                    if (result.res == 1) {
                        orderId = result.Id;
                        orderno = "CR" + orderId.ToString().PadLeft(5, '0');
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

                    UserIdentity user = new UserIdentity();

                    if (postDataPairList.FirstOrDefault(x => x.name == "Updated_User_Id") == null)
                    {
                        postDataPairList.Add(new NameValuePairClass() { name = "Updated_User_Id", value = user.GetUserId().ToString()});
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
                        Customer_No = "CL" + ClientId.ToString().PadLeft(5, '0');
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
                        
                        var updateOrderNoResult = await adminService.updateOperatorReport( result.Id);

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
            var result= (await formAPIRepository.GeneratedFormData(data)).Data;

            if (result.res == 1) { 
            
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