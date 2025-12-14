using System.ComponentModel.DataAnnotations;

namespace FormulaireSOLID.ViewModels
{
    public class UserViewModel
    {
        [Required(ErrorMessage = "Le nom est obligatoire")]
        [StringLength(50, MinimumLength = 3, ErrorMessage = "Le nom doit contenir entre 3 et 50 caractères")]
        [Display(Name = "Nom")]
        public string? Nom { get; set; }

        [Required(ErrorMessage = "Le prénom est obligatoire")]
        [StringLength(50, MinimumLength = 3, ErrorMessage = "Le prénom doit contenir entre 3 et 50 caractères")]
        [Display(Name = "Prénom")]
        public string? Prenom { get; set; }

        [Required(ErrorMessage = "Le login est obligatoire")]
        [StringLength(20, MinimumLength = 4, ErrorMessage = "Le login doit contenir entre 4 et 20 caractères")]
        [Display(Name = "Nom d'utilisateur")]
        public string? Login { get; set; }

        [Required(ErrorMessage = "Le CIN est obligatoire")]
        [RegularExpression(@"^[A-Z]{1,2}[0-9]{6}$", ErrorMessage = "Format CIN invalide (ex: AA123456)")]
        [Display(Name = "CIN")]
        public string? CIN { get; set; }

        [Required(ErrorMessage = "Le mot de passe est obligatoire")]
        [DataType(DataType.Password)]
        [StringLength(100, MinimumLength = 6, ErrorMessage = "Le mot de passe doit contenir au moins 6 caractères")]
        [Display(Name = "Mot de passe")]
        public string? Password { get; set; }

        [Required(ErrorMessage = "La confirmation du mot de passe est obligatoire")]
        [DataType(DataType.Password)]
        [Compare("Password", ErrorMessage = "Les mots de passe ne correspondent pas")]
        [Display(Name = "Confirmer le mot de passe")]
        public string? ConfirmPassword { get; set; }

        [Display(Name = "Thème préféré")]
        public string? Theme { get; set; } = "light";
    }
}