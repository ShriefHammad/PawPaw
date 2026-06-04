namespace Core.Result
{
    public class Service_Result<T>
    {
        public bool Is_Success { get; private set; }
        public T? Data { get; private set; }
        public List<string> Errors { get; private set; } = new();
        public int Status_Code { get; private set; }

        public static Service_Result<T> Success(T data, int statusCode = 200)
            => new() { Is_Success = true, Data = data, Status_Code = statusCode };

        public static Service_Result<T> Failure(IEnumerable<string> errors, int statusCode = 400)
            => new() { Is_Success = false, Errors = errors.ToList(), Status_Code = statusCode };

        public static Service_Result<T> Failure(string error, int statusCode = 400)
            => new() { Is_Success = false, Errors = new List<string> { error }, Status_Code = statusCode };
    }
}
