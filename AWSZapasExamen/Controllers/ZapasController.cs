using AWSZapasExamen.Models;
using AWSZapasExamen.Repositories;
using AWSZapasExamen.Services;
using Microsoft.AspNetCore.Mvc;

namespace AWSZapasExamen.Controllers
{
    public class ZapasController : Controller
    {
        private RepositoryZapas repo;
        private ServiceStorageS3 serviceStorageS3;

        public ZapasController(RepositoryZapas repo, ServiceStorageS3 service)
        {
            this.repo = repo;
            this.serviceStorageS3 = service;
        }
        public async Task<IActionResult> Index()
        {
            List<Zapatilla> zapas = await this.repo.GetZapatillas();
            return View(zapas);
        }

        public async Task<IActionResult> Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(string nombre, string descripcion, IFormFile imagen)
        {
            await this.repo.InsertZapatillas(nombre, descripcion, imagen.FileName);
            int codigo = 0;
            using (Stream stream = imagen.OpenReadStream())
            {
                codigo = await this.serviceStorageS3.UploadFileAsync
                (imagen.FileName, stream);
            }

            return RedirectToAction("Index");
        }
    }
}
