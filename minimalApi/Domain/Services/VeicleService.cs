using minimalApi.Domain.Entities;
using minimalApi.Infraestructure.DB;
using minimalApi.Infraestructure.Interfaces;


namespace minimalApi.Domain.Services
{
    public class VeicleService : IVeicleService
    {
        private readonly DataContext _context;
        public VeicleService(DataContext context)
        {
            _context = context;
        }
        public List<Veicle> All(int? page = 1, string? name = null, string? mark = null)
        {
            var query = _context.Veicles.AsQueryable();
            if (!string.IsNullOrEmpty(name))
            {
                query = query.Where(v => v.Name.Contains(name));
            }

            var pageSize = 10;
            // Corrigido: parênteses e ordem de operações
            query = query.Skip(((page ?? 1) - 1) * pageSize).Take(pageSize);

            return query.ToList();
        }

        public void Create(Veicle veicle)
        {
            _context.Veicles.Add(veicle);
            _context.SaveChanges();
        }

        public void Delete(Veicle veicle)
        {
            _context.Veicles.Remove(veicle);
            _context.SaveChanges();
        }

        public Veicle Get(int id)
        {
            return _context.Veicles.Where(x => x.Id == id).FirstOrDefault();
        }

        public void Update(Veicle veicle)
        {
            _context.Veicles.Update(veicle);
            _context.SaveChanges();
        }

    }
}
