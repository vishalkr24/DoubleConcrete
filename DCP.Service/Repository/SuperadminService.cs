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
using DCP.Utility.Resources;
using System.Data;
using System.Reactive.Subjects;
using System.Data.SqlTypes;
using System.Security.Policy;
using System.Windows.Forms;
using DCP.DTO.Superadmin;

namespace DCP.Service.Repository
{
    public class SuperadminService : ISuperadminService
    {
        private readonly ISqlFunction sqlFunction;
        private readonly IFormAPIRepository formAPIRepository;
        private readonly IWhatsappService whatsappService;
        private readonly IAdminService adminService;

        public SuperadminService(ISqlFunction sqlFunction, IFormAPIRepository formAPIRepository, IWhatsappService whatsappService, IAdminService adminService)
        {
            this.sqlFunction = sqlFunction;
            this.formAPIRepository = formAPIRepository;
            this.whatsappService = whatsappService;
            this.adminService = adminService;
        }

        public async Task<AddUpdateDelete> AddMigrationHistory(MigrationHistoryDTO model)
        {

            Form_DataTable dataTable = new Form_DataTable();
            dataTable.action = (int)FormAction.Save;
            dataTable.formId = 208547;
            dataTable.created_at = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
            dataTable.formfieldDataListTemp = CustomMethods.ConvertDicToNameValuePair(model.ToDictionary());
            dataTable.formGroupKey = Guid.NewGuid().ToString();

            var formResult = (await formAPIRepository.GeneratedFormData(dataTable)).Data;

            if (formResult.res == 1)
            {
                return new AddUpdateDelete()
                {
                    Status = true,
                    Message = AppMessage.Success,
                    Data = formResult.Id.ToString(),
                };
            }
            else
            {
                return new AddUpdateDelete()
                {
                    Status = false,
                    Message = AppMessage.SomeInternalError,
                };
            }

        }

