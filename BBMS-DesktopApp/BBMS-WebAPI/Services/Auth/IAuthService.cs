using BBMS_WebAPI.Contracts.Auth;

namespace BBMS_WebAPI.Services.Auth;

public interface IAuthService
{
    (object Response, int StatusCode) Login(LoginRequest request);

    (object Response, int StatusCode) Register(RegisterRequest request);
}

