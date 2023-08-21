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
    public interface IOperatorService
    {
        Task<IDictionary<string, object>> GetTicketOtherFormDetails(int id);
        Task<AddUpdateDelete> GetOperatorNotification();
        Task<AddUpdateDelete> GetTicketDetails(int Id);
        Task<AddUpdateDelete> ClaimTicket(int Id);

        Task<AddUpdateDelete> ClaimTicketParttime(int Id);

        Task<IDictionary<string, object>> GetEndorseFormDetails(int id);

         Task<AddUpdateDelete> OperationStrat(int Id);
        Task<AddUpdateDelete> OperationFnish(int Id);
    }
}
