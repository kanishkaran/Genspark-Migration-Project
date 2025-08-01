namespace E_CommerceAPI.DTOs
{
    public class PaginatedRequestDto
    {
        public int Page { get; set; } = 1;
        public int Pagesize { get; set; } = 5;
    }
}