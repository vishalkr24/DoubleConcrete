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
using DocumentFormat.OpenXml.EMMA;
using DCP.DTO.Superadmin;

namespace DCP.Controllers
{
    //[MyAuthorize(Roles = "ADMIN")]
    [Authorize(Roles = "Superadmin")]
    public class SuperadminController : BaseController
    {

        private readonly IAuthService authService;
        private readonly ISuperadminService superadminService;
        private readonly IFormAPIRepository formAPIRepository;


        // GET: Admin
        public SuperadminController(IAuthService authService, ISuperadminService superadminService, IFormAPIRepository formAPIRepository)
        {

            this.authService = authService;
            this.superadminService = superadminService;
            this.formAPIRepository = formAPIRepository;

        }
        public ActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public async Task<ActionResult> GetAllMigrationHistory(GenerateDynamicFormData data)
        {
            var locationListData = await superadminService.GetAllMigrationHistory(data);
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
        public async Task<ActionResult> UploadExcelData()
        {
            try
            {
                var files = Request.Files;
                HttpPostedFileBase file = files["ExcelFile"];

                string filepath = "/MasterUploadData/AllMasterUpload/" + Guid.NewGuid().ToString() + file.FileName;

                file.SaveAs(Server.MapPath(filepath));

                FileStream fstream = new FileStream(Server.MapPath(filepath), FileMode.Open);

                Workbook workbook = new Workbook(fstream);

                List<DataTable> Sheets = new List<DataTable>();

                foreach (var worksheet in workbook.Worksheets)
                {
                    if (worksheet.Name != "Directions to use")
                    {
                        DataTable dataTable = worksheet.Cells.ExportDataTable(0, 0, worksheet.Cells.Rows.Count, worksheet.Cells.Columns.Count, true);
                        Sheets.Add(dataTable);
                    }
                }

                var AddResult = await superadminService.AddMigrationHistory(new MigrationHistoryDTO()
                {
                    Excel_Path = "~" + filepath,
                    Is_Rolled_Back = "No",
                    Migration_Response = "",
                    SavePointName = "",
                });

                var result = await superadminService.UploadAllMasterData(Sheets, AddResult.Data);

                fstream.Close();
                return Json(result);
            }
            catch (Exception ex)
            {
                return Json(new AddUpdateDelete()
                {
                    Status = false,
                    Message = "Something went wrong"
                });
            }
        }
    }
}