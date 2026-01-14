using System.Threading.Tasks;
using FinanceAPI.Application.DTOs;

namespace FinanceAPI.Application.Interfaces;

public interface IAuthService
{
    Task<AuthResponseDto> RegisterAsync(RegisterDto dto);
    Task<AuthResponseDto> LoginAsync(LoginDto dto);
}
