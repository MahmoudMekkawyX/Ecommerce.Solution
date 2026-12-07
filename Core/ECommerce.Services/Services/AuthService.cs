using System.Threading;
using System.Threading.Tasks;
using ECommerce.Abstruction.Repositories;
using ECommerce.Abstruction.Services;
using ECommerce.Domain.Models.Identity;
using ECommerce.Services.Security;
using ECommerce.Shared.Common;
using ECommerce.Shared.Dtos.Identity;

namespace ECommerce.Services.Services
{
    public class AuthService : IAuthService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ITokenService _tokenService;

        public AuthService(IUnitOfWork unitOfWork, ITokenService tokenService)
        {
            _unitOfWork = unitOfWork;
            _tokenService = tokenService;
        }

        public async Task<Result<AuthResponseDto>> RegisterAsync(RegisterDto dto, CancellationToken cancellationToken = default)
        {
            var email = dto.Email.Trim().ToLowerInvariant();

            if (await _unitOfWork.Users.EmailExistsAsync(email, cancellationToken))
            {
                return Result<AuthResponseDto>.Conflict("An account with this email already exists.");
            }

            var (hash, salt) = PasswordHasher.Hash(dto.Password);

            var user = new AppUser
            {
                DisplayName = dto.DisplayName.Trim(),
                Email = email,
                PasswordHash = hash,
                PasswordSalt = salt
            };

            await _unitOfWork.Users.AddAsync(user, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return Result<AuthResponseDto>.Ok(BuildResponse(user));
        }

        public async Task<Result<AuthResponseDto>> LoginAsync(LoginDto dto, CancellationToken cancellationToken = default)
        {
            var email = dto.Email.Trim().ToLowerInvariant();
            var user = await _unitOfWork.Users.GetByEmailAsync(email, cancellationToken);

            // One message for both cases so the endpoint does not reveal which emails exist.
            if (user is null || !PasswordHasher.Verify(dto.Password, user.PasswordHash, user.PasswordSalt))
            {
                return Result<AuthResponseDto>.Unauthorized("Email or password is incorrect.");
            }

            return Result<AuthResponseDto>.Ok(BuildResponse(user));
        }

        public async Task<Result<UserDto>> GetUserAsync(string email, CancellationToken cancellationToken = default)
        {
            var user = await _unitOfWork.Users.GetByEmailAsync(email.Trim().ToLowerInvariant(), cancellationToken);
            return user is null
                ? Result<UserDto>.NotFound("User was not found.")
                : Result<UserDto>.Ok(ToUserDto(user));
        }

        private AuthResponseDto BuildResponse(AppUser user)
        {
            var (token, expiresAt) = _tokenService.CreateToken(user);
            return new AuthResponseDto
            {
                Token = token,
                ExpiresAt = expiresAt,
                User = ToUserDto(user)
            };
        }

        private static UserDto ToUserDto(AppUser user) => new()
        {
            Id = user.Id,
            DisplayName = user.DisplayName,
            Email = user.Email,
            Role = user.Role,
            CreatedAt = user.CreatedAt
        };
    }
}
