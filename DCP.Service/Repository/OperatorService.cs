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

namespace DCP.Service.Repository
{
    public class OperatorService : IOperatorService
    {
        private readonly ISqlFunction sqlFunction;
        private readonly IFormAPIRepository formAPIRepository;
        private dynamic time;

        public OperatorService(ISqlFunction sqlFunction,IFormAPIRepository formAPIRepository)
        {
            this.sqlFunction = sqlFunction;
            this.formAPIRepository = formAPIRepository;
        }

        

       


        public async Task<AddUpdateDelete> GetOperatorNotification()
        {
            try
            {
                string sqlQuery = $@"select Ticket.Start_Date,Ticket.Status,Ticket.Id,cont.Contract_Ref,Ticket.Ticket_No,Ticket.Site_Contact_person,cont.Site_Name from Ticket_Master_1926 Ticket
                                    inner join Contract_1922 Cont on  Ticket.Contract_No=cont.Id";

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



        public async Task<AddUpdateDelete> GetTicketDetails(int Id)
        {
            try
            {
                string sqlQuery = $@"select Ticket.Start_Date,Ticket.Status,Ticket.Id,cont.Contract_Ref,
                                    Ticket.Ticket_No,Ticket.Site_Contact_person,Cont.Contract_Ref,
                                    Cont.Site_Name,Ticket.Start_Time,Ticket.End_Time,Ticket.Operation_Start_Time,Ticket.Operation_End_Time ,Tio.Number_of_part_time,
                                    (SELECT STUFF ( (   select ','+ English_Name +'('+ text_1688926847710+')' from UsersMaster_1938  us left join District_Master_1966 Dis on us.Address_District=Dis.Id where us.Id in (SELECT CAST(Item AS INTEGER) FROM dbo.SplitString(Tio.Part_time_pipe_fixer_name, ',')) FOR XML PATH('') ),1,1,'') )as Part_time_pipe_fixer_name 

                                    from Ticket_Master_1926 Ticket
                                    inner join Contract_1922 Cont on  Ticket.Contract_No=cont.Id 
                                    inner join Ticket_Order_Details_1941 Tio on tio.Ticket_Id=Ticket.Id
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



        public async Task<AddUpdateDelete> OperationStrat(int Id)
        {
            try
            {
                string time = DateTime.Now.ToString("hh:mm tt");
                //string time = DateTime.Now.ToString("HH:mm");
                string sqlQuery = $@"update  Ticket_Master_1926 set Operation_Start_Time='{time}' where Id={Id}";
                var result = await sqlFunction.ExecuteSqlQuery(sqlQuery);
                return new AddUpdateDelete() { Status = true, Message = AppMessage.Success, Data = time };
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
                string time = DateTime.Now.ToString("hh:mm tt");
                string sqlQuery = $@"update  Ticket_Master_1926 set Operation_End_Time='{time}' where Id={Id}";
                var result = await sqlFunction.ExecuteSqlQuery(sqlQuery);
                return new AddUpdateDelete() { Status = true, Message = AppMessage.Success ,Data = time };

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
