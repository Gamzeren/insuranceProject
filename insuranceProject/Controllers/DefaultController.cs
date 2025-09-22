using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using insuranceProject.Models.DataModels;

namespace insuranceProject.Controllers
{
    public class DefaultController : Controller
    {
        SigortaProjectDbEntities db= new SigortaProjectDbEntities();
        public ActionResult Index()
        {
            return View();
        }
        public PartialViewResult HeadPartial()
        {
            return PartialView();
        }
        public PartialViewResult HeaderPartial()
        {
            return PartialView();
        }
        public PartialViewResult NavbarPartial()
        {
            return PartialView();
        }
        public PartialViewResult SearchPartial()
        {
            return PartialView();
        }
        public PartialViewResult SliderPartial()
        {
            return PartialView();
        }
        public PartialViewResult FeaturePartial()
        {
            var FeatureList=db.TblFeature.ToList();
            return PartialView(FeatureList);
        }
        public PartialViewResult AboutPartial()
        {
            var AboutList=db.TblAbout.ToList();
            return PartialView(AboutList);
        }
        public PartialViewResult ServicePartial()
        {
            var services = db.TblService
                      .OrderBy(x => x.ServiceId)
                      .Take(4)
                      .ToList();

            return PartialView(services);
        }
        public PartialViewResult QuestionsPartial()
        {
            var QuestionsList=db.TblQuestions.ToList();
            return PartialView(QuestionsList);
        }
        public PartialViewResult EmployeePartial()
        {
            var EmployeeList=db.TblEmployee.ToList();
            return PartialView(EmployeeList);
        }
        public PartialViewResult TestimonialPartial()
        {
            var TestimonialList=db.TblTestimonial.ToList();
            return PartialView(TestimonialList);
        }
        public PartialViewResult FooterPartial()
        {
            return PartialView();
        }
        public PartialViewResult ScriptsPartial()
        {
            return PartialView();
        }

        public ActionResult ChangeLanguage(string lang)
        {
            HttpCookie cookie = new HttpCookie("lang", lang);
            cookie.Expires = DateTime.Now.AddYears(1);
            Response.Cookies.Add(cookie);

            return Redirect(Request.UrlReferrer.ToString()); // geldigi sayfaya geri döner
        }
    }
}