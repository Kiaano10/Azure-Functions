using Azure.Storage.Queues;
using Azure.Storage.Queues.Models;

namespace ABCRetailWebApp.Services
{
    public class QueueStorageService
    {
        private readonly QueueClient _queueClient;

        public QueueStorageService(string connectionString, string queueName)
        {
            _queueClient = new QueueClient(connectionString, queueName);
            _queueClient.CreateIfNotExists();
        }

        // Send message
        public async Task SendMessageAsync(string message)
        {
            await _queueClient.SendMessageAsync(message);
        }

        // Receive and delete messages
        public async Task<List<string>> ReceiveMessagesAsync(int maxMessages = 10)
        {
            var messages = await _queueClient.ReceiveMessagesAsync(maxMessages);
            var messageList = messages.Value.Select(m => m.MessageText).ToList();

            foreach (var msg in messages.Value)
                await _queueClient.DeleteMessageAsync(msg.MessageId, msg.PopReceipt);

            return messageList;
        }

    }
}
