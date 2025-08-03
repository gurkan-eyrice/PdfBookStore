namespace BookStore.Models
{
    public class PaginationResult<T>
    {
        public List<T> Items { get; set; } = new List<T>(); // Varsayılan boş liste
        public int TotalCount { get; set; }
        public int PageSize { get; set; }
        public int CurrentPage { get; set; }
        public int TotalPages => (int)Math.Ceiling((double)TotalCount / PageSize);

        public bool HasPreviousPage => CurrentPage > 1;
        public bool HasNextPage => CurrentPage < TotalPages;
    }
}
