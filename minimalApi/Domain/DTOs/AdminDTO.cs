using minimalApi.Domain.Enuns;

namespace minimalApi.Domain.DTOs
{
    public class AdminDTO
    {
        public Perfil? Perfil { get; set; }
        public string Password { get; set; }
        public string Email { get; set; }
    }
}
