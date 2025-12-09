using EmployeeApi.Data;
using EmployeeApi.Models;
using EmployeeApi.Service;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EmployeeApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly AppDbContext _Context;
        private readonly ITokenService _tokenService;

        public AuthController(AppDbContext context, ITokenService tokenService)
        {
            _Context = context;
            _tokenService = tokenService;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest request)
        {
            var user = await _Context.users.FirstOrDefaultAsync(x => x.username == request.UserName);
            if (user == null)
                return Unauthorized(new { message = "Invalid Username or Password" });
            var accessToken = _tokenService.generateAccessToken(user);
            var refrhtoken = _tokenService.GenerateRefreshToken();

            user.refreshToken = refrhtoken.Token ;
            user.RefreshTokenExpiryTime =refrhtoken.Expires;
            await _Context.SaveChangesAsync();

            return Ok(
                new AuthResponse
                {
                    AccessToken = accessToken,
                    RefreshToken = refrhtoken.Token
                }
                );
        }

        [HttpPost("refresh")]
        public async Task <IActionResult> RefreshToken([FromBody]RefreshRequest request)
        {
            var user = await _Context.users.FirstOrDefaultAsync(u => u.refreshToken == request.RefreshToken);
            if (user == null )
            {
                return Unauthorized(new { Message = "Invalid Refresh Token"});
            }
            if (user.RefreshTokenExpiryTime <DateTime.UtcNow)
            {
                return Unauthorized(new { Message = "Refresh Token Expired" });
            }
            var newAccessToken =  _tokenService.generateAccessToken(user);
            var newRefreshToken = _tokenService.GenerateRefreshToken();

            user.refreshToken = newRefreshToken.Token;
            user.RefreshTokenExpiryTime=newRefreshToken.Expires;
            await _Context.SaveChangesAsync();

            return Ok(
                new AuthResponse
                {
                    AccessToken = newAccessToken,
                    RefreshToken = newRefreshToken.Token
                });
        }


        // end of class

    }
}
