using FormGeneratorDTOs.DTOs;
using DCP.DTO.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DCP.DTO.Contract;
using DCP.DTO.Calendar;
using System.Data;

namespace DCP.Service.IRepository
{
    public interface ISuperadminService
    {
        Task<IDictionary<string, object>> UploadAllMasterData(List<DataTable> Sheets);
        Task<AddUpdateDelete> updateContractref(string contractRef, string id);
    }
}
