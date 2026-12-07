using System.Diagnostics;
using BodegaPagina.Data;
using BodegaPagina.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BodegaPagina.Controllers;

[Authorize]
public class HomeController : Controller
{
    private readonly BodegaAurreraContext _context;
    private readonly ILogger<HomeController> _logger;

    public HomeController(BodegaAurreraContext context, ILogger<HomeController> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<IActionResult> Index()
    {
        // Verificación básica de conectividad a SQL Server en la Fase 1
        ViewBag.TotalSucursales = await _context.Sucursal.CountAsync();
        ViewBag.TotalProductos = await _context.Producto.CountAsync();
        ViewBag.TotalUsuarios = await _context.UsuarioSistema.CountAsync();
        ViewBag.TotalPedidos = await _context.Pedido.CountAsync();
        return View();
    }

    [Authorize(Roles = "ADMIN")]
    public IActionResult SoloAdmin()
    {
        return View();
    }

    [Authorize(Roles = "ADMIN")]
    public IActionResult ModuloPendiente(string? tabla)
    {
        ViewBag.Tabla = tabla ?? "Módulo";
        return View();
    }

    [AllowAnonymous]
    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        var feature = HttpContext.Features.Get<Microsoft.AspNetCore.Diagnostics.IExceptionHandlerPathFeature>();
        if (feature?.Error is not null)
        {
            _logger.LogError(feature.Error, "Excepción no controlada en ruta {Ruta}.", feature.Path);
        }

        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
