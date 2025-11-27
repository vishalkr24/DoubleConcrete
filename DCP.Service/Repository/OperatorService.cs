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
using DCP.DTO.DeliveryDriver;
using DCP.DTO.Operator;
using DCP.DTO.Invoice;
using DCP.Utility.Resources;
using System.Configuration;
using System.IO;

namespace DCP.Service.Repository
{
    public class OperatorService : IOperatorService
    {
        private readonly ISqlFunction sqlFunction;
        private readonly IFormAPIRepository formAPIRepository;
        private dynamic time;

        public OperatorService(ISqlFunction sqlFunction, IFormAPIRepository formAPIRepository)
        {
            this.sqlFunction = sqlFunction;
            this.formAPIRepository = formAPIRepository;
        }


        public async Task<AddUpdateDelete> SaveOperatorData(OperatorData data, int userId)
        {
            try
            {

                string sqlString = $@"select * from Operator_1943 where Ticket_Id = {data.Ticket_Id}";

                var operatorDetails = (await sqlFunction.ExecuteSqlQuery(sqlString)).FirstOrDefault();

                if (operatorDetails == null)
                {
                    Form_DataTable dataTable = new Form_DataTable();
                    dataTable.action = (int)FormAction.Save;
                    dataTable.formId = (int)FormSetting.Operator;
                    dataTable.formfieldDataListTemp = CustomMethods.ConvertDicToNameValuePair(data.ToDictionary());
                    dataTable.formGroupKey = Guid.NewGuid().ToString();

                    var formResult = (await formAPIRepository.GeneratedFormData(dataTable)).Data;
                }

                //string sqlQuery = $@"update Operator_1943 set Stone_quantity = '{data.Stone_quantity}', Part_time_remarks = '{data.Part_time_remarks}' where Ticket_Id = '{data.Ticket_Id}'
                //                    update Ticket_Master_1926 set Operation_Start_Time = '{data.Part_time_start}', Operation_End_Time = '{data.Part_time_end}' where Id = '{data.Ticket_Id}'";

                string sqlQuery = $@"update Operator_1943 set Part_time_remarks = '{data.Part_time_remarks}' where Ticket_Id = '{data.Ticket_Id}'
                                    update Ticket_Master_1926 set Operation_Start_Time = '{data.Part_time_start}', Operation_End_Time = '{data.Part_time_end}' where Id = '{data.Ticket_Id}'";
                var result = await sqlFunction.ExecuteSqlCommandQuery(sqlQuery);
                return new AddUpdateDelete() { Status = true, Message = AppMessage.Success, Data = AppMessage.Success };


            }
            catch (Exception ex)
            {

                return new AddUpdateDelete() { Status = false, Message = ex.Message };
            }
        }

        public async Task<AddUpdateDelete> SaveClaimForm(List<OperatorClaimForm> model)
        {
            try
            {

                List<string> requestList = new List<string>();
                List<string> formGroupKeyListTemp = new List<string>();


                foreach (var template in model)
                {
                    if (string.IsNullOrEmpty(template.Id) || template.Id == "null")
                    {
                        template.Updated_User_Id = null;
                        requestList.Add(CustomMethods.ConvertDicToNameValuePair(template.ToDictionary()));
                        formGroupKeyListTemp.Add(Guid.NewGuid().ToString());
                    }
                };

                if (requestList.Count > 0)
                {
                    Form_DataTable request = new Form_DataTable();
                    request.action = (int)FormAction.Save;
                    request.formId = (int)FormSetting.ClaimForm;
                    request.formfieldDataListTempList = requestList.ToArray();
                    request.formGroupKeyListTemp = formGroupKeyListTemp.ToArray();
                    var formResult = (await formAPIRepository.BulkGeneratedFormData(request)).Data;

                }

                string sqlQuery = $@"";

                foreach (var template in model)
                {
                    string updateFile = (!string.IsNullOrEmpty(template.Amount_recipt)) ? ", Amount_recipt = '" + template.Amount_recipt + "'" : "";
                    if (!(string.IsNullOrEmpty(template.Id) || template.Id == "null"))
                    {
                        sqlQuery += $@"update Claim_form_1952 set Claim_status = 'Pending', Start_point = N'{template.Start_point}', End_point = N'{template.End_point}', Amount = '{template.Amount}'{updateFile}, Updated_User_Id = '{template.Updated_User_Id}' where Claim_status in ('Pending','Rejected') and Id = {template.Id}";
                    }
                };

                if (!string.IsNullOrEmpty(sqlQuery))
                {
                    var result = await sqlFunction.ExecuteSqlCommandQuery(sqlQuery);
                }

                return new AddUpdateDelete() { Status = true, Message = AppMessage.Success };

            }
            catch (Exception ex)
            {

                return new AddUpdateDelete() { Status = false, Message = ex.Message };
            }
        }

        public async Task<IDictionary<string, object>> GetTicketOtherFormDetails(int id)
        {
            string sqlString = $@"select *from Ticket_Order_Details_1941 where Ticket_Id={id}";

            var orderDetails = (await sqlFunction.ExecuteSqlQuery(sqlString)).FirstOrDefault();

            sqlString = $@"select usr.English_Name 'OperatorName', usr.Mobile_No 'OperatorPhone'
                            , tckt.Start_Time 'TimeStart', tckt.End_Time 'TimeEnd'
                            , tckt.Operation_Start_Time 'OperationStart', tckt.Operation_End_Time 'OperationEnd'
                            , f.Number_of_part_time 'NumberOfPartTime', ce.Stone_Quantity 'StoneQuantity'

                            ,STUFF((SELECT ', ' + R.English_Name + '(' + district.District_name + ', tel:' + R.Mobile_No + ')' FROM UsersMaster_1938 AS R join District_Master_1966 district on district.Id = R.Address_District WHERE R.Id in (SELECT CAST(Item AS INTEGER)
                             FROM dbo.SplitString(f.Part_time_pipe_fixer_name, ',')) FOR XML PATH('') ) ,1,1,'') 'PartTimeFixerName'
                            , STUFF((SELECT ', ' + prt.Part_time_remarks FROM Ticket_part_time_1944 AS prt FOR XML PATH('') ) ,1,1,'') 'PartTimeRemarks'

                            from Ticket_Order_Details_1941 f
                            join UsersMaster_1938 usr on usr.Id = f.Operator_Name
                            join Ticket_Master_1926 tckt on tckt.Id = f.Ticket_Id
                            left join Operator_1943 opr on opr.Ticket_Id = f.Ticket_Id
                            left join Client_Endorse_1965 ce on ce.Ticket_Id = f.Ticket_Id
                            where f.Ticket_Id = {id}";

            var operatorDetails = (await sqlFunction.ExecuteSqlQuery(sqlString)).FirstOrDefault();

            if (operatorDetails != null)
            {
                sqlString = $@"select R.English_Name + '(' + district.District_name + ', tel:' + R.Mobile_No + ')' as 'Data' FROM UsersMaster_1938 AS R join District_Master_1966 district on district.Id = R.Address_District WHERE R.Id in (SELECT CAST(Item AS INTEGER)
                             FROM dbo.SplitString((select Part_time_pipe_fixer_name from Ticket_Order_Details_1941 where Ticket_Id = {id}), ','))";

                var operatorPartTimeDetails = (await sqlFunction.ExecuteSqlQuery(sqlString)).ToList();
                List<string> partTimeName = new List<string>();
                operatorPartTimeDetails.ForEach(x => partTimeName.Add(x["Data"]?.ToString()));
                operatorDetails.Add("PartTimeFixerNameList", partTimeName);
            }




            sqlString = $@"select * from Operator_1943 where Ticket_Id={id}";

            var operatorFormDetails = (await sqlFunction.ExecuteSqlQuery(sqlString)).FirstOrDefault();





            sqlString = $@"select f.*, ce.Stone_Quantity from [Ticket_Operator_Report_1947] f left join Client_Endorse_1965 ce on ce.Ticket_Id = f.Ticket_Id where f.Ticket_Id={id}";

