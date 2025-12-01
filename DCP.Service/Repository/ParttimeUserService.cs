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
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TaskbarClock;
using DCP.DTO.PartTime;
using DCP.Utility.Resources;

namespace DCP.Service.Repository
{
    public class ParttimeUserService : IParttimeUserService
    {
        private readonly ISqlFunction sqlFunction;
        private readonly IFormAPIRepository formAPIRepository;
        private dynamic time;

        public ParttimeUserService(ISqlFunction sqlFunction,IFormAPIRepository formAPIRepository)
        {
            this.sqlFunction = sqlFunction;
            this.formAPIRepository = formAPIRepository;
        }

        

       


        public async Task<AddUpdateDelete> GetPattimeNotification(int userId)
        {
            try
            {
                //string sqlQuery = $@"select Ticket.Start_Date,Ticket.Status,Ticket.Id,cont.Contract_Ref,Ticket.Ticket_No,Ticket.Site_Contact_person,cont.Site_Name from Ticket_Master_1926 Ticket
                //                    inner join Contract_1922 Cont on  Ticket.Contract_No=cont.Id
                //                    left join Ticket_Order_Details_1941 Tio on Tio.Ticket_Id=  Ticket.Id where Tio.Part_time_pipe_fixer_name like '%{userId},%' or  Tio.Part_time_pipe_fixer_name like '%,{userId}%'";
                string sqlQuery = $@"select Ticket.Start_Date,Ticket.Status,Ticket.Id,cont.Contract_Ref,Ticket.Ticket_No,Ticket.Site_Contact_person,cont.Site_Name from Ticket_Master_1926 Ticket
                                    join Contract_1922 Cont on  Ticket.Contract_No=cont.Id
                                    join Ticket_Order_Details_1941 Tio on Tio.Ticket_Id=  Ticket.Id
									left join Client_Endorse_1965 ce on ce.Ticket_Id = Ticket.Id
									where 
									EXISTS (SELECT 1
                                    FROM dbo.SplitString(Tio.Part_time_pipe_fixer_name, ',') AS part_time
                                    WHERE CAST(part_time.Item AS INTEGER) IN ({userId})) 
									and (Ticket.Status <> 'Completed' or (Ticket.Status = 'Completed' and (datediff(day,ce.created_at, getDate()) <= 2 and datediff(day,ce.created_at, getDate()) >= 0 )))";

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

        public async Task<AddUpdateDelete<List<IDictionary<string, object>>>> GetPartTimeTicketMaster(GenerateDynamicFormData data)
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
                    {
                        if (data.filter.type == "like")
                        {
                            applyFilter.Add("f.[" + data.filter.field + "]  " + data.filter.type + " '%" + data.filter.value + "%'");
                        }
                        else
                        {
                            applyFilter.Add("f.[" + data.filter.field + "] " + data.filter.type + " '" + data.filter.value + "'");
                        }
                    }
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

                UserIdentity user = new UserIdentity();

                string strSql = $@"declare @PageSize int={PageSize} ,  @PageNumber int={PageNumber} ; with formdata as (
                                      select cont.Contract_Ref, client.Customer_Name, ticket.* from Ticket_Master_1926 ticket
                                        join Contract_1922 cont on cont.Id = ticket.Contract_No
                                        left join Client_Master_1924 client on client.Id = cont.Customer_Company
                                        join Ticket_Order_Details_1941 ord on ord.Ticket_Id = ticket.Id
                                        where 
                                        EXISTS (SELECT 1
                                        FROM dbo.SplitString(ord.Part_time_pipe_fixer_name, ',') AS part_time
                                        WHERE CAST(part_time.Item AS INTEGER) IN ({user.GetUserId()})) 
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

        public async Task<AddUpdateDelete> GetTicketDetails(int Id)
        {
            try
            {
                string sqlQuery = $@"select Ticket.Start_Date,Ticket.Status,Ticket.Id,cont.Contract_Ref,
                                Ticket.Ticket_No,Ticket.Site_Contact_person,Cont.Contract_Ref,
                                Cont.Site_Name ,od.Part_time_start,od.Part_time_end ,
								(SELECT STUFF ( (   select ','+ English_Name +'('+ text_1688926847710+')' from UsersMaster_1938  us left join District_Master_1966 Dis on us.Address_District=Dis.Id where us.Id in (SELECT CAST(Item AS INTEGER) FROM dbo.SplitString(od.Part_time_pipe_fixer_name, ',')) FOR XML PATH('') ),1,1,'') )as Part_time_pipe_fixer_name 
                                from Ticket_Master_1926 Ticket
                                inner join Contract_1922 Cont on  
                                Ticket.Contract_No=cont.Id
                                inner join Ticket_Order_Details_1941 od  on od.Ticket_Id=Ticket.Id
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


        public async Task<AddUpdateDelete> GetParttimedetailsbyTicketId(int Id, int userId)
        {
            try
            {
                string sqlQuery = $@"select Format(cast(pt.Part_time_start as datetime),'HH:mm','en-us') as Part_time_OperationStart,Format(cast(pt.Part_time_end as datetime),'HH:mm','en-us') as Part_time_OperationEnd,
                                        pt.Part_time_pipe_fixer_name,pt.Part_time_remarks,pt.Id
                                        from Ticket_Order_Details_1941 Td
                                        left join  Ticket_part_time_1944 pt on pt.Ticket_Id=Td.Ticket_Id
                                        where td.Ticket_Id={Id} and pt.Created_User_Id={userId}";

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

                return new AddUpdateDelete() { Status = false, Message = ex.Message };
            }
        }



       



        public async Task<AddUpdateDelete> OperationStrat(int TicketId,int userId)
        {
            try
            {

                string sqlString = $@"select Id from Ticket_part_time_1944 where Ticket_Id={TicketId} and Created_User_Id={userId}";

                var ClientEndorse = (await sqlFunction.ExecuteSqlQuery(sqlString)).FirstOrDefault();
                if(ClientEndorse != null && ClientEndorse["Id"].ToString() != "")
                {
                    
                        string time = DateTime.Now.ToString("hh:mm tt");
                        int Id = int.Parse(ClientEndorse["Id"].ToString());
                        string sqlQuery = $@"update  Ticket_part_time_1944 set Part_time_start='{time}' where Id={Id}";
                        var result = await sqlFunction.ExecuteSqlQuery(sqlQuery);
                        return new AddUpdateDelete() { Status = true, Message = AppMessage.Success, Data = time };
                    
                }
                
                else
                {
                    string time = DateTime.Now.ToString("hh:mm tt");  

                    string sqlQuery = $@"insert into Ticket_part_time_1944 (formGroupKey,formID,userID,Current_Status,cycle,MasterFormRow,formRecordOrder,formRecordStatus,created_at,updated_at,Created_User_Id,Updated_User_Id,Ticket_Id,Part_time_start) 
                                        values('01722624aa60','208509','30314',0,0,0,0,0,GETDATE(),GETDATE(),{userId},{userId},{TicketId},'{time}')";
                    var result = await sqlFunction.ExecuteSqlQuery(sqlQuery);

                
                    return new AddUpdateDelete() { Status = true, Message = AppMessage.Success, Data = time };
                }

               
            }
            catch (Exception ex)
            {

                return new AddUpdateDelete() { Status = false, Message = ex.Message };
            }
        }


        public async Task<AddUpdateDelete> OperationFnish(int Id,int userId)
        {
            try
            {
                string sqlString = $@"select Id from Ticket_part_time_1944 where Ticket_Id={Id} and Created_User_Id={userId}";

                var ClientEndorse = (await sqlFunction.ExecuteSqlQuery(sqlString)).FirstOrDefault();
                if (ClientEndorse != null && ClientEndorse["Id"].ToString() != "")
                {
                    int Ids = int.Parse(ClientEndorse["Id"].ToString());
                    string time = DateTime.Now.ToString("hh:mm tt");
                    string sqlQuery = $@"update  Ticket_part_time_1944 set Part_time_end='{time}' where Id={Ids}";
                    var result = await sqlFunction.ExecuteSqlQuery(sqlQuery);
                    return new AddUpdateDelete() { Status = true, Message = AppMessage.Success, Data = time };
                }
                else
                {
                    return new AddUpdateDelete() { Status = false, Message = Resource.Operation_did_not_started_yet };
                }

            }
            catch (Exception ex)
            {

                return new AddUpdateDelete() { Status = false, Message = ex.Message };
            }
        }

        public async Task<IDictionary<string, object>> GetTicketOtherFormDetails(int id)
        {

            string sqlString = $@"select usr.English_Name 'OperatorName', usr.Mobile_No 'OperatorPhone'
                            , tckt.Start_Time 'TimeStart', tckt.End_Time 'TimeEnd'
                            , tckt.Operation_Start_Time 'OperationStart', tckt.Operation_End_Time 'OperationEnd'
                            , f.Number_of_part_time 'NumberOfPartTime', ce.Stone_Quantity 'StoneQuantity'

                            ,STUFF((SELECT ', ' + R.English_Name + '(' + district.District_name + ', tel:' + R.Mobile_No + ')' FROM UsersMaster_1938 AS R join District_Master_1966 district on district.Id = R.Address_District WHERE R.Id in (SELECT CAST(Item AS INTEGER)
                             FROM dbo.SplitString(f.Part_time_pipe_fixer_name, ',')) FOR XML PATH('') ) ,1,1,'') 'PartTimeFixerName'

                            , STUFF((SELECT ', ' + prt.Part_time_remarks FROM Ticket_part_time_1944 AS prt FOR XML PATH('') ) ,1,1,'') 'PartTimeRemarks'

                            from Ticket_Order_Details_1941 f
                            left join UsersMaster_1938 usr on usr.Id = f.Operator_Name
                            join Ticket_Master_1926 tckt on tckt.Id = f.Ticket_Id
                            left join Client_Endorse_1965 ce on ce.Ticket_Id = f.Ticket_Id
                            where f.Ticket_Id = {id}";

            var operatorDetails = (await sqlFunction.ExecuteSqlQuery(sqlString)).FirstOrDefault();


            sqlString = $@"select * from Client_Endorse_1965 where Ticket_Id = {id}";

            var clientEndorseDetails = (await sqlFunction.ExecuteSqlQuery(sqlString)).FirstOrDefault();

            sqlString = $@"select ce.Client_remark, ce.Client_Signature, f.Operator_end_recorded, f.Operator_start_recorded, machine.Pump_Number, pt.Pump_Type, user_m.English_Name, f.Operation_End_Time, f.Operation_Start_Time, ord.Number_of_part_time, Format(cast(parttime.Part_time_start as datetime),'HH:mm','en-us') Part_time_start, Format(cast(parttime.Part_time_end as datetime),'HH:mm','en-us') Part_time_end,
                            Stuff((select ',' + um.English_Name from UsersMaster_1938 um where um.Id in (select CAST(Item as INTEGER) from dbo.SplitString(ord.Part_time_pipe_fixer_name, ','))  for xml path('')),1,1, '') as 'PipeFixerName'
                            , ce.Stone_Quantity
                            from Ticket_Master_1926 f
                            join Ticket_Order_Details_1941 ord on ord.Ticket_Id = f.Id
                            left join Client_Endorse_1965 ce on ce.Ticket_Id = f.Id
                            left join Machine_master_1925 machine on machine.Id = ord.Pump_number
                            left join Pump_type_1927 pt on pt.Id = ord.Pump_category
                            left join UsersMaster_1938 user_m on user_m.Id = ord.Operator_Name
                            left join Ticket_part_time_1944 parttime on parttime.Ticket_Id = f.Id
                            left join Ticket_Operator_Report_1947 opr on opr.Ticket_Id = f.Id
                            where f.Id = {id}";

            var clientEndorseFormDetails = (await sqlFunction.ExecuteSqlQuery(sqlString)).FirstOrDefault();

            return new { operatorDetails, clientEndorseDetails, clientEndorseFormDetails }.ToDictionary();
        }

        public async Task<AddUpdateDelete> SavePartTimeData(ParttimeData data,int userId )
        {
            try
            {

                string sqlString = $@"select Id from Ticket_part_time_1944 where Ticket_Id={data.TicketId} and Created_User_Id={userId}";

                var ClientEndorse = (await sqlFunction.ExecuteSqlQuery(sqlString)).FirstOrDefault();

                if (ClientEndorse["Id"].ToString() != "")
                {
                    string time = DateTime.Now.ToString("hh:mm tt");
                    int Id = int.Parse(ClientEndorse["Id"].ToString());
                    //string sqlQuery = $@"update  Ticket_part_time_1944 set Status='Finished', Part_time_remarks='{data.Part_time_remarks}', Part_time_end='{data.Part_time_end}', Part_time_start='{data.Part_time_start}' where Id={Id}";
                    string sqlQuery = $@"update  Ticket_part_time_1944 set Status='Finished', Part_time_remarks=N'{data.Part_time_remarks}' where Id={Id}";
                    var result = await sqlFunction.ExecuteSqlQuery(sqlQuery);
                    return new AddUpdateDelete() { Status = true, Message = AppMessage.Success, Data = time };
                }
                else
                { 
                    return new AddUpdateDelete() { Status = true, Message = Resource.this_operation_is_not_started_or_finished, Data = time };
                }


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

    }
}
