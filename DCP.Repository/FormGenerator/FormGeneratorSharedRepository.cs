using FormGeneratorBLL;
using Newtonsoft.Json.Linq;
using Newtonsoft.Json;
using Org.BouncyCastle.Crypto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FormGeneratorDTOs.DTOs;

namespace DCP.Repository.FormGenerator
{
    public class FormGeneratorSharedRepository : IFormGeneratorSharedRepository
    {
        private readonly IRestClientCaller<FormTable> restClient;
        FormBLL formBLL = new FormBLL();
        public FormGeneratorSharedRepository(IRestClientCaller<FormTable> restClient)
        {
            this.restClient = restClient;
           
            
        }
        public async Task<List<IDictionary<string, object>>> GenerateDynamicFormDataGetDetailsResp(string connectionString, GenerateDynamicFormData data, string connectionString2)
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
                    data.formTableName = "";//GetTableName(data.formId);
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
                                            topicFormDetails1.FormTableName = GetTableName(topicparam1.formId);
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

                                    multiFilterRecord = await formBLL.GenerateDynamicFormDataGetDetailsBLL(connectionString2, newDatParam);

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

                                            if (data.UserType == "Company")
                                            {
                                                data.Query = " declare @PageSize int=" + data.size + " ,  @PageNumber int= " + data.page + " ; with formdata as ( select distinct " + getAllFields_all + " from  " + data.formTableName + "   f " +
                                                " " + subQuery +
                                                $" where f.createdby='{data.UserId}' and (f.IsDeleted=0 OR f.IsDeleted is NULL) " + whereClourse + " ) Select COUNT(*) OVER() total_records,@PageSize size, @PageNumber as 'page',* from formdata  ORDER BY " + sortClourse + " OFFSET @PageSize * (@PageNumber - 1) ROWS   FETCH NEXT @PageSize ROWS ONLY OPTION(RECOMPILE);";
                                            }
                                            else if (data.UserType == "Admin")
                                            {
                                                data.Query = " declare @PageSize int=" + data.size + " ,  @PageNumber int= " + data.page + " ; with formdata as ( select distinct " + getAllFields_all + " from  " + data.formTableName + "   f " +
                                                " " + subQuery +
                                                " where f.IsDeleted=0 OR f.IsDeleted is NULL " + whereClourse + " ) Select COUNT(*) OVER() total_records,@PageSize size, @PageNumber as 'page',* from formdata  ORDER BY " + sortClourse + " OFFSET @PageSize * (@PageNumber - 1) ROWS   FETCH NEXT @PageSize ROWS ONLY OPTION(RECOMPILE);";
                                            }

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
                                            if (data.UserType == "Company")
                                            {
                                                data.Query = "declare @PageSize int=" + data.size + " ,  @PageNumber int= " + data.page + " ; with formdata as ( select  distinct " + getAllFields_all + " from  " + data.formTableName + "   f " +
                                                " " + subQuery +
                                                $" where f.createdby='{data.UserId}' and (f.IsDeleted=0 OR f.IsDeleted is NULL)  ) Select COUNT(*) OVER() total_records,@PageSize size, @PageNumber as 'page',* from formdata  ORDER BY " + sortClourse + " OFFSET @PageSize * (@PageNumber - 1) ROWS   FETCH NEXT @PageSize ROWS ONLY OPTION(RECOMPILE);";
                                            }
                                            else if (data.UserType == "Admin")
                                            {

                                                data.Query = "declare @PageSize int=" + data.size + " ,  @PageNumber int= " + data.page + " ; with formdata as ( select  distinct " + getAllFields_all + " from  " + data.formTableName + "   f " +
                                                 " " + subQuery +
                                                 " where f.IsDeleted=0 OR f.IsDeleted is NULL ) Select COUNT(*) OVER() total_records,@PageSize size, @PageNumber as 'page',* from formdata  ORDER BY " + sortClourse + " OFFSET @PageSize * (@PageNumber - 1) ROWS   FETCH NEXT @PageSize ROWS ONLY OPTION(RECOMPILE);";
                                            }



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
                                        whereClourse += " and IsDeleted=1";
                                        data.Query = "declare @PageSize int=" + data.size + " ,  @PageNumber int= " + data.page + " ; with formdata as ( select  " + data.formTableColumnNameList + " from  " + data.formTableName + "   f where f.formId=" + data.formId + " " + whereClourse + " ) Select COUNT(*) OVER() total_records,@PageSize size, @PageNumber as 'page',* from formdata  ORDER BY " + sortClourse + " OFFSET @PageSize * (@PageNumber - 1) ROWS   FETCH NEXT @PageSize ROWS ONLY OPTION(RECOMPILE);";
                                    }
                                    else
                                    {
                                        whereClourse += "IsDeleted=1";
                                        data.Query = "declare @PageSize int=" + data.size + " ,  @PageNumber int= " + data.page + " ; with formdata as ( select " + data.formTableColumnNameList + " from  " + data.formTableName + "   f where f.formId=" + data.formId + " ) Select COUNT(*) OVER() total_records,@PageSize size, @PageNumber as 'page',* from formdata  ORDER BY " + sortClourse + " OFFSET @PageSize * (@PageNumber - 1) ROWS   FETCH NEXT @PageSize ROWS ONLY OPTION(RECOMPILE);";
                                    }
                                }

                                resultData = await formBLL.GenerateDynamicFormDataGetDetailsBLL(connectionString2, data);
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

                                            if (dKey.Where(x => x.Key == "createdon").FirstOrDefault().Value != null)
                                            {
                                                var val = dKey.Where(x => x.Key == "createdon").FirstOrDefault().Value.ToString();
                                                DateTime tempVal;
                                                string format = "yyyy/mm/dd HH:MM";
                                                if (DateTime.TryParseExact(val.ToString(), format, System.Globalization.CultureInfo.InvariantCulture, System.Globalization.DateTimeStyles.None, out tempVal))
                                                    dKey["createdon"] = tempVal.ToShortDateString();

                                            }
                                            if (dKey.Where(x => x.Key == "updatedon").FirstOrDefault().Value != null)
                                            {
                                                var val = dKey.Where(x => x.Key == "updatedon").FirstOrDefault().Value.ToString();
                                                DateTime tempVal;
                                                string format = "yyyy/mm/dd HH:MM";
                                                if (DateTime.TryParseExact(val.ToString(), format, System.Globalization.CultureInfo.InvariantCulture, System.Globalization.DateTimeStyles.None, out tempVal))
                                                    dKey["updatedon"] = tempVal.ToShortDateString();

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
                                        data.Query = "select " + getAllFields + " , " + getAllFields1 + " from " + topicFormDetails.FormTableName + " f  " + subQuery + " where f.formid=" + data.formId + " and f.id=" + data.Id + "";
                                    else
                                        data.Query = "select " + getAllFields + " , " + getAllFields1 + " from " + topicFormDetails.FormTableName + " f  where f.formid=" + data.formId + " and f.id=" + data.Id + "";
                                }
                                else if (data.action == 17)
                                {
                                    data.Query = "select " + getAllFields + " , " + getAllFields1 + " from " + topicFormDetails.FormTableName + " f  where f.formid=" + data.formId + " ";
                                }
                                data.action = 15;
                            }
                            resultData = await formBLL.GenerateDynamicFormDataGetDetailsBLL(connectionString2, data);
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
                            if (whereClourse.Length > 1)
                            {
                                whereClourse += " and f.IsDeleted=0 OR f.IsDeleted is NULL";
                            }
                            else
                            {
                                whereClourse += "f.IsDeleted=0 OR f.IsDeleted is NULL";
                            }
                            if (data.UserType == "Company")
                            {
                                whereClourse += $" and f.createdby='{data.UserId}'";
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

                        resultData = await formBLL.GenerateDynamicFormDataGetDetailsBLL(connectionString2, data);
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

        //public async Task<string> GetTableName(int formId)
        //{
        //    var result = "Table";// masterRoute.GetQ().Where(x => x.FormId == formId).FirstOrDefault();
        //    return result.TableName;
        //}
    }
}
