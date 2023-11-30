using ClosedXML.Excel;
using DocumentFormat.OpenXml.Office2010.Excel;
using FormGeneratorDTOs.DTOs;
using DCP.DTO.AuthViewModel;
using DCP.DTO.Common;
using DCP.DTO.FormAPI;
using DCP.Security;
using DCP.Service.IRepository;
using DCP.Service.Repository;
using DCP.Utility.Common;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;
using System.Web.Security;
using DCP.DTO.Contract;
using DCP.DTO.Calendar;
using Rotativa;
using iTextSharp.text.pdf;
using iTextSharp.text;
using Aspose.Cells;

namespace DCP.Controllers
{
    //[MyAuthorize(Roles = "ADMIN")]
    [Authorize(Roles = "Superadmin")]
    public class SuperadminController : BaseController
    {

        private readonly IAuthService authService;
        private readonly IAdminService adminService;
        private readonly IFormAPIRepository formAPIRepository;


        // GET: Admin
        public SuperadminController(IAuthService authService, IAdminService adminService, IFormAPIRepository formAPIRepository)
        {

            this.authService = authService;
            this.adminService = adminService;
            this.formAPIRepository = formAPIRepository;

        }
        public ActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public async Task<ActionResult> UploadExcelData()
        {
            try
            {
                var files = Request.Files;
                HttpPostedFileBase file = files["ExcelFile"];

                string filepath = "/MasterUploadData/AllMasterUpload/" + new Guid().ToString() + file.FileName;

                file.SaveAs(Server.MapPath(filepath));

                string dataDir = filepath;

                FileStream fstream = new FileStream(Server.MapPath(dataDir), FileMode.Open);

                Workbook workbook = new Workbook(fstream);

                int i = workbook.Worksheets.Add();

                Worksheet worksheet = workbook.Worksheets[0];

                worksheet.Name = "My Worksheet";
                
                //workbook.Save(dataDir + "output.out.xls");

                fstream.Close();
            }
            catch (Exception ex)
            {

            }
            

            //List<OperatorClaimForm> model = new List<OperatorClaimForm>();

            //for (int i = 0; i < counter; i++)
            //{
            //    HttpPostedFileBase file = files["Amount_recipt_" + i];

            //    string filePath = "";

            //    if (file != null)
            //    {
            //        string folderPath = Server.MapPath("~/ClaimReceipt/" + HttpContext.Request.Form["Ticket_Id_" + i]?.ToString());

            //        if (!Directory.Exists(folderPath))
            //        {
            //            Directory.CreateDirectory(folderPath);
            //        }

            //        filePath = "~/ClaimReceipt/" + HttpContext.Request.Form["Ticket_Id_" + i]?.ToString() + "/Amount_recipt_" + (i + 1) + file.FileName;

            //        file.SaveAs(folderPath + "/Amount_recipt_" + (i + 1) + file.FileName);
            //    }

            //    OperatorClaimForm form = new OperatorClaimForm()
            //    {
            //        Id = HttpContext.Request.Form["Id_" + i]?.ToString(),
            //        Ticket_Id = HttpContext.Request.Form["Ticket_Id_" + i]?.ToString(),
            //        Amount = HttpContext.Request.Form["Amount_" + i]?.ToString(),
            //        End_point = HttpContext.Request.Form["End_point_" + i]?.ToString(),
            //        Start_point = HttpContext.Request.Form["Start_point_" + i]?.ToString(),
            //        Amount_recipt = filePath,
            //        Claim_status = "Pending",
            //        Created_User_Id = User.Identity.Name,
            //        Updated_User_Id = User.Identity.Name,
            //    };

            //    model.Add(form);
            //}



            //var result = await OperatorService.SaveClaimForm(model);
            return Json("");
        }


        [HttpPost]
        public async Task<ActionResult> AddContractQuotatationItems(ContractItemTemplModel data)
        {

            var result = await adminService.AddItemsInContract(data);
            return Json(result);
        }

        [HttpPost]
        public async Task<ActionResult> UpdateQuotationTemplate(string QuoteId, string Id, string group)
        {
            var result = await adminService.UpdateQuotationTemplate(QuoteId, Id, group);
            return Json(result);
        }

