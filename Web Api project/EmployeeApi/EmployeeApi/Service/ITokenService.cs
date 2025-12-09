using EmployeeApi.Models;

namespace EmployeeApi.Service
{
    public interface ITokenService
    {
        string generateAccessToken (User user);
        (string Token, DateTime Expires) GenerateRefreshToken();
    }
}
