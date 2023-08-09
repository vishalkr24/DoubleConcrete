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

        public async Task<AddUpdateDelete> SaveDeliveryItems(DeliveryItems items , DateTime date)
        {
            try
            {
                for (int i =0; i < items.Itemms.Count(); i++ )
                {
                    string sqlQuery = "";
                    //if (items.Itemms[i].ItemsDeliveryId > 0)
                    //{
                    //     sqlQuery = $@"update Pipe_delivery_1974 set Delivered_Quantity=(select (Delivered_Quantity+{items.Itemms[i].DeliveryQuantity}) from Pipe_delivery_1974 where Id={items.Itemms[i].ItemsDeliveryId})  where Id={items.Itemms[i].ItemsDeliveryId}";

                    //}
                    //else
                    //{
                    //    //sqlQuery = $@"insert into Pipe_delivery_1974 (formGroupKey,formID,userID,Current_Status,cycle,MasterFormID,MasterFormRow,formRecordOrder,formRecordStatus,created_at,updated_at,OrderItem_Id,Delivered_Quantity)
                    //    //           values('3a617440b824','208538','30314','0','0','0','0','1','0',GETDATE(),GETDATE(),{items.Itemms[i].ItemId},{items.Itemms[i].DeliveryQuantity})";

                    //    sqlQuery = $@"insert into Pipe_delivery_1974 (formGroupKey,formID,userID,Current_Status,cycle,MasterFormID,MasterFormRow,formRecordOrder,formRecordStatus,created_at,updated_at,OrderItem_Id,Quantity,Ticket_no,Type)
                    //                values('3a617440b824','208538','30314','0','0','0','0','1','0',GETDATE(),GETDATE(),{items.Itemms[i].ItemId},{items.Itemms[i].DeliveryQuantity},{items.TicketId},'Delivery')";

                    //}


                    sqlQuery = $@"insert into Pipe_delivery_1974 (formGroupKey,formID,userID,Current_Status,cycle,MasterFormID,MasterFormRow,formRecordOrder,formRecordStatus,created_at,updated_at,OrderItem_Id,Quantity,Ticket_no,Type,Date)
                                    values('3a617440b824','208538','30314','0','0','0','0','1','0',GETDATE(),GETDATE(),{items.Itemms[i].ItemId},{items.Itemms[i].Quantity},{items.TicketId},'Delivery','{date}')";



                    var result = await sqlFunction.ExecuteSqlQuery(sqlQuery);
                }

                


                return new AddUpdateDelete() { Status = true, Message = AppMessage.Success };

            }
            catch (Exception ex)
            {

                return new AddUpdateDelete() { Status = false, Message = ex.Message };
            }
        }


       

        public async Task<AddUpdateDelete> SaveReturnItems(ReturnItems items, DateTime date)
        {
            try
            {
                for (int i = 0; i < items.Itemms.Count(); i++)
                {
                    string sqlQuery = "";
                    //if (items.Itemms[i].ItemsDeliveryId > 0)
                    //{
                    //    sqlQuery = $@"update Pipe_delivery_1974 set Returned_Quantity=(select (isnull(Returned_Quantity,0)+{items.Itemms[i].Returned_Quantity}) from Pipe_delivery_1974 where Id={items.Itemms[i].ItemsDeliveryId})  where Id={items.Itemms[i].ItemsDeliveryId}";

                    //}  

                    sqlQuery = $@"insert into Pipe_delivery_1974 (formGroupKey,formID,userID,Current_Status,cycle,MasterFormID,MasterFormRow,formRecordOrder,formRecordStatus,created_at,updated_at,OrderItem_Id,Quantity,Ticket_no,Type,Date)
                                    values('3a617440b824','208538','30314','0','0','0','0','1','0',GETDATE(),GETDATE(),{items.Itemms[i].ItemId},{items.Itemms[i].Quantity},{items.TicketId},'Return','{date}')";

                    var result = await sqlFunction.ExecuteSqlQuery(sqlQuery);
                }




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
                //string sqlQuery = $@"select pod.Id as PipeId,isnull(pd.Id,0) as DeliveryId,isnull(pd.OrderItem_Id,0) as OrderItem_Id,pod.Item_name,pod.Quantity,(pod.Quantity -isnull(pd.Delivered_Quantity,0)) as QuantityRemains, isnull(pd.Delivered_Quantity,0) as QuantityDelivered,pod.UM  
                //                    from Pipe_details_1942 pod 
                //                    left join Pipe_delivery_1974 pd on pd.OrderItem_Id=pod.Id
                //                    where Order_Details_Id=(select Id from Ticket_Order_Details_1941 where Ticket_Id={Id})";


                string sqlQuery = $@"select po.Id,po.Item_name,po.Quantity as OrderQuantity,po.UM,(select isnull(sum(Quantity),0) from Pipe_delivery_1974 where Ticket_no={Id} and OrderItem_Id=po.Id and Type='Delivery') as Totaldelivery ,(po.Quantity-(select isnull(sum(Quantity),0) from Pipe_delivery_1974 where Ticket_no={Id} and OrderItem_Id=po.Id and Type='Delivery')) as Remaining from Pipe_details_1942 po where po.Order_Details_Id=(select Id from Ticket_Order_Details_1941 where Ticket_Id={Id})";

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
                //string sqlQuery = $@"select pod.Id as PipeId,isnull(pd.Id,0) as DeliveryId,isnull(pd.OrderItem_Id,0) as OrderItem_Id,
                //            pod.Item_name,isnull(pd.Delivered_Quantity,0)as Delivered_Quantity,(isnull(pd.Delivered_Quantity,0)-isnull(pd.Returned_Quantity,0)) as QuantityRemains,
                //            isnull(pd.Returned_Quantity,0) as Returned_Quantity ,pod.UM
                //            from Pipe_details_1942 pod 
                //            left join Pipe_delivery_1974 pd on pd.OrderItem_Id=pod.Id
                //            where Order_Details_Id=(select Id from Ticket_Order_Details_1941 where Ticket_Id={Id})";

                string sqlQuery = $@"select po.Id,po.Item_name,po.Quantity as OrderQuantity,po.UM,(select isnull(sum(Quantity),0) from Pipe_delivery_1974 where Ticket_no={Id} and OrderItem_Id=po.Id and Type='Delivery') as TotalDelivered,((select isnull(sum(Quantity),0) from Pipe_delivery_1974 where Ticket_no={Id} and OrderItem_Id=po.Id and Type='Delivery')-(select isnull(sum(Quantity),0) from Pipe_delivery_1974 where Ticket_no={Id} and OrderItem_Id=po.Id and Type='Return')) as Remaining,(select isnull(sum(Quantity),0) from Pipe_delivery_1974 where Ticket_no={Id} and OrderItem_Id=po.Id and Type='Return') as TotalReturned from Pipe_details_1942 po where po.Order_Details_Id=(select Id from Ticket_Order_Details_1941 where Ticket_Id={Id})";

                var result = await sqlFunction.ExecuteSqlQuery(sqlQuery);


                return new AddUpdateDelete() { Status = true, Message = AppMessage.Success, Data = result };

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
