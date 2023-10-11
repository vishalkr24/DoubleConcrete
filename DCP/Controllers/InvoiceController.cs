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
using DCP.DTO.Invoice;
using Rotativa;
using iTextSharp.text.pdf;
using iTextSharp.text;

namespace DCP.Controllers
{
    //[MyAuthorize(Roles = "ADMIN")]
    [Authorize]
    public class InvoiceController : BaseController
    {

        private readonly IAuthService authService;
        private readonly IAdminService adminService;
        private readonly IFormAPIRepository formAPIRepository;
        private readonly IInvoiceService invoiceService;


        // GET: Admin
        public InvoiceController(IAuthService authService, IAdminService adminService, IFormAPIRepository formAPIRepository, IInvoiceService invoiceService)
        {

            this.authService = authService;
            this.adminService = adminService;
            this.formAPIRepository = formAPIRepository;
            this.invoiceService = invoiceService;
        }

        public ActionResult Index()
        {
            return View();
        }


        [HttpPost]
        public async Task<ActionResult> GetAllCustomers()
        {
            var result = await invoiceService.GetAllCustomers();
            return Json(result);
        }

        [HttpPost]
        public async Task<ActionResult> GetAllContracts(string ClientId)
        {
            var result = await invoiceService.GetAllContractsByClient(ClientId);
            return Json(result);
        }

