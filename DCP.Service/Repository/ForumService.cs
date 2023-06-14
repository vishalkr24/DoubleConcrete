using FormGeneratorDTOs.DTOs;
using DCP.DTO.Article;
using DCP.DTO.AuthViewModel;
using DCP.DTO.Common;
using DCP.Service.IRepository;
using DCP.Utility.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DCP.Service.Repository
{
    public class ForumService : IForumService
    {
        private readonly ISqlFunction sqlFunction;
        private readonly IFormAPIRepository formAPIRepository;
        private readonly IUserIdentity userIdentity;

        public ForumService(ISqlFunction sqlFunction, IFormAPIRepository formAPIRepository, IUserIdentity userIdentity)
        {
            this.sqlFunction = sqlFunction;
            this.formAPIRepository = formAPIRepository;
            this.userIdentity = userIdentity;
        }



        public async Task<AddUpdateDelete> CreateForum(ForumViewModel model)
        {
            try
            {
                if (model != null)
                {
                    var modelDic = new Dictionary<string, object>
                    {
                        { "FRM_CAT_ID", model.FRM_CAT_ID },
                        { "FRM_TITLE", model.FRM_TITLE },
                        { "FRM_BANNER", model.FRM_BANNER },
                        { "FRM_CONTENT", model.FRM_CONTENT },
                        { "FRM_LINKS", model.FRM_LINKS },
                        { "FRM_USER_ID", userIdentity.UserName },
                        { "FRM_FILES", model.FRM_FILES },
                        { "IS_RECOMMENDED", model.IS_RECOMMENDED },
                        { "IS_APPROVED", "YES" }
                    };

                    Form_DataTable data = new Form_DataTable();
                    data.action = (int)FormAction.Save;
                    data.formId = (int)FormSetting.FORUM_MASTER_FORM;
                    data.formfieldDataListTemp = CustomMethods.ConvertDicToNameValuePair(modelDic);
                    data.formGroupKey = Guid.NewGuid().ToString();
                    var formResult = (await formAPIRepository.GeneratedFormData(data)).Data;
                    if (formResult.res == 1)
                    {
                        return new AddUpdateDelete() { Status = true, Message = AppMessage.Success };
                    }
                    else
                    {
                        return new AddUpdateDelete() { Status = false, Message = formResult.Message };
                    }
                }
                else
                {
                    return new AddUpdateDelete() { Status = false, Message = AppMessage.InvaidRequest };
                }
            }
            catch (Exception ex)
            {
                return new AddUpdateDelete() { Status = false, Message = AppMessage.SomeInternalError };
            }
        }

        public async Task<AddUpdateDelete> UpdateForum(int id, UpdateForumViewModel model)
        {
            try
            {
                if (model != null)
                {
                    string sqlString = null;
                    if (id > 0)
                    {
                        sqlString = $@"select * from FORUM_MASTER_1929 where Id={id}";
                    }
                    Form_DataTable editApp = new Form_DataTable();

                    var result = await sqlFunction.ExecuteSqlQuery(sqlString);
                    if (result.Count > 0)
                    {
                        var articledata = result.FirstOrDefault();

                        var modelDic = new Dictionary<string, object>
                        {
                            { "FRM_CAT_ID", model.FRM_CAT_ID },
                            { "FRM_TITLE", model.FRM_TITLE },
                            { "FRM_BANNER", model.FRM_BANNER },
                            { "FRM_CONTENT", model.FRM_CONTENT },
                            { "FRM_LINKS", model.FRM_LINKS },
                            { "FRM_FILES", model.FRM_FILES },
                            { "IS_RECOMMENDED", model.IS_RECOMMENDED }
                        };

                        editApp.formId = (int)FormSetting.FORUM_MASTER_FORM;
                        editApp.formGroupKey = articledata["formGroupKey"].ToString();
                        editApp.action = (int)FormAction.Update;
                        editApp.Id = Convert.ToInt32(id);

                        editApp.formfieldDataListTemp = CustomMethods.ConvertDicToNameValuePair(modelDic);

                        var formResult = (await formAPIRepository.GeneratedFormData(editApp)).Data;
                        if (formResult.res == 1)
                        {
                            return new AddUpdateDelete() { Status = true, Message = AppMessage.Success };
                        }
                        else
                        {
                            return new AddUpdateDelete() { Status = false, Message = formResult.Message };
                        }
                    }
                }

                return new AddUpdateDelete() { Status = false, Message = AppMessage.InvaidRequest };

            }
            catch (Exception ex)
            {
                return new AddUpdateDelete() { Status = false, Message = AppMessage.SomeInternalError };
            }
        }

        public async Task<AddUpdateDelete> DeleteForum(int id)
        {
            try
            {
                if (id > 0)
                {
                    string sqlString = null;

                    sqlString = $@"delete  from FORUM_MASTER_1929 where Id={id}";

                    var result = await sqlFunction.ExecuteSqlCommandQuery(sqlString);
                    if (result > 0)
                    {
                        return new AddUpdateDelete() { Status = true, Message = "Forum Deleted!" };
                    }

                    return new AddUpdateDelete() { Status = false, Message = "Failed" };
                }
                return new AddUpdateDelete() { Status = false, Message = AppMessage.InvaidRequest };
            }

            catch (Exception ex)
            {
                return new AddUpdateDelete() { Status = false, Message = AppMessage.SomeInternalError };
            }
        }

        public async Task<AddUpdateDelete> GetForum()
        {
            try
            {
                //string sqlString = "select Id,[FRM_CAT_ID],[FRM_TITLE],[FRM_BANNER],[created_at],[updated_at],[created_by],[updated_by],[FRM_CONTENT],[FRM_LINKS],[FRM_USER_ID],[FRM_FILES] from FORUM_MASTER_1929";
                string sqlString = $@"select forummaster.Id,[FRM_CAT_ID],[FRM_TITLE],[FRM_BANNER],forummaster.[created_at],forummaster.[updated_at],forummaster.[created_by]
                                    ,forummaster.[updated_by],[FRM_CONTENT],[USER_NAME]
                                    ,[FRM_LINKS],[FRM_USER_ID],[FRM_FILES],
                                    (case when [USER_ROLE]=1 then 'Admin' 
                                    when  [USER_ROLE]=2 then (select ([CLLR_FIRST_NAME]+' '+[CLLR_LAST_NAME]) from [COUNSELLOR_1925] where [CLLR_USER_NAME]= usermaster.[USER_NAME])
                                    when [USER_ROLE]=3 then (select (M_FIRST_NAME+' '+M_LAST_NAME) from MOODIES_USER_1923 where M_USER_NAME= usermaster.[USER_NAME])
                                    when [USER_ROLE]=4 then 'Guest' else '' end
                                    ) forum_user_name,
                                    (case when [USER_ROLE]=1 then 'Content/assets/img/160x160/img6.jpg' 
                                    when  [USER_ROLE]=2 then (select [CLLR_PROFILE_PIC] from [COUNSELLOR_1925] where [CLLR_USER_NAME]= usermaster.[USER_NAME])
                                    when [USER_ROLE]=3 then (select [M_PROFILE_PIC] from MOODIES_USER_1923 where M_USER_NAME= usermaster.[USER_NAME])
                                    when [USER_ROLE]=4 then 'Content/assets/img/160x160/img6.jpg' else '' end
                                    ) forum_profile_image
                                    from FORUM_MASTER_1929 forummaster
                                    join [dbo].[USER_MASTER_1921] usermaster on forummaster.[FRM_USER_ID]=usermaster.[USER_NAME] 
                                    where (forummaster.IS_APPROVED='YES' or usermaster.USER_NAME=N'{userIdentity.UserName}')";
                var result = await sqlFunction.ExecuteSqlQuery(sqlString);
                if (result.Count > 0)
                {
                    return new AddUpdateDelete() { Status = true, Message = AppMessage.Success, Data = result };
                }
                else
                {
                    return new AddUpdateDelete() { Status = false, Message = AppMessage.NotFound };
                }

            }
            catch (Exception ex)
            {
                return new AddUpdateDelete() { Status = false, Message = AppMessage.SomeInternalError };
            }
        }

        public async Task<AddUpdateDelete> GetForumById(int id)
        {
            try
            {
                if (id > 0)
                {
                    string sqlString = $@"select forum.Id,[FRM_CAT_ID],forum_cat.FRM_CAT_NAME,[FRM_TITLE],[FRM_BANNER],
forum.[created_at],forum.[updated_at],forum.[created_by],forum.[updated_by],[FRM_CONTENT],[FRM_LINKS],[FRM_USER_ID],[FRM_FILES] ,
 (select count(*) from FORUM_VIEWS_1932 where FRM_ID=forum.Id) FRM_VIEW_COUNT,
                                    (select count(*) from FORUM_LIKES_1931 where FRM_ID=forum.Id) FRM_LIKE_COUNT,
 (select count(*) from FORUM_COMMENTS_1930 where FRM_ID=forum.Id) FRM_COMMENTS_COUNT,
(case when exists(select * from FORUM_LIKES_1931 where FRM_ID=forum.Id and FRML_USER_ID=N'{userIdentity.UserName}') Then 1 else 0 end) IS_LIKED,
(case when exists(select * from FORUM_VIEWS_1932 where FRM_ID=forum.Id and FRMV_USER_ID=N'{userIdentity.UserName}') Then 1 else 0 end) IS_VIEWED,
(case when exists(select * from FORUM_REPORT_1934 where FRM_ID=forum.Id and FRMR_USER_ID=N'{userIdentity.UserName}') Then 1 else 0 end) IS_REPORTED,
(case when [USER_ROLE]=1 then 'Admin' 
when  [USER_ROLE]=2 then (select ([CLLR_FIRST_NAME]+' '+[CLLR_LAST_NAME]) from [COUNSELLOR_1925] where [CLLR_USER_NAME]= usermaster.[USER_NAME])
when [USER_ROLE]=3 then (select (M_FIRST_NAME+' '+M_LAST_NAME) from MOODIES_USER_1923 where M_USER_NAME= usermaster.[USER_NAME])
when [USER_ROLE]=4 then 'Guest' else '' end
) forum_user_name,
(case when [USER_ROLE]=1 then 'Content/assets/img/160x160/img6.jpg' 
when  [USER_ROLE]=2 then (select [CLLR_PROFILE_PIC] from [COUNSELLOR_1925] where [CLLR_USER_NAME]= usermaster.[USER_NAME])
when [USER_ROLE]=3 then (select [M_PROFILE_PIC] from MOODIES_USER_1923 where M_USER_NAME= usermaster.[USER_NAME])
when [USER_ROLE]=4 then 'Content/assets/img/160x160/img6.jpg' else '' end
) forum_profile_image,forum.IS_APPROVED,forum.IS_RECOMMENDED
from FORUM_MASTER_1929 forum 
join [dbo].[USER_MASTER_1921] usermaster on forum.[FRM_USER_ID]=usermaster.[USER_NAME]
join FORUM_CATEGORY_1928 forum_cat on forum_cat.Id=forum.FRM_CAT_ID
where forum.Id={id}";
                    var result = await sqlFunction.ExecuteSqlQuery(sqlString);
                    if (result.Count > 0)
                    {
                        return new AddUpdateDelete() { Status = true, Message = AppMessage.Success, Data = result };
                    }
                    else
                    {
                        return new AddUpdateDelete() { Status = false, Message = AppMessage.NotFound };
                    }
                }
                return new AddUpdateDelete() { Status = false, Message = AppMessage.InvaidRequest };
            }
            catch (Exception ex)
            {
                return new AddUpdateDelete() { Status = false, Message = AppMessage.SomeInternalError };
            }
        }


        public async Task<AddUpdateDelete> UpdateForumStatus(int id,string status)
        {
            try
            {
                string sqlString = $@"update FORUM_MASTER_1929 set IS_APPROVED='{status}' where Id={id}";

                var result = await sqlFunction.ExecuteSqlCommandQuery(sqlString);

                if (result > 0)
                {
                    return new AddUpdateDelete() { Status = true, Message = AppMessage.Success };
                }
                else
                {
                    return new AddUpdateDelete() {Status=false,Message=AppMessage.NotFound };
                }

            }
            catch(Exception ex)
            {
                return new AddUpdateDelete() { Status=false,Message=ex.Message};
            }
            
            
        }

        public async Task<AddUpdateDelete> ForumMarkHotTopic(int id, string status)
        {
            try
            {
                string sqlString = $@"update FORUM_MASTER_1929 set IS_RECOMMENDED='{status}' where Id={id}";

                var result = await sqlFunction.ExecuteSqlCommandQuery(sqlString);

                if (result > 0)
                {
                    return new AddUpdateDelete() { Status = true, Message = AppMessage.Success };
                }
                else
                {
                    return new AddUpdateDelete() { Status = false, Message = AppMessage.NotFound };
                }

            }
            catch (Exception ex)
            {
                return new AddUpdateDelete() { Status = false, Message = ex.Message };
            }


        }

        public async Task<AddUpdateDelete> SaveForumViews(ViewsForumModel model)
        {
            try
            {
                if (model != null)
                {
                    string sqlString = $"select *from FORUM_VIEWS_1932 where FRM_ID={model.FRM_ID} and FRMV_USER_ID=N'{userIdentity.UserName}'";
                    var result = await sqlFunction.ExecuteSqlQuery(sqlString);
                    if (result.Count() > 0)
                    {
                        return new AddUpdateDelete() {Status=false,Message="Already view!" };
                    }

                    var modelDic = new Dictionary<string, object>();
                    modelDic.Add("FRM_ID", model.FRM_ID);
                    modelDic.Add("FRMV_USER_ID", userIdentity.UserName);

                    Form_DataTable data = new Form_DataTable();
                    data.action = (int)FormAction.Save;
                    data.formId = (int)FormSetting.FORUM_VIEWS_FORM;
                    data.formfieldDataListTemp = CustomMethods.ConvertDicToNameValuePair(modelDic);
                    data.formGroupKey = Guid.NewGuid().ToString();
                    var formResult = (await formAPIRepository.GeneratedFormData(data)).Data;
                    if (formResult.res == 1)
                    {
                        return new AddUpdateDelete() { Status = true, Message = AppMessage.Success };
                    }
                    else
                    {
                        return new AddUpdateDelete() { Status = false, Message = formResult.Message };
                    }
                }
                else
                {
                    return new AddUpdateDelete() { Status = false, Message = AppMessage.InvaidRequest };
                }
            }
            catch (Exception ex)
            {
                return new AddUpdateDelete() { Status = false, Message = AppMessage.SomeInternalError };
            }
        }

        public async Task<AddUpdateDelete> SaveForumLikes(ForumLikesModel model)
        {
            try
            {
                if (model != null)
                {

                    string sqlString = $"select *from FORUM_LIKES_1931 where FRM_ID={model.FRM_ID} and FRML_USER_ID=N'{userIdentity.UserName}'";
                    var result = await sqlFunction.ExecuteSqlQuery(sqlString);
                    if (result.Count() > 0)
                    {
                        return new AddUpdateDelete() { Status = false, Message = "Already Liked!" };
                    }

                    var modelDic = new Dictionary<string, object>();

                    modelDic.Add("FRM_ID", model.FRM_ID);
                    modelDic.Add("FRML_USER_ID", userIdentity.UserName);

                    Form_DataTable data = new Form_DataTable();
                    data.action = (int)FormAction.Save;
                    data.formId = (int)FormSetting.FORUM_LIKES_FORM;
                    data.formfieldDataListTemp = CustomMethods.ConvertDicToNameValuePair(modelDic);
                    data.formGroupKey = Guid.NewGuid().ToString();
                    var formResult = (await formAPIRepository.GeneratedFormData(data)).Data;
                    if (formResult.res == 1)
                    {
                        return new AddUpdateDelete() { Status = true, Message = AppMessage.Success };
                    }
                    else
                    {
                        return new AddUpdateDelete() { Status = false, Message = formResult.Message };
                    }
                }
                else
                {
                    return new AddUpdateDelete() { Status = false, Message = AppMessage.InvaidRequest };
                }
            }
            catch (Exception ex)
            {
                return new AddUpdateDelete() { Status = false, Message = AppMessage.SomeInternalError };
            }
        }

        public async Task<AddUpdateDelete> DislikeForum(int forumId)
        {
            try
            {
                if (forumId != 0)
                {
                    string sqlString = $@"delete from FORUM_LIKES_1931 where FRM_ID={forumId} and FRML_USER_ID=N'{userIdentity.UserName}'";
                    var result = await sqlFunction.ExecuteSqlCommandQuery(sqlString);
                    if (result > 0)
                    {
                        return new AddUpdateDelete() { Status = true, Message = AppMessage.Success };
                    }
                    else
                    {
                        return new AddUpdateDelete() { Status = false, Message = "Failed!" };
                    }
                }
                else
                {
                    return new AddUpdateDelete() { Status = false, Message = AppMessage.InvaidRequest };
                }
            }
            catch (Exception ex)
            {
                return new AddUpdateDelete() { Status = false, Message = AppMessage.SomeInternalError };
            }
        }

        public async Task<AddUpdateDelete> SaveForumReport(ForumReportModel model)
        {
            try
            {
                if (model != null)
                {
                    string sqlString = $"select *from FORUM_REPORT_1934 where FRM_ID={model.FRM_ID} and FRMR_USER_ID=N'{userIdentity.UserName}'";
                    var result = await sqlFunction.ExecuteSqlQuery(sqlString);
                    if (result.Count() > 0)
                    {
                        return new AddUpdateDelete() { Status = false, Message = "Already reported!" };
                    }

                    var modelDic = new Dictionary<string, object>();

                    modelDic.Add("FRM_ID", model.FRM_ID);
                    modelDic.Add("FRMR_USER_ID", userIdentity.UserName);

                    Form_DataTable data = new Form_DataTable();
                    data.action = (int)FormAction.Save;
                    data.formId = (int)FormSetting.FORUM_REPORT_FORM;
                    data.formfieldDataListTemp = CustomMethods.ConvertDicToNameValuePair(modelDic);
                    data.formGroupKey = Guid.NewGuid().ToString();
                    var formResult = (await formAPIRepository.GeneratedFormData(data)).Data;
                    if (formResult.res == 1)
                    {
                        return new AddUpdateDelete() { Status = true, Message = AppMessage.Success };
                    }
                    else
                    {
                        return new AddUpdateDelete() { Status = false, Message = formResult.Message };
                    }
                }
                else
                {
                    return new AddUpdateDelete() { Status = false, Message = AppMessage.InvaidRequest };
                }
            }
            catch (Exception ex)
            {
                return new AddUpdateDelete() { Status = false, Message = AppMessage.SomeInternalError };
            }
        }

        public async Task<AddUpdateDelete> SaveForumComments(ForumCommentsModel model)
        {
            try
            {
                if (model != null)
                {
                    var modelDic = new Dictionary<string, object>();

                    modelDic.Add("FRM_ID", model.FRM_ID);
                    modelDic.Add("FRM_COMMENT", model.FRM_COMMENT);
                    modelDic.Add("FRM_USER_ID", userIdentity.UserName);

                    Form_DataTable data = new Form_DataTable();
                    data.action = (int)FormAction.Save;
                    data.formId = (int)FormSetting.FORUM_COMMENTS_FORM;
                    data.formfieldDataListTemp = CustomMethods.ConvertDicToNameValuePair(modelDic);
                    data.formGroupKey = Guid.NewGuid().ToString();
                    var formResult = (await formAPIRepository.GeneratedFormData(data)).Data;
                    if (formResult.res == 1)
                    {
                        return new AddUpdateDelete() { Status = true, Message = AppMessage.Success };
                    }
                    else
                    {
                        return new AddUpdateDelete() { Status = false, Message = formResult.Message };
                    }
                }
                else
                {
                    return new AddUpdateDelete() { Status = false, Message = AppMessage.InvaidRequest };
                }
            }
            catch (Exception ex)
            {
                return new AddUpdateDelete() { Status = false, Message = AppMessage.SomeInternalError };
            }
        }

        public async Task<AddUpdateDelete> DeleteForumComments(int id)
        {
            try
            {
                if (id > 0)
                {
                    string sqlString = $@"delete from FORUM_COMMENTS_1930 where Id={id}";
                    var result = await sqlFunction.ExecuteSqlCommandQuery(sqlString);
                    if (result > 0)
                    {
                        return new AddUpdateDelete() { Status = true, Message = AppMessage.Success };
                    }
                    else
                    {
                        return new AddUpdateDelete() { Status = false, Message = "Failed!" };
                    }
                }
                else
                {
                    return new AddUpdateDelete() { Status = false, Message = AppMessage.InvaidRequest };
                }
            }
            catch (Exception ex)
            {
                return new AddUpdateDelete() { Status = false, Message = AppMessage.SomeInternalError };
            }
        }

        public async Task<AddUpdateDelete> SaveForumCommentsLike(ForumCommentsLikeModel model)
        {
            try
            {
                if (model != null)
                {
                    var modelDic = new Dictionary<string, object>();

                    modelDic.Add("FRMC_ID", model.FRMC_ID);
                    modelDic.Add("FRMCL_USER_ID", userIdentity.UserName);

                    Form_DataTable data = new Form_DataTable();
                    data.action = (int)FormAction.Save;
                    data.formId = (int)FormSetting.FORUM_COMMENTS_LIKE_FORM;
                    data.formfieldDataListTemp = CustomMethods.ConvertDicToNameValuePair(modelDic);
                    data.formGroupKey = Guid.NewGuid().ToString();
                    var formResult = (await formAPIRepository.GeneratedFormData(data)).Data;
                    if (formResult.res == 1)
                    {
                        return new AddUpdateDelete() { Status = true, Message = AppMessage.Success };
                    }
                    else
                    {
                        return new AddUpdateDelete() { Status = false, Message = formResult.Message };
                    }
                }
                else
                {
                    return new AddUpdateDelete() { Status = false, Message = AppMessage.InvaidRequest };
                }
            }
            catch (Exception ex)
            {
                return new AddUpdateDelete() { Status = false, Message = AppMessage.SomeInternalError };
            }
        }

        public async Task<AddUpdateDelete> DislikeForumComments(int forumCommentId)
        {
            try
            {
                if (forumCommentId != 0)
                {
                    string sqlString = $@"delete from FORUM_COMMENTS_LIKE_1933 where FRMC_ID={forumCommentId} and FRMCL_USER_ID=N'{userIdentity.UserName}'";
                    var result = await sqlFunction.ExecuteSqlCommandQuery(sqlString);
                    if (result > 0)
                    {
                        return new AddUpdateDelete() { Status = true, Message = AppMessage.Success };
                    }
                    else
                    {
                        return new AddUpdateDelete() { Status = false, Message = "Failed!" };
                    }
                }
                else
                {
                    return new AddUpdateDelete() { Status = false, Message = AppMessage.InvaidRequest };
                }
            }
            catch (Exception ex)
            {
                return new AddUpdateDelete() { Status = false, Message = AppMessage.SomeInternalError };
            }
        }

        public async Task<AddUpdateDelete> SaveForumCommentsReport(ForumCommentsReportModel model)
        {
            try
            {
                if (model != null)
                {
                    var modelDic = new Dictionary<string, object>();

                    modelDic.Add("FRMC_ID", model.FRMC_ID);
                    modelDic.Add("FRMCR_USER_ID", userIdentity.UserName);

                    Form_DataTable data = new Form_DataTable();
                    data.action = (int)FormAction.Save;
                    data.formId = (int)FormSetting.FORUM_COMMENTS_REPORT_FORM;
                    data.formfieldDataListTemp = CustomMethods.ConvertDicToNameValuePair(modelDic);
                    data.formGroupKey = Guid.NewGuid().ToString();
                    var formResult = (await formAPIRepository.GeneratedFormData(data)).Data;
                    if (formResult.res == 1)
                    {
                        return new AddUpdateDelete() { Status = true, Message = AppMessage.Success };
                    }
                    else
                    {
                        return new AddUpdateDelete() { Status = false, Message = formResult.Message };
                    }
                }
                else
                {
                    return new AddUpdateDelete() { Status = false, Message = AppMessage.InvaidRequest };
                }
            }
            catch (Exception ex)
            {
                return new AddUpdateDelete() { Status = false, Message = AppMessage.SomeInternalError };
            }
        }
        public async Task<AddUpdateDelete> GetIsRecommendedForumList()
        {
            try
            {
                string sqlString = $@"select top(5) forum.*,forum_cat.FRM_CAT_NAME,
                                    (select count(*) from FORUM_VIEWS_1932 where FRM_ID=forum.Id) FRM_VIEW_COUNT,
                                    (select count(*) from FORUM_LIKES_1931 where FRM_ID=forum.Id) FRM_LIKE_COUNT,
                                     (select count(*) from FORUM_COMMENTS_1930 where FRM_ID=forum.Id) FRM_COMMENTS_COUNT,
                                    (case when exists(select * from FORUM_LIKES_1931 where FRM_ID=forum.Id and FRML_USER_ID=N'{userIdentity.UserName}') Then 1 else 0 end) IS_LIKED,
                                    (case when [USER_ROLE]=1 then 'Admin' 
when  [USER_ROLE]=2 then (select ([CLLR_FIRST_NAME]+' '+[CLLR_LAST_NAME]) from [COUNSELLOR_1925] where [CLLR_USER_NAME]= usermaster.[USER_NAME])
when [USER_ROLE]=3 then (select (M_FIRST_NAME+' '+M_LAST_NAME) from MOODIES_USER_1923 where M_USER_NAME= usermaster.[USER_NAME])
when [USER_ROLE]=4 then 'Guest' else '' end
) forum_user_name,
(case when [USER_ROLE]=1 then 'Content/assets/img/160x160/img6.jpg' 
when  [USER_ROLE]=2 then (select [CLLR_PROFILE_PIC] from [COUNSELLOR_1925] where [CLLR_USER_NAME]= usermaster.[USER_NAME])
when [USER_ROLE]=3 then (select [M_PROFILE_PIC] from MOODIES_USER_1923 where M_USER_NAME= usermaster.[USER_NAME])
when [USER_ROLE]=4 then 'Content/assets/img/160x160/img6.jpg' else '' end
) forum_profile_image
from [dbo].[FORUM_MASTER_1929]  forum 
                                    join FORUM_CATEGORY_1928 forum_cat on forum_cat.Id=forum.FRM_CAT_ID
join [dbo].[USER_MASTER_1921] usermaster on forum.[FRM_USER_ID]=usermaster.[USER_NAME]
                                    where IS_RECOMMENDED='YES' order by forum.[created_at] desc";
                var result = await sqlFunction.ExecuteSqlQuery(sqlString);
                if (result.Count > 0)
                {
                    return new AddUpdateDelete() { Status = true, Message = AppMessage.Success, Data = result };
                }
                else
                {
                    return new AddUpdateDelete() { Status = false, Message = AppMessage.NotFound };
                }
            }
            catch (Exception ex)
            {
                return new AddUpdateDelete() { Status = false, Message = AppMessage.SomeInternalError };
            }
        }

        public async Task<AddUpdateDelete<List<IDictionary<string, object>>>> GetForumByCategories(ArticleFilterViewModel data)
        {
            try
            {
                string[] filters = new string[] { "FRM_CAT_ID", "C.FRM_CAT_NAME", "C.IS_ACTIVE", "FRM_TITLE", "FRM_BANNER", "FRM_CONTENT", "FRM_LINKS", "FRM_USER_ID", "FRM_FILES", "IS_RECOMMENDED", "FRM_VIEW_COUNT", "FRM_LIKE_COUNT", "FRM_COMMENTS_COUNT" , "FORUM_USER_NAME", "FORUM_PROFILE_IMAGE" };

                string column = "", dir = "";
                if (data.sorters != null && data.sorters.Count() > 0)
                {
                    if (data.sorters.FirstOrDefault().field != "" && data.sorters.FirstOrDefault().field != "string")
                    {
                        column = data.sorters.FirstOrDefault().field;
                        dir = data.sorters.FirstOrDefault().dir;
                    }
                    else
                    {
                        column = "created_at";
                        dir = "desc";
                    }
                }
                else
                {
                    column = "created_at";
                    dir = "desc";
                }



                List<string> applyFilter = new List<string>();

                string applyFilterQuery = string.Join(" and ", applyFilter);
                applyFilterQuery = applyFilterQuery.TrimEnd("and ".ToCharArray());

                int PageSize = data.size > 0 ? data.size : 20;
                int PageNumber = data.page > 0 ? data.page : 1;

                string strSql = string.Empty;

                string categoryFilter = "";
                if (data.catid != 0)
                {
                    categoryFilter = $" and F.FRM_CAT_ID={data.catid}";
                }
                strSql = $@"declare @PageSize int= {PageSize}, 
                           @PageNumber int= {PageNumber}; with formdata as 
                           (select F.*,C.[FRM_CAT_NAME], 
                           (select count(*) from FORUM_VIEWS_1932 where FRM_ID=F.Id) FRM_VIEW_COUNT,
                           (select count(*) from FORUM_LIKES_1931 where FRM_ID=F.Id) FRM_LIKE_COUNT,
                           (select count(*) from FORUM_COMMENTS_1930 where FRM_ID=F.Id) FRM_COMMENTS_COUNT,
(case when [USER_ROLE]=1 then 'Admin' 
when  [USER_ROLE]=2 then (select ([CLLR_FIRST_NAME]+' '+[CLLR_LAST_NAME]) from [COUNSELLOR_1925] where [CLLR_USER_NAME]= usermaster.[USER_NAME])
when [USER_ROLE]=3 then (select (M_FIRST_NAME+' '+M_LAST_NAME) from MOODIES_USER_1923 where M_USER_NAME= usermaster.[USER_NAME])
when [USER_ROLE]=4 then 'Guest' else '' end
) FORUM_USER_NAME,
(case when [USER_ROLE]=1 then 'Content/assets/img/160x160/img6.jpg' 
when  [USER_ROLE]=2 then (select [CLLR_PROFILE_PIC] from [COUNSELLOR_1925] where [CLLR_USER_NAME]= usermaster.[USER_NAME])
when [USER_ROLE]=3 then (select [M_PROFILE_PIC] from MOODIES_USER_1923 where M_USER_NAME= usermaster.[USER_NAME])
when [USER_ROLE]=4 then 'Content/assets/img/160x160/img6.jpg' else '' end
) FORUM_PROFILE_IMAGE
                           from [FORUM_MASTER_1929] F 
                           join [dbo].[FORUM_CATEGORY_1928] C on F.[FRM_CAT_ID]=C.Id 
join [dbo].[USER_MASTER_1921] usermaster on F.[FRM_USER_ID]=usermaster.[USER_NAME]
                          where (F.IS_APPROVED='YES' or usermaster.USER_NAME=N'{userIdentity.UserName}')  {categoryFilter}
                           ) 
                           Select COUNT(*) OVER() total_records,@PageSize size, @PageNumber as 'page',* from formdata ORDER BY {column} {dir} OFFSET @PageSize * (@PageNumber - 1) ROWS 
                           FETCH NEXT @PageSize ROWS ONLY OPTION(RECOMPILE);";


                var result = await sqlFunction.ExecuteSqlQuery(strSql);
                if (result.Count > 0)
                {
                    return new AddUpdateDelete<List<IDictionary<string, object>>>() { Status = true, Message = AppMessage.Success, Data = result.ToList() };
                    //return new AddUpdateDelete<IDictionary<string, object>>() { Status = true, Data = result.FirstOrDefault() };
                }
                else
                {
                    return new AddUpdateDelete<List<IDictionary<string, object>>>() { Status = false, Message = AppMessage.NotFound };

                    //return new AddUpdateDelete() { Status = false, Message = AppMessage.NotFound };
                }

            }
            catch (Exception ex)
            {
                return new AddUpdateDelete<List<IDictionary<string, object>>>() { Status = false, Message = ex.Message };
            }
        }

        public async Task<AddUpdateDelete<List<IDictionary<string, object>>>> GetForumCommentsById(int forumid, FilterViewModel data)
        {
            try
            {
                string column = "", dir = "";

                column = "created_at";
                dir = "desc";

                int PageSize = data.size > 0 ? data.size : 20;
                int PageNumber = data.page > 0 ? data.page : 1;

                string strSql = string.Empty;

                strSql = $@"declare @PageSize int= {PageSize}, 
                           @PageNumber int= {PageNumber}; with formdata as 
                           (select forum_com.*,fourm.FRM_TITLE, (user_master.FIRST_NAME+' '+user_master.LAST_NAME) FORUM_USER_NAME,user_master.PROFILE_PIC FORUM_PROFILE_IMAGE,
                        (select Count(*) from FORUM_COMMENTS_LIKE_1933 where FRMC_ID=forum_com.Id) as FRM_COMMNETS_LIKE_COUNT,
						(case when exists(select * from FORUM_COMMENTS_LIKE_1933 where FRMC_ID=forum_com.Id and FRMCL_USER_ID=N'{userIdentity.UserName}') Then 1 else 0 end) IS_LIKED,
						(case when exists(select * from FORUM_COMMENT_REPORT_1935 where FRMC_ID=forum_com.Id and FRMCR_USER_ID=N'{userIdentity.UserName}') Then 1 else 0 end) IS_REPORTED
						from [FORUM_COMMENTS_1930] forum_com
						join [FORUM_MASTER_1929] fourm on forum_com.FRM_ID=fourm.Id
						join all_user_details_view user_master on forum_com.FRM_USER_ID=user_master.[USER_ID]
                        where fourm.Id={forumid}
                        ) 
                           Select COUNT(*) OVER() total_records,@PageSize size, @PageNumber as 'page',* from formdata ORDER BY {column} {dir} OFFSET @PageSize * (@PageNumber - 1) ROWS 
                           FETCH NEXT @PageSize ROWS ONLY OPTION(RECOMPILE);";

                var result = await sqlFunction.ExecuteSqlQuery(strSql);
                if (result.Count > 0)
                {
                    return new AddUpdateDelete<List<IDictionary<string, object>>>() { Status = true, Message = AppMessage.Success, Data = result.ToList() };
                }
                else
                {
                    return new AddUpdateDelete<List<IDictionary<string, object>>>() { Status = false, Message = AppMessage.NotFound };

                    //return new AddUpdateDelete() { Status = false, Message = AppMessage.NotFound };
                }

            }
            catch (Exception ex)
            {
                return new AddUpdateDelete<List<IDictionary<string, object>>>() { Status = false, Message = ex.Message };
            }
        }

    }
}
