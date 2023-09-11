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
    public class TrailerDriverService : ITrailerDriverService
    {
        private readonly ISqlFunction sqlFunction;
        private readonly IFormAPIRepository formAPIRepository;

        public TrailerDriverService(ISqlFunction sqlFunction,IFormAPIRepository formAPIRepository)
        {
            this.sqlFunction = sqlFunction;
            this.formAPIRepository = formAPIRepository;
        }

        public async Task<AddUpdateDelete> GetNotification(int UserId)
        {
            try
            {
                string sqlQuery = $@"select Ticket.Start_Date,case when trailer.Status is null then 'In request' else trailer.Status end as 'Status',Ticket.Id,cont.Contract_Ref,Ticket.Ticket_No,od.Pump_category, pump_type.Pump_Type as 'Pump_category_name',Od.Pump_number,Od.Pump_Type_Details,
                                    Ticket.Site_Contact_person,cont.Site_Name,
									dbo.GetMachinePreviousLocation(od.Ticket_Id, od.Pump_number) as 'FromLocation'
								    ,Ticket.Site_Address as 'ToLocation'
									from Ticket_Order_Details_1941 od
                                    inner join Ticket_Master_1926 Ticket on  od.Ticket_Id=Ticket.Id
                                    inner join Contract_1922 Cont on  Ticket.Contract_No=cont.Id
									join Ticket_Order_Details_1941 Tio on Tio.Ticket_Id=  Ticket.Id 
									join Pump_type_1927 pump_type on pump_type.Id = od.Pump_category
									left join Trailer_Master_1948 trailer on trailer.Ticket_Id = Ticket.Id
									where tio.Trailer_driver={UserId} and trailer.Ticket_Id is null";
                
                var result = await sqlFunction.ExecuteSqlQuery(sqlQuery);

                if (result.Count() > 0)
                {
                    Dictionary<string, List<IDictionary<string, object>>> finalData = new Dictionary<string, List<IDictionary<string, object>>>();
                    foreach (var x in result)
                    {
                        if (finalData.ContainsKey(x["Start_Date"]?.ToString()))
                        {
                            finalData.FirstOrDefault(y => y.Key == x["Start_Date"].ToString()).Value.Add(x);
                        }
                        else
                        {
                            finalData.Add(x["Start_Date"]?.ToString(), new List<IDictionary<string, object>>());
                            finalData.FirstOrDefault(y => y.Key == x["Start_Date"].ToString()).Value.Add(x);
                        }
                    };

                    return new AddUpdateDelete() { Status = true, Message = AppMessage.Success, Data = finalData };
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
                string sqlQuery = $@"select Ticket.Start_Date,Ticket.Status,Ticket.Id,cont.Contract_Ref,Ticket.Latitude, Ticket.Longitude,ticket.Site_Address, dbo.GetMachinePreviousLocation(Ticket.Id, ord.Pump_number) as 'OldLocation',
                                        Ticket.Ticket_No,Ticket.Site_Contact_person,Cont.Contract_Ref,
                                        Cont.Site_Name,Ticket.Start_Time,Ticket.End_Time,Ticket.Operation_Start_Time,Ticket.Operation_End_Time  
                                        from Ticket_Master_1926 Ticket
                                             inner join Contract_1922 Cont on Ticket.Contract_No=cont.Id
											 join Ticket_Order_Details_1941 ord on ord.Ticket_Id = Ticket.Id where Ticket.Id={Id}";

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





    }
}
