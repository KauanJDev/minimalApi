using minimalApi.Domain.DTOs;
using minimalApi.Domain.Entities;
using minimalApi.Domain.Services;
using minimalApi.Infraestructure.Interfaces;

namespace Test.Mocks;

public class AdminServiceMock : IAdminService
{

    private readonly List<Admin> admins;


    public Admin? Get(int id)
    {
        return admins.Find(a => a.Id == id);
    }
    public AdminServiceMock()
    {
        admins = new List<Admin>
        {
            new Admin
            {
                Id = 1,
                Email = "admin@@gmail.com",
                Password = "123456",
                Perfil = "Admin"
            }
        };
    }

    public Admin Create(Admin admin)
    {
        admin.Id = admins.Count() + 1;
        admins.Add(admin);

        return admin;
    }

    public Admin? Login(LoginDTO loginDTO)
    {
        return admins.Find(a => a.Email == loginDTO.Email && a.Password == loginDTO.Password);
    }

    public List<Admin> All(int? pagina)
    {
        return admins;
    }
}