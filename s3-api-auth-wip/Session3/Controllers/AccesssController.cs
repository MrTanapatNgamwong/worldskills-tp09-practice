using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using Session3.Model;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace Session3.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AccesssController : ControllerBase
    {
        private IConfiguration conn;
        public AccesssController(IConfiguration _db)
        {
            conn = _db;
        }

        [HttpPost]
        public IActionResult Login([FromBody] Logins user)
        {
            if (user.Username == "staff" && user.Password == "BCLyon2024")
            {
                var token = GenToken(user.Username);
                return Ok(new { token });
            }
            return Unauthorized("Invalid Username or password.");
        }

        private string GenToken(string username)
        {
            var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(conn["Jwt:Key"]));
            var crediential = new SigningCredentials(securityKey , SecurityAlgorithms.HmacSha256);
            var claims = new[]
            {
                new Claim(ClaimTypes.Name , username)
            };

            var token = new JwtSecurityToken(conn["Jwt:Issuer"] , conn["Jwt:Audience"] , claims , expires : DateTime.Now.AddMinutes(30) , signingCredentials:crediential);

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
