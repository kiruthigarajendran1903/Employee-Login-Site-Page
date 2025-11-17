
using EmployeeDataDbAPI.Data;
using EmployeeDataDbAPI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

[Route("api/[controller]")]
[ApiController]
public class AuthController : ControllerBase
{
    private readonly EmployeeDbContext _db;
    private readonly IConfiguration _config;

    public AuthController(EmployeeDbContext db, IConfiguration config)
    {
        _db = db;
        _config = config;
    }

    [HttpPost("login")]
    public IActionResult Login([FromBody] User login)
    {
        // 1. Validate user credentials
        var user = _db.Users.SingleOrDefault(u => u.Username == login.Username && u.Password == login.Password);
        if (user == null)
            return Unauthorized(new { message = "Wrong credentials" });

        // 2. Secret key (at least 32 chars)
        var secretKey = _config["JwtKey"];
        if (string.IsNullOrEmpty(secretKey) || secretKey.Length < 32)
        {
            // fallback key if config is too short
            secretKey = "ThisIsAVeryLongSuperSecretKey123456";
        }

        var key = Encoding.UTF8.GetBytes(secretKey);

        // 3. Create token descriptor
        var tokenDescriptor = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(new[] { new Claim(ClaimTypes.Name, user.Username) }),
            Expires = DateTime.UtcNow.AddHours(1),
            SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
        };

        // 4. Generate token
        var tokenHandler = new JwtSecurityTokenHandler();
        var token = tokenHandler.CreateToken(tokenDescriptor);
        var jwtToken = tokenHandler.WriteToken(token);

        // 5. Optional: store in session (for Razor Pages)
/*        HttpContext.Session.SetString("JWToken", jwtToken);
*/
        // 6. Return token
        return Ok(new { token = jwtToken });
    }
}



















/*using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeDataDbAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
    }
}
*//*

using EmployeeDataDbAPI.Data;
using EmployeeDataDbAPI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

[Route("api/[controller]")]
[ApiController]
public class AuthController : ControllerBase
{
    private readonly EmployeeDbContext _db;
    private readonly IConfiguration _config;

    public AuthController(EmployeeDbContext db, IConfiguration config)
    {
        _db = db;
        _config = config;
    }

    [HttpPost("login")]
    public IActionResult Login([FromBody] User login)
    {
        var user = _db.Users.SingleOrDefault(u => u.Username == login.Username && u.Password == login.Password);
        if (user == null)
            return Unauthorized(new { message = "Wrong credentials" });
*//*        var secretKey = "my_super_secret_key_12345";
*//*        var tokenHandler = new JwtSecurityTokenHandler();
        var key = Encoding.ASCII.GetBytes(_config["JwtKey"]);
        var tokenDescriptor = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(new[] { new Claim(ClaimTypes.Name, user.Username) }),
            Expires = DateTime.UtcNow.AddHours(1),
            SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
        };
        //var tokenHandler=new JwtSecurityTokenHandler();

        var token = tokenHandler.CreateToken(tokenDescriptor);
        var jwtToken = tokenHandler.WriteToken(token);

        // store token in session for Razor Pages
        HttpContext.Session.SetString("JWToken", jwtToken);

        return Ok(new { token = jwtToken });
    }
}
*/