using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;
using insuranceProject.Models.DataModels;
using insuranceProject.Services;

namespace insuranceProject.Controllers
{
    public class QuestionsController : Controller
    {
        SigortaProjectDbEntities db = new SigortaProjectDbEntities();
        public ActionResult Index()
        {
            var questions = db.TblQuestions.ToList();
            return View(questions);
        }

        public ActionResult CreateQuestions()
        {
            return View();
        }
        [HttpPost]
        public ActionResult CreateQuestions(string Question, string Answer)
        {
            if (!string.IsNullOrEmpty(Question) && !string.IsNullOrEmpty(Answer))
            {
                var q = new TblQuestions
                {
                    QuestionsTitle = Question, // title için Question’ı kullanıyorum
                    QuestionsFaq = Question,
                    QuestionsAnswer = Answer
                };
                db.TblQuestions.Add(q);
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            TempData["Error"] = "Soru ve cevap boş olamaz.";
            return View();
        }

        // AI ile soru üret
        [HttpPost]
        public async Task<ActionResult> GenerateQuestion(string prompt)
        {
            var ai = new OpenRouterService();
            var question = await ai.GenerateQuestionAsync(prompt);
            return Json(new { question });
        }

        // AI ile cevap üret
        [HttpPost]
        public async Task<ActionResult> GenerateAnswer(string question)
        {
            var ai = new OpenRouterService();
            var answer = await ai.GenerateAnswerAsync(question);
            return Json(new { answer });
        }

    }
}