using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Forum_Dyskusyjne.Controllers;

[Authorize(Roles = "Admin")]
public class AdminController : Controller
{
    public IActionResult Index()
    {
        ViewData["Title"] = "Panel Administratora";
        ViewData["FeatureName"] = "Panel Administracyjny";
        ViewData["Description"] = "Zarządzanie użytkownikami, kategoriami i moderacją wiadomości zostanie wdrożone w kolejnym etapie.";
        ViewData["TargetStage"] = "Termin 2";

        return View("ComingSoon");
    }
}