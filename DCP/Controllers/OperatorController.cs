using DCP.DTO.Common;
using DCP.DTO.Contract;
using DCP.DTO.DeliveryDriver;
using DCP.DTO.Operator;
using DCP.Service.IRepository;
using DCP.Service.Repository;
using System;
using System.Collections.Generic;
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


        // GET: Admin
        public OperatorController(IAuthService authService, IOperatorService OperatorService, IFormAPIRepository formAPIRepository)
        {

            this.authService = authService;
            this.OperatorService = OperatorService;
            this.formAPIRepository = formAPIRepository;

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
            
            var result = await OperatorService.SaveClienEndorse(data);
            return Json(result);
        }

        [HttpPost]
        public async Task<ActionResult> PrintEndorseForm(string Id)
        {
            //var result = await OperatorService.SaveClienEndorse();
            return Json("");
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
                    Claim_status = "",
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