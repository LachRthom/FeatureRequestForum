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

    [Display(Name = "Product area")]
    public ProductArea ProductArea { get; set; } = ProductArea.Other;

    // Replace with real user details once authentication is added (Lesson 7).
    // Source TBC: Microsoft 365, HubSpot or ServicePortal. Same applies to Comment.
    public string CreatedBy { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime? UpdatedAt { get; set; }

    // Who voted and the total which lets MongoDB sort fast.
    public List<string> VoterIds { get; set; } = new();

    public int VoteCount { get; set; }

    // Comments are embedded in the request document cause NoSQL baby
    public List<Comment> Comments { get; set; } = new();

    // Admin fields.
    [BsonGuidRepresentation(GuidRepresentation.Standard)]
    public Guid? MergedIntoId { get; set; }

    [Display(Name = "Azure DevOps link")]
    public string? DevOpsUrl { get; set; }
}