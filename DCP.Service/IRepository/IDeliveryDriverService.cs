using FormGeneratorDTOs.DTOs;
using DCP.DTO.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DCP.DTO.Contract;
using DCP.DTO.DeliveryDriver;

namespace DCP.Service.IRepository
{
    public interface IDeliveryDriverService
    {
        
        Task<AddUpdateDelete> GetOperatorNotification();
        Task<AddUpdateDelete> GetTicketDetails(int Id);

        Task<AddUpdateDelete> GetdeliveryItems(int Id);
        Task<AddUpdateDelete> GetReturnItems(int Id);
        Task<AddUpdateDelete> SaveDeliveryItems(OperatorItems items, DateTime date);
        Task<AddUpdateDelete> UpdateDeliveryItems(OperatorItemsUpdate items);
        Task<AddUpdateDelete> ClientEndorseAllDelivery(string TicketId);
        Task<AddUpdateDelete> ClientEndorseAllReturn(string TicketId);
        Task<AddUpdateDelete> UpdateReturnItems(ReturnItemsUpdate items); 
        Task<AddUpdateDelete> SaveReturnItems(ReturnItems items, DateTime date);

        Task<AddUpdateDelete> GetdeliveryItemsByLogId(int LogId, int TicketId);
        Task<AddUpdateDelete> GetReturnedItemsByLogId(int LogId, int TicketId);

        Task<AddUpdateDelete> GetClientEndorseListForDelivery(int Id);

        Task<AddUpdateDelete> GetClientEndorseListForReturn(int Id);

        Task<AddUpdateDelete> GetClientEndorseDetails(int Id);
        Task<IDictionary<string, object>> GetEndorseFormDetails(int Id);

        Task<AddUpdateDelete> SaveClienEndorse(DeliveryReturnEndorse data);


        Task<AddUpdateDelete> GetPipeDeliveryClientEndorseLog(int Id);
        Task<AddUpdateDelete> GetPipeReturnClientEndorseLog(int Id);

        Task<AddUpdateDelete> GetUserDetails(int userId);



    }
}
