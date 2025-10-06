using System.Threading.Tasks;
using Microsoft.Azure.Functions.Worker;
using ABCRetailWebApp.Services;
using Azure.Data.Tables;
using Azure_Functions.Functions;


namespace ABCRetailFunctions
{
    public class OrderQueueFunction
    {
        private readonly TableStorageService _ordersTable;

        public OrderQueueFunction(TableStorageService ordersTable)
        {
            _ordersTable = ordersTable;
        }

        [Function("ProcessOrderQueue")]
        public async Task Run([QueueTrigger("orderprocessingqueue")] string message)
        {
            var order = new OrderEntity
            {
                PartitionKey = "Order",
                RowKey = Guid.NewGuid().ToString(),
                OrderDetails = message,
                Status = "Pending",
                Timestamp = DateTimeOffset.UtcNow
            };

            await _ordersTable.AddEntityAsync(order);
        }
    }
    }
