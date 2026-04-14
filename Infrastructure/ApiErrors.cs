namespace FinanceTracker.Api.Infrastructure
{
    public static class ApiErrors
    {
        public static IResult Validation(string message) => Results.BadRequest(new
         {
             error = new 
             {
                 code = "validation_error",
                 message
             }
         });

        public static IResult NotFound(string message) => Results.NotFound(new
        {
            error = new
            {
                code = "not_found",
                message
            }
        });

        public static IResult Conflict(string message) => Results.Conflict(new
        {
            error = new
            {
                code = "conflict",
                message
            }
        });
        public static IResult Unauthorized(string message = "Unauthorized") => Results.Json(
              new
              {
                  error = new 
                  { 
                      code = "unauthorized",
                      message 
                  }
              },
              statusCode: StatusCodes.Status401Unauthorized
          );
    }
}
