using Microsoft.AspNetCore.Mvc;
using MvcPracticaDeportes.Models;
using MvcPracticaDeportes.Repositories;
namespace MvcPracticaDeportes.Controllers
{
    public class DeportesController : Controller
    {
        private RepositoryDeportes repo;

        public DeportesController()
        {
            repo = new RepositoryDeportes();
        }

        public IActionResult Index()
        {
            List<UsuarioDeporte> usuarios = this.repo.GetUsuariosDeportes();
            return View(usuarios);
        }

        public IActionResult Details(int id)
        {
            UsuarioDeporte usuario = this.repo.FindUsuario(id);
            return View(usuario);
        }
    }
}
