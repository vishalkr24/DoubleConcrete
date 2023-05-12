using System;
using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;
using System.Data.SqlClient;
using FormGeneratorDTOs.DTOs;
using Dapper;
using System.Linq;
using System.Net.Mail;
using Newtonsoft.Json;

namespace FormGeneratorBLL
{
    public class FormBLL : IFormBLL
    {
        int queryTimeoutInSeconds = 240;

        public async Task<Users> ManageLoginBLL(string connectionString, Users data)
        {
            try
            {
                Users list;
                using (var db = new SqlConnection(connectionString))
                {
                    await db.OpenAsync();
                    var Parameters = new DynamicParameters();
                    Parameters.Add("@action", data.action);
                    Parameters.Add("@name", data.name);
                    Parameters.Add("@email", data.email);
                    Parameters.Add("@phoneNumber", data.phoneNumber);
                    Parameters.Add("@remember_token", data.remember_token);
                    Parameters.Add("@password", data.password);
                    Parameters.Add("@chatId", data.chatId);
                    Parameters.Add("@FB_id", data.FB_id);
                    Parameters.Add("@GPlus_id", data.GPlus_id);
                    Parameters.Add("@created_ip", data.created_ip);
                    list = (await db.QueryAsync<Users>("Sp_Login", Parameters, commandTimeout: queryTimeoutInSeconds, commandType: CommandType.StoredProcedure)).FirstOrDefault();
                }

                return list;
            }

            catch (Exception ex)
            {
                string mess = ex.Message;
                throw ex;
            }
        }

        public async Task<forgetPasswordParams> ManageForgetPasswordBLL(string connectionString, forgetPasswordParams data)
        {
            try
            {
                forgetPasswordParams list;
                using (var db = new SqlConnection(connectionString))
                {
                    await db.OpenAsync();
                    var Parameters = new DynamicParameters();
                    Parameters.Add("@action", data.action);
                    Parameters.Add("@email", data.recieverId);

                    Parameters.Add("@password", data.newPassword);

                    Parameters.Add("@hass", data.hass);

                    list = (await db.QueryAsync<forgetPasswordParams>("Sp_ManageUsers", Parameters, commandTimeout: queryTimeoutInSeconds, commandType: CommandType.StoredProcedure)).FirstOrDefault();
                }
                return list;
            }
            catch (Exception ex)
            {
                string mess = ex.Message;
                throw ex;
            }
        }
        public async Task<Users> ManageProfileBLL(string connectionString, Users data)
        {
            try
            {
                Users list = new Users();
                using (var db = new SqlConnection(connectionString))
                {
                    await db.OpenAsync();
                    var Parameters = new DynamicParameters();
                    //get profile details based on userId
                    if (data.action == 3 || data.action == 8)
                    {
                        Parameters.Add("@action", data.action);
                        Parameters.Add("@userId", data.Id);
                    }
                    // update user's profile
                    else if (data.action == 4)
                    {
                        Parameters.Add("@action", data.action);
                        Parameters.Add("@fullName", data.fullName);
                        Parameters.Add("@userId", data.Id);
                        Parameters.Add("@phoneCheck", data.isPhoneCheck);
                        Parameters.Add("@emailCheck", data.isEmailCheck);
                        Parameters.Add("@phoneNumber", data.phoneNumber);
                        Parameters.Add("@email", data.email);
                        Parameters.Add("@userIcon", data.userIcon);
                        if (data.isUpdatePassword == 1)
                        {
                            Parameters.Add("@password", data.password);
                            Parameters.Add("@passwordFlag", data.isUpdatePassword);
                        }
                    }// register user
                    else if (data.action == 5 || data.action == 7)
                    {
                        Parameters.Add("@action", data.action);
                        Parameters.Add("@uid", data.uid);
                        Parameters.Add("@fullName", data.fullName);
                        Parameters.Add("@name", data.name);
                        Parameters.Add("@phoneNumber", data.phoneNumber);
                        Parameters.Add("@email", data.email);
                        Parameters.Add("@password", data.password);
                        Parameters.Add("@role", data.role);
                        Parameters.Add("@chatId", data.chatId);
                        Parameters.Add("@planID", data.planID);
                        Parameters.Add("@planSequence", data.planSequence);
                        Parameters.Add("@status", "Active");
                        Parameters.Add("@created_ip", "");
                        Parameters.Add("@createdAt", data.created_at);
                        Parameters.Add("@updatedAt", data.updated_at);
                    }
                    else if (data.action == 6)// for check of existing username/email/phone
                    {
                        Parameters.Add("@action", data.action);
                        Parameters.Add("@checkType", data.checkType);
                        Parameters.Add("@name", data.name);
                        Parameters.Add("@phoneNumber", data.phoneNumber);
                        Parameters.Add("@email", data.email);

                    }
                    else if (data.action == 10)
                    { // phone verification
                        Parameters.Add("@action", data.action);
                        Parameters.Add("@userId", data.Id);
                    }
                    list = (await db.QueryAsync<Users>("Sp_Login", Parameters, commandTimeout: queryTimeoutInSeconds, commandType: CommandType.StoredProcedure)).FirstOrDefault();
                }
                return list;
            }
            catch (Exception ex)
            {
                string mess = ex.Message;
                throw ex;
            }
        }

        public async Task<AnonymousUsers> ManageAnonymoususerBLL(string connectionString, AnonymousUsers data)
        {
            try
            {
                AnonymousUsers list = new AnonymousUsers();
                using (var db = new SqlConnection(connectionString))
                {
                    await db.OpenAsync();
                    var Parameters = new DynamicParameters();

                    if (data.action == 1)
                    {
                        Parameters.Add("@action", data.action);
                        Parameters.Add("@users_tableId", data.users_tableId);
                        Parameters.Add("@users_uid", data.users_uid);
                        Parameters.Add("@ay_fullname", data.ay_fullname);
                        Parameters.Add("@ay_name", data.ay_name);
                        Parameters.Add("@ay_password", data.ay_password);
                        Parameters.Add("@createdAt", data.ay_created_at);
                        Parameters.Add("@updatedAt", data.ay_updated_at);
                        Parameters.Add("@ay_isactive", data.ay_isactive);
                    }
                    // update user's profile
                    else if (data.action == 4)
                    {
                        Parameters.Add("@action", data.action);
                        Parameters.Add("@ay_TableId", data.ay_TableId);
                        Parameters.Add("@ay_fullname", data.ay_fullname);
                        Parameters.Add("@ay_name", data.ay_name);
                        Parameters.Add("@ay_password", data.ay_password);
                        Parameters.Add("@updatedAt", data.ay_updated_at);
                    }
                    else if (data.action == 5)
                    {
                        Parameters.Add("@action", data.action);
                        Parameters.Add("@ay_name", data.ay_name);
                    }


                    list = (await db.QueryAsync<AnonymousUsers>("[Sp_AnonymousLogin]", Parameters, commandTimeout: queryTimeoutInSeconds, commandType: CommandType.StoredProcedure)).FirstOrDefault();
                }
                return list;
            }
            catch (Exception ex)
            {
                string mess = ex.Message;
                throw ex;
            }
        }
        public async Task<Room_History> ManageRoomHistoryBLL(string connectionString, Room_History data)
        {
            try
            {
                Room_History list;


                using (var db = new SqlConnection(connectionString))
                {
                    await db.OpenAsync();
                    var Parameters = new DynamicParameters();
                    Parameters.Add("@action", data.action);
                    Parameters.Add("@Id", data.Id);
                    Parameters.Add("@roomId", data.roomId);
                    Parameters.Add("@UserId", data.UserId);
                    Parameters.Add("@groupId", data.groupId);
                    Parameters.Add("@formId", data.formId);
                    Parameters.Add("@ReplyUserId", data.ReplyUserId);
                    Parameters.Add("@isInvitation", data.isInvitation);
                    Parameters.Add("@isAcceptOn", data.isAcceptOn);
                    Parameters.Add("@type", data.type);
                    list = (await db.QueryAsync<Room_History>("Sp_ManageRoom_History", Parameters, commandTimeout: queryTimeoutInSeconds, commandType: CommandType.StoredProcedure)).FirstOrDefault();
                }
                return list;
            }
            catch (Exception ex)
            {
                string mess = ex.Message;
                throw ex;
            }
        }

        public async Task<IEnumerable<Room_History>> getRoomSummaryBLL(string connectionString, Room_History data)
        {
            try
            {
                IEnumerable<Room_History> list;


                using (var db = new SqlConnection(connectionString))
                {
                    await db.OpenAsync();
                    var Parameters = new DynamicParameters();
                    Parameters.Add("@action", data.action);
                    Parameters.Add("@Id", data.Id);
                    Parameters.Add("@roomId", data.roomId);
                    Parameters.Add("@UserId", data.UserId);
                    Parameters.Add("@groupId", data.groupId);
                    Parameters.Add("@formId", data.formId);
                    Parameters.Add("@ReplyUserId", data.ReplyUserId);
                    Parameters.Add("@isInvitation", data.isInvitation);
                    Parameters.Add("@isAcceptOn", data.isAcceptOn);
                    Parameters.Add("@type", data.type);
                    Parameters.Add("@query", data.query);
                    list = (await db.QueryAsync<Room_History>("Sp_ManageRoom_History", Parameters, commandTimeout: queryTimeoutInSeconds, commandType: CommandType.StoredProcedure)).ToList();
                }
                return list;
            }
            catch (Exception ex)
            {
                string mess = ex.Message;
                throw ex;
            }
        }


        public async Task<Chat_History> ManageChatHistoryBLL(string connectionString, Chat_History data)
        {
            try
            {
                Chat_History list;


                using (var db = new SqlConnection(connectionString))
                {
                    await db.OpenAsync();
                    var Parameters = new DynamicParameters();
                    Parameters.Add("@action", data.action);
                    Parameters.Add("@Id", data.Id);
                    Parameters.Add("@roomId", data.roomId);
                    Parameters.Add("@userId", data.userId);
                    Parameters.Add("@type", data.type);
                    Parameters.Add("@message", data.message);
                    Parameters.Add("@filePath", data.filePath);

                    /*New Parameters for new ui chat*/
                    Parameters.Add("@messagesenderId", data.messagesenderId);
                    Parameters.Add("@selectedgroupid", data.selectedgroupid);
                    Parameters.Add("@selectedformid", data.selectedformid);
                    Parameters.Add("@loginuserid", data.loginuserid);

                    list = (await db.QueryAsync<Chat_History>("Sp_ManageChat_History", Parameters, commandTimeout: queryTimeoutInSeconds, commandType: CommandType.StoredProcedure)).FirstOrDefault();
                }
                return list;
            }
            catch (Exception ex)
            {
                string mess = ex.Message;
                throw ex;
            }
        }

        public async Task<IEnumerable<Chat_History>> ManageSelectedChatBLL(string connectionString, Chat_History data)
        {
            try
            {
                IEnumerable<Chat_History> chatlist;

                using (var db = new SqlConnection(connectionString))
                {
                    await db.OpenAsync();
                    var Parameters = new DynamicParameters();
                    Parameters.Add("@action", data.action);
                    Parameters.Add("@Id", data.Id);
                    Parameters.Add("@roomId", data.roomId);
                    Parameters.Add("@userId", data.userId);
                    Parameters.Add("@type", data.type);
                    Parameters.Add("@message", data.message);
                    Parameters.Add("@filePath", data.filePath);
                    Parameters.Add("@messagesenderId", data.messagesenderId);
                    Parameters.Add("@selectedgroupid", data.selectedgroupid);
                    Parameters.Add("@selectedformid", data.selectedformid);
                    Parameters.Add("@loginuserid", data.loginuserid);
                    Parameters.Add("@ReplyUserId", data.ReplyUserId);
                    chatlist = (await db.QueryAsync<Chat_History>("Sp_ManageChat_History", Parameters, commandTimeout: queryTimeoutInSeconds, commandType: CommandType.StoredProcedure)).ToList();
                    return chatlist;
                }

            }
            catch (Exception ex)
            {
                string mess = ex.Message;
                throw ex;
            }
        }


        public async Task<Chat_History> ManageChatHeaderBLL(string connectionString, Chat_History data)
        {
            try
            {
                Chat_History chatlist = new Chat_History(); ;

                using (var db = new SqlConnection(connectionString))
                {
                    await db.OpenAsync();
                    var Parameters = new DynamicParameters();
                    Parameters.Add("@action", data.action);
                    Parameters.Add("@Id", data.Id);
                    Parameters.Add("@userId", data.userId);
                    Parameters.Add("@type", data.type);
                    Parameters.Add("@selectedgroupid", data.selectedgroupid);
                    Parameters.Add("@selectedformid", data.selectedformid);
                    Parameters.Add("@loginuserid", data.loginuserid);
                    chatlist = (await db.QueryAsync<Chat_History>("Sp_ManageChat_History", Parameters, commandTimeout: queryTimeoutInSeconds, commandType: CommandType.StoredProcedure)).FirstOrDefault();
                    return chatlist;
                }

            }
            catch (Exception ex)
            {
                string mess = ex.Message;
                throw ex;
            }
        }

        public Chat_History ManageChatHistoryHubBLL(string connectionString, Chat_History data)
        {
            try
            {
                Chat_History list;


                using (var db = new SqlConnection(connectionString))
                {
                    db.OpenAsync();
                    var Parameters = new DynamicParameters();
                    Parameters.Add("@action", data.action);
                    Parameters.Add("@Id", data.Id);
                    Parameters.Add("@roomId", data.roomId);
                    Parameters.Add("@userId", data.userId);
                    Parameters.Add("@type", data.type);
                    Parameters.Add("@message", data.message);
                    Parameters.Add("@filePath", data.filePath);
                    list = (db.Query<Chat_History>("Sp_ManageChat_History", Parameters, commandTimeout: queryTimeoutInSeconds, commandType: CommandType.StoredProcedure)).FirstOrDefault();
                }
                return list;
            }
            catch (Exception ex)
            {
                string mess = ex.Message;
                throw ex;
            }
        }

        public Chat_History ManageChatInvitationHubBLL(string connectionString, Chat_History data)
        {
            try
            {
                Chat_History list;


                using (var db = new SqlConnection(connectionString))
                {
                    db.OpenAsync();
                    var Parameters = new DynamicParameters();
                    Parameters.Add("@action", data.action);
                    Parameters.Add("@Id", data.Id);
                    Parameters.Add("@roomId", data.roomId);
                    Parameters.Add("@userId", data.userId);
                    Parameters.Add("@type", data.type);
                    Parameters.Add("@message", data.message);
                    Parameters.Add("@filePath", data.filePath);

                    list = (db.Query<Chat_History>("Sp_ManageChatInvitation_History", Parameters, commandTimeout: queryTimeoutInSeconds, commandType: CommandType.StoredProcedure)).FirstOrDefault();
                }
                return list;
            }
            catch (Exception ex)
            {
                string mess = ex.Message;
                throw ex;
            }
        }

        public Room_History ReplyOnChatInvitationHubBLL(string connectionString, Room_History data)
        {
            try
            {
                Room_History list;

                using (var db = new SqlConnection(connectionString))
                {
                    db.OpenAsync();
                    var Parameters = new DynamicParameters();
                    Parameters.Add("@action", data.action);
                    Parameters.Add("@Id", data.Id);
                    Parameters.Add("@roomId", data.roomId);
                    Parameters.Add("@ReplyUserId", data.ReplyUserId);
                    Parameters.Add("@type", data.type);
                    Parameters.Add("@isInvitationA_R", data.isInvitationA_R);
                    list = (db.Query<Room_History>("Sp_ManageRoom_History", Parameters, commandTimeout: queryTimeoutInSeconds, commandType: CommandType.StoredProcedure)).FirstOrDefault();
                }
                return list;
            }
            catch (Exception ex)
            {
                string mess = ex.Message;
                throw ex;
            }
        }

        public async Task<IEnumerable<ApplicationTable>> ManageApplicationBLL(string connectionString, ApplicationTable data)
        {
            try
            {
                IEnumerable<ApplicationTable> listapplication;
                using (var db = new SqlConnection(connectionString))
                {
                    await db.OpenAsync();
                    var Parameters = new DynamicParameters();
                    Parameters.Add("@action", data.action);
                    Parameters.Add("@applicationId", data.applicationId);
                    Parameters.Add("@userId", data.userId);
                    Parameters.Add("@applicationTitle", data.applicationTitle);
                    Parameters.Add("@applicationTag", data.applicationTag);
                    Parameters.Add("@applicationGridColor", data.applicationGridColor);
                    Parameters.Add("@protectedApplication", data.protectedApplication);
                    Parameters.Add("@publicTemplate", data.publicTemplate);

                    Parameters.Add("@status", data.status);
                    Parameters.Add("@cycle", data.cycle);
                    Parameters.Add("@rowOrder", data.rowOrder);
                    Parameters.Add("@created_at", data.created_at);
                    Parameters.Add("@updated_at", data.updated_at);
                    Parameters.Add("@created_by", data.created_by);
                    Parameters.Add("@updated_by", data.updated_by);
                    Parameters.Add("@xlsFile", data.xlsFile);
                    Parameters.Add("@PageNumber", data.page);
                    Parameters.Add("@PageSize", data.size);
                    Parameters.Add("@dyQuery", data.dyQuery);
                    Parameters.Add("@fullName", data.fullName);
                    listapplication = (await db.QueryAsync<ApplicationTable>("Sp_ManageApplication", Parameters, commandTimeout: queryTimeoutInSeconds, commandType: CommandType.StoredProcedure)).AsList();
                }

                return listapplication;
            }

            catch (Exception ex)
            {
                string mess = ex.Message;
                throw ex;
            }
        }

        public async Task<IEnumerable<filterFiles>> MangeFilterDocs(string connectionString, ApplicationTable data)
        {
            try
            {
                IEnumerable<filterFiles> filterFiles;
                using (var db = new SqlConnection(connectionString))
                {
                    await db.OpenAsync();
                    var Parameters = new DynamicParameters();
                    Parameters.Add("@action", data.action);
                    Parameters.Add("@formId", data.formId);
                    Parameters.Add("@dyQuery", data.dyQuery);
                    filterFiles = (await db.QueryAsync<filterFiles>("Sp_ManageApplication", Parameters, commandTimeout: queryTimeoutInSeconds, commandType: CommandType.StoredProcedure)).AsList();

                }
                return filterFiles;
            }
            catch (Exception ex)
            {
                string mess = ex.Message;
                throw ex;
            }
        }

        public async Task<IEnumerable<pdfDetail>> ManagePdfDetail(string connectionString, ApplicationTable data)
        {
            try
            {
                IEnumerable<pdfDetail> pdfDetail;


                using (var db = new SqlConnection(connectionString))
                {
                    await db.OpenAsync();
                    var Parameters = new DynamicParameters();
                    Parameters.Add("@action", data.action);
                    Parameters.Add("@formId", data.formId);
                    Parameters.Add("@dyQuery", data.dyQuery);
                    pdfDetail = (await db.QueryAsync<pdfDetail>("Sp_ManageApplication", Parameters, commandTimeout: queryTimeoutInSeconds, commandType: CommandType.StoredProcedure)).AsList();
                }
                return pdfDetail;
            }
            catch (Exception ex)
            {
                string mess = ex.Message;
                throw ex;
            }
        }

        public async Task<IEnumerable<ApplicationTable>> SearchPdfBll(string connectionString, ApplicationTable data)
        {
            try
            {
                IEnumerable<ApplicationTable> listapplication;
                using (var db = new SqlConnection(connectionString))
                {
                    await db.OpenAsync();
                    var Parameters = new DynamicParameters();
                    Parameters.Add("@action", data.action);
                    listapplication = (await db.QueryAsync<ApplicationTable>("Sp_ManageApplication", Parameters, commandTimeout: queryTimeoutInSeconds, commandType: CommandType.StoredProcedure)).AsList();
                }

                return listapplication;
            }

            catch (Exception ex)
            {
                string mess = ex.Message;
                throw ex;
            }
        }

        public async Task<ManageApplicationTable> ManageDeletionBLL(string connectionString, ManageApplicationTable data)
        {
            try
            {
                ManageApplicationTable list = new ManageApplicationTable();
                list.formTableList = new List<ManageApplicationTable>();
                list.oldFormList = new List<ManageApplicationTable>();
                using (var db = new SqlConnection(connectionString))
                {
                    await db.OpenAsync();
                    var Parameters = new DynamicParameters();
                    Parameters.Add("@action", data.action);
                    Parameters.Add("@formId", data.formId);
                    Parameters.Add("@applicationId", data.applicationId);
                    Parameters.Add("@topicId", data.topicId);
                    if (data.action == 1)
                    {
                        using (var multi = await db.QueryMultipleAsync("Sp_manageDeletion", Parameters, commandTimeout: queryTimeoutInSeconds, commandType: CommandType.StoredProcedure))
                        {
                            var temp = await multi.ReadAsync<ManageApplicationTable>();
                            list = temp.FirstOrDefault();
                        }
                    }
                    else if (data.action == 2)
                    {
                        using (var multi = await db.QueryMultipleAsync("Sp_manageDeletion", Parameters, commandTimeout: queryTimeoutInSeconds, commandType: CommandType.StoredProcedure))
                        {
                            var oldFormList = await multi.ReadAsync<ManageApplicationTable>();
                            list.oldFormList = oldFormList.ToList();
                            var allTopicTableDetails = await multi.ReadAsync<ManageApplicationTable>();
                            list.formTableList = allTopicTableDetails.ToList();

                        }

                    }
                    else if (data.action == 3)
                    {
                        using (var multi = await db.QueryMultipleAsync("Sp_manageDeletion", Parameters, commandTimeout: queryTimeoutInSeconds, commandType: CommandType.StoredProcedure))
                        {
                            var temp = await multi.ReadAsync<ManageApplicationTable>();
                            list = temp.FirstOrDefault();
                        }

                    }
                    else if (data.action == 4)
                    {
                        using (var multi = await db.QueryMultipleAsync("Sp_manageDeletion", Parameters, commandTimeout: queryTimeoutInSeconds, commandType: CommandType.StoredProcedure))
                        {
                            var temp = await multi.ReadAsync<ManageApplicationTable>();
                            list = temp.FirstOrDefault();
                        }

                    }
                    else if (data.action == 5)
                    {
                        using (var multi = await db.QueryMultipleAsync("Sp_manageDeletion", Parameters, commandTimeout: queryTimeoutInSeconds, commandType: CommandType.StoredProcedure))
                        {
                            var oldFormList = await multi.ReadAsync<ManageApplicationTable>();
                            list.oldFormList = oldFormList.ToList();
                            var allTopicTableDetails = await multi.ReadAsync<ManageApplicationTable>();
                            list.formTableList = allTopicTableDetails.ToList();

                        }

                    }
                }
                return list;
            }

            catch (Exception ex)
            {
                string mess = ex.Message;
                throw ex;
            }
        }
        public async Task<ManageApplicationTable> CopyManageApplicationBLL(string connectionString, ManageApplicationTable data)
        {
            try
            {
                ManageApplicationTable listapplication = new ManageApplicationTable();
                listapplication.oldTopicList = new List<ManageApplicationTable>();
                listapplication.newTopicList = new List<ManageApplicationTable>();
                listapplication.oldFormList = new List<ManageApplicationTable>();
                listapplication.newFormList = new List<ManageApplicationTable>();
                using (var db = new SqlConnection(connectionString))
                {
                    await db.OpenAsync();
                    var Parameters = new DynamicParameters();
                    Parameters.Add("@action", data.action);
                    Parameters.Add("@applicationId", data.applicationId);
                    Parameters.Add("@applicationTitle", data.applicationTitle);
                    Parameters.Add("@applicationTag", data.applicationTag);
                    Parameters.Add("@topicId", data.topicId);
                    Parameters.Add("@newTopicId ", data.newTopicId);
                    Parameters.Add("@newApplicationId", data.newApplicationId);
                    Parameters.Add("@formId", data.formId);
                    Parameters.Add("@newFormId ", data.newFormId);
                    Parameters.Add("@created_by", data.created_by);
                    Parameters.Add("@updated_by", data.updated_by);
                    if (data.action == 11 || data.action == 16)
                        listapplication = await db.QuerySingleOrDefaultAsync<ManageApplicationTable>("Sp_ManageCopyApplication", Parameters, commandTimeout: queryTimeoutInSeconds, commandType: CommandType.StoredProcedure);


                    else if (data.action == 12)
                    {
                        using (var multi = await db.QueryMultipleAsync("Sp_ManageCopyApplication", Parameters, commandTimeout: queryTimeoutInSeconds, commandType: CommandType.StoredProcedure))
                        {

                            var oldTopicList = await multi.ReadAsync<ManageApplicationTable>();
                            var newTopicList = await multi.ReadAsync<ManageApplicationTable>();
                            listapplication.oldTopicList = oldTopicList.ToList();
                            listapplication.newTopicList = newTopicList.ToList();
                        }

                    }
                    else if (data.action == 13 || data.action == 14)
                    {
                        if (data.action == 13)
                            listapplication = await db.QuerySingleOrDefaultAsync<ManageApplicationTable>("Sp_ManageCopyApplication", Parameters, commandTimeout: queryTimeoutInSeconds, commandType: CommandType.StoredProcedure);
                        else if (data.action == 14)
                            using (var multi = await db.QueryMultipleAsync("Sp_ManageCopyApplication", Parameters, commandTimeout: queryTimeoutInSeconds, commandType: CommandType.StoredProcedure))
                            {

                                var oldFormList = await multi.ReadAsync<ManageApplicationTable>();
                                var newFormList = await multi.ReadAsync<ManageApplicationTable>();
                                listapplication.oldFormList = oldFormList.ToList();
                                listapplication.newFormList = newFormList.ToList();
                            }

                    }
                    else if (data.action == 15)
                    {
                        using (var multi = await db.QueryMultipleAsync("Sp_ManageCopyApplication", Parameters, commandTimeout: queryTimeoutInSeconds, commandType: CommandType.StoredProcedure))
                        {
                            var oldFormList = await multi.ReadAsync<ManageApplicationTable>();
                            var list = await multi.ReadSingleOrDefaultAsync<ManageApplicationTable>();
                            listapplication = list;
                            listapplication.oldFormList = oldFormList.ToList();
                        }
                    }
                }

                return listapplication;
            }

            catch (Exception ex)
            {
                string mess = ex.Message;
                throw ex;
            }
        }


