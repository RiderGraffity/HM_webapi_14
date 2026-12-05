using HM_webapi_7.ModelDto;

namespace HM_webapi_7.ServicesInterfaces.Auth
{
    public interface IAuthServis
    {
        AuthResponseDto? Register(RegisterRequestDto request);
        AuthResponseDto? Login(LoginRequestDto request);
    }
}
