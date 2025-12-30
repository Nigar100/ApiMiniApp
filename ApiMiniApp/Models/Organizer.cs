using System.ComponentModel.DataAnnotations;

namespace ApiMiniApp.Models
{
 public class Organizer
 {
 public int Id { get; set; }

 [Required]
 [StringLength(100)]
 public string Name { get; set; }

 [Required]
 [EmailAddress]
 public string Email { get; set; }

 [StringLength(20)]
 public string? Phone { get; set; }

 // Path or URL to uploaded logo
 public string? LogoUrl { get; set; }
 }
}
