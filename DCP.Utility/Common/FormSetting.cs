using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DCP.Utility.Common
{

    public enum FormSetting
    {
        ContractQuotationForm= 208500,
        ContractForm= 208491,
        ContractTemplatesItemsForm= 208502,
        ItemsTemplateForm= 208501,
        PageAccessibilityMaster = 208522
    }

    public enum FormAction
    {
        Record = 32,
        Save = 1,
        Update = 2,
        ManageForm = 6,
        DeleteForm = 3
    }

    public enum FormRole
    {
        MOODIES_USER = 3,
        COUNSELLOR = 2,
        Admin = 1,
        GuestUser = 4
    }
}
