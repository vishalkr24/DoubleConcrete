using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace DCP.Helper
{
    public class CustomValidation
    {
        public static AddUpdateDelete GetModelErrors(ModelStateDictionary modelState)
        {

            var errors = new List<ErrorModel>();
            foreach (var state in modelState)
            {
                ErrorModel errorModel = new ErrorModel();
                errorModel.key = state.Key;
                errorModel.errors = new List<string>();
                foreach (var error in state.Value.Errors)
                {
                    errorModel.errors.Add(error.ErrorMessage);
                }
                errors.Add(errorModel);
            }
            errors = errors.Where(x => x.errors.Count > 0).ToList();
            return new AddUpdateDelete() { Status = false, Message = "Invalid request", errors = errors };
        }

        public static BadRequestObjectResult CustomErrorResponse(ActionContext actionContext)
        {
            var errorResult = GetModelErrors(actionContext.ModelState);
            return new BadRequestObjectResult(errorResult);
        }
    }
}