        public async Task<ManageApplicationTable> ManageCopySelectedFormBLL(string connectionString, ManageApplicationTable data)
        {
            try
            {
                ManageApplicationTable listapplication = new ManageApplicationTable();
                listapplication.oldTopicList = new List<ManageApplicationTable>();
                listapplication.newTopicList = new List<ManageApplicationTable>();
                listapplication.oldFormList = new List<ManageApplicationTable>();
                listapplication.newFormList = new List<ManageApplicationTable>();
                using (var db = new SqlConnection(connectionString))
                {
                    await db.OpenAsync();
                    var Parameters = new DynamicParameters();
                    Parameters.Add("@action", data.action);
                    Parameters.Add("@applicationId", data.applicationId);
                    Parameters.Add("@applicationTitle", data.applicationTitle);
                    Parameters.Add("@applicationTag", data.applicationTag);
                    Parameters.Add("@topicId", data.topicId);
                    Parameters.Add("@newTopicId ", data.newTopicId);
                    Parameters.Add("@newApplicationId", data.newApplicationId);
                    Parameters.Add("@formId", data.formId);
                    Parameters.Add("@newFormId ", data.newFormId);
                    Parameters.Add("@created_by", data.created_by);
                    Parameters.Add("@updated_by", data.updated_by);
                    if (data.action == 11 || data.action == 16)
                        listapplication = await db.QuerySingleOrDefaultAsync<ManageApplicationTable>("Sp_ManageCopySelectedForm", Parameters, commandTimeout: queryTimeoutInSeconds, commandType: CommandType.StoredProcedure);


                    else if (data.action == 12)
                    {
                        using (var multi = await db.QueryMultipleAsync("Sp_ManageCopySelectedForm", Parameters, commandTimeout: queryTimeoutInSeconds, commandType: CommandType.StoredProcedure))
                        {

                            var oldTopicList = await multi.ReadAsync<ManageApplicationTable>();
                            var newTopicList = await multi.ReadAsync<ManageApplicationTable>();
                            listapplication.oldTopicList = oldTopicList.ToList();
                            listapplication.newTopicList = newTopicList.ToList();
                        }

                    }
                    else if (data.action == 13 || data.action == 14)
                    {
                        if (data.action == 13)
                            listapplication = await db.QuerySingleOrDefaultAsync<ManageApplicationTable>("Sp_ManageCopySelectedForm", Parameters, commandTimeout: queryTimeoutInSeconds, commandType: CommandType.StoredProcedure);
                        else if (data.action == 14)
                            using (var multi = await db.QueryMultipleAsync("Sp_ManageCopySelectedForm", Parameters, commandTimeout: queryTimeoutInSeconds, commandType: CommandType.StoredProcedure))
                            {

                                var oldFormList = await multi.ReadAsync<ManageApplicationTable>();
                                var newFormList = await multi.ReadAsync<ManageApplicationTable>();
                                listapplication.oldFormList = oldFormList.ToList();
                                listapplication.newFormList = newFormList.ToList();
                            }

                    }
                    else if (data.action == 15)
                    {
                        using (var multi = await db.QueryMultipleAsync("Sp_ManageCopySelectedForm", Parameters, commandTimeout: queryTimeoutInSeconds, commandType: CommandType.StoredProcedure))
                        {
                            var oldFormList = await multi.ReadAsync<ManageApplicationTable>();
                            var list = await multi.ReadSingleOrDefaultAsync<ManageApplicationTable>();
                            listapplication = list;
                            listapplication.oldFormList = oldFormList.ToList();
                        }
                    }
                }

                return listapplication;
            }

            catch (Exception ex)
            {
                string mess = ex.Message;
                throw ex;
            }
        }


        public async Task<ManageApplicationTable> ManageMoveFormBLL(string connectionString, ManageApplicationTable data)
        {
            try
            {
                ManageApplicationTable listapplication = new ManageApplicationTable();
                listapplication.oldTopicList = new List<ManageApplicationTable>();
                listapplication.newTopicList = new List<ManageApplicationTable>();
                listapplication.oldFormList = new List<ManageApplicationTable>();
                listapplication.newFormList = new List<ManageApplicationTable>();
                using (var db = new SqlConnection(connectionString))
                {
                    await db.OpenAsync();
                    var Parameters = new DynamicParameters();
                    Parameters.Add("@action", data.action);
                    Parameters.Add("@applicationId", data.applicationId);
                    Parameters.Add("@folderTitle", data.applicationTitle);
                    Parameters.Add("@folderTag", data.applicationTag);
                    Parameters.Add("@topicId", data.topicId);
                    Parameters.Add("@newTopicId ", data.newTopicId);
                    Parameters.Add("@newApplicationId", data.newApplicationId);
                    Parameters.Add("@formId", data.formId);
                    Parameters.Add("@newFormId ", data.newFormId);
                    Parameters.Add("@created_by", data.created_by);
                    Parameters.Add("@updated_by", data.updated_by);
                    Parameters.Add("@formIds", data.formIds);
                    if (data.action == 11 || data.action == 16)
                    {
            listapplication = await db.QuerySingleOrDefaultAsync<ManageApplicationTable>("Sp_ManageMoveForm", Parameters, commandTimeout: queryTimeoutInSeconds, commandType: CommandType.StoredProcedure);

                    }
                        

                    else if (data.action == 12)
                    {
                        listapplication = await db.QuerySingleOrDefaultAsync<ManageApplicationTable>("Sp_ManageMoveForm", Parameters, commandTimeout: queryTimeoutInSeconds, commandType: CommandType.StoredProcedure);
                    }
                    else if (data.action == 13)
                    {
                        listapplication = await db.QuerySingleOrDefaultAsync<ManageApplicationTable>("Sp_ManageMoveForm", Parameters, commandTimeout: queryTimeoutInSeconds, commandType: CommandType.StoredProcedure);

                    }
                }

                return listapplication;
            }

            catch (Exception ex)
            {
                string mess = ex.Message;
                throw ex;
            }
        }

        public async Task<IEnumerable<TopicTable>> ManageTopicBLL(string connectionString, TopicTable data)
        {
            try
            {
                IEnumerable<TopicTable> listTopic;
                SubscriptionModelForTopicDTO details = new SubscriptionModelForTopicDTO();
                using (var db = new SqlConnection(connectionString))
                {
                    if (data.action == 1)
                    {
                        SubscriptionModelDetailsDTO model = new SubscriptionModelDetailsDTO();
                        model.action = 6;
                        var getdefPlan = await ManageSubscriptionModelDetailsBLL(connectionString, model);
                        details.MaxNoRecords = getdefPlan.FirstOrDefault().NoOfRecords;
                        //data.max_records = data.max_records == 0 || data.max_records == null ? 1000000 : data.max_records;
                        data.max_records = getdefPlan.FirstOrDefault().NoOfRecords;
                        details.SubscriptionId = getdefPlan.FirstOrDefault().Id;
                    }
                    await db.OpenAsync();
                    var Parameters = new DynamicParameters();
                    Parameters.Add("@action", data.action);
                    Parameters.Add("@topicId", data.topicId);
                    Parameters.Add("@applicationId", data.applicationId);
                    Parameters.Add("@topicTitle", data.topicTitle);
                    Parameters.Add("@topicDescription", data.topicDescription);
                    Parameters.Add("@topicField", data.topicField);
                    Parameters.Add("@max_records", data.max_records);
                    Parameters.Add("@created_by", data.created_by);
                    Parameters.Add("@updated_by", data.updated_by);
                    Parameters.Add("@query", data.query);

                    listTopic = (await db.QueryAsync<TopicTable>("Sp_ManageTopic", Parameters, commandTimeout: queryTimeoutInSeconds, commandType: CommandType.StoredProcedure)).AsList();
                    if (data.action == 1)
                    {
                        details.action = 1;
                        details.BonusRecords = 0;
                        details.TotalAmountPaid = 0;
                        details.LastPaidDate = DateTime.Now;
                        details.ExpiryDate = DateTime.Now.AddDays(28);
                        //details.RetentionExpiryDate = DateTime.Now.AddDays(28);
                        details.NextPaymentDate = DateTime.Now.AddDays(29);
                        details.LastPaymentDate = details.LastPaidDate;
                        details.MaxSizeOfAttachment = 100;
                        details.RecurringCheck = false;
                        details.RecurringAmount = 0;
                        details.RecurringNumberOfRecords = 0;
                        details.total_records = details.BonusRecords+details.MaxNoRecords;
                        details.created_by = data.created_by;
                        details.TopicId = listTopic.FirstOrDefault().topicId;
                        var addplan = await ManageSubscriptionModelForTopicBLL(connectionString, details);
                        

                    }
                }

                return listTopic;
            }

            catch (Exception ex)
            {
                string mess = ex.Message;
                throw ex;
            }
        }
        public async Task<IEnumerable<Folder_Form_Tag>> ManageTagBLL(string connectionString, Folder_Form_Tag data)
        {
            try
            {
                IEnumerable<Folder_Form_Tag> listTopic;
                using (var db = new SqlConnection(connectionString))
                {
                    
                    await db.OpenAsync();
                    var Parameters = new DynamicParameters();
                    Parameters.Add("@action", data.action);
                    Parameters.Add("@created_by", data.created_by);
                    
                    listTopic = (await db.QueryAsync<Folder_Form_Tag>("Sp_ManageTags", Parameters, commandTimeout: queryTimeoutInSeconds, commandType: CommandType.StoredProcedure)).AsList();

                }

                return listTopic;
            }

            catch (Exception ex)
            {
                string mess = ex.Message;
                throw ex;
            }
        }

        public async Task<AutoGeneratedPositonDTO> GetPositionsBLL(string connectionString, AutoGeneratedPositonDTO data)
        {
            try
            {
                AutoGeneratedPositonDTO list;
                using (var db = new SqlConnection(connectionString))
                {
                    await db.OpenAsync();
                    var Parameters = new DynamicParameters();
                    Parameters.Add("@action", data.action);
                    list = (await db.QueryAsync<AutoGeneratedPositonDTO>("Sp_ManageRoleMaster", Parameters, commandTimeout: queryTimeoutInSeconds, commandType: CommandType.StoredProcedure)).FirstOrDefault();
                }

                return list;
            }

            catch (Exception ex)
            {
                string mess = ex.Message;
                throw ex;
            }
        }

        public async Task<IEnumerable<RoleMaster>> ManageRoleMasterBLL(string connectionString, RoleMaster data)
        {
            try
            {
                IEnumerable<RoleMaster> list;
                using (var db = new SqlConnection(connectionString))
                {

                    await db.OpenAsync();
                    var Parameters = new DynamicParameters();
                    Parameters.Add("@action", data.action);
                    Parameters.Add("@RoleId", data.RoleId);
                    Parameters.Add("@RoleName", data.RoleName);
                    list = (await db.QueryAsync<RoleMaster>("Sp_ManageRoleMaster", Parameters, commandTimeout: queryTimeoutInSeconds, commandType: CommandType.StoredProcedure)).AsList();
                }

                return list;
            }

            catch (Exception ex)
            {
                string mess = ex.Message;
                throw ex;
            }
        }

        public async Task<IEnumerable<FormTable>> ManageFormBLL(string connectionString, FormTable data)
        {
            try
            {
                IEnumerable<FormTable> list;

                using (var db = new SqlConnection(connectionString))
                {
                    await db.OpenAsync();
                    var Parameters = new DynamicParameters();
                    if (data.isUpdatedFromSettingPage)
                        Parameters.Add("@action", 38); // to avoid update of html and fields.
                    else
                        Parameters.Add("@action", data.action);
                    Parameters.Add("@formId", data.formId);
                    Parameters.Add("@topicId", data.topicId);
                    Parameters.Add("@applicationId", data.applicationId);
                    Parameters.Add("@title", data.title);
                    Parameters.Add("@slug", data.slug);
                    Parameters.Add("@formBackground", data.formBackground);
                    Parameters.Add("@backgroundTransparency", data.backgroundTransparency);
                    Parameters.Add("@xlsxFileName", data.xlsxFileName);
                    Parameters.Add("@xlsFile", data.xlsFile);
                    if (data.groupID>0 && data.formType==0)
                    {
                        Parameters.Add("@formType", 1);
                    }
                    else
                    {
                        Parameters.Add("@formType", data.formType);
                    }
                    
                    Parameters.Add("@currentFormType", data.currentFormType);
                    Parameters.Add("@status", data.status);
                    Parameters.Add("@formTag", data.formTag);
                    Parameters.Add("@template", data.template);
                    Parameters.Add("@InformationOnly", data.InformationOnly);
                    Parameters.Add("@informationFormID", data.informationFormID);
                    Parameters.Add("@informationFormName", data.informationFormName);
                    Parameters.Add("@subscriptionForm", data.subscriptionForm);
                    Parameters.Add("@subscriptionFormID", data.subscriptionFormID);
                    Parameters.Add("@groupID", data.groupID);
                    Parameters.Add("@css", data.css);
                    Parameters.Add("@formDescription", data.formDescription);
                    Parameters.Add("@maxRecord", data.maxRecord);
                    Parameters.Add("@eventOverlap", data.eventOverlap);
                    Parameters.Add("@activitiesOverlap", data.activitiesOverlap);
                    Parameters.Add("@resourceForm", data.resourceForm);
                    Parameters.Add("@majorGroup", data.majorGroup);
                    Parameters.Add("@minorGroup", data.minorGroup);
                    Parameters.Add("@activitiesForm", data.activitiesForm);
                    Parameters.Add("@activities", data.activities);
                    Parameters.Add("@activitiesCategory", data.activitiesCategory);
                    Parameters.Add("@durationField", data.durationField);
                    Parameters.Add("@colorField", data.colorField);
                    Parameters.Add("@overlapField", data.overlapField);
                    Parameters.Add("@fields", data.fields);
                    Parameters.Add("@html", data.html);
                    Parameters.Add("@allowNotification", data.allowNotification);
                    Parameters.Add("@allowViewSummary", data.allowViewSummary);
                    Parameters.Add("@allowChat", data.allowChat);
                    Parameters.Add("@allowEmailNotification", data.allowEmailNotification);
                    Parameters.Add("@allowWhatsappNotification", data.allowWhatsappNotification);
                    Parameters.Add("@notificationDetails", data.notificationDetails);
                    Parameters.Add("@recordFilters", data.recordFilters);
                    Parameters.Add("@recordAccessSecurity", data.recordAccessSecurity);
                    Parameters.Add("@formSettings", data.formSettings);
                    Parameters.Add("@height", data.height);
                    Parameters.Add("@themeID", data.themeID);
                    Parameters.Add("@themeJsFile", data.themeJsFile);
                    Parameters.Add("@form_password", data.form_password);
                    Parameters.Add("@language", data.language);
                    Parameters.Add("@screenMode", data.screenMode);
                    Parameters.Add("@NotifyOnAction", data.NotifyOnAction);
                    Parameters.Add("@NotifyEmailOnAction", data.NotifyEmailOnAction);
                    Parameters.Add("@isPrimaryForm", data.primaryFormId != 0 ? false : true);
                    Parameters.Add("@primaryFormId", data.primaryFormId);
                    Parameters.Add("@created_by", data.created_by);
                    Parameters.Add("@updated_by", data.updated_by);
                    Parameters.Add("@informationFormLinkMode", data.informationFormLinkMode);
                    Parameters.Add("@userid", data.userId);
                    Parameters.Add("@clearData", data.clearData);
                    Parameters.Add("@IsMultipleCalenderSettings", data.isMultipleCalenderSettings);
                    Parameters.Add("@IsFilterCriteria", data.IsFilterCriteria);

                    Parameters.Add("@resourceId", "");
                    Parameters.Add("@firebase_room_id", data.firebase_room_id);
                    Parameters.Add("@formIcon", data.formIcon);
                    Parameters.Add("@entryId", data.entryId);
                    Parameters.Add("@entryColumn", "");
                    Parameters.Add("@compareColumn", data.compareColumn);
                    Parameters.Add("@compareValue", data.compareValue);
                    Parameters.Add("@columnToCheck", data.columnToCheck);
                    Parameters.Add("@groupID", data.groupID);

            
                    Parameters.Add("@otherFormIsShow", data.otherFormIsShow);   
                    Parameters.Add("@otherformid", data.otherformid);
                    Parameters.Add("@otherformfieldname", data.otherFormFieldName);
                    //basic calendar fields
                    Parameters.Add("@basicCalendar_active", data.basicCalendar_active);
                    Parameters.Add("@fromDate_field", data.fromDate_field);
                    Parameters.Add("@toDate_field", data.toDate_field);
                    Parameters.Add("@scheduler_referrence_formId", data.scheduler_referrence_formId);
                    

                    list = (await db.QueryAsync<FormTable>("Sp_manageForm", Parameters, commandTimeout: queryTimeoutInSeconds, commandType: CommandType.StoredProcedure)).AsList();
                    
                }

                return list;
            }

            catch (Exception ex)
            {
                string mess = ex.Message;
                throw ex;
            }
        }


        public async Task<IEnumerable<FormTableDraggable>> ManageDraggableFormBLL(string connectionString, FormTableDraggable data)
        {
            try
            {
                IEnumerable<FormTableDraggable> list;


                using (var db = new SqlConnection(connectionString))
                {

                    await db.OpenAsync();
                    var Parameters = new DynamicParameters();
                    if (data.isUpdatedFromSettingPage)
                    {
                        Parameters.Add("@action", 38); // to avoid update of html and fields.
                    }
                    else
                    {
                        Parameters.Add("@action", data.action);
                    }
                    Parameters.Add("@formId", data.formId);
                    Parameters.Add("@topicId", data.topicId);
                    Parameters.Add("@applicationId", data.applicationId);
                    Parameters.Add("@title", data.title);
                    Parameters.Add("@slug", data.slug);
                    Parameters.Add("@formBackground", data.formBackground);
                    Parameters.Add("@backgroundTransparency", data.backgroundTransparency);
                    Parameters.Add("@xlsxFileName", data.xlsxFileName);
                    Parameters.Add("@xlsFile", data.xlsFile);
                    Parameters.Add("@formType", data.formType);
                    Parameters.Add("@currentFormType", data.currentFormType);
                    Parameters.Add("@status", data.status);
                    Parameters.Add("@formTag", data.formTag);
                    Parameters.Add("@template", data.template);
                    Parameters.Add("@InformationOnly", data.InformationOnly);
                    Parameters.Add("@informationFormID", data.informationFormID);
                    Parameters.Add("@informationFormName", data.informationFormName);
                    Parameters.Add("@subscriptionForm", data.subscriptionForm);
                    Parameters.Add("@subscriptionFormID", data.subscriptionFormID);
                    Parameters.Add("@groupID", data.groupID);
                    Parameters.Add("@css", data.css);
                    Parameters.Add("@formDescription", data.formDescription);
                    Parameters.Add("@maxRecord", data.maxRecord);
                    Parameters.Add("@eventOverlap", data.eventOverlap);
                    Parameters.Add("@activitiesOverlap", data.activitiesOverlap);
                    Parameters.Add("@resourceForm", data.resourceForm);
                    Parameters.Add("@majorGroup", data.majorGroup);
                    Parameters.Add("@minorGroup", data.minorGroup);
                    Parameters.Add("@activitiesForm", data.activitiesForm);
                    Parameters.Add("@activities", data.activities);
                    Parameters.Add("@activitiesCategory", data.activitiesCategory);
                    Parameters.Add("@durationField", data.durationField);
                    Parameters.Add("@colorField", data.colorField);
                    Parameters.Add("@overlapField", data.overlapField);
                    Parameters.Add("@fields", data.fields);
                    Parameters.Add("@html", data.html);
                    Parameters.Add("@allowNotification", data.allowNotification);
                    Parameters.Add("@allowViewSummary", data.allowViewSummary);
                    Parameters.Add("@allowChat", data.allowChat);
                    Parameters.Add("@allowEmailNotification", data.allowEmailNotification);
                    Parameters.Add("@notificationDetails", data.notificationDetails);
                    Parameters.Add("@recordFilters", data.recordFilters);
                    Parameters.Add("@recordAccessSecurity", data.recordAccessSecurity);
                    Parameters.Add("@formSettings", data.formSettings);
                    Parameters.Add("@height", data.height);
                    Parameters.Add("@themeID", data.themeID);
                    Parameters.Add("@themeJsFile", data.themeJsFile);
                    Parameters.Add("@form_password", data.form_password);
                    Parameters.Add("@language", data.language);
                    Parameters.Add("@screenMode", data.screenMode);
                    Parameters.Add("@isPrimaryForm", data.primaryFormId != 0 ? false : true);
                    Parameters.Add("@primaryFormId", data.primaryFormId);
                    Parameters.Add("@created_by", data.created_by);
                    Parameters.Add("@updated_by", data.updated_by);
                    Parameters.Add("@informationFormLinkMode", data.informationFormLinkMode);
                    Parameters.Add("@userid", data.userId);
                    Parameters.Add("@clearData", data.clearData);
                    Parameters.Add("@IsMultipleCalenderSettings", data.isMultipleCalenderSettings);
                    Parameters.Add("@IsFilterCriteria", data.IsFilterCriteria);

                    Parameters.Add("@resourceId", "");
                    Parameters.Add("@firebase_room_id", data.firebase_room_id);
                    Parameters.Add("@formIcon", data.formIcon);
                    Parameters.Add("@entryId", data.entryId);
                    Parameters.Add("@entryColumn", "");
                    Parameters.Add("@compareColumn", data.compareColumn);
                    Parameters.Add("@compareValue", data.compareValue);
                    Parameters.Add("@columnToCheck", data.columnToCheck);
                    Parameters.Add("@groupID", data.groupID);

                    Parameters.Add("@otherformid", data.otherformid);
                    Parameters.Add("@otherformfieldname", data.otherFormFieldName);
                    //basic calendar fields
                    Parameters.Add("@basicCalendar_active", data.basicCalendar_active);
                    Parameters.Add("@fromDate_field", data.fromDate_field);
                    Parameters.Add("@toDate_field", data.toDate_field);
                    Parameters.Add("@scheduler_referrence_formId", data.scheduler_referrence_formId);

                    list = (await db.QueryAsync<FormTableDraggable>("Sp_manageForm", Parameters, commandTimeout: queryTimeoutInSeconds, commandType: CommandType.StoredProcedure)).AsList();
                }

                return list;
            }

            catch (Exception ex)
            {
                string mess = ex.Message;
                throw ex;
            }
        }
        public async Task<IEnumerable<subscriptionData>> ManageSubscriptionBLL(string connectionString, FormTable data)
        {
            try
            {
                IEnumerable<subscriptionData> list;

                using (var db = new SqlConnection(connectionString))
                {
                    await db.OpenAsync();
                    var Parameters = new DynamicParameters();
                    Parameters.Add("@action", data.action);
                    Parameters.Add("@formId", data.formId);
                    Parameters.Add("@columnToCheck", data.columnToCheck);

                    Parameters.Add("@userid", data.userId);

                    list = (await db.QueryAsync<subscriptionData>("Sp_manageForm", Parameters, commandTimeout: queryTimeoutInSeconds, commandType: CommandType.StoredProcedure)).AsList();
                }

                return list;
            }

            catch (Exception ex)
            {
                string mess = ex.Message;
                throw ex;
            }
        }