        [HttpPost]
        public async Task<ActionResult> UpdateMachineStatus(int MachineId, string Status)
        {
            var result = await adminService.UpdateMachineStatus(MachineId, Status);
            return Json(result);
        }

        [HttpPost]
        public async Task<ActionResult> AddContractQuotatationItemsFromItemMaster(ContractItemsMasterModel data)
        {

            var result = await adminService.AddItemsInContractFromItemMaster(data);
            return Json(result);
        }

        [HttpPost]
        public async Task<ActionResult> CopyContract(string ContractId)
        {
            var result = await adminService.CopyContract(ContractId);
            return Json(result);
        }

        [HttpPost]
        public async Task<ActionResult> GetSingleContract(string ContractId)
        {
            var result = await adminService.GetSingleContract(ContractId);
            return Json(result);
        }

        [HttpPost]
        public async Task<ActionResult> UpdateContractStatus(string ContractId, string Status)
        {
            var result = await adminService.UpdateContractStatus(ContractId, Status);
            return Json(result);
        }

        [HttpPost]
        public async Task<ActionResult> AddItemsmasterTemplate(AddItemMasterTotemplateModel data)
        {

            var result = await adminService.AddItemsmasterTemplate(data);
            return Json(result);
        }

        [HttpPost]
        public async Task<ActionResult> AddOrderPipeDetails(AddPipeDetailsModel data)
        {
            var result = await adminService.AddOrderPipeDetails(data);
            return Json(result);
        }

        [HttpPost]
        public async Task<ActionResult> GetTicketOtherFormDetails(int id)
        {

            var result = await adminService.GetTicketOtherFormDetails(id);
            return Json(result);
        }

        [HttpPost]
        public async Task<ActionResult> GetContractPhoto(int id)
        {

            var result = await adminService.GetContractPhoto(id);
            return Json(result);
        }

        [HttpPost]
        public async Task<ActionResult> GetContractHeaderData(int id)
        {

            var result = await adminService.getHeaderData(id);
            return Json(result);
        }

        [HttpPost]
        public async Task<ActionResult> GetContractMaterials(string ContractId, bool filterByContactPerson = false)
        {
            var result = await adminService.GetContractMaterials(ContractId, filterByContactPerson);
            return Json(result);
        }


        [HttpPost]
        public async Task<ActionResult> GetMachineList(int pumpType)
        {
            var result = await adminService.GetMachineList(pumpType);
            return Json(result);
        }

        [HttpPost]
        public async Task<ActionResult> GetAllContractList()
        {
            var result = await adminService.GetAllContractList();
            return Json(result);
        }

        [HttpPost]
        public async Task<ActionResult> GetAllTicketList()
        {
            var result = await adminService.GetAllTicketList();
            return Json(result);
        }

        [HttpPost]
        public async Task<ActionResult> GetMachinePreperOperatorList(int machineId)
        {

            var result = await adminService.GetMachinePreperOperatorList(machineId);
            return Json(result);
        }


        [HttpPost]
        public async Task<ActionResult> updateDispatch(CalendarDispatch data)
        {
            var result = await adminService.updateDispatch(data);
            return Json(result);
        }

        [HttpPost]
        public async Task<ActionResult> DispatchAll(CalendarDispatchAll data)
        {
            var result = await adminService.DispatchAll(data);
            return Json(result);
        }


        [HttpPost]
        public async Task<ActionResult> GetAllSalesPerson()
        {
            var result = await authService.GetAllUser(FormRole.Sales_person);
            return Json(result);
        }

        [HttpPost]
        public async Task<ActionResult> GetAllOperators()
        {
            var result = await authService.GetAllUser(FormRole.Operator);
            return Json(result);
        }

        [HttpPost]
        public async Task<ActionResult> GetAllPartTimeUsers()
        {
            var result = await authService.GetAllUser(FormRole.Part_time);
            return Json(result);
        }

        [HttpPost]
        public async Task<ActionResult> GetAllTrailerDriver()
        {
            var result = await authService.GetAllUser(FormRole.Trailer_driver);
            return Json(result);
        }



        [HttpPost]
        public async Task<ActionResult> GetTicketPipeDetailsList(int id)
        {
            var result = await adminService.GetTicketPipeDetailsList(id);
            return Json(result);
        }

