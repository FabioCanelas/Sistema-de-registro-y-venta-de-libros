using A3.Models;
using System;
using System.Linq;
using System.Web.Mvc;

namespace A3.Controllers
{
    public class HomeController : Controller
    {
        // Crear una instancia del contexto de base de datos
        private LibroContext db = new LibroContext();

        // EJEMPLO 1: Mostrar todos los libros
        public ActionResult Index()
        {
            // Obtener todos los libros de la base de datos
            var libros = db.Libros.ToList();
            return View(libros);
        }

        // EJEMPLO 2: Mostrar formulario para agregar libro
        public ActionResult Registro()
        {
            return View();
        }

        // EJEMPLO 3: Guardar un nuevo libro
        [HttpPost]
        public ActionResult Registro(Libro libro)
        {
            try
            {
                // Verificar fecha válida
                if (libro.FechaPublicacion == default(DateTime) || libro.FechaPublicacion < new DateTime(1900, 1, 1))
                {
                    libro.FechaPublicacion = DateTime.Now;
                }

                // Agregar el libro a la base de datos
                db.Libros.Add(libro);

                // Guardar los cambios
                db.SaveChanges();

                // Redirigir a la lista de libros
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                ViewBag.Error = "Error al guardar: " + ex.Message;
                return View(libro);
            }
        }

        // EJEMPLO 4: Buscar un libro por ID
        public ActionResult Detalle(int id)
        {
            // Buscar un libro específico
            Libro libro = db.Libros.Find(id);
            if (libro == null)
            {
                return HttpNotFound();
            }
            return View(libro);
        }

        // ✅ AGREGAR: Mostrar formulario de edición (GET)
        public ActionResult Editar(int id)
        {
            Libro libro = db.Libros.Find(id);
            if (libro == null)
            {
                return HttpNotFound();
            }
            return View(libro);
        }

        // ✅ CORREGIR: Guardar cambios de edición (POST)
        [HttpPost]
        public ActionResult Editar(Libro libro)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    // Verificar fecha válida
                    if (libro.FechaPublicacion == default(DateTime) || libro.FechaPublicacion < new DateTime(1900, 1, 1))
                    {
                        libro.FechaPublicacion = DateTime.Now;
                    }

                    // Marcar como modificado
                    db.Entry(libro).State = System.Data.Entity.EntityState.Modified;
                    db.SaveChanges();

                    return RedirectToAction("Index");
                }
                return View(libro);
            }
            catch (Exception ex)
            {
                ViewBag.Error = "Error al editar: " + ex.Message;
                return View(libro);
            }
        }

        // ✅ CORREGIR: Mostrar confirmación de eliminación (GET)
        public ActionResult Eliminar(int? id)  // ← Cambiar a int? (nullable)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(System.Net.HttpStatusCode.BadRequest);
            }

            Libro libro = db.Libros.Find(id);
            if (libro == null)
            {
                return HttpNotFound();
            }
            return View(libro);
        }

        // ✅ CORREGIR: Confirmar eliminación (POST)
        [HttpPost, ActionName("Eliminar")]
        [ValidateAntiForgeryToken]
        public ActionResult ConfirmarEliminacion(int id)
        {
            try
            {
                Libro libro = db.Libros.Find(id);
                if (libro != null)
                {
                    db.Libros.Remove(libro);
                    db.SaveChanges();
                }
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                ViewBag.Error = "Error al eliminar: " + ex.Message;
                return RedirectToAction("Index");
            }
        }

        // ✅ AGREGAR: Método temporal para asignar precios
        [HttpGet]
        public ActionResult AsignarPrecios()
        {
            try
            {
                var librosSinPrecio = db.Libros.Where(l => l.Precio <= 0).ToList();
                
                foreach (var libro in librosSinPrecio)
                {
                    libro.Precio = 25.50m; // Precio por defecto
                }
                
                db.SaveChanges();
                
                TempData["Mensaje"] = $"Se asignó precio a {librosSinPrecio.Count} libros.";
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Error: " + ex.Message;
                return RedirectToAction("Index");
            }
        }

        // Liberar recursos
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