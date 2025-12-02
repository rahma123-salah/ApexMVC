using System.Diagnostics.CodeAnalysis;

namespace Apex.Web.Infrastructure
{
    public class SelectRolesController
    {
        public string NameAr { get; set; }
        public string NameEn { get; set; }
        public string ControllerName { get; set; }

        public IEnumerable<SelectRolesAction> RolesActions { get; set; }
    }

    public class SelectRolesAction : IEqualityComparer<SelectRolesAction>
    {
        public string Roles { get; set; }
        public string ActionName { get; set; }
        public string NameAr { get; set; }
        public string NameEn { get; set; }

        public bool Equals([AllowNull] SelectRolesAction x, [AllowNull] SelectRolesAction y)
        {
            if (x == null && y == null) return true;
            if (x == null || y == null) return false;
            return x.NameAr == y.NameAr && x.NameEn == y.NameEn && x.Roles == y.Roles;
        }

        public int GetHashCode([DisallowNull] SelectRolesAction obj)
            => obj.Roles.GetHashCode(StringComparison.InvariantCultureIgnoreCase);
    }
}
