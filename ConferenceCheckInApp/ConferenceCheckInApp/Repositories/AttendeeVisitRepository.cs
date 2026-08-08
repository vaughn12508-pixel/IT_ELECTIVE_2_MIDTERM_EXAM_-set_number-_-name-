using ConferenceCheckInApp.Models;

namespace ConferenceCheckInApp.Repositories
{
    public class AttendeeVisitRepository : IAttendeeVisitRepository
    {
        private static readonly List<AttendeeVisit> _attendees = new()
        {
            new AttendeeVisit
            {
                Id = 1,
                TicketNumber = "TCK-1001",
                FirstName = "Maria",
                LastName = "Santos",
                Organization = "Lyceum University",
                ContactNumber = "09171234567",
                Email = "msantos@lyceum.edu",
                EventName = "IT Elective Summit 2026",
                CheckInTime = DateTime.Now.AddHours(-2),
                Status = "Present",
                Notes = "VIP Speaker"
            }
        };

        public IEnumerable<AttendeeVisit> GetAll() => _attendees;

        public AttendeeVisit? GetById(int id) => _attendees.FirstOrDefault(a => a.Id == id);

        public IEnumerable<AttendeeVisit> Search(string query)
        {
            if (string.IsNullOrWhiteSpace(query)) return GetAll();

            query = query.ToLower();
            return _attendees.Where(a =>
                a.TicketNumber.ToLower().Contains(query) ||
                a.FirstName.ToLower().Contains(query) ||
                a.LastName.ToLower().Contains(query) ||
                a.Organization.ToLower().Contains(query) ||
                a.EventName.ToLower().Contains(query)
            );
        }

        public void Add(AttendeeVisit attendee)
        {
            attendee.Id = _attendees.Any() ? _attendees.Max(a => a.Id) + 1 : 1;
            attendee.CheckInTime = DateTime.Now;
            attendee.Status = "Present";
            _attendees.Add(attendee);
        }

        public void Update(AttendeeVisit attendee)
        {
            var existing = GetById(attendee.Id);
            if (existing != null)
            {
                existing.TicketNumber = attendee.TicketNumber;
                existing.FirstName = attendee.FirstName;
                existing.LastName = attendee.LastName;
                existing.Organization = attendee.Organization;
                existing.ContactNumber = attendee.ContactNumber;
                existing.Email = attendee.Email;
                existing.EventName = attendee.EventName;
                existing.Notes = attendee.Notes;
            }
        }

        public void CheckOut(int id)
        {
            var attendee = GetById(id);
            if (attendee != null && attendee.Status == "Present")
            {
                attendee.CheckOutTime = DateTime.Now;
                attendee.Status = "Left Event";
            }
        }
    }
}