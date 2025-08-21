using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using System.Web.Mvc;
using hotel.Models;

namespace hotel.Controllers
{
    public class AdminController : Controller
    {
        private HotelDbContext db = new HotelDbContext();
        private static readonly object _lock = new object();

        protected override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            ViewBag.Layout = "~/Views/Shared/_AdminLayout.cshtml";
            base.OnActionExecuting(filterContext);
        }

        public ActionResult Home()
        {
            if (Session["UserRole"] != null && Session["UserRole"].ToString() == "Admin")
            {
                var totalReservations = db.Reservations.Count();
                var totalClients = db.Users.Count(u => u.Role == "User");
                var totalRooms = db.Chambres.Count();
                var statsViewModel = new StatisticsViewModel
                {
                    TotalReservations = totalReservations,
                    TotalClients = totalClients,
                    TotalRooms = totalRooms
                };

                return View(statsViewModel); 
            }
            else
            {
                return RedirectToAction("Index", "Home");
            }
        }

        public ActionResult Index(string searchTerm, string sortBy)
        {
            if (Session["UserRole"] != null && Session["UserRole"].ToString() == "Admin")
            {
                var chambres = db.Chambres.AsQueryable();

                if (!string.IsNullOrEmpty(searchTerm))
                {
                    if (sortBy == "price" && double.TryParse(searchTerm, out double searchPrice))
                    {

                        chambres = chambres.Where(c => c.Prix == searchPrice);
                    }
                    else
                    {

                        chambres = chambres.Where(c => c.Nom.Contains(searchTerm) || c.Description.Contains(searchTerm));
                    }
                }

                switch (sortBy)
                {
                    case "price":
                        chambres = chambres.OrderBy(c => c.Prix);
                        break;
                    case "name":
                        chambres = chambres.OrderBy(c => c.Nom);
                        break;
                    case "accommodation":
                        chambres = chambres.OrderBy(c => c.Description);
                        break;
                    default:
                        chambres = chambres.OrderBy(c => c.Id);
                        break;
                }

                var chambresList = chambres.ToList();

                var chambresViewModel = chambresList.Select(c => new ChambreViewModel
                {
                    Id = c.Id,
                    Nom = c.Nom,
                    Description = c.Description,
                    Prix = (decimal)c.Prix, 
                    ImageUrl = c.ImageUrl
                }).ToList();

                return View(chambresViewModel);
            }
            else
            {
                return RedirectToAction("Index", "Home");
            }
        }


