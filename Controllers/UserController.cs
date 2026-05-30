using Microsoft.AspNetCore.Mvc;
using UserCrud.Data;
using UserCrud.Models;

namespace UserCrud.Controllers
{
    public class UserController : Controller
    {
        ApplicationDbContext context = new ApplicationDbContext();

        public IActionResult Index()
        {
            var users = context.Users.ToList();
            return View("Index",users);
        }
        public IActionResult Create()
        {
         
            return View("Create",new User());
        }
        public IActionResult Store(User request)
        {
            if(!ModelState.IsValid)
            {
                return View("Create", request);
            }
            context.Users.Add(request);
            context.SaveChanges();

            return RedirectToAction("Index");

        }
         public IActionResult Details(int id)
        {
            var user = context.Users.Find(id);
            if (user == null)
            {
                return RedirectToAction("Index");
            }

            return View("Details", user);
        }
        public IActionResult Remove(int id)
        {
            var user = context.Users.Find(id);
            if (user == null)
            {
                return RedirectToAction("Index");
            }
            context.Users.Remove(user);
            context.SaveChanges();
            return RedirectToAction("Index") ;
        }
        public IActionResult Edit(int id)
        {
            var user = context.Users.Find(id);
            if( user == null)
            {
                return RedirectToAction("Index");
            }
            return View("Edit", user);
        }
        public IActionResult Update(User request)
        {
            context.Users.Update(request);
            context.SaveChanges();
            return RedirectToAction("Index");
        }
    }
}
