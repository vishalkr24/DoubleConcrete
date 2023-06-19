using Dapper;
using FormGeneratorDTOs.DTOs;
using DCP.DTO.Article;
using DCP.DTO.Common;
using DCP.Service.IRepository;
using DCP.Utility.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Mvc;

namespace DCP.Service.Repository
{
    public class AdminService:IAdminService
    {
        private readonly ISqlFunction sqlFunction;

        public AdminService(ISqlFunction sqlFunction)
        {
            this.sqlFunction = sqlFunction;
        }

        public async Task<IDictionary<string,object>> GetDashboardInfo()
        {
            DynamicParameters parameters=new DynamicParameters();
            var result = await sqlFunction.ExecuteSqlQuery("sp_get_dashboard_info", parameters, System.Data.CommandType.StoredProcedure);
            return result.FirstOrDefault();
        }


        public async Task<AddUpdateDelete<List<IDictionary<string, object>>>> GetAllSchedule(Form_DataTable data)
        {
            try
            {
                string sqlQuery = $@"DECLARE @retval nvarchar(max);       DECLARE @sQuery nvarchar(max); DECLARE @ParmDefinition nvarchar(max);                           DECLARE @customTitleQuery nvarchar(max);                           
                            IF OBJECT_ID(N'tempdb..#temptable') IS NOT NULL  BEGIN DROP TABLE #temptable END   ;with cte1 as( select distinct f.*,f.resources 'resourceId'   , (dbo.[GetSubQueryCalender](f.formGroupKey)) customTitle,   
                            (  select STUFF((SELECT ',' + convert(nvarchar, f2.referrenceFormId) from form_calenderreferrence f2     where f2.formgroupkey = f.formGroupKey  FOR XML PATH('')), 1, 1, '')   ) customForms  , 
                            (  select STUFF((SELECT ',' + convert(nvarchar, f2.referrenceId) from form_calenderreferrence f2      where f2.formgroupkey = f.formGroupKey   FOR XML PATH('')), 1, 1, '')   ) customFormIds,  '' referrences_1,  '' referrences_2,  '' referrences_3,   cllr_session.[SESSION_STATUS],cllr_session.Id SESSION_ID
                            from CALENDAR_FORM_1951 f    
                            inner join form_calenderreferrence f1 on f.formGroupKey=f1.formgroupkey   
                            join COUNSELLING_SESSION_1966 cllr_session on f.Id=cllr_session.EVENT_ID
                            left join COUNSELLOR_1925 on COUNSELLOR_1925.formId=f1.referrenceFormId and COUNSELLOR_1925.Id=f1.referrenceId  
							left join MOODIES_USER_1923 on MOODIES_USER_1923.formId=f1.referrenceFormId and MOODIES_USER_1923.Id=f1.referrenceId  
                            where f.formid={(int)FormSetting.MOODIES_CALENDAR_FORM} and f.service in ('TEXT','VIDEO','AUDIO')    and  {data.filter.value}  ) ,
                            cte2 as ( select ROW_NUMBER() OVER(ORDER BY Id) ROWNUMBER , * from cte1	 where len(customtitle)>0)  select* into #temptable from cte2  where len(customtitle)>0;    
                            declare @counter int= 0, @c int= 1;    select @counter = (select count(1) from #temptable)	while @c <= @counter    begin    select @customTitleQuery = customTitle from #temptable where ROWNUMBER=@c; 
                            SET @sQuery= ' select @retvalOUT = (' + @customTitleQuery + ')'    
                            SET @ParmDefinition = N'@retvalOUT nvarchar(max) OUTPUT';    
                            EXEC sp_executesql @sQuery, @ParmDefinition, @retvalOUT = @retval OUTPUT;    update #temptable set customTitle=@retval where ROWNUMBER=@c;	set @c = @c + 1;  end  select* from #temptable";
                var result = await sqlFunction.ExecuteSqlQuery(sqlQuery);
                return new AddUpdateDelete<List<IDictionary<string, object>>>() { Status = true, Message = "Success", Data = result };
            }
            catch (Exception ex)
            {
                return new AddUpdateDelete<List<IDictionary<string, object>>>() { Status = false, Message = ex.Message, Data = new List<IDictionary<string, object>>() };
            }

        }

