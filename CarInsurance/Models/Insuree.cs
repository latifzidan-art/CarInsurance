using System;
using System.ComponentModel.DataAnnotations;

namespace CarInsurance.Models
{
    // One row of the Insurees table. Each object is a single person who has
    // filled in the quote form on the site.
    public class Insuree
    {
        // Primary key. Entity Framework picks this up from the name "Id" and
        // sets it to fill itself in, so nothing in my code ever assigns it.
        public int Id { get; set; }

        [Required]
        [Display(Name = "First Name")]
        public string FirstName { get; set; }

        [Required]
        [Display(Name = "Last Name")]
        public string LastName { get; set; }

        [Required]
        [EmailAddress]
        [Display(Name = "Email Address")]
        public string EmailAddress { get; set; }

        // The age brackets in the quote rules are worked out from this
        [Required]
        [DataType(DataType.Date)]
        [Display(Name = "Date of Birth")]
        public DateTime DateOfBirth { get; set; }

        [Required]
        [Display(Name = "Car Year")]
        public int CarYear { get; set; }

        [Required]
        [Display(Name = "Car Make")]
        public string CarMake { get; set; }

        [Required]
        [Display(Name = "Car Model")]
        public string CarModel { get; set; }

        // Has the person ever had a DUI. A checkbox on the form.
        [Display(Name = "DUI")]
        public bool DUI { get; set; }

        [Display(Name = "Speeding Tickets")]
        public int SpeedingTickets { get; set; }

        // True means full coverage, false means liability only
        [Display(Name = "Full Coverage")]
        public bool CoverageType { get; set; }

        // Worked out by the controller, never typed in by the user, which is
        // why this field is taken off the Create form
        [Display(Name = "Monthly Quote")]
        public decimal Quote { get; set; }
    }
}
