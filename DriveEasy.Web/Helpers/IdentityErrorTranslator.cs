using Microsoft.AspNetCore.Identity;

namespace DriveEasy.Web.Helpers;

// Traduit en français les messages d'erreur d'ASP.NET Core Identity
public static class IdentityErrorTranslator
{
    public static string Translate(IdentityError error) => error.Code switch
    {
        "DuplicateUserName" or "DuplicateEmail" => "Un compte existe déjà avec cet email.",
        "InvalidEmail" => "Adresse email invalide.",
        "PasswordMismatch" => "Le mot de passe actuel est incorrect.",
        "PasswordTooShort" => "Le mot de passe doit contenir au moins 6 caractères.",
        "PasswordRequiresDigit" => "Le mot de passe doit contenir au moins un chiffre (0-9).",
        "PasswordRequiresLower" => "Le mot de passe doit contenir au moins une minuscule (a-z).",
        "PasswordRequiresUpper" => "Le mot de passe doit contenir au moins une majuscule (A-Z).",
        "PasswordRequiresNonAlphanumeric" => "Le mot de passe doit contenir au moins un caractère spécial (@, !, #...).",
        _ => error.Description
    };
}
