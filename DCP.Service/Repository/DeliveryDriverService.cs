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
using System.Data.SqlTypes;
using DCP.DTO.Invoice;
using DCP.Utility.Resources;

namespace DCP.Service.Repository
{
    public class DeliveryDriverService : IDeliveryDriverService
    {
        private readonly ISqlFunction sqlFunction;
        private readonly IFormAPIRepository formAPIRepository;

        public DeliveryDriverService(ISqlFunction sqlFunction, IFormAPIRepository formAPIRepository)
        {
            this.sqlFunction = sqlFunction;
            this.formAPIRepository = formAPIRepository;
        }

        public async Task<AddUpdateDelete> GetOperatorNotification()
        {
            try
            {
                string sqlQuery = $@"with formdata as (select Ticket.Start_Date,Ticket.Status,Ticket.Id,cont.Contract_Ref,Ticket.Ticket_No, Ticket.created_at as 'Ticket_Date',
                                        Ticket.Site_Contact_person,cont.Site_Name,od.Pipe_return_date,od.Pipe_delivery_date,
										'Delivery' as 'Header',
										od.Rate_by,
										od.Delivery_Status,
										od.Return_Status,
										null as 'DaysAgo',
										(select Transection_type,convert(varchar, Transection_date, 31) as Transection_date,Status from Pipe_transection_log_1975 where Transection_type = 'Delivery' and Ticket_Id=od.Ticket_Id  FOR JSON AUTO ) as  DeliveryStatus
										from Ticket_Order_Details_1941 od
                                          inner join Ticket_Master_1926 Ticket on  od.Ticket_Id=Ticket.Id
                                          inner join Contract_1922 Cont on  Ticket.Contract_No=cont.Id)
, formdata2 as (select Ticket.Start_Date,Ticket.Status,Ticket.Id,cont.Contract_Ref,Ticket.Ticket_No, Ticket.created_at as 'Ticket_Date',
                                        Ticket.Site_Contact_person,cont.Site_Name,od.Pipe_return_date,od.Pipe_delivery_date,
										'Return' as 'Header',
										od.Rate_by,
										od.Delivery_Status,
										od.Return_Status,
										case when (od.Rate_by = 'Day') 
											then
												case when (od.Pipe_return_date <> 'Invalid date' and od.Pipe_return_date <> '') then DATEDIFF(day, convert(date, od.Pipe_return_date), getdate()) else null end 
											else
												case when (od.Pipe_return_date <> 'Invalid date' and od.Pipe_return_date <> '') then DATEDIFF(day, convert(date, DateAdd(month, 1, od.Pipe_delivery_date)), getdate()) else null end 	
										end as 'DaysAgo',
										(select Transection_type,convert(varchar, Transection_date, 31) as Transection_date,Status from Pipe_transection_log_1975 where Transection_type = 'Return' and Ticket_Id=od.Ticket_Id  FOR JSON AUTO ) as  DeliveryStatus
										from Ticket_Order_Details_1941 od
                                        inner join Ticket_Master_1926 Ticket on  od.Ticket_Id=Ticket.Id
                                        inner join Contract_1922 Cont on  Ticket.Contract_No=cont.Id
										  )
										  select * from formdata where Delivery_Status = 'Pending' and Pipe_delivery_date is not null and Pipe_delivery_date <> '' and Pipe_delivery_date <> 'Invalid date'
										  union
										  select * from formdata2 where DaysAgo >= 0 and DaysAgo is not null and Return_Status = 'Pending' order by DaysAgo desc";

                var result = await sqlFunction.ExecuteSqlQuery(sqlQuery);
                if (result.Count() > 0)
                {
                    for (int i = 0; i < result.Count(); i++)
                    {
                        if (result[i]["DeliveryStatus"].ToString() != "")
                        {

                            var DeliveryStatus = System.Text.Json.JsonSerializer.Deserialize<List<DeliveryStatus>>(result[i]["DeliveryStatus"].ToString());
                            result[i]["DeliveryStatus"] = DeliveryStatus;
                        }
                    }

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

        public async Task<AddUpdateDelete> GetTicketDetails(int Id)
        {
            try
            {
                string sqlQuery = $@"select Ticket.Start_Date,Ticket.Status,Ticket.Id,cont.Contract_Ref, td.Delivery_Status, td.Return_Status,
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

        public async Task<AddUpdateDelete> SaveDeliveryItems(OperatorItems items, DateTime date)
        {
            try
            {


                var Query = $@"insert into Pipe_transection_log_1975 (formGroupKey,formID,Current_Status,cycle,MasterFormID,MasterFormRow,formRecordOrder,formRecordStatus,Ticket_Id,Transection_date,Transection_type,Status,created_at,updated_at) 
                                values ('006aa220a053','208539','0','0','0','0','1','0',{items.TicketId},'{date.ToString("yyyy-MM-dd")}','Delivery','Unsigned',Getdate(),Getdate())";



                var Result_Id = await sqlFunction.ExecuteSqlScaller(Query);



                for (int i = 0; i < items.Itemms.Count(); i++)
                {
                    string sqlQuery = "";

                    sqlQuery = $@"insert into Pipe_delivery_1974 (formGroupKey,formID,userID,Current_Status,cycle,MasterFormID,MasterFormRow,formRecordOrder,formRecordStatus,created_at,updated_at,OrderItem_Id,Quantity,Ticket_no,Type,Date,LogId)
                                    values('3a617440b824','208538','30314','0','0','0','0','1','0',GETDATE(),GETDATE(),{items.Itemms[i].ItemId},{items.Itemms[i].Quantity},{items.TicketId},'Delivery','{date.ToString("yyyy-MM-dd")}',{Result_Id})";



                    var result = await sqlFunction.ExecuteSqlQuery(sqlQuery);
                }




                return new AddUpdateDelete() { Status = true, Message = AppMessage.Success };

            }
            catch (Exception ex)
            {

                return new AddUpdateDelete() { Status = false, Message = ex.Message };
            }
        }

        public async Task<AddUpdateDelete> UpdateDeliveryItems(OperatorItemsUpdate items)
        {
            try
            {
                for (int i = 0; i < items.Itemms.Count(); i++)
                {
                    string sqlQuery = $@"update Pipe_delivery_1974 set Quantity = {items.Itemms[i].Quantity} where OrderItem_Id = {items.Itemms[i].ItemId} and LogId = {items.LogId} and Ticket_no = {items.TicketId} and Type = 'Delivery'";

                    var result = await sqlFunction.ExecuteSqlCommandQuery(sqlQuery);
                }

                return new AddUpdateDelete() { Status = true, Message = AppMessage.Success };
            }
            catch (Exception ex)
            {
                return new AddUpdateDelete() { Status = false, Message = ex.Message };
            }
        }

        public async Task<AddUpdateDelete> ClientEndorseAllDelivery(string TicketId)
        {
            try
            {
                //string sqlQuery = $@"select STUFF((SELECT ',' + cast(f.Id as varchar) from Pipe_transection_log_1975 f where Ticket_Id = {TicketId} and Status = 'Unsigned' and Transection_type = 'Delivery' FOR XML PATH('') ) ,1,1,'') as 'LogIds'";

                //var LogData = await sqlFunction.ExecuteSqlQuery(sqlQuery);

                string query = $@"select * from Pipe_transection_log_1975 where Status = 'Unsigned' and Ticket_Id = {TicketId} and Transection_type = 'Delivery'";
                var NonEndorseData = await sqlFunction.ExecuteSqlQuery(query);

                if (NonEndorseData.Count() > 0)
                {
                    return new AddUpdateDelete() { Status = false, Message = Resource.Kindly_endorse_the_pending_deliveries };
                }

                string sqlQuery = $@"update Ticket_Order_Details_1941 set Delivery_Status = 'Completed' where Ticket_Id = {TicketId}";

                var result = await sqlFunction.ExecuteSqlCommandQuery(sqlQuery);

                // Add Pipe Delivery item in Invoice

                List<InvoiceMaster> invoiceList = new List<InvoiceMaster>();

                sqlQuery = $@"declare @Ticket_Id varchar(100) set @Ticket_Id = {TicketId}
										
                                        ; with formdata as (
                                        select
                                        it.Item_Type_EN,

										case when (it.Item_Type_EN = 'Pipe Delivery')
										then
											quote.Item_Day_Rate
										else 
											0
										end as 'Item_Price'

										,it.Id 'ItemDeliveredTypeId'

										,ticket.Contract_No
										, 
										1 as Quantity
										, ord.Pipe_delivery_date
                                        , quote.Item_Description
										, ord.Pipe_return_date
										, quote.Item_Day_Rate
										, quote.Item_Month_Rate
										, quote.Item_number
										, quote.Is_Pump_Machine
										, case when (Is_Pump_Machine = 'Yes') then ord.Need_Pump_Machine else null end as 'Need_Pump_Machine'
										, quote.Id as OrderItem_Id,  ticket.Id as Ticket_no
										, cont.Start_Time
										, cont.End_Time
										
										from Ticket_Master_1926 ticket
										join Ticket_Order_Details_1941 ord on ord.Ticket_Id = ticket.Id
										join Contract_1922 cont on cont.Id = ticket.Contract_No
										join Contract_Quotation_1931 quote on quote.Contract_Id = cont.Id
										join Item_type_master_1956 it on it.Id = quote.Item_type
										where ticket.Id = @Ticket_Id and it.Item_Type_EN in ('Pipe Delivery')
										)
										select f.* from formdata f";

                var result2 = await sqlFunction.ExecuteSqlQuery(sqlQuery);

                for (int i = 0; i < result2.Count; i++)
                {
                    invoiceList.Add(new InvoiceMaster()
                    {
                        Invoice_Item_Price = result2[i]["Item_Price"]?.ToString(),
                        Invoice_Item_Quantity = result2[i]["Quantity"]?.ToString(),
                        Invoice_Item_Type = "Ticket",
                        Item = result2[i]["OrderItem_Id"]?.ToString(),
                        Invoice_Item_Description = Resource.Delivery,
                        Status = "System",
                        Ticket = result2[i]["Ticket_no"]?.ToString()
                    });
                }


                if (invoiceList.Count > 0)
                {
                    List<string> requestList = new List<string>();
                    List<string> formGroupKeyListTemp = new List<string>();

                    invoiceList.ForEach(template =>
                    {
                        requestList.Add(CustomMethods.ConvertDicToNameValuePair(template.ToDictionary()));
                        formGroupKeyListTemp.Add(Guid.NewGuid().ToString());
                    });

                    Form_DataTable request = new Form_DataTable();
                    request.action = (int)FormAction.Save;
                    request.formId = (int)FormSetting.InvoiceMaster;
                    request.formfieldDataListTempList = requestList.ToArray();
                    request.formGroupKeyListTemp = formGroupKeyListTemp.ToArray();
                    var formResult = (await formAPIRepository.BulkGeneratedFormData(request)).Data;
                }

                //      if (!string.IsNullOrEmpty(LogData[0]["LogIds"]?.ToString()))
                //      {
                //          string logIds = LogData[0]["LogIds"]?.ToString();
                //          List<InvoiceMaster> invoiceList = new List<InvoiceMaster>();

                //          sqlQuery = $@"select 
                //   case when (it.Item_Type_EN = 'Pipe Rental')
                //		    then
                //			    case when ord.Rate_by_2 = 'Month' 
                //			    then 
                //				    pipe.Month_rate
                //			    else 
                //				    case when (ord.Pipe_delivery_date <> 'Invalid date' and ord.Pipe_delivery_date is not null and ord.Pipe_return_date <> 'Invalid date' and ord.Pipe_return_date is not null)
                //				    then 
                //					    pipe.Day_rate * (select datediff(Day, ord.Pipe_delivery_date, ord.Pipe_return_date))
                //				    else
                //					    0
                //				    end
                //			    end
                //		    else
                //			    0
                //		    end
                //                              as 'Item_Price'
                //, it.Id 'ItemDeliveredTypeId'
                //                              , it.Item_Type_EN
                //, ticket.Contract_No
                //, ord.Pipe_delivery_date
                //, ord.Pipe_return_date
                //, f.OrderItem_Id, f.Ticket_no, f.Quantity from Pipe_delivery_1974 f
                //join Ticket_Master_1926 ticket on ticket.Id = f.Ticket_no
                //                              join Ticket_Order_Details_1941 ord on ord.Ticket_Id = f.Ticket_no
                //join Pipe_details_1942 pipe on pipe.Id = f.OrderItem_Id
                //join (select * from Item_type_master_1956 where Item_Type_EN = 'Pipe Rental') it on it.Id = pipe.Item_category
                //join Contract_1922 cont on cont.Id = ticket.Contract_No
                //                              where LogId in ({logIds})";

                //          var result2 = await sqlFunction.ExecuteSqlQuery(sqlQuery);

                //          for (int i = 0; i < result2.Count; i++)
                //          {
                //              invoiceList.Add(new InvoiceMaster()
                //              {
                //                  Invoice_Item_Price = result2[i]["Item_Price"]?.ToString(),
                //                  Invoice_Item_Quantity = result2[i]["Quantity"]?.ToString(),
                //                  Invoice_Item_Type = "Ticket",
                //                  Item = result2[i]["OrderItem_Id"]?.ToString(),
                //                  Status = "System",
                //                  Ticket = result2[i]["Ticket_no"]?.ToString()
                //              });
                //          }

                //          if (invoiceList.Count > 0)
                //          {
                //              List<string> requestList = new List<string>();
                //              List<string> formGroupKeyListTemp = new List<string>();

                //              invoiceList.ForEach(template =>
                //              {
                //                  requestList.Add(CustomMethods.ConvertDicToNameValuePair(template.ToDictionary()));
                //                  formGroupKeyListTemp.Add(Guid.NewGuid().ToString());
                //              });

                //              Form_DataTable request = new Form_DataTable();
                //              request.action = (int)FormAction.Save;
                //              request.formId = (int)FormSetting.InvoiceMaster;
                //              request.formfieldDataListTempList = requestList.ToArray();
                //              request.formGroupKeyListTemp = formGroupKeyListTemp.ToArray();
                //              var formResult = (await formAPIRepository.BulkGeneratedFormData(request)).Data;
                //          }

                //      }

                return new AddUpdateDelete() { Status = true, Message = AppMessage.Success };
            }
            catch (Exception ex)
            {
                return new AddUpdateDelete() { Status = false, Message = ex.Message };
            }
        }

        public async Task<AddUpdateDelete> ClientEndorseAllReturn(string TicketId)
        {
            try
            {
                //string sqlQuery = $@"select STUFF((SELECT ',' + cast(f.Id as varchar) from Pipe_transection_log_1975 f where Ticket_Id = {TicketId} and Status = 'Unsigned' and Transection_type = 'Return' FOR XML PATH('') ) ,1,1,'') as 'LogIds'";

                //var LogData = await sqlFunction.ExecuteSqlQuery(sqlQuery);

                string query = $@"select * from Pipe_transection_log_1975 where Status = 'Unsigned' and Ticket_Id = {TicketId} and Transection_type = 'Return'";
                var NonEndorseData = await sqlFunction.ExecuteSqlQuery(query);

                if (NonEndorseData.Count() > 0)
                {
                    return new AddUpdateDelete() { Status = false, Message = Resource.kindly_endorse_the_pending_returns };
                }

                string sqlQuery = $@"update Ticket_Order_Details_1941 set Return_Status = 'Completed' where Ticket_Id = {TicketId}
                                     update Pipe_transection_log_1975 set Status = 'Signed', System_Status = 'System' where Status = 'Unsigned' and Ticket_Id = {TicketId} and Transection_type = 'Return'";

                var result = await sqlFunction.ExecuteSqlCommandQuery(sqlQuery);

                // Add Pipe Delivery item in Invoice
                List<InvoiceMaster> invoiceList = new List<InvoiceMaster>();

                sqlQuery = $@"declare @Ticket_Id varchar(100) set @Ticket_Id = {TicketId}
										
                                        ; with formdata as (
                                        select
                                        it.Item_Type_EN,

										case when (it.Item_Type_EN = 'Pipe Delivery')
										then
											quote.Item_Day_Rate
										else 
											0
										end as 'Item_Price'

										,it.Id 'ItemDeliveredTypeId'

										,ticket.Contract_No
										, 
										1 as Quantity
										, ord.Pipe_delivery_date
                                        , quote.Item_Description
										, ord.Pipe_return_date
										, quote.Item_Day_Rate
										, quote.Item_Month_Rate
										, quote.Item_number
										, quote.Is_Pump_Machine
										, case when (Is_Pump_Machine = 'Yes') then ord.Need_Pump_Machine else null end as 'Need_Pump_Machine'
										, quote.Id as OrderItem_Id,  ticket.Id as Ticket_no
										, cont.Start_Time
										, cont.End_Time
										
										from Ticket_Master_1926 ticket
										join Ticket_Order_Details_1941 ord on ord.Ticket_Id = ticket.Id
										join Contract_1922 cont on cont.Id = ticket.Contract_No
										join Contract_Quotation_1931 quote on quote.Contract_Id = cont.Id
										join Item_type_master_1956 it on it.Id = quote.Item_type
										where ticket.Id = @Ticket_Id and it.Item_Type_EN in ('Pipe Delivery')
										)
										select f.* from formdata f";

                var result2 = await sqlFunction.ExecuteSqlQuery(sqlQuery);

                for (int i = 0; i < result2.Count; i++)
                {
                    invoiceList.Add(new InvoiceMaster()
                    {
                        Invoice_Item_Price = result2[0]["Item_Price"]?.ToString(),
                        Invoice_Item_Quantity = result2[0]["Quantity"]?.ToString(),
                        Invoice_Item_Type = "Ticket",
                        Item = result2[0]["OrderItem_Id"]?.ToString(),
                        Invoice_Item_Description = Resource.Return,
                        Status = "System",
                        Ticket = result2[0]["Ticket_no"]?.ToString()
                    });
                }

                if (invoiceList.Count > 0)
                {
                    List<string> requestList = new List<string>();
                    List<string> formGroupKeyListTemp = new List<string>();

                    invoiceList.ForEach(template =>
                    {
                        requestList.Add(CustomMethods.ConvertDicToNameValuePair(template.ToDictionary()));
                        formGroupKeyListTemp.Add(Guid.NewGuid().ToString());
                    });

                    Form_DataTable request = new Form_DataTable();
                    request.action = (int)FormAction.Save;
                    request.formId = (int)FormSetting.InvoiceMaster;
                    request.formfieldDataListTempList = requestList.ToArray();
                    request.formGroupKeyListTemp = formGroupKeyListTemp.ToArray();
                    var formResult = (await formAPIRepository.BulkGeneratedFormData(request)).Data;
                }

                return new AddUpdateDelete() { Status = true, Message = AppMessage.Success };
            }
            catch (Exception ex)
            {
                return new AddUpdateDelete() { Status = false, Message = ex.Message };
            }
        }

        public async Task<AddUpdateDelete> UpdateReturnItems(ReturnItemsUpdate items)
        {
            try
            {
                for (int i = 0; i < items.Itemms.Count(); i++)
                {
                    string sqlQuery = $@"update Pipe_delivery_1974 set Quantity = {items.Itemms[i].Quantity} where OrderItem_Id = {items.Itemms[i].ItemId} and LogId = {items.LogId} and Ticket_no = {items.TicketId} and Type = 'Return'";

                    var result = await sqlFunction.ExecuteSqlCommandQuery(sqlQuery);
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
                var Query = $@"insert into Pipe_transection_log_1975 (formGroupKey,formID,Current_Status,cycle,MasterFormID,MasterFormRow,formRecordOrder,formRecordStatus,Ticket_Id,Transection_date,Transection_type,Status,created_at,updated_at) 
                                values ('006aa220a053','208539','0','0','0','0','1','0',{items.TicketId},'{date.ToString("yyyy-MM-dd")}','Return','Unsigned',Getdate(),Getdate())";



                var Result_Id = await sqlFunction.ExecuteSqlScaller(Query);




                for (int i = 0; i < items.Itemms.Count(); i++)
                {
                    string sqlQuery = "";

                    sqlQuery = $@"insert into Pipe_delivery_1974 (formGroupKey,formID,userID,Current_Status,cycle,MasterFormID,MasterFormRow,formRecordOrder,formRecordStatus,created_at,updated_at,OrderItem_Id,Quantity,Ticket_no,Type,Date,LogId)
                                    values('3a617440b824','208538','30314','0','0','0','0','1','0',GETDATE(),GETDATE(),{items.Itemms[i].ItemId},{items.Itemms[i].Quantity},{items.TicketId},'Return','{date.ToString("yyyy-MM-dd")}',{Result_Id})";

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
                string sqlQuery = $@"select po.Id,po.Item_name,po.Quantity as OrderQuantity,po.UM,(select isnull(sum(Quantity),0) from Pipe_delivery_1974 where Ticket_no={Id} and OrderItem_Id=po.Id and Type='Delivery') as Totaldelivery ,(po.Quantity-(select isnull(sum(Quantity),0) from Pipe_delivery_1974 where Ticket_no={Id} and OrderItem_Id=po.Id and Type='Delivery')) as Remaining from Pipe_details_1942 po where po.Order_Details_Id=(select Id from Ticket_Order_Details_1941 where Ticket_Id={Id})";

                var result = await sqlFunction.ExecuteSqlQuery(sqlQuery);


                return new AddUpdateDelete() { Status = true, Message = AppMessage.Success, Data = result };

            }
            catch (Exception ex)
            {

                return new AddUpdateDelete() { Status = false, Message = ex.Message };
            }
        }


        public async Task<AddUpdateDelete> GetdeliveryItemsByLogId(int LogId, int TicketId)
        {
            try
            {
                string sqlQuery = $@"select po.Id,po.Item_name,po.Quantity as OrderQuantity,po.UM,
                    (select isnull(sum(Quantity),0) from Pipe_delivery_1974 where Ticket_no={TicketId} and LogId={LogId} and OrderItem_Id=po.Id and Type='Delivery') as QuantityThisRound ,
                    (po.Quantity-(select isnull(sum(Quantity),0) from Pipe_delivery_1974 where Ticket_no={TicketId} and OrderItem_Id=po.Id and LogId <> {LogId} and Type='Delivery')) as Remaining,
                    (select isnull(sum(Quantity),0) from Pipe_delivery_1974 where Ticket_no={TicketId} and LogId < {LogId} and OrderItem_Id=po.Id and Type='Delivery') as QuantityDelivered
                    from Pipe_details_1942 po where po.Order_Details_Id=(select Id from Ticket_Order_Details_1941 where Ticket_Id={TicketId})";

                var result = await sqlFunction.ExecuteSqlQuery(sqlQuery);


                return new AddUpdateDelete() { Status = true, Message = AppMessage.Success, Data = result };

            }
            catch (Exception ex)
            {

                return new AddUpdateDelete() { Status = false, Message = ex.Message };
            }
        }



        public async Task<AddUpdateDelete> SaveClienEndorse(DeliveryReturnEndorse data)
        {
            try
            {

                string Quer = $@"select Text_password, Password_Option from Contract_1922 where Id=(Select Contract_No from Ticket_Master_1926 where Id={data.TicketId} )";


                var Pass = (await sqlFunction.ExecuteSqlQuery(Quer)).FirstOrDefault();

                var password = Pass["Text_password"].ToString();

                if (password == data.Password || string.IsNullOrEmpty(password) || Pass["Password_Option"]?.ToString() == "No")
                {
                    string sqlQuery = $@"update Pipe_transection_log_1975 set Client_endorse_remark='{data.Client_endorse_remark}',signature_1691673831898='{data.Signature}', status='Signed' where Id={data.LogId}";

                    var result = await sqlFunction.ExecuteSqlQuery(sqlQuery);

                    sqlQuery = $@"select * from Pipe_transection_log_1975 where Id={data.LogId}";

                    result = await sqlFunction.ExecuteSqlQuery(sqlQuery);

                    //          if (result.Count > 0)
                    //          {
                    //              if (result[0]["Transection_type"]?.ToString() == "Delivery")
                    //              {
                    //                  // Add Items to Invoice Master

                    //                  List<InvoiceMaster> invoiceList = new List<InvoiceMaster>();

                    //                  sqlQuery = $@"select 
                    //   case when (it.Item_Type_EN = 'Pipe Rental')
                    //		    then
                    //			    case when ord.Rate_by_2 = 'Month' 
                    //			    then 
                    //				    pipe.Month_rate
                    //			    else 
                    //				    case when (ord.Pipe_delivery_date <> 'Invalid date' and ord.Pipe_delivery_date is not null and ord.Pipe_return_date <> 'Invalid date' and ord.Pipe_return_date is not null)
                    //				    then 
                    //					    pipe.Day_rate * (select datediff(Day, ord.Pipe_delivery_date, ord.Pipe_return_date))
                    //				    else
                    //					    0
                    //				    end
                    //			    end
                    //		    else
                    //			    0
                    //		    end
                    //                              as 'Item_Price'
                    //,it.Id 'ItemDeliveredTypeId'
                    //                              , it.Item_Type_EN,
                    //ticket.Contract_No
                    //,ord.Pipe_delivery_date
                    //,ord.Pipe_return_date
                    //,f.OrderItem_Id, f.Ticket_no, f.Quantity from Pipe_delivery_1974 f
                    //join Ticket_Master_1926 ticket on ticket.Id = f.Ticket_no
                    //                              join Ticket_Order_Details_1941 ord on ord.Ticket_Id = f.Ticket_no
                    //join Pipe_details_1942 pipe on pipe.Id = f.OrderItem_Id
                    //join (select * from Item_type_master_1956 where Item_Type_EN = 'Pipe Rental') it on it.Id = pipe.Item_category
                    //join Contract_1922 cont on cont.Id = ticket.Contract_No
                    //                              where LogId = {data.LogId}";

                    //                  var result2 = await sqlFunction.ExecuteSqlQuery(sqlQuery);

                    //                  for (int i = 0; i < result2.Count; i++)
                    //                  {
                    //                      invoiceList.Add(new InvoiceMaster()
                    //                      {
                    //                          Invoice_Item_Price = result2[i]["Item_Price"]?.ToString(),
                    //                          Invoice_Item_Quantity = result2[i]["Quantity"]?.ToString(),
                    //                          Invoice_Item_Type = "Ticket",
                    //                          Item = result2[i]["OrderItem_Id"]?.ToString(),
                    //                          Status = "System",
                    //                          Ticket = result2[i]["Ticket_no"]?.ToString()
                    //                      });
                    //                  }

                    //                  if (invoiceList.Count > 0)
                    //                  {
                    //                      List<string> requestList = new List<string>();
                    //                      List<string> formGroupKeyListTemp = new List<string>();

                    //                      invoiceList.ForEach(template =>
                    //                      {
                    //                          requestList.Add(CustomMethods.ConvertDicToNameValuePair(template.ToDictionary()));
                    //                          formGroupKeyListTemp.Add(Guid.NewGuid().ToString());
                    //                      });

                    //                      Form_DataTable request = new Form_DataTable();
                    //                      request.action = (int)FormAction.Save;
                    //                      request.formId = (int)FormSetting.InvoiceMaster;
                    //                      request.formfieldDataListTempList = requestList.ToArray();
                    //                      request.formGroupKeyListTemp = formGroupKeyListTemp.ToArray();
                    //                      var formResult = (await formAPIRepository.BulkGeneratedFormData(request)).Data;
                    //                  }
                    //              }
                    //          }

                    return new AddUpdateDelete() { Status = true, Message = AppMessage.Success };
                }
                else
                {
                    return new AddUpdateDelete() { Status = false, Message = Resource.Password_did_not_matched };
                }
            }
            catch (Exception ex)
            {

                return new AddUpdateDelete() { Status = false, Message = ex.Message };
            }
        }

        public async Task<AddUpdateDelete> GetReturnedItemsByLogId(int LogId, int TicketId)
        {
            try
            {
                string sqlQuery = $@"select po.Id,po.Item_name,po.Quantity as OrderQuantity,po.UM,
                (select isnull(sum(Quantity),0) from Pipe_delivery_1974 where Ticket_no={TicketId} and OrderItem_Id=po.Id and Type='Delivery') as Totaldelivery ,
                (select isnull(sum(Quantity),0) from Pipe_delivery_1974 where Ticket_no={TicketId} and LogId={LogId} and OrderItem_Id=po.Id and Type='Return') as QuantityThisRound ,
                (select isnull(sum(Quantity),0) from Pipe_delivery_1974 where Ticket_no={TicketId} and LogId < {LogId} and OrderItem_Id=po.Id and Type='Return') as QuantityReturned,
                ((select isnull(sum(Quantity),0) from Pipe_delivery_1974 where Ticket_no={TicketId} and OrderItem_Id=po.Id and Type='Delivery')-(select isnull(sum(Quantity),0) from Pipe_delivery_1974 where Ticket_no={TicketId} and OrderItem_Id=po.Id and Type='Return')) as Remaining
                from Pipe_details_1942 po where po.Order_Details_Id=(select Id from Ticket_Order_Details_1941 where Ticket_Id={TicketId})";

                var result = await sqlFunction.ExecuteSqlQuery(sqlQuery);


                return new AddUpdateDelete() { Status = true, Message = AppMessage.Success, Data = result };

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

                string sqlQuery = $@"select po.Id,po.Item_name,po.Quantity as OrderQuantity,po.UM,(select isnull(sum(Quantity),0) from Pipe_delivery_1974 where Ticket_no={Id} and OrderItem_Id=po.Id and Type='Delivery') as TotalDelivered,((select isnull(sum(Quantity),0) from Pipe_delivery_1974 where Ticket_no={Id} and OrderItem_Id=po.Id and Type='Delivery')-(select isnull(sum(Quantity),0) from Pipe_delivery_1974 where Ticket_no={Id} and OrderItem_Id=po.Id and Type='Return')) as Remaining,(select isnull(sum(Quantity),0) from Pipe_delivery_1974 where Ticket_no={Id} and OrderItem_Id=po.Id and Type='Return') as TotalReturned from Pipe_details_1942 po where po.Order_Details_Id=(select Id from Ticket_Order_Details_1941 where Ticket_Id={Id})";

                var result = await sqlFunction.ExecuteSqlQuery(sqlQuery);


                return new AddUpdateDelete() { Status = true, Message = AppMessage.Success, Data = result };

            }
            catch (Exception ex)
            {

                return new AddUpdateDelete() { Status = false, Message = ex.Message };
            }
        }

        public async Task<AddUpdateDelete> GetClientEndorseListForDelivery(int Id)
        {
            try
            {

                string sqlQuery = $@"select Id,convert(varchar, Transection_date, 23) as Transection_date,Transection_type,Status,Ticket_Id from Pipe_transection_log_1975  where Ticket_Id ={Id} and Transection_type='Delivery' ";

                var result = await sqlFunction.ExecuteSqlQuery(sqlQuery);


                return new AddUpdateDelete() { Status = true, Message = AppMessage.Success, Data = result };

            }
            catch (Exception ex)
            {

                return new AddUpdateDelete() { Status = false, Message = ex.Message };
            }
        }

        public async Task<AddUpdateDelete> GetPipeDeliveryClientEndorseLog(int Id)
        {
            try
            {

                string sqlQuery = $@"select Id,convert(varchar, Transection_date, 23) as Transection_date,Transection_type,Status,Ticket_Id from Pipe_transection_log_1975  where Ticket_Id ={Id} and Transection_type='Delivery' ";

                var result = await sqlFunction.ExecuteSqlQuery(sqlQuery);


                return new AddUpdateDelete() { Status = true, Message = AppMessage.Success, Data = result };

            }
            catch (Exception ex)
            {

                return new AddUpdateDelete() { Status = false, Message = ex.Message };
            }
        }

        public async Task<AddUpdateDelete> GetPipeReturnClientEndorseLog(int Id)
        {
            try
            {

                string sqlQuery = $@"select Id,convert(varchar, Transection_date, 23) as Transection_date,Transection_type,Status,Ticket_Id from Pipe_transection_log_1975  where Ticket_Id ={Id} and Transection_type='Return' ";

                var result = await sqlFunction.ExecuteSqlQuery(sqlQuery);


                return new AddUpdateDelete() { Status = true, Message = AppMessage.Success, Data = result };

            }
            catch (Exception ex)
            {

                return new AddUpdateDelete() { Status = false, Message = ex.Message };
            }
        }

        public async Task<AddUpdateDelete> GetClientEndorseListForReturn(int Id)
        {
            try
            {

                string sqlQuery = $@"select Id,convert(varchar, Transection_date, 23) as Transection_date,Transection_type,Status,Ticket_Id from Pipe_transection_log_1975  where Ticket_Id ={Id} and Transection_type='Return'";

                var result = await sqlFunction.ExecuteSqlQuery(sqlQuery);


                return new AddUpdateDelete() { Status = true, Message = AppMessage.Success, Data = result };

            }
            catch (Exception ex)
            {

                return new AddUpdateDelete() { Status = false, Message = ex.Message };
            }
        }

        public async Task<AddUpdateDelete> GetClientEndorseDetails(int Id)
        {
            try
            {

                string sqlQuery = $@"select Id,convert(varchar, Transection_date, 23) as Transection_date,Transection_type,Status,Ticket_Id, signature_1691673831898 from Pipe_transection_log_1975  where Id={Id}";

                var result = await sqlFunction.ExecuteSqlQuery(sqlQuery);


                return new AddUpdateDelete() { Status = true, Message = AppMessage.Success, Data = result };

            }
            catch (Exception ex)
            {

                return new AddUpdateDelete() { Status = false, Message = ex.Message };
            }
        }

        public async Task<IDictionary<string, object>> GetEndorseFormDetails(int Id)
        {
            string sqlString = $@"select *from Client_Endorse_1965 where Ticket_Id={Id}";

            var ClientEndorse = (await sqlFunction.ExecuteSqlQuery(sqlString)).FirstOrDefault();


            return new { ClientEndorse }.ToDictionary();
        }
    }
}
