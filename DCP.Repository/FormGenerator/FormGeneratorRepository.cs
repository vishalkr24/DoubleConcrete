using FormGeneratorBLL;
using FormGeneratorDTOs.DTOs;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using RestSharp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DCP.Repository.FormGenerator
{
    public class FormGeneratorRepository
    {

        int queryTimeoutInSeconds = 240;

        IConfiguration Config;
        private readonly RestClient restClient;
        private readonly IDynamicCtrl dynamicCtrl;        
        private readonly IConfiguration configuration;
        FormBLL formBLL = new FormBLL();
        public FormGeneratorRepository(  IDynamicCtrl dynamicCtrl, IConfiguration configuration)
        {
            
            
            this.dynamicCtrl = dynamicCtrl;           
            this.configuration = configuration;
        }


        public async Task<IEnumerable<FormTable>> ManageForm(FormTable form)
        {
            var response = await restClient.PostList(form, "/api/FormAPI2/ManageForm");
            return response;
        }
        public async Task<IEnumerable<object>> ManageFormRoles(Form_Roles form)
        {
            var response = await restClient.PostAny(form, "/api/FormAPI2/ManageFormRoles");
            return response;
        }

        
       

        public string getQueryForFilter(string formulaString, Dictionary<string, object> tempFilter, IEnumerable<Form_FieldsTable> formfields, TopicFormDetailsDTO topicFormDetails)
        {

            if (tempFilter.Where(x => x.Key == "referenceFormId").FirstOrDefault().Value != null && tempFilter.Where(x => x.Key == "referenceFormFields").FirstOrDefault().Value != null)
            {

                var referenceFormId = tempFilter.Where(x => x.Key == "referenceFormId").FirstOrDefault().Value;
                var currentFormFields = tempFilter.Where(x => x.Key == "field").FirstOrDefault().Value;

                var referenceFormFields = tempFilter.Where(x => x.Key == "referenceFormFields").FirstOrDefault().Value;
                if (formfields.Where(x => x.fieldName == currentFormFields.ToString()).FirstOrDefault().fieldName != null)
                {
                    var indexData = formfields.Where(x => x.fieldName == currentFormFields.ToString());
                    formfields = formfields.Except(indexData).ToList();
                }

                var referenceFunctionType = tempFilter.Where(x => x.Key == "referenceFunctionType").FirstOrDefault().Value;
                var filterTypeClouse = tempFilter.Where(x => x.Key == "filterTypeClouse").FirstOrDefault().Value;
                if (referenceFormFields != null)
                {

                    if (referenceFunctionType != null)
                    {
                        if (((Newtonsoft.Json.Linq.JContainer)referenceFormFields).Count() > 0)
                        {
                            if (referenceFunctionType.ToString().ToLower() == "sum")
                            {
                                formulaString += "sum(CONVERT(int,isnull(" + referenceFormFields + ",0)))+";
                            }
                            else if (referenceFunctionType.ToString().ToLower() == "min")
                            {
                                formulaString += "min(CONVERT(int,isnull(" + referenceFormFields + ",0)))+";
                            }
                            else if (referenceFunctionType.ToString().ToLower() == "max")
                            {
                                formulaString += "max(CONVERT(int,isnull(" + referenceFormFields + ",0)))+";
                            }
                            else if (referenceFunctionType.ToString().ToLower() == "avg")
                            {
                                formulaString += "avg(CONVERT(int,isnull(" + referenceFormFields + ",0)))+";
                            }
                            else if (referenceFunctionType.ToString().ToLower() == "count")
                            {
                                formulaString += "count(isnull(" + referenceFormFields + ",0))+";
                            }
                        }
                        formulaString = formulaString.Substring(0, formulaString.Length - 1);
                        formulaString = formulaString + "  from " + topicFormDetails.FormTableName + " ) '" + currentFormFields + "'";
                    }
                    /*Where clouse of filterTypeClouse*/
                    var whereClousefilterTypeClouse = "";
                    var wherefilterType = "";
                    if (filterTypeClouse != null)
                    {

                        foreach (var fType in (JToken)filterTypeClouse)
                        {
                            var exists = fType.Children<JProperty>().ToList();
                            var fieldName = (exists.FirstOrDefault(x => x.Name == "fieldName") != null ? exists.FirstOrDefault(x => x.Name == "fieldName").Value.ToString().Trim() : "");
                            var filterType = (exists.FirstOrDefault(x => x.Name == "filterType") != null ? exists.FirstOrDefault(x => x.Name == "filterType").Value.ToString().Trim() : "");
                            var filterValue = (exists.FirstOrDefault(x => x.Name == "filterValue") != null ? exists.FirstOrDefault(x => x.Name == "filterValue").Value.ToString().Trim() : "");
                            if (fieldName != "" && filterType != "before_today" && filterType != "after_today" && filterType != "between_today_and_date" && filterType != "between_date_and_today")
                            {
                                if (filterType != "like")
                                    whereClousefilterTypeClouse += fieldName + " " + filterType + " '" + filterValue + "' ";
                                else

                                    whereClousefilterTypeClouse += fieldName + " " + filterType + "  \'%" + filterValue + "%\' ";
                            }
                            else
                            {
                                if (filterType == "before_today")
                                {
                                    whereClousefilterTypeClouse += fieldName + " < '" + DateTime.Now.ToString("yyyy-MM-dd") + "' ";

                                }
                                else if (filterType == "after_today")
                                {
                                    whereClousefilterTypeClouse += fieldName + " > '" + DateTime.Now.ToString("yyyy-MM-dd") + "' ";

                                }
                                else if (filterType == "between_today_and_date")
                                {

                                    whereClousefilterTypeClouse += fieldName + " BETWEEN '" + DateTime.Now.ToString("yyyy-MM-dd") + "' AND '" + Convert.ToDateTime(filterValue).ToString("yyyy-MM-dd") + "' ";

                                }
                                else if (filterType == "between_date_and_today")
                                {

                                    whereClousefilterTypeClouse += fieldName + " BETWEEN '" + Convert.ToDateTime(filterValue).ToString("yyyy-MM-dd") + "' AND '" + DateTime.Now.ToString("yyyy-MM-dd") + "' ";

                                }
                            }
                            wherefilterType = filterValue;
                        }

                    }

                    formulaString = formulaString.Substring(0, formulaString.Length - 1);
                    if (wherefilterType.Length > 0)
                        formulaString = formulaString + "  from " + topicFormDetails.FormTableName + " where " + whereClousefilterTypeClouse + " ) '" + currentFormFields + "'";
                    else if (referenceFunctionType == null)
                        formulaString = formulaString + "  '" + currentFormFields + "'";
                    else
                        formulaString = formulaString + "  from " + topicFormDetails.FormTableName + "   ) '" + currentFormFields + "'";


                }

            }

            if (tempFilter.Where(x => x.Key == "referenceFunctionType").FirstOrDefault().Value != null)
            {

                var referenceFunctionType = tempFilter.Where(x => x.Key == "referenceFunctionType").FirstOrDefault().Value;
                var field = "1";
                var currentFormFields = tempFilter.Where(x => x.Key == "targetFormFields").FirstOrDefault().Value;
                var currentFormKeys = tempFilter.Where(x => x.Key == "currentFormKeys").FirstOrDefault().Value;
                if (tempFilter.Where(x => x.Key == "targetFormFields").FirstOrDefault().Value != null)
                    field = tempFilter.Where(x => x.Key == "targetFormFields").FirstOrDefault().Value.ToString();
                if (currentFormFields != null && currentFormFields != "")
                {
                    if (referenceFunctionType.ToString().ToLower() == "sum")
                    {

                        formulaString += "sum(CONVERT(int,isnull(" + field + ",0)))+";


                    }
                    else if (referenceFunctionType.ToString().ToLower() == "min")
                    {

                        formulaString += "min(CONVERT(int,isnull(" + field + ",0)))+";


                    }
                    else if (referenceFunctionType.ToString().ToLower() == "max")
                    {

                        formulaString += "max(CONVERT(int,isnull(" + field + ",0)))+";


                    }
                    else if (referenceFunctionType.ToString().ToLower() == "avg")
                    {

                        formulaString += "avg(CONVERT(int,isnull(" + field + ",0)))+";


                    }
                    else if (referenceFunctionType.ToString().ToLower() == "count")
                    {

                        formulaString += "count(isnull(" + field + ",0))+";


                    }

                    formulaString = formulaString.Substring(0, formulaString.Length - 1);
                    formulaString = formulaString + "  '" + currentFormFields + "'";
                }
                else
                {
                    currentFormFields = tempFilter.Where(x => x.Key == "field").FirstOrDefault().Value;
                    field = currentFormFields.ToString();
                    if (referenceFunctionType.ToString().ToLower() == "sum")
                    {

                        formulaString += "sum(CONVERT(int,isnull(" + field + ",0)))+";


                    }
                    else if (referenceFunctionType.ToString().ToLower() == "min")
                    {

                        formulaString += "min(CONVERT(int,isnull(" + field + ",0)))+";


                    }
                    else if (referenceFunctionType.ToString().ToLower() == "max")
                    {

                        formulaString += "max(CONVERT(int,isnull(" + field + ",0)))+";


                    }
                    else if (referenceFunctionType.ToString().ToLower() == "avg")
                    {

                        formulaString += "avg(CONVERT(int,isnull(" + field + ",0)))+";


                    }
                    else if (referenceFunctionType.ToString().ToLower() == "count")
                    {

                        formulaString += "count(isnull(" + field + ",0))+";


                    }

                    formulaString = formulaString.Substring(0, formulaString.Length - 1);
                    formulaString = formulaString + "  '" + currentFormFields + "'";
                }
            }
            return formulaString;
        }

        public string GetApprovalStatusRepo(string connectionString, string formId, string Id)
        {
            string output = "";
            try
            {

                output = formBLL.GetApprovalstatusBLL(connectionString, formId, Id);
                return output;
            }

            catch (Exception ex)
            {
                string mess = ex.Message;
                throw ex;
            }
        }

        public async Task<IEnumerable<TabulatorConfigurationsDTO>> ManageTabulatorConfigResp(string connectionString, TabulatorConfigurationsDTO data)
        {
            IEnumerable<TabulatorConfigurationsDTO> tabuList = null;
            data.isFrozen = data.frozenColumn > 0 ? 1 : data.frozenColumn;
            data.groupFields = data.groupFields == null || data.groupFields.Length == 0 ? "[]" : data.groupFields;
            data.columnFilters = data.columnFilters == null || data.columnFilters.Length == 0 ? "[]" : data.columnFilters;
            tabuList = await formBLL.ManageTabulatorConfigBLL(connectionString, data);
            return tabuList;
        }

        public async Task<FormTable> checkFormPlanExpired(string connectionString, int formId = 0)
        {
            int result = 0;
            FormTable formparam = new FormTable();
            formparam.action = 7;
            formparam.formId = formId;
            FormTable formdata = new FormTable();
            formdata = await formBLL.PlanCheck(connectionString, formparam);
            //if (formdata != null)
            //{
            //    result = formdata.PlanExpired;  
            //}
            return formdata;
        }
        public async Task<bool> checkFormBasedAccessRights(string connectionString, int formId = 0, int userId = 0)
        {
            bool result = false;
            FormTable formparam = new FormTable();
            formparam.action = 4;
            formparam.formId = formId;
            FormTable formdata = null;
            formdata = await formBLL.SingleFormBLL(connectionString, formparam);
            if (formdata != null)
            {
                //Apply to all the private (see group), personal form (see owner), public (see user )
                if (formdata.formType == 0)
                {
                    if (userId == formdata.created_by)
                    {
                        result = true;
                    }
                }
                else if (formdata.formType == 1)
                {
                    if (formdata.groupID != 0)
                    {
                        User_Group usergroup = new User_Group();
                        IEnumerable<User_Group> resUserGroup = null;
                        usergroup.action = 8;
                        usergroup.groupId = formdata.groupID;
                        resUserGroup = await formBLL.ManageUserGroupBLL(connectionString, usergroup);
                        if (resUserGroup.Count() > 0 && resUserGroup != null)
                        {
                            var exists = resUserGroup.Where(c => c.userId == userId).FirstOrDefault();
                            if (exists != null)
                            {
                                result = true;
                            }
                        }
                    }
                }
                else if (formdata.formType == 2 || formdata.formType == 3)
                {
                    if (userId != 0 && formdata.formType == 2)
                    {
                        result = true;
                    }
                    else if (userId == 0 && formdata.formType == 3)
                    {
                        result = true;
                    }
                    else if (userId != 0 && formdata.formType == 3)
                    {
                        result = true;
                    }

                }
            }
            return result;
        }

        public async Task<IEnumerable<FormTable>> ManageFormResp(string connectionString, FormTable data)
        {
            try
            {
                IEnumerable<FormTable> formData;
                Users ut = new Users();
                ut.action = 7;
                ut.Id = data.userId;
                IEnumerable<Users> userData;
                userData = await ManageUsersResp(connectionString, ut);
                ut = null;
                ut = userData == null ? null : userData.FirstOrDefault();
                //DynamicCtrl dynamicCtrl = new DynamicCtrl();
                if (data.action == 1)
                {

                    #region setting up currentFormType
                    Dictionary<string, object> sData0 = JsonConvert.DeserializeObject<Dictionary<string, object>>(data.fields);
                    foreach (var pagedata in sData0)
                    {

                        Dictionary<string, object>[] fieldClassList1 = JsonConvert.DeserializeObject<Dictionary<string, object>[]>(pagedata.Value.ToString());
                        FieldsJSON[] fieldClassList = JsonConvert.DeserializeObject<FieldsJSON[]>(pagedata.Value.ToString());
                    }
                    #endregion

                    #region setting up form password.
                    #endregion



                    formData = await formBLL.ManageFormBLL(connectionString, data);
                    if (formData.FirstOrDefault().formId != 0 && data.action == 1)
                    {
                        var formId = formData.FirstOrDefault().formId;
                        var topicId = formData.FirstOrDefault().topicId;

                        Dictionary<string, object> sData = JsonConvert.DeserializeObject<Dictionary<string, object>>(data.fields);

                        foreach (var pagedata in sData)
                        {

                            Dictionary<string, object>[] fieldClassList1 = JsonConvert.DeserializeObject<Dictionary<string, object>[]>(pagedata.Value.ToString());
                            FieldsJSON[] fieldClassList = JsonConvert.DeserializeObject<FieldsJSON[]>(pagedata.Value.ToString());
                            var i = 0;
                            foreach (var fData in fieldClassList)
                            {
                                Form_FieldsTable fieldsData = new Form_FieldsTable();
                                fieldsData.action = 1;
                                fieldsData.fieldType = fData.type;
                                fieldsData.fieldLabel = fData.label;
                                fieldsData.fieldName = fData.name != null ? fData.name : fData.id;
                                fieldsData.customCSS = fData.className;
                                fieldsData.fieldSubtype = fData.subtype;
                                fieldsData.fieldTypes = fData.types;
                                var resData = fieldClassList1[i];
                                if (fData.name.ToString() == "activities" && fData.type == "select" && data.currentFormType == 1)
                                {
                                    if ((data.activitiesForm.ToString() != null && data.activitiesForm.ToString() != "0") && data.activities.ToString() != string.Empty)
                                    {
                                        if (!resData.ContainsKey("Referral_Forms"))
                                        {
                                            resData.Add("Referral_Forms", data.activitiesForm.ToString());
                                            resData.Add("Referral_Form_Fields", data.activities);
                                        }
                                    }

                                }
                                fieldsData.fieldValidationRule = JsonConvert.SerializeObject(resData);
                                fieldsData.formId = formId;
                                fieldsData.topicId = topicId;
                                await formBLL.ManageFormFieldsBLL(connectionString, fieldsData);

                                ++i;
                            }



                        }
                        Form_Fields_LogTable formLogData = new Form_Fields_LogTable();
                        formLogData.action = 1;
                        formLogData.log_ip_address = CommonFunctions.GetLocalIPAddress();
                        formLogData.log_form_Id = formId;
                        formLogData.log_user = data.created_by;
                        formLogData.created_by = data.created_by;
                        formLogData.log_form_configuration = data.fields;
                        await formBLL.ManageForm_Fields_LogBLL(connectionString, formLogData);

                    }
                }
                else if (data.action == 2)
                {
                    #region setting up currentFormType
                    Dictionary<string, object> sData0 = JsonConvert.DeserializeObject<Dictionary<string, object>>(data.fields);
                    foreach (var pagedata in sData0)
                    {

                        Dictionary<string, object>[] fieldClassList1 = JsonConvert.DeserializeObject<Dictionary<string, object>[]>(pagedata.Value.ToString());
                        FieldsJSON[] fieldClassList = JsonConvert.DeserializeObject<FieldsJSON[]>(pagedata.Value.ToString());
                        var tempddd = fieldClassList.Where(x => x.name == "hidden-fullcalendar").FirstOrDefault();
                        if (tempddd != null)
                        {
                            data.currentFormType = 1;
                            break;
                        }
                    }
                    #endregion

                    #region setting up form password.
                    #endregion
                    formData = await formBLL.ManageFormBLL(connectionString, data);
                    if (formData.FirstOrDefault().formId != 0 && data.action == 2)
                    {
                        var formId = formData.FirstOrDefault().formId;
                        var topicId = formData.FirstOrDefault().topicId;

                        /*Delete Excel file*/

                        #region excel process
                        CommonFunctions.CleanTemporaryFolders();
                        #endregion

                        Dictionary<string, object> sData = JsonConvert.DeserializeObject<Dictionary<string, object>>(data.fields);

                        foreach (var pagedata in sData)
                        {

                            Dictionary<string, object>[] fieldClassList1 = JsonConvert.DeserializeObject<Dictionary<string, object>[]>(pagedata.Value.ToString());
                            FieldsJSON[] fieldClassList = JsonConvert.DeserializeObject<FieldsJSON[]>(pagedata.Value.ToString());
                            var i = 0;
                            foreach (var fData in fieldClassList)
                            {
                                Form_FieldsTable fieldsData = new Form_FieldsTable();
                                fieldsData.action = 1;
                                fieldsData.fieldType = fData.type;
                                fieldsData.fieldSubtype = fData.subtype;
                                fieldsData.fieldTypes = fData.types;
                                fieldsData.fieldLabel = fData.label;
                                fieldsData.fieldName = fData.name;
                                fieldsData.customCSS = fData.className;
                                var resData = fieldClassList1[i];
                                if (fData.name.ToString() == "activities" && fData.type == "select" && data.currentFormType == 1)
                                {
                                    if ((data.activitiesForm.ToString() != null && data.activitiesForm.ToString() != "0") && data.activities.ToString() != string.Empty)
                                    {

                                        if (!resData.ContainsKey("Referral_Forms"))
                                        {

                                            resData.Add("Referral_Forms", data.activitiesForm.ToString());
                                            resData.Add("Referral_Form_Fields", data.activities);
                                        }
                                    }

                                }
                                fieldsData.fieldValidationRule = JsonConvert.SerializeObject(resData);
                                fieldsData.formId = formId;
                                fieldsData.topicId = topicId;
                                await formBLL.ManageFormFieldsBLL(connectionString, fieldsData);

                                ++i;
                            }



                        }
                        Form_Fields_LogTable formLogData = new Form_Fields_LogTable();
                        formLogData.action = 1;
                        formLogData.log_ip_address = CommonFunctions.GetLocalIPAddress();
                        formLogData.log_form_Id = formId;
                        formLogData.log_user = data.created_by;
                        formLogData.created_by = data.created_by;
                        formLogData.log_form_configuration = data.fields;
                        await formBLL.ManageForm_Fields_LogBLL(connectionString, formLogData);

                    }
                }
                else if (data.action == 6)
                {

                    FormTable formParam = new FormTable();
                    formParam = data;
                    formParam.action = 4;
                    formData = await formBLL.ManageFormBLL(connectionString, formParam);
                    formData.FirstOrDefault().istabAccess = Convert.ToBoolean(data.istabAccess);
                    formData.FirstOrDefault().tabName = data.tabName;


                    IEnumerable<Form_Roles> formRoles = null;
                    int userRole = 3;
                    if (formData.FirstOrDefault().created_by != data.userId)
                    {
                        Form_Roles formRolesParam = new Form_Roles();
                        formRolesParam.action = 5;
                        formRolesParam.formId = data.formId;
                        formRolesParam.created_by = formData.FirstOrDefault().created_by;
                        formRolesParam.userId = data.userId;
                        formRoles = await ManageFormRolesResp(connectionString, formRolesParam);
                    }
                    if (formRoles != null)
                        if (formRoles.Count() > 0)
                        {
                            userRole = formRoles.FirstOrDefault().role;
                        }
                    int langId = 0;
                    langId = (data.language != null && data.language != "") ? Convert.ToInt32(data.language) : 1;
                    var objects = JObject.Parse(formData.FirstOrDefault().fields)["Form-B"];
                    if (formData.FirstOrDefault().currentFormType == 1)
                    {
                        Dictionary<string, object> sData = JsonConvert.DeserializeObject<Dictionary<string, object>>(formData.FirstOrDefault().fields);
                        Dictionary<string, object> sDataTemp = new Dictionary<string, object>();
                        foreach (var pagedata in sData)
                        {

                            Dictionary<string, object>[] fieldClassList1 = JsonConvert.DeserializeObject<Dictionary<string, object>[]>(pagedata.Value.ToString());
                            List<Dictionary<string, object>> fieldClassList2 = new List<Dictionary<string, object>>();
                            var countField = 0;
                            foreach (var field in fieldClassList1)
                            {

                                Dictionary<string, object> copyField = new Dictionary<string, object>();
                                if (field.Where(x => x.Key == "name").FirstOrDefault().Value.ToString() == "resources")
                                {
                                    Dictionary<string, object> tempField = new Dictionary<string, object>();
                                    foreach (var fieldCtrol in field)
                                    {
                                        tempField.Add(fieldCtrol.Key, fieldCtrol.Value);
                                    }

                                    if (data.customForms != null)
                                    {
                                        if (data.customForms.ToString() != "")
                                        {
                                            var formList = data.customForms.Split(',');
                                            if (formList.Count() > 0)
                                            {
                                                var formidCustom = formList[0].Trim();
                                                tempField["name"] = "resources_" + formidCustom;
                                                fieldClassList2.Add(tempField);
                                            }
                                        }
                                    }

                                }
                                else if (field.Where(x => x.Key == "name").FirstOrDefault().Value.ToString() == "activities")
                                {


                                    if (data.customForms != null)
                                    {
                                        if (data.customForms.ToString() != "")
                                        {
                                            var formList = data.customForms.Split(',');
                                            if (formList.Count() > 0)
                                            {
                                                var count = 0;
                                                foreach (var contr in formList)
                                                {
                                                    if (count > 0)
                                                    {
                                                        Dictionary<string, object> tempField = new Dictionary<string, object>();
                                                        foreach (var fieldCtrol in field)
                                                        {
                                                            tempField.Add(fieldCtrol.Key, fieldCtrol.Value);
                                                        }
                                                        copyField = tempField;
                                                        var formidCustom = contr.Trim();
                                                        copyField["name"] = "activities_" + formidCustom;
                                                        fieldClassList2.Add(copyField);
                                                    }
                                                    count++;
                                                }
                                            }
                                        }
                                    }
                                }
                                else
                                {
                                    fieldClassList2.Add(field);
                                }
                                countField++;
                            }

                            sDataTemp.Add(pagedata.Key, JsonConvert.SerializeObject(fieldClassList2));


                        }
                        formData.FirstOrDefault().fields = JsonConvert.SerializeObject(sDataTemp);
                    }
                    formData.FirstOrDefault().formContentHTMLTemp = await dynamicCtrl.GetFormFields(formData.FirstOrDefault(), data, langId, 0, formData, ut, userRole);
                    GenerateDynamicFormData formDataToOne = new GenerateDynamicFormData();
                    formDataToOne.action = formParam.action;
                    if (data.formGroupKey != null)
                    {
                        formDataToOne.formGroupKey = data.formGroupKey;
                        formDataToOne.Id = data.Id;
                        formDataToOne.currentFormType = data.currentFormType;
                        formDataToOne.topicId = data.topicId;
                        formDataToOne.formId = formParam.formId;
                        formData.FirstOrDefault().FormTableName = "table";//await GetTableName(formParam.formId);
                        formDataToOne.formTableName = formData.FirstOrDefault().FormTableName;


                        formDataToOne.action = 20;

                        var dynamicList = await GenerateDynamicFormDataGetDetailsResp(connectionString, formDataToOne);

                        Users responseData = new Users();
                        Users paramUser = new Users();
                        if (data.action == 4)
                        {
                            paramUser.action = 8;
                            var id = dynamicList.FirstOrDefault();
                            //if (id != null)
                            //{
                            //    paramUser.Id = id["userID"].ToString() != "" ? Convert.ToInt32(id["userID"].ToString()) : 0;
                            //    if (paramUser.Id != 0)
                            //    {
                            //        responseData = await formBLL.ManageProfileBLL(connectionString, paramUser);
                            //        dynamicList.FirstOrDefault().Add("created_byname", responseData.name);
                            //    }
                            //}
                        }
                        formData.FirstOrDefault().FormDataToOneListDynamic = dynamicList;
                    }

                }
                else
                {
                    if (data.action == 7)
                    {   ///Action7
                        RecordAccessSecurityDTO recordaccess = null;
                        RecordAccessSecurityDTO recordAccessSecurityParam = new RecordAccessSecurityDTO();
                        recordAccessSecurityParam.action = 1;
                        recordAccessSecurityParam.formId = data.formId;
                        recordAccessSecurityParam.created_by = data.userId;
                        recordaccess = await GetRecordAccessSecurityResp(connectionString, recordAccessSecurityParam);
                        data.action = 4;
                        formData = await formBLL.ManageFormBLL(connectionString, data);

                        if (formData.FirstOrDefault().currentFormType == 1)
                        {
                            Dictionary<string, object> sData = JsonConvert.DeserializeObject<Dictionary<string, object>>(formData.FirstOrDefault().fields);
                            Dictionary<string, object> sDataTemp = new Dictionary<string, object>();
                            foreach (var pagedata in sData)
                            {

                                Dictionary<string, object>[] fieldClassList1 = JsonConvert.DeserializeObject<Dictionary<string, object>[]>(pagedata.Value.ToString());
                                List<Dictionary<string, object>> fieldClassList2 = new List<Dictionary<string, object>>();
                                var countField = 0;
                                foreach (var field in fieldClassList1)
                                {

                                    Dictionary<string, object> copyField = new Dictionary<string, object>();
                                    if (field.Where(x => x.Key == "name").FirstOrDefault().Value.ToString() == "resources")
                                    {
                                        Dictionary<string, object> tempField = new Dictionary<string, object>();
                                        foreach (var fieldCtrol in field)
                                        {
                                            tempField.Add(fieldCtrol.Key, fieldCtrol.Value);
                                        }

                                        if (data.customForms != null)
                                        {
                                            if (data.customForms.ToString() != "")
                                            {
                                                var formList = data.customForms.Split(',');
                                                if (formList.Count() > 0)
                                                {
                                                    var formidCustom = formList[0].Trim();
                                                    tempField["name"] = "resources_" + formidCustom;
                                                    fieldClassList2.Add(tempField);
                                                }
                                            }
                                        }

                                    }
                                    else if (field.Where(x => x.Key == "name").FirstOrDefault().Value.ToString() == "activities")
                                    {


                                        if (data.customForms != null)
                                        {
                                            if (data.customForms.ToString() != "")
                                            {
                                                var formList = data.customForms.Split(',');
                                                if (formList.Count() > 0)
                                                {
                                                    var count = 0;
                                                    foreach (var contr in formList)
                                                    {
                                                        if (count > 0)
                                                        {
                                                            Dictionary<string, object> tempField = new Dictionary<string, object>();
                                                            foreach (var fieldCtrol in field)
                                                            {
                                                                tempField.Add(fieldCtrol.Key, fieldCtrol.Value);
                                                            }
                                                            copyField = tempField;
                                                            var formidCustom = contr.Trim();
                                                            copyField["name"] = "activities_" + formidCustom;
                                                            fieldClassList2.Add(copyField);
                                                        }
                                                        count++;
                                                    }
                                                }
                                            }
                                        }
                                    }
                                    else
                                    {
                                        fieldClassList2.Add(field);
                                    }
                                    countField++;
                                }

                                sDataTemp.Add(pagedata.Key, JsonConvert.SerializeObject(fieldClassList2));


                            }
                            formData.FirstOrDefault().fields = JsonConvert.SerializeObject(sDataTemp);
                        }


                        if (recordaccess != null)
                        {
                            if (recordaccess.totalRecordsByTopic >= formData.FirstOrDefault().max_records)
                            //if (recordaccess.totalRecordsByTopic <= recordaccess.totalRecords)
                            {
                                formData.FirstOrDefault().res = -1;
                                formData.FirstOrDefault().recordAccessSecurity = recordaccess.ToString();
                                formData.FirstOrDefault().Message = "Topic Max record Exceed";
                            }
                            else if (recordaccess.totalRecords != 0 && recordaccess.totalRecords >= formData.FirstOrDefault().maxRecord)
                            {
                                formData.FirstOrDefault().res = -1;
                                formData.FirstOrDefault().recordAccessSecurity = recordaccess.ToString();
                                formData.FirstOrDefault().Message = "Form Max record Exceed";
                            }

                            else if (recordaccess.insert != null && recordaccess.insert.roles != null)
                            {
                                IEnumerable<Form_Roles> formRoles = null;
                                int userRole = 3;
                                if (formData.FirstOrDefault().created_by != data.userId)
                                {
                                    Form_Roles formRolesParam = new Form_Roles();
                                    formRolesParam.action = 5;
                                    formRolesParam.formId = data.formId;
                                    formRolesParam.created_by = formData.FirstOrDefault().created_by;
                                    formRolesParam.userId = data.userId;
                                    formRoles = await ManageFormRolesResp(connectionString, formRolesParam);
                                }
                                if (formRoles != null)
                                    if (formRoles.Count() > 0)
                                        userRole = formRoles.FirstOrDefault().role;
                                if (recordaccess.insert.roles != null)
                                {
                                    if (recordaccess.insert.roles.Where(x => x.ToString().Contains(userRole.ToString())).ToList().Count == 0)
                                    {
                                        formData.FirstOrDefault().res = -1;
                                        formData.FirstOrDefault().recordAccessSecurity = recordaccess.ToString();
                                        formData.FirstOrDefault().Message = "You are not allowed to do this operation. Form Based Roles";
                                    }
                                    else if (recordaccess.max_one_record_per_user == true && recordaccess.totalRecordsByUser >= 1)
                                    {

                                        formData.FirstOrDefault().res = -1;
                                        formData.FirstOrDefault().recordAccessSecurity = recordaccess.ToString();
                                        formData.FirstOrDefault().Message = "Form is Allowing per user record Exceed";


                                    }
                                    else
                                    {
                                        formData.FirstOrDefault().res = 1;
                                        formData.FirstOrDefault().Message = "";
                                        int langId = 0;
                                        langId = (data.language != null && data.language != "") ? Convert.ToInt32(data.language) : 1;

                                        formData.FirstOrDefault().FormTableName = await GetTableName(formData.FirstOrDefault().formId);

                                        formData.FirstOrDefault().formContentHTMLTemp = await dynamicCtrl.GetFormFields(formData.FirstOrDefault(), data, langId, 0, formData, ut, userRole);
                                        formData.FirstOrDefault().dicTabulatorList = dynamicCtrl.GetDict_TabulatorCtrl();
                                        return formData;
                                    }

                                }
                            }
                            else if (recordaccess.max_one_record_per_user == true && recordaccess.totalRecordsByUser >= 1)
                            {

                                formData.FirstOrDefault().res = -1;
                                formData.FirstOrDefault().recordAccessSecurity = recordaccess.ToString();
                                formData.FirstOrDefault().Message = "Form is Allowing per user record Exceed";


                            }
                            else
                            {
                                formData.FirstOrDefault().res = 1;
                                formData.FirstOrDefault().Message = "";
                                int langId = 0;
                                int userRole = 3;
                                langId = (data.language != null && data.language != "") ? Convert.ToInt32(data.language) : 1;
                                formData.FirstOrDefault().formContentHTMLTemp = await dynamicCtrl.GetFormFields(formData.FirstOrDefault(), data, langId, 0, formData, ut, userRole);
                                formData.FirstOrDefault().dicTabulatorList = dynamicCtrl.GetDict_TabulatorCtrl();
                                return formData;
                            }
                        }
                        else
                        {
                            formData.FirstOrDefault().res = 1;
                            formData.FirstOrDefault().Message = "";
                            Dictionary<string, string> ifCalender = new Dictionary<string, string>();
                            IEnumerable<Form_Roles> formRoles = null;
                            int userRole = 3;
                            if (formData.FirstOrDefault().created_by != data.userId)
                            {
                                Form_Roles formRolesParam = new Form_Roles();
                                formRolesParam.action = 5;
                                formRolesParam.formId = data.formId;
                                formRolesParam.created_by = formData.FirstOrDefault().created_by;
                                formRolesParam.userId = data.userId;
                                formRoles = await ManageFormRolesResp(connectionString, formRolesParam);
                            }
                            if (formRoles != null)

                                if (formRoles.Count() > 0)
                                {
                                    userRole = formRoles.FirstOrDefault().role;
                                }
                            int langId = 0;
                            langId = (data.language != null && data.language != "") ? Convert.ToInt32(data.language) : 1;
                            formData.FirstOrDefault().formContentHTMLTemp = await dynamicCtrl.GetFormFields(formData.FirstOrDefault(), data, langId, 0, formData, ut, userRole);
                            formData.FirstOrDefault().dicTabulatorList = dynamicCtrl.GetDict_TabulatorCtrl();
                            return formData;
                        }
                    }
                    else if (data.action == 11)
                    {

                        formData = await formBLL.ManageFormBLL(connectionString, data);
                    }
                    //create new form only section
                    else if (data.action == 12)
                    {
                        TopicTable topicParam = new TopicTable();
                        topicParam.action = 1;
                        topicParam.max_records = 1000000;
                        topicParam.applicationId = data.applicationId;
                        topicParam.topicTitle = data.title;
                        var topicData = await formBLL.ManageTopicBLL(connectionString, topicParam);
                        data.topicId = topicData.FirstOrDefault().topicId;
                        data.action = 1;
                        formData = await formBLL.ManageFormBLL(connectionString, data);
                        if (formData.FirstOrDefault().formId != 0 && data.action == 1)
                        {
                            var formId = formData.FirstOrDefault().formId;
                            var topicId = formData.FirstOrDefault().topicId;

                            Dictionary<string, object> sData = JsonConvert.DeserializeObject<Dictionary<string, object>>(data.fields);
                            var resultColumnGenerate = "";
                            var isKanban = false;
                            foreach (var pagedata in sData)
                            {

                                Dictionary<string, object>[] fieldClassList1 = JsonConvert.DeserializeObject<Dictionary<string, object>[]>(pagedata.Value.ToString());
                                FieldsJSON[] fieldClassList = JsonConvert.DeserializeObject<FieldsJSON[]>(pagedata.Value.ToString());
                                var i = 0;

                                foreach (var fData in fieldClassList)
                                {
                                    if (fData.type != "header" && fData.type != "line" && fData.type != "button" && fData.type != "tabulator")
                                    {
                                        if (fData.type == "textarea" || fData.type == "signature" || fData.type == "table")
                                        {
                                            resultColumnGenerate += " " + replaceColumn(fData.name) + " nvarchar(max) null,";
                                        }
                                        if (fData.type == "number")
                                        {
                                            resultColumnGenerate += " " + replaceColumn(fData.name) + "  FLOAT,";
                                        }

                                        else
                                        {
                                            resultColumnGenerate += " " + replaceColumn(fData.name) + " nvarchar(500) null,";
                                        }
                                        if (((fData.types == "Is_Kanban_Status") || (fData.Use_As_Kanban == "Yes" && fData.type == "date")) && isKanban == false)
                                        {
                                            isKanban = true;
                                            resultColumnGenerate += " kanban_order FLOAT, ";
                                        }
                                        if (fData.type.ToLower() == "paypal")
                                        {

                                            resultColumnGenerate += " transactionId nvarchar(500) null,PaymentStatus nvarchar(500) null,payment_date datetime, ";
                                        }

                                    }

                                    Form_FieldsTable fieldsData = new Form_FieldsTable();
                                    fieldsData.action = 1;
                                    fieldsData.fieldType = fData.type;
                                    fieldsData.fieldLabel = fData.label;
                                    fieldsData.fieldName = fData.name != null ? fData.name : fData.id;
                                    fieldsData.customCSS = fData.className;
                                    fieldsData.fieldSubtype = fData.subtype;
                                    fieldsData.fieldTypes = fData.types;
                                    var resData = fieldClassList1[i];

                                    fieldsData.fieldValidationRule = JsonConvert.SerializeObject(resData);
                                    fieldsData.formId = formId;
                                    fieldsData.topicId = topicId;
                                    await formBLL.ManageFormFieldsBLL(connectionString, fieldsData);

                                    ++i;
                                }



                            }

                            TopicFormDetailsDTO generateFormTable = new TopicFormDetailsDTO();
                            if (formData.FirstOrDefault().FormTableName != null && formData.FirstOrDefault().FormTableName.Length > 0)
                            {
                                generateFormTable.action = 2;
                                generateFormTable.FormTableName = formData.FirstOrDefault().FormTableName;
                            }
                            else
                                generateFormTable.action = 1;
                            generateFormTable.TopicId = topicId;
                            generateFormTable.formId = formId;
                            generateFormTable.topicName = topicParam.topicTitle;
                            generateFormTable.applicationId = data.applicationId;
                            generateFormTable.fields = resultColumnGenerate;

                            TopicFormDetailsDTO resultgenerateFormTable = await
                            GenerateDynamicFormResp(connectionString, generateFormTable);


                            Form_Fields_LogTable formLogData = new Form_Fields_LogTable();
                            formLogData.action = 1;
                            formLogData.log_ip_address = CommonFunctions.GetLocalIPAddress();
                            formLogData.log_form_Id = formId;
                            formLogData.log_user = data.created_by;
                            formLogData.created_by = data.created_by;
                            formLogData.log_form_configuration = data.fields;
                            await formBLL.ManageForm_Fields_LogBLL(connectionString, formLogData);

                        }


                    }
                    //create new queue section
                    else if (data.action == 13)
                    {
                        TopicTable topicParam = new TopicTable();
                        topicParam.action = 1;
                        topicParam.max_records = 1000000;
                        topicParam.applicationId = data.applicationId;
                        topicParam.topicTitle = data.applicationTitle;
                        var topicData = await formBLL.ManageTopicBLL(connectionString, topicParam);
                        data.topicId = topicData.FirstOrDefault().topicId;
                        data.action = 1;
                        IEnumerable<FormTable> result = null;
                        for (int i = 0; i < data.fieldsList.Count(); i++)
                        {
                            data.title = data.titleList[i];
                            data.fields = data.fieldsList[i];
                            data.html = data.fields;
                            result = await formBLL.ManageFormBLL(connectionString, data);
                            if (result.FirstOrDefault().formId != 0 && data.action == 1)
                            {
                                var formId = result.FirstOrDefault().formId;
                                var topicId = result.FirstOrDefault().topicId;
                                Dictionary<string, object> sData = JsonConvert.DeserializeObject<Dictionary<string, object>>(data.fields);
                                var resultColumnGenerate = "";
                                var isKanban = false;
                                foreach (var pagedata in sData)
                                {

                                    Dictionary<string, object>[] fieldClassList1 = JsonConvert.DeserializeObject<Dictionary<string, object>[]>(pagedata.Value.ToString());
                                    FieldsJSON[] fieldClassList = JsonConvert.DeserializeObject<FieldsJSON[]>(pagedata.Value.ToString());
                                    var j = 0;
                                    foreach (var fData in fieldClassList)
                                    {
                                        if (fData.type != "header" && fData.type != "line" && fData.type != "button" && fData.type != "tabulator")
                                        {
                                            if (fData.type == "textarea" || fData.type == "signature" || fData.type == "table")
                                            {
                                                resultColumnGenerate += " " + replaceColumn(fData.name) + " nvarchar(max) null,";
                                            }
                                            if (fData.type == "number")
                                            {
                                                resultColumnGenerate += " " + replaceColumn(fData.name) + "  FLOAT,";
                                            }

                                            else
                                            {
                                                resultColumnGenerate += " " + replaceColumn(fData.name) + " nvarchar(500) null,";
                                            }
                                            if (((fData.types == "Is_Kanban_Status") || (fData.Use_As_Kanban == "Yes" && fData.type == "date")) && isKanban == false)
                                            {
                                                isKanban = true;
                                                resultColumnGenerate += " kanban_order FLOAT, ";
                                            }
                                            if (fData.type.ToLower() == "paypal")
                                            {

                                                resultColumnGenerate += " transactionId nvarchar(500) null,PaymentStatus nvarchar(500) null,payment_date  datetime, ";
                                            }

                                        }
                                        Form_FieldsTable fieldsData = new Form_FieldsTable();
                                        fieldsData.action = 1;
                                        fieldsData.fieldType = fData.type;
                                        fieldsData.fieldLabel = fData.label;
                                        fieldsData.fieldName = fData.name != null ? fData.name : fData.id;
                                        fieldsData.customCSS = fData.className;
                                        fieldsData.fieldSubtype = fData.subtype;
                                        fieldsData.fieldTypes = fData.types;
                                        var resData = fieldClassList1[j];
                                        fieldsData.fieldValidationRule = JsonConvert.SerializeObject(resData);
                                        fieldsData.formId = formId;
                                        fieldsData.topicId = topicId;
                                        await formBLL.ManageFormFieldsBLL(connectionString, fieldsData);
                                        ++j;
                                    }



                                }


                                TopicFormDetailsDTO generateFormTable = new TopicFormDetailsDTO();
                                if (result.FirstOrDefault().FormTableName != null && result.FirstOrDefault().FormTableName.Length > 0)
                                {
                                    generateFormTable.action = 2;
                                    generateFormTable.FormTableName = result.FirstOrDefault().FormTableName;
                                }
                                else
                                    generateFormTable.action = 1;
                                generateFormTable.TopicId = topicId;
                                generateFormTable.formId = formId;
                                generateFormTable.topicName = topicParam.topicTitle;
                                generateFormTable.applicationId = data.applicationId;
                                generateFormTable.fields = resultColumnGenerate;
                                TopicFormDetailsDTO resultgenerateFormTable = await
                                GenerateDynamicFormResp(connectionString, generateFormTable);

                                Form_Fields_LogTable formLogData = new Form_Fields_LogTable();
                                formLogData.action = 1;
                                formLogData.log_ip_address = CommonFunctions.GetLocalIPAddress();
                                formLogData.log_form_Id = formId;
                                formLogData.log_user = data.created_by;
                                formLogData.created_by = data.created_by;
                                formLogData.log_form_configuration = data.fields;
                                await formBLL.ManageForm_Fields_LogBLL(connectionString, formLogData);
                            }
                        }
                        formData = result;
                    }
                    //create new calender section
                    else if (data.action == 14)
                    {
                        var formTableParam = new FormTable();
                        formTableParam = data;
                        TopicTable topicParam = new TopicTable();
                        IEnumerable<TopicTable> topicParamRes = null;
                        formData = null;
                        if (data.resourceFormName != "")
                        {
                            topicParam.action = 1;
                            topicParam.max_records = 1000000;
                            topicParam.applicationId = data.applicationId;
                            topicParam.topicTitle = data.resourceFormName;
                            topicParamRes = await formBLL.ManageTopicBLL(connectionString, topicParam);
                            var resourceParam = new FormTable()
                            {
                                action = 1,
                                topicId = topicParamRes.FirstOrDefault().topicId,
                                fields = data.resEntryColumn,
                                html = data.resEntryColumn,
                                title = data.resourceFormName,
                                currentFormType = 0,
                                applicationId = topicParam.applicationId,
                                created_by = data.created_by,
                                updated_by = data.updated_by
                            };
                            resourceParam.maxRecord = data.maxRecord;
                            resourceParam.recordAccessSecurity = data.recordAccessSecurity;
                            resourceParam.formSettings = data.formSettings;
                            formData = await formBLL.ManageFormBLL(connectionString, resourceParam);
                            if (formData.FirstOrDefault().formId != 0 && resourceParam.action == 1)
                            {
                                var formId = formData.FirstOrDefault().formId;
                                var topicId = formData.FirstOrDefault().topicId;
                                formTableParam.resourceForm = formId;
                                Dictionary<string, object> sData = JsonConvert.DeserializeObject<Dictionary<string, object>>(resourceParam.fields);
                                var resultColumnGenerate = "";
                                var isKanban = false;
                                foreach (var pagedata in sData)
                                {

                                    Dictionary<string, object>[] fieldClassList1 = JsonConvert.DeserializeObject<Dictionary<string, object>[]>(pagedata.Value.ToString());
                                    FieldsJSON[] fieldClassList = JsonConvert.DeserializeObject<FieldsJSON[]>(pagedata.Value.ToString());
                                    var i = 0;
                                    foreach (var fData in fieldClassList)
                                    {
                                        if (fData.type != "header" && fData.type != "line" && fData.type != "button" && fData.type != "tabulator")
                                        {
                                            if (fData.type == "textarea" || fData.type == "signature" || fData.type == "table")
                                            {
                                                resultColumnGenerate += " " + replaceColumn(fData.name) + " nvarchar(max) null,";
                                            }
                                            if (fData.type == "number")
                                            {
                                                resultColumnGenerate += " " + replaceColumn(fData.name) + "  FLOAT,";
                                            }

                                            else
                                            {
                                                resultColumnGenerate += " " + replaceColumn(fData.name) + " nvarchar(500) null,";
                                            }
                                            if (((fData.types == "Is_Kanban_Status") || (fData.Use_As_Kanban == "Yes" && fData.type == "date")) && isKanban == false)
                                            {
                                                isKanban = true;
                                                resultColumnGenerate += " kanban_order FLOAT, ";
                                            }
                                            if (fData.type.ToLower() == "paypal")
                                            {

                                                resultColumnGenerate += " transactionId nvarchar(500) null,PaymentStatus nvarchar(500) null,payment_date datetime, ";
                                            }

                                        }
                                        if (fData.label == formTableParam.majorGroup)
                                        {
                                            formTableParam.majorGroup = fData.name;
                                        }
                                        if (fData.label == formTableParam.minorGroup)
                                        {
                                            formTableParam.minorGroup = fData.name;
                                        }

                                        Form_FieldsTable fieldsData = new Form_FieldsTable();
                                        fieldsData.action = 1;
                                        fieldsData.fieldType = fData.type;
                                        fieldsData.fieldLabel = fData.label;
                                        fieldsData.fieldName = fData.name != null ? fData.name : fData.id;
                                        fieldsData.customCSS = fData.className;
                                        fieldsData.fieldSubtype = fData.subtype;
                                        fieldsData.fieldTypes = fData.types;
                                        var resData = fieldClassList1[i];

                                        fieldsData.fieldValidationRule = JsonConvert.SerializeObject(resData);
                                        fieldsData.formId = formId;
                                        fieldsData.topicId = topicId;
                                        await formBLL.ManageFormFieldsBLL(connectionString, fieldsData);

                                        ++i;
                                    }



                                }

                                TopicFormDetailsDTO generateFormTable = new TopicFormDetailsDTO();
                                if (formData.FirstOrDefault().FormTableName != null && formData.FirstOrDefault().FormTableName.Length > 0)
                                {
                                    generateFormTable.action = 2;
                                    generateFormTable.FormTableName = formData.FirstOrDefault().FormTableName;
                                }
                                else
                                    generateFormTable.action = 1;
                                generateFormTable.TopicId = topicId;
                                generateFormTable.formId = formId;
                                generateFormTable.topicName = topicParam.topicTitle;
                                generateFormTable.applicationId = data.applicationId;
                                generateFormTable.fields = resultColumnGenerate;

                                TopicFormDetailsDTO resultgenerateFormTable = await
                                GenerateDynamicFormResp(connectionString, generateFormTable);


                                Form_Fields_LogTable formLogData = new Form_Fields_LogTable();
                                formLogData.action = 1;
                                formLogData.log_ip_address = CommonFunctions.GetLocalIPAddress();
                                formLogData.log_form_Id = formId;
                                formLogData.log_user = data.created_by;
                                formLogData.created_by = data.created_by;
                                formLogData.log_form_configuration = data.fields;
                                await formBLL.ManageForm_Fields_LogBLL(connectionString, formLogData);

                            }
                        }
                        if (data.activitiesFormName != "")
                        {
                            topicParam.action = 1;
                            topicParam.max_records = 1000000;
                            topicParam.applicationId = data.applicationId;
                            topicParam.topicTitle = data.activitiesFormName;
                            topicParamRes = await formBLL.ManageTopicBLL(connectionString, topicParam);

                            var activityParam = new FormTable()
                            {
                                action = 1,
                                topicId = topicParamRes.FirstOrDefault().topicId,
                                fields = data.activityEntryColumn,
                                html = data.activityEntryColumn,
                                title = data.activitiesFormName,
                                currentFormType = 0,
                                applicationId = topicParam.applicationId,
                                created_by = data.created_by,
                                updated_by = data.updated_by
                            };
                            activityParam.maxRecord = data.maxRecord;
                            activityParam.recordAccessSecurity = data.recordAccessSecurity;
                            activityParam.formSettings = data.formSettings;
                            formData = await formBLL.ManageFormBLL(connectionString, activityParam);
                            if (formData.FirstOrDefault().formId != 0 && activityParam.action == 1)
                            {
                                var formId = formData.FirstOrDefault().formId;
                                var topicId = formData.FirstOrDefault().topicId;
                                formTableParam.activitiesForm = formId;
                                Dictionary<string, object> sData = JsonConvert.DeserializeObject<Dictionary<string, object>>(activityParam.fields);
                                var resultColumnGenerate = "";
                                var isKanban = false;
                                foreach (var pagedata in sData)
                                {
                                    Dictionary<string, object>[] fieldClassList1 = JsonConvert.DeserializeObject<Dictionary<string, object>[]>(pagedata.Value.ToString());
                                    FieldsJSON[] fieldClassList = JsonConvert.DeserializeObject<FieldsJSON[]>(pagedata.Value.ToString());
                                    var i = 0;
                                    foreach (var fData in fieldClassList)
                                    {
                                        if (fData.type != "header" && fData.type != "line" && fData.type != "button" && fData.type != "tabulator")
                                        {
                                            if (fData.type == "textarea" || fData.type == "signature" || fData.type == "table")
                                            {
                                                resultColumnGenerate += " " + replaceColumn(fData.name) + " nvarchar(max) null,";
                                            }
                                            if (fData.type == "number")
                                            {
                                                resultColumnGenerate += " " + replaceColumn(fData.name) + "  FLOAT,";
                                            }

                                            else
                                            {
                                                resultColumnGenerate += " " + replaceColumn(fData.name) + " nvarchar(500) null,";
                                            }
                                            if (((fData.types == "Is_Kanban_Status") || (fData.Use_As_Kanban == "Yes" && fData.type == "date")) && isKanban == false)
                                            {
                                                isKanban = true;
                                                resultColumnGenerate += " kanban_order FLOAT, ";
                                            }
                                            if (fData.type.ToLower() == "paypal")
                                            {

                                                resultColumnGenerate += " transactionId nvarchar(500) null,PaymentStatus nvarchar(500) null,payment_date datetime, ";
                                            }

                                        }
                                        if (fData.label == formTableParam.activities)
                                        {
                                            formTableParam.activities = fData.name;
                                        }
                                        if (fData.label == formTableParam.activitiesCategory)
                                        {
                                            formTableParam.activitiesCategory = fData.name;
                                        }

                                        Form_FieldsTable fieldsData = new Form_FieldsTable();
                                        fieldsData.action = 1;
                                        fieldsData.fieldType = fData.type;
                                        fieldsData.fieldLabel = fData.label;
                                        fieldsData.fieldName = fData.name != null ? fData.name : fData.id;
                                        fieldsData.customCSS = fData.className;
                                        fieldsData.fieldSubtype = fData.subtype;
                                        fieldsData.fieldTypes = fData.types;
                                        var resData = fieldClassList1[i];

                                        fieldsData.fieldValidationRule = JsonConvert.SerializeObject(resData);
                                        fieldsData.formId = formId;
                                        fieldsData.topicId = topicId;
                                        await formBLL.ManageFormFieldsBLL(connectionString, fieldsData);

                                        ++i;
                                    }
                                }
                                TopicFormDetailsDTO generateFormTable = new TopicFormDetailsDTO();
                                if (formData.FirstOrDefault().FormTableName != null && formData.FirstOrDefault().FormTableName.Length > 0)
                                {
                                    generateFormTable.action = 2;
                                    generateFormTable.FormTableName = formData.FirstOrDefault().FormTableName;
                                }
                                else
                                    generateFormTable.action = 1;
                                generateFormTable.TopicId = topicId;
                                generateFormTable.formId = formId;
                                generateFormTable.topicName = topicParam.topicTitle;
                                generateFormTable.applicationId = data.applicationId;
                                generateFormTable.fields = resultColumnGenerate;

                                TopicFormDetailsDTO resultgenerateFormTable = await
                                GenerateDynamicFormResp(connectionString, generateFormTable);


                                Form_Fields_LogTable formLogData = new Form_Fields_LogTable();
                                formLogData.action = 1;
                                formLogData.log_ip_address = CommonFunctions.GetLocalIPAddress();
                                formLogData.log_form_Id = formId;
                                formLogData.log_user = data.created_by;
                                formLogData.created_by = data.created_by;
                                formLogData.log_form_configuration = data.fields;
                                await formBLL.ManageForm_Fields_LogBLL(connectionString, formLogData);

                            }
                        }
                        if (data.title != "")
                        {
                            topicParam.action = 1;
                            topicParam.max_records = 1000000;
                            topicParam.applicationId = data.applicationId;
                            topicParam.topicTitle = data.title;
                            topicParamRes = await formBLL.ManageTopicBLL(connectionString, topicParam);
                            formTableParam.topicId = topicParamRes.FirstOrDefault().topicId;
                            formTableParam.action = 1;
                            formTableParam.title = data.title;
                            formTableParam.currentFormType = 1;
                            formTableParam.maxRecord = data.maxRecord;
                            formTableParam.recordAccessSecurity = data.recordAccessSecurity;
                            formTableParam.formSettings = data.formSettings;
                            formData = await formBLL.ManageFormBLL(connectionString, formTableParam);
                            if (formData.FirstOrDefault().formId != 0 && formTableParam.action == 1)
                            {
                                var formId = formData.FirstOrDefault().formId;
                                var topicId = formData.FirstOrDefault().topicId;

                                Dictionary<string, object> sData = JsonConvert.DeserializeObject<Dictionary<string, object>>(formTableParam.fields);
                                var resultColumnGenerate = "";
                                var isKanban = false;
                                foreach (var pagedata in sData)
                                {

                                    Dictionary<string, object>[] fieldClassList1 = JsonConvert.DeserializeObject<Dictionary<string, object>[]>(pagedata.Value.ToString());
                                    FieldsJSON[] fieldClassList = JsonConvert.DeserializeObject<FieldsJSON[]>(pagedata.Value.ToString());
                                    var i = 0;
                                    foreach (var fData in fieldClassList)
                                    {
                                        if (fData.type != "header" && fData.type != "line" && fData.type != "button" && fData.type != "tabulator")
                                        {
                                            if (fData.type == "textarea" || fData.type == "signature" || fData.type == "table")
                                            {
                                                resultColumnGenerate += " " + replaceColumn(fData.name) + " nvarchar(max) null,";
                                            }
                                            if (fData.type == "number")
                                            {
                                                resultColumnGenerate += " " + replaceColumn(fData.name) + "  FLOAT,";
                                            }

                                            else
                                            {
                                                resultColumnGenerate += " " + replaceColumn(fData.name) + " nvarchar(500) null,";
                                            }
                                            if (((fData.types == "Is_Kanban_Status") || (fData.Use_As_Kanban == "Yes" && fData.type == "date")) && isKanban == false)
                                            {
                                                isKanban = true;
                                                resultColumnGenerate += " kanban_order FLOAT, ";
                                            }
                                            if (fData.type.ToLower() == "paypal")
                                            {

                                                resultColumnGenerate += " transactionId nvarchar(500) null,PaymentStatus nvarchar(500) null,payment_date datetime, ";
                                            }

                                        }

                                        Form_FieldsTable fieldsData = new Form_FieldsTable();
                                        fieldsData.action = 1;
                                        fieldsData.fieldType = fData.type;
                                        fieldsData.fieldLabel = fData.label;
                                        fieldsData.fieldName = fData.name != null ? fData.name : fData.id;
                                        fieldsData.customCSS = fData.className;
                                        fieldsData.fieldSubtype = fData.subtype;
                                        fieldsData.fieldTypes = fData.types;
                                        var resData = fieldClassList1[i];

                                        fieldsData.fieldValidationRule = JsonConvert.SerializeObject(resData);
                                        fieldsData.formId = formId;
                                        fieldsData.topicId = topicId;
                                        await formBLL.ManageFormFieldsBLL(connectionString, fieldsData);

                                        ++i;
                                    }



                                }

                                TopicFormDetailsDTO generateFormTable = new TopicFormDetailsDTO();
                                if (formData.FirstOrDefault().FormTableName != null && formData.FirstOrDefault().FormTableName.Length > 0)
                                {
                                    generateFormTable.action = 2;
                                    generateFormTable.FormTableName = formData.FirstOrDefault().FormTableName;
                                }
                                else
                                    generateFormTable.action = 1;
                                generateFormTable.TopicId = topicId;
                                generateFormTable.formId = formId;
                                generateFormTable.topicName = topicParam.topicTitle;
                                generateFormTable.applicationId = data.applicationId;
                                generateFormTable.fields = resultColumnGenerate;

                                TopicFormDetailsDTO resultgenerateFormTable = await
                                GenerateDynamicFormResp(connectionString, generateFormTable);


                                Form_Fields_LogTable formLogData = new Form_Fields_LogTable();
                                formLogData.action = 1;
                                formLogData.log_ip_address = CommonFunctions.GetLocalIPAddress();
                                formLogData.log_form_Id = formId;
                                formLogData.log_user = data.created_by;
                                formLogData.created_by = data.created_by;
                                formLogData.log_form_configuration = data.fields;
                                await formBLL.ManageForm_Fields_LogBLL(connectionString, formLogData);

                            }
                        }
                    }
                    else
                    {
                        formData = await formBLL.ManageFormBLL(connectionString, data);

                        GenerateDynamicFormData totalRecordParam = new GenerateDynamicFormData();
                        totalRecordParam.action = 3;
                        if (formData != null && formData.Count() > 0)
                        {
                            if (data.action == 4)
                            {
                                TabulatorConfigurationsDTO tabuParam = new TabulatorConfigurationsDTO();
                                tabuParam.action = 5;
                                tabuParam.tabulatorID = "tabulator-persisrecords" + data.formId;
                                var tabConfigList = await formBLL.ManageTabulatorConfigBLL(connectionString, tabuParam);

                                if (tabConfigList != null)
                                {
                                    if (tabConfigList.Count() > 0)
                                    {
                                        tabConfigList.FirstOrDefault().configSettings = tabConfigList.FirstOrDefault().configSettings.Replace("created_at", "createdon");
                                        tabConfigList.FirstOrDefault().configSettings = tabConfigList.FirstOrDefault().configSettings.Replace("updated_at", "updatedon");


                                        formData.FirstOrDefault().tabulatorHeaderDetails = tabConfigList.FirstOrDefault();
                                    }
                                }
                            }
                            totalRecordParam.formId = formData.FirstOrDefault().formId;
                            if (data.action == 18)
                            {
                                GenerateDynamicFormData formDataToOne = new GenerateDynamicFormData();
                                formDataToOne.action = 4;
                                formDataToOne.formGroupKey = data.formGroupKey;
                                formDataToOne.Id = data.Id;
                                formDataToOne.currentFormType = data.currentFormType;
                                formDataToOne.topicId = data.topicId;
                                formDataToOne.formId = totalRecordParam.formId;
                                formDataToOne.formTableName = formData.FirstOrDefault().FormTableName;
                                //var dynamicList = await GenerateDynamicFormDataGetDetailsResp(connectionString, formDataToOne);
                                //formData.FirstOrDefault().FormDataToOneListDynamic = dynamicList;
                            }



                            if (formData.FirstOrDefault().FormTableName != null)
                            {
                                totalRecordParam.formTableName = formData.FirstOrDefault().FormTableName;
                                formData.FirstOrDefault().total_records = (await formBLL.GetDynamicFormDataTotalRecordBLL(connectionString, totalRecordParam)).totalRecords;
                            }
                            else
                            {
                                formData.FirstOrDefault().total_records = 0;
                            }
                        }
                    }


                }
                if (data.action == 1 || data.action == 2 || data.action == 3 || data.action == 4)
                {
                    CalenderSettingsConfigDTO param = new CalenderSettingsConfigDTO();
                    if (data.calenderSettingsList != null && data.calenderSettingsList.Count() > 0)
                    {

                        foreach (var settings in data.calenderSettingsList)
                        {
                            param = settings;
                            param.formId = data.formId != 0 ? data.formId : formData.FirstOrDefault().formId;
                            param.action = data.action;
                            await formBLL.ManageCalenderSettingsConfigBLL(connectionString, param);
                        }
                    }
                    else if (data.calenderSettingsList == null && data.action == 4)
                    {
                        if (formData.FirstOrDefault().currentFormType == 0)
                        {
                            Form_FieldsTable formFieldData = new Form_FieldsTable();
                            formFieldData.action = 9;
                            formFieldData.formId = data.formId;
                            var namefield = new Form_FieldsTable();
                            IEnumerable<Form_FieldsTable> formfields = await formBLL.ManageFormFieldsBLL(connectionString, formFieldData);
                            var formfieldsTemp = formfields.Where(c => c.fieldType != "hidden");
                            formfields = formfields.Where(c => c.fieldType != "hidden" && c.fieldType != "tabulator");
                            List<FieldsJSON> fieldsJSONlist = new List<FieldsJSON>();
                            formfields.ToList().ForEach(c => fieldsJSONlist.Add(JsonConvert.DeserializeObject<FieldsJSON>(c.fieldValidationRule)));
                            FormTable formParam = new FormTable();
                            if (fieldsJSONlist.Count() > 0)
                            {
                                var fieldsJSONlistFilter = fieldsJSONlist.Where(x => x.Referral_Forms != null).ToList();
                                if (fieldsJSONlistFilter != null)
                                {
                                    FormTable paramFormTable = new FormTable();
                                    paramFormTable.action = 4;
                                    foreach (var refForms in fieldsJSONlistFilter)
                                    {
                                        if (refForms.Referral_Forms != "")
                                        {

                                            formParam.action = 4;
                                            formParam.formId = Convert.ToInt32(refForms.Referral_Forms);
                                            var formDetails = (await formBLL.ManageFormBLL(connectionString, formParam)).FirstOrDefault();
                                            if (formDetails != null)
                                            {
                                                if (formDetails.currentFormType == 1)
                                                {
                                                    data.currentFormType = formDetails.currentFormType;
                                                    param.formId = formParam.formId;
                                                    param.action = data.action;
                                                    if (formData.Count() > 0)
                                                        formData.FirstOrDefault().calenderSettingsList = await formBLL.ManageCalenderSettingsConfigBLL(connectionString, param);
                                                    break;
                                                }
                                            }
                                        }
                                    }
                                }
                            }


                        }
                        else
                        {
                            param.formId = data.formId;
                            param.action = data.action;
                            if (formData.Count() > 0)
                                formData.FirstOrDefault().calenderSettingsList = await formBLL.ManageCalenderSettingsConfigBLL(connectionString, param);
                        }
                    }
                }
                return formData;
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        public async Task<IEnumerable<Users>> ManageUsersResp(string connectionString, Users data)
        {

            return await formBLL.ManageUserListBLL(connectionString, data);
        }
        public async Task<IEnumerable<Form_Roles>> ManageFormRolesResp(string connectionString, Form_Roles data)
        {

            IEnumerable<Form_Roles> resultData = null;
            try
            {
                if (data.action == 1 || data.action == 2 || data.action == 4)
                {
                    resultData = await formBLL.ManageFormRolesBLL(connectionString, data);

                    User_Group usergroup = new User_Group();
                    IEnumerable<User_Group> resUserGroup = null;
                    usergroup.action = 8;
                    usergroup.groupId = data.groupId;
                    resUserGroup = await formBLL.ManageUserGroupBLL(connectionString, usergroup);

                    if (resultData.Count() != resUserGroup.Count())
                    {

                        if (resUserGroup.Count() > 0 && resUserGroup != null)
                        {
                            Form_Roles param = new Form_Roles();
                            param.action = 1;
                            param.formId = data.formId;
                            foreach (var ugroup in resUserGroup)
                            {
                                if (ugroup.userId != 0)
                                {
                                    param.userId = ugroup.userId;
                                    param.role = ugroup.userRole;
                                    param.created_by = data.created_by;
                                    var result = await formBLL.ManageFormRolesBLL(connectionString, param);
                                }
                            }
                            resultData = await formBLL.ManageFormRolesBLL(connectionString, data);
                        }

                    }
                }
                else if (data.action == 5)
                {
                    resultData = await formBLL.ManageFormRolesBLL(connectionString, data);
                    if (resultData.Count() > 0)
                    {
                        IList<Form_Roles> tempList = resultData.ToList();
                        tempList.Add(new Form_Roles { formId = data.formId, role = resultData.FirstOrDefault().role, userId = data.userId, created_by = data.created_by });
                        resultData = tempList;
                    }
                    else
                    {
                        IList<Form_Roles> tempList = resultData.ToList();
                        if (data.userId == data.created_by)
                        {
                            tempList.Add(new Form_Roles { formId = data.formId, role = 3, userId = data.userId, created_by = data.created_by });
                        }
                        else
                        {
                            tempList.Add(new Form_Roles { formId = data.formId, role = 0, userId = data.userId, created_by = data.created_by });
                        }
                        resultData = tempList;
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return resultData;
        }
        public async Task<IEnumerable<Form_FieldsTable>> getFormFields(string connectionString, FormTable data)
        {
            try
            {
                IEnumerable<Form_FieldsTable> formData;
                formData = await formBLL.GetFormFieldsBll(connectionString, data);

                return formData;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public async Task<List<IDictionary<string, object>>> GenerateDynamicFormDataGetDetailsResp(string connectionString, GenerateDynamicFormData data)
        {
            List<IDictionary<string, object>> resultData = null;
            List<IDictionary<string, object>> multiFilterRecord = null;
            TopicFormDetailsDTO topicparam = new TopicFormDetailsDTO();
            topicparam.action = 1;
            topicparam.formId = data.formId;
            TopicFormDetailsDTO topicFormDetails = await formBLL.GetDynamiFormDetailsBLL(connectionString, topicparam);
            if (topicFormDetails != null)
            {
                if (topicFormDetails.FormTableName != null)
                {
                    data.formTableName = await GetTableName(topicFormDetails.formId);
                    topicFormDetails.FormTableName = data.formTableName;
                    data.topicId = topicFormDetails.TopicId;
                    Form_FieldsTable formFieldData = new Form_FieldsTable();
                    formFieldData.action = 9;
                    formFieldData.formId = topicparam.formId;
                    var namefield = new Form_FieldsTable();
                    IEnumerable<Form_FieldsTable> formfields = await formBLL.ManageFormFieldsBLL(connectionString, formFieldData);


                    FormTable formParam = new FormTable();
                    formParam.action = 4;
                    formParam.formId = topicparam.formId;
                    var formDetails1 = (await formBLL.ManageFormBLL(connectionString, formParam)).FirstOrDefault();
                    bool isTran = false;
                    if (formDetails1 != null)
                    {
                        if (formDetails1.formTag != "" && formDetails1.formTag != null)
                        {
                            if (formDetails1.formTag.ToLower().Contains("transaction"))
                            {
                                isTran = true;
                            }
                        }
                    }
                    var whereClourse = "";
                    var formfieldsTemp = formfields.Where(c => c.fieldType != "hidden");
                    formfields = formfields.Where(c => c.fieldType != "hidden" && c.fieldType != "tabulator");
                    List<FieldsJSON> fieldsJSONlist = new List<FieldsJSON>();
                    int calenderFormId = 0;
                    formfields.ToList().ForEach(c => fieldsJSONlist.Add(JsonConvert.DeserializeObject<FieldsJSON>(c.fieldValidationRule)));
                    var subQuery = "";
                    var subQueryColumn = "";
                    if (fieldsJSONlist.Count() > 0)
                    {
                        var fieldsJSONlistFilter = fieldsJSONlist.Where(x => x.Referral_Forms != null).ToList();
                        if (fieldsJSONlistFilter != null)
                        {
                            FormTable paramFormTable = new FormTable();
                            paramFormTable.action = 4;

                            foreach (var refForms in fieldsJSONlistFilter)
                            {
                                var whereClourse1 = "";
                                if (refForms.List_column1 == "Yes")
                                {
                                    if (refForms.Referral_Form_Fields_Value != null)
                                    {
                                        TopicFormDetailsDTO topicparam1 = new TopicFormDetailsDTO();
                                        topicparam1.action = 1;
                                        topicparam1.formId = Convert.ToInt32(refForms.Referral_Forms);
                                        TopicFormDetailsDTO topicFormDetails1 = await formBLL.GetDynamiFormDetailsBLL(connectionString, topicparam1);

                                        if (topicFormDetails1 != null)

                                        {
                                            topicFormDetails1.FormTableName = await GetTableName(topicFormDetails1.formId);
                                        }
                                        if (refForms.Referral_Form_Fields_Multiple != null && refForms.Referral_Form_Fields_Multiple != "" && isTran == true)
                                        {
                                            var list = refForms.Referral_Form_Fields_Multiple.Split(',');
                                            var displayField = "";
                                            ///displayField = topicFormDetails1.FormTableName + "." + refForms.Referral_Form_Fields;
                                            if (list.Count() > 0)
                                            {
                                                foreach (var mfield in list)
                                                {
                                                    displayField += "convert(nvarchar(max)," + topicFormDetails1.FormTableName + ".[" + mfield + "])+'#jMS#'+";
                                                }
                                                if (displayField.Length > 0)
                                                {
                                                    displayField = displayField.Substring(0, displayField.Length - 9);
                                                }
                                            }
                                            subQueryColumn += " " + displayField + " [" + refForms.name + "] ,";
                                        }
                                        else
                                        {
                                            if (refForms.type != "checkbox-group")
                                                subQueryColumn += " " + topicFormDetails1.FormTableName + ".[" + refForms.Referral_Form_Fields + "] [" + refForms.name + "] ,";

                                        }
                                        if (refForms.type != "checkbox-group")
                                            subQuery += " left join  " + topicFormDetails1.FormTableName + " on f.[" + refForms.name + "] = " + topicFormDetails1.FormTableName + ".[" + refForms.Referral_Form_Fields_Value + "]";
                                        if (refForms.type != "checkbox-group")
                                            subQueryColumn += " " + topicFormDetails1.FormTableName + ".[" + refForms.Referral_Form_Fields_Value + "] [" + refForms.name + "_Id]" + " ,";
                                        else
                                            subQueryColumn += " f.[" + refForms.name + "]  ,";

                                        if (data.filters != null)
                                            if (data.filters.Count > 0)
                                            {
                                                //foreach (var filtr in data.filters)
                                                // {

                                                var existFields = data.filters.Where(x => x.field == refForms.name.ToString()).FirstOrDefault();
                                                if (existFields != null)
                                                {
                                                    if (refForms.Referral_Forms != "" && isTran == true)
                                                    {
                                                        formParam.action = 4;
                                                        formParam.formId = Convert.ToInt32(refForms.Referral_Forms);
                                                        var formDetails = (await formBLL.ManageFormBLL(connectionString, formParam)).FirstOrDefault();
                                                        if (formDetails != null)
                                                        {
                                                            if (formDetails.currentFormType == 1)
                                                            {
                                                                var fieldSearch = topicFormDetails1.FormTableName + ".[start]";
                                                                var customWhere = CommonFunctions.generateHeaderFilterSearchQuery(fieldSearch, existFields.value);
                                                                if (customWhere != null && customWhere != "")
                                                                {
                                                                    whereClourse += " and ( " + customWhere;

                                                                }
                                                                fieldSearch = topicFormDetails1.FormTableName + ".[end]";
                                                                customWhere = CommonFunctions.generateHeaderFilterSearchQuery(fieldSearch, existFields.value);
                                                                if (customWhere != null && customWhere != "")
                                                                {
                                                                    whereClourse += " or " + customWhere + " ) ";

                                                                }
                                                            }
                                                            else
                                                            {
                                                                existFields.field = topicFormDetails1.FormTableName + ".[" + refForms.Referral_Form_Fields + "]";
                                                                var customWhere = CommonFunctions.generateHeaderFilterSearchQuery(existFields.field, existFields.value);
                                                                if (customWhere != null && customWhere != "")
                                                                {
                                                                    whereClourse += " and " + customWhere;

                                                                }
                                                            }
                                                        }
                                                    }
                                                    else
                                                    {

                                                        existFields.field = topicFormDetails1.FormTableName + ".[" + refForms.Referral_Form_Fields + "]";
                                                        var customWhere = CommonFunctions.generateHeaderFilterSearchQuery(existFields.field, existFields.value);
                                                        if (customWhere != null && customWhere != "")
                                                        {
                                                            whereClourse1 += " and " + customWhere;
                                                            whereClourse += " and " + customWhere;

                                                        }
                                                    }
                                                }

                                                //}
                                            }

                                        var indexData = formfields.Where(x => x.fieldName == refForms.name.ToString());
                                        formfields = formfields.Except(indexData).ToList();

                                    }
                                    subQuery += whereClourse1;
                                }
                                if (refForms.Referral_Forms != "")
                                {
                                    formParam.action = 4;
                                    formParam.formId = Convert.ToInt32(refForms.Referral_Forms);
                                    var formDetails = (await formBLL.ManageFormBLL(connectionString, formParam)).FirstOrDefault();
                                    if (formDetails != null)
                                    {
                                        if (formDetails.currentFormType == 1)
                                        {
                                            data.currentFormType = formDetails.currentFormType;
                                            calenderFormId = formParam.formId;
                                        }
                                    }
                                }
                            }
                            if (data.currentFormType == 1)
                            {
                                calenderFormId = data.formId;
                            }
                        }
                    }
                    var test = formfields.Where(x => x.fieldType != null && x.fieldType.ToLower().Contains("paypal")).FirstOrDefault();
                    var getAllFields1 = "f." + string.Join(",f.", formfields.Select(x => "[" + x.fieldName + "]").ToArray());
                    //var getAllFields = "f.Id,f.formGroupKey,f.formID,f.userID,f.Current_Status,f.cycle,f.MasterFormID,f.MasterFormRow,f.formRecordOrder,f.formRecordStatus,f.ApprovalStatus ,f.created_at,f.updated_at";
                    var getAllFields = "f.Id,f.createdon,f.updatedon";
                    if (test != null)
                    {
                        getAllFields = getAllFields + " ,f.transactionId,f.PaymentStatus,f.payment_date";

                    }
                    if (!String.IsNullOrEmpty(data.calFormId) || !String.IsNullOrEmpty(data.kanbanControl))
                    {
                        getAllFields = getAllFields + ", f.kanban_order";
                    }
                    if (subQueryColumn != "")
                    {
                        var temp = subQueryColumn + getAllFields;
                        getAllFields = temp;
                    }
                    if (data.action != 5 && data.action != 29 && data.action != 30)
                    {
                        if (data.action != 10 && data.action != 11 && data.action != 20 && data.action != 17)
                        {
                            if (data.currentFormType == 2)
                            {
                                data.action = 16;
                            }
                            else
                            {
                                if (data.Id == 0 && data.size != 0)
                                {
                                    data.action = 1;
                                }
                                else
                                {
                                    if (data.Id != 0)
                                    {

                                    }
                                    else
                                    {
                                        data.action = 2;
                                        if (data.Id == 0 && data.size == 0)
                                        {
                                            data.action = 1;
                                        }

                                    }
                                }
                            }

                            data.formTableColumnNameList = getAllFields + " , " + getAllFields1;
                            IEnumerable<FilterCriteriaConfig> filterResult = null;
                            FilterCriteriaConfig filterParam = new FilterCriteriaConfig();
                            filterParam.action = 8;
                            filterParam.formId = topicparam.formId;
                            filterParam.topicId = topicFormDetails.TopicId;
                            filterResult = await formBLL.ManageFilterCriteriaConfigBLL(connectionString, filterParam);
                            if (filterResult != null && filterResult.Count() > 0)
                            {
                                if (filterResult.Count() > 0)
                                {
                                    var Query = "";
                                    var SubQuery = "";
                                    bool isFormula = false;

                                    var whereClouseString = "";
                                    var totalKeys = "";
                                    var MainwhereClouseString = "";
                                    GenerateDynamicFormData newDatParam = new GenerateDynamicFormData();
                                    newDatParam = data;
                                    var currentFormFieldslist = new Dictionary<string, string>();
                                    foreach (var filter in filterResult)
                                    {
                                        var formulaString = "";
                                        var tempRecordFilter = JsonConvert.DeserializeObject<Dictionary<string, object>[]>(filter.recordFilters);
                                        if (tempRecordFilter != null)
                                        {
                                            formulaString = "";
                                            foreach (var tempFilter in tempRecordFilter)
                                            {



                                                var currentFormKeys = tempFilter.Where(x => x.Key == "currentFormKeys").FirstOrDefault().Value;
                                                if (currentFormKeys != null)
                                                    totalKeys += currentFormKeys.ToString() + ",";
                                                var targetformCriteriaConfigWhereClouse = "";
                                                if (tempFilter.Where(x => x.Key == "targetformCriteriaConfig").FirstOrDefault().Value != null)
                                                {
                                                    var listFilter = tempFilter.Where(x => x.Key == "targetformCriteriaConfig").FirstOrDefault().Value.ToString();
                                                    string[] arrayString = listFilter.Replace(Environment.NewLine, string.Empty).Split(',');
                                                    foreach (var filterId in arrayString)
                                                    {
                                                        IEnumerable<FilterCriteriaConfig> filterResult1 = null;
                                                        FilterCriteriaConfig filterParam1 = new FilterCriteriaConfig();
                                                        filterParam1.action = 6;
                                                        filterParam1.Id = Convert.ToInt32(filterId);
                                                        filterResult1 = await formBLL.ManageFilterCriteriaConfigBLL(connectionString, filterParam1);
                                                        foreach (var filter1 in filterResult1)
                                                        {
                                                            var tempRecordFilter1 = JsonConvert.DeserializeObject<Dictionary<string, object>[]>(filter1.recordFilters);
                                                            if (tempRecordFilter1 != null)
                                                            {
                                                                foreach (var tempFilter1 in tempRecordFilter1)
                                                                {
                                                                    if (tempFilter1.Where(x => x.Key == "query").FirstOrDefault().Value != null)
                                                                    {
                                                                        var query = tempFilter1.Where(x => x.Key == "query").FirstOrDefault().Value;
                                                                        targetformCriteriaConfigWhereClouse += query + " AND ";
                                                                    }
                                                                }

                                                            }

                                                        }



                                                    }
                                                }
                                                if (targetformCriteriaConfigWhereClouse != "")
                                                {
                                                    formulaString += getQueryForFilter(",  (select  ", tempFilter, formfields, topicFormDetails);
                                                    targetformCriteriaConfigWhereClouse = targetformCriteriaConfigWhereClouse.Substring(0, targetformCriteriaConfigWhereClouse.Length - 4);
                                                    var exist = "";
                                                    if (currentFormKeys != "")
                                                    {
                                                        var listcurrentFormKeys = currentFormKeys.ToString().Split(',');

                                                        foreach (var key in listcurrentFormKeys)
                                                        {
                                                            exist += " and " + key + "  = f." + key;
                                                        }
                                                        formulaString = formulaString + "  from  " + topicFormDetails.FormTableName + " where " + targetformCriteriaConfigWhereClouse + exist;
                                                    }
                                                    else
                                                    {
                                                        formulaString = formulaString + "  from  " + topicFormDetails.FormTableName + " where " + targetformCriteriaConfigWhereClouse;
                                                    }
                                                    var currentFormFields = tempFilter.Where(x => x.Key == "field").FirstOrDefault().Value;
                                                    formulaString += " ) " + currentFormFields + "  ";
                                                    var indexData = formfields.Where(x => x.fieldName == currentFormFields.ToString());
                                                    formfields = formfields.Except(indexData).ToList();
                                                }
                                                if (tempFilter.Where(x => x.Key == "query").FirstOrDefault().Value != null)
                                                {
                                                    var query = tempFilter.Where(x => x.Key == "query").FirstOrDefault().Value;
                                                    MainwhereClouseString += query + " AND ";
                                                }
                                                getAllFields1 = string.Join(",", formfields.Select(x => x.fieldName).ToArray());
                                            }

                                            if (formulaString != "")
                                            {
                                                formulaString = formulaString.Substring(0, formulaString.Length - 2);
                                                SubQuery = formulaString;
                                            }
                                        }

                                    }



                                    if (MainwhereClouseString != "")
                                    {
                                        if (data.Id != 0)
                                        {
                                            MainwhereClouseString += "Id = " + data.Id + " AND ";
                                        }
                                        MainwhereClouseString = MainwhereClouseString.Substring(0, MainwhereClouseString.Length - 4);
                                        Query = "select " + getAllFields + " , " + getAllFields1 + " " + SubQuery + "  from " + topicFormDetails.FormTableName + " f where " + MainwhereClouseString + " ";
                                    }
                                    else
                                    {
                                        if (totalKeys != "")
                                        {

                                        }
                                        if (data.Id != 0)
                                        {
                                            MainwhereClouseString += "  where Id = " + data.Id + "  ";
                                            Query = "select " + getAllFields + " , " + getAllFields1 + " " + SubQuery + "  from " + topicFormDetails.FormTableName + " f " + MainwhereClouseString;
                                        }
                                        else
                                        {
                                            Query = "select " + getAllFields + " , " + getAllFields1 + " " + SubQuery + "  from " + topicFormDetails.FormTableName + " f ";
                                        }

                                    }
                                    // var whereClourse = "";
                                    var sortClourse = "";
                                    if (data.sorters != null)
                                        if (data.sorters.Count > 0)
                                        {
                                            foreach (var srt in data.sorters)
                                            {
                                                sortClourse += srt.field + " " + srt.dir;
                                            }
                                        }
                                    if (data.filters != null)
                                        if (data.filters.Count > 0)
                                        {
                                            foreach (var filtr in data.filters)
                                            {
                                                var existFields = formfields.Where(x => x.fieldName == filtr.field.ToString()).FirstOrDefault();
                                                if (existFields != null)
                                                {
                                                    var customWhere = CommonFunctions.generateHeaderFilterSearchQuery(filtr.field, filtr.value);
                                                    if (customWhere != null && customWhere != "")
                                                        whereClourse += customWhere + " and ";
                                                }
                                            }
                                        }
                                    if (data.filter != null)
                                        if (data.filter.value != "" && data.filter.value != null)
                                        {
                                            var x = "";
                                            x = data.filter.value;
                                            var customWhere = "";
                                            data.filter.field = data.filter.field.Contains('-') ? '[' + data.filter.field + ']' : data.filter.field;
                                            if (int.TryParse(x, out int output))
                                            {
                                                customWhere += data.filter.field + " " + data.filter.type + " " + output;
                                            }
                                            else
                                            {
                                                if (x != "")
                                                {
                                                    if (data.filter.type == "=")
                                                        customWhere += data.filter.field + " " + data.filter.type + " '" + x + "'";
                                                    else
                                                        customWhere += data.filter.field + " " + data.filter.type + " '%" + x + "%'";
                                                }
                                            }

                                            whereClourse += customWhere + " and ";
                                        }
                                    if (sortClourse.Length < 2)
                                    {
                                        sortClourse = " formRecordOrder ";
                                    }
                                    if (whereClourse.Length > 1)
                                    {
                                        whereClourse = whereClourse.Substring(0, whereClourse.Length - 4);
                                        Query = "declare @PageSize int=" + data.size + ",  @PageNumber int=" + data.page + " ;with formdata as ( " + Query + " ) Select COUNT(*) OVER() total_records,@PageSize size, @PageNumber as 'page',*from formdata  where " + whereClourse + " ORDER BY  " + sortClourse + " OFFSET @PageSize * (@PageNumber - 1) ROWS FETCH NEXT @PageSize ROWS ONLY OPTION(RECOMPILE); ";
                                    }
                                    else
                                    {
                                        Query = "declare @PageSize int=" + data.size + ",  @PageNumber int=" + data.page + " ;with formdata as ( " + Query + " ) Select COUNT(*) OVER() total_records,@PageSize size, @PageNumber as 'page',*from formdata ORDER BY  " + sortClourse + " OFFSET @PageSize * (@PageNumber - 1) ROWS FETCH NEXT @PageSize ROWS ONLY OPTION(RECOMPILE); ";
                                    }
                                    newDatParam.action = 15;
                                    newDatParam.Query = Query;

                                    multiFilterRecord = await formBLL.GenerateDynamicFormDataGetDetailsBLL(connectionString, newDatParam);

                                    if (multiFilterRecord != null && multiFilterRecord.Count() > 0)
                                    {

                                        foreach (var dKey in multiFilterRecord)
                                        {
                                            if (dKey.Where(x => x.Key.Contains("number") == true).FirstOrDefault().Value != null)
                                            {
                                                var numberList = dKey.Where(x => x.Key.Contains("number") == true).ToList();
                                                foreach (var numberKey in numberList)
                                                {
                                                    var tempKey = numberKey.Key;
                                                    var val = numberKey.Value;
                                                    int tempVal;
                                                    if (int.TryParse(val.ToString(), out tempVal))
                                                        dKey[tempKey.ToString().Trim()] = tempVal;
                                                }
                                            }
                                            if (dKey.Where(x => x.Key == "created_at").FirstOrDefault().Value != null)
                                            {
                                                var val = dKey.Where(x => x.Key == "created_at").FirstOrDefault().Value.ToString();
                                                DateTime tempVal;
                                                string format = "yyyy/mm/dd HH:MM";
                                                if (DateTime.TryParseExact(val.ToString(), format, System.Globalization.CultureInfo.InvariantCulture, System.Globalization.DateTimeStyles.None, out tempVal))
                                                    dKey["created_at"] = tempVal.ToShortDateString();

                                            }
                                            if (dKey.Where(x => x.Key == "updated_at").FirstOrDefault().Value != null)
                                            {
                                                var val = dKey.Where(x => x.Key == "updated_at").FirstOrDefault().Value.ToString();
                                                DateTime tempVal;
                                                string format = "yyyy/mm/dd HH:MM";
                                                if (DateTime.TryParseExact(val.ToString(), format, System.Globalization.CultureInfo.InvariantCulture, System.Globalization.DateTimeStyles.None, out tempVal))
                                                    dKey["updated_at"] = tempVal.ToShortDateString();

                                            }
                                        }

                                    }
                                    resultData = multiFilterRecord;
                                }
                            }
                            else
                            {
                                //var whereClourse = "";
                                var sortClourse = "";
                                if (data.sorters != null)
                                    if (data.sorters.Count > 0)
                                    {
                                        foreach (var srt in data.sorters)
                                        {
                                            if (srt.field == "end")
                                                sortClourse += "[" + srt.field + "] " + srt.dir;
                                            else
                                                sortClourse += "[" + srt.field + "] " + srt.dir;
                                        }
                                    }
                                if (data.filters != null)
                                    if (data.filters.Count > 0)
                                    {
                                        int refCount = 0;
                                        IEnumerable<CalenderSettingsConfigDTO> calenderSettingsResult = null;
                                        if (subQuery == "" && refCount > 0)
                                            subQuery = " inner join form_calenderreferrence fcr on f.formGroupKey = fcr.formgroupkey ";
                                        else if (calenderFormId != 0)
                                            subQuery += "  inner join form_calenderreferrence fcr on f.formGroupKey = fcr.formgroupkey  ";
                                        foreach (var filtr in data.filters)
                                        {
                                            var customWhere = "";
                                            if (filtr.value != "" && filtr.value != null)
                                            {
                                                if (filtr.value.Contains(" CONVERT(VARCHAR(") || filtr.value.Contains("CONVERT(VARCHAR("))
                                                {
                                                    whereClourse += " and " + filtr.field + " " + filtr.type + " " + filtr.value + " ";
                                                }
                                                else
                                                {
                                                    var existFields = formfields.Where(x => x.fieldName == filtr.field.ToString()).FirstOrDefault();
                                                    if (existFields != null)
                                                    {
                                                        if (existFields.fieldType == "date")
                                                        {
                                                            if (existFields.fieldTypes == "time_picker")
                                                            {
                                                                customWhere = CommonFunctions.generateHeaderFilterSearchQuery(filtr.field, filtr.value);
                                                            }
                                                            else
                                                            {
                                                                if (filtr.value.Length == 7)
                                                                {

                                                                    customWhere = " month([" + filtr.field + "]) = month('" + Convert.ToDateTime(filtr.value).ToString("MM-dd-yyyy") + "') and year([" + filtr.field + "]) = year('" + Convert.ToDateTime(filtr.value).ToString("MM-dd-yyyy") + "') ";

                                                                }
                                                                else if (filtr.value.Length == 4)
                                                                {
                                                                    customWhere = " year([" + filtr.field + "]) = year('" + "01-01-" + filtr.value + "') ";

                                                                }
                                                                else if (filtr.value.Length == 5)
                                                                {
                                                                    customWhere = " day([" + filtr.field + "]) = day('" + Convert.ToDateTime(filtr.value).ToString("MM-dd-yyyy") + "') and month([" + filtr.field + "]) = month('" + Convert.ToDateTime(filtr.value).ToString("MM-dd-yyyy") + "') ";

                                                                }
                                                                else if (filtr.value.Length == 2)
                                                                {
                                                                    customWhere = " day([" + filtr.field + "]) = day('" + Convert.ToDateTime(filtr.value).ToString("MM-dd-yyyy") + "') ";

                                                                }
                                                                else if (filtr.value.Length == 10)
                                                                {
                                                                    customWhere = " day([" + filtr.field + "]) = day('" + Convert.ToDateTime(filtr.value).ToString("MM-dd-yyyy") + "') and month([" + filtr.field + "]) = month('" + Convert.ToDateTime(filtr.value).ToString("MM-dd-yyyy") + "') and year([" + filtr.field + "]) = year('" + Convert.ToDateTime(filtr.value).ToString("MM-dd-yyyy") + "') ";

                                                                }
                                                            }
                                                        }
                                                        else
                                                        {
                                                            customWhere = CommonFunctions.generateHeaderFilterSearchQuery(filtr.field, filtr.value);
                                                        }
                                                    }
                                                    else if (filtr.field.ToString() == "created_at" || filtr.field.ToString() == "updated_at")
                                                    {
                                                        if (filtr.value.Length == 7)
                                                        {

                                                            customWhere = " month(f.[" + filtr.field + "]) = month('" + Convert.ToDateTime(filtr.value).ToString("MM-dd-yyyy") + "') and year(f.[" + filtr.field + "]) = year('" + Convert.ToDateTime(filtr.value).ToString("MM-dd-yyyy") + "') ";

                                                        }
                                                        else if (filtr.value.Length == 4)
                                                        {
                                                            customWhere = " year(f.[" + filtr.field + "]) = year('" + "01-01-" + filtr.value + "') ";

                                                        }
                                                        else if (filtr.value.Length == 5)
                                                        {
                                                            customWhere = " day(f.[" + filtr.field + "]) = day('" + Convert.ToDateTime(DateTime.Now.ToString("yyyy") + "-" + filtr.value).ToString("MM-dd-yyyy") + "') and month(f.[" + filtr.field + "]) = month('" + Convert.ToDateTime(DateTime.Now.ToString("yyyy") + "-" + filtr.value).ToString("MM-dd-yyyy") + "') ";

                                                        }
                                                        else if (filtr.value.Length == 2)
                                                        {
                                                            customWhere = " day(f.[" + filtr.field + "]) = day('" + Convert.ToDateTime(filtr.value).ToString("MM-dd-yyyy") + "') ";

                                                        }
                                                        else if (filtr.value.Length == 10)
                                                        {
                                                            customWhere = " day(f.[" + filtr.field + "]) = day('" + Convert.ToDateTime(filtr.value).ToString("MM-dd-yyyy") + "') and month(f.[" + filtr.field + "]) = month('" + Convert.ToDateTime(filtr.value).ToString("MM-dd-yyyy") + "') and year(f.[" + filtr.field + "]) = year('" + Convert.ToDateTime(filtr.value).ToString("MM-dd-yyyy") + "') ";

                                                        }
                                                    }
                                                    else
                                                    {
                                                        if (filtr.field != "" && filtr.field != null)
                                                        {
                                                            if (filtr.field != "")
                                                            {
                                                                if (filtr.field.Contains("referrences_"))
                                                                {
                                                                    var list = filtr.field.Split('_');
                                                                    if (list.Count() > 0)
                                                                    {
                                                                        data.calFormId = list[1];
                                                                    }
                                                                }
                                                                else
                                                                {
                                                                    data.calFormId = "0";
                                                                }
                                                            }
                                                            TopicFormDetailsDTO topicparam1 = new TopicFormDetailsDTO();
                                                            topicparam1.action = 1;
                                                            topicparam1.formId = Convert.ToInt32(data.calFormId);

                                                            if (data.currentFormType == 1 && topicparam1.formId != 0 || isTran == true)
                                                            {

                                                                /*calender settings*/
                                                                CalenderSettingsConfigDTO param = new CalenderSettingsConfigDTO();
                                                                if (calenderFormId != 0)
                                                                    param.formId = calenderFormId;
                                                                else
                                                                    param.formId = data.formId;
                                                                param.action = 4;
                                                                if (calenderSettingsResult == null)
                                                                    calenderSettingsResult = await formBLL.ManageCalenderSettingsConfigBLL(connectionString, param);

                                                                /*Get calender event details*/

                                                                if (calenderSettingsResult != null)
                                                                {
                                                                    if (topicparam1.formId != 0)
                                                                    {
                                                                        var existsResource = calenderSettingsResult.Where(y => y.resourceForm == topicparam1.formId).FirstOrDefault();
                                                                        if (existsResource != null)
                                                                        {
                                                                            TopicFormDetailsDTO topicFormDetails1 = await formBLL.GetDynamiFormDetailsBLL(connectionString, topicparam1);
                                                                            subQuery += " left join " + topicFormDetails1.FormTableName + " f" + refCount + " on f" + refCount + ".Id = fcr.referrenceId and f" + refCount + ".formID=fcr.referrenceFormId ";
                                                                            var tempField = "";
                                                                            var getParam = "";
                                                                            if (existsResource.majorGroup.ToString() == "[]")
                                                                            {
                                                                                getParam = existsResource.minorGroup;
                                                                                if (getParam != "")
                                                                                {
                                                                                    if (filtr.type == "=")
                                                                                        customWhere += " LOWER(f" + refCount + "." + getParam + ")" + " " + filtr.type + " LOWER('" + filtr.value + "') ";
                                                                                    else
                                                                                        customWhere += " LOWER(f" + refCount + "." + getParam + ")" + " " + filtr.type + " LOWER('%" + filtr.value + "%') ";
                                                                                    customWhere = " ( " + customWhere + " ) ";
                                                                                }
                                                                            }
                                                                            else
                                                                            {
                                                                                if (existsResource.majorGroup.Contains("["))
                                                                                {
                                                                                    getParam = existsResource.majorGroup.Replace("[", "").Replace("]", "");
                                                                                    if (getParam.Contains(","))
                                                                                    {

                                                                                        var list = getParam.Split(',');
                                                                                        getParam = list[0].Replace("\"", " ");
                                                                                        if (filtr.type == "=")
                                                                                        {
                                                                                            if (getParam != "")
                                                                                                customWhere += " LOWER(f" + refCount + "." + getParam + ")" + " " + filtr.type + " LOWER('" + filtr.value + "') ";
                                                                                            if (existsResource.minorGroup != "")
                                                                                            {
                                                                                                if (getParam != "")
                                                                                                    customWhere += " or LOWER(f" + refCount + "." + existsResource.minorGroup + ")" + " " + filtr.type + " LOWER('" + filtr.value + "') ";
                                                                                                else
                                                                                                    customWhere += " LOWER(f" + refCount + "." + existsResource.minorGroup + ")" + " " + filtr.type + " LOWER('" + filtr.value + "') ";

                                                                                            }
                                                                                            customWhere = " ( " + customWhere + " ) ";
                                                                                        }
                                                                                        else
                                                                                        {
                                                                                            if (getParam != "")
                                                                                                customWhere += " LOWER(f" + refCount + "." + getParam + ")" + " " + filtr.type + " LOWER('%" + filtr.value + "%') ";
                                                                                            if (existsResource.minorGroup != "")
                                                                                            {
                                                                                                if (getParam != "")
                                                                                                    customWhere += " or LOWER(f" + refCount + "." + existsResource.minorGroup + ")" + " " + filtr.type + " LOWER('%" + filtr.value + "%') ";
                                                                                                else
                                                                                                    customWhere += " LOWER(f" + refCount + "." + existsResource.minorGroup + ")" + " " + filtr.type + " LOWER('%" + filtr.value + "%') ";
                                                                                                customWhere = " ( " + customWhere + " ) ";

                                                                                            }
                                                                                        }
                                                                                    }
                                                                                    else
                                                                                    {
                                                                                        getParam = getParam.Replace("[", "").Replace("]", "");
                                                                                        getParam = getParam.Replace("\"", " ");
                                                                                        getParam = getParam.Trim();
                                                                                        if (data.filter.type == "=")
                                                                                        {
                                                                                            if (getParam != "")
                                                                                                customWhere += " LOWER(f" + refCount + "." + getParam + ")" + " " + filtr.type + " LOWER('" + filtr.value + "') ";
                                                                                            if (existsResource.minorGroup != "")
                                                                                            {
                                                                                                if (getParam != "")
                                                                                                    customWhere += " or LOWER(f" + refCount + "." + existsResource.minorGroup + ")" + " " + filtr.type + " LOWER('" + filtr.value + "') ";
                                                                                                else
                                                                                                    customWhere += " LOWER(f" + refCount + "." + existsResource.minorGroup + ")" + " " + filtr.type + " LOWER('" + filtr.value + "') ";

                                                                                            }
                                                                                            customWhere = " ( " + customWhere + " ) ";
                                                                                        }
                                                                                        else
                                                                                        {
                                                                                            if (getParam != "")
                                                                                                customWhere += " LOWER(f" + refCount + "." + getParam + ")" + " " + filtr.type + " LOWER('%" + filtr.value + "%') ";
                                                                                            if (existsResource.minorGroup != "")
                                                                                            {
                                                                                                if (getParam != "")
                                                                                                    customWhere += " or LOWER(f" + refCount + "." + existsResource.minorGroup + ")" + " " + filtr.type + " LOWER('%" + filtr.value + "%') ";
                                                                                                else
                                                                                                    customWhere += " LOWER(f" + refCount + "." + existsResource.minorGroup + ")" + " " + filtr.type + " LOWER('%" + filtr.value + "%') ";

                                                                                            }
                                                                                            customWhere = " ( " + customWhere + " ) ";
                                                                                        }

                                                                                    }
                                                                                }
                                                                                else
                                                                                {
                                                                                    getParam = existsResource.minorGroup;
                                                                                    if (existsResource.minorGroup != "")
                                                                                    {
                                                                                        if (filtr.type == "=")
                                                                                            customWhere += " LOWER(f" + refCount + "." + existsResource.minorGroup + ")" + " " + filtr.type + " LOWER('" + filtr.value + "') ";
                                                                                        else
                                                                                            customWhere += " LOWER(f" + refCount + "." + existsResource.minorGroup + ")" + " " + filtr.type + " LOWER('%" + filtr.value + "%') ";
                                                                                        customWhere = " ( " + customWhere + " ) ";
                                                                                    }
                                                                                }
                                                                            }

                                                                        }
                                                                    }
                                                                }
                                                            }

                                                            else
                                                            {
                                                                if (subQueryColumn == "" && data.currentFormType != 1)
                                                                    subQuery = "";
                                                            }


                                                        }
                                                    }
                                                    if (customWhere != null && customWhere != "" && customWhere.Length > 0)
                                                    {
                                                        whereClourse += " and " + customWhere;
                                                        refCount++;

                                                    }
                                                }
                                            }
                                        }
                                    }
                                if (sortClourse.Length < 2)
                                {
                                    sortClourse = " formRecordOrder ";
                                }
                                if (data.action == 1)
                                {
                                    data.action = 15;
                                    if (data.filter != null)
                                        if (data.filter.value != "" && data.filter.value != null)
                                        {
                                            var x = "";
                                            x = data.filter.value;
                                            var customWhere = "";
                                            data.filter.field = data.filter.field.Contains('-') ? '[' + data.filter.field + ']' : data.filter.field;
                                            if (int.TryParse(x, out int output))
                                            {
                                                customWhere += data.filter.field + " " + data.filter.type + " " + output;
                                            }
                                            else
                                            {
                                                if (x != "")
                                                {
                                                    DateTime dDate;
                                                    if (DateTime.TryParse(data.filter.value, out dDate))
                                                    {
                                                        String.Format("{0:d/MM/yyyy}", dDate);
                                                        if (data.filter.type == "like")
                                                        {
                                                            customWhere += " CONVERT(VARCHAR(10), CONVERT(DATETIME, [" + data.filter.field + "], 0), 126) like N'%' " +
                                                                " + CONVERT(VARCHAR(10), CONVERT(DATETIME, '" + data.filter.value + "', 0), 126) + ' %' ";
                                                        }
                                                        else
                                                        {
                                                            customWhere += " CONVERT(VARCHAR(10), CONVERT(DATETIME, [" + data.filter.field + "], 0), 126) " + data.filter.type + "  " +
                                                             " + CONVERT(VARCHAR(10), CONVERT(DATETIME, '" + data.filter.value + "', 0), 126)  ";
                                                        }
                                                    }
                                                    else
                                                    {
                                                        if (data.calFormId != "" && data.calFormId != null)
                                                        {
                                                            if (data.filter.field != "")
                                                            {
                                                                if (data.filter.field.Contains("form_"))
                                                                {
                                                                    var list = data.filter.field.Split('_');
                                                                    if (list.Count() > 0)
                                                                    {
                                                                        data.calFormId = list[1];
                                                                    }
                                                                }
                                                            }
                                                            TopicFormDetailsDTO topicparam1 = new TopicFormDetailsDTO();
                                                            topicparam1.action = 1;
                                                            topicparam1.formId = Convert.ToInt32(data.calFormId);
                                                            IEnumerable<CalenderSettingsConfigDTO> calenderSettingsResult = null;
                                                            if (data.currentFormType == 1)
                                                            {
                                                                /*calender settings*/
                                                                CalenderSettingsConfigDTO param = new CalenderSettingsConfigDTO();
                                                                param.formId = data.formId;
                                                                param.action = 4;
                                                                calenderSettingsResult = await formBLL.ManageCalenderSettingsConfigBLL(connectionString, param);

                                                                /*Get calender event details*/
                                                            }
                                                            if (calenderSettingsResult != null)
                                                            {
                                                                var existsResource = calenderSettingsResult.Where(y => y.resourceForm == topicparam1.formId).FirstOrDefault();
                                                                if (existsResource != null)
                                                                {
                                                                    TopicFormDetailsDTO topicFormDetails1 = await formBLL.GetDynamiFormDetailsBLL(connectionString, topicparam1);
                                                                    subQuery += " inner join form_calenderreferrence f1 on f.formGroupKey = f1.formgroupkey " +
                                                                        "   inner join " + topicFormDetails1.FormTableName + " f3 on f3.Id = f1.referrenceId and f3.formID=f1.referrenceFormId ";
                                                                    var tempField = "";
                                                                    var getParam = "";
                                                                    if (existsResource.majorGroup.ToString() == "[]")
                                                                    {
                                                                        getParam = existsResource.minorGroup;
                                                                    }
                                                                    else
                                                                    {
                                                                        if (existsResource.majorGroup.Contains("["))
                                                                        {
                                                                            getParam = existsResource.majorGroup.Replace("[", "").Replace("]", "");
                                                                            if (getParam.Contains(","))
                                                                            {
                                                                                var list = getParam.Split(',');
                                                                                getParam = list[0].Replace("\"", " ");
                                                                                if (data.filter.type == "=")
                                                                                {
                                                                                    customWhere += " LOWER(f3." + getParam + ")" + " " + data.filter.type + " LOWER('" + x + "') ";
                                                                                    if (existsResource.minorGroup != "")
                                                                                        customWhere += " or LOWER(f3." + existsResource.minorGroup + ")" + " " + data.filter.type + " LOWER('" + x + "') ";
                                                                                    customWhere = " ( " + customWhere + " ) ";
                                                                                }
                                                                                else
                                                                                {
                                                                                    customWhere += " LOWER(f3." + getParam + ")" + " " + data.filter.type + " LOWER('%" + x + "%') ";
                                                                                    if (existsResource.minorGroup != "")
                                                                                        customWhere += " or LOWER(f3." + existsResource.minorGroup + ")" + " " + data.filter.type + " LOWER('%" + x + "%') ";
                                                                                    customWhere = " ( " + customWhere + " ) ";
                                                                                }
                                                                            }
                                                                            else
                                                                            {
                                                                                getParam = getParam.Replace("[", "").Replace("]", "");
                                                                                getParam = getParam.Replace("\"", " ");
                                                                                getParam = getParam.Trim();
                                                                                if (data.filter.type == "=")
                                                                                {
                                                                                    customWhere += " LOWER(f3." + getParam + ")" + " " + data.filter.type + " LOWER('" + x + "') ";
                                                                                    if (existsResource.minorGroup != "")
                                                                                        customWhere += " or LOWER(f3." + existsResource.minorGroup + ")" + " " + data.filter.type + " LOWER('" + x + "') ";
                                                                                    customWhere = " ( " + customWhere + " ) ";
                                                                                }
                                                                                else
                                                                                {
                                                                                    customWhere += " LOWER(f3." + getParam + ")" + " " + data.filter.type + " LOWER('%" + x + "%') ";
                                                                                    if (existsResource.minorGroup != "")
                                                                                        customWhere += " or LOWER(f3." + existsResource.minorGroup + ")" + " " + data.filter.type + " LOWER('%" + x + "%') ";
                                                                                    customWhere = " ( " + customWhere + " ) ";
                                                                                }

                                                                            }
                                                                        }
                                                                        else
                                                                        {
                                                                            getParam = existsResource.minorGroup;
                                                                            if (existsResource.minorGroup != "")
                                                                            {
                                                                                if (data.filter.type == "=")
                                                                                    customWhere += " LOWER(f3." + existsResource.minorGroup + ")" + " " + data.filter.type + " LOWER('" + x + "') ";
                                                                                else
                                                                                    customWhere += " LOWER(f3." + existsResource.minorGroup + ")" + " " + data.filter.type + " LOWER('%" + x + "%') ";
                                                                                customWhere = " ( " + customWhere + " ) ";
                                                                            }
                                                                        }
                                                                    }


                                                                }
                                                            }
                                                        }
                                                        else
                                                        {
                                                            if (data.filter.type == "=")
                                                                customWhere += data.filter.field + " " + data.filter.type + " '" + x + "'";
                                                            else
                                                                customWhere += data.filter.field + " " + data.filter.type + " '%" + x + "%'";
                                                        }
                                                    }

                                                }
                                            }

                                            whereClourse += " and " + customWhere;
                                            if (!String.IsNullOrEmpty(data.startday) && !String.IsNullOrEmpty(data.endday))
                                            {
                                                whereClourse += " and ((CONVERT(VARCHAR(10), CONVERT(DATETIME, f.[" + data.kanbanControl + "],0),126) >= CONVERT(VARCHAR(10), " +
                 "CONVERT(DATETIME, '" + data.startday + "', 0), 126)) " +

                                                            " AND (  CONVERT(VARCHAR(10), CONVERT(DATETIME, f.[" + data.kanbanControl + "], 0), 126) <= CONVERT(VARCHAR(10)," +
                 "CONVERT(DATETIME, 'f.[" + data.endday + "]', 0), 126)))";
                                            }
                                        }


                                    if (data.size != 0)
                                    {
                                        var getAllFields_all = getAllFields;
                                        if (getAllFields1 != "")
                                        {
                                            if (getAllFields1.Length > 2)
                                                getAllFields_all = getAllFields + " ," + getAllFields1;
                                            else
                                                getAllFields_all = " f.*";
                                        }
                                        if (whereClourse.Length > 1)
                                        {

                                            if (!String.IsNullOrEmpty(data.calFormId))
                                            {
                                                isTran = true;
                                            }
                                            data.Query = " declare @PageSize int=" + data.size + " ,  @PageNumber int= " + data.page + " ; with formdata as ( select distinct " + getAllFields_all + " from  " + data.formTableName + "   f " +
                                                " " + subQuery +
                                                " where f.IsDeleted=0 OR f.IsDeleted is NULL " + whereClourse + " ) Select COUNT(*) OVER() total_records,@PageSize size, @PageNumber as 'page',* from formdata  ORDER BY " + sortClourse + " OFFSET @PageSize * (@PageNumber - 1) ROWS   FETCH NEXT @PageSize ROWS ONLY OPTION(RECOMPILE);";
                                        }
                                        else
                                        {
                                            //            if (data.currentFormType == 1 && isTran == false)
                                            //            {
                                            //                // if (data.currentFormType == 1 || isTran == true)
                                            //                data.Query = "execute('declare @PageSize int=" + data.size + " ,  @PageNumber int= " + data.page + ";DECLARE @retval nvarchar(max);       DECLARE @sQuery nvarchar(max); DECLARE @ParmDefinition nvarchar(max);                           DECLARE @customTitleQuery nvarchar(max);                         " +
                                            //                    "  IF OBJECT_ID(N''tempdb..#temptable'') IS NOT NULL  BEGIN DROP TABLE #temptable END   ;with cte1 as( select distinct  f.*,f.resources ''resourceId''  ,  " +
                                            //                    "  (dbo.[GetSubQueryCalender](f.formGroupKey)) customTitle,   " +
                                            //                    "(  select STUFF((SELECT '','' + convert(nvarchar, f2.referrenceFormId) from form_calenderreferrence f2     where f2.formgroupkey = f.formGroupKey  FOR XML PATH('''')), 1, 1, '''')   ) customForms  ," +
                                            //                    " (  select STUFF((SELECT '','' + convert(nvarchar, f2.referrenceId) from form_calenderreferrence f2   " +
                                            //                    "   where f2.formgroupkey = f.formGroupKey   FOR XML PATH('''')), 1, 1, '''')   ) customFormIds,  '''' referrences_1,  '''' referrences_2,  '''' referrences_3   " +
                                            //                    "  from  " + data.formTableName + " f  "+ subQuery +  " where f.formid = "+data.formId+" ) ," +
                                            //                    "cte2 as ( select ROW_NUMBER() OVER(ORDER BY Id) " +
                                            //" ROWNUMBER , *from cte1 )  select* into #temptable from cte2     declare @counter int= 0, @c int= 1; " +
                                            //  "  select @counter = (select count(1) from #temptable)	while @c <= @counter    begin    select @customTitleQuery " +
                                            //   " = customTitle from #temptable where ROWNUMBER=@c;	SET @sQuery= '' " +
                                            //  " select @retvalOUT = ('' + @customTitleQuery + '')''    SET @ParmDefinition = N''@retvalOUT nvarchar(max) OUTPUT''; " +
                                            //                                               " EXEC sp_executesql @sQuery, @ParmDefinition, @retvalOUT = @retval OUTPUT; " +
                                            //                                               " update #temptable set customTitle=@retval where ROWNUMBER=@c;	set @c = @c + 1;   " +
                                            //       " end    Select COUNT(*) OVER() total_records,@PageSize size, @PageNumber as ''page'',*from #temptable   " +
                                            //   " ORDER BY " + sortClourse + " OFFSET @PageSize * (@PageNumber - 1) ROWS " +
                                            //   "  FETCH NEXT @PageSize ROWS ONLY OPTION(RECOMPILE); ')";
                                            //            }
                                            //            else
                                            //            {
                                            data.Query = "declare @PageSize int=" + data.size + " ,  @PageNumber int= " + data.page + " ; with formdata as ( select  distinct " + getAllFields_all + " from  " + data.formTableName + "   f " +
                                                " " + subQuery +
                                                " where f.IsDeleted=0 OR f.IsDeleted is NULL ) Select COUNT(*) OVER() total_records,@PageSize size, @PageNumber as 'page',* from formdata  ORDER BY " + sortClourse + " OFFSET @PageSize * (@PageNumber - 1) ROWS   FETCH NEXT @PageSize ROWS ONLY OPTION(RECOMPILE);";
                                            //}
                                        }
                                    }
                                    else
                                    {
                                        var ctrl = "";
                                        if (!String.IsNullOrEmpty(data.startday) && !String.IsNullOrEmpty(data.endday))
                                        {
                                            ctrl += " CONVERT(VARCHAR(10), CONVERT(DATETIME, f.[" + data.kanbanControl + "], 0), 126)";
                                            whereClourse += " and ((CONVERT(VARCHAR(10), CONVERT(DATETIME,f.[" + data.kanbanControl + "], 0), 126) >= CONVERT(VARCHAR(25), " +
             "CONVERT(DATETIME, '" + data.startday + "', 0), 126)) " +

                                                        " AND (CONVERT(VARCHAR(10), CONVERT(DATETIME,f.[" + data.kanbanControl + "], 0), 126) <= CONVERT(VARCHAR(10)," +
             "CONVERT(DATETIME, '" + data.endday + "', 0), 126)))";
                                            data.Query = ";with formdata as ( select distinct u.name as username,u.uid,u.userIcon as userIcon," + ctrl + " as Kstatus, " + getAllFields + " , " + getAllFields1 + " from  " + data.formTableName + "   f " +
                                             " join users u on u.id=f.userID " + subQuery +
                                             " where f.formId=" + data.formId + " " + whereClourse + " ) Select COUNT(*) OVER() total_records,* from formdata  ORDER BY Kanban_Order ;";

                                        }
                                        else
                                        {
                                            // if (data.kanbanControl != null)
                                            //{
                                            ctrl += data.kanbanControl;
                                            if (String.IsNullOrEmpty(data.calFormId))
                                            {
                                                if (whereClourse.Length > 1)
                                                {
                                                    data.Query = ";with formdata as ( select distinct u.name as username,u.uid,u.userIcon as userIcon," + getAllFields + " , " + getAllFields1 + " from  " + data.formTableName + "   f " +
                                                        " join users u on u.id=f.userID " + subQuery +
                                                        " where f.formId=" + data.formId + " " + whereClourse + " ) Select COUNT(*) OVER() total_records,* from formdata  ORDER BY " + sortClourse + " ;";
                                                }
                                                else
                                                {
                                                    data.Query = " ;with formdata as ( select  distinct u.name as username,u.uid,u.userIcon as userIcon," + getAllFields + " , " + getAllFields1 + " from  " + data.formTableName + "   f " +
                                                        " join users u on u.id=f.userID " + subQuery +
                                                        " where f.formId=" + data.formId + " ) Select COUNT(*) OVER() total_records,* from formdata  ORDER BY " + sortClourse + " ;";
                                                }
                                            }
                                            else
                                            {
                                                if (whereClourse.Length > 1)
                                                {
                                                    if (data.currentFormType == 1)
                                                    {
                                                        data.Query = "IF COL_LENGTH('" + data.formTableName + "','Kanban_Order') IS NULL BEGIN " +
                                                        " alter table " + data.formTableName + " add kanban_order FLOAT; END; " +
                                                        " execute(' DECLARE @retval nvarchar(max);       DECLARE @sQuery nvarchar(max); DECLARE @ParmDefinition nvarchar(max);                           DECLARE @customTitleQuery nvarchar(max);                         " +
                                                                "  IF OBJECT_ID(N''tempdb..#temptable'') IS NOT NULL  BEGIN DROP TABLE #temptable END   " +
                                                                " ;with cte1 as( select  distinct u.name as username,u.uid,u.userIcon as userIcon," + ctrl + " as Kstatus, " + getAllFields + " , " + getAllFields1 +



                                                                "  , (dbo.[GetSubQueryCalender](f.formGroupKey)) customTitle,   " +
                                                                "(  select STUFF((SELECT '','' + convert(nvarchar, f2.referrenceFormId) from form_calenderreferrence f2     where f2.formgroupkey = f.formGroupKey  FOR XML PATH('''')), 1, 1, '''')   ) customForms  ," +
                                                                " (  select STUFF((SELECT '','' + convert(nvarchar, f2.referrenceId) from form_calenderreferrence f2   " +
                                                                "   where f2.formgroupkey = f.formGroupKey   FOR XML PATH('''')), 1, 1, '''')   ) customFormIds,  '''' referrences_1,  '''' referrences_2,  '''' referrences_3   " +
                                                                "  from  " + data.formTableName + " f  join users u on u.id = f.userID " + subQuery + " where f.formid = " + data.formId + " " + whereClourse + "  ) ," +
                                                                "cte2 as ( select ROW_NUMBER() OVER(ORDER BY Id) " +
                                            " ROWNUMBER , *from cte1 )  select* into #temptable from cte2     declare @counter int= 0, @c int= 1; " +
                                              "  select @counter = (select count(1) from #temptable)	while @c <= @counter    begin    select @customTitleQuery " +
                                               " = customTitle from #temptable where ROWNUMBER=@c;	SET @sQuery= '' " +
                                              " select @retvalOUT = ('' + @customTitleQuery + '')''    SET @ParmDefinition = N''@retvalOUT nvarchar(max) OUTPUT''; " +
                                                                                           " EXEC sp_executesql @sQuery, @ParmDefinition, @retvalOUT = @retval OUTPUT; " +
                                                                                           " update #temptable set customTitle=@retval where ROWNUMBER=@c;	set @c = @c + 1;   " +
                                                   " end    Select COUNT(*) OVER() total_records,* from #temptable ')";
                                                    }
                                                    else
                                                    {
                                                        data.Query = "IF COL_LENGTH('" + data.formTableName + "','Kanban_Order') IS NULL BEGIN " +
                                                        " alter table " + data.formTableName + " add kanban_order FLOAT; END; " +
                                                     " ;with formdata as ( select distinct u.name as username,u.uid,u.userIcon as userIcon," + ctrl + " as Kstatus, " + getAllFields + " , " + getAllFields1 + " from  " + data.formTableName + "   f " +
                                                            " join users u on u.id=f.userID " + subQuery +
                                                            " where f.formId=" + data.formId + " " + whereClourse + " ) Select COUNT(*) OVER() total_records,* from formdata  ORDER BY Kanban_Order ;";
                                                    }
                                                }
                                                else
                                                {
                                                    if (data.currentFormType == 1)
                                                    {
                                                        data.Query = "IF COL_LENGTH('" + data.formTableName + "','Kanban_Order') IS NULL BEGIN " +
                                                        " alter table " + data.formTableName + " add kanban_order FLOAT; END; " +
                                                        " execute(' DECLARE @retval nvarchar(max);       DECLARE @sQuery nvarchar(max); DECLARE @ParmDefinition nvarchar(max);                           DECLARE @customTitleQuery nvarchar(max);                         " +
                                                                "  IF OBJECT_ID(N''tempdb..#temptable'') IS NOT NULL  BEGIN DROP TABLE #temptable END   " +
                                                                " ;with cte1 as( select  distinct u.name as username,u.uid,u.userIcon as userIcon," + ctrl + " as Kstatus, " + getAllFields + " , " + getAllFields1 +



                                                                "  , (dbo.[GetSubQueryCalender](f.formGroupKey)) customTitle,   " +
                                                                "(  select STUFF((SELECT '','' + convert(nvarchar, f2.referrenceFormId) from form_calenderreferrence f2     where f2.formgroupkey = f.formGroupKey  FOR XML PATH('''')), 1, 1, '''')   ) customForms  ," +
                                                                " (  select STUFF((SELECT '','' + convert(nvarchar, f2.referrenceId) from form_calenderreferrence f2   " +
                                                                "   where f2.formgroupkey = f.formGroupKey   FOR XML PATH('''')), 1, 1, '''')   ) customFormIds,  '''' referrences_1,  '''' referrences_2,  '''' referrences_3   " +
                                                                "  from  " + data.formTableName + " f  join users u on u.id = f.userID " + subQuery + " where f.formid = " + data.formId + " ) ," +
                                                                "cte2 as ( select ROW_NUMBER() OVER(ORDER BY Id) " +
                                            " ROWNUMBER , *from cte1 )  select* into #temptable from cte2     declare @counter int= 0, @c int= 1; " +
                                              "  select @counter = (select count(1) from #temptable)	while @c <= @counter    begin    select @customTitleQuery " +
                                               " = customTitle from #temptable where ROWNUMBER=@c;	SET @sQuery= '' " +
                                              " select @retvalOUT = ('' + @customTitleQuery + '')''    SET @ParmDefinition = N''@retvalOUT nvarchar(max) OUTPUT''; " +
                                                                                           " EXEC sp_executesql @sQuery, @ParmDefinition, @retvalOUT = @retval OUTPUT; " +
                                                                                           " update #temptable set customTitle=@retval where ROWNUMBER=@c;	set @c = @c + 1;   " +
                                                   " end    Select COUNT(*) OVER() total_records,* from #temptable ')";
                                                    }
                                                    else
                                                    {
                                                        data.Query = "IF COL_LENGTH('" + data.formTableName + "','Kanban_Order') IS NULL BEGIN " +
                                                        " alter table " + data.formTableName + " add kanban_order FLOAT; END; " +
                                                        " ;with formdata as ( select  distinct u.name as username,u.uid,u.userIcon as userIcon," + ctrl + " as Kstatus, " + getAllFields + " , " + getAllFields1 + " from  " + data.formTableName + "   f " +
                                                            " join users u on u.id=f.userID " + subQuery +
                                                            " where f.formId=" + data.formId + " ) Select COUNT(*) OVER() total_records,* from formdata  ORDER BY Kanban_Order ;";
                                                    }
                                                }
                                            }
                                            //}
                                        }



                                    }
                                }
                                else if (data.action == 16)
                                {
                                    data.action = 15;
                                    if (whereClourse.Length > 1)
                                    {
                                        data.Query = "declare @PageSize int=" + data.size + " ,  @PageNumber int= " + data.page + " ; with formdata as ( select  " + data.formTableColumnNameList + " from  " + data.formTableName + "   f where f.formId=" + data.formId + " " + whereClourse + " ) Select COUNT(*) OVER() total_records,@PageSize size, @PageNumber as 'page',* from formdata  ORDER BY " + sortClourse + " OFFSET @PageSize * (@PageNumber - 1) ROWS   FETCH NEXT @PageSize ROWS ONLY OPTION(RECOMPILE);";
                                    }
                                    else
                                    {
                                        data.Query = "declare @PageSize int=" + data.size + " ,  @PageNumber int= " + data.page + " ; with formdata as ( select " + data.formTableColumnNameList + " from  " + data.formTableName + "   f where f.formId=" + data.formId + " ) Select COUNT(*) OVER() total_records,@PageSize size, @PageNumber as 'page',* from formdata  ORDER BY " + sortClourse + " OFFSET @PageSize * (@PageNumber - 1) ROWS   FETCH NEXT @PageSize ROWS ONLY OPTION(RECOMPILE);";
                                    }
                                }

                                resultData = await formBLL.GenerateDynamicFormDataGetDetailsBLL(connectionString, data);
                                if (resultData != null && resultData.Count() > 0)

                                {
                                    var i = 0;
                                    if (resultData.Count() < 300)
                                        foreach (var dKey in resultData)
                                        {
                                            if (dKey.Where(x => x.Key.Contains("number") == true).FirstOrDefault().Value != null)
                                            {
                                                var numberList = dKey.Where(x => x.Key.Contains("number") == true).ToList();
                                                foreach (var numberKey in numberList)
                                                {
                                                    var tempKey = numberKey.Key;
                                                    var val = numberKey.Value;
                                                    int tempVal;
                                                    if (int.TryParse(val.ToString(), out tempVal))
                                                        dKey[tempKey.ToString().Trim()] = tempVal;
                                                }
                                            }
                                            if (dKey.Where(x => x.Key.Contains("date") == true).FirstOrDefault().Value != null)
                                            {
                                                var dateList = dKey.Where(x => x.Key.Contains("date") == true).ToList();
                                                foreach (var dateKey in dateList)
                                                {
                                                    var tempKey = dateKey.Key;
                                                    var val = dateKey.Value;
                                                    DateTime tempVal;
                                                    var type = formfields.Where(x => x.fieldName == tempKey).FirstOrDefault();
                                                    if (type != null)
                                                    {
                                                        string format = "mm/dd/yyyy";
                                                        if (type.fieldTypes == "date_picker")
                                                        {
                                                            if (DateTime.TryParseExact(val.ToString(), format, System.Globalization.CultureInfo.InvariantCulture, System.Globalization.DateTimeStyles.None, out tempVal))
                                                                dKey[tempKey.ToString().Trim()] = tempVal.ToShortDateString();
                                                        }
                                                        else if (type.fieldTypes == "datetime_picker")
                                                        {
                                                            if (DateTime.TryParse(val.ToString(), out tempVal))
                                                                dKey[tempKey.ToString().Trim()] = tempVal;
                                                        }
                                                        else if (type.fieldTypes == "time_picker")
                                                        {
                                                            if (DateTime.TryParse(val.ToString(), out tempVal))
                                                                dKey[tempKey.ToString().Trim()] = tempVal.ToShortTimeString();
                                                        }


                                                    }
                                                }
                                            }

                                            if (dKey.Where(x => x.Key == "created_at").FirstOrDefault().Value != null)
                                            {
                                                var val = dKey.Where(x => x.Key == "created_at").FirstOrDefault().Value.ToString();
                                                DateTime tempVal;
                                                string format = "yyyy/mm/dd HH:MM";
                                                if (DateTime.TryParseExact(val.ToString(), format, System.Globalization.CultureInfo.InvariantCulture, System.Globalization.DateTimeStyles.None, out tempVal))
                                                    dKey["created_at"] = tempVal.ToShortDateString();

                                            }
                                            if (dKey.Where(x => x.Key == "updated_at").FirstOrDefault().Value != null)
                                            {
                                                var val = dKey.Where(x => x.Key == "updated_at").FirstOrDefault().Value.ToString();
                                                DateTime tempVal;
                                                string format = "yyyy/mm/dd HH:MM";
                                                if (DateTime.TryParseExact(val.ToString(), format, System.Globalization.CultureInfo.InvariantCulture, System.Globalization.DateTimeStyles.None, out tempVal))
                                                    dKey["updated_at"] = tempVal.ToShortDateString();

                                            }

                                            if ((data.currentFormType == 1 && String.IsNullOrEmpty(data.calFormId)) || isTran == true)
                                            {
                                                GenerateDynamicFormData newParam = new GenerateDynamicFormData();

                                                newParam.formGroupKey =
                                                     resultData[i].Where(x => x.Key.Contains("formGroupKey") == true).FirstOrDefault().Value != null ?
                                                     resultData[i].Where(x => x.Key.Contains("formGroupKey") == true).FirstOrDefault().Value.ToString() : "";
                                                var customResult = await formBLL.GetListDataNew(connectionString, "Sp_ManageDynamicQuery", newParam);
                                                if (customResult.Count() > 0)
                                                {
                                                    var customTitle = customResult[0].Where(x => x.Key.Contains("customTitle") == true).FirstOrDefault().Value != null ?
                                                          customResult[0].Where(x => x.Key.Contains("customTitle") == true).FirstOrDefault().Value.ToString() : "";
                                                    var customForms = customResult[0].Where(x => x.Key.Contains("customForms") == true).FirstOrDefault().Value != null ?
                                                        customResult[0].Where(x => x.Key.Contains("customForms") == true).FirstOrDefault().Value.ToString() : "";
                                                    var customFormIds = customResult[0].Where(x => x.Key.Contains("customFormIds") == true).FirstOrDefault().Value != null ?
                                                        customResult[0].Where(x => x.Key.Contains("customFormIds") == true).FirstOrDefault().Value.ToString() : "";
                                                    if (customForms != "")
                                                    {
                                                        var customFormsList = customForms.Split(',');
                                                        var customTitleList = customTitle.Split(',');
                                                        for (int j = 0; j < customFormsList.Length; j++)
                                                        {
                                                            if (j == 0)
                                                            {
                                                                resultData[i].Add("referrences_" + customFormsList[j].ToString().Trim(), customTitleList[j].ToString().Trim());
                                                            }
                                                            else
                                                            {
                                                                if (customTitleList.Length == customFormsList.Length)
                                                                    resultData[i].Add("referrences_" + customFormsList[j].ToString().Trim(), customTitleList[j].ToString().Trim());
                                                                else
                                                                    resultData[i].Add("referrences_" + customFormsList[j].ToString().Trim(), "");
                                                            }
                                                        }
                                                    }
                                                    resultData[i].Add("customTitle", customTitle);
                                                    resultData[i].Add("customForms", customForms);
                                                    resultData[i].Add("customFormIds", customFormIds);
                                                }

                                            }

                                            i++;
                                        }

                                }
                            }
                        }
                        else
                        {
                            if (data.action == 10 || data.action == 11 || data.action == 20 || data.action == 17)
                            {
                                if (data.action == 11)
                                {
                                    var listcolumn = data.formTableColumnNameList.Length > 0 ? data.formTableColumnNameList.Split(',') : null;
                                    if (listcolumn != null)
                                    {
                                        foreach (var col in listcolumn)
                                        {
                                            var exists = formfields.Where(x => x.fieldValidationRule != null && x.fieldValidationRule.ToLower().Contains(col)).FirstOrDefault();
                                            if (exists != null)
                                            {
                                                data.formTableColumnData = data.formTableColumnData.Replace(col, exists.fieldName);
                                            }
                                        }
                                    }
                                    if (namefield != null)
                                    {
                                        if (data.formTableColumnName != null && data.formTableColumnName != "")
                                        {
                                            data.Query = "select " + getAllFields + " , " + getAllFields1 + ", " + namefield.fieldName + " 'dname' from " + topicFormDetails.FormTableName + " f ";
                                        }
                                        else
                                        {
                                            data.Query = "select " + getAllFields + " , " + getAllFields1 + ", " + namefield.fieldName + " 'dname' from " + topicFormDetails.FormTableName + " f ";
                                        }
                                    }
                                    else
                                        data.Query = "select " + getAllFields + " , " + getAllFields1 + " from " + topicFormDetails.FormTableName + " f ";
                                }
                                else if (data.action == 10)
                                {
                                    data.Query = "select distinct f.*,f.service 'activityName',f.resources 'resourceId' from " + topicFormDetails.FormTableName + " f " + data.formTableColumnData;
                                }
                                else if (data.action == 20)
                                {
                                    if (subQuery.Length > 0)
                                        //data.Query = "select " + getAllFields + " , " + getAllFields1 + " from " + topicFormDetails.FormTableName + " f  " + subQuery + " where f.formid=" + data.formId + " and f.id=" + data.Id + "";
                                        data.Query = "select " + getAllFields + " , " + getAllFields1 + " from " + topicFormDetails.FormTableName + " f  " + subQuery + " where f.id=" + data.Id + "";
                                    else
                                        //data.Query = "select " + getAllFields + " , " + getAllFields1 + " from " + topicFormDetails.FormTableName + " f  where f.formid=" + data.formId + " and f.id=" + data.Id + "";
                                        data.Query = "select " + getAllFields + " , " + getAllFields1 + " from " + topicFormDetails.FormTableName + " f  where f.id=" + data.Id + "";
                                }
                                else if (data.action == 17)
                                {
                                    data.Query = "select " + getAllFields + " , " + getAllFields1 + " from " + topicFormDetails.FormTableName + " f  where f.formid=" + data.formId + " ";
                                }
                                data.action = 15;
                            }

                            string conn = "";
                            if (data.formId == 208249)
                            {
                                conn = configuration.GetConnectionString("DefaultConnection2");
                            }
                            else
                            {
                                conn = configuration.GetConnectionString("DefaultConnection");
                            }


                            resultData = await formBLL.GenerateDynamicFormDataGetDetailsBLL(conn, data);
                        }
                    }
                    else
                    {

                        if (data.action == 29)
                        {
                            var query = " ";
                            var subquery = " ";
                            //var whereClourse = " ";

                            formParam.action = 4;
                            formParam.formId = data.formId;
                            var formDetails = (await formBLL.ManageFormBLL(connectionString, formParam)).FirstOrDefault();
                            if (formDetails.otherFormIsShow == true)
                            {
                                var tabulator = formfieldsTemp.Where(x => x.fieldType == "tabulator").FirstOrDefault();
                                if (tabulator != null)
                                {
                                    var fieldValidationRuleDetails = JsonConvert.DeserializeObject<IDictionary<string, object>>(tabulator.fieldValidationRule);
                                    if (fieldValidationRuleDetails != null)
                                    {
                                        var referrenceForm = fieldValidationRuleDetails.Where(x => x.Key == "reference_form") != null ?
                             fieldValidationRuleDetails.FirstOrDefault(x => x.Key == "reference_form").Value.ToString() : "";

                                        var referrenceFormTable = "";
                                        topicparam.action = 1;
                                        topicparam.formId = Convert.ToInt32(referrenceForm);
                                        topicFormDetails = await formBLL.GetDynamiFormDetailsBLL(connectionString, topicparam);
                                        referrenceFormTable = topicFormDetails.FormTableName;

                                        formFieldData.action = 9;
                                        formFieldData.formId = topicparam.formId;
                                        formfields = await formBLL.ManageFormFieldsBLL(connectionString, formFieldData);

                                        var fieldName = "";
                                        if (formfields.ToList().Where(x => x.fieldValidationRule.Contains("\"Referral_Forms\":\"" + data.formId + "\"") == true).FirstOrDefault() != null)
                                        {
                                            fieldName = formfields.ToList().Where(x => x.fieldValidationRule.Contains("\"Referral_Forms\":\"" + data.formId + "\"") == true).FirstOrDefault().fieldName;

                                        }
                                        var otherReferrenceFormTable = "";
                                        topicparam.action = 1;
                                        topicparam.formId = formDetails.otherformid;
                                        topicFormDetails = await formBLL.GetDynamiFormDetailsBLL(connectionString, topicparam);
                                        otherReferrenceFormTable = topicFormDetails.FormTableName;


                                        var fieldName1 = "";
                                        if (formfields.ToList().Where(x => x.fieldValidationRule.Contains("\"Referral_Forms\":\"" + topicparam.formId + "\"") == true).FirstOrDefault() != null)
                                        {
                                            fieldName1 = formfields.ToList().Where(x => x.fieldValidationRule.Contains("\"Referral_Forms\":\"" + topicparam.formId + "\"") == true).FirstOrDefault().fieldName;

                                        }

                                        var namefieldString = "";
                                        if (formDetails.otherformid != 0)
                                        {
                                            if (formDetails.otherFormFieldName.Contains("["))
                                            {
                                                var getParam = formDetails.otherFormFieldName.Replace("[", "").Replace("]", "");
                                                if (getParam.Contains(","))
                                                {
                                                    var list = getParam.Split(',');
                                                    namefieldString = list[0].Replace("\"", "").Replace('"', ' ');
                                                }
                                                else
                                                {
                                                    namefieldString = formDetails.otherFormFieldName;
                                                }
                                            }
                                            else
                                            {
                                                namefieldString = formDetails.otherFormFieldName;
                                            }

                                        }
                                        subquery = " STUFF((SELECT ', ' +  " + otherReferrenceFormTable + "." + namefieldString + "  from " + referrenceFormTable + " inner join " + otherReferrenceFormTable + " on" +
                                    " " + referrenceFormTable + "." + fieldName1 + " = " + otherReferrenceFormTable + ".Id where " + referrenceFormTable + ".formGroupKey = f.formGroupKey         FOR XML PATH('')), 1, 1, '') customFourthTitle ";
                                        //query = "  inner join " + referrenceFormTable + " f2 on f.Id = f2." + fieldName + " " +
                                        //      "  inner join " + otherReferrenceFormTable + " f3 on f2." + fieldName1 + " = f3.Id ";
                                        subquery = " , " + subquery;

                                    }
                                }

                            }
                            if (data.Query != null)
                                if (data.Query != "" && data.Query.Length > 0)
                                {

                                    var tabulator = formfieldsTemp.Where(x => x.fieldType == "tabulator").FirstOrDefault();
                                    if (tabulator != null)
                                    {
                                        var fieldValidationRuleDetails = JsonConvert.DeserializeObject<IDictionary<string, object>>(tabulator.fieldValidationRule);
                                        if (fieldValidationRuleDetails != null)
                                        {
                                            var referrenceForm = fieldValidationRuleDetails.Where(x => x.Key == "reference_form") != null ?
                                 fieldValidationRuleDetails.FirstOrDefault(x => x.Key == "reference_form").Value.ToString() : "";

                                            var referrenceFormTable = "";
                                            topicparam.action = 1;
                                            topicparam.formId = Convert.ToInt32(referrenceForm);
                                            topicFormDetails = await formBLL.GetDynamiFormDetailsBLL(connectionString, topicparam);
                                            referrenceFormTable = topicFormDetails.FormTableName;

                                            formFieldData.action = 9;
                                            formFieldData.formId = topicparam.formId;
                                            formfields = await formBLL.ManageFormFieldsBLL(connectionString, formFieldData);

                                            var fieldName = "";
                                            if (formfields.ToList().Where(x => x.fieldValidationRule.Contains("\"Referral_Forms\":\"" + data.formId + "\"") == true).FirstOrDefault() != null)
                                            {
                                                fieldName = formfields.ToList().Where(x => x.fieldValidationRule.Contains("\"Referral_Forms\":\"" + data.formId + "\"") == true).FirstOrDefault().fieldName;

                                            }
                                            var otherReferrenceFormTable = "";
                                            topicparam.action = 1;
                                            topicparam.formId = formDetails.otherformid;
                                            topicFormDetails = await formBLL.GetDynamiFormDetailsBLL(connectionString, topicparam);
                                            otherReferrenceFormTable = topicFormDetails.FormTableName;
                                            var fieldName1 = "";
                                            if (formfields.ToList().Where(x => x.fieldValidationRule.Contains("\"Referral_Forms\":\"" + topicparam.formId + "\"") == true).FirstOrDefault() != null)
                                            {
                                                fieldName1 = formfields.ToList().Where(x => x.fieldValidationRule.Contains("\"Referral_Forms\":\"" + topicparam.formId + "\"") == true).FirstOrDefault().fieldName;

                                            }
                                            var namefieldString = "";
                                            var nameSearchCluse = "";
                                            if (formDetails.otherformid != 0)
                                            {
                                                if (formDetails.otherFormFieldName.Contains("["))
                                                {
                                                    var getParam = formDetails.otherFormFieldName.Replace("[", "").Replace("]", "");
                                                    if (getParam.Contains(","))
                                                    {
                                                        var list = getParam.Split(',');
                                                        namefieldString = list[0].Replace("\"", "").Replace('"', ' ');
                                                    }
                                                    else
                                                    {
                                                        namefieldString = formDetails.otherFormFieldName;
                                                    }
                                                }
                                                else
                                                {
                                                    namefieldString = formDetails.otherFormFieldName;
                                                }
                                                if (data.Query.Contains("[") && data.Query.Contains("]"))
                                                {
                                                    var list = JsonConvert.DeserializeObject<DynamicDropdown[]>(data.Query);
                                                    nameSearchCluse += " and (";
                                                    foreach (var l in list)
                                                    {
                                                        nameSearchCluse += "  (LOWER(f3." + namefieldString + ") like N'%' + LOWER('" + l.value + "') + '%')  or ";
                                                    }
                                                    nameSearchCluse = nameSearchCluse.Substring(0, nameSearchCluse.Length - 3);
                                                    nameSearchCluse += " ) ";

                                                }
                                                else
                                                {
                                                    nameSearchCluse += " and ";
                                                    nameSearchCluse += "  (LOWER(f3." + namefieldString + ") like N'%' + LOWER('" + data.Query + "') + '%')  ";
                                                }
                                            }
                                            query = "  inner join " + referrenceFormTable + " f2 on f.Id = f2." + fieldName + " " +
                                                  "  inner join " + otherReferrenceFormTable + " f3 on f2." + fieldName1 + " = f3.Id ";
                                            whereClourse += "   " + nameSearchCluse;

                                        }
                                    }
                                }
                            if (data.filter != null)
                            {
                                if (data.filter.field == "start" && data.filter.type == "day")
                                {
                                    whereClourse += " and datepart(mm,[start]) =month(getdate())   and datepart(yyyy, [start]) = year(getdate()) and datepart(dd, [start]) = day(getdate())";
                                }
                                else if (data.filter.field == "start")
                                {
                                    if (data.filter.value != "")
                                    {
                                        whereClourse += " and " + data.filter.value + " ";
                                    }
                                }
                            }
                            query += "  inner join form_calenderreferrence f1 on f.formGroupKey=f1.formgroupkey  ";
                            if (data.resourceSearchTextData != null && data.resourceSearchTextData != "")
                            {
                                var list = JsonConvert.DeserializeObject<DynamicDropdown[]>(data.resourceSearchTextData);
                                var list1 = JsonConvert.DeserializeObject<string[]>(data.resourceSearchTextWhereClouse);
                                var resourceSearchWhere = " ( ";
                                foreach (var l in list)
                                {
                                    foreach (var colmn in list1)
                                    {
                                        resourceSearchWhere += "  (LOWER(t1." + colmn + ") like N'%' + LOWER('" + l.value + "') + '%')  or ";
                                    }
                                }

                                if (resourceSearchWhere.Length > 2)
                                {
                                    resourceSearchWhere = resourceSearchWhere.Substring(0, resourceSearchWhere.Length - 3);
                                    if (data.formTableColumnData != "" && data.formTableColumnData != null)
                                    {
                                        if (data.formTableColumnData.Contains(data.resourceSearchTextJoin))
                                        {
                                            resourceSearchWhere = resourceSearchWhere + " or " + data.formTableColumnData;
                                            data.formTableColumnData = "";
                                            if (data.formTableColumnName != "")
                                                query += data.formTableColumnName;
                                        }
                                    }
                                    resourceSearchWhere += " ) ";
                                }


                                query += " inner join " + data.resourceSearchTextJoin + " t1 on f1.referrenceformid = t1.formid and f1.referrenceid = t1.id ";
                                if (whereClourse.Length > 2)
                                {
                                    whereClourse = whereClourse.Substring(0, whereClourse.Length - 2);
                                }
                                whereClourse += " and " + resourceSearchWhere;

                            }
                            else
                            {
                                if (data.formTableColumnName != "")
                                    query += data.formTableColumnName;
                                if (data.formTableColumnData != null && data.formTableColumnData != "")
                                    data.formTableColumnData = " and " + data.formTableColumnData;
                                else
                                    data.formTableColumnData = "";
                            }
                            data.Query = "select distinct f.*,f.resources 'resourceId' " + subquery + " from " + data.formTableName + " f  " + query + " where f.formid=" + data.formId + "  " + data.formTableColumnData + " " + whereClourse;

                            subquery = subquery.Replace("\'", "\''");


                            var queryCustom = " ;with cte1 as( select distinct f.*,f.resources ''resourceId'' " + subquery + " , (dbo.[GetSubQueryCalender](f.formGroupKey)) customTitle, " +
                            "  (  select STUFF((SELECT '','' + convert(nvarchar, f2.referrenceFormId) from form_calenderreferrence f2" +
                            "     where f2.formgroupkey = f.formGroupKey  FOR XML PATH('''')), 1, 1, '''')   ) customForms  ," +
                            " (  select STUFF((SELECT '','' + convert(nvarchar, f2.referrenceId) from form_calenderreferrence f2" +
                            "      where f2.formgroupkey = f.formGroupKey   FOR XML PATH('''')), 1, 1, '''')   ) customFormIds," +
                            "  '''' referrences_1,  '''' referrences_2,  '''' referrences_3    ";
                            var qu = " from " + data.formTableName + " f  " + query + " where f.formid=" + data.formId + "  " + data.formTableColumnData + " " + whereClourse;
                            qu = qu.Replace("\'", "\''");
                            queryCustom = queryCustom + qu;
                            data.Query = "execute('DECLARE @retval nvarchar(max);       DECLARE @sQuery nvarchar(max);" +
                            " DECLARE @ParmDefinition nvarchar(max);                           DECLARE @customTitleQuery nvarchar(max);" +
                            "                           IF OBJECT_ID(N''tempdb..#temptable'') IS NOT NULL " +
                            " BEGIN DROP TABLE #temptable END " +
                            " " + queryCustom + " ) ,cte2 as ( select ROW_NUMBER() OVER(ORDER BY Id) ROWNUMBER , * from cte1	) " +
                            " select* into #temptable from cte2 " +
                            //" select* into #temptable from (  select ROW_NUMBER() OVER (ORDER BY f.Id   ) ROWNUMBER, " + queryCustom + " )	a1" +
                            "    declare @counter int= 0, @c int= 1;" +
                            "    select @counter = (select count(1) from #temptable)	while @c <= @counter" +
                            "    begin    select @customTitleQuery = customTitle from #temptable where ROWNUMBER=@c;" +
                            "	SET @sQuery= '' select @retvalOUT = ('' + @customTitleQuery + '')''" +
                            "    SET @ParmDefinition = N''@retvalOUT nvarchar(max) OUTPUT'';" +
                            "    EXEC sp_executesql @sQuery, @ParmDefinition, @retvalOUT = @retval OUTPUT;" +
                            "    update #temptable set customTitle=@retval where ROWNUMBER=@c;" +
                            "	set @c = @c + 1;  end  select* from #temptable')";
                            data.action = 15;
                        }
                        else if (data.currentFormType == 1 && data.action == 5)
                        {
                            var query = " ";
                            formParam.action = 4;
                            formParam.formId = data.formId;
                            var formDetails = (await formBLL.ManageFormBLL(connectionString, formParam)).FirstOrDefault();
                            if (formDetails.otherFormIsShow == true)
                            {
                                var tabulator = formfieldsTemp.Where(x => x.fieldType == "tabulator").FirstOrDefault();
                                if (tabulator != null)
                                {
                                    var fieldValidationRuleDetails = JsonConvert.DeserializeObject<IDictionary<string, object>>(tabulator.fieldValidationRule);
                                    if (fieldValidationRuleDetails != null)
                                    {
                                        var referrenceForm = fieldValidationRuleDetails.Where(x => x.Key == "reference_form") != null ?
                                        fieldValidationRuleDetails.FirstOrDefault(x => x.Key == "reference_form").Value.ToString() : "";

                                        var referrenceFormTable = "";
                                        topicparam.action = 1;
                                        topicparam.formId = Convert.ToInt32(referrenceForm);
                                        topicFormDetails = await formBLL.GetDynamiFormDetailsBLL(connectionString, topicparam);
                                        referrenceFormTable = topicFormDetails.FormTableName;

                                        formFieldData.action = 9;
                                        formFieldData.formId = topicparam.formId;
                                        formfields = await formBLL.ManageFormFieldsBLL(connectionString, formFieldData);

                                        var fieldName = "";
                                        if (formfields.ToList().Where(x => x.fieldValidationRule.Contains("\"Referral_Forms\":\"" + data.formId + "\"") == true).FirstOrDefault() != null)
                                        {
                                            fieldName = formfields.ToList().Where(x => x.fieldValidationRule.Contains("\"Referral_Forms\":\"" + data.formId + "\"") == true).FirstOrDefault().fieldName;

                                        }
                                        var otherReferrenceFormTable = "";
                                        topicparam.action = 1;
                                        topicparam.formId = formDetails.otherformid;
                                        topicFormDetails = await formBLL.GetDynamiFormDetailsBLL(connectionString, topicparam);
                                        otherReferrenceFormTable = topicFormDetails.FormTableName;


                                        var fieldName1 = "";
                                        if (formfields.ToList().Where(x => x.fieldValidationRule.Contains("\"Referral_Forms\":\"" + topicparam.formId + "\"") == true).FirstOrDefault() != null)
                                        {
                                            fieldName1 = formfields.ToList().Where(x => x.fieldValidationRule.Contains("\"Referral_Forms\":\"" + topicparam.formId + "\"") == true).FirstOrDefault().fieldName;

                                        }

                                        var namefieldString = "";
                                        if (formDetails.otherformid != 0)
                                        {
                                            if (formDetails.otherFormFieldName.Contains("["))
                                            {
                                                var getParam = formDetails.otherFormFieldName.Replace("[", "").Replace("]", "");
                                                if (getParam.Contains(","))
                                                {
                                                    var list = getParam.Split(',');
                                                    namefieldString = list[0].Replace("\"", "").Replace('"', ' ');
                                                }
                                                else
                                                {
                                                    namefieldString = formDetails.otherFormFieldName;
                                                }
                                            }
                                            else
                                            {
                                                namefieldString = formDetails.otherFormFieldName;
                                            }

                                        }
                                        query = " STUFF((SELECT ',' +  " + otherReferrenceFormTable + "." + namefieldString + "  from " + referrenceFormTable + " inner join " + otherReferrenceFormTable + " on" +
                                    " " + referrenceFormTable + "." + fieldName1 + " = " + otherReferrenceFormTable + ".Id where " + referrenceFormTable + ".formGroupKey = f.formGroupKey         FOR XML PATH('')), 1, 1, '') customFourthTitle ";
                                        //query = "  inner join " + referrenceFormTable + " f2 on f.Id = f2." + fieldName + " " +
                                        //      "  inner join " + otherReferrenceFormTable + " f3 on f2." + fieldName1 + " = f3.Id ";
                                        query = " , " + query;

                                    }
                                }
                            }
                            //query += "  inner join form_calenderreferrence f1 on f.formGroupKey=f1.formgroupkey  ";
                            var whereClouse = "";
                            if (data.filter != null)
                            {
                                if (data.filter.field == "start" && data.filter.type == "day")
                                {
                                    whereClouse = " where datepart(mm,[start]) =month(getdate())   and datepart(yyyy, [start]) = year(getdate()) and datepart(dd, [start]) = day(getdate()) ";
                                }
                                else if (data.filter.field == "start")
                                {
                                    if (data.filter.value != "")
                                    {
                                        whereClouse = " where " + data.filter.value + "  ";
                                    }
                                }
                            }

                            if (data.resourceSearchTextData != null && data.resourceSearchTextData != "")
                            {

                                var list = JsonConvert.DeserializeObject<DynamicDropdown[]>(data.resourceSearchTextData);
                                var list1 = JsonConvert.DeserializeObject<string[]>(data.resourceSearchTextWhereClouse);
                                var resourceSearchWhere = " ( ";
                                foreach (var l in list)
                                {
                                    foreach (var colmn in list1)
                                    {
                                        resourceSearchWhere += "  (LOWER(t1." + colmn + ") like N'%' + LOWER('" + l.value + "') + '%')  or ";
                                    }
                                }
                                if (resourceSearchWhere.Length > 2)
                                {
                                    resourceSearchWhere = resourceSearchWhere.Substring(0, resourceSearchWhere.Length - 3);
                                    resourceSearchWhere += " ) ";
                                }
                                if (data.formTableColumnData == null)
                                {
                                    data.formTableColumnData = " ";
                                    data.formTableColumnData += "  inner join form_calenderreferrence f1 on f.formGroupKey=f1.formgroupkey  ";
                                }
                                else
                                {
                                    data.formTableColumnData += "  inner join form_calenderreferrence f1 on f.formGroupKey=f1.formgroupkey  ";
                                }

                                data.formTableColumnData += " inner join " + data.resourceSearchTextJoin + " t1 on f1.referrenceformid = t1.formid and f1.referrenceid = t1.id ";
                                if (whereClouse.Length > 2)
                                {
                                    whereClouse = whereClouse.Substring(0, whereClouse.Length - 2);
                                }
                                whereClouse += " and " + resourceSearchWhere;

                            }
                            else
                            {
                                if (data.formTableColumnName != "")
                                    query += data.formTableColumnName;
                                if (data.formTableColumnData != null)
                                    data.formTableColumnData = " and " + data.formTableColumnData;
                                else
                                    data.formTableColumnData = "";
                            }
                            if (data.Query != null)
                                if (data.Query != "" && data.Query.Length > 0)
                                {

                                    var tabulator = formfieldsTemp.Where(x => x.fieldType == "tabulator").FirstOrDefault();
                                    if (tabulator != null)
                                    {
                                        var fieldValidationRuleDetails = JsonConvert.DeserializeObject<IDictionary<string, object>>(tabulator.fieldValidationRule);
                                        if (fieldValidationRuleDetails != null)
                                        {
                                            var referrenceForm = fieldValidationRuleDetails.Where(x => x.Key == "reference_form") != null ?
                                 fieldValidationRuleDetails.FirstOrDefault(x => x.Key == "reference_form").Value.ToString() : "";

                                            var referrenceFormTable = "";
                                            topicparam.action = 1;
                                            topicparam.formId = Convert.ToInt32(referrenceForm);
                                            topicFormDetails = await formBLL.GetDynamiFormDetailsBLL(connectionString, topicparam);
                                            referrenceFormTable = topicFormDetails.FormTableName;

                                            formFieldData.action = 9;
                                            formFieldData.formId = topicparam.formId;
                                            formfields = await formBLL.ManageFormFieldsBLL(connectionString, formFieldData);

                                            var fieldName = "";
                                            if (formfields.ToList().Where(x => x.fieldValidationRule.Contains("\"Referral_Forms\":\"" + data.formId + "\"") == true).FirstOrDefault() != null)
                                            {
                                                fieldName = formfields.ToList().Where(x => x.fieldValidationRule.Contains("\"Referral_Forms\":\"" + data.formId + "\"") == true).FirstOrDefault().fieldName;

                                            }
                                            var otherReferrenceFormTable = "";
                                            topicparam.action = 1;
                                            topicparam.formId = formDetails.otherformid;
                                            topicFormDetails = await formBLL.GetDynamiFormDetailsBLL(connectionString, topicparam);
                                            otherReferrenceFormTable = topicFormDetails.FormTableName;
                                            var fieldName1 = "";
                                            if (formfields.ToList().Where(x => x.fieldValidationRule.Contains("\"Referral_Forms\":\"" + topicparam.formId + "\"") == true).FirstOrDefault() != null)
                                            {
                                                fieldName1 = formfields.ToList().Where(x => x.fieldValidationRule.Contains("\"Referral_Forms\":\"" + topicparam.formId + "\"") == true).FirstOrDefault().fieldName;

                                            }
                                            var namefieldString = "";
                                            var nameSearchCluse = "";
                                            if (formDetails.otherformid != 0)
                                            {
                                                if (formDetails.otherFormFieldName.Contains("["))
                                                {
                                                    var getParam = formDetails.otherFormFieldName.Replace("[", "").Replace("]", "");
                                                    if (getParam.Contains(","))
                                                    {
                                                        var list = getParam.Split(',');
                                                        namefieldString = list[0].Replace("\"", "").Replace('"', ' ');
                                                    }
                                                    else
                                                    {
                                                        namefieldString = formDetails.otherFormFieldName;
                                                    }
                                                }
                                                else
                                                {
                                                    namefieldString = formDetails.otherFormFieldName;
                                                }
                                                if (data.Query.Contains("[") && data.Query.Contains("]"))
                                                {
                                                    var list = JsonConvert.DeserializeObject<DynamicDropdown[]>(data.Query);
                                                    nameSearchCluse += " and (";
                                                    foreach (var l in list)
                                                    {
                                                        nameSearchCluse += "  (LOWER(f3." + namefieldString + ") like N'%' + LOWER('" + l.value + "') + '%')  or ";
                                                    }
                                                    nameSearchCluse = nameSearchCluse.Substring(0, nameSearchCluse.Length - 3);
                                                    nameSearchCluse += " ) ";

                                                }
                                                else
                                                {
                                                    nameSearchCluse += " and ";
                                                    nameSearchCluse += "  (LOWER(f3." + namefieldString + ") like N'%' + LOWER('" + data.Query + "') + '%')  ";
                                                }
                                            }
                                            data.formTableColumnData += "  inner join " + referrenceFormTable + " f2 on f.Id = f2." + fieldName + " " +
                                                  "  inner join " + otherReferrenceFormTable + " f3 on f2." + fieldName1 + " = f3.Id ";
                                            whereClouse += "   " + nameSearchCluse;

                                        }
                                    }
                                }

                            data.Query = "select distinct f.*,f.resources 'resourceId' " + query + " from " + data.formTableName + " f " + data.formTableColumnData + " " + whereClouse + "  and f.formid=" + data.formId + "  ";
                            query = query.Replace("\'", "\''");
                            var queryCustom = " ;with cte1 as( select distinct  f.*,f.resources ''resourceId'' " + query + " , (dbo.[GetSubQueryCalender](f.formGroupKey)) customTitle, " +
                            "  (  select STUFF((SELECT '','' + convert(nvarchar, f2.referrenceFormId) from form_calenderreferrence f2" +
                            "     where f2.formgroupkey = f.formGroupKey  FOR XML PATH('''')), 1, 1, '''')   ) customForms  ," +
                            " (  select STUFF((SELECT '','' + convert(nvarchar, f2.referrenceId) from form_calenderreferrence f2" +
                            "      where f2.formgroupkey = f.formGroupKey   FOR XML PATH('''')), 1, 1, '''')   ) customFormIds," +
                            "  '''' referrences_1,  '''' referrences_2,  '''' referrences_3    ";
                            var qu = " from " + data.formTableName + " f " + data.formTableColumnData + " " + whereClouse + "  and f.formid=" + data.formId + "  ";
                            qu = qu.Replace("\'", "\''");
                            queryCustom = queryCustom + qu;
                            data.Query = "execute('DECLARE @retval nvarchar(max);       DECLARE @sQuery nvarchar(max);" +
                            " DECLARE @ParmDefinition nvarchar(max);                           DECLARE @customTitleQuery nvarchar(max);" +
                            "                           IF OBJECT_ID(N''tempdb..#temptable'') IS NOT NULL " +
                            " BEGIN DROP TABLE #temptable END " +
                            " " + queryCustom + " ) ,cte2 as ( select ROW_NUMBER() OVER(ORDER BY Id) ROWNUMBER , * from cte1	) " +
                            " select* into #temptable from cte2 " +
                            // " select* into #temptable from (  select ROW_NUMBER() OVER (ORDER BY f.Id   ) ROWNUMBER, "+ queryCustom+" )	a1" +
                            "    declare @counter int= 0, @c int= 1;" +
                            "    select @counter = (select count(1) from #temptable)	while @c <= @counter" +
                            "    begin    select @customTitleQuery = customTitle from #temptable where ROWNUMBER=@c;" +
                            "	SET @sQuery= '' select @retvalOUT = ('' + @customTitleQuery + '')''" +
                            "    SET @ParmDefinition = N''@retvalOUT nvarchar(max) OUTPUT'';" +
                            "    EXEC sp_executesql @sQuery, @ParmDefinition, @retvalOUT = @retval OUTPUT;" +
                            "    update #temptable set customTitle=@retval where ROWNUMBER=@c;" +
                            "	set @c = @c + 1;  end  select* from #temptable')";
                            data.action = 15;
                        }
                        else
                        {
                            data.action = 2;
                        }

                        resultData = await formBLL.GenerateDynamicFormDataGetDetailsBLL(connectionString, data);
                        //if (resultData != null && resultData.Count() > 0)

                        //{
                        //    GenerateDynamicFormData newParam = new GenerateDynamicFormData();

                        //    for (int i = 0; i < resultData.Count(); i++)
                        //    {
                        //        newParam.formGroupKey =
                        //           resultData[i].Where(x => x.Key.Contains("formGroupKey") == true).FirstOrDefault().Value != null ?
                        //           resultData[i].Where(x => x.Key.Contains("formGroupKey") == true).FirstOrDefault().Value.ToString() : "";
                        //        var customResult = await formBLL.GetListDataNew(connectionString, "Sp_ManageDynamicQuery", newParam);
                        //        if (customResult.Count() > 0)
                        //        {
                        //            var customTitle = customResult[0].Where(x => x.Key.Contains("customTitle") == true).FirstOrDefault().Value != null ?
                        //                  customResult[0].Where(x => x.Key.Contains("customTitle") == true).FirstOrDefault().Value.ToString() : "";
                        //            var customForms = customResult[0].Where(x => x.Key.Contains("customForms") == true).FirstOrDefault().Value != null ?
                        //                customResult[0].Where(x => x.Key.Contains("customForms") == true).FirstOrDefault().Value.ToString() : "";
                        //            var customFormIds = customResult[0].Where(x => x.Key.Contains("customFormIds") == true).FirstOrDefault().Value != null ?
                        //                customResult[0].Where(x => x.Key.Contains("customFormIds") == true).FirstOrDefault().Value.ToString() : "";
                        //            resultData[i].Add("customTitle", customTitle);
                        //            resultData[i].Add("customForms", customForms);
                        //            resultData[i].Add("customFormIds", customFormIds);
                        //        }
                        //    }
                        //}
                    }
                }
            }
            return resultData;
        }

        public async Task<RecordAccessSecurityDTO> GetRecordAccessSecurityResp(string connectionString, RecordAccessSecurityDTO data)
        {
            try
            {
                RecordAccessSecurityDTO param = new RecordAccessSecurityDTO();
                param = data;

                RecordAccessSecurityDTO result = null;
                TopicFormDetailsDTO topicparam = new TopicFormDetailsDTO();
                topicparam.action = 1;
                topicparam.formId = data.formId;
                TopicFormDetailsDTO topicFormDetails = await formBLL.GetDynamiFormDetailsBLL(connectionString, topicparam);
                if (topicFormDetails != null)
                {
                    if (topicFormDetails.FormTableName != null)
                    {
                        param.formTableName = topicFormDetails.FormTableName;
                        result = await formBLL.GetRecordAccessSecurityBLL(connectionString, param);
                    }
                }
                return result;

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public string replaceColumn(string namecol)
        {
            {
                var col = namecol;
                if (col != "")
                {
                    if (col == "end")
                    {
                        col = "[" + col + "]";
                    }
                    else if (col.Contains('-'))
                        col = col.Replace('-', '_');
                    else
                        col = col;
                }
                return col;
            }
        }
        public async Task<TopicFormDetailsDTO> GenerateDynamicFormResp(string connectionString, TopicFormDetailsDTO data)
        {
            try
            {
                TopicFormDetailsDTO result = new TopicFormDetailsDTO();
                string tableName = "";
                if (data.fields != "")
                {
                    TopicFormDetailsDTO topicTableParam = new TopicFormDetailsDTO();
                    topicTableParam.action = 2;
                    topicTableParam.TopicId = data.TopicId;
                    TopicFormDetailsDTO topicTableDetail = await formBLL.GetDynamiFormDetailsBLL(connectionString, topicTableParam);
                    data.fields = data.fields.Replace('-', '_');
                    if (topicTableDetail != null)
                    {
                        if (topicTableDetail.FormTableName == null || topicTableDetail.FormTableName == "")
                        {
                            if ((data.action == 1 || data.action == 2) && (data.FormTableName == null || data.FormTableName == ""))
                            {
                                tableName = "Topic_" + data.TopicId + "";
                                data.FormTableName = tableName;
                            }
                        }
                        else
                        {
                            data.action = 2;
                            tableName = topicTableDetail.FormTableName;
                            data.FormTableName = topicTableDetail.FormTableName;
                        }
                    }
                    else
                    {
                        if ((data.action == 1 || data.action == 2) && (data.FormTableName == null || data.FormTableName == ""))
                        {
                            tableName = "Topic_" + data.TopicId + "";
                            data.FormTableName = tableName;
                        }
                    }
                    if (data.action == 1)
                    {
                        GenerateDynamicFormTable genTableParam = new GenerateDynamicFormTable();
                        genTableParam.action = 1;
                        genTableParam.topicId = data.TopicId;
                        genTableParam.applicationId = data.applicationId;
                        genTableParam.formTableName = tableName;
                        genTableParam.formTableColumnName = data.fields;
                        genTableParam.PPControl = data.PPControl;
                        var ress = await formBLL.GenerateDynamicFormTableBLL(connectionString, genTableParam);
                        result = await formBLL.GenerateDynamicFormBLL(connectionString, data);
                    }
                    else if (data.action == 2)
                    {
                        GenerateDynamicFormTable genTableParam = new GenerateDynamicFormTable();
                        genTableParam.action = 2;
                        genTableParam.topicId = data.TopicId;
                        genTableParam.applicationId = data.applicationId;
                        genTableParam.formTableName = data.FormTableName;
                        genTableParam.formTableColumnName = data.fields;
                        genTableParam.PPControl = data.PPControl;
                        await formBLL.GenerateDynamicFormTableBLL(connectionString, genTableParam);
                        result = await formBLL.GenerateDynamicFormBLL(connectionString, data);
                    }
                    else
                    {
                        result = await formBLL.GenerateDynamicFormBLL(connectionString, data);
                    }


                }
                return result;
            }

            catch (Exception ex)
            {
                string mess = ex.Message;
                throw ex;
            }
        }

        public async Task<IEnumerable<calenderOverlap>> checkOverlap(string connectionString, Form_DataTable data)
        {
            try
            {
                IEnumerable<calenderOverlap> formData;
                formData = await formBLL.checkOverlapBLL(connectionString, data);

                return formData;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public async Task<GenerateDynamicFormData> GenerateDynamicFormDataResp(string connectionString, string GOGreenconnectionString, Form_DataTable data)
        {
            try
            {
                GenerateDynamicFormData dataParam = new GenerateDynamicFormData();
                GenerateDynamicFormData dataResult = new GenerateDynamicFormData();

                data.created_ip = CommonFunctions.GetLocalIPAddress();
                data.updated_ip = CommonFunctions.GetLocalIPAddress();
                Form_DataTable formData = new Form_DataTable();

                bool isTableDone = false;
                var tableId = "";

                TopicFormDetailsDTO topicParam = new TopicFormDetailsDTO();
                topicParam.action = 1;
                topicParam.formId = data.formId;
                TopicFormDetailsDTO topicTableDetail = await formBLL.GetDynamiFormDetailsBLL(connectionString, topicParam);
                dataParam.formId = data.formId;
                dataParam.formTableName = topicTableDetail.FormTableName;
                GenerateDynamicFormData dataParam1 = new GenerateDynamicFormData();
                dataParam1.formId = data.formId;
                dataParam1.formTableName = topicTableDetail.FormTableName;
                dataParam1.action = 12;
                dataParam1.created_by = data.userId;
                var checkMaxRecord = (await formBLL.GetDynamicFormDataTotalRecordBLL(connectionString, dataParam1));
                if (data.action == 1 && (topicTableDetail.max_Records == checkMaxRecord.totalRecordsByTopic || topicTableDetail.maxRecord == checkMaxRecord.totalRecords || data.IsMaxOneRecordPerUser == true || data.IsMaxOneRecordPerUser == false))
                {

                    dataResult.formId = data.formId;
                    dataResult.created_by = data.created_by;
                    RecordAccessSecurityDTO recordaccess = null;
                    RecordAccessSecurityDTO recordAccessSecurityParam = new RecordAccessSecurityDTO();
                    recordAccessSecurityParam.action = 1;
                    recordAccessSecurityParam.formId = data.formId;
                    recordAccessSecurityParam.created_by = data.userId;
                    recordaccess = await GetRecordAccessSecurityResp(connectionString, recordAccessSecurityParam);
                    if (topicTableDetail.max_Records == checkMaxRecord.totalRecordsByTopic)
                    {
                        dataResult.res = -1;
                        dataResult.Message = "Topic Max record Exceed";
                        return dataResult;
                    }
                    else if (checkMaxRecord.totalRecords != 0 && topicTableDetail.maxRecord == checkMaxRecord.totalRecords)
                    {
                        dataResult.res = -1;
                        dataResult.Message = "Form Max record Exceed";
                        return dataResult;
                    }

                    else if (recordaccess.insert.roles.Count() > 0 && recordaccess.insert != null)
                    {
                        IEnumerable<Form_Roles> formRoles = null;
                        int userRole = 3;
                        if (data.created_by != data.userId)
                        {
                            Form_Roles formRolesParam = new Form_Roles();
                            formRolesParam.action = 5;
                            formRolesParam.formId = data.formId;
                            formRolesParam.created_by = data.created_by;
                            formRolesParam.userId = data.userId;
                            formRoles = await ManageFormRolesResp(connectionString, formRolesParam);
                        }
                        if (formRoles != null)
                            if (formRoles.Count() > 0)
                                userRole = formRoles.FirstOrDefault().role;
                        if (recordaccess.insert.roles != null)
                        {
                            if (recordaccess.insert.roles.Where(x => x.ToString().Contains(userRole.ToString())).ToList().Count == 0)
                            {
                                dataResult.res = -1;
                                dataResult.Message = "You are not allowed to do this operation. Form Based Roles";
                                return dataResult;
                            }
                            else if (checkMaxRecord.totalRecordsByUser >= 1 && recordaccess.max_one_record_per_user == true)
                            {


                                dataResult.res = -1;
                                dataResult.Message = "Form is Allowing per user record Exceed";
                                return dataResult;

                            }
                            else
                            {

                            }

                        }
                    }

                    else if (checkMaxRecord.totalRecordsByUser >= 1 && recordaccess.max_one_record_per_user == true)
                    {


                        dataResult.res = -1;
                        dataResult.Message = "Form is Allowing per user record Exceed";
                        return dataResult;

                    }
                }
                if (data.action == 1 || data.action == 2)
                {

                    FormTable formTable = new FormTable();
                    formTable.action = 4;
                    formTable.formId = data.formId;
                    var formDetails = (await formBLL.ManageFormBLL(connectionString, formTable)).FirstOrDefault();



                    Form_FieldsTable formFieldData = new Form_FieldsTable();
                    formFieldData.action = 7;
                    formFieldData.formId = data.formId;
                    IEnumerable<Form_FieldsTable> formfields = await formBLL.ManageFormFieldsBLL(connectionString, formFieldData);

                    var formFieldsDataFrom = JsonConvert.DeserializeObject<IEnumerable<FormFieldList>>(data.formfieldDataListTemp);

                    List<FieldsJSON> fieldsJSONlist = new List<FieldsJSON>();
                    formfields.ToList().ForEach(c => fieldsJSONlist.Add(JsonConvert.DeserializeObject<FieldsJSON>(c.fieldValidationRule)));
                    FormTable formParam = new FormTable();
                    if (fieldsJSONlist.Count() > 0)
                    {
                        var fieldsJSONlistFilter = fieldsJSONlist.Where(x => x.Referral_Forms != null).ToList();
                        if (fieldsJSONlistFilter != null)
                        {

                        }
                    }



                    var autoGeneratedId = "";
                    if (formfields.Where(x => x.fieldType == "autogenerated-field").FirstOrDefault() != null)
                        autoGeneratedId = formfields.Where(x => x.fieldType == "autogenerated-field").FirstOrDefault().fieldName;


                    //string formTableColumnName = "formGroupKey,formID,userID,Current_Status,cycle,MasterFormID,MasterFormRow,formRecordStatus,";
                    string formTableColumnName = "";
                    if (data.current_status == null)
                        data.current_status = "0";
                    if (data.MasterFormRow == null)
                        data.MasterFormRow = "0";
                    //string formTableColumnData = "'" + data.formGroupKey + "','" + data.formId + "','" + data.userId + "','" + data.current_status + "' ,'" + data.cycle + "' ,'" + data.MasterFormId + "' " +
                    //    ",'" + data.MasterFormRow + "','" + data.formRecordStatus + "',";
                    string formTableColumnData = "'" + data.UserId + "',";


                    //string updatedformTableColumnData = "formGroupKey='" + data.formGroupKey + "', formID='" + data.formId + "',userID='" + data.userId + "',Current_Status='" + data.current_status + "' ,cycle='" + data.cycle + "' ,MasterFormID='" + data.MasterFormId + "' " +
                    //    ",MasterFormRow='" + data.MasterFormRow + "' ,formRecordOrder='" + data.formRecordOrder + "' ,formRecordStatus='" + data.formRecordStatus + "',";

                    string updatedformTableColumnData = "UpdatedBy='" + data.UserId + "',";

                    //string updatedformTableColumnDataForReferrence = "formGroupKey='" + data.formGroupKey + "',formID='" + data.formId + "',userID='" + data.userId + "',Current_Status='" + data.current_status + "' ,cycle='" + data.cycle + "' ,MasterFormID='" + data.MasterFormId + "' " +
                    //   ",MasterFormRow='" + data.MasterFormRow + "' ,formRecordOrder='" + data.formRecordOrder + "' ,formRecordStatus='" + data.formRecordStatus + "' ,";

                    string updatedformTableColumnDataForReferrence = "createdby='" + data.UserId + "' ,";

                    GenerateDynamicFormData dynamiUserEditParam = new GenerateDynamicFormData();
                    dynamiUserEditParam.action = 13;
                    dynamiUserEditParam.lastUpdated_at = data.updated_at;
                    if (data.updated_by != 0)
                        dynamiUserEditParam.created_by = data.updated_by;
                    else
                        dynamiUserEditParam.created_by = data.created_by;
                    dynamiUserEditParam.Id = data.Id;
                    //dynamiUserEditParam.formTableName = dataParam1.formTableName;
                    dynamiUserEditParam.formTableName = await GetTableName(dataParam1.formId);

                    if (data.formReferrenceFieldsList != null && data.formReferrenceFieldsList != "")
                    {
                        JArray formReferrenceFieldsList = JArray.Parse(data.formReferrenceFieldsList);
                        string updationMethod = "";
                        string strReferralFormField = "";
                        string formGroupKey = "";
                        string strReferralForm = "";
                        string strReferralFormName = "";
                        string strReferralData = "";
                        string strReferralOldData = "";
                        string IdReferData = "0";
                        string strMasterFormRow = "";
                        string strMasterFormId = "";
                        foreach (var ReferrenceField in formReferrenceFieldsList.Children())
                        {

                            List<JProperty> itemProperties = ReferrenceField.Children<JProperty>().ToList();
                            formGroupKey = (itemProperties.FirstOrDefault(x => x.Name == "formGroupKey") != null ? itemProperties.FirstOrDefault(x => x.Name == "formGroupKey").Value.ToString().Trim() : "");
                            updationMethod = (itemProperties.FirstOrDefault(x => x.Name == "update_operation") != null ? itemProperties.FirstOrDefault(x => x.Name == "update_operation").Value.ToString().Trim() : "");
                            strReferralFormField = (itemProperties.FirstOrDefault(x => x.Name == "Update_Form_Field") != null ? itemProperties.FirstOrDefault(x => x.Name == "Update_Form_Field").Value.ToString().Trim() : "");
                            strReferralForm = (itemProperties.FirstOrDefault(x => x.Name == "Default_Value") != null ? itemProperties.FirstOrDefault(x => x.Name == "Default_Value").Value.ToString().Trim() : "");
                            strReferralFormName = (itemProperties.FirstOrDefault(x => x.Name == "name") != null ? itemProperties.FirstOrDefault(x => x.Name == "name").Value.ToString().Trim() : "");
                            strReferralOldData = (itemProperties.FirstOrDefault(x => x.Name == "oldValue") != null ? itemProperties.FirstOrDefault(x => x.Name == "oldValue").Value.ToString().Trim() : "");
                            strReferralData = formFieldsDataFrom.FirstOrDefault(x => x.name == strReferralFormName.ToString()).value;
                            IdReferData = (itemProperties.FirstOrDefault(x => x.Name == "Id") != null ? itemProperties.FirstOrDefault(x => x.Name == "Id").Value.ToString().Trim() : "0");
                            strMasterFormRow = (itemProperties.FirstOrDefault(x => x.Name == "MasterFormRow") != null ? itemProperties.FirstOrDefault(x => x.Name == "MasterFormRow").Value.ToString().Trim() : "");
                            strMasterFormId = (itemProperties.FirstOrDefault(x => x.Name == "MasterFormId") != null ? itemProperties.FirstOrDefault(x => x.Name == "MasterFormId").Value.ToString().Trim() : "");
                        }

                        GenerateDynamicFormData dataParamRefer = new GenerateDynamicFormData();
                        dataParamRefer.Id = Convert.ToInt32(IdReferData);
                        TopicFormDetailsDTO topicParam1 = new TopicFormDetailsDTO();
                        topicParam1.action = 1;
                        topicParam1.formId = Convert.ToInt32(strReferralForm);
                        TopicFormDetailsDTO topicTableDetail1 = await formBLL.GetDynamiFormDetailsBLL(connectionString, topicParam1);
                        dataParamRefer.formTableName = topicTableDetail1.FormTableName;
                        dataParamRefer.formId = topicTableDetail1.formId;
                        dataParamRefer.action = dataParam.action;
                        if (data.action == 1)
                        {
                            Form_DataTable formDataParam1 = new Form_DataTable();
                            formDataParam1.action = 2;
                            formDataParam1.fieldName = strReferralFormField;
                            formDataParam1.fieldDataText = CommonFunctions.calculateReferrenceData(
                                updationMethod,
                                Convert.ToInt32(strReferralOldData),
                                Convert.ToInt32(strReferralData), Convert.ToInt32(strReferralData)).ToString();
                            formDataParam1.formFieldId = formfields.FirstOrDefault().form_fieldsId;
                            if (formGroupKey == "" && formGroupKey != null)
                            {
                                formGroupKey = data.formGroupKey;
                            }
                            formDataParam1.formGroupKey = formGroupKey;
                            formDataParam1.formId = formfields.FirstOrDefault().formId;
                            formDataParam1.topicId = formfields.FirstOrDefault().topicId;
                            formDataParam1.applicationId = formfields.FirstOrDefault().applicationId;
                            formDataParam1.created_by = data.created_by;
                            formDataParam1.created_ip = data.created_ip;
                            formDataParam1.updated_by = data.updated_by;
                            formDataParam1.updated_ip = data.updated_ip;
                            if (formDataParam1.action == 2)
                            {
                                updatedformTableColumnDataForReferrence = "";
                                updatedformTableColumnDataForReferrence += "[" + formDataParam1.fieldName + "]=N'" + formDataParam1.fieldDataText.ToString() + "'" + ",";
                                dataParamRefer.Query = updatedformTableColumnDataForReferrence.Substring(0, updatedformTableColumnDataForReferrence.Length - 1);
                            }
                            dataParamRefer.action = formDataParam1.action;
                            dataResult = await formBLL.GenerateDynamicFormDataBLL(connectionString, dataParamRefer);
                        }
                        if (data.action == 2)
                        {
                            Form_DataTable formDataParam1 = new Form_DataTable();
                            formDataParam1.action = 2;
                            formDataParam1.fieldName = strReferralFormField;

                            formDataParam1.formFieldId = formfields.FirstOrDefault().form_fieldsId;
                            formDataParam1.formGroupKey = formGroupKey;
                            formDataParam1.formId = formfields.FirstOrDefault().formId;
                            formDataParam1.topicId = formfields.FirstOrDefault().topicId;
                            formDataParam1.applicationId = formfields.FirstOrDefault().applicationId;
                            formDataParam1.created_by = data.created_by;
                            formDataParam1.created_ip = data.created_ip;
                            formDataParam1.updated_by = data.updated_by;
                            formDataParam1.updated_ip = data.updated_ip;
                            List<IDictionary<string, object>> list = null;
                            FormDataToOne formDataToOneParam = new FormDataToOne();
                            formDataToOneParam.action = 2;
                            formDataToOneParam.formId = formfields.FirstOrDefault().formId;
                            if (formGroupKey == "" && formGroupKey != null)
                            {
                                formGroupKey = data.formGroupKey;
                            }
                            formDataParam1.formGroupKey = formGroupKey;
                            GenerateDynamicFormData customData = new GenerateDynamicFormData();
                            customData.action = 4;
                            customData.formTableName = dataParamRefer.formTableName;
                            customData.Id = Convert.ToInt32(strMasterFormRow);
                            list = await formBLL.GenerateDynamicFormDataGetDetailsBLL(connectionString, customData);
                            if (list.Count() > 0)
                            {
                                int resultValue = Convert.ToInt32(list[0][formDataParam1.fieldName]);
                                formDataParam1.fieldDataText = strReferralData;
                                formDataParam1.fieldDataText = CommonFunctions.calculateReferrenceData(updationMethod, resultValue,
                            Convert.ToInt32(strReferralData), Convert.ToInt32(strReferralOldData)).ToString();

                            }
                            if (data.action == 2)
                            {
                                updatedformTableColumnDataForReferrence = "";
                                updatedformTableColumnDataForReferrence += "[" + formDataParam1.fieldName + "]=N'" + formDataParam1.fieldDataText.ToString() + "'" + ",";
                                dataParamRefer.Query = updatedformTableColumnDataForReferrence.Substring(0, updatedformTableColumnDataForReferrence.Length - 1);



                                dynamiUserEditParam.Id = dataParamRefer.Id;
                                dynamiUserEditParam.formTableName = dataParamRefer.formTableName;
                                var checkMultipleUserEdit = (await formBLL.GetDynamicFormDataTotalRecordBLL(connectionString, dynamiUserEditParam)).DiffDateTimeUpdateInSecond;
                                if (checkMultipleUserEdit != 0)
                                {
                                    dataResult.formId = data.formId;
                                    dataResult.res = -1;
                                    dataResult.Message = "Form data is already updated. Refresh the page to get update form data.";
                                    return dataResult;
                                }

                            }
                            dataParamRefer.action = 2;
                            if (data.formGroupKey != "")
                                dataParamRefer.Id = Convert.ToInt32(customData.Id);
                            dataResult = await formBLL.GenerateDynamicFormDataBLL(connectionString, dataParamRefer);
                        }
                    }


                    if (data.action == 2)
                    {
                        var tempResult = (await formBLL.GetDynamicFormDataTotalRecordBLL(connectionString, dynamiUserEditParam));
                        if (tempResult != null)
                        {
                            var checkMultipleUserEdit = tempResult.DiffDateTimeUpdateInSecond;
                            if (checkMultipleUserEdit != 0)
                            {
                                dataResult.formId = data.formId;
                                dataResult.res = -1;
                                dataResult.Message = "Form data is already updated. Refresh the page to get update form data.";
                                return dataResult;
                            }
                        }
                    }
                    if (formDetails.currentFormType == 1)
                    {
                        GenerateDynamicFormData dataParam2 = new GenerateDynamicFormData();
                        dataParam2.action = 15;
                        dataParam2.formId = topicParam.formId;
                        var start = "";
                        int resourcesId = 0;
                        int activityId = 0;
                        if (formFieldsDataFrom.Where(x => x.name == "start").FirstOrDefault() != null)
                            start = formFieldsDataFrom.Where(x => x.name == "start").FirstOrDefault().value.ToString();
                        if (start != "")
                        {

                            if (formFieldsDataFrom.Where(x => x.name == "resources").FirstOrDefault() != null)
                            {
                                var endDatetime = formFieldsDataFrom.Where(x => x.name == "end").FirstOrDefault().value.ToString();
                                resourcesId = Convert.ToInt32(formFieldsDataFrom.Where(x => x.name == "resources").FirstOrDefault().value);
                                activityId = Convert.ToInt32(formFieldsDataFrom.Where(x => x.name == "activities").FirstOrDefault().value);
                                dataParam2.Query = " select distinct f.formgroupkey,  [start],[end] from " + topicTableDetail.FormTableName + " f " +
                                  " inner join form_calenderreferrence fc on f.formgroupkey = fc.formgroupkey " +
                               " inner join form_calender_settingsConfig fcs on f.formid = fcs.formid where (" +
                              " (CAST('" + start + "' as time) < CAST(start as time) and CAST('" + endDatetime + "' as time) > CAST([end] as time) )" +
                                  " or (CAST(start as time) > CAST('" + start + "' as time) and CAST(start as time) < CAST('" + endDatetime + "' as time))" +
                                  " or (CAST([end] as time) > CAST('" + start + "' as time) and CAST([end] as time) < CAST('" + endDatetime + "' as time))" +
                                  " or (CAST(start as time) = CAST('" + start + "' as time) and CAST([end] as time) = CAST('" + endDatetime + "' as time)) ) " +
                                  " and CAST(start as date) = CAST('" + start + "' as date)   " +
                                  "    and(fc.referrenceformid =  " + data.ActivityFormId + " and fc.referrenceId = " + activityId + ")" +
                                  "    and fcs.eventoverlap = 0 and fcs.resourceForm = " + data.ActivityFormId + "  ";
                                //dataParam2.Query = " select distinct f.formgroupkey,  [start],[end] from " + topicTableDetail.FormTableName + " f " +
                                //    " inner join form_calenderreferrence fc on f.formgroupkey = fc.formgroupkey " +
                                // " inner join form_calender_settingsConfig fcs on f.formid = fcs.formid where "+
                                //" ( CAST(start as time) between CAST((CAST('" + start + "' as datetime)+ CAST('00:01' AS datetime))as time) and " +
                                //    " CAST((CAST('" + endDatetime + "' as datetime) - CAST('00:01' AS datetime)) as time)" +
                                //    " or  CAST([end] as time) between CAST((CAST('" + endDatetime + "' as datetime)-CAST('00:01' AS datetime))as time) and" +
                                //    " CAST((CAST('" + start + "' as datetime) + CAST('00:01' AS datetime)) as time)" +
                                //    "   and CAST(start as date)<= CAST('" + start + "' as date)  )" +
                                //    "    and(fc.referrenceformid =  " + data.ActivityFormId + " and fc.referrenceId = " + activityId + ")" +
                                //    "    and fcs.eventoverlap = 0 and fcs.resourceForm = " + data.ActivityFormId + "  ";
                                //dataParam2.Query = " select distinct f.formgroupkey, CONVERT(VARCHAR(16), CONVERT(DATETIME, [start],0),126) from " + topicTableDetail.FormTableName + " f inner join form_calenderreferrence fc on f.formgroupkey = fc.formgroupkey " +
                                //    " inner join form_calender_settingsConfig fcs on f.formid = fcs.formid where " +
                                //    " (CAST(start as time)<= CAST('"+ start + "' as time) and CAST([end] as time)>= CAST('" + start + "' as time)) " +
                                //    " and(CAST(start as time) <= CAST('"+ endDatetime + "' as time) and CAST([end] as time) <= CAST('" + endDatetime + "' as time)) " +
                                //    " and CAST(start as date)<= CAST('"+ start + "' as date) "+
                                //    "  and (fc.referrenceformid = " + data.resourceFormId + " and fc.referrenceId =" + resourcesId + "  or fc.referrenceformid = " + data.ActivityFormId + " and fc.referrenceId =" + activityId + " ) and fcs.eventoverlap = 0 and fcs.resourceForm = " + data.resourceFormId + "  ";
                                var resultCheckForOverlapping = (await formBLL.GetDynamicFormDataListBLL(connectionString, dataParam2));
                                if (resultCheckForOverlapping.FirstOrDefault() != null)
                                {
                                    if (resultCheckForOverlapping.FirstOrDefault().formGroupKey != "")
                                    {
                                        dataResult.formId = data.formId;
                                        dataResult.res = -1;
                                        dataResult.Message = "cannot overlap same dimension entry in same timeslot.";
                                        return dataResult;
                                    }
                                }
                            }

                            if (formFieldsDataFrom.Where(x => x.name == "activities").FirstOrDefault() != null)
                            {
                                var endDatetime = formFieldsDataFrom.Where(x => x.name == "end").FirstOrDefault().value.ToString();
                                var allDay = formFieldsDataFrom.Where(x => x.name == "allDay").FirstOrDefault().value.ToString();
                                activityId = Convert.ToInt32(formFieldsDataFrom.Where(x => x.name == "activities").FirstOrDefault().value);
                                if (allDay == "false")
                                {
                                    //dataParam2.Query = " select distinct f.formgroupkey,  [start],[end] from " + topicTableDetail.FormTableName + " f " +
                                    //    " inner join form_calenderreferrence fc on f.formgroupkey = fc.formgroupkey " +
                                    // " inner join form_calender_settingsConfig fcs on f.formid = fcs.formid where " +
                                    //" ( CAST(start as time) between CAST((CAST('" + start + "' as datetime)+ CAST('00:00' AS datetime))as time) and " +
                                    //    " CAST((CAST('" + endDatetime + "' as datetime) + CAST('00:00' AS datetime)) as time)" +
                                    //    " or  CAST([end] as time) between CAST((CAST('" + start  + "' as datetime)+CAST('00:00' AS datetime))as time) and" +
                                    //    " CAST((CAST('" + endDatetime + "' as datetime) + CAST('00:01' AS datetime)) as time)" +
                                    //    "   and CAST(start as date)= CAST('" + start + "' as date)  )" +
                                    //    "    and(fc.referrenceformid =  " + data.ActivityFormId + " and fc.referrenceId = " + activityId + ")" +
                                    //    "    and fcs.eventoverlap = 0 and fcs.resourceForm = " + data.ActivityFormId + "  ";

                                    dataParam2.Query = " select distinct f.formgroupkey,  [start],[end] from " + topicTableDetail.FormTableName + " f " +
                                     " inner join form_calenderreferrence fc on f.formgroupkey = fc.formgroupkey " +
                                  " inner join form_calender_settingsConfig fcs on f.formid = fcs.formid where (" +
                                  " (CAST('" + start + "' as time) < CAST(start as time) and CAST('" + endDatetime + "' as time) > CAST([end] as time) )" +
                                  " or (CAST(start as time) > CAST('" + start + "' as time) and CAST(start as time) < CAST('" + endDatetime + "' as time))" +
                                  " or (CAST([end] as time) > CAST('" + start + "' as time) and CAST([end] as time) < CAST('" + endDatetime + "' as time))" +
                                  " or (CAST(start as time) = CAST('" + start + "' as time) and CAST([end] as time) = CAST('" + endDatetime + "' as time)) ) " +
                                  " and CAST(start as date) = CAST('" + start + "' as date)   " +
                                     "    and(fc.referrenceformid =  " + data.ActivityFormId + " and fc.referrenceId = " + activityId + ")" +
                                     "    and fcs.eventoverlap = 0 and fcs.resourceForm = " + data.ActivityFormId + "  ";
                                }
                                else
                                {
                                    dataParam2.Query = " select distinct f.formgroupkey, [start],[end] from " + topicTableDetail.FormTableName + " f " +
                                     " inner join form_calenderreferrence fc on f.formgroupkey = fc.formgroupkey " +
                                  " inner join form_calender_settingsConfig fcs on f.formid = fcs.formid where " +
                                 "  CAST(start as date)= CAST('" + start + "' as date) " +
                                     "    and(fc.referrenceformid =  " + data.ActivityFormId + " and fc.referrenceId = " + activityId + ")" +
                                     "    and fcs.eventoverlap = 0 and fcs.resourceForm = " + data.ActivityFormId + "  ";
                                }

                                var resultCheckForOverlapping = (await formBLL.GetDynamicFormDataListBLL(connectionString, dataParam2));
                                if (resultCheckForOverlapping.FirstOrDefault() != null)
                                {
                                    if (resultCheckForOverlapping.FirstOrDefault().formGroupKey != "")
                                    {

                                        dataResult.formId = data.formId;
                                        dataResult.res = -1;
                                        dataResult.Message = "cannot overlap same dimension entry in same timeslot.";
                                        return dataResult;


                                    }
                                }
                            }
                        }
                    }


                    Room_History roomParam = new Room_History();
                    roomParam.formId = data.formId;
                    roomParam.type = "form_chat";
                    Guid g = Guid.NewGuid();
                    string GuidString = Convert.ToBase64String(g.ToByteArray());
                    GuidString = GuidString.Replace("=", "u");
                    GuidString = GuidString.Replace("+", "p");
                    GuidString = GuidString.Replace("/", "d");
                    GuidString = GuidString.Replace(@"\", "-");
                    roomParam.roomId = roomParam.roomId == null ? GuidString : roomParam.roomId;
                    if (roomParam.type == "form_chat")
                    {
                        roomParam.action = 2;
                    }
                    var roomDetails = await formBLL.ManageRoomHistoryBLL(connectionString, roomParam);
                    var chatCrudHistory = "";
                    if (data.action == 1)
                    {
                        chatCrudHistory += data.name + " has inserted a record. <br/>";
                    }
                    else if (data.action == 2)
                    {
                        chatCrudHistory += data.name + "  has updated a record. <br/>";
                    }

                    if (formDetails.notificationDetails == "true")
                    {
                        if (roomDetails != null)
                        {
                            chatCrudHistory += "<table><tbody><tr><td>";
                        }
                        else
                        {

                            chatCrudHistory += "<table><tbody><tr><td>";
                        }
                    }
                    var getFormGroupKey = new List<GenerateDynamicFormData>();
                    foreach (var dataTemp in formFieldsDataFrom)
                    {
                        if (dataTemp.name != "CreatedBy")
                        {
                            Form_DataTable formDataParam = new Form_DataTable();
                            var searchFilter = "";
                            if (dataTemp.name.Contains("["))
                            {
                                var temp = dataTemp.name.Split('[');
                                if (temp.Count() > 0)
                                    searchFilter = temp[0];
                                if (tableId != searchFilter && isTableDone == false)
                                {
                                    tableId = searchFilter;
                                    isTableDone = true;
                                }
                                else
                                {

                                }

                            }
                            else
                            {
                                searchFilter = dataTemp.name;
                            }
                            var formnameddd = formfields.Where(x => x.fieldName == searchFilter).FirstOrDefault();
                            if (formnameddd != null)
                            {
                                if (formnameddd.fieldType != "header" && formnameddd.fieldType != "Line" && formnameddd.fieldType != "button" && formnameddd.fieldType != "tabulator")
                                {
                                    if (formnameddd != null || formnameddd.fieldType == "file")
                                    {
                                        if (formnameddd != null)
                                        {

                                            if (formnameddd.fieldType != "tabulator" && formnameddd.fieldType != "table")
                                            {
                                                Newtonsoft.Json.Linq.JObject result = Newtonsoft.Json.Linq.JObject.Parse(formnameddd.fieldValidationRule);
                                                var jsonResponse1 = result.Children<Newtonsoft.Json.Linq.JProperty>();
                                                var List_column2 = jsonResponse1.FirstOrDefault(x => x.Name == "List_column2") != null ?
                                                  jsonResponse1.FirstOrDefault(x => x.Name == "List_column2").Value.ToString() : "No";
                                                var List_column1 = jsonResponse1.FirstOrDefault(x => x.Name == "List_column1") != null ?
                                                     jsonResponse1.FirstOrDefault(x => x.Name == "List_column1").Value.ToString() : "No";
                                                if (formnameddd.fieldType == "select")
                                                {

                                                    var Use_as_tags = jsonResponse1.FirstOrDefault(x => x.Name == "Use_as_tags") != null ?
                                                         jsonResponse1.FirstOrDefault(x => x.Name == "Use_as_tags").Value.ToString() : "No";
                                                    var strReferralForm = jsonResponse1.FirstOrDefault(x => x.Name == "Referral_Forms") != null ?
                           jsonResponse1.FirstOrDefault(x => x.Name == "Referral_Forms").Value.ToString() : ""
                           ;
                                                    if (Use_as_tags == "YeswithMultipleFreshEntry")
                                                    {
                                                        dataTemp.value = dataTemp.value.Replace(",", "@");
                                                    }
                                                    if (List_column1 == "No" && strReferralForm != "")
                                                    {
                                                        FormTable formTable1 = new FormTable();
                                                        formTable1.action = 4;
                                                        formTable1.formId = Convert.ToInt32(strReferralForm);
                                                        var formDetails1 = (await formBLL.ManageFormBLL(connectionString, formTable1)).FirstOrDefault();

                                                        if (formDetails1.currentFormType == 1)
                                                        {
                                                            GenerateDynamicFormData dataParam2 = new GenerateDynamicFormData();
                                                            dataParam2.action = 15;
                                                            TopicFormDetailsDTO topicParam1 = new TopicFormDetailsDTO();
                                                            topicParam1.action = 1;
                                                            topicParam1.formId = Convert.ToInt32(strReferralForm);
                                                            TopicFormDetailsDTO topicTableDetail1 = await formBLL.GetDynamiFormDetailsBLL(connectionString, topicParam1);
                                                            dataParam2.formTableName = topicTableDetail1.FormTableName;
                                                            var calenderSlot = formFieldsDataFrom.Where(x => x.name == formnameddd.fieldName).FirstOrDefault();
                                                            dataParam2.Query = " select formGroupKey from " + dataParam2.formTableName + " where Id=" + calenderSlot.value + "";
                                                            getFormGroupKey = await formBLL.GetDynamicFormDataListBLL(connectionString, dataParam2);

                                                        }
                                                    }
                                                }

                                                if (formDetails.notificationDetails == "true" && List_column2 == "Yes")
                                                    chatCrudHistory += "<div><strong> " + formnameddd.fieldLabel + ":</strong> " + dataTemp.value + "  </div>";
                                                var formnamedddfirst = formnameddd;
                                                formDataParam.action = data.action;
                                                formDataParam.fieldName = dataTemp.name;
                                                if (formnameddd.fieldType == "file")
                                                {
                                                    if (dataTemp.value != null && dataTemp.value != "")
                                                    {
                                                        var listFiles = dataTemp.value;
                                                        if (listFiles.Length > 0)
                                                        {
                                                            var fileTemp = listFiles.Split(',');
                                                            if (fileTemp != null)
                                                            {
                                                                if (fileTemp != null)
                                                                {

                                                                }
                                                                formDataParam.fieldDataMultimedia = dataTemp.value;
                                                            }
                                                            else
                                                            {
                                                                formDataParam.fieldDataText = dataTemp.value;
                                                            }
                                                        }
                                                    }
                                                }
                                                else
                                                {
                                                    if (formnameddd.fieldType == "number")
                                                    {
                                                        decimal colval;
                                                        if (Decimal.TryParse(dataTemp.value, out colval))
                                                            dataTemp.value = colval.ToString();
                                                        else
                                                            dataTemp.value = "0";
                                                    }
                                                    else
                                                    {
                                                        formDataParam.fieldDataText = dataTemp.value;
                                                    }
                                                }
                                                formDataParam.formFieldId = formnamedddfirst.form_fieldsId;
                                                formDataParam.formGroupKey = data.formGroupKey;
                                                formDataParam.formId = formnamedddfirst.formId;
                                                formDataParam.topicId = formnamedddfirst.topicId;
                                                formDataParam.applicationId = formnamedddfirst.applicationId;
                                                formDataParam.created_by = formnamedddfirst.created_by;
                                                formDataParam.created_ip = data.created_ip;
                                                formDataParam.updated_by = formnamedddfirst.updated_by;
                                                formDataParam.updated_ip = data.updated_ip;
                                                formTableColumnName += "[" + formDataParam.fieldName + "],";
                                                if (formDataParam.fieldName == "start" || formDataParam.fieldName == "end")
                                                {
                                                    var val = dataTemp.value.ToString();
                                                    string utc = Convert.ToDateTime(val).ToString("yyyy-MM-ddTHH\\:mm\\:ss");

                                                    dataTemp.value = utc;
                                                }
                                                formTableColumnData += "N'" + (dataTemp.value != null ? dataTemp.value.ToString() : " ") + "'" + ",";
                                                if (data.action == 2)
                                                {
                                                    if (formnameddd.fieldType == "select")
                                                    {

                                                        var Use_as_tags = jsonResponse1.FirstOrDefault(x => x.Name == "Use_as_tags") != null ?
                                                             jsonResponse1.FirstOrDefault(x => x.Name == "Use_as_tags").Value.ToString() : "No";
                                                        if (Use_as_tags != "YeswithMultipleFreshEntry")
                                                        {
                                                            updatedformTableColumnData += "[" + formDataParam.fieldName + "]=N'" + (dataTemp.value != null ? dataTemp.value.ToString() : " ") + "'" + ",";
                                                        }
                                                    }
                                                    else
                                                    {
                                                        updatedformTableColumnData += "[" + formDataParam.fieldName + "]=N'" + (dataTemp.value != null ? dataTemp.value.ToString() : " ") + "'" + ",";
                                                    }
                                                }
                                            }

                                            else if (formnameddd.fieldType == "table" && isTableDone)
                                            {
                                                var tableDataValue = "{";
                                                tableId = formnameddd.fieldName;
                                                var tableFieldId = formfields.Where(x => x.fieldName == tableId).FirstOrDefault();
                                                if (tableFieldId != null)
                                                {
                                                    var columnsTotal = JsonConvert.DeserializeObject<formTableColumnNRows>(tableFieldId.fieldValidationRule);
                                                    var checkColumnlist = columnsTotal.columnHeadings.Split('|');
                                                    var columns = columnsTotal.columns.Length > 0 ? Convert.ToInt32(columnsTotal.columns) : 0;
                                                    if (columns == checkColumnlist.Length) { }
                                                    else
                                                    {
                                                        columns = checkColumnlist.Length;
                                                    }
                                                    var rows = columnsTotal.rows.Length > 0 ? Convert.ToInt32(columnsTotal.rows) : 0;
                                                    var lastField = formFieldsDataFrom.Where(x => x.name.Contains(formnameddd.fieldName)).LastOrDefault();
                                                    if (lastField != null)
                                                    {
                                                        var listRows = lastField.name.Split('-');
                                                        var rowsField = listRows[listRows.Length - 1].Substring(0, listRows[listRows.Length - 1].IndexOf(']'));
                                                        if (rowsField != "")
                                                        {
                                                            rows = Convert.ToInt32(rowsField);
                                                        }
                                                    }
                                                    if (columnsTotal.columnHeadings.Contains("{"))
                                                    {



                                                        var columnheads = columnsTotal.columnHeadings;
                                                        var list = columnheads.Split('|');
                                                        for (int k = 1; k <= list.Length; k++)
                                                        {
                                                            var fieldId = "";
                                                            tableDataValue += "\"column-" + k + "\":\'\'{";
                                                            var rowsData = "";
                                                            for (int j = 1; j <= rows; j++)
                                                            {

                                                                if (list[k - 1].Contains('{'))
                                                                {

                                                                    var subHeading = list[k - 1].Replace('{', ' ').Replace('}', ' ');
                                                                    var subList = subHeading.Split(',');
                                                                    rowsData += "\"row-" + j + "\":\"";
                                                                    var nestedData = "[";
                                                                    for (int ss = 1; ss <= subList.Length; ss++)
                                                                    {
                                                                        fieldId = formnameddd.fieldName + "[column-" + k + "][row-" + j + "][" + ss + "]";
                                                                        var exists = formFieldsDataFrom.Where(x => x.name == fieldId).ToList();
                                                                        if (exists.Count >= 1)
                                                                        {
                                                                            nestedData += exists.FirstOrDefault().value + "_";
                                                                        }
                                                                        formFieldsDataFrom = formFieldsDataFrom.Where(x => x.name != fieldId).ToList();
                                                                    }
                                                                    nestedData = nestedData.Substring(0, nestedData.Length - 1);
                                                                    rowsData += nestedData + "]\"";
                                                                    tableDataValue += rowsData + "}\'\';";
                                                                    rowsData = "";
                                                                }
                                                                else
                                                                {
                                                                    fieldId = formnameddd.fieldName + "[column-" + k + "][row-" + j + "]";
                                                                    var exists = formFieldsDataFrom.Where(x => x.name == fieldId).ToList();
                                                                    if (exists.Count == 1)
                                                                    {
                                                                        var valData = exists.FirstOrDefault().value;
                                                                        if (valData != "")
                                                                        {
                                                                            if (valData.Contains(":"))
                                                                            {
                                                                                valData = valData.Replace(":", fieldId);
                                                                            }
                                                                        }
                                                                        if (j == rows)
                                                                        {
                                                                            rowsData += "\"row-" + j + "\":\"" + valData + "\"";
                                                                        }
                                                                        else
                                                                        {
                                                                            rowsData += "\"row-" + j + "\":\"" + valData + "\";";
                                                                        }
                                                                        formFieldsDataFrom = formFieldsDataFrom.Where(x => x.name != fieldId).ToList();


                                                                    }
                                                                    formFieldsDataFrom = formFieldsDataFrom.Where(x => x.name != fieldId).ToList();

                                                                }
                                                            }
                                                            if (k == columns)
                                                                tableDataValue += rowsData + "}\'\'}";
                                                            else
                                                                tableDataValue += rowsData + "}\'\';";
                                                        }


                                                    }
                                                    else
                                                    {
                                                        for (int i = 1; i <= columns; i++)
                                                        {
                                                            tableDataValue += "\"column-" + i + "\":\'\'{";
                                                            var rowsData = "";
                                                            var fieldId = "";
                                                            for (int j = 1; j <= rows; j++)
                                                            {
                                                                fieldId = formnameddd.fieldName + "[column-" + i + "][row-" + j + "]";
                                                                var exists = formFieldsDataFrom.Where(x => x.name == fieldId).ToList();
                                                                if (exists.Count == 1)
                                                                {
                                                                    var valData = exists.FirstOrDefault().value;
                                                                    if (valData != "")
                                                                    {
                                                                        if (valData.Contains(":"))
                                                                        {
                                                                            valData = valData.Replace(":", fieldId);
                                                                        }
                                                                    }
                                                                    if (j == rows)
                                                                    {
                                                                        rowsData += "\"row-" + j + "\":\"" + valData + "\"";
                                                                    }
                                                                    else
                                                                    {
                                                                        rowsData += "\"row-" + j + "\":\"" + valData + "\";";
                                                                    }
                                                                    formFieldsDataFrom = formFieldsDataFrom.Where(x => x.name != fieldId).ToList();


                                                                }
                                                                formFieldsDataFrom = formFieldsDataFrom.Where(x => x.name != fieldId).ToList();
                                                            }
                                                            if (i == columns)
                                                                tableDataValue += rowsData + "}\'\'}";
                                                            else
                                                                tableDataValue += rowsData + "}\'\';";

                                                        }
                                                    }
                                                    formTableColumnName += "[" + tableFieldId.fieldName + "],";
                                                    formTableColumnData += "N\'" + tableDataValue.ToString() + "\'" + ",";
                                                    if (data.action == 2)
                                                    {
                                                        updatedformTableColumnData += "[" + tableFieldId.fieldName + "]=N'" + tableDataValue.ToString() + "'" + ",";
                                                    }
                                                }
                                                else
                                                {

                                                    var values = String.Join(",", dataTemp.value).ToArray();
                                                    var formnamedddfirst = dataTemp;
                                                    formTableColumnName += formnamedddfirst.name + ",";
                                                    formTableColumnData += "N'" + values.ToString() + "'" + ",";
                                                    if (data.action == 2)
                                                    {
                                                        updatedformTableColumnData += "[" + formnamedddfirst.name + "]=N'" + values.ToString() + "'" + ",";
                                                    }

                                                }
                                                formDataParam.action = data.action;
                                                formDataParam.applicationId = formnameddd.applicationId;
                                                formDataParam.formGroupKey = data.formGroupKey;
                                                formDataParam.formFieldId = formnameddd.form_fieldsId;
                                                formDataParam.formId = formnameddd.formId;
                                                formDataParam.topicId = formnameddd.topicId;
                                                isTableDone = false;
                                            }


                                        }
                                    }

                                }
                            }

                        }

                    }

                    var path = configuration.GetSection("baseURL").ToString();
                    if (formDetails.notificationDetails == "true")
                        chatCrudHistory += "</td></tr></tbody></table><br/></br/> <a target='_blank' href='" + path + "#/form/records/" + data.formId + "'>View Tabulator</a>";



                    if (data.action == 1)
                    {

                        dataParam.action = 1;
                        if (data.isDyEvent)
                        {
                            formTableColumnName += "actFormID,parentID,seperatedResColValues,seperatedColorValues,";
                            formTableColumnData += data.ActivityFormId + "," + data.parentID + ",'" + data.seperatedResColValues + "','" + data.seperatedColorValues + "',";
                        }
                        if (formDetails.currentFormType == 1)
                        {
                            if (data.seperatedFormIDs != null)
                                if (data.seperatedFormIDs.Contains(","))
                                {
                                    var formsList = data.seperatedFormIDs.Split(',');
                                    for (int i = 0; i < formsList.Count(); i++)
                                    {
                                        formTableColumnName += " resForm_" + formsList[i] + ",";
                                    }
                                    var formsListData = data.seperatedIds.Split(',');
                                    for (int i = 0; i < formsListData.Count(); i++)
                                    {
                                        formTableColumnData += " N'" + formsListData[i] + "',";
                                    }
                                }
                        }
                        dataParam.formTableColumnName = formTableColumnName.Substring(0, formTableColumnName.Length - 1);
                        dataParam.formTableColumnData = formTableColumnData.Substring(0, formTableColumnData.Length - 1);


                        var tagifyExists = formFieldsDataFrom.Where(x => x.name.Contains("_hidden_tags")).FirstOrDefault();
                        if (tagifyExists != null)
                        {


                            var parseString = JsonConvert.DeserializeObject<Dictionary<string, string>>(tagifyExists.value.ToString());
                            var name = tagifyExists.name.Substring(0, tagifyExists.name.IndexOf("_hidden_tags"));
                            if (formFieldsDataFrom.Where(x => x.name == name).FirstOrDefault() != null)
                            {
                                var formTableColumnName1 = dataParam.formTableColumnName.Split(',');
                                var formTableColumnData1 = dataParam.formTableColumnData.Split(',');
                                var tagifyValue = formFieldsDataFrom.Where(x => x.name == name).FirstOrDefault().value;
                                if (tagifyValue != "")
                                {
                                    tagifyValue = tagifyValue.Replace('@', ',').Trim();
                                    var tagifyValue1 = JArray.Parse(tagifyValue);
                                    var existformGroupKey = new List<GenerateDynamicFormData>();
                                    foreach (var valueData in tagifyValue1)
                                    {
                                        var valueData1 = JsonConvert.DeserializeObject<Dictionary<string, string>>(valueData.ToString());
                                        var valueTag = parseString.Where(c => c.Value.ToString().ToLower() == valueData1.FirstOrDefault().Value.ToLower().ToString()).FirstOrDefault();
                                        if (valueTag.Key != null)
                                        {
                                            int indx = 0;
                                            if (!name.Contains("["))
                                                indx = formTableColumnName1.ToList().IndexOf("[" + name + "]");
                                            if (indx == -1)
                                                indx = formTableColumnName1.ToList().IndexOf(name);
                                            if (indx != -1)
                                            {

                                                formTableColumnData1[indx] = valueTag.Key.ToString();
                                                if (getFormGroupKey.Count() > 0)
                                                {
                                                    indx = formTableColumnName1.ToList().IndexOf("formGroupKey");
                                                    formTableColumnData1[indx] = "N'" + getFormGroupKey.FirstOrDefault().formGroupKey.ToString() + "'";
                                                }
                                                GenerateDynamicFormData dataParam2 = new GenerateDynamicFormData();
                                                dataParam2.action = 15;
                                                dataParam2.Query = " select formGroupKey from " + dataParam.formTableName + " where " + name + "=" + valueTag.Key.ToString() + "" +
                                                    " and formGroupKey='" + getFormGroupKey.FirstOrDefault().formGroupKey.ToString() + "'";
                                                existformGroupKey = await formBLL.GetDynamicFormDataListBLL(connectionString, dataParam2);

                                                dataParam.formTableColumnName = string.Join(",", formTableColumnName1);
                                                dataParam.formTableColumnData = string.Join(",", formTableColumnData1);
                                                if (existformGroupKey.Count() == 0)
                                                {
                                                    dataResult = await formBLL.GenerateDynamicFormDataBLL(connectionString, dataParam);
                                                }

                                                //indx = formTableColumnName1.ToList().IndexOf("formGroupKey");
                                                //Guid g1 = Guid.NewGuid();
                                                //var newFormGroupKey = g1.ToString().Substring(0, 12).Replace('-', 's');
                                                //formTableColumnData1[indx] = "'"+newFormGroupKey.ToString()+"'";
                                            }
                                        }
                                    }
                                    var ddd = tagifyValue1;
                                    //foreach (var dataTagify in tagifyValue1)
                                    //{

                                    //}                                   
                                    dataResult.res = 1;
                                    dataResult.Message = "Form Record Saved Successfully";
                                }
                            }
                        }
                        else
                        {
                            dataParam.formTableName = await GetTableName(dataParam1.formId);
                            dataResult = await formBLL.GenerateDynamicFormDataBLL(GOGreenconnectionString, dataParam);
                        }

                    }
                    else
                    {

                        dataParam.Query = updatedformTableColumnData.Substring(0, updatedformTableColumnData.Length - 1);
                        dataParam.action = 2;
                        dataParam.formId = data.formId;
                        dataParam.formGroupKey = data.formGroupKey;
                        dataParam.formTableName = await GetTableName(dataParam1.formId);
                        dataParam.Id = data.Id;
                        if (data.isResizedEvent != 0)
                            dataParam.isResizedEvent = 1;
                        dataResult = await formBLL.GenerateDynamicFormDataBLL(GOGreenconnectionString, dataParam);

                    }


                    if (dataResult.res == 1)
                    {

                        if (formDetails.scheduler_referrence_formId != 0)
                        {

                            var formFieldsDataFrom1 = JsonConvert.DeserializeObject<IEnumerable<FormFieldList>>(data.formfieldDataListTemp);
                            var scheduleformgroupkey = dataResult.formGroupKey;
                            await ManageSchedulerFormDataResp(connectionString, data, formDetails, formfields, formFieldsDataFrom1, scheduleformgroupkey);
                        }
                        //ChatHub _ChatHub = new ChatHub();
                        //Chat_History paramChat = new Chat_History();
                        //paramChat.message = chatCrudHistory;
                        //if (roomDetails != null)
                        //{
                        //    paramChat.roomId = roomDetails.roomId;
                        //    paramChat.type = "chatNotify";
                        //    paramChat.userId = data.userId;
                        //    _ChatHub.Send(paramChat);
                        //}


                        ///*Push Notificaiton*/
                        //PushNotificationHub pushNotification = new PushNotificationHub();
                        //pushNotification.SendPushMessage(data.userId.ToString(), "formentry", "formdataenter");
                    }
                }
                else if (data.action == 3)
                {
                    Form_FieldsTable formFieldData = new Form_FieldsTable();
                    formFieldData.action = 7;
                    formFieldData.formId = data.formId;
                    IEnumerable<Form_FieldsTable> formfields = await formBLL.ManageFormFieldsBLL(connectionString, formFieldData);



                    var tabulator = formfields.Where(x => x.fieldType == "tabulator").FirstOrDefault();
                    if (tabulator != null)
                    {

                        /* ---- Delete Tabulator Referrences Event -- */

                        if (data.formfieldDataListTemp != "")
                        {
                            //var splitformgroupkey = .Split(',');
                            //  foreach (var groupkey in splitformgroupkey)
                            // {
                            data.formfieldDataListTemp = data.formfieldDataListTemp.Replace(",", "','");
                            var deleteReferremce = "  delete from onetomany_form_reference  where formgroupkey in  ('" + data.formfieldDataListTemp + "') ";
                            dataParam.action = 15;
                            dataParam.Query = deleteReferremce;
                            var resultData1 = await formBLL.GenerateDynamicFormDataGetDetailsBLL(connectionString, dataParam);
                            // }
                        }
                    }


                    dataParam.action = data.action;

                    Room_History roomParam = new Room_History();
                    roomParam.formId = data.formId;
                    roomParam.type = "form_chat";
                    Guid g = Guid.NewGuid();
                    string GuidString = Convert.ToBase64String(g.ToByteArray());
                    GuidString = GuidString.Replace("=", "u");
                    GuidString = GuidString.Replace("+", "p");
                    GuidString = GuidString.Replace("/", "d");
                    GuidString = GuidString.Replace(@"\", "-");
                    roomParam.roomId = roomParam.roomId == null ? GuidString : roomParam.roomId;
                    if (roomParam.type == "form_chat")
                    {
                        roomParam.action = 2;
                    }
                    var roomDetails = await formBLL.ManageRoomHistoryBLL(connectionString, roomParam);
                    var chatCrudHistory = "";
                    if (data.action == 3)
                    {
                        chatCrudHistory += data.name + " has deleted 1 record(s). <br/>";
                    }

                    if (data.formGroupKeyList != "")
                    {
                        dataParam.formTableName = await GetTableName(topicTableDetail.formId);
                        var splitIds = data.formGroupKeyList.Split(',');
                        foreach (var ids in splitIds)
                        {
                            dataParam.Id = Convert.ToInt32(ids);
                            dataResult = await formBLL.GenerateDynamicFormDataBLL(configuration.GetConnectionString("DefaultConnection"), dataParam);
                            if (dataResult.res == 1)
                            {
                                //ChatHub _ChatHub = new ChatHub();
                                //Chat_History paramChat = new Chat_History();
                                //paramChat.message = chatCrudHistory;
                                //if (roomDetails != null)
                                //{
                                //    paramChat.roomId = roomDetails.roomId;
                                //    paramChat.type = "chatNotify";
                                //    paramChat.userId = data.userId;
                                //    _ChatHub.Send(paramChat);
                                //}
                            }
                        }
                    }
                }



                return dataResult;
            }

            catch (Exception ex)
            {
                string mess = ex.Message;
                throw ex;
            }
        }

        public async Task<GenerateDynamicFormData> ManageSchedulerFormDataResp(string connectionString, Form_DataTable data, FormTable formDetails, IEnumerable<Form_FieldsTable> formfields, IEnumerable<FormFieldList> formFieldsDataFrom, string scheduleformgroupkey)
        {
            var returnObj = new GenerateDynamicFormData();
            var returnObjParam = new GenerateDynamicFormData();
            Form_DataTable newCalenderParam = new Form_DataTable();
            try
            {
                FormTable formTable = new FormTable();
                formTable.action = 4;
                formTable.formId = formDetails.scheduler_referrence_formId;
                List<FormFieldList> formFieldsDataFromParam = null;
                newCalenderParam.formId = formTable.formId;
                returnObjParam.formId = formTable.formId;
                newCalenderParam.userId = data.userId;
                returnObjParam.action = 0;
                returnObjParam.created_by = data.userId;
                newCalenderParam.created_by = data.userId;
                var formDetailsCalender = (await formBLL.ManageFormBLL(connectionString, formTable)).FirstOrDefault();
                Form_FieldsTable form_FieldsTableParam = new Form_FieldsTable();
                form_FieldsTableParam.action = 7;
                form_FieldsTableParam.formId = formTable.formId;
                IEnumerable<Form_FieldsTable> formfields_scheduler_referrence = await formBLL.ManageFormFieldsBLL(connectionString, form_FieldsTableParam);
                if (formDetailsCalender.currentFormType == 1)
                {
                    formFieldsDataFromParam = new List<FormFieldList>();
                    /*calender settings*/
                    CalenderSettingsConfigDTO param = new CalenderSettingsConfigDTO();
                    param.formId = formDetailsCalender.formId;
                    param.action = 4;
                    var calenderSettingsResult = await formBLL.ManageCalenderSettingsConfigBLL(connectionString, param);
                    var existsResource = calenderSettingsResult.Where(x => x.resourceForm != 0);
                    var fieldName = "";
                    var fieldData = "";
                    var formGroupKey = "";
                    var alternate = "";
                    var alternateWeeks = "";
                    var descriptionSlot = "";
                    var SlotExists = "";
                    var SlotNotExists = "";
                    var startDate = "";
                    var endDate = "";
                    Guid g = Guid.NewGuid();
                    var newFormGroupKey = g.ToString().Substring(0, 12).Replace('-', 'x');
                    IEnumerable<FormFieldList> schedulerTableList = null;
                    IEnumerable<FormFieldList> trnsactionTableList = null;
                    Form_FieldsTable transactionTable = new Form_FieldsTable();

                    formGroupKey = formFieldsDataFrom.Where(c => c.name == "formGroupKey").FirstOrDefault().value;
                    returnObjParam.formGroupKey = newFormGroupKey;
                    newCalenderParam.formGroupKey = newFormGroupKey;
                    formFieldsDataFromParam.Add(new FormFieldList { name = "schedulerformgroupkey", value = scheduleformgroupkey });
                    formFieldsDataFromParam.Add(new FormFieldList { name = "formGroupKey", value = returnObjParam.formGroupKey });

                    TopicFormDetailsDTO topicParam = new TopicFormDetailsDTO();
                    topicParam.action = 1;
                    topicParam.formId = formTable.formId;
                    TopicFormDetailsDTO topicTableDetail = await formBLL.GetDynamiFormDetailsBLL(connectionString, topicParam);

                    GenerateDynamicFormData dataParam1 = new GenerateDynamicFormData();
                    dataParam1.action = 15;
                    dataParam1.formId = topicParam.formId;
                    dataParam1.formTableName = topicTableDetail.FormTableName;

                    if (existsResource.Count() > 0)
                    {
                        var referrenceSubQuery = "";
                        referrenceSubQuery = await calenderReferrenceExistence(false, formTable.formId, data.created_by, newFormGroupKey, connectionString, existsResource, formfields, formFieldsDataFrom);
                        if (referrenceSubQuery.Length > 4)
                        {
                            referrenceSubQuery = referrenceSubQuery.Substring(0, referrenceSubQuery.Length - 3);
                            referrenceSubQuery = " ( " + referrenceSubQuery + " ) ";
                        }

                        var useastagsName = "";
                        var useastagsNameData = "";
                        foreach (var formcontrol in formfields)
                        {
                            fieldName = formcontrol.fieldName;
                            if (fieldName == "start" || fieldName == "end" || fieldName == "[end]" || fieldName.Contains("alternate") || fieldName.Contains("Weeks") || formcontrol.fieldType == "select")
                            {

                                fieldData = formFieldsDataFrom.Where(x => x.name == fieldName).FirstOrDefault().value;
                                if (fieldName == "start" || fieldName == "end" || fieldName == "[end]")
                                {
                                    if (fieldName == "start")
                                        startDate = fieldData;
                                    else
                                        endDate = fieldData;
                                    formFieldsDataFromParam.Add(new FormFieldList { name = fieldName, value = fieldData });
                                }
                                else if (fieldName.Contains("alternate") || fieldName.Contains("Weeks"))
                                {
                                    if (fieldName.Contains("alternate"))
                                        alternate = formFieldsDataFrom.Where(x => x.name == fieldName).FirstOrDefault().value;
                                    else
                                        alternateWeeks = formFieldsDataFrom.Where(x => x.name == fieldName).FirstOrDefault().value;
                                    formFieldsDataFromParam.Add(new FormFieldList { name = fieldName, value = fieldData });
                                }
                                else if (formcontrol.fieldValidationRule.Contains("\"Use_as_tags\":\"Yes\"") == true)
                                {
                                    var newFields = "";
                                    fieldName = formcontrol.fieldName;
                                    fieldData = formFieldsDataFrom.Where(x => x.name == fieldName).FirstOrDefault().value;
                                    var exists = formfields_scheduler_referrence.ToList().Where(x => x.fieldValidationRule.Contains("\"Use_as_tags\":\"Yes\"") == true).FirstOrDefault();
                                    if (exists != null)
                                    {
                                        newFields = exists.fieldName.ToString();
                                        useastagsName = newFields;
                                        useastagsNameData = fieldData.ToString();
                                        var newItem = new FormFieldList
                                        {
                                            name = newFields,
                                            value = fieldData.ToString()
                                        };
                                        formFieldsDataFromParam.Add(newItem);

                                    }
                                }

                            }
                            else if (fieldName == "table_scheduling")
                            {
                                schedulerTableList = formFieldsDataFrom.Where(x => x.name.Contains(fieldName) == true).ToList();
                                formFieldsDataFromParam.Add(new FormFieldList { name = fieldName, value = fieldData });
                            }
                            else if (fieldName == "table_transaction")
                            {
                                transactionTable = formcontrol;
                                trnsactionTableList = formFieldsDataFrom.Where(x => x.name.Contains(fieldName) == true).ToList();
                                formFieldsDataFromParam.Add(new FormFieldList { name = fieldName, value = fieldData });
                            }
                            else if (fieldName.Contains("SlotExists") || fieldName.Contains("SlotNotExists"))
                            {
                                fieldData = formFieldsDataFrom.Where(x => x.name == fieldName).FirstOrDefault().value;
                                if (fieldName.Contains("SlotExists"))
                                    SlotExists = fieldData;
                                else
                                    SlotNotExists = fieldData;
                                formFieldsDataFromParam.Add(new FormFieldList { name = fieldName, value = fieldData });
                            }

                            else if (formcontrol.fieldSubtype == "textarea")
                            {
                                if (formcontrol.fieldLabel != null)
                                    if (formcontrol.fieldLabel.ToString().ToLower().Contains("description"))
                                    {
                                        fieldData = formFieldsDataFrom.Where(x => x.name == fieldName).FirstOrDefault().value;
                                        descriptionSlot = fieldData;
                                        formFieldsDataFromParam.Add(new FormFieldList { name = "description", value = fieldData });
                                    }
                            }


                        }

                        double TotalDaysDiff = (Convert.ToDateTime(endDate) - Convert.ToDateTime(startDate)).TotalDays + 1;

                        double noOfWeeksBetweenDates = (Convert.ToDateTime(endDate) - Convert.ToDateTime(startDate)).TotalDays / 7;

                        formFieldsDataFromParam.Add(new FormFieldList { name = "allDay", value = "false" });

                        var daysName = "";
                        int counter = 0;
                        int elseCounter = 0;
                        for (int i = 0; i < TotalDaysDiff; i++)
                        {
                            var skip = false;
                            var checkExistingFormGroupKey = new List<GenerateDynamicFormData>();

                            var editRecordsFormGroupKey = new List<GenerateDynamicFormData>();

                            if (alternate == "Every week")
                            {
                                counter = 0;
                            }
                            if (counter < 7)
                            {
                                DateTime startDateTimeTemp = new DateTime();
                                startDateTimeTemp = Convert.ToDateTime(startDate);
                                startDateTimeTemp = startDateTimeTemp.AddDays(i);
                                daysName = startDateTimeTemp.DayOfWeek.ToString();
                                var startTime = GetTimeBasedOnScheduler(schedulerTableList, daysName, 1, "table_scheduling");
                                var endTime = GetTimeBasedOnScheduler(schedulerTableList, daysName, 2, "table_scheduling");
                                if (startTime != null && startTime != "" && endTime != null && endTime != "")
                                {
                                    var listTime = startTime.Split(':');
                                    TimeSpan timeSpan = new TimeSpan(Convert.ToInt32(listTime[0]), Convert.ToInt32(listTime[1]), 00);
                                    var startDateTemp = startDateTimeTemp.Add(timeSpan);
                                    if (formFieldsDataFromParam.Where(x => x.name == "start").FirstOrDefault() == null)
                                        formFieldsDataFromParam.Add(new FormFieldList { name = "start", value = startDateTemp.ToString("yyyy-MM-dd HH:mm") });
                                    else
                                        formFieldsDataFromParam.FirstOrDefault(x => x.name == "start").value = startDateTemp.ToString("yyyy-MM-dd HH:mm");
                                }

                                if (endTime != null && endTime != "" && startTime != null && startTime != "")
                                {
                                    var listTime = endTime.Split(':');
                                    TimeSpan timeSpan = new TimeSpan(Convert.ToInt32(listTime[0]), Convert.ToInt32(listTime[1]), 00);
                                    var endDateTemp = startDateTimeTemp.Add(timeSpan);
                                    if (formFieldsDataFromParam.Where(x => x.name == "end").FirstOrDefault() == null)
                                        formFieldsDataFromParam.Add(new FormFieldList { name = "end", value = endDateTemp.ToString("yyyy-MM-dd HH:mm") });
                                    else
                                        formFieldsDataFromParam.FirstOrDefault(x => x.name == "end").value = endDateTemp.ToString("yyyy-MM-dd HH:mm");
                                    if (formFieldsDataFromParam.Where(x => x.name == "start").FirstOrDefault() != null)
                                    {
                                        var tempStart = formFieldsDataFromParam.Where(x => x.name == "start").FirstOrDefault().value.ToString();
                                        var tempEnd = formFieldsDataFromParam.Where(x => x.name == "end").FirstOrDefault().value.ToString();
                                        dataParam1.Query = " select distinct f.formGroupKey,f.Id from " + dataParam1.formTableName + " f  " +
                                                          " inner join form_calenderreferrence f1 on f.formGroupKey = f1.formgroupkey " +
                                                          " where 	 CAST(f.start as datetime) =CAST('" + tempStart + "' as datetime)  and 	 CAST(f.[end] as datetime) =CAST('" + tempEnd + "' as datetime)    ";

                                        if (data.action == 1)
                                        {
                                            dataParam1.Query += "  and " + referrenceSubQuery;
                                        }

                                        checkExistingFormGroupKey = (await formBLL.GetDynamicFormDataListBLL(connectionString, dataParam1));

                                    }
                                    int noOfWeeks = GetWeekNumberOfMonth(startDateTimeTemp);
                                    newCalenderParam.action = 1;
                                    newCalenderParam.formfieldDataListTemp = JsonConvert.SerializeObject(formFieldsDataFromParam);
                                    var listOfWeeks = alternateWeeks.Split(',');
                                    if (checkExistingFormGroupKey != null && checkExistingFormGroupKey.Count() > 0)
                                    {
                                        foreach (var tempExistingFormGroup in checkExistingFormGroupKey)
                                        {
                                            if (tempExistingFormGroup.formGroupKey != null)
                                            {
                                                if (SlotExists == "update")
                                                {
                                                    newCalenderParam.action = 2;
                                                    if (formFieldsDataFromParam.Where(x => x.name == "Id").FirstOrDefault() != null)
                                                    {
                                                        formFieldsDataFromParam.FirstOrDefault(x => x.name == "Id").value = tempExistingFormGroup.Id.ToString();
                                                    }
                                                    else
                                                        formFieldsDataFromParam.Add(new FormFieldList { name = "Id", value = tempExistingFormGroup.Id.ToString() });
                                                    newCalenderParam.Id = tempExistingFormGroup.Id;
                                                    newCalenderParam.formGroupKey = tempExistingFormGroup.formGroupKey.ToString();
                                                    formFieldsDataFromParam.FirstOrDefault(x => x.name == "formGroupKey").value = tempExistingFormGroup.formGroupKey.ToString();
                                                    //await calenderReferrenceExistence(true, formTable.formId, data.created_by, tempExistingFormGroup.formGroupKey, connectionString, existsResource, formfields, formFieldsDataFrom);
                                                }
                                            }
                                            else
                                            {
                                                if (SlotNotExists == "insert")
                                                {
                                                    newCalenderParam.action = 1;
                                                    newCalenderParam.formGroupKey = newFormGroupKey.ToString();
                                                    formFieldsDataFromParam.FirstOrDefault(x => x.name == "formGroupKey").value = newFormGroupKey.ToString();
                                                    //await calenderReferrenceExistence(true, formTable.formId, data.created_by, newFormGroupKey, connectionString, existsResource, formfields, formFieldsDataFrom);
                                                }
                                            }
                                        }
                                    }
                                    else
                                    {
                                        if (SlotNotExists == "insert")
                                        {
                                            newCalenderParam.action = 1;
                                            newCalenderParam.formGroupKey = newFormGroupKey.ToString();
                                            formFieldsDataFromParam.FirstOrDefault(x => x.name == "formGroupKey").value = newFormGroupKey.ToString();
                                            //await calenderReferrenceExistence(true, formTable.formId, data.created_by, newFormGroupKey, connectionString, existsResource, formfields, formFieldsDataFrom);
                                        }


                                    }
                                    if (SlotExists != "skip" || SlotNotExists != "skip")
                                    {
                                        newCalenderParam.formId = param.formId;
                                        var schedulerFormDataResult = new GenerateDynamicFormData();
                                        if (alternate == "Every week")
                                        {
                                            schedulerFormDataResult = await SchedulerFormDataInsertResp(connectionString, newCalenderParam);
                                        }
                                        else if (alternate == "Alternative week")
                                        {
                                            // if (noOfWeeks == 2 || noOfWeeks == 4)
                                            schedulerFormDataResult = await SchedulerFormDataInsertResp(connectionString, newCalenderParam);
                                        }
                                        //else if (alternate == "Every 2 week")
                                        //{
                                        //    if (noOfWeeks == 1 || noOfWeeks == 2)
                                        //        schedulerFormDataResult = await SchedulerFormDataInsertResp(connectionString, newCalenderParam);
                                        //}
                                        else if (alternate == "Every 3 week")
                                        {
                                            // if (noOfWeeks == 1 || noOfWeeks == 2 || noOfWeeks == 3)
                                            schedulerFormDataResult = await SchedulerFormDataInsertResp(connectionString, newCalenderParam);
                                        }
                                        else if (alternate == "Every 4 week")
                                        {
                                            /// if (noOfWeeks == 1 || noOfWeeks == 2 || noOfWeeks == 3 || noOfWeeks == 4)
                                            schedulerFormDataResult = await SchedulerFormDataInsertResp(connectionString, newCalenderParam);
                                        }
                                        else
                                        {
                                            schedulerFormDataResult = await SchedulerFormDataInsertResp(connectionString, newCalenderParam);
                                        }
                                        if (schedulerFormDataResult != null)
                                        {
                                            if (schedulerFormDataResult.res == 1)
                                            {
                                                if (transactionTable != null)
                                                {
                                                    var fieldInformations = JsonConvert.DeserializeObject<formTableColumnNRows>(transactionTable.fieldValidationRule);
                                                    var transactiontabulator = formfields_scheduler_referrence.Where(x => x.fieldType == "tabulator").FirstOrDefault();
                                                    if (transactiontabulator != null)
                                                    {
                                                        FieldsJSON fieldsJSONlist1 = new FieldsJSON();
                                                        fieldsJSONlist1 = JsonConvert.DeserializeObject<FieldsJSON>(transactiontabulator.fieldValidationRule);
                                                        if (fieldsJSONlist1 != null)
                                                        {
                                                            Form_FieldsTable form_FieldsTableParam1 = new Form_FieldsTable();
                                                            form_FieldsTableParam1.action = 7;
                                                            form_FieldsTableParam1.formId = fieldsJSONlist1.reference_form != "" ? Convert.ToInt32(fieldsJSONlist1.reference_form) : 0;
                                                            IEnumerable<Form_FieldsTable> tabulatorreferrence =
                                                                await formBLL.ManageFormFieldsBLL(connectionString, form_FieldsTableParam1);
                                                            List<FieldsJSON> fieldsJSONlist = new List<FieldsJSON>();
                                                            tabulatorreferrence.ToList().ForEach(c => fieldsJSONlist.Add(JsonConvert.DeserializeObject<FieldsJSON>(c.fieldValidationRule)));
                                                            if (fieldsJSONlist.Count() > 0)
                                                            {
                                                                TopicFormDetailsDTO topicParam1 = new TopicFormDetailsDTO();
                                                                topicParam1.action = 1;
                                                                topicParam1.formId = form_FieldsTableParam1.formId;
                                                                newCalenderParam.formId = topicParam1.formId;
                                                                TopicFormDetailsDTO topicTableDetailTransaction = await formBLL.GetDynamiFormDetailsBLL(connectionString, topicParam1);
                                                                var fieldsJSONlistFilter = fieldsJSONlist.Where(x => x.Referral_Forms != null).ToList();
                                                                if (fieldsJSONlistFilter != null)
                                                                {
                                                                    var studentTranField = "";
                                                                    if (newCalenderParam.action == 2)
                                                                    {
                                                                        GenerateDynamicFormData dataParam2 = new GenerateDynamicFormData();
                                                                        dataParam2.action = 15;
                                                                        dataParam2.formId = topicTableDetailTransaction.formId;
                                                                        dataParam2.formTableName = topicTableDetailTransaction.FormTableName;
                                                                        var formGroupKey2 = formFieldsDataFromParam.FirstOrDefault(x => x.name == "formGroupKey").value;
                                                                        dataParam2.Query = " delete from  " + dataParam2.formTableName + " where formGroupKey='" + formGroupKey2 + "' and formId=" + dataParam2.formId + "";
                                                                        var updatetransaction = (await formBLL.GetDynamicFormDataListBLL(connectionString, dataParam2));
                                                                    }
                                                                    foreach (var fields in fieldsJSONlistFilter)
                                                                    {
                                                                        if (formFieldsDataFromParam.Where(x => x.name == fields.name).FirstOrDefault() != null && fields.Referral_Forms == param.formId.ToString())
                                                                        {
                                                                            formFieldsDataFromParam.FirstOrDefault(x => x.name == fields.name).value = schedulerFormDataResult.Id.ToString();
                                                                        }
                                                                        else
                                                                        {
                                                                            if (formFieldsDataFromParam.Where(x => x.name == fields.name).FirstOrDefault() == null && fields.Referral_Forms == param.formId.ToString())
                                                                                formFieldsDataFromParam.Add(new FormFieldList { name = fields.name.ToString(), value = schedulerFormDataResult.Id.ToString() });
                                                                            else if (formfields.Where(c => c.fieldValidationRule.Contains(fields.Referral_Forms)).FirstOrDefault() != null)
                                                                            {
                                                                                var exists1 = formfields.Where(c => c.fieldValidationRule.Contains(fields.Referral_Forms)).FirstOrDefault();
                                                                                if (exists1 != null)
                                                                                {
                                                                                    var existsValue = formFieldsDataFrom.Where(x => x.name == exists1.fieldName).FirstOrDefault();
                                                                                    if (existsValue != null)
                                                                                    {
                                                                                        if (formFieldsDataFromParam.Where(x => x.name == fields.name).FirstOrDefault() == null)
                                                                                            formFieldsDataFromParam.Add(new FormFieldList { name = fields.name.ToString(), value = existsValue.value });
                                                                                        else
                                                                                            formFieldsDataFromParam.FirstOrDefault(x => x.name == fields.name).value = existsValue.value;
                                                                                    }

                                                                                }


                                                                            }
                                                                        }
                                                                        if (fieldInformations.columnInputs.Contains(fields.Referral_Forms.ToString()) == true)
                                                                        {
                                                                            if (formFieldsDataFromParam.Where(x => x.name == fields.name).FirstOrDefault() != null)
                                                                            {
                                                                                formFieldsDataFromParam.FirstOrDefault(x => x.name == fields.name).value = "";
                                                                            }
                                                                            else
                                                                            {
                                                                                if (formFieldsDataFromParam.Where(x => x.name == fields.name).FirstOrDefault() == null)
                                                                                    formFieldsDataFromParam.Add(new FormFieldList { name = fields.name.ToString(), value = "" });
                                                                            }
                                                                            studentTranField = fields.name.ToString();
                                                                        }
                                                                    }
                                                                    for (int t = 0; t < trnsactionTableList.Count(); t++)
                                                                    {

                                                                        if (trnsactionTableList.Where(x => x.name == transactionTable.fieldName + "[column-1][row-" + (t + 1) + "]").FirstOrDefault() != null)
                                                                        {
                                                                            var tablevalue = trnsactionTableList.Where(x => x.name == transactionTable.fieldName + "[column-1][row-" + (t + 1) + "]").FirstOrDefault().value.ToString();
                                                                            formFieldsDataFromParam.FirstOrDefault(x => x.name == studentTranField).value = tablevalue;
                                                                            if (tablevalue != "" && tablevalue != "null" && tablevalue != null)
                                                                            {
                                                                                var listFeesControls = tabulatorreferrence.Where(x => x.fieldName.Contains("fees")).ToList();
                                                                                if (listFeesControls.Count() > 0)
                                                                                {
                                                                                    for (int l = 0; l < trnsactionTableList.Count(); l++)
                                                                                    {
                                                                                        var rowNameColumn = transactionTable.fieldName + "[column-" + (l + 2) + "][row-" + (t + 1) + "]";
                                                                                        if (trnsactionTableList.Where(x => x.name == rowNameColumn).FirstOrDefault() != null)
                                                                                        {
                                                                                            var rowNameColumnvalue = trnsactionTableList.Where(x => x.name == rowNameColumn).FirstOrDefault().value.ToString();
                                                                                            var exists = listFeesControls[l];
                                                                                            if (exists != null)
                                                                                            {
                                                                                                if (formFieldsDataFromParam.Where(x => x.name == exists.fieldName).FirstOrDefault() == null)
                                                                                                    formFieldsDataFromParam.Add(new FormFieldList { name = exists.fieldName.ToString(), value = rowNameColumnvalue.ToString() });
                                                                                                else
                                                                                                    formFieldsDataFromParam.FirstOrDefault(x => x.name == exists.fieldName).value = rowNameColumnvalue.ToString();
                                                                                            }
                                                                                        }
                                                                                    }
                                                                                }
                                                                                newCalenderParam.action = 1;
                                                                                newCalenderParam.formfieldDataListTemp = JsonConvert.SerializeObject(formFieldsDataFromParam);
                                                                                await SchedulerFormDataInsertResp(connectionString, newCalenderParam);
                                                                            }
                                                                        }

                                                                    }
                                                                }
                                                            }
                                                        }
                                                    }
                                                }
                                            }
                                        }
                                    }
                                    g = Guid.NewGuid();
                                    newFormGroupKey = g.ToString().Substring(0, 12).Replace('-', 'x');
                                }
                                counter++;
                            }
                            else
                            {

                                if (alternate == "Alternative week")
                                {

                                    if (elseCounter == 6)
                                    {
                                        counter = 0;
                                        elseCounter = 0;
                                    }

                                    else
                                    {
                                        elseCounter++;
                                    }
                                }
                                else if (alternate == "Every 3 week")
                                {
                                    if (elseCounter == 20)
                                    {
                                        counter = 0;
                                        elseCounter = 0;
                                    }

                                    else
                                    {
                                        elseCounter++;
                                    }
                                }
                                else if (alternate == "Every 4 week")
                                {
                                    if (elseCounter == 27)
                                    {
                                        counter = 0;
                                        elseCounter = 0;
                                    }

                                    else
                                    {
                                        elseCounter++;
                                    }
                                }
                            }


                        }

                    }



                }
            }
            catch (Exception ex)
            {

            }
            return returnObj;
        }
        public async Task<GenerateDynamicFormData> SchedulerFormDataInsertResp(string connectionString, Form_DataTable data)
        {
            GenerateDynamicFormData dataParam = new GenerateDynamicFormData();
            GenerateDynamicFormData dataResult = new GenerateDynamicFormData();
            try
            {
                data.created_ip = CommonFunctions.GetLocalIPAddress();
                data.updated_ip = CommonFunctions.GetLocalIPAddress();
                Form_DataTable formData = new Form_DataTable();

                TopicFormDetailsDTO topicParam = new TopicFormDetailsDTO();
                topicParam.action = 1;
                topicParam.formId = data.formId;
                TopicFormDetailsDTO topicTableDetail = await formBLL.GetDynamiFormDetailsBLL(connectionString, topicParam);
                dataParam.formId = data.formId;
                dataParam.formTableName = topicTableDetail.FormTableName;

                GenerateDynamicFormData dataParam1 = new GenerateDynamicFormData();
                dataParam1.formId = data.formId;
                dataParam1.formTableName = topicTableDetail.FormTableName;
                dataParam1.action = 12;
                dataParam1.created_by = data.userId;
                var checkMaxRecord = (await formBLL.GetDynamicFormDataTotalRecordBLL(connectionString, dataParam1));
                if (data.action == 1 && (topicTableDetail.max_Records == checkMaxRecord.totalRecordsByTopic || topicTableDetail.maxRecord == checkMaxRecord.totalRecords || data.IsMaxOneRecordPerUser == true || data.IsMaxOneRecordPerUser == false))
                {

                    dataResult.formId = data.formId;
                    dataResult.created_by = data.created_by;
                    RecordAccessSecurityDTO recordaccess = null;
                    RecordAccessSecurityDTO recordAccessSecurityParam = new RecordAccessSecurityDTO();
                    recordAccessSecurityParam.action = 1;
                    recordAccessSecurityParam.formId = data.formId;
                    recordAccessSecurityParam.created_by = data.userId;
                    recordaccess = await GetRecordAccessSecurityResp(connectionString, recordAccessSecurityParam);
                    if (topicTableDetail.max_Records == checkMaxRecord.totalRecordsByTopic)
                    {
                        dataResult.res = -1;
                        dataResult.Message = "Topic Max record Exceed";
                        return dataResult;
                    }
                    else if (checkMaxRecord.totalRecords != 0 && topicTableDetail.maxRecord == checkMaxRecord.totalRecords)
                    {
                        dataResult.res = -1;
                        dataResult.Message = "Form Max record Exceed";
                        return dataResult;
                    }
                    else if (recordaccess.insert.roles.Count() > 0 && recordaccess.insert != null)
                    {
                        IEnumerable<Form_Roles> formRoles = null;
                        int userRole = 3;
                        if (data.created_by != data.userId)
                        {
                            Form_Roles formRolesParam = new Form_Roles();
                            formRolesParam.action = 5;
                            formRolesParam.formId = data.formId;
                            formRolesParam.created_by = data.created_by;
                            formRolesParam.userId = data.userId;
                            formRoles = await ManageFormRolesResp(connectionString, formRolesParam);
                        }
                        if (formRoles != null)
                            if (formRoles.Count() > 0)
                                userRole = formRoles.FirstOrDefault().role;
                        if (recordaccess.insert.roles != null)
                        {
                            if (recordaccess.insert.roles.Where(x => x.ToString().Contains(userRole.ToString())).ToList().Count == 0)
                            {
                                dataResult.res = -1;
                                dataResult.Message = "You are not allowed to do this operation. Form Based Roles";
                                return dataResult;
                            }
                            else if (checkMaxRecord.totalRecordsByUser >= 1 && recordaccess.max_one_record_per_user == true)
                            {


                                dataResult.res = -1;
                                dataResult.Message = "Form is Allowing per user record Exceed";
                                return dataResult;

                            }
                            else
                            {

                            }

                        }
                    }
                    else if (checkMaxRecord.totalRecordsByUser >= 1 && recordaccess.max_one_record_per_user == true)
                    {


                        dataResult.res = -1;
                        dataResult.Message = "Form is Allowing per user record Exceed";
                        return dataResult;

                    }
                }
                if (data.action == 1 || data.action == 2)
                {

                    FormTable formTable = new FormTable();
                    formTable.action = 4;
                    formTable.formId = data.formId;
                    var formDetails = (await formBLL.ManageFormBLL(connectionString, formTable)).FirstOrDefault();


                    Form_FieldsTable formFieldData = new Form_FieldsTable();
                    formFieldData.action = 7;
                    formFieldData.formId = data.formId;
                    IEnumerable<Form_FieldsTable> formfields = await formBLL.ManageFormFieldsBLL(connectionString, formFieldData);
                    var formFieldsDataFrom = new List<FormFieldList>();
                    formFieldsDataFrom = JsonConvert.DeserializeObject<IEnumerable<FormFieldList>>(data.formfieldDataListTemp).ToList();

                    var autoGeneratedId = "";
                    if (formfields.Where(x => x.fieldType == "autogenerated-field").FirstOrDefault() != null)
                        autoGeneratedId = formfields.Where(x => x.fieldType == "autogenerated-field").FirstOrDefault().fieldName;


                    string formTableColumnName = "formGroupKey,formID,userID,Current_Status,cycle,MasterFormID,MasterFormRow,formRecordStatus,";
                    if (data.current_status == null)
                        data.current_status = "0";
                    if (data.MasterFormRow == null)
                        data.MasterFormRow = "0";
                    string formTableColumnData = "'" + data.formGroupKey + "','" + data.formId + "','" + data.userId + "','" + data.current_status + "' ,'" + data.cycle + "' ,'" + data.MasterFormId + "' " +
                        ",'" + data.MasterFormRow + "','" + data.formRecordStatus + "',";


                    string updatedformTableColumnData = "formGroupKey='" + data.formGroupKey + "', formID='" + data.formId + "',userID='" + data.userId + "',Current_Status='" + data.current_status + "' ,cycle='" + data.cycle + "' ,MasterFormID='" + data.MasterFormId + "' " +
                        ",MasterFormRow='" + data.MasterFormRow + "' ,formRecordOrder='" + data.formRecordOrder + "' ,formRecordStatus='" + data.formRecordStatus + "',";

                    string updatedformTableColumnDataForReferrence = "formGroupKey='" + data.formGroupKey + "',formID='" + data.formId + "',userID='" + data.userId + "',Current_Status='" + data.current_status + "' ,cycle='" + data.cycle + "' ,MasterFormID='" + data.MasterFormId + "' " +
                       ",MasterFormRow='" + data.MasterFormRow + "' ,formRecordOrder='" + data.formRecordOrder + "' ,formRecordStatus='" + data.formRecordStatus + "' ,";

                    Room_History roomParam = new Room_History();
                    roomParam.formId = data.formId;
                    roomParam.type = "form_chat";
                    Guid g = Guid.NewGuid();
                    string GuidString = Convert.ToBase64String(g.ToByteArray());
                    GuidString = GuidString.Replace("=", "u");
                    GuidString = GuidString.Replace("+", "p");
                    GuidString = GuidString.Replace("/", "d");
                    GuidString = GuidString.Replace(@"\", "-");
                    roomParam.roomId = roomParam.roomId == null ? GuidString : roomParam.roomId;
                    if (roomParam.type == "form_chat")
                    {
                        roomParam.action = 2;
                    }
                    var roomDetails = await formBLL.ManageRoomHistoryBLL(connectionString, roomParam);
                    var chatCrudHistory = "";
                    if (data.action == 1)
                    {
                        chatCrudHistory += data.name + " has inserted a record. <br/>";
                    }
                    else if (data.action == 2)
                    {
                        chatCrudHistory += data.name + "  has updated a record. <br/>";
                    }

                    if (formDetails.notificationDetails == "true")
                    {
                        if (roomDetails != null)
                        {
                            chatCrudHistory += "<table><tbody><tr><td>";
                        }
                        else
                        {

                            chatCrudHistory += "<table><tbody><tr><td>";
                        }
                    }
                    if (formDetails.formTag != null && formDetails.formTag != "")
                    {
                        if (data.action == 1)
                        {
                            formFieldsDataFrom.Add(new FormFieldList { name = "attendance", value = "Yes" });
                        }
                    }
                    foreach (var dataTemp in formFieldsDataFrom)
                    {

                        Form_DataTable formDataParam = new Form_DataTable();
                        var searchFilter = "";
                        if (dataTemp.name.Contains("["))
                        {
                            var temp = dataTemp.name.Split('[');
                            if (temp.Count() > 0)
                                searchFilter = temp[0];
                        }
                        else
                        {
                            searchFilter = dataTemp.name;
                        }
                        var formnameddd = formfields.Where(x => x.fieldName == searchFilter).FirstOrDefault();
                        if (formnameddd != null)
                        {
                            if (formnameddd.fieldType != "header" && formnameddd.fieldType != "Line" && formnameddd.fieldType != "button" && formnameddd.fieldType != "tabulator")
                            {
                                if (formnameddd != null || formnameddd.fieldType == "file")
                                {
                                    if (formnameddd != null)
                                    {

                                        if (formnameddd.fieldType != "tabulator" && formnameddd.fieldType != "table")
                                        {
                                            Newtonsoft.Json.Linq.JObject result = Newtonsoft.Json.Linq.JObject.Parse(formnameddd.fieldValidationRule);
                                            var jsonResponse1 = result.Children<Newtonsoft.Json.Linq.JProperty>();
                                            var List_column2 = jsonResponse1.FirstOrDefault(x => x.Name == "List_column2") != null ?
                                                 jsonResponse1.FirstOrDefault(x => x.Name == "List_column2").Value.ToString() : "No";


                                            if (formDetails.notificationDetails == "true" && List_column2 == "Yes")
                                                chatCrudHistory += "<div><strong> " + formnameddd.fieldLabel + ":</strong> " + dataTemp.value + "  </div>";
                                            var formnamedddfirst = formnameddd;
                                            formDataParam.action = data.action;
                                            formDataParam.fieldName = dataTemp.name;
                                            if (formnameddd.fieldType == "file")
                                            {
                                                if (dataTemp.value != null && dataTemp.value != "")
                                                {
                                                    var listFiles = dataTemp.value;
                                                    if (listFiles.Length > 0)
                                                    {
                                                        var fileTemp = listFiles.Split(',');
                                                        if (fileTemp != null)
                                                        {
                                                            if (fileTemp != null)
                                                            {
                                                            }
                                                            formDataParam.fieldDataMultimedia = dataTemp.value;
                                                        }
                                                        else
                                                        {
                                                            formDataParam.fieldDataText = dataTemp.value;
                                                        }
                                                    }
                                                }
                                            }
                                            else
                                            {
                                                if (formnameddd.fieldType == "number")
                                                {
                                                    decimal colval;
                                                    if (Decimal.TryParse(dataTemp.value, out colval))
                                                        dataTemp.value = colval.ToString();
                                                    else
                                                        dataTemp.value = "0";
                                                }
                                                else
                                                {
                                                    formDataParam.fieldDataText = dataTemp.value;
                                                }
                                            }
                                            formDataParam.formFieldId = formnamedddfirst.form_fieldsId;
                                            formDataParam.formGroupKey = data.formGroupKey;
                                            formDataParam.formId = formnamedddfirst.formId;
                                            formDataParam.topicId = formnamedddfirst.topicId;
                                            formDataParam.applicationId = formnamedddfirst.applicationId;
                                            formDataParam.created_by = formnamedddfirst.created_by;
                                            formDataParam.created_ip = data.created_ip;
                                            formDataParam.updated_by = formnamedddfirst.updated_by;
                                            formDataParam.updated_ip = data.updated_ip;
                                            formTableColumnName += "[" + formDataParam.fieldName + "],";
                                            if (formDataParam.fieldName == "start" || formDataParam.fieldName == "end")
                                            {
                                                var val = dataTemp.value.ToString();
                                                string utc = Convert.ToDateTime(val).ToString("yyyy-MM-ddTHH\\:mm\\:ss");

                                                dataTemp.value = utc;
                                            }
                                            formTableColumnData += "N'" + (dataTemp.value != null ? dataTemp.value.ToString() : " ") + "'" + ",";
                                            if (data.action == 2)
                                            {
                                                updatedformTableColumnData += "[" + formDataParam.fieldName + "]='" + (dataTemp.value != null ? dataTemp.value.ToString() : " ") + "'" + ",";
                                            }

                                        }




                                    }
                                }

                            }
                        }

                    }

                    var path = configuration.GetSection("baseURL").ToString();
                    if (formDetails.notificationDetails == "true")
                        chatCrudHistory += "</td></tr></tbody></table><br/></br/> <a target='_blank' href='" + path + "#/form/records/" + data.formId + "'>View Tabulator</a>";



                    if (data.action == 1)
                    {

                        dataParam.action = 1;
                        if (data.isDyEvent)
                        {
                            formTableColumnName += "resFormID,actFormID,parentID,seperatedResColValues,seperatedColorValues,";
                            formTableColumnData += data.resourceFormId + "," + data.ActivityFormId + "," + data.parentID + ",'" + data.seperatedResColValues + "','" + data.seperatedColorValues + "',";
                        }
                        if (formDetails.currentFormType == 1)
                        {
                            if (data.seperatedFormIDs != null)
                                if (data.seperatedFormIDs.Contains(","))
                                {
                                    var formsList = data.seperatedFormIDs.Split(',');
                                    for (int i = 0; i < formsList.Count(); i++)
                                    {
                                        formTableColumnName += " resForm_" + formsList[i] + ",";
                                    }
                                    var formsListData = data.seperatedIds.Split(',');
                                    for (int i = 0; i < formsListData.Count(); i++)
                                    {
                                        formTableColumnData += " N'" + formsListData[i] + "',";
                                    }
                                }
                        }



                        dataParam.formTableColumnName = formTableColumnName.Substring(0, formTableColumnName.Length - 1);
                        dataParam.formTableColumnData = formTableColumnData.Substring(0, formTableColumnData.Length - 1);
                    }
                    else
                    {

                        dataParam.Query = updatedformTableColumnData.Substring(0, updatedformTableColumnData.Length - 1);
                        dataParam.action = 2;
                        dataParam.formId = data.formId;
                        dataParam.formGroupKey = data.formGroupKey;
                        dataParam.Id = data.Id;
                        if (data.isResizedEvent != 0)
                            dataParam.isResizedEvent = 1;

                    }
                    dataResult = await formBLL.GenerateDynamicFormDataBLL(connectionString, dataParam);
                    if (dataResult != null)
                        if (dataResult.res == 1)
                        {


                            //ChatHub _ChatHub = new ChatHub();
                            //Chat_History paramChat = new Chat_History();
                            //paramChat.message = chatCrudHistory;
                            //if (roomDetails != null)
                            //{
                            //    paramChat.roomId = roomDetails.roomId;
                            //    paramChat.type = "chatNotify";
                            //    paramChat.userId = data.userId;
                            //    _ChatHub.Send(paramChat);
                            //}


                            ///*Push Notificaiton*/
                            //PushNotificationHub pushNotification = new PushNotificationHub();
                            //pushNotification.SendPushMessage(data.userId.ToString(), "formentry", "formdataenter");
                        }
                }

                return dataResult;
            }
            catch (Exception ex)
            {
                throw ex;
            }


        }
        private int GetWeekNumberOfMonth(DateTime date)
        {
            date = date.Date;
            DateTime firstMonthDay = new DateTime(date.Year, date.Month, 1);
            DateTime firstMonthMonday = firstMonthDay.AddDays((DayOfWeek.Monday + 7 - firstMonthDay.DayOfWeek) % 7);
            if (firstMonthMonday > date)
            {
                firstMonthDay = firstMonthDay.AddMonths(-1);
                firstMonthMonday = firstMonthDay.AddDays((DayOfWeek.Monday + 7 - firstMonthDay.DayOfWeek) % 7);
            }
            return (date - firstMonthMonday).Days / 7 + 1;
        }
        private string GetTimeBasedOnScheduler(IEnumerable<FormFieldList> formFieldLists, string dayName, int rowId, string fieldname)
        {
            var time = " 00:00";
            int columnId = 0;

            switch (dayName)
            {
                case "Monday":
                    columnId = 2;
                    break;
                case "Tuesday":
                    columnId = 3;
                    break;
                case "Wednesday":
                    columnId = 4;
                    break;
                case "Thursday":
                    columnId = 5;
                    break;
                case "Friday":
                    columnId = 6;
                    break;
                case "Saturday":
                    columnId = 7;
                    break;
                case "Sunday":
                    columnId = 8;
                    break;
                default:
                    columnId = 0;
                    break;
            }


            //start Time
            var fieldNameFull = "";
            fieldNameFull = fieldname + "[column-" + columnId.ToString() + "][row-" + rowId.ToString() + "]";
            if (rowId == 1)
            {
                if (formFieldLists.Where(x => x.name == fieldNameFull).FirstOrDefault() != null)
                    time = formFieldLists.Where(x => x.name == fieldNameFull).FirstOrDefault().value;
            }
            //End Time
            else
            {
                if (formFieldLists.Where(x => x.name == fieldNameFull).FirstOrDefault() != null)
                    time = formFieldLists.Where(x => x.name == fieldNameFull).FirstOrDefault().value;
            }

            return time;
        }
        public async Task<string> calenderReferrenceExistence(bool isExecute, int formId, int created_by, string newFormGroupKey, string connectionString, IEnumerable<CalenderSettingsConfigDTO> existsResource, IEnumerable<Form_FieldsTable> formfields, IEnumerable<FormFieldList> formFieldsDataFrom)
        {
            var referrenceSubQuery = "";
            var fieldName = "";
            var fieldData = "";
            foreach (var calenderreferrenceForm in existsResource)
            {
                if (formfields.ToList().Where(x => x.fieldValidationRule.Contains("\"Referral_Forms\":\"" + calenderreferrenceForm.resourceForm.ToString() + "\"") == true).FirstOrDefault() != null)
                {
                    fieldName = formfields.ToList().Where(x => x.fieldValidationRule.Contains("\"Referral_Forms\":\"" + calenderreferrenceForm.resourceForm.ToString() + "\"") == true).FirstOrDefault().fieldName;
                }
                var exists = formFieldsDataFrom.Where(c => c.name == fieldName).FirstOrDefault();
                if (exists != null)
                {
                    fieldData = exists.value.ToString();
                    if (fieldData != "" && fieldData != "0")
                    {
                        FormCalenderReferrenceTable formCalenderReferrenceTableParam = new FormCalenderReferrenceTable();
                        formCalenderReferrenceTableParam.action = 8;
                        formCalenderReferrenceTableParam.formId = formId;
                        formCalenderReferrenceTableParam.created_by = created_by;
                        formCalenderReferrenceTableParam.updated_by = created_by;
                        formCalenderReferrenceTableParam.formGroupKey = newFormGroupKey;
                        formCalenderReferrenceTableParam.resourceFormId = calenderreferrenceForm.resourceForm;
                        formCalenderReferrenceTableParam.activityFormId = calenderreferrenceForm.resourceForm;
                        formCalenderReferrenceTableParam.resourceId = fieldData;
                        formCalenderReferrenceTableParam.activityId = fieldData;
                        formCalenderReferrenceTableParam.referrenceFormId = calenderreferrenceForm.resourceForm;
                        formCalenderReferrenceTableParam.referrenceId = fieldData;

                        var getParam = "";
                        if (calenderreferrenceForm.majorGroup.ToString() == "[]")
                        {
                            getParam = calenderreferrenceForm.minorGroup;
                        }
                        else
                        {
                            if (calenderreferrenceForm.majorGroup.Contains("["))
                            {
                                getParam = calenderreferrenceForm.majorGroup.Replace("[", "").Replace("]", "");
                                if (getParam.Contains(","))
                                {
                                    var list = getParam.Split(',');
                                    getParam = list[0].Replace("\"", " ") + " , " + calenderreferrenceForm.minorGroup;
                                }
                                else
                                {

                                }
                            }
                            else
                            {
                                getParam = calenderreferrenceForm.minorGroup;
                            }
                        }
                        formCalenderReferrenceTableParam.referrenceColumnName = getParam;
                        formCalenderReferrenceTableParam.referrenceFormTable = calenderreferrenceForm.resourceFormTable;
                        referrenceSubQuery += " f1.referrenceFormId = " + formCalenderReferrenceTableParam.referrenceFormId + " and referrenceId = " + formCalenderReferrenceTableParam.referrenceId + " or ";
                        formCalenderReferrenceTableParam.query = "select formgroupkey from form_calenderreferrence where referrenceFormId=" + formCalenderReferrenceTableParam.resourceFormId + " and formGroupKey='" + newFormGroupKey + "'";
                        var existsCalender = await formBLL.ManageFormCalenderReferrenceBLL(connectionString, formCalenderReferrenceTableParam);
                        if (existsCalender.Count() > 0)
                        {
                            formCalenderReferrenceTableParam.action = 2;

                        }
                        else
                        {
                            formCalenderReferrenceTableParam.action = 1;
                        }
                        if (isExecute)
                            await formBLL.ManageFormCalenderReferrenceBLL(connectionString, formCalenderReferrenceTableParam);
                    }
                }
            }
            return referrenceSubQuery;
        }
        public async Task<formDataHeadersList> getReferralFormFieldsAndDataResp(string connectionString, Form_DataTable data)
        {
            formDataHeadersList resultData = new formDataHeadersList();

            IEnumerable<Form_FieldsTable> formFeilds = null;
            IEnumerable<Form_FieldsTable> parentformFeilds = null;
            if (data != null)
                if (data.formId != 0)
                {
                    if (data.action == 2 || data.action == 10)
                    {
                        FormTable paramforminfo = new FormTable();
                        paramforminfo.action = 4;
                        paramforminfo.formId = data.formId;
                        var formlist = await formBLL.ManageFormBLL(connectionString, paramforminfo);
                        if (formlist != null)
                        {
                            resultData.formDetails = formlist.Count() > 0 ? formlist.FirstOrDefault() : new FormTable();
                        }
                    }
                    List<DynamicDropdownNew> listData = new List<DynamicDropdownNew>();
                    DynamicCtrl dynamicCtrl = new DynamicCtrl();
                    int _formId = Convert.ToInt32(data.formId);
                    Form_FieldsTable parentfieldParam = new Form_FieldsTable();
                    Form_FieldsTable fieldParam = new Form_FieldsTable();
                    List<JProperty> propertyListTemp = new List<JProperty>();
                    fieldParam.action = 9;
                    fieldParam.formId = data.formId;
                    int parentfieldFormId = fieldParam.formId;
                    parentfieldParam.action = fieldParam.action;
                    parentfieldParam.formId = parentfieldFormId;
                    parentformFeilds = await formBLL.ManageFormFieldsBLL(connectionString, parentfieldParam);
                    var strReferralFormField = "";
                    var strReferralFormFieldValue = "";
                    var strReferralForm = "";

                    int repeat = 0;
                    int mFormId = 0;
                reCheck:
                    if (data.action != 10 || mFormId == 0)
                    {
                        formFeilds = await formBLL.ManageFormFieldsBLL(connectionString, fieldParam);
                    }
                    TopicFormDetailsDTO topicparam1 = new TopicFormDetailsDTO();
                    topicparam1.action = 1;
                    topicparam1.formId = data.formId;
                    TopicFormDetailsDTO topicFormDetails1 = await formBLL.GetDynamiFormDetailsBLL(connectionString, topicparam1);
                    topicFormDetails1.FormTableName = await GetTableName(topicFormDetails1.formId);
                    resultData.formDataHeaders = new List<formDataHeaderClass>();
                    Dictionary<string, string> groupColumnsList = new Dictionary<string, string>();
                    if (formFeilds.Count() > 0)
                    {


                        foreach (var dataField in formFeilds)
                        {
                            Newtonsoft.Json.Linq.JObject result = Newtonsoft.Json.Linq.JObject.Parse(dataField.fieldValidationRule);
                            var jsonResponse1 = result.Children<Newtonsoft.Json.Linq.JProperty>();
                            strReferralFormField = jsonResponse1.FirstOrDefault(x => x.Name == "Referral_Form_Fields") != null ?
                                jsonResponse1.FirstOrDefault(x => x.Name == "Referral_Form_Fields").Value.ToString() : ""
                                ;
                            var strReferralFormFieldValue1 = jsonResponse1.FirstOrDefault(x => x.Name == "Referral_Form_Fields_Value") != null ?
                             jsonResponse1.FirstOrDefault(x => x.Name == "Referral_Form_Fields_Value").Value.ToString() : ""
                             ;
                            strReferralForm = jsonResponse1.FirstOrDefault(x => x.Name == "Referral_Forms") != null ?
                                jsonResponse1.FirstOrDefault(x => x.Name == "Referral_Forms").Value.ToString() : ""
                                ;


                            if (strReferralForm != "0" && strReferralForm != "" && mFormId == 0)
                            {
                                fieldParam.fieldName = strReferralFormField;

                                fieldParam.formId = Convert.ToInt32(strReferralForm);

                                if (fieldParam.formId == data.parentID)
                                {
                                    strReferralFormFieldValue = dataField.fieldName;
                                    mFormId = fieldParam.formId;
                                    break;
                                }


                                //if (repeat == 0)
                                //{

                                //    strReferralFormFieldValue = dataField.fieldName;
                                //   mFormId = fieldParam.formId;
                                //}
                                //repeat++;
                                //goto reCheck;
                            }
                            else
                            {

                            }
                        }
                    }
                    var selectorQuery = "";
                    var conditionalQuery = "";

                    FormListDataView FormListDataViewParam = new FormListDataView();
                    FormListDataViewParam.action = 25;
                    FormListDataViewParam.query = "  select t1.formtablename, f1.otherFormFieldName, f1.otherformid,f1.formID,f1.topicID,f1.applicationID,f1.title,f1.currentFormType,f1.formtag " +
                        " from form f1 inner join topicformdetails t1 on f1.topicid = t1.topicid where f1.applicationID = " + topicFormDetails1.applicationId + " ; ";
                    var resDataFormList = await formBLL.GetFormListBLL(connectionString, FormListDataViewParam);
                    if (resDataFormList != null && resDataFormList.Count() > 0)
                    {

                    }

                    var Referral_Form_Fields_Value = "";
                    var Referral_Form_Fields_Multiple = "";
                    if (parentformFeilds.Count() > 0)
                    {
                        foreach (var dataField in parentformFeilds)
                        {

                            if (dataField.fieldName == "Description")
                            {

                            }
                            Newtonsoft.Json.Linq.JObject result = Newtonsoft.Json.Linq.JObject.Parse(dataField.fieldValidationRule);

                            var jsonResponse1 = result.Children<Newtonsoft.Json.Linq.JProperty>();
                            strReferralFormField = jsonResponse1.FirstOrDefault(x => x.Name == "Referral_Form_Fields") != null ?
                            jsonResponse1.FirstOrDefault(x => x.Name == "Referral_Form_Fields").Value.ToString() : "";
                            Referral_Form_Fields_Value = jsonResponse1.FirstOrDefault(x => x.Name == "Referral_Form_Fields_Value") != null ?
                            jsonResponse1.FirstOrDefault(x => x.Name == "Referral_Form_Fields_Value").Value.ToString() : "";
                            Referral_Form_Fields_Multiple = jsonResponse1.FirstOrDefault(x => x.Name == "Referral_Form_Fields_Multiple") != null ?
                            jsonResponse1.FirstOrDefault(x => x.Name == "Referral_Form_Fields_Multiple").Value.ToString() : "";
                            strReferralForm = jsonResponse1.FirstOrDefault(x => x.Name == "Referral_Forms") != null ?
                            jsonResponse1.FirstOrDefault(x => x.Name == "Referral_Forms").Value.ToString() : "";
                            var List_column1 = jsonResponse1.FirstOrDefault(x => x.Name == "List_column1") != null ?
                           jsonResponse1.FirstOrDefault(x => x.Name == "List_column1").Value.ToString() : "";
                            if (List_column1 == "Yes")
                            {
                                if (strReferralForm != "")
                                {


                                    TopicFormDetailsDTO topicparam = new TopicFormDetailsDTO();
                                    topicparam.action = 1;
                                    topicparam.formId = Convert.ToInt32(strReferralForm);
                                    TopicFormDetailsDTO topicFormDetails = await formBLL.GetDynamiFormDetailsBLL(connectionString, topicparam);
                                    if (Referral_Form_Fields_Value.ToString() == "")
                                    {
                                        Referral_Form_Fields_Value = strReferralFormField;
                                    }
                                    if (topicFormDetails != null)
                                    {
                                        topicFormDetails.FormTableName = await GetTableName(topicFormDetails.formId);

                                        if (resDataFormList.Where(c => c.formId == topicparam.formId).FirstOrDefault() != null)
                                        {
                                            var existsForm = resDataFormList.Where(c => c.formId == topicparam.formId).FirstOrDefault();
                                            if (existsForm.currentFormType == 1 && resultData.formDetails != null)
                                            {
                                                if (resultData.formDetails.formTag != "" && resultData.formDetails.formTag != null)
                                                {
                                                    if (resultData.formDetails.formTag.ToLower().Contains("transaction"))
                                                    {
                                                        var list = Referral_Form_Fields_Multiple.Split(',');
                                                        var displayField = "";
                                                        if (list.Count() > 0)
                                                        {
                                                            foreach (var mfield in list)
                                                            {
                                                                displayField += "convert(nvarchar(max)," + topicFormDetails.FormTableName + ".[" + mfield + "])+'#jMS#'+";
                                                            }
                                                            if (displayField.Length > 0)
                                                            {
                                                                displayField = displayField.Substring(0, displayField.Length - 9);
                                                            }
                                                        }
                                                        selectorQuery += displayField + " [" + dataField.fieldName.ToString() + "] , " + topicFormDetails.FormTableName + ".[" + strReferralFormField + "] , ";
                                                        conditionalQuery += " left join " + topicFormDetails.FormTableName + " on  " + topicFormDetails1.FormTableName + ".[" + dataField.fieldName.ToString() + "]=" +
                                                            topicFormDetails.FormTableName + "." + Referral_Form_Fields_Value.ToString();
                                                    }

                                                }
                                            }
                                            else
                                            {
                                                if (Referral_Form_Fields_Value != "")
                                                {
                                                    selectorQuery += topicFormDetails.FormTableName + ".[" + Referral_Form_Fields_Value + "] [" + dataField.fieldName.ToString() + "_Id] , ";
                                                }
                                                selectorQuery += topicFormDetails.FormTableName + ".[" + strReferralFormField + "] [" + dataField.fieldName.ToString() + "] , " + topicFormDetails.FormTableName + ".[" + strReferralFormField + "] , ";
                                                conditionalQuery += " left join " + topicFormDetails.FormTableName + " on  " + topicFormDetails1.FormTableName + ".[" + dataField.fieldName.ToString() + "]=" +
                                                    topicFormDetails.FormTableName + ".[" + Referral_Form_Fields_Value.ToString() + "]";
                                            }
                                        }


                                    }
                                }
                                else
                                {
                                    if (data.formId != data.parentID)
                                        selectorQuery += topicFormDetails1.FormTableName + ".[" + dataField.fieldName.ToString() + "] , ";

                                }
                            }
                            else
                            {
                                if (strReferralForm == "")
                                {
                                    if (data.formId != data.parentID)
                                        selectorQuery += "[" + dataField.fieldName.ToString() + "] , ";
                                }

                            }
                            var Inline_Edit = (bool)(jsonResponse1.FirstOrDefault(x => x.Name == "Inline_Edit") != null ? (jsonResponse1.FirstOrDefault(x => x.Name == "Inline_Edit").Value.ToString() == "Yes" ? true : false) : false);
                            var displayInTab = (bool)(jsonResponse1.FirstOrDefault(x => x.Name == "Display_tab") != null ? (jsonResponse1.FirstOrDefault(x => x.Name == "Display_tab").Value.ToString() == "Yes" ? true : false) : false);
                            var multiple = (bool)(jsonResponse1.FirstOrDefault(x => x.Name == "multiple") != null ? jsonResponse1.FirstOrDefault(x => x.Name == "multiple").Value : false);
                            var formatterCustom = (jsonResponse1.FirstOrDefault(x => x.Name == "column_format") != null ? jsonResponse1.FirstOrDefault(x => x.Name == "column_format").Value.ToString().Trim() : "plaintext");

                            var compare_value_with_control = (jsonResponse1.FirstOrDefault(x => x.Name == "compare_value_with_control") != null ? jsonResponse1.FirstOrDefault(x => x.Name == "compare_value_with_control").Value.ToString().Trim() : "");
                            var compare_operation = (jsonResponse1.FirstOrDefault(x => x.Name == "compare_operation") != null ? jsonResponse1.FirstOrDefault(x => x.Name == "compare_operation").Value.ToString().Trim() : "");



                            var Hide_show = "";
                            if (displayInTab == false)
                            {
                                List<DynamicDropdownNew> optionValues = new
                                    List<DynamicDropdownNew>();
                                var column_calculation = "";
                                if (dataField.fieldType == "radio-group" || dataField.fieldType == "select" || dataField.fieldType == "checkbox-group" || dataField.fieldType == "number")
                                {
                                    var fieldValidationRuleParse = JsonConvert.DeserializeObject<FieldsJSON>(dataField.fieldValidationRule);
                                    if (fieldValidationRuleParse.values != null)
                                    {
                                        if (fieldValidationRuleParse.values.Count() > 0)
                                        {
                                            optionValues = fieldValidationRuleParse.values;


                                        }
                                    }
                                    Hide_show = fieldValidationRuleParse.Hide_show;

                                    if (fieldValidationRuleParse.column_calculation != "" && fieldValidationRuleParse.column_calculation != null)
                                    {
                                        column_calculation = fieldValidationRuleParse.column_calculation;
                                    }
                                }
                                var head = new formDataHeaderClass()
                                {
                                    title = dataField.fieldLabel,
                                    visible = true,
                                    align = "right",
                                    field = dataField.fieldName,
                                    columnType = dataField.fieldType,
                                    headerFilter = "input",
                                    width = 200,
                                    values = optionValues,
                                    multipleFiles = multiple,
                                    formatter = formatterCustom,
                                    Referral_Form_Fields = strReferralFormField,
                                    Referral_Form_Fields_value = Referral_Form_Fields_Value,
                                    Referral_Forms = strReferralForm,
                                    Inline_Edit = Inline_Edit.ToString(),
                                    List_column1 = List_column1,
                                    column_calculation = column_calculation,
                                    Hide_show = Hide_show,
                                    compare_value_with_control = compare_value_with_control,
                                    compare_operation = compare_operation
                                };
                                if (head.columnType != "hidden")
                                    resultData.formDataHeaders.Add(head);
                                if (!groupColumnsList.ContainsKey(dataField.fieldName))
                                    groupColumnsList.Add(dataField.fieldName, dataField.fieldLabel);
                            }
                            else
                            {
                                var head = new formDataHeaderClass()
                                {
                                    title = dataField.fieldLabel,
                                    width = 200,
                                    visible = false,
                                    Display_tab = displayInTab,
                                    field = dataField.fieldName,
                                    columnType = dataField.fieldType,
                                    Referral_Form_Fields = strReferralFormField,
                                    Inline_Edit = Inline_Edit.ToString()


                                };
                                if (head.columnType != "hidden" && List_column1 == "Yes")
                                    resultData.formDataHeaders.Add(head);
                                groupColumnsList.Add(dataField.fieldName, dataField.fieldLabel);
                            }

                        }
                    }
                    if (data.action == 2)
                    {
                        resultData.tablist = new List<DynamicDropdownNew>();
                        listData = await dynamicCtrl.GetDropdownDataNew(fieldParam.formId.ToString(), fieldParam.fieldName, "0", "0", fieldParam.formId, fieldParam.formId.ToString());
                        resultData.tablist = listData;
                    }
                    FormDataToOne formDataToOne = new FormDataToOne();
                    formDataToOne.action = 1;
                    formDataToOne.formId = parentfieldParam.formId;
                    resultData.groupColumns = new Dictionary<string, string>();
                    resultData.groupColumns = groupColumnsList;
                    if (data.tabularId != "" && data.tabularId != null)
                    {
                        List<IDictionary<string, object>> resultData1 = null;
                        GenerateDynamicFormData dataParam = new GenerateDynamicFormData();
                        dataParam.formTableName = await GetTableName(topicFormDetails1.formId);
                        dataParam.topicId = topicFormDetails1.TopicId;
                        dataParam.formId = topicFormDetails1.formId;
                        topicFormDetails1.FormTableName = await GetTableName(topicFormDetails1.formId);
                        if (data.formGroupKey != "" && data.action == 10)
                        {
                            dataParam.action = 15;
                            if (resDataFormList != null && resDataFormList.Count() > 0)
                            {
                                var invoiceForm = "";
                                var invoiceFormId = "";
                                var invoiceFormTablename = "";
                                var tempList = resDataFormList.Where(c => c.formTag != null).ToList();
                                if (tempList.Where(c => c.formTag.ToLower().Contains("invoice")).FirstOrDefault() != null)
                                {
                                    invoiceFormTablename = tempList.Where(c => c.formTag.ToLower().Contains("invoice")).FirstOrDefault().FormTableName;
                                    invoiceForm = tempList.Where(c => c.formTag.ToLower().Contains("invoice")).FirstOrDefault().otherFormFieldName;
                                    if (invoiceForm != null && invoiceForm != "")
                                    {
                                        invoiceForm = invoiceForm.Replace("[", "").Replace("]", "").Replace("\"", "");
                                        selectorQuery = selectorQuery + invoiceForm + " studentId,";
                                    }
                                    else
                                    {
                                        selectorQuery = selectorQuery + invoiceFormTablename + ".Id studentId,";
                                    }
                                    int otherformid = 0;
                                    otherformid = tempList.Where(c => c.formTag.ToLower().Contains("invoice")).FirstOrDefault().otherformid;
                                    invoiceFormId = otherformid.ToString();


                                }
                            }
                            //selectorQuery += topicFormDetails1.FormTableName + ".Id , " + topicFormDetails1.FormTableName + ".formGroupKey ";
                            selectorQuery += topicFormDetails1.FormTableName + ".Id ";


                            if (data.Id != null && data.Id != 0 && mFormId != 0)
                            {
                                if (strReferralFormFieldValue == "")
                                    strReferralFormFieldValue = Referral_Form_Fields_Value;
                                dataParam.Query = "select  " + selectorQuery + "  from " + topicFormDetails1.FormTableName + "  " + conditionalQuery + "  where  " + topicFormDetails1.FormTableName + "." + strReferralFormFieldValue + "= '" + data.Id + "' ";
                            }
                            else
                            {
                                if (mFormId == 0)
                                {
                                    var newOneQuery = " inner join onetomany_form_reference ofr on ofr.reference_formId=" + topicFormDetails1.FormTableName + ".formId and ofr.reference_form_recId=" + topicFormDetails1.FormTableName + ".Id ";
                                    conditionalQuery += newOneQuery;
                                    selectorQuery += "," + topicFormDetails1.FormTableName + ".formId ";
                                    dataParam.Query = "select  " + selectorQuery + "  from " + topicFormDetails1.FormTableName + "  " + conditionalQuery + "'   ";
                                }
                                else
                                {
                                    dataParam.Query = "select  " + selectorQuery + "  from " + topicFormDetails1.FormTableName + "  " + conditionalQuery + " ";
                                }

                            }

                            FormCalenderReferrenceTable calParam = new FormCalenderReferrenceTable();
                            calParam.action = 5;
                            calParam.formId = data.parentID;
                            calParam.formGroupKey = data.formGroupKey;
                            resultData.currentEventCalenderReferrenceList = await ManageFormCalenderReferrenceResp(connectionString, calParam);
                        }
                        else
                        {
                            dataParam.action = 2;
                            if (data.formGroupKey != "" && data.formGroupKey != null)
                            {
                                dataParam.action = 15;
                                dataParam.Query = "select *  from " + topicFormDetails1.FormTableName;
                            }

                        }

                        resultData1 = await formBLL.GenerateDynamicFormDataGetDetailsBLL(configuration.GetConnectionString("DefaultConnection"), dataParam);
                        resultData.formDataListNew = resultData1;
                    }
                    else
                    {

                        if (data.action == 2 || data.action == 10)
                        {
                            List<IDictionary<string, object>> resultData1 = null;
                            GenerateDynamicFormData dataParam = new GenerateDynamicFormData();
                            dataParam.formTableName = topicFormDetails1.FormTableName;
                            dataParam.topicId = topicFormDetails1.TopicId;
                            dataParam.formId = topicFormDetails1.formId;

                            if (data.formGroupKey != "" && data.action == 10)
                            {



                                var invoiceForm = "";
                                var invoiceFormId = "";
                                var invoiceFormTablename = "";
                                if (resDataFormList != null && resDataFormList.Count() > 0)
                                {

                                    var tempList = resDataFormList.Where(c => c.formTag != null).ToList();
                                    if (tempList.Where(c => c.formTag.ToLower().Contains("invoice")).FirstOrDefault() != null)
                                    {
                                        invoiceFormTablename = tempList.Where(c => c.formTag.ToLower().Contains("invoice")).FirstOrDefault().FormTableName;
                                        invoiceForm = tempList.Where(c => c.formTag.ToLower().Contains("invoice")).FirstOrDefault().otherFormFieldName;
                                        if (invoiceForm != null && invoiceForm != "")
                                        {
                                            invoiceForm = invoiceForm.Replace("[", "").Replace("]", "").Replace("\"", "");
                                            selectorQuery = selectorQuery + invoiceForm + " studentId,";
                                        }
                                        else
                                        {
                                            selectorQuery = selectorQuery + invoiceFormTablename + ".Id studentId,";
                                        }
                                        int otherformid = 0;
                                        otherformid = tempList.Where(c => c.formTag.ToLower().Contains("invoice")).FirstOrDefault().otherformid;
                                        invoiceFormId = otherformid.ToString();


                                    }
                                }

                                dataParam.action = 15;
                                selectorQuery += topicFormDetails1.FormTableName + ".Id , " + topicFormDetails1.FormTableName + ".formGroupKey ";
                                if (data.Id != null)
                                {
                                    dataParam.Query = "select  " + selectorQuery + "  from " + topicFormDetails1.FormTableName + "  " + conditionalQuery + "  where  " + topicFormDetails1.FormTableName + "." + strReferralFormFieldValue + "= '" + data.Id + "'  order by " + topicFormDetails1.FormTableName + ".formRecordOrder ";
                                }
                                else
                                {
                                    dataParam.Query = "select  " + selectorQuery + "  from " + topicFormDetails1.FormTableName + "  " + conditionalQuery + "  where  " + topicFormDetails1.FormTableName + ".formGroupKey='" + data.formGroupKey + "'  order by " + topicFormDetails1.FormTableName + ".formRecordOrder ";
                                }
                                // dataParam.Query = "select  " + selectorQuery + "  from " + topicFormDetails1.FormTableName + "  " + conditionalQuery + "  where  " + topicFormDetails1.FormTableName + ".formGroupKey='" + data.formGroupKey + "'  order by " + topicFormDetails1.FormTableName + ".formRecordOrder ";

                                FormCalenderReferrenceTable calParam = new FormCalenderReferrenceTable();
                                calParam.action = 5;
                                calParam.formId = data.parentID;
                                calParam.formGroupKey = data.formGroupKey;
                                resultData.currentEventCalenderReferrenceList = await ManageFormCalenderReferrenceResp(connectionString, calParam);
                            }
                            else
                            {
                                dataParam.action = 2;
                                if (data.formGroupKey != "" && data.formGroupKey != null)
                                {
                                    dataParam.action = 15;
                                    dataParam.Query = "select *  from " + topicFormDetails1.FormTableName + "  where  formGroupKey='" + data.formGroupKey + "'";
                                }

                            }

                            resultData1 = await formBLL.GenerateDynamicFormDataGetDetailsBLL(connectionString, dataParam);
                            resultData.formDataListNew = resultData1;
                        }
                        else if (data.action == 12)
                        {
                            List<IDictionary<string, object>> resultData1 = null;
                            GenerateDynamicFormData dataParam = new GenerateDynamicFormData();
                            dataParam.formTableName = topicFormDetails1.FormTableName;
                            dataParam.topicId = topicFormDetails1.TopicId;
                            dataParam.formId = topicFormDetails1.formId;

                            dataParam.action = 15;
                            dataParam.Query = "select *  from " + topicFormDetails1.FormTableName + "  where  Id='" + data.Id + "'";

                            resultData1 = await formBLL.GenerateDynamicFormDataGetDetailsBLL(connectionString, dataParam);
                            resultData.formDataListNew = resultData1;
                        }

                    }
                }
            return resultData;
        }

        public async Task<IEnumerable<FormCalenderReferrenceTable>> ManageFormCalenderReferrenceResp(string connectionString, FormCalenderReferrenceTable data)
        {
            IEnumerable<FormCalenderReferrenceTable> reslist = null;

            try
            {
                if (data.action == 1)
                {
                    if (data.formfieldDataListTemp != "")
                    {
                        var selectorQuery = "";
                        var conditionalQuery = "";
                        var dataQuery = "";

                        Dictionary<string, string> keyslist = new
                            Dictionary<string, string>();
                        var datadic = JsonConvert.DeserializeObject<List<Dictionary<string, object>>>(data.formfieldDataListTemp);
                        FormTable formParam = new FormTable();
                        formParam.formId = data.formId;
                        formParam.action = 4;
                        var formDetails = await formBLL.ManageFormBLL(connectionString, formParam);
                        List<FieldsJSON> fieldClassListTemp = null;

                        TopicFormDetailsDTO topicData = new TopicFormDetailsDTO();
                        topicData.action = 1;
                        topicData.formId = data.formId;
                        TopicFormDetailsDTO topicTableDetail = await formBLL.GetDynamiFormDetailsBLL(connectionString, topicData);
                        var query = " delete from " + topicTableDetail.FormTableName + "  where  formGroupKey='" + data.formGroupKey + "'; declare @form_RecordOrder int=0; ";
                        var _fees_1Name = "";
                        if (formDetails.Count() > 0)
                        {
                            formParam.fields = formDetails.FirstOrDefault().fields;
                            Dictionary<string, object> sData0 = JsonConvert.DeserializeObject<Dictionary<string, object>>(formParam.fields);
                            foreach (var pagedata in sData0)
                            {

                                Dictionary<string, object>[] fieldClassList1 = JsonConvert.DeserializeObject<Dictionary<string, object>[]>(pagedata.Value.ToString());
                                FieldsJSON[] fieldClassList = JsonConvert.DeserializeObject<FieldsJSON[]>(pagedata.Value.ToString());

                                if (fieldClassList.Where(x => x.Referral_Forms != "" && x.Referral_Forms != null).FirstOrDefault() != null)
                                {

                                    fieldClassListTemp = fieldClassList.Where(x => x.Referral_Forms != "" && x.Referral_Forms != null).ToList();
                                    foreach (var fields in fieldClassListTemp)
                                    {
                                        keyslist.Add(fields.name, fields.Referral_Forms + "," + fields.Referral_Form_Fields + "," + fields.Referral_Form_Fields_Value);
                                    }
                                }
                                if (fieldClassList.Where(x => x.name != "" && x.name.Contains("_fees")).FirstOrDefault() != null)
                                {
                                    _fees_1Name = fieldClassList.Where(x => x.name != "" && x.name.Contains("_fees")).FirstOrDefault().name;
                                }
                            }

                            foreach (var item in datadic)
                            {



                                query += "  select top 1 @form_RecordOrder=formRecordOrder from " + topicTableDetail.FormTableName + " where formID = " + data.formId + "  order by created_at desc ; set @form_RecordOrder+= 1;  insert into  " + topicTableDetail.FormTableName + " ( formGroupKey,formID,userID,formRecordOrder,created_by,created_at, ";

                                selectorQuery = "";
                                dataQuery = "";

                                dataQuery += " '" + data.formGroupKey + "' , " + data.formId + "," + data.created_by + ",@form_RecordOrder, " + data.created_by + ", getdate() , ";
                                if (item.Where(x => x.Key.ToString().Contains("_Fees_1")).FirstOrDefault().Value != "" && item.Where(x => x.Key.ToString().Contains("_Fees_1")).FirstOrDefault().Value != null)
                                {
                                    dataQuery += "  " + item.Where(x => x.Key.Contains("_Fees_1")).FirstOrDefault().Value.ToString() + " , ";
                                    selectorQuery += " " + _fees_1Name + " , ";
                                }
                                foreach (var keyss in keyslist)
                                {

                                    if (keyss.Value.ToString() != "")
                                    {
                                        var splitData = keyss.Value.ToString().Split(',');
                                        if (splitData.Count() > 1)
                                        {
                                            var rowid = splitData[0].ToString() + "_RowId";
                                            if (item.Where(x => x.Key == rowid).FirstOrDefault().Key != null)
                                            {
                                                dataQuery += " " + item[rowid].ToString() + " , ";
                                                selectorQuery += " " + keyss.Key.ToString() + " , ";
                                            }

                                        }


                                    }
                                }

                                if (selectorQuery.Length > 0)
                                {
                                    selectorQuery += "attendance, ";
                                    dataQuery += "'Yes' , ";

                                    selectorQuery = selectorQuery.Substring(0, selectorQuery.Length - 2);
                                }
                                selectorQuery += " ) values ( ";
                                if (dataQuery.Length > 0)
                                {
                                    dataQuery = dataQuery.Substring(0, dataQuery.Length - 2);
                                    dataQuery += " ) ";
                                }

                                query += selectorQuery + dataQuery;

                            }

                            data.query = query;
                            data.action = 8;
                            reslist = await formBLL.ManageFormCalenderReferrenceBLL(connectionString, data);
                            data.query = "";




                        }

                    }

                }
                //to insert record on calender forms drag drop
                else if (data.action == 10)
                {
                    data.action = 1;
                    FormCalenderReferrenceTable customParam = new FormCalenderReferrenceTable();
                    customParam.action = 8;
                    /*calender settings*/
                    CalenderSettingsConfigDTO param = new CalenderSettingsConfigDTO();
                    param.formId = data.formId;
                    param.action = 4;
                    var calenderSettingsResult = await formBLL.ManageCalenderSettingsConfigBLL(connectionString, param);
                    if (data.resourceId != "0")
                    {
                        customParam.query = "select formgroupkey from form_calenderreferrence where referrenceFormId=" + data.resourceFormId + " and formGroupKey='" + data.formGroupKey + "'";
                        var exists = await formBLL.ManageFormCalenderReferrenceBLL(connectionString, customParam);
                        if (exists.Count() > 0)
                        {

                        }
                        else
                        {
                            var existsResource = calenderSettingsResult.Where(x => x.resourceForm == data.resourceFormId).FirstOrDefault();
                            if (existsResource != null)
                            {

                                var getParam = "";
                                if (existsResource.majorGroup.ToString() == "[]")
                                {
                                    getParam = existsResource.minorGroup;
                                }
                                else
                                {
                                    if (existsResource.majorGroup.Contains("["))
                                    {
                                        getParam = existsResource.majorGroup.Replace("[", "").Replace("]", "");
                                        if (getParam.Contains(","))
                                        {
                                            var list = getParam.Split(',');
                                            getParam = list[0].Replace("\"", " ") + " , " + existsResource.minorGroup;
                                        }
                                        else
                                        {

                                        }
                                    }
                                    else
                                    {
                                        getParam = existsResource.minorGroup;
                                    }
                                }
                                data.referrenceFormId = data.resourceFormId;
                                data.referrenceId = data.resourceId;
                                data.referrenceColumnName = getParam;
                                data.referrenceFormTable = existsResource.resourceFormTable;
                                reslist = await formBLL.ManageFormCalenderReferrenceBLL(connectionString, data);
                            }


                        }
                    }
                    customParam.query = "select formgroupkey from form_calenderreferrence where referrenceFormId=" + data.activityFormId + " and formGroupKey='" + data.formGroupKey + "'";
                    var exists1 = await formBLL.ManageFormCalenderReferrenceBLL(connectionString, customParam);
                    if (exists1.Count() > 0)
                    {

                    }
                    else
                    {
                        var existsActivity = calenderSettingsResult.Where(x => x.resourceForm == data.activityFormId).FirstOrDefault();
                        if (existsActivity != null)
                        {
                            var getParam = "";
                            if (existsActivity.majorGroup.ToString() == "[]")
                            {
                                getParam = existsActivity.minorGroup;
                            }
                            else
                            {
                                if (existsActivity.majorGroup.Contains("["))
                                {
                                    getParam = existsActivity.majorGroup.Replace("[", "").Replace("]", "");
                                    if (getParam.Contains(","))
                                    {
                                        var list = getParam.Split(',');
                                        getParam = list[0].Replace("\"", " ") + " , " + existsActivity.minorGroup;
                                    }
                                    else
                                    {

                                    }
                                }
                                else
                                {
                                    getParam = existsActivity.minorGroup;
                                }
                            }

                            data.referrenceFormId = data.activityFormId;
                            data.referrenceId = data.activityId;
                            data.referrenceColumnName = getParam;
                            data.referrenceFormTable = existsActivity.resourceFormTable;
                            reslist = await formBLL.ManageFormCalenderReferrenceBLL(connectionString, data);
                        }
                    }

                }
                else if (data.action == 11)
                {
                    data.action = 1;
                    FormCalenderReferrenceTable customParam = new FormCalenderReferrenceTable();
                    customParam.action = 8;
                    /*calender settings*/
                    CalenderSettingsConfigDTO param = new CalenderSettingsConfigDTO();
                    param.formId = data.formId;
                    param.action = 4;
                    var calenderSettingsResult = await formBLL.ManageCalenderSettingsConfigBLL(connectionString, param);

                    if (data.customForms != "" && data.customForms != null)
                    {
                        var customFormsList = data.customForms.Split(',');
                        var customFormsIdsList = data.customFormIds.Split(',');
                        var count = 0;
                        foreach (var form in customFormsList)
                        {
                            data.resourceFormId = Convert.ToInt32(form);
                            data.resourceId = customFormsIdsList[count];
                            customParam.query = "select formgroupkey from form_calenderreferrence where referrenceFormId=" + data.resourceFormId + " and formGroupKey='" + data.formGroupKey + "'";
                            var exists = await formBLL.ManageFormCalenderReferrenceBLL(connectionString, customParam);
                            if (exists.Count() > 0)
                            {

                            }
                            else
                            {
                                var existsResource = calenderSettingsResult.Where(x => x.resourceForm == data.resourceFormId).FirstOrDefault();
                                if (existsResource != null)
                                {

                                    var getParam = "";
                                    if (existsResource.majorGroup.ToString() == "[]")
                                    {
                                        getParam = existsResource.minorGroup;
                                    }
                                    else
                                    {
                                        if (existsResource.majorGroup.Contains("["))
                                        {
                                            getParam = existsResource.majorGroup.Replace("[", "").Replace("]", "");
                                            if (getParam.Contains(","))
                                            {
                                                var list = getParam.Split(',');
                                                getParam = list[0].Replace("\"", " ") + " , " + existsResource.minorGroup;
                                            }
                                            else
                                            {

                                            }
                                        }
                                        else
                                        {
                                            getParam = existsResource.minorGroup;
                                        }
                                    }
                                    data.referrenceFormId = data.resourceFormId;
                                    data.referrenceId = data.resourceId;
                                    data.referrenceColumnName = getParam;
                                    data.referrenceFormTable = existsResource.resourceFormTable;
                                    reslist = await formBLL.ManageFormCalenderReferrenceBLL(connectionString, data);
                                }


                            }
                            count++;
                        }
                    }

                }
                else if (data.action == 20)
                {
                    TopicFormDetailsDTO topicparam1 = new TopicFormDetailsDTO();
                    topicparam1.action = 1;
                    topicparam1.formId = data.formId;
                    TopicFormDetailsDTO topicFormDetails1 = await formBLL.GetDynamiFormDetailsBLL(connectionString, topicparam1);

                    FormCalenderReferrenceTable calRefParam = new FormCalenderReferrenceTable();
                    calRefParam.action = 5;
                    calRefParam.formGroupKey = data.formGroupKey;
                    calRefParam.formId = data.formId;
                    var calenderReferrenceList = await formBLL.ManageFormCalenderReferrenceBLL(connectionString, calRefParam);

                    /*calender settings*/
                    CalenderSettingsConfigDTO param = new CalenderSettingsConfigDTO();
                    param.formId = data.formId;
                    param.action = 4;
                    var calenderSettingsResult = await formBLL.ManageCalenderSettingsConfigBLL(connectionString, param);

                    /*Get calender event details*/

                    List<IDictionary<string, object>> resultData1 = null;
                    GenerateDynamicFormData dataParam = new GenerateDynamicFormData();
                    dataParam.formTableName = topicFormDetails1.FormTableName;
                    dataParam.topicId = topicFormDetails1.TopicId;
                    dataParam.formId = topicFormDetails1.formId;
                    dataParam.action = 2;
                    foreach (var calRef in calenderReferrenceList)
                    {
                        var existsResource = calenderSettingsResult.Where(x => x.resourceForm == calRef.resourceFormId).FirstOrDefault();
                        if (existsResource != null)
                        {
                            dataParam.action = 15;
                            var getParam = "";
                            if (existsResource.majorGroup.Contains("["))
                            {
                                getParam = existsResource.majorGroup.Replace("[", "").Replace("]", "");
                                if (getParam.Contains(","))
                                {
                                    var list = getParam.Split(',');
                                    getParam = list[0].Replace("\"", " ") + "+' - '+" + existsResource.minorGroup;
                                }
                                else
                                {

                                }
                            }
                            else
                            {
                                getParam = existsResource.minorGroup;
                            }
                            dataParam.Query = "select " + getParam + " resourceTitle from " + calRef.resourceFormTable + "  where  formid=" + calRef.resourceFormId + " and Id=" + calRef.resourceId + "";
                            resultData1 = await formBLL.GenerateDynamicFormDataGetDetailsBLL(connectionString, dataParam);
                            calenderReferrenceList.Where(x => x.resourceFormId == calRef.resourceFormId).ToList().ForEach(x => x.resourceTitle = resultData1.FirstOrDefault()["resourceTitle"].ToString());
                        }
                        var existsActivity = calenderSettingsResult.Where(x => x.activitiesForm == calRef.activityFormId).FirstOrDefault();
                        if (existsActivity != null)
                        {
                            dataParam.action = 15;
                            dataParam.Query = "select " + existsActivity.activities + " activityTitle from " + calRef.activityFormTable + "  where  formid=" + calRef.activityFormId + " and Id=" + calRef.activityId + "";
                            resultData1 = await formBLL.GenerateDynamicFormDataGetDetailsBLL(connectionString, dataParam);
                            calenderReferrenceList.Where(x => x.activityFormId == calRef.activityFormId).ToList().ForEach(x => x.activityTitle = resultData1.FirstOrDefault()["activityTitle"].ToString());
                        }
                    }
                    reslist = calenderReferrenceList;
                }
                else
                {




                    if (data.action == 6)
                    {
                        /*calender settings*/
                        CalenderSettingsConfigDTO param = new CalenderSettingsConfigDTO();
                        param.formId = data.formId;
                        param.action = 4;
                        var calenderSettingsResult = await formBLL.ManageCalenderSettingsConfigBLL(connectionString, param);
                        if (data.customForms != null && data.customForms != "")
                        {
                            if (data.customForms.Contains(","))
                            {
                                var customForms = data.customForms.Split(',');
                                var customFormIds = data.customFormIds.Split(',');
                                var count = 0;
                                foreach (var formIdReferrence in customForms)
                                {
                                    var existsResource = calenderSettingsResult.Where(x => x.resourceForm == Convert.ToInt32(formIdReferrence)).FirstOrDefault();
                                    if (existsResource != null)
                                    {

                                        var getParam = "";
                                        if (existsResource.majorGroup.ToString() == "[]")
                                        {
                                            getParam = existsResource.minorGroup;
                                        }
                                        else
                                        {
                                            if (existsResource.majorGroup.Contains("["))
                                            {
                                                getParam = existsResource.majorGroup.Replace("[", "").Replace("]", "");
                                                if (getParam.Contains(","))
                                                {
                                                    var list = getParam.Split(',');
                                                    getParam = list[0].Replace("\"", " ") + " , " + existsResource.minorGroup;
                                                }
                                                else
                                                {

                                                }
                                            }
                                            else
                                            {
                                                getParam = existsResource.minorGroup;
                                            }
                                        }

                                        data.referrenceColumnName = getParam.Replace("\"", " ").ToString().Trim();
                                        data.referrenceFormTable = existsResource.resourceFormTable;

                                    }

                                    var query = " if exists(select formId from form_calenderreferrence where formid=" + data.formId + " and formgroupkey='" + data.formGroupKey + "' and referrenceFormId = " + formIdReferrence + ") begin " +
                                " update form_calenderreferrence set referrenceId = " + customFormIds[count] + " , updated_by=" + data.updated_by + ",updated_at=getdate() where formid = " + data.formId + " and formgroupkey='" + data.formGroupKey + "' and referrenceFormId = " + formIdReferrence + "  " +
                                " select 1 res,'updated Successfully' message end  else begin insert into form_calenderreferrence(formid,formgroupkey,referrenceFormId,referrenceId,referrenceFormTable,referrenceColumnName,created_by,created_at) " +
                                " values (" + data.formId + ", '" + data.formGroupKey + "', " + formIdReferrence + ", " + customFormIds[count] + ",'" + data.referrenceFormTable + "','" + data.referrenceColumnName + "'," + data.created_by + ",getdate()) select 1 res,'inserted Successfully' message end";
                                    data.action = 8;
                                    data.query = query;
                                    reslist = await formBLL.ManageFormCalenderReferrenceBLL(connectionString, data);
                                    count++;
                                }

                            }
                        }
                        return reslist;


                    }
                    else if (data.action == 7)
                    {
                        /*calender settings*/
                        CalenderSettingsConfigDTO param = new CalenderSettingsConfigDTO();
                        param.formId = data.formId;
                        param.action = 4;
                        var calenderSettingsResult = await formBLL.ManageCalenderSettingsConfigBLL(connectionString, param);
                        var existsResource = calenderSettingsResult.Where(x => x.resourceForm == data.referrenceFormId).FirstOrDefault();
                        if (existsResource != null)
                        {

                            var getParam = "";
                            if (existsResource.majorGroup.ToString() == "[]")
                            {
                                getParam = existsResource.minorGroup;
                            }
                            else
                            {
                                if (existsResource.majorGroup.Contains("["))
                                {
                                    getParam = existsResource.majorGroup.Replace("[", "").Replace("]", "");
                                    if (getParam.Contains(","))
                                    {
                                        var list = getParam.Split(',');
                                        getParam = list[0].Replace("\"", " ") + " , " + existsResource.minorGroup;
                                    }
                                    else
                                    {

                                    }
                                }
                                else
                                {
                                    getParam = existsResource.minorGroup;
                                }
                            }

                            data.referrenceColumnName = getParam.ToString().Replace("\"", " ").ToString().Trim();
                            data.referrenceFormTable = existsResource.resourceFormTable;

                        }
                        var query = " if exists(select formId from form_calenderreferrence where formid=" + data.formId + " and formgroupkey='" + data.formGroupKey + "' and referrenceFormId = " + data.referrenceFormId + ") begin " +
                            " UPDATE form_calenderreferrence SET referrenceId=" + data.referrenceId + ", updated_by=" + data.updated_by + ",updated_at=getdate() WHERE referrenceFormId = " + data.referrenceFormId + " and formgroupkey='" + data.formGroupKey + "';" +
                            " select 1 res,'updated Successfully' message; end  else begin insert into form_calenderreferrence(formid,formgroupkey,referrenceFormId,referrenceId,referrenceFormTable,referrenceColumnName,created_by,created_at) " +
                                    " values (" + data.formId + ", '" + data.formGroupKey + "', " + data.referrenceFormId + ", " + data.referrenceId + ",'" + data.referrenceFormTable + "','" + data.referrenceColumnName + "'," + data.created_by + ",getdate()); select 1 res,'inserted Successfully' message; end";
                        data.action = 8;
                        data.query = query;
                    }
                    else if (data.action == 9)
                    {
                        //var query = " delete from form_calenderreferrence WHERE referrenceFormId = " + data.referrenceFormId + " and Id=" + data.Id + " and formgroupkey='" + data.formGroupKey + "'";
                        var query = " if((select count(1) from form_calenderreferrence WHERE formgroupkey='" + data.formGroupKey + "')>2) begin " +
                            " delete from form_calenderreferrence WHERE referrenceFormId = " + data.referrenceFormId + " and referrenceId = " + data.referrenceId + " and formgroupkey = '" + data.formGroupKey + "'" +
                            " end else begin select -1 res,'Single Activity cannot be deleted' Message end";
                        data.action = 8;
                        data.query = query;
                    }

                    reslist = await formBLL.ManageFormCalenderReferrenceBLL(connectionString, data);
                }
                return reslist;
            }
            catch (Exception ex)
            {
                string mess = ex.Message;
                throw ex;
            }
        }


    }
}
