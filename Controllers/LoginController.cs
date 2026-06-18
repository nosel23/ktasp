using kthp.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace kthp.Controllers
{
    public class LoginController : Controller
    {
        // GET: Login

        NhanVienContext db = new NhanVienContext();
        public ActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public ActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public ActionResult Login(string username, string password)
        {
            var user = db.Accouts.SingleOrDefault(acc => acc.username == username && acc.password == password);
            if (user == null)
            {
                ViewBag.msg = "Sai ten dang nhap hoac mat khau";
                return View();
            }
            else
            {
                Session["username"] = username;
                return RedirectToAction("Index", "Management");
            }
        }

        public ActionResult Logout()
        {
            Session.Abandon();
            return RedirectToAction("Index", "Management");
        }
    }
}