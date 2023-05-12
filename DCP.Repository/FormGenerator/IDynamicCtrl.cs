using FormGeneratorDTOs.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DCP.Repository.FormGenerator
{
    public  interface IDynamicCtrl
    {
        System.Threading.Tasks.Task<string> GetFormFields(FormTable formDataMain, FormTable formDataParam, int intUserLanguageId = 0, int intUriType = 0, IEnumerable<FormTable> refData = null, Users userData = null, int userRole = 0);
        Dictionary<int, object> GetDict_TabulatorCtrl();
    }
}
