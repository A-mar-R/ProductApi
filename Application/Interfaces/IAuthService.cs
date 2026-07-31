using Application.DTOs.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Interfaces
{
    public interface IAuthService
    {
        Task<LoginResponse?> LoginAsync(LoginRequest request);

        Task<LoginResponse?> RefreshTokenAsync(
            RefreshTokenRequest request);

        Task<bool> RegisterAsync(
        RegisterRequest request);
    }
}
