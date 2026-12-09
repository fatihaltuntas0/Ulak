using System.ComponentModel.DataAnnotations;

namespace Ulak.Business.Options
{
    public class SeedOptions
    {
        public const string SectionName = "Seed";

        [EmailAddress]
        public string? AdminEmail { get; set; }
        public string? AdminPassword { get; set; }
        [Required, MaxLength(50)]
        public string AdminFirstName { get; set; } = "Admin";
        [Required, MaxLength(50)]
        public string AdminLastName { get; set; } = "Ulak";
    }
}
