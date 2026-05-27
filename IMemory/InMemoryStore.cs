using ApiRequestHandler.Models;

namespace ApiRequestHandler.IMemory
{
    public class InMemoryStore
    {
        public List<CustomerLogDto> customerLogs { get; set; } = new();
    }
}
