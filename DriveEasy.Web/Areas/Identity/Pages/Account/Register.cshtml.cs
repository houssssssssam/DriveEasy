using System.ComponentModel.DataAnnotations;
using DriveEasy.Web.Data;
using DriveEasy.Web.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace DriveEasy.Web.Areas.Identity.Pages.Account;

// Inscription d'un client (version française) : le rôle Client est attribué automatiquement
[AllowAnonymous]
public class RegisterModel : PageModel
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly SignInManager<ApplicationUser> _signInManager;

    public RegisterModel(UserManager<ApplicationUser> userManager, SignInManager<ApplicationUser> signInManager)
    {
        _userManager = userManager;
        _signInManager = signInManager;
    }

    [BindProperty]
    public InputModel Input { get; set; } = new();

    public string ReturnUrl { get; set; } = "/";

    public class InputModel
    {
        [Required(ErrorMessage = "Le nom complet est obligatoire.")]
        [MaxLength(100)]
        [Display(Name = "Nom complet")]
        public string FullName { get; set; } = string.Empty;

        [Required(ErrorMessage = "L'email est obligatoire.")]
        [EmailAddress(ErrorMessage = "Adresse email invalide.")]
        [Display(Name = "Email")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Le téléphone est obligatoire.")]
        [Phone(ErrorMessage = "Numéro de téléphone invalide.")]
        [Display(Name = "Téléphone")]
        public string PhoneNumber { get; set; } = string.Empty;

        [Required(ErrorMessage = "Le mot de passe est obligatoire.")]
        [StringLength(100, MinimumLength = 6, ErrorMessage = "Le mot de passe doit contenir au moins 6 caractères.")]
        [DataType(DataType.Password)]
        [Display(Name = "Mot de passe")]
        public string Password { get; set; } = string.Empty;

        [DataType(DataType.Password)]
        [Display(Name = "Confirmer le mot de passe")]
        [Compare(nameof(Password), ErrorMessage = "Les deux mots de passe ne correspondent pas.")]
        public string ConfirmPassword { get; set; } = string.Empty;
    }

    public void OnGet(string? returnUrl = null)
    {
        ReturnUrl = returnUrl ?? Url.Content("~/");
    }

    public async Task<IActionResult> OnPostAsync(string? returnUrl = null)
    {
        ReturnUrl = returnUrl ?? Url.Content("~/");
        if (!ModelState.IsValid) return Page();

        var user = new ApplicationUser
        {
            UserName = Input.Email,
            Email = Input.Email,
            EmailConfirmed = true,
            FullName = Input.FullName,
            PhoneNumber = Input.PhoneNumber
        };

        var result = await _userManager.CreateAsync(user, Input.Password);
        if (!result.Succeeded)
        {
            foreach (var error in result.Errors)
                ModelState.AddModelError(string.Empty, Translate(error));
            return Page();
        }

        await _userManager.AddToRoleAsync(user, DbSeeder.ClientRole);
        await _signInManager.SignInAsync(user, isPersistent: false);
        TempData["Success"] = $"Bienvenue {user.FullName} ! Votre compte est créé.";
        return LocalRedirect(ReturnUrl);
    }

    // Les messages d'Identity sont en anglais : on traduit les plus courants
    private static string Translate(IdentityError error) => error.Code switch
    {
        "DuplicateUserName" or "DuplicateEmail" => "Un compte existe déjà avec cet email.",
        "InvalidEmail" => "Adresse email invalide.",
        "PasswordTooShort" => "Le mot de passe doit contenir au moins 6 caractères.",
        "PasswordRequiresDigit" => "Le mot de passe doit contenir au moins un chiffre (0-9).",
        "PasswordRequiresLower" => "Le mot de passe doit contenir au moins une minuscule (a-z).",
        "PasswordRequiresUpper" => "Le mot de passe doit contenir au moins une majuscule (A-Z).",
        "PasswordRequiresNonAlphanumeric" => "Le mot de passe doit contenir au moins un caractère spécial (@, !, #...).",
        _ => error.Description
    };
}
