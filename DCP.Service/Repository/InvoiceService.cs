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
using DCP.Utility.Resources;

namespace DCP.Service.Repository
{
    public class InvoiceService : IInvoiceService
    {
        private readonly ISqlFunction sqlFunction;
        private readonly IFormAPIRepository formAPIRepository;

        public InvoiceService(ISqlFunction sqlFunction, IFormAPIRepository formAPIRepository)
        {
            this.sqlFunction = sqlFunction;
            this.formAPIRepository = formAPIRepository;
        }

        public async Task<AddUpdateDelete> GetAllCustomers()
        {
            try
            {
                string sqlQuery = $@"select f.* from Client_Master_1924 f";

                var result = await sqlFunction.ExecuteSqlQuery(sqlQuery);
                if (result.Count() > 0)
                {
                    return new AddUpdateDelete() { Status = true, Message = AppMessage.Success, Data = result.ToList() };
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

        public async Task<AddUpdateDelete> GetInvoiceHeaderDetails(InvoicePDFFGModel model)
        {
            try
            {
                string InvoiceIds = "";
                model.items.ForEach(item => {
                    InvoiceIds += "," + item.Invoice_Item_Id;
                });
                InvoiceIds = InvoiceIds.Substring(1, InvoiceIds.Length - 1);

                if (InvoiceIds.Length > 0)
                {
                    string sqlQuery = $@"declare @tickets varchar(max)
set @tickets = (select stuff((select distinct ',' + inv.Ticket from Invoice_master_1979 inv where Id in ({InvoiceIds}) for xml path('')), 1, 1, ''))
select f.Contract_Ref, f.Contact_Person_Fax, f.Contact_Phone_Number, f.Customer_Contact_Person_Name, customer.Customer_No, customer.Customer_Name,
                                    user_m.English_Name as 'Sales_Person', f.Site_Name, f.Site_Address
									, case when (@tickets is not null and @tickets <> '') then (select stuff((select ',' + Purchase_Order_Number from Ticket_Master_1926 where Purchase_Order_Number is not null and Purchase_Order_Number <> '' and Id in (select cast(Item as Integer) from dbo.SplitString(@tickets,',')) for xml path('')), 1,1, '')) else '' end as 'Purchase_Order'
                                    , f.Payment_Term
									from Contract_1922 f
                                    left join Client_Master_1924 customer on customer.Id = f.Customer_Company
                                    left join UsersMaster_1938 user_m on user_m.Id = f.Sales_Person
									where f.Id = {model.invoice.Contract_Id}";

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

        public async Task<AddUpdateDelete> GetInvoiceClientEndorseDetails(string ContractId)
        {
            try
            {
                string sqlQuery = $@"select ord.Number_of_part_time, 
									f.Stone_Quantity,
									f.Client_remark,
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
									join Ticket_Operator_Report_1947 opr on opr.Ticket_Id = f.Ticket_Id
                                    left join UsersMaster_1938 um on um.Id = ord.Operator_Name
									left join Machine_master_1925 machine on machine.Id = ord.Pump_number
									left join Pump_type_1927 pt on pt.Id = ord.Pump_category
									left join Ticket_part_time_1944 part on part.Ticket_Id = f.Ticket_Id
									where f.Ticket_Id in (select cast(ITEM as Integer) from dbo.SplitString((select stuff((select ',' + Cast(Id as varchar) from Ticket_Master_1926 where Contract_No = {ContractId} for xml path('')),1,1, '')), ','))";

                var result = await sqlFunction.ExecuteSqlQuery(sqlQuery);
                if (result.Count() > 0)
                {
                    return new AddUpdateDelete() { Status = true, Message = AppMessage.Success, Data = result.ToList() };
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

        public async Task<AddUpdateDelete> GetAllContractsByClient(string ClientId)
        {
            try
            {
                string sqlQuery = $@"select * from Contract_1922 where Customer_Company = {ClientId}";

                var result = await sqlFunction.ExecuteSqlQuery(sqlQuery);
                if (result.Count() > 0)
                {
                    return new AddUpdateDelete() { Status = true, Message = AppMessage.Success, Data = result.ToList() };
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

        public async Task<AddUpdateDelete<List<IDictionary<string, object>>>> GetAllPipeDetailItems(GenerateDynamicFormData data, string ContractId)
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

                string strSql = $@"declare @PageSize int={PageSize} ,  @PageNumber int={PageNumber} ; with formdata as (
                                     select 'Month' as 'Rate_By', 1 as 'Quantity', it.Item_Type as 'Item_Type_TM', p.* from Contract_Quotation_1931 p
                                    join Item_type_master_1956 it on it.Id = p.Item_type
                                    where p.Contract_Id = {ContractId} {(!string.IsNullOrEmpty(applyFilterQuery) ? " and " + applyFilterQuery : "")}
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

        public async Task<AddUpdateDelete<List<IDictionary<string, object>>>> GetAllInvoiceItems(GenerateDynamicFormData data, string customer, DateTime? fromDate, DateTime? toDate)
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

                string customerFilter = "";
                string DateFilter = "";

                if (!string.IsNullOrEmpty(customer))
                {
                    customerFilter = $@"client.Id = '{customer}'";
                }

                if (fromDate != null || toDate != null)
                {
                    if (fromDate != null && toDate == null){
                        DateFilter = $@"cast(created_at as date) >= '{fromDate?.ToString("yyyy-MM-dd")}'";
                    }

                    if (toDate != null && fromDate == null)
                    {
                        DateFilter = $@"cast(created_at as date) <= '{toDate?.ToString("yyyy-MM-dd")}'";
                    }

                    if (toDate != null && fromDate != null)
                    {
                        DateFilter = $@"(cast(created_at as date) >= '{fromDate?.ToString("yyyy-MM-dd")}' and cast(created_at as date) <= '{toDate?.ToString("yyyy-MM-dd")}')";
                    }
                }
                if (!string.IsNullOrEmpty(customerFilter))
                {
                    applyFilterQuery = (string.IsNullOrEmpty(applyFilterQuery)) ? applyFilterQuery = customerFilter : applyFilterQuery += " and " + customerFilter;
                }
                

                string strSql = $@"declare @PageSize int={PageSize} ,  @PageNumber int={PageNumber} ; with formdata as (
                                    select ticket.formGroupKey as 'formGroupKey', f.Invoice_Item_Type, machine.Pump_Number, cont.Site_Name, f.Id as 'InvoiceId', f.Status, isnull(client.Id, '') as 'Customer_Id', isnull(client.Customer_Name, '') as 'Customer_Name', cont.Contract_Ref, cont.Id as 'Contract_Id', Ticket.Id as 'TicketId',
                                    case when (it.Item_Type is null) then (select itm.Item_Type from Contract_Quotation_1931 temp join Item_type_master_1956 itm on itm.Id = temp.Item_type where temp.Id = f.Item) else it.Item_Type end as 'Item_Type', ticket.Start_Date as 'TicketDate', ticket.Ticket_No, 
                                    pipe.Id,
									case when (pipe.Item_name is null) then (select temp.Item_number from Contract_Quotation_1931 temp where temp.Id = f.Item) else pipe.Item_name end as 'Item_name',
									f.Invoice_Item_Description as Item_description,
									case when (pipe.Item_category is null) then (select temp.Item_type from Contract_Quotation_1931 temp where temp.Id = f.Item) else pipe.Item_category end as 'Item_category',
									f.Invoice_Item_Price as 'Item_Price', f.Invoice_Item_Quantity as  Quantity, 
									case when (pipe.UM is null) then (select temp.Item_Unit from Contract_Quotation_1931 temp where temp.Id = f.Item) else pipe.UM end as 'UM',
									
									cont.Discount as 'Discount',
									 
									f.created_at, f.updated_at, f.created_by, f.updated_by, pipe.Order_Details_Id
                                    from Invoice_master_1979 f
                                    
                                    join Ticket_Master_1926 ticket on ticket.Id = f.Ticket
									join Ticket_Order_Details_1941 ord on ord.Ticket_Id = ticket.Id
									left join Pipe_details_1942 pipe on pipe.Id = f.Item
                                    left join Item_type_master_1956 it on it.Id = pipe.Item_category
                                    join Contract_1922 cont on cont.Id = Ticket.Contract_No
                                    left join Client_Master_1924 client on client.Id = cont.Customer_Company
									left join Machine_master_1925 machine on machine.Id = ord.Pump_number
                                        {(!string.IsNullOrEmpty(applyFilterQuery) ? " where " + applyFilterQuery : "")}
                                    union all
                                    select null as 'formGroupKey', f.Invoice_Item_Type, null as 'Pump_Number', cont.Site_Name, f.Id as 'InvoiceId', f.Status, isnull(client.Id, '') as 'Customer_Id', isnull(client.Customer_Name, '') as 'Customer_Name', cont.Contract_Ref, cont.Id as 'Contract_Id', null as 'TicketId', it.Item_Type, null as 'TicketDate', null as 'Ticket_No' , 
                                    pipe.Id, pipe.Item_number as 'Item_name', f.Invoice_Item_Description as Item_description, pipe.Item_type as 'Item_category', case when f.Invoice_Item_Rate_By = 'Day' then pipe.Item_Day_Rate else pipe.Item_Month_Rate end as 'Item_Price', f.Invoice_Item_Quantity as 'Quantity', pipe.Item_Unit as 'UM', cont.Discount as 'Discount', f.created_at, f.updated_at, f.created_by, f.updated_by, null as 'Order_Details_Id'
                                    from Invoice_master_1979 f
                                    join Contract_Quotation_1931 pipe on pipe.Id = f.Quotation_Item_Id
                                    join Item_type_master_1956 it on it.Id = pipe.Item_type
                                    join Contract_1922 cont on cont.Id = pipe.Contract_Id
                                    left join Client_Master_1924 client on client.Id = cont.Customer_Company
                                        {(!string.IsNullOrEmpty(applyFilterQuery) ? " where " + applyFilterQuery : "")}
                                    )
                                    Select COUNT(*) OVER() total_records,@PageSize size, @PageNumber as 'page',*, ((Item_Price*Quantity)-Discount) as 'Total' from formdata {(!string.IsNullOrEmpty(DateFilter) ? " where " + DateFilter : "")} ORDER BY {column} {dir} OFFSET @PageSize * (@PageNumber - 1) ROWS   FETCH NEXT @PageSize ROWS ONLY OPTION(RECOMPILE);";

                var listresult = await sqlFunction.ExecuteSqlQuery(strSql);
                
                return new AddUpdateDelete<List<IDictionary<string, object>>>() { Status = true, Data = listresult };

            }
            catch (Exception ex)
            {
                return new AddUpdateDelete<List<IDictionary<string, object>>>() { Status = false, Message = ex.Message };
            }
        }

        public async Task<AddUpdateDelete<List<IDictionary<string, object>>>> GetAllInvoicePdf(GenerateDynamicFormData data)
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
                            else if (item.field == "Customer_Name")
                            {
                                string filter = "client.[" + item.field + "] like N'%" + item.value + "%'";
                                applyFilter.Add(filter);
                            }
                            else if (item.field == "Contract_Ref")
                            {
                                string filter = "contract.[" + item.field + "] like N'%" + item.value + "%'";
                                applyFilter.Add(filter);
                            }
                            else if (item.field == "Site_Name")
                            {
                                string filter = "contract.[" + item.field + "] like N'%" + item.value + "%'";
                                applyFilter.Add(filter);
                            }
                            else if (item.field == "English_Name")
                            {
                                string filter = "um.[" + item.field + "] like N'%" + item.value + "%'";
                                applyFilter.Add(filter);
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

                string strSql = $@"declare @PageSize int={PageSize} ,  @PageNumber int={PageNumber} ; with formdata as (
                                    select f.*, um.English_Name, contract.Contract_Ref, client.Customer_Name, contract.Site_Name from Invoice_PDF_Master_1980 f
                                    join UsersMaster_1938 um on um.User_Name = f.Created_By_User_Id
                                    join Contract_1922 contract on contract.Id = f.Contract_Id
                                    left join Client_Master_1924 client on client.Id = contract.Customer_Company 
                                    {(!string.IsNullOrEmpty(applyFilterQuery) ? " where " + applyFilterQuery : "")}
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

        public async Task<AddUpdateDelete> GetSingleInvoiceItem(string id)
        {
            try
            {
                string strSql = $@"with formdata as (select f.Invoice_Item_Type, machine.Pump_Number, cont.Site_Name, f.Id as 'InvoiceId', f.Status, client.Id as 'Customer_Id', client.Customer_Name, cont.Contract_Ref, cont.Id as 'Contract_Id', Ticket.Id as 'TicketId',
                                    case when (it.Item_Type is null) then (select itm.Item_Type from Contract_Quotation_1931 temp join Item_type_master_1956 itm on itm.Id = temp.Item_type where temp.Id = f.Item) else it.Item_Type end as 'Item_Type', ticket.created_at as 'TicketDate', ticket.Ticket_No, 
                                    pipe.Id,
									case when (pipe.Item_name is null) then (select temp.Item_number from Contract_Quotation_1931 temp where temp.Id = f.Item) else pipe.Item_name end as 'Item_name',
									f.Invoice_Item_Description as Item_description,
									case when (pipe.Item_category is null) then (select temp.Item_type from Contract_Quotation_1931 temp where temp.Id = f.Item) else pipe.Item_category end as 'Item_category',
									f.Invoice_Item_Price as 'Item_Price', f.Invoice_Item_Quantity as  Quantity, 
									case when (pipe.UM is null) then (select temp.Item_Unit from Contract_Quotation_1931 temp where temp.Id = f.Item) else pipe.UM end as 'UM',
									
									case when (pipe.Discount is null) then (select temp.Discount from Contract_Quotation_1931 temp where temp.Id = f.Item) else pipe.Discount end as 'Discount',
									 
									pipe.created_at, pipe.updated_at, pipe.created_by, pipe.updated_by, pipe.Order_Details_Id
                                    ,f.Invoice_Item_Rate_By                                    
                                    from Invoice_master_1979 f
                                    
                                    join Ticket_Master_1926 ticket on ticket.Id = f.Ticket
									join Ticket_Order_Details_1941 ord on ord.Ticket_Id = ticket.Id
									left join Pipe_details_1942 pipe on pipe.Id = f.Item
                                    left join Item_type_master_1956 it on it.Id = pipe.Item_category
                                    join Contract_1922 cont on cont.Id = Ticket.Contract_No
                                    left join Client_Master_1924 client on client.Id = cont.Customer_Company
									left join Machine_master_1925 machine on machine.Id = ord.Pump_number
                                    union all
                                    select f.Invoice_Item_Type, null as 'Pump_Number', cont.Site_Name, f.Id as 'InvoiceId', f.Status, client.Id as 'Customer_Id', client.Customer_Name, cont.Contract_Ref, cont.Id as 'Contract_Id', null as 'TicketId', it.Item_Type, null as 'TicketDate', null as 'Ticket_No' , 
                                    pipe.Id, pipe.Item_number as 'Item_name', f.Invoice_Item_Description as Item_description, pipe.Item_type as 'Item_category', case when f.Invoice_Item_Rate_By = 'Day' then pipe.Item_Day_Rate else pipe.Item_Month_Rate end as 'Item_Price', f.Invoice_Item_Quantity as 'Quantity', pipe.Item_Unit as 'UM', pipe.Discount, pipe.created_at, pipe.updated_at, pipe.created_by, pipe.updated_by, null as 'Order_Details_Id'
                                    ,f.Invoice_Item_Rate_By 
                                    from Invoice_master_1979 f
                                    join Contract_Quotation_1931 pipe on pipe.Id = f.Quotation_Item_Id
                                    join Item_type_master_1956 it on it.Id = pipe.Item_type
                                    join Contract_1922 cont on cont.Id = pipe.Contract_Id
                                    left join Client_Master_1924 client on client.Id = cont.Customer_Company)
									select * from formdata
                                    where InvoiceId = {id}";

                var listresult = await sqlFunction.ExecuteSqlQuery(strSql);
                if (listresult.Count() > 0)
                {
                    return new AddUpdateDelete() { Status = true, Data = listresult.FirstOrDefault() };
                }

                return new AddUpdateDelete() { Status = false };

            }
            catch (Exception ex)
            {
                return new AddUpdateDelete() { Status = false, Message = ex.Message };
            }
        }

        public async Task<AddUpdateDelete> GenerateInvoiceNumber()
        {
            try
            {
                string strSql = $@"select case when (max(Id) is null) then 0 else max(Id) end as 'MaxItem' from Invoice_PDF_Master_1980";

                var result = (await sqlFunction.ExecuteSqlQuery(strSql)).FirstOrDefault();

                string invoice_no = "INV-" + (Convert.ToInt32(result["MaxItem"]) + 1).ToString().PadLeft(8, '0');

                return new AddUpdateDelete() { Status = true, Data = invoice_no };

            }
            catch (Exception ex)
            {
                return new AddUpdateDelete() { Status = false, Message = ex.Message };
            }
        }

        public async Task<AddUpdateDelete> DeleteInvoiceRows(string Ids)
        {
            try
            {
                string strSql = $@"Delete from Invoice_master_1979 where Id in ({Ids}) and Invoice_Item_Type = 'Quotation'";

                var result = await sqlFunction.ExecuteSqlCommandQuery(strSql);

                if (result > 0)
                {
                    return new AddUpdateDelete() { Status = true, Message = Resource.Items_delete_successfully };
                }
                else
                {
                    return new AddUpdateDelete() { Status = false, Message = Resource.items_not_deleted };
                }
                

            }
            catch (Exception ex)
            {
                return new AddUpdateDelete() { Status = false, Message = ex.Message };
            }
        }

        public async Task<AddUpdateDelete> DeleteInvoicePdfRows(string Ids)
        {
            try
            {
                string strSql = $@"Delete from Invoice_PDF_Master_1980 where Id in ({Ids})
                                    select * from Invoice_PDF_Item_Master_1981 where Pdf_Id in ({Ids})";

                var result = await sqlFunction.ExecuteSqlCommandQuery(strSql);

                if (result > 0)
                {
                    return new AddUpdateDelete() { Status = true, Message = Resource.Items_delete_successfully };
                }
                else
                {
                    return new AddUpdateDelete() { Status = false, Message = Resource.items_not_deleted };
                }


            }
            catch (Exception ex)
            {
                return new AddUpdateDelete() { Status = false, Message = ex.Message };
            }
        }


        public async Task<AddUpdateDelete> CreateNewInvoicePDf(InvoicePDFFGModel model)
        {
            try
            {
                Form_DataTable dataTable = new Form_DataTable();
                dataTable.action = (int)FormAction.Save;
                dataTable.formId = (int)FormSetting.InvoicePDFMaster;
                dataTable.formfieldDataListTemp = CustomMethods.ConvertDicToNameValuePair(model.invoice.ToDictionary());
                dataTable.formGroupKey = Guid.NewGuid().ToString();

                var formResult = (await formAPIRepository.GeneratedFormData(dataTable)).Data;
                
                List<string> requestList = new List<string>();
                List<string> formGroupKeyListTemp = new List<string>();

                model.items.ForEach(template =>
                {
                    template.Pdf_Id = formResult.Id.ToString();
                    requestList.Add(CustomMethods.ConvertDicToNameValuePair(template.ToDictionary()));
                    formGroupKeyListTemp.Add(Guid.NewGuid().ToString());
                });

                Form_DataTable request = new Form_DataTable();
                request.action = (int)FormAction.Save;
                request.formId = (int)FormSetting.InvoicePDFItemMaster;
                request.formfieldDataListTempList = requestList.ToArray();
                request.formGroupKeyListTemp = formGroupKeyListTemp.ToArray();
                var formResult2 = (await formAPIRepository.BulkGeneratedFormData(request)).Data;

                return new AddUpdateDelete() { Status = true, Message = AppMessage.Success };

            }
            catch (Exception ex)
            {
                return new AddUpdateDelete() { Status = false, Message = ex.Message };
            }
        }


        public async Task<AddUpdateDelete> UpdateInvoiceStatus(string id, string Status)
        {
            try
            {
                string strSql = $@"update Invoice_master_1979 set Status = '{Status}' where Id = {id}";

                var result = await sqlFunction.ExecuteSqlCommandQuery(strSql);
                if (result > 0)
                {
                    return new AddUpdateDelete() { Status = true, Data = "Success" };
                }

                return new AddUpdateDelete() { Status = false };

            }
            catch (Exception ex)
            {
                return new AddUpdateDelete() { Status = false, Message = ex.Message };
            }
        }

        public async Task<AddUpdateDelete> UpdateInvoiceItem(InvoiceMaster model, string Status, string ItemType)
        {
            try
            {
                string strSql = "";

                if (ItemType == "Quotation")
                {
                    strSql = $@"update Invoice_master_1979 set Status = '{Status}', Invoice_Item_Quantity = '{model.Invoice_Item_Quantity}', Invoice_Item_Description = N'{model.Invoice_Item_Description}' where Id = {model.Id}
                                   update Contract_Quotation_1931 set Item_{model.Invoice_Item_Rate_By}_Rate = '{model.Invoice_Item_Price}' where Id = {model.Quotation_Item_Id}";

                }
                else
                {
                    strSql = $@"update Invoice_master_1979 set Status = '{Status}', Invoice_Item_Quantity = '{model.Invoice_Item_Quantity}', Invoice_Item_Price = '{model.Invoice_Item_Price}', Invoice_Item_Description = N'{model.Invoice_Item_Description}' where Id = {model.Id}";

                }

                var result = await sqlFunction.ExecuteSqlCommandQuery(strSql);
                if (result > 0)
                {
                    return new AddUpdateDelete() { Status = true, Data = "Success" };
                }

                return new AddUpdateDelete() { Status = false };

            }
            catch (Exception ex)
            {
                return new AddUpdateDelete() { Status = false, Message = ex.Message };
            }
        }

        public async Task<AddUpdateDelete> CreateInvoice(List<InvoiceMaster> model)
        {
            try
            {

                List<string> requestList = new List<string>();
                List<string> formGroupKeyListTemp = new List<string>();

                model.ForEach(template =>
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

                if (formResult.res == 1)
                {
                    return new AddUpdateDelete() { Status = true, Message = AppMessage.Success, Data = formResult.Id };
                }
                else
                {
                    return new AddUpdateDelete() { Status = false, Message = AppMessage.SomeInternalError };
                }
            }
            catch (Exception ex)
            {
                return new AddUpdateDelete() { Status = false };
            }
        }
    }
}