        [HttpPost]
        public async Task<ActionResult> GetCalendarTicketDetails(CalendarTicketRequestModal data)
        {
            if (ModelState.IsValid)
            {
                return Json(await adminService.GetCalendarTicketDetails(data));
            }
            return Json(new AddUpdateDelete() { Status = false, Message = AppMessage.InvaidRequest });
        }

        [HttpPost]
        public async Task<ActionResult> CreateDispatchLog(CalendarDipatchModal data)
        {
            var result = await adminService.CreateDispatchLog(data);
            return Json(result);
        }

        [HttpPost]
        public async Task<ActionResult> GetDispatchLog(string startDate)
        {
            var result = await adminService.GetDispatchLog(Convert.ToDateTime(startDate));
            return Json(result);
        }

        [HttpPost]
        public async Task<ActionResult> RemoveFromCalendarMasters(CalendarDipatchModal data)
        {
            var result = await adminService.UpdateCalendarMasters(data, 1);
            return Json(result);
        }

        [HttpPost]
        public async Task<ActionResult> RemoveFromDispatchLog(CalendarDipatchModal data)
        {
            var result = await adminService.UpdateCalendarMasters(data, 2);
            return Json(result);
        }

        [HttpPost]
        public async Task<ActionResult> GetCalendarPerMachineView(CalendarPerMachineRequestModal data)
        {
            if (ModelState.IsValid)
            {
                return Json(await adminService.GetCalendarPerMachineView(data));
            }
            return Json(new AddUpdateDelete() { Status = false, Message = AppMessage.InvaidRequest });
        }

        [HttpPost]
        public async Task<ActionResult> GetItemMaster(GenerateDynamicFormData data)
        {
            var locationListData = await adminService.GetItemMaster(data);
            var locationList = locationListData.Data;
            double last_page = 0;
            if (locationList != null && locationList.Count() > 0)
            {
                var singData = locationList.FirstOrDefault();
                var total_records = Convert.ToInt32(singData.Where(x => x.Key == "total_records").FirstOrDefault().Value);
                var size = Convert.ToInt32(singData.Where(x => x.Key == "size").FirstOrDefault().Value);
                double paging = (double)total_records / size;
                last_page = Math.Floor(paging) + 1;
            }

            return Json(new { data = locationList, last_page });
        }

        [HttpPost]
        public async Task<ActionResult> GetContractMasterList(GenerateDynamicFormData data)
        {
            var locationListData = await adminService.GetContractMasterList(data);
            var locationList = locationListData.Data;
            double last_page = 0;
            if (locationList != null && locationList.Count() > 0)
            {
                var singData = locationList.FirstOrDefault();
                var total_records = Convert.ToInt32(singData.Where(x => x.Key == "total_records").FirstOrDefault().Value);
                var size = Convert.ToInt32(singData.Where(x => x.Key == "size").FirstOrDefault().Value);
                double paging = (double)total_records / size;
                last_page = Math.Floor(paging) + 1;
            }

            return Json(new { data = locationList, last_page });
        }

        [HttpGet]
        public async Task<ActionResult> ExportContractMasterList()
        {
            var model = (await adminService.GetAllContractMasterList()).Data;
            DataTable resultDataTable = DictionaryToDataTable.ToDictionary(model);

            using (var workbook = new XLWorkbook())
            {
                var worksheet = workbook.Worksheets.Add(resultDataTable, "Contract Master");
                worksheet.Style.Alignment.WrapText = true;
                worksheet.Columns("A", "V").AdjustToContents();

                using (MemoryStream stream = new MemoryStream())
                {
                    workbook.SaveAs(stream);
                    return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"ContractMaster_{DateTime.Now.ToString("ddMMyyyyHHmmssfff")}.xlsx");
                }
            }
        }


        [HttpPost]
        public async Task<ActionResult> DeleteContractMasterItems(string Ids)
        {
            var result = await adminService.DeleteContractMasterItems(Ids);
            return Json(result);
        }


        [HttpPost]
        public async Task<ActionResult> GetCalendarPerStaffView(CalendarPerMachineRequestModal data)
        {
            if (ModelState.IsValid)
            {
                return Json(await adminService.GetCalendarPerStaffView(data));
            }
            return Json(new AddUpdateDelete() { Status = false, Message = AppMessage.InvaidRequest });
        }


