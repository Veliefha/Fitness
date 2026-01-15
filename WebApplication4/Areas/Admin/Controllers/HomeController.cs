using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.Drawing;
using System.Threading.Tasks;
using WebApplication4.DAL;
using WebApplication4.Models;
using WebApplication4.Utilities.Extensions;


namespace WebApplication4.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class HomeController : Controller
    {
        public List<Slide> slides = new List<Slide>();
        private readonly AppDbContext _context;
        public readonly IWebHostEnvironment _env;
        public HomeController(AppDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }
        public async Task<IActionResult> Index()
        {
            List<Slide> slides = await _context.Slides.ToListAsync();
            return View(slides);
        }
        public IActionResult Test()
        {
            string result = Guid.NewGuid().ToString();
            return Content(result);
        }
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(Slide slide)
        {
            if (slide.Photo == null)
            {
                ModelState.AddModelError("Photo", "Şəkil tələb olunur");
                return View(slide);
            }


            if (!ModelState.IsValid)
            {
                return View(slide);
            }
            if (!slide.Photo.ValidateType( "image/"))
            {
                ModelState.AddModelError("Photo", "Bu fayl uyğun deyil");
                return View(slide);
            }
            if (slide.Photo.ValidateSize(FileSizes.Mb,5))
            {
                ModelState.AddModelError("Photo", "Faylın ölçüsü 2mb-dan çox ola bilməz");
                return View();
            }
            slide.Image = await slide.Photo.CreateFile(_env.WebRootPath, "images","auth","faces");

            await _context.Slides.AddAsync(slide);
            await _context.SaveChangesAsync();
            return RedirectToAction("index");

        }







        public async Task<ActionResult> Update(int? id)
        {
            if (id == null || id < 1)
            {
                return BadRequest();
            }
            Slide slide = await _context.Slides.FirstOrDefaultAsync(s => s.Id == id);
            if (slide is null)
            {
                return NotFound();
            }
            return View(slide);
        }
        [HttpPost]
        public async Task<IActionResult> Update(int? id, Slide slide)
        {
            if (id == null || id < 1)
            {
                return BadRequest();
            }
            Slide exists = await _context.Slides.FirstOrDefaultAsync(s => s.Id == id);
            if (exists is null)
            {
                return NotFound();
            }
            if (!ModelState.IsValid)
            {
                return View(slide);
            }
            bool result= await _context.Slides.AnyAsync(s => s.Id != id && s.Name.ToLower() == slide.Name.ToLower());
            if (result)
            {
                ModelState.AddModelError("Name","Bu ad artıq sistemdə var");
                return View(slide);
            }

            //return View(slide);
            exists.Name = slide.Name;
            exists.Job = slide.Job;
            exists.Description = slide.Description;
            await _context.SaveChangesAsync();
            return RedirectToAction("index");
        }
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null || id < 1)
            {
                return BadRequest();
            }
            Slide slide = await _context.Slides.FirstOrDefaultAsync(s => s.Id == id);
            if (slide is null)
            {
                return NotFound();
            }
           _context.Slides.Remove(slide);
            await _context.SaveChangesAsync();
            return RedirectToAction("Index");
        }
        public async Task<IActionResult> Detail(int? id)
        {
            if (id == null || id < 1)
            {
                return BadRequest();
            }
            Slide slide = await _context.Slides.FirstOrDefaultAsync(s => s.Id == id);
            if (slide is null)
            {
                return NotFound();
            }
            return View(slide);

        }
    }
}
