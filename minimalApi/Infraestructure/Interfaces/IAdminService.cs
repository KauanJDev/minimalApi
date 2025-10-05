using minimalApi.Domain.DTOs;
using minimalApi.Domain.Entities;

namespace minimalApi.Infraestructure.Interfaces
{
    public interface IAdminService
    {
        Admin Login(LoginDTO loginDTO);
        Admin Create(Admin admin);
        List<Admin> All(int? page = 1);
        Admin Get(int id);
    }
}
