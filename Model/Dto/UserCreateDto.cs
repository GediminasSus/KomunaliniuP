namespace KomunaliniuP.Model.Dto
{
    public class UserCreateDto
    {
        public string Name { get; set; } = "";
        public string Surname { get; set; } = "";
        public int RoleId { get; set; }
        public int CommunityId { get; set; }
        public string PhoneNumber { get; set; } = "";
        public string Email { get; set; } = "";
        public string LoginName { get; set; } = "";
        public string PasswordHash { get; set; } = "";
    }
}
