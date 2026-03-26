using ApiCoreCrudDepartamentos.Models;
using ApiCoreCrudDepartamentos.Repositories;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ApiCoreCrudDepartamentos.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DepartamentosController : ControllerBase
    {
        private RepositoryDepartamento repo;
        public DepartamentosController(RepositoryDepartamento repo)
        {
            this.repo = repo;
        }

        [HttpGet]
        public async Task<ActionResult<List<Departamento>>> GetDepartamentos()
        {
            return await this.repo.GetAllDepartamentosAsync();
        }
        [HttpGet("{id}")]
        public async Task<ActionResult<Departamento>> FindDept(int id)
        {
            return await this.repo.FindDeptById(id);
        }
        //LOS METODOS POR DEFECTO POR EJEMPLO POST RECIBEN UN OBJETO.SI NECESITAMOS PERSONALIZARLOS DEBEMOS UTILIZAR ROUTING
        [HttpPost]//si tengo más de un post puestse hace routing
        public async Task<ActionResult> Post(Departamento departamento)
        {
            await this.repo.CreateDepartamentoAsync(departamento.IdDepartamento, departamento.Nombre, departamento.Localidad);
            return Ok();//se devuelve algo siempre
        }
        //Creamos otro método para insertar con routing
        [HttpPost]
        [Route("[action]/{id}/{nombre}/{localidad}")]
        public async Task<ActionResult> Create(int id, string nombre, string localidad)
        {
            await this.repo.CreateDepartamentoAsync(id, nombre, localidad);
            return Ok();//se devuelve algo siempre
        }
        [HttpPut]
        public async Task<ActionResult> Put(Departamento departamento)
        {
            await this.repo.UpdateDepartamentoAsync(departamento.IdDepartamento, departamento.Nombre, departamento.Localidad);
            return Ok();
        }
        //EN LOS METODOS PUT TAMBIEN,TAMBIEN PODRIAMOS RECIBIR EL ID A MODIFICAR
        //SI RECIBIMOS PARAMETROS,EL OBJETO ES EL ULTIMO EN DECLARARSE
        [HttpPut]
        [Route("[action]/{id}")]
        public async Task<ActionResult> Update(int id, Departamento departamento)
        {
            await this.repo.UpdateDepartamentoAsync(id, departamento.Nombre, departamento.Localidad);
            return Ok();
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(int id)
        {
            await this.repo.DeleteDeptAsync(id);
            return Ok();
        }
    }
}
