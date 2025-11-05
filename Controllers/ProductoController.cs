using Microsoft.AspNetCore.Mvc;
using DistribuidoraInsumosAPI.Repositories;

namespace DistribuidoraInsumosAPI.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class ProductoController: ControllerBase
    {
        private ProductoRepository _productoRepository;

        public ProductoController()
        {
            _productoRepository = new ProductoRepository();
        }

        //PETICIONES
        [HttpGet("productos")]
        public ActionResult ListarProductos()
        {
            var productos = _productoRepository.ListarProductos();
            return Ok(productos);
        }
    }
}