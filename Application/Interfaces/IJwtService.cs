using Application.DTOs.Identity;
using Domain.Entities;

namespace Application.Interfaces
{
    public interface IJwtService
    {
        LoginResponse GenerateToken(User user);
    }
}