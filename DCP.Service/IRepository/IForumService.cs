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
    public interface IForumService
    {
        Task<AddUpdateDelete> CreateForum(ForumViewModel model);
        Task<AddUpdateDelete> UpdateForum(int id, UpdateForumViewModel model);
        Task<AddUpdateDelete> DeleteForum(int id);
        Task<AddUpdateDelete> GetForum();
        Task<AddUpdateDelete> GetForumById(int id);
        Task<AddUpdateDelete> SaveForumViews(ViewsForumModel model);
        Task<AddUpdateDelete> SaveForumLikes(ForumLikesModel model);
        Task<AddUpdateDelete> DislikeForum(int forumId);
        Task<AddUpdateDelete> SaveForumReport(ForumReportModel model);
        Task<AddUpdateDelete> SaveForumComments(ForumCommentsModel model);
        Task<AddUpdateDelete> DeleteForumComments(int id);
        Task<AddUpdateDelete> SaveForumCommentsLike(ForumCommentsLikeModel model);
        Task<AddUpdateDelete> DislikeForumComments(int forumCommentId);
        Task<AddUpdateDelete> SaveForumCommentsReport(ForumCommentsReportModel model);
        Task<AddUpdateDelete> GetIsRecommendedForumList();
        Task<AddUpdateDelete<List<IDictionary<string, object>>>> GetForumByCategories(ArticleFilterViewModel data);
        Task<AddUpdateDelete<List<IDictionary<string, object>>>> GetForumCommentsById(int forumid, FilterViewModel data);
        Task<AddUpdateDelete> UpdateForumStatus(int id, string status);
        Task<AddUpdateDelete> ForumMarkHotTopic(int id, string status);
    }
}
