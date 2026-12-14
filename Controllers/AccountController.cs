using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TeknikServisTakip.Data;
using TeknikServisTakip.Models;

namespace TeknikServisTakip.Controllers;

public class AccountController : Controller
{
    private readonly TeknikServisDbContext _context;

    public AccountController(TeknikServisDbContext context)
    {
        _context = context;
    }

    private static string ComputeSha256(string input)
    {
        byte[] bytes = SHA256.HashData(Encoding.UTF8.GetBytes(input));
        return Convert.ToHexString(bytes);
    }

    [HttpGet]
    public IActionResult Login(string? returnUrl = null)
    {
        ViewData["ReturnUrl"] = returnUrl;
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Login(string email, string password, string? returnUrl = null)
    {
        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
        {
            ViewBag.Error = "E-posta ve şifre zorunludur.";
            return View();
        }

        string hash = ComputeSha256(password);
        string normalizedEmail = email.Trim().ToLower();

        var user = await _context.Users
            .Include(u => u.Role)
            .FirstOrDefaultAsync(u =>
                u.Email.ToLower() == normalizedEmail &&
                u.PasswordHash == hash &&
                (u.IsActive == null || u.IsActive == true));

        if (user == null)
        {
            ViewBag.Error = "E-posta veya şifre hatalı.";
            return View();
        }

        string roleName = user.Role?.RoleName ?? "Tuketici";

        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, user.UserId.ToString()),
            new(ClaimTypes.Name, user.FullName),
            new(ClaimTypes.Email, user.Email),
            new(ClaimTypes.Role, roleName)
        };

        var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        var principal = new ClaimsPrincipal(identity);

        await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal);

        if (!string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl))
        {
            return Redirect(returnUrl);
        }

        return RedirectToAction("Index", "Tickets");
    }

    [HttpGet]
    public IActionResult Register()
    {
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Register(string fullName, string email, string? phone, string password)
    {
        if (string.IsNullOrWhiteSpace(fullName) || string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
        {
            ViewBag.Error = "Ad soyad, e-posta ve şifre zorunludur.";
            return View();
        }

        string normalizedEmail = email.Trim().ToLower();
        bool emailExists = await _context.Users.AnyAsync(u => u.Email.ToLower() == normalizedEmail);
        if (emailExists)
        {
            ViewBag.Error = "Bu e-posta adresi zaten kayıtlı.";
            return View();
        }

        var consumerRole = await _context.Roles.FirstOrDefaultAsync(r => r.RoleName == "Tuketici");
        if (consumerRole == null)
        {
            ViewBag.Error = "Varsayılan tüketici rolü veritabanında bulunamadı.";
            return View();
        }

        var user = new User
        {
            RoleId = consumerRole.RoleId,
            FullName = fullName.Trim(),
            Email = normalizedEmail,
            Phone = string.IsNullOrWhiteSpace(phone) ? null : phone.Trim(),
            PasswordHash = ComputeSha256(password),
            IsActive = true,
            CreatedAt = DateTime.SpecifyKind(DateTime.Now, DateTimeKind.Unspecified)
        };

        _context.Users.Add(user);
        await _context.SaveChangesAsync();

        return RedirectToAction("Login");
    }

    [HttpGet]
    [HttpPost]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return RedirectToAction("Login");
    }

    [HttpGet]
    public IActionResult AccessDenied()
    {
        return View();
    }
}