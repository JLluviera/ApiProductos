using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using TuProyecto.Data;
using ApiProductos.Models;
using ApiProductos.DTOs;

namespace ApiProductos.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductoController : ControllerBase
    {
        private readonly AppDbContext _context;

        public ProductoController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult Productos()
        {
            List<Producto> productos = _context.Productos.ToList();

            if(productos.Count == 0)
            {
                return NotFound();
            }

            return Ok(productos);
        }

        [HttpGet("id")]
        public IActionResult Productos(string id)
        {
            int idNum;
            bool result = int.TryParse(id, out idNum);

            if (!result)
            {
                return BadRequest("Id incorrecto");
            }
            Producto? producto = _context.Productos.FirstOrDefault(p => p.Id == idNum);

            if (producto == null)
            {
                return NotFound();
            }

            return Ok(producto);
        }

        [HttpPost]
        public IActionResult Productos([FromBody] ProductoDTO prod)
        {
            Producto productoNuevo = new Producto();

            productoNuevo.Nombre = prod.Nombre;
            productoNuevo.Precio = prod.Precio;
            productoNuevo.CreatedAt = DateTime.Now.ToString();
            productoNuevo.UpdatedAt = DateTime.Now.ToString();

            _context.Add(productoNuevo);
            _context.SaveChanges();

            return Ok(productoNuevo);
        }

        [HttpPost("id")]
        public IActionResult Productos([FromBody]ProductoDTO prod, string id)
        {
            int idNum;
            bool result = int.TryParse(id, out idNum);

            if (!result)
            {
                return BadRequest();
            }

            Producto? prodMod = _context.Productos.FirstOrDefault(p => p.Id == idNum);

            if (prodMod == null)
            {
                return NotFound();
            }

            prodMod.Nombre = prod.Nombre;
            prodMod.Precio = prod.Precio;
            prodMod.UpdatedAt = DateTime.Now.ToString();

            _context.Update(prodMod);
            _context.SaveChanges();

            return Ok("Mod correctamente");
        }
    }
}
