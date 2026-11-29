using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace EvaluadorAcademico.Web.Pages;

public class LoginModel : PageModel
{
    [BindProperty]
    public string Usuario { get; set; } = "";

    [BindProperty]
    public string Contrasena { get; set; } = "";

    public string Mensaje { get; set; } = "";

    public IActionResult OnPost()
    {
        if (Usuario == "admin" &&
            Contrasena == "Admin123*")
        {
            return RedirectToPage("/Menu");
        }

        Mensaje =
            "Usuario o contraseña incorrectos.";

        return Page();
    }

    public void OnGet()
    {
    }
}