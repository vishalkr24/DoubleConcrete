using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DCP.Repository.FormGenerator
{
    public interface IGeneralHelper
    {
        string GetCulture(string LanguageId = "1");
        List<Dictionary<string, object>> GetListData(string _cmdText, string _constr);
        string GetConStrNew();
        string GetConStr();
        string GetConStrNew2();
    }
}
