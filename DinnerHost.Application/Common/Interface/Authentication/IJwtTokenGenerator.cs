namespace DinnerHost.Application.Common.Interface.Authentication;

public interface IJwtTokenGenerator
{
    string GenerateToken(Guid userId, string firstname, string lastname);
}