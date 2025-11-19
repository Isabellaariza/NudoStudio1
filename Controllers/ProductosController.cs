using Microsoft.AspNetCore.Mvc;
using ApiNudoStudio.Models;
using ApiNudoStudio.Data;

namespace ApiNudoStudio.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductosController : ControllerBase
    {
        private readonly NudoStudioContext _context;

        public ProductosController(NudoStudioContext context)
        {
            _context = context;
        }

        //GET: api/productos
        [HttpGet]
        public ActionResult GetProductos()
        {
            var productos = _context.Productos.ToList();
            return Ok(productos);
        }

        //GET: api/productos/5
        [HttpGet("{id}")]
        public ActionResult GetProductos(int id)
        {
            var producto = _context.Productos.Find(id);
            if (producto == null) return NotFound();
            return Ok(producto);
        }

        //POST: api/productos
        [HttpPost]
        public ActionResult CrearProducto(Producto nuevo)
        {
            _context.Productos.Add(nuevo);
            _context.SaveChanges();
            return CreatedAtAction(nameof(GetProductos),new {id=nuevo.Id}, nuevo);
        }

        //PUT: api/productos/5
        [HttpPut("{id}")]
        public ActionResult ActualizarProducto(int id, Producto actualizado)
        {
            var producto = _context.Productos.Find(id);
            if(producto == null) return NotFound();

            producto.Nombre = actualizado.Nombre;
            producto.Descripcion = actualizado.Descripcion;
            producto.Precio = actualizado.Precio;
            producto.Stock = actualizado.Stock;
            producto.Categoria = actualizado.Categoria;
            _context.SaveChanges();
            return Ok(producto);
        }

        //DELETE: api/productos/5
        [HttpDelete("{id}")]
        public ActionResult EliminarProducto(int id)
        {
            var producto = _context.Productos.Find(id);
            if(producto == null) return NotFound();

            _context.Productos.Remove(producto);
            _context.SaveChanges();
            return NoContent();
        }
    }
}