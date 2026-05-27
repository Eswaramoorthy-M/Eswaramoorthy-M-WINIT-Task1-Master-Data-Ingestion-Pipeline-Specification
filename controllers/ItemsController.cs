using ApiRequestHandler.IMemory;
using ApiRequestHandler.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace ApiRequestHandler.controllers
{
    [Route("api/v1/[controller]")]
    [ApiController]
    public class ItemsController : ControllerBase
    {
        private readonly InMemoryStore _sttore;
        public ItemsController(InMemoryStore store)
        {
            _sttore = store;
        }
        [HttpPost("ingest")]
        public async Task<IActionResult> Ingest([FromBody] ItemDto dto)
        {
            var errors = new List<object>();
            var referenceId = Guid.NewGuid();
            // Model validation (presence, format, datatype)
            if (!ModelState.IsValid)
            {
                foreach (var state in ModelState)
                {
                    foreach (var error in state.Value.Errors)
                    {
                        errors.Add(new
                        {
                            field = state.Key,
                            message = error.ErrorMessage
                        });
                    }
                }
                var customerLogData1 = new CustomerLogDto
                {
                    ReferenceId = referenceId,
                    ReceivedTime = DateTime.Now,
                    RawData = JsonConvert.SerializeObject(dto),
                    ProcessingStatus = " ",
                    ApiStatus = "Failure",
                    Domain = "Item",
                    ValidationFailures = "Validation errors occurred.",
                };
                _sttore.customerLogs.Add(customerLogData1);
                return BadRequest(new
                {
                    status = "Failure",
                    message = "Validation errors occurred.",
                    validationErrors = errors
                });
            }

          
            // Generate referenceId

            var customerLogData = new CustomerLogDto
            {
                ReferenceId = referenceId,
                ReceivedTime = DateTime.Now,
                RawData = JsonConvert.SerializeObject(dto),
                ProcessingStatus = "Processing",
                ApiStatus = "Success",
                Domain = "Item"
            };
            _sttore.customerLogs.Add(customerLogData);
            // Simulate queuing for processing
            await Task.CompletedTask;

            return Accepted(new
            {
                status = "Success",
                message = "Customer data received and queued for processing.",
                referenceId = referenceId
            });
        }

    }
}
