
using InnoCode.Models.Contracts;

namespace InnoCode.Models.Entities
{
    public class Category : IHasId
    {
        public int Id { get; set; }
        public string CategoryName { get; set; } = default!;
        public virtual ICollection<New> News { get; set; } = new List<New>();
    }
}