        public async Task<AddUpdateDelete<List<IDictionary<string, object>>>> GetTransactionTableData (GenerateDynamicFormData data)
        {
            try
            {
                Dictionary<string, string> filters = new Dictionary<string, string>() {
                    { "USER_NAME","m_user.M_USER_NAME"},
                    { "USER_NICK_NAME","m_user.M_NICK_NAME"},
                    { "CLLR_FIRST_NAME","cllr.CLLR_FIRST_NAME"},
                    { "CLLR_LAST_NAME","cllr.CLLR_LAST_NAME"},
                    { "SERVICE_TYPE","cllr_seesion.SERVICE_TYPE"},
                    { "start","clr.[start]"},
                    { "end","clr.[end]"},
                    { "SESSION_STATUS","cllr_seesion.SESSION_STATUS"},
                    { "ATTENDANCE","cllr_seesion.ATTENDANCE"},
                    { "M_USER_FEEDBACK","feed.M_USER_FEEDBACK"},
                    { "RATTING_POINT","feed.RATTING_POINT"},
                    { "CLLR_FEEDBCAK","feed.CLLR_FEEDBCAK"},
                    { "created_at","cllr.created_at"},
                };

                string column = "", dir = "";
                if (data.sorters != null && data.sorters.Count() > 0)
                {
                    column = data.sorters.FirstOrDefault().field;
                    dir = data.sorters.FirstOrDefault().dir;
                }
                else
                {
                    column = "created_at";
                    dir = "desc";
                }

                List<string> applyFilter = new List<string>();
                if (data.filters != null && data.filters.Count() > 0)
                {
                    foreach (var item in data.filters)
                    {
                        if (filters.Any(x => x.Key==item.field) && !string.IsNullOrEmpty(item.value))
                        {
                            var filter = filters[item.field];

                            filter = filter + " like N'%" + item.value + "%'";
                            applyFilter.Add(filter);
                        }
                    }
                }

                string applyFilterQuery = string.Join(" and ", applyFilter);
                applyFilterQuery = applyFilterQuery.TrimEnd("and ".ToCharArray());

                int PageSize = data.size > 0 ? data.size : 20;
                int PageNumber = data.page > 0 ? data.page : 1;

                string sqlQuery = $@"declare @PageSize int={PageSize} ,  @PageNumber int={PageNumber} ; with formdata as (
                                    select distinct m_user.M_USER_NAME [USER_NAME],m_user.M_NICK_NAME USER_NICK_NAME,cllr.CLLR_FIRST_NAME,cllr.CLLR_LAST_NAME,cllr_seesion.SERVICE_TYPE,clr.[start],clr.[end],cllr_seesion.SESSION_STATUS,cllr_seesion.ATTENDANCE,feed.M_USER_FEEDBACK,feed.RATTING_POINT,feed.CLLR_FEEDBCAK,cllr_seesion.created_at
                                    from COUNSELLING_SESSION_1966 cllr_seesion
                                    join CALENDAR_FORM_1951 clr on cllr_seesion.EVENT_ID=clr.Id
                                    join COUNSELLOR_1925 cllr on cllr_seesion.CLLR_USER_ID=cllr.CLLR_USER_NAME
                                    join MOODIES_USER_1923 m_user on cllr_seesion.M_USER_ID=m_user.M_USER_NAME
                                    join USER_MASTER_1921 user_master_cllr on cllr.CLLR_USER_NAME=user_master_cllr.USER_NAME
                                    join USER_MASTER_1921 user_master_client on m_user.M_USER_NAME=user_master_client.USER_NAME
                                    left join COUNSELLING_FEEDBACK_1967 feed on cllr_seesion.Id=feed.SESSION_ID
                                    {(!string.IsNullOrEmpty(applyFilterQuery) ? " where " + applyFilterQuery : "")}
                                    )
                                    Select COUNT(*) OVER() total_records,@PageSize size, @PageNumber as 'page',* from formdata  ORDER BY {column} {dir} OFFSET @PageSize * (@PageNumber - 1) ROWS   FETCH NEXT @PageSize ROWS ONLY OPTION(RECOMPILE);";
                var result = await sqlFunction.ExecuteSqlQuery(sqlQuery);
                return new AddUpdateDelete<List<IDictionary<string, object>>>() { Status = true, Message = "Success", Data = result };
            }
            catch (Exception ex)
            {
                return new AddUpdateDelete<List<IDictionary<string, object>>>() { Status = false, Message = ex.Message, Data = new List<IDictionary<string, object>>() };
            }
        }
        

