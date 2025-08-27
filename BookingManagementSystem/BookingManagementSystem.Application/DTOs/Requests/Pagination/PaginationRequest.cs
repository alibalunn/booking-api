namespace BookingManagementSystem.Application.DTOs.Requests.Pagination
{
    public class PaginationRequest
    {
        private int _pageNumber = 1;
        public int PageNumber
        {
            get => _pageNumber;
            set => _pageNumber = value > 0 ? value : 1;
        }
        private int _pageSize = 10;
        public int PageSize
        {
            get => _pageSize;
            set => _pageSize = value > 0 && value <= 10 ? value : 10;
        }
    }
}
