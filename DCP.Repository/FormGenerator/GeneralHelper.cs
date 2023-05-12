using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace DCP.Repository.FormGenerator
{
    public class GeneralHelper : IGeneralHelper
    {
        public GeneralHelper(IHttpContextAccessor httpContextAccessor, IConfiguration configuration)
        {
            this.httpContextAccessor = httpContextAccessor;
            Configuration = configuration;
        }

        public IHttpContextAccessor httpContextAccessor { get; }
        public IConfiguration Configuration { get; }

        public string GetCulture(string LanguageId = "1")
        {

            string strCulture = "";
            if (httpContextAccessor.HttpContext.Session != null && httpContextAccessor.HttpContext.Session.Get("culture") != null)
            {
                LanguageId = httpContextAccessor.HttpContext.Session.Get("culture").ToString();
            }
            if (GeneralHelper.ValidateText(LanguageId, "Number"))
            {
                if (LanguageId == "3")
                {
                    strCulture = "zh-Hans";
                }
                else if (LanguageId == "2")
                {
                    strCulture = "zh-Hant";
                }
                else
                {
                    strCulture = "en-US";
                }
            }
            return strCulture;
        }
        public static Boolean ValidateText(string strText, string strLookFor)
        {
            Boolean blnIsValidText = true;
            if (strLookFor == "Number")
            {
                char[] ChrArr = strText.ToCharArray();
                if (ChrArr.ToList().Where(x => x == '.').Count() <= 1)
                {
                    foreach (char ch in ChrArr)
                    {
                        if (!char.IsDigit(ch) && ch != '.')
                        {
                            blnIsValidText = false;
                            break;
                        }
                    }
                }
                else
                {
                    blnIsValidText = false;
                }
            }
            else if (strLookFor == "Email")
            {
                if (!string.IsNullOrEmpty(strText))
                {
                    Regex regex = new Regex(@"^([\w\.\-]+)@([\w\-]+)((\.(\w){2,3})+)$");
                    Match match = regex.Match(strText.Trim());
                    if (!match.Success)
                    {
                        blnIsValidText = false;
                    }
                }
                else
                {
                    blnIsValidText = false;
                }
            }
            return blnIsValidText;
        }
        public List<Dictionary<string, object>> GetListData(string _cmdText, string _constr)
        {
            List<Dictionary<string, object>> dictList = new List<Dictionary<string, object>>();
            Dictionary<string, object> dict = null;
            SqlConnection _con = new SqlConnection(_constr);
            SqlCommand _cmd = null;
            SqlDataReader _dr = null;
            try
            {
                if (!string.IsNullOrEmpty(_cmdText))
                {
                    _con.Open();
                    _cmd = new SqlCommand(_cmdText, _con);
                    _dr = _cmd.ExecuteReader();

                    while (_dr.Read())
                    {
                        dict = null;
                        dict = new Dictionary<string, object>();
                        for (int intRow = 0; intRow < _dr.FieldCount; intRow++)
                        {
                            dict.Add(_dr.GetName(intRow).ToString(), _dr.GetValue(intRow));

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

        public string GetConStrNew()
        {
            return Configuration.GetConnectionString("DefaultConnection3");

        }
        public string GetConStrNew2()
        {
            return Configuration.GetConnectionString("DefaultConnection");

        }
        public string GetConStr()
        {
            return Configuration.GetConnectionString("DefaultConnection3");

        }

        public static string getStringFromMultiligualText(string LabelText, string GlobalLanguage)
        {
            //int intLangCount = 0;
            string ReturnVal = string.Empty;

            List<string> strArrLabel = null;// LabelText.Split('|').ToList();
            if (LabelText != null)
            {
                if (LabelText.IndexOf('|') >= 0)
                {
                    strArrLabel = LabelText.Split('|').ToList();
                }
                else
                {
                    strArrLabel = LabelText.Split(new string[] { "::" }, StringSplitOptions.None).ToList();
                }
            }
            if (!string.IsNullOrEmpty(GlobalLanguage) && int.Parse(GlobalLanguage) > 0 && !string.IsNullOrEmpty(LabelText))
            {
                if (strArrLabel.Count() >= int.Parse(GlobalLanguage.Trim()) && !string.IsNullOrEmpty(strArrLabel.ElementAt(int.Parse(GlobalLanguage.Trim()) - 1)))
                {
                    ReturnVal = strArrLabel.ElementAt(int.Parse(GlobalLanguage.Trim()) - 1);
                }
                //for (intLangCount = 1; intLangCount <= strArrLabel.Count(); intLangCount++)
                //{
                //    if (int.Parse(GlobalLanguage.Trim()) == intLangCount && !string.IsNullOrEmpty(strArrLabel[intLangCount - 1]))
                //    {
                //        ReturnVal = strArrLabel[intLangCount - 1];
                //        intLangCount = 0;
                //        break;
                //    }
                //}
                //if (intLangCount > 0 && strArrLabel.Count() <= int.Parse(GlobalLanguage.Trim()))
                else
                {
                    for (int i = int.Parse(GlobalLanguage.Trim()) - 1 - strArrLabel.Count(); i >= 0; i--)
                    {
                        strArrLabel.Add("");
                    }
                    ReturnVal = setLangText(strArrLabel, int.Parse(GlobalLanguage.Trim()));
                    //if ((int.Parse(GlobalLanguage.Trim()) - 2) < strArrLabel.Count() && !string.IsNullOrEmpty(strArrLabel[int.Parse(GlobalLanguage.Trim()) - 2]))
                    //{
                    //    ReturnVal = strArrLabel[int.Parse(GlobalLanguage.Trim()) - 2];
                    //}
                    //else
                    //{
                    //    if ((int.Parse(GlobalLanguage.Trim()) - 3) < strArrLabel.Count() && !string.IsNullOrEmpty(strArrLabel[int.Parse(GlobalLanguage.Trim()) - 3]))
                    //    {
                    //        ReturnVal = strArrLabel[int.Parse(GlobalLanguage.Trim()) - 3];
                    //    }
                    //}
                }
            }
            else
            {
                if (strArrLabel != null)
                    ReturnVal = strArrLabel[0];
            }
            return ReturnVal;
        }
        private static string setLangText(List<string> LabelArr, int GlobalLangId)
        {
            int intCounter = 0;
            string returnVal = "";
            //List<string> LabelArr = LabelText.Split('|').ToList();
            intCounter = GlobalLangId - 1;
            if (intCounter >= 0)
            {
                //foreach (string strItem in LabelArr)
                //{
                if (LabelArr.Count() >= intCounter && !string.IsNullOrEmpty(LabelArr.ElementAt(intCounter)))
                {
                    returnVal = LabelArr.ElementAt(intCounter);
                    return returnVal;
                }
                else
                {
                    return setLangText(LabelArr, intCounter);
                }
            }
            //}
            return returnVal;
        }

        public static Dictionary<int, object> Dict_RoleAttr = new Dictionary<int, object> {
                                                                                { 0,"General User" },
                                                                                { 10,"General User and Supervisor" },
                                                                                { 20,"General User and Administrator" },
                                                                                { 12,"Supervisor and Administrator" },
                                                                                { 21,"Supervisor and Administrator" },
                                                                                { 210,"General User, Supervisor and Administrator" },
                                                                                { 3210,"all users" }

                                                                           };
    }
}
