using FormGeneratorDTOs.DTOs;
using DCP.DTO.Article;
using DCP.DTO.AuthViewModel;
using DCP.DTO.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DCP.Service.IRepository
{
    public interface IArticleService
    {
        Task<AddUpdateDelete> CreateArticle(ArticleViewModel model);
        Task<AddUpdateDelete> UpdateArticle(int id, UpdateArticleViewModel model);
        Task<AddUpdateDelete> DeleteArticle(int id);
        Task<AddUpdateDelete> GetArticle();
        Task<AddUpdateDelete> GetArticleById(int id);
        Task<AddUpdateDelete> GetIsRecommendedArticleList();
        Task<AddUpdateDelete<List<IDictionary<string, object>>>> GetArticleByCategories(ArticleFilterViewModel data);
        Task<AddUpdateDelete> UpdateArticleStatus(int id, string status);
        Task<AddUpdateDelete> ArticleMarkHotTopic(int id, string status);
        Task<AddUpdateDelete> SubmitAdminComment(ArticleAdminComment data);
    }
}