        public async Task<IEnumerable<Form_FieldsTable>> GetFormFieldsBll(string connectionString, FormTable data)
        {
            try
            {
                IEnumerable<Form_FieldsTable> list;
                using (var db = new SqlConnection(connectionString))
                {

                    await db.OpenAsync();
                    var Parameters = new DynamicParameters();
                    Parameters.Add("@action", data.action);
                    Parameters.Add("@formId", data.formId);
                    Parameters.Add("@entryId", data.entryId);
                    if (data.action != 19)
                    {
                        if (data.isActivity == 1)
                            Parameters.Add("@entryColumn", data.activityEntryColumn);
                        else if (data.isResource == 1)
                            Parameters.Add("@entryColumn", data.resEntryColumn);

                        Parameters.Add("@compareColumn", data.compareColumn);
                        Parameters.Add("@compareValue", data.compareValue);
                    }

                    list = (await db.QueryAsync<Form_FieldsTable>("Sp_manageForm", Parameters, commandTimeout: queryTimeoutInSeconds, commandType: CommandType.StoredProcedure)).AsList();
                    
                }

                return list;
            }

            catch (Exception ex)
            {
                string mess = ex.Message;
                throw ex;
            }
        }
        public async Task<IEnumerable<calenderOverlap>> checkOverlapBLL(string connectionString, Form_DataTable data)
        {
            try
            {
                IEnumerable<calenderOverlap> list;
                using (var db = new SqlConnection(connectionString))
                {

                    await db.OpenAsync();
                    var Parameters = new DynamicParameters();
                    Parameters.Add("@action", data.action);
                    Parameters.Add("@formID", data.formId);
                    Parameters.Add("@resourceId", data.resourceId);
                    Parameters.Add("@activities", data.ActivityId);
                    Parameters.Add("@userid", data.userId);

                    list = (await db.QueryAsync<calenderOverlap>("Sp_manageForm", Parameters, commandTimeout: queryTimeoutInSeconds, commandType: CommandType.StoredProcedure)).AsList();
                    
                }

                return list;
            }

            catch (Exception ex)
            {
                string mess = ex.Message;
                throw ex;
            }
        }

        public async Task<referenceFormDTO> getReferenceFormListBLL(string connectionString, FormTable data)
        {
            try
            {
                referenceFormDTO list = new referenceFormDTO();

                using (var db = new SqlConnection(connectionString))
                {


                    await db.OpenAsync();
                    var Parameters = new DynamicParameters();
                    Parameters.Add("@action", data.action);
                    Parameters.Add("@applicationId", data.applicationId);
                    using (var multi = await db.QueryMultipleAsync("Sp_manageForm", Parameters, commandTimeout: queryTimeoutInSeconds, commandType: CommandType.StoredProcedure))
                    {
                        list.formFieldsList = await multi.ReadAsync<Form_FieldsTable>();
                        list.formNameList = await multi.ReadAsync<FormTable>();
                    }
                    
                }
                return list;
            }

            catch (Exception ex)
            {
                string mess = ex.Message;
                throw ex;
            }
        }

        public async Task<IEnumerable<FormTable>> getResourceForms(string connectionString, FormTable data)
        {
            try
            {
                IEnumerable<FormTable> list;

                using (var db = new SqlConnection(connectionString))
                {
                    await db.OpenAsync();
                    var Parameters = new DynamicParameters();
                    Parameters.Add("@action", data.action);
                    Parameters.Add("@formId", data.formId);
                    Parameters.Add("@topicId", data.topicId);
                    list = (await db.QueryAsync<FormTable>("Sp_manageForm", Parameters, commandTimeout: queryTimeoutInSeconds, commandType: CommandType.StoredProcedure)).AsList();
                    
                }
                return list;
            }

            catch (Exception ex)
            {
                string mess = ex.Message;
                throw ex;
            }
        }
        public async Task<IEnumerable<FormTable>> GetInformationForms(string connectionString, FormTable data)
        {
            try
            {
                IEnumerable<FormTable> list;

                using (var db = new SqlConnection(connectionString))
                {
                    await db.OpenAsync();
                    var Parameters = new DynamicParameters();
                    Parameters.Add("@action", data.action);
                    Parameters.Add("@userId", data.userId);
                    list = (await db.QueryAsync<FormTable>("Sp_manageForm", Parameters, commandTimeout: queryTimeoutInSeconds, commandType: CommandType.StoredProcedure)).AsList();
                    
                }
                return list;
            }

            catch (Exception ex)
            {
                string mess = ex.Message;
                throw ex;
            }
        }


        public async Task<IEnumerable<Form_FieldsTable>> getFormControls(string connectionString, FormTable data)
        {
            try
            {
                IEnumerable<Form_FieldsTable> list;

                using (var db = new SqlConnection(connectionString))
                {
                    await db.OpenAsync();
                    var Parameters = new DynamicParameters();
                    Parameters.Add("@action", data.action);
                    Parameters.Add("@formId", data.formId);
                    list = (await db.QueryAsync<Form_FieldsTable>("Sp_ManageForm", Parameters, commandTimeout: queryTimeoutInSeconds, commandType: CommandType.StoredProcedure)).AsList();
                    
                }
                return list;
            }

            catch (Exception ex)
            {
                string mess = ex.Message;
                throw ex;
            }
        }

        public async Task<FormTable> SingleFormBLL(string connectionString, FormTable data)
        {
            try
            {
                FormTable list;
                using (var db = new SqlConnection(connectionString))
                {
                    await db.OpenAsync();
                    var Parameters = new DynamicParameters();
                    Parameters.Add("@action", data.action);
                    Parameters.Add("@formId", data.formId);
                    list = (await db.QuerySingleOrDefaultAsync<FormTable>("Sp_ManageForm", Parameters, commandTimeout: queryTimeoutInSeconds, commandType: CommandType.StoredProcedure));
                    
                }
                return list;
            }

            catch (Exception ex)
            {
                string mess = ex.Message;
                throw ex;
            }
        }

        public async Task<FormTable> PlanCheck(string connectionString, FormTable data)
        {
            try
            {
                FormTable list;
                using (var db = new SqlConnection(connectionString))
                {
                    await db.OpenAsync();
                    var Parameters = new DynamicParameters();
                    Parameters.Add("@action", data.action);
                    Parameters.Add("@formId", data.formId);
                    Parameters.Add("@Id", data.Id);
                    Parameters.Add("@MaxNoRecords", 0);
                    Parameters.Add("@BonusRecords", 0);
                    Parameters.Add("@TotalAmountPaid", 0);
                    Parameters.Add("@LastPaidDate", "");
                    Parameters.Add("@ExpiryDate", "");
                    Parameters.Add("@CompanyCode", "");
                    Parameters.Add("@PaidPlan", "");
                    Parameters.Add("@MaxSizeOfAttachment", 0);
                    Parameters.Add("@RecurringCheck", false);
                    Parameters.Add("@RecurringAmount", 0);
                    Parameters.Add("@RecurringNumberOfRecords", 0);
                    Parameters.Add("@NextPaymentDate", "");
                    Parameters.Add("@LastPaymentDate", "");

                    Parameters.Add("@SubscriptionId", 0);
                    Parameters.Add("@RoleId", 0);
                    Parameters.Add("@TopicId", 0);
                    Parameters.Add("@created_by", data.created_by);
                    Parameters.Add("@updated_by", data.updated_by);
                    Parameters.Add("@query", data.query);
                    list = (await db.QueryAsync<FormTable>("Sp_ManageSubscriptionModelForTopic", 
                          Parameters, commandTimeout: queryTimeoutInSeconds, commandType: CommandType.StoredProcedure)).FirstOrDefault();

                    //list = (await db.QuerySingleOrDefaultAsync<FormTable>("Sp_ManageSubscriptionModelForTopic", 
                    //    Parameters, commandTimeout: queryTimeoutInSeconds, commandType: CommandType.StoredProcedure));
                }
                return list;
            }

            catch (Exception ex)
            {
                string mess = ex.Message;
                throw ex;
            }
        }

        public async Task<EditDeleteValidity> EditDeleteValidityBLL(string connectionString, EditDeleteValidity data)
        {
            try
            {
                EditDeleteValidity list;
                using (var db = new SqlConnection(connectionString))
                {
                    await db.OpenAsync();
                    var Parameters = new DynamicParameters();
                    Parameters.Add("@action", data.action);
                    Parameters.Add("@formId", data.formId);
                    Parameters.Add("@recordId", data.recordId);
                    Parameters.Add("@availableMinute", data.availableMinute);
                    list = (await db.QueryAsync<EditDeleteValidity>("ManageEditDeleteValidity",
                          Parameters, commandTimeout: queryTimeoutInSeconds, commandType: CommandType.StoredProcedure)).FirstOrDefault();

                }
                return list;
            }

            catch (Exception ex)
            {
                string mess = ex.Message;
                throw ex;
            }
        }

        public async Task<Form_DataTable> FormDataBLL(string connectionString, Form_DataTable data)
        {
            try
            {
                Form_DataTable formDataSingle;
                using (var db = new SqlConnection(connectionString))
                {
                    await db.OpenAsync();
                    var Parameters = new DynamicParameters();
                    Parameters.Add("@action", data.action);
                    Parameters.Add("@formDataId", data.formDataId);
                    Parameters.Add("@formId", data.formId);
                    Parameters.Add("@topicId", data.topicId);
                    Parameters.Add("@applicationId", data.applicationId);
                    Parameters.Add("@formFieldId", data.formFieldId);
                    Parameters.Add("@userId", data.userId);
                    Parameters.Add("@current_status", data.current_status);
                    Parameters.Add("@cycle", data.cycle);
                    Parameters.Add("@fieldName", data.fieldName);
                    Parameters.Add("@fieldDataText", data.fieldDataText);
                    Parameters.Add("@fieldDataMultimedia", data.fieldDataMultimedia);
                    Parameters.Add("@formGroupKey", data.formGroupKey);
                    Parameters.Add("@MasterFormId", data.MasterFormId);
                    Parameters.Add("@MasterFormRow", data.MasterFormRow);
                    Parameters.Add("@formRecordOrder", data.formRecordOrder);
                    Parameters.Add("@formRecordStatus", data.formRecordStatus);
                    Parameters.Add("@created_by", data.created_by);
                    Parameters.Add("@updated_by", data.updated_by);
                    Parameters.Add("@created_ip", data.created_ip);
                    Parameters.Add("@updated_ip", data.updated_ip);
                    formDataSingle = (await db.QuerySingleOrDefaultAsync<Form_DataTable>("Sp_ManageFormsData", Parameters, commandTimeout: queryTimeoutInSeconds, commandType: CommandType.StoredProcedure));
                    
                }
                return formDataSingle;
            }

            catch (Exception ex)
            {
                string mess = ex.Message;
                throw ex;
            }
        }

        public async Task<IEnumerable<Form_FieldsTable>> ManageFormFieldsBLL(string connectionString, Form_FieldsTable data)
        {
            try
            {
                IEnumerable<Form_FieldsTable> list;
                using (var db = new SqlConnection(connectionString))
                {
                    await db.OpenAsync();
                    var Parameters = new DynamicParameters();
                    Parameters.Add("@action", data.action);
                    Parameters.Add("@form_fieldsId", data.form_fieldsId);
                    Parameters.Add("@formId", data.formId);
                    Parameters.Add("@topicId", data.topicId);
                    Parameters.Add("@fieldName", data.fieldName);
                    Parameters.Add("@fieldType", data.fieldType);
                    Parameters.Add("@fieldSubtype", data.fieldSubtype);
                    Parameters.Add("@fieldTypes", data.fieldTypes);
                    Parameters.Add("@fieldLabel", data.fieldLabel);
                    Parameters.Add("@fieldValidationRule", data.fieldValidationRule);
                    Parameters.Add("@fieldSummary", data.fieldSummary);
                    Parameters.Add("@customCSS", data.customCSS);
                    Parameters.Add("@created_by", data.created_by);
                    Parameters.Add("@updated_by", data.updated_by);
                    list = (await db.QueryAsync<Form_FieldsTable>("Sp_ManageForm_Fields", Parameters, commandTimeout: queryTimeoutInSeconds, commandType: CommandType.StoredProcedure)).AsList();
                    
                }

                return list;
            }

            catch (Exception ex)
            {
                string mess = ex.Message;
                throw ex;
            }
        }


        public async Task<IEnumerable<Form_Fields_LogTable>> ManageForm_Fields_LogBLL(string connectionString, Form_Fields_LogTable data)

        {
            try
            {
                IEnumerable<Form_Fields_LogTable> list;
                using (var db = new SqlConnection(connectionString))
                {
                    await db.OpenAsync();
                    var Parameters = new DynamicParameters();
                    Parameters.Add("@action", data.action);
                    Parameters.Add("@log_Id", data.log_Id);
                    Parameters.Add("@log_form_Id", data.log_form_Id);
                    Parameters.Add("@log_form_configuration", data.log_form_configuration);
                    Parameters.Add("@log_user", data.log_user);
                    Parameters.Add("@log_ip_address", data.log_ip_address);

                    list = (await db.QueryAsync<Form_Fields_LogTable>("Sp_ManageForm_Fields_Log", Parameters, commandTimeout: queryTimeoutInSeconds, commandType: CommandType.StoredProcedure)).AsList();
                    
                }

                return list;
            }

            catch (Exception ex)
            {
                string mess = ex.Message;
                throw ex;
            }
        }

        public async Task<Form_Roles> FormRolesBLL(string connectionString, Form_Roles data)
        {
            try
            {
                Form_Roles formDataSingle;
                using (var db = new SqlConnection(connectionString))
                {
                    await db.OpenAsync();
                    var Parameters = new DynamicParameters();
                    Parameters.Add("@action", data.action);
                    formDataSingle = (await db.QuerySingleOrDefaultAsync<Form_Roles>("Sp_ManageForms", Parameters, commandTimeout: queryTimeoutInSeconds, commandType: CommandType.StoredProcedure));
                    
                }
                return formDataSingle;
            }

            catch (Exception ex)
            {
                string mess = ex.Message;
                throw ex;
            }
        }

        public async Task<IEnumerable<Groups>> ManageGroupsBLL(string connectionString, Groups data)
        {
            try
            {
                IEnumerable<Groups> list = null;
                IEnumerable<Users> userList;
                using (var db = new SqlConnection(connectionString))
                {
                    await db.OpenAsync();
                    var Parameters = new DynamicParameters();
                    Parameters.Add("@action", data.action);
                    Parameters.Add("@userId", data.userId);
                    Parameters.Add("@groupId", data.groupId);
                    Parameters.Add("@groupTag", data.groupTag);
                    Parameters.Add("@masterGroupId", data.masterGroupId);
                    Parameters.Add("@groupName", data.groupName);
                    Parameters.Add("@firebase_room_id", data.firebase_room_id);
                    Parameters.Add("@groupIcon", data.groupIcon);
                    Parameters.Add("@status", data.status);
                    Parameters.Add("@query", data.query);
                    Parameters.Add("@created_by", data.created_by);
                    Parameters.Add("@updated_by", data.updated_by);
                    Parameters.Add("@created_at", data.created_at);
                    if (data.action == 12 || data.action == 14)
                    {
                        Parameters.Add("@pageSize", data.size);
                        Parameters.Add("@pageNumber", data.page);
                        Parameters.Add("@statusText", data.statusText);
                        Parameters.Add("@masterGroupName", data.masterGroupName);
                        list = (await db.QueryAsync<Groups>("Sp_ManageGroups", Parameters, commandTimeout: queryTimeoutInSeconds, commandType: CommandType.StoredProcedure)).AsList();
                    }
                    else if (data.action == 6)
                    {
                        var Parameters1 = new DynamicParameters();
                        Parameters1.Add("@action", 4);
                        userList = (await db.QueryAsync<Users>("Sp_ManageUsers", Parameters1, commandTimeout: queryTimeoutInSeconds, commandType: CommandType.StoredProcedure)).AsList();
                        list = (await db.QueryAsync<Groups>("Sp_ManageGroups", Parameters, commandTimeout: queryTimeoutInSeconds, commandType: CommandType.StoredProcedure)).AsList();
                    }
                    else if (data.action == 13)
                    {

                        var Parameters2 = new DynamicParameters();
                        Parameters2.Add("@action", data.action);
                        Parameters2.Add("@userId", data.userId);
                        Parameters2.Add("@groupId", data.groupId);
                        Parameters2.Add("@groupTag", data.groupTag);
                        list = (await db.QueryAsync<Groups>("Sp_ManageUserContact", Parameters2, commandTimeout: queryTimeoutInSeconds, commandType: CommandType.StoredProcedure)).AsList();


                    }
                    else if (data.action == 21)
                    {

                        var Parameters2 = new DynamicParameters();
                        Parameters2.Add("@action", data.action);
                        Parameters2.Add("@userId", data.contactUserId);
                        Parameters2.Add("@userGroupId", data.userGroupId);
                        Parameters2.Add("@groupId", data.groupId);
                        Parameters2.Add("@userRole", data.userRole);
                        Parameters2.Add("@created_by", data.created_by);
                        Parameters2.Add("@updated_by", data.updated_by);
                        list = (await db.QueryAsync<Groups>("Sp_ManageUserGroup", Parameters2, commandTimeout: queryTimeoutInSeconds, commandType: CommandType.StoredProcedure)).AsList();


                    }
                    else
                    {
                        list = (await db.QueryAsync<Groups>("Sp_ManageGroups", Parameters, commandTimeout: queryTimeoutInSeconds, commandType: CommandType.StoredProcedure)).AsList();
                    }
                    
                }

                return list;
            }
            catch (Exception ex)
            {
                string mess = ex.Message;
                throw ex;
            }
        }
        public async Task<IEnumerable<User_Contact>> ManageTagsBll(string connectionString, Groups data)
        {
            try
            {
                IEnumerable<User_Contact> list;
                using (var db = new SqlConnection(connectionString))
                {
                    await db.OpenAsync();
                    var Parameters = new DynamicParameters();
                    Parameters.Add("@action", data.action);
                    Parameters.Add("@userId", data.userId);
                    Parameters.Add("@contactUserId", data.contactUserId);
                    Parameters.Add("@contactUserName", data.contactUserTag);
                    list = (await db.QueryAsync<User_Contact>("Sp_ManageUserContact", Parameters, commandTimeout: queryTimeoutInSeconds, commandType: CommandType.StoredProcedure)).AsList();
                    
                }

                return list;
            }

            catch (Exception ex)
            {
                string mess = ex.Message;
                throw ex;
            }
        }
        public async Task<IEnumerable<SubGroups>> ManageSubGroupsBLL(string connectionString, SubGroups data)
        {
            try
            {
                IEnumerable<SubGroups> list;
                using (var db = new SqlConnection(connectionString))
                {
                    await db.OpenAsync();
                    var Parameters = new DynamicParameters();
                    Parameters.Add("@action", data.action);
                    Parameters.Add("@subGroupId", data.subGroupId);
                    Parameters.Add("@groupId", data.groupId);
                    Parameters.Add("@subGroupName", data.subGroupName);
                    Parameters.Add("@subGroupIcon", data.subGroupIcon);
                    Parameters.Add("@firebase_room_id", data.firebase_room_id);
                    Parameters.Add("@status", data.status);
                    Parameters.Add("@created_by", data.created_by);
                    Parameters.Add("@updated_by", data.updated_by);
                    list = (await db.QueryAsync<SubGroups>("Sp_ManageSubGroup", Parameters, commandTimeout: queryTimeoutInSeconds, commandType: CommandType.StoredProcedure)).AsList();
                    
                }

                return list;
            }

            catch (Exception ex)
            {
                string mess = ex.Message;
                throw ex;
            }
        }

        public async Task<IEnumerable<Languages>> ManageLanguagesBLL(string connectionString, Languages data)
        {
            try
            {
                IEnumerable<Languages> list;
                using (var db = new SqlConnection(connectionString))
                {
                    await db.OpenAsync();
                    var Parameters = new DynamicParameters();
                    Parameters.Add("@action", data.action);
                    Parameters.Add("@Id", data.Id);
                    Parameters.Add("@language", data.language);
                    Parameters.Add("@code", data.code);
                    Parameters.Add("@status", data.status);
                    list = (await db.QueryAsync<Languages>("Sp_ManageLanguages", Parameters, commandTimeout: queryTimeoutInSeconds, commandType: CommandType.StoredProcedure)).AsList();
                    
                }

                return list;
            }

            catch (Exception ex)
            {
                string mess = ex.Message;
                throw ex;
            }
        }