        [HttpPost]
        public async Task<ActionResult> GetAllPipeDetailItems(GenerateDynamicFormData data, string ContractId)
        {
            var locationListData = await invoiceService.GetAllPipeDetailItems(data, ContractId);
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
        public async Task<ActionResult> GetAllInvoiceItems(GenerateDynamicFormData data, string customer, DateTime? fromDate, DateTime? toDate)
        {
            var locationListData = await invoiceService.GetAllInvoiceItems(data, customer, fromDate, toDate);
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
        public async Task<ActionResult> GetAllInvoicePdf(GenerateDynamicFormData data)
        {
            var locationListData = await invoiceService.GetAllInvoicePdf(data);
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
        public async Task<ActionResult> GenerateInvoiceNumber()
        {
            var result = await invoiceService.GenerateInvoiceNumber();
            return Json(result);
        }



        [HttpPost]
        public async Task<ActionResult> DeleteInvoiceRows(string Ids)
        {
            var result = await invoiceService.DeleteInvoiceRows(Ids);
            return Json(result);
        }

        [HttpPost]
        public async Task<ActionResult> DeleteInvoicePdfRows(string Ids)
        {
            var result = await invoiceService.DeleteInvoicePdfRows(Ids);
            return Json(result);
        }

        [HttpPost]
        public async Task<ActionResult> CreateNewInvoicePDf(InvoicePDFFGModel model)
        {
            model.invoice.Created_By_User_Id = User.Identity.Name;
            model.items.ForEach(x =>
            {
                model.invoice.Grand_Total += x.Total;
            });

            if (model.invoice.Invoice_Number.Contains('/'))
            {
                model.invoice.Invoice_Number = model.invoice.Invoice_Number.Replace('/', '-');
            }

            var pdfResult = await GeneratePDF(model);
            if (pdfResult.Status)
            {
                model.invoice.Pdf_Path = pdfResult.Data;

                model.invoice.Created_By_User_Id = User.Identity.Name;

                var result = await invoiceService.CreateNewInvoicePDf(model);

                if (result.Status)
                {
                    result.Data = model.invoice.Pdf_Path;
                }

                return Json(result);
            }
            else
            {
                return Json(new AddUpdateDelete() { Status = false, Message = "Failed to create the PDF."});
            }
            
        }

        public async Task<AddUpdateDelete> GeneratePDF(InvoicePDFFGModel model)
        {
            string uid = Guid.NewGuid().ToString();

            var InvoiceHeaderData = (await invoiceService.GetInvoiceHeaderDetails(model)).Data as IDictionary<string, object>;

            InvoicePDfHeaderDetailsModel header = new InvoicePDfHeaderDetailsModel()
            {
                Contact_Person_Fax = InvoiceHeaderData["Contact_Person_Fax"].ToString(),
                Contact_Person_Name = InvoiceHeaderData["Customer_Contact_Person_Name"].ToString(),
                Contact_Person_Phone = InvoiceHeaderData["Contact_Phone_Number"].ToString(),
                Contract_Number = InvoiceHeaderData["Contract_Ref"].ToString(),
                Customer_Name = InvoiceHeaderData["Customer_Name"].ToString(),
                Customer_Number = InvoiceHeaderData["Customer_No"].ToString(),
                Invoice_Number = model.invoice.Invoice_Number,
                PDF_Date = DateTime.Now.ToString("dd-MM-yyyy"),
                Sales_Person = InvoiceHeaderData["Sales_Person"].ToString(),
                Site_Location = InvoiceHeaderData["Site_Address"].ToString(),
                Site_Name = InvoiceHeaderData["Site_Name"].ToString(),
                Grand_Total = model.invoice.Grand_Total,
                Payment_Terms = InvoiceHeaderData["Payment_Term"]?.ToString(),
                Order_Number = InvoiceHeaderData["Purchase_Order"]?.ToString()
            };

            InvoicePDF pdfModel = new InvoicePDF()
            {
                invoice = header,
                items = model.items
            };

            string footer = "--footer-center \"Double Concrete Pump Company Limited\"" + " --footer-line --footer-font-size \"11\" --footer-spacing 2 --footer-font-name \"calibri light\"";

            var InvoicePdf = new ViewAsPdf("InvoicePdf", pdfModel)
            {
                FileName = model.invoice.Invoice_Number + "_" + uid + ".pdf",
                CustomSwitches = footer
            };

            var InvoiceClientEndorseData = (await invoiceService.GetInvoiceClientEndorseDetails(model.invoice.Contract_Id)).Data as List<IDictionary<string, object>>;

            byte[] viewData = InvoicePdf.BuildFile(ControllerContext);

            //Add them to array
            List<byte[]> viewDatas = new List<byte[]>();
            viewDatas.Add(viewData);
            if (InvoiceClientEndorseData != null)
            {
                for (int i = 0; i < InvoiceClientEndorseData.Count; i++)
                {
                    InvoiceClientEndorseModel clientModel = new InvoiceClientEndorseModel()
                    {
                        Client_Remarks = InvoiceClientEndorseData[i]["Client_remark"]?.ToString(),
                        Client_Signature = InvoiceClientEndorseData[i]["Client_Signature"]?.ToString(),
                        Number_Of_Part_Time = InvoiceClientEndorseData[i]["Number_of_part_time"]?.ToString(),
                        Operation_Start_Time = (InvoiceClientEndorseData[i]["Operator_start_recorded"]?.ToString() == "Y") ? InvoiceClientEndorseData[i]["Operation_Start_Time"]?.ToString() : "",
                        Operation_End_Time = (InvoiceClientEndorseData[i]["Operator_end_recorded"]?.ToString() == "Y") ? InvoiceClientEndorseData[i]["Operation_End_Time"]?.ToString() : "",
                        Part_Time_Start = InvoiceClientEndorseData[i]["Part_time_start"]?.ToString(),
                        Part_Time_End = InvoiceClientEndorseData[i]["Part_time_end"]?.ToString(),
                        Pipe_Fixers = InvoiceClientEndorseData[i]["PipeFixerName"]?.ToString(),
                        Pump_Number = InvoiceClientEndorseData[i]["Pump_Number"]?.ToString(),
                        Pump_Type = InvoiceClientEndorseData[i]["Pump_Type"]?.ToString(),
                        Operator_Name = InvoiceClientEndorseData[i]["English_Name"]?.ToString(),
                        Ticket_No = InvoiceClientEndorseData[i]["Ticket_No"]?.ToString(),
                        Endorse_Type = InvoiceClientEndorseData[i]["Endorse_Type"]?.ToString(),
                        Endorsed_By = InvoiceClientEndorseData[i]["EndorsedBy"]?.ToString(),
                        Stone_Quantity = InvoiceClientEndorseData[i]["Stone_quantity"]?.ToString()
                    };

                    var ClientEndorsePdf = new ViewAsPdf("ClientEndorsePdf", clientModel)
                    {
                        CustomSwitches = footer
                    };

                    try
                    {
                        byte[] viewData2 = ClientEndorsePdf.BuildFile(ControllerContext);
                        viewDatas.Add(viewData2);
                    }
                    catch (Exception ex)
                    {

                    }
                }
            }

            try
            {
                byte[] combinedViewData = combineViewData(viewDatas);

                string folderPath = Server.MapPath("~/Invoice/");

                if (!Directory.Exists(folderPath))
                {
                    Directory.CreateDirectory(folderPath);
                }

                string fullPath = Server.MapPath("~/Invoice/" + InvoicePdf.FileName);

                var fileStream = new FileStream(fullPath, FileMode.Create, FileAccess.Write);
                fileStream.Write(combinedViewData, 0, combinedViewData.Length);
                fileStream.Close();

            }
            catch (Exception ex)
            {
                return new AddUpdateDelete() { Status = false };
            }
            //Combine them
            

           

            return new AddUpdateDelete() { Status = true, Data = "~/Invoice/" + InvoicePdf.FileName };
        }

        [HttpGet]
        public async Task<ActionResult> ClientEndorse(string id) {
            var InvoiceClientEndorseData = ((await invoiceService.GetInvoiceClientEndorseDetails(id)).Data as List<IDictionary<string, object>>).Take(1).ToList();


            string footer = "--page-width 80mm --page-height 150mm --dpi 200";
            //Add them to array
            ViewAsPdf viewDatas = new ViewAsPdf();
            if (InvoiceClientEndorseData != null)
            {
                for (int i = 0; i < InvoiceClientEndorseData.Count; i++)
                {
                    InvoiceClientEndorseModel clientModel = new InvoiceClientEndorseModel()
                    {
                        Client_Remarks = InvoiceClientEndorseData[i]["Client_remark"]?.ToString(),
                        Client_Signature = InvoiceClientEndorseData[i]["Client_Signature"]?.ToString(),
                        Number_Of_Part_Time = InvoiceClientEndorseData[i]["Number_of_part_time"]?.ToString(),
                        Operation_Start_Time = (InvoiceClientEndorseData[i]["Operator_start_recorded"]?.ToString() == "Y") ? InvoiceClientEndorseData[i]["Operation_Start_Time"]?.ToString() : "",
                        Operation_End_Time = (InvoiceClientEndorseData[i]["Operator_end_recorded"]?.ToString() == "Y") ? InvoiceClientEndorseData[i]["Operation_End_Time"]?.ToString() : "",
                        Part_Time_Start = InvoiceClientEndorseData[i]["Part_time_start"]?.ToString(),
                        Part_Time_End = InvoiceClientEndorseData[i]["Part_time_end"]?.ToString(),
                        Pipe_Fixers = InvoiceClientEndorseData[i]["PipeFixerName"]?.ToString(),
                        Pump_Number = InvoiceClientEndorseData[i]["Pump_Number"]?.ToString(),
                        Pump_Type = InvoiceClientEndorseData[i]["Pump_Type"]?.ToString(),
                        Operator_Name = InvoiceClientEndorseData[i]["English_Name"]?.ToString(),
                        Ticket_No = InvoiceClientEndorseData[i]["Ticket_No"]?.ToString(),
                        Endorse_Type = InvoiceClientEndorseData[i]["Endorse_Type"]?.ToString(),
                        Endorsed_By = InvoiceClientEndorseData[i]["EndorsedBy"]?.ToString(),
                        Stone_Quantity = InvoiceClientEndorseData[i]["Stone_quantity"]?.ToString()
                    };
                    var htmlResponse = PartialView("~/Views/Invoice/ClientEndorsePdf_Inv.cshtml", clientModel).RenderToString();

                    var ClientEndorsePdf = new ViewAsPdf("ClientEndorsePdf_Inv", clientModel)
                    {
                        CustomSwitches = footer,
                        //PageMargins= new Rotativa.Options.Margins(7, 7, 7, 7)
                    };
                    viewDatas = ClientEndorsePdf;
                }
            }
            return viewDatas;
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

        [HttpPost]
        public async Task<ActionResult> GetsingleInvoiceItem(string id)
        {
            var result = await invoiceService.GetSingleInvoiceItem(id);

            return Json(result);
        }

        [HttpPost]
        public async Task<ActionResult> UpdateInvoiceStatus(string id, string Status)
        {
            var result = await invoiceService.UpdateInvoiceStatus(id, Status);

            return Json(result);
        }

        [HttpPost]
        public async Task<ActionResult> UpdateInvoiceItem(InvoiceMaster model, string Status, string ItemType)
        {
            var result = await invoiceService.UpdateInvoiceItem(model, Status, ItemType);

            return Json(result);
        }

        [HttpPost]
        public async Task<ActionResult> CreateInvoice(List<InvoiceMaster> model)
        {
            var result = await invoiceService.CreateInvoice(model);
            return Json(result);
        }


    }
}