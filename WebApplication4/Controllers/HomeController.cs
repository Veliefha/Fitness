using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using WebApplication4.DAL;
using WebApplication4.Models;
using WebApplication4.ViewModels;
namespace WebApplication4.Controllers
{
    public class HomeController : Controller
    {
        private readonly AppDbContext _context;

        public HomeController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var slides = _context.Slides.ToList(); // 
            var model = new HomeVM { Slides = slides };
            return View(slides);

        }

    }
}
