using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace FeatureRequestForum.Models;

// This class represents a comment made on a feature request.
public class Comment
{
    // The unique identifier for the comment. Mongo doesn't like Guid as the default representation, so we need to specify that we want to use this instead of the default representation.
    [BsonGuidRepresentation(GuidRepresentation.Standard)]
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Author { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    // I prefer explicitly setting the UpdatedAt property to null when a comment is first created, makes it clear its never been updated.
    public DateTime? UpdatedAt { get; set; } = null;
}