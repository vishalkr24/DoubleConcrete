using DCP.Repository.Customers.Command;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DCP.Repository
{
    public interface IUnitOfWorkDapper
    {
        ICustomersCommand CustomersCommand { get; }
        bool Commit();
    }
}
