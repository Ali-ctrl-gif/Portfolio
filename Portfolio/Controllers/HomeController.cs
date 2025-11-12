using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Portfolio.Models;

namespace Portfolio.Controllers
{
    public class HomeController : Controller
    {
        private readonly List<MyPortfolio> _portfolios = new List<MyPortfolio>
        {
            new () { Id = 1 , Image = "01.jpg" , Title = "Katana" ,
                Description = "این اولین پروژه من بود" },

            new () { Id = 2 , Image = "02.jpg" , Title = "پیام رسان" , 
                Description = "پیام رسان اختصاصی گروه برنامه نویسان" },

            new () { Id = 3 , Image = "03.jpg" , Title = "شبکه اجتماعی" ,
                Description = "شبکه اجتماعی ملی در راستای حمایت از تولید ملی" },

            new () { Id = 4 , Image = "04.jpg" , Title = "درخواست غذا" , 
                Description = "اپلیکیشن درخواست آنلاین غذای نیمه آماده و آماده طبخ" }
        };

        public IActionResult Index()
        {
            ViewData["Titletext"] ="به سایت شخصی سید علی اصغر حسینی خوش آمدید";
            ViewBag.HeadingText = " این سایت به جهت معرفی من به مشتریان و کسانی که میخواهند از خدمات سایت بهره مند شوند طراحی و پیاده سازی شده است .";

            return View(_portfolios);
        }

        public IActionResult Contact()
        {
            Contact contact = new Contact()
            {
                Email = "Mirpasha8597@gmail.com",
                Mobile = "09122020220",
                Github = "crl_gif_bi_aklllo"
            };
            return View(contact);
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
