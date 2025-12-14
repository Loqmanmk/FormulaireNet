using FormulaireSOLID.ViewModels;
using FormulaireSOLID.Filters;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;

namespace FormulaireSOLID.Controllers
{
    [AuthenticationFilter]
    [ThemeFilter]
    [LoggingFilter]
    public class ProductController : Controller
    {
        private const string ProductsSessionKey = "UserProducts";
        private readonly ILogger<ProductController> _logger;

        public ProductController(ILogger<ProductController> logger)
        {
            _logger = logger;
        }

        // GET: Product/Index - Liste des produits (READ)
        public IActionResult Index()
        {
            var products = GetProductsFromSession();
            ViewBag.ProductsCount = products.Count;
            return View(products);
        }

        // GET: Product/Create - Formulaire d'ajout
        public IActionResult Create()
        {
            var model = new ProductViewModel();
            return View(model);
        }

        // POST: Product/Create - Traitement de l'ajout (CREATE)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(ProductViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var products = GetProductsFromSession();
            products.Add(model);
            SaveProductsToSession(products);

            TempData["SuccessMessage"] = $"Produit '{model.Libelle}' ajouté avec succès!";
            _logger.LogInformation($"Produit ajouté: {model.Libelle} par {HttpContext.Session.GetString("UserLogin")}");

            return RedirectToAction("Index");
        }

        // GET: Product/Edit/{id} - Formulaire de modification
        public IActionResult Edit(int id)
        {
            var products = GetProductsFromSession();
            if (id < 0 || id >= products.Count)
            {
                TempData["ErrorMessage"] = "Produit non trouvé";
                return RedirectToAction("Index");
            }

            ViewBag.ProductId = id;
            return View(products[id]);
        }

        // POST: Product/Edit/{id} - Traitement de la modification (UPDATE)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, ProductViewModel model)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.ProductId = id;
                return View(model);
            }

            var products = GetProductsFromSession();
            if (id < 0 || id >= products.Count)
            {
                TempData["ErrorMessage"] = "Produit non trouvé";
                return RedirectToAction("Index");
            }

            products[id] = model;
            SaveProductsToSession(products);

            TempData["SuccessMessage"] = $"Produit '{model.Libelle}' modifié avec succès!";
            _logger.LogInformation($"Produit modifié: {model.Libelle} par {HttpContext.Session.GetString("UserLogin")}");

            return RedirectToAction("Index");
        }

        // GET: Product/Delete/{id} - Page de confirmation de suppression
        public IActionResult Delete(int id)
        {
            var products = GetProductsFromSession();
            if (id < 0 || id >= products.Count)
            {
                TempData["ErrorMessage"] = "Produit non trouvé";
                return RedirectToAction("Index");
            }

            var product = products[id];
            ViewBag.ProductId = id;
            return View(product);
        }

        // POST: Product/Delete/{id} - Traitement de la suppression (DELETE)
        [HttpPost]
        [ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var products = GetProductsFromSession();
            if (id < 0 || id >= products.Count)
            {
                TempData["ErrorMessage"] = "Produit non trouvé";
                return RedirectToAction("Index");
            }

            var productName = products[id].Libelle;
            products.RemoveAt(id);
            SaveProductsToSession(products);

            TempData["SuccessMessage"] = $"Produit '{productName}' supprimé avec succès!";
            _logger.LogInformation($"Produit supprimé: {productName} par {HttpContext.Session.GetString("UserLogin")}");

            return RedirectToAction("Index");
        }

        // GET: Product/Details/{id} - Détails du produit
        public IActionResult Details(int id)
        {
            var products = GetProductsFromSession();
            if (id < 0 || id >= products.Count)
            {
                TempData["ErrorMessage"] = "Produit non trouvé";
                return RedirectToAction("Index");
            }

            ViewBag.ProductId = id;
            return View(products[id]);
        }

        // GET: Product/BulkDelete - Page de suppression multiple
        public IActionResult BulkDelete()
        {
            var products = GetProductsFromSession();
            return View(products);
        }

        // POST: Product/BulkDelete - Traitement de la suppression multiple
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult BulkDelete(List<int> productIds)
        {
            if (productIds == null || !productIds.Any())
            {
                TempData["ErrorMessage"] = "Aucun produit sélectionné";
                return RedirectToAction("BulkDelete");
            }

            var products = GetProductsFromSession();
            var deletedProducts = new List<string>();

            // Supprimer en ordre inverse pour éviter les problèmes d'index
            foreach (var id in productIds.OrderByDescending(i => i))
            {
                if (id >= 0 && id < products.Count)
                {
                    deletedProducts.Add(products[id].Libelle);
                    products.RemoveAt(id);
                }
            }

            SaveProductsToSession(products);

            if (deletedProducts.Any())
            {
                TempData["SuccessMessage"] = $"{deletedProducts.Count} produit(s) supprimé(s) : {string.Join(", ", deletedProducts)}";
            }

            return RedirectToAction("Index");
        }

        // Méthodes privées pour la gestion de session
        private List<ProductViewModel> GetProductsFromSession()
        {
            var session = HttpContext.Session;
            var productsJson = session.GetString(ProductsSessionKey);

            if (string.IsNullOrEmpty(productsJson))
                return new List<ProductViewModel>();

            try
            {
                return JsonSerializer.Deserialize<List<ProductViewModel>>(productsJson)
                    ?? new List<ProductViewModel>();
            }
            catch (JsonException)
            {
                return new List<ProductViewModel>();
            }
        }

        private void SaveProductsToSession(List<ProductViewModel> products)
        {
            var session = HttpContext.Session;
            var productsJson = JsonSerializer.Serialize(products);
            session.SetString(ProductsSessionKey, productsJson);
        }

        // Méthode utilitaire pour réinitialiser les produits
        public IActionResult ResetProducts()
        {
            HttpContext.Session.Remove(ProductsSessionKey);
            TempData["InfoMessage"] = "Tous les produits ont été réinitialisés";
            return RedirectToAction("Index");
        }
    }
}