using ApiRequestHandler.IMemory;
using ApiRequestHandler.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace ApiRequestHandler.controllers
{
    [ApiController]
    [Route("api/v1/customers")]
    // [Authorize(AuthenticationSchemes = "Bearer")]
    [Authorize]
    public class CustomersController : ControllerBase
    {
        private readonly InMemoryStore _sttore;
        public CustomersController(InMemoryStore store)
        {
            _sttore = store;
        }

        [HttpPost("ingest")]
        public async Task<IActionResult> Ingest([FromBody] CustomerDto dto)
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
                    Domain = "Customer",
                    ValidationFailures= "Validation errors occurred.",
                };
                _sttore.customerLogs.Add(customerLogData1);
                return BadRequest(new
                {
                    status = "Failure",
                    message = "Validation errors occurred.",
                    validationErrors = errors
                });
            }

            // Business Rule: If customerType != "CASH", then creditLimit > 0 and creditDays > 0
            if (!string.Equals(dto.CustomerType, "CASH", StringComparison.OrdinalIgnoreCase))
            {
                if (dto.CreditLimit <= 0 || dto.CreditDays <= 0)
                {
                    errors.Add(new
                    {
                        field = "CreditLogic",
                        message = "For non-CASH customers, creditLimit and creditDays must be greater than 0."
                    });
                    var customerLogData2 = new CustomerLogDto
                    {
                        ReferenceId = referenceId,
                        ReceivedTime = DateTime.Now,
                        RawData = JsonConvert.SerializeObject(dto),
                        ProcessingStatus = " ",
                        ApiStatus = "Failure",
                        Domain = "Customer",
                        ValidationFailures = "Business rule validation failed.",
                    };
                    _sttore.customerLogs.Add(customerLogData2);
                    return BadRequest(new
                    {
                        status = "Failure",
                        message = "Business rule validation failed.",
                        validationErrors = errors
                    });
                }
            }

            // Generate referenceId
       
            var customerLogData = new CustomerLogDto
            {
                ReferenceId = referenceId,
                ReceivedTime = DateTime.Now,
                RawData = JsonConvert.SerializeObject(dto),
                ProcessingStatus="Processing",
                ApiStatus= "Success",
                Domain="Customer"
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
