using minimalApi.Domain.Entities;

namespace minimalApi.Infraestructure.Interfaces
{
    public interface IVeicleService
    {
        List<Veicle> All(int? page = 1,string? name =  null, string? mark = null);
        Veicle Get(int id);
        void Create(Veicle veicle);
        void Update(Veicle veicle);
        void Delete(Veicle veicle);
    }
}
