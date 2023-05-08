using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DCP.Repository.FormGenerator
{
    public interface IFormData
    {
        Task<object> GetByIdAsync(int id);
        Task<IReadOnlyList<object>> GetAllAsync();
        Task<int> AddAsync(object entity);
        Task<int> UpdateAsync(object entity);
        Task<int> DeleteAsync(int id);
        Task<int> GetDataWithParaMeterAsync(object entity);
    }
}
