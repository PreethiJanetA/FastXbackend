namespace FastxWebApi.Models.DTOs
{
    public class PaginationRequestDto
    {
        public int PageNumber { get; set; } = 1;  // default to first page
        public int PageSize { get; set; } = 10;   // default page size
    }
}
