using System.ComponentModel.DataAnnotations;

namespace ApiMiniApp.Models
{
 public class Event
 {
 public int Id { get; set; }

 [Required]
 [StringLength(150)]
 public string Title { get; set; }

 [StringLength(500)]
 public string? Description { get; set; }

 [Required]
 public DateTime Date { get; set; }

 [Required]
 [StringLength(200)]
 public string Location { get; set; }

 public string? BannerImageUrl { get; set; }
 }
}