        [HttpPost]
        public async Task<ActionResult> GetAllMachineList(string startDate = null)
        {
            var result = await adminService.GetMachineList();

            if (!string.IsNullOrEmpty(startDate))
            {
                var resultFiltered = await adminService.FilterMachineForCalendar(result.Data, Convert.ToDateTime(startDate));

                return Json(new AddUpdateDelete() { Status = true, Data = resultFiltered.Data });
            }

            return Json(result);
        }


        [HttpPost]
        public async Task<ActionResult> GetCalendarStaffList(string startDate = null)
        {
            var operatorList = await authService.GetAllUser(FormRole.Operator);
            var partTimeUsersList = await authService.GetAllUser(FormRole.Part_time);
            var trailerDriverList = await authService.GetAllUser(FormRole.Trailer_driver);

            operatorList.Data.ForEach(x =>
            {
                x["Role_Id"] = "4";
            });

            partTimeUsersList.Data.ForEach(x =>
            {
                x["Role_Id"] = "5";
            });

            trailerDriverList.Data.ForEach(x =>
            {
                x["Role_Id"] = "7";
            });

            List<IDictionary<string, object>> users = new List<IDictionary<string, object>>();
            if (operatorList.Status)
            {
                operatorList.Data.ForEach(x => x.Add("Role_Type", FormRole.Operator.ToString()));
                users.AddRange(operatorList.Data);

            }

            if (partTimeUsersList.Status)
            {
                partTimeUsersList.Data.ForEach(x => x.Add("Role_Type", FormRole.Part_time.ToString()));
                users.AddRange(partTimeUsersList.Data);

            }

            if (trailerDriverList.Status)
            {
                trailerDriverList.Data.ForEach(x => x.Add("Role_Type", FormRole.Trailer_driver.ToString()));
                users.AddRange(trailerDriverList.Data);

            }


            if (!string.IsNullOrEmpty(startDate))
            {
                var result = await adminService.FilterResourcesForCalendar(users, Convert.ToDateTime(startDate));

                return Json(new AddUpdateDelete() { Status = true, Data = result.Data });
            }


            return Json(new AddUpdateDelete() { Status = true, Data = users });
        }


        [HttpPost]
        public async Task<ActionResult> GetStaffCalendarResourceList()
        {
            var users = await authService.GetAllUser(FormRole.Operator, FormRole.Part_time, FormRole.Trailer_driver);
            return Json(new AddUpdateDelete() { Status = true, Data = users.Data });
        }

        [HttpPost]
        public async Task<ActionResult> DeleteTicketRecords(string TicketIds)
        {

            var result = await adminService.DeleteTicketRecords(TicketIds);
            return Json(result);
        }

        [AllowAnonymous]
        [HttpPost]
        //[ValidateAntiForgeryToken]
        public async Task<ActionResult> ChangeLanguage(int langId, string ReturnUrl)
        {
            switch (langId)
            {
                case 1:
                    ChangeCulture("en", ReturnUrl);
                    break;
                case 2:
                    ChangeCulture("zh-Hant", ReturnUrl);
                    break;
                default:
                    ChangeCulture("en", ReturnUrl);
                    break;
            }

            return RedirectToAction("Index");
        }

        private void ChangeCulture(string lang, string ReturnUrl)
        {
            try
            {
                Response.Cookies.Remove("Language");

                HttpCookie languageCookie = System.Web.HttpContext.Current.Request.Cookies["Language"];

                if (languageCookie == null) languageCookie = new HttpCookie("Language");

                languageCookie.Value = lang;

                languageCookie.Expires = DateTime.Now.AddDays(10);

                Response.SetCookie(languageCookie);

                Response.Redirect(ReturnUrl);
            }
            catch (Exception)
            {

            }
        }

        [HttpPost]
        public async Task<ActionResult> GetPumpCategoryFromContract(int id)
        {
            return Json(await adminService.GetPumpCategoryFromContract(id));
        }

        [HttpPost]
        public async Task<ActionResult> UpdateTicketStatus(int TicketId, string Status)
        {
            return Json(await adminService.UpdateTicketStatus(TicketId, Status));
        }

