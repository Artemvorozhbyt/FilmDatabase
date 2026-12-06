
using Microsoft.AspNetCore.Mvc;
using BazaFilmow.Models;

namespace BazaFilmow.Controllers;

public class FilmsController : Controller
{
    
    private static readonly List<Film> _films = new();

    private static int _nextId = 1;

   
    public IActionResult Index()
    {
        return View(_films);
    }

   
    [HttpGet]
    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create(Film film)
    {
        if (!ModelState.IsValid)
            return View(film);

        film.Id = _nextId++;
        _films.Add(film);

        return RedirectToAction(nameof(Index));
    }

  
    [HttpGet]
    public IActionResult Edit(int id)
    {
        var film = _films.FirstOrDefault(f => f.Id == id);

        if (film == null)
            return NotFound();

        return View(film);
    }

   
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Edit(int id, Film updatedFilm)
    {
        if (id != updatedFilm.Id)
            return BadRequest();

        if (!ModelState.IsValid)
            return View(updatedFilm);

        var film = _films.FirstOrDefault(f => f.Id == id);

        if (film == null)
            return NotFound();

        film.Title = updatedFilm.Title;
        film.Duration = updatedFilm.Duration;
        film.Director = updatedFilm.Director;

        return RedirectToAction(nameof(Index));
    }

  
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Delete(int id)
    {
        var film = _films.FirstOrDefault(f => f.Id == id);

        if (film == null)
            return NotFound();

        _films.Remove(film);

        return RedirectToAction(nameof(Index));
    }
}
