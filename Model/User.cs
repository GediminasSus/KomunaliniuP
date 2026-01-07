using KomunaliniuP.Common;

namespace KomunaliniuP.Model
{
    public abstract class User
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Surname { get; set; } = string.Empty;
        public RoleType Role { get; protected set; }
        public string LoginName { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;
        public string? PhoneNumber { get; set; }
        public string? Email { get; set; }
        public int? CommunityId { get; set; }
        public string DisplayName => $"{Name} {Surname}";
        public abstract IEnumerable<AppAction> GetAllowedActions();
    }
}
