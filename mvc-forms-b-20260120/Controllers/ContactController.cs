using Microsoft.AspNetCore.Mvc;
using mvc_forms_b_20260120.Models;

namespace mvc_forms_b_20260120.Controllers;

public class ContactController : Controller
{
    public IActionResult Index()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Submit(ContactFormModel model)
    {
        return View(model);
    }
}

