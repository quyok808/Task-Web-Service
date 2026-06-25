namespace Domain.Base
{
    public class BaseEntity
    {
        public required string CreatedAt { get; set; }
        public required Guid CreatedBy { get; set; }
        public required string UpdatedAt { get; set; }
        public required Guid UpdatedBy { get; set; }
    }
}
