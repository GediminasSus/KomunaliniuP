using KomunaliniuP.Common;

namespace KomunaliniuP.Model
{
    public sealed class Resident : User
    {
        public Resident()
        {
            Role = RoleType.Resident;
        }

        public override IEnumerable<AppAction> GetAllowedActions()
        {
            return new[]
            {
                AppAction.ViewMyServices
            };
        }
    }
}