        public ActionResult Create()
        {
            if (Session["UserRole"] != null && Session["UserRole"].ToString() == "Admin")
            {
                return View();
            }
            return RedirectToAction("Index", "Home");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(ChambreViewModel model)
        {
            if (Session["UserRole"] != null && Session["UserRole"].ToString() == "Admin")
            {
                if (ModelState.IsValid)
                {
                    if (model.ImageFile != null && model.ImageFile.ContentLength > 0)
                    {
                        string fileName = Path.GetFileName(model.ImageFile.FileName);
                        string imagePath = Path.Combine(Server.MapPath("~/Content/images/"), fileName);
                        model.ImageFile.SaveAs(imagePath);
                        model.ImageUrl = "/Content/images/" + fileName;
                    }

                    var chambre = new Chambre
                    {
                        Nom = model.Nom,
                        Description = model.Description,
                        Prix = (double)model.Prix,
                        ImageUrl = model.ImageUrl
                    };

                    db.Chambres.Add(chambre);
                    db.SaveChanges();
                    TempData["SuccessMessage"] = "Chambre créée avec succès.";
                    return RedirectToAction("Index");
                }
                return View(model);
            }
            return RedirectToAction("Index", "Home");
        }


        public ActionResult Edit(int? id)
        {
            if (Session["UserRole"] != null && Session["UserRole"].ToString() == "Admin")
            {
                if (id == null)
                {
                    return new HttpStatusCodeResult(System.Net.HttpStatusCode.BadRequest);
                }
                Chambre chambre = db.Chambres.Find(id);
                if (chambre == null)
                {
                    return HttpNotFound();
                }

                var chambreViewModel = new ChambreViewModel
                {
                    Id = chambre.Id,
                    Nom = chambre.Nom,
                    Description = chambre.Description,
                    Prix = (decimal)chambre.Prix,
                    ImageUrl = chambre.ImageUrl
                };

                return View(chambreViewModel);
            }
            return RedirectToAction("Index", "Home");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(ChambreViewModel model)
        {
            if (Session["UserRole"] != null && Session["UserRole"].ToString() == "Admin")
            {
                if (ModelState.IsValid)
                {
                    var chambre = db.Chambres.Find(model.Id);
                    if (chambre == null)
                    {
                        return HttpNotFound();
                    }

                    chambre.Nom = model.Nom;
                    chambre.Description = model.Description;
                    chambre.Prix = (double)model.Prix;

                    if (model.ImageFile != null && model.ImageFile.ContentLength > 0)
                    {
                        if (!string.IsNullOrEmpty(chambre.ImageUrl))
                        {
                            string oldImagePath = Server.MapPath(chambre.ImageUrl);
                            if (System.IO.File.Exists(oldImagePath))
                            {
                                System.IO.File.Delete(oldImagePath);
                            }
                        }

                        string fileName = Path.GetFileName(model.ImageFile.FileName);
                        string imagePath = Path.Combine(Server.MapPath("~/Content/images/"), fileName);
                        model.ImageFile.SaveAs(imagePath);
                        chambre.ImageUrl = "/Content/images/" + fileName;
                    }

                    db.Entry(chambre).State = System.Data.Entity.EntityState.Modified;
                    db.SaveChanges();
                    TempData["SuccessMessage"] = "Chambre modifiée avec succès.";
                    return RedirectToAction("Index");
                }
                return View(model);
            }
            return RedirectToAction("Index", "Home");
        }

        public ActionResult Delete(int? id)
        {
            if (Session["UserRole"] != null && Session["UserRole"].ToString() == "Admin")
            {
                if (id == null)
                {
                    return new HttpStatusCodeResult(System.Net.HttpStatusCode.BadRequest);
                }

                var chambre = db.Chambres.Find(id);
                if (chambre == null)
                {
                    return HttpNotFound();
                }

                return View(chambre); 
            }
            return RedirectToAction("Index", "Home");
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            if (Session["UserRole"] != null && Session["UserRole"].ToString() == "Admin")
            {
                var chambre = db.Chambres.Find(id);
                if (chambre == null)
                {
                    return HttpNotFound();
                }

                if (!string.IsNullOrEmpty(chambre.ImageUrl))
                {
                    string imagePath = Server.MapPath(chambre.ImageUrl);
                    if (System.IO.File.Exists(imagePath))
                    {
                        System.IO.File.Delete(imagePath);
                    }
                }

                db.Chambres.Remove(chambre);
                db.SaveChanges();
                TempData["SuccessMessage"] = "Chambre supprimée avec succès.";
                return RedirectToAction("Index");
            }
            return RedirectToAction("Index", "Home");
        }


        public ActionResult Users(string searchTerm)
        {
            if (Session["UserRole"] != null && Session["UserRole"].ToString() == "Admin")
            {
                List<User> users = null;

                Thread thread = new Thread(() =>
                {
                    lock (_lock)
                    {
                        var query = db.Users.AsQueryable();

                        if (!string.IsNullOrEmpty(searchTerm))
                        {
                            query = query.Where(u => u.Nom.Contains(searchTerm) ||
                                                     u.Email.Contains(searchTerm) ||
                                                     u.Id.ToString().Contains(searchTerm));
                        }

                        users = query.ToList();
                    }
                });

                thread.Start();
                thread.Join();

                return View(users);
            }
            else
            {
                return RedirectToAction("Index", "Home");
            }
        }


        public ActionResult Reservations()
        {
            if (Session["UserRole"] != null && Session["UserRole"].ToString() == "Admin")
            {
                var reservations = db.Reservations
                                     .Include("Chambre")
                                   
                                     .ToList();

                return View(reservations);
            }
            else
            {
                return RedirectToAction("Index", "Home");
            }
        }


        public ActionResult DeleteUser(int? id)
        {
            if (Session["UserRole"] != null && Session["UserRole"].ToString() == "Admin")
            {
                if (id == null)
                {
                    return new HttpStatusCodeResult(System.Net.HttpStatusCode.BadRequest);
                }

                var user = db.Users.Find(id);
                if (user == null)
                {
                    return HttpNotFound();
                }

                return View(user); 
            }
            return RedirectToAction("Index", "Home");
        }


        [HttpPost, ActionName("DeleteUser")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteUserConfirmed(int id)
        {
            if (Session["UserRole"] != null && Session["UserRole"].ToString() == "Admin")
            {
                var user = db.Users.Find(id);
                if (user == null)
                {
                    return HttpNotFound();
                }

                db.Users.Remove(user);
                db.SaveChanges();
                TempData["SuccessMessage"] = "Utilisateur supprimé avec succès.";
                return RedirectToAction("Users"); 
            }
            return RedirectToAction("Index", "Home");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult ChangeUserRole(int id, string role)
        {
            if (Session["UserRole"] != null && Session["UserRole"].ToString() == "Admin")
            {
                var user = db.Users.Find(id);
                if (user == null)
                {
                    return HttpNotFound();
                }

                user.Role = role;
                db.Entry(user).State = System.Data.Entity.EntityState.Modified;
                db.SaveChanges();

                TempData["SuccessMessage"] = "Le rôle de l'utilisateur a été modifié avec succès.";
                return RedirectToAction("Users");
            }

            return RedirectToAction("Index", "Home");
        }


        public ActionResult ConfirmerReservation(int id)
        {
            if (Session["UserRole"] != null && Session["UserRole"].ToString() == "Admin")
            {
                var reservation = db.Reservations.Find(id);
                if (reservation == null)
                {
                    TempData["ErrorMessage"] = "La réservation n'a pas été trouvée.";
                    return RedirectToAction("Reservations");
                }

                var message = new hotel.Models.Message
                {
                    UserEmail = reservation.UserEmail,
                    Subject = "Confirmation de votre réservation",
                    Body = $"Bonjour {reservation.NomClient},\n\nVotre réservation pour la chambre {reservation.Chambre.Nom} a été confirmée du {reservation.DateDebut.ToString("dd/MM/yyyy")} au {reservation.DateFin.ToString("dd/MM/yyyy")}.\n\nMerci de votre confiance.",
                    DateSent = DateTime.Now
                };


                db.Messages.Add(message);

                reservation.Status = "Accepted";
                db.SaveChanges();

                TempData["SuccessMessage"] = "La réservation a été confirmée et un message a été envoyé à l'utilisateur.";
                return RedirectToAction("Reservations");
            }

            return RedirectToAction("Index", "Home");
        }

        public ActionResult DeleteReservation(int? id)
        {
            if (Session["UserRole"] != null && Session["UserRole"].ToString() == "Admin")
            {
                if (id == null)
                {
                    return new HttpStatusCodeResult(System.Net.HttpStatusCode.BadRequest);
                }

                var reservation = db.Reservations.Find(id);
                if (reservation == null)
                {
                    TempData["ErrorMessage"] = "La réservation n'a pas été trouvée.";
                    return RedirectToAction("Reservations");
                }

                return View(reservation);
            }
            return RedirectToAction("Index", "Home");
        }

        [HttpPost, ActionName("DeleteReservation")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteReservationConfirmed(int id)
        {
            if (Session["UserRole"] != null && Session["UserRole"].ToString() == "Admin")
            {
                var reservation = db.Reservations.Find(id);
                if (reservation == null)
                {
                    TempData["ErrorMessage"] = "La réservation n'a pas été trouvée.";
                    return RedirectToAction("Reservations");
                }

                var message = new hotel.Models.Message
                {
                    UserEmail = reservation.UserEmail,
                    Subject = "Annulation de votre réservation",
                    Body = $"Bonjour {reservation.NomClient},\n\nNous sommes désolés de vous informer que votre réservation pour la chambre {reservation.Chambre.Nom} du {reservation.DateDebut.ToString("dd/MM/yyyy")} au {reservation.DateFin.ToString("dd/MM/yyyy")} a été annulée.\n\nNous vous présentons nos excuses pour ce désagrément et restons à votre disposition pour toute autre demande.",
                    DateSent = DateTime.Now
                };
                db.Messages.Add(message);

                reservation.Status = "Rejected";

                db.SaveChanges();

                TempData["SuccessMessage"] = "La réservation a été mise à jour avec le statut 'Rejected' et un message d'excuse a été envoyé à l'utilisateur.";
                return RedirectToAction("Reservations");
            }
            return RedirectToAction("Index", "Home");
        }

        public ActionResult AfficherReservations()
        {
            if (Session["UserRole"] != null && Session["UserRole"].ToString() == "Admin")
            {

                var reservations = db.Reservations
                                     .Where(r => r.Status != "Accepted" && r.Status != "Rejected" && r.Status != "Cancelled")
                                     .ToList();

                return View(reservations);
            }

            return RedirectToAction("Index", "Home");
        }




        public ActionResult Statistics()
        {
            if (Session["UserRole"] != null && Session["UserRole"].ToString() == "Admin")
            {
                var totalReservations = db.Reservations.Count();
                var totalClients = db.Users.Count(u => u.Role == "User");
                var totalRooms = db.Chambres.Count();

                var statsViewModel = new StatisticsViewModel
                {
                    TotalReservations = totalReservations,
                    TotalClients = totalClients,
                    TotalRooms = totalRooms
                };

                return View(statsViewModel);
            }
            else
            {
                return RedirectToAction("Index", "Home");
            }
        }





    }
}
