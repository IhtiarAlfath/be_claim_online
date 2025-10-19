using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using ClaimOnline.Data.Interface.Repositories;
using ClaimOnline.Model;
using ClaimOnline.Model.Entities;
using ClaimOnline.Service;
using ClaimOnline.Service.Interface.Services;
using Newtonsoft.Json;
using NLog;
using System.Data;
using System.Net.Mail;

namespace ClaimOnline.WebAPI.Controllers
{
    [Route("api/authentication")]
    [ApiController]
    [Authorize(AuthenticationSchemes =
            JwtBearerDefaults.AuthenticationScheme)]
    public class AuthenticationController : Controller
    {
        private static readonly Logger logger = LogManager.GetCurrentClassLogger();
        private readonly IJwtService _jwtService;
        private readonly ISmtpClientService _smtpClientService;
        private readonly IConfiguration _configuration;
        private readonly IDbConnection _db;
        private readonly IAuthenticationRepositories _authentication;

        public AuthenticationController(IJwtService jwtService, ISmtpClientService smtpClientService, IConfiguration configuration, IAuthenticationRepositories authentication)
        {
            _jwtService = jwtService;
            _smtpClientService = smtpClientService;
            _configuration = configuration;
            _authentication = authentication;
        }

        [HttpPost("login")]
        [AllowAnonymous]
        public async Task<IActionResult> Login([FromBody] UserLoginRequest userLogin)
        {
            if (userLogin == null)
            {
                return BadRequest();
            }
            else if (string.IsNullOrEmpty(userLogin.email) || string.IsNullOrEmpty(userLogin.password))
            {
                return BadRequest();
            }
            else if (userLogin != null)
            {
                try
                {
                    var auth = new ClaimOnline.Service.Authentication(_smtpClientService, _configuration, _authentication);
                    var authResult = await auth.Authenticate(userLogin.email, userLogin.password);

                    if (authResult.Success && !string.IsNullOrEmpty(authResult.Data.token))
                    {
                        var generateToken = _jwtService.GenerateUserToken(userLogin.email, authResult.Data.token);
                        if (generateToken.Success && !string.IsNullOrEmpty(generateToken.Data))
                        {
                            Response.Cookies.Append(
                                Authentication.JWT_TOKEN_NAME,
                                authResult.Data.token,
                                new CookieOptions()
                                {
                                    HttpOnly = true
                                });
                        }
                        authResult.Data.token = generateToken.Data;
                        return Ok(authResult);
                    }
                }
                catch (Exception ex)
                {
                    return BadRequest(ex.Message);
                }

            }
            else
            {
                Console.WriteLine("Error");
            }

            return Unauthorized();
        }

        [HttpPost("register")]
        [AllowAnonymous]
        public async Task<IActionResult> register([FromBody] RegisterReq reqBody)
        {
            if (reqBody == null)
            {
                return BadRequest();
            }
            else if (string.IsNullOrEmpty(reqBody.email) || string.IsNullOrEmpty(reqBody.password) || string.IsNullOrEmpty(reqBody.username) || string.IsNullOrEmpty(reqBody.role_id))
            {
                return BadRequest();
            }
            else if (reqBody != null)
            {
                var auth = new ClaimOnline.Service.Authentication(_smtpClientService, _configuration, _authentication);
                var authResult = await auth.Register(reqBody);

                if (authResult.Success)
                {
                    return Ok(authResult);
                } else
                {
                    return BadRequest(authResult);
                }
            }
            else
            {
                Console.WriteLine("Error");
            }

            return Unauthorized();
        }

    }
}
