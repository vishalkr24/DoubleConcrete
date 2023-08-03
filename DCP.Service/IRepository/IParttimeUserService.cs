using FormGeneratorDTOs.DTOs;
using DCP.DTO.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DCP.DTO.Contract;
using DCP.DTO.PartTime;

namespace DCP.Service.IRepository
{
    public interface IParttimeUserService
    {
        
        Task<AddUpdateDelete> GetOperatorNotification();
        Task<AddUpdateDelete> GetTicketDetails(int Id);
        Task<AddUpdateDelete> ClaimTicket(int Id);

        Task<AddUpdateDelete> ClaimTicketParttime(int Id);

        Task<IDictionary<string, object>> GetEndorseFormDetails(int id);


        Task<AddUpdateDelete> OperationStrat(int TicketId, int userId);


        Task<AddUpdateDelete> OperationFnish(int Id, int userId);

        Task<AddUpdateDelete> GetParttimedetailsbyTicketId(int Id, int userId);

        Task<AddUpdateDelete> SavePartTimeData(ParttimeData data, int userId);


        
    }
}
