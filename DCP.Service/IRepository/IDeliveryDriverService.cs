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
        Task<AddUpdateDelete> SaveDeliveryItems(DeliveryItems items, DateTime date);
        Task<AddUpdateDelete> SaveReturnItems(ReturnItems items, DateTime date);
    }
}
