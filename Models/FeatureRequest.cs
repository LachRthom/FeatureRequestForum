using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using System.ComponentModel.DataAnnotations;

namespace FeatureRequestForum.Models;

// This class represents a feature request in the system.
public class FeatureRequest
{
    [BsonGuidRepresentation(GuidRepresentation.Standard)]
    public Guid Id { get; set; } = Guid.NewGuid();
    [Required]
    [StringLength(100, MinimumLength = 5, ErrorMessage = "Title must be between {2} and {1} characters.")]
    public string Title { get; set; } = string.Empty;
    [Required]
    [StringLength(5000, MinimumLength = 10, ErrorMessage = "Description must be between {2} and {1} characters.")]
    public string Description { get; set; } = string.Empty;
    public RequestStatus Status { get; set; } = RequestStatus.New;
    public ProductArea ProductArea { get; set; } = ProductArea.Other;
    // Will replace this later with actual user information once we implement authentication and authorization.  Probs from hubspot or service portal? Just like the Comment model.
    public string CreatedBy { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; } = null;
}