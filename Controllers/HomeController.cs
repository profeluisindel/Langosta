using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Langosta.Models;

namespace Langosta.Controllers;

public class HomeController : Controller
{
    private readonly ApplicationDBContext ContextoDatos;

    public HomeController(ApplicationDBContext xContextoDatos)
    {
        ContextoDatos = xContextoDatos;
    }
    public IActionResult Index()
    {
        return View();
    }

    [HttpPost]
    public IActionResult Index(LangostaAhumada datos)
    {
        LangostaAhumada datosLangosta = new LangostaAhumada();
        double tp = datosLangosta.CalcularPrecio(datos.Cantidad);

        ViewBag.DatosVista = tp.ToString();
        ViewBag.MostrarGuardar = true;

        return View(datos);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Guardar(LangostaAhumada datos)
    {
        LangostaAhumada datosLangosta = new LangostaAhumada();
        double tp = datosLangosta.CalcularPrecio(datos.Cantidad);

        datos.TotalPagar = tp;

        if (ModelState.IsValid)
        {
            ContextoDatos.langostaAhumada.Add(datos);
            await ContextoDatos.SaveChangesAsync();
        }

        return RedirectToAction("Index");

    }

}

