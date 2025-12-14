using System.ComponentModel.DataAnnotations;

namespace FormulaireSOLID.ViewModels
{
    public class ProductViewModel
    {
        [Required(ErrorMessage = "Le libellé est obligatoire")]
        [RegularExpression(@"^[A-Za-z0-9\s\-]{3,100}$",
            ErrorMessage = "Le libellé doit contenir seulement des lettres, chiffres, espaces et tirets")]
        [Display(Name = "Libellé du produit")]
        public string? Libelle { get; set; }

        [Required(ErrorMessage = "Le code est obligatoire")]
        [StringLength(20, MinimumLength = 3, ErrorMessage = "Le code doit contenir entre 3 et 20 caractères")]
        [Display(Name = "Code produit")]
        public string? Code { get; set; }

        [StringLength(500, ErrorMessage = "La description ne peut pas dépasser 500 caractères")]
        [DataType(DataType.MultilineText)]
        [Display(Name = "Description")]
        public string? Description { get; set; }

        [Required(ErrorMessage = "Le prix est obligatoire")]
        [Range(0.01, 1000000, ErrorMessage = "Le prix doit être positif")]
        [Display(Name = "Prix (€)")]
        public decimal Prix { get; set; }

        [Required(ErrorMessage = "Veuillez spécifier si la livraison est incluse")]
        [Display(Name = "Avec livraison")]
        public bool AvecLivraison { get; set; }

        [Required(ErrorMessage = "Veuillez sélectionner au moins une option de paiement")]
        [Display(Name = "Options de paiement")]
        public List<string>? OptionsPaiement { get; set; } = new List<string>();

        // Options disponibles pour les cases à cocher
        public Dictionary<string, string> AllOptionsPaiement { get; } = new()
        {
            { "espece", "Espèce" },
            { "cheque", "Chèque" },
            { "virement", "Virement" }
        };
    }
}