using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TeknikServisTakip.Data;
using TeknikServisTakip.Models;

namespace TeknikServisTakip.Controllers;

[Authorize(Roles = "Tuketici,Admin")]
public class DevicesController : Controller
{
    private readonly TeknikServisDbContext _context;

    public DevicesController(TeknikServisDbContext context)
    {
        _context = context;
    }

    private int CurrentUserId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        ViewBag.Categories = await _context.DeviceCategories.OrderBy(c => c.CategoryName).ToListAsync();
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Create(int categoryId, string brand, string model, string serialNumber, DateOnly? warrantyEndDate)
    {
        if (string.IsNullOrWhiteSpace(brand) || string.IsNullOrWhiteSpace(model) || string.IsNullOrWhiteSpace(serialNumber))
        {
            ViewBag.Error = "Marka, model ve seri numarası zorunludur.";
            ViewBag.Categories = await _context.DeviceCategories.OrderBy(c => c.CategoryName).ToListAsync();
            return View();
        }

        bool exists = await _context.Devices.AnyAsync(d => d.SerialNumber == serialNumber.Trim());
        if (exists)
        {
            ViewBag.Error = "Bu seri numarasına sahip bir cihaz zaten kayıtlı.";
            ViewBag.Categories = await _context.DeviceCategories.OrderBy(c => c.CategoryName).ToListAsync();
            return View();
        }

        var device = new Device
        {
            OwnerId = CurrentUserId,
            CategoryId = categoryId,
            Brand = brand.Trim(),
            Model = model.Trim(),
            SerialNumber = serialNumber.Trim(),
            WarrantyEndDate = warrantyEndDate
        };

        _context.Devices.Add(device);
        await _context.SaveChangesAsync();

        return RedirectToAction("Create", "Tickets");
    }
}