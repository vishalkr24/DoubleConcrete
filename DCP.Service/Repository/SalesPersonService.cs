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
    public class SalesPersonService : ISalespersonService
    {
        private readonly ISqlFunction sqlFunction;
        private readonly IFormAPIRepository formAPIRepository;

        public SalesPersonService(ISqlFunction sqlFunction,IFormAPIRepository formAPIRepository)
        {
            this.sqlFunction = sqlFunction;
            this.formAPIRepository = formAPIRepository;
        }

        

       

        public async Task<AddUpdateDelete> GetSelasPersonNotification()
        {
            try
            {
                string sqlQuery = $@"with formdata as (select Ticket.formGroupKey, Ticket.Start_Date,Ticket.Status,Ticket.Id,cont.Contract_Ref,Ticket.Ticket_No,Ticket.Site_Contact_person,Ticket.Site_Name 
									,ord.Pipe_return_date as ReturnDate
									from Ticket_Master_1926 Ticket
                                    join Ticket_Order_Details_1941 ord on ord.Ticket_Id = Ticket.Id
									inner join Contract_1922 Cont on  Ticket.Contract_No=cont.Id
									where (ord.Pipe_return_date is not null and ord.Pipe_return_date <> '' and ord.Pipe_return_date <> 'Invalid date')
									)
									select case when (datediff(day, getdate(), ReturnDate) >= 0) then 'Y' else 'N' end as 'ShowWarning', * from formdata ";

                var result = await sqlFunction.ExecuteSqlQuery(sqlQuery);
                if (result.Count() > 0)
                {
                    return new AddUpdateDelete() { Status = true, Message = AppMessage.Success,Data=result };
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

        public async Task<AddUpdateDelete> GetAllContractsList()
        {
            try
            {
                UserIdentity user = new UserIdentity();

                //string sqlQuery = $@"select * from Contract_1922 where Sales_Person = '{user.GetUserId()}' order by Id desc ";
                string sqlQuery = $@"select client.Customer_Name, f.* from Contract_1922 f left join Client_Master_1924 client on client.Id = f.Customer_Company order by Id desc ";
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



        public async Task<AddUpdateDelete<List<IDictionary<string, object>>>> GetTicketDetails(GenerateDynamicFormData data)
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
                                     select ord.Pipe_delivery_date, ord.Pipe_return_date, machine.Pump_Number, pump_type.Pump_Type,f.* from Ticket_Master_1926 f
                                    join Ticket_Order_Details_1941 ord on ord.Ticket_Id = f.Id
                                    left join Pump_type_1927 pump_type on pump_type.Id = ord.Pump_category
                                    left join Machine_master_1925 machine on machine.Id = ord.Pump_number
                                    {(!string.IsNullOrEmpty(applyFilterQuery) ? " where " + applyFilterQuery : "")}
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
















    }
}
