using System.ComponentModel.DataAnnotations;

namespace Lab3_WorkshopRSVP.Models
{
    public class Rsvp
    {
        public int Id { get; set; }

        [Required]
        public string FullName { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        public string EmailAddress { get; set; } = string.Empty;

        [Required]
        public string PhoneNumber { get; set; } = string.Empty;

        [Required]
        public string WorkshopTitle { get; set; } = string.Empty;

        public bool NeedsAccommodation { get; set; }
    }
}
