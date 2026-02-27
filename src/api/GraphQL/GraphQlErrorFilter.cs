using Microsoft.EntityFrameworkCore;
using HotChocolate;

namespace ExpandedAuthTest.Api.GraphQL;

public sealed class GraphQlErrorFilter : IErrorFilter
{
    public IError OnError(IError error)
    {
        var ex = error.Exception;
        if (ex is null)
        {
            return error;
        }

        return ex switch
        {
            UnauthorizedAccessException => error.WithCode("AUTH_FORBIDDEN").WithMessage(ex.Message),
            ArgumentException => error.WithCode("VALIDATION_ERROR").WithMessage(ex.Message),
            InvalidOperationException => error.WithCode("INVALID_OPERATION").WithMessage(ex.Message),
            DbUpdateException => error.WithCode("DB_UPDATE_ERROR").WithMessage("Failed to persist data."),
            _ => error.WithCode("UNEXPECTED_ERROR").WithMessage(ex.Message)
        };
    }
}
