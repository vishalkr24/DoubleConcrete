using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DCP.Repository.FormGenerator
{
    internal class FormData : IFormData
    {
        public Task<int> AddAsync(object entity)
        {
            throw new NotImplementedException();
        }

        public Task<int> AddWithParaAsync(object entity)
        {
            throw new NotImplementedException();
        }

        public Task<int> DeleteAsync(int id)
        {
            throw new NotImplementedException();
        }

        public Task<IReadOnlyList<object>> GetAllAsync()
        {
            throw new NotImplementedException();
        }

        public Task<object> GetByIdAsync(int id)
        {
            throw new NotImplementedException();
        }

        public Task<int> GetDataWithParaMeterAsync(object entity)
        {
            throw new NotImplementedException();
        }

        public Task<int> UpdateAsync(object entity)
        {
            throw new NotImplementedException();
        }
    }
}
