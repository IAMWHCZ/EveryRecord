

namespace EveryRecord.Http.Controllers;

public class IdentityController:AutoRouteControllerBase
{
    public async Task<IActionResult> SignIn()
    {
        return await Task.FromResult(Ok("SignIn"));
    }
}