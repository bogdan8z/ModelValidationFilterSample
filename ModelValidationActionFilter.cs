public class ModelValidationActionFilter : IAsyncActionFilter
{
    public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
    {
        if (!context.ModelState.IsValid)
        {
            var errors = context.ModelState
                .Where(x => x.Value is { Errors.Count: > 0 })
                .ToDictionary(
                    kvp => kvp.Key,
                    kvp => kvp.Value?.Errors.Select(e => e.ErrorMessage).ToArray()
                );

            string? errorMessage = null;
            var firstError = errors.FirstOrDefault();
            if (firstError.Value != null)
            {
                errorMessage = firstError.Value[0];
            }

            const int errorCode = (int)HttpStatusCode.BadRequest;
            context.Result = new JsonResult(new ErrorResponseDto
            {
                ErrorCode = errorCode.ToString(),
                ErrorMessage = errorMessage,
                Errors = []
            })
            {
                StatusCode = errorCode
            };

            return;
        }

        await next();
    }
}
