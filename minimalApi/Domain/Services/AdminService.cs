using Microsoft.EntityFrameworkCore;
using minimalApi.Domain.DTOs;
using minimalApi.Domain.Entities;
using minimalApi.Infraestructure.DB;
using minimalApi.Infraestructure.Interfaces;

namespace minimalApi.Domain.Services
{
    public class AdminService : IAdminService
    {
        private readonly DataContext _context;
        public AdminService(DataContext context)
        {
            _context = context;
        }

        public List<Admin> All(int? page = 1)
        {
            var query = _context.Admins.AsQueryable();

            var pageSize = 10;
            query = query.Skip(((page ?? 1) - 1) * pageSize).Take(pageSize);

            return query.ToList();
        }

        public Admin Create(Admin admin)
        {
            _context.Admins.Add(admin);
            _context.SaveChanges();
            return admin;
        }

        public Admin Get(int id)
        {
            return _context.Admins.Where(x => x.Id == id).FirstOrDefault();
        }

        public Admin? Login(LoginDTO loginDTO)
        {
            var adm = _context.Admins.Where(a => a.Email == loginDTO.Email && a.Password == loginDTO.Password).FirstOrDefault();
            return adm;
        }
    }
}
