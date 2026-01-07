using KomunaliniuP.Common;

namespace KomunaliniuP.Model
{
    public sealed class Manager : User
    {
        public Manager()
        {
            Role = RoleType.Manager;
        }

        public override IEnumerable<AppAction> GetAllowedActions()
        {
            return new[]
            {
                AppAction.ManagePrices
            };
        }
    }
}
