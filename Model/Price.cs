namespace KomunaliniuP.Model
{
    public class Price
    {
        public int Id { get; set; }
        public int CommunityId { get; set; }
        public int ServiceId { get; set; }
        public decimal Amount { get; set; }
        public DateTime UpdatedAt { get; set; }
    }
}
