namespace Core.Dtos.Common
{
    public class Paginated_Result<T>
    {
        public int Total_Count { get; set; }
        public int Page_Index { get; set; }
        public int Page_Size { get; set; }
        public IReadOnlyList<T> Data { get; set; } = new List<T>();
    }
}
