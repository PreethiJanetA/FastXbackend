using Microsoft.AspNetCore.Mvc.Filters;
using FastxWebApi.Models.DTOs;
using Microsoft.AspNetCore.Mvc;

namespace FastxWebApi.Filter
{
    public class CustomExceptionFilter : ExceptionFilterAttribute
    {
        public override void OnException(ExceptionContext context)
        {
            context.Result = new BadRequestObjectResult(
                new ErrorObjectDTO
                {
                    ErrorMessage = context.Exception.Message,
                    ErrorNumber = 500
                });
        }
    }
}
