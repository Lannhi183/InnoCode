using InnoCode.Models.Contracts;
using System.ComponentModel.DataAnnotations.Schema;

namespace InnoCode.Models.Entities
{
    public class New : IHasId
    {
        public int Id { get; set; }
        public string Title { get; set; } = default!;
        public string ShortDescription { get; set; } = default!;
        public string ImgUrl { get; set; } = default!;
        public string Description { get; set; } = default!;
        public int CateID { get; set; }

        [ForeignKey("CateID")]
        public Category Categories { get; set; } = default!;
    }
}
