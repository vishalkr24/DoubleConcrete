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
using Newtonsoft.Json.Linq;

namespace DCP.Controllers
{
    [MyAuthorize(Roles = "ADMIN")]
    public class FormAPIController : Controller
    {
        private readonly IFormAPIRepository formAPIRepository;
        private readonly IAdminService adminService;

        // GET: FormAPI
        public FormAPIController(IFormAPIRepository formAPIRepository,IAdminService adminService)
        {
            this.formAPIRepository = formAPIRepository;
            this.adminService = adminService;
        }

        [HttpPost]
        public async Task<ActionResult> ManageLanguages(Languages data) {
            return Json( (await formAPIRepository.ManageLanguages(data)).Data);
        }

        [HttpPost]
        public async Task<ActionResult> ManageForm(FormTable data)
        {
            return Json((await formAPIRepository.ManageForm(data)).Data);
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
            if (data.formId== 208484)
            {
               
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
            
            
            return Json((await formAPIRepository.GeneratedFormData(data)).Data);
        }
        
        
        [HttpPost]
        public async Task<ActionResult> AdminGeneratedFormData(Form_DataTable data)
        {
            if (!string.IsNullOrEmpty(data.formfieldDataListTemp) && IsJson(data.formfieldDataListTemp))
            {
                if (data.action == (int)FormAction.Save)
                {
                    data.formGroupKey=Guid.NewGuid().ToString();
                    var postDataPairList = JsonConvert.DeserializeObject<List<NameValuePairClass>>(data.formfieldDataListTemp);

                    if (postDataPairList.Any(x => x.name == "USER_PASSWORD"))
                    {
                        var password = postDataPairList.Where(x => x.name == "USER_PASSWORD").FirstOrDefault().value;
                        var encryptPassword = Aes256CbcEncrypter.Encrypt(password);
                        var index = postDataPairList.FindIndex(x => x.name == "USER_PASSWORD");
                        postDataPairList[index] = new NameValuePairClass() { name = "USER_PASSWORD", value = encryptPassword };
                        data.formfieldDataListTemp = JsonConvert.SerializeObject(postDataPairList);
                    }

                    if (postDataPairList.Any(x => x.name == "USER_NAME"))
                    {
                        var user_name = postDataPairList.Where(x => x.name == "USER_NAME").FirstOrDefault().value;

                        var user = await adminService.GetUser(user_name);

                        if (user.Status)
                        {
                            return Json(new GenerateDynamicFormData() { res = 0, Message = "user name already exist" });
                        }
                    }

                    if (postDataPairList.Any(x => x.name == "USER_EMAIL"))
                    {
                        var user_email = postDataPairList.Where(x => x.name == "USER_EMAIL").FirstOrDefault().value;

                        var user = await adminService.GetUserByEmail(user_email);

                        if (user.Status)
                        {
                            return Json(new GenerateDynamicFormData() { res = 0, Message = "user email already exist" });
                        }
                    }
                    if (postDataPairList.Any(x => x.name == "USER_PHONE"))
                    {
                        var user_phone = postDataPairList.Where(x => x.name == "USER_PHONE").FirstOrDefault().value;

                        if (!string.IsNullOrEmpty(user_phone))
                        {
                            var user = await adminService.GetUserByPhone(user_phone);

                            if (user.Status)
                            {
                                return Json(new GenerateDynamicFormData() { res = 0, Message = "user phone already exist" });
                            }
                        }
                    }
                }
                if (data.action == (int)FormAction.Update)
                {
                    var postDataPairList = JsonConvert.DeserializeObject<List<NameValuePairClass>>(data.formfieldDataListTemp);

                    if (postDataPairList.Any(x => x.name == "USER_PHONE"))
                    {
                        var user_phone = postDataPairList.Where(x => x.name == "USER_PHONE").FirstOrDefault().value;
                        var user_name = postDataPairList.Where(x => x.name == "USER_NAME").FirstOrDefault().value;

                        if (!string.IsNullOrEmpty(user_phone))
                        {
                            var user = (await adminService.GetUser(user_name)).Data as IDictionary<string,object>;
                            if (user["USER_PHONE"]?.ToString() != user_phone)
                            {
                                var user_phone_result = await adminService.GetUserByPhone(user_phone);

                                if (user_phone_result.Status)
                                {
                                    return Json(new GenerateDynamicFormData() { res = 0, Message = "user phone already exist" });
                                }
                            }
                        }
                    }
                }

            }
            return Json((await formAPIRepository.GeneratedFormData(data)).Data);
        }

        [HttpPost]
        public async Task<ActionResult> manageTabulatorConfig(TabulatorConfigurationsDTO data)
        {
            return Json((await formAPIRepository.manageTabulatorConfig(data)).Data);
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
    }
    public class NameValuePairClass
    {
        public string name { get; set; }
        public string value { get; set; }
    }
}