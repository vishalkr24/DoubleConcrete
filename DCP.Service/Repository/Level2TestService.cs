using FormGeneratorDTOs.DTOs;
using DCP.DTO.AuthViewModel;
using DCP.DTO.Common;
using DCP.DTO.EmotionTrack;
using DCP.Service.IRepository;
using DCP.Utility.Common;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Headers;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace DCP.Service.Repository
{
    public class Level2TestService : ILevel2TestService
    {
        private readonly ISqlFunction sqlFunction;
        private readonly IFormAPIRepository formAPIRepository;
        private readonly IUserIdentity userIdentity;

        public Level2TestService(ISqlFunction sqlFunction, IFormAPIRepository formAPIRepository,IUserIdentity userIdentity)
        {
            this.sqlFunction = sqlFunction;
            this.formAPIRepository = formAPIRepository;
            this.userIdentity = userIdentity;
        }

        public async Task<AddUpdateDelete> GetTest()
        {
            try
            {
                string sqlString = "select [Id],[formGroupKey],[DE_TEST_NAME],[DE_TEST_IMAGE],[created_at],[updated_at],[created_by],[updated_by] from DEEP_EMOTION_TEST_1946";
                var result = await sqlFunction.ExecuteSqlQuery(sqlString);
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
                return new AddUpdateDelete() { Status = false, Message = AppMessage.SomeInternalError };
            }
        }

        public async Task<AddUpdateDelete> GetTestQuesAnswer(int testid)
        {
            try
            {
                string sqlString = $@"select a.[Id] test_id,b.Id ques_id,c.Id ans_id,DE_TEST_ID,[DETQ_ID],a.[formGroupKey],[DE_TEST_NAME],[DE_TEST_IMAGE],
                                    [DETQ_TITLE],[DETQ_ANS],[DETQ_ANS_MARKS] 
                                    from[dbo].[DEEP_EMOTION_TEST_1946] a 
                                    join[dbo].[DEEP_EMO_TEST_QUERY_1947] b on a.Id = b.[DE_TEST_ID] 
                                    join[dbo].[DEEP_EMO_TEST_ANS_1948] c on c.[DETQ_ID] = b.Id
                                    where a.Id={testid} order by[DE_TEST_NAME] asc";
                var result = await sqlFunction.ExecuteSqlQuery(sqlString);

                var group_result = result.GroupBy(x => new { test_id = Convert.ToInt32(x["test_id"]) }).Select(x => new
                {
                    DE_TEST_NAME = x.FirstOrDefault()["DE_TEST_NAME"],
                    DE_TEST_IMAGE = x.FirstOrDefault()["DE_TEST_IMAGE"],
                    DE_TEST_ID = x.Key.test_id,
                    QUES_LIST = x.GroupBy(y => new { quesid = Convert.ToInt32(y["ques_id"]) }).Select(y => new
                    {
                        DETQ_TITLE = y.FirstOrDefault()["DETQ_TITLE"],
                        DETQ_ID = y.Key.quesid,
                        ANSWER_LIST = y.Select(z => new
                        {
                            DETQ_ANS_ID = Convert.ToInt32(z["ans_id"]),
                            DETQ_ANS = z["DETQ_ANS"],
                            DETQ_ANS_MARKS = z["DETQ_ANS_MARKS"]
                        }).Distinct().ToList(),
                        ANSWER_LIST_COUNT = y.Distinct().Count()
                    }).ToList(),
                    QUES_LIST_COUNT = x.GroupBy(y => new { quesid = Convert.ToInt32(y["ques_id"]) }).Count()
                }).FirstOrDefault();

                if (result.Count() > 0)
                {
                    return new AddUpdateDelete() { Status = true, Message = AppMessage.Success, Data = group_result };
                }
                else
                {
                    return new AddUpdateDelete() { Status = false, Message = AppMessage.NotFound };
                }
            }
            catch (Exception ex)
            {
                return new AddUpdateDelete() { Status = false, Message = AppMessage.SomeInternalError };
            }
        }


        public async Task<AddUpdateDelete> SubmitLevel2Test(UserLevel2TestRequestViewModel model)
        {
            try
            {
                if (model.SUBMIT_TEST_LIST != null && model.SUBMIT_TEST_LIST.Count() > 0)
                {
                    string sqlString = $@"select * from DEEP_EMOTION_TEST_1946 where Id={model.TEST_ID}";

                    var result = await sqlFunction.ExecuteSqlQuery(sqlString);
                    if (!(result.Count > 0))
                    {
                        return new AddUpdateDelete() { Status = false, Message = "No Level2 test Found" };
                    }

                    var test_details=result.FirstOrDefault();

                    //sqlString = $@"select * from USER_DAILY_EMOTION_TRACKER_1941 where Id={model.TRACK_ID}";

                    //result = await sqlFunction.ExecuteSqlQuery(sqlString);
                    //if (!(result.Count > 0))
                    //{
                    //    return new AddUpdateDelete() { Status = false, Message = "No User daily track found" };
                    //}
                    IDictionary<string, object> modelDic = new Dictionary<string, object>();
                    Form_DataTable data = new Form_DataTable();

                    modelDic.Add("TRACK_DATE", model.TRACK_DATE.ToString("yyyy-MM-dd"));
                    modelDic.Add("USER_ID", userIdentity.UserName);
                    modelDic.Add("TEST_ID", model.TEST_ID);
                    data.action = (int)FormAction.Save;
                    data.formId = (int)FormSetting.LEVEL2_TEST_LOG_FORM;
                    data.formfieldDataListTemp = CustomMethods.ConvertDicToNameValuePair(modelDic);
                    data.formGroupKey = Guid.NewGuid().ToString();
                    var formResult = (await formAPIRepository.GeneratedFormData(data)).Data;
                    if (formResult.res != 1) {
                        return new AddUpdateDelete() {Status=false,Message=formResult.Message }; 
                    }
                    int logid = formResult.Id;
                    foreach (var item in model.SUBMIT_TEST_LIST)
                    {
                        modelDic = new Dictionary<string, object>();
                        modelDic.Add("TRACK_DATE", model.TRACK_DATE.ToString("yyyy-MM-dd"));
                        modelDic.Add("USER_ID", userIdentity.UserName);
                        modelDic.Add("DE_TEST_ID", model.TEST_ID);
                        modelDic.Add("DETQ_ID", item.DETQ_ID);
                        modelDic.Add("DETQ_ANS_ID", item.DETQ_ANS_ID);
                        modelDic.Add("LEVEL2_LOG_ID", logid);

                        data = new Form_DataTable();
                        data.action = (int)FormAction.Save;
                        data.formId = (int)FormSetting.USER_LEVEL2_TEST_FORM;
                        data.formfieldDataListTemp = CustomMethods.ConvertDicToNameValuePair(modelDic);
                        data.formGroupKey = Guid.NewGuid().ToString();
                        formResult = (await formAPIRepository.GeneratedFormData(data)).Data;
                    }
                    return new AddUpdateDelete() { Status=true,Message=AppMessage.Success,Data = new { LEVEL2_LOG_ID= logid} };

                }
                else
                {
                    return new AddUpdateDelete() { Status = false, Message = AppMessage.InvaidRequest };

                }
            }
            catch (Exception ex)
            {
                return new AddUpdateDelete() { Status = false, Message = AppMessage.SomeInternalError };
            }

        }
        public async Task<AddUpdateDelete> GetLevel2Result(int logid,string userName=null) {
            userName = string.IsNullOrEmpty(userName) ? userIdentity.UserName : userName;
            string sqlString = $@"select *from LEVEL2_TEST_LOG_1958 where Id={logid}";

            var result = await sqlFunction.ExecuteSqlQuery(sqlString);

            if (result.Count ==0) {
                return new AddUpdateDelete() { Status=false,Message="No result found"};
            }
            var logdata = result.FirstOrDefault();
            
            int testid = Convert.ToInt32(logdata["TEST_ID"]);

            sqlString = $@"select * from DEEP_EMOTION_TEST_1946 where Id={testid}";

            result = await sqlFunction.ExecuteSqlQuery(sqlString);
            if (!(result.Count > 0))
            {
                return new AddUpdateDelete() { Status = false, Message = "No Level2 test Found" };
            }

            var test_details = result.FirstOrDefault();


            DateTime trackdate = Convert.ToDateTime(logdata["TRACK_DATE"]);

            sqlString = $@"select a.[Id] test_id,b.Id ques_id,c.Id ans_id,DE_TEST_ID,[DETQ_ID],a.[formGroupKey],[DE_TEST_NAME],[DE_TEST_IMAGE],
                            [DETQ_TITLE],[DETQ_ANS],[DETQ_ANS_MARKS],(select MAX([DETQ_ANS_MARKS]) from [DEEP_EMO_TEST_ANS_1948] where [DETQ_ID]=b.Id) MAX_QUES_MARKS
                            from[dbo].[DEEP_EMOTION_TEST_1946] a 
                            join[dbo].[DEEP_EMO_TEST_QUERY_1947] b on a.Id = b.[DE_TEST_ID] 
                            join[dbo].[DEEP_EMO_TEST_ANS_1948] c on c.[DETQ_ID] = b.Id
                            where a.Id={testid} order by[DE_TEST_NAME] asc";


            result = await sqlFunction.ExecuteSqlQuery(sqlString);

            var question_details = result.Select(x => new
            {
                DETQ_ID = x["ques_id"],
                TEST_ID = x["test_id"],
                DETQ_ANS_ID = Convert.ToInt32(x["ans_id"]),
                DETQ_ANS_MARKS = Convert.ToInt32(x["DETQ_ANS_MARKS"]),
                MAX_QUES_MARKS = Convert.ToInt32(x["MAX_QUES_MARKS"])
            }).Distinct().ToList();

            sqlString = $@"select *from USER_LEVEL2_TEST_1949 where USER_ID=N'{userName}' and left(TRACK_DATE,10)='{trackdate.ToString("yyyy-MM-dd")}' and DE_TEST_ID='{testid}' and LEVEL2_LOG_ID='{logid}'";

            result = await sqlFunction.ExecuteSqlQuery(sqlString);

            var user_level2test_details = result.Select(x => new
            {
                DETQ_ID = x["DETQ_ID"],
                DE_TEST_ID = x["DE_TEST_ID"],
                DETQ_ANS_ID = Convert.ToInt32(x["DETQ_ANS_ID"])
            }).Distinct().ToList();
            var user_level2_result = (from level2_test in user_level2test_details
                                      join ques in question_details on level2_test.DETQ_ANS_ID equals ques.DETQ_ANS_ID
                                      select new
                                      {
                                          DETQ_ID = level2_test.DETQ_ID,
                                          DETQ_ANS_ID = level2_test.DETQ_ANS_ID,
                                          DETQ_ANS_MARKS = ques.DETQ_ANS_MARKS,
                                          MAX_QUES_MARKS = ques.MAX_QUES_MARKS
                                      }).Distinct().ToList();

            int TOTAL_MARKS = user_level2_result.Sum(x => x.MAX_QUES_MARKS);
            int TOTAL_OBTAINED = user_level2_result.Sum(x => x.DETQ_ANS_MARKS);

            var result_Title = await GetResultTitle(testid, TOTAL_OBTAINED);

            return new AddUpdateDelete() { Status=true,Message=AppMessage.Success,Data=new { TOTAL_MARKS , TOTAL_OBTAINED,TEST_DATA= test_details,RESULT_TITLE= result_Title.Item1,RESULT_TEXT=result_Title.Item2 } };
        }



        public async Task<AddUpdateDelete> GetLevel2TestLog(string date,string userName=null)
        {
            userName = string.IsNullOrEmpty(userName) ? userIdentity.UserName : userName;

            string sqlString = $@"select distinct test_log.* from LEVEL2_TEST_LOG_1958 test_log
                                  join DEEP_EMOTION_TEST_1946 test on test_log.TEST_ID=test.Id
                                  where left(TRACK_DATE,10)='{date}' and USER_ID=N'{userName}'";

            var result = await sqlFunction.ExecuteSqlQuery(sqlString);

            if (result.Count == 0)
            {
                return new AddUpdateDelete() { Status = false, Message = "No result found" };
            }
            var logDataList = result;
            List<IDictionary<string, object>> responseData = new List<IDictionary<string, object>>();

            foreach (var item in logDataList) {

                IDictionary<string,object> log_result_data= new Dictionary<string,object>();
                var logdata = item;

                int testid = Convert.ToInt32(logdata["TEST_ID"]);

                sqlString = $@"select * from DEEP_EMOTION_TEST_1946 where Id={testid}";

                result = await sqlFunction.ExecuteSqlQuery(sqlString);
                if (!(result.Count > 0))
                {
                    continue;
                }
                int logid = Convert.ToInt32(logdata["Id"]);
                var test_details = result.FirstOrDefault();
                log_result_data.Add("TEST_ID", testid);
                log_result_data.Add("TEST_NAME", test_details["DE_TEST_NAME"]?.ToString());
                log_result_data.Add("TEST_IMAGE", test_details["DE_TEST_IMAGE"]?.ToString());
                log_result_data.Add("LOG_ID", logid);
                log_result_data.Add("TRACK_DATE", logdata["TRACK_DATE"].ToString());
                


                DateTime trackdate = Convert.ToDateTime(logdata["TRACK_DATE"]);

                sqlString = $@"select a.[Id] test_id,b.Id ques_id,c.Id ans_id,DE_TEST_ID,[DETQ_ID],a.[formGroupKey],[DE_TEST_NAME],[DE_TEST_IMAGE],
                            [DETQ_TITLE],[DETQ_ANS],[DETQ_ANS_MARKS],(select MAX([DETQ_ANS_MARKS]) from [DEEP_EMO_TEST_ANS_1948] where [DETQ_ID]=b.Id) MAX_QUES_MARKS
                            from[dbo].[DEEP_EMOTION_TEST_1946] a 
                            join[dbo].[DEEP_EMO_TEST_QUERY_1947] b on a.Id = b.[DE_TEST_ID] 
                            join[dbo].[DEEP_EMO_TEST_ANS_1948] c on c.[DETQ_ID] = b.Id
                            where a.Id={testid} order by[DE_TEST_NAME] asc";


                result = await sqlFunction.ExecuteSqlQuery(sqlString);

                var question_details = result.Select(x => new
                {
                    DETQ_ID = x["ques_id"],
                    TEST_ID = x["test_id"],
                    DETQ_ANS_ID = Convert.ToInt32(x["ans_id"]),
                    DETQ_ANS_MARKS = Convert.ToInt32(x["DETQ_ANS_MARKS"]),
                    MAX_QUES_MARKS = Convert.ToInt32(x["MAX_QUES_MARKS"])
                }).Distinct().ToList();

                sqlString = $@"select *from USER_LEVEL2_TEST_1949 where USER_ID=N'{userName}' and left(TRACK_DATE,10)='{trackdate.ToString("yyyy-MM-dd")}' and DE_TEST_ID='{testid}' and LEVEL2_LOG_ID='{logid}'";

                result = await sqlFunction.ExecuteSqlQuery(sqlString);

                var user_level2test_details = result.Select(x => new
                {
                    DETQ_ID = x["DETQ_ID"],
                    DE_TEST_ID = x["DE_TEST_ID"],
                    DETQ_ANS_ID = Convert.ToInt32(x["DETQ_ANS_ID"])
                }).Distinct().ToList();
                var user_level2_result = (from level2_test in user_level2test_details
                                          join ques in question_details on level2_test.DETQ_ANS_ID equals ques.DETQ_ANS_ID
                                          select new
                                          {
                                              DETQ_ID = level2_test.DETQ_ID,
                                              DETQ_ANS_ID = level2_test.DETQ_ANS_ID,
                                              DETQ_ANS_MARKS = ques.DETQ_ANS_MARKS,
                                              MAX_QUES_MARKS = ques.MAX_QUES_MARKS
                                          }).Distinct().ToList();

                int TOTAL_MARKS = user_level2_result.Sum(x => x.MAX_QUES_MARKS);
                int TOTAL_OBTAINED = user_level2_result.Sum(x => x.DETQ_ANS_MARKS);

                var result_Title = await GetResultTitle(testid, TOTAL_OBTAINED);

                log_result_data.Add("TOTAL_MARKS", TOTAL_MARKS);
                log_result_data.Add("TOTAL_OBTAINED", TOTAL_OBTAINED);
                log_result_data.Add("RESULT_TITLE", result_Title.Item1);
                log_result_data.Add("RESULT_TEXT", result_Title.Item2);
                responseData.Add(log_result_data);
            }
            return new AddUpdateDelete() { Status = true, Message = AppMessage.Success, Data = responseData };
        }


        private async Task<Tuple<string, string>> GetResultTitle(int testid, int score)
        {

            string sqlString = $@"select Id,SCORE_RANGE,RESULT_TITLE,RESULT_TEXT,TEST_ID from LEVEL2_RESULT_LOGIC_1963 where TEST_ID='{testid}'";

            string resultTitle = "";
            string resultText = "";
            var result = await sqlFunction.ExecuteSqlQuery(sqlString);

            if (result.Count > 0)
            {

                var scoreRange = result.Select(x => new {
                    SCORE_RANGE = x["SCORE_RANGE"]?.ToString(),
                    Id = Convert.ToInt32(x["Id"]),
                    RESULT_TITLE = x["RESULT_TITLE"]?.ToString(),
                    RESULT_TEXT = x["RESULT_TEXT"]?.ToString()
                }).Where(x => !string.IsNullOrEmpty(x.SCORE_RANGE)).ToList();
                foreach (var item in scoreRange)
                {

                    if (item.SCORE_RANGE.Contains("-") && item.SCORE_RANGE.Split('-').Length == 2)
                    {
                        var split_range = item.SCORE_RANGE.Split('-').Select(x => x.Trim()).ToList();
                        string min_range = split_range[0];
                        string max_range = split_range[1];
                        int min, max;

                        if (int.TryParse(min_range, out min) && int.TryParse(max_range, out max))
                        {

                            if (score >= min && score <=max)
                            {
                                resultTitle = item.RESULT_TITLE;
                                resultText = item.RESULT_TEXT;
                            }
                        }
                    }
                    else
                    {
                        var score_range = Regex.Replace(item.SCORE_RANGE, @"[^\d]", "").Trim();
                        int max;
                        if (int.TryParse(score_range, out max))
                        {
                            if (item.SCORE_RANGE.ToLower().Contains("over")) {
                                if (score > max)
                                {
                                    resultTitle = item.RESULT_TITLE;
                                    resultText = item.RESULT_TEXT;
                                }
                            }
                            else
                            {
                                if (score == max)
                                {
                                    resultTitle = item.RESULT_TITLE;
                                    resultText = item.RESULT_TEXT;
                                }
                            }
                            
                        }
                    }
                }
            }

            return Tuple.Create(resultTitle, resultText);
        }
    }
}
