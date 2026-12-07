using FluentValidation.Results;
using Ulak.Business.Common;

namespace Ulak.Business.Extensions
{
    public static class ValidationResultExtensions
    {
        public static Dictionary<string, string[]> ToErrorDictionary(this ValidationResult result) => result.Errors
            .GroupBy(e => string.IsNullOrEmpty(e.PropertyName) ? BaseResult.GeneralKey : e.PropertyName)
            .ToDictionary(g => g.Key, g => g.Select(e => e.ErrorMessage).Distinct().ToArray());
    }
}
