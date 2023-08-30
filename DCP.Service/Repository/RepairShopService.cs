using Dapper;
using FormGeneratorDTOs.DTOs;
using DCP.DTO.Common;
using DCP.Service.IRepository;
using DCP.Utility.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Mvc;
using DCP.DTO.Contract;
using System.Reflection;
using Microsoft.IdentityModel.Tokens;
using Newtonsoft.Json;

namespace DCP.Service.Repository
{
    public class RepairShopService : IRepairShoprService
    {
        private readonly ISqlFunction sqlFunction;
        private readonly IFormAPIRepository formAPIRepository;

        public RepairShopService(ISqlFunction sqlFunction,IFormAPIRepository formAPIRepository)
        {
            this.sqlFunction = sqlFunction;
            this.formAPIRepository = formAPIRepository;
        }

        public async Task<AddUpdateDelete<List<IDictionary<string, object>>>> GetNotification(GenerateDynamicFormData data)
        {

            try
            {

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

                if (data.filter != null)
                {
                    if (!string.IsNullOrEmpty(data.filter.value))
                        if (data.filter.type == "like")
                        {
                            applyFilter.Add("f.[" + data.filter.field + "]  " + data.filter.type + " '%" + data.filter.value + "%'");
                        }
                        else
                            applyFilter.Add("f.[" + data.filter.field + "] " + data.filter.type + " '" + data.filter.value + "'");
                }


                if (data.filters != null && data.filters.Count() > 0)
                {
                    foreach (var item in data.filters)
                    {
                        if (!string.IsNullOrEmpty(item.value))
                        {
                            if (item.field == "created_at" || item.field == "updated_at")
                            {

                            }
                            else
                            {
                                string filter = "f.[" + item.field + "] like N'%" + item.value + "%'";
                                applyFilter.Add(filter);
                            }
                        }

                    }
                }

                string applyFilterQuery = string.Join(" and ", applyFilter);
                applyFilterQuery = applyFilterQuery.TrimEnd("and ".ToCharArray());

                int PageSize = data.size > 0 ? data.size : 20;
                int PageNumber = data.page > 0 ? data.page : 1;

                string strSql = $@"declare @PageSize int={PageSize} ,  @PageNumber int={PageNumber} ; with formdata as (
                                    select opr.created_at as 'Start_Date',case when tr.Status is null then opr.Status else tr.status end as 'Status',Ticket.Id,cont.Contract_Ref,Ticket.Ticket_No,Ticket.Site_Contact_person,cont.Site_Name, Ticket.created_at, pump_t.Pump_Type, mach.Pump_Number
                                    ,case when (DATEDIFF(day, opr.created_at, (case when tr.Status is null then getdate() else (case when tr.Status = 'Completed' then tr.created_at else getdate() end) end))) is null then 0 else (DATEDIFF(day, opr.created_at, (case when tr.Status is null then getdate() else (case when tr.Status = 'Completed' then tr.created_at else getdate() end) end))) end as Wait_Day
									from Ticket_Master_1926 Ticket
                                    inner join Contract_1922 Cont on  Ticket.Contract_No=cont.Id
                                    join Ticket_Operator_Report_1947 opr on opr.Ticket_Id = Ticket.Id
									join Ticket_Order_Details_1941 ord on ord.Ticket_Id = Ticket.Id
									left join Pump_type_1927 pump_t on pump_t.Id = ord.Pump_category
									left join Machine_master_1925 mach on mach.Id = ord.Pump_number
									left join Ticket_repair_1954 tr on tr.Ticket_Id = Ticket.Id
                                    where opr.Operator_Report_Details <> null or opr.Operator_Report_Details <> ''
                                    )
                                    Select COUNT(*) OVER() total_records,@PageSize size, @PageNumber as 'page',* from formdata  ORDER BY {column} {dir} OFFSET @PageSize * (@PageNumber - 1) ROWS   FETCH NEXT @PageSize ROWS ONLY OPTION(RECOMPILE);";

                var listresult = await sqlFunction.ExecuteSqlQuery(strSql);
                if (listresult.Count() > 0)
                {
                    return new AddUpdateDelete<List<IDictionary<string, object>>>() { Status = true, Data = listresult };
                }

                return new AddUpdateDelete<List<IDictionary<string, object>>>() { Status = false };

            }
            catch (Exception ex)
            {
                return new AddUpdateDelete<List<IDictionary<string, object>>>() { Status = false, Message = ex.Message };
            }
            
        }


        public async Task<AddUpdateDelete> GetUserDetails(int userId)
        {
            try
            {
                string sqlQuery = $@"select Id,User_Name,Email_Id,Mobile_No,English_Name,Chinese_Name from UsersMaster_1938 where Id={userId}";
                var result = await sqlFunction.ExecuteSqlQuery(sqlQuery);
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

                return new AddUpdateDelete() { Status = false, Message = ex.Message };
            }
        }





        public async Task<AddUpdateDelete> GetTicketDetails(int Id)
        {
            try
            {
                string sqlQuery = $@"select Ticket.Start_Date,Ticket.Status,Ticket.Id,cont.Contract_Ref,
                                        Ticket.Ticket_No,Ticket.Site_Contact_person,Cont.Contract_Ref,
                                        Cont.Site_Name,Ticket.Start_Time,Ticket.End_Time,Ticket.Operation_Start_Time,Ticket.Operation_End_Time  ,convert(varchar, tor.Request_date, 23) as Request_date
                                        from Ticket_Master_1926 Ticket
                                             inner join Contract_1922 Cont on											 
	                                         Ticket.Contract_No=cont.Id 
											 inner join Ticket_Operator_Report_1947 tor on tor.Ticket_Id=Ticket.Id
											 where Ticket.Id={Id}";

                var result = await sqlFunction.ExecuteSqlQuery(sqlQuery);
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

                return new AddUpdateDelete() { Status = false, Message = ex.Message };
            }
        }



    }
}
