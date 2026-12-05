namespace HM_webapi_7.Model
{
    public class UserEntity
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string Username { get; set; } = string.Empty; 
        public string PasswordHash { get; set; } = string.Empty; 
        public string? FullName { get; set; }
        public DateOnly? BirthDate { get; set; }
        public string Role { get; set; } = "User";
    
    public UserEntity(string username, string passwordHash)
        {
            Username = username;
            PasswordHash = passwordHash;
        } 

    }
}
