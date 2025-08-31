using FastxWebApi.Models;
using FastxWebApi.Models.DTOs;

namespace FastxWebApi.Interfaces
{
    public interface IUserService
    {
        Task<PaginatedResponeDto<UserDTO>> GetAllUsers(PaginationRequestDto paginationRequest);

        public Task<UserDTO> GetUserById(int id);
        public Task<string> DeleteUser(int id);

        public Task<string> UpdateUserProfile(UpdateUserDTO dto);

        public Task<string> RegisterUser(RegisterUserRequestDTO dto);




    }
}

