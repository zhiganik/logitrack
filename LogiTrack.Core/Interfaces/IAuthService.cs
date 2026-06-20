using LogiTrack.Core.Requests;

namespace LogiTrack.Core.Interfaces;

public interface IAuthService
{
    Task<(bool Success, IEnumerable<string> Errors)> RegisterAsync(RegisterRequest request);
    Task<string?> LoginAsync(LoginRequest request);
}
