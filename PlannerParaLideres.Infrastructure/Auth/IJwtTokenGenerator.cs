using PlannerParaLideres.Domain.Entities;

namespace PlannerParaLideres.Infrastructure.Auth;
public interface IJwtTokenGenerator
{
    string GenerateToken(AppUser user, IList<string> roles);
}
