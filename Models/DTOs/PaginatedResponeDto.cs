namespace FastxWebApi.Models.DTOs
{
    public class PaginatedResponeDto<T>
    {
        public IEnumerable<T> Items { get; set; }
        public int TotalCount { get; set; }        // Total records
        public int PageNumber { get; set; }        // Current page
        public int PageSize { get; set; }          // Items per page
        public int TotalPages => (int)Math.Ceiling((double)TotalCount / PageSize);
    }
}
