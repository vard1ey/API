namespace Demoexam_API.Models.DTOs
{
    public class UserDto
    {
        public int Id { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string Contacts { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
        public DateTime DateOfCreate { get; set; }
    }
}
