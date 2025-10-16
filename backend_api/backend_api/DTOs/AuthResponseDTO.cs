namespace backend_api.DTOs
{
    public class AuthResponseDTO
    {
        public string Token { get; set; }
        public string RefreshToken { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public string Message { get; set; } = string.Empty;
    }
}