        public async Task<AddUpdateDelete<List<IDictionary<string, object>>>> GetForumMaster(ForumMasterFilterViewModel data)
        {
            try
            {
                Dictionary<string, string> filters = new Dictionary<string, string>() {
                    { "FRM_TITLE","F.FRM_TITLE"},
                    { "FRM_CAT_NAME","C.FRM_CAT_NAME"},
                    { "IS_RECOMMENDED","F.IS_RECOMMENDED"},
                    { "FORUM_USER_NAME","user_master.FIRST_NAME"}
                };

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
                if (data.filters != null && data.filters.Count() > 0)
                {
                    foreach (var item in data.filters)
                    {
                        if (filters.Any(x => x.Key == item.field) && !string.IsNullOrEmpty(item.value))
                        {
                            if (item.field == "FORUM_USER_NAME")
                            {
                                string filter = " (user_master.FIRST_NAME like N'%" + item.value + "%' or user_master.LAST_NAME like N'%" + item.value + "%' or  (user_master.FIRST_NAME+' '+user_master.LAST_NAME) like '%" + item.value + "%')";
                                applyFilter.Add(filter);
                            }
                            else
                            {
                                var filter = filters[item.field];

                                filter = filter + " like N'%" + item.value + "%'";
                                applyFilter.Add(filter);
                            }
                        }
                    }
                }

                if (data.catId != 0)
                {
                    applyFilter.Add(" F.FRM_CAT_ID="+data.catId);
                }

                string applyFilterQuery = string.Join(" and ", applyFilter);
                applyFilterQuery = applyFilterQuery.TrimEnd("and ".ToCharArray());


                

                int PageSize = data.size > 0 ? data.size : 20;
                int PageNumber = data.page > 0 ? data.page : 1;

                string strSql = $@"declare @PageSize int= {PageSize}, 
                           @PageNumber int= {PageNumber}; with formdata as 
                           (select F.*,C.[FRM_CAT_NAME], 
                           (select count(*) from FORUM_VIEWS_1932 where FRM_ID=F.Id) FRM_VIEW_COUNT,
                           (select count(*) from FORUM_LIKES_1931 where FRM_ID=F.Id) FRM_LIKE_COUNT,
                           (select count(*) from FORUM_COMMENTS_1930 where FRM_ID=F.Id) FRM_COMMENTS_COUNT,
                           (user_master.FIRST_NAME+' '+user_master.LAST_NAME) FORUM_USER_NAME
                           from [FORUM_MASTER_1929] F 
                           join [dbo].[FORUM_CATEGORY_1928] C on F.[FRM_CAT_ID]=C.Id 
                           join all_user_details_view user_master on F.FRM_USER_ID=user_master.[USER_ID]
                            {(!string.IsNullOrEmpty(applyFilterQuery)?"where "+ applyFilterQuery:"")}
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


        public async Task<AddUpdateDelete<List<IDictionary<string, object>>>> GetAllTransactionTableData()
        {
            try
            {
                string sqlQuery = $@"select distinct m_user.M_USER_NAME [USER_NAME],m_user.M_NICK_NAME USER_NICK_NAME,cllr.CLLR_FIRST_NAME,cllr.CLLR_LAST_NAME,cllr_seesion.SERVICE_TYPE,clr.[start],
                                    clr.[end],cllr_seesion.SESSION_STATUS,cllr_seesion.ATTENDANCE,feed.M_USER_FEEDBACK,feed.RATTING_POINT,feed.CLLR_FEEDBCAK,cllr_seesion.created_at
                                    from COUNSELLING_SESSION_1966 cllr_seesion
                                    join CALENDAR_FORM_1951 clr on cllr_seesion.EVENT_ID=clr.Id
                                    join COUNSELLOR_1925 cllr on cllr_seesion.CLLR_USER_ID=cllr.CLLR_USER_NAME
                                    join MOODIES_USER_1923 m_user on cllr_seesion.M_USER_ID=m_user.M_USER_NAME
                                    join USER_MASTER_1921 user_master_cllr on cllr.CLLR_USER_NAME=user_master_cllr.USER_NAME
                                    join USER_MASTER_1921 user_master_client on m_user.M_USER_NAME=user_master_client.USER_NAME
                                    left join COUNSELLING_FEEDBACK_1967 feed on cllr_seesion.Id=feed.SESSION_ID";
                var result = await sqlFunction.ExecuteSqlQuery(sqlQuery);
                return new AddUpdateDelete<List<IDictionary<string, object>>>() { Status = true, Message = "Success", Data = result };
            }
            catch (Exception ex)
            {
                return new AddUpdateDelete<List<IDictionary<string, object>>>() { Status = false, Message = ex.Message, Data = new List<IDictionary<string, object>>() };
            }
        }


        public async Task<AddUpdateDelete<List<IDictionary<string, object>>>> GetCounsellorActivity(CllrActivityFilterViewModel data)
        {
            try
            {
                Dictionary<string, string> filters = new Dictionary<string, string>() {
                    { "USER_NAME","mu.M_USER_NAME"},
                    { "USER_NICK_NAME","mu.M_NICK_NAME"},
                    { "CLLR_FIRST_NAME","cllr.CLLR_FIRST_NAME"},
                    { "CLLR_LAST_NAME","cllr.CLLR_LAST_NAME"},
                    { "COUNSELLING_TYPE","cs.SERVICE_TYPE"},
                    { "STATUS","cs.SESSION_STATUS"},
                    { "ATTENDANCE","cs.ATTENDANCE"},
                    { "PLATFORM_RATE","om.ORDER_COIN"},
                    { "PAY_RATE","(om.ORDER_COIN-om.ADMIN_CHARGE)"},
                };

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
                if (data.filters != null && data.filters.Count() > 0)
                {
                    foreach (var item in data.filters)
                    {
                        if (filters.Any(x => x.Key == item.field) && !string.IsNullOrEmpty(item.value))
                        {
                            if (item.field == "PLATFORM_RATE" || item.field == "PAY_RATE")
                            {

                                string filter ="CAST("+ filters[item.field] + " as nvarchar(20)) like N'%" + item.value + "%'";
                                applyFilter.Add(filter);
                            }
                            else
                            {
                                var filter = filters[item.field];

                                filter = filter + " like N'%" + item.value + "%'";
                                applyFilter.Add(filter);
                            }
                        }
                    }
                }
                if (!string.IsNullOrEmpty(data.CLLR_USER_ID))
                {
                    string filter = $"cllr.CLLR_USER_NAME=N'{data.CLLR_USER_ID}'";
                    applyFilter.Add(filter);
                }

                string applyFilterQuery = string.Join(" and ", applyFilter);
                applyFilterQuery = applyFilterQuery.TrimEnd("and ".ToCharArray());

                string dateFilterQuery = "";
                if (!string.IsNullOrEmpty(data.fromdate))
                {
                    dateFilterQuery += $" CONVERT(datetime,clr.start)>='{data.fromdate}'";
                }

                if (!string.IsNullOrEmpty(data.fromdate) && !string.IsNullOrEmpty(data.todate))
                {
                    dateFilterQuery += $" and CONVERT(datetime,clr.start)<='{data.todate}'";
                }


                int PageSize = data.size > 0 ? data.size : 20;
                int PageNumber = data.page > 0 ? data.page : 1;

                string strSql = $@"declare @PageSize int= {PageSize}, 
                           @PageNumber int= {PageNumber}; with formdata as 
                           (select distinct mu.M_USER_NAME USER_NAME,mu.M_NICK_NAME USER_NICK_NAME,cllr.Id CLLR_ID, cllr.CLLR_FIRST_NAME,cllr.CLLR_LAST_NAME,cs.SERVICE_TYPE COUNSELLING_TYPE,clr.[start] START_TIME,
                           clr.[end] END_TIME,cs.SESSION_STATUS [STATUS],om.created_at,om.ORDER_COIN PLATFORM_RATE,(om.ORDER_COIN-om.ADMIN_CHARGE) PAY_RATE,cs.ATTENDANCE
                           from USER_LEDGER_MASTER_1970 ol
                           join MOODIES_USER_ORDER_1969 om on ol.ORDER_NO=om.ORDER_NO
                           join COUNSELLING_SESSION_1966 cs on om.SESSION_ID=cs.Id
                           join MOODIES_USER_1923 mu on cs.M_USER_ID=mu.M_USER_NAME
                           join COUNSELLOR_1925 cllr on cs.CLLR_USER_ID=cllr.CLLR_USER_NAME
                           join CALENDAR_FORM_1951 clr on cs.EVENT_ID=clr.Id
                           where om.PAYMENT_STATUS='SUCCESS'
                            {(!string.IsNullOrEmpty(applyFilterQuery) ? "and " + applyFilterQuery : "")}
                            {(!string.IsNullOrEmpty(dateFilterQuery) ? (" and " + dateFilterQuery) : "")}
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

   


        public async Task<AddUpdateDelete<List<IDictionary<string, object>>>> GetPaymentHistory(CllrActivityFilterViewModel data)
        {
            try
            {
                Dictionary<string, string> filters = new Dictionary<string, string>() {
                    { "USER_NAME","mu.M_USER_NAME"},
                    { "USER_NICK_NAME","mu.M_NICK_NAME"},
                    { "ORDER_COIN","om.ORDER_COIN"},
                    { "PACKAGE_NAME","pm.PACKAGE_NAME"},
                    { "ORDER_PRICE","om.ORDER_PRICE"},
                    { "PAYMENT_TYPE","om.PAYMENT_TYPE"},
                    { "PAYMENT_STATUS","om.PAYMENT_STATUS"},
                    { "PAYMENT_DATETIME","om.PAYMENT_DATETIME"},
                    { "ORDER_NO","om.ORDER_NO"},
                };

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
                if (data.filters != null && data.filters.Count() > 0)
                {
                    foreach (var item in data.filters)
                    {
                        if (filters.Any(x => x.Key == item.field) && !string.IsNullOrEmpty(item.value))
                        {
                            if (item.field == "PLATFORM_RATE" || item.field == "PAY_RATE")
                            {

                                string filter = "CAST(" + filters[item.field] + " as nvarchar(20)) like N'%" + item.value + "%'";
                                applyFilter.Add(filter);
                            }
                            else
                            {
                                var filter = filters[item.field];

                                filter = filter + " like N'%" + item.value + "%'";
                                applyFilter.Add(filter);
                            }
                        }
                    }
                }
                string applyFilterQuery = string.Join(" and ", applyFilter);
                applyFilterQuery = applyFilterQuery.TrimEnd("and ".ToCharArray());

                string dateFilterQuery = "";
                if (!string.IsNullOrEmpty(data.fromdate))
                {
                    dateFilterQuery += $" CONVERT(datetime,om.PAYMENT_DATETIME)>='{data.fromdate}'";
                }

                if (!string.IsNullOrEmpty(data.fromdate) && !string.IsNullOrEmpty(data.todate))
                {
                    dateFilterQuery += $" and CONVERT(datetime,om.PAYMENT_DATETIME)<='{data.todate}'";
                }


                int PageSize = data.size > 0 ? data.size : 20;
                int PageNumber = data.page > 0 ? data.page : 1;

                string strSql = $@"declare @PageSize int= {PageSize}, 
                           @PageNumber int= {PageNumber}; with formdata as 
                           (select distinct om.Id,om.ORDER_NO, mu.M_USER_NAME [USER_NAME],mu.M_NICK_NAME USER_NICK_NAME,om.ORDER_COIN,pm.PACKAGE_NAME,om.ORDER_PRICE,om.PAYMENT_TYPE,om.PAYMENT_DATETIME,om.PAYMENT_STATUS
                           from MOODIES_USER_ORDER_1969 om
						   join PACKAGE_MASTER_1968 pm on om.PACKAGE_ID=pm.Id
                           join MOODIES_USER_1923 mu on om.M_USER_ID=mu.M_USER_NAME
                           where om.PAYMENT_STATUS in ('SUCCESS','OPEN','REJECTED')
                            {(!string.IsNullOrEmpty(applyFilterQuery) ? "and " + applyFilterQuery : "")}
                            {(!string.IsNullOrEmpty(dateFilterQuery) ? (" and " + dateFilterQuery) : "")}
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

        public async Task<AddUpdateDelete<List<IDictionary<string, object>>>> GetAllPaymentHistory()
        {
            try
            {
                string strSql = $@"select distinct om.ORDER_NO, mu.M_USER_NAME [USER_NAME],mu.M_NICK_NAME USER_NICK_NAME,om.ORDER_COIN,pm.PACKAGE_NAME,om.ORDER_PRICE,om.PAYMENT_TYPE,om.PAYMENT_DATETIME,om.PAYMENT_STATUS
                           from MOODIES_USER_ORDER_1969 om
						   join PACKAGE_MASTER_1968 pm on om.PACKAGE_ID=pm.Id
                           join MOODIES_USER_1923 mu on om.M_USER_ID=mu.M_USER_NAME
                           where om.PAYMENT_STATUS in ('SUCCESS','OPEN','REJECTED')";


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

       

        public async Task<AddUpdateDelete<List<IDictionary<string, object>>>> GetAllCounsellorActivity()
        {
            try
            {
                

                string strSql = $@"select distinct mu.M_USER_NAME USER_NAME,mu.M_NICK_NAME USER_NICK_NAME,cllr.CLLR_FIRST_NAME,cllr.CLLR_LAST_NAME,cs.SERVICE_TYPE COUNSELLING_TYPE,clr.[start] START_TIME,
                           clr.[end] END_TIME,cs.SESSION_STATUS [STATUS],om.created_at,om.ORDER_COIN PLATFORM_RATE,(om.ORDER_COIN-om.ADMIN_CHARGE) PAY_RATE,cs.ATTENDANCE
                           from USER_LEDGER_MASTER_1970 ol
                           join MOODIES_USER_ORDER_1969 om on ol.ORDER_NO=om.ORDER_NO
                           join COUNSELLING_SESSION_1966 cs on om.SESSION_ID=cs.Id
                           join MOODIES_USER_1923 mu on cs.M_USER_ID=mu.M_USER_NAME
                           join COUNSELLOR_1925 cllr on cs.CLLR_USER_ID=cllr.CLLR_USER_NAME
                           join CALENDAR_FORM_1951 clr on cs.EVENT_ID=clr.Id
                           where om.PAYMENT_STATUS='SUCCESS'";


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

        public async Task<AddUpdateDelete<List<IDictionary<string, object>>>> GetAllCounsellorActivity(int year,int month)
        {
            try
            {


                string strSql = $@"select distinct mu.M_USER_NAME USER_NAME,mu.M_NICK_NAME USER_NICK_NAME,cllr.Id CLLR_ID,cllr.CLLR_USER_NAME,cllr.CLLR_FIRST_NAME,cllr.CLLR_LAST_NAME,cs.SERVICE_TYPE COUNSELLING_TYPE,clr.[start] START_TIME,
                           clr.[end] END_TIME,cs.SESSION_STATUS [STATUS],om.PAYMENT_DATETIME,om.created_at,om.ORDER_COIN PLATFORM_RATE,(om.ORDER_COIN-om.ADMIN_CHARGE) PAY_RATE
                           from USER_LEDGER_MASTER_1970 ol
                           join MOODIES_USER_ORDER_1969 om on ol.ORDER_NO=om.ORDER_NO
                           join COUNSELLING_SESSION_1966 cs on om.SESSION_ID=cs.Id
                           join MOODIES_USER_1923 mu on cs.M_USER_ID=mu.M_USER_NAME
                           join COUNSELLOR_1925 cllr on cs.CLLR_USER_ID=cllr.CLLR_USER_NAME
                           join CALENDAR_FORM_1951 clr on cs.EVENT_ID=clr.Id
                           where om.PAYMENT_STATUS='SUCCESS' and datepart(MM,clr.[start])={month} and datepart(YYYY,clr.[end])={year}";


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


        public async Task<AddUpdateDelete<List<IDictionary<string, object>>>> GetAdminUsers(CllrActivityFilterViewModel data)
        {
            try
            {
                Dictionary<string, string> filters = new Dictionary<string, string>() {
                    { "USER_NAME","user_master.USER_NAME"},
                    { "USER_EMAIL","user_master.USER_EMAIL"},
                    { "USER_PHONE","user_master.USER_PHONE"},
                    { "ROLE_NAME","user_role.ROLE_NAME"},
                    { "IS_ACTIVE","user_master.IS_ACTIVE"}
                };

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
                if (data.filters != null && data.filters.Count() > 0)
                {
                    foreach (var item in data.filters)
                    {
                        if (filters.Any(x => x.Key == item.field) && !string.IsNullOrEmpty(item.value))
                        {
                            var filter = filters[item.field];

                            filter = filter + " like N'%" + item.value + "%'";
                            applyFilter.Add(filter);
                        }
                    }
                }
                string applyFilterQuery = string.Join(" and ", applyFilter);
                applyFilterQuery = applyFilterQuery.TrimEnd("and ".ToCharArray());


                int PageSize = data.size > 0 ? data.size : 20;
                int PageNumber = data.page > 0 ? data.page : 1;

                string strSql = $@"declare @PageSize int= {PageSize}, 
                           @PageNumber int= {PageNumber}; with formdata as 
                           (select user_master.Id,user_master.formGroupKey,user_master.USER_NAME,user_master.USER_EMAIL,user_master.USER_PHONE,user_role.ROLE_NAME,user_master.IS_ACTIVE,user_master.created_at 
                            from USER_MASTER_1921 user_master
                            join USER_ROLE_1924 user_role on user_master.USER_ROLE=user_role.Id
                            where user_role.ROLE_NAME='ADMIN'
                            {(!string.IsNullOrEmpty(applyFilterQuery) ? "and " + applyFilterQuery : "")}) 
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


        public async Task<AddUpdateDelete<List<IDictionary<string, object>>>> GetAllAdminUsers()
        {
            try
            {
                string strSql = $@"select user_master.USER_NAME,user_master.USER_EMAIL,user_master.USER_PHONE,user_role.ROLE_NAME,user_master.IS_ACTIVE,
                                   user_master.created_at 
                                   from USER_MASTER_1921 user_master
                                   join USER_ROLE_1924 user_role on user_master.USER_ROLE=user_role.Id
                                   where user_role.ROLE_NAME='ADMIN'";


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

        #region Admin User validation Check

        public async Task<AddUpdateDelete> GetUser(string userName)
        {
            try
            {
                string sqlQuery = $@"select u.*,R.Role_Name 
                                    from  UsersMaster_1938  u inner join RoleMaster_1940 R on  u.Role_Id=R.Id where u.User_Name=N'{userName}'";

                var result = await sqlFunction.ExecuteSqlQuery(sqlQuery);
                if (result.Count() > 0)
                {
                    return new AddUpdateDelete() { Status = true, Message = AppMessage.Success,Data=result.FirstOrDefault() };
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
        public async Task<AddUpdateDelete> GetUserByEmail(string email)
        {
            try
            {
                string sqlQuery = $@"select user_m.Id,user_m.formId,user_m.formGroupKey,user_m.[created_at],user_m.[updated_at],user_m.[created_by],user_m.[updated_by],[USER_NAME],                [USER_EMAIL],[USER_PHONE],[USER_UID],[USER_SOURCE],[IS_ACTIVE],[IS_EMAIL_VERIFIED],
                                [IS_PHONE_VERIFIED],[USER_ROLE],user_role.[ROLE_NAME],[PROFILE_STATUS]
                                from USER_MASTER_1921 user_m 
                                left join [dbo].[USER_ROLE_1924] user_role on user_role.Id=user_m.[USER_ROLE]
                                where [USER_EMAIL]=N'{email}'";

                var result = await sqlFunction.ExecuteSqlQuery(sqlQuery);
                if (result.Count() > 0)
                {
                    return new AddUpdateDelete() { Status = true, Message = AppMessage.Success , Data = result.FirstOrDefault() };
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

        public async Task<AddUpdateDelete> GetUserByPhone(string phone)
        {
            try
            {
                string sqlQuery = $@"select user_m.Id,user_m.formId,user_m.formGroupKey,user_m.[created_at],user_m.[updated_at],user_m.[created_by],user_m.[updated_by],[USER_NAME],                [USER_EMAIL],[USER_PHONE],[USER_UID],[USER_SOURCE],[IS_ACTIVE],[IS_EMAIL_VERIFIED],
                                [IS_PHONE_VERIFIED],[USER_ROLE],user_role.[ROLE_NAME],[PROFILE_STATUS]
                                from USER_MASTER_1921 user_m 
                                left join [dbo].[USER_ROLE_1924] user_role on user_role.Id=user_m.[USER_ROLE]
                                where [USER_PHONE]=N'{phone}'";

                var result = await sqlFunction.ExecuteSqlQuery(sqlQuery);
                if (result.Count() > 0)
                {
                    return new AddUpdateDelete() { Status = true, Message = AppMessage.Success,Data = result.FirstOrDefault() };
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

        public async Task<AddUpdateDelete> updateContractref(string contractRef,int id)
        {
            try
            {
                string sqlQuery = $@"update Contract_1922 set Contract_Ref='{contractRef}' where Id={id}";

                var result = await sqlFunction.ExecuteSqlCommandQuery(sqlQuery);
                if (result> 0)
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
        #endregion
    }
}
