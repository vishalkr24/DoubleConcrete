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
    public interface IRepairShoprService
    {

        Task<AddUpdateDelete<List<IDictionary<string, object>>>> GetNotification(GenerateDynamicFormData data);
        Task<AddUpdateDelete> GetUserDetails(int userId);
        Task<AddUpdateDelete> GetTicketDetails(int Id);
       

       

         
    }
}
