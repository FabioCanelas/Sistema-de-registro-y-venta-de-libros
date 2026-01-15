using A3.Models;
using System;
using System.Linq;
using System.Web.Mvc;

namespace A3.Controllers
{
    public class VentaController : Controller
    {
        private LibroContext db = new LibroContext();

        // Ver historial de ventas
        public ActionResult Index()
        {
            var ventas = db.Ventas.Include("Libro").OrderByDescending(v => v.FechaVenta).ToList();
            return View(ventas);
        }

        // Mostrar formulario de nueva venta
        public ActionResult NuevaVenta()
        {
            ViewBag.Libros = new SelectList(
                db.Libros.Where(l => l.Stock > 0).ToList(),
                "LibroId",
                "Titulo"
            );
            return View();
        }

        // Procesar nueva venta
        [HttpPost]
        public ActionResult NuevaVenta(Venta venta)
        {
            try
            {
                var libro = db.Libros.Find(venta.LibroId);
                if (libro == null)
                {
                    ModelState.AddModelError("", "Libro no encontrado.");
                    return View(venta);
                }

                if (libro.Stock < venta.Cantidad)
                {
                    ModelState.AddModelError("Cantidad", $"Stock insuficiente. Disponible: {libro.Stock}");
                    ViewBag.Libros = new SelectList(db.Libros.Where(l => l.Stock > 0).ToList(), "LibroId", "Titulo");
                    return View(venta);
                }

                if (venta.PrecioUnitario <= 0)
                {
                    venta.PrecioUnitario = libro.Precio;
                }

                venta.Total = venta.Cantidad * venta.PrecioUnitario;
                venta.FechaVenta = DateTime.Now;

                libro.Stock -= venta.Cantidad;

                db.Ventas.Add(venta);
                db.SaveChanges();

                TempData["Mensaje"] = "Venta registrada exitosamente.";
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "Error al registrar venta: " + ex.Message);
                ViewBag.Libros = new SelectList(db.Libros.Where(l => l.Stock > 0).ToList(), "LibroId", "Titulo");
                return View(venta);
            }
        }

        // API para obtener datos del libro (AJAX)
        [HttpGet]
        public JsonResult ObtenerDatosLibro(int libroId)
        {
            try
            {
                var libro = db.Libros.Find(libroId);

                if (libro != null)
                {
                    return Json(new
                    {
                        precio = libro.Precio,
                        stock = libro.Stock,
                        titulo = libro.Titulo,
                        autor = libro.Autor
                    }, JsonRequestBehavior.AllowGet);
                }

                return Json(new { error = "Libro no encontrado" }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Error en ObtenerDatosLibro: " + ex.Message);
                return Json(new { error = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}