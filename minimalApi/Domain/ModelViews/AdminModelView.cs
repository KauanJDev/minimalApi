using minimalApi.Domain.Enuns;

namespace minimalApi.Domain.ModelViews
{
    public record AdminModelView
    {
        public int Id { get; set; }
        public string Perfil { get; set; }
        public string Email { get; set; }
    }
}
