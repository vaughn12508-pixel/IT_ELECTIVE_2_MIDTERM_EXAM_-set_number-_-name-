using ConferenceCheckInApp.Models;

namespace ConferenceCheckInApp.Repositories
{
    public interface IUserRepository
    {
        User? GetByUsername(string username);
        void Add(User user);
    }
}