namespace BusinessEntities.Common
{
    public class ResultDto<T>
    {
        public bool IsSuccess { get; set; }
        public T? Data { get; set; }
        public string? Errors { get; set; }

    }
}
