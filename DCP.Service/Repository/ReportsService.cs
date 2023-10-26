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

        public async Task<AddUpdateDelete> GetTicketSummaryReport(string fromDate, string toDate)
        {
            try
            {
                var query = $@"select f.Ticket_No, f.Status, client.Customer_Name, cont.Contract_Ref, f.Start_Date, f.Site_Name, f.Site_Address, pt.Pump_Type, machine.Pump_Number, ord.Number_of_part_time
                                ,STUFF((SELECT ', ' + R.English_Name  FROM UsersMaster_1938 AS R WHERE R.Id in (SELECT CAST(Item AS INTEGER) FROM dbo.SplitString(ord.Part_time_pipe_fixer_name, ',')) FOR XML PATH('') ) ,1,1,'') 'PartTimeFixerName'
                                ,case when (ce.Id is null) then 'N' else 'Y' end as 'Client_Endorse'
                                , ce.Stone_Quantity, opr.Operator_Report_Gas_Refill, opr.Operator_Report_Urine_Refill, opr.Operator_Report_Waste_Oil, opr.Operator_Report_Lubricant
                                , case when (opr.Operator_Report_Details like '%Broken%') then 'Yes' else 'No' end as 'Broken'
                                , case when (opr.Operator_Report_Details like '%Broken pipe%') then 'Yes' else 'No' end as 'Broken_Pipe'
                                , case when (opr.Operator_Report_Details like '%Stuck pipe%') then 'Yes' else 'No' end as 'Stuck_Pipe'
                                ,user_m.English_Name as 'Operator_Name'
                                ,user_m2.English_Name as 'Trailer_Name'
                                from Ticket_Master_1926 f
                                left join Ticket_Order_Details_1941 ord on ord.Ticket_Id = f.Id
                                left join UsersMaster_1938 user_m on user_m.Id = ord.Operator_Name
                                left join UsersMaster_1938 user_m2 on user_m.Id = ord.Trailer_driver
                                left join Ticket_Operator_Report_1947 opr on opr.Ticket_Id = f.Id
                                left join Contract_1922 cont on cont.Id = f.Contract_No
                                left join Client_Master_1924 client on client.Id = cont.Customer_Company
                                left join Pump_type_1927 pt on pt.Id = ord.Pump_category
                                left join Machine_master_1925 machine on machine.Id = ord.Pump_number
                                left join Client_Endorse_1965 ce on ce.Ticket_Id = f.Id
                                where f.created_at >= '{fromDate}' and f.created_at <= '{toDate}'";

                var data = await sqlFunction.ExecuteSqlQuery(query);

                return new AddUpdateDelete() { Status = true, Data = data};
            }
            catch (Exception ex)
            {
                return new AddUpdateDelete() { Status = false };
            }
        }

        public async Task<AddUpdateDelete> GetPipePerTicketReport(string fromDate, string toDate, string Ticket_Id)
        {
            try
            {
                var query = $@" with formdata as (
                                select pipe.Id, f.Ticket_No, client.Customer_Name, cont.Contract_Ref, f.Start_Date, cont.Site_Name, cont.Site_Address, pipe.Item_name + ' (Pipe Rental)' as Item_Name, ord.Rate_By_2,  
                                Delivery_Status, Return_Status
                                ,(select sum(del.Quantity) from Pipe_delivery_1974 del where del.OrderItem_Id = pipe.Id and del.Type = 'Delivery' and LogId in (select cast(item as integer) from dbo.SplitString(
                                stuff((select ',' + cast(ptl.Id as varchar) from Pipe_transection_log_1975 ptl where Ticket_Id = f.Id and ptl.Transection_Type = 'Delivery' and Status = 'Signed' for xml path('')), 1, 1, ''), ',')
                                )) as 'Total_Delivered'
                                ,(select sum(del.Quantity) from Pipe_delivery_1974 del where del.OrderItem_Id = pipe.Id and del.Type = 'Return' and LogId in (select cast(item as integer) from dbo.SplitString(
                                stuff((select ',' + cast(ptl.Id as varchar) from Pipe_transection_log_1975 ptl where Ticket_Id = f.Id and ptl.Transection_Type = 'Return' and Status = 'Signed' for xml path('')), 1, 1, ''), ',')
                                )) as 'Total_Returned'
                                ,pipe.Day_rate
                                ,pipe.Month_rate
                                ,pipe.Quantity
                                ,f.created_at
                                from Pipe_details_1942 pipe
                                join Ticket_Order_Details_1941 ord on ord.Id = pipe.Order_Details_Id
                                join Ticket_Master_1926 f on f.Id = ord.Ticket_Id
                                left join Contract_1922 cont on cont.Id = f.Contract_No
                                left join Client_Master_1924 client on client.Id = cont.Customer_Company
                                {((!string.IsNullOrEmpty(Ticket_Id)) ? $"where f.Id = '{Ticket_Id}'" : $"")}
                                )

                                select Ticket_No, Customer_Name, Contract_Ref, Start_Date, Site_Name, Site_Address, Item_Name, Rate_By_2, Delivery_Status, Return_Status
								, isnull(Total_Delivered, 0) as 'Total_Delivered'
								, isnull(Total_Returned, 0) as 'Total_Returned'
								, Day_rate, Month_rate, Quantity, created_at
								, case when (isnull(Total_Delivered,0)-isnull(Total_Returned,0) is null) then 0 else isnull(Total_Delivered,0)-isnull(Total_Returned,0) end as 'Balance', case when (Rate_By_2 = 'Month') then case when (isnull(Total_Delivered, 0)*isnull(Month_rate, 0) is null) then 0 else isnull(Total_Delivered, 0)*isnull(Month_rate, 0) end else case when (isnull(Total_Delivered, 0)*isnull(Day_rate, 0) is null) then 0 else isnull(Total_Delivered, 0)*isnull(Day_rate, 0) end end as 'Total_Amount' from formdata f
                                {((string.IsNullOrEmpty(Ticket_Id)) ? $"where created_at >= '{fromDate}' and created_at <= '{toDate}'" : $"")}";

                var data = await sqlFunction.ExecuteSqlQuery(query);

                return new AddUpdateDelete() { Status = true, Data = data };
            }
            catch (Exception ex)
            {
                return new AddUpdateDelete() { Status = false };
            }
        }

        public async Task<AddUpdateDelete> GetPipePerContractReport(string fromDate, string toDate, string Contract_Id)
        {
            try
            {
                var query = $@"with formdata as (
                                select f.Ticket_No, client.Customer_Name, cont.Contract_Ref, f.Start_Date, cont.Site_Name, cont.Site_Address, pipe.Item_name + ' (Pipe Rental)' as Item_Name, ord.Rate_By_2,  
                                Delivery_Status, Return_Status
                                ,(select sum(del.Quantity) from Pipe_delivery_1974 del where del.OrderItem_Id = pipe.Id and del.Type = 'Delivery' and LogId in (select cast(item as integer) from dbo.SplitString(
                                stuff((select ',' + cast(ptl.Id as varchar) from Pipe_transection_log_1975 ptl where Ticket_Id = f.Id and ptl.Transection_Type = 'Delivery' and Status = 'Signed' for xml path('')), 1, 1, ''), ',')
                                )) as 'Total_Delivered'
                                ,(select sum(del.Quantity) from Pipe_delivery_1974 del where del.OrderItem_Id = pipe.Id and del.Type = 'Return' and LogId in (select cast(item as integer) from dbo.SplitString(
                                stuff((select ',' + cast(ptl.Id as varchar) from Pipe_transection_log_1975 ptl where Ticket_Id = f.Id and ptl.Transection_Type = 'Return' and Status = 'Signed' for xml path('')), 1, 1, ''), ',')
                                )) as 'Total_Returned'
                                ,pipe.Day_rate
                                ,pipe.Month_rate
                                ,pipe.Quantity
                                ,f.created_at
                                from Pipe_details_1942 pipe
                                join Ticket_Order_Details_1941 ord on ord.Id = pipe.Order_Details_Id
                                join Ticket_Master_1926 f on f.Id = ord.Ticket_Id
                                left join Contract_1922 cont on cont.Id = f.Contract_No
                                left join Client_Master_1924 client on client.Id = cont.Customer_Company
                                {((!string.IsNullOrEmpty(Contract_Id)) ? $"where cont.Id = '{Contract_Id}'" : $"")}
                                )

                                select Ticket_No, Customer_Name, Contract_Ref, Start_Date, Site_Name, Site_Address, Item_Name, Rate_By_2, Delivery_Status, Return_Status
								, isnull(Total_Delivered, 0) as 'Total_Delivered'
								, isnull(Total_Returned, 0) as 'Total_Returned'
								, Day_rate, Month_rate, Quantity, created_at
								, case when (isnull(Total_Delivered,0)-isnull(Total_Returned,0) is null) then 0 else isnull(Total_Delivered,0)-isnull(Total_Returned,0) end as 'Balance', case when (Rate_By_2 = 'Month') then case when (isnull(Total_Delivered, 0)*isnull(Month_rate, 0) is null) then 0 else isnull(Total_Delivered, 0)*isnull(Month_rate, 0) end else case when (isnull(Total_Delivered, 0)*isnull(Day_rate, 0) is null) then 0 else isnull(Total_Delivered, 0)*isnull(Day_rate, 0) end end as 'Total_Amount' from formdata f
                                {((string.IsNullOrEmpty(Contract_Id)) ? $"where created_at >= '{fromDate}' and created_at <= '{toDate}'" : $"")}";

                var data = await sqlFunction.ExecuteSqlQuery(query);

                return new AddUpdateDelete() { Status = true, Data = data };
            }
            catch (Exception ex)
            {
                return new AddUpdateDelete() { Status = false };
            }
        }

        public async Task<AddUpdateDelete> GetStaffWorkloadReport(string fromDate, string toDate)
        {
            try
            {
                var query = $@"with cte as (
                                select English_Name, Chinese_Name, 'Operator' as Role, ticket.Ticket_No, cont.Contract_Ref, ord.created_at
                                , ticket.Start_Date, cont.Site_Name, pt.Pump_Type as 'Pump_Category'
                                , case when (ce.Id is not null) then ticket.Operation_Start_Time else '' end as 'Start_Time'
                                , case when (ce.Id is not null) then ticket.Operation_End_Time else '' end as 'End_Time'
                                , isnull(ticket.Start_Time, '') as 'Site_Start_Time', isnull(ticket.End_Time, '') as 'Site_End_Time'
                                ,
								case when (ce.Id is not null) 
								then
									case when (ticket.Start_Time is not null and ticket.Start_Time <> '' and ticket.Operation_Start_Time is not null and ticket.Operation_Start_Time <> '')
									 then 
										case when (datediff(MINUTE,  cast(ticket.Operation_Start_Time as time), cast(ticket.Start_Time as time)) > 0) 
										then 
											datediff(MINUTE,  cast(ticket.Operation_Start_Time as time), cast(ticket.Start_Time as time)) 
										else 
											0 
										end	
									 else 
										0
									 end
								else
									0
								end
                                as 'Start_OverTime'
                                ,
								case when (ce.Id is not null) 
								then
									case when (ticket.End_Time is not null and ticket.End_Time <> '' and ticket.Operation_End_Time is not null and ticket.Operation_End_Time <> '')
									 then 
										case when (datediff(MINUTE, cast(ticket.End_Time as time), cast(ticket.Operation_End_Time as time)) > 0) 
										then 
											datediff(MINUTE, cast(ticket.End_Time as time), cast(ticket.Operation_End_Time as time)) 
										else 
											0 
										end
									 else 
										0
									 end
								else 
									0
								end
                                as 'End_OverTime'
                                , machine.Pump_Number
                                from Ticket_Order_Details_1941 ord 
                                join UsersMaster_1938 f on f.Id = ord.Operator_Name
                                join Ticket_Master_1926 ticket on ticket.Id = ord.Ticket_Id
                                join Contract_1922 cont on cont.Id = ticket.Contract_No
                                left join Pump_type_1927 pt on pt.Id = ord.Pump_category
                                left join Client_Endorse_1965 ce on ce.Ticket_Id = ticket.Id
                                left join Machine_master_1925 machine on machine.Id = ord.Pump_number
                                where f.Role_Id like '%4%'
                                union
                                select English_Name, Chinese_Name, 'Pipe fixer' as Role, ticket.Ticket_No, cont.Contract_Ref, ord.created_at
                                , ticket.Start_Date, cont.Site_Name, '' as 'Pump_Category'  
                                , case when (ce.Id is not null) then isnull(partTime.Part_time_start, '') else '' end as 'Start_Time'
                                , case when (ce.Id is not null) then isnull(partTime.Part_time_end, '') else '' end as 'End_Time'
                                , isnull(ticket.Start_Time, '') as 'Site_Start_Time', isnull(ticket.End_Time, '') as 'Site_End_Time'

                                ,
								case when (ce.Id is not null) 
								then 
									case when (ticket.Start_Time is not null and ticket.Start_Time <> '' and partTime.Part_time_start is not null and partTime.Part_time_start <> '')
									 then 
										case when (datediff(MINUTE,  cast(partTime.Part_time_start as time), cast(ticket.Start_Time as time)) > 0) 
										then 
											datediff(MINUTE,  cast(partTime.Part_time_start as time), cast(ticket.Start_Time as time)) 
										else 
											0 
										end	
									 else 
										0
									 end
								else
									0
								end
								as 'Start_OverTime'
                                ,
								case when (ce.Id is not null) 
								then 
									case when (ticket.End_Time is not null and ticket.End_Time <> '' and partTime.Part_time_end is not null and partTime.Part_time_end <> '')
									 then 
										case when (datediff(MINUTE, cast(ticket.End_Time as time), cast(partTime.Part_time_end as time)) > 0) 
										then 
											datediff(MINUTE, cast(ticket.End_Time as time), cast(partTime.Part_time_end as time)) 
										else 
											0 
										end
									 else 
										0
									 end
								else 
									0
								end
                                as 'End_OverTime'
                                , '' as 'Pump_Number'
                                from Ticket_Order_Details_1941 ord 
                                join UsersMaster_1938 f on f.Id in (select cast(item as integer) from dbo.SplitString(ord.Part_time_pipe_fixer_name, ','))
                                join Ticket_Master_1926 ticket on ticket.Id = ord.Ticket_Id
                                join Contract_1922 cont on cont.Id = ticket.Contract_No
                                left join Ticket_part_time_1944 partTime on partTime.Ticket_Id = ticket.Id
                                left join Client_Endorse_1965 ce on ce.Ticket_Id = ticket.Id
                                left join Machine_master_1925 machine on machine.Id = ord.Pump_number
                                where f.Role_Id like '%5%'
                                )

                                select *, Start_OverTime+End_OverTime as 'Total_Overtime' from cte
                                where created_at >= '{fromDate}' and created_at <= '{toDate}'
                                Order by created_at";

                var data = await sqlFunction.ExecuteSqlQuery(query);

                return new AddUpdateDelete() { Status = true, Data = data };
            }
            catch (Exception ex)
            {
                return new AddUpdateDelete() { Status = false };
            }
        }

        public async Task<AddUpdateDelete> GetPumpMachineReport(string fromDate, string toDate)
        {
            try
            {
                var query = $@"select pt.Pump_Type, f.Pump_Number, f.Year_Of_Purchase, f.Vehicle_Inspection_Date, user_m.English_Name as 'Prefer_Operator'
                                ,STUFF((SELECT ', ' + R.Certificate_Name  FROM Machine_Certificate_Master_1961 AS R WHERE R.Machine_Id = f.Id FOR XML PATH('') ) ,1,1,'') 'Machine_Certificates'
                                ,STUFF((SELECT ', ' + R.Certificate_Expiry_Date  FROM Machine_Certificate_Master_1961 AS R WHERE R.Machine_Id = f.Id FOR XML PATH('') ) ,1,1,'') 'Machine_Certificates_Exp'
                                ,(select top 1 rt_temp.Status from Ticket_repair_1954 rt_temp where Ticket_Id in (select cast(item as integer) from dbo.SplitString(
									(select stuff( (select ',' + cast(Id as varchar) from Ticket_Order_Details_1941 where Pump_number = f.Id for xml path('')), 1, 1, '')), ',')
									) order by Id desc) as 'Repair_Status'
                                from Machine_master_1925 f
                                left join Pump_type_1927 pt on pt.Id = f.Pump_Type
                                left join UsersMaster_1938 user_m on user_m.Id = f.Prefer_Operator
                                where f.created_at >= '{fromDate}' and f.created_at <= '{toDate}'";

                var data = await sqlFunction.ExecuteSqlQuery(query);

                return new AddUpdateDelete() { Status = true, Data = data };
            }
            catch (Exception ex)
            {
                return new AddUpdateDelete() { Status = false };
            }
        }

        public async Task<AddUpdateDelete> GetMachineWorkloadReport(string fromDate, string toDate)
        {
            try
            {
                var query = $@"select f.Id, pt.Pump_Type, Pump_Number,
                                (select top 1 rt_temp.Status from Ticket_repair_1954 rt_temp where Ticket_Id in (select cast(item as integer) from dbo.SplitString(
                                (select stuff( (select ',' + cast(Id as varchar) from Ticket_Order_Details_1941 where Pump_number = f.Id for xml path('')), 1, 1, '')), ',')
                                ) order by Id desc) as 'Repair_Status' from Machine_master_1925 f join Pump_type_1927 pt on pt.Id = f.Pump_Type";

                var userData = await sqlFunction.ExecuteSqlQuery(query);

                query = $@"select PumpIds = 
                         STUFF((SELECT ', ' + cast(Type_Id as varchar)
                                   FROM DispatchLogMaster_1977 b 
                                   WHERE b.Dispatch_Date = a.Dispatch_Date and Dispatch_Type = 'pump-machine'
                                  FOR XML PATH('')), 1, 2, ''), Dispatch_Date, count(*) as 'Machine_Dispatched' from DispatchLogMaster_1977 a where Dispatch_Type = 'pump-machine' group by Dispatch_Date";

                var dispatchData = await sqlFunction.ExecuteSqlQuery(query);



                userData.ForEach(x =>
                {
                    IDictionary<string, object> data = new Dictionary<string, object>();

                    DateTime TempDate = Convert.ToDateTime(fromDate);

                    while (TempDate <= Convert.ToDateTime(toDate))
                    {
                        int dispatchCount = 0;
                        dispatchData.ForEach(y =>
                        {
                            if (Convert.ToDateTime(y["Dispatch_Date"]?.ToString()) == TempDate)
                            {
                                if (!string.IsNullOrEmpty(y["PumpIds"]?.ToString()))
                                {
                                    if (y["PumpIds"].ToString().Contains(","))
                                    {
                                        var splitOperatorIds = y["PumpIds"].ToString().Split(',').ToList();
                                        splitOperatorIds.ForEach(z =>
                                        {
                                            if (z == x["Id"].ToString())
                                            {
                                                dispatchCount++;
                                            }
                                        });
                                    }
                                    else
                                    {
                                        if (y["PumpIds"].ToString() == x["Id"].ToString())
                                        {
                                            dispatchCount++;
                                        }
                                    }
                                }
                            }
                        });

                        data.Add(TempDate.ToString("dd-MM-yyyy"), dispatchCount);
                        TempDate = TempDate.AddDays(1);
                    }

                    x.Add("DispatchLog", data);
                });

                return new AddUpdateDelete() { Status = true, Data = userData };
            }
            catch (Exception ex)
            {
                return new AddUpdateDelete() { Status = false };
            }
        }

        public async Task<AddUpdateDelete> GetOperatorWorkloadReport(string fromDate, string toDate)
        {
            try
            {
                var query = $@"select Id, English_Name, Chinese_Name from UsersMaster_1938 where Role_Id like '%4%'";

                var userData = await sqlFunction.ExecuteSqlQuery(query);

                query = $@"select OperatorIds = 
                            STUFF((SELECT ', ' + cast(Type_Id as varchar)
                                   FROM DispatchLogMaster_1977 b 
                                   WHERE b.Dispatch_Date = a.Dispatch_Date and Dispatch_Type = 'operator'
                                  FOR XML PATH('')), 1, 2, ''),
		                          Dispatch_Date, count(*) as 'Operator_Dispatched' from DispatchLogMaster_1977 a where Dispatch_Type = 'operator' group by Dispatch_Date";

                var dispatchData = await sqlFunction.ExecuteSqlQuery(query);



                userData.ForEach(x =>
                {
                    IDictionary<string, object> data = new Dictionary<string, object>();
                    
                    DateTime TempDate = Convert.ToDateTime(fromDate);

                    while (TempDate <= Convert.ToDateTime(toDate))
                    {
                        int dispatchCount = 0;
                        dispatchData.ForEach(y =>
                        {
                            if (Convert.ToDateTime(y["Dispatch_Date"]?.ToString()) == TempDate)
                            {
                                if (!string.IsNullOrEmpty(y["OperatorIds"]?.ToString()))
                                {
                                    if (y["OperatorIds"].ToString().Contains(","))
                                    {
                                        var splitOperatorIds = y["OperatorIds"].ToString().Split(',').ToList();
                                        splitOperatorIds.ForEach(z =>
                                        {
                                            if (z == x["Id"].ToString())
                                            {
                                                dispatchCount++;
                                            }
                                        });
                                    }
                                    else
                                    {
                                        if (y["OperatorIds"].ToString() == x["Id"].ToString())
                                        {
                                            dispatchCount++;
                                        }
                                    }
                                }
                            }
                        });

                        data.Add(TempDate.ToString("dd-MM-yyyy"), dispatchCount);
                        TempDate = TempDate.AddDays(1);
                    }

                    x.Add("DispatchLog", data);
                });

                return new AddUpdateDelete() { Status = true, Data = userData };
            }
            catch (Exception ex)
            {
                return new AddUpdateDelete() { Status = false };
            }
        }

        public async Task<AddUpdateDelete> GetPipeFixerWorkloadReport(string fromDate, string toDate)
        {
            try
            {
                var query = $@"select Id, English_Name, Chinese_Name from UsersMaster_1938 where Role_Id like '%5%'";

                var userData = await sqlFunction.ExecuteSqlQuery(query);

                query = $@"select PipeFixerIds = 
                            STUFF((SELECT ', ' + cast(Type_Id as varchar)
                                   FROM DispatchLogMaster_1977 b 
                                   WHERE b.Dispatch_Date = a.Dispatch_Date and Dispatch_Type = 'workres'
                                  FOR XML PATH('')), 1, 2, ''),
		                          Dispatch_Date, count(*) as 'PipeFixer_Dispatched' from DispatchLogMaster_1977 a where Dispatch_Type = 'workres' group by Dispatch_Date";

                var dispatchData = await sqlFunction.ExecuteSqlQuery(query);



                userData.ForEach(x =>
                {
                    IDictionary<string, object> data = new Dictionary<string, object>();

                    DateTime TempDate = Convert.ToDateTime(fromDate);

                    while (TempDate <= Convert.ToDateTime(toDate))
                    {
                        int dispatchCount = 0;
                        dispatchData.ForEach(y =>
                        {
                            if (Convert.ToDateTime(y["Dispatch_Date"]?.ToString()) == TempDate)
                            {
                                if (!string.IsNullOrEmpty(y["PipeFixerIds"]?.ToString()))
                                {
                                    if (y["PipeFixerIds"].ToString().Contains(","))
                                    {
                                        var splitOperatorIds = y["PipeFixerIds"].ToString().Split(',').ToList();
                                        splitOperatorIds.ForEach(z =>
                                        {
                                            if (z == x["Id"].ToString())
                                            {
                                                dispatchCount++;
                                            }
                                        });
                                    }
                                    else
                                    {
                                        if (y["PipeFixerIds"].ToString() == x["Id"].ToString())
                                        {
                                            dispatchCount++;
                                        }
                                    }
                                }
                            }
                        });

                        data.Add(TempDate.ToString("dd-MM-yyyy"), dispatchCount);
                        TempDate = TempDate.AddDays(1);
                    }

                    x.Add("DispatchLog", data);
                });

                return new AddUpdateDelete() { Status = true, Data = userData };
            }
            catch (Exception ex)
            {
                return new AddUpdateDelete() { Status = false };
            }
        }

        public async Task<AddUpdateDelete> GetOilRefillWorkloadReport(string fromDate, string toDate)
        {
            try
            {
                var query = $@"select f.Id, pt.Pump_Type, Pump_Number,
                                (select top 1 rt_temp.Status from Ticket_repair_1954 rt_temp where Ticket_Id in (select cast(item as integer) from dbo.SplitString(
                                (select stuff( (select ',' + cast(Id as varchar) from Ticket_Order_Details_1941 where Pump_number = f.Id for xml path('')), 1, 1, '')), ',')
                                ) order by Id desc) as 'Repair_Status' from Machine_master_1925 f join Pump_type_1927 pt on pt.Id = f.Pump_Type";

                var userData = await sqlFunction.ExecuteSqlQuery(query);

                query = $@"select case when Oil_Quantity is null then 0 else Oil_Quantity end as Oil_Quantity, Gais_refill_date, ord.Pump_number as 'PumpId'
                            from Ticket_Gas_refill_1953 f
                            join Ticket_Order_Details_1941 ord on ord.Ticket_Id = f.Ticket_Id";

                var dispatchData = await sqlFunction.ExecuteSqlQuery(query);



                userData.ForEach(x =>
                {
                    IDictionary<string, object> data = new Dictionary<string, object>();

                    DateTime TempDate = Convert.ToDateTime(fromDate);

                    while (TempDate <= Convert.ToDateTime(toDate))
                    {
                        int dispatchCount = 0;
                        dispatchData.ForEach(y =>
                        {
                            if (Convert.ToDateTime(y["Gais_refill_date"]?.ToString()) == TempDate)
                            {
                                if (!string.IsNullOrEmpty(y["PumpId"]?.ToString()))
                                {
                                    if (y["PumpId"].ToString() == x["Id"].ToString())
                                    {
                                        dispatchCount += Convert.ToInt32(y["Oil_Quantity"].ToString());
                                    }
                                }
                            }
                        });

                        data.Add(TempDate.ToString("dd-MM-yyyy"), dispatchCount);
                        TempDate = TempDate.AddDays(1);
                    }

                    x.Add("DispatchLog", data);
                });

                return new AddUpdateDelete() { Status = true, Data = userData };
            }
            catch (Exception ex)
            {
                return new AddUpdateDelete() { Status = false };
            }
        }
    }
}
