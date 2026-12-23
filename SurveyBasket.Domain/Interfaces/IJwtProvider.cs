namespace SurveyBasket.Domain.Interfaces
{
    public interface IJwtProvider
    {
        (string Token, int Expiration) GenerateJwtToken(
            ApplicationUser user, IEnumerable<string> roles, IEnumerable<string> permissions);
        string? ValidateJwtToken(string Token);
    }
}
