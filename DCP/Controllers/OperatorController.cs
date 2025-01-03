using ClosedXML.Excel;
using DCP.DTO.Common;
using DCP.DTO.Contract;
using DCP.DTO.DeliveryDriver;
using DCP.DTO.Invoice;
using DCP.DTO.Operator;
using DCP.Service.IRepository;
using DCP.Service.Repository;
using DCP.Utility.Common;
using DocumentFormat.OpenXml.Office2010.Excel;
using FormGeneratorDTOs.DTOs;
using Newtonsoft.Json;
using NLog;
using Rotativa;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace DCP.Controllers
{
    public class OperatorController : BaseController
    {
        // GET: Operator


        private readonly IAuthService authService;
        private readonly IOperatorService OperatorService;
        private readonly IFormAPIRepository formAPIRepository;
        private readonly IWhatsappService whatsappService;
        private readonly Logger Logger = LogManager.GetCurrentClassLogger();

        // GET: Admin
        public OperatorController(IAuthService authService, IOperatorService OperatorService, IFormAPIRepository formAPIRepository, IWhatsappService whatsappService)
        {

            this.authService = authService;
            this.OperatorService = OperatorService;
            this.formAPIRepository = formAPIRepository;
            this.whatsappService = whatsappService;
        }



        public ActionResult Index()
        {
            return View();
        }


        public ActionResult workHistory()
        {
            return View();
        }


        [HttpPost]
        public async Task<ActionResult> GetTicketOtherFormDetails(int id)
        {

            var result = await OperatorService.GetTicketOtherFormDetails(id);
            return Json(result);
        }


        [HttpGet]
        public async Task<ActionResult> ExportOperatorTicketMasterList()
        {
            var model = (await OperatorService.GetOperatorTicketMaster()).Data;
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
        public async Task<JsonResult> GetOperatorDashboardInfo()
        {

            UserIdentity userIdentity = new UserIdentity();
            var identity = userIdentity.GetUserId();
            var result = await OperatorService.GetOperatorNotification(identity);
            return Json(result.Data);
        }

        [HttpPost]
        public async Task<JsonResult> GetUserDetails()
        {

            UserIdentity userIdentity = new UserIdentity();
            var identity = userIdentity.GetUserId();
            var result = await OperatorService.GetUserDetails(identity);
            return Json(result.Data);
        }





        [HttpPost]
        public async Task<ActionResult> GetTicketDetails(int id)
        {

            var result = await OperatorService.GetTicketDetails(id);
            return Json(result);
        }

        [HttpPost]
        public async Task<ActionResult> ClaimTicket(int id)
        {

            var result = await OperatorService.ClaimTicket(id);
            return Json(result);
        }



        [HttpPost]
        public async Task<ActionResult> OperationStart(int id)
        {

            var result = await OperatorService.OperationStrat(id);
            return Json(result);
        }

        [HttpPost]
        public async Task<ActionResult> OperationFnish(int id)
        {
            var result = await OperatorService.OperationFnish(id);
            return Json(result);
        }

        [HttpPost]
        public async Task<ActionResult> GetEndorseFormDetails(int id)
        {

            var result = await OperatorService.GetEndorseFormDetails(id);
            return Json(result);
        }

        [HttpPost]
        public async Task<ActionResult> SaveClienEndorse(OperatorEndorseViewModel data)
        {
            UserIdentity user = new UserIdentity();

            var ticketData = (await OperatorService.GetTicketDetails(data.endorse.TicketId)).Data as List<IDictionary<string, object>>;

            if (ticketData[0]["Operator_Name"]?.ToString() == user.GetUserId().ToString())
            {
                if (string.IsNullOrEmpty(data.OperationStart) || string.IsNullOrEmpty(data.OperationEnd))
                {
                    string timePrefix = (string.IsNullOrEmpty(data.OperationStart) && string.IsNullOrEmpty(data.OperationEnd)) ? "start and end" : (string.IsNullOrEmpty(data.OperationStart)) ? "start" : "end";
                    return Json(new AddUpdateDelete() { Status = false, Message = $"Please mention the operator {timePrefix} time." });
                }
            }
            else
            {
                if (string.IsNullOrEmpty(data.PartTimeStart) || string.IsNullOrEmpty(data.PartTimeEnd))
                {
                    string timePrefix = (string.IsNullOrEmpty(data.PartTimeStart) && string.IsNullOrEmpty(data.PartTimeEnd)) ? "start and end" : (string.IsNullOrEmpty(data.PartTimeStart)) ? "start" : "end";
                    return Json(new AddUpdateDelete() { Status = false, Message = $"Please mention the part-time {timePrefix} time." });
                }
            }

            var result = await OperatorService.SaveClienEndorse(data);

            if (result.Status)
            {

                string footer = "--page-width 50mm --page-height 125mm --dpi 300";

                var InvoiceClientEndorseDataRaw = (await OperatorService.GetSingleClientEndorseDetails(result.Data, false)).Data as Dictionary<string, List<IDictionary<string, object>>>;
                var InvoiceClientEndorseData = InvoiceClientEndorseDataRaw["Endorse"].FirstOrDefault();

                var ticketDetails = (await OperatorService.GetTicketDetails(data.endorse.TicketId)).Data as List<IDictionary<string, object>>;

                if (InvoiceClientEndorseData != null)
                {
                    try
                    {
                        if (ticketDetails != null)
                        {
                            string contactPhone = ticketData[0]["Site_Contact_Phone"]?.ToString();

                            if (!string.IsNullOrEmpty(contactPhone))
                            {
                                InvoiceClientEndorseModel clientModel = new InvoiceClientEndorseModel()
                                {
                                    Client_Remarks = InvoiceClientEndorseData["Client_remark"]?.ToString(),
                                    Client_Signature = InvoiceClientEndorseData["Client_Signature"]?.ToString(),
                                    Number_Of_Part_Time = InvoiceClientEndorseData["Number_of_part_time"]?.ToString(),
                                    Operation_Start_Time = (InvoiceClientEndorseData["Operator_start_recorded"]?.ToString() == "Y") ? InvoiceClientEndorseData["Operation_Start_Time"]?.ToString() : "",
                                    Operation_End_Time = (InvoiceClientEndorseData["Operator_end_recorded"]?.ToString() == "Y") ? InvoiceClientEndorseData["Operation_End_Time"]?.ToString() : "",
                                    Part_Time_Start = InvoiceClientEndorseData["Part_time_start"]?.ToString(),
                                    Part_Time_End = InvoiceClientEndorseData["Part_time_end"]?.ToString(),
                                    Pipe_Fixers = InvoiceClientEndorseData["PipeFixerName"]?.ToString(),
                                    Pump_Number = InvoiceClientEndorseData["Pump_Number"]?.ToString(),
                                    Pump_Type = InvoiceClientEndorseData["Pump_Type"]?.ToString(),
                                    Pump_category_contract = InvoiceClientEndorseData["Pump_category_contract"]?.ToString(),
                                    Operator_Name = InvoiceClientEndorseData["English_Name"]?.ToString(),
                                    Ticket_No = InvoiceClientEndorseData["Ticket_No"]?.ToString(),
                                    Endorse_Type = InvoiceClientEndorseData["Endorse_Type"]?.ToString(),
                                    Endorsed_By = InvoiceClientEndorseData["EndorsedBy"]?.ToString(),
                                    Stone_Quantity = InvoiceClientEndorseData["Stone_Quantity"]?.ToString(),
                                    Id = InvoiceClientEndorseData["Id"]?.ToString(),
                                    PipeDetails = JsonConvert.DeserializeObject<List<OperatorEndorsePipeDetails>>(JsonConvert.SerializeObject(InvoiceClientEndorseDataRaw["PipeDetails"]))
                                };

                                var ClientEndorsePdf = new ViewAsPdf("../Invoice/ClientEndorsePdf", clientModel)
                                {
                                    CustomSwitches = footer,
                                    FileName = "ClientEndorse-" + clientModel.Id + ".pdf",
                                    PageMargins = new Rotativa.Options.Margins(1, 1, 0, 1)
                                };


                                byte[] viewData = ClientEndorsePdf.BuildFile(ControllerContext);
                                string folderPath = Server.MapPath("~/ClientEndorse/CST/" + clientModel.Id + "/");

                                if (!Directory.Exists(folderPath))
                                {
                                    Directory.CreateDirectory(folderPath);
                                }
                                else
                                {
                                    Directory.Delete(folderPath, true);
                                    Directory.CreateDirectory(folderPath);
                                }

                                string fullPath = Server.MapPath("~/ClientEndorse/CST/" + clientModel.Id + "/" + ClientEndorsePdf.FileName);

                                var fileStream = new FileStream(fullPath, FileMode.Create, FileAccess.Write);
                                fileStream.Write(viewData, 0, viewData.Length);
                                fileStream.Close();

                                string fileUrl = $"{ConfigurationManager.AppSettings["BaseUrl"]?.ToString()}ClientEndorse/CST/{clientModel.Id}/{ClientEndorsePdf.FileName}";

                                // send file via whatsapp
                                var whatsappResult = await whatsappService.SendEndorsePDF(fileUrl, contactPhone, clientModel.Ticket_No);

                                Logger.Info("Whatsapp Result: " + JsonConvert.SerializeObject(whatsappResult));
                            }
                        }
                    }
                    catch (Exception ex)
                    {

                    }
                }
            }


            return Json(result);
        }

        [HttpPost]
        public async Task<ActionResult> PrintEndorseForm(string Id, bool IsDeliveryReturn = false, bool IsCustomer = false)
        {
            //string footer = "--footer-center \"Double Concrete Pump Company Limited\"" + " --footer-line --footer-font-size \"11\" --footer-spacing 2 --footer-font-name \"calibri light\"";

            string footer = "--page-width 50mm --page-height 76mm --dpi 300";

            var InvoiceClientEndorseDataRaw = (await OperatorService.GetSingleClientEndorseDetails(Id, IsDeliveryReturn)).Data as Dictionary<string, List<IDictionary<string, object>>>;
            var InvoiceClientEndorseData = InvoiceClientEndorseDataRaw["Endorse"].FirstOrDefault();

            if (InvoiceClientEndorseData != null)
            {
                try
                {
                    InvoiceClientEndorseModel clientModel = new InvoiceClientEndorseModel()
                    {
                        Client_Remarks = InvoiceClientEndorseData["Client_remark"]?.ToString(),
                        Client_Signature = InvoiceClientEndorseData["Client_Signature"]?.ToString(),
                        Number_Of_Part_Time = InvoiceClientEndorseData["Number_of_part_time"]?.ToString(),
                        Operation_Start_Time = (InvoiceClientEndorseData["Operator_start_recorded"]?.ToString() == "Y") ? InvoiceClientEndorseData["Operation_Start_Time"]?.ToString() : "",
                        Operation_End_Time = (InvoiceClientEndorseData["Operator_end_recorded"]?.ToString() == "Y") ? InvoiceClientEndorseData["Operation_End_Time"]?.ToString() : "",
                        Part_Time_Start = InvoiceClientEndorseData["Part_time_start"]?.ToString(),
                        Part_Time_End = InvoiceClientEndorseData["Part_time_end"]?.ToString(),
                        Pipe_Fixers = InvoiceClientEndorseData["PipeFixerName"]?.ToString(),
                        Pump_Number = InvoiceClientEndorseData["Pump_Number"]?.ToString(),
                        Pump_Type = InvoiceClientEndorseData["Pump_Type"]?.ToString(),
                        Pump_category_contract = InvoiceClientEndorseData["Pump_category_contract"]?.ToString(),
                        Operator_Name = InvoiceClientEndorseData["English_Name"]?.ToString(),
                        Ticket_No = InvoiceClientEndorseData["Ticket_No"]?.ToString(),
                        Endorse_Type = InvoiceClientEndorseData["Endorse_Type"]?.ToString(),
                        Endorsed_By = InvoiceClientEndorseData["EndorsedBy"]?.ToString(),
                        Stone_Quantity = InvoiceClientEndorseData["Stone_Quantity"]?.ToString(),
                        Id = InvoiceClientEndorseData["Id"]?.ToString(),
                        PipeDetails = JsonConvert.DeserializeObject<List<OperatorEndorsePipeDetails>>(JsonConvert.SerializeObject(InvoiceClientEndorseDataRaw["PipeDetails"]))
                    };

                    var ClientEndorsePdf = new ViewAsPdf("../Invoice/ClientEndorsePdf", clientModel)
                    {
                        CustomSwitches = footer,
                        FileName = "ClientEndorse-" + clientModel.Id + ".pdf",
                        PageMargins = new Rotativa.Options.Margins(1, 1, 0, 1)
                    };


                    byte[] viewData = ClientEndorsePdf.BuildFile(ControllerContext);
                    string folderPath = "";

                    if (!IsDeliveryReturn)
                    {
                        folderPath = Server.MapPath("~/ClientEndorse/OP/" + clientModel.Id + "/");
                    }
                    else if (IsCustomer)
                    {
                        folderPath = Server.MapPath("~/ClientEndorse/CST/" + clientModel.Id + "/");
                    }
                    else
                    {
                        folderPath = Server.MapPath("~/ClientEndorse/DR/" + clientModel.Id + "/");
                    }


                    if (!Directory.Exists(folderPath))
                    {
                        Directory.CreateDirectory(folderPath);
                    }
                    else
                    {
                        Directory.Delete(folderPath, true);
                        Directory.CreateDirectory(folderPath);
                    }

                    string fullPath = "";

                    string path = "";

                    if (!IsDeliveryReturn)
                    {
                        path = "~/ClientEndorse/OP/" + clientModel.Id + "/" + ClientEndorsePdf.FileName;
                    }
                    else if (IsCustomer)
                    {
                        path = "~/ClientEndorse/CST/" + clientModel.Id + "/" + ClientEndorsePdf.FileName;
                    }
                    else
                    {
                        path = "~/ClientEndorse/DR/" + clientModel.Id + "/" + ClientEndorsePdf.FileName;
                    }

                    fullPath = Server.MapPath(path);

                    var fileStream = new FileStream(fullPath, FileMode.Create, FileAccess.Write);
                    fileStream.Write(viewData, 0, viewData.Length);
                    fileStream.Close();

                    return Json(new AddUpdateDelete() { Status = true, Data = path.Substring(1) }, JsonRequestBehavior.AllowGet);
                }
                catch (Exception ex)
                {
                    return Json(new AddUpdateDelete() { Status = false }, JsonRequestBehavior.AllowGet);
                }
            }
            else
            {
                return Json(new AddUpdateDelete() { Status = false }, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpPost]
        public async Task<ActionResult> SaveOperatorData(OperatorData Data)
        {
            UserIdentity userIdentity = new UserIdentity();
            var identity = userIdentity.GetUserId();
            Data.Created_User_Id = (string.IsNullOrEmpty(Data.Created_User_Id)) ? userIdentity.UserName : Data.Created_User_Id;
            var result = await OperatorService.SaveOperatorData(Data, identity);
            return Json(result);
        }

        [HttpPost]
        public async Task<ActionResult> GetClaimFormData(string TicketId)
        {
            var result = await OperatorService.GetClaimFormData(TicketId);
            return Json(result);
        }

        [HttpPost]
        public async Task<ActionResult> GetOperatorWorkHistory(GenerateDynamicFormData data)
        {
            var locationListData = await OperatorService.GetOperatorWorkHistory(data);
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
        public async Task<ActionResult> GetOperatorTicketMaster(GenerateDynamicFormData data)
        {
            var locationListData = await OperatorService.GetOperatorTicketMaster(data);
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
        public async Task<ActionResult> SaveClaimFormData()
        {
            var counter = Convert.ToInt32(HttpContext.Request.Form["DataCount"]);
            var files = Request.Files;

            List<OperatorClaimForm> model = new List<OperatorClaimForm>();

            for (int i = 0; i < counter; i++)
            {
                HttpPostedFileBase file = files["Amount_recipt_" + i];

                string filePath = "";

                if (file != null)
                {
                    string folderPath = Server.MapPath("~/ClaimReceipt/" + HttpContext.Request.Form["Ticket_Id_" + i]?.ToString());

                    if (!Directory.Exists(folderPath))
                    {
                        Directory.CreateDirectory(folderPath);
                    }

                    filePath = "~/ClaimReceipt/" + HttpContext.Request.Form["Ticket_Id_" + i]?.ToString() + "/Amount_recipt_" + (i + 1) + file.FileName;

                    file.SaveAs(folderPath + "/Amount_recipt_" + (i + 1) + file.FileName);
                }

                OperatorClaimForm form = new OperatorClaimForm()
                {
                    Id = HttpContext.Request.Form["Id_" + i]?.ToString(),
                    Ticket_Id = HttpContext.Request.Form["Ticket_Id_" + i]?.ToString(),
                    Amount = HttpContext.Request.Form["Amount_" + i]?.ToString(),
                    End_point = HttpContext.Request.Form["End_point_" + i]?.ToString(),
                    Start_point = HttpContext.Request.Form["Start_point_" + i]?.ToString(),
                    Amount_recipt = filePath,
                    Claim_status = "Pending",
                    Created_User_Id = User.Identity.Name,
                    Updated_User_Id = User.Identity.Name,
                };

                model.Add(form);
            }



            var result = await OperatorService.SaveClaimForm(model);
            return Json(result);
        }

    }
}