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

namespace DCP.Controllers.API.v1
{
    [JwtAuthentication]
    public class ArticleController : ApiController
    {
        private readonly IArticleService articleService;

        public ArticleController(IArticleService articleService)
        {
            this.articleService = articleService;
        }

        #region Article
        /// <summary>
        /// Create Artical
        /// </summary>
        /// <param name="model">IS_RECOMMENDED parameter not required!</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<AddUpdateDelete> CreateArticle(ArticleViewModel model)
        {
            return await articleService.CreateArticle(model);
        }
        /// <summary>
        /// Update Artical
        /// </summary>
        /// <param name="id">id is artical Id parameter</param>
        /// <param name="model">IS_RECOMMENDED parameter not required!</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<AddUpdateDelete> UpdateArticle(int id, UpdateArticleViewModel model)
        {
            return await articleService.UpdateArticle(id, model);
        }
        [HttpPost]
        public async Task<AddUpdateDelete> DeleteArticle(int id)
        {
            return await articleService.DeleteArticle(id);
        }
        [HttpGet]
        public async Task<AddUpdateDelete> GetArticle()
        {
            return await articleService.GetArticle();
        }

        [HttpGet]
        public async Task<AddUpdateDelete> GetArticleById(int id)
        {
            return await articleService.GetArticleById(id);
        }
        #endregion

        #region Article latest hot topics list
        [HttpGet]
        public async Task<AddUpdateDelete> GetIsRecommendedArticleList()
        {
            return await articleService.GetIsRecommendedArticleList();
        }
        #endregion

        #region Article Pagination and filter data by Category
        [HttpPost]
        public async Task<object> GetArticleByCategories(ArticleFilterViewModel data)
        {
            var ArticleListResult = await articleService.GetArticleByCategories(data);
            var ArticleList = ArticleListResult.Data;
            double last_page = 0;
            if (ArticleList != null && ArticleList.Count() > 0)
            {
                var singData = ArticleList.FirstOrDefault();
                var total_records = Convert.ToInt32(singData.Where(x => x.Key == "total_records").FirstOrDefault().Value);
                var size = Convert.ToInt32(singData.Where(x => x.Key == "size").FirstOrDefault().Value);
                double paging = (double)total_records / size;
                last_page = Math.Floor(paging) + 1;
            }
            return new { data = ArticleList, last_page };
        }
        #endregion
    }
}
