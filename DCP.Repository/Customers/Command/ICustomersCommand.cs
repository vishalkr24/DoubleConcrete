using DCP.ViewModel.Customers.Request;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DCP.Repository.Customers.Command
{
    public interface ICustomersCommand
    {
        void Add(CustomersRequest customersViewModel, long userId);
    }
}
