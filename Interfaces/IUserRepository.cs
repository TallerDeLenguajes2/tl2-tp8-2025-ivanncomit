using TPTDL2.Models;

namespace TPTDL2.Interfaces
{
    public interface IUserRepository
    {
        Usuario GetUser(string username, string password);
    }
}