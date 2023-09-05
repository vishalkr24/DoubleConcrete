using FormGeneratorDTOs.DTOs;
using DCP.DTO.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DCP.DTO.Contract;
using DCP.DTO.Operator;

namespace DCP.Service.IRepository
{
    public interface IOperatorService
    {
        Task<AddUpdateDelete> SaveOperatorData(OperatorData data, int userId);
        Task<IDictionary<string, object>> GetTicketOtherFormDetails(int id);
        Task<AddUpdateDelete> GetOperatorNotification(int userId);
        Task<AddUpdateDelete> GetTicketDetails(int Id);
        Task<AddUpdateDelete> ClaimTicket(int Id);

        Task<AddUpdateDelete> ClaimTicketParttime(int Id);

        Task<IDictionary<string, object>> GetEndorseFormDetails(int id);

         Task<AddUpdateDelete> OperationStrat(int Id);
        Task<AddUpdateDelete> OperationFnish(int Id);

        Task<AddUpdateDelete> SaveClienEndorse(OperatorEndorse data);

         Task<AddUpdateDelete> GetUserDetails(int userId);
    }
}
