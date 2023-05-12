using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Sockets;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using FormGeneratorDTOs.DTOs;

namespace DCP.Repository.FormGenerator
{
    public class CommonFunctions
    {
        FormGeneratorBLL.FormBLL _formBLL = new FormGeneratorBLL.FormBLL();
        public static string generateHeaderFilterSearchQuery(string fieldName, string fieldValue, int userid = 0)
        {
            var result = "";
            if (fieldValue != "")
            {
                var count = 0;
                #region comma seperation condition
                if (fieldValue.Contains(","))
                {
                    var spliList = fieldValue.Split(',');
                    foreach (var spVal in spliList)
                    {
                        if (spVal != "")
                        {
                            if (count == 0)
                                result += " ( ";
                            result += "  " + fieldName + " like N'%" + spVal.Trim() + "%' or ";
                            count++;
                        }

                    }
                    if (!fieldValue.Contains("+"))
                        result = result.Substring(0, result.Length - 3);

                    result += " ) ";

                }
                #endregion
                count = 0;
                #region plus condition
                if (fieldValue.Contains("+"))
                {
                    var spliList = fieldValue.Split('+');
                    var concatstring = "";
                    foreach (var spVal in spliList)
                    {
                        if (spVal != "")
                        {
                            if (count == 0)
                                result += " ( ";
                            concatstring = spVal.Trim();
                            result += fieldName + " like N'%" + concatstring.Trim() + "%' and ";
                            count++;
                        }

                    }
                    result = result.Substring(0, result.Length - 4);


                    result += " ) ";

                }
                #endregion
                #region logical condition based filter
                if (fieldValue.Contains("<") || fieldValue.Contains("<=") || fieldValue.Contains(">") || fieldValue.Contains(">="))
                {
                    string x = "";
                    #region lessthen and lessthen equalto based condition
                    if (fieldValue.Contains("<="))
                    {
                        var valueReplaced = fieldValue.Replace("<=", "@");
                        var spliList = valueReplaced.Split('@');
                        if (spliList.Length > 0)
                        {
                            x = spliList[1];
                            if (int.TryParse(x, out int output))
                            {
                                result += fieldName + " <= " + output + " and ";
                            }
                            else
                            {
                                if (x != "")
                                    result += fieldName + " like N'%" + x.Trim() + "%' and ";
                            }
                            if (x != "")
                                result = result.Substring(0, result.Length - 4);
                        }

                    }
                    else if (fieldValue.Contains("<"))
                    {
                        var spliList = fieldValue.Split('<');
                        if (spliList.Length > 0)
                        {
                            x = spliList[1];
                            if (int.TryParse(x, out int output))
                            {
                                result += fieldName + " < " + output + " and ";
                            }
                            else
                            {
                                if (x != "")
                                    result += fieldName + " like N'%" + x.Trim() + "%' and ";
                            }
                            if (x != "")
                                result = result.Substring(0, result.Length - 4);
                        }

                    }
                    else if (fieldValue.Contains(">="))
                    {
                        var valueReplaced = fieldValue.Replace(">=", "@");
                        var spliList = valueReplaced.Split('@');
                        if (spliList.Length > 0)
                        {
                            x = spliList[1];
                            if (int.TryParse(x, out int output))
                            {
                                result += fieldName + " >= " + output + " and ";
                            }
                            else
                            {
                                if (x != "")
                                    result += fieldName + " like N'%" + x.Trim() + "%' and ";
                            }
                            if (x != "")
                                result = result.Substring(0, result.Length - 4);
                        }

                    }
                    else if (fieldValue.Contains(">"))
                    {
                        var spliList = fieldValue.Split('>');
                        if (spliList.Length > 0)
                        {
                            x = spliList[1];
                            if (int.TryParse(x, out int output))
                            {
                                result += fieldName + " > " + output + " and ";
                            }
                            else
                            {
                                if (x != "")
                                    result += fieldName + " like N'%" + x.Trim() + "%' and ";
                            }
                            if (x != "")
                                result = result.Substring(0, result.Length - 4);
                        }

                    }


                    #endregion
                }
                #endregion
                #region simple like filter query
                if (!fieldValue.Contains(",") && !fieldValue.Contains("+") && !(fieldValue.Contains("<") || fieldValue.Contains("<=") || fieldValue.Contains(">") || fieldValue.Contains(">=")))
                {
                    if (fieldName == "status")
                    {

                        if (int.TryParse(fieldValue, out int output))
                        {
                            result += "  " + fieldName + " = " + output + "  ";
                        }

                    }
                    else if (fieldName == "groupTag")
                    {

                        result += "(select distinct ug.[groupTag] from [dbo].[user_group]" +
                                " as ug where ug.userID = " + userid + " and ug.groupID = g.groupID ) like N'%" + fieldValue.Trim() + "%' ";
                    }
                    else if (fieldName == "masterGroupName")
                    {
                        result += "(select distinct top(1) [groupName] from[dbo].[groups] where[groupID]=g.masterGroupID) like N'%" + fieldValue.Trim() + "%' ";
                    }
                    else if (!HasSpecialChars(fieldValue))
                    {
                        result += fieldName + " like N'%" + fieldValue.Trim() + "%' ";
                    }
                    else
                    {
                        result += fieldName + " like N'%" + fieldValue.Trim() + "%' ";
                    }
                }
                #endregion


            }
            return result;
        }
        public static bool HasSpecialChars(string yourString)
        {
            return yourString.Any(ch => !Char.IsLetterOrDigit(ch) && !Char.IsWhiteSpace(ch));
        }
        public static string GetLocalIPAddress()
        {
            var host = Dns.GetHostEntry(Dns.GetHostName());
            foreach (var ip in host.AddressList)
            {
                if (ip.AddressFamily == AddressFamily.InterNetwork)
                {
                    return ip.ToString();
                }
            }
            throw new Exception("No network adapters with an IPv4 address in the system!");
        }
        public static void CleanTemporaryFolders()
        {
            String tempFolder = Environment.ExpandEnvironmentVariables("%TEMP%");
            //String recent = Environment.ExpandEnvironmentVariables("%USERPROFILE%") + "\\Recent";
            // String prefetch = Environment.ExpandEnvironmentVariables("%SYSTEMROOT%") + "\\Prefetch";
            EmptyFolderContents(tempFolder);
            // EmptyFolderContents(recent);
            //EmptyFolderContents(prefetch);
        }
        private static void EmptyFolderContents(string folderName)
        {

            // Delete all files in a directory    
            //string[] files = Directory.GetFiles(folderName);
            //foreach (string file in files)
            //{
            //    File.Delete(file);
            //    Console.WriteLine($"{file} is deleted.");
            //}

            //foreach (var folder in Directory.GetDirectories(folderName))
            //{
            //    try
            //    {
            //        Directory.Delete(folder, true);
            //    }
            //    catch (Exception excep)
            //    {
            //        System.Diagnostics.Debug.WriteLine(excep);
            //    }
            //}
            foreach (var file in Directory.GetFiles(folderName))
            {
                try
                {
                    File.Delete(file);
                }
                catch (Exception excep)
                {
                    System.Diagnostics.Debug.WriteLine(excep);
                }
            }
        }


        public static bool checkOverlaping(Form_DataTable data, IEnumerable<calenderOverlap> recordsData)
        {
            try
            {
                bool isAllow = true;
                bool eventOverlap = data.eventOverlap;
                bool activityOverlap = data.activitiesOverlap;
                if (recordsData != null)
                {
                    foreach (calenderOverlap tblObj in recordsData)
                    {
                        var _startDate = Convert.ToDateTime(tblObj.start);
                        var _endDate = Convert.ToDateTime(tblObj.end);

                        if (eventOverlap == false && activityOverlap == false)
                        {
                            // if start or end date of dropped event lies between start and end date of any existing event... then dont allow to drop event 
                            if (((Convert.ToDateTime(data.startDate) > _startDate && (Convert.ToDateTime(data.startDate) < _endDate)) || (Convert.ToDateTime(data.endDate) > _startDate && (Convert.ToDateTime(data.endDate) < _endDate))) || ((Convert.ToDateTime(data.startDate) == _startDate && (Convert.ToDateTime(data.endDate) == _endDate))))
                            {

                                if (data.isResourceSelectable)
                                {// for selectable event
                                    if (data.resourceId.ToString() == tblObj.resources.ToString())
                                    {
                                        isAllow = false;
                                        break;
                                    }
                                }
                                else if (data.isResizedEvent == 1)
                                {
                                    isAllow = false;
                                    break;
                                }
                                else if (data.isResourceExternalDrop)// for external  drop event . 
                                {
                                    if ((data.ActivityId.ToString() == tblObj.activities.ToString()))
                                    {
                                        isAllow = false;
                                        break;
                                    }
                                    else if ((data.ActivityId.ToString() != tblObj.activities.ToString()) && (data.resourceId.ToString() == tblObj.resources.ToString()))
                                    {
                                        isAllow = false;
                                        break;
                                    }
                                }


                            }
                        }
                        else if (eventOverlap == true && activityOverlap == false)
                        {
                        }
                        else if (eventOverlap == false && activityOverlap == true)
                        {
                        }
                        else if (eventOverlap == true && activityOverlap == true)
                        {

                        }


                    }

                }

                return isAllow;
            }
            catch
            {
                return false;
            }

        }

        public static int calculateReferrenceData(string signCal, int oldVal, int newVal, int previousVal)
        {
            var result = 0;
            switch (signCal)
            {
                case "-":
                    if (previousVal > newVal)
                        result = oldVal + (previousVal - newVal);
                    else if (previousVal < newVal)
                        result = oldVal + (previousVal - newVal);
                    else
                        result = oldVal - newVal;
                    break;
                case "+":
                    if (previousVal > newVal)
                        result = oldVal - (previousVal - newVal);
                    else if (previousVal < newVal)
                        result = oldVal - (previousVal - newVal);
                    else
                        result = oldVal + newVal;
                    result = oldVal + newVal;
                    break;
                case "*":
                    result = oldVal * newVal;
                    break;
                case "/":
                    result = oldVal / newVal;
                    break;
                default:
                    result = 0;
                    break;
            }
            return result;
        }
    }
}
