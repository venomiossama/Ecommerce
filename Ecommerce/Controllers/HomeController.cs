using Ecommerce.Data;
using Ecommerce.Models;
using Ecommerce.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;
namespace Ecommerce.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context = new ApplicationDbContext();
        public IActionResult Index(FilterProductVM filter)
        {
            var products = _context.Products.AsQueryable();
            products = products.Include(p=>p.Category);
            if (filter.ProductName != null)
            {
                products = products.Where(p => p.Name.Contains(filter.ProductName));
            }
            if (filter.MinPrice > 0)
            {
                products = products.Where(p => p.Price >= filter.MinPrice);
            }
            if (filter.MaxPrice > 0)
            {
                products = products.Where(p => p.Price <= filter.MaxPrice);
            }
            if (filter.CategoryId > 0)
            {
                products = products.Where(p => p.CategoryId == filter.CategoryId);
            }
            if (filter.BrandId > 0)
            {
                products = products.Where(p => p.BrandId == filter.BrandId);
            }
            if (filter.IsHot)
            {
                products = products.Where(p => p.Discount > 40);
            }
            ViewBag.Categories = _context.Categories.ToList();
            ViewBag.Brands = _context.Brands.ToList();

            ViewBag.TotalPages = Math.Ceiling(products.Count() * 1.0 / 8) ;
            products = products.Skip((filter.Page - 1) * 8).Take(8);
            return View(products.AsEnumerable());
        }

        public IActionResult Privacy()
        {
            return View();
        }
        public ViewResult Welcome()
        {
            return View();
        }
        public ViewResult PersonalInfo()
        {
            var personsInDn = new List<Person>()
            {
                new Person(){Id = 1 , Name="Ahmed" , Adress = "Cairo" , Salary = 100000},
                new Person(){Id = 2 , Name="Aya" , Adress = "Giza" , Salary = 10000},
                new Person(){Id = 3 , Name="Ali" , Adress = "Alex" , Salary = 5000},
            };
            var persons = personsInDn.Where(p =>p.Salary>=10000);
            var Count = personsInDn.Count();
            return View(new PersonVM
            {
                Persons = personsInDn ,
                Count = Count

            });
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
