using Microsoft.AspNetCore.Identity;
using Ulak.Entity.Common;

namespace Ulak.Entity.Entities
{
    public class AppUser : IdentityUser<Guid>, IAuditable
    {
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string? ProfilePhotoUrl { get; set; }
        public bool IsActive { get; set; } = true;

        //IAuditable
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public bool IsDeleted { get; set; }
        public DateTime? DeletedAt { get; set; }
    }
}
