using Microsoft.AspNetCore.Mvc;
using DistribuidoraInsumosAPI.Models;
using DistribuidoraInsumosAPI.Repositories;

namespace DistribuidoraInsumosAPI.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class ProductoController : ControllerBase
    {
        private ProductoRepository _productoRepository;

        public ProductoController()
        {
            _productoRepository = new ProductoRepository();
        }

        //PETICIONES
        [HttpGet("ListarProductos")]
        public ActionResult ListarProductos()
        {
            var productos = _productoRepository.ListarProductos();
            return Ok(productos);
        }
        [HttpGet("ListarProductos2")]
        public ActionResult<List<Producto>> ListarProductos2()
        {
            var productos = _productoRepository.ListarProductos();
            return Ok(productos);
        }
        [HttpGet("GetProductoById/{idProducto}")]
        public ActionResult GetProductoById(int idProducto)
        {
            var producto = _productoRepository.GetProductoById(idProducto);
            return (producto != null) ? Ok(producto) : NotFound("Producto No encontrado");
        }
        [HttpGet("GetProductoById2/{idProducto}")]
        public ActionResult GetProductoById2(int idProducto)
        {
            var producto = _productoRepository.GetProductoById2(idProducto);
            return (producto != null) ? Ok(producto) : NotFound("Producto No encontrado");
        }

        [HttpPost("CrearProducto")]
        public ActionResult CrearProducto([FromBody] Producto producto)
        {
            bool creado = _productoRepository.CrearProducto(producto);
            return (creado)? Ok("Producto creado exitosamente"): BadRequest("Producto NO creado...");
        }

        [HttpPut("ActualizarProducto/{idProducto}")]
        public ActionResult ActualizarProducto(int idProducto,[FromBody] Producto productoModificado)// STRING NOMBRE??
        {
            _productoRepository.ActualziarProducto(idProducto, productoModificado);

            var actualizado = _productoRepository.GetProductoById2(idProducto);
            return (actualizado == null) ? BadRequest("Producto NO creado...") : Ok();
        }

        [HttpDelete("EliminarProducto/{idProducto}")]
        public ActionResult EliminarProducto(int idProducto)
        {
            bool eliminado =_productoRepository.EliminarProducto(idProducto);
            return (eliminado)? Ok() : BadRequest("Producto no eliminado...");
        }
    }
}