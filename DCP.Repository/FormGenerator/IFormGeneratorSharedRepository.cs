using FormGeneratorDTOs.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DCP.Repository.FormGenerator
{
    public interface IFormGeneratorSharedRepository
    {
        Task<List<IDictionary<string, object>>> GenerateDynamicFormDataGetDetailsResp(string connectionString, GenerateDynamicFormData data, string connectionString2);
        //string GetTableName(int formId);
    }
}
