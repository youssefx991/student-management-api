using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace StudentManagementAPI.Filters
{
    public class ExceptionHandleFilter : Attribute, IExceptionFilter
    {
        public void OnException(ExceptionContext context)
        {
            ContentResult result = new ContentResult();
            result.Content = $"Error in Action: {context.ActionDescriptor.DisplayName}, Exception Filter: {context.Exception.Message}, Inner Exception: {context.Exception.InnerException?.Message}";
            context.Result = result;
        }
    }
}
