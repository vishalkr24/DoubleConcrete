using DocumentFormat.OpenXml.Wordprocessing;
using FormGeneratorDTOs.DTOs;
using DCP.DTO.Article;
using DCP.DTO.AuthViewModel;
using DCP.DTO.Common;
using DCP.Security;
using DCP.Service.IRepository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web.Http;
using System.Web.Http.Results;

namespace DCP.Controllers.API.v1
{
    [JwtAuthentication]
    public class ForumController : ApiController
    {
        private readonly IForumService forumService;
       

        public ForumController(IForumService forumService)
        {
            this.forumService = forumService;
            
        }

        #region Forum Master
        /// <summary>
        /// Create Forum
        /// </summary>
        /// <param name="model"> IS_RECOMMENDED parameter not required!</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<AddUpdateDelete> CreateForum(ForumViewModel model)
        {
            return await forumService.CreateForum(model);
        }
        /// <summary>
        /// update forum record
        /// </summary>
        /// <param name="id">id is fourm Id parameter</param>
        /// <param name="model">IS_RECOMMENDED parameter not required!</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<AddUpdateDelete> UpdateForum(int id, UpdateForumViewModel model)
        {
            return await forumService.UpdateForum(id, model);
        }
        [HttpPost]
        public async Task<AddUpdateDelete> DeleteForum(int id)
        {
            return await forumService.DeleteForum(id);
        }
        [HttpGet]
        public async Task<AddUpdateDelete> GetForum()
        {
            return await forumService.GetForum();
        }
        [HttpGet]
        public async Task<AddUpdateDelete> GetForumById(int id)
        {
            return await forumService.GetForumById(id);
        }
        #endregion

        #region Forum views
        [HttpPost]
        public async Task<AddUpdateDelete> SaveForumViews(ViewsForumModel model)
        {
            return await forumService.SaveForumViews(model);
        }
        #endregion

        #region Forum likes/Dislike
        [HttpPost]
        public async Task<AddUpdateDelete> SaveForumLikes(ForumLikesModel model)
        {
            return await forumService.SaveForumLikes(model);
        }

        [HttpPost]
        public async Task<AddUpdateDelete> DislikeForum(int forumId)
        {
            return await forumService.DislikeForum(forumId);
        }
        #endregion

        

        #region Forum Comments / Delete
        [HttpPost]
        public async Task<AddUpdateDelete> SaveForumComments(ForumCommentsModel model)
        {
            return await forumService.SaveForumComments(model);
        }

        [HttpPost]
        public async Task<AddUpdateDelete> DeleteForumComments(int id)
        {
            return await forumService.DeleteForumComments(id);
        }
        #endregion

        #region Forum Comments Likes/Dislike
        [HttpPost]
        public async Task<AddUpdateDelete> SaveForumCommentsLike(ForumCommentsLikeModel model)
        {
            return await forumService.SaveForumCommentsLike(model);
        }

        [HttpPost]
        public async Task<AddUpdateDelete> DislikeForumComments(int forumCommentId)
        {
            return await forumService.DislikeForumComments(forumCommentId);
        }
        #endregion

        

        #region forum latest hot topics list
        [HttpGet]
        public async Task<AddUpdateDelete> GetIsRecommendedForumList()
        {
            return await forumService.GetIsRecommendedForumList();
        }
        #endregion

        #region forum Pagination and filter data by Category
        [HttpPost]
        public async Task<object> GetForumByCategories(ArticleFilterViewModel data)
        {
            var ForumListResult = await forumService.GetForumByCategories(data);
            var ForumList = ForumListResult.Data;
            double last_page = 0;
            if (ForumList != null && ForumList.Count() > 0)
            {
                var singData = ForumList.FirstOrDefault();
                var total_records = Convert.ToInt32(singData.Where(x => x.Key == "total_records").FirstOrDefault().Value);
                var size = Convert.ToInt32(singData.Where(x => x.Key == "size").FirstOrDefault().Value);
                double paging = (double)total_records / size;
                last_page = Math.Floor(paging) + 1;
            }
            return new { data = ForumList, last_page };
        }
        #endregion

        #region forum Comments by forumId
        [HttpPost]
        public async Task<object> GetForumCommentsById(int forumid, FilterViewModel data)
        {
            return await forumService.GetForumCommentsById( forumid,  data);
        }
        #endregion
    }
}
