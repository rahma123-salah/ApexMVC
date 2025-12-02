using Microsoft.AspNetCore.Authorization;

namespace Apex.Web.Infrastructure
{

    public class AppAuthorizeAttribute : AuthorizeAttribute
    {
        /// <summary>
        /// Gets or sets the Arabic display name of this role
        /// </summary>
        public string NameAr { get; set; }

        /// <summary>
        /// Gets or sets the English display name of this role
        /// </summary>
        public string NameEn { get; set; }

        public string ActionOwnedRoles { get; set; }

        /// <summary>
        /// <inheritdoc cref="AuthorizeAttribute.AuthorizeAttribute" />
        /// </summary>
        public AppAuthorizeAttribute()
        {
        }

        /// <summary>
        /// <inheritdoc cref="AuthorizeAttribute(string)" />
        /// </summary>
        /// <param name="policy"><inheritdoc cref="AuthorizeAttribute(string)"/></param>
        public AppAuthorizeAttribute(string policy)
            : base(policy)
        {
        }
    }
}
