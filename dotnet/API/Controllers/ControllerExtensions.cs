using BusinessObject.Models;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers
{
    public static class ControllerExtensions
    {
        // One mapping from the shared envelope to an HTTP response.
        public static IActionResult FromResult(this ControllerBase controller, ResultModel result) =>
            result.IsSuccess ? controller.Ok(result) : controller.StatusCode(result.Code, result);
    }
}
