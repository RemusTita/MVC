using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MVCAppLibrary.Models
{
    public class PersonModel
    {
        public int Id { get; set; }
        [Required]
        [Display(Name ="First Name:")]
        public string? FirstName { get; set; }

        [Required]
        [Display(Name = "Last Name:")]
        public string? LastName { get; set; }

        [Display(Name ="Active User:")]
        public bool IsActive { get; set; }

        public List<AddressModel>? Address { get; set; }
    }

}
