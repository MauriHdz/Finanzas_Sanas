using Finanzas_Sanas.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Security.Cryptography.X509Certificates;
using System.Text;

namespace Finanzas_Sanas.Data
{
    public class Repositorio<T> where T : Entidad
    {
        public async Task<List<T>> Todos(Expression<Func<T, bool>>? filtro = null)
        {
            using var db = new FinanzasDbContext();
            IQueryable<T> query = db.Set<T>();
            if (filtro != null)

                query = query.Where(filtro);

            return await query.ToListAsync();
        }

        public async Task Agregar(T entidad)
        {
            using var db = new FinanzasDbContext();
            await db.Set<T>().AddAsync(entidad);
            await db.SaveChangesAsync(); }
    
        public async Task Actualizar(T entidad)
        {
            using var db = new FinanzasDbContext();
            db.Set<T>().Update(entidad);
            await db.SaveChangesAsync();
        }
        public async Task Eliminar(int id)
        {
            using var db = new FinanzasDbContext();
            var entidad = await db.Set<T>().FindAsync(id);

            if (entidad != null)
            {
                db.Set<T>().Remove(entidad);
                await db.SaveChangesAsync();
            }
        }
    }
}
