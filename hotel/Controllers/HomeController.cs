using System;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using hotel.Models;
using System.Data.Entity;


namespace hotel.Controllers
{
    public class HomeController : Controller
    {
        private HotelDbContext db = new HotelDbContext();

        protected override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            base.OnActionExecuting(filterContext);

            if (Session["UserEmail"] != null)
            {
                var userEmail = Session["UserEmail"].ToString();
                var unreadCount = db.Messages.Count(m => m.UserEmail == userEmail);
                ViewBag.UnreadCount = unreadCount;
            }
            else
            {
                ViewBag.UnreadCount = 0;
            }
        }

        public ActionResult Index()
        {
            var derniersAvis = db.Commentaires.OrderByDescending(c => c.Date).Take(6).ToList();

            if (TempData["SuccessMessage"] != null)
            {
                ViewBag.SuccessMessage = TempData["SuccessMessage"];
            }

            return View(derniersAvis);
        }

        public ActionResult About()
        {
            ViewBag.Message = "En savoir plus sur notre hôtel et nos services.";
            return View();
        }

        public ActionResult Contact()
        {
            ViewBag.Message = "Contactez-nous pour toute question ou réservation.";
            return View();
        }

        public ActionResult Rooms()
        {
            var chambres = db.Chambres.ToList();
            return View(chambres);
        }

        public ActionResult Details(int id)
        {
            var chambre = db.Chambres.FirstOrDefault(c => c.Id == id);
            if (chambre == null)
            {
                TempData["ErrorMessage"] = "Chambre introuvable.";
                return RedirectToAction("Rooms");
            }
            return View(chambre);
        }

        [HttpGet]

