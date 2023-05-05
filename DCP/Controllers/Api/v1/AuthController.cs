using DCP.Common;
using DCP.Filters;
using DCP.Helper;
using DCP.Models;
using DCP.Repository.UserMaster.Queries;
using DCP.ViewModel.Authenticate.Request;
using DCP.ViewModel.Authenticate.Response;
using DCP.ViewModel.UserMaster;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace DCP.Controllers.Api.v1
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        IConfiguration configuration;
        private readonly AppSettings _appSettings;
        private readonly IUserMasterQueries _userMasterQueries;
        private readonly IUserTokensQueries _userTokensQueries;
        public AuthController(IConfiguration configuration, AppSettings _appSettings, IUserMasterQueries _userMasterQueries, IUserTokensQueries _userTokensQueries)
        {
            this.configuration = configuration;
            this._appSettings = _appSettings;
            this._userMasterQueries = _userMasterQueries;
            this._userTokensQueries = _userTokensQueries;
        }


        [AllowAnonymous]
        [HttpPost("Authenticate")]
        [ValidateModel]
        public IActionResult Authenticate([FromBody] AuthenticateRequest authenticateRequest)
        {
            if (ModelState.IsValid)
            {
                
                if(authenticateRequest.Username != null)
                {
                    if (!_userMasterQueries.CheckUserExists(authenticateRequest.Username))
                    {
                        return BadRequest(new BadRequestResponse("Entered Username or Password is Invalid"));
                    }
                    else
                    {
                        var loggedInuserdetails = _userMasterQueries.GetCommonUserDetailsbyUserName(authenticateRequest.Username);

                        if (loggedInuserdetails == null)
                        {
                            return BadRequest(new BadRequestResponse("Username or password is incorrect"));
                        }

                        var usersalt = _userTokensQueries.GetUserSaltbyUserid(loggedInuserdetails.UserId);
                        if (usersalt == null)
                        {
                            return BadRequest(new BadRequestResponse("Entered Username or Password is Invalid"));
                        }

                        if (loggedInuserdetails.Status == false)
                        {
                            return BadRequest(new BadRequestResponse("Your Account is InActive Contact Administrator"));
                        }

                        var generatepasswordhash = HashHelper.CreateHashSHA512(authenticateRequest.Password).ToLower();
                        var generatedhash = HashHelper.CreateHashSHA512(generatepasswordhash, usersalt.PasswordSalt);

                        if (string.Equals(loggedInuserdetails.PasswordHash, generatedhash, StringComparison.Ordinal))
                        {
                            var response = GenerateJwtToken(loggedInuserdetails);
                            return Ok(new OkResponse("Success", new AuthenticateResponse()
                            {
                                Token = response
                            }));
                        }
                    }
                }
                
               
            }

            return BadRequest(new BadRequestResponse("Username or password is incorrect"));
        }

        private string GenerateJwtToken(CommonUserDetailsViewModel model)
        {
            var tokenHandler = new JwtSecurityTokenHandler();
            var key = Encoding.ASCII.GetBytes(_appSettings.SecretKey);
            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Issuer = _appSettings.Issuer,
                Audience = _appSettings.Audience,
                IssuedAt = DateTime.Now,
                Subject = new ClaimsIdentity(new[]
                {
                    new Claim("uid", model.UserId.ToString()),
                    new Claim("roleId", model.RoleId.ToString()),
                    new Claim("role", model.RoleName),
                }),
                Expires = DateTime.UtcNow.AddMinutes(Convert.ToInt32(_appSettings.Expires)),
                SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
            };
            var token = tokenHandler.CreateToken(tokenDescriptor);
            return tokenHandler.WriteToken(token);
        }




        [AllowAnonymous]
        [HttpPost]
        public IActionResult Auth([FromBody] LogInModel user)
        {
            IActionResult response = Unauthorized();

            if (user != null)
            {
                if (user.UserName.Equals("test@email.com") && user.Password.Equals("a"))
                {
                    var issuer = configuration["Jwt:Issuer"];
                    var audience = configuration["Jwt:Audience"];
                    var key = Encoding.UTF8.GetBytes(configuration["Jwt:Key"]);
                    var signingCredentials = new SigningCredentials(
                        new SymmetricSecurityKey(key),
                        SecurityAlgorithms.HmacSha512Signature
                    );

                    var subject = new ClaimsIdentity(new[]
                    {
                        new Claim(JwtRegisteredClaimNames.Sub, user.UserName),
                        new Claim(JwtRegisteredClaimNames.Email, user.UserName),
                    });

                    var expires = DateTime.UtcNow.AddMinutes(10);

                    var tokenDescriptor = new SecurityTokenDescriptor
                    {
                        Subject = subject,
                        Expires = expires,
                        Issuer = issuer,
                        Audience = audience,
                        SigningCredentials = signingCredentials
                    };

                    var tokenHandler = new JwtSecurityTokenHandler();
                    var token = tokenHandler.CreateToken(tokenDescriptor);
                    var jwtToken = tokenHandler.WriteToken(token);

                    return Ok(jwtToken);
                }
            }

            return response;
        }
    }
}
