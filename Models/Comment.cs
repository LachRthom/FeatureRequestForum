using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using System.ComponentModel.DataAnnotations;

namespace FeatureRequestForum.Models;

// This class represents a comment made on a feature request.
public class Comment
{
    // The unique identifier for the comment. Mongo doesn't like Guid as the default representation, so we need to specify that we want to use this instead of the default representation.
    [BsonGuidRepresentation(GuidRepresentation.Standard)]
    public Guid Id { get; set; } = Guid.NewGuid();
    // Will replace this later with actual user information once we implement authentication and authorization.  Probs from hubspot or service portal?
    public string CommentAuthor { get; set; } = string.Empty;
    [Required]
    [StringLength(1000, MinimumLength = 10, ErrorMessage = "Content must be between {2} and {1} characters.")]
    public string Content { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    // I prefer explicitly setting the UpdatedAt property to null when a comment is first created, makes it clear its never been updated.
    public DateTime? UpdatedAt { get; set; } = null;
}