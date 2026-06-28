namespace CleanArchitectureIdentityDemo.Application.Security
{
    public interface IAuthService
    {
        Task<string> ValidateUserAsync(string email, string password);

        Task<string> RegisterUserAsync(string email, string password);
    }
}
