using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TeknikServisTakip.Data;
using TeknikServisTakip.Models;

namespace TeknikServisTakip.Controllers;

[Authorize]
public class TicketsController : Controller
{
    private readonly TeknikServisDbContext _context;

    public TicketsController(TeknikServisDbContext context)
    {
        _context = context;
    }

    private int CurrentUserId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
    private string CurrentRole => User.FindFirstValue(ClaimTypes.Role)!;

    // GET: /Tickets (AJAX veya normal filtreleme destekli liste)
    public async Task<IActionResult> Index(int? statusId = null, string? search = null)
    {
        var query = _context.ServiceTickets
            .Include(t => t.Device).ThenInclude(d => d.Category)
            .Include(t => t.Consumer)
            .Include(t => t.Technician)
            .Include(t => t.Status)
            .Include(t => t.ServiceLogs)
            .AsQueryable();

        if (CurrentRole == "Tuketici")
            query = query.Where(t => t.ConsumerId == CurrentUserId);
        else if (CurrentRole == "Uretici")
            query = query.Where(t => t.TechnicianId == CurrentUserId);

        if (statusId.HasValue && statusId.Value > 0)
            query = query.Where(t => t.StatusId == statusId.Value);

        if (!string.IsNullOrWhiteSpace(search))
        {
            string s = search.Trim().ToLower();
            query = query.Where(t =>
                t.IssueTitle.ToLower().Contains(s) ||
                t.Device.SerialNumber.ToLower().Contains(s) ||
                t.Device.Brand.ToLower().Contains(s) ||
                t.Device.Model.ToLower().Contains(s));
        }

        ViewBag.Statuses = await _context.ServiceStatuses.OrderBy(s => s.StatusId).ToListAsync();
        ViewBag.Technicians = await _context.Users
            .Include(u => u.Role)
            .Where(u => u.Role.RoleName == "Uretici" && u.IsActive)
            .OrderBy(u => u.FullName)
            .ToListAsync();
        ViewBag.CurrentRole = CurrentRole;
        ViewBag.SelectedStatusId = statusId ?? 0;
        ViewBag.SearchTerm = search ?? "";

        var tickets = await query.OrderByDescending(t => t.CreatedAt).ToListAsync();
        return View(tickets);
    }

    // AJAX GET: /Tickets/FilterPartial
    [HttpGet]
    public async Task<IActionResult> FilterPartial(int? statusId = null, string? search = null)
    {
        var query = _context.ServiceTickets
            .Include(t => t.Device)
            .Include(t => t.Consumer)
            .Include(t => t.Technician)
            .Include(t => t.Status)
            .AsQueryable();

        if (CurrentRole == "Tuketici")
            query = query.Where(t => t.ConsumerId == CurrentUserId);
        else if (CurrentRole == "Uretici")
            query = query.Where(t => t.TechnicianId == CurrentUserId);

        if (statusId.HasValue && statusId.Value > 0)
            query = query.Where(t => t.StatusId == statusId.Value);

        if (!string.IsNullOrWhiteSpace(search))
        {
            string s = search.Trim().ToLower();
            query = query.Where(t =>
                t.IssueTitle.ToLower().Contains(s) ||
                t.Device.SerialNumber.ToLower().Contains(s) ||
                t.Device.Brand.ToLower().Contains(s));
        }

        ViewBag.Statuses = await _context.ServiceStatuses.OrderBy(s => s.StatusId).ToListAsync();
        ViewBag.Technicians = await _context.Users
            .Include(u => u.Role)
            .Where(u => u.Role.RoleName == "Uretici" && u.IsActive)
            .ToListAsync();
        ViewBag.CurrentRole = CurrentRole;

        var list = await query.OrderByDescending(t => t.CreatedAt).ToListAsync();
        return PartialView("_TicketRowsPartial", list);
    }

    // AJAX POST: /Tickets/UpdateStatusAjax
    [HttpPost]
    [Authorize(Roles = "Admin,Uretici")]
    public async Task<IActionResult> UpdateStatusAjax(int ticketId, int statusId)
    {
        var ticket = await _context.ServiceTickets.FindAsync(ticketId);
        if (ticket == null)
            return Json(new { success = false, message = "Kayıt bulunamadı." });

        if (CurrentRole == "Uretici" && ticket.TechnicianId != CurrentUserId)
            return Json(new { success = false, message = "Bu kaydı güncelleme yetkiniz yok." });

        var status = await _context.ServiceStatuses.FindAsync(statusId);
        if (status == null)
            return Json(new { success = false, message = "Geçersiz durum." });

        ticket.StatusId = statusId;
        ticket.UpdatedAt = DateTime.Now;
        if (status.StatusName == "Tamamlandi")
            ticket.CompletedAt = DateTime.Now;

        await _context.SaveChangesAsync();
        return Json(new { success = true, message = $"Durum '{status.StatusName}' olarak güncellendi." });
    }

    // AJAX POST: /Tickets/AssignTechnicianAjax
    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> AssignTechnicianAjax(int ticketId, int? technicianId)
    {
        var ticket = await _context.ServiceTickets.FindAsync(ticketId);
        if (ticket == null)
            return Json(new { success = false, message = "Kayıt bulunamadı." });

        ticket.TechnicianId = technicianId == 0 ? null : technicianId;
        ticket.UpdatedAt = DateTime.Now;

        await _context.SaveChangesAsync();
        return Json(new { success = true, message = "Teknisyen ataması güncellendi." });
    }

    // GET: /Tickets/Create
    [HttpGet]
    [Authorize(Roles = "Tuketici,Admin")]
    public async Task<IActionResult> Create()
    {
        var devices = CurrentRole == "Admin"
            ? await _context.Devices.ToListAsync()
            : await _context.Devices.Where(d => d.OwnerId == CurrentUserId).ToListAsync();

        ViewBag.Devices = devices;
        ViewBag.Categories = await _context.DeviceCategories.OrderBy(c => c.CategoryName).ToListAsync();
        return View();
    }

    // AJAX GET: /Tickets/GetDeviceInfoAjax?deviceId=1
    [HttpGet]
    public async Task<IActionResult> GetDeviceInfoAjax(int deviceId)
    {
        var device = await _context.Devices
            .Include(d => d.Category)
            .FirstOrDefaultAsync(d => d.DeviceId == deviceId);

        if (device == null)
            return Json(new { success = false });

        return Json(new
        {
            success = true,
            brand = device.Brand,
            model = device.Model,
            serialNumber = device.SerialNumber,
            category = device.Category.CategoryName,
            warrantyEndDate = device.WarrantyEndDate?.ToString("yyyy-MM-dd") ?? "Belirtilmemiş"
        });
    }

    // POST: /Tickets/Create
    [HttpPost]
    [Authorize(Roles = "Tuketici,Admin")]
    public async Task<IActionResult> Create(int deviceId, string issueTitle, string issueDescription, string priority = "Normal")
    {
        if (string.IsNullOrWhiteSpace(issueTitle) || string.IsNullOrWhiteSpace(issueDescription))
        {
            ViewBag.Error = "Arıza başlığı ve açıklaması zorunludur.";
            ViewBag.Devices = await _context.Devices.Where(d => d.OwnerId == CurrentUserId).ToListAsync();
            return View();
        }

        var beklemedeStatus = await _context.ServiceStatuses.FirstAsync(s => s.StatusName == "Beklemede");

        var ticket = new ServiceTicket
        {
            DeviceId = deviceId,
            ConsumerId = CurrentUserId,
            StatusId = beklemedeStatus.StatusId,
            IssueTitle = issueTitle.Trim(),
            IssueDescription = issueDescription.Trim(),
            Priority = priority,
            CreatedAt = DateTime.Now,
            UpdatedAt = DateTime.Now
        };

        _context.ServiceTickets.Add(ticket);
        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }

    // GET: /Tickets/Details/5
    public async Task<IActionResult> Details(int id)
    {
        var ticket = await _context.ServiceTickets
            .Include(t => t.Device).ThenInclude(d => d.Category)
            .Include(t => t.Consumer)
            .Include(t => t.Technician)
            .Include(t => t.Status)
            .Include(t => t.ServiceLogs).ThenInclude(l => l.Author)
            .FirstOrDefaultAsync(t => t.TicketId == id);

        if (ticket == null) return NotFound();

        if (CurrentRole == "Tuketici" && ticket.ConsumerId != CurrentUserId)
            return RedirectToAction("AccessDenied", "Account");
        if (CurrentRole == "Uretici" && ticket.TechnicianId != CurrentUserId)
            return RedirectToAction("AccessDenied", "Account");

        return View(ticket);
    }

    // POST: /Tickets/AddLog
    [HttpPost]
    [Authorize(Roles = "Admin,Uretici")]
    public async Task<IActionResult> AddLog(int ticketId, string note, string? partsUsed, decimal serviceFee = 0)
    {
        var ticket = await _context.ServiceTickets.FindAsync(ticketId);
        if (ticket == null) return NotFound();

        var log = new ServiceLog
        {
            TicketId = ticketId,
            AuthorId = CurrentUserId,
            Note = note.Trim(),
            PartsUsed = partsUsed?.Trim(),
            ServiceFee = serviceFee,
            CreatedAt = DateTime.Now
        };

        ticket.UpdatedAt = DateTime.Now;
        _context.ServiceLogs.Add(log);
        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Details), new { id = ticketId });
    }

    // POST: /Tickets/Delete/5
    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int id)
    {
        var ticket = await _context.ServiceTickets.FindAsync(id);
        if (ticket != null)
        {
            _context.ServiceTickets.Remove(ticket);
            await _context.SaveChangesAsync();
        }
        return RedirectToAction(nameof(Index));
    }
}