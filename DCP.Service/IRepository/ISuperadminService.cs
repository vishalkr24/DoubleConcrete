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
using DCP.DTO.Superadmin;

namespace DCP.Service.IRepository
{
    public interface ISuperadminService
    {
        Task<AddUpdateDelete> AddMigrationHistory(MigrationHistoryDTO model);
        Task<AddUpdateDelete> UploadAllMasterData(List<DataTable> Sheets, string MigrationHistoryId);
        Task<AddUpdateDelete<List<IDictionary<string, object>>>> GetAllMigrationHistory(GenerateDynamicFormData data);
        Task<AddUpdateDelete> updateContractref(string contractRef, string id);
    }
}
