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
using DCP.DTO.DeliveryDriver;

namespace DCP.Service.Repository
{
    public class DeliveryDriverService : IDeliveryDriverService
    {
        private readonly ISqlFunction sqlFunction;
        private readonly IFormAPIRepository formAPIRepository;

        public DeliveryDriverService(ISqlFunction sqlFunction,IFormAPIRepository formAPIRepository)
        {
            this.sqlFunction = sqlFunction;
            this.formAPIRepository = formAPIRepository;
        }

        public async Task<AddUpdateDelete> GetOperatorNotification()
        {
            try
            {
                string sqlQuery = $@"select Ticket.Start_Date,Ticket.Status,Ticket.Id,cont.Contract_Ref,Ticket.Ticket_No,
                                        Ticket.Site_Contact_person,cont.Site_Name from Ticket_Order_Details_1941 od
                                          inner join Ticket_Master_1926 Ticket on  od.Ticket_Id=Ticket.Id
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
                                        Cont.Site_Name,Ticket.Start_Time,Ticket.End_Time,Ticket.Operation_Start_Time,Ticket.Operation_End_Time  
                                        ,td.Pipe_delivery_date,td.Pipe_return_date
										from Ticket_Master_1926 Ticket
                                        inner join Contract_1922 Cont on Ticket.Contract_No=cont.Id 
										left join Ticket_Order_Details_1941 td on td.Ticket_Id=Ticket.Id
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

        public async Task<AddUpdateDelete> SaveDeliveryItems(DeliveryItems items)
        {
            try
            {
                string sqlQuery = $@"";

                var result = await sqlFunction.ExecuteSqlQuery(sqlQuery);


                return new AddUpdateDelete() { Status = true, Message = AppMessage.Success };

            }
            catch (Exception ex)
            {

                return new AddUpdateDelete() { Status = false, Message = ex.Message };
            }
        }


        public async Task<AddUpdateDelete> SaveReturnItems(DeliveryItems items)
        {
            try
            {
                string sqlQuery = $@"";

                var result = await sqlFunction.ExecuteSqlQuery(sqlQuery);


                return new AddUpdateDelete() { Status = true, Message = AppMessage.Success };

            }
            catch (Exception ex)
            {

                return new AddUpdateDelete() { Status = false, Message = ex.Message };
            }
        }


        public async Task<AddUpdateDelete> GetdeliveryItems(int Id)
        {
            try
            {
                string sqlQuery = $@"select pod.Id,isnull(pd.Id,0) as DeliveryId,isnull(pd.OrderItem_Id,0) as OrderItem_Id,pod.Item_name,pod.Quantity,(pod.Quantity -isnull(pd.Delivered_Quantity,0)) as QuantityRemains, isnull(pd.Delivered_Quantity,0) as QuantityDelivered  from Pipe_details_1942 pod 
                                        left join Pipe_delivery_1974 pd on pd.OrderItem_Id=pod.Id
                                        where Order_Details_Id=(select Id from Ticket_Order_Details_1941 where Ticket_Id={Id})";

                var result = await sqlFunction.ExecuteSqlQuery(sqlQuery);


                return new AddUpdateDelete() { Status = true, Message = AppMessage.Success,Data= result };

            }
            catch (Exception ex)
            {

                return new AddUpdateDelete() { Status = false, Message = ex.Message };
            }
        }


        public async Task<AddUpdateDelete> GetReturnItems(int Id)
        {
            try
            {
                string sqlQuery = $@"select pod.Id,isnull(pd.Id,0) as DeliveryId,isnull(pd.OrderItem_Id,0) as OrderItem_Id,pod.Item_name,pod.Quantity,(pod.Quantity -isnull(pd.Delivered_Quantity,0)) as QuantityRemains, isnull(pd.Delivered_Quantity,0) as QuantityDelivered  from Pipe_details_1942 pod 
                                        left join Pipe_delivery_1974 pd on pd.OrderItem_Id=pod.Id
                                        where Order_Details_Id=(select Id from Ticket_Order_Details_1941 where Ticket_Id={Id})";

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