            var ticketOperatorReportDetails = (await sqlFunction.ExecuteSqlQuery(sqlString)).FirstOrDefault();


            sqlString = $@"select f.formGroupKey, f.formID, f.Id, f.Longitude, f.Latitude, f.Trailer_Start_Point 'TrailerStartPoint', f.Trailer_End_Point 'TrailerEndPoint', f.Trailer_Park_Address 'TrailerParkAddress', f.Status 'Status', trail.Trailer_Name 'Trailer', um.Mobile_No 'DriverPhone', ord.Trailer_remark 'TrailerRemarks'
                            from [Trailer_Master_1948] f
                            join Ticket_Order_Details_1941 ord on ord.Ticket_Id = f.Ticket_Id
                            join UsersMaster_1938 um on um.Id = ord.Trailer_driver
							left join Trailer_1967 trail on trail.Id = ord.Trailer_Id
                            where f.Ticket_Id = {id}";

            var trailerMasterDetails = (await sqlFunction.ExecuteSqlQuery(sqlString)).FirstOrDefault();


            sqlString = $@"select 
                            (select English_Name from UsersMaster_1938 where Id = f.Created_User_Id) 'row_num',
                            f.*
                            ,usr.English_Name 'OperatorName', usr.Mobile_No 'OperatorPhone'
                            ,STUFF((SELECT ', ' + R.English_Name + '(' + district.District_name + ', tel:' + R.Mobile_No + ')' FROM UsersMaster_1938 AS R join District_Master_1966 district on district.Id = R.Address_District WHERE R.Id in (SELECT CAST(Item AS INTEGER)
                             FROM dbo.SplitString(ord.Part_time_pipe_fixer_name, ',')) FOR XML PATH('') ) ,1,1,'') 'PartTimeFixerName'

                            from Ticket_part_time_1944 f
                            join Ticket_Master_1926 tckt on tckt.Id = f.Ticket_Id
                            join Ticket_Order_Details_1941 ord on ord.Ticket_Id = f.Ticket_Id
                            join UsersMaster_1938 usr on usr.Id = ord.Operator_Name
                            where tckt.Id = {id} order by f.created_at desc";

            var partTimeMasterDetails = (await sqlFunction.ExecuteSqlQuery(sqlString)).ToList();


            sqlString = $@"select f.*, ce.Stone_Quantity from [Ticket_Operator_Report_1947] f left join Client_Endorse_1965 ce on ce.Ticket_Id = f.Ticket_Id where f.Ticket_Id={id}";

            var operatorReportDetails = (await sqlFunction.ExecuteSqlQuery(sqlString)).FirstOrDefault();


            sqlString = $@"select *from [Ticket_Master_1926] where Id={id}";

            var ticketMasterDetails = (await sqlFunction.ExecuteSqlQuery(sqlString)).FirstOrDefault();


            sqlString = $@"select po.Id,po.Item_name,po.Quantity as OrderQuantity,po.UM,(select isnull(sum(Quantity),0) from Pipe_delivery_1974 where Ticket_no={id} and OrderItem_Id=po.Id and Type='Delivery') as Totaldelivery ,(po.Quantity-(select isnull(sum(Quantity),0) from Pipe_delivery_1974 where Ticket_no={id} and OrderItem_Id=po.Id and Type='Delivery')) as Remaining from Pipe_details_1942 po where po.Order_Details_Id=(select Id from Ticket_Order_Details_1941 where Ticket_Id={id})";

            var deliveryMasterDetails = (await sqlFunction.ExecuteSqlQuery(sqlString)).ToList();


            sqlString = $@"select po.Id,po.Item_name,po.Quantity as OrderQuantity,po.UM,(select isnull(sum(Quantity),0) from Pipe_delivery_1974 where Ticket_no={id} and OrderItem_Id=po.Id and Type='Delivery') as TotalDelivered,((select isnull(sum(Quantity),0) from Pipe_delivery_1974 where Ticket_no={id} and OrderItem_Id=po.Id and Type='Delivery')-(select isnull(sum(Quantity),0) from Pipe_delivery_1974 where Ticket_no={id} and OrderItem_Id=po.Id and Type='Return')) as Remaining,(select isnull(sum(Quantity),0) from Pipe_delivery_1974 where Ticket_no={id} and OrderItem_Id=po.Id and Type='Return') as TotalReturned from Pipe_details_1942 po where po.Order_Details_Id=(select Id from Ticket_Order_Details_1941 where Ticket_Id={id})";

            var returnMasterDetails = (await sqlFunction.ExecuteSqlQuery(sqlString)).ToList();


            sqlString = $@"select f.*, user_m.English_Name from [Claim_form_1952] f left join UsersMaster_1938 user_m on user_m.User_Name = f.Created_User_Id where Ticket_Id={id}";

            var claimFormMasterDetails = (await sqlFunction.ExecuteSqlQuery(sqlString)).FirstOrDefault();


            sqlString = $@"select *from [Ticket_Remarks_Master_1945] where Ticket_Id={id}";

            var ticketRemarksMasterDetails = (await sqlFunction.ExecuteSqlQuery(sqlString)).ToList();


            sqlString = $@"select f.*, user_m.English_Name from [Ticket_Photo_Master_1946] f
                            left join UsersMaster_1938 user_m on user_m.User_Name = f.Created_User_Id
                            where Ticket_Id={id}
                            order by f.created_at desc";

            var ticketPhotoMasterDetails = (await sqlFunction.ExecuteSqlQuery(sqlString)).ToList();


            sqlString = $@"select case when (f.Gais_refill_date is null) then 'N/A' else f.Gais_refill_date end as 'GasRefillDate', convert(varchar, tor.Request_date, 23) as 'GasRequestDate', f.Oil_Quantity 'OilQuantity', f.Oil_car_number 'OilCarNumber', f.Meter_reading 'MeterReading', case when (f.Status is null) then 'In request' else f.Status end as 'Status' 
                            from Ticket_Operator_Report_1947 tor
                            left join [Ticket_Gas_refill_1953] f on tor.Ticket_Id = f.Ticket_Id
                            where tor.Ticket_Id={id}
                            order by f.created_at desc";

            var gasRefillFormMasterDetails = (await sqlFunction.ExecuteSqlQuery(sqlString)).FirstOrDefault();


            sqlString = $@"select convert(varchar, tor.Request_date, 23) as 'Report_Date', case when (f.Status is null) then 'In request' else f.Status end as 'Status'
                            from Ticket_Operator_Report_1947 tor
                            left join [Ticket_repair_1954] f on tor.Ticket_Id = f.Ticket_Id
                            where tor.Ticket_Id={id}
                            order by f.created_at desc";

            var repairFormMasterDetails = (await sqlFunction.ExecuteSqlQuery(sqlString)).FirstOrDefault();

            sqlString = $@"select * from Client_Endorse_1965 where Ticket_Id = {id}";

            var clientEndorseDetails = (await sqlFunction.ExecuteSqlQuery(sqlString)).FirstOrDefault();

