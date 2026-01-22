namespace Steak_House.Models
{
    public class BaseEntity
    {
        int Id { get; set; }
        public bool IsDeleted { get; set; }
    }
}
