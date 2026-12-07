using Microsoft.AspNetCore.Mvc;
using Ulak.Business.Common;

namespace Ulak.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public abstract class BaseApiController : ControllerBase
    {
        protected IActionResult ToActionResult(BaseResult result)
            => result.IsSuccess ? NoContent() : ToErrorResult(result);

        protected IActionResult ToActionResult<T>(BaseResult<T> result)
            => result.IsSuccess ? Ok(result.Data) : ToErrorResult(result);

        private IActionResult ToErrorResult(BaseResult result) => result.ErrorType switch
        {
            ErrorType.Validation => ValidationProblem(new ValidationProblemDetails(
                result.Errors.ToDictionary(x => x.Key, x => x.Value))),

            ErrorType.NotFound => Problem(detail: GetMessage(result), statusCode: StatusCodes.Status404NotFound),
            ErrorType.Conflict => Problem(detail: GetMessage(result), statusCode: StatusCodes.Status409Conflict),
            ErrorType.Unauthorized => Problem(detail: GetMessage(result), statusCode: StatusCodes.Status401Unauthorized),
            ErrorType.Forbidden => Problem(detail: GetMessage(result), statusCode: StatusCodes.Status403Forbidden),

            _ => throw new InvalidOperationException(
                $"Eşlenmemiş hata türü: {result.ErrorType?.ToString() ?? "null"}")
        };

        private static string GetMessage(BaseResult result)
            => result.Errors.TryGetValue(BaseResult.GeneralKey, out var messages)
                ? string.Join(" ", messages)
                : string.Empty;
    }
}