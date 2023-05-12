using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DCP.Repository.FormGenerator
{
    public interface IRestClientCaller<T> where T : class
    {
        Task Create(T data, string url);
        Task<List<T>> GetMembers(string url);
        Task Update(T data, string url);
        Task Delete(int Id, string url);
        Task<T> GetMemberByID(int Id, string url);
        Task<T> Post(T data, string url);
        Task<IEnumerable<T>> PostList(T data, string url);
        Task<IEnumerable<object>> PostAny(object data, string url);
    }
}
