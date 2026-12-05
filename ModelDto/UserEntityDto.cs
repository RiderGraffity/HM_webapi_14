namespace HM_webapi_7.ModelDto
{
    public class UserEntityDto
    {
        public Guid Id { get; set; }
        public string Username { get; set; } = string.Empty;
        public string? FullName { get; set; }
        public DateOnly? BirthDate { get; set; }
        public string Role { get; set; } = string.Empty;
    }
}
