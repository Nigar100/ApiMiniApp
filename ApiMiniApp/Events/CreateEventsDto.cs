using System.ComponentModel.DataAnnotations;

namespace ApiMiniApp.Events
{
    public class CreateEventsDto
    {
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

        // Path or URL to uploaded image
        public string? BannerImageUrl { get; set; }
    }
}