            sqlString = $@"select f.Site_Contact_Phone, f.Site_Contact_Person, quote.Item_number, ce.Client_remark, ce.Client_Signature, f.Operator_end_recorded, f.Operator_start_recorded, machine.Pump_Number, pt.Pump_Type, user_m.English_Name, f.Operation_End_Time, f.Operation_Start_Time, ord.Number_of_part_time, Format(cast(parttime.Part_time_start as datetime),'HH:mm','en-us') Part_time_start, Format(cast(parttime.Part_time_end as datetime),'HH:mm','en-us') Part_time_end,
                            Stuff((select ',' + um.English_Name from UsersMaster_1938 um where um.Id in (select CAST(Item as INTEGER) from dbo.SplitString(ord.Part_time_pipe_fixer_name, ','))  for xml path('')),1,1, '') as 'PipeFixerName'
                            , ce.Stone_Quantity
                            from Ticket_Master_1926 f
                            join Ticket_Order_Details_1941 ord on ord.Ticket_Id = f.Id
                            left join Contract_1922 cont on cont.Id = f.Contract_No
							left join Contract_Quotation_1931 quote on quote.Contract_Id = cont.Id and quote.Id = ord.Pump_category_contract
                            left join Client_Endorse_1965 ce on ce.Ticket_Id = f.Id
                            left join Machine_master_1925 machine on machine.Id = ord.Pump_number
                            left join Pump_type_1927 pt on pt.Id = ord.Pump_category
                            left join UsersMaster_1938 user_m on user_m.Id = ord.Operator_Name
                            left join Ticket_part_time_1944 parttime on parttime.Ticket_Id = f.Id
                            left join Ticket_Operator_Report_1947 opr on opr.Ticket_Id = f.Id
                            where f.Id = {id}";

            var clientEndorseFormDetails = (await sqlFunction.ExecuteSqlQuery(sqlString)).FirstOrDefault();

            sqlString = $@"select pipe.* from Pipe_details_1942 pipe
                            join Ticket_Order_Details_1941 ord on ord.Id = pipe.Order_Details_Id
                            where ord.Ticket_Id = {id}";

            var pipeDetails = (await sqlFunction.ExecuteSqlQuery(sqlString)).ToList();

            var ClientEndorsePipeDetails = new List<IDictionary<string, object>>();

            if (clientEndorseDetails != null)
            {
                sqlString = $@"select endo.* from Client_Endorse_Pipe_Details_Master_1985 endo
                                where Client_Endorse_Id = '{clientEndorseDetails["Id"]?.ToString()}'";

                ClientEndorsePipeDetails = (await sqlFunction.ExecuteSqlQuery(sqlString)).ToList();
            }
            else
            {
                ClientEndorsePipeDetails.Add(new Dictionary<string, object>()
                {
                    {"Id", "1"},
                    {"Item_name", "3米"},
                    {"Fixed_Pipe_Quantity", "0"},
                    {"Loose_Pipe_Quantity", "0"}
                });

                ClientEndorsePipeDetails.Add(new Dictionary<string, object>()
                {
                    {"Id", "2"},
                    {"Item_name", "2米"},
                    {"Fixed_Pipe_Quantity", "0"},
                    {"Loose_Pipe_Quantity", "0"}
                });

                ClientEndorsePipeDetails.Add(new Dictionary<string, object>()
                {
                    {"Id", "3"},
                    {"Item_name", "1米"},
                    {"Fixed_Pipe_Quantity", "0"},
                    {"Loose_Pipe_Quantity", "0"}
                });

                ClientEndorsePipeDetails.Add(new Dictionary<string, object>()
                {
                    {"Id", "4"},
                    {"Item_name", "膠喉"},
                    {"Fixed_Pipe_Quantity", "0"},
                    {"Loose_Pipe_Quantity", "0"}
                });

                ClientEndorsePipeDetails.Add(new Dictionary<string, object>()
                {
                    {"Id", "5"},
                    {"Item_name", "曲喉"},
                    {"Fixed_Pipe_Quantity", "0"},
                    {"Loose_Pipe_Quantity", "0"}
                });

                ClientEndorsePipeDetails.Add(new Dictionary<string, object>()
                {
                    {"Id", "6"},
                    {"Item_name", "喉碼"},
                    {"Fixed_Pipe_Quantity", "0"},
                    {"Loose_Pipe_Quantity", "0"}
                });

            }


            return new { ClientEndorsePipeDetails, pipeDetails, clientEndorseDetails, clientEndorseFormDetails, ticketMasterDetails, repairFormMasterDetails, orderDetails, operatorDetails, operatorFormDetails, ticketOperatorReportDetails, trailerMasterDetails, returnMasterDetails, partTimeMasterDetails, operatorReportDetails, deliveryMasterDetails, claimFormMasterDetails, ticketRemarksMasterDetails, ticketPhotoMasterDetails, gasRefillFormMasterDetails }.ToDictionary();
        }

