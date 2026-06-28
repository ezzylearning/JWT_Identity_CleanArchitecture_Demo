using CleanArchitectureIdentityDemo.Application.Security;

using LiteBus.Commands.Abstractions;

namespace CleanArchitectureIdentityDemo.Application.Users.AuthenticateUser
{
    internal sealed class AuthenticateUserCommandHandler(
        IAuthService authService) : ICommandHandler<AuthenticateUserCommand, AuthenticateUserResponse>
    {
        public async Task<AuthenticateUserResponse> HandleAsync(
            AuthenticateUserCommand request, 
            CancellationToken cancellationToken = default)
        {
            var token = await authService.ValidateUserAsync(request.Email, request.Password);

            return new AuthenticateUserResponse(token);
        }
    }
}
