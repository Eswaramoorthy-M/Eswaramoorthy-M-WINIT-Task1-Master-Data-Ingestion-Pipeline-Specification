using System.ComponentModel.DataAnnotations;

namespace ApiRequestHandler.Models
{
    public class CustomerDto
    {
        [Required]
        [StringLength(100, MinimumLength = 1)]
        public string CustomerCode { get; set; }

        [Required]
        [StringLength(200, MinimumLength = 1)]
        public string CustomerName { get; set; }

        [Required]
        [StringLength(15, MinimumLength = 1)]
        public string ContactNo { get; set; }

        [Required]
        [EmailAddress]
        public string Email { get; set; }

        [Required]
        [StringLength(50, MinimumLength = 1)]
        public string CityCode { get; set; }

        [Required]
        [StringLength(100, MinimumLength = 1)]
        public string CityName { get; set; }

        [Required]
        [StringLength(50, MinimumLength = 1)]
        public string RegionCode { get; set; }

        [Required]
        [StringLength(100, MinimumLength = 1)]
        public string RegionName { get; set; }

        [Required]
        [StringLength(50, MinimumLength = 1)]
        public string CustomerType { get; set; }

        [Required]
        public bool IsActive { get; set; }

        [Required]
        public bool IsBlocked { get; set; }

        [Required]
        [Range(0, double.MaxValue)]
        public decimal CreditLimit { get; set; }

        [Required]
        [Range(0, int.MaxValue)]
        public int CreditDays { get; set; }

        /// <summary>
        /// Validates business rules:
        /// If CustomerType != "CASH", then CreditLimit > 0 and CreditDays > 0.
        /// </summary>
        public bool ValidateCreditLogic()
        {
            if (!string.Equals(CustomerType, "CASH", StringComparison.OrdinalIgnoreCase))
            {
                return CreditLimit > 0 && CreditDays > 0;
            }
            return true;
        }
    }
   

public class ItemDto
    {
        [Required]
        [StringLength(50, MinimumLength = 1)]
        public string ItemCode { get; set; }

        [Required]
        [StringLength(200, MinimumLength = 1)]
        public string ItemName { get; set; }

        [Required]
        [StringLength(50, MinimumLength = 1)]
        public string SalesOrgCode { get; set; }

        [Required]
        [StringLength(20, MinimumLength = 1)]
        public string BaseUOM { get; set; }

        [Required]
        [StringLength(50, MinimumLength = 1)]
        public string BrandCode { get; set; }

        [Required]
        [StringLength(100, MinimumLength = 1)]
        public string BrandName { get; set; }

        [Required]
        [StringLength(50, MinimumLength = 1)]
        public string CategoryCode { get; set; }

        [Required]
        [StringLength(100, MinimumLength = 1)]
        public string CategoryName { get; set; }

        [Required]
        public bool IsBatchEnabled { get; set; }

        /// <summary>
        /// Must be "0" or "1"
        /// </summary>
        [Required]
        [RegularExpression("^(0|1)$", ErrorMessage = "isActive must be either '0' or '1'.")]
        public string IsActive { get; set; }

        [Required]
        [MinLength(1, ErrorMessage = "uomList must contain at least one entry.")]
        public List<UomEntry> UomList { get; set; }
    }

    public class UomEntry
    {
        [Required]
        [StringLength(20, MinimumLength = 1)]
        public string Uom { get; set; }

        [Required]
        [Range(0.0001, double.MaxValue, ErrorMessage = "conversionFactor must be greater than 0.")]
        public decimal ConversionFactor { get; set; }
    }
    public class CustomerLogDto
    {
        public Guid ReferenceId { get; set; }
        public string Domain { get; set; }
        public DateTime ReceivedTime { get; set; }
        public string ApiStatus { get; set; }
        public string ValidationFailures { get; set; }
        public string ProcessingStatus { get; set; }
        public object RawData { get; set; }
    }
}
