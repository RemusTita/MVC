using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MVCAppLibrary.Models
{
    public class AddressModel
    {
        public int Id { get; set; }
        [Required]
        [Display(Name = "Street Name:")]
        public string? StreetName { get; set; }

        [Required]
        [Display(Name = "City:")]
        public string? City { get; set; }

        [Required]
        [Display(Name = "Postal Code:")]
        [StringLength(10, MinimumLength = 4)]
        public string? PostalCode { get; set; }

        [Required]
        [Display(Name = "Country:")]
        public string? Country { get; set; } 
    }
}
