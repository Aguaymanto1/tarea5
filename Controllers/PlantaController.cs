using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System.Collections.Generic;
using netdemo20252.Models;
using netdemo20252.Data;

namespace netdemo20252.Controllers;

public class MarketDataController : Controller
{
    private readonly ILogger<MarketDataController> _logger;
    private readonly ApplicationDbContext _context;

    public MarketDataController(ILogger<MarketDataController> logger, ApplicationDbContext context)
    {
        _logger = logger;
        _context = context;
    }

  // GET: /Plantas
    public IActionResult Index()
    {
        _logger.LogInformation("Listando todas las plantas...");

        var plantas = _context.Plantas.ToList();
        return View(plantas);
    }

    // GET: /Plantas/Details/5
    public IActionResult Details(int id)
    {
        _logger.LogInformation($"Mostrando detalles de la planta con Id={id}");

        var planta = _context.Plantas.FirstOrDefault(p => p.Id == id);

        if (planta == null)
        {
            return NotFound();
        }

        return View(planta);
    }
}