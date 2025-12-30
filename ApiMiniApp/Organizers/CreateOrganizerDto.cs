using System.ComponentModel.DataAnnotations;

namespace ApiMiniApp.Organizers
{
 public class CreateOrganizerDto
 {
 [Required]
 [StringLength(100)]
 public string Name { get; set; }

 [Required]
 [EmailAddress]
 public string Email { get; set; }

 [StringLength(20)]
 public string? Phone { get; set; }

 public string? LogoUrl { get; set; }
 }
}