        public async Task<AddUpdateDelete> UploadAllMasterData(List<DataTable> Sheets, string MigrationHistoryId)
        {
            List<ContractMaster_MasterDataModel> ContractpublishList = new List<ContractMaster_MasterDataModel>();

            string SavePointName = Guid.NewGuid().ToString() + "_" + DateTime.Now.ToString("yyyyMMdd_HHmmss");
            string Response = $@"";
            #region Sheet 1: Item Type Master
            try
            {
                string sqlString = $@"select * from Item_type_master_1956";
                var data = await sqlFunction.ExecuteSqlQuery(sqlString);

                DataTable Sheet1 = Sheets[0];
                List<ItemType_MasterDataModel> publishList = new List<ItemType_MasterDataModel>();
                List<string> requestList = new List<string>();
                List<string> formGroupKeyListTemp = new List<string>();

                if (Sheet1.Rows.Count > 0)
                {
                    Sheet1 = Sheet1.Rows
                    .Cast<DataRow>()
                    .Where(row => !row.ItemArray.All(f => f is DBNull))
                    .CopyToDataTable();

                    foreach (DataRow dr in Sheet1.Rows)
                    {
                        if (!string.IsNullOrEmpty(dr["Item Type"]?.ToString()))
                        {
                            if (data.Find(x => x["Item_Type"]?.ToString() == dr["Item Type"]?.ToString() && x["Item_Type_EN"]?.ToString() == dr["Item Type EN"]?.ToString()) is null)
                            {
                                publishList.Add(new ItemType_MasterDataModel()
                                {
                                    Item_Type = dr["Item Type"]?.ToString(),
                                    Item_Type_EN = dr["Item Type EN"]?.ToString()
                                });
                            }
                        }
                    }

                    if (publishList.Count > 0)
                    {
                        publishList.ForEach(x =>
                        {
                            requestList.Add(CustomMethods.ConvertDicToNameValuePair(x.ToDictionary()));
                            formGroupKeyListTemp.Add(Guid.NewGuid().ToString());
                        });

                        Form_DataTable request = new Form_DataTable();
                        request.action = (int)FormAction.Save;
                        request.formId = (int)FormSetting.ItemTypeMaster;
                        request.IsMaxOneRecordPerUser = false;
                        request.formfieldDataListTempList = requestList.ToArray();
                        request.formGroupKeyListTemp = formGroupKeyListTemp.ToArray();
                        var formResult2 = (await formAPIRepository.BulkGeneratedFormData(request)).Data;

                        if (formResult2.res == 1)
                        {
                            Response += "Sheet 1: Item Type Master\n" + publishList.Count + " Entries Inserted\n\n";
                        }
                        else
                        {
                            Response += "Sheet 1: Item Type Master\nError: Error occured while inserting data\n\n";
                        }

                    }
                    else
                    {
                        Response += "Sheet 1: Item Type Master\nNo Entries Inserted\n\n";
                    }
                }
                else
                {
                    Response += "Sheet 1: Item Type Master\nNo Entries Found\n\n";
                }


            }
            catch (Exception ex)
            {
                Response += "Sheet 1: Item Type Master\nError: " + ex.Message.ToString().Replace("'", "''") + "\n\n";
            }
            #endregion

            #region Sheet 2: Item Master
            try
            {
                string sqlString = $@"select * from Item_master_1955";
                var data = await sqlFunction.ExecuteSqlQuery(sqlString);

                sqlString = $@"select * from Item_type_master_1956";
                var data2 = await sqlFunction.ExecuteSqlQuery(sqlString);

                DataTable Sheet1 = Sheets[1];
                List<Item_MasterDataModel> publishList = new List<Item_MasterDataModel>();
                List<string> requestList = new List<string>();
                List<string> formGroupKeyListTemp = new List<string>();

                if (Sheet1.Rows.Count > 0)
                {
                    Sheet1 = Sheet1.Rows
                    .Cast<DataRow>()
                    .Where(row => !row.ItemArray.All(f => f is DBNull))
                    .CopyToDataTable();

                    foreach (DataRow dr in Sheet1.Rows)
                    {
                        if (!string.IsNullOrEmpty(dr["Item number"]?.ToString()) && !string.IsNullOrEmpty(dr["Item type"]?.ToString()))
                        {
                            if (data.Find(x => x["Item_number"]?.ToString() == dr["Item number"]?.ToString()) == null)
                            {
                                string itemTypeId = null;
                                if (data2.FirstOrDefault(x => x["Item_Type"]?.ToString() == dr["Item type"]?.ToString() || x["Item_Type_EN"]?.ToString() == dr["Item type"]?.ToString()) != null)
                                {
                                    itemTypeId = data2.FirstOrDefault(x => x["Item_Type"]?.ToString() == dr["Item type"]?.ToString() || x["Item_Type_EN"]?.ToString() == dr["Item type"]?.ToString())["Id"]?.ToString();
                                }

                                publishList.Add(new Item_MasterDataModel()
                                {
                                    Is_Pump_Machine = dr["Pump machine?"]?.ToString(),
                                    Item_Brand = dr["Brand"]?.ToString(),
                                    Item_Day_Rate = dr["Item Day Rate"]?.ToString(),
                                    Item_Month_Rate = dr["Item Monthly Rate"]?.ToString(),
                                    Item_description = dr["Item description"]?.ToString(),
                                    Item_number = dr["Item number"]?.ToString(),
                                    Item_Remarks = dr["Remarks"]?.ToString(),
                                    Item_Size = dr["Size"]?.ToString(),
                                    Item_Standard = dr["Standard"]?.ToString(),
                                    Item_type = itemTypeId,
                                    Item_Type_English = itemTypeId,
                                    Item_Unit = dr["Item Unit"]?.ToString(),
                                    Item_Unit_Rate = dr["Item Unit Rate"]?.ToString()
                                });
                            }
                        }

                    }

                    if (publishList.Count > 0)
                    {
                        publishList.ForEach(x =>
                        {
                            requestList.Add(CustomMethods.ConvertDicToNameValuePair(x.ToDictionary()));
                            formGroupKeyListTemp.Add(Guid.NewGuid().ToString());
                        });

                        Form_DataTable request = new Form_DataTable();
                        request.action = (int)FormAction.Save;
                        request.formId = (int)FormSetting.ItemMaster;
                        request.IsMaxOneRecordPerUser = false;
                        request.formfieldDataListTempList = requestList.ToArray();
                        request.formGroupKeyListTemp = formGroupKeyListTemp.ToArray();
                        var formResult2 = (await formAPIRepository.BulkGeneratedFormData(request)).Data;

                        if (formResult2.res == 1)
                        {
                            Response += "Sheet 2: Item Master\n" + publishList.Count + " Entries Inserted\n\n";
                        }
                        else
                        {
                            Response += "Sheet 2: Item Master\nError: Error occured while inserting data\n\n";
                        }

                    }
                    else
                    {
                        Response += "Sheet 2: Item Master\nNo Entries Inserted\n\n";
                    }
                }
                else
                {
                    Response += "Sheet 2: Item Master\nNo Entries Found\n\n";
                }


            }
            catch (Exception ex)
            {
                Response += "Sheet 2: Item Master\nError: " + ex.Message.ToString().Replace("'", "''") + "\n\n";
            }
            #endregion

            #region Sheet 3: Client Master
            try
            {
                string sqlString = $@"select * from Client_Master_1924";
                var data = await sqlFunction.ExecuteSqlQuery(sqlString);

                DataTable Sheet1 = Sheets[2];
                List<ClientMaster_MasterDataModel> publishList = new List<ClientMaster_MasterDataModel>();
                List<string> requestList = new List<string>();
                List<string> formGroupKeyListTemp = new List<string>();

                if (Sheet1.Rows.Count > 0)
                {
                    Sheet1 = Sheet1.Rows
                    .Cast<DataRow>()
                    .Where(row => !row.ItemArray.All(f => f is DBNull))
                    .CopyToDataTable();

                    foreach (DataRow dr in Sheet1.Rows)
                    {
                        if (!string.IsNullOrEmpty(dr["Customer name"]?.ToString()))
                        {
                            if (data.Find(x => x["Customer_Name"]?.ToString() == dr["Customer name"]?.ToString()) == null)
                            {
                                publishList.Add(new ClientMaster_MasterDataModel()
                                {
                                    Customer_Name = dr["Customer name"]?.ToString(),
                                    Customer_No = dr["Customer number"]?.ToString(),
                                    Email = dr["Email"]?.ToString(),
                                    Remarks = dr["Remarks"]?.ToString()
                                });
                            }
                        }
                    }

                    if (publishList.Count > 0)
                    {
                        publishList.ForEach(x =>
                        {
                            requestList.Add(CustomMethods.ConvertDicToNameValuePair(x.ToDictionary()));
                            formGroupKeyListTemp.Add(Guid.NewGuid().ToString());
                        });

                        Form_DataTable request = new Form_DataTable();
                        request.action = (int)FormAction.Save;
                        request.formId = (int)FormSetting.ClientMasterForm;
                        request.IsMaxOneRecordPerUser = false;
                        request.formfieldDataListTempList = requestList.ToArray();
                        request.formGroupKeyListTemp = formGroupKeyListTemp.ToArray();
                        var formResult2 = (await formAPIRepository.BulkGeneratedFormData(request)).Data;

                        if (formResult2.res == 1)
                        {
                            Response += "Sheet 3: Client Master\n" + publishList.Count + " Entries Inserted\n\n";
                        }
                        else
                        {
                            Response += "Sheet 3: Client Master\nError: Error occured while inserting data\n\n";
                        }

                    }
                    else
                    {
                        Response += "Sheet 3: Client Master\nNo Entries Inserted\n\n";
                    }
                }
                else
                {
                    Response += "Sheet 3: Client Master\nNo Entries Found\n\n";
                }

            }
            catch (Exception ex)
            {
                Response += "Sheet 3: Client Master\nError: " + ex.Message.ToString().Replace("'", "''") + "\n\n";
            }
            #endregion

            #region Sheet 4: Template Master
            try
            {
                string sqlString = $@"select * from Quotation_Item_templates_1932";
                var data = await sqlFunction.ExecuteSqlQuery(sqlString);

                DataTable Sheet1 = Sheets[3];
                List<TemplateMaster_MasterDataModel> publishList = new List<TemplateMaster_MasterDataModel>();
                List<string> requestList = new List<string>();
                List<string> formGroupKeyListTemp = new List<string>();

                if (Sheet1.Rows.Count > 0)
                {
                    Sheet1 = Sheet1.Rows
                    .Cast<DataRow>()
                    .Where(row => !row.ItemArray.All(f => f is DBNull))
                    .CopyToDataTable();
                    foreach (DataRow dr in Sheet1.Rows)
                    {
                        if (!string.IsNullOrEmpty(dr["Template name"]?.ToString()))
                        {
                            if (data.Find(x => x["Template_Name"]?.ToString() == dr["Template name"]?.ToString()) == null)
                            {
                                publishList.Add(new TemplateMaster_MasterDataModel()
                                {
                                    Template_Name = dr["Template name"]?.ToString(),
                                    Template_Description = dr["Template description"]?.ToString()
                                });
                            }
                        }
                    }
                    if (publishList.Count > 0)
                    {
                        publishList.ForEach(x =>
                        {
                            requestList.Add(CustomMethods.ConvertDicToNameValuePair(x.ToDictionary()));
                            formGroupKeyListTemp.Add(Guid.NewGuid().ToString());
                        });

                        Form_DataTable request = new Form_DataTable();
                        request.action = (int)FormAction.Save;
                        request.formId = (int)FormSetting.ItemsTemplateForm;
                        request.IsMaxOneRecordPerUser = false;
                        request.formfieldDataListTempList = requestList.ToArray();
                        request.formGroupKeyListTemp = formGroupKeyListTemp.ToArray();
                        var formResult2 = (await formAPIRepository.BulkGeneratedFormData(request)).Data;

                        if (formResult2.res == 1)
                        {
                            Response += "Sheet 4: Template Master\n" + publishList.Count + " Entries Inserted\n\n";
                        }
                        else
                        {
                            Response += "Sheet 4: Template Master\nError: Error occured while inserting data\n\n";
                        }

                    }
                    else
                    {
                        Response += "Sheet 4: Template Master\nNo Entries Inserted\n\n";
                    }
                }
                else
                {
                    Response += "Sheet 4: Template Master\nNo Entries Found\n\n";
                }



            }
            catch (Exception ex)
            {
                Response += "Sheet 4: Template Master\nError: " + ex.Message.ToString().Replace("'", "''") + "\n\n";
            }
            #endregion

            #region Sheet 5: Contract Master
            try
            {
                string sqlString = $@"select * from Quotation_Item_templates_1932";
                var data = await sqlFunction.ExecuteSqlQuery(sqlString);

                sqlString = $@"select * from Client_Master_1924";
                var data2 = await sqlFunction.ExecuteSqlQuery(sqlString);

                DataTable Sheet1 = Sheets[4];
                List<ContractMaster_MasterDataModel> publishList = new List<ContractMaster_MasterDataModel>();
                List<string> requestList = new List<string>();
                List<string> formGroupKeyListTemp = new List<string>();

                if (Sheet1.Rows.Count > 0)
                {
                    Sheet1 = Sheet1.Rows
                    .Cast<DataRow>()
                    .Where(row => !row.ItemArray.All(f => f is DBNull))
                    .CopyToDataTable();

                    foreach (DataRow dr in Sheet1.Rows)
                    {
                        if (!string.IsNullOrEmpty(dr["Customer name"]?.ToString()) && !string.IsNullOrEmpty(dr["Site name"]?.ToString()) && !string.IsNullOrEmpty(dr["Start time"]?.ToString()) && !string.IsNullOrEmpty(dr["End time"]?.ToString()))
                        {
                            if (!string.IsNullOrEmpty(dr["Sequence Number"]?.ToString()))
                            {
                                string ClientId = null;
                                if (data2.FirstOrDefault(x => x["Customer_Name"]?.ToString() == dr["Customer name"]?.ToString()) != null)
                                {
                                    ClientId = data2.FirstOrDefault(x => x["Customer_Name"]?.ToString() == dr["Customer name"]?.ToString())["Id"]?.ToString();
                                }

                                publishList.Add(new ContractMaster_MasterDataModel()
                                {
                                    Sequence_No = dr["Sequence Number"]?.ToString(),
                                    Customer_Company = ClientId,
                                    Site_Name = dr["Site name"]?.ToString(),
                                    Site_Address = dr["Site location"]?.ToString(),
                                    Contract_End_Date = dr["Contract end date"]?.ToString(),
                                    Contract_Start_Date = dr["Contract start date"]?.ToString(),
                                    Contract_Status = "Draft",
                                    Discount = dr["Discount"]?.ToString(),
                                    End_Time = dr["End time"]?.ToString(),
                                    Include_Oil = dr["Include oil"]?.ToString(),
                                    Operation_End_Time = dr["Operation end time"]?.ToString(),
                                    Operation_Start_Time = dr["Operation start time"]?.ToString(),
                                    Password_Option = dr["Need Password?"]?.ToString(),
                                    Payment_Term = dr["Payment term"]?.ToString(),
                                    Remarks = dr["Remarks"]?.ToString(),
                                    Site_Contact_Email = dr["Contact person email"]?.ToString(),
                                    Site_Contact_Fax = dr["Contact person fax"]?.ToString(),
                                    Site_Contact_Person = dr["Contact phone number"]?.ToString(),
                                    Site_Contact_Phone = dr["Customer contact person name"]?.ToString(),
                                    Start_Time = dr["Start time"]?.ToString(),
                                    Terms_Condition = dr["Terms and Condition"]?.ToString(),
                                    Text_password = dr["Password"]?.ToString(),
                                    Trailer_In_Time = dr["Trailer in time"]?.ToString(),
                                    Trailer_Out_Time = dr["Trailer out time"]?.ToString(),
                                    Whole_Day = dr["Whole day"]?.ToString()
                                });
                            }
                        }
                    }

                    if (publishList.Count > 0)
                    {
                        string FinalQuery = $@"declare @outputs varchar(max)
                                        set @outputs = ''
                                        ";

                        publishList.ForEach(x =>
                        {
                            FinalQuery += $@"INSERT INTO [dbo].[Contract_1922]                                       ([formGroupKey]                                       ,[formID]                                      ,[userID]                                       ,[Current_Status]                                       ,[cycle]                                       ,[MasterFormID]                                       ,[MasterFormRow]                                       ,[formRecordOrder]                                       ,[formRecordStatus]                                       ,[ApprovalStatus]                                       ,[Customer_Company]                                       ,[Customer_Code]                                       ,[created_at]                                      ,[updated_at]                                       ,[created_by]                                       ,[updated_by]                                       ,[MarkerMap_1686133678732]                                       ,[Password]                                       ,[Towing]                                       ,[Discount]                                       ,[Remarks]                                       ,[map_1686749189527]                                       ,[tabulator_Contract_Quotation]                                       ,[Contact_Person_Fax]                                       ,[Site_Latitude]                                       ,[Site_Longitude]                                       ,[Terms_Condition]                                       ,[Contract_Ref]                                       ,[Customer_Contact_Person_Name]                                       ,[Contact_Phone_Number]                                       ,[Contact_Person_Email]                                       ,[Contract_Start_Date]                                       ,[Contract_End_Date]                                       ,[Start_Time]                                       ,[End_Time]                                       ,[Operation_Start_Time]                                       ,[Operation_End_Time]                                       ,[Trailer_In_Time]                                       ,[Trailer_Out_Time]                                       ,[Payment_Term]                                       ,[Sales_Person]                                       ,[Sales_Phone_Number]                                       ,[Site_Name]                                       ,[Site_Address]                                       ,[Site_Contact_Person]                                       ,[Site_Contact_Phone]                                       ,[Site_Contact_Email]                                       ,[Site_Contact_Fax]                                       ,[Text_password]                                       ,[Cement_Mortar_Alternate]                                       ,[Whole_Day]                                       ,[Include_Oil]                                       ,[Latitude]                                       ,[Longitude]                                       ,[Password_Option]                                       ,[tabulator_SiteContactPerson]                                       ,[Contract_Status]                                       ,[Pdf_Path]                                       ,[Updated_User_Id]                                       ,[Site_Lat_Long_Comb])
                                 VALUES
                                       ('{Guid.NewGuid().ToString()}'                                       ,'208491'                                      ,'0'                                       ,'0'                                       ,'0'                                       ,'0'                                      ,'0'                                       ,'0'                                       ,'0'                                       ,null                                       ,'{x.Customer_Company}'                                       ,''                                       ,getDate()                                       ,getDate()                                       ,null                                       ,null                                       ,''
                                       ,null
                                       ,'0'
                                       ,'{x.Discount}'
                                       ,'{x.Remarks}'
                                       ,null
                                       ,null
                                       ,'{x.Site_Contact_Fax}'
                                       ,''
                                       ,''
                                       ,'{x.Terms_Condition}'
                                       ,''
                                       ,''
                                       ,''
                                       ,''
                                       ,'{x.Contract_Start_Date}'
                                       ,'{x.Contract_End_Date}'
                                       ,'{x.Start_Time}'
                                       ,'{x.End_Time}'
                                       ,'{x.Operation_Start_Time}'
                                       ,'{x.Operation_End_Time}'
                                       ,'{x.Trailer_In_Time}'
                                       ,'{x.Trailer_Out_Time}'
                                       ,'{x.Payment_Term}'
                                       ,''
                                       ,''
                                       ,'{x.Site_Name}'
                                       ,'{x.Site_Address}'
                                       ,'{x.Site_Contact_Person}'
                                       ,'{x.Site_Contact_Phone}'
                                       ,'{x.Site_Contact_Email}'
                                       ,'{x.Site_Contact_Fax}'
                                       ,'{x.Text_password}'
                                       ,''
                                       ,'{x.Whole_Day}'
                                       ,'{x.Include_Oil}'
                                       ,''
                                       ,''
                                       ,'{x.Password_Option}'
                                       ,null
                                       ,'{x.Contract_Status}'
                                       ,''
                                       ,null
                                       ,null)

                                        set @outputs += ',' + cast(SCOPE_IDENTITY() as varchar);

                                       ";
                        });

                        FinalQuery += $@"

                                select substring(@outputs, 2, len(@outputs)) as Ids
                                ";

                        var result = await sqlFunction.ExecuteSqlQuery(FinalQuery);

                        if (!string.IsNullOrEmpty(result[0]["Ids"]?.ToString()))
                        {
                            if (result[0]["Ids"].ToString().Contains(","))
                            {
                                string orderId = result[0]["Ids"]?.ToString();
                                string orderno = "CR" + orderId.ToString().PadLeft(5, '0');
                                var updateOrderNoResult = await updateContractref(orderno, orderId);

                                publishList.FirstOrDefault().Contract_Ref = orderno;
                            }
                            else
                            {
                                for (int i = 0; i < result.Count; i++)
                                {
                                    string orderId = result[0]["Ids"]?.ToString();
                                    string orderno = "CR" + orderId.ToString().PadLeft(5, '0');
                                    var updateOrderNoResult = await updateContractref(orderno, orderId);

                                    publishList[i].Contract_Ref = orderno;

                                }
                            }
                        }

                        ContractpublishList = publishList;

                        Response += "Sheet 5: Contract Master\n" + publishList.Count + " Entries Inserted\n\n";
                    }
                    else
                    {
                        Response += "Sheet 5: Contract Master\nNo Entries Inserted\n\n";
                    }
                }
                else
                {
                    Response += "Sheet 5: Contract Master\nNo Entries Found\n\n";
                }




            }
            catch (Exception ex)
            {
                Response += "Sheet 5: Contract Master\nError: " + ex.Message.ToString().Replace("'", "''") + "\n\n";
            }
            #endregion

            #region Sheet 6: Quotation Master
            try
            {
                string sqlString = $@"select * from Item_master_1955";
                var data = await sqlFunction.ExecuteSqlQuery(sqlString);

                sqlString = $@"select * from Contract_1922";
                var data2 = await sqlFunction.ExecuteSqlQuery(sqlString);

                sqlString = $@"select * from Quotation_Item_templates_1932";
                var data3 = await sqlFunction.ExecuteSqlQuery(sqlString);

                DataTable Sheet1 = Sheets[5];

                string sqlQuery = $@"";

                if (Sheet1.Rows.Count > 0)
                {
                    Sheet1 = Sheet1.Rows
                    .Cast<DataRow>()
                    .Where(row => !row.ItemArray.All(f => f is DBNull))
                    .CopyToDataTable();

                    Dictionary<string, List<IdTemplateModel>> CombinedData = new Dictionary<string, List<IdTemplateModel>>();

                    int continueCounter = 0;

                    foreach (DataRow dr in Sheet1.Rows)
                    {
                        if (!string.IsNullOrEmpty(dr["Contract"]?.ToString()) && !string.IsNullOrEmpty(dr["Item number"]?.ToString()))
                        {
                            string ContractId = null;
                            if (dr["Contract"].ToString().Any(x => !char.IsLetter(x)))
                            {
                                try
                                {
                                    if (ContractpublishList.Any(x => x.Sequence_No == dr["Contract"]?.ToString()))
                                    {
                                        var temp = ContractpublishList.FirstOrDefault(x => x.Sequence_No == dr["Contract"].ToString()).Contract_Ref;
                                        ContractId = data2.FirstOrDefault(x => x["Contract_Ref"]?.ToString() == temp)["Id"]?.ToString();
                                    }
                                    else
                                    {
                                        continue;
                                        continueCounter++;
                                    }
                                }
                                catch (Exception ex)
                                {

                                }
                            }
                            else
                            {
                                // expect to have contract no. in contract column
                                ContractId = (
                                    (data2.Any(x => x["Contract_Ref"]?.ToString() == dr["Contract"]?.ToString()))
                                    ? data2.FirstOrDefault(x => x["Contract_Ref"]?.ToString() == dr["Contract"]?.ToString())["Id"]?.ToString()
                                    : null
                                );
                            }

                            if (string.IsNullOrEmpty(ContractId))
                            {
                                continue;
                                continueCounter++;
                            }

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
                                           ,0
                                           ,0
                                           ,null
                                           ,''
                                           ,N'{dr["Item number"]?.ToString()}'
                                           ,N'{dr["Item description"]?.ToString()}'
                                           ,N'{dr["Item type"]?.ToString()}'
                                           ,0
                                           ,0
                                           ,'{DateTime.Now.ToString("yyyy-MM-dd")}'
                                           ,'{DateTime.Now.ToString("yyyy-MM-dd")}'
                                           ,null
                                           ,null
                                           ,{ContractId}
                                           ,''
                                           ,''
                                           ,''
                                           ,N'{dr["Item Day Rate"]?.ToString()}'
                                           ,N'{dr["Item Month Rate"]?.ToString()}'
                                           ,N'{dr["Item Unit Rate"]?.ToString()}'
                                           ,N'{dr["Size"]?.ToString()}'
                                           ,N'{dr["Brand"]?.ToString()}'
                                           ,N'{dr["Standard"]?.ToString()}'
                                           ,N'{dr["Remarks"]?.ToString()}'
                                           ,N'{dr["Pump machine?"]?.ToString()}'
                                           ,N'{dr["Item type"]?.ToString()}'
                                           ,'{(
                                                (data3.Any(x => x["Template_Name"]?.ToString() == dr["Template name"]?.ToString()))
                                                ? data3.FirstOrDefault(x => x["Template_Name"]?.ToString() == dr["Template name"]?.ToString())["Id"]?.ToString()
                                                : "-1"
                                            )}'
                                           ,'')

";
                        }

                    }

