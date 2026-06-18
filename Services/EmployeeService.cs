using Elastic.Clients.Elasticsearch;
using ElasticSearch.Models;

namespace ElasticSearch.Services
{
    public class EmployeeService
    {
        private readonly ElasticsearchClient _client;

        private const string IndexName = "employees";

        public EmployeeService(ElasticsearchClient client)
        {
            _client = client;
        }
        public async Task CreateEmployee(Employee employee)
        {
            await _client.IndexAsync(
                employee,
                idx => idx
                    .Index(IndexName)
                    .Id(employee.EmployeeId));
        }
        public async Task<Employee?> GetEmployee(int id)
        {
            var response =
                await _client.GetAsync<Employee>(
                    id,
                    x => x.Index(IndexName));

            return response.Source;
        }
        public async Task UpdateEmployee(Employee employee)
        {
            await _client.IndexAsync(
                employee,
                x => x
                    .Index(IndexName)
                    .Id(employee.EmployeeId));
        }

        public async Task DeleteEmployee(int id)
        {
            await _client.DeleteAsync<Employee>(
                id,
                x => x.Index(IndexName));
        }

        public async Task<List<Employee>> GetEmployees()
        {
            var response =
                await _client.SearchAsync<Employee>(
                    x => x
                        .Index(IndexName)
                        .Size(1000));

            return response.Documents.ToList();
        }
        public async Task<List<Employee>> SearchByNameAsync(string name)
        {
            var response = await _client.SearchAsync<Employee>(s => s
                .Index(IndexName)
                .Query(q => q
                    .Match(m => m
                        .Field(f => f.EmployeeName)
                        .Query(name)
                    )
                )
            );

            return response.Documents.ToList();
        }
    }
}
