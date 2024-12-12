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
using DCP.DTO.Whatsapp;
using DCP.Utility.Resources;

namespace DCP.Service.Repository
{
    public class AdminService : IAdminService
    {
        private readonly ISqlFunction sqlFunction;
        private readonly IFormAPIRepository formAPIRepository;
        private readonly IWhatsappService whatsappService;

        public AdminService(ISqlFunction sqlFunction, IFormAPIRepository formAPIRepository, IWhatsappService whatsappService)
        {
            this.sqlFunction = sqlFunction;
            this.formAPIRepository = formAPIRepository;
            this.whatsappService = whatsappService;
        }



        #region Admin User validation Check

        public async Task<AddUpdateDelete> GetUser(string userName)
        {
            try
            {
                string sqlQuery = $@"select u.*,STUFF((SELECT ',' + R.Role_Name FROM RoleMaster_1940 AS R WHERE Id in (SELECT CAST(Item AS INTEGER)
                                        FROM dbo.SplitString(u.Role_Id, ',')) FOR XML PATH('') ) ,1,1,'') as Role_Name  from UsersMaster_1938 u where u.User_Name='{userName}'";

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


        public async Task<AddUpdateDelete<List<IDictionary<string, object>>>> GetItemMaster(GenerateDynamicFormData data)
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
                    column = "Id";
                    dir = "asc";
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
                                    select it.Item_Type as 'ItemType', it.Item_Type_EN, f.* from Item_master_1955 f
                                    join Item_type_master_1956 it on it.Id = f.Item_type {(!string.IsNullOrEmpty(applyFilterQuery) ? " where " + applyFilterQuery : "")}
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

