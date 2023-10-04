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
using DCP.DTO.Calendar;
using static Microsoft.IO.RecyclableMemoryStreamManager;
using DCP.DTO.Invoice;

namespace DCP.Service.Repository
{
    public class ReportsService : IReportsService
    {
        private readonly ISqlFunction sqlFunction;
        private readonly IFormAPIRepository formAPIRepository;

        public ReportsService(ISqlFunction sqlFunction, IFormAPIRepository formAPIRepository)
        {
            this.sqlFunction = sqlFunction;
            this.formAPIRepository = formAPIRepository;
        }

        public async Task<AddUpdateDelete> GetSingleReportDetails(string id)
        {
            try
            {
                string sqlQuery = $@"select f.Id, pt.Pump_Type, machine.Pump_Number, f.created_at,
                                    case when (DATEDIFF(day, opr.created_at, (case when f.Status is null then getdate() else (case when f.Status = 'Completed' then f.created_at else getdate() end) end))) is null then 0 else (DATEDIFF(day, opr.created_at, (case when f.Status is null then getdate() else (case when f.Status = 'Completed' then f.created_at else getdate() end) end))) end as Wait_Day
                                    ,f.Status, um.English_Name, opr.Operator_Report_Remarks, opr.Operator_Report_Details, opr.Operator_Report_Audio_File, ticket.Ticket_No from Ticket_repair_1954 f
                                    join UsersMaster_1938 um on um.User_Name = f.Created_User_Id
                                    join Ticket_Master_1926 ticket on ticket.Id = f.Ticket_Id
                                    join Ticket_Order_Details_1941 ord on ord.Ticket_Id = ticket.Id
                                    join Ticket_Operator_Report_1947 opr on opr.Ticket_Id = ticket.Id
                                    left join Pump_type_1927 pt on pt.Id = ord.Pump_category	
                                    left join Machine_master_1925 machine on machine.Id = ord.Pump_number
                                    where f.Id = '{id}'";

                var result = await sqlFunction.ExecuteSqlQuery(sqlQuery);
                if (result.Count() > 0)
                {
                    return new AddUpdateDelete() { Status = true, Message = AppMessage.Success, Data = result.FirstOrDefault() };
                }
                else
                {
                    return new AddUpdateDelete() { Status = false, Message = AppMessage.NotFound };
                }
            }
            catch (Exception ex)
            {
                return new AddUpdateDelete() { Status = false };
            }
        }

        public async Task<AddUpdateDelete> UpdateClaimStatus(string Claim_Id, string Status)
        {
            try
            {
                string sqlQuery = $@"update Claim_form_1952 set Claim_Status = '{Status}' where Claim_status = 'Pending' and Id = '{Claim_Id}'";

                var result = await sqlFunction.ExecuteSqlCommandQuery(sqlQuery);
                if (result > 0)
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
                return new AddUpdateDelete() { Status = false };
            }
        }

        public async Task<AddUpdateDelete<List<IDictionary<string, object>>>> GetClaimTransactionReport(GenerateDynamicFormData data)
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

                            }else if (item.field == "Site_Name")
                            {
                                string filter = "contract.[" + item.field + "] like N'%" + item.value + "%'";
                                applyFilter.Add(filter);
                            }
                            else
                            {
                                string filter = "[" + item.field + "] like N'%" + item.value + "%'";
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
                                    select f.Id, um.Staff_Id, um.English_Name, um.Last_Name, contract.Contract_Ref, ticket.Ticket_No, contract.Site_Name, f.Start_point, f.End_point, f.Amount, f.Amount_recipt, f.Claim_status, f.created_at from Claim_form_1952 f
                                    join UsersMaster_1938 um on um.User_Name =  f.Created_User_Id
                                    join Ticket_Master_1926 ticket on ticket.Id = f.Ticket_Id 
                                    join Contract_1922 contract on contract.Id = ticket.Contract_No {(!string.IsNullOrEmpty(applyFilterQuery) ? " where " + applyFilterQuery : "")}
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

        public async Task<AddUpdateDelete<List<IDictionary<string, object>>>> GetGasRefillTransactionReport(GenerateDynamicFormData data)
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

                            }else if (item.field == "Pump_Type")
                            {
                                string filter = "pt.[" + item.field + "] like N'%" + item.value + "%'";
                                applyFilter.Add(filter);
                            }
                            else if (item.field == "Pump_Number")
                            {
                                string filter = "machine.[" + item.field + "] like N'%" + item.value + "%'";
                                applyFilter.Add(filter);
                            }
                            else if (item.field == "Status")
                            {
                                string filter = "f.[" + item.field + "] like N'%" + item.value + "%'";
                                applyFilter.Add(filter);
                            }
                            else
                            {
                                string filter = "[" + item.field + "] like N'%" + item.value + "%'";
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
                                     select f.Id, f.created_at, pt.Pump_Type, machine.Pump_Number, f.Gais_refill_date, f.Oil_Quantity, f.Oil_car_number, f.Meter_reading, f.Status, ticket.Ticket_No from Ticket_Gas_refill_1953 f
                                    join UsersMaster_1938 um on um.User_Name = f.Created_User_Id
                                    join Ticket_Master_1926 ticket on ticket.Id = f.Ticket_Id
                                    join Ticket_Order_Details_1941 ord on ord.Ticket_Id = ticket.Id
                                    left join Pump_type_1927 pt on pt.Id = ord.Pump_category	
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
        public async Task<AddUpdateDelete<List<IDictionary<string, object>>>> GetRepairTransactionReport(GenerateDynamicFormData data)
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
                            else if (item.field == "Pump_Type")
                            {
                                string filter = "pt.[" + item.field + "] like N'%" + item.value + "%'";
                                applyFilter.Add(filter);
                            }
                            else if (item.field == "Pump_Number")
                            {
                                string filter = "machine.[" + item.field + "] like N'%" + item.value + "%'";
                                applyFilter.Add(filter);
                            }
                            else if (item.field == "Status")
                            {
                                string filter = "f.[" + item.field + "] like N'%" + item.value + "%'";
                                applyFilter.Add(filter);
                            }
                            else
                            {
                                string filter = "[" + item.field + "] like N'%" + item.value + "%'";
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
                                     select f.Id, pt.Pump_Type, machine.Pump_Number, f.created_at,
                                    case when (DATEDIFF(day, opr.created_at, (case when f.Status is null then getdate() else (case when f.Status = 'Completed' then f.created_at else getdate() end) end))) is null then 0 else (DATEDIFF(day, opr.created_at, (case when f.Status is null then getdate() else (case when f.Status = 'Completed' then f.created_at else getdate() end) end))) end as Wait_Day
                                    ,f.Status, um.English_Name, opr.Operator_Report_Remarks, ticket.Ticket_No from Ticket_repair_1954 f
                                    join UsersMaster_1938 um on um.User_Name = f.Created_User_Id
                                    join Ticket_Master_1926 ticket on ticket.Id = f.Ticket_Id
                                    join Ticket_Order_Details_1941 ord on ord.Ticket_Id = ticket.Id
                                    join Ticket_Operator_Report_1947 opr on opr.Ticket_Id = ticket.Id
                                    left join Pump_type_1927 pt on pt.Id = ord.Pump_category	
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
