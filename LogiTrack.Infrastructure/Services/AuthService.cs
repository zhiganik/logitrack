using LogiTrack.Core.Constants;
using LogiTrack.Core.Interfaces;
using LogiTrack.Core.Models;
using LogiTrack.Core.Requests;
using Microsoft.AspNetCore.Identity;

namespace LogiTrack.Infrastructure.Services;

public class AuthService : IAuthService
{
    private readonly UserManager<ApplicationUser>   _userManager;
    private readonly SignInManager<ApplicationUser> _signInManager;
    private readonly ITokenService                  _tokenService;

    public AuthService(
        UserManager<ApplicationUser>   userManager,
        SignInManager<ApplicationUser> signInManager,
        ITokenService                  tokenService)
    {
        _userManager   = userManager;
        _signInManager = signInManager;
        _tokenService  = tokenService;
    }

    public async Task<(bool Success, IEnumerable<string> Errors)> RegisterAsync(RegisterRequest request)
    {
        var user = new ApplicationUser
        {
            UserName = request.Email,
            Email    = request.Email,
            FullName = request.FullName
        };

        var result = await _userManager.CreateAsync(user, request.Password);
        if (!result.Succeeded)
            return (false, result.Errors.Select(e => e.Description));

        var role = request.Role == Roles.Manager ? Roles.Manager : Roles.Staff;
        await _userManager.AddToRoleAsync(user, role);

        return (true, Enumerable.Empty<string>());
    }

    public async Task<string?> LoginAsync(LoginRequest request)
    {
        var user = await _userManager.FindByEmailAsync(request.Email);
        if (user is null) return null;

        var result = await _signInManager.CheckPasswordSignInAsync(user, request.Password, lockoutOnFailure: false);
        if (!result.Succeeded) return null;

        var roles = await _userManager.GetRolesAsync(user);
        return _tokenService.GenerateToken(user, roles);
    }
}