        [HttpPost]
        public async Task<ActionResult> ContractPdf(string ContractId, string QuotationItems = null)
        {
            //var result = (await adminService.GetSingleContract(ContractId)).Data as IDictionary<string, object>;
            return Json(new AddUpdateDelete() { Status = true, Data = (await GeneratePDF(ContractId, QuotationItems)).Data });
            //if (result.Count > 0)
            //{
            //    if (!string.IsNullOrEmpty(result["Pdf_Path"]?.ToString()))
            //    {
            //        return Json(new AddUpdateDelete() { Status = true, Data = result["Pdf_Path"]?.ToString() });
            //    }
            //    else
            //    {
            //        return Json(new AddUpdateDelete() { Status = true, Data = (await GeneratePDF(ContractId)).Data });
            //    }
            //}
            //else
            //{
            //    return Json(new AddUpdateDelete() { Status = false, Message = "Contract Not Found!" });
            //}
        }

        public async Task<AddUpdateDelete> GeneratePDF(string ContractId, string QuotationItems = null)
        {
            try
            {
                string uid = Guid.NewGuid().ToString();
                List<byte[]> viewDatas = new List<byte[]>();

                var PdfData = (await adminService.GetSingleContractDetailsForPdf(ContractId, QuotationItems)).Data as ContractPdfModel;

                string footer = "--footer-center \"Double Concrete Pump Company Limited\"" + " --footer-line --footer-font-size \"11\" --footer-spacing 2 --footer-font-name \"calibri light\"";

                var BasicInfoPdf = new ViewAsPdf("ContractBasicInfoPdf", PdfData)
                {
                    FileName = PdfData.BasicInfo.Contract_Number + "_" + uid + ".pdf",
                    CustomSwitches = footer
                };

                byte[] viewData = BasicInfoPdf.BuildFile(ControllerContext);

                viewDatas.Add(viewData);

                if (PdfData.Items != null)
                {
                    if (PdfData.Items.Count > 0)
                    {
                        var QuotationPdf = new ViewAsPdf("ContractPdf", PdfData)
                        {
                            FileName = PdfData.BasicInfo.Contract_Number + "_" + uid + ".pdf",
                            CustomSwitches = footer
                        };
                        byte[] viewData2 = QuotationPdf.BuildFile(ControllerContext);
                        viewDatas.Add(viewData2);
                    }
                }

                if (!string.IsNullOrEmpty(PdfData.ContractTermsAndConditions))
                {
                    var TermsPdf = new ViewAsPdf("ContractTermsConditionPdf", PdfData)
                    {
                        FileName = PdfData.BasicInfo.Contract_Number + "_" + uid + ".pdf",
                        CustomSwitches = footer
                    };
                    byte[] viewData2 = TermsPdf.BuildFile(ControllerContext);
                    viewDatas.Add(viewData2);
                }

                byte[] combinedViewData = combineViewData(viewDatas);

                string folderPath = Server.MapPath("~/Contract/");

                if (!Directory.Exists(folderPath))
                {
                    Directory.CreateDirectory(folderPath);
                }

                string fullPath = Server.MapPath("~/Contract/" + BasicInfoPdf.FileName);

                var fileStream = new FileStream(fullPath, FileMode.Create, FileAccess.Write);
                fileStream.Write(combinedViewData, 0, combinedViewData.Length);
                fileStream.Close();

                var fileUpdateResult = await adminService.UpdateContractPdfPath(ContractId, "~/Contract/" + BasicInfoPdf.FileName);
                
                return new AddUpdateDelete() { Status = true, Data = "~/Contract/" + BasicInfoPdf.FileName };
            }
            catch (Exception ex)
            {
                return new AddUpdateDelete() { Status = false };
            }

           
        }

        private static byte[] combineViewData(List<byte[]> viewData)
        {
            byte[] combinedViewData = null;

            using (MemoryStream ms = new MemoryStream())
            {
                using (Document document = new Document())
                {
                    using (PdfCopy copy = new PdfCopy(document, ms))
                    {
                        document.Open();

                        foreach (byte[] arr in viewData)
                        {
                            using (MemoryStream viewStream = new MemoryStream(arr))
                            {
                                using (PdfReader reader = new PdfReader(viewStream))
                                {
                                    int n = reader.NumberOfPages;
                                    for (int page = 0; page < n;)
                                    {
                                        copy.AddPage(copy.GetImportedPage(reader, ++page));
                                    }
                                }
                            }
                        }
                    }
                }
                combinedViewData = ms.ToArray();
            }
            return combinedViewData;
        }
    }
}