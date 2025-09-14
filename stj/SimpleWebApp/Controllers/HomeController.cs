using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using SimpleWebApp.Models;

namespace SimpleWebApp.Controllers;

public class HomeController : Controller
{
    public IActionResult Index()
    {
        ViewData["BodyClass"] = "home-page";
        var about = new About
        {
            Name = "Emre Hakkı Genç",
            Title = "Yazılım Geliştirici Stajyeri",
            Description = "Bilgisayar Mühendisliği öğrencisi olarak, modern web teknolojileri ve yazılım geliştirme konularında kendimi geliştiriyorum. Özellikle ASP.NET Core ve web teknolojileri alanında projeler geliştirmeye odaklanıyorum.",
            ImageUrl = "/images/profile.jpg",
            Email = "3mre.genc@gmail.com",
            LinkedIn = "https://linkedin.com/in/emrehakkigenc",
            GitHub = "https://github.com/emrehakkigenc"
        };
        
        return View(about);
    }

    public IActionResult Projects()
    {
        ViewData["BodyClass"] = "projects-page";
        var projects = new List<Project>
        {
            new Project
            {
                Title = "Kişisel Portföy Sitesi",
                Description = "ASP.NET Core MVC kullanarak geliştirdiğim bu portföy sitesi, modern web teknolojilerini ve clean code prensiplerini uyguladığım bir proje.",
                ImageUrl = "/images/portfolio.jpg",
                ProjectUrl = "https://github.com/emrehakkigenc/portfolio",
                Technologies = new List<string> { "C#", "ASP.NET Core", "Bootstrap", "HTML/CSS", "JavaScript" }
            },
            new Project
            {
                Title = "Öğrenci Yönetim Sistemi",
                Description = "Okul projesi kapsamında geliştirdiğim bu sistem, öğrenci bilgilerinin yönetimi, ders programı oluşturma ve not takibi gibi temel özellikleri içeriyor.",
                ImageUrl = "/images/student-mgmt.jpg",
                ProjectUrl = "https://github.com/emrehakkigenc/student-management",
                Technologies = new List<string> { "C#", "ASP.NET Core", "SQL Server", "Entity Framework", "JWT" }
            }
        };

        return View(projects);
    }

    public IActionResult Skills()
    {
        ViewData["BodyClass"] = "skills-page";
        var skills = new List<Skill>
        {
            new Skill { Name = "C#", Percentage = 75, Category = "Backend" },
            new Skill { Name = "ASP.NET Core", Percentage = 70, Category = "Backend" },
            new Skill { Name = "Entity Framework", Percentage = 65, Category = "Backend" },
            new Skill { Name = "JavaScript", Percentage = 60, Category = "Frontend" },
            new Skill { Name = "HTML/CSS", Percentage = 75, Category = "Frontend" },
            new Skill { Name = "Bootstrap", Percentage = 80, Category = "Frontend" },
            new Skill { Name = "SQL", Percentage = 65, Category = "Veritabanı" },
            new Skill { Name = "Git & GitHub", Percentage = 70, Category = "Araçlar" }
        };
        
        return View(skills);
    }

    public IActionResult Contact()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