        public async Task<AddUpdateDelete> GetSingleClientEndorseDetails(string Id, bool IsDeliveryReturn)
        {
            try
            {
                string sqlQuery = "";

                if (!IsDeliveryReturn)
                {
                    sqlQuery = $@"select ord.Number_of_part_time, 
									f.Stone_Quantity,
									f.Client_remark,
									quote.Item_number as 'Pump_category_contract',
                                    ticket.Ticket_No,
                                    um.English_Name,
                                    f.Endorse_Type,
									(select English_Name from UsersMaster_1938 where User_Name = f.Created_User_Id) as 'EndorsedBy',
									f.Client_Signature,
									Stuff((select ',' + um.English_Name from UsersMaster_1938 um where um.Id in (select CAST(Item as INTEGER) from dbo.SplitString(ord.Part_time_pipe_fixer_name, ','))  for xml path('')),1,1, '') as 'PipeFixerName'
									,machine.Pump_Number, pt.Pump_Type, part.Part_time_start, part.Part_time_end, ticket.Operation_Start_Time,ticket.Operator_start_recorded, ticket.Operation_End_Time, ticket.Operator_end_recorded, f.* 
									from Client_Endorse_1965 f
									join Ticket_Master_1926 ticket on ticket.Id = f.Ticket_Id
									join Ticket_Order_Details_1941 ord on ord.Ticket_Id = f.Ticket_Id
                                    left join Contract_1922 cont on cont.Id = ticket.Contract_No
									left join Contract_Quotation_1931 quote on quote.Contract_Id = cont.Id and quote.Id = ord.Pump_category_contract
									left join Ticket_Operator_Report_1947 opr on opr.Ticket_Id = f.Ticket_Id
                                    left join UsersMaster_1938 um on um.Id = ord.Operator_Name
									left join Machine_master_1925 machine on machine.Id = ord.Pump_number
									left join Pump_type_1927 pt on pt.Id = ord.Pump_category
									left join Ticket_part_time_1944 part on part.Ticket_Id = f.Ticket_Id
									where f.Id = {Id}";
                }
                else
                {
                    sqlQuery = $@"select ord.Number_of_part_time, 
									ce.Stone_Quantity,
									f.Client_endorse_remark as Client_remark,
                                    ticket.Ticket_No,
                                    um.English_Name,
                                    f.Transection_type as Endorse_Type,
									null as 'EndorsedBy',
									f.signature_1691673831898 as Client_Signature,
									Stuff((select ',' + um.English_Name from UsersMaster_1938 um where um.Id in (select CAST(Item as INTEGER) from dbo.SplitString(ord.Part_time_pipe_fixer_name, ','))  for xml path('')),1,1, '') as 'PipeFixerName'
									,machine.Pump_Number, pt.Pump_Type, part.Part_time_start, part.Part_time_end, ticket.Operation_Start_Time,ticket.Operator_start_recorded, ticket.Operation_End_Time, ticket.Operator_end_recorded, f.* 
									from Pipe_transection_log_1975 f
									join Ticket_Master_1926 ticket on ticket.Id = f.Ticket_Id
									join Ticket_Order_Details_1941 ord on ord.Ticket_Id = f.Ticket_Id
									left join Ticket_Operator_Report_1947 opr on opr.Ticket_Id = f.Ticket_Id
                                    left join UsersMaster_1938 um on um.Id = ord.Operator_Name
									left join Machine_master_1925 machine on machine.Id = ord.Pump_number
									left join Pump_type_1927 pt on pt.Id = ord.Pump_category
									left join Ticket_part_time_1944 part on part.Ticket_Id = f.Ticket_Id
                                    left join Client_Endorse_1965 ce on ce.Ticket_Id = f.Ticket_Id
									where f.Id = {Id}";
                }

                var result = await sqlFunction.ExecuteSqlQuery(sqlQuery);

                sqlQuery = $@"select endo.[Id]
                              ,endo.[formGroupKey]
                              ,endo.[formID]
                              ,endo.[userID]
                              ,endo.[Current_Status]
                              ,endo.[cycle]
                              ,endo.[MasterFormID]
                              ,endo.[MasterFormRow]
                              ,endo.[formRecordOrder]
                              ,endo.[formRecordStatus]
                              ,endo.[ApprovalStatus]
                              ,endo.[text_1709114949140]
                              ,endo.[created_at]
                              ,endo.[updated_at]
                              ,endo.[created_by]
                              ,endo.[updated_by]
                              ,[Client_Endorse_Id]
                              ,case when [Pipe_Detail_Id] is null then 0 else endo.Pipe_Detail_Id end as Pipe_Detail_Id
                              ,[Fixed_Pipe_Quantity]
                              ,[Loose_Pipe_Quantity]
                              , case when endo.Item_name is null then pipe.Item_name else endo.item_name end as Item_name from Client_Endorse_Pipe_Details_Master_1985 endo
                                left join Pipe_details_1942 pipe on pipe.Id = endo.Pipe_Detail_Id
                                where Client_Endorse_Id = '{Id}'";

                var result2 = await sqlFunction.ExecuteSqlQuery(sqlQuery);

                var FinalResult = new Dictionary<string, List<IDictionary<string, object>>>();

                FinalResult.Add("Endorse", result);
                FinalResult.Add("PipeDetails", result2);

                if (result.Count() > 0)
                {
                    return new AddUpdateDelete() { Status = true, Message = AppMessage.Success, Data = FinalResult };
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


        public async Task<AddUpdateDelete> GetOperatorNotification(int userId)
        {
            try
            {
                //string sqlQuery = $@"select Ticket.Start_Date,Ticket.Status,Ticket.Id,cont.Contract_Ref,Ticket.Ticket_No,Ticket.Site_Contact_person,cont.Site_Name from Ticket_Master_1926 Ticket
                //                    inner join Contract_1922 Cont on  Ticket.Contract_No=cont.Id";



                string sqlQuery = $@"select Ticket.Start_Date,Ticket.Status,Ticket.Id,cont.Contract_Ref,Ticket.Ticket_No,Ticket.Site_Contact_person,cont.Site_Name, Ticket.Status 
									,datediff(day,ce.created_at, getDate()), ce.Endorse_Type
									from Ticket_Master_1926 Ticket
                                    inner join Contract_1922 Cont on  Ticket.Contract_No=cont.Id
                                    join Ticket_Order_Details_1941 Tio on Tio.Ticket_Id=  Ticket.Id 
									left join Client_Endorse_1965 ce on ce.Ticket_Id = Ticket.Id
									where (Tio.Operator_Name= {userId} or EXISTS (SELECT 1
                                    FROM dbo.SplitString(Tio.Part_time_pipe_fixer_name, ',') AS part_time
                                    WHERE CAST(part_time.Item AS INTEGER) IN ({userId})) )
									and (Ticket.Status <> 'Completed' or (Ticket.Status = 'Completed' and (datediff(day,ce.created_at, getDate()) <= 2 and datediff(day,ce.created_at, getDate()) >= 0 )))";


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



        public async Task<AddUpdateDelete> GetTicketDetails(int Id)
        {
            try
            {
                string sqlQuery = $@"select client.Customer_Name, Ticket.Operator_start_recorded, Ticket.Operator_end_recorded, Ticket.Start_Date,Ticket.Status,Ticket.Id,cont.Contract_Ref, Ticket.Site_Contact_Phone,
                                    Ticket.Ticket_No,Ticket.Site_Contact_person,Cont.Contract_Ref, Tio.Operator_Name, Tio.Part_time_pipe_fixer_name,
                                    Cont.Site_Name,Ticket.Start_Time,Ticket.End_Time,Ticket.Operation_Start_Time,Ticket.Operation_End_Time ,Tio.Number_of_part_time,
                                    (SELECT STUFF ( (   select ','+ English_Name +'('+ text_1688926847710+')' from UsersMaster_1938  us left join District_Master_1966 Dis on us.Address_District=Dis.Id where us.Id in (SELECT CAST(Item AS INTEGER) FROM dbo.SplitString(Tio.Part_time_pipe_fixer_name, ',')) FOR XML PATH('') ),1,1,'') )as Part_time_pipe_fixer_name 

                                    from Ticket_Master_1926 Ticket
                                    inner join Contract_1922 Cont on  Ticket.Contract_No=cont.Id 
                                    inner join Ticket_Order_Details_1941 Tio on tio.Ticket_Id=Ticket.Id
                                    left join Client_Master_1924 client on client.Id = Ticket.Customer_Company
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
                string time = DateTime.Now.ToString("HH:mm");
                //string time = DateTime.Now.ToString("HH:mm");
                string sqlQuery = $@"update  Ticket_Master_1926 set Operation_Start_Time='{time}', Operator_start_recorded = 'Y' where Id={Id}";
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
                string time = DateTime.Now.ToString("HH:mm");
                string sqlQuery = $@"update  Ticket_Master_1926 set Operation_End_Time='{time}', Operator_end_recorded = 'Y' where Id={Id}";
                var result = await sqlFunction.ExecuteSqlQuery(sqlQuery);
                return new AddUpdateDelete() { Status = true, Message = AppMessage.Success, Data = time };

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

        public async Task<AddUpdateDelete> GetClaimFormData(string TicketId)
        {
            try
            {
                string sqlQuery = $@"select top 4 f.Id, f.Claim_Status, f.Start_point, f.End_point, f.Amount, f.Amount_recipt, f.Ticket_Id, user_m.English_Name from Claim_form_1952 f left join UsersMaster_1938 user_m on user_m.User_Name = f.Created_User_Id where Ticket_Id = '{TicketId}' order by Id";

                var result = await sqlFunction.ExecuteSqlQuery(sqlQuery);


                return new AddUpdateDelete() { Status = true, Message = AppMessage.Success, Data = result };

            }
            catch (Exception ex)
            {

                return new AddUpdateDelete() { Status = false, Message = ex.Message };
            }
        }

        public async Task<AddUpdateDelete<List<IDictionary<string, object>>>> GetOperatorWorkHistory(GenerateDynamicFormData data)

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
                                      select cont.Site_Name, cont.Contract_Ref, f.created_at, ticket.Status, ticket.Id,
                                     case when ((select Count(*) from Claim_form_1952 where Ticket_Id = ticket.Id) = 0) then 'No claim filed' else 
                                     case when ((select Count(*) from Claim_form_1952 where Ticket_Id = ticket.Id) = (select Count(*) from Claim_form_1952 where Claim_status = 'Approved' and Ticket_Id = ticket.Id)) then 'Approved' else
                                     case when ((select Count(*) from Claim_form_1952 where Ticket_Id = ticket.Id) = (select Count(*) from Claim_form_1952 where Claim_status = 'Rejected' and Ticket_Id = ticket.Id)) then 'Rejected' else
                                     'Pending' end end end as 'Claim_Status'
                                    , ticket.Id as 'Ticket_Id', ticket.formGroupKey
                                    from Client_Endorse_1965 f
                                    join Ticket_Master_1926 ticket on ticket.Id = f.Ticket_Id
                                    join Contract_1922 cont on cont.Id = ticket.Contract_No
                                    where f.Created_User_Id = '{user.UserName}'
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

        public async Task<AddUpdateDelete<List<IDictionary<string, object>>>> GetOperatorTicketMaster(GenerateDynamicFormData data)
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
                                      select cont.Contract_Ref, client.Customer_Name, f.* from Ticket_Master_1926 f
                                    join Contract_1922 cont on cont.Id = f.Contract_No
                                    left join Client_Master_1924 client on client.Id = cont.Customer_Company
                                    join Ticket_Order_Details_1941 ord on ord.Ticket_Id = f.Id
                                    where (ord.Operator_Name = '{user.GetUserId()}' OR EXISTS (SELECT 1
                                        FROM dbo.SplitString(ord.Part_time_pipe_fixer_name, ',') AS part_time
                                        WHERE CAST(part_time.Item AS INTEGER) IN ({user.GetUserId()})) )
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

        public async Task<AddUpdateDelete<List<IDictionary<string, object>>>> GetOperatorTicketMaster()
        {
            try
            {
                UserIdentity user = new UserIdentity();

                string strSql = $@"select cont.Contract_Ref, client.Customer_Name, ticket.* from Ticket_Master_1926 ticket
                                    join Contract_1922 cont on cont.Id = ticket.Contract_No
                                    left join Client_Master_1924 client on client.Id = cont.Customer_Company
                                    join Ticket_Order_Details_1941 ord on ord.Ticket_Id = ticket.Id
                                    where ord.Operator_Name = '{user.GetUserId()}' OR EXISTS (SELECT 1
                                        FROM dbo.SplitString(ord.Part_time_pipe_fixer_name, ',') AS part_time
                                        WHERE CAST(part_time.Item AS INTEGER) IN ({user.GetUserId()})) ";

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

        public async Task<AddUpdateDelete> SaveClienEndorse(OperatorEndorseViewModel dataRaw)
        {
            try
            {
                OperatorEndorse data = dataRaw.endorse;

                string Quer = $@"select Text_password, Password_Option from Contract_1922 where Id=(Select Contract_No from Ticket_Master_1926 where Id={data.TicketId} )";

                var Pass = (await sqlFunction.ExecuteSqlQuery(Quer)).FirstOrDefault();

                var password = Pass["Text_password"].ToString();

                UserIdentity user = new UserIdentity();
                var role = user.GetRole();

                if ((password ?? "") == (data.Password ?? "") || string.IsNullOrEmpty(password) || Pass["Password_Option"]?.ToString() == "No")
                {
                    //string sqlQuery = $@"update Ticket_Operator_Report_1947 set Stone_quantity = '{dataRaw.StoneQuantity}' where Ticket_Id = {data.TicketId}";

                    //var result3 = await sqlFunction.ExecuteSqlCommandQuery(sqlQuery);

                    //if (result3 < 1)
                    //{
                    //    return new AddUpdateDelete() { Status = false, Message = "Unable to save the Stone Quantity, Operator report not found." };
                    //}

                    string sqlQuery = $@"update Ticket_Master_1926 set Status = 'Completed', Operator_start_recorded = 'Y', Operation_Start_Time = '{dataRaw.OperationStart}', Operator_end_recorded = 'Y', Operation_End_Time = '{dataRaw.OperationEnd}' where Id = {data.TicketId}";

                    var result4 = await sqlFunction.ExecuteSqlCommandQuery(sqlQuery);

                    string sqlString = $@"select Id from Ticket_part_time_1944 where Ticket_Id={data.TicketId} and Created_User_Id={user.GetUserId()}";

                    var pt = (await sqlFunction.ExecuteSqlQuery(sqlString)).FirstOrDefault();
                    if (pt != null && pt["Id"].ToString() != "")
                    {
                        int Id = int.Parse(pt["Id"].ToString());
                        sqlQuery = $@"update  Ticket_part_time_1944 set Part_time_start='{dataRaw.PartTimeStart}', Part_time_end='{dataRaw.PartTimeEnd}' where Id={Id}";
                        var result5 = await sqlFunction.ExecuteSqlQuery(sqlQuery);

                    }

                    else
                    {
                        string time = DateTime.Now.ToString("hh:mm tt");

                        sqlQuery = $@"insert into Ticket_part_time_1944 (formGroupKey,formID,userID,Current_Status,cycle,MasterFormRow,formRecordOrder,formRecordStatus,created_at,updated_at,Created_User_Id,Updated_User_Id,Ticket_Id,Part_time_start, Part_time_end) 
                                        values('01722624aa60','208509','30314',0,0,0,0,0,GETDATE(),GETDATE(),{user.GetUserId()},{user.GetUserId()},{data.TicketId},'{dataRaw.PartTimeStart}','{dataRaw.PartTimeEnd}')";
                        var result6 = await sqlFunction.ExecuteSqlQuery(sqlQuery);
                    }

                    sqlQuery = $@"Insert into  Client_Endorse_1965 (formGroupKey,formID,userID,created_at,updated_at,Client_remark,Client_password,Client_Signature,Ticket_Id,Endorse_Type,Created_User_Id, Stone_Quantity) 
                                  output inserted.Id      values('5495dd94-5d1f-4d6e-848c-10de9d153739','208530',30314,Getdate(),Getdate(),'{data.Client_endorse_remark}','{data.Password}','{data.Signature}',{data.TicketId}, '{role}', '{user.UserName}', '{dataRaw.StoneQuantity}')";

                    var result = await sqlFunction.ExecuteSqlQuery(sqlQuery);

                    sqlQuery = "";
                    dataRaw.pipeDetails.ForEach(p =>
                    {

                        sqlQuery += $@"INSERT INTO [dbo].[Client_Endorse_Pipe_Details_Master_1985]
                                       ([formGroupKey]
                                       ,[formID]
                                       ,[userID]
                                       ,[Current_Status]
                                       ,[cycle]
                                       ,[MasterFormID]
                                       ,[MasterFormRow]
                                       ,[formRecordOrder]
                                       ,[formRecordStatus]
                                       ,[ApprovalStatus]
                                       ,[text_1709114949140]
                                       ,[created_at]
                                       ,[updated_at]
                                       ,[created_by]
                                       ,[updated_by]
                                       ,[Client_Endorse_Id]
                                       ,[Item_name]
                                       ,[Fixed_Pipe_Quantity]
                                       ,[Loose_Pipe_Quantity])
                                 VALUES
                                       ('{Guid.NewGuid().ToString()}'
                                       ,'208549'
                                       ,'0'
                                       ,null
                                       ,0
                                       ,0
                                       ,0
                                       ,0
                                       ,0
                                       ,null
                                       ,''
                                       ,'{DateTime.Now.ToString("yyyy-MM-dd HH:mm")}'
                                       ,'{DateTime.Now.ToString("yyyy-MM-dd HH:mm")}'
                                       ,0
                                       ,0
                                       ,'{result.FirstOrDefault()["Id"]?.ToString()}'
                                       ,N'{p.Item_name}'
                                       ,'{p.Fixed_Pipe_Quantity.ToString("N2")}'
                                       ,'{p.Loose_Pipe_Quantity.ToString("N2")}');
";

                    });
                    var result7 = await sqlFunction.ExecuteSqlCommandQuery(sqlQuery);
                    // Add Items to Invoice Master

                    List<InvoiceMaster> invoiceList = new List<InvoiceMaster>();

                    sqlQuery = $@"declare @ItemTypes varchar(max)
										declare @Ticket_Id varchar(100) set @Ticket_Id = {data.TicketId}
										
                                        set @ItemTypes = (select SUBSTRING(Item_Type, 0, 4) from Item_type_master_1956 where Id = (select Item_type from Contract_Quotation_1931 where Id = (select Pump_category_contract from Ticket_Order_Details_1941 where Ticket_Id = @Ticket_Id) ));
										
										set @ItemTypes = 
										(select case when (@ItemTypes = '天秤泵')
										 then 
											 (select amu.Item_number from Contract_Quotation_1931 amu where Id = (select Pump_category_contract from Ticket_Order_Details_1941 where Ticket_Id = @Ticket_Id) )
										 else
											 (select SUBSTRING(Item_Type, 0, 4) from Item_type_master_1956 where Id = (select Item_type from Contract_Quotation_1931 where Id = (select Pump_category_contract from Ticket_Order_Details_1941 where Ticket_Id = @Ticket_Id) ))
										 end
										)
										
                                        ; with formdata as (
                                        select
                                        it.Item_Type_EN,

										case when (it.Item_Type_EN = 'Trailer')
										then
											case when (ord.Trailer_Id is not null and ord.Trailer_Id != '0')
												then
													quote.Item_Day_Rate
												else 
													0
												end
												

										when (it.Item_Type_EN = 'Pipe Fixer')
											then
												case when (ord.Part_time_pipe_fixer_name is not null)
												then
													case when ord.PartTime_Rate_by = 'Month' 
													then 
														-- price of pipe fixer * no. of pipe fixer
														quote.Item_Month_Rate
													else 
														-- price of pipe fixer * no. of pipe fixer
														quote.Item_Day_Rate
													end
												else 
													0
												end

										when (it.Item_Type_EN = 'Cancel Order')
											then
												case when (opr.Pump_Cancellation != 0)
												then
													quote.Item_Day_Rate
												else
													0
												end

										when (it.Item_Type_EN = 'Pipe-fixer Overtime')
										then
											case when ((cont.Start_Time is not null and cont.Start_Time <> '') or (cont.End_Time is not null and cont.End_Time <> ''))
											then 
												quote.Item_Unit_Rate
											else
												0
											end
											

										when (it.Item_Type_EN = 'Operator Overtime')
										then
											case when ((cont.Start_Time is not null and cont.Start_Time <> '') or (cont.End_Time is not null and cont.End_Time <> ''))
											then 
												quote.Item_Unit_Rate
											else
												0
											end

										
										when (it.Item_Type_EN = 'Pump machine' or it.Item_Type_EN = 'Operator')
										then
													case when (ord.Need_Pump_Machine = 'Yes')
													then
														case when (ord.Pump_number is not null)
														then
															case when ord.Rate_by = 'Month' 
															then 
																-- month rate of machine no need to calculate operator fee
																case when (it.Item_Type_EN = 'Pump machine')
																then
																	-- machine price
																	quote.Item_Month_Rate
																else 
																	-- operator price
																	0
																end
															else 
																-- day rate of machine
																-- need to count the operator fee
																-- pump machine and operator fee count
																case when (it.Item_Type_EN = 'Pump machine')
																then
																	-- machine price
																	quote.Item_Day_Rate
																else 
																	-- operator price
																	case when (it.Item_Type_EN = 'Operator')
																	then
																		case when (ord.Operator_Name is not null)
																		then
																			case when ord.Operator_Rate_by = 'Month' 
																			then 
																				-- Pump Category Price
																				quote.Item_Month_Rate 
																			else 
																				-- Pump Category Price
																				quote.Item_Day_Rate
																			end
																		else 
																			0
																		end
																	else
																		0
																	end
																end
												
															end
														else 
															case when (it.Item_Type_EN = 'Operator')
															then
																case when (ord.Operator_Name is not null)
																then
																	case when ord.Operator_Rate_by = 'Month' 
																	then 
																		-- Pump Category Price
																		quote.Item_Month_Rate 
																	else 
																		-- Pump Category Price
																		quote.Item_Day_Rate
																	end
																else 
																	0
																end
															else
																0
															end
														end
													else
															case when (it.Item_Type_EN = 'Operator')
															then
																case when (ord.Operator_Name is not null)
																then
																	case when ord.Operator_Rate_by = 'Month' 
																	then 
																		-- Pump Category Price
																		quote.Item_Month_Rate 
																	else 
																		-- Pump Category Price
																		quote.Item_Day_Rate
																	end
																else 
																	0
																end
															else
																0
															end
													end

										
										else 
											0
										end as 'Item_Price'

										,it.Id 'ItemDeliveredTypeId'

										,ticket.Contract_No
										, 
										case when (it.Item_type_EN = 'Trailer') 
										then 
											ticket.Towing 
										else 
											case when (it.Item_type_EN = 'Pipe Fixer')
											then
												ord.Number_of_part_time
											else
												case when (it.Item_type_EN = 'Pipe-fixer Overtime' or it.Item_Type_EN = 'Operator Overtime')
												then
													null
												else
													1
												end
											end
										end as Quantity
										, quote.Item_number
										, ord.Pipe_delivery_date
                                        , quote.Item_Description
										, ord.Pipe_return_date
										, quote.Item_Day_Rate
										, quote.Item_Month_Rate
										
										, quote.Is_Pump_Machine
										, case when (Is_Pump_Machine = 'Yes') then ord.Need_Pump_Machine else null end as 'Need_Pump_Machine'
										, quote.Id as OrderItem_Id,  ticket.Id as Ticket_no
										, cont.Start_Time
										, cont.End_Time
										,opr.Pump_Cancellation
										from Ticket_Master_1926 ticket
										join Ticket_Order_Details_1941 ord on ord.Ticket_Id = ticket.Id
										join Contract_1922 cont on cont.Id = ticket.Contract_No
										join Contract_Quotation_1931 quote on quote.Contract_Id = cont.Id
										left join Ticket_Operator_Report_1947 opr on opr.Ticket_Id = ticket.Id
										join Item_type_master_1956 it on it.Id = quote.Item_type
										where ticket.Id = @Ticket_Id and (quote.Item_number like '%' + @ItemTypes + '%' or quote.Item_number = 'PF' or quote.Item_number = 'PFOVT') and it.Item_Type_EN in ('Operator', 'Pump machine', 'Trailer', 'Pipe Fixer', 'Pipe-fixer Overtime', 'Operator Overtime', 'Cancel Order')
										)
										select f.* from formdata f
										where 
										(
											f.Item_Type_EN <> 'Pump machine'
											or (f.Item_Type_EN = 'Pump machine' and f.Is_Pump_Machine = 'YES' and f.Need_Pump_Machine = 'Yes')
										)
										Union all
										select * from formdata where Item_number = 'PFOVT' or Item_Type_EN = 'Operator Overtime'";

                    var result2 = await sqlFunction.ExecuteSqlQuery(sqlQuery);

                    string ContractStartTime = result2[0]["Start_Time"]?.ToString();
                    string ContractEndTime = result2[0]["End_Time"]?.ToString();

                    double regularOperatorOvertimeHours = 0;
                    double regularPipeFixerOvertimeHours = 0;

                    double AdditionalOperatorOvertimeHours = 0;
                    double AdditionalPipeFixerOvertimeHours = 0;

                    double tempMinutes = 0.00;

                    if (!string.IsNullOrEmpty(ContractEndTime) && !string.IsNullOrEmpty(ContractStartTime))
                    {
                        // start OverTime Hours
                        // calculation of Regular Operator Overtime Hours
                        if (!string.IsNullOrEmpty(dataRaw.OperationStart))
                        {
                            string tempOperationStart = null;
                            // calculation of addional overtime
                            if (DateTime.Compare(Convert.ToDateTime(dataRaw.OperationStart), Convert.ToDateTime("06:00")) < 0)
                            {
                                // Operation start has some part of additional Overtime hours
                                AdditionalOperatorOvertimeHours = (DateTime.ParseExact("06:00", "HH:mm", null) - DateTime.ParseExact(dataRaw.OperationStart, "HH:mm", null)).TotalHours;
                                tempOperationStart = "06:00";
                            }


                            if (
                                DateTime.Compare(DateTime.ParseExact(dataRaw.OperationEnd, "HH:mm", null), DateTime.ParseExact(ContractStartTime, "HH:mm", null)) >= 0 ||
                                (DateTime.Compare(DateTime.ParseExact(dataRaw.OperationEnd, "HH:mm", null), DateTime.ParseExact(ContractStartTime, "HH:mm", null)) < 0 && DateTime.Compare(DateTime.ParseExact(dataRaw.OperationEnd, "HH:mm", null), DateTime.ParseExact(dataRaw.OperationStart, "HH:mm", null)) < 0)
                                )
                            {
                                // Calculation of Regular Overtime
                                if (!string.IsNullOrEmpty(tempOperationStart))
                                {
                                    // addional hours from start has been deducted and hours for regular are calculated from 06:00 to contract start time
                                    tempMinutes = (DateTime.ParseExact(ContractStartTime, "HH:mm", null) - DateTime.ParseExact(tempOperationStart, "HH:mm", null)).TotalMinutes;
                                    regularOperatorOvertimeHours =
                                        (tempMinutes >= 30 && tempMinutes < 60)
                                        ? 0.5
                                        : (tempMinutes >= 60)
                                          ? (DateTime.ParseExact(ContractStartTime, "HH:mm", null) - DateTime.ParseExact(tempOperationStart, "HH:mm", null)).TotalHours
                                          : 0;
                                }
                                else
                                {
                                    tempMinutes = (DateTime.ParseExact(ContractStartTime, "HH:mm", null) - DateTime.ParseExact(dataRaw.OperationStart, "HH:mm", null)).TotalMinutes;
                                    regularOperatorOvertimeHours =
                                        (tempMinutes >= 30 && tempMinutes < 60)
                                        ? 0.5
                                        : (tempMinutes >= 60)
                                          ? (DateTime.ParseExact(ContractStartTime, "HH:mm", null) - DateTime.ParseExact(dataRaw.OperationStart, "HH:mm", null)).TotalHours
                                          : 0;
                                }
                            }
                            else
                            {
                                // regular overtime does not exist
                            }

                        }
                        else
                        {
                            regularOperatorOvertimeHours = 0;
                        }


                        // calculation of Regular Operator Overtime Hours
                        if (!string.IsNullOrEmpty(dataRaw.OperationEnd))
                        {
                            string tempOperationEnd = null;
                            if ((DateTime.Compare(DateTime.ParseExact(dataRaw.OperationEnd, "HH:mm", null), DateTime.ParseExact("00:00", "HH:mm", null)) > 0 && DateTime.Compare(DateTime.ParseExact(dataRaw.OperationEnd, "HH:mm", null), DateTime.ParseExact("06:00", "HH:mm", null)) < 0) || DateTime.Compare(DateTime.ParseExact(dataRaw.OperationEnd, "HH:mm", null), DateTime.ParseExact("00:00", "HH:mm", null)) == 0)
                            {
                                // Operation start has some part of additional Overtime hours
                                AdditionalOperatorOvertimeHours += (DateTime.ParseExact(dataRaw.OperationEnd, "HH:mm", null) - DateTime.ParseExact("00:00", "HH:mm", null)).TotalHours;
                                tempOperationEnd = "23:59";
                            }

                            if (!string.IsNullOrEmpty(tempOperationEnd))
                            {
                                tempMinutes = (DateTime.ParseExact(tempOperationEnd, "HH:mm", null) - DateTime.ParseExact(ContractEndTime, "HH:mm", null)).TotalMinutes;
                                regularOperatorOvertimeHours +=
                                    (tempMinutes >= 30 && tempMinutes < 60)
                                    ? 0.5
                                    : (tempMinutes >= 60)
                                      ? (DateTime.ParseExact(tempOperationEnd, "HH:mm", null) - DateTime.ParseExact(ContractEndTime, "HH:mm", null)).TotalHours
                                      : 0;
                            }
                            else
                            {
                                tempMinutes = (DateTime.ParseExact(dataRaw.OperationEnd, "HH:mm", null) - DateTime.ParseExact(ContractEndTime, "HH:mm", null)).TotalMinutes;
                                regularOperatorOvertimeHours +=
                                    (tempMinutes >= 30 && tempMinutes < 60)
                                    ? 0.5
                                    : (tempMinutes >= 60)
                                      ? (DateTime.ParseExact(dataRaw.OperationEnd, "HH:mm", null) - DateTime.ParseExact(ContractEndTime, "HH:mm", null)).TotalHours
                                      : 0;
                            }

                        }
                        else
                        {
                            regularOperatorOvertimeHours += 0;
                        }


                        // start OverTime Hours
                        // calculation of Part time Overtime Hours
                        if (!string.IsNullOrEmpty(dataRaw.PartTimeStart))
                        {
                            string tempOperationStart = null;
                            if (DateTime.Compare(Convert.ToDateTime(dataRaw.PartTimeStart), Convert.ToDateTime("06:00")) < 0)
                            {
                                // Operation start has some part of additional Overtime hours
                                AdditionalPipeFixerOvertimeHours = (DateTime.ParseExact("06:00", "HH:mm", null) - DateTime.ParseExact(dataRaw.PartTimeStart, "HH:mm", null)).TotalHours;
                                tempOperationStart = "06:00";
                            }

                            if (DateTime.Compare(DateTime.ParseExact(dataRaw.PartTimeEnd, "HH:mm", null), DateTime.ParseExact(ContractStartTime, "HH:mm", null)) >= 0 ||
                                (DateTime.Compare(DateTime.ParseExact(dataRaw.PartTimeEnd, "HH:mm", null), DateTime.ParseExact(ContractStartTime, "HH:mm", null)) < 0 && DateTime.Compare(DateTime.ParseExact(dataRaw.PartTimeEnd, "HH:mm", null), DateTime.ParseExact(dataRaw.PartTimeStart, "HH:mm", null)) < 0)
                               )
                            {
                                if (!string.IsNullOrEmpty(tempOperationStart))
                                {
                                    // addional hours from start has been deducted and hours for regular are calculated from 06:00 to contract start time
                                    tempMinutes = (DateTime.ParseExact(ContractStartTime, "HH:mm", null) - DateTime.ParseExact(tempOperationStart, "HH:mm", null)).TotalMinutes;
                                    regularPipeFixerOvertimeHours =
                                        (tempMinutes >= 30 && tempMinutes < 60)
                                        ? 0.5
                                        : (tempMinutes >= 60)
                                          ? (DateTime.ParseExact(ContractStartTime, "HH:mm", null) - DateTime.ParseExact(tempOperationStart, "HH:mm", null)).TotalHours
                                          : 0;
                                }
                                else
                                {
                                    tempMinutes = (DateTime.ParseExact(ContractStartTime, "HH:mm", null) - DateTime.ParseExact(dataRaw.PartTimeStart, "HH:mm", null)).TotalMinutes;
                                    regularPipeFixerOvertimeHours =
                                        (tempMinutes >= 30 && tempMinutes < 60)
                                        ? 0.5
                                        : (tempMinutes >= 60)
                                          ? (DateTime.ParseExact(ContractStartTime, "HH:mm", null) - DateTime.ParseExact(dataRaw.PartTimeStart, "HH:mm", null)).TotalHours
                                          : 0;
                                }
                            }
                            else
                            {
                                // part time regular overtime does not exist
                            }
                        }
                        else
                        {
                            regularPipeFixerOvertimeHours = 0;
                        }


                        // calculation of Pipe fixer Overtime Hours
                        if (!string.IsNullOrEmpty(dataRaw.PartTimeEnd))
                        {
                            string tempOperationEnd = null;
                            if ((DateTime.Compare(DateTime.ParseExact(dataRaw.PartTimeEnd, "HH:mm", null), DateTime.ParseExact("00:00", "HH:mm", null)) > 0 && DateTime.Compare(DateTime.ParseExact(dataRaw.PartTimeEnd, "HH:mm", null), DateTime.ParseExact("06:00", "HH:mm", null)) < 0) || DateTime.Compare(DateTime.ParseExact(dataRaw.PartTimeEnd, "HH:mm", null), DateTime.ParseExact("00:00", "HH:mm", null)) == 0)
                            {
                                // Operation start has some part of additional Overtime hours
                                AdditionalPipeFixerOvertimeHours += (DateTime.ParseExact(dataRaw.PartTimeEnd, "HH:mm", null) - DateTime.ParseExact("00:00", "HH:mm", null)).TotalHours;
                                tempOperationEnd = "23:59";
                            }

                            if (!string.IsNullOrEmpty(tempOperationEnd))
                            {
                                tempMinutes = (DateTime.ParseExact(tempOperationEnd, "HH:mm", null) - DateTime.ParseExact(ContractEndTime, "HH:mm", null)).TotalMinutes;
                                regularPipeFixerOvertimeHours +=
                                    (tempMinutes >= 30 && tempMinutes < 60)
                                    ? 0.5
                                    : (tempMinutes >= 60)
                                      ? (DateTime.ParseExact(tempOperationEnd, "HH:mm", null) - DateTime.ParseExact(ContractEndTime, "HH:mm", null)).TotalHours
                                      : 0;
                            }
                            else
                            {
                                tempMinutes = (DateTime.ParseExact(dataRaw.PartTimeEnd, "HH:mm", null) - DateTime.ParseExact(ContractEndTime, "HH:mm", null)).TotalMinutes;
                                regularPipeFixerOvertimeHours +=
                                    (tempMinutes >= 30 && tempMinutes < 60)
                                    ? 0.5
                                    : (tempMinutes >= 60)
                                      ? (DateTime.ParseExact(dataRaw.PartTimeEnd, "HH:mm", null) - DateTime.ParseExact(ContractEndTime, "HH:mm", null)).TotalHours
                                      : 0;
                            }

                        }
                        else
                        {
                            regularPipeFixerOvertimeHours += 0;
                        }

                        #region 0.5 round off
                        if (regularOperatorOvertimeHours % 0.5 != 0)
                        {
                            regularOperatorOvertimeHours = Convert.ToDouble(regularOperatorOvertimeHours.ToString("F1"));

                            var tempHours = regularOperatorOvertimeHours * 10;

                            if (tempHours % 10 > 5)
                            {
                                tempHours -= tempHours % 10;
                                tempHours = tempHours / 10;
                                tempHours = tempHours + 0.5;
                            }
                            else if (tempHours % 10 < 5 && tempHours % 10 > 0)
                            {
                                tempHours -= tempHours % 10;
                                tempHours = tempHours / 10;
                            }
                            else
                            {
                                tempHours = tempHours / 10;
                            }

                            regularOperatorOvertimeHours = tempHours;
                        }

                        if (regularPipeFixerOvertimeHours % 0.5 != 0)
                        {
                            regularPipeFixerOvertimeHours = Convert.ToDouble(regularPipeFixerOvertimeHours.ToString("F1"));

                            var tempHours = regularPipeFixerOvertimeHours * 10;

                            if (tempHours % 10 > 5)
                            {
                                tempHours -= tempHours % 10;
                                tempHours = tempHours / 10;
                                tempHours = tempHours + 0.5;
                            }
                            else if (tempHours % 10 < 5 && tempHours % 10 > 0)
                            {
                                tempHours -= tempHours % 10;
                                tempHours = tempHours / 10;
                            }
                            else
                            {
                                tempHours = tempHours / 10;
                            }

                            regularPipeFixerOvertimeHours = tempHours;
                        }

                        if (AdditionalOperatorOvertimeHours % 0.5 != 0)
                        {
                            AdditionalOperatorOvertimeHours = Convert.ToDouble(AdditionalOperatorOvertimeHours.ToString("F1"));

                            var tempHours = AdditionalOperatorOvertimeHours * 10;

                            if (tempHours % 10 > 5)
                            {
                                tempHours -= tempHours % 10;
                                tempHours = tempHours / 10;
                                tempHours = tempHours + 0.5;
                            }
                            else if (tempHours % 10 < 5 && tempHours % 10 > 0)
                            {
                                tempHours -= tempHours % 10;
                                tempHours = tempHours / 10;
                            }
                            else
                            {
                                tempHours = tempHours / 10;
                            }

                            AdditionalOperatorOvertimeHours = tempHours;
                        }

                        if (AdditionalPipeFixerOvertimeHours % 0.5 != 0)
                        {
                            AdditionalPipeFixerOvertimeHours = Convert.ToDouble(AdditionalPipeFixerOvertimeHours.ToString("F1"));

                            var tempHours = AdditionalPipeFixerOvertimeHours * 10;

                            if (tempHours % 10 > 5)
                            {
                                tempHours -= tempHours % 10;
                                tempHours = tempHours / 10;
                                tempHours = tempHours + 0.5;
                            }
                            else if (tempHours % 10 < 5 && tempHours % 10 > 0)
                            {
                                tempHours -= tempHours % 10;
                                tempHours = tempHours / 10;
                            }
                            else
                            {
                                tempHours = tempHours / 10;
                            }

                            AdditionalPipeFixerOvertimeHours = tempHours;
                        }
                        #endregion
                    }

                    double OPOvertimeQty = regularOperatorOvertimeHours * 2;
                    double AdditionalOPOvertimeQty = AdditionalOperatorOvertimeHours * 2;

                    double PFOvertimeQty = regularPipeFixerOvertimeHours * 2;
                    double AdditionalPFOvertimeQty = AdditionalPipeFixerOvertimeHours * 2;

                    int OPOvertimeCounter = 1;
                    int PFOvertimeCounter = 1;
                    for (int i = 0; i < result2.Count; i++)
                    {
                        string Quantity = result2[i]["Quantity"]?.ToString();

                        string Description = result2[i]["Item_Description"]?.ToString();

                        if ((result2[i]["Item_Type_EN"]?.ToString() == "Operator Overtime" || result2[i]["Item_Type_EN"]?.ToString() == "Pipe-fixer Overtime"))
                        {
                            if (result2[i]["Item_Type_EN"]?.ToString() == "Operator Overtime")
                            {
                                Quantity = (OPOvertimeCounter == 1) ? OPOvertimeQty.ToString() : AdditionalOPOvertimeQty.ToString();
                                Description = ((OPOvertimeCounter == 1) ? "" : "(Add.) ") + Description;
                                OPOvertimeCounter++;
                            }

                            if (result2[i]["Item_Type_EN"]?.ToString() == "Pipe-fixer Overtime")
                            {
                                Quantity = (PFOvertimeCounter == 1) ? PFOvertimeQty.ToString() : AdditionalPFOvertimeQty.ToString();
                                Description = ((PFOvertimeCounter == 1) ? "" : "(Add.) ") + Description;
                                PFOvertimeCounter++;
                            }
                        }

                        bool AddEntry = true;
                        if (result2[i]["Item_Type_EN"]?.ToString() == "Cancel Order")
                        {
                            if (result2[i]["Pump_Cancellation"]?.ToString() == "0")
                            {
                                AddEntry = false;
                            }
                            else if (result2[i]["Pump_Cancellation"]?.ToString() == "1")
                            {
                                if (!result2[i]["Item_number"].ToString().Contains("CANCELAF"))
                                {
                                    AddEntry = false;
                                }
                                else if (result2[i]["Item_number"].ToString().Contains("CANCELAF"))
                                {
                                    AddEntry = true;
                                }
                                else
                                {
                                    AddEntry = false;
                                }

                            }
                            else if (result2[i]["Pump_Cancellation"]?.ToString() == "2")
                            {
                                if (!result2[i]["Item_number"].ToString().Contains("CANCELBE"))
                                {
                                    AddEntry = false;
                                }
                                else if (result2[i]["Item_number"].ToString().Contains("CANCELBE"))
                                {
                                    AddEntry = true;
                                }
                                else
                                {
                                    AddEntry = false;
                                }
                            }
                        }

                        if (AddEntry)
                        {
                            if (Convert.ToInt32(Quantity) > 0)
                            {
                                invoiceList.Add(new InvoiceMaster()
                                {
                                    Invoice_Item_Price = result2[i]["Item_Price"]?.ToString(),
                                    Invoice_Item_Quantity = Quantity,
                                    Invoice_Item_Type = "Ticket",
                                    Invoice_Item_Description = Description,
                                    Item = result2[i]["OrderItem_Id"]?.ToString(),
                                    Status = "System",
                                    Ticket = result2[i]["Ticket_no"]?.ToString()
                                });
                            }
                        }
                    }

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

                    return new AddUpdateDelete() { Status = true, Message = Resource.Submitted_successfully, Data = result.FirstOrDefault()["Id"]?.ToString() };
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

    }
}
