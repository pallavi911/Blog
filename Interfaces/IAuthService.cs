using BlogApi.DTOs;
using Microsoft.AspNetCore.Identity.Data;

namespace BlogApi.Interfaces
{
    
    public interface IAuthService
    {
        Task<AuthResultDto?> RegisterAsync(DTOs.RegisterRequest request);
        Task<AuthResultDto?> LoginAsync(DTOs.LoginRequest request);
    }
}
