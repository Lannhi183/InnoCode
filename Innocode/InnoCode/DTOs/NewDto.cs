namespace InnoCode.DTOs
{
    public class NewDto
    {
        public int Id { get; set; }
        public string Title { get; set; } = default!;
        public string ShortDescription { get; set; } = default!;
        public string Description { get; set; } = default!;
        public string ImgUrl { get; set; } = default!;
        public int CateID { get; set; }
    }
}
