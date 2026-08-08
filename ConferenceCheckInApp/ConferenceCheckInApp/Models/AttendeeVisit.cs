using System.ComponentModel.DataAnnotations;

namespace ConferenceCheckInApp.Models
{
    public class AttendeeVisit
    {
        public int Id { get; set; }

        [Required, StringLength(20)]
        [Display(Name = "Ticket Number")]
        public string TicketNumber { get; set; } = string.Empty;

        [Required, StringLength(50)]
        [Display(Name = "First Name")]
        public string FirstName { get; set; } = string.Empty;

        [Required, StringLength(50)]
        [Display(Name = "Last Name")]
        public string LastName { get; set; } = string.Empty;

        [Required, StringLength(100)]
        [Display(Name = "Company / School")]
        public string Organization { get; set; } = string.Empty;

        [Required, Phone]
        [Display(Name = "Contact Number")]
        public string ContactNumber { get; set; } = string.Empty;

        [Required, EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required, StringLength(100)]
        [Display(Name = "Event Name")]
        public string EventName { get; set; } = string.Empty;

        [DataType(DataType.DateTime)]
        [Display(Name = "Check-In Time")]
        public DateTime CheckInTime { get; set; } = DateTime.Now;

        [DataType(DataType.DateTime)]
        [Display(Name = "Check-Out Time")]
        public DateTime? CheckOutTime { get; set; }

        public string Status { get; set; } = "Present";

        [StringLength(500)]
        public string? Notes { get; set; }
    }
}