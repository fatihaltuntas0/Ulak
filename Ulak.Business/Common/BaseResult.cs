namespace Ulak.Business.Common
{
    public class BaseResult
    {
        public const string GeneralKey = "";

        public bool IsSuccess { get; }
        public ErrorType? ErrorType { get; }
        public IReadOnlyDictionary<string, string[]> Errors { get; }

        // Success
        protected BaseResult()
        {
            IsSuccess = true;
            Errors = new Dictionary<string, string[]>();
        }

        // Error
        protected BaseResult(ErrorType errorType, IReadOnlyDictionary<string, string[]> errors)
        {
            IsSuccess = false;
            ErrorType = errorType;
            Errors = errors;
        }

        public static BaseResult Success() => new();

        public static BaseResult NotFound(string message) => new(Common.ErrorType.NotFound, General(message));
        public static BaseResult Validation(IReadOnlyDictionary<string, string[]> errors) => new(Common.ErrorType.Validation, errors);
        public static BaseResult Conflict(string message) => new(Common.ErrorType.Conflict, General(message));
        public static BaseResult Unauthorized(string message) => new(Common.ErrorType.Unauthorized, General(message));
        public static BaseResult Forbidden(string message) => new(Common.ErrorType.Forbidden, General(message));

        protected static Dictionary<string, string[]> General(string message) => new() { [GeneralKey] = [message] };
    }

    public class BaseResult<T> : BaseResult
    {
        public T? Data { get; }

        private BaseResult(T data) { Data = data; }
        private BaseResult(ErrorType errorType, IReadOnlyDictionary<string, string[]> errors) : base(errorType, errors) { }

        public static BaseResult<T> Success(T data) => new(data);

        public static new BaseResult<T> NotFound(string message) => new(Common.ErrorType.NotFound, General(message));
        public static new BaseResult<T> Validation(IReadOnlyDictionary<string, string[]> errors) => new(Common.ErrorType.Validation, errors);
        public static new BaseResult<T> Conflict(string message) => new(Common.ErrorType.Conflict, General(message));
        public static new BaseResult<T> Unauthorized(string message) => new(Common.ErrorType.Unauthorized, General(message));
        public static new BaseResult<T> Forbidden(string message) => new(Common.ErrorType.Forbidden, General(message));
    }
}
