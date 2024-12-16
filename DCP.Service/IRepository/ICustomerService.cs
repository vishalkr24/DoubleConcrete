using FormGeneratorDTOs.DTOs;
using DCP.DTO.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DCP.DTO.Contract;

namespace DCP.Service.IRepository
{
    public interface ICustomerService
    {
        
        Task<AddUpdateDelete> GetCustomerNotification(int Id);
        Task<AddUpdateDelete> GetTicketDetails(int Id);
        Task<AddUpdateDelete> ClaimTicket(int Id);

        Task<AddUpdateDelete<List<IDictionary<string, object>>>> GetCustomerTicketMaster(GenerateDynamicFormData data, int UserId);

        Task<AddUpdateDelete> ClaimTicketParttime(int Id);

        Task<IDictionary<string, object>> GetEndorseFormDetails(int id);

         Task<AddUpdateDelete> OperationStrat(int Id);
        Task<AddUpdateDelete> OperationFnish(int Id);
    }
}