        public ActionResult Reservation(int id)
        {
            if (Session["UserEmail"] == null)
            {
                Session["PreviousUrl"] = Url.Action("Reservation", "Home", new { id });
                TempData["ErrorMessage"] = "Vous devez être connecté pour faire une réservation.";
                return RedirectToAction("Login", "Account");
            }

            var chambre = db.Chambres.Find(id);
            if (chambre == null)
            {
                TempData["ErrorMessage"] = "Chambre introuvable.";
                return RedirectToAction("Rooms");
            }

            var reservation = new Reservations
            {
                ChambreId = chambre.Id,
                Chambre = chambre
            };

            return View(reservation);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult MakeReservation([Bind(Exclude = "UserEmail")] Reservations reservation)
        {
            if (Session["UserEmail"] == null)
            {
                TempData["ErrorMessage"] = "Vous devez être connecté pour faire une réservation.";
                return RedirectToAction("Login", "Account");
            }

            var chambre = db.Chambres.Find(reservation.ChambreId);
            if (chambre == null)
            {
                TempData["ErrorMessage"] = "Chambre introuvable.";
                return RedirectToAction("Rooms");
            }

            if (reservation.DateDebut < DateTime.Today)
            {
                ModelState.AddModelError("DateDebut", "La date de début ne peut pas être dans le passé.");
            }
            if (reservation.DateFin <= reservation.DateDebut)
            {
                ModelState.AddModelError("DateFin", "La date de fin doit être après la date de début.");
            }

            if (!ModelState.IsValid)
            {
                reservation.Chambre = chambre;
                return View("Reservation", reservation);
            }

            int nombreDeJours = (reservation.DateFin - reservation.DateDebut).Days;
            reservation.PrixTotal = (decimal)(chambre.Prix * nombreDeJours);

            reservation.UserEmail = Session["UserEmail"].ToString();
            reservation.Chambre = chambre;

            db.Reservations.Add(reservation);
            db.SaveChanges();

            TempData["SuccessMessage"] = "Votre réservation a été effectuée avec succès.";
            return RedirectToAction("Payment", new { reservationId = reservation.Id });
        }

        [HttpGet]
        public ActionResult Payment(int reservationId)
        {
            var reservation = db.Reservations.Find(reservationId);
            if (reservation == null)
            {
                TempData["ErrorMessage"] = "Réservation introuvable.";
                return RedirectToAction("MesReservations");
            }

            return View(reservation);
        }

        [HttpPost]
        public ActionResult ProcessPayment(int Id)
        {
            var reservation = db.Reservations.Find(Id);
            if (reservation == null)
            {
                TempData["ErrorMessage"] = "Réservation introuvable.";
                return RedirectToAction("MesReservations");
            }


            TempData["SuccessMessage"] = "Le paiement a été effectué avec succès.";

            return RedirectToAction("Confirmation", new { reservationId = Id });
        }

        public ActionResult Confirmation(int reservationId)
        {
            var reservation = db.Reservations.Find(reservationId);
            if (reservation == null)
            {
                TempData["ErrorMessage"] = "Réservation introuvable.";
                return RedirectToAction("MesReservations");
            }

            return View(reservation);
        }

        public ActionResult ConfirmationWithRedirect(int reservationId)
        {
            var reservation = db.Reservations.Find(reservationId);
            if (reservation == null)
            {
                TempData["ErrorMessage"] = "Réservation introuvable.";
                return RedirectToAction("MesReservations");
            }

            return View(reservation);
        }

        public ActionResult MesReservations()
        {
            if (Session["UserEmail"] == null)
            {
                TempData["ErrorMessage"] = "Vous devez être connecté pour voir vos réservations.";
                return RedirectToAction("Login", "Account");
            }

            var userEmail = Session["UserEmail"].ToString();

            var reservations = db.Reservations
                                 .Where(r => r.UserEmail == userEmail && r.Status == null)
                                 .ToList();

            if (!reservations.Any())
            {
                ViewBag.Message = "Vous n'avez aucune réservation en attente.";
            }

            return View(reservations);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteReservation(int id)
        {
            var reservation = db.Reservations.Find(id);
            if (reservation != null)
            {
                db.Reservations.Remove(reservation);
                db.SaveChanges();
                TempData["SuccessMessage"] = "La réservation a été supprimée avec succès.";
            }
            else
            {
                TempData["ErrorMessage"] = "La réservation n'a pas pu être supprimée.";
            }

            return RedirectToAction("MesReservations");
        }

        public ActionResult Avis()
        {
            return View(new Commentaire());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult SoumettreCommentaire(Commentaire commentaire)
        {
            commentaire.Date = DateTime.Now;

            if (ModelState.IsValid)
            {
                db.Commentaires.Add(commentaire);
                db.SaveChanges();
                TempData["SuccessMessage"] = "Merci pour votre avis !";
                return RedirectToAction("Index");
            }

            TempData["ErrorMessage"] = "Il y a eu un problème avec votre avis.";
            return View("Avis", commentaire);
        }
        public ActionResult Activites()
        {
            ViewBag.Message = "Découvrez nos activités passionnantes à l'hôtel.";
            return View();
        }

        public ActionResult Randonnee()
        {
            ViewBag.Message = "Découvrez nos circuits de randonnée en montagne.";
            return View();
        }

        public ActionResult Spa()
        {
            ViewBag.Message = "Profitez de notre spa et centre de bien-être pour vous détendre.";
            return View();
        }

        public ActionResult Yoga()
        {
            ViewBag.Message = "Rejoignez nos cours de yoga pour un moment de relaxation et d’équilibre.";
            return View();
        }

        public ActionResult ActivitesNautiques()
        {
            ViewBag.Message = "Découvrez nos activités nautiques : kayak, plongée et plus encore.";
            return View();
        }

        public ActionResult Diners()
        {
            ViewBag.Message = "Savourez nos dîners gastronomiques préparés par nos chefs étoilés.";
            return View();
        }

        public ActionResult Mails()
        {
            if (Session["UserEmail"] == null)
            {
                return RedirectToAction("Login", "Account");
            }

            var userEmail = Session["UserEmail"].ToString();
            var messages = db.Messages.Where(m => m.UserEmail == userEmail).ToList();

            return View(messages);
        }



        public ActionResult SetCookiePreference(string preference)
        {
            HttpCookie cookiePreference = new HttpCookie("CookieConsent");
            cookiePreference.Value = preference;
            cookiePreference.Expires = DateTime.Now.AddYears(1);
            Response.Cookies.Add(cookiePreference);

            if (preference == "accept")
            {
                HttpCookie userCookie = new HttpCookie("UserPreferences");
                userCookie.Value = "Langue=fr;Theme=Sombre";
                userCookie.Expires = DateTime.Now.AddDays(7);
                Response.Cookies.Add(userCookie);
            }

            return Json(new { success = true });
        }

        public ActionResult GetCookie()
        {
            HttpCookie cookieConsent = Request.Cookies["CookieConsent"];
            if (cookieConsent != null && cookieConsent.Value == "accept")
            {
                HttpCookie myCookie = Request.Cookies["UserPreferences"];
                if (myCookie != null)
                {
                    string preferences = myCookie.Value;
                    ViewBag.Message = "Préférences utilisateur : " + preferences;
                }
                else
                {
                    ViewBag.Message = "Le cookie des préférences n'existe pas.";
                }
            }
            else
            {
                ViewBag.Message = "Les cookies ne sont pas acceptés ou le cookie n'existe pas.";
            }

            return View("Index");
        }

        public ActionResult CookiesPolicy()
        {
            return View();
        }


        public ActionResult DeleteCookie()
        {
            if (Request.Cookies["UserPreferences"] != null)
            {
                HttpCookie userCookie = new HttpCookie("UserPreferences");
                userCookie.Expires = DateTime.Now.AddDays(-1);
                Response.Cookies.Add(userCookie);
            }

            if (Request.Cookies["CookieConsent"] != null)
            {
                HttpCookie consentCookie = new HttpCookie("CookieConsent");
                consentCookie.Expires = DateTime.Now.AddDays(-1);
                Response.Cookies.Add(consentCookie);
            }


            ViewBag.Message = "Cookies supprimés avec succès.";
            return View("Index");
        }
        public ActionResult CancelPayment()
        {
            return View();
        }

        public ActionResult EditReservation(int id)
        {
            var reservation = db.Reservations.Include(r => r.Chambre).FirstOrDefault(r => r.Id == id);
            if (reservation == null)
            {
                return HttpNotFound();
            }

            ViewBag.Chambres = db.Chambres.ToList();

            return View(reservation);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult EditReservation(Reservations reservation)
        {
            if (ModelState.IsValid)
            {
                var existingReservation = db.Reservations.Find(reservation.Id);

                if (existingReservation == null)
                {
                    return HttpNotFound();
                }

                existingReservation.NomClient = reservation.NomClient;
                existingReservation.PrenomClient = reservation.PrenomClient;
                existingReservation.DateNaissance = reservation.DateNaissance < new DateTime(1753, 1, 1) ? new DateTime(1753, 1, 1) : reservation.DateNaissance;
                existingReservation.Adresse = reservation.Adresse;
                existingReservation.PrixTotal = reservation.PrixTotal;

                db.SaveChanges();

                TempData["Message"] = "La réservation a été modifiée avec succès.";
                return RedirectToAction("MesReservations");
            }

            ViewBag.Chambres = db.Chambres.ToList();
            return View(reservation);
        }

        public ActionResult CancelReservation(int id)
        {
            var reservation = db.Reservations.Include(r => r.Chambre).FirstOrDefault(r => r.Id == id);
            if (reservation == null)
            {
                TempData["ErrorMessage"] = "Réservation introuvable.";
                return RedirectToAction("MesReservations");
            }

            return View(reservation);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult ConfirmCancelReservation(int id)
        {
            var reservation = db.Reservations.Find(id);
            if (reservation != null)
            {
                reservation.Status = "Cancelled";
                db.SaveChanges();

                TempData["Message"] = "Réservation annulée avec succès.";
            }
            else
            {
                TempData["ErrorMessage"] = "Réservation introuvable.";
            }

            return RedirectToAction("MesReservations");
        }
        public ActionResult MyReservations()
        {
            if (Session["UserEmail"] == null)
            {
                TempData["ErrorMessage"] = "Vous devez être connecté pour voir votre historique de réservations.";
                return RedirectToAction("Login", "Account");
            }

            var userEmail = Session["UserEmail"].ToString();

            var reservations = db.Reservations
                                 .Include(r => r.Chambre)
                                 .Where(r => r.UserEmail == userEmail)
                                 .OrderByDescending(r => r.DateDebut)
                                 .ToList();

            return View(reservations);
        }


    }
}