        public async Task<IEnumerable<MenuTypeMaster>> ManageMenuTypeMasterBLL(string connectionString, MenuTypeMaster data)
        {
            try
            {
                IEnumerable<MenuTypeMaster> list;
                using (var db = new SqlConnection(connectionString))
                {
                    await db.OpenAsync();
                    var Parameters = new DynamicParameters();
                    Parameters.Add("@action", data.action);
                    Parameters.Add("@menutypeId", data.menutypeId);
                    Parameters.Add("@userId", data.userId);
                    Parameters.Add("@type", data.type);
                    list = (await db.QueryAsync<MenuTypeMaster>("[Sp_ManageMenuType]", Parameters, commandTimeout: queryTimeoutInSeconds, commandType: CommandType.StoredProcedure)).AsList();
                    
                }

                return list;
            }

            catch (Exception ex)
            {
                string mess = ex.Message;
                throw ex;
            }
        }



        public async Task<IEnumerable<MenuMaster>> ManageMenuMasterBLL(string connectionString, MenuMaster data)
        {
            try
            {
                IEnumerable<MenuMaster> list;
                using (var db = new SqlConnection(connectionString))
                {
                    await db.OpenAsync();
                    var Parameters = new DynamicParameters();
                    Parameters.Add("@action", data.action);
                    Parameters.Add("@menuId", data.menuId);
                    Parameters.Add("@menuName", data.menuName);
                    Parameters.Add("@menuDescription", data.menuDescription);
                    Parameters.Add("@menuGroup", data.menuGroup);
                    Parameters.Add("@bgImage", data.bgImage);
                    Parameters.Add("@bgColor", data.bgColor);
                    Parameters.Add("@gutter", data.gutter);
                    Parameters.Add("@number", data.number);
                    Parameters.Add("@responsive", data.responsive);
                    Parameters.Add("@shiftlayout", data.shiftlayout);
                    Parameters.Add("@expandOneItem", data.expandOneItem);
                    Parameters.Add("@expandColor", data.expandColor);
                    Parameters.Add("@mouseoverColor", data.mouseoverColor);
                    Parameters.Add("@market_place", data.market_place);
                    Parameters.Add("@first_level_menu", data.first_level_menu);
                    Parameters.Add("@rowOrder", data.rowOrder);
                    Parameters.Add("@userMenuID", data.userMenuID);
                    Parameters.Add("@created_by", data.created_by);
                    Parameters.Add("@updated_by", data.updated_by);
                    list = (await db.QueryAsync<MenuMaster>("[Sp_ManageMenuMaster]", Parameters, commandTimeout: queryTimeoutInSeconds, commandType: CommandType.StoredProcedure)).AsList();
                    
                }

                return list;
            }

            catch (Exception ex)
            {
                string mess = ex.Message;
                throw ex;
            }
        }

        public async Task<IEnumerable<MenuItemsMaster>> ManageMenuItemsMasterBLL(string connectionString, MenuItemsMaster data)
        {
            try
            {
                IEnumerable<MenuItemsMaster> list;
                using (var db = new SqlConnection(connectionString))
                {
                    await db.OpenAsync();
                    var Parameters = new DynamicParameters();
                    Parameters.Add("@action", data.action);
                    Parameters.Add("@menuId", data.menuId);
                    Parameters.Add("@menuItemId", data.menuItemId);
                    Parameters.Add("@sequence", data.sequence);
                    Parameters.Add("@type", data.type);
                    Parameters.Add("@short_name", data.short_name);
                    Parameters.Add("@name", data.name);
                    Parameters.Add("@description", data.description);
                    Parameters.Add("@color", data.color);
                    Parameters.Add("@link", data.link);
                    Parameters.Add("@parameter", data.parameter);
                    Parameters.Add("@original_size", data.original_size);
                    Parameters.Add("@expanded_size", data.expanded_size);
                    Parameters.Add("@icon", data.icon);
                    Parameters.Add("@pictureWithWord", data.pictureWithWord);
                    Parameters.Add("@originalTransparency", data.originalTransparency);
                    Parameters.Add("@expansionTransparency", data.expansionTransparency);
                    Parameters.Add("@mouseoverTransparency", data.mouseoverTransparency);
                    Parameters.Add("@shortNameColor", data.shortNameColor);
                    Parameters.Add("@otherTextColor", data.otherTextColor);
                    Parameters.Add("@itemBorder", data.itemBorder);
                    Parameters.Add("@itemBorderColor", data.itemBorderColor);
                    Parameters.Add("@itemIcon", data.itemIcon);
                    Parameters.Add("@itemIconType", data.itemIconType);
                    Parameters.Add("@openNewTab", data.openNewTab);
                    Parameters.Add("@shortNameSize", data.shortNameSize);
                    Parameters.Add("@displayType", data.displayType);
                    Parameters.Add("@fullScreen", data.fullScreen);
                    Parameters.Add("@system_type", data.system_type);
                    Parameters.Add("@LastUsedDateTime", data.LastUsedDateTime);
                    Parameters.Add("@imageLoop", data.imageLoop);
                    Parameters.Add("@videoLoop", data.videoLoop);
                    Parameters.Add("@slideshowImages", data.slideshowImages);
                    Parameters.Add("@slideshowVideo", data.slideshowVideo);
                    Parameters.Add("@sliderWithWords", data.sliderWithWords);
                    Parameters.Add("@videoWithWords", data.videoWithWords);
                    list = (await db.QueryAsync<MenuItemsMaster>("[Sp_ManageMenuItemsMaster]", Parameters, commandTimeout: queryTimeoutInSeconds, commandType: CommandType.StoredProcedure)).AsList();
                    
                }

                return list;
            }

            catch (Exception ex)
            {
                string mess = ex.Message;
                throw ex;
            }
        }

        public async Task<IEnumerable<OrdersTable>> ManageOrdersBLL(string connectionString, OrdersTable data)
        {
            try
            {
                IEnumerable<OrdersTable> list;
                using (var db = new SqlConnection(connectionString))
                {
                    await db.OpenAsync();
                    var Parameters = new DynamicParameters();
                    Parameters.Add("@action", data.action);
                    Parameters.Add("@userId", data.userId);
                    Parameters.Add("@orderId", data.orderId);
                    Parameters.Add("@planId", data.planId);
                    Parameters.Add("@token", data.token);
                    Parameters.Add("@PayerId ", data.PayerId);
                    Parameters.Add("@amount", data.amount);
                    Parameters.Add("@ack", data.ack);
                    Parameters.Add("@correlationId", data.correlationId);
                    Parameters.Add("@profileId", data.profileId);
                    Parameters.Add("@profileStatus", data.profileStatus);
                    Parameters.Add("@nextBillingDate", data.nextBillingDate);
                    Parameters.Add("@otherInformation", data.otherInformation);
                    Parameters.Add("@PageSize", data.size);
                    Parameters.Add("@PageNumber", data.page);
                    list = (await db.QueryAsync<OrdersTable>("ManageOrder", Parameters, commandTimeout: queryTimeoutInSeconds, commandType: CommandType.StoredProcedure)).AsList();
                    
                }

                return list;
            }

            catch (Exception ex)
            {
                string mess = ex.Message;
                throw ex;
            }
        }

        public async Task<IEnumerable<Packery_Data>> ManagePackeryDataBLL(string connectionString, Packery_Data data)
        {
            try
            {
                IEnumerable<Packery_Data> list;
                using (var db = new SqlConnection(connectionString))
                {
                    await db.OpenAsync();
                    var Parameters = new DynamicParameters();
                    Parameters.Add("@action", data.action);
                    list = (await db.QueryAsync<Packery_Data>("Sp_ManageForms", Parameters, commandTimeout: queryTimeoutInSeconds, commandType: CommandType.StoredProcedure)).AsList();
                    
                }

                return list;
            }

            catch (Exception ex)
            {
                string mess = ex.Message;
                throw ex;
            }

        }

        public async Task<IEnumerable<User_Contact>> ManageUserContactBLL(string connectionString, User_Contact data)
        {
            try
            {
                IEnumerable<User_Contact> list;
                using (var db = new SqlConnection(connectionString))
                {
                    await db.OpenAsync();
                    var Parameters = new DynamicParameters();
                    Parameters.Add("@action", data.action);
                    Parameters.Add("@Id", data.Id);
                    Parameters.Add("@userId", data.userId);
                    Parameters.Add("@contactUserId", data.contactUserId);
                    Parameters.Add("@contactUserName", data.contactUserName);
                    Parameters.Add("@contactTag", data.contactTag);
                    Parameters.Add("@chatted", data.chatted);
                    Parameters.Add("@firebase_room_id", data.firebase_room_id);
                    Parameters.Add("@firebase_invite_id", data.firebase_invite_id);
                    Parameters.Add("@created_by", data.created_by);
                    Parameters.Add("@updated_by", data.updated_by);
                    Parameters.Add("@groupId", data.groupId);
                    Parameters.Add("@query", data.query);
                    Parameters.Add("@formID", data.formID);
                    Parameters.Add("@s_userId", data.s_userId);
                    list = (await db.QueryAsync<User_Contact>("Sp_ManageUserContact", Parameters, commandTimeout: queryTimeoutInSeconds, commandType: CommandType.StoredProcedure)).AsList();
                    
                }

                return list;
            }

            catch (Exception ex)
            {
                string mess = ex.Message;
                throw ex;
            }

        }

        public async Task<IEnumerable<User_Group>> ManageUserGroupBLL(string connectionString, User_Group data)
        {
            try
            {
                IEnumerable<User_Group> list;
                using (var db = new SqlConnection(connectionString))
                {


                    if (data.action == 6 || data.action == 14)
                    {   // 14 action for editSubGroup case
                        await db.OpenAsync();
                        var Parameters = new DynamicParameters();
                        Parameters.Add("@action", data.action);
                        Parameters.Add("@userId", data.userId);
                        Parameters.Add("@groupId", data.groupId);
                        list = (await db.QueryAsync<User_Group>("Sp_GetAllForms", Parameters, commandTimeout: queryTimeoutInSeconds, commandType: CommandType.StoredProcedure)).AsList();
                    }
                    else
                    {

                        await db.OpenAsync();
                        var Parameters = new DynamicParameters();
                        Parameters.Add("@action", data.action);
                        Parameters.Add("@userGroupId", data.userGroupId);
                        Parameters.Add("@userId", data.userId);
                        Parameters.Add("@userRole", data.userRole);
                        Parameters.Add("@FormuserRoles", data.FormuserRoles);
                        Parameters.Add("@groupTag", data.groupTag);

                        Parameters.Add("@groupId", data.groupId);
                        Parameters.Add("@inChat", data.inChat);
                        Parameters.Add("@status", data.status);
                        Parameters.Add("@created_by", data.created_by);
                        Parameters.Add("@updated_by", data.updated_by);
                        Parameters.Add("@SelectedformId", data.SelectedformId);


                        list = (await db.QueryAsync<User_Group>("Sp_ManageUserGroup", Parameters, commandTimeout: queryTimeoutInSeconds, commandType: CommandType.StoredProcedure)).AsList();

                    }


                    
                }

                return list;
            }

            catch (Exception ex)
            {
                string mess = ex.Message;
                throw ex;
            }

        }

        public async Task<IEnumerable<User_Group>> getUserGroupRows(string connectionString, int action, int groupId, int userId)
        {
            try
            {
                IEnumerable<User_Group> list;
                using (var db = new SqlConnection(connectionString))
                {
                    await db.OpenAsync();
                    var Parameters = new DynamicParameters();
                    Parameters.Add("@action", action);
                    Parameters.Add("@groupId", groupId);
                    Parameters.Add("@userId", userId);
                    list = (await db.QueryAsync<User_Group>("Sp_ManageUserGroup", Parameters, commandTimeout: queryTimeoutInSeconds, commandType: CommandType.StoredProcedure)).AsList();



                    
                }

                return list;
            }

            catch (Exception ex)
            {
                string mess = ex.Message;
                throw ex;
            }

        }



        public async Task<IEnumerable<Users>> ManageUserListBLL(string connectionString, Users data)
        {
            try
            {

                IEnumerable<Users> list;
                using (var db = new SqlConnection(connectionString))
                {
                    await db.OpenAsync();
                    var Parameters = new DynamicParameters();
                    Parameters.Add("@action", data.action);
                    if (data.action == 7||data.action==11)
                    {
                        // get userdetails based on Id
                        Parameters.Add("@Id", data.Id);
                    }
                    Parameters.Add("@firebase_uid", data.firebase_uid);
                    Parameters.Add("@uid", data.uid);
                    Parameters.Add("@fullName", data.fullName);
                    Parameters.Add("@name", data.name);
                    Parameters.Add("@email", data.email);
                    if (data.emailVerified == "Yes")
                    {
                        Parameters.Add("@emailVerified",1);
                    }
                    else
                    {
                        Parameters.Add("@emailVerified", 0);

                    }
                    if (data.emailCheck == null)
                    {
                        Parameters.Add("@emailCheck", 0);
                    }
                    else
                    {
                        Parameters.Add("@emailCheck", data.emailCheck);

                    }
                    Parameters.Add("@password", data.password);
                    Parameters.Add("@remember_token", data.remember_token);
                    Parameters.Add("@userIcon", data.userIcon);
                    Parameters.Add("@phoneNumber", data.phoneNumber);
                    Parameters.Add("@phoneVerified", data.phoneVerified);
                    Parameters.Add("@phoneCheck", data.phoneCheck);
                    Parameters.Add("@role", data.role);
                    //    if (data.status == "Active")
                    //{
                    //    Parameters.Add("@status", "1");
                    //}
                    //else
                    //{

                    //}
                    Parameters.Add("@status", data.status);
                    Parameters.Add("@planID", data.planID);
                    Parameters.Add("@planSequence", data.planSequence);
                    Parameters.Add("@specialAccess", data.specialAccess);
                    Parameters.Add("@tooltipSequence", data.tooltipSequence);
                    Parameters.Add("@FB_id", data.FB_id);
                    Parameters.Add("@GPlus_id", data.GPlus_id);
                    Parameters.Add("@created_ip", data.created_ip);
                    Parameters.Add("@groupId", data.groupId);

                    list = (await db.QueryAsync<Users>("Sp_ManageUsers", Parameters, commandTimeout: queryTimeoutInSeconds, commandType: CommandType.StoredProcedure)).AsList();
                    
                }

                return list;
            }

            catch (Exception ex)
            {
                string mess = ex.Message;
                throw ex;
            }

        }


        public async Task<IEnumerable<ServiceType>> ManageServiceTypeBLL(string connectionString, ServiceType data)
        {
            try
            {
                IEnumerable<ServiceType> list;
                using (var db = new SqlConnection(connectionString))
                {
                    await db.OpenAsync();
                    var Parameters = new DynamicParameters();
                    Parameters.Add("@action", data.action);
                    Parameters.Add("@ServiceName", data.ServiceName);
                    Parameters.Add("@ServiceDescription", data.ServiceDescription);
                    Parameters.Add("@IsActive", data.IsActive);
                    Parameters.Add("@IsDeleted", data.IsDeleted);
                    Parameters.Add("@CreatedBy", data.CreatedBy);
                    Parameters.Add("@UpdatedBy", data.UpdatedBy);
                    list = (await db.QueryAsync<ServiceType>("Sp_ManageServiceType", Parameters, commandTimeout: queryTimeoutInSeconds, commandType: CommandType.StoredProcedure)).AsList();
                    
                }

                return list;
            }

            catch (Exception ex)
            {
                string mess = ex.Message;
                throw ex;
            }

        }



        public async Task<IEnumerable<PlanTable>> ManagePlanTableBLL(string connectionString, PlanTable data)
        {
            try
            {
                IEnumerable<PlanTable> list;
                List<Users> userCurrentPlan = new List<Users>();
                using (var db = new SqlConnection(connectionString))
                {
                    await db.OpenAsync();


                    var Parameters = new DynamicParameters();

                    Parameters.Add("@action", data.action);
                    Parameters.Add("@Id", data.Id);
                    Parameters.Add("@userId", data.userId);
                    Parameters.Add("@domainType", data.domaintype);
                    Parameters.Add("@title", data.title);
                    Parameters.Add("@description", data.description);
                    Parameters.Add("@subscription_fees", data.subscription_fees);
                    Parameters.Add("@servicetype", data.servicetype);

                    Parameters.Add("@storage_space", data.storage_space);
                    Parameters.Add("@max_size_document", data.max_size_document);
                    Parameters.Add("@max_no_document", data.max_no_document);
                    Parameters.Add("@time_period", data.time_period);
                    Parameters.Add("@header_color", data.header_color);
                    Parameters.Add("@defaultPlan", data.defaultPlan);
                    Parameters.Add("@status", data.status);
                    list = (await db.QueryAsync<PlanTable>("Sp_ManagePlanTable", Parameters, commandTimeout: queryTimeoutInSeconds, commandType: CommandType.StoredProcedure)).AsList();
                    if (data.getCurrentPlan && list.Count<PlanTable>() > 0)
                    {
                        var Parameters2 = new DynamicParameters();
                        Parameters2.Add("@action", 5);
                        Parameters2.Add("@userId", data.userId);
                        userCurrentPlan = (await db.QueryAsync<Users>("Sp_ManagePlanTable", Parameters2, commandTimeout: queryTimeoutInSeconds, commandType: CommandType.StoredProcedure)).AsList();
                        list.FirstOrDefault<PlanTable>().currPlan = userCurrentPlan; // add logged in user's current plan details to the first row's user's plan List object.
                    }




                    
                }

                return list;
            }

            catch (Exception ex)
            {
                string mess = ex.Message;
                throw ex;
            }

        }


        public async Task<IEnumerable<FormListDataView>> GetFormListBLL(string connectionString, FormListDataView data)
        {
            try
            {
                IEnumerable<FormListDataView> list;
                using (var db = new SqlConnection(connectionString))
                {
                    await db.OpenAsync();
                    var Parameters = new DynamicParameters();
                    Parameters.Add("@action", data.action);
                    Parameters.Add("@formId", data.formId);
                    Parameters.Add("@applicationId", data.applicationId);
                    Parameters.Add("@topicId", data.topicId);
                    Parameters.Add("@userId", data.userId);
                    Parameters.Add("@groupId", data.groupid);
                    Parameters.Add("@applicationTitle", data.applicationTitle);
                    Parameters.Add("@applicationTag", data.applicationTag);
                    Parameters.Add("@groupName", data.groupName);
                    Parameters.Add("@title", data.title);
                    Parameters.Add("@formTag", data.formTag);
                    if(data.formTypeText=="0"&& data.groupid > 0)
                    {
                        Parameters.Add("@formTypeText", "1");
                    }
                    else
                    {
                        Parameters.Add("@formTypeText", data.formTypeText);
                    }
                    Parameters.Add("@statusText", data.statusText);
                    Parameters.Add("@groupName", data.groupName);
                    Parameters.Add("@userName", data.userName);
                    Parameters.Add("@dateFilter", data.datefilter);
                    Parameters.Add("@createdBy", data.createdBy);
                    Parameters.Add("@created_by", data.created_by);
                    Parameters.Add("@PageSize", data.size);
                    Parameters.Add("@PageNumber", data.page);
                    Parameters.Add("@query", data.query);


                    if (data.action == 11)
                    {
                        using (var multi = await db.QueryMultipleAsync("Sp_GetAllForms", Parameters, commandTimeout: queryTimeoutInSeconds, commandType: CommandType.StoredProcedure))
                        {
                            var temp = await multi.ReadAsync<FormListDataView>();
                            list = temp;
                        }
                    }
                    else
                    {

                        list = (await db.QueryAsync<FormListDataView>("Sp_GetAllForms", Parameters, commandTimeout: queryTimeoutInSeconds, commandType: CommandType.StoredProcedure)).AsList();

                    }
                    
                }





                return list;
            }

            catch (Exception ex)
            {
                string mess = ex.Message;
                throw ex;
            }
        }
        public async Task<IEnumerable<FormDataToOne>> GetFormDataToOneBLL(string connectionString, FormDataToOne data)
        {
            try
            {
                IEnumerable<FormDataToOne> list;
                using (var db = new SqlConnection(connectionString))
                {
                    await db.OpenAsync();
                    var Parameters = new DynamicParameters();
                    Parameters.Add("@action", data.action);
                    Parameters.Add("@formId", data.formId);
                    Parameters.Add("@formGroupKey", data.formGroupKey);
                    Parameters.Add("@referenceForm", data.referenceForm);
                    list = (await db.QueryAsync<FormDataToOne>("Sp_GetFormDataToOne", Parameters, commandTimeout: queryTimeoutInSeconds, commandType: CommandType.StoredProcedure)).AsList();
                    

                }

                return list;
            }

            catch (Exception ex)
            {
                string mess = ex.Message;
                throw ex;
            }
        }

        public async Task<Form_DataTable> FormDataValidateUniquenessBLL(string connectionString, GenerateDynamicFormData data)
        {
            try
            {
                Form_DataTable formDataSingle;
                using (var db = new SqlConnection(connectionString))
                {
                    await db.OpenAsync();
                    var Parameters = new DynamicParameters();
                    Parameters.Add("@action", data.action);
                    Parameters.Add("@Id", data.Id);
                    Parameters.Add("@formGroupKey", data.formGroupKey);
                    Parameters.Add("@formId", data.formId);
                    Parameters.Add("@formTableName", data.formTableName);
                    Parameters.Add("@formTableColumnName", data.formTableColumnName);
                    Parameters.Add("@formTableColumnData", data.formTableColumnData);
                    Parameters.Add("@Query", data.Query);
                    formDataSingle = (await db.QuerySingleOrDefaultAsync<Form_DataTable>("Sp_GetFormDataInfo", Parameters, commandTimeout: queryTimeoutInSeconds, commandType: CommandType.StoredProcedure));
                    
                }
                return formDataSingle;
            }

            catch (Exception ex)
            {
                string mess = ex.Message;
                throw ex;
            }
        }


        public async Task<IEnumerable<PrivateGroupFormListView>> GetPrivateGroupFormBll(string connectionString, PrivateGroupFormListView data)
        {
            try
            {
                IEnumerable<PrivateGroupFormListView> list;
                using (var db = new SqlConnection(connectionString))
                {
                    await db.OpenAsync();
                    var Parameters = new DynamicParameters();
                    Parameters.Add("@action", data.action);
                    Parameters.Add("@Id", data.Id);
                    Parameters.Add("@PageSize", data.size);
                    Parameters.Add("@PageNumber", data.page);
                    list = (await db.QueryAsync<PrivateGroupFormListView>("sp_privateGroupForm", Parameters, commandTimeout: queryTimeoutInSeconds, commandType: CommandType.StoredProcedure)).AsList();

                }

                return list;
            }
            catch (Exception ex)
            {
                string mess = ex.Message;
                throw ex;
            }
        }
        public async Task<IEnumerable<assignFormListView>> GetAssignFormsBll(string connectionString, assignFormListView data)
        {
            try
            {
                IEnumerable<assignFormListView> list = null;
                using (var db = new SqlConnection(connectionString))
                {
                    await db.OpenAsync();
                    if (data.action == 4)
                    {

                        for (int i = 0; i < data.formIds.Length; i++)
                        {
                            var Parameters = new DynamicParameters();
                            Parameters.Add("@action", data.action);
                            Parameters.Add("@userId", data.userId);
                            Parameters.Add("@groupId", data.groupId);
                            Parameters.Add("@formId", data.formIds[i]);
                            list = (await db.QueryAsync<assignFormListView>("Sp_GetAllForms", Parameters, commandTimeout: queryTimeoutInSeconds, commandType: CommandType.StoredProcedure)).AsList();

                        }



                    }
                    else if (data.action == 5)
                    {
                        var Parameters = new DynamicParameters();
                        Parameters.Add("@action", data.action);
                        Parameters.Add("@userId", data.userId);
                        Parameters.Add("@groupId", data.groupId);
                        list = (await db.QueryAsync<assignFormListView>("Sp_GetAllForms", Parameters, commandType: CommandType.StoredProcedure)).AsList();

                    }
                    else
                    {
                        var Parameters = new DynamicParameters();
                        Parameters.Add("@action", data.action);
                        Parameters.Add("@userId", data.userId);
                        Parameters.Add("@query", data.query);
                        list = (await db.QueryAsync<assignFormListView>("Sp_GetAllForms", Parameters, commandTimeout: queryTimeoutInSeconds, commandType: CommandType.StoredProcedure)).AsList();

                    }


                }
                return list;

            }
            catch (Exception ex)
            {
                string mess = ex.Message;
                throw ex;
            }
        }


        public async Task<TopicFormDetailsDTO> GenerateDynamicFormBLL(string connectionString, TopicFormDetailsDTO data)
        {
            try
            {
                TopicFormDetailsDTO resultData = new TopicFormDetailsDTO();
                using (var db = new SqlConnection(connectionString))
                {
                    await db.OpenAsync();
                    var Parameters = new DynamicParameters();
                    Parameters.Add("@action", data.action);
                    Parameters.Add("@Id", data.Id);
                    Parameters.Add("@TopicId", data.TopicId);
                    Parameters.Add("@FormTableName", data.FormTableName);
                    Parameters.Add("@applicationId", data.applicationId);
                    Parameters.Add("@created_by", data.created_by);
                    Parameters.Add("@updated_by", data.updated_by);
                    Parameters.Add("@IsDeleted", data.IsDeleted);
                    resultData = (await db.QueryFirstOrDefaultAsync<TopicFormDetailsDTO>("Sp_ManageTopicFormDetails", Parameters, commandTimeout: queryTimeoutInSeconds, commandType: CommandType.StoredProcedure));
                }

                return resultData;
            }
            catch (Exception ex)
            {
                string mess = ex.Message;
                throw ex;
            }
        }

        public async Task<TopicFormDetailsDTO> GetDynamiFormDetailsBLL(string connectionString, TopicFormDetailsDTO data)
        {
            try
            {
                TopicFormDetailsDTO resultData = new TopicFormDetailsDTO();
                using (var db = new SqlConnection(connectionString))
                {
                    await db.OpenAsync();
                    var Parameters = new DynamicParameters();
                    Parameters.Add("@action", data.action);
                    Parameters.Add("@topicId", data.TopicId);
                    Parameters.Add("@formId", data.formId);
                    resultData = (await db.QueryFirstOrDefaultAsync<TopicFormDetailsDTO>("Sp_getTopicTableDetails", Parameters, commandTimeout: queryTimeoutInSeconds, commandType: CommandType.StoredProcedure));
                }

                return resultData;
            }
            catch (Exception ex)
            {
                string mess = ex.Message;
                throw ex;
            }
        }


        public async Task<GenerateDynamicFormTable> GenerateDynamicFormTableBLL(string connectionString, GenerateDynamicFormTable data)
        {
            try
            {
                GenerateDynamicFormTable resultData = new GenerateDynamicFormTable();
                using (var db = new SqlConnection(connectionString))
                {
                    await db.OpenAsync();
                    var Parameters = new DynamicParameters();
                    Parameters.Add("@action", data.action);
                    Parameters.Add("@topicId", data.topicId);
                    Parameters.Add("@formTableName", data.formTableName);
                    Parameters.Add("@formTableColumnName", data.formTableColumnName);
                    Parameters.Add("@Query", data.Query);
                    if (data.PPControl == true)
                    {
                        resultData = (await db.QueryFirstOrDefaultAsync<GenerateDynamicFormTable>("Sp_GenerateFormDetailsTablePP", Parameters, commandTimeout: queryTimeoutInSeconds, commandType: CommandType.StoredProcedure));
                    }
                    else
                    {
                        resultData = (await db.QueryFirstOrDefaultAsync<GenerateDynamicFormTable>("Sp_GenerateFormDetailsTable", Parameters, commandTimeout: queryTimeoutInSeconds, commandType: CommandType.StoredProcedure));
                    }
                }

                return resultData;
            }
            catch (Exception ex)
            {
                string mess = ex.Message;
                throw ex;
            }
        }

        public async Task<GenerateDynamicFormData> GenerateDynamicFormDataBLL(string connectionString, GenerateDynamicFormData data)
        {
            try
            {
                GenerateDynamicFormData resultData = new GenerateDynamicFormData();
                using (var db = new SqlConnection(connectionString))
                {
                    await db.OpenAsync();
                    var Parameters = new DynamicParameters();
                    Parameters.Add("@action", data.action);
                    Parameters.Add("@Id", data.Id);
                    Parameters.Add("@formId", data.formId);
                    Parameters.Add("@formTableName", data.formTableName);
                    Parameters.Add("@formTableColumnName", data.formTableColumnName);
                    Parameters.Add("@formTableColumnData", data.formTableColumnData);
                    Parameters.Add("@Query", data.Query);

                    resultData = (await db.QueryAsync<GenerateDynamicFormData>("Sp_GenerateFormDataEntry", Parameters, commandTimeout: queryTimeoutInSeconds, commandType: CommandType.StoredProcedure)).FirstOrDefault();
                }

                return resultData;
            }
            catch (Exception ex)
            {
                string mess = ex.Message;
                throw ex;
            }
        }

        public async Task<GenerateDynamicFormData> UpdateDataRowOrderDynamicFormDataBLL(string connectionString, GenerateDynamicFormData data)
        {
            try
            {
                GenerateDynamicFormData resultData = new GenerateDynamicFormData();
                using (var db = new SqlConnection(connectionString))
                {
                    await db.OpenAsync();
                    var Parameters = new DynamicParameters();
                    Parameters.Add("@action", data.action);
                    Parameters.Add("@Id", data.Id);
                    Parameters.Add("@formId", data.formId);
                    Parameters.Add("@formTableName", data.formTableName);
                    Parameters.Add("@formTableColumnName", data.formTableColumnName);
                    Parameters.Add("@formTableColumnData", data.formTableColumnData);
                    Parameters.Add("@Query", data.Query);
                    resultData = (await db.QueryFirstOrDefaultAsync<GenerateDynamicFormData>("Sp_GenerateFormDataEntry", Parameters, commandTimeout: queryTimeoutInSeconds, commandType: CommandType.StoredProcedure));
                }

                return resultData;
            }
            catch (Exception ex)
            {
                string mess = ex.Message;
                throw ex;
            }
        }

        public async Task<GenerateDynamicFormData> GetDynamicFormDataTotalRecordBLL(string connectionString, GenerateDynamicFormData data)
        {
            try
            {
                GenerateDynamicFormData resultData = new GenerateDynamicFormData();
                using (var db = new SqlConnection(connectionString))
                {
                    await db.OpenAsync();
                    var Parameters = new DynamicParameters();
                    Parameters.Add("@action", data.action);
                    Parameters.Add("@Id", data.Id);
                    Parameters.Add("@UserId", data.created_by);
                    Parameters.Add("@formId", data.formId);
                    Parameters.Add("@formTableName", data.formTableName);
                    Parameters.Add("@formTableColumnName", data.formTableColumnName);
                    Parameters.Add("@formTableColumnData", data.formTableColumnData);
                    Parameters.Add("@lastUpdated_at", data.lastUpdated_at);
                    Parameters.Add("@Query", data.Query);
                    resultData = (await db.QueryFirstOrDefaultAsync<GenerateDynamicFormData>("Sp_GenerateFormDataEntryGetDetails", Parameters, commandTimeout: queryTimeoutInSeconds, commandType: CommandType.StoredProcedure));
                }

                return resultData;
            }
            catch (Exception ex)
            {
                string mess = ex.Message;
                throw ex;
            }
        }

        public async Task<List<GenerateDynamicFormData>> GetDynamicFormDataListBLL(string connectionString, GenerateDynamicFormData data)
        {
            try
            {
                List < GenerateDynamicFormData > resultData = new List<GenerateDynamicFormData>();
                using (var db = new SqlConnection(connectionString))
                {
                    await db.OpenAsync();
                    var Parameters = new DynamicParameters();
                    Parameters.Add("@action", data.action);
                    Parameters.Add("@Id", data.Id);
                    Parameters.Add("@UserId", data.created_by);
                    Parameters.Add("@formId", data.formId);
                    Parameters.Add("@formTableName", data.formTableName);
                    Parameters.Add("@formTableColumnName", data.formTableColumnName);
                    Parameters.Add("@formTableColumnData", data.formTableColumnData);
                    Parameters.Add("@lastUpdated_at", data.lastUpdated_at);
                    Parameters.Add("@Query", data.Query);
                    resultData = (await db.QueryAsync<GenerateDynamicFormData>("Sp_GenerateFormDataEntryGetDetails", Parameters, commandTimeout: queryTimeoutInSeconds, commandType: CommandType.StoredProcedure)).ToList();
                }

                return resultData;
            }
            catch (Exception ex)
            {
                string mess = ex.Message;
                throw ex;
            }
        }


        public async Task<List<IDictionary<string, object>>> GenerateDynamicFormDataGetDetailsBLL(string connectionString, GenerateDynamicFormData data)
        {
            try
            {
                List<IDictionary<string, object>> resultData = null;
                List<Dictionary<string, object>> dictList = new List<Dictionary<string, object>>();
#pragma warning disable CS0219 // The variable 'dict' is assigned but its value is never used
                Dictionary<string, object> dict = null;
#pragma warning restore CS0219 // The variable 'dict' is assigned but its value is never used
                using (var db = new SqlConnection(connectionString))
                {
                    resultData = await GetListDataNew(connectionString, "Sp_GenerateFormDataEntryGetDetails", data);
                }

                return resultData;
            }
            catch (Exception ex)
            {
                string mess = ex.Message;
                throw ex;
            }
        }



      
        public async Task<MapColumnValues> GetMapdataBLL(string connectionString, GenerateDynamicFormData data)
        {
            try
            {
                MapColumnValues list = new MapColumnValues() ;
                string strCmd = "";
                using (var db = new SqlConnection(connectionString))
                {
                    if (data.query == "" || data.query == null)
                    {
                        strCmd = @"select top(1) " + data.formTableColumnName + " from " + data.formTableName + " where formID=" + data.formId + " and formGroupKey='" + data.formGroupKey+"'";
                        await db.OpenAsync();
                        var Parameters = new DynamicParameters();
                        Parameters.Add("@formTableColumnName", data.formTableColumnName);
                        Parameters.Add("@formTableName", data.formTableName);
                        Parameters.Add("@formId", data.formId);
                        Parameters.Add("@formGroupKey", data.formGroupKey);

                        list = (await db.QueryAsync<MapColumnValues>(strCmd, Parameters, commandTimeout: queryTimeoutInSeconds, commandType: CommandType.Text)).FirstOrDefault();

                    }
                    
                }

                return list;
            }

            catch (Exception ex)
            {
                string mess = ex.Message;
                throw ex;
            }
        }




        public async Task<List<IDictionary<string, object>>> GetListDataNew(string _constr, string _cmdText, GenerateDynamicFormData data)
        {
            List<IDictionary<string, object>> dictList = new List<IDictionary<string, object>>();
            IDictionary<string, object> dict = null;
            SqlConnection _con = new SqlConnection(_constr);
            SqlCommand _cmd = null;
            SqlDataReader _dr = null;
            try
            {
                if (!string.IsNullOrEmpty(_cmdText))
                {
                    data.ID = data.Id.ToString();
                    _con.Open();
                    _cmd = new SqlCommand(_cmdText, _con);
                    _cmd.CommandTimeout = 120;
                    _cmd.CommandType = CommandType.StoredProcedure;
                    if (data.action == 0)
                    {
                        _cmd.Parameters.AddWithValue("@formGroupKey", data.formGroupKey);
                    }
                    else
                    {
                        _cmd.Parameters.AddWithValue("@action", data.action);
                        _cmd.Parameters.AddWithValue("@Id", data.ID);
                        _cmd.Parameters.AddWithValue("@formId", data.formId);
                        _cmd.Parameters.AddWithValue("@UserId", data.created_by);
                        _cmd.Parameters.AddWithValue("@formTableName", data.formTableName);
                        _cmd.Parameters.AddWithValue("@formTableColumnNameList", data.formTableColumnNameList);
                        _cmd.Parameters.AddWithValue("@formTableColumnName", data.formTableColumnName);
                        _cmd.Parameters.AddWithValue("@formTableColumnData", data.formTableColumnData);
                        _cmd.Parameters.AddWithValue("@lastUpdated_at", data.lastUpdated_at);
                        _cmd.Parameters.AddWithValue("@Query", data.Query);
                        _cmd.Parameters.AddWithValue("@CreatedBy", data.UserId);
                    }
                    _dr = await _cmd.ExecuteReaderAsync();
                    // Create an ArrayList to hold the results
                     System.Collections.ArrayList rowList = new System.Collections.ArrayList();
                    while (await _dr.ReadAsync())
                    {
                        dict = null;
                        dict = new Dictionary<string, object>();
                        object[] values = new object[_dr.FieldCount];
                        for (int intRow = 0; intRow < values.Count(); intRow++)
                        {
                            dict.Add(_dr.GetName(intRow), _dr.GetValue(intRow));

                        }
                        dictList.Add(dict);
                    }


                    _cmd.Cancel();
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (_con != null)
                {
                    _con.Close();
                }
                if (_dr != null)
                {
                    _dr.Close();
                }
            }
            return dictList;
        }

        public async Task<IEnumerable<Form_Data_OnetomanyTempDTO>> manageOneToManyTempDataBLL(string connectionString, Form_Data_OnetomanyTempDTO data)
        {
            try
            {
                IEnumerable<Form_Data_OnetomanyTempDTO> list;
                using (var db = new SqlConnection(connectionString))
                {
                    await db.OpenAsync();
                    var Parameters = new DynamicParameters();
                    Parameters.Add("@action", data.action);
                    Parameters.Add("@Id", data.Id);
                    Parameters.Add("@AutoId", data.AutoId);
                    Parameters.Add("@formGroupKey", data.formGroupKey);
                    Parameters.Add("@formfieldDataListTemp", data.formfieldDataListTemp);
                    Parameters.Add("@formReferrenceFieldsList", data.formReferrenceFieldsList);
                    Parameters.Add("@MasterFormId", data.MasterFormId);
                    Parameters.Add("@MasterFormRow", data.MasterFormRow);
                    Parameters.Add("@formId", data.formId);
                    Parameters.Add("@topicId", data.topicId);
                    Parameters.Add("@userId", data.userId);
                    Parameters.Add("@created_by", data.created_by);
                    Parameters.Add("@updated_by", data.updated_by);

                    list = (await db.QueryAsync<Form_Data_OnetomanyTempDTO>("Sp_ManageForm_Data_OnetomanyTemp", Parameters, commandTimeout: queryTimeoutInSeconds, commandType: CommandType.StoredProcedure)).AsList();

                }

                return list;
            }
            catch (Exception ex)
            {
                string mess = ex.Message;
                throw ex;
            }
        }

        public async Task<IEnumerable<GlobalSettings>> ManageGlobalSettingsBLL(string connectionString, GlobalSettings data)
        {
            try
            {
                IEnumerable<GlobalSettings> result;
                using (var db = new SqlConnection(connectionString))
                {
                    await db.OpenAsync();
                    var Parameters = new DynamicParameters();
                    Parameters.Add("@action", data.action);
                    Parameters.Add("@Id", data.id);
                    Parameters.Add("@userID", data.UserId);
                    Parameters.Add("@type", data.type);
                    Parameters.Add("@category", data.category);
                    Parameters.Add("@field", data.field);
                    Parameters.Add("@value", data.value);
                    Parameters.Add("@status", data.status);
                    Parameters.Add("@created_by", data.created_by);
                    Parameters.Add("@updated_by", data.updated_by);
                    result = (await db.QueryAsync<GlobalSettings>("Sp_ManageGlobalSettings", Parameters, commandTimeout: queryTimeoutInSeconds, commandType: CommandType.StoredProcedure)).AsList();

                }

                return result;
            }
            catch (Exception ex)
            {
                string mess = ex.Message;
                throw ex;
            }

        }


        public async Task<RecordAccessSecurityDTO> GetRecordAccessSecurityBLL(string connectionString, RecordAccessSecurityDTO data)
        {
            try
            {
                RecordAccessSecurityDTO resultData = new RecordAccessSecurityDTO();
                resultData = data;
                using (var db = new SqlConnection(connectionString))
                {


                    await db.OpenAsync();
                    var Parameters = new DynamicParameters();
                    Parameters.Add("@action", data.action);
                    Parameters.Add("@Id", 0);
                    Parameters.Add("@UserId", data.created_by);
                    Parameters.Add("@formId", data.formId);
                    Parameters.Add("@formTableName", data.formTableName);
                    Parameters.Add("@formTableColumnName", "");
                    Parameters.Add("@formTableColumnData", "");
                    Parameters.Add("@Query", "");
                    using (var multi = await db.QueryMultipleAsync("Sp_GetRecordAccessSecurity", Parameters, commandTimeout: queryTimeoutInSeconds, commandType: CommandType.StoredProcedure))
                    {
                        var RecordAccessSecurityData = await multi.ReadAsync<string>();
                        var recordData = await multi.ReadAsync<RecordAccessSecurityDTO>();
                        string temp = RecordAccessSecurityData.FirstOrDefault();
                        if (temp != null)
                        {
                            resultData = JsonConvert.DeserializeObject<RecordAccessSecurityDTO>(temp);
                            resultData.formId = data.formId;
                            resultData.created_by = data.created_by;
                            resultData.formTableName = data.formTableName;
                            resultData.totalRecords = recordData.FirstOrDefault().totalRecords;
                            resultData.totalRecordsByTopic = recordData.FirstOrDefault().totalRecordsByTopic;
                            resultData.totalRecordsByUser = recordData.FirstOrDefault().totalRecordsByUser;
                        }
                    }
                    
                }
                return resultData;
            }

            catch (Exception ex)
            {
                string mess = ex.Message;
                throw ex;
            }
        }

        public async Task<IEnumerable<Form_Summary_Config>> ManageFormSummaryConfigBLL(string connectionString, Form_Summary_Config data)
        {
            try
            {
                IEnumerable<Form_Summary_Config> list;
                using (var db = new SqlConnection(connectionString))
                {
                    await db.OpenAsync();
                    var Parameters = new DynamicParameters();
                    Parameters.Add("@action", data.action);
                    Parameters.Add("@Id", data.Id);
                    Parameters.Add("@formID", data.formId);
                    Parameters.Add("@topicID", data.topicId);
                    Parameters.Add("@configName", data.configName);
                    Parameters.Add("@configExpandBy", data.configExpandBy);
                    Parameters.Add("@configDescription", data.configDescription);
                    Parameters.Add("@configSettings", data.configSettings);
                    Parameters.Add("@pivotConfigSettings", data.pivotConfigSettings);
                    Parameters.Add("@rowOrder", data.rowOrder);
                    Parameters.Add("@fixedPlaces", data.fixedPlaces);
                    Parameters.Add("@created_by", data.created_by);
                    Parameters.Add("@updated_by", data.updated_by);
                    list = (await db.QueryAsync<Form_Summary_Config>("Sp_ManageFormSummaryConfig", Parameters, commandTimeout: queryTimeoutInSeconds, commandType: CommandType.StoredProcedure)).AsList();
                }
                return list;
            }
            catch (Exception ex)
            {
                string mess = ex.Message;
                throw ex;
            }
        }

        public async Task<IEnumerable<PaypalSettings>> ManagePaypalSettingsBLL(string connectionString, PaypalSettings data)
        {
            try
            {
                IEnumerable<PaypalSettings> list;
                using (var db = new SqlConnection(connectionString))
                {
                    await db.OpenAsync();
                    var Parameters = new DynamicParameters();
                    Parameters.Add("@action", data.action);
                    Parameters.Add("@Id", data.Id);
                    Parameters.Add("@sandbox", data.sandbox);
                    Parameters.Add("@apiUrl", data.apiUrl);
                    Parameters.Add("@apiVersion", data.apiVersion);
                    Parameters.Add("@apiUsername", data.apiUsername);
                    Parameters.Add("@apiPassword", data.apiPassword);
                    Parameters.Add("@apiSignature", data.apiSignature);
                    list = (await db.QueryAsync<PaypalSettings>("Sp_ManagePaypalSettings", Parameters, commandTimeout: queryTimeoutInSeconds, commandType: CommandType.StoredProcedure)).AsList();
                }
                return list;
            }
            catch (Exception ex)
            {
                string mess = ex.Message;
                throw ex;
            }
        }


        public async Task<IEnumerable<Form_Roles>> ManageFormRolesBLL(string connectionString, Form_Roles data)
        {
            try
            {
                IEnumerable<Form_Roles> list;
                using (var db = new SqlConnection(connectionString))
                {
                    await db.OpenAsync();
                    var Parameters = new DynamicParameters();
                    Parameters.Add("@action", data.action);
                    Parameters.Add("@formID", data.formId);
                    Parameters.Add("@userID", data.userId);
                    Parameters.Add("@role", data.role);
                    Parameters.Add("@groupId", data.groupId);
                    Parameters.Add("@created_by", data.created_by);
                    Parameters.Add("@updated_by", data.updated_by);
                    list = (await db.QueryAsync<Form_Roles>("Sp_ManageFormRoles", Parameters, commandTimeout: queryTimeoutInSeconds, commandType: CommandType.StoredProcedure)).AsList();
                }
                return list;
            }
            catch (Exception ex)
            {
                string mess = ex.Message;
                throw ex;
            }
        }


        public async Task<IEnumerable<Application_Roles>> ManageApplicationRolesBLL(string connectionString, Application_Roles data)
        {
            try
            {
                IEnumerable<Application_Roles> list;
                using (var db = new SqlConnection(connectionString))
                {
                    await db.OpenAsync();
                    var Parameters = new DynamicParameters();
                    Parameters.Add("@action", data.action);
                    Parameters.Add("@applicationID", data.applicationId);
                    Parameters.Add("@userID", data.userId);
                    Parameters.Add("@role", data.role);
                    Parameters.Add("@created_by", data.created_by);
                    Parameters.Add("@updated_by", data.updated_by);
                    list = (await db.QueryAsync<Application_Roles>("Sp_ManageApplicationRoles", Parameters, commandTimeout: queryTimeoutInSeconds, commandType: CommandType.StoredProcedure)).AsList();
                }
                return list;
            }
            catch (Exception ex)
            {
                string mess = ex.Message;
                throw ex;
            }
        }

        public async Task<IEnumerable<FilterCriteriaConfig>> ManageFilterCriteriaConfigBLL(string connectionString, FilterCriteriaConfig data)
        {
            try
            {
                IEnumerable<FilterCriteriaConfig> list;
                using (var db = new SqlConnection(connectionString))
                {
                    await db.OpenAsync();
                    var Parameters = new DynamicParameters();
                    Parameters.Add("@action", data.action);
                    Parameters.Add("@Id", data.Id);
                    Parameters.Add("@formId", data.formId);
                    Parameters.Add("@topicId", data.topicId);
                    Parameters.Add("@title", data.title);
                    Parameters.Add("@description", data.description);
                    Parameters.Add("@type", data.type);
                    Parameters.Add("@recordFilters ", data.recordFilters);
                    Parameters.Add("@isApplied", data.isApplied);
                    Parameters.Add("@created_by", data.created_by);
                    Parameters.Add("@updated_by", data.updated_by);
                    list = (await db.QueryAsync<FilterCriteriaConfig>("Sp_ManageFormFilterCriteriaConfig", Parameters, commandTimeout: queryTimeoutInSeconds, commandType: CommandType.StoredProcedure)).AsList();
                }
                return list;
            }
            catch (Exception ex)
            {
                string mess = ex.Message;
                throw ex;
            }
        }
        public async Task<IEnumerable<Chat_History>> getChatHistoryBLL(string connectionString, Chat_History data)
        {
            try
            {
                IEnumerable<Chat_History> list;
                using (var db = new SqlConnection(connectionString))
                {
                    await db.OpenAsync();
                    var Parameters = new DynamicParameters();
                    Parameters.Add("@action", data.action);
                    Parameters.Add("@userId", data.userId);
                    Parameters.Add("@roomId", data.roomId);
                    Parameters.Add("@searchText", data.searchText);
                    list = (await db.QueryAsync<Chat_History>("GetChatHistoryByUserId", Parameters, commandTimeout: queryTimeoutInSeconds, commandType: CommandType.StoredProcedure)).AsList();
                }
                return list;
            }
            catch (Exception ex)
            {
                string mess = ex.Message;
                throw ex;
            }
        }

        public async Task<IEnumerable<IDictionary<string, object>>> exceuteDynamicQueue(string connectionString, DynamicParameters dynamicParam,
            string query)
        {
            List<IDictionary<string, object>> dictList = new List<IDictionary<string, object>>();
            IDictionary<string, object> dict = null;
            SqlConnection _con = new SqlConnection(connectionString);
            SqlCommand _cmd = null;
            SqlDataReader _dr = null;
            try
            {
                if (!string.IsNullOrEmpty(query))
                {
                    _con.Open();
                    _cmd = new SqlCommand(query, _con);
                    _cmd.CommandTimeout = 120;
                    _dr = await _cmd.ExecuteReaderAsync();
                    // Create an ArrayList to hold the results
                    System.Collections.ArrayList rowList = new System.Collections.ArrayList();
                    while (await _dr.ReadAsync())
                    {
                        dict = null;
                        dict = new Dictionary<string, object>();
                        object[] values = new object[_dr.FieldCount];
                        for (int intRow = 0; intRow < values.Count(); intRow++)
                        {
                            dict.Add(_dr.GetName(intRow), _dr.GetValue(intRow));

                        }
                        dictList.Add(dict);
                    }


                    _cmd.Cancel();
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (_con != null)
                {
                    _con.Close();
                }
                if (_dr != null)
                {
                    _dr.Close();
                }
            }
            return dictList;
        }


        public async Task<IEnumerable<Chat_HistoryRecipientDTO>> ManageChatHistoryRecipientBLL(string connectionString, Chat_HistoryRecipientDTO data)
        {
            try
            {
                IEnumerable<Chat_HistoryRecipientDTO> list;


                using (var db = new SqlConnection(connectionString))
                {
                    await db.OpenAsync();
                    var Parameters = new DynamicParameters();
                    Parameters.Add("@action", data.action);
                    Parameters.Add("@Id", data.Id);
                    Parameters.Add("@groupId", data.groupId);
                    Parameters.Add("@userId", data.userId);
                    Parameters.Add("@IsRead", data.IsRead);
                    Parameters.Add("@messageId", data.messageId);

                    list = (await db.QueryAsync<Chat_HistoryRecipientDTO>("Sp_manageChat_HistoryRecipient", Parameters, commandTimeout: queryTimeoutInSeconds, commandType: CommandType.StoredProcedure)).AsList();
                    
                }
                return list;
            }
            catch (Exception ex)
            {
                string mess = ex.Message;
                throw ex;
            }
        }



        public async Task<IEnumerable<SMSAPIResponse>> ManageSMSLogBLL(string connectionString, SMSAPIResponse data)
        {
            try
            {
                IEnumerable<SMSAPIResponse> list;


                using (var db = new SqlConnection(connectionString))
                {
                    await db.OpenAsync();
                    var Parameters = new DynamicParameters();
                    Parameters.Add("@action", data.action);
                    Parameters.Add("@Id", data.Id);
                    Parameters.Add("@type", data.type);
                    Parameters.Add("@fromNumber", data.fromNumber);
                    Parameters.Add("@toNumber", data.toNumber);
                    Parameters.Add("@body", data.body);
                    Parameters.Add("@status", data.status);
                    Parameters.Add("@date_created", data.date_created);
                    Parameters.Add("@date_sent", data.date_sent);
                    Parameters.Add("@date_updated", data.date_updated);
                    Parameters.Add("@direction", data.direction);
                    Parameters.Add("@error_code", data.error_code);
                    Parameters.Add("@error_message", data.error_message);
                    Parameters.Add("@messaging_service_sid", data.messaging_service_sid);
                    Parameters.Add("@account_sid", data.account_sid);
                    Parameters.Add("@sid", data.sid);
                    Parameters.Add("@uri", data.uri);


                    list = (await db.QueryAsync<SMSAPIResponse>("Sp_SMSSending_Log", Parameters, commandTimeout: queryTimeoutInSeconds, commandType: CommandType.StoredProcedure)).AsList();
                    
                }
                return list;
            }
            catch (Exception ex)
            {
                string mess = ex.Message;
                throw ex;
            }
        }





        public async Task<IEnumerable<CallingTicketNotificationDTO>> ManageCallingTicketNotificationBLL(string connectionString, CallingTicketNotificationDTO data)
        {
            try
            {
                IEnumerable<CallingTicketNotificationDTO> list;


                using (var db = new SqlConnection(connectionString))
                {
                    await db.OpenAsync();
                    var Parameters = new DynamicParameters();
                    Parameters.Add("@action", data.action);
                    list = (await db.QueryAsync<CallingTicketNotificationDTO>("Sp_getNoficationDetails", Parameters, commandTimeout: queryTimeoutInSeconds, commandType: CommandType.StoredProcedure)).AsList();
                    
                }
                return list;
            }
            catch (Exception ex)
            {
                string mess = ex.Message;
                throw ex;
            }
        }

        public async Task<IEnumerable<CalenderSettingsConfigDTO>> ManageCalenderSettingsConfigBLL(string connectionString, CalenderSettingsConfigDTO data)
        {
            try
            {
                IEnumerable<CalenderSettingsConfigDTO> list;
                using (var db = new SqlConnection(connectionString))
                {
                    await db.OpenAsync();
                    var Parameters = new DynamicParameters();
                    Parameters.Add("@action", data.action);
                    Parameters.Add("@Id", data.Id);
                    Parameters.Add("@newformId", data.newformId);
                    Parameters.Add("@formId", data.formId);
                    Parameters.Add("@resourceForm", data.resourceForm);
                    Parameters.Add("@newresourceForm", data.newresourceForm);
                    Parameters.Add("@eventOverlap", data.eventOverlap);
                    Parameters.Add("@majorGroup", data.majorGroup);
                    Parameters.Add("@minorGroup", data.minorGroup);
                    Parameters.Add("@activitiesForm", data.activitiesForm);
                    Parameters.Add("@newactivitiesForm", data.newactivitiesForm);
                    Parameters.Add("@activitiesOverlap", data.activitiesOverlap);
                    Parameters.Add("@activities", data.activities);
                    Parameters.Add("@activitiesCategory", data.activitiesCategory);
                    Parameters.Add("@durationField", data.durationField);
                    Parameters.Add("@colorField", data.colorField);
                    Parameters.Add("@overlapField", data.overlapField);
                    Parameters.Add("@isActive", data.IsActive);
                    Parameters.Add("@minTime", data.minTime);
                    Parameters.Add("@maxTime", data.maxTime);
                    Parameters.Add("@isVisible", data.isVisible);
                    list = (await db.QueryAsync<CalenderSettingsConfigDTO>("Sp_ManageCalenderSettingsConfig", Parameters, commandTimeout: queryTimeoutInSeconds, commandType: CommandType.StoredProcedure)).AsList();
                    
                }
                return list;
            }
            catch (Exception ex)
            {
                string mess = ex.Message;
                throw ex;
            }
        }



        public async Task<IEnumerable<calenderSettingsFormDetails>> getCalenderSettingsFormDataBLL(string connectionString, calenderSettingsFormDetails data)
        {
            try
            {
                IEnumerable<calenderSettingsFormDetails> list;


                using (var db = new SqlConnection(connectionString))
                {
                    await db.OpenAsync();
                    var Parameters = new DynamicParameters();
                    Parameters.Add("@action", data.action);
                    Parameters.Add("@formId", data.formId);
                    Parameters.Add("@topicID", data.topicID);
                    Parameters.Add("@applicationID", data.applicationID);
                    list = (await db.QueryAsync<calenderSettingsFormDetails>("Sp_getCalenderSettings", Parameters, commandTimeout: queryTimeoutInSeconds, commandType: CommandType.StoredProcedure)).AsList();
                    
                }
                return list;
            }
            catch (Exception ex)
            {
                string mess = ex.Message;
                throw ex;
            }
        }

        /*Tabulator Configration*/

        public async Task<IEnumerable<TabulatorConfigurationsDTO>> ManageTabulatorConfigBLL(string connectionString, TabulatorConfigurationsDTO data)
        {
            try
            {
                IEnumerable<TabulatorConfigurationsDTO> list;


                using (var db = new SqlConnection(connectionString))
                {
                    await db.OpenAsync();
                    var Parameters = new DynamicParameters();
                    Parameters.Add("@action", data.action);
                    Parameters.Add("@Id", data.Id);
                    Parameters.Add("@UserID", data.userID);
                    Parameters.Add("@TabulatorID", data.tabulatorID);
                    Parameters.Add("@ConfigName", data.configName);
                    Parameters.Add("@ConfigSettings", data.configSettings);
                    Parameters.Add("@GroupBy", data.groupBy);
                    Parameters.Add("@RecordsPerPage", data.recordsPerPage);
                    Parameters.Add("@GroupFields", data.groupFields);
                    Parameters.Add("@IsFrozen", data.isFrozen);
                    Parameters.Add("@FrozenColumn", data.frozenColumn);
                    Parameters.Add("@HeadingHeight", data.headingHeight);
                    Parameters.Add("@ColumnFilters", data.columnFilters);
                    Parameters.Add("@IsActive", data.isActive);
                    list = (await db.QueryAsync<TabulatorConfigurationsDTO>("Sp_ManageTabulatorConfigurations", Parameters, commandTimeout: queryTimeoutInSeconds, commandType: CommandType.StoredProcedure)).AsList();
                }
                return list;
            }
            catch (Exception ex)
            {
                string mess = ex.Message;
                throw ex;
            }
        }


        //geting approval for formid
        public async Task<IEnumerable<ApprovalTable>> GetApprovalBLL(string connectionString, FormTable data)
        {
            try
            {
                IEnumerable<ApprovalTable> list;

                using (var db = new SqlConnection(connectionString))
                {
                    await db.OpenAsync();
                    var Parameters = new DynamicParameters();
                    Parameters.Add("@formId", data.formId);
                    Parameters.Add("@action", data.action);
                    Parameters.Add("@taskid", data.taskid);
                    Parameters.Add("@userid", data.created_by);

#pragma warning disable CS0472 // The result of the expression is always 'false' since a value of type 'int' is never equal to 'null' of type 'int?'
                    if (data.buttonid == 0 || data.buttonid == null)
#pragma warning restore CS0472 // The result of the expression is always 'false' since a value of type 'int' is never equal to 'null' of type 'int?'
                    {
                        list = (await db.QueryAsync<ApprovalTable>("Sp_getApprovalforForm", Parameters, commandTimeout: queryTimeoutInSeconds, commandType: CommandType.StoredProcedure)).AsList();

                    }
                    else
                    {
                        Parameters = new DynamicParameters();
                        Parameters.Add("@awbd_button_id", data.buttonid);
                        list = (await db.QueryAsync<ApprovalTable>("Sp_getApprovalforBtnClick", Parameters, commandTimeout: queryTimeoutInSeconds, commandType: CommandType.StoredProcedure)).AsList();

                    }
                    db.Close();
                }

                return list;
            }

            catch (Exception ex)
            {
                string mess = ex.Message;
                throw ex;
            }
        }
        //getting approval history for selected records
        public async Task<IEnumerable<ApprovalHistoryModel>> GetApprovalHistoryBLL(string connectionString, int formid, string formrecordId, int remark_popup)
        {
            try
            {
                IEnumerable<ApprovalHistoryModel> list;

                using (var db = new SqlConnection(connectionString))
                {
                    await db.OpenAsync();
                    var Parameters = new DynamicParameters();
                    Parameters.Add("@formId", formid);
                    Parameters.Add("@formrecordId", formrecordId);
                    Parameters.Add("@remark_popup", remark_popup);


                    list = (await db.QueryAsync<ApprovalHistoryModel>("Sp_getApprovalHistory", Parameters, commandTimeout: queryTimeoutInSeconds, commandType: CommandType.StoredProcedure)).AsList();
                    
                }

                return list;
            }

            catch (Exception ex)
            {
                string mess = ex.Message;
                throw ex;
            }
        }

        /*saving apprval data*/
        public async Task<ApprovalHistoryModel> GenerateApprovalDataBLL(string connectionString, ApprovalHistoryModel data)
        {
            string strCmdText = string.Empty;
            try
            {

                ApprovalHistoryModel resultData = new ApprovalHistoryModel();
                var selectedrows = data.selectedrows.TrimEnd(',').Split(',');

                using (var db = new SqlConnection(connectionString))
                {
                    await db.OpenAsync();
                    if (data.Action == 1)//insert
                    {
                        var Parameters = new DynamicParameters();
                        strCmdText = @"Insert into AW_history_master(awhm_document_type,awhm_workflow_name,awhm_start_record_id,awhm_record_id,awhm_from_stage,awhm_to_stage,awhm_remark,awhm_button_number,awhm_group,awhm_user,awhm_created_date,awbm_button_cid,awst_master_id,form_id,record_id_for_approval_tbl,VersionId,awhm_update_date)
                                  values(@awhm_document_type,@awhm_workflow_name,@awhm_start_record_id,@awhm_record_id,@awhm_from_stage,@awhm_to_stage,@awhm_remark,@awhm_button_number,@awhm_group,@awhm_user,@awhm_created_date,@awbm_button_cid,@awst_master_id,@form_id,@record_id_for_approval_tbl,@VersionId,@awhm_update_date);SELECT SCOPE_IDENTITY();";

                        Parameters.Add("@awhm_document_type", data.awhm_document_type);
                        Parameters.Add("@awhm_workflow_name", data.awhm_workflow_name);
                        Parameters.Add("@awhm_start_record_id", data.awhm_start_record_id);
                        Parameters.Add("@awhm_record_id", data.awhm_record_id);
                        Parameters.Add("@awhm_from_stage", data.awhm_from_stage);
                        Parameters.Add("@awhm_to_stage", data.awhm_to_stage);
                        Parameters.Add("@awhm_remark", data.awhm_remark);
                        Parameters.Add("@awhm_update_date", data.awhm_update_date);
                        Parameters.Add("@awhm_button_number", data.awhm_button_number);
                        Parameters.Add("@awhm_group", data.awhm_group);
                        Parameters.Add("@awhm_user", data.awhm_user);
                        Parameters.Add("@awhm_created_date", data.awhm_created_date);
                        Parameters.Add("@awbm_button_cid", data.awbm_button_cid);
                        Parameters.Add("@awst_master_id", data.awst_master_id);
                        Parameters.Add("@form_id", data.form_id);
                        Parameters.Add("@record_id_for_approval_tbl", data.record_id_for_approval_tbl);
                        Parameters.Add("@VersionId", data.VersionId);
                        var result = await db.QueryAsync<int>(strCmdText, Parameters);

                        foreach (var rowid in selectedrows)
                        {
                            Parameters = new DynamicParameters();
                            strCmdText = "";
                            strCmdText = @"Insert into AW_history_detail(awhd_original_status,awhd_revise_status,awhd_remark,awhd_created_date,history_Master_Model_table_id,app_master_TransactionId)
                                                        values(@awhd_original_status,@awhd_revise_status,@awhd_remark,@awhd_created_date,@history_Master_Model_table_id,@app_master_TransactionId);SELECT top(1) awhd_table_id, history_Master_Model_table_id, app_master_TransactionId
FROM AW_history_detail order by awhd_table_id desc;";

                            Parameters.Add("@awhd_original_status", data.awhd_original_status);
                            Parameters.Add("@awhd_revise_status", data.awhd_revise_status);
                            Parameters.Add("@awhd_remark", data.awhd_remark);
                            Parameters.Add("@awhd_created_date", data.awhd_created_date);
                            Parameters.Add("@history_Master_Model_table_id", result.FirstOrDefault());
                            Parameters.Add("@app_master_TransactionId", rowid);

                            resultData = (await db.QueryFirstOrDefaultAsync<ApprovalHistoryModel>(strCmdText, Parameters, commandTimeout: queryTimeoutInSeconds, commandType: CommandType.Text));


                        }
                        resultData.history_Master_Model_table_id = result.FirstOrDefault();
                    }
                    else if (data.Action == 2)//update
                    {
                        var strCmdText2 = "";
                        var UParameters = new DynamicParameters();
                        //update history detail
                        foreach (var rowid in selectedrows)
                        {
                            strCmdText2 = @"update t1 set t1.[awhd_revise_status]= @awhd_revise_status FROM AW_history_detail t1 JOIN AW_history_master t2 ON t1.history_Master_Model_table_id = t2.awhm_table_id" +
                    " where t1.history_Master_Model_table_id=@history_Master_Model_table_id and app_master_TransactionId = @app_master_TransactionId";//

                            UParameters.Add("@awhd_revise_status", data.awhd_revise_status);
                            UParameters.Add("@history_Master_Model_table_id", data.history_Master_Model_table_id);
                            UParameters.Add("@app_master_TransactionId", rowid);
                            resultData = (await db.QueryFirstOrDefaultAsync<ApprovalHistoryModel>(strCmdText2, UParameters, commandTimeout: queryTimeoutInSeconds, commandType: CommandType.Text));
                            strCmdText2 = "";
                        }
                        //update history master
                        strCmdText2 = @"update AW_history_master set awhm_remark=@awhm_remark,awhm_user=@awhm_user,awbm_button_cid=@awbm_button_cid,awhm_button_number=@awhm_button_number,awhm_tabdatainjson=@awhm_tabdatainjson,awhm_update_date=getdate()
                    where awhm_table_id=@awhm_table_id and awhm_document_type=@awhm_document_type";

                        Dictionary<string, object> UParametersMaster = new Dictionary<string, object>();
                        UParametersMaster.Add("@awhm_remark", data.awhm_remark);
                        UParametersMaster.Add("@awhm_document_type", data.awhm_document_type);
                        UParametersMaster.Add("@awhm_user", data.awhm_user);
                        UParametersMaster.Add("@awbm_button_cid", data.awbm_button_cid);
                        UParametersMaster.Add("@awhm_button_number", data.awhm_button_number);
                        UParametersMaster.Add("@awhm_table_id", data.awhm_table_id);
                        UParametersMaster.Add("@awhm_tabdatainjson", data.awhm_tabdatainjson);
                        resultData = (await db.QueryFirstOrDefaultAsync<ApprovalHistoryModel>(strCmdText2, UParametersMaster, commandTimeout: queryTimeoutInSeconds, commandType: CommandType.Text));

                    }



                }

                return resultData;
            }
            catch (Exception ex)
            {
                string mess = ex.Message;
                throw ex;
            }
        }

        //save task
        public async Task<ApprovalHistoryModel> GenerateTaskDataBLL(string connectionString, ApprovalHistoryModel TaskList)
        {
            string strCmdText = string.Empty;
            try
            {

                ApprovalHistoryModel resultData = new ApprovalHistoryModel();
                using (var db = new SqlConnection(connectionString))
                {
                    await db.OpenAsync();

                    var Parameters = new DynamicParameters();
                    strCmdText = @"INSERT INTO taskList(stsk_sender_user_id,stsk_receiver_user_id,stsk_emailId,stsk_task_group_key,stsk_count_type,stsk_approval_record_id,stsk_desc_en,stsk_desc_tc,stsk_desc_sc,stsk_URL,stsk_deadline,stsk_active,stsk_updatedby,stsk_updatedate,stsk_createdby,stsk_createdate,stsk_formId)
                                    VALUES(@stsk_sender_user_id,@stsk_receiver_user_id,@stsk_emailId,@stsk_task_group_key,@stsk_count_type,@stsk_approval_record_id,@stsk_desc_en,@stsk_desc_tc,@stsk_desc_sc,@stsk_URL,@stsk_deadline,@stsk_active,@stsk_updatedby,@stsk_updatedate,@stsk_createdby,@stsk_createdate,@stsk_formId)";

                    Parameters.Add("@stsk_sender_user_id", TaskList.stsk_sender_user_id);
                    Parameters.Add("@stsk_receiver_user_id", TaskList.stsk_receiver_user_id);
                    Parameters.Add("@stsk_emailId", TaskList.stsk_emailId);
                    Parameters.Add("@stsk_task_group_key", TaskList.stsk_task_group_key);
                    Parameters.Add("@stsk_count_type", TaskList.stsk_count_type);
                    Parameters.Add("@stsk_approval_record_id", TaskList.stsk_approval_record_id);
                    Parameters.Add("@stsk_desc_en", TaskList.stsk_desc_en);
                    Parameters.Add("@stsk_desc_tc", TaskList.stsk_desc_tc);
                    Parameters.Add("@stsk_desc_sc", TaskList.stsk_desc_sc);
                    Parameters.Add("@stsk_URL", TaskList.stsk_URL);
                    Parameters.Add("@stsk_deadline", TaskList.stsk_deadline);
                    Parameters.Add("@stsk_active", TaskList.stsk_active);
                    Parameters.Add("@stsk_updatedby", TaskList.stsk_updatedby);
                    Parameters.Add("@stsk_updatedate", TaskList.awhm_update_date);
                    Parameters.Add("@stsk_createdby", TaskList.stsk_createdby);
                    Parameters.Add("@stsk_createdate", TaskList.stsk_createdate);
                    Parameters.Add("@stsk_formId", TaskList.stsk_formId);
                    resultData = (await db.QueryFirstOrDefaultAsync<ApprovalHistoryModel>(strCmdText, Parameters, commandTimeout: queryTimeoutInSeconds, commandType: CommandType.Text));
                }

                return resultData;
            }
            catch (Exception ex)
            {
                string mess = ex.Message;
                throw ex;
            }
        }

        public int GetMaxCount(string connectionString)
        {
            string strCmdText = string.Empty;
            int groupkey = 0;
            try
            {

                using (var db = new SqlConnection(connectionString))
                {
                    db.OpenAsync();

                    var Parameters = new DynamicParameters();
                    strCmdText = @"SELECT (isnull(Max(stsk_task_group_key),0)+1)stsk_task_group_key FROM taskList";


                    groupkey = (db.QueryFirstOrDefault<int>(strCmdText, commandTimeout: queryTimeoutInSeconds, commandType: CommandType.Text));
                }

                return groupkey;
            }
            catch (Exception ex)
            {
                string mess = ex.Message;
                throw ex;
            }
        }
        //get task

        //getting approval history for selected records
        public async Task<IEnumerable<ApprovalHistoryModel>> GetTasklistBLL(string connectionString, GenerateDynamicFormData data)
        {
            try
            {
                IEnumerable<ApprovalHistoryModel> list;
                string strCmd = "";
                using (var db = new SqlConnection(connectionString))
                {
                    if (data.query == "" || data.query == null)
                    {
                        strCmd = @"select TableId,stsk_approval_record_id,stsk_active,(select name from users where id=stsk_sender_user_id) as senderName,stsk_sender_user_id,t.stsk_desc_en,
convert(nvarchar(10),stsk_createdate,120)as stsk_createdate,stsk_formId,(select awhm_from_stage from AW_history_master where awhm_table_id=stsk_approval_record_id)as awhm_from_stage,
Concat(stsk_URL,'/',t.stsk_formId)as stsk_URL,convert(nvarchar(10),stsk_deadline,120) as stsk_deadline from taskList t 
 where stsk_receiver_user_id=@userid and stsk_active=1 and stsk_count_type='D'";
                        await db.OpenAsync();
                        var Parameters = new DynamicParameters();
                        Parameters.Add("@userid", data.created_by);
                        list = (await db.QueryAsync<ApprovalHistoryModel>(strCmd, Parameters, commandTimeout: queryTimeoutInSeconds, commandType: CommandType.Text)).AsList();

                    }
                    else
                    {
                        var Parameters = new DynamicParameters();
                        Parameters.Add("@userid", data.created_by);
                        list = (await db.QueryAsync<ApprovalHistoryModel>(data.query, commandTimeout: queryTimeoutInSeconds, commandType: CommandType.Text)).AsList();

                    }
                }

                return list;
            }

            catch (Exception ex)
            {
                string mess = ex.Message;
                throw ex;
            }
        }



        public async Task<List<IDictionary<string, object>>> ManageTaskFormBLL(string connectionString, GenerateDynamicFormData data)
        {
            try
            {
                List<IDictionary<string, object>> dictList = new List<IDictionary<string, object>>();
                IDictionary<string, object> dict = null;
                SqlConnection _con = new SqlConnection(connectionString);
                SqlCommand _cmd = null;
                SqlDataReader _dr = null;
                try
                {
                    if (!string.IsNullOrEmpty("Sp_manageTaskForm"))
                    {
                        _con.Open();
                        _cmd = new SqlCommand("Sp_manageTaskForm", _con);
                        _cmd.CommandTimeout = 120;
                        _cmd.CommandType = CommandType.StoredProcedure;
                        _cmd.Parameters.AddWithValue("@action", data.action);
                        _cmd.Parameters.AddWithValue("@formId", data.formId);
                        _cmd.Parameters.AddWithValue("@formTableName", data.formTableName);
                        _cmd.Parameters.AddWithValue("@taskid", data.taskid);
                        _dr = await _cmd.ExecuteReaderAsync();
                        System.Collections.ArrayList rowList = new System.Collections.ArrayList();
                        while (await _dr.ReadAsync())
                        {
                            dict = null;
                            dict = new Dictionary<string, object>();
                            object[] values = new object[_dr.FieldCount];
                            for (int intRow = 0; intRow < values.Count(); intRow++)
                            {
                                dict.Add(_dr.GetName(intRow), _dr.GetValue(intRow));

                            }
                            dictList.Add(dict);
                        }


                        _cmd.Cancel();
                    }
                }
                catch (Exception ex)
                {
                    throw ex;
                }
                finally
                {
                    if (_con != null)
                    {
                        _con.Close();
                    }
                    if (_dr != null)
                    {
                        _dr.Close();
                    }
                }
                return dictList;
            }
            catch (Exception ex)
            {
                string mess = ex.Message;
                throw ex;
            }
        }
        //Close task when approval action completed
        public async Task<string> CloseTaskBLL(string connectionString, FormTable data)
        {
            string strCmdText = string.Empty;
            string msg = "";
            try
            {

                using (var db = new SqlConnection(connectionString))
                {
                    await db.OpenAsync();

                    var Parameters = new DynamicParameters();
                    Parameters.Add("@taskid", data.taskid);
                    Parameters.Add("@userid", data.userId);
                    strCmdText = @"update taskList set stsk_active=0,stsk_updatedby=@userid,stsk_updatedate=getdate() where stsk_task_group_key=(select stsk_task_group_key from taskList where TableId=@taskid)";


                    var updateq = (db.QueryFirstOrDefault<string>(strCmdText, Parameters, commandTimeout: queryTimeoutInSeconds, commandType: CommandType.Text));
                    msg = "success";
                }


            }
            catch (Exception ex)
            {
                msg = ex.Message;
                throw ex;
            }
            return msg;
        }


        public async Task<string> RenameFormBLL(string connectionString, ApprovalTable data)
        {
            string strCmdText = string.Empty;
            string msg = "";
            try
            {

                using (var db = new SqlConnection(connectionString))
                {
                    await db.OpenAsync();

                    var Parameters = new DynamicParameters();
                    Parameters.Add("@awst_document_type", data.awst_document_type);
                    Parameters.Add("@old_tabName", data.old_tabName);
                    Parameters.Add("@awbd_tabName", data.awbd_tabName);
                    strCmdText = @"update AW_button_detail set awbd_tabName=@awbd_tabName where awbd_button_id in (select a3.awbd_button_id from AW_master a1 
join AW_button_master a2 on a1.awst_master_id=a2.awst_master_id
join AW_button_detail a3 on a3.awst_master_id=a2.awst_master_id
and a3.awbm_button_cid=a2.awbm_button_cid where a1.awst_document_type=@awst_document_type and isnull(awbd_tabName,'')=@old_tabName)";


                    var updateq = (db.QueryFirstOrDefault<string>(strCmdText, Parameters, commandTimeout: queryTimeoutInSeconds, commandType: CommandType.Text));
                    msg = "1";
                }


            }
            catch (Exception ex)
            {
                msg = ex.Message;
                throw ex;
            }
            return msg;
        }

        public async Task<GenerateDynamicFormData> UpdateKanbanBLL(string connectionString, GenerateDynamicFormData data)
        {
            string strCmdText = string.Empty;
            string msg = "";
            GenerateDynamicFormData resultData = new GenerateDynamicFormData();
            try
            {
                
                using (var db = new SqlConnection(connectionString))
                {
                    await db.OpenAsync();
                    var Parameters = new DynamicParameters();
                    Parameters.Add("@action", data.action);
                    Parameters.Add("@Id", data.Id);
                    Parameters.Add("@formId", data.formId);
                    Parameters.Add("@columnname", data.formTableColumnName);
                    Parameters.Add("@columnval", data.formTableColumnData);
                    Parameters.Add("@kanban_order", data.kanbanorder);

                    Parameters.Add("@Query", data.Query);
                    resultData = (await db.QueryFirstOrDefaultAsync<GenerateDynamicFormData>("Sp_UpdateKanbanStatus", Parameters, commandTimeout: queryTimeoutInSeconds, commandType: CommandType.StoredProcedure));
                }
            }
            catch (Exception ex)
            {
                msg = ex.Message;
                throw ex;
            }


            return resultData;
        }
        //getting task desc
        public string GetTaskDescBLL(string connectionString, int formid, string columnname, string formrecordid)
        {
            try
            {
                string tagvalue = " ";
                string output = null;

                using (var db = new SqlConnection(connectionString))
                {
                    db.OpenAsync();
                    var Parameters = new DynamicParameters();
                    Parameters.Add("@formId", formid);
                    Parameters.Add("@columnname", columnname);
                    var selectedrows = formrecordid.TrimEnd(',').Split(',');
                    for (int i = 0; i < selectedrows.Count(); i++)
                    {
                        Parameters.Add("@formrecordid", selectedrows[i]);

                        output = (db.QueryFirstOrDefault<string>("Sp_TaskDesc", Parameters, commandTimeout: queryTimeoutInSeconds, commandType: CommandType.StoredProcedure));
                        if (output == null)
                        {
                            continue;
                        }
                        else
                        {
                            tagvalue = tagvalue + output + ",";
                        }

                    }
                }

                return tagvalue.TrimEnd(',', ' ');
            }

            catch (Exception ex)
            {
                string mess = ex.Message;
                throw ex;
            }
        }

        public string GetSCColVslBLL(string connectionString, int taskid, string columnname)
        {
            try
            {

                string output = null;

                using (var db = new SqlConnection(connectionString))
                {
                    db.OpenAsync();
                    var Parameters = new DynamicParameters();
                    Parameters.Add("@taskid", taskid);
                    Parameters.Add("@columnname", columnname);
                    output = (db.QueryFirstOrDefault<string>("Sp_GetSCValforCol", Parameters, commandTimeout: queryTimeoutInSeconds, commandType: CommandType.StoredProcedure));
                    if (output == null || output.Trim() == "")
                    {
                        output = "0";

                    }

                }

                return output;
            }

            catch (Exception ex)
            {
                string mess = ex.Message;
                throw ex;
            }
        }
        public async Task<IEnumerable<ApprovalHistoryModel>> GetApprovalHistoryRecordsBLL(string connectionString, GenerateDynamicFormData data)
        {
            try
            {
                IEnumerable<ApprovalHistoryModel> list;
#pragma warning disable CS0219 // The variable 'strCmd' is assigned but its value is never used
                string strCmd = "";
#pragma warning restore CS0219 // The variable 'strCmd' is assigned but its value is never used
                using (var db = new SqlConnection(connectionString))
                {
                    await db.OpenAsync();
                    if (data.query == "" || data.query == null)
                    {
                        var Parameters = new DynamicParameters();
                        Parameters.Add("@userid", data.created_by);
                        list = (await db.QueryAsync<ApprovalHistoryModel>("Sp_GetApprovalHistoryList", Parameters, commandTimeout: queryTimeoutInSeconds, commandType: CommandType.StoredProcedure)).AsList();

                    }
                    else
                    {
                        var Parameters = new DynamicParameters();
                        Parameters.Add("@userid", data.created_by);
                        list = (await db.QueryAsync<ApprovalHistoryModel>(data.query, commandTimeout: queryTimeoutInSeconds, commandType: CommandType.Text)).AsList();

                    }

                }

                return list;
            }

            catch (Exception ex)
            {
                string mess = ex.Message;
                throw ex;
            }
        }

        public string GetForkGpkeyBLL(string connectionString, string tablenm, int id)
        {
            try
            {

                string output = null;
                string strCmdText = string.Empty;
                using (var db = new SqlConnection(connectionString))
                {
                    db.OpenAsync();
                    strCmdText = @"select formGroupKey from " + tablenm + " where Id=" + id;
                    var Parameters = new DynamicParameters();
                    Parameters.Add("@tablenm", tablenm);
                    Parameters.Add("@Id", id);
                    output = db.QueryFirstOrDefault<string>(strCmdText, Parameters);
                    if (output == null || output.Trim() == "")
                    {
                        output = "0";

                    }

                }

                return output;
            }

            catch (Exception ex)
            {
                string mess = ex.Message;
                throw ex;
            }
        }

        public string GetForAppDataFieldBLL(string connectionString, ApprovalHistoryModel data)
        {
            try
            {

                string output = "";
                string concatVal = "";
                if (data.datafields != null)
                {
                    var coulmns = data.datafields.TrimEnd(',').Split(',');
                    using (var db = new SqlConnection(connectionString))
                    {
                        db.OpenAsync();
                        var Parameters = new DynamicParameters();

                        Parameters.Add("@formid", data.form_id);
                        Parameters.Add("@formrecordid", data.app_master_TransactionId.ToString());
                        foreach (var cmn in coulmns)
                        {
                            Parameters.Add("@datafields", cmn);
                            output = (db.QueryFirstOrDefault<string>("Sp_GetApprovalDatafields", Parameters, commandTimeout: queryTimeoutInSeconds, commandType: CommandType.StoredProcedure));
                            if (output == null || output.Trim() == "")
                            {
                                concatVal = output;
                            }
                            else
                            {
                                if (concatVal == "" || concatVal == null)
                                {
                                    concatVal = output;
                                }
                                else
                                {
                                    concatVal = concatVal + " , " + output;
                                }

                            }
                        }

                    }
                }

                return concatVal;
            }

            catch (Exception ex)
            {
                string mess = ex.Message;
                throw ex;
            }
        }

        public async Task<IEnumerable<ApprovalTable>> GetApprovalConfigRecordsBLL(string connectionString, GenerateDynamicFormData data)
        {
            try
            {
                IEnumerable<ApprovalTable> list;
#pragma warning disable CS0219 // The variable 'strCmd' is assigned but its value is never used
                string strCmd = "";
#pragma warning restore CS0219 // The variable 'strCmd' is assigned but its value is never used
                using (var db = new SqlConnection(connectionString))
                {
                    await db.OpenAsync();
                    if (data.query == "predefined" || data.query == null)
                    {
                        data.query = @"select * from ((select  awst_document_type, (select f.title from form f where f.formid=am.awst_document_type)as FormName,
 am.awst_workflow_name,awst_stage_description,awst_stage_no,(select awst_stage_description from AW_master where awst_master_id=awbm_next_stage)next_stage,
 cONCAT(REPLACE(STR(awst_stage_no,2),' ', '0'),'--',awbd_button_number)as Stage_BtnNumber,

 a1.awbm_button_text, a1.awbm_button_id,awbd_button_id, 
awbd_selection_criteria,
isnull((SELECT (um.name) + ',' AS [text()] FROM users um
WHERE um.Id in (select s.items from dbo.Split(awbd_group_list,',')s) 
FOR XML PATH ('')),'')as awbd_group_list, awbd_after_click_function_code,
case awbd_after_click_action when 1 then 'Stay' when 2 then 'Exit' when 3 then 'Refresh' when 4 then 
'Upload' when 5 then 'Download' end as awbd_after_click_action,
isnull(awbd_confirmation,0)awbd_confirmation, 
isnull(awbd_confirmation_text,'')awbd_confirmation_text,isnull(awbd_remark,0)awbd_remark,isnull(awbd_remark_text,'')awbd_remark_text,
isnull((select case s.items when 1 then 'TaskList' 
when 2 then 'Email' when 3 then 'Message Box' end+ ',' AS [text()] 
from dbo.Split(awbd_notification_type,',')s FOR XML PATH ('')),'')as awbd_notification_type,
awbd_allow_edit_transaction,
awbd_hide_entry, awbd_allow_pending, awbd_button_number, a2.awbm_button_cid, a2.awst_master_id ,
isnull((SELECT (um.name) + ',' AS [text()] FROM users um
WHERE um.Id in (select s.items from dbo.Split(awbd_notification_grouplist1,',')s) 
FOR XML PATH ('')),'')as awbd_notification_grouplist1,
isnull((SELECT (um.name) + ',' AS [text()] FROM users um
WHERE um.Id in (select s.items from dbo.Split(awbd_cc_group1,',')s) 
FOR XML PATH ('')),'')as awbd_cc_group1,
isnull((select case s.items when 1 then 'TaskList' when 2 then 'Email' when 3 then 'Message Box' end+ ',' AS [text()] 
from dbo.Split(awbd_notification_type1,',')s FOR XML PATH ('')),'')as awbd_notification_type1,
 awbd_notification_message1,

isnull((SELECT (um.name) + ',' AS [text()] FROM users um 
WHERE um.Id in (select s.items from dbo.Split(awbd_notification_grouplist2,',')s)
FOR XML PATH ('')),'')as awbd_notification_grouplist2,
isnull((SELECT (um.name) + ',' AS [text()] FROM users um
WHERE um.Id in (select s.items from dbo.Split(awbd_cc_group2,',')s)
FOR XML PATH ('')),'')as awbd_cc_group2,
 isnull((select case s.items when 1 then 'TaskList' when 2 then 'Email' when 3 then 'Message Box' end+ ',' AS [text()] 
from dbo.Split(awbd_notification_type2,',')s FOR XML PATH ('')),'')as awbd_notification_type2,
 awbd_notification_message2,
isnull((SELECT (um.name) + ',' AS [text()] FROM users um
WHERE um.Id in (select s.items from dbo.Split(awbd_notification_grouplist3,',')s) 
FOR XML PATH ('')),'')as awbd_notification_grouplist3,
isnull((SELECT (um.name) + ',' AS [text()] FROM users um 
WHERE um.Id in (select s.items from dbo.Split(awbd_cc_group3,',')s) 
FOR XML PATH ('')),'')as awbd_cc_group3,
isnull((select case s.items when 1 then 'TaskList' when 2 then 'Email' when 3 then 'Message Box' end+ ',' AS [text()] 
from dbo.Split(awbd_notification_type3,',')s FOR XML PATH ('')),'')as awbd_notification_type3,
 awbd_notification_message3,

isnull((SELECT (um.name) + ',' AS [text()] FROM users um
WHERE um.Id in (select s.items from dbo.Split(awbd_notification_grouplist4,',')s) 
FOR XML PATH ('')),'')as awbd_notification_grouplist4,
isnull((SELECT (um.name) + ',' AS [text()] FROM users um
WHERE um.Id in (select s.items from dbo.Split(awbd_cc_group4,',')s) 
FOR XML PATH ('')),'')as awbd_cc_group4,
isnull((select case s.items when 1 then 'TaskList' when 2 then 'Email' when 3 then 'Message Box' end+ ',' AS [text()] 
from dbo.Split(awbd_notification_type4,',')s FOR XML PATH ('')),'')as awbd_notification_type4,
awbd_notification_message4, case awbd_alow_master when 0 then 'No'when 1  then 'Yes'end as awbd_alow_master
from AW_master am join AW_button_master a1 on am.awst_master_id = a1.awst_master_id  join AW_button_detail a2
on a1.awbm_button_cid = a2.awbm_button_cid  and a2.awst_master_id = a1.awst_master_id)
 UNION
(SELECT awst_document_type, (select f.title from form f where f.formid=am.awst_document_type)as FormName,
am.awst_workflow_name ,awst_stage_description,awst_stage_no,'' as next_stage,
 cONCAT(REPLACE(STR(awst_stage_no,2),' ', '0'),'--','0')as Stage_BtnNumber,'' as awbm_button_text, '' as awbm_button_id,
 '0' as awbd_button_id,'' as awbd_selection_criteria,'' as awbd_group_list,'' as awbd_after_click_function_code,'' as awbd_after_click_action,0 as awbd_confirmation, 
 ''as awbd_confirmation_text,0 as awbd_remark, '' as awbd_remark_text, 
 '' as awbd_notification_type, 0 as awbd_allow_edit_transaction,'' as awbd_hide_entry,0 as awbd_allow_pending,'' as awbd_button_number,
 ''as awbm_button_cid,am.awst_master_id ,'' as awbd_notification_grouplist1,'' as awbd_cc_group1,'' as awbd_notification_type1,
 '' as awbd_notification_message1,''as awbd_notification_grouplist2,'' as awbd_cc_group2,
 '' as awbd_notification_type2,'' as awbd_notification_message2,'' as awbd_notification_grouplist3,'' as awbd_cc_group3,
 '' as awbd_notification_type3,'' as   awbd_notification_message3, '' as awbd_notification_grouplist4, '' as awbd_cc_group4,
 '' as awbd_notification_type4,'' as awbd_notification_message4,'' as awbd_alow_master from 
 AW_master am where lower(awst_stage_description)='completed' or lower(awst_function_code)='completed'
                      
	  ))records order by awst_workflow_name,awst_stage_no";
                        list = (await db.QueryAsync<ApprovalTable>(data.query, commandTimeout: queryTimeoutInSeconds, commandType: CommandType.Text)).AsList();
                    }
                    else
                    {
                        list = (await db.QueryAsync<ApprovalTable>(data.query, commandTimeout: queryTimeoutInSeconds, commandType: CommandType.Text)).AsList();

                    }

                }

                return list;
            }

            catch (Exception ex)
            {
                string mess = ex.Message;
                throw ex;
            }
        }

        public string GetApprovalstatusBLL(string connectionString, string formid, string id)
        {
            try
            {

                string output = null;
                string strCmdText = string.Empty;
                using (var db = new SqlConnection(connectionString))
                {
                    db.OpenAsync();
                    strCmdText = @"select top(1)
case 
when lower(a2.awhd_original_status)='return' then 'Returned'
when lower(a1.awhm_workflow_name)!='completed' then 'Approval in Progress'
when lower(a2.awhd_original_status)='return' and lower(a1.awhm_workflow_name)!='completed' then 'Returned'
when lower(a2.awhd_original_status)='submit' and lower(a1.awhm_workflow_name)='completed'then 'Approved'
when lower(a2.awhd_original_status)='approve' and lower(a1.awhm_workflow_name)='completed' then 'Approved'
when lower(a2.awhd_original_status)='reject' and lower(a1.awhm_workflow_name)='completed' then 'rejected'
when lower(a2.awhd_original_status)='return' and lower(a1.awhm_workflow_name)='completed' then 'Returned'

else '' end as awhd_original_status from AW_history_master a1 join AW_history_detail a2 on a1.awhm_table_id=a2.history_Master_Model_table_id
where a2.app_master_TransactionId=" + id + " and a1.awhm_document_type=" + formid + " order by a1.awhm_table_id desc";
                    var Parameters = new DynamicParameters();
                    Parameters.Add("@tablenm", formid);
                    Parameters.Add("@Id", id);
                    output = db.QueryFirstOrDefault<string>(strCmdText, Parameters);
                    if (output == null || output.Trim() == "")
                    {
                        output = "Not Submitted for approval";

                    }

                }

                return output;
            }

            catch (Exception ex)
            {
                string mess = ex.Message;
                throw ex;
            }
        }

