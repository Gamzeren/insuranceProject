using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using insuranceProject.Models.DataModels;

namespace insuranceProject.Controllers
{
    public class TestimonialController : Controller
    {
        SigortaProjectDbEntities db = new SigortaProjectDbEntities();
        public ActionResult Index()
        {
            var values=db.TblTestimonial.ToList();
            return View(values);
        }
    }
}