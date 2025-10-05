using minimalApi.Domain.Enuns;

namespace minimalApi.Domain.ModelViews
{
    public record AdminLogged
    {
        public string Perfil { get; set; }
        public string Email { get; set; }
        public string Token { get; set; }
    }
}