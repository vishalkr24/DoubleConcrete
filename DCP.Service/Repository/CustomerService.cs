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
    public class CustomerService : ICustomerService
    {
        private readonly ISqlFunction sqlFunction;
        private readonly IFormAPIRepository formAPIRepository;

        public CustomerService(ISqlFunction sqlFunction, IFormAPIRepository formAPIRepository)
        {
            this.sqlFunction = sqlFunction;
            this.formAPIRepository = formAPIRepository;
        }

        public async Task<AddUpdateDelete> GetCustomerNotification(int Id)
        {
            try
            {
                string sqlQuery = $@"select client.Id, Ticket.Start_Date,Ticket.Status,Ticket.Id,cont.Contract_Ref,Ticket.Ticket_No,Ticket.Site_Contact_person,cont.Site_Name from UsersMaster_1938 um
                                    join Client_Master_1924 client on client.Id = um.Client_Id
                                    join Ticket_Master_1926 Ticket on ticket.Customer_Company = client.id
                                    join Contract_1922 cont on cont.Id = Ticket.Contract_No
                                    where um.Id = {Id}";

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
                                        Cont.Site_Name,Ticket.Start_Time,Ticket.End_Time,Ticket.Operation_Start_Time,Ticket.Operation_End_Time  
                                        from Ticket_Master_1926 Ticket
                                             inner join Contract_1922 Cont on 
	                                         Ticket.Contract_No=cont.Id where Ticket.Id={Id}";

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



        public async Task<AddUpdateDelete> ClaimTicket(int Id)
        {
            try
            {
                string sqlQuery = $@"insert  into Operator_Work_History_1959 
                           (formGroupKey,formID,userID,Current_Status,cycle,MasterFormID,MasterFormRow,formRecordOrder,formRecordStatus,ApprovalStatus,Work_Date,Contract_Num,Site_Name,Status,created_at,updated_at,created_by,updated_by)
                           Values('3a500b838234',208524,30314,0,0,0,0,1,0,NULL,CONVERT(varchar,getdate(),23),(select Contract_No from  Ticket_Master_1926 where Id={Id}),(select Contract_No from  Ticket_Master_1926 where Id={Id}),'Claimed',Getdate(),Getdate(),	NULL,NULL)";

                var result = await sqlFunction.ExecuteSqlQuery(sqlQuery);


                return new AddUpdateDelete() { Status = true, Message = AppMessage.Success };

            }
            catch (Exception ex)
            {

                return new AddUpdateDelete() { Status = false, Message = ex.Message };
            }
        }

        public async Task<AddUpdateDelete<List<IDictionary<string, object>>>> GetCustomerTicketMaster(GenerateDynamicFormData data, int UserId)
        {
            try
            {

                Dictionary<string, string> filters = new Dictionary<string, string>() {
                    { "Ticket_No","f.Ticket_No"},
                    { "Status","f.Status"},
                    { "Customer_Name","client.Customer_Name"},
                    { "Contract_Ref","cont.Contract_Ref"},
                    { "Start_Date","f.Start_Date"},
                    { "Site_Name","f.Site_Name"},
                    { "Site_Address","f.Site_Address"},
                    { "Purchase_Order_Number","f.Purchase_Order_Number"},
                    { "Site_Contact_Person","f.Site_Contact_Person"},
                    { "Site_Contact_Phone","f.Site_Contact_Phone"},
                    { "Site_Contact_Email","f.Site_Contact_Email"},
                    { "Site_Contact_Fax","f.Site_Contact_Fax"},
                    { "Cement_Mortar_Alternate","f.Cement_Mortar_Alternate"},
                    { "Towing","f.Towing"},
                    { "Whole_Day","f.Whole_Day"},
                    { "Include_Oil","f.Include_Oil"},
                    { "Start_Time","f.Start_Time"},
                    { "End_Time","f.End_Time"},
                    { "created_at","f.created_at"},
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

                if (data.filter != null)
                {
                    if (filters.Any(x => x.Key == data.filter.field) && !string.IsNullOrEmpty(data.filter.value))
                    {
                        if (data.filter.field == "created_at" || data.filter.field == "updated_at" || data.filter.field == "Start_Date")
                        {
                            string filter = await sqlFunction.GetDateFilter(data.filter);
                            applyFilter.Add(filter);
                        }
                        else
                        {
                            if (data.filter.type == "like")
                            {
                                applyFilter.Add(filters[data.filter.field] + " " + data.filter.type + " '%" + data.filter.value + "%'");
                            }
                            else
                            {
                                applyFilter.Add(filters[data.filter.field] + " " + data.filter.type + " '" + data.filter.value + "'");
                            }
                        }

                    }
                }

                if (data.filters != null && data.filters.Count() > 0)
                {
                    foreach (var item in data.filters)
                    {
                        if (filters.Any(x => x.Key == item.field) && !string.IsNullOrEmpty(item.value))
                        {
                            if (item.field == "created_at" || item.field == "updated_at" || item.field == "Start_Date")
                            {
                                string filter = await sqlFunction.GetDateFilter(item);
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

                int PageSize = data.size > 0 ? data.size : 20;
                int PageNumber = data.page > 0 ? data.page : 1;

                UserIdentity user = new UserIdentity();

                string strSql = $@"declare @PageSize int={PageSize} ,  @PageNumber int={PageNumber} ; with formdata as (
                                      select cont.Contract_Ref, client.Customer_Name, f.* from UsersMaster_1938 um
                                        join Client_Master_1924 client on client.Id = um.Client_Id
                                        join Ticket_Master_1926 f on f.Customer_Company = client.id
                                        join Ticket_Order_Details_1941 ord on ord.Ticket_Id = f.Id
                                        join Contract_1922 cont on cont.Id = f.Contract_No
                                    where um.Id = {UserId}
                                    {(!string.IsNullOrEmpty(applyFilterQuery) ? " and " + applyFilterQuery : "")}
                                    )
                                    Select COUNT(*) OVER() total_records,@PageSize size, @PageNumber as 'page',* from formdata ORDER BY {column} {dir} OFFSET @PageSize * (@PageNumber - 1) ROWS   FETCH NEXT @PageSize ROWS ONLY OPTION(RECOMPILE);";

                var listresult = await sqlFunction.ExecuteSqlQuery(strSql);

                return new AddUpdateDelete<List<IDictionary<string, object>>>() { Status = true, Data = listresult };

            }
            catch (Exception ex)
            {
                return new AddUpdateDelete<List<IDictionary<string, object>>>() { Status = false, Message = ex.Message };
            }

        }


        public async Task<AddUpdateDelete> OperationStrat(int Id)
        {
            try
            {
                string time = DateTime.Now.ToString("HH:mm");
                string sqlQuery = $@"update  Ticket_Master_1926 set Operation_Start_Time='{time}' where Id={Id}";
                var result = await sqlFunction.ExecuteSqlQuery(sqlQuery);
                return new AddUpdateDelete() { Status = true, Message = AppMessage.Success };

            }
            catch (Exception ex)
            {

                return new AddUpdateDelete() { Status = false, Message = ex.Message };
            }
        }


        public async Task<AddUpdateDelete> OperationFnish(int Id)
        {
            try
            {
                string time = DateTime.Now.ToString("HH:mm");
                string sqlQuery = $@"update  Ticket_Master_1926 set Operation_End_Time='{time}' where Id={Id}";
                var result = await sqlFunction.ExecuteSqlQuery(sqlQuery);
                return new AddUpdateDelete() { Status = true, Message = AppMessage.Success };

            }
            catch (Exception ex)
            {

                return new AddUpdateDelete() { Status = false, Message = ex.Message };
            }
        }


        public async Task<AddUpdateDelete> ClaimTicketParttime(int Id)
        {
            try
            {
                string sqlQuery = $@"insert  into Part_time_user_work_history_1970 
                           (formGroupKey,formID,userID,Current_Status,cycle,MasterFormID,MasterFormRow,formRecordOrder,formRecordStatus,ApprovalStatus,Date,Contract_Num,Site_Name,Status,created_at,updated_at,created_by,updated_by)
                           Values('3a500b838234',208524,30314,0,0,0,0,1,0,NULL,CONVERT(varchar,getdate(),23),(select Contract_No from  Ticket_Master_1926 where Id={Id}),(select Contract_No from  Ticket_Master_1926 where Id={Id}),'Claimed',Getdate(),Getdate(),	NULL,NULL)";

                var result = await sqlFunction.ExecuteSqlQuery(sqlQuery);


                return new AddUpdateDelete() { Status = true, Message = AppMessage.Success };

            }
            catch (Exception ex)
            {

                return new AddUpdateDelete() { Status = false, Message = ex.Message };
            }
        }



        public async Task<IDictionary<string, object>> GetEndorseFormDetails(int id)
        {
            string sqlString = $@"select *from Client_Endorse_1965 where Id=1";

            var ClientEndorse = (await sqlFunction.ExecuteSqlQuery(sqlString)).FirstOrDefault();


            return new { ClientEndorse }.ToDictionary();
        }


















    }
}
