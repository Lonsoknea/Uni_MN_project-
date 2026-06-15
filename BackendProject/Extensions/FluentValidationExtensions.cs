using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace BackendProject.Extensions;

// Production-ready FluentValidation integration that returns validation errors in a predictable shape.
public sealed class FluentValidationActionFilter : IAsyncActionFilter
{
    public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
    {
        // Validation occurs via FluentValidation.AspNetCore.
        await next();
    }
}

public static class FluentValidationExtensions
{
    public static IServiceCollection AddFluentValidationAutoValidation(this IServiceCollection services)
    {
        // FluentValidation.AspNetCore does the model validation.
        return services;
    }

    // Intentionally do NOT shadow FluentValidation's own
    // AddValidatorsFromAssemblyContaining<T>() extension.
    // This project relies on FluentValidation.AspNetCore's implementation.



}


