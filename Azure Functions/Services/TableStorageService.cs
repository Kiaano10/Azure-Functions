using Azure;
using Azure.Data.Tables;

namespace ABCRetailWebApp.Services
{
    public class TableStorageService
    {
        private readonly TableClient _tableClient;


        public TableStorageService(string connectionString, string tableName)
        {
            var serviceClient = new TableServiceClient(connectionString);
            _tableClient = serviceClient.GetTableClient(tableName);
            _tableClient.CreateIfNotExists();
        }

        public async Task AddEntityAsync<T>(T entity) where T : class, ITableEntity, new()
        {
            await _tableClient.AddEntityAsync(entity);
        }

        public List<T> GetAllEntities<T>() where T : class, ITableEntity, new()
        {
            return _tableClient.Query<T>().ToList();
        }
    }

}
