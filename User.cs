using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace Task9
{
    public class User
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string? Id { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
        public string Role { get; set; } = "USER";
        public string? OtpCode { get; set; }
        public DateTime? OtpExpiry { get; set; }
        public bool IsActive { get; set; } = false;
    }
}