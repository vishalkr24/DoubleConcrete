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
        PageAccessibilityMaster = 208522,
        OrderPipeDetailsForm= 208507,
        OrderDetailsForm= 208506,
        Operator= 208508,
        CreateBy = 30314,
        ContactPersonMasterForm = 208525,
        ClientMasterForm = 208493,
        DispatchLogMasterForm = 208541,
        SiteContactPersonForm= 208535,
        InvoiceMaster = 208543,
        ClaimForm  = 208517,
        InvoicePDFMaster = 208544,
        InvoicePDFItemMaster = 208545,
        MachineMaster = 208494,
        ItemTypeMaster = 208521,
        ItemMaster = 208520,
        USER_TOKEN = 208550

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
        Admin=1,
        Sales_person=2,
        Customer=3,
        Operator = 4,
        Part_time = 5,
        Delivery_driver = 6,
        Trailer_driver = 7,
        Gas_station = 8,
        Maintenance_shop = 9
    }
}
