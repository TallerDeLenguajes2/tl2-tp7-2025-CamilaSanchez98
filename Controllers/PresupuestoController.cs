using Microsoft.AspNetCore.Mvc;
using DistribuidoraInsumosAPI.Models;
using DistribuidoraInsumosAPI.Repositories;

namespace DistribuidoraInsumosAPI.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class PresupuestoController : ControllerBase
    {
        private PresupuestoRepository _presupuestoRepository;
        private ProductoRepository _productoRepository;

        public PresupuestoController()
        {
            _presupuestoRepository = new PresupuestoRepository();
            _productoRepository = new ProductoRepository();
        }

        //Peticiones
        [HttpGet("ListarPresupuestos")]
        public ActionResult<List<Presupuesto>> ListarPresupuestos()
        {
            var presupuestos = _presupuestoRepository.ListarPresupuestos();
            return Ok(presupuestos);
        }
        [HttpGet("GetPresupuestoById/{idPresupuesto}")]
        public ActionResult GetPresupuestoById(int idPresupuesto)
        {
            var presupuesto = _presupuestoRepository.GetPresupuestoById(idPresupuesto);
            return (presupuesto != null) ? Ok(presupuesto) : NotFound("Presupuesto no ENCONTRADO.");
        }
        [HttpPost("CrearPresupuesto")]
        public ActionResult CrearPresupuesto([FromBody] Presupuesto presupuesto)
        {
            bool creado = _presupuestoRepository.CrearPresupuesto(presupuesto);
            return (creado)? Created(): BadRequest("Presupuesto no creado");
        }
        
        [HttpPost("AgregarProducto/{idPresupuesto}")]
        public ActionResult AgregarProducto(int idPresupuesto, [FromBody] PresupuestoDetalle detalle)
        {
            var productoEncontrado = _productoRepository.GetProductoById(detalle.producto.id);

            if (productoEncontrado == null) return BadRequest("Producto NO existente");

            _presupuestoRepository.AgregarProducto(idPresupuesto,detalle);
            return Ok();
        }
        [HttpDelete("EliminarPresupuesto/{idPresupuesto}")]
        public ActionResult EliminarPresupuesto(int idPresupuesto)
        {
            bool eliminado =_presupuestoRepository.EliminarPresupuesto(idPresupuesto);

            return (eliminado)? NoContent() : BadRequest("Presupuesto NO eliminado...");
        }
    }
}