                    var result = await sqlFunction.ExecuteSqlCommandQuery(sqlQuery);

                    if (result == 0)
                    {
                        Response += "Sheet 6: Contract Quotation Master\nNo Entries Inserted\n\n";
                    }
                    else
                    {
                        Response += "Sheet 6: Contract Quotation Master\n" + result + " quotation items inserted/updated.\n\n";
                    }
                }
                else
                {
                    Response += "Sheet 6: Contract Quotation Master\nNo Entries Found\n\n";
                }



            }
            catch (Exception ex)
            {
                Response += "Sheet 6: Contract Quotation Master\nError: " + ex.Message.ToString().Replace("'", "''") + "\n\n";
            }
            #endregion
            List<IdTemplateModel> InsertedUserIds = new List<IdTemplateModel>();
            List<string> ResultUserIds = new List<string>();

            #region Sheet 7: Staff Master
            try
            {
                string sqlString = $@"select * from UsersMaster_1938";
                var data = await sqlFunction.ExecuteSqlQuery(sqlString);

                sqlString = $@"select * from RoleMaster_1940";
                var data2 = await sqlFunction.ExecuteSqlQuery(sqlString);

                DataTable Sheet1 = Sheets[6];


                string sqlQuery = $@"declare @outputs varchar(max)
                                        set @outputs = ''

";

                if (Sheet1.Rows.Count > 0)
                {
                    Sheet1 = Sheet1.Rows
                    .Cast<DataRow>()
                    .Where(row => !row.ItemArray.All(f => f is DBNull))
                    .CopyToDataTable();

                    Dictionary<string, List<IdTemplateModel>> CombinedData = new Dictionary<string, List<IdTemplateModel>>();

                    int continueCounter = 0;

                    foreach (DataRow dr in Sheet1.Rows)
                    {
                        if (!string.IsNullOrEmpty(dr["User Id"]?.ToString()) && !string.IsNullOrEmpty(dr["User role"]?.ToString()) && !string.IsNullOrEmpty(dr["Email"]?.ToString()) && !string.IsNullOrEmpty(dr["Password"]?.ToString()))
                        {
                            if (!data.Any(x => x["User_Name"]?.ToString() == dr["User ID"]?.ToString()))
                            {
                                string password = "";
                                try
                                {
                                    password = Aes256CbcEncrypter.Encrypt(dr["Password"]?.ToString());
                                }
                                catch (Exception ex)
                                {
                                    password = Aes256CbcEncrypter.Encrypt("123456");
                                }

                                string RoleId = "";
                                if (dr["User role"].ToString().Contains(","))
                                {
                                    var roleSplit = dr["User role"].ToString().Split(',');
                                    foreach (var role in roleSplit)
                                    {
                                        if (data2.Any(x => x["Role_Name"]?.ToString() == role))
                                        {
                                            RoleId += "," + data2.FirstOrDefault(x => x["Role_Name"]?.ToString() == role)["Id"]?.ToString();
                                        }
                                    }
                                    RoleId = RoleId.Substring(1, RoleId.Length);
                                }
                                else
                                {
                                    if (data2.Any(x => x["Role_Name"]?.ToString() == dr["User role"].ToString()))
                                    {
                                        RoleId += data2.FirstOrDefault(x => x["Role_Name"]?.ToString() == dr["User role"].ToString())["Id"]?.ToString();
                                    }
                                }

                                string fgk = Guid.NewGuid().ToString();

                                InsertedUserIds.Add(new IdTemplateModel()
                                {
                                    Id = dr["User Id"]?.ToString(),
                                    Template = fgk
                                });

                                sqlQuery += $@"INSERT INTO [dbo].[UsersMaster_1938]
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
                                               ,[created_at]
                                               ,[updated_at]
                                               ,[created_by]
                                               ,[updated_by]
                                               ,[Password]
                                               ,[Status]
                                               ,[Profile_picture]
                                               ,[User_Name]
                                               ,[First_Name]
                                               ,[Last_Name]
                                               ,[Email_Id]
                                               ,[Mobile_No]
                                               ,[Role_Id]
                                               ,[Password_Hash]
                                               ,[Staff_Id]
                                               ,[English_Name]
                                               ,[Chinese_Name]
                                               ,[Speciality]
                                               ,[ID_Number]
                                               ,[Full_Address]
                                               ,[Address_District]
                                               ,[tabulator_1688466787257]
                                               ,[User_Certificates]
                                               ,[Remarks]
                                               ,[Insert_Date]
                                               ,[Last_Modified_Date])
                                         VALUES
                                               ('{fgk}'
                                               ,208484
                                               ,'30314'
                                               ,'0'
                                               ,'0'
                                               ,'0'
                                               ,'0'
                                               ,'0'
                                               ,'0'
                                               ,null
                                               ,getDate()
                                               ,getDate()
                                               ,null
                                               ,null
                                               ,null
                                               ,N'Active'
                                               ,null
                                               ,N'{dr["User ID"]?.ToString()}'
                                               ,null
                                               ,null
                                               ,N'{dr["Email"]?.ToString()}'
                                               ,N'{dr["Phone"]?.ToString()}'
                                               ,N'{RoleId}'
                                               ,N'{password}'
                                               ,N'{dr["Staff Id"]?.ToString()}'
                                               ,N'{dr["Name Full"]?.ToString()}'
                                               ,N'{dr["Name Abbr"]?.ToString()}'
                                               ,''
                                               ,N'{dr["ID number"]?.ToString()}'
                                               ,N'{dr["Full Address"]?.ToString()}'
                                               ,N'{dr["District"]?.ToString()}'
                                               ,null
                                               ,null
                                               ,N'{dr["Remarks"]?.ToString()}'
                                               ,null
                                               ,null)

                                               set @outputs += ',' + cast(SCOPE_IDENTITY() as varchar);

                                    ";
                            }
                        }
                    }

                    sqlQuery += $@"
                                select substring(@outputs, 2, len(@outputs)) as Ids
";

                    var result = await sqlFunction.ExecuteSqlQuery(sqlQuery);

                    if (string.IsNullOrEmpty(result[0]["Ids"]?.ToString()))
                    {
                        if (result[0]["Ids"].ToString().Contains(","))
                        {
                            ResultUserIds = result[0]["Ids"].ToString().Split(',').ToList();
                        }
                    }

                    if (result.Count == 0)
                    {
                        Response += "Sheet 7: Staff Master\nNo Entries Inserted\n\n";
                    }
                    else
                    {
                        Response += "Sheet 7: Staff Master\n" + result.Count + " items inserted/updated.\n\n";
                    }
                }
                else
                {
                    Response += "Sheet 7: Staff Master\nNo Entries Found\n\n";
                }



            }
            catch (Exception ex)
            {
                Response += "Sheet 7: Staff Master\nError: " + ex.Message.ToString().Replace("'", "''") + "\n\n";
            }
            #endregion

            string UpdateQuery = $@"Update DataMigrationHistory_1983 set Transaction_SavePoint = '{SavePointName}', Response_Time = '{DateTime.Now.ToString("yyyy-MM-dd HH:mm")}', Migration_Response = '{Response}' where Id = '{MigrationHistoryId}'";
            var finalUpdate = await sqlFunction.ExecuteSqlCommandQuery(UpdateQuery);
            return new AddUpdateDelete() { Status = true, Message = "Success" };
        }

        public async Task<AddUpdateDelete<List<IDictionary<string, object>>>> GetAllMigrationHistory(GenerateDynamicFormData data)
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
                        }
                    }
                }

                string applyFilterQuery = string.Join(" and ", applyFilter);
                applyFilterQuery = applyFilterQuery.TrimEnd("and ".ToCharArray());

                int PageSize = data.size > 0 ? data.size : 20;
                int PageNumber = data.page > 0 ? data.page : 1;

                string strSql = $@"declare @PageSize int={PageSize} ,  @PageNumber int={PageNumber} ; with formdata as (
                                    select * from DataMigrationHistory_1983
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

        public async Task<AddUpdateDelete> updateContractref(string contractRef, string id)
        {
            try
            {
                string sqlQuery = $@"update Contract_1922 set Contract_Ref='{contractRef}' where Id='{id}'";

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

        private class ItemType_MasterDataModel
        {
            public string Item_Type { get; set; }
            public string Item_Type_EN { get; set; }
        }

        private class Item_MasterDataModel
        {
            public string Item_number { get; set; }
            public string Item_description { get; set; }
            public string Time_from { get; set; }
            public string Time_to { get; set; }
            public string Item_type { get; set; }
            public string Item_Unit { get; set; }
            public string Item_Day_Rate { get; set; }
            public string Item_Month_Rate { get; set; }
            public string Item_Unit_Rate { get; set; }
            public string Item_Size { get; set; }
            public string Item_Brand { get; set; }
            public string Item_Standard { get; set; }
            public string Item_Remarks { get; set; }
            public string Is_Pump_Machine { get; set; }
            public string Item_Type_English { get; set; }
        }

        private class ClientMaster_MasterDataModel
        {
            public string Customer_Name { get; set; }
            public string Customer_No { get; set; }
            public string Email { get; set; }
            public string Remarks { get; set; }
        }

        private class TemplateMaster_MasterDataModel
        {
            public string Template_Name { get; set; }
            public string Template_Description { get; set; }
        }

        private class ContractMaster_MasterDataModel
        {
            public string Sequence_No { get; set; }
            public string Contract_Ref { get; set; }
            public string Customer_Company { get; set; }
            public string Site_Name { get; set; }
            public string Site_Address { get; set; }
            public string Site_Contact_Person { get; set; }
            public string Site_Contact_Phone { get; set; }
            public string Site_Contact_Email { get; set; }
            public string Site_Contact_Fax { get; set; }
            public string Contract_Start_Date { get; set; }
            public string Contract_End_Date { get; set; }
            public string Start_Time { get; set; }
            public string End_Time { get; set; }
            public string Operation_Start_Time { get; set; }
            public string Operation_End_Time { get; set; }
            public string Trailer_In_Time { get; set; }
            public string Trailer_Out_Time { get; set; }
            public string Payment_Term { get; set; }
            public string Contract_Status { get; set; } = "Draft";
            public string Password_Option { get; set; }
            public string Text_password { get; set; }
            public string Whole_Day { get; set; }
            public string Include_Oil { get; set; }
            public string Discount { get; set; }
            public string Terms_Condition { get; set; }
            public string Remarks { get; set; }

        }
    }


}
