using ConferenceCheckInApp.Models;

namespace ConferenceCheckInApp.Repositories
{
    public interface IAttendeeVisitRepository
    {
        IEnumerable<AttendeeVisit> GetAll();
        AttendeeVisit? GetById(int id);
        IEnumerable<AttendeeVisit> Search(string query);
        void Add(AttendeeVisit attendee);
        void Update(AttendeeVisit attendee);
        void CheckOut(int id);
    }
}