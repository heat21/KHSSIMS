
using DAV.Application.Common.ApiResponse;
using DAV.Application.Dtos.Auth;
using DAV.Application.Services.AuthServices;
using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace DAV.API.Controllers.Auth;

[Route("api/login")]
[ApiController]
public class LoginController : ControllerBase
{
    private readonly IAuthenticationService _authService;

    public LoginController(IAuthenticationService authService)
    {
        _authService = authService;
    }
    [Route("datetime")]
    [HttpGet]
    public IActionResult GetCurrentDateTime()
    {
        return Ok(DateTime.Now);
    }
    [HttpPost]
    [ProducesResponseType(typeof(LoginResponse), (int)HttpStatusCode.Created)]
    [ProducesResponseType((int)HttpStatusCode.BadRequest)]
    public async Task<IActionResult> Login([FromBody] LoginDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);
        try
        {
            var response = await _authService.Login(dto.UserName ?? "", dto.Password?? "");

            if (response == null)
            {
                return Problem($"Invalid credentials");
            }
            if(response.Data == null || !response.IsSuccessful)
            {
                return Problem(response.Message);
            }
            return Ok(response.Data);
        }
        catch (Exception ex)
        {
            //throw new Exception(ex.Message);
            return Problem(ex.Message);
        }
    }

    [Route("refresh")]
    [HttpPost]
    public async Task<IActionResult> Refresh([FromBody] RefreshTokenDto refreshTokenDto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        try
        {
            var response = await _authService.RefreshToken(refreshTokenDto);

            if (response == null)
            {
                return Problem($"Invalid credentials");
            }
            if (response.Data == null || !response.IsSuccessful)
            {
                return Problem(response.Message);
            }
            return Ok(response.Data);
        }
        catch (UnauthorizedAccessException ex)
        {
            return StatusCode(403, ex.Message);
        }
    }




}
