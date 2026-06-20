using LogiTrack.Core.Models;

namespace LogiTrack.Core.Interfaces;

public interface ITokenService
{
    string GenerateToken(ApplicationUser user, IList<string> roles);
}
