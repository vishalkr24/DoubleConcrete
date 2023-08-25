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
    public interface ISalespersonService
    {
        
        Task<AddUpdateDelete> GetSelasPersonNotification();

        Task<AddUpdateDelete> GetAllContractsList();

        Task<AddUpdateDelete<List<IDictionary<string, object>>>> GetTicketDetails(GenerateDynamicFormData data);


    }
}