        public async Task<GenerateDynamicFormData> UpdateApprovalstatusBLL(string connectionString, ApprovalHistoryModel ahm)
        {
            try
            {

                GenerateDynamicFormData resultData = new GenerateDynamicFormData();
                string strCmdText = string.Empty;
                using (var db = new SqlConnection(connectionString))
                {
                    await db.OpenAsync();
                    var id = ahm.selectedrows.TrimEnd(',');
                    var Parameters = new DynamicParameters();
                    Parameters.Add("@action", 2);
                    Parameters.Add("@Id", id);
                    Parameters.Add("@formId", ahm.form_id);
                    Parameters.Add("@approvalstatus", ahm.awhd_original_status);

                    resultData = (await db.QueryFirstOrDefaultAsync<GenerateDynamicFormData>("Sp_UpdateApprovalStatus", Parameters, commandTimeout: queryTimeoutInSeconds, commandType: CommandType.StoredProcedure));
                }

                return resultData;
            }

            catch (Exception ex)
            {
                string mess = ex.Message;
                throw ex;
            }
        }
        public async Task<Form_DataTable> UpdatePaypalTransactionBLL(string connectionString, Form_DataTable fdt)
        {
            try
            {

                Form_DataTable resultData = new Form_DataTable();
                string strCmdText = string.Empty;
                using (var db = new SqlConnection(connectionString))
                {
                    await db.OpenAsync();
                    var Parameters = new DynamicParameters();
                    Parameters.Add("@action", 2);
                    Parameters.Add("@Id", fdt.Id);
                    Parameters.Add("@formId", fdt.formId);
                    Parameters.Add("@PaymentStatus", fdt.PaymentStatus);
                    Parameters.Add("@transactionId", fdt.transactionId);
                    resultData = (await db.QueryFirstOrDefaultAsync<Form_DataTable>("[Sp_UpdatePaypalPaymentStatus]", Parameters, commandTimeout: queryTimeoutInSeconds, commandType: CommandType.StoredProcedure));


                }

                return resultData;
            }

            catch (Exception ex)
            {
                string mess = ex.Message;
                throw ex;
            }
        }
        public async Task<IEnumerable<WhatsAppMsg>> GetGroupMembersBLL(string connectionString, WhatsAppMsg data)
        {
            try
            {
                IEnumerable<WhatsAppMsg> list;
                string strCmd = "";
                using (var db = new SqlConnection(connectionString))
                {
                    strCmd = @"select f.formID as formId,f.formDescription,f.title,f.groupID,u.id as userID,(select u1.fullName from users u1 where id=@uid)as sender,isnull(u.phoneNumber,0)phoneNumber,u.name as user_name 
from groups g join form f on f.groupID=g.groupID join user_group ug on ug.groupID=g.groupID
join users u on u.id = ug.userID where formID=@formId and ug.status=1";// and u.id!=@uid";

                    await db.OpenAsync();
                    var Parameters = new DynamicParameters();
                    Parameters.Add("@formId", data.formId);
                    Parameters.Add("@uid", data.userID);
                    list = (await db.QueryAsync<WhatsAppMsg>(strCmd, Parameters, commandTimeout: queryTimeoutInSeconds, commandType: CommandType.Text)).AsList();


                }

                return list;
            }

            catch (Exception ex)
            {
                string mess = ex.Message;
                throw ex;
            }
        }
        public async Task<User_Group> ManageDeletionUserGroupBLL(string connectionString, User_Group data)
        {
            try
            {
                User_Group list;
                using (var db = new SqlConnection(connectionString))
                {

                    await db.OpenAsync();
                    var Parameters = new DynamicParameters();
                    Parameters.Add("@action", data.action);
                    Parameters.Add("@userGroupId", data.userGroupId);
                    Parameters.Add("@userId", data.userId);
                    Parameters.Add("@userRole", data.userRole);
                    Parameters.Add("@groupId", data.groupId);
                    Parameters.Add("@inChat", data.inChat);
                    Parameters.Add("@status", data.status);
                    Parameters.Add("@created_by", data.created_by);
                    Parameters.Add("@updated_by", data.updated_by);


                    list = (await db.QueryFirstAsync<User_Group>("Sp_ManageDeletionUserGroup", Parameters, commandTimeout: queryTimeoutInSeconds, commandType: CommandType.StoredProcedure));




                    
                }

                return list;
            }

            catch (Exception ex)
            {
                string mess = ex.Message;
                throw ex;
            }

        }

        public async Task<User_Group> ImportAllGroupContactBLL(string connectionString, User_Group data)
        {
            try
            {
                User_Group list;
                using (var db = new SqlConnection(connectionString))
                {

                    await db.OpenAsync();
                    var Parameters = new DynamicParameters();
                    Parameters.Add("@loginid", data.userId);


                    list = (await db.QueryFirstAsync<User_Group>("GetNotExistingUserforContact", Parameters, commandTimeout: queryTimeoutInSeconds, commandType: CommandType.StoredProcedure));




                    
                }

                return list;
            }

            catch (Exception ex)
            {
                string mess = ex.Message;
                throw ex;
            }

        }

        public async Task<string> GetNotificationFieldsBLL(string connectionString, WhatsAppMsg data)
        {
            string strCmdText = string.Empty;
            string CmdText = string.Empty;
            string msg = "";
            string outputlist = "";
            string rule = "%List_column2':'Yes',%";
            try
            {
                using (var db = new SqlConnection(connectionString))
                {

                    if (data.action == 1)
                    {
                        await db.OpenAsync();
                        var Parameters = new DynamicParameters();
                        Parameters.Add("@formId", data.formId);
                        Parameters.Add("@rule", rule);
                        CmdText = @"select  [dbo].[NotificationFields](@formid)";
                        outputlist = (db.QueryFirstOrDefault<string>(CmdText, Parameters, commandTimeout: queryTimeoutInSeconds, commandType: CommandType.Text));
                        db.Close();
                    }
                    else if (data.action == 2)
                    {
                        await db.OpenAsync();
                        string CmdTextn = string.Empty;

                        var Parametersn = new DynamicParameters();
                        Parametersn.Add("@formId", data.formId);
                        Parametersn.Add("@fieldname", data.NotificationColumn);
                        CmdTextn = "select replace(fieldLabel,'<br>','')fieldLabel from form_fields where formid=" + data.formId + "and fieldname='" + data.NotificationColumn.Trim() + "'";
                        string label = (db.QueryFirstOrDefault<string>(CmdTextn, Parametersn, commandTimeout: queryTimeoutInSeconds, commandType: CommandType.Text));

                        var Parameters = new DynamicParameters();
                        Parameters.Add("@formId", data.formId);
                        Parameters.Add("@loginuid", data.userID);
                        Parameters.Add("@formrecordid", data.record_id);
                        Parameters.Add("@field_to_include", data.NotificationColumn);
                        string colvalue = (db.QueryFirstOrDefault<string>("[Sp_DetailedMsg]", Parameters, commandTimeout: queryTimeoutInSeconds, commandType: CommandType.StoredProcedure));
                        outputlist = label + ": " + colvalue;
                        db.Close();
                    }
                }



            }
            catch (Exception ex)
            {
                msg = ex.Message;
                throw ex;
            }
            return outputlist;
        }

        public async Task<IEnumerable<FormCalenderReferrenceTable>> ManageFormCalenderReferrenceBLL(string connectionString, FormCalenderReferrenceTable data)
        {
            try
            {
                List<FormCalenderReferrenceTable> list;
                using (var db = new SqlConnection(connectionString))
                {
                    await db.OpenAsync();
                    var Parameters = new DynamicParameters();
                    Parameters.Add("@action", data.action);
                    Parameters.Add("@Id", data.Id);
                    Parameters.Add("@formId", data.formId);
                    Parameters.Add("@formgroupkey", data.formGroupKey);
                    Parameters.Add("@currentFormType", data.currentFormType);
                    Parameters.Add("@referrenceFormId", data.referrenceFormId);
                    Parameters.Add("@referrenceId", data.referrenceId);
                    Parameters.Add("@referrenceFormTable", data.referrenceFormTable);
                    Parameters.Add("@referrenceColumnName", data.referrenceColumnName);
                    Parameters.Add("@resourceFormId", data.resourceFormId);
                    Parameters.Add("@resourceId", data.resourceId);
                    Parameters.Add("@activityFormId", data.activityFormId);
                    Parameters.Add("@activityId", data.activityId);
                    Parameters.Add("@created_by", data.created_by);
                    Parameters.Add("@updated_by", data.updated_by);
                    Parameters.Add("@query", data.query);
                    list = (await db.QueryAsync<FormCalenderReferrenceTable>("Sp_ManageForm_CalenderReferrence", Parameters, commandTimeout: queryTimeoutInSeconds, commandType: CommandType.StoredProcedure)).ToList();
                    
                }
                return list;
            }

            catch (Exception ex)
            {
                string mess = ex.Message;
                throw ex;
            }
        }

        /// <summary>
        /// The SendNotification
        /// </summary>
        /// <param name="DictParam">The DictParam<see cref="Dictionary{string,object}"/></param>
        /// <returns>The <see cref="string"/></returns>
#pragma warning disable CS1998 // This async method lacks 'await' operators and will run synchronously. Consider using the 'await' operator to await non-blocking API calls, or 'await Task.Run(...)' to do CPU-bound work on a background thread.
        public async Task<string> SendNotification(Dictionary<string, object> DictParam)
#pragma warning restore CS1998 // This async method lacks 'await' operators and will run synchronously. Consider using the 'await' operator to await non-blocking API calls, or 'await Task.Run(...)' to do CPU-bound work on a background thread.
        {
            string strMsg = "";
            try
            {
                if (DictParam != null && DictParam.Count() > 0)
                {
                    MailMessage mail = new MailMessage();
                    //System.Net.ServicePointManager.SecurityProtocol = System.Net.SecurityProtocolType.Tls12;
                    mail.From = new MailAddress("info@geligulu.com");
                    //mail.To.Add(DictParam["ToEmail"].ToString());

                    string[] Temailarr = DictParam["ToEmail"].ToString().Split(',');
                    var Tem = DictParam["ToEmail"].ToString().Split(',');
                    foreach (var email in Tem)
                    {
                        if (email == "") continue;
                        mail.To.Add(email);
                    }
                    if (DictParam.ContainsKey("CCGroup"))
                    {
                        var ccemail = DictParam["CCGroup"].ToString().Split(',');
                        foreach (var cemail in ccemail)
                        {
                            if (cemail == "") continue;
                            mail.CC.Add(cemail);
                        }
                    }
                    if (mail.To.Count() == 0)
                    {
#pragma warning disable CS0219 // The variable 'msg' is assigned but its value is never used
                        string msg = "no mail found";
#pragma warning restore CS0219 // The variable 'msg' is assigned but its value is never used
                    }
                    else
                    {
                        mail.Subject = DictParam["Subject"].ToString();
                        mail.Body = DictParam["Body"].ToString();
                        mail.IsBodyHtml = true;
                        if (DictParam.ContainsKey("Attachment"))
                        {
                            System.Net.Mail.Attachment attachment;
                            attachment = new System.Net.Mail.Attachment(DictParam["Attachment"].ToString());
                            mail.Attachments.Add(attachment);
                        }
                        SmtpClient SmtpServer = new SmtpClient();
                        SmtpServer.Host = "mail.geligulu.com";
                        SmtpServer.Port = 587;
                        SmtpServer.UseDefaultCredentials = false;
                        SmtpServer.Credentials = new System.Net.NetworkCredential("info@geligulu.com", "Egoxx456");
                        //SmtpServer.TargetName = "smtp.gmail.com";
                        SmtpServer.EnableSsl = true;
                        SmtpServer.Send(mail);
                        SmtpServer.Dispose();
                        mail.Dispose();
                        strMsg = "Notification Send Successfully!";
                    }
                }
            }
            catch (Exception ex)
            {
                strMsg = ex.Message;
            }
            return strMsg;
        }

        public async Task<IEnumerable<KanbanRemarkHistory>> ManageKanbanRemarkBLL(string connectionString, KanbanRemarkHistory data)
        {
            try
            {
                IEnumerable<KanbanRemarkHistory> listhistory;
                using (var db = new SqlConnection(connectionString))
                {
                   
                    await db.OpenAsync();
                    var Parameters = new DynamicParameters();
                    Parameters.Add("@action", data.action);
                    Parameters.Add("@formId", data.formId);
                    Parameters.Add("Id", data.Id );
                    Parameters.Add("@event_Date", string.IsNullOrEmpty(data.event_Date)?"":data.event_Date);
                    Parameters.Add("@fieldName", data.fieldName);
                    Parameters.Add("@from_status", data.from_status);
                    Parameters.Add("@to_status", data.to_status);
                    Parameters.Add("@description", data.description);
                    Parameters.Add("@created_by", data.created_by);
                    Parameters.Add("@userId", data.created_by.ToString());
                    Parameters.Add("@remarks", data.remarks);
                    Parameters.Add("@updated_by", data.updated_by);
                    listhistory = (await db.QueryAsync<KanbanRemarkHistory>("Sp_ManageKanbanHistory", Parameters, commandTimeout: queryTimeoutInSeconds, commandType: CommandType.StoredProcedure)).AsList();

                }

                return listhistory;
            }

            catch (Exception ex)
            {
                string mess = ex.Message;
                throw ex;
            }
        }
     
        public async Task<IEnumerable<OneToManyFormReferrenceDTO>> ManageOnetoManyFormReferrenceBLL(string connectionString, OneToManyFormReferrenceDTO data)
        {
            try
            {
                List<OneToManyFormReferrenceDTO> list;
                using (var db = new SqlConnection(connectionString))
                {
                    await db.OpenAsync();
                    var Parameters = new DynamicParameters();
                    Parameters.Add("@action", data.action);
                    Parameters.Add("@Id", data.Id);
                    Parameters.Add("@MasterformId", data.MasterformId);
                    Parameters.Add("@formgroupkey", data.formGroupKey);
                    Parameters.Add("@reference_formId", data.reference_formId);
                    Parameters.Add("@reference_form_recId", data.reference_form_recId);
                    Parameters.Add("@referenceform_column", data.referenceform_column);
                    Parameters.Add("@referrenceFormTable", data.referrenceFormTable);
                    Parameters.Add("@created_by", data.created_by);
                    Parameters.Add("@updated_by", data.updated_by);
                    Parameters.Add("@query", data.query);
                    list = (await db.QueryAsync<OneToManyFormReferrenceDTO>("Sp_ManageOneToManyFormReferrence", Parameters, commandTimeout: queryTimeoutInSeconds, commandType: CommandType.StoredProcedure)).ToList();

                }
                return list;
            }

            catch (Exception ex)
            {
                string mess = ex.Message;
                throw ex;
            }
        }


        #region 
        public async Task<GenerateInvoiceDTOParam> GeneratingInvoiceBLL(string connectionString, GenerateInvoiceDTOParam data)
        {
            try
            {
                GenerateInvoiceDTOParam result;
                int action = data.action;
                using (var db = new SqlConnection(connectionString))
                {
                    await db.OpenAsync();
                    var Parameters = new DynamicParameters();                 
                    Parameters.Add("@query", data.query);
                    if (data.action == 1)
                    {
                        result = new GenerateInvoiceDTOParam();
                        if (data.query != null)
                        {
                          
                            Parameters.Add("@action", data.action);
                            result = (await db.QueryAsync<GenerateInvoiceDTOParam>("generateFormDataRecordByDynamicQuery", Parameters, commandTimeout: queryTimeoutInSeconds, commandType: CommandType.StoredProcedure)).FirstOrDefault();
                        }
                        result.res = 1;
                    }
                    else
                    {
                       
                        data.action = 1;
                        Parameters.Add("@action", data.action);
                        result = data;
                        //var resultTemp = (await db.QueryAsync<GenerateInvoiceDTO>("generateFormDataRecordByDynamicQuery", Parameters, commandTimeout: queryTimeoutInSeconds, commandType: CommandType.StoredProcedure)).ToList();
                        using (var multi = await db.QueryMultipleAsync("generateFormDataRecordByDynamicQuery", Parameters, commandTimeout: queryTimeoutInSeconds, commandType: CommandType.StoredProcedure))
                        {
                            var temp = await multi.ReadAsync<GenerateInvoiceDTO>();                        
                            result.listOfRecords =temp.ToList();
                            //var temp1 = await multi.ReadAsync();
                            if (action == 5)
                            {                              
                                GenerateDynamicFormData newDatParam = new GenerateDynamicFormData();
                                newDatParam.action = 15;
                                newDatParam.Query = data.Message;
                                var FormDataListDynamic = await GenerateDynamicFormDataGetDetailsBLL(connectionString, newDatParam); 
                                result.FormDataListDynamic = FormDataListDynamic.ToList();
                                data.query = "";
                                data.Message = "";
                            }

                        }
                      
                        result.res = 1;
                    }
                }
               // result.query = "";
                return result;
            }

            catch (Exception ex)
            {
                string mess = ex.Message;
                throw ex;
            }
        }


        #endregion

        #region Subscription BLL
        public async Task<IEnumerable<SubscriptionModelForTopicDTO>> ManageSubscriptionModelForTopicBLL(string connectionString, SubscriptionModelForTopicDTO data)
        {
            try
            {
                List<SubscriptionModelForTopicDTO> list;
                using (var db = new SqlConnection(connectionString))
                {
                    await db.OpenAsync();
                    var Parameters = new DynamicParameters();
                    Parameters.Add("@action", data.action);
                    Parameters.Add("@Id", data.Id);
                    Parameters.Add("@MaxNoRecords", data.MaxNoRecords);
                    Parameters.Add("@BonusRecords", data.BonusRecords);
                    Parameters.Add("@TotalAmountPaid", data.TotalAmountPaid);
                    Parameters.Add("@LastPaidDate", data.LastPaidDate);
                    Parameters.Add("@ExpiryDate", data.ExpiryDate);
                    Parameters.Add("@CompanyCode", data.CompanyCode);
                    Parameters.Add("@PaidPlan", data.PaidPlan);
                    Parameters.Add("@MaxSizeOfAttachment", data.MaxSizeOfAttachment);
                    Parameters.Add("@RecurringCheck", data.RecurringCheck);
                    Parameters.Add("@RecurringAmount", data.RecurringAmount);
                    Parameters.Add("@RecurringNumberOfRecords", data.RecurringNumberOfRecords);
                    Parameters.Add("@NextPaymentDate", data.NextPaymentDate);
                    Parameters.Add("@LastPaymentDate", data.LastPaymentDate);

                    Parameters.Add("@SubscriptionId", data.SubscriptionId);
                    Parameters.Add("@RoleId", data.RoleId);
                    Parameters.Add("@TopicId", data.TopicId);
                    Parameters.Add("@formId", 0);

                    Parameters.Add("@created_by", data.created_by);
                    Parameters.Add("@updated_by", data.updated_by);
                    Parameters.Add("@query", data.query);
                    Parameters.Add("@RetentionExpiryDate", data.RetentionExpiryDate);
                    list = (await db.QueryAsync<SubscriptionModelForTopicDTO>("Sp_ManageSubscriptionModelForTopic", Parameters, commandTimeout: queryTimeoutInSeconds, commandType: CommandType.StoredProcedure)).ToList();

                    if (data.action == 1)
                    {
                        SubscriptionModelHistoryDTO history = new SubscriptionModelHistoryDTO();
                        history.action = 1;
                        history.TopicId = data.TopicId;
                        history.PaidDate = DateTime.Now;
                        history.NumberOfRecordsAdded = data.total_records;
                        history.SubscriptionId = data.SubscriptionId;
                        history.created_by = data.created_by;
                        history.PaymentMethod = "Default Plan";
                        history.ack = "success";
                        history.profileStatus = "Monthly";
                        var add_history = await ManageSubscriptionModelHistoryBLL(connectionString, history);
                    }

                }
                return list;
            }

            catch (Exception ex)
            {
                string mess = ex.Message;
                throw ex;
            }
        }
        public async Task<IEnumerable<SubscriptionModelDetailsDTO>> ManageSubscriptionModelDetailsBLL(string connectionString, SubscriptionModelDetailsDTO data)
        {
            try
            {
                List<SubscriptionModelDetailsDTO> list;
                using (var db = new SqlConnection(connectionString))
                {
                    await db.OpenAsync();
                    var Parameters = new DynamicParameters();
                    Parameters.Add("@action", data.action);
                    Parameters.Add("@Id", data.Id);
                    Parameters.Add("@SubscriptionTitle", data.SubscriptionTitle);
                    Parameters.Add("@NoOfRecords", data.NoOfRecords);
                    Parameters.Add("@PerMonthPrice", data.PerMonthPrice);
                    Parameters.Add("@PerYearPrice", data.PerYearPrice);
                    Parameters.Add("@RetentionCount", data.RetentionCount);
                    Parameters.Add("@UserId", data.UserId);                
                    Parameters.Add("@created_by", data.created_by);
                    Parameters.Add("@updated_by", data.updated_by);
                    Parameters.Add("@IsDefault", data.IsDefault);
                    Parameters.Add("@query", data.query);
                    Parameters.Add("@NoOfRecordsPerYear", data.NoOfRecordsPerYear);
                    Parameters.Add("@RetentionType", data.RetentionType);

                    list = (await db.QueryAsync<SubscriptionModelDetailsDTO>("Sp_ManageSubscriptionModelDetails", Parameters, commandTimeout: queryTimeoutInSeconds, commandType: CommandType.StoredProcedure)).ToList();

                }
                return list;
            }

            catch (Exception ex)
            {
                string mess = ex.Message;
                throw ex;
            }
        }
        public async Task<IEnumerable<SubscriptionModelHistoryDTO>> ManageSubscriptionModelHistoryBLL(string connectionString, SubscriptionModelHistoryDTO data)
        {
            try
            {
                List<SubscriptionModelHistoryDTO> list;
                using (var db = new SqlConnection(connectionString))
                {
                    await db.OpenAsync();
                    var Parameters = new DynamicParameters();
                    Parameters.Add("@action", data.action);
                    Parameters.Add("@Id", data.Id);
                    Parameters.Add("@CompanyCode", data.CompanyCode);
                    Parameters.Add("@TopicId", data.TopicId);
                    Parameters.Add("@PaidAmount", data.PaidAmount);
                    Parameters.Add("@PaidDate", data.PaidDate);
                    Parameters.Add("@NumberOfRecordsAdded", data.NumberOfRecordsAdded);
                    Parameters.Add("@PaymentMethod", data.PaymentMethod);
                    Parameters.Add("@PayeeId", data.PayeeUserId);
                    Parameters.Add("@UserId", data.PayeeUserId);
                    Parameters.Add("@SubscriptionId", data.SubscriptionId);

                    Parameters.Add("@token", data.token);
                    Parameters.Add("@amount", data.amount);
                    Parameters.Add("@ack", data.ack);
                    Parameters.Add("@correlationId", data.correlationId);
                    Parameters.Add("@profileId", data.profileId);
                    Parameters.Add("@profileStatus", data.profileStatus);
                    Parameters.Add("@nextBillingDate", data.nextBillingDate);
                    Parameters.Add("@otherInformation", data.otherInformation);

                    Parameters.Add("@created_by", data.created_by);
                    Parameters.Add("@updated_by", data.updated_by);
                    Parameters.Add("@query", data.query);
                    list = (await db.QueryAsync<SubscriptionModelHistoryDTO>("Sp_ManageSubscriptionModelHistory", Parameters, commandTimeout: queryTimeoutInSeconds, commandType: CommandType.StoredProcedure)).ToList();

                }
                return list;
            }

            catch (Exception ex)
            {
                string mess = ex.Message;
                throw ex;
            }
        }
        #endregion


        public async Task<form_configurationDTO> ManageFormConfigurationBLL(string connectionString, form_configurationDTO data)
        {
            try
            {
                form_configurationDTO list;
                using (var db = new SqlConnection(connectionString))
                {
                    await db.OpenAsync();
                    var Parameters = new DynamicParameters();
                    Parameters.Add("@action", data.action);
                    Parameters.Add("@Id", data.Id);
                    Parameters.Add("@userID", data.userID);
                    Parameters.Add("@formID", data.formID);
                    Parameters.Add("@configName", data.configName);
                    Parameters.Add("@configSettings", data.configSettings);        

                    list = (await db.QueryAsync<form_configurationDTO>("Sp_ManageForm_Configuration", Parameters, commandTimeout: queryTimeoutInSeconds, commandType: CommandType.StoredProcedure)).FirstOrDefault();

                }
                return list;
            }

            catch (Exception ex)
            {
                string mess = ex.Message;
                throw ex;
            }
        }


    }
}
