using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using CRUD.Models;
using CRUD.Migrations;
using SQLitePCL;
using Microsoft.EntityFrameworkCore;

namespace CRUD.Controllers;

public class CategoryController : Controller
{
     private readonly ApplicationDbContext _context;

     public CategoryController(ApplicationDbContext context)
    {
        _context=context;
    }
    
    public IActionResult Create()
    {
        return View();
    }
    [HttpPost]
    public IActionResult Create(Category obj)
    {
        _context.Category.Add(obj);
       _context.SaveChanges();
         
        return RedirectToAction("Index");

    }
    public async Task<IActionResult>Index()
    {
        var categories= await _context.Category.ToListAsync();
        return View(categories);
    }

}
