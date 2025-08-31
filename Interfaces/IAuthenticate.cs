using FastxWebApi.Models.DTOs;

namespace FastxWebApi.Interfaces
{
    public interface IAuthenticate
    {
        public Task<RegisterUserResponseDTO> RegisterUser(RegisterUserRequestDTO requestDTO);
        public Task<LoginResponseDTO> Login(LoginRequestDTO loginRequest);
    }
}
