using DPSAlumniMVC.Models;

namespace DPSAlumniMVC.Data_Access
{
    public interface IRegistrationRepo
    {
        int CreateUser(User user);
        bool isEmailAvailabe(string email);
        bool AuthenticateUser(string username, string password ,out User? user);
    }
}
