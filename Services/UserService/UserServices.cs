using AssetLog.Api.DTOs;
using AssetLog.Api.Models;
using AssetLog.Api.Models.Enums;
using AssetLog.Api.Repositories.UserRepository;

namespace AssetLog.Api.Services.UserService
{
    public class UserService(IUserRepository userRepository) : IUserService
    {
        public async Task<List<UserDto>> GetAllUsers(CancellationToken cancellationToken = default)
        {
            var users = await userRepository.GetAllUsers(cancellationToken);
            return users.Select(MapToUserDto).ToList();
        }

        public async Task<UserDto> GetUsersById(int userId, CancellationToken cancellationToken = default)
        {
            var user = await userRepository.GetUserById(userId, cancellationToken)
                ?? throw new KeyNotFoundException($"User with ID {userId} was not found.");
            return MapToUserDto(user);
        }

        public async Task<UserDto> CreateUser(CreateUserDto dto, CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(dto.Password))
            {
                throw new ArgumentException("A palavra-passe é obrigatória.");
            }

            var existingUser = await userRepository.GetUserByEmail(dto.Email, cancellationToken);
            if (existingUser != null)
            {
                throw new InvalidOperationException("Email already registered.");
            }

            var typeOfContract = dto.Role == RoleEnum.TRAINEE
                                ? TypeOfContractEnum.TEMPORARY
                                : dto.TypeOfContract;
            var endDate = ResolveContractEndDate(typeOfContract, dto.EndDate);

            var user = new User
            {
                Name = dto.Name,
                Email = dto.Email,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password),
                Role = dto.Role,
                Department = dto.Department,
                EndDate = endDate,
                IsActive = true,
                TypeOfContract = typeOfContract
            };
            
            var createdUser = await userRepository.AddUser(user, cancellationToken);
            return MapToUserDto(createdUser);
        }

        public async Task<UserDto> UpdateUser(int userId, UserDto dto, CancellationToken cancellationToken = default)
        {
            var user = await userRepository.GetUserById(userId, cancellationToken)
                ?? throw new KeyNotFoundException($"User with ID {userId} was not found.");

            var typeOfContract = dto.Role == RoleEnum.TRAINEE
                                ? TypeOfContractEnum.TEMPORARY
                                : dto.TypeOfContract;
            var endDate = ResolveContractEndDate(typeOfContract, dto.EndDate);

            user.Name = dto.Name;
            user.Role = dto.Role;
            user.Department = dto.Department;
            user.EndDate = endDate;
            user.TypeOfContract = typeOfContract;

            await userRepository.SaveChangesAsync(cancellationToken);
            return MapToUserDto(user);
        }

        public async Task<UserDto> DeactivateUser(int userId, CancellationToken cancellationToken = default)
        {
            var user = await userRepository.GetUserById(userId, cancellationToken)
                ?? throw new KeyNotFoundException($"User with ID {userId} was not found.");

            user.IsActive = false;
            await userRepository.SaveChangesAsync(cancellationToken);
            return MapToUserDto(user);
        }

        public async Task<UserDto> ActivateUser(int userId, CancellationToken cancellationToken = default)
        {
            var user = await userRepository.GetUserById(userId, cancellationToken)
                ?? throw new KeyNotFoundException($"User with ID {userId} was not found.");

            user.IsActive = true;
            await userRepository.SaveChangesAsync(cancellationToken);
            return MapToUserDto(user);
        }

        private static DateTime ResolveContractEndDate(TypeOfContractEnum typeOfContract, DateTime? endDate)
        {
            if (typeOfContract == TypeOfContractEnum.PERMANENT)
            {
                return DateTime.MaxValue;
            }

            if (!endDate.HasValue || endDate.Value == default || endDate.Value == DateTime.MaxValue)
            {
                throw new ArgumentException("Contratos temporários exigem uma data de fim (endDate) obrigatória e válida.");
            }

            return endDate.Value;
        }

        private static UserDto MapToUserDto(User user)
        {
            DateTime? dtoEndDate = user.TypeOfContract == TypeOfContractEnum.PERMANENT
                ? null
                : (user.EndDate == default || user.EndDate == DateTime.MaxValue ? null : user.EndDate);

            return new UserDto
            {
                Id = user.Id,
                Name = user.Name,
                Email = user.Email,
                Role = user.Role,
                Department = user.Department,
                IsActive = user.IsActive,
                EndDate = dtoEndDate,
                TypeOfContract = user.TypeOfContract
            };
        }
    }
}