using DCP.Helper;
using DCP.Repository.FormGenerator;
using DCP.ViewModel.Form;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Text.Json;

namespace DCP.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FormAPIController : Controller
    {


        private readonly IFormData formAPIRepository;
       

        // GET: FormAPI
        public FormAPIController(IFormData formAPIRepository)
        {
            this.formAPIRepository = formAPIRepository;
        }



        [HttpPost]
        public async Task<ActionResult> ManageLanguages(Languages data)
        {
            return Json((await formAPIRepository.ManageLanguages(data)).Data);
        }

        [HttpPost]
        public async Task<ActionResult> ManageForm(FormTable data)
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
            return Json((await formAPIRepository.GeneratedFormData(data)).Data);
        }


        //[HttpPost]
        //public async Task<ActionResult> AdminGeneratedFormData(Form_DataTable data)
        //{
        //    if (!string.IsNullOrEmpty(data.formfieldDataListTemp) && IsJson(data.formfieldDataListTemp))
        //    {
        //        if (data.action == (int)FormAction.Save)
        //        {
        //            data.formGroupKey = Guid.NewGuid().ToString();
        //            var postDataPairList = JsonConvert.DeserializeObject<List<NameValuePairClass>>(data.formfieldDataListTemp);

        //            if (postDataPairList.Any(x => x.name == "USER_PASSWORD"))
        //            {
        //                var password = postDataPairList.Where(x => x.name == "USER_PASSWORD").FirstOrDefault().value;
        //                var encryptPassword = Aes256CbcEncrypter.Encrypt(password);
        //                var index = postDataPairList.FindIndex(x => x.name == "USER_PASSWORD");
        //                postDataPairList[index] = new NameValuePairClass() { name = "USER_PASSWORD", value = encryptPassword };
        //                data.formfieldDataListTemp = JsonConvert.SerializeObject(postDataPairList);
        //            }

        //            if (postDataPairList.Any(x => x.name == "USER_NAME"))
        //            {
        //                var user_name = postDataPairList.Where(x => x.name == "USER_NAME").FirstOrDefault().value;

        //                var user = await adminService.GetUser(user_name);

        //                if (user.Status)
        //                {
        //                    return Json(new GenerateDynamicFormData() { res = 0, Message = "user name already exist" });
        //                }
        //            }

        //            if (postDataPairList.Any(x => x.name == "USER_EMAIL"))
        //            {
        //                var user_email = postDataPairList.Where(x => x.name == "USER_EMAIL").FirstOrDefault().value;

        //                var user = await adminService.GetUserByEmail(user_email);

        //                if (user.Status)
        //                {
        //                    return Json(new GenerateDynamicFormData() { res = 0, Message = "user email already exist" });
        //                }
        //            }
        //            if (postDataPairList.Any(x => x.name == "USER_PHONE"))
        //            {
        //                var user_phone = postDataPairList.Where(x => x.name == "USER_PHONE").FirstOrDefault().value;

        //                if (!string.IsNullOrEmpty(user_phone))
        //                {
        //                    var user = await adminService.GetUserByPhone(user_phone);

        //                    if (user.Status)
        //                    {
        //                        return Json(new GenerateDynamicFormData() { res = 0, Message = "user phone already exist" });
        //                    }
        //                }
        //            }
        //        }
        //        if (data.action == (int)FormAction.Update)
        //        {
        //            var postDataPairList = JsonConvert.DeserializeObject<List<NameValuePairClass>>(data.formfieldDataListTemp);

        //            if (postDataPairList.Any(x => x.name == "USER_PHONE"))
        //            {
        //                var user_phone = postDataPairList.Where(x => x.name == "USER_PHONE").FirstOrDefault().value;
        //                var user_name = postDataPairList.Where(x => x.name == "USER_NAME").FirstOrDefault().value;

        //                if (!string.IsNullOrEmpty(user_phone))
        //                {
        //                    var user = (await adminService.GetUser(user_name)).Data as IDictionary<string, object>;
        //                    if (user["USER_PHONE"]?.ToString() != user_phone)
        //                    {
        //                        var user_phone_result = await adminService.GetUserByPhone(user_phone);

        //                        if (user_phone_result.Status)
        //                        {
        //                            return Json(new GenerateDynamicFormData() { res = 0, Message = "user phone already exist" });
        //                        }
        //                    }
        //                }
        //            }
        //        }

        //    }
        //    return Json((await formAPIRepository.GeneratedFormData(data)).Data);
        //}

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

        public class NameValuePairClass
        {
            public string name { get; set; }
            public string value { get; set; }
        }
    }
    

}
