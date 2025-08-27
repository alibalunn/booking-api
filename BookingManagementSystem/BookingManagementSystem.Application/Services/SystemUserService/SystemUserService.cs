using BookingManagementSystem.Application.Interfaces.Repositories;
using BookingManagementSystem.Application.Interfaces.Services.SystemUserService;
using BookingManagementSystem.Domain.Entities;
using BookingManagementSystem.Domain.Exceptions;
using BookingManagementSystem.Application.Interfaces.Policies;
using BookingManagementSystem.Domain.Constants;
using BookingManagementSystem.Application.DTOs.Requests.SystemUserRequest;
using BookingManagementSystem.Application.DTOs.Responses;

namespace BookingManagementSystem.Application.Services.SystemUserService
{
    public class SystemUserService : ISystemUserService
    {
        private readonly ISystemUserRepository _repository;
        private readonly ISystemUserPolicy _policy;
        private readonly IPasswordHasher _passwordHasher;
        public SystemUserService(
            ISystemUserRepository repository, 
            ISystemUserPolicy policy,
            IPasswordHasher passwordHasher)
        {
            _repository = repository;
            _policy = policy;
            _passwordHasher = passwordHasher;
        }

        public async Task AddAsync(SystemUserRequestDto systemUserRequest)
        {
            var systemUser = await _repository.GetByUserNameAsync(systemUserRequest.UserName);

            if (systemUser != null)
                throw new DomainValidationException("Sistemde böyle bir kullanıcı zaten mevcut", ErrorCodes.AlreadyExists);

            if(!_policy.ValidatePassword(systemUserRequest.UserName, systemUserRequest.Password))
                throw new DomainValidationException("Parola kullanıcı adı içeremez.", ErrorCodes.PasswordCantIncludeUsername);

            await _repository.AddAsync(new SystemUser
            {
                UserName = systemUserRequest.UserName,
                HashedPassword = _passwordHasher.Hash(systemUserRequest),
                Role = systemUserRequest.Role,
            });
        }

        public async Task<ICollection<SystemUserResponseDto>> GetFilteredUsersAsync(SystemUserFilterRequestDto filter)
        {
            var filteredUsers = await _repository.GetFilteredUsersAsync(filter);

            if (filteredUsers.Count == 0 && !string.IsNullOrEmpty(filter.Role))
                throw new DomainValidationException("Bu role ait kullanıcı bulunamadı", ErrorCodes.NotFound);

            return filteredUsers.Select(su => new SystemUserResponseDto
            {
                SystemUserId = su.Id,
                Role = su.Role,
                UserName = su.UserName,
                HashedPassword = su.HashedPassword
            }).ToList();
        }

        public async Task<SystemUserResponseDto> GetSystemUserByIdAsync(int id)
        {
            var user = await _repository.GetByIdAsync(id);

            if (user == null)
                throw new DomainValidationException("Böyle bir kullanıcı bulunmadı", ErrorCodes.NotFound);

            return new SystemUserResponseDto
            {
                SystemUserId = user.Id,
                Role = user.Role,
                HashedPassword = user.HashedPassword,
                UserName = user.UserName
            };
        }

        public async Task RemoveAsync(int id)
        {
            int affectedRows = await _repository.ExecuteDeleteAsync(id);

            if (affectedRows == 0)
                throw new DomainValidationException("Böyle bir kullanıcı bulunmadı.", ErrorCodes.NotFound);
        }

        public async Task UpdateAsync(int id, SystemUserRequestDto user)
        {
            var affectedRow = await _repository.ExecuteUpdateAsync(id, user);

            if (affectedRow == 0)
                throw new DomainValidationException("Böyle bir kullanıcı bulunmadı", ErrorCodes.NotFound);
        }

        public async Task ValidateCredentialsAsync(SystemUserRequestDto systemUserRequest)
        {
            var user = await _repository.GetByUserNameAsync(systemUserRequest.UserName);

            if (user == null)
                throw new DomainValidationException("Böyle bir kullanıcı bulunmadı", ErrorCodes.NotFound);

            if (!_passwordHasher.VerifyPassword(user, systemUserRequest))
               throw new UnauthorizedAccessException("Unauthorized access"); ;

        }
    }
}
