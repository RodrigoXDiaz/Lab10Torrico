using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using WebApplication13.Models;

namespace WebApplication13.Controllers
{
    public class ProductsController : Controller
    {
        // Método de ayuda para obtener la lista de productos de la sesión
        private List<ProductModel> GetProducts()
        {
            if (Session["products"] == null)
            {
                // Inicializar la lista incluyendo el NUEVO campo Category
                List<ProductModel> products = new List<ProductModel>
                {
                    new ProductModel { Id = 1, Name = "Laptop", Description = "Portátil de alto rendimiento", Price = 1200.50m, Category = "Electrónica" },
                    new ProductModel { Id = 2, Name = "Mouse Inalámbrico", Description = "Ratón ergonómico", Price = 25.99m, Category = "Periféricos" },
                    new ProductModel { Id = 3, Name = "Teclado Mecánico", Description = "Teclado gaming retroiluminado", Price = 89.99m, Category = "Periféricos" }
                };
                Session["products"] = products;
            }
            return (List<ProductModel>)Session["products"];
        }

        // 1. GET: Products/Index (Leer)
        public ActionResult Index()
        {
            return View(GetProducts());
        }

        // 2. GET: Products/Details/5
        public ActionResult Details(int id)
        {
            ProductModel product = GetProducts().FirstOrDefault(p => p.Id == id);
            if (product == null)
            {
                return HttpNotFound();
            }
            return View(product);
        }

        // 3. GET: Products/Create (Crear - Formulario)
        public ActionResult Create()
        {
            return View();
        }

        // 3. POST: Products/Create (Crear - Guardar)
        [HttpPost]
        [ValidateAntiForgeryToken] // Recomendado para seguridad en formularios POST
        public ActionResult Create(ProductModel model)
        {
            if (ModelState.IsValid)
            {
                List<ProductModel> products = GetProducts();

                // Asignar el siguiente ID (Crucial para que la edición funcione)
                int nextId = products.Any() ? products.Max(p => p.Id) + 1 : 1;
                model.Id = nextId;

                products.Add(model);
                return RedirectToAction("Index");
            }
            return View(model); // Vuelve a la vista si la validación falla
        }

        // 4. GET: Products/Edit/5 (Actualizar - Formulario)
        public ActionResult Edit(int id)
        {
            ProductModel product = GetProducts().FirstOrDefault(p => p.Id == id);
            if (product == null) return HttpNotFound();
            return View(product);
        }

        // 4. POST: Products/Edit/5 (Actualizar - Guardar)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id, ProductModel model)
        {
            if (ModelState.IsValid)
            {
                ProductModel product = GetProducts().FirstOrDefault(p => p.Id == id);
                if (product != null)
                {
                    // Actualizamos todos los campos, incluyendo el nuevo Category
                    product.Name = model.Name;
                    product.Description = model.Description;
                    product.Price = model.Price;
                    product.Category = model.Category; // <-- ¡Corregido!

                    return RedirectToAction("Index");
                }
                return HttpNotFound(); // Producto no encontrado al guardar
            }
            // Si hay error de validación, vuelve al formulario
            return View(model);
        }

        // 5. GET: Products/Delete/5 (Eliminar - Confirmación)
        public ActionResult Delete(int id)
        {
            ProductModel product = GetProducts().FirstOrDefault(p => p.Id == id);
            if (product == null) return HttpNotFound();
            return View(product);
        }

        // 5. POST: Products/Delete/5 (Eliminar - Ejecución)
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id) // Se usa ActionName para distinguirlo del GET
        {
            List<ProductModel> products = GetProducts();
            ProductModel productToDelete = products.FirstOrDefault(p => p.Id == id);

            if (productToDelete != null)
            {
                products.Remove(productToDelete);
            }

            return RedirectToAction("Index");
        }
    }
}