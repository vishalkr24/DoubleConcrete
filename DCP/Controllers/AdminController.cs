using ClosedXML.Excel;
using DocumentFormat.OpenXml.Office2010.Excel;
using FormGeneratorDTOs.DTOs;
using DCP.DTO.Article;
using DCP.DTO.AuthViewModel;
using DCP.DTO.Common;
using DCP.DTO.FormAPI;
using DCP.DTO.Payment;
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

namespace DCP.Controllers
{
    [MyAuthorize(Roles = "ADMIN")]
    public class AdminController : Controller
    {
        
        private readonly IAuthService authService;
        private readonly IAdminService adminService;
        private readonly IFormAPIRepository formAPIRepository;
        
        private readonly IForumService forumService;
        private readonly IArticleService articleService;
       

        // GET: Admin
        public AdminController(IAuthService authService,IAdminService adminService,IFormAPIRepository formAPIRepository,
            IForumService forumService,IArticleService articleService)
        {
            
            this.authService = authService;
            this.adminService = adminService;
            this.formAPIRepository = formAPIRepository;
            this.forumService = forumService;
            this.articleService = articleService;
            
        }
        public ActionResult Index()
        {
            return View();
        }

        

        
        
        
        [HttpPost]
        public async Task<JsonResult> GetDashboardInfo()
        {
            var result = await adminService.GetDashboardInfo();
            return Json(result);
        }

        

        

        [HttpPost]
        public async Task<JsonResult> GetAllSchedule(Form_DataTable data)
        {

            var events = await adminService.GetAllSchedule(data);

            if (events.Status)
            {
                events.Data = events.Data.Where(x => !string.IsNullOrEmpty(x["customTitle"]?.ToString())).ToList();

                events.Data.ForEach(x =>
                {
                    if (x.ContainsKey("start") && x.ContainsKey("end"))
                    {
                        x["start"] = Convert.ToDateTime(x["start"]).ToString("yyyy-MM-dd HH:mm:ss");
                        x["end"] = Convert.ToDateTime(x["end"]).ToString("yyyy-MM-dd HH:mm:ss");
                    }
                });
            }
            return Json(events.Data);
        }
        [HttpPost]
        public async Task<ActionResult> getCalenderSettingsFormData(calenderSettingsFormDetails data)
        {
            return Json(await formAPIRepository.getCalenderSettingsFormData(data));
        }

        

        [HttpPost]
        public async Task<ActionResult> TransactionHistory(GenerateDynamicFormData data)
        {
            var transactionData = await adminService.GetTransactionTableData(data);
            var transactionList = transactionData.Data;
            double last_page = 0;
            if (transactionList != null && transactionList.Count() > 0)
            {
                var singData = transactionList.FirstOrDefault();
                var total_records = Convert.ToInt32(singData.Where(x => x.Key == "total_records").FirstOrDefault().Value);
                var size = Convert.ToInt32(singData.Where(x => x.Key == "size").FirstOrDefault().Value);
                double paging = (double)total_records / size;
                last_page = Math.Floor(paging) + 1;
            }

            return Json(new { data = transactionList, last_page });
        }

        [HttpGet]
        public async Task<ActionResult> ExportTransactionHistory()
        {
            var model = (await adminService.GetAllTransactionTableData()).Data;
            DataTable resultDataTable = DictionaryToDataTable.ToDictionary(model);

            using (var workbook = new XLWorkbook())
            {
                var worksheet = workbook.Worksheets.Add(resultDataTable, "TransactionTable");
                worksheet.Style.Alignment.WrapText = true;
                worksheet.Columns("A", "V").AdjustToContents();

                using (MemoryStream stream = new MemoryStream())
                {
                    workbook.SaveAs(stream);
                    return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"TransactionTable_{DateTime.Now.ToString("ddMMyyyyHHmmssfff")}.xlsx");
                }
            }
        }

        [HttpGet]
        public async Task<ActionResult> GetForum(int id)
        {
            var forumResult = await forumService.GetForumById(id);

            if (forumResult.Status)
            {
                var formComments = (await forumService.GetForumCommentsById(id,new FilterViewModel() {page=1,size=1000,sorters=new List<DTO.Article.SortDTOViewModel>() { new DTO.Article.SortDTOViewModel() { field="created_at",dir="desc" } } })).Data;
                var forum = forumResult.Data as List<IDictionary<string, object>>;
                forum.ForEach(x => x.Add("comments", formComments));
                forumResult.Data = forum;
            }
            return Json(forumResult, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public async Task<ActionResult> GetArticle(int id)
        {
            var articleResult = await articleService.GetArticleById(id);
            return Json(articleResult, JsonRequestBehavior.AllowGet);
        }



        [HttpPost]
        public async Task<ActionResult> ForumApproved(int id)
        {
            return Json(await forumService.UpdateForumStatus(id, "YES"));
        }
        [HttpPost]
        public async Task<ActionResult> ForumReject(int id)
        {
            return Json(await forumService.UpdateForumStatus(id, "NO"));
        }

        [HttpPost]
        public async Task<ActionResult> ForumMarkHotTopic(int id)
        {
            return Json(await forumService.ForumMarkHotTopic(id, "YES"));
        }
        [HttpPost]
        public async Task<ActionResult> RemoveForumMarkHotTopic(int id)
        {
            return Json(await forumService.ForumMarkHotTopic(id, "NO"));
        }

        [HttpPost]
        public async Task<ActionResult> PostReply(ForumCommentsModel model)
        {
            return Json(await forumService.SaveForumComments(model));
        }

        [HttpPost]
        public async Task<ActionResult> DeleteComment(int id)
        {
            return Json(await forumService.DeleteForumComments(id));
        }

        [HttpPost]
        public async Task<ActionResult> SaveForumLikes(ForumLikesModel model)
        {
            return Json(await forumService.SaveForumLikes(model));
        }

        [HttpPost]
        public async Task<ActionResult> DislikeForum(int id)
        {
            return Json(await forumService.DislikeForum(id));
        }

        [HttpPost]
        public async Task<ActionResult> SaveForumCommentsLike(ForumCommentsLikeModel model)
        {
            return Json(await forumService.SaveForumCommentsLike(model));
        }

        [HttpPost]
        public async Task<ActionResult> DislikeForumComments(int id)
        {
            return Json(await forumService.DislikeForumComments(id));
        }

        [HttpPost]
        public async Task<ActionResult> SaveForumReport(ForumReportModel model)
        {
            return Json(await forumService.SaveForumReport(model));
        }



        [HttpPost]
        public async Task<ActionResult> GetForumMaster(ForumMasterFilterViewModel data)
        {
            var forumMastersList = await adminService.GetForumMaster(data);
            var forumMasters = forumMastersList.Data;
            double last_page = 0;
            if (forumMasters != null && forumMasters.Count() > 0)
            {
                var singData = forumMasters.FirstOrDefault();
                var total_records = Convert.ToInt32(singData.Where(x => x.Key == "total_records").FirstOrDefault().Value);
                var size = Convert.ToInt32(singData.Where(x => x.Key == "size").FirstOrDefault().Value);
                double paging = (double)total_records / size;
                last_page = Math.Floor(paging) + 1;
            }

            return Json(new { data = forumMasters, last_page });
        }

       

        [HttpPost]
        public async Task<ActionResult> GetForumHotTopic()
        {
            return Json(await forumService.GetIsRecommendedForumList());
        }

        [HttpPost]
        public async Task<ActionResult> ArticleApproved(int id)
        {
            return Json(await articleService.UpdateArticleStatus(id, "YES"));
        }
        [HttpPost]
        public async Task<ActionResult> ArticleReject(int id)
        {
            return Json(await articleService.UpdateArticleStatus(id, "NO"));
        }
        [HttpPost]
        public async Task<ActionResult> ArticleMarkHotTopic(int id)
        {
            return Json(await articleService.ArticleMarkHotTopic(id, "YES"));
        }
        [HttpPost]
        public async Task<ActionResult> RemoveArticleMarkHotTopic(int id)
        {
            return Json(await articleService.ArticleMarkHotTopic(id, "NO"));
        }

        [HttpPost]
        public async Task<ActionResult> SubmitAdminComment(ArticleAdminComment data)
        {
            return Json(await articleService.SubmitAdminComment(data));
        }

        [HttpPost]
        public async Task<ActionResult> GetCounsellorActivity(CllrActivityFilterViewModel data)
        {
            var cllrActivityList = await adminService.GetCounsellorActivity(data);
            var cllrActivity = cllrActivityList.Data;
            double last_page = 0;
            if (cllrActivity != null && cllrActivity.Count() > 0)
            {
                var singData = cllrActivity.FirstOrDefault();
                var total_records = Convert.ToInt32(singData.Where(x => x.Key == "total_records").FirstOrDefault().Value);
                var size = Convert.ToInt32(singData.Where(x => x.Key == "size").FirstOrDefault().Value);
                double paging = (double)total_records / size;
                last_page = Math.Floor(paging) + 1;
            }

            return Json(new { data = cllrActivity, last_page });
        }

        [HttpGet]
        public async Task<ActionResult> ExportCounsellorActivity()
        {
            var model = (await adminService.GetAllCounsellorActivity()).Data;
            DataTable resultDataTable = DictionaryToDataTable.ToDictionary(model);

            using (var workbook = new XLWorkbook())
            {
                var worksheet = workbook.Worksheets.Add(resultDataTable, "CounsellorActivity");
                worksheet.Style.Alignment.WrapText = true;
                worksheet.Columns("A", "V").AdjustToContents();

                using (MemoryStream stream = new MemoryStream())
                {
                    workbook.SaveAs(stream);
                    return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"CounsellorActivity_{DateTime.Now.ToString("ddMMyyyyHHmmssfff")}.xlsx");
                }
            }
        }
        [HttpGet]
        public async Task<ActionResult> ExportPaymentHistory()
        {
            var model = (await adminService.GetAllPaymentHistory()).Data;
            DataTable resultDataTable = DictionaryToDataTable.ToDictionary(model);

            using (var workbook = new XLWorkbook())
            {
                var worksheet = workbook.Worksheets.Add(resultDataTable, "PaymentHistory");
                worksheet.Style.Alignment.WrapText = true;
                worksheet.Columns("A", "V").AdjustToContents();

                using (MemoryStream stream = new MemoryStream())
                {
                    workbook.SaveAs(stream);
                    return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"PaymentHistory_{DateTime.Now.ToString("ddMMyyyyHHmmssfff")}.xlsx");
                }
            }
        }
        [HttpGet]
        public async Task<ActionResult> ExportAllAdminUsers()
        {
            var model = (await adminService.GetAllAdminUsers()).Data;
            DataTable resultDataTable = DictionaryToDataTable.ToDictionary(model);

            using (var workbook = new XLWorkbook())
            {
                var worksheet = workbook.Worksheets.Add(resultDataTable, "AdminUsers");
                worksheet.Style.Alignment.WrapText = true;
                worksheet.Columns("A", "V").AdjustToContents();

                using (MemoryStream stream = new MemoryStream())
                {
                    workbook.SaveAs(stream);
                    return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"AllAdminUsers_{DateTime.Now.ToString("ddMMyyyyHHmmssfff")}.xlsx");
                }
            }
        }

        [HttpPost]
        public async Task<ActionResult> GetPaymentHistory(CllrActivityFilterViewModel data)
        {
            var paymentHistoryList = await adminService.GetPaymentHistory(data);
            var paymentHistory = paymentHistoryList.Data;
            double last_page = 0;
            if (paymentHistory != null && paymentHistory.Count() > 0)
            {
                var singData = paymentHistory.FirstOrDefault();
                var total_records = Convert.ToInt32(singData.Where(x => x.Key == "total_records").FirstOrDefault().Value);
                var size = Convert.ToInt32(singData.Where(x => x.Key == "size").FirstOrDefault().Value);
                double paging = (double)total_records / size;
                last_page = Math.Floor(paging) + 1;
            }

            return Json(new { data = paymentHistory, last_page });
        }
        [HttpPost]
        public async Task<ActionResult> GetAdminUsers(CllrActivityFilterViewModel data)
        {
            var adminUsersList = await adminService.GetAdminUsers(data);
            var adminUsers = adminUsersList.Data;
            double last_page = 0;
            if (adminUsers != null && adminUsers.Count() > 0)
            {
                var singData = adminUsers.FirstOrDefault();
                var total_records = Convert.ToInt32(singData.Where(x => x.Key == "total_records").FirstOrDefault().Value);
                var size = Convert.ToInt32(singData.Where(x => x.Key == "size").FirstOrDefault().Value);
                double paging = (double)total_records / size;
                last_page = Math.Floor(paging) + 1;
            }

            return Json(new { data = adminUsers, last_page });
        }

        

        
        



        
        [HttpGet]
        public async Task<ActionResult> GeneratePaySlip(int year, int month)
        {
            var result = await adminService.GetAllCounsellorActivity(year, month);
            List<IDictionary<string, object>> data = new List<IDictionary<string, object>>();

            if (result.Status)
            {
                //t.TC_USER_NAME,t.Id TC_ID,t.TC_FIRST_NAME,t.TC_LAST_NAME,t.TC_CHINESE_NAME,t.TC_EMAIL,t.TC_MOBILE
                data = result.Data.GroupBy(x => new { CLLR_ID = x["CLLR_ID"]?.ToString() }).Where(x => x.Key != null).Select(x =>
                  new
                  {
                      CLLR_ID = x.Key.CLLR_ID,
                      CLLR_USER_NAME = x.FirstOrDefault()["CLLR_USER_NAME"]?.ToString(),
                      CLLR_FIRST_NAME = x.FirstOrDefault()["CLLR_FIRST_NAME"]?.ToString(),
                      CLLR_LAST_NAME = x.FirstOrDefault()["CLLR_LAST_NAME"]?.ToString(),
                      PAYMENT_DATE = x.FirstOrDefault()["PAYMENT_DATETIME"]?.ToString(),
                      LEDGER_LIST = x.ToList(),
                      TOTAL_AMOUNT = x.Sum(y => Convert.ToDecimal(y["PAY_RATE"]))
                  }.ToDictionary()).ToList();
            }
            ViewBag.PaymentPeriod = new DateTime(year, month, 1).ToString("yyyy MMMM");
            return View(data);
        }


       
    }
}