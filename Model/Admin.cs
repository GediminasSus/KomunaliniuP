using KomunaliniuP.Common;

namespace KomunaliniuP.Model
{
    public sealed class Admin : User
    {
        public Admin()
        {
            Role = RoleType.Admin;
        }

        public override IEnumerable<AppAction> GetAllowedActions()
        {
            return new[]
            {
                AppAction.ManageCommunities,
                AppAction.ManageServices,
                AppAction.ManageUsers
            };
        }
    }
}
