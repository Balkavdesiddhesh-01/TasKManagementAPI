namespace TasKManagementAPI.DTOs
{
    public class LoginReasponseDto
    {

        public string Token { get; set; } = string.Empty;
        public UserReasponseDto User { get; set; } = null!;
        
        public DateTime ExpireAt { get; set; }
    }
}
