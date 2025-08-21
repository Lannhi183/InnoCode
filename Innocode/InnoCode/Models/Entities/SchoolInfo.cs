using InnoCode.Models.Contracts;

namespace InnoCode.Models.Entities
{
    public class SchoolInfo : IHasId
    {
        public int Id { get; set; }
        public string SchoolName { get; set; } = default!;
        public string SchoolDescription { get; set;} = default!;
    }
}
