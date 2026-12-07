using System.ComponentModel.DataAnnotations;

namespace FeatureRequestForum.Models.ViewModels;

public class CreateFeatureRequestViewModel
{
    [Required]
    [StringLength(100, MinimumLength = 5, ErrorMessage = "Title must be between {2} and {1} characters.")]
    public string Title { get; set; } = string.Empty;

    [Required]
    [StringLength(5000, MinimumLength = 10, ErrorMessage = "Description must be between {2} and {1} characters.")]
    public string Description { get; set; } = string.Empty;

    [Required]
    [Display(Name = "Product area")]
    public ProductArea? ProductArea { get; set; }
}