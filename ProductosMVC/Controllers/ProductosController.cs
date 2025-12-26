using Microsoft.AspNetCore.Mvc;
using ProductosMVC.Data;
using ProductosMVC.Models;

namespace ProductosMVC.Controllers
{
    public class ProductosController : Controller
    {
        public IActionResult Index()
        {
            return View(ProductoRepository.Productos);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(Producto producto)
        {
            producto.Id = ProductoRepository.Productos.Max(p => p.Id) + 1;
            ProductoRepository.Productos.Add(producto);
            return RedirectToAction("Index");
        }

        public IActionResult Edit(int id)
        {
            var producto = ProductoRepository.Productos.First(p => p.Id == id);
            return View(producto);
        }

        [HttpPost]
        public IActionResult Edit(Producto producto)
        {
            var existente = ProductoRepository.Productos.First(p => p.Id == producto.Id);
            existente.Nombre = producto.Nombre;
            existente.Precio = producto.Precio;
            existente.Stock = producto.Stock;

            return RedirectToAction("Index");
        }

        public IActionResult Delete(int id)
        {
            var producto = ProductoRepository.Productos.First(p => p.Id == id);
            ProductoRepository.Productos.Remove(producto);
            return RedirectToAction("Index");
        }
    }
}
