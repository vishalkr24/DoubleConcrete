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
    public interface ITrailerDriverService
    {

        Task<AddUpdateDelete> GetNotification(int UserId);
        Task<AddUpdateDelete> GetTicketDetails(int Id);
        Task<AddUpdateDelete> GetUserDetails(int userId);
        
    }
}
