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
    public class ArticleService : IArticleService
    {
        private readonly ISqlFunction sqlFunction;
        private readonly IFormAPIRepository formAPIRepository;
        private readonly IUserIdentity userIdentity;

        public ArticleService(ISqlFunction sqlFunction, IFormAPIRepository formAPIRepository,IUserIdentity userIdentity)
        {
            this.sqlFunction = sqlFunction;
            this.formAPIRepository = formAPIRepository;
            this.userIdentity = userIdentity;
        }

        public async Task<AddUpdateDelete> CreateArticle(ArticleViewModel model)
        {
            try
            {
                if (model != null)
                {
                    var modelDic = new Dictionary<string, object>();

                    modelDic.Add("AR_IMAGES", model.AR_IMAGES);
                    modelDic.Add("AR_CAT_ID", model.AR_CAT_ID);
                    modelDic.Add("AR_TITLE", model.AR_TITLE);
                    modelDic.Add("AR_YOUTUBE_LINKS", model.AR_YOUTUBE_LINKS);
                    modelDic.Add("AR_CONTENT", model.AR_CONTENT);
                    modelDic.Add("IS_ADMIN_APPROVED","NO");
                    modelDic.Add("CLLR_ID", model.CLLR_ID);
                    modelDic.Add("IS_RECOMMENDED", "NO");

                    Form_DataTable data = new Form_DataTable();
                    data.action = (int)FormAction.Save;
                    data.formId = (int)FormSetting.ARTICLE_FORM;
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

        public async Task<AddUpdateDelete> UpdateArticle(int id, UpdateArticleViewModel model)
        {
            try
            {
                if (model != null)
                {
                    string sqlString = null;
                    if (id > 0)
                    {
                        sqlString = $@"select * from ARTICLE_MASTER_1927 where Id={id}";
                    }
                    Form_DataTable editApp = new Form_DataTable();

                    var result = await sqlFunction.ExecuteSqlQuery(sqlString);
                    if (result.Count > 0)
                    {
                        var articledata = result.FirstOrDefault();

                        var modelDic = new Dictionary<string, object>();

                        modelDic.Add("AR_IMAGES", model.AR_IMAGES);
                        modelDic.Add("AR_CAT_ID", model.AR_CAT_ID);
                        modelDic.Add("AR_TITLE", model.AR_TITLE);
                        modelDic.Add("AR_YOUTUBE_LINKS", model.AR_YOUTUBE_LINKS);
                        modelDic.Add("AR_CONTENT", model.AR_CONTENT);


                        editApp.formId = (int)FormSetting.ARTICLE_FORM;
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

        public async Task<AddUpdateDelete> DeleteArticle(int id)
        {
            try
            {
                if (id > 0)
                {
                    string sqlString = null;

                    sqlString = $@"delete  from ARTICLE_MASTER_1927 where Id={id}";

                    var result = await sqlFunction.ExecuteSqlQuery(sqlString);
                    if (result.Count != 0)
                    {
                        return new AddUpdateDelete() { Status = true, Message = "Article Deleted!" };
                    }
                    else
                    {
                        return new AddUpdateDelete() { Status = false, Message = "Failed" };
                    }
                }
                return new AddUpdateDelete() { Status = false, Message = AppMessage.InvaidRequest };
            }
            catch (Exception ex)
            {
                return new AddUpdateDelete() { Status = false, Message = AppMessage.SomeInternalError };
            }
        }

        public async Task<AddUpdateDelete> GetArticle()
        {
            try
            {
                string sqlString = $@"select articleMaster.Id,[AR_IMAGES],[AR_CAT_ID],[AR_TITLE],articleMaster.[created_at],articleMaster.[updated_at],articleMaster.[created_by],
                                    articleMaster.[updated_by],[AR_YOUTUBE_LINKS],[AR_CONTENT],articleMaster.[IS_ADMIN_APPROVED],[AR_APPROVED_DATE],[CLLR_ID],
                                    (case when [CLLR_ID]=0 or [CLLR_ID] is NULL then 'Admin'
                                    else ([CLLR_FIRST_NAME] + ' ' +[CLLR_LAST_NAME]) 
                                    end)councellor_name,
                                    (case when [CLLR_ID]=0 or [CLLR_ID] is NULL then '{AppSettings.default_image}'
                                    else [CLLR_PROFILE_PIC] 
                                    end) [CLLR_PROFILE_PIC]
                                                    from ARTICLE_MASTER_1927 articleMaster
                                       left join [dbo].[COUNSELLOR_1925] counsellor on articleMaster.CLLR_ID = counsellor.Id
                                    where (articleMaster.IS_ADMIN_APPROVED='YES' or counsellor.CLLR_USER_NAME=N'{userIdentity.UserName}')";
                var result = await sqlFunction.ExecuteSqlQuery(sqlString);
                if (result.Count() > 0)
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

        public async Task<AddUpdateDelete> GetArticleById(int id)
        {
            try
            {
                if (id > 0)
                {
                    string sqlString = $@"select articleMaster.Id,[AR_IMAGES],[AR_CAT_ID],[AR_TITLE],articleMaster.[created_at],articleMaster.[updated_at],articleMaster.[created_by],
                                          articleMaster.[updated_by],[AR_YOUTUBE_LINKS],[AR_CONTENT],articleMaster.[IS_ADMIN_APPROVED],[AR_APPROVED_DATE],[CLLR_ID],
                                          article_cat.AR_CAT_NAME,(case when [CLLR_ID]=0 or [CLLR_ID] is NULL then 'Admin'
                                          else ([CLLR_FIRST_NAME] + ' ' +[CLLR_LAST_NAME]) 
                                          end)councellor_name,
                                          (case when [CLLR_ID]=0 or [CLLR_ID] is NULL then '{AppSettings.default_image}'
                                          else [CLLR_PROFILE_PIC] 
                                          end) [CLLR_PROFILE_PIC],articleMaster.IS_RECOMMENDED,articleMaster.AR_ADMIN_COMMENT
                                          from ARTICLE_MASTER_1927 articleMaster
                                          join ARTICLE_CATEGORY_1926 article_cat on articleMaster.AR_CAT_ID=article_cat.Id
                                          left join [dbo].[COUNSELLOR_1925] counsellor on articleMaster.CLLR_ID=counsellor.Id 
                                          where articleMaster.Id={id}";
                    var result = await sqlFunction.ExecuteSqlQuery(sqlString);
                    if (result.Count() > 0)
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

        public async Task<AddUpdateDelete> GetIsRecommendedArticleList()
        {
            try
            {
                string sqlString = $@"select top(5) artical.*,artical_cat.AR_CAT_NAME ,
                                          (case when [CLLR_ID]=0 or [CLLR_ID] is NULL then 'Admin'
                                          else ([CLLR_FIRST_NAME] + ' ' +[CLLR_LAST_NAME]) 
                                          end)councellor_name,
                                          (case when [CLLR_ID]=0 or [CLLR_ID] is NULL then '{AppSettings.default_image}'
                                          else [CLLR_PROFILE_PIC] 
                                          end) [CLLR_PROFILE_PIC]
                                          from [dbo].[ARTICLE_MASTER_1927] artical
                                    join ARTICLE_CATEGORY_1926 artical_cat on artical_cat.Id=artical.AR_CAT_ID
                                    left join [dbo].[COUNSELLOR_1925] counsellor on artical.CLLR_ID  = counsellor.Id
                                    where IS_RECOMMENDED='YES' and IS_ADMIN_APPROVED='YES' order by artical.[created_at] desc";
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

        public async Task<AddUpdateDelete<List<IDictionary<string, object>>>> GetArticleByCategories(ArticleFilterViewModel data)
        {
            try
            {
                //string[] filters = new string[] { "AR_CAT_NAME", "AR_IMAGES", "AR_TITLE", "AR_YOUTUBE_LINKS", "AR_CONTENT"};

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

                int PageSize = data.size > 0 ? data.size : 20;
                int PageNumber = data.page > 0 ? data.page : 1;

                string strSql = string.Empty;

                string categoryFilter = "";
                if (data.catid != 0)
                {
                    categoryFilter = $" and article.AR_CAT_ID={data.catid}";
                }


                strSql = $@"declare @PageSize int= {PageSize}, 
                           @PageNumber int= {PageNumber}; with formdata as 
                           (select 
                            article.*,art_cat.AR_CAT_NAME,
                            (case when [CLLR_ID]=0 or [CLLR_ID] is NULL then 'Admin'
                                          else ([CLLR_FIRST_NAME] + ' ' +[CLLR_LAST_NAME]) 
                                          end)councellor_name,
                                          (case when [CLLR_ID]=0 or [CLLR_ID] is NULL then '{AppSettings.default_image}'
                                          else [CLLR_PROFILE_PIC] 
                                          end) [CLLR_PROFILE_PIC]
                            from ARTICLE_MASTER_1927 article
                            join [dbo].ARTICLE_CATEGORY_1926 art_cat on article.AR_CAT_ID=art_cat.Id
                            left join [dbo].[COUNSELLOR_1925] counsellor on article.CLLR_ID  = counsellor.Id
                            where (article.IS_ADMIN_APPROVED='YES' or counsellor.CLLR_USER_NAME=N'{userIdentity.UserName}') {categoryFilter}) 
                            Select COUNT(*) OVER() total_records, @PageSize size, @PageNumber as 'page',* from formdata ORDER BY {column} {dir} OFFSET @PageSize * (@PageNumber - 1) ROWS 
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

        public async Task<AddUpdateDelete> UpdateArticleStatus(int id, string status)
        {
            try
            {
                string approveDate = status == "YES" ? DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") : "";

                string sqlString = $@"update ARTICLE_MASTER_1927 set IS_ADMIN_APPROVED='{status}',AR_APPROVED_DATE='{approveDate}' where Id={id}";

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

        public async Task<AddUpdateDelete> ArticleMarkHotTopic(int id, string status)
        {
            try
            {
                string sqlString = $@"update ARTICLE_MASTER_1927 set IS_RECOMMENDED='{status}' where Id={id}";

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
        public async Task<AddUpdateDelete> SubmitAdminComment(ArticleAdminComment data)
        {
            try
            {
                string sqlString = $@"update ARTICLE_MASTER_1927 set AR_ADMIN_COMMENT=N'{data.comment}' where Id={data.id}";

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

    }
}
