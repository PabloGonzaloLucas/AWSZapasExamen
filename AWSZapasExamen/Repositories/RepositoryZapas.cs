using AWSZapasExamen.Data;
using AWSZapasExamen.Models;
using Microsoft.EntityFrameworkCore;

namespace AWSZapasExamen.Repositories
{
    public class RepositoryZapas
    {
        private ZapasContext context;
        public RepositoryZapas(ZapasContext context)
        {
            this.context = context;
        }
        public async Task<List<Zapatilla>> GetZapatillas()
        {
            return await this.context.Zapatillas.ToListAsync();
        }
        public async Task<int> GetMaxIdAsync()
        {
            return await this.context.Zapatillas.MaxAsync(z => z.IdProducto) + 1;
        }

        public async Task InsertZapatillas(string nombre, string descripcion, string imagen)
        {
            Zapatilla zapa = new Zapatilla();
            zapa.IdProducto = await this.GetMaxIdAsync();
            zapa.Nombre = nombre;
            zapa.Descripcion = descripcion;
            zapa.Imagen = imagen;
            await this.context.Zapatillas.AddAsync(zapa);
            await this.context.SaveChangesAsync();
        }


    }
}
