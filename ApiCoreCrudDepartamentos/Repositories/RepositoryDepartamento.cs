using ApiCoreCrudDepartamentos.Data;
using ApiCoreCrudDepartamentos.Models;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;
using System.Transactions;

namespace ApiCoreCrudDepartamentos.Repositories
{
    public class RepositoryDepartamento
    {
        private DepartamentoContext context;
        public RepositoryDepartamento(DepartamentoContext context)
        {
            this.context = context;
        }
        public async Task<List<Departamento>> GetAllDepartamentosAsync()
        {
            return await this.context.Departamentos.ToListAsync();
        }
        public async Task<Departamento> FindDeptById(int deptno)
        {
            return await this.context.Departamentos.FirstOrDefaultAsync(d=>d.IdDepartamento==deptno);
        }
        public async Task CreateDepartamentoAsync(int deptno,string nombre,string localidad)
        {
            Departamento dept = new Departamento
            {
                IdDepartamento = deptno,
                Nombre = nombre,
                Localidad = localidad
            };
            await this.context.Departamentos.AddAsync(dept);
            this.context.SaveChangesAsync();
        }

        public async Task UpdateDepartamentoAsync(int deptno,string nombre,string localidad)
        {
            Departamento dept = await FindDeptById(deptno);

            dept.IdDepartamento = deptno;
            dept.Nombre = nombre;
            dept.Localidad = localidad;
            
            this.context.SaveChangesAsync();
        }
        public async Task DeleteDeptAsync(int deptno)
        {
            Departamento dept = await this.FindDeptById(deptno);
            this.context.Departamentos.Remove(dept);
             await this.context.SaveChangesAsync();
        }
    }
}
