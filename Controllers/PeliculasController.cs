using Microsoft.AspNetCore.Mvc;
using ProjecteMP09.Models;

namespace ProjecteMP09.Controllers
{
    public class PeliculasController : Controller
    {
        private readonly AppDbContext _context;

        public PeliculasController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var peliculas = _context.Peliculas.ToList();
            return View(peliculas);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(Pelicula pelicula)
        {
            if (ModelState.IsValid)
            {
                _context.Peliculas.Add(pelicula);
                _context.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(pelicula);
        }

        public IActionResult Edit(int id)
        {
            var pelicula = _context.Peliculas.Find(id);
            if (pelicula == null) return NotFound();
            return View(pelicula);
        }

        [HttpPost]
        public IActionResult Edit(Pelicula pelicula)
        {
            if (ModelState.IsValid)
            {
                _context.Peliculas.Update(pelicula);
                _context.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(pelicula);
        }

        public IActionResult Delete(int id)
        {
            var pelicula = _context.Peliculas.Find(id);
            if (pelicula == null) return NotFound();
            _context.Peliculas.Remove(pelicula);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }
    }
}