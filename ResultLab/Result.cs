namespace ResultLab
{
    public class Result<T>
    {
        public bool IsSuccess { get; }
        public T? Value { get; }
        public string? Error { get; }
        
        private Result(T value)
        {
            IsSuccess = true;
            Value = value;
            Error = null;
        }
        
        private Result(string error)
        {
            IsSuccess = false;
            Value = default;
            Error = error;
        }
        
        public static Result<T> Success(T value)
        {
            return new Result<T>(value);
        }
        
        public static Result<T> Failure(string error)
        {
            return new Result<T>(error);
        }
    }
}