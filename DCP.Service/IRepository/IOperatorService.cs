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
        Task<AddUpdateDelete> GetSingleClientEndorseDetails(string Id, bool IsDeliveryReturn = false);
        Task<AddUpdateDelete> GetOperatorNotification(int userId);
        Task<AddUpdateDelete> GetTicketDetails(int Id);
        Task<AddUpdateDelete> ClaimTicket(int Id);

        Task<AddUpdateDelete> ClaimTicketParttime(int Id);

        Task<IDictionary<string, object>> GetEndorseFormDetails(int id);

        Task<AddUpdateDelete> GetClaimFormData(string TicketId);

        Task<AddUpdateDelete<List<IDictionary<string, object>>>> GetOperatorWorkHistory(GenerateDynamicFormData data);

        Task<AddUpdateDelete<List<IDictionary<string, object>>>> GetOperatorTicketMaster(GenerateDynamicFormData data);
        Task<AddUpdateDelete<List<IDictionary<string, object>>>> GetOperatorTicketMaster();

        Task<AddUpdateDelete> OperationStrat(int Id);
        Task<AddUpdateDelete> OperationFnish(int Id);

        Task<AddUpdateDelete> SaveClienEndorse(OperatorEndorseViewModel data);
        Task<AddUpdateDelete> SaveClaimForm(List<OperatorClaimForm> model);

        Task<AddUpdateDelete> GetUserDetails(int userId);
    }
}