        public async Task<AddUpdateDelete<List<IDictionary<string, object>>>> GetContractMasterList(GenerateDynamicFormData data)
        {
            try
            {
                Dictionary<string, string> filters = new Dictionary<string, string>() {
                    { "Contract_Status","f.Contract_Status"},
                    { "Customer_Name","client.Customer_Name"},
                    { "Contract_Ref","f.Contract_Ref"},
                    { "Site_Name","f.Site_Name"},
                    { "Contract_Start_Date","f.Contract_Start_Date"},
                    { "Contract_End_Date","f.Contract_End_Date"},
                    { "Sales_Person","user_m.English_Name"},
                    { "created_at","f.created_at"},
                    { "updated_at","f.updated_at"},
                    { "updated_by","user_m_2.English_Name"},
                };

                string column = "", dir = "";
                if (data.sorters != null && data.sorters.Count() > 0)
                {
                    column = data.sorters.FirstOrDefault().field;
                    dir = data.sorters.FirstOrDefault().dir;
                }
                else
                {
                    column = "Id";
                    dir = "asc";
                }

                List<string> applyFilter = new List<string>();

                if (data.filter != null)
                {
                    if (filters.Any(x => x.Key == data.filter.field) && !string.IsNullOrEmpty(data.filter.value))
                    {
                        if (data.filter.field == "created_at" || data.filter.field == "updated_at" || data.filter.field == "Contract_Start_Date" || data.filter.field == "Contract_End_Date")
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
                            if (item.field == "created_at" || item.field == "updated_at" || item.field == "Contract_Start_Date" || item.field == "Contract_End_Date")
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

                string strSql = $@"declare @PageSize int={PageSize} ,  @PageNumber int={PageNumber} ; with formdata as (
                                    select f.Id, f.formGroupKey, isnull(client.Customer_Name, '') as 'Customer_Name', f.Contract_Ref, f.Site_Name, f.Contract_Start_Date, f.Contract_End_Date, user_m.English_Name as 'Sales_Person', f.Contract_Status, f.created_at, f.created_by, user_m_2.English_Name as 'updated_by'  from Contract_1922 f
                                    left join Client_Master_1924 client on client.Id = f.Customer_Company
                                    left join UsersMaster_1938 user_m on user_m.Id = f.Sales_Person
                                    left join UsersMaster_1938 user_m_2 on user_m_2.Id = f.Updated_User_Id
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


        public async Task<AddUpdateDelete<List<IDictionary<string, object>>>> GetAllContractMasterList()
        {
            try
            {
                string strSql = $@"select client.Customer_Name, f.Contract_Ref, f.Site_Name, f.Contract_Start_Date, f.Contract_End_Date, user_m.English_Name as 'Sales_Person', f.Contract_Status, f.created_at, user_m_2.English_Name as 'updated_by'  from Contract_1922 f
                                    left join Client_Master_1924 client on client.Id = f.Customer_Company
                                    left join UsersMaster_1938 user_m on user_m.Id = f.Sales_Person
                                    left join UsersMaster_1938 user_m_2 on user_m_2.Id = f.Updated_User_Id
                                    order by f.created_at desc";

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

        public async Task<AddUpdateDelete> GetUserByEmail(string email)
        {
            try
            {
                string sqlQuery = $@"select user_m.Id,user_m.formId,user_m.formGroupKey,user_m.[created_at],user_m.[updated_at],user_m.[created_by],user_m.[updated_by],[USER_NAME],                [USER_EMAIL],[USER_PHONE],[USER_UID],[USER_SOURCE],[IS_ACTIVE],[IS_EMAIL_VERIFIED],
                                [IS_PHONE_VERIFIED],[USER_ROLE],user_role.[ROLE_NAME],[PROFILE_STATUS]
                                from USER_MASTER_1921 user_m 
                                left join [dbo].[USER_ROLE_1924] user_role on user_role.Id=user_m.[USER_ROLE]
                                where [USER_EMAIL]=N'{email}'";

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

        public async Task<AddUpdateDelete> GetUserByPhone(string phone)
        {
            try
            {
                string sqlQuery = $@"select user_m.Id,user_m.formId,user_m.formGroupKey,user_m.[created_at],user_m.[updated_at],user_m.[created_by],user_m.[updated_by],[USER_NAME],                [USER_EMAIL],[USER_PHONE],[USER_UID],[USER_SOURCE],[IS_ACTIVE],[IS_EMAIL_VERIFIED],
                                [IS_PHONE_VERIFIED],[USER_ROLE],user_role.[ROLE_NAME],[PROFILE_STATUS]
                                from USER_MASTER_1921 user_m 
                                left join [dbo].[USER_ROLE_1924] user_role on user_role.Id=user_m.[USER_ROLE]
                                where [USER_PHONE]=N'{phone}'";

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

        public async Task<AddUpdateDelete> CopyContract(string ContractId)
        {
            try
            {
                int newContractId = 0;
                string sqlQuery = $@"select * from Contract_1922 where Id = '{ContractId}'";
                var currentContract = await sqlFunction.ExecuteSqlQuery(sqlQuery);

                currentContract[0]["Site_Name"] = currentContract[0]["Site_Name"] + " (Copy)";

                Form_DataTable dataTable = new Form_DataTable();
                dataTable.action = (int)FormAction.Save;
                dataTable.formId = (int)FormSetting.ContractForm;
                dataTable.formfieldDataListTemp = CustomMethods.ConvertDicToNameValuePair(currentContract.FirstOrDefault());
                dataTable.formGroupKey = Guid.NewGuid().ToString();

                var formResult = (await formAPIRepository.GeneratedFormData(dataTable)).Data;

                if (formResult.res == 1)
                {
                    newContractId = formResult.Id;
                    string newContractNo = "CR" + newContractId.ToString().PadLeft(5, '0');

                    var query = "update Contract_1922 set Contract_Ref = '" + newContractNo + "' where Id='" + newContractId + "';";
                    var tempResult = await sqlFunction.ExecuteSqlCommandQuery(query);
                }

                if (newContractId > 0)
                {

                    GenerateDynamicFormData reqRecord = new GenerateDynamicFormData()
                    {
                        action = 32,
                        formId = (int)FormSetting.ContractQuotationForm,
                        filter = new FilterDTO() { field = "Contract_Id", type = "=", value = ContractId.ToString() }
                    };
                    var templatesItemsResult = (await formAPIRepository.GetFormRecordList(reqRecord)).Data;
                    if (templatesItemsResult.data == null || templatesItemsResult.data.Count() == 0)
                    {
                        return new AddUpdateDelete() { Status = false, Message = "Template items not found" };
                    }

                    var templatesItems = templatesItemsResult.data;

                    List<string> requestList = new List<string>();
                    List<string> formGroupKeyListTemp = new List<string>();

                    templatesItems.ForEach(template =>
                    {
                        var excludeColumns = AppSettings.exclude_columns;
                        IDictionary<string, object> temp = new Dictionary<string, object>();
                        foreach (var key in template.Keys)
                        {
                            if (!excludeColumns.Any(x => x == key))
                            {
                                if ((key == "Template_Id") || (key == "Item_Type") && template.Keys.Any(x => x == key + "_Id"))
                                {
                                    temp[key] = template[key + "_Id"];
                                }
                                else
                                {
                                    temp[key] = template[key];
                                }

                            }
                        }
                        temp.Remove("Contract_Id");
                        temp.Add("Contract_Id", newContractId);

                        requestList.Add(CustomMethods.ConvertDicToNameValuePair(temp));
                        formGroupKeyListTemp.Add(Guid.NewGuid().ToString());
                    });

                    Form_DataTable request = new Form_DataTable();
                    request.action = (int)FormAction.Save;
                    request.formId = (int)FormSetting.ContractQuotationForm;
                    request.MasterFormId = (int)FormSetting.ContractForm;
                    request.IsMaxOneRecordPerUser = false;
                    request.MasterFormRow = newContractId.ToString();
                    request.formfieldDataListTempList = requestList.ToArray();
                    request.formGroupKeyListTemp = formGroupKeyListTemp.ToArray();
                    var formResult2 = (await formAPIRepository.BulkGeneratedFormData(request)).Data;

                    return new AddUpdateDelete() { Status = true, Message = "Success" };
                }
                else
                {
                    return new AddUpdateDelete() { Status = false, Message = "Failed" };
                }

            }
            catch (Exception ex)
            {
                return new AddUpdateDelete() { Status = false, Message = ex.Message };
            }
        }

        public async Task<AddUpdateDelete> GetSingleContract(string ContractId)
        {
            try
            {
                string sqlQuery = $@"select f.*, usr.Customer_Name from Contract_1922 f
                                        left join Client_Master_1924 usr on usr.Id = f.Customer_Company
                                        where f.Id = {ContractId}";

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

        public async Task<AddUpdateDelete> GetPipeDetailsByOrderDetailsId(string OrderDetailsId)
        {
            try
            {
                string sqlQuery = $@"declare @OrderDetailsId int = {OrderDetailsId};
                                    with cte as (select 
                                    im.Id, 
                                    im.Item_number,
                                    0 as Quantity,
                                    'N' as From_Pipe_Details
                                    from Item_master_1955 im
                                    join Item_type_master_1956 item_type on item_type.Id = im.Item_type
                                    where item_type.Item_type = N'配件 (泵喉租用)' and Item_number not in (select pd.Item_name from Pipe_details_1942 pd where pd.Order_Details_Id = @OrderDetailsId)
                                    union all
                                    select pd.Id, pd.Item_name as 'Item_number', pd.Quantity, 'Y' as From_Pipe_Details from Pipe_details_1942 pd where pd.Order_Details_Id = @OrderDetailsId)
									select * from cte order by Item_number";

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

        public async Task<AddUpdateDelete> UpdateContractPdfPath(string ContractId, string path)
        {
            try
            {
                string sqlQuery = $@"update Contract_1922 set Pdf_Path = '{path}' where Id = {ContractId}";

                var result = await sqlFunction.ExecuteSqlCommandQuery(sqlQuery);
                if (result > 0)
                {
                    return new AddUpdateDelete() { Status = true, Message = AppMessage.Success };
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

        public async Task<AddUpdateDelete> GetSingleContractDetailsForPdf(string ContractId, List<ContractQuotationItems> QuotationItems = null)
        {
            try
            {
                ContractPdfModel contractPdfModel = new ContractPdfModel();

                GenerateDynamicFormData reqRecord = new GenerateDynamicFormData()
                {
                    action = 32,
                    formId = (int)FormSetting.ContractForm
                };

                var ContractResult = (await formAPIRepository.GetFormRecordList(reqRecord)).Data;

                if (ContractResult.data == null || ContractResult.data.Count() == 0)
                {
                    return new AddUpdateDelete() { Status = false, Message = "Template items not found" };
                }

                var BasicInfo = ContractResult.data.FirstOrDefault(x => x["Id"].ToString() == ContractId);

                contractPdfModel.ContractTermsAndConditions = BasicInfo["Terms_Condition"]?.ToString();

                // map data to basic info
                ContractBasicInfo basicInfo = new ContractBasicInfo()
                {
                    Contact_Person_Email = BasicInfo["Contact_Person_Email"]?.ToString(),
                    Contact_Person_Fax = BasicInfo["Contact_Person_Fax"]?.ToString(),
                    Contact_Person_Name = BasicInfo["Customer_Contact_Person_Name"]?.ToString(),
                    Contact_Person_Phone = BasicInfo["Contact_Phone_Number"]?.ToString(),
                    Contract_End_Date = BasicInfo["Contract_End_Date"]?.ToString(),
                    Contract_Number = BasicInfo["Contract_Ref"]?.ToString(),
                    Contract_Start_Date = BasicInfo["Contract_Start_Date"]?.ToString(),
                    End_Time = BasicInfo["End_Time"]?.ToString(),
                    Id = BasicInfo["Id"]?.ToString(),
                    Operation_End_Time = BasicInfo["Operation_End_Time"]?.ToString(),
                    Operation_Start_Time = BasicInfo["Operation_Start_Time"]?.ToString(),
                    Payment_Term = BasicInfo["Payment_Term"]?.ToString(),
                    Sales_Person = BasicInfo["Sales_Person"]?.ToString(),
                    Sales_Phone = BasicInfo["Sales_Phone_Number"]?.ToString(),
                    Site_Location = BasicInfo["Site_Address"]?.ToString(),
                    Site_Name = BasicInfo["Site_Name"]?.ToString(),
                    Start_Time = BasicInfo["Start_Time"]?.ToString(),
                    Trailer_In_Time = BasicInfo["Trailer_In_Time"]?.ToString(),
                    Trailer_Out_Time = BasicInfo["Trailer_Out_Time"]?.ToString(),
                    Customer = BasicInfo["Customer_Company"]?.ToString()
                };

                contractPdfModel.BasicInfo = basicInfo;


                GenerateDynamicFormData reqRecord2 = new GenerateDynamicFormData()
                {
                    action = 32,
                    formId = (int)FormSetting.ContractQuotationForm,
                    filter = new FilterDTO() { field = "Contract_Id", type = "=", value = ContractId.ToString() }
                };
                var ItemsResult = (await formAPIRepository.GetFormRecordList(reqRecord2)).Data;
                if (!(ItemsResult.data == null || ItemsResult.data.Count() == 0))
                {
                    var Items = ItemsResult.data;

                    List<ContractQuotationItems> AllItems = new List<ContractQuotationItems>();

                    if (QuotationItems != null)
                    {
                        if (QuotationItems.Count > 0)
                        {
                            Items.ForEach(template =>
                            {
                                if (QuotationItems.Any(x => x.Id == template["Id"]?.ToString()))
                                {
                                    AllItems.Add(new ContractQuotationItems()
                                    {
                                        sequence = Convert.ToInt32(QuotationItems.FirstOrDefault(x => x.Id == template["Id"]?.ToString()).Item_Number),
                                        Id = template["Id"]?.ToString(),
                                        Item_Number = template["Item_Number"]?.ToString(),
                                        Item_Description = template["Item_Description"]?.ToString(),
                                        Work_item_Group = "",
                                        Discount = Convert.ToInt32(template["Discount"]?.ToString()).ToString(),
                                        Item_Day_Rate = Convert.ToDouble(template["Item_Day_Rate"]?.ToString()).ToString("N2"),
                                        Item_Month_Rate = Convert.ToDouble(template["Item_Month_Rate"]?.ToString()).ToString("N2"),
                                        Template = template["Template_Id"]?.ToString()
                                    });
                                }
                            });
                            AllItems = AllItems.OrderBy(x => x.sequence).ToList();
                            contractPdfModel.Items = AllItems;
                        }

                    }

                }

                return new AddUpdateDelete() { Status = true, Message = AppMessage.Success, Data = contractPdfModel };
            }
            catch (Exception ex)
            {
                return new AddUpdateDelete() { Status = false };
            }
        }

        public async Task<AddUpdateDelete> UpdateContractStatus(string ContractId, string Status)
        {
            try
            {
                string sqlQuery = $@"update Contract_1922 set Contract_Status = '{Status}' where Id = {ContractId}";

                var result = await sqlFunction.ExecuteSqlCommandQuery(sqlQuery);
                if (result > 0)
                {
                    return new AddUpdateDelete() { Status = true, Message = AppMessage.Success };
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

        public async Task<AddUpdateDelete> GetAccessibilityData(string role)
        {
            try
            {

                var tempSplit = role.Split(',');
                role = "";
                for (int i = 0; i < tempSplit.Length; i++)
                {
                    if (i == tempSplit.Length - 1)
                    {
                        role += "'" + tempSplit[i] + "'";
                    }
                    else
                    {
                        role += "'" + tempSplit[i] + "', ";
                    }

                }

                string sqlQuery = $@"select am.*, pm.Form_Id from Page_Accessibility_Master_1957 am
                                        join RoleMaster_1940 role_m on am.Role_Id = role_m.Id
                                        join Page_Master_1958 pm on pm.Id = am.Page_Id
                                        where role_m.Role_Name in ({role})";

                var result = await sqlFunction.ExecuteSqlQuery(sqlQuery);
                if (result.Count > 0)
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

        public async Task<AddUpdateDelete> GetAllContractList()
        {
            try
            {
                string sqlQuery = $@"select * from Contract_1922 order by created_at desc";

                var result = await sqlFunction.ExecuteSqlQuery(sqlQuery);
                if (result.Count > 0)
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

        public async Task<AddUpdateDelete> GetAllTicketList()
        {
            try
            {
                string sqlQuery = $@"select * from Ticket_Master_1926 order by created_at desc";

                var result = await sqlFunction.ExecuteSqlQuery(sqlQuery);
                if (result.Count > 0)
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

        public async Task<AddUpdateDelete> DeleteContractMasterItems(string Ids)
        {
            try
            {
                string sqlQuery = $@"delete from Contract_1922 where Id in ({Ids})";

                var result = await sqlFunction.ExecuteSqlCommandQuery(sqlQuery);
                if (result > 0)
                {
                    return new AddUpdateDelete() { Status = true, Message = AppMessage.Success, Data = result };
                }
                else
                {
                    return new AddUpdateDelete() { Status = false, Message = AppMessage.SomeInternalError };
                }
            }
            catch (Exception ex)
            {

                return new AddUpdateDelete() { Status = false, Message = ex.Message };
            }
        }

        public async Task<AddUpdateDelete> DeleteContactPerson(string Id)
        {
            try
            {
                string sqlQuery = $@"delete from Contact_Person_Master_1960 where Id = {Id}";

                var result = await sqlFunction.ExecuteSqlCommandQuery(sqlQuery);
                if (result > 0)
                {
                    return new AddUpdateDelete() { Status = true, Message = AppMessage.Success, Data = result };
                }
                else
                {
                    return new AddUpdateDelete() { Status = false, Message = AppMessage.SomeInternalError };
                }
            }
            catch (Exception ex)
            {

                return new AddUpdateDelete() { Status = false, Message = ex.Message };
            }
        }

        public async Task<AddUpdateDelete> GetPermissionsViewData(string Role_Id)
        {
            try
            {
                string sqlQuery = $@"select rm.Id, Role_Name, case when rm.Id = '{Role_Id}' then 'true' else 'false' end as 'check' from RoleMaster_1940 rm";

                var result = await sqlFunction.ExecuteSqlQuery(sqlQuery);

                sqlQuery = $@"
                                    select pm.Id,pm.Page_Name,pa.Role_Name,pa.RoleId, pa.Permissions from Page_Master_1958 pm
                                    left join (
                                    select pm.Id PageId,r.Role_Name,r.Id RoleId, pa.Permissions from Page_Master_1958 pm 
                                    join Page_Accessibility_Master_1957 pa on pm.Id=pa.Page_Id
                                    join RoleMaster_1940 r on pa.Role_Id=r.Id where pa.Role_Id = {Role_Id}
                                    ) pa on pm.Id=pa.PageId";

                var result2 = await sqlFunction.ExecuteSqlQuery(sqlQuery);

                List<List<IDictionary<string, object>>> finalResult = new List<List<IDictionary<string, object>>>();

                finalResult.Add(result);
                finalResult.Add(result2);

                if (result.Count > 0)
                {
                    return new AddUpdateDelete() { Status = true, Message = AppMessage.Success, Data = finalResult };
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

        public async Task<AddUpdateDelete> SubmitAccessibilityData(List<IDictionary<string, object>> data)
        {
            try
            {
                string sqlQuery = $@"";
                bool ResultsUpdate = false;

                for (int i = 0; i < data.Count; i++)
                {
                    if (data[i]["IsUpdated"].ToString() == "True")
                    {
                        var checkQuery = $@"select * from Page_Accessibility_Master_1957
                                            where Role_Id = '{data[i]["RoleId"].ToString()}' and Page_Id = '{data[i]["Id"].ToString()}'";
                        List<IDictionary<string, object>> checkData = await sqlFunction.ExecuteSqlQuery(checkQuery);
                        if (checkData.Count > 0)
                        {
                            if (string.IsNullOrEmpty(data[i]["Permissions"].ToString()))
                            {
                                sqlQuery += $@"delete from Page_Accessibility_Master_1957
                                               where Role_Id = '{data[i]["RoleId"].ToString()}' and Page_Id = '{data[i]["Id"].ToString()}'
                                    
                                    ";
                            }
                            else
                            {
                                sqlQuery += $@"update Page_Accessibility_Master_1957
                                    set Permissions = '{data[i]["Permissions"].ToString()}'
                                    where Role_Id = '{data[i]["RoleId"].ToString()}' and Page_Id = '{data[i]["Id"].ToString()}'
                                    
                                    ";
                            }
                        }
                        else
                        {
                            string value = data[i]["Id"].ToString();
                            data[i].Remove("Id");
                            data[i].Add("Page_Id", value);

                            value = data[i]["RoleId"].ToString();
                            data[i].Remove("RoleId");
                            data[i].Add("Role_Id", value);

                            data[i].Remove("IsUpdated");
                            data[i].Remove("Name");

                            Form_DataTable dataTable = new Form_DataTable();
                            dataTable.action = (int)FormAction.Save;
                            dataTable.formId = (int)FormSetting.PageAccessibilityMaster;
                            dataTable.formfieldDataListTemp = CustomMethods.ConvertDicToNameValuePair(data[i]);
                            dataTable.formGroupKey = Guid.NewGuid().ToString();

                            var formResult = (await formAPIRepository.GeneratedFormData(dataTable)).Data;

                            if (formResult.res == 1)
                            {
                                ResultsUpdate = true;
                            }

                        }


                    }
                }

                if (!string.IsNullOrEmpty(sqlQuery))
                {
                    var result = await sqlFunction.ExecuteSqlCommandQuery(sqlQuery);

                    if (result > 0)
                    {
                        ResultsUpdate = true;
                    }

                }


                if (ResultsUpdate)
                {
                    return new AddUpdateDelete() { Status = true, Message = Resource.Permissions_updated_successfully };
                }
                else
                {
                    return new AddUpdateDelete() { Status = true, Message = Resource.No_Permissions_updated };
                }

            }
            catch (Exception ex)
            {
                return new AddUpdateDelete() { Status = false, Message = ex.Message };
            }
        }

        public async Task<AddUpdateDelete> updateContractref(string contractRef, int id)
        {
            try
            {
                string sqlQuery = $@"update Contract_1922 set Contract_Ref='{contractRef}' where Id={id}";

                var result = await sqlFunction.ExecuteSqlCommandQuery(sqlQuery);
                if (result > 0)
                {
                    return new AddUpdateDelete() { Status = true, Message = AppMessage.Success };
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


        public async Task<AddUpdateDelete> updateTicketForm(int UserId, int id)
        {
            try
            {
                string sqlQuery = $@"update Claim_form_1952 set Staff_ID={UserId},Contract_Id=(select Contract_No from Ticket_Master_1926 where Id=(select Ticket_Id from Claim_form_1952 where Id={id})) ,Site_name=(select Contract_No from Ticket_Master_1926 where Id=(select Ticket_Id from Claim_form_1952 where Id={id}))
                                    where Id={id}";

                var result = await sqlFunction.ExecuteSqlCommandQuery(sqlQuery);
                if (result > 0)
                {
                    return new AddUpdateDelete() { Status = true, Message = AppMessage.Success };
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


        public async Task<AddUpdateDelete> updateClientref(string Customer_No, int id)
        {
            try
            {
                string sqlQuery = $@"update Client_Master_1924 set Customer_No='{Customer_No}' where Id={id}";

                var result = await sqlFunction.ExecuteSqlCommandQuery(sqlQuery);
                if (result > 0)
                {
                    return new AddUpdateDelete() { Status = true, Message = AppMessage.Success };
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

        public async Task<AddUpdateDelete> updateOperatorReport(int id)
        {
            try
            {
                string sqlQuery = $@"update Ticket_Operator_Report_1947 set Request_date =GETDATE() where Id={id}";

                var result = await sqlFunction.ExecuteSqlCommandQuery(sqlQuery);
                if (result > 0)
                {
                    return new AddUpdateDelete() { Status = true, Message = AppMessage.Success };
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





        public async Task<AddUpdateDelete> updateUserStaffId(string Staff_Id, int id)
        {
            try
            {
                string sqlQuery = $@"update UsersMaster_1938 set Staff_Id='{Staff_Id}' where Id={id}";

                var result = await sqlFunction.ExecuteSqlCommandQuery(sqlQuery);
                if (result > 0)
                {
                    return new AddUpdateDelete() { Status = true, Message = AppMessage.Success };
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



        public async Task<AddUpdateDelete> updateTicketNo(string ticketno, int id)
        {
            try
            {
                string sqlQuery = $@"update Ticket_Master_1926 set Ticket_No='{ticketno}' where Id={id}";

                var result = await sqlFunction.ExecuteSqlCommandQuery(sqlQuery);
                if (result > 0)
                {
                    return new AddUpdateDelete() { Status = true, Message = AppMessage.Success };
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

        public async Task<AddUpdateDelete> AddItemsInContract(ContractItemTemplModel data)
        {

            try
            {
                string sqlString = $@"select *from Quotation_Item_templates_1932 where Id={data.TemplateId}";

                var templates = (await sqlFunction.ExecuteSqlQuery(sqlString)).FirstOrDefault();

                if (templates == null)
                {
                    return new AddUpdateDelete() { Status = false, Message = Resource.Template_not_found };
                }

                sqlString = $@"select * from Contract_Quotation_1931 where Contract_Id = {data.ContractId} and Template_Id = {data.TemplateId}";

                var contItems = (await sqlFunction.ExecuteSqlQuery(sqlString)).ToList();

                if (contItems.Count > 0)
                {
                    return new AddUpdateDelete() { Status = false, Message = Resource.selected_template_is_already_added_in_the_contract };
                }

                //sqlString = $@"select *from Contract_Template_items_1933 where Quotation_Temp_Id={data.TemplateId}";
                //var templatesItems = await sqlFunction.ExecuteSqlQuery(sqlString);
                //if (templatesItems.Count() == 0)
                //{
                //    return new AddUpdateDelete() { Status = false, Message = "Template items not found" };
                //}

                GenerateDynamicFormData reqRecord = new GenerateDynamicFormData()
                {
                    action = 32,
                    formId = (int)FormSetting.ContractTemplatesItemsForm,
                    filter = new FilterDTO() { field = "Quotation_Temp_Id", type = "=", value = data.TemplateId.ToString() }
                };
                var templatesItemsResult = (await formAPIRepository.GetFormRecordList(reqRecord)).Data;
                if (templatesItemsResult.data == null || templatesItemsResult.data.Count() == 0)
                {
                    return new AddUpdateDelete() { Status = false, Message = Resource.Template_items_not_found };
                }

                var templatesItems = templatesItemsResult.data;

                List<string> requestList = new List<string>();
                List<string> formGroupKeyListTemp = new List<string>();
                string sqlInsertQueryString = $@"";

                templatesItems.ForEach(template =>
                {
                    sqlInsertQueryString += $@"

                                    insert into Contract_Quotation_1931 ";
                    string columns = "(";
                    string values = "(";
                    var excludeColumns = AppSettings.exclude_columns;
                    string[] excludeColumns2 = { "total_records", "size", "page", "Quotation_Temp_Id" };
                    IDictionary<string, object> temp = new Dictionary<string, object>();
                    foreach (var key in template.Keys)
                    {
                        if (!excludeColumns.Any(x => x == key) && !excludeColumns2.Any(x => x == key))
                        {
                            if ((key == "Item_Type") && template.Keys.Any(x => x == key + "_Id"))
                            {
                                if (columns == "(")
                                {
                                    columns += "[" + key + "]";
                                    values += "N'" + template[key + "_Id"] + "'";
                                }
                                else
                                {
                                    columns += ",[" + key + "]";
                                    values += ",N'" + template[key + "_Id"] + "'";
                                }

                                //temp[key] = template[key + "_Id"];
                            }
                            else if (key != "Item_Type_Id")
                            {
                                if (columns == "(")
                                {
                                    columns += "[" + key + "]";
                                    values += "N'" + template[key] + "'";
                                }
                                else
                                {
                                    columns += ",[" + key + "]";
                                    values += ",N'" + template[key] + "'";
                                }

                                //temp[key] = template[key];
                            }
                        }
                    }

                    columns += ",[Contract_Id]";
                    values += ",'" + data.ContractId + "'";

                    columns += ",[Template_Id]";
                    values += ",'" + data.TemplateId.ToString() + "'";

                    columns += ",[formGroupKey]";
                    values += ",'" + Guid.NewGuid().ToString() + "'";

                    columns += ",[formRecordOrder]";
                    values += ",(select case when max(formRecordOrder) is null then 0 else cast(max(formRecordOrder) as integer) + 1 end from Contract_Quotation_1931 where Contract_Id = '" + data.ContractId + "')";

                    columns += ")";
                    values += ")";

                    sqlInsertQueryString += columns + " values" + values;

                    //temp.Add("Contract_Id", data.ContractId);
                    //temp.Add("Template_Id", data.TemplateId.ToString());

                    requestList.Add(CustomMethods.ConvertDicToNameValuePair(temp));
                    formGroupKeyListTemp.Add(Guid.NewGuid().ToString());
                });


                //Form_DataTable request = new Form_DataTable();
                //request.action = (int)FormAction.Save;
                //request.formId = (int)FormSetting.ContractQuotationForm;
                //request.MasterFormId = (int)FormSetting.ContractForm;
                //request.IsMaxOneRecordPerUser = false;
                //request.MasterFormRow = data.ContractId.ToString();
                //request.formfieldDataListTempList = requestList.ToArray();
                //request.formGroupKeyListTemp = formGroupKeyListTemp.ToArray();
                //var formResult = (await formAPIRepository.BulkGeneratedFormData(request)).Data;

                var formResult = await sqlFunction.ExecuteSqlCommandQuery(sqlInsertQueryString);

                string sqlQuery = $@"update Contract_Quotation_1931 set Item_Type_English = Item_type where Contract_Id={data.ContractId}";

                var result = await sqlFunction.ExecuteSqlCommandQuery(sqlQuery);

                if (formResult > 0)
                {
                    return new AddUpdateDelete() { Status = true, Message = AppMessage.SomeInternalError };
                }
                else
                {
                    return new AddUpdateDelete() { Status = false, Message = AppMessage.SomeInternalError };
                }



            }
            catch (Exception ex)
            {

                return new AddUpdateDelete() { Status = false, Message = ex.Message };
            }

        }

        public async Task<AddUpdateDelete> UpdateQuotationTemplate(string QuoteId, string Id, string group)
        {
            try
            {
                string sqlQuery = $@"update Contract_Quotation_1931 set Template_Id = '{Id}' where Id = {QuoteId}";

                var result = await sqlFunction.ExecuteSqlCommandQuery(sqlQuery);
                if (result > 0)
                {
                    return new AddUpdateDelete() { Status = true, Message = AppMessage.Success };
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

        public async Task<AddUpdateDelete> UpdateMachineStatus(int MachineId, string Status)
        {
            try
            {
                string sqlQuery = $@"update Machine_master_1925 set Machine_Status = '{Status}' where Id = '{MachineId}'";

                var result = await sqlFunction.ExecuteSqlCommandQuery(sqlQuery);
                if (result > 0)
                {
                    return new AddUpdateDelete() { Status = true, Message = AppMessage.Success };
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

        public async Task<AddUpdateDelete> AddItemsInContractFromItemMaster(ContractItemsMasterModel data)
        {
            try
            {
                string Ids = "";

                data.Ids.ForEach(id =>
                {
                    Ids += "," + id.Id;
                });

                Ids = Ids.Substring(1, Ids.Length - 1);

                var sqlString = $@"select * from Item_master_1955 where Id in ({Ids})";

                var contItems = (await sqlFunction.ExecuteSqlQuery(sqlString)).ToList();

                sqlString = $@"select * from Contract_Quotation_1931 where Contract_Id = {data.ContractId}";

                var quoteItems = (await sqlFunction.ExecuteSqlQuery(sqlString)).ToList();

                bool DuplicacyCheck = false;

                quoteItems.ForEach(x =>
                {
                    if (contItems.Find(y => y["Item_number"]?.ToString() == x["Item_number"]?.ToString() && y["Item_type"]?.ToString() == x["Item_type"]?.ToString()) != null)
                    {
                        DuplicacyCheck = true;
                    }
                });

                // duplicacy check removed as per issue no. 129 point no. 5
                //if (DuplicacyCheck)
                //{
                //    return new AddUpdateDelete() { Status = false, Message = Resource.selected_template_is_already_added_in_the_contract };
                //}

                //if (contItems.Count > 0)
                //{
                //    return new AddUpdateDelete() { Status = false, Message = Resource.selected_template_is_already_added_in_the_contract };
                //}

                string sqlQuery = "";

                contItems.ForEach(x =>
                {
                    sqlQuery += $@"INSERT INTO [dbo].[Contract_Quotation_1931]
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
                                           ,[Work_item_Group]
                                           ,[Item_number]
                                           ,[Item_Description]
                                           ,[Item_type]
                                           ,[Price]
                                           ,[Discount]
                                           ,[created_at]
                                           ,[updated_at]
                                           ,[created_by]
                                           ,[updated_by]
                                           ,[Contract_Id]
                                           ,[Description_2]
                                           ,[Item_Photo]
                                           ,[Item_Unit]
                                           ,[Item_Day_Rate]
                                           ,[Item_Month_Rate]
                                           ,[Item_Unit_Rate]
                                           ,[Item_Size]
                                           ,[Item_Brand]
                                           ,[Item_Standard]
                                           ,[Item_Remarks]
                                           ,[Is_Pump_Machine]
                                           ,[Item_Type_English]
                                           ,[Template_Id]
                                           ,[Pdf_Path])
                                     VALUES
                                           ('{Guid.NewGuid().ToString()}'
                                           ,208520
                                           ,30314
                                           ,0
                                           ,0
                                           ,0
                                           ,0
                                           ,(select case when max(formRecordOrder) is null then 0 else cast(max(formRecordOrder) as integer) + 1 end from Contract_Quotation_1931 where Contract_Id = '{data.ContractId}')
                                           ,0
                                           ,null
                                           ,''
                                           ,N'{x["Item_number"]?.ToString()}'
                                           ,N'{x["Item_description"]?.ToString()}'
                                           ,N'{x["Item_type"]?.ToString()}'
                                           ,0
                                           ,0
                                           ,'{DateTime.Now.ToString("yyyy-MM-dd")}'
                                           ,'{DateTime.Now.ToString("yyyy-MM-dd")}'
                                           ,null
                                           ,null
                                           ,{data.ContractId}
                                           ,''
                                           ,''
                                           ,''
                                           ,N'{x["Item_Day_Rate"]?.ToString()}'
                                           ,N'{x["Item_Month_Rate"]?.ToString()}'
                                           ,N'{x["Item_Unit_Rate"]?.ToString()}'
                                           ,N'{x["Item_Size"]?.ToString()}'
                                           ,N'{x["Item_Brand"]?.ToString()}'
                                           ,N'{x["Item_Standard"]?.ToString()}'
                                           ,N'{x["Item_Remarks"]?.ToString()}'
                                           ,N'{x["Is_Pump_Machine"]?.ToString()}'
                                           ,N'{x["Item_type"]?.ToString()}'
                                           ,'{data.Ids.FirstOrDefault(y => y.Id == x["Id"]?.ToString()).Template}'
                                           ,'')

";
                });

                var result = await sqlFunction.ExecuteSqlCommandQuery(sqlQuery);

                if (result > 0)
                {
                    return new AddUpdateDelete() { Status = true, Message = "Success" };
                }
                else
                {
                    return new AddUpdateDelete() { Status = false, Message = AppMessage.SomeInternalError };
                }



            }
            catch (Exception ex)
            {

                return new AddUpdateDelete() { Status = false, Message = ex.Message };
            }

        }

        public async Task<AddUpdateDelete> UpdateQuotationFormRecordOrder(List<Form_DataTable> data)
        {
            string sqlQuery = "";
            data.ForEach(x =>
            {
                sqlQuery += $@"update Contract_Quotation_1931 set formRecordOrder = '{x.formRecordOrder}', Template_Id = '{x.transactionId}' where Id = '{x.Id}';
";
            });

            var result = await sqlFunction.ExecuteSqlCommandQuery(sqlQuery);

            if (result > 0)
            {
                return new AddUpdateDelete() { Status = true, Message = AppMessage.Success };
            }
            else
            {
                return new AddUpdateDelete() { Status = false, Message = AppMessage.SomeInternalError };
            }
        }

        public async Task<AddUpdateDelete> AddItemsmasterTemplate(AddItemMasterTotemplateModel data)
        {

            try
            {
                List<IDictionary<string, object>> jsonList = new List<IDictionary<string, object>>();
                try
                {

                    jsonList = JsonConvert.DeserializeObject<List<IDictionary<string, object>>>(data.RequestData);
                }
                catch (Exception ex)
                {
                    return new AddUpdateDelete() { Status = false, Message = AppMessage.InvaidRequest };
                }
                //Quotation_Temp_Id
                var templatesItems = jsonList;

                List<string> requestList = new List<string>();
                List<string> formGroupKeyListTemp = new List<string>();
                templatesItems.ForEach(template =>
                {
                    //var excludeColumns = AppSettings.exclude_columns;
                    //IDictionary<string, object> temp = new Dictionary<string, object>();
                    //foreach (var key in template.Keys)
                    //{
                    //    if (!excludeColumns.Any(x => x == key))
                    //    {
                    //        temp[key] = template[key];
                    //    }
                    //}
                    //temp.Add("Contract_Id", data.ContractId);
                    IDictionary<string, object> temp = new Dictionary<string, object>();

                    temp.Add("Quotation_Temp_Id", data.TemplateId);
                    temp.Add("Item_Number", template["Item_number"]);
                    temp.Add("Item_Description", template["Item_description"]);

                    //temp.Add("Work_Item_Group", template["Item_type"]);
                    if (template.ContainsKey("Item_type_Id"))
                    {
                        temp.Add("Item_Type", template["Item_type_Id"]);
                        temp.Add("Item_Type_English", template["Item_type_Id"]);
                    }
                    else
                    {
                        temp.Add("Item_Type", template["Item_type"]);
                    }

                    temp.Add("Item_Day_Rate", template["Item_Day_Rate"]);
                    temp.Add("Item_Month_Rate", template["Item_Month_Rate"]);
                    temp.Add("Item_Unit_Rate", template["Item_Unit_Rate"]);
                    temp.Add("Is_Pump_Machine", template["Is_Pump_Machine"]);
                    temp.Add("Price", 0);
                    temp.Add("Discount", 0);

                    requestList.Add(CustomMethods.ConvertDicToNameValuePair(temp));
                    formGroupKeyListTemp.Add(Guid.NewGuid().ToString());
                });


                Form_DataTable request = new Form_DataTable();
                request.userId = (int)FormSetting.CreateBy;
                request.action = (int)FormAction.Save;
                request.formId = (int)FormSetting.ContractTemplatesItemsForm;
                request.MasterFormId = (int)FormSetting.ItemsTemplateForm;
                request.IsMaxOneRecordPerUser = false;
                request.MasterFormRow = data.TemplateId.ToString();
                request.formfieldDataListTempList = requestList.ToArray();
                request.formGroupKeyListTemp = formGroupKeyListTemp.ToArray();
                var formResult = (await formAPIRepository.BulkGeneratedFormData(request)).Data;

                if (formResult.res == 1)
                {




                    return new AddUpdateDelete() { Status = true, Message = formResult.Message };
                }
                else
                {
                    return new AddUpdateDelete() { Status = false, Message = formResult.Message };
                }



            }
            catch (Exception ex)
            {

                return new AddUpdateDelete() { Status = false, Message = ex.Message };
            }

        }

        public async Task<AddUpdateDelete> SavePipeDetailsData(List<PipeDetailsViewModel> model, string OrderDetailsId)
        {
            try
            {
                List<PipeDetailsViewModel> tempList = model.Where(x => Convert.ToInt32(x.Quantity) > 0).ToList();

                if (tempList.Count > 0)
                {
                    string query = "";

                    if (tempList.Where(x => x.From_Pipe_Details == "Y").Count() > 0)
                    {
                        foreach (var item in tempList.Where(x => x.From_Pipe_Details == "Y"))
                        {
                            query += $@"update Pipe_details_1942 set Quantity = '{item.Quantity}' where Id = {item.Id};
                                    ";
                        }

                        var updateResult = await sqlFunction.ExecuteSqlCommandQuery(query);
                    }


                    if (tempList.Where(x => x.From_Pipe_Details == "N").Count() > 0)
                    {
                        query = $@"select * from Item_master_1955 where Id in ({string.Join(",", tempList.Where(x => x.From_Pipe_Details == "N").Select(d => d.Id?.ToString()))})";

                        var ItemsList = await sqlFunction.ExecuteSqlQuery(query);

                        ItemsList.ForEach(x =>
                        {
                            x.Add("Quantity", tempList.FirstOrDefault(y => y.From_Pipe_Details == "N" && y.Id == x["Id"]?.ToString()).Quantity);
                            x.Add("Discount", "0");
                        });

                        query = $@"select formGroupKey from Ticket_Order_Details_1941 where Id = {OrderDetailsId}";

                        var formGroupKeyData = await sqlFunction.ExecuteSqlQuery(query);

                        var addResult = await AddOrderPipeDetails(new AddPipeDetailsModel()
                        {
                            formGroupKey = formGroupKeyData.FirstOrDefault()["formGroupKey"]?.ToString(),
                            Order_Details_Id = Convert.ToInt32(OrderDetailsId),
                            RequestData = JsonConvert.SerializeObject(ItemsList)
                        });
                    }


                }

                tempList = model.Where(x => Convert.ToInt32(x.Quantity) <= 0).ToList();

                if (tempList.Count > 0)
                {
                    string query = "";

                    if (tempList.Where(x => x.From_Pipe_Details == "Y").Count() > 0)
                    {
                        query += $@"delete from Pipe_details_1942 where Id in ({string.Join(",", tempList.Where(x => x.From_Pipe_Details == "Y").Select(d => d.Id?.ToString()))});
                                    ";

                        var updateResult = await sqlFunction.ExecuteSqlCommandQuery(query);
                    }


                }

                return new AddUpdateDelete() { Status = true, Message = "Pipe details updated sucessfully!" };

            }
            catch (Exception ex)
            {
                return new AddUpdateDelete() { Status = false };
            }
        }

        public async Task<AddUpdateDelete> AddOrderPipeDetails(AddPipeDetailsModel data)
        {

            try
            {
                List<IDictionary<string, object>> jsonList = new List<IDictionary<string, object>>();
                try
                {
                    jsonList = JsonConvert.DeserializeObject<List<IDictionary<string, object>>>(data.RequestData);
                }
                catch (Exception ex)
                {
                    return new AddUpdateDelete() { Status = false, Message = AppMessage.InvaidRequest };
                }
                //Quotation_Temp_Id
                var templatesItems = jsonList;

                List<string> requestList = new List<string>();
                List<string> formGroupKeyListTemp = new List<string>();
                templatesItems.ForEach(template =>
                {
                    IDictionary<string, object> temp = new Dictionary<string, object>();

                    temp.Add("Order_Details_Id", data.Order_Details_Id);
                    temp.Add("Pipe_Rate_By", data.Order_Details_Id);
                    temp.Add("Item_name", template["Item_number"]);
                    temp.Add("Item_category", template["Item_type"]);
                    temp.Add("Item_Type_English", template["Item_Type_English"]);
                    temp.Add("Day_rate", template["Item_Day_Rate"]);
                    temp.Add("Month_rate", template["Item_Month_Rate"]);
                    temp.Add("Quantity", template["Quantity"]);
                    temp.Add("UM", template["Item_Unit"]);
                    temp.Add("Discount", template["Discount"]);

                    requestList.Add(CustomMethods.ConvertDicToNameValuePair(temp));
                    formGroupKeyListTemp.Add(Guid.NewGuid().ToString());
                });


                Form_DataTable request = new Form_DataTable();
                request.userId = (int)FormSetting.CreateBy;
                request.action = (int)FormAction.Save;
                request.formId = (int)FormSetting.OrderPipeDetailsForm;
                request.MasterFormId = (int)FormSetting.OrderDetailsForm;
                request.IsMaxOneRecordPerUser = false;
                request.MasterFormRow = data.Order_Details_Id.ToString();
                request.formfieldDataListTempList = requestList.ToArray();
                request.formGroupKeyListTemp = formGroupKeyListTemp.ToArray();
                var formResult = (await formAPIRepository.BulkGeneratedFormData(request)).Data;

                if (formResult.res == 1)
                {
                    string sqlString = $@"select *from Pipe_details_1942 where Order_Details_Id={data.Order_Details_Id}";

                    var result = await sqlFunction.ExecuteSqlQuery(sqlString);
                    if (result.Count() > 0)
                    {


                        var OneToManyFormReferrenceList = result.Select(x => new OneToManyFormReferrenceDTO()
                        {
                            MasterformId = (int)FormSetting.OrderPipeDetailsForm,
                            formGroupKey = data.formGroupKey,
                            reference_formId = ((int)FormSetting.OrderPipeDetailsForm).ToString(),
                            reference_form_recId = Convert.ToInt32(x["Id"])
                        }).ToList();

                        OneToManyFormReferrenceDTO oneToMany = new OneToManyFormReferrenceDTO()
                        {
                            isOneToManyFormType = false,
                            isOneToManyType = true,
                            action = 1,
                            formId = (int)FormSetting.OrderPipeDetailsForm,
                            created_by = (int)FormSetting.CreateBy,
                            updated_by = (int)FormSetting.CreateBy,
                            formGroupKey = data.formGroupKey,
                            MasterformId = (int)FormSetting.OrderDetailsForm,
                            OneToManyFormReferrenceList = OneToManyFormReferrenceList
                        };
                        var result2 = await formAPIRepository.ManageOneToManyReferrence(oneToMany);
                    }

                    return new AddUpdateDelete() { Status = true, Message = formResult.Message };
                }
                else
                {
                    return new AddUpdateDelete() { Status = false, Message = formResult.Message };
                }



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
                            left join UsersMaster_1938 usr on usr.Id = f.Operator_Name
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


            sqlString = $@"select top 4 f.*, user_m.English_Name from [Claim_form_1952] f left join UsersMaster_1938 user_m on user_m.User_Name = f.Created_User_Id where Ticket_Id={id} ";

            var claimFormMasterDetails = (await sqlFunction.ExecuteSqlQuery(sqlString)).ToList();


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
            var repairFormMasterDetails = new Dictionary<string, object>();
            try
            {
                repairFormMasterDetails = (await sqlFunction.ExecuteSqlQuery(sqlString)).FirstOrDefault() as Dictionary<string, object>;
            }
            catch (Exception ex)
            {

            }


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

            return new { clientEndorseDetails, clientEndorseFormDetails, ticketMasterDetails, repairFormMasterDetails, orderDetails, operatorDetails, operatorFormDetails, ticketOperatorReportDetails, trailerMasterDetails, returnMasterDetails, partTimeMasterDetails, operatorReportDetails, deliveryMasterDetails, claimFormMasterDetails, ticketRemarksMasterDetails, ticketPhotoMasterDetails, gasRefillFormMasterDetails }.ToDictionary();
        }

        public async Task<IDictionary<string, object>> GetContractPhoto(int id)
        {
            string sqlString = $@"SELECT f.*, user_m.English_Name FROM Contract_Photo_Pdf_1982 f join UsersMaster_1938 user_m on user_m.User_Name = f.Created_User_Id where Contract_Id = {id} order by Id desc";

            var ContractPhotoMasterDetails = (await sqlFunction.ExecuteSqlQuery(sqlString)).ToList();

            return new { ContractPhotoMasterDetails }.ToDictionary();
        }

        public async Task<IDictionary<string, object>> getHeaderData(int TicketId)
        {
            string sqlString = $@"select f.Site_Name 'SiteName'
                                    , f.Start_Date 'StartDate'
                                    , f.Ticket_No 'TicketNo'
                                    , contract_m.Contract_Ref 'ContractNo'
                                    , contract_m.Id 'ContractId'
                                    , f.Status
                                    from Ticket_Master_1926 f
                                    join Contract_1922 contract_m on contract_m.Id = f.Contract_No
                                    where f.Id = {TicketId}";

            var header = (await sqlFunction.ExecuteSqlQuery(sqlString)).FirstOrDefault();

            return new { header }.ToDictionary();
        }

        public async Task<IDictionary<string, object>> GetContractMaterials(string ContractId, DateTime? StartDate = null, DateTime? EndDate = null, bool filterByContactPerson = false)
        {
            string DateFilter = $@"";

            if (StartDate != null && EndDate != null)
            {
                DateFilter = $@" ('{StartDate?.ToString("yyyy-MM-dd")}' <= cast(pipe_del2.Date as date) and cast(pipe_del2.Date as date) <= '{EndDate?.ToString("yyyy-MM-dd")}')";
            }
            else if (EndDate == null)
            {
                DateFilter = $@" ('{StartDate?.ToString("yyyy-MM-dd")}' <= cast(pipe_del2.Date as date))";
            }
            else if (StartDate == null)
            {
                DateFilter = $@" (cast(pipe_del2.Date as date) <= '{EndDate?.ToString("yyyy-MM-dd")}')";
            }


            string sqlString = $@"select pipe_det.Item_name, pipe_det.Day_rate, pipe_det.Month_rate, pipe_det.UM, sum(pipe_det.Quantity) as 'Quantity', sum(case when pipe_del.Type ='Delivery' then pipe_del.Quantity else 0 end) 'TotalDelivery'
                                    , sum(case when pipe_del.Type ='Return' then pipe_del.Quantity else 0 end) 'TotalReturn'
                                    , '0' as 'Balance'
                                    , '0' as 'BilledQuantity'
                                    from Pipe_details_1942 pipe_det
                                    join Ticket_Order_Details_1941 ord on ord.Id = pipe_det.Order_Details_Id
                                    join Ticket_Master_1926 ticket on ticket.Id = ord.Ticket_Id
                                    join Contract_1922 contract_m on contract_m.Id = ticket.Contract_No
                                    left join (select * from Pipe_delivery_1974 pipe_del2 where {DateFilter}) pipe_del on pipe_del.OrderItem_Id = pipe_det.Id
                                    where contract_m.Id = {ContractId}
                                    group by  pipe_det.Item_name, pipe_det.Day_rate, pipe_det.Month_rate, pipe_det.UM";

            if (filterByContactPerson)
            {
                sqlString = $@"select pipe_det.Item_name, ticket.Site_Contact_Person, pipe_det.Day_rate, pipe_det.Month_rate, pipe_det.UM, sum(pipe_det.Quantity) as 'Quantity', sum(case when pipe_del.Type ='Delivery' then pipe_del.Quantity else 0 end) 'TotalDelivery'
                                , sum(case when pipe_del.Type ='Return' then pipe_del.Quantity else 0 end) 'TotalReturn'
                                , '0' as 'Balance'
                                , '0' as 'BilledQuantity'
                                from Pipe_details_1942 pipe_det 
                                join Ticket_Order_Details_1941 ord on ord.Id = pipe_det.Order_Details_Id
                                join Ticket_Master_1926 ticket on ticket.Id = ord.Ticket_Id
                                join Contract_1922 contract_m on contract_m.Id = ticket.Contract_No
                                left join  (select * from Pipe_delivery_1974 pipe_del2 where {DateFilter}) pipe_del on pipe_del.OrderItem_Id = pipe_det.Id
                                where contract_m.Id = {ContractId}
                                group by  pipe_det.Item_name, ticket.Site_Contact_Person, pipe_det.Day_rate, pipe_det.Month_rate, pipe_det.UM";
            }

            var Data = (await sqlFunction.ExecuteSqlQuery(sqlString)).ToList();

            return new { Data }.ToDictionary();
        }

        public async Task<AddUpdateDelete<List<IDictionary<string, object>>>> GetMachineList()
        {
            string sqlString = $@"select 
                                machine.*,
								LEFT(pump_type.Pump_Type, 3) as 'Pump_Type',
                                (select top 1 '(' + ticket.Site_Address + ')' from Ticket_Order_Details_1941 ord join Ticket_Master_1926 ticket on ticket.Id = ord.Ticket_Id where ord.Pump_number = machine.Id order by ord.created_at desc) as 'location'
                                from Machine_master_1925 machine
								join Pump_type_1927 pump_type on pump_type.Id = machine.Pump_Type
                                order by machine.Machine_Status";
            var result = await sqlFunction.ExecuteSqlQuery(sqlString);
            return new AddUpdateDelete<List<IDictionary<string, object>>>() { Status = true, Message = AppMessage.Success, Data = result };
        }

        public async Task<AddUpdateDelete<List<IDictionary<string, object>>>> GetMachineList(int pumpType)
        {

            string sqlString = $@"select *from Machine_master_1925 where Pump_Type='{pumpType}'";
            var result = await sqlFunction.ExecuteSqlQuery(sqlString);
            return new AddUpdateDelete<List<IDictionary<string, object>>>() { Status = true, Message = AppMessage.Success, Data = result };
        }

        public async Task<AddUpdateDelete<List<IDictionary<string, object>>>> GetMachinePreperOperatorList(int machineId)
        {

            string sqlString = $@"WITH MachineOperators AS (
                                    SELECT TRIM(tuple) AS operator_id
                                    FROM dbo.split_string((SELECT Prefer_Operator FROM Machine_master_1925 WHERE Id = {machineId}), ',')
                                )
                                SELECT u.* ,d.District_Name
                                FROM UsersMaster_1938 u
                                left join District_Master_1966 d on u.Address_District=d.Id 
                                WHERE u.Id IN (SELECT operator_id FROM MachineOperators);";
            var result = await sqlFunction.ExecuteSqlQuery(sqlString);
            return new AddUpdateDelete<List<IDictionary<string, object>>>() { Status = true, Message = AppMessage.Success, Data = result };
        }

        public async Task<AddUpdateDelete<List<IDictionary<string, object>>>> GetTicketPipeDetailsList(int id)
        {

            string sqlString = $@"
                                    select cont_q.* from Contract_Quotation_1931   cont_q
                                    join Contract_1922 cont on cont_q.Contract_Id=cont.Id
                                    join Ticket_Master_1926 ticket on cont.Id=ticket.Contract_No
                                    where ticket.Id={id}";
            var result = await sqlFunction.ExecuteSqlQuery(sqlString);
            return new AddUpdateDelete<List<IDictionary<string, object>>>() { Status = true, Message = AppMessage.Success, Data = result };
        }


        public async Task<AddUpdateDelete<List<IDictionary<string, object>>>> GetCalendarTicketDetails(CalendarTicketRequestModal data)
        {

            try
            {
                string sqlString = $@"
                                      select isNull(client.Customer_Name, '') Customer_Name,ticket.*,t_order.Trailer_driver TD_Id,
case when (t_order.Part_time_pipe_fixer_name is null) then '' else t_order.Part_time_pipe_fixer_name end Part_time_pipe_fixer_name, t_order.Operator_Name OP_Id, 
 t_order.Number_of_part_time, t_order.Pump_category Pump_Cat_Id,case when (t_order.Pump_number = '' or t_order.Pump_number is null) then null else t_order.Pump_number end as Pump_Number_Id, 
                                    operator.English_Name OP_Name_En, operator.Chinese_Name OP_Name_Chi,operator.Address_District OP_Dist_Id,operator_dist.District_Name OP_Dist_Name,
                                    trailer_d.English_Name TD_Name_En, trailer_d.Chinese_Name TD_Name_Chi,trailer_d.Address_District TD_Dist_Id,trailer_d_dist.District_Name TD_Dist_Name,
                                    isnull(quot.Item_number, '') as 'Pump_Type',machine_master.Pump_Number,
                                    STUFF(
                                        (
                                            SELECT ', ' + u.English_Name+' ('+d.District_Name+')'
                                            FROM  UsersMaster_1938 u 
	                                		join District_Master_1966 d on u.Address_District=d.Id
                                            WHERE ',' + t_order.Part_time_pipe_fixer_name + ',' LIKE '%,' + CAST(u.Id AS VARCHAR) + ',%'
                                            FOR XML PATH('')
                                        ), 1, 2, '') AS part_time_users
                                    ,STUFF((SELECT ',' + R.English_Name FROM UsersMaster_1938 AS R WHERE Id in (SELECT CAST(Item AS INTEGER)
									FROM dbo.SplitString(machine_master.Prefer_Operator, ',')) FOR XML PATH('') ) ,1,1,'') as 'Pump_Prefered_Operator'
									,operator.Speciality
									,t_order.Need_Operator
									,t_order.Need_Pump_Machine
									,t_order.Need_Trailer
                                    , t_order.Operator_Name
									, t_order.Trailer_driver
                                    from Ticket_Master_1926 ticket
                                    join Ticket_Order_Details_1941 t_order on ticket.Id=t_order.Ticket_Id
									left join Contract_1922 cont on cont.Id = ticket.Contract_No
									left join Contract_Quotation_1931 quot on quot.Contract_Id = cont.Id and quot.Id = t_order.Pump_category_contract
                                    left join UsersMaster_1938 operator on t_order.Operator_Name=operator.Id
                                    left join District_Master_1966 operator_dist on operator.Address_District=operator_dist.Id
                                    left join UsersMaster_1938 trailer_d on t_order.Trailer_driver=trailer_d.Id
                                    left join District_Master_1966 trailer_d_dist on trailer_d.Address_District=trailer_d_dist.Id
                                    left join Pump_type_1927 p_type on t_order.Pump_category=p_type.Id
                                    left join Machine_master_1925 machine_master on t_order.Pump_number=machine_master.Id
                                    left join Client_Master_1924 client on client.Id = ticket.Customer_Company
                                    where CONVERT(VARCHAR,  ticket.[Start_Date], 23)='{data.startDate}'";
                var result = await sqlFunction.ExecuteSqlQuery(sqlString);



                if (result.Count() > 0)
                {

                    //result.ForEach(x =>
                    foreach (var x in result)
                    {
                        // apply duplicate Logic
                        // for duplicate Operator
                        if (!string.IsNullOrEmpty(x["Operator_Name"]?.ToString()))
                        {
                            if (result.Where(y => (y["Operator_Name"]?.ToString() == x["Operator_Name"]?.ToString() && y["Id"]?.ToString() != x["Id"]?.ToString()) || (y["Trailer_driver"]?.ToString() == x["Operator_Name"]?.ToString()) || (y["Part_time_pipe_fixer_name"].ToString().Contains(x["Operator_Name"]?.ToString()))).ToList().Count > 0)
                            {
                                x.Add("Duplicate_Operator", x["Operator_Name"]?.ToString());
                            }
                            else
                            {
                                x.Add("Duplicate_Operator", "");
                            }
                        }
                        else
                        {
                            x.Add("Duplicate_Operator", "");
                        }

                        // for duplicate Trailer
                        if (!string.IsNullOrEmpty(x["Trailer_driver"]?.ToString()))
                        {
                            if (result.Where(y => (y["Operator_Name"]?.ToString() == x["Trailer_driver"]?.ToString()) || (y["Trailer_driver"]?.ToString() == x["Trailer_driver"]?.ToString() && y["Id"]?.ToString() != x["Id"]?.ToString()) || (y["Part_time_pipe_fixer_name"].ToString().Contains(x["Trailer_driver"]?.ToString()))).ToList().Count > 0)
                            {
                                x.Add("Duplicate_Trailer", x["Operator_Name"]?.ToString());
                            }
                            else
                            {
                                x.Add("Duplicate_Trailer", "");
                            }
                        }
                        else
                        {
                            x.Add("Duplicate_Trailer", "");
                        }

                        // for duplicate pipe fixer
                        if (!string.IsNullOrEmpty(x["Part_time_pipe_fixer_name"]?.ToString()))
                        {
                            if (!x["Part_time_pipe_fixer_name"].ToString().Contains(","))
                            {
                                if (result.Where(y => (y["Operator_Name"]?.ToString() == x["Part_time_pipe_fixer_name"]?.ToString()) || (y["Trailer_driver"]?.ToString() == x["Part_time_pipe_fixer_name"]?.ToString()) || (y["Part_time_pipe_fixer_name"].ToString().Contains(x["Part_time_pipe_fixer_name"]?.ToString()) && y["Id"]?.ToString() != x["Id"]?.ToString())).ToList().Count > 0)
                                {
                                    x.Add("Duplicate_Pipe_Fixer", x["Part_time_pipe_fixer_name"]?.ToString());
                                }
                                else
                                {
                                    x.Add("Duplicate_Pipe_Fixer", "");
                                }
                            }
                            else
                            {
                                var SplitData = x["Part_time_pipe_fixer_name"].ToString().Split(',');
                                string duplicateDataString = "";

                                foreach (var split in SplitData)
                                {
                                    if (result.Where(y => (y["Operator_Name"]?.ToString() == split.ToString()) || (y["Trailer_driver"]?.ToString() == split.ToString()) || (y["Part_time_pipe_fixer_name"].ToString().Contains(split.ToString()) && y["Id"]?.ToString() != x["Id"]?.ToString())).ToList().Count > 0)
                                    {
                                        duplicateDataString += "," + split;
                                    }

                                }

                                x.Add("Duplicate_Pipe_Fixer", duplicateDataString);
                            }

                        }
                        else
                        {
                            x.Add("Duplicate_Pipe_Fixer", "");
                        }






                        // seperate part time users name and Ids
                        if (!string.IsNullOrEmpty(x["part_time_users"]?.ToString()))
                        {
                            string part_time_users = x["part_time_users"].ToString();
                            var part_time_users_list = part_time_users.Split(',');
                            x.Add("part_time_users_list", part_time_users_list);
                        }
                        else
                        {
                            x.Add("part_time_users_list", new List<object>());
                        }

                        if (!string.IsNullOrEmpty(x["Part_time_pipe_fixer_name"]?.ToString()))
                        {
                            string part_time_pipe_fixer_name = x["Part_time_pipe_fixer_name"].ToString();
                            var part_time_users_Id_list = part_time_pipe_fixer_name.Split(',');
                            x.Add("part_time_users_Id_list", part_time_users_Id_list);
                        }
                        else
                        {
                            x.Add("part_time_users_Id_list", new List<object>());
                        }
                    };
                }
                return new AddUpdateDelete<List<IDictionary<string, object>>>() { Status = true, Message = AppMessage.Success, Data = result };
            }
            catch (Exception ex)
            {
                return new AddUpdateDelete<List<IDictionary<string, object>>>() { Status = false, Message = ex.Message };
            }
        }

        public async Task<AddUpdateDelete> FilterResourcesForCalendar(List<IDictionary<string, object>> users, DateTime startDate)
        {
            try
            {
                string sqlString = $@"
                                    select ticket.*,t_order.Trailer_driver TD_Id, t_order.Part_time_pipe_fixer_name,t_order.Operator_Name OP_Id, t_order.Number_of_part_time, t_order.Pump_category Pump_Cat_Id,t_order.Pump_number Pump_Number_Id, 
                                    operator.English_Name OP_Name_En, operator.Chinese_Name OP_Name_Chi,operator.Address_District OP_Dist_Id,operator_dist.District_Name OP_Dist_Name,
                                    trailer_d.English_Name TD_Name_En, trailer_d.Chinese_Name TD_Name_Chi,trailer_d.Address_District TD_Dist_Id,trailer_d_dist.District_Name TD_Dist_Name,
                                    p_type.Pump_Type,machine_master.Pump_Number,
                                    STUFF(
                                        (
                                            SELECT ', ' + u.English_Name+' ('+d.District_Name+')'
                                            FROM  UsersMaster_1938 u 
	                                		join District_Master_1966 d on u.Address_District=d.Id
                                            WHERE ',' + t_order.Part_time_pipe_fixer_name + ',' LIKE '%,' + CAST(u.Id AS VARCHAR) + ',%'
                                            FOR XML PATH('')
                                        ), 1, 2, '') AS part_time_users
                                    ,STUFF((SELECT ',' + R.English_Name FROM UsersMaster_1938 AS R WHERE Id in (SELECT CAST(Item AS INTEGER)
									FROM dbo.SplitString(machine_master.Prefer_Operator, ',')) FOR XML PATH('') ) ,1,1,'') as 'Pump_Prefered_Operator'
									,operator.Speciality
                                    from Ticket_Master_1926 ticket
                                    join Ticket_Order_Details_1941 t_order on ticket.Id=t_order.Ticket_Id
                                    left join UsersMaster_1938 operator on t_order.Operator_Name=operator.Id
                                    left join District_Master_1966 operator_dist on operator.Address_District=operator_dist.Id
                                    left join UsersMaster_1938 trailer_d on t_order.Trailer_driver=trailer_d.Id
                                    left join District_Master_1966 trailer_d_dist on trailer_d.Address_District=trailer_d_dist.Id
                                    left join Pump_type_1927 p_type on t_order.Pump_category=p_type.Id
                                    left join Machine_master_1925 machine_master on t_order.Pump_number=machine_master.Id
                                    where CONVERT(VARCHAR,  ticket.[Start_Date], 23)='{startDate.ToString("yyyy-MM-dd")}'";
                var result = await sqlFunction.ExecuteSqlQuery(sqlString);

                if (result.Count > 0)
                {
                    string TicketIds = "";
                    result.ForEach(x =>
                    {
                        TicketIds += "," + x["Id"]?.ToString();
                    });

                    sqlString = $@"select * from DispatchLogMaster_1977 f
                                      where f.Ticket_Id in ({TicketIds.Substring(1)}) and CONVERT(VARCHAR,  f.[Dispatch_Date], 23)='{startDate.ToString("yyyy-MM-dd")}'";
                    var DispatchLog = await sqlFunction.ExecuteSqlQuery(sqlString);

                    List<IDictionary<string, object>> FinalUsers = new List<IDictionary<string, object>>();

                    foreach (var x in users)
                    {
                        bool addUser = true;

                        if (x["Role_Type"].ToString() == FormRole.Part_time.ToString())
                        {
                            // can have multiple id
                            //if (DispatchLog.FirstOrDefault(temp => temp["Type_Id"].ToString().Contains(x["Id"].ToString()) && temp["Remove_After_Drag"].ToString() == "Yes" && temp["Dispatch_Type"].ToString() != "pump-machine") != null)
                            if (DispatchLog.FirstOrDefault(temp => temp["Dispatch_Status"].ToString() == "Pending" && temp["Type_Id"].ToString().Contains(x["Id"].ToString()) && temp["Remove_After_Drag"].ToString() == "Yes" && temp["Dispatch_Type"].ToString() != "pump-machine") != null)
                            {
                                addUser = false;
                            }
                        }
                        else
                        {
                            // will have single id
                            //if (DispatchLog.FirstOrDefault(temp => temp["Type_Id"].ToString() == x["Id"].ToString() && temp["Remove_After_Drag"].ToString() == "Yes" && temp["Dispatch_Type"].ToString() != "pump-machine") != null)
                            if (DispatchLog.FirstOrDefault(temp => temp["Dispatch_Status"].ToString() == "Pending" && temp["Type_Id"].ToString() == x["Id"].ToString() && temp["Remove_After_Drag"].ToString() == "Yes" && temp["Dispatch_Type"].ToString() != "pump-machine") != null)
                            {
                                addUser = false;
                            }
                        }

                        if (addUser)
                        {
                            FinalUsers.Add(x);
                        }
                    };

                    return new AddUpdateDelete() { Status = true, Message = AppMessage.Success, Data = FinalUsers };

                }

                return new AddUpdateDelete() { Status = true, Message = AppMessage.Success, Data = users };

            }
            catch (Exception ex)
            {
                return new AddUpdateDelete() { Status = false, Message = ex.Message };
            }
        }

        public async Task<AddUpdateDelete> DeleteTicketRecords(string TicketIds)
        {
            try
            {
                string sqlString = $@"update Ticket_Master_1926 set Status = 'Deleted' where Id in ({TicketIds})";
                var result = await sqlFunction.ExecuteSqlCommandQuery(sqlString);

                if (result > 0)
                {
                    return new AddUpdateDelete() { Status = true, Message = result.ToString() + " Ticket" + ((result > 1) ? "s" : "") + " Deleted Successfully!" };
                }
                else
                {
                    return new AddUpdateDelete() { Status = false, Message = Resource.No_records_deleted };
                }


            }
            catch (Exception ex)
            {
                return new AddUpdateDelete() { Status = false, Message = ex.Message };
            }
        }

        public async Task<AddUpdateDelete> FilterMachineForCalendar(List<IDictionary<string, object>> machines, DateTime startDate)
        {
            try
            {
                string sqlString = $@"
                                    select ticket.*,t_order.Trailer_driver TD_Id, t_order.Part_time_pipe_fixer_name,t_order.Operator_Name OP_Id, t_order.Number_of_part_time, t_order.Pump_category Pump_Cat_Id,t_order.Pump_number Pump_Number_Id, 
                                    operator.English_Name OP_Name_En, operator.Chinese_Name OP_Name_Chi,operator.Address_District OP_Dist_Id,operator_dist.District_Name OP_Dist_Name,
                                    trailer_d.English_Name TD_Name_En, trailer_d.Chinese_Name TD_Name_Chi,trailer_d.Address_District TD_Dist_Id,trailer_d_dist.District_Name TD_Dist_Name,
                                    p_type.Pump_Type,machine_master.Pump_Number,
                                    STUFF(
                                        (
                                            SELECT ', ' + u.English_Name+' ('+d.District_Name+')'
                                            FROM  UsersMaster_1938 u 
	                                		join District_Master_1966 d on u.Address_District=d.Id
                                            WHERE ',' + t_order.Part_time_pipe_fixer_name + ',' LIKE '%,' + CAST(u.Id AS VARCHAR) + ',%'
                                            FOR XML PATH('')
                                        ), 1, 2, '') AS part_time_users
                                    ,STUFF((SELECT ',' + R.English_Name FROM UsersMaster_1938 AS R WHERE Id in (SELECT CAST(Item AS INTEGER)
									FROM dbo.SplitString(machine_master.Prefer_Operator, ',')) FOR XML PATH('') ) ,1,1,'') as 'Pump_Prefered_Operator'
									,operator.Speciality
                                    from Ticket_Master_1926 ticket
                                    join Ticket_Order_Details_1941 t_order on ticket.Id=t_order.Ticket_Id
                                    left join UsersMaster_1938 operator on t_order.Operator_Name=operator.Id
                                    left join District_Master_1966 operator_dist on operator.Address_District=operator_dist.Id
                                    left join UsersMaster_1938 trailer_d on t_order.Trailer_driver=trailer_d.Id
                                    left join District_Master_1966 trailer_d_dist on trailer_d.Address_District=trailer_d_dist.Id
                                    left join Pump_type_1927 p_type on t_order.Pump_category=p_type.Id
                                    left join Machine_master_1925 machine_master on t_order.Pump_number=machine_master.Id
                                    where CONVERT(VARCHAR,  ticket.[Start_Date], 23)='{startDate.ToString("yyyy-MM-dd")}'";
                var result = await sqlFunction.ExecuteSqlQuery(sqlString);

                if (result.Count > 0)
                {
                    string TicketIds = "";
                    result.ForEach(x =>
                    {
                        TicketIds += "," + x["Id"]?.ToString();
                    });

                    sqlString = $@"select * from DispatchLogMaster_1977 f
                                      where f.Ticket_Id in ({TicketIds.Substring(1)}) and f.Dispatch_Type = 'pump-machine' and CONVERT(VARCHAR,  f.[Dispatch_Date], 23)='{startDate.ToString("yyyy-MM-dd")}'";
                    var DispatchLog = await sqlFunction.ExecuteSqlQuery(sqlString);

                    List<IDictionary<string, object>> FinalMachines = new List<IDictionary<string, object>>();

                    foreach (var x in machines)
                    {
                        bool addMachine = true;

                        if (DispatchLog.FirstOrDefault(temp => temp["Type_Id"].ToString().Contains(x["Id"].ToString()) && temp["Remove_After_Drag"].ToString() == "Yes") != null)
                        {
                            addMachine = false;
                        }

                        if (addMachine)
                        {
                            FinalMachines.Add(x);
                        }
                    };

                    return new AddUpdateDelete() { Status = true, Message = AppMessage.Success, Data = FinalMachines };

                }

                return new AddUpdateDelete() { Status = true, Message = AppMessage.Success, Data = machines };

            }
            catch (Exception ex)
            {
                return new AddUpdateDelete() { Status = false, Message = ex.Message };
            }
        }

        public async Task<AddUpdateDelete> CreateDispatchLog(CalendarDipatchModal data)
        {
            try
            {
                string sqlString = $@"select * from DispatchLogMaster_1977 f
                                      where f.Ticket_Id = '{data.Ticket_Id}' and f.Dispatch_Type = '{data.Dispatch_Type}' and f.Type_Id = '{data.Type_Id}' and f.Dispatch_Status = 'Pending'";
                var result = await sqlFunction.ExecuteSqlQuery(sqlString);

                if (result.Count == 0)
                {
                    if (data.Dispatch_Type != "workres")
                    {
                        sqlString = $@"select stuff((select ',' + Cast(f.Id as varchar) from DispatchLogMaster_1977 f
                                      where f.Ticket_Id = '{data.Ticket_Id}' and f.Dispatch_Type = '{data.Dispatch_Type}' and f.Dispatch_Status = 'Pending'  FOR XML PATH('') ) ,1,1,'') as 'LogId'";
                        var result2 = await sqlFunction.ExecuteSqlQuery(sqlString);

                        if (!string.IsNullOrEmpty(result2[0]["LogId"]?.ToString()))
                        {
                            sqlString = $@"delete from DispatchLogMaster_1977 where Id in ({result2[0]["LogId"]?.ToString()})";
                            var result3 = await sqlFunction.ExecuteSqlQuery(sqlString);
                        }
                    }

                    Form_DataTable dataTable = new Form_DataTable();
                    dataTable.action = (int)FormAction.Save;
                    dataTable.formId = (int)FormSetting.DispatchLogMasterForm;
                    dataTable.formfieldDataListTemp = CustomMethods.ConvertDicToNameValuePair(data.ToDictionary());
                    dataTable.formGroupKey = Guid.NewGuid().ToString();

                    var formResult = (await formAPIRepository.GeneratedFormData(dataTable)).Data;

                    if (formResult.res == 1)
                    {
                        return new AddUpdateDelete() { Status = true, Data = formResult.Id, Message = "Success" };
                    }
                    else
                    {
                        return new AddUpdateDelete() { Status = false, Message = "Failed" };
                    }

                }
                else
                {
                    return new AddUpdateDelete() { Status = false, Message = ((data.Dispatch_Type == "workres") ? "Worker" : data.Dispatch_Type) + Resource.already_pending_for_dispatch };
                }

            }
            catch (Exception ex)
            {
                return new AddUpdateDelete() { Status = false, Message = ex.Message };
            }
        }

        public async Task<AddUpdateDelete> GetDispatchLog(DateTime startDate)
        {
            try
            {
                string sqlString = $@"select * from DispatchLogMaster_1977 f
                                      where f.Dispatch_Status = 'Pending' and CONVERT(VARCHAR,  f.[Dispatch_Date], 23)='{startDate.ToString("yyyy-MM-dd")}'";
                var result = await sqlFunction.ExecuteSqlQuery(sqlString);

                if (result.Count > 0)
                {
                    return new AddUpdateDelete() { Status = true, Data = result, Message = "Success" };
                }
                else
                {
                    return new AddUpdateDelete() { Status = false, Data = result, Message = AppMessage.NotFound };
                }

            }
            catch (Exception ex)
            {
                return new AddUpdateDelete() { Status = false, Message = ex.Message };
            }
        }

        public async Task<AddUpdateDelete> UpdateCalendarMasters(CalendarDipatchModal data, int Type)
        {
            try
            {
                string sqlString = $@"";
                if (Type == 1)
                {
                    // remove for main master

                    if (Convert.ToInt32(data.Dispatch_Type) == 2)
                    {
                        // remove existing worker
                        sqlString = $@"select * from Ticket_Order_Details_1941  where Ticket_Id = '{data.Ticket_Id}'";
                        var order = await sqlFunction.ExecuteSqlQuery(sqlString);
                        if (!string.IsNullOrEmpty(order[0]["Part_time_pipe_fixer_name"]?.ToString()))
                        {
                            if (order[0]["Part_time_pipe_fixer_name"].ToString().Contains(","))
                            {
                                var partTimeSplit = order[0]["Part_time_pipe_fixer_name"].ToString().Split(',');
                                List<string> temp = new List<string>();
                                for (int i = 0; i < partTimeSplit.Length; i++)
                                {
                                    if (partTimeSplit[i] != data.Type_Id)
                                    {
                                        temp.Add(partTimeSplit[i]);
                                    }
                                }

                                string dataIds = "";

                                temp.Sort();

                                temp.ForEach(x =>
                                {
                                    dataIds += "," + x;
                                });

                                sqlString = $@"update Ticket_Order_Details_1941 set Part_time_pipe_fixer_name = '{dataIds.Substring(1)}' where Ticket_Id = '{data.Ticket_Id}'";
                            }
                            else
                            {

                                if (order[0]["Part_time_pipe_fixer_name"].ToString() == data.Type_Id)
                                {
                                    sqlString = $@"update Ticket_Order_Details_1941 set Part_time_pipe_fixer_name = '' where Ticket_Id = '{data.Ticket_Id}'";
                                }
                            }
                        }
                    }
                    else if (Convert.ToInt32(data.Dispatch_Type) == 1)
                    {
                        // remove existing operator
                        sqlString = $@"update Ticket_Order_Details_1941 set Operator_Name='' where Ticket_Id='{data.Ticket_Id}'";
                    }
                    else
                    {
                        // remove existing Trailer
                        sqlString = $@"update Ticket_Order_Details_1941 set Trailer_driver='' where Ticket_Id='{data.Ticket_Id}'";
                    }

                }
                else
                {
                    // remove from dispatch log

                    if (Convert.ToInt32(data.Dispatch_Type) == 2)
                    {
                        // remove new worker from dispatch log
                        sqlString = $@"delete from DispatchLogMaster_1977 where Type_Id = '{data.Type_Id}' and Dispatch_Status = 'Pending' and Dispatch_Type = 'workres' and Ticket_Id = '{data.Ticket_Id}'";
                    }
                    else if (Convert.ToInt32(data.Dispatch_Type) == 1)
                    {
                        // remove new operator from dispatch log
                        sqlString = $@"delete from DispatchLogMaster_1977 where Type_Id = '{data.Type_Id}' and Dispatch_Status = 'Pending' and Dispatch_Type = 'operator' and Ticket_Id = '{data.Ticket_Id}'";
                    }
                    else
                    {
                        // remove new trailer from dispatch log
                        sqlString = $@"delete from DispatchLogMaster_1977 where Type_Id = '{data.Type_Id}' and Dispatch_Status = 'Pending' and Dispatch_Type = 'trailer' and Ticket_Id = '{data.Ticket_Id}'";
                    }


                }

                var result = await sqlFunction.ExecuteSqlCommandQuery(sqlString);

                if (result > 0)
                {
                    return new AddUpdateDelete() { Status = true, Message = "Success" };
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

        public async Task<AddUpdateDelete<List<IDictionary<string, object>>>> GetCalendarPerMachineView(CalendarPerMachineRequestModal data)
        {

            try
            {
                string sqlString = $@"
                                     select distinct ticket.*,ticket.Id id,ticket.[Start_Date] [start],ticket.Site_Name+' <br/>'+ticket.Ticket_No title,t_order.Trailer_driver TD_Id,t_order.Operator_Name OP_Id,t_order.Pump_category Pump_Cat_Id,t_order.Pump_number resourceId, 
                                    operator.English_Name OP_Name_En, operator.Chinese_Name OP_Name_Chi,operator.Address_District OP_Dist_Id,operator_dist.District_Name OP_Dist_Name,
                                    trailer_d.English_Name TD_Name_En, trailer_d.Chinese_Name TD_Name_Chi,trailer_d.Address_District TD_Dist_Id,trailer_d_dist.District_Name TD_Dist_Name,
                                    p_type.Pump_Type,machine_master.Pump_Number,
                                    STUFF(
                                        (
                                            SELECT ', ' + u.English_Name+' ('+d.District_Name+')'
                                            FROM  UsersMaster_1938 u 
	                                		join District_Master_1966 d on u.Address_District=d.Id
                                            WHERE ',' + t_order.Part_time_pipe_fixer_name + ',' LIKE '%,' + CAST(u.Id AS VARCHAR) + ',%'
                                            FOR XML PATH('')
                                        ), 1, 2, '') AS part_time_users
                                    from Ticket_Master_1926 ticket
                                    join Ticket_Order_Details_1941 t_order on ticket.Id=t_order.Ticket_Id
                                    left join UsersMaster_1938 operator on t_order.Operator_Name=operator.Id
                                    left join District_Master_1966 operator_dist on operator.Address_District=operator_dist.Id
                                    left join UsersMaster_1938 trailer_d on t_order.Trailer_driver=trailer_d.Id
                                    left join District_Master_1966 trailer_d_dist on trailer_d.Address_District=trailer_d_dist.Id
                                    left join Pump_type_1927 p_type on t_order.Pump_category=p_type.Id
                                    left join Machine_master_1925 machine_master on t_order.Pump_number=machine_master.Id
                                    where CONVERT(VARCHAR,  ticket.[Start_Date], 23)>='{data.startDate}' and
									CONVERT(VARCHAR,  ticket.[Start_Date], 23)<'{data.endDate}'";
                var result = await sqlFunction.ExecuteSqlQuery(sqlString);


                if (result.Count() > 0)
                {

                    result.ForEach(x =>
                    {

                        if (!string.IsNullOrEmpty(x["part_time_users"]?.ToString()))
                        {

                            string part_time_users = x["part_time_users"].ToString();

                            var part_time_users_list = part_time_users.Split(',');
                            x.Add("part_time_users_list", part_time_users_list);
                        }
                        else
                        {
                            x.Add("part_time_users_list", new List<object>());
                        }
                    });
                }
                return new AddUpdateDelete<List<IDictionary<string, object>>>() { Status = true, Message = AppMessage.Success, Data = result };
            }
            catch (Exception ex)
            {
                return new AddUpdateDelete<List<IDictionary<string, object>>>() { Status = false, Message = ex.Message };
            }
        }


        public async Task<AddUpdateDelete<List<IDictionary<string, object>>>> GetCalendarPerStaffView(CalendarPerMachineRequestModal data)
        {

            try
            {
                string sqlString = $@"
                                     select distinct ticket.*,ticket.Id id,ticket.[Start_Date] [start],ticket.Site_Name+' <br/>'+ticket.Ticket_No title,t_order.Trailer_driver TD_Id,t_order.Operator_Name OP_Id,t_order.Pump_category Pump_Cat_Id,t_order.Pump_number Pump_Number_Id, 
                                    operator.English_Name OP_Name_En, operator.Chinese_Name OP_Name_Chi,operator.Address_District OP_Dist_Id,operator_dist.District_Name OP_Dist_Name,
                                    trailer_d.English_Name TD_Name_En, trailer_d.Chinese_Name TD_Name_Chi,trailer_d.Address_District TD_Dist_Id,trailer_d_dist.District_Name TD_Dist_Name,
                                    p_type.Pump_Type,machine_master.Pump_Number,t_order.Part_time_pipe_fixer_name,
                                    STUFF(
                                        (
                                            SELECT ', ' + u.English_Name+' ('+d.District_Name+')'
                                            FROM  UsersMaster_1938 u 
	                                		join District_Master_1966 d on u.Address_District=d.Id
                                            WHERE ',' + t_order.Part_time_pipe_fixer_name + ',' LIKE '%,' + CAST(u.Id AS VARCHAR) + ',%'
                                            FOR XML PATH('')
                                        ), 1, 2, '') AS part_time_users
                                    from Ticket_Master_1926 ticket
                                    join Ticket_Order_Details_1941 t_order on ticket.Id=t_order.Ticket_Id
                                    left join UsersMaster_1938 operator on t_order.Operator_Name=operator.Id
                                    left join District_Master_1966 operator_dist on operator.Address_District=operator_dist.Id
                                    left join UsersMaster_1938 trailer_d on t_order.Trailer_driver=trailer_d.Id
                                    left join District_Master_1966 trailer_d_dist on trailer_d.Address_District=trailer_d_dist.Id
                                    left join Pump_type_1927 p_type on t_order.Pump_category=p_type.Id
                                    left join Machine_master_1925 machine_master on t_order.Pump_number=machine_master.Id
                                    where CONVERT(VARCHAR,  ticket.[Start_Date], 23)>='{data.startDate}' and
									CONVERT(VARCHAR,  ticket.[Start_Date], 23)<'{data.endDate}'";
                var result = await sqlFunction.ExecuteSqlQuery(sqlString);


                List<IDictionary<string, object>> events = new List<IDictionary<string, object>>();
                if (result.Count() > 0)
                {

                    var trailerDriverList = result.Where(x => x["TD_Id"] != null && !string.IsNullOrEmpty(x["TD_Id"].ToString())).Select(x => new StaffCalendarData { userId = x["TD_Id"].ToString(), EventId = Convert.ToInt32(x["Id"]) }).ToList();
                    var operatorList = result.Where(x => x["OP_Id"] != null && !string.IsNullOrEmpty(x["OP_Id"].ToString())).Select(x => new StaffCalendarData { userId = x["OP_Id"].ToString(), EventId = Convert.ToInt32(x["Id"]) }).ToList();
                    var partTimeList = new List<StaffCalendarData>();

                    result.ForEach(x =>
                    {
                        if (!string.IsNullOrEmpty(x["part_time_users"]?.ToString()))
                        {
                            string part_time_users = x["part_time_users"].ToString();
                            var part_time_users_list = part_time_users.Split(',');
                            x.Add("part_time_users_list", part_time_users_list);

                            var Part_time_pipe_fixer_Ids = x["Part_time_pipe_fixer_name"].ToString().Split(',');

                            Part_time_pipe_fixer_Ids.ToList().ForEach(y => partTimeList.Add(new StaffCalendarData { userId = y, EventId = Convert.ToInt32(x["Id"]) }));
                        }
                        else
                        {
                            x.Add("part_time_users_list", new List<object>());
                        }
                    });
                    var allUsers = new List<StaffCalendarData>();
                    allUsers.AddRange(partTimeList);
                    allUsers.AddRange(trailerDriverList);
                    allUsers.AddRange(operatorList);
                    allUsers = allUsers.Distinct().ToList();


                    allUsers.ForEach(x =>
                    {
                        var eventdetails = result.Where(y => y["Id"].ToString() == x.EventId.ToString()).FirstOrDefault();
                        var e = new
                        {
                            title = eventdetails["title"],
                            resourceId = x.userId,
                            start = eventdetails["start"] + "T00:00:00",
                            end = eventdetails["start"] + "T00:00:00",
                            details = eventdetails
                        }.ToDictionary();

                        events.Add(e);
                    });




                }
                return new AddUpdateDelete<List<IDictionary<string, object>>>() { Status = true, Message = AppMessage.Success, Data = events };
            }
            catch (Exception ex)
            {
                return new AddUpdateDelete<List<IDictionary<string, object>>>() { Status = false, Message = ex.Message };
            }
        }


        public async Task<AddUpdateDelete> updateDispatch(CalendarDispatch data)
        {


            string sqlString = $@"select *from Ticket_Master_1926 where Ticket_No='{data.ticket}'";

            var result = await sqlFunction.ExecuteSqlQuery(sqlString);

            if (result.Count() > 0)
            {

                var ticketId = result.FirstOrDefault()["Id"];

                if (data.type == "pump-machine")
                {

                    sqlString = $@"select * from Machine_master_1925 where Id = '{data.id}'";

                    var tempData = await sqlFunction.ExecuteSqlQuery(sqlString);

                    sqlString = $@"update Ticket_Order_Details_1941 set Pump_number='{data.id}', Pump_category = '{tempData[0]["Pump_Type"]?.ToString()}' where Ticket_Id='{ticketId}'
                                   update DispatchLogMaster_1977 set Dispatch_Status='Dispatched' where Ticket_Id = '{ticketId}' and Dispatch_Status = 'Pending' and Type_Id = '{data.id}' and Dispatch_Type = '{data.type}'
                                   update Ticket_Master_1926 set Status = 'Published' where Id = '{ticketId}'
                                   ";

                    var updateResult = await sqlFunction.ExecuteSqlCommandQuery(sqlString);
                    if (updateResult > 0)
                    {
                        return new AddUpdateDelete() { Status = true, Message = AppMessage.Success };
                    }
                    return new AddUpdateDelete() { Status = false, Message = "not found" };
                }

                if (data.type == "operator")
                {

                    sqlString = $@"update Ticket_Order_Details_1941 set Operator_Name='{data.id}' where Ticket_Id='{ticketId}'
                                   update DispatchLogMaster_1977 set Dispatch_Status='Dispatched' where Ticket_Id = '{ticketId}' and Dispatch_Status = 'Pending' and Type_Id = '{data.id}' and Dispatch_Type = '{data.type}'
                                    update Ticket_Master_1926 set Status = 'Published' where Id = '{ticketId}'                                   
                                    ";

                    var updateResult = await sqlFunction.ExecuteSqlCommandQuery(sqlString);
                    if (updateResult > 0)
                    {
                        return new AddUpdateDelete() { Status = true, Message = AppMessage.Success };
                    }
                    return new AddUpdateDelete() { Status = false, Message = "not found" };
                }

                if (data.type == "trailer")
                {

                    sqlString = $@"update Ticket_Order_Details_1941 set Trailer_driver='{data.id}' where Ticket_Id='{ticketId}'
                                   update DispatchLogMaster_1977 set Dispatch_Status='Dispatched' where Ticket_Id = '{ticketId}' and Dispatch_Status = 'Pending' and Type_Id = '{data.id}' and Dispatch_Type = '{data.type}'
                                   update Ticket_Master_1926 set Status = 'Published' where Id = '{ticketId}'
                                   ";

                    var updateResult = await sqlFunction.ExecuteSqlCommandQuery(sqlString);
                    if (updateResult > 0)
                    {
                        return new AddUpdateDelete() { Status = true, Message = AppMessage.Success };
                    }
                    return new AddUpdateDelete() { Status = false, Message = "not found" };
                }

                if (data.type == "workres")
                {
                    int counter = 1;
                    sqlString = $@"declare @value varchar
                                        declare @totalAllowed_{counter} int
                                        declare @currentWorkers_{counter} int 
                                        set @totalAllowed_{counter} = (select Number_of_part_time from Ticket_Order_Details_1941 where Ticket_Id = '{ticketId}')
                                        set @currentWorkers_{counter} = (select count(*) from dbo.SplitString((select Part_time_pipe_fixer_name from Ticket_Order_Details_1941 where Ticket_Id = '{ticketId}'), ',') where Item > 0)
                                        begin
                                        if(cast(@totalAllowed_{counter} as int) > cast(@currentWorkers_{counter} as int))
                                        begin
	                                        set @value = (select Part_time_pipe_fixer_name from Ticket_Order_Details_1941 where Ticket_Id='{ticketId}')
								            update Ticket_Order_Details_1941 set Part_time_pipe_fixer_name = case when (@value IS NULL or @value = '') then '{data.id}' else Part_time_pipe_fixer_name + ',{data.id}' end where Ticket_Id='{ticketId}'                                   
                                            update DispatchLogMaster_1977 set Dispatch_Status='Dispatched' where Ticket_Id = '{ticketId}' and Dispatch_Status = 'Pending' and Type_Id in ({data.id}) and Dispatch_Type = '{data.type}'
                                            update Ticket_Master_1926 set Status = 'Published' where Id = '{ticketId}'
                                   
                                        end
                                        end
                                   ";

                    var updateResult = await sqlFunction.ExecuteSqlCommandQuery(sqlString);

                    // sort the ids of pipe fixer name
                    sqlString = $@"select Part_time_pipe_fixer_name as 'name' from Ticket_Order_Details_1941 where Ticket_Id = '{ticketId}'";

                    var updateResult2 = await sqlFunction.ExecuteSqlQuery(sqlString);
                    if (updateResult2[0]["name"].ToString().Contains(','))
                    {

                        List<int> Ids = new List<int>();

                        var slitData = updateResult2[0]["name"]?.ToString().Split(',').ToList();

                        slitData.ForEach(x =>
                        {
                            Ids.Add(Convert.ToInt32(x));
                        });

                        Ids.Sort();

                        string dataIds = "";

                        Ids.ForEach(x =>
                        {
                            dataIds += "," + x;
                        });

                        sqlString = $@"update Ticket_Order_Details_1941 set Part_time_pipe_fixer_name = '{dataIds.Substring(1)}' where Ticket_Id = '{ticketId}'";

                        updateResult = await sqlFunction.ExecuteSqlCommandQuery(sqlString);
                    }

                    if (updateResult == -1)
                    {
                        return new AddUpdateDelete() { Status = true, Message = Resource.You_have_already_added_maximum_no_of_workers };
                    }
                    else
                    {
                        return new AddUpdateDelete() { Status = true, Message = AppMessage.Success };
                    }

                }

                List<DispatchDTO> whatsappDTOList = new List<DispatchDTO>();
                UserIdentity userIdentity = new UserIdentity();

                var dataRequestQuery = $@"select (f.Site_Contact_Person + ' ' + f.Site_Contact_Phone) as 'site_contact_person_phone', user_m2.English_Name, f.Id as TicketId, f.Start_Date, client.Customer_Name, cont.Site_Name, cont.Site_Address, f.Start_Time, machine.Pump_Number, ord.Number_of_part_time, user_m.Mobile_No
                                        ,STUFF((SELECT ', ' + R.English_Name  FROM UsersMaster_1938 AS R WHERE R.Id in (SELECT CAST(Item AS INTEGER) FROM dbo.SplitString(ord.Part_time_pipe_fixer_name, ',')) FOR XML PATH('') ) ,1,1,'') 'PartTimeFixerName'
                                        ,STUFF((SELECT ', ' + R.Mobile_No FROM UsersMaster_1938 AS R WHERE R.Id in (SELECT CAST(Item AS INTEGER) FROM dbo.SplitString(ord.Part_time_pipe_fixer_name, ',')) FOR XML PATH('') ) ,1,1,'') 'PartTimeFixerMobile'
                                        from Ticket_Master_1926 f
                                        join Ticket_Order_Details_1941 ord on ord.Ticket_Id = f.Id
										join UsersMaster_1938 user_m2 on user_m2.Id = {userIdentity.GetUserId()}
                                        join Contract_1922 cont on cont.Id = f.Contract_No
                                        left join Client_Master_1924 client on client.Id = cont.Customer_Company
                                        left join Machine_master_1925 machine on machine.Id = ord.Pump_number
                                        left join UsersMaster_1938 user_m on user_m.Id = ord.Operator_Name
                                      where f.Id in = {data.ticket}";
                var TemplateData = await sqlFunction.ExecuteSqlQuery(dataRequestQuery);

                foreach (var item in TemplateData)
                {
                    whatsappDTOList.Add(new DispatchDTO()
                    {
                        Customer_Company = item["Customer_Name"]?.ToString(),
                        Staff_Name = item["English_Name"]?.ToString(),
                        TicketId = item["TicketId"]?.ToString(),
                        Number_Of_Parttime = item["Number_of_part_time"]?.ToString(),
                        Pump_Machine_Number = item["Pump_Number"]?.ToString(),
                        Site_Location = item["Site_Address"]?.ToString(),
                        Site_Name = item["Site_Name"]?.ToString(),
                        Site_Contact_Person_Phone = item["site_contact_person_phone"]?.ToString(),
                        Ticket_Start_Time = item["Start_Time"]?.ToString(),
                        Ticket_Work_Date = item["Start_Date"]?.ToString(),
                        OperatorContactNo = item["Mobile_No"]?.ToString(),
                        PipeFixerContactNo = item["PartTimeFixerMobile"]?.ToString(),
                        Parttime_List = item["PartTimeFixerName"]?.ToString(),
                    });
                }

                // Send Whatsapp notification
                var WhatsappResult = await whatsappService.SendDispatchNotification(whatsappDTOList);

                return new AddUpdateDelete() { Status = false, Message = AppMessage.InvaidRequest };

            }
            return new AddUpdateDelete() { Status = false, Message = Resource.Ticket_not_found };
        }

        public async Task<AddUpdateDelete> DispatchAll(CalendarDispatchAll model)
        {
            if (string.IsNullOrEmpty(model.ticket))
            {
                // dispatch all case

                string ticketSqlString = $@"  select ticket.*,t_order.Trailer_driver TD_Id, t_order.Part_time_pipe_fixer_name,t_order.Operator_Name OP_Id, t_order.Number_of_part_time, t_order.Pump_category Pump_Cat_Id,t_order.Pump_number Pump_Number_Id, 
                                    operator.English_Name OP_Name_En, operator.Chinese_Name OP_Name_Chi,operator.Address_District OP_Dist_Id,operator_dist.District_Name OP_Dist_Name,
                                    trailer_d.English_Name TD_Name_En, trailer_d.Chinese_Name TD_Name_Chi,trailer_d.Address_District TD_Dist_Id,trailer_d_dist.District_Name TD_Dist_Name,
                                    p_type.Pump_Type,machine_master.Pump_Number,
                                    STUFF(
                                        (
                                            SELECT ', ' + u.English_Name+' ('+d.District_Name+')'
                                            FROM  UsersMaster_1938 u 
	                                		join District_Master_1966 d on u.Address_District=d.Id
                                            WHERE ',' + t_order.Part_time_pipe_fixer_name + ',' LIKE '%,' + CAST(u.Id AS VARCHAR) + ',%'
                                            FOR XML PATH('')
                                        ), 1, 2, '') AS part_time_users
                                    from Ticket_Master_1926 ticket
                                    join Ticket_Order_Details_1941 t_order on ticket.Id=t_order.Ticket_Id
                                    left join UsersMaster_1938 operator on t_order.Operator_Name=operator.Id
                                    left join District_Master_1966 operator_dist on operator.Address_District=operator_dist.Id
                                    left join UsersMaster_1938 trailer_d on t_order.Trailer_driver=trailer_d.Id
                                    left join District_Master_1966 trailer_d_dist on trailer_d.Address_District=trailer_d_dist.Id
                                    left join Pump_type_1927 p_type on t_order.Pump_category=p_type.Id
                                    left join Machine_master_1925 machine_master on t_order.Pump_number=machine_master.Id
                                    where CONVERT(VARCHAR,  ticket.[Start_Date], 23)='{model.startDate}'";
                var ticketResult = await sqlFunction.ExecuteSqlQuery(ticketSqlString);

                if (ticketResult.Count() > 0)
                {
                    model.ticket = "";
                    ticketResult.ForEach(x =>
                    {
                        model.ticket += "," + x["Id"]?.ToString();
                    });
                    model.ticket = model.ticket.Substring(1);
                }

            }
            else
            {
                // dispatch single ticket case: it already has a single Ticket Id
            }


            // get all data to be dispatched
            string dataRequestQuery = $@"select * from DispatchLogMaster_1977 f
                                      where f.Dispatch_Status = 'Pending' and f.Ticket_Id in ({model.ticket})";
            var DispatchData = await sqlFunction.ExecuteSqlQuery(dataRequestQuery);

            // generate query to dispatch all data
            if (DispatchData.Count > 0)
            {
                var sqlString = $@"declare @value varchar
                                    ";

                var counter = 0;

                foreach (var x in DispatchData)
                {
                    counter++;
                    CalendarDispatch data = new CalendarDispatch();
                    data.id = x["Type_Id"]?.ToString();
                    data.type = x["Dispatch_Type"]?.ToString();

                    var ticketId = x["Ticket_Id"]?.ToString();

                    if (data.type == "pump-machine")
                    {
                        var tempsqlString = $@"select * from Machine_master_1925 where Id = '{data.id}'";

                        var tempData = await sqlFunction.ExecuteSqlQuery(tempsqlString);

                        sqlString += $@"update Ticket_Order_Details_1941 set Pump_number='{data.id}', Pump_category = '{tempData[0]["Pump_Type"]?.ToString()}' where Ticket_Id='{ticketId}'
                                   update DispatchLogMaster_1977 set Dispatch_Status='Dispatched' where Ticket_Id = '{ticketId}' and Dispatch_Status = 'Pending' and Type_Id = '{data.id}' and Dispatch_Type = '{data.type}'
                                   update Ticket_Master_1926 set Status = 'Published' where Id = '{ticketId}'
                                   ";

                    }

                    if (data.type == "operator")
                    {

                        sqlString += $@"update Ticket_Order_Details_1941 set Operator_Name='{data.id}' where Ticket_Id='{ticketId}'
                                   update DispatchLogMaster_1977 set Dispatch_Status='Dispatched' where Ticket_Id = '{ticketId}' and Dispatch_Status = 'Pending' and Type_Id = '{data.id}' and Dispatch_Type = '{data.type}'
                                   update Ticket_Master_1926 set Status = 'Published' where Id = '{ticketId}'
                                   ";

                    }

                    if (data.type == "trailer")
                    {

                        sqlString += $@"update Ticket_Order_Details_1941 set Trailer_driver='{data.id}' where Ticket_Id='{ticketId}'
                                   update DispatchLogMaster_1977 set Dispatch_Status='Dispatched' where Ticket_Id = '{ticketId}' and Dispatch_Status = 'Pending' and Type_Id = '{data.id}' and Dispatch_Type = '{data.type}'
                                   update Ticket_Master_1926 set Status = 'Published' where Id = '{ticketId}'
                                   ";

                    }

                    if (data.type == "workres")
                    {

                        sqlString += $@"
                                        declare @totalAllowed_{counter} int
                                        declare @currentWorkers_{counter} int 
                                        set @totalAllowed_{counter} = (select Number_of_part_time from Ticket_Order_Details_1941 where Ticket_Id = '{ticketId}')
                                        set @currentWorkers_{counter} = (select count(*) from dbo.SplitString((select Part_time_pipe_fixer_name from Ticket_Order_Details_1941 where Ticket_Id = '{ticketId}'), ',') where Item > 0)
                                        begin
                                        if(cast(@totalAllowed_{counter} as int) > cast(@currentWorkers_{counter} as int))
                                        begin
	                                        set @value = (select Part_time_pipe_fixer_name from Ticket_Order_Details_1941 where Ticket_Id='{ticketId}')
	                                        update Ticket_Order_Details_1941 set Part_time_pipe_fixer_name = case when (@value IS NULL or @value = '') then '{data.id}' else Part_time_pipe_fixer_name + ',{data.id}' end where Ticket_Id='{ticketId}'                                   
                                            update DispatchLogMaster_1977 set Dispatch_Status='Dispatched' where Ticket_Id = '{ticketId}' and Dispatch_Status = 'Pending' and Type_Id in ({data.id}) and Dispatch_Type = '{data.type}'
                                            update Ticket_Master_1926 set Status = 'Published' where Id = '{ticketId}'
                                        end
                                        end								   
                                   ";

                    }
                };

                var updateResult = await sqlFunction.ExecuteSqlCommandQuery(sqlString);

                List<DispatchDTO> whatsappDTOList = new List<DispatchDTO>();
                UserIdentity userIdentity = new UserIdentity();

                dataRequestQuery = $@"select (f.Site_Contact_Person + ' ' + f.Site_Contact_Phone) as 'site_contact_person_phone', user_m2.English_Name, f.Id as TicketId, f.Start_Date, client.Customer_Name, cont.Site_Name, cont.Site_Address, f.Start_Time, machine.Pump_Number, ord.Number_of_part_time, user_m.Mobile_No
                                        ,STUFF((SELECT ', ' + R.English_Name  FROM UsersMaster_1938 AS R WHERE R.Id in (SELECT CAST(Item AS INTEGER) FROM dbo.SplitString(ord.Part_time_pipe_fixer_name, ',')) FOR XML PATH('') ) ,1,1,'') 'PartTimeFixerName'
                                        ,STUFF((SELECT ', ' + R.Mobile_No FROM UsersMaster_1938 AS R WHERE R.Id in (SELECT CAST(Item AS INTEGER) FROM dbo.SplitString(ord.Part_time_pipe_fixer_name, ',')) FOR XML PATH('') ) ,1,1,'') 'PartTimeFixerMobile'
                                        from Ticket_Master_1926 f
                                        join Ticket_Order_Details_1941 ord on ord.Ticket_Id = f.Id
										join UsersMaster_1938 user_m2 on user_m2.Id = {userIdentity.GetUserId()}
                                        join Contract_1922 cont on cont.Id = f.Contract_No
                                        left join Client_Master_1924 client on client.Id = cont.Customer_Company
                                        left join Machine_master_1925 machine on machine.Id = ord.Pump_number
                                        left join UsersMaster_1938 user_m on user_m.Id = ord.Operator_Name
                                      where f.Id in ({model.ticket})";
                var TemplateData = await sqlFunction.ExecuteSqlQuery(dataRequestQuery);

                foreach (var item in TemplateData)
                {
                    whatsappDTOList.Add(new DispatchDTO()
                    {
                        Customer_Company = item["Customer_Name"]?.ToString(),
                        Staff_Name = item["English_Name"]?.ToString(),
                        TicketId = item["TicketId"]?.ToString(),
                        Number_Of_Parttime = item["Number_of_part_time"]?.ToString(),
                        Pump_Machine_Number = item["Pump_Number"]?.ToString(),
                        Site_Location = item["Site_Address"]?.ToString(),
                        Site_Name = item["Site_Name"]?.ToString(),
                        Site_Contact_Person_Phone = item["site_contact_person_phone"]?.ToString(),
                        Ticket_Start_Time = item["Start_Time"]?.ToString(),
                        Ticket_Work_Date = item["Start_Date"]?.ToString(),
                        OperatorContactNo = item["Mobile_No"]?.ToString(),
                        PipeFixerContactNo = item["PartTimeFixerMobile"]?.ToString(),
                        Parttime_List = item["PartTimeFixerName"]?.ToString(),
                    });
                }

                // Send Whatsapp notification
                var WhatsappResult = await whatsappService.SendDispatchNotification(whatsappDTOList);

                // sort the ids of pipe fixer name
                for (int i = 0; i < DispatchData.Count; i++)
                {
                    var ticketId = DispatchData[i]["Ticket_Id"]?.ToString();
                    // sort the ids of pipe fixer name
                    sqlString = $@"select Part_time_pipe_fixer_name as 'name' from Ticket_Order_Details_1941 where Ticket_Id = '{ticketId}'";

                    var updateResult2 = await sqlFunction.ExecuteSqlQuery(sqlString);


                    if (updateResult2[0]["name"].ToString().Contains(","))
                    {
                        List<int> Ids = new List<int>();

                        var slitData = updateResult2[0]["name"]?.ToString().Split(',').ToList();

                        slitData.ForEach(x =>
                        {
                            Ids.Add(Convert.ToInt32(x));
                        });

                        Ids.Sort();

                        string dataIds = "";

                        Ids.ForEach(x =>
                        {
                            dataIds += "," + x;
                        });

                        sqlString = $@"update Ticket_Order_Details_1941 set Part_time_pipe_fixer_name = '{dataIds.Substring(1)}' where Ticket_Id = '{ticketId}'";

                        var updateResult3 = await sqlFunction.ExecuteSqlCommandQuery(sqlString);
                    }


                }

                if (updateResult > 0)
                {
                    return new AddUpdateDelete() { Status = true, Message = Resource.Dispatched_Successfully };
                }
                else
                {
                    return new AddUpdateDelete() { Status = false, Message = Resource.You_have_already_added_maximum_no_of_workers };
                }
            }
            else
            {
                return new AddUpdateDelete() { Status = true, Message = Resource.Nothing_pending_to_dispatch };
            }

        }


        #endregion


        public async Task<AddUpdateDelete> GetPumpCategoryFromContract(int id)
        {
            try
            {
                string sqlString = $@"select distinct contract_q.Id,contract_q.Item_number, item_type.Item_Type from Contract_Quotation_1931 contract_q
                                    join Contract_1922 contr on contr.Id=contract_q.Contract_Id
                                    join Ticket_Master_1926 tm on tm.Contract_No=contr.Id
									join Item_type_master_1956 item_type on item_type.Id = contract_q.Item_type
                                    where tm.Id={id} and contract_q.Is_Pump_Machine='YES'";

                var data = await sqlFunction.ExecuteSqlQuery(sqlString);
                return new AddUpdateDelete() { Status = true, Message = "Success", Data = data };
            }
            catch (Exception ex)
            {
                return new AddUpdateDelete() { Status = false, Message = ex.Message };
            }
        }

        public async Task<AddUpdateDelete> UpdateTicketStatus(int TicketId, string Status)
        {
            try
            {
                string sqlString = $@"Update Ticket_Master_1926 set Status = '{Status}' where Id = {TicketId}";

                var data = await sqlFunction.ExecuteSqlCommandQuery(sqlString);
                return new AddUpdateDelete() { Status = true, Message = "Success", Data = data };
            }
            catch (Exception ex)
            {
                return new AddUpdateDelete() { Status = false, Message = ex.Message };
            }
        }



        public async Task<IDictionary<string, object>> GetContractBySitePersonId(int id)
        {

            var sqlString = $@"declare @contract nvarchar(10)='';
                              select  @contract=Contract_Id from Site_Contact_Person_1971 where Id={id}
                              select *from Contract_1922 where Id=@contract";

            var data = await sqlFunction.ExecuteSqlQuery(sqlString);
            if (data.Count() > 0)
            {
                return data.FirstOrDefault();
            }
            return null;
        }


        public async Task<IDictionary<string, object>> GetClientByContactPersonId(int id)
        {

            var sqlString = $@"declare @clientId nvarchar(10)='';
                               select  @clientId=Client_Id from Contact_Person_Master_1960 where Id={id}
                               select *from Client_Master_1924 where Id=@clientId";

            var data = await sqlFunction.ExecuteSqlQuery(sqlString);
            if (data.Count() > 0)
            {
                return data.FirstOrDefault();
            }
            return null;
        }
    }
}
