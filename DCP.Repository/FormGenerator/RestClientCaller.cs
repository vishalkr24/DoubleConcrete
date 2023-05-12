using RestSharp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DCP.Repository.FormGenerator
{
    public class RestClientCaller<T> : IRestClientCaller<T> where T : class
    {
        private readonly RestClient _client;
        private readonly string _url = "";//"http://localhost:50892/";

        public RestClientCaller()
        {
            _client = new RestClient(_url);
        }
        public async Task Create(T data, string url)
        {
            var request = new RestRequest(url, Method.Post); ;
            request.AddJsonBody(data);
            await _client.ExecuteAsync(request);
        }


        public async Task<T> Post(T data, string url)
        {
            var request = new RestRequest(url, Method.Post); ;
            request.AddJsonBody(data);
            var response = await _client.ExecuteAsync<T>(request);
            return response.Data;
        }
        public async Task<IEnumerable<T>> PostList(T data, string url)
        {
            var request = new RestRequest(url, Method.Post); ;
            request.AddJsonBody(data);
            var response = await _client.ExecuteAsync<IEnumerable<T>>(request);
            return response.Data;
        }
        public async Task<IEnumerable<object>> PostAny(object data, string url)
        {
            var request = new RestRequest(url, Method.Post); ;
            request.AddJsonBody(data);
            var response = await _client.ExecuteAsync<IEnumerable<T>>(request);
            return response.Data;
        }

        public async Task Delete(int Id, string url)
        {
            var request = new RestRequest(url + Id, Method.Delete);
            await _client.ExecuteAsync(request);
        }

        public async Task<T> GetMemberByID(int Id, string url)
        {
            var request = new RestRequest(url + Id, Method.Get)
            { RequestFormat = DataFormat.Json };

            var response = await _client.ExecuteAsync<T>(request);

            return response.Data;
        }

        public async Task<List<T>> GetMembers(string url)
        {
            var request = new RestRequest(url, Method.Get)
            { RequestFormat = DataFormat.Json };

            var response = await _client.ExecuteAsync<List<T>>(request);
            return response.Data;
        }

        public async Task Update(T data, string url)
        {
            var request = new RestRequest(url, Method.Put);
            request.AddJsonBody(data);
            await _client.ExecuteAsync(request);
        }
    }
}
