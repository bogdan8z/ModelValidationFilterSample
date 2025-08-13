public class ModelValidationActionFilterTests
{
    [Fact]
    public async Task OnActionExecutionAsync_WhenValidModelState_ShouldInvokeNext()
    {
        // Arrange
        var modelState = new ModelStateDictionary();

        var context = CreateContextWithModelState(modelState);

        var nextCalled = false;

        // Act
        await new ModelValidationActionFilter().OnActionExecutionAsync(context, () =>
        {
            nextCalled = true;
            return Task.FromResult<ActionExecutedContext>(null!);
        });

        // Assert
        Assert.True(nextCalled);
        Assert.Null(context.Result);
    }

    [Fact]
    public async Task OnActionExecutionAsync_WhenModelStateHasValueNull_ShouldSetErrorMessageNull()
    {
        // Arrange
        var modelState = new ModelStateDictionary();

        // Add a key with no errors
        modelState.SetModelValue("Username", rawValue: null, attemptedValue: null);

        var context = CreateContextWithModelState(modelState);

        // Act
        await new ModelValidationActionFilter().OnActionExecutionAsync(context, () => Task.FromResult<ActionExecutedContext>(null!));

        // Assert
        var result = Assert.IsType<JsonResult>(context.Result);
        var errorResponse = Assert.IsType<HttpCallErrorResponseDto>(result.Value);
        Assert.Equal("400", errorResponse.ErrorCode);
        Assert.Null(errorResponse.ErrorMessage); // Expecting null since no errors were added
        Assert.Empty(errorResponse.Errors);
    }

    [Fact]
    public async Task OnActionExecutionAsync_WhenModelStateHasError_ShouldReturnTheCorrectError()
    {
        // Arrange
        var modelState = new ModelStateDictionary();
        modelState.AddModelError("Code", "Invalid Code");
        var context = CreateContextWithModelState(modelState);

        // Act
        await new ModelValidationActionFilter().OnActionExecutionAsync(context, () => Task.FromResult<ActionExecutedContext>(null!));

        // Assert
        var result = Assert.IsType<JsonResult>(context.Result);
        var errorResponse = Assert.IsType<HttpCallErrorResponseDto>(result.Value);

        Assert.Equal("400", errorResponse.ErrorCode);
        Assert.Equal("Invalid Code", errorResponse.ErrorMessage);
        Assert.Empty(errorResponse.Errors);
    }

    private static ActionExecutingContext CreateContextWithModelState(ModelStateDictionary modelState)
    {
        var httpContext = new DefaultHttpContext();
        var routeData = new Microsoft.AspNetCore.Routing.RouteData();
        var actionDescriptor = new Microsoft.AspNetCore.Mvc.Abstractions.ActionDescriptor();

        var actionContext = new ActionContext(httpContext, routeData, actionDescriptor, modelState);

        return new ActionExecutingContext(
            actionContext,
            new List<IFilterMetadata>(),
            new Dictionary<string, object>()!,
            controller: null!
        );
    }
}
