using System;
using System.IO;
using System.Linq;
using System.Web.Mvc;
using System.Web.Security;
using hotel.Models;
using iTextSharp.text;
using iTextSharp.text.pdf;
using iTextSharp.text.pdf.draw;

namespace hotel.Controllers
{
    public class AccountController : Controller
    {
        private HotelDbContext db = new HotelDbContext();


        public ActionResult Register()
        {
            return View();
        }

   
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Register(User model)
        {
            if (ModelState.IsValid)
            {
                if (db.Users.Any(u => u.Email == model.Email))
                {
                    TempData["ErrorMessage"] = "Cet email est déjà utilisé.";
                    return View(model);
                }

                if (string.IsNullOrEmpty(model.MotDePasse))
                {
                    TempData["ErrorMessage"] = "Le mot de passe ne peut pas être vide.";
                    return View(model);
                }

                model.PasswordHash = HashPassword(model.MotDePasse);
                model.DateInscription = DateTime.Now;
                model.Role = "User";

                db.Users.Add(model);
                db.SaveChanges();

                TempData["SuccessMessage"] = "Inscription réussie ! Vous pouvez maintenant vous connecter.";
                return RedirectToAction("Login");
            }

            TempData["ErrorMessage"] = "Erreur lors de l'inscription.";
            return View(model);
        }

        public ActionResult Login()
        {
            return View(new LoginViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Login(LoginViewModel model)
        {
            if (ModelState.IsValid)
            {
                var user = db.Users.FirstOrDefault(u => u.Email == model.LoginEmail);

                if (user != null && !string.IsNullOrEmpty(model.LoginPassword) && VerifyPassword(model.LoginPassword, user.PasswordHash))
                {
                    FormsAuthentication.SetAuthCookie(user.Email, model.RememberMe);

                    Session["UserEmail"] = user.Email;
                    Session["UserRole"] = user.Role;

                    TempData["SuccessMessage"] = "Connexion réussie. Bienvenue !";

                    if (Session["PreviousUrl"] != null)
                    {
                        string previousUrl = Session["PreviousUrl"].ToString();
                        Session.Remove("PreviousUrl"); 
                        return Redirect(previousUrl);
                    }


                    if (user.Role == "Admin")
                    {
                        return RedirectToAction("Index", "Admin");
                    }
                    else
                    {
                        return RedirectToAction("Index", "Home");
                    }
                }

                TempData["ErrorMessage"] = "L'email ou le mot de passe est incorrect.";
            }

            return View(model);
        }

        public ActionResult Logout()
        {
            Session["UserEmail"] = null;
            Session["UserRole"] = null;
            FormsAuthentication.SignOut();

            TempData["SuccessMessage"] = "Vous êtes déconnecté.";
            return RedirectToAction("Login");
        }

        public ActionResult Mails()
        {
            if (Session["UserEmail"] != null)
            {
                var userEmail = Session["UserEmail"].ToString();
                var messages = db.Messages.Where(m => m.UserEmail == userEmail).OrderByDescending(m => m.DateSent).ToList();

                return View(messages);
            }
            else
            {
                TempData["ErrorMessage"] = "Vous devez être connecté pour consulter vos messages.";
                return RedirectToAction("Login", "Account");
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteMessage(int id)
        {
            string userEmail = Session["UserEmail"]?.ToString();
            if (userEmail == null)
            {
                TempData["ErrorMessage"] = "Vous devez être connecté pour accéder à vos messages.";
                return RedirectToAction("Login");
            }

            var message = db.Messages.FirstOrDefault(m => m.Id == id && m.UserEmail == userEmail);
            if (message != null)
            {
                db.Messages.Remove(message);
                db.SaveChanges();
                TempData["SuccessMessage"] = "Le message a été supprimé avec succès.";
            }
            else
            {
                TempData["ErrorMessage"] = "Le message n'a pas pu être trouvé ou ne vous appartient pas.";
            }

            return RedirectToAction("Mails");
        }

        public ActionResult DownloadConfirmation(int id)
        {
            var message = db.Messages.FirstOrDefault(m => m.Id == id);
            if (message == null)
            {
                TempData["ErrorMessage"] = "Le message n'a pas été trouvé.";
                return RedirectToAction("Mails");
            }

            MemoryStream stream = new MemoryStream();
            Document pdfDoc = new Document(PageSize.A4, 50, 50, 80, 50);
            PdfWriter writer = PdfWriter.GetInstance(pdfDoc, stream);
            writer.CloseStream = false;

            try
            {
                pdfDoc.Open();

                string imagePath = Server.MapPath("~/Content/images/logo_h.png");
                if (System.IO.File.Exists(imagePath))
                {
                    iTextSharp.text.Image logo = iTextSharp.text.Image.GetInstance(imagePath);
                    logo.ScaleToFit(100f, 100f);
                    logo.Alignment = iTextSharp.text.Image.ALIGN_CENTER;
                    pdfDoc.Add(logo);
                }

                Paragraph hotelHeader = new Paragraph("LOREM IPSUM", new Font(Font.FontFamily.TIMES_ROMAN, 28, Font.BOLD, BaseColor.DARK_GRAY))
                {
                    Alignment = Element.ALIGN_CENTER,
                    SpacingAfter = 10f
                };
                pdfDoc.Add(hotelHeader);

                Paragraph contactInfo = new Paragraph("Via Tammariella, (123) 45 678 890, LOREMIPSUM@gmail.com", new Font(Font.FontFamily.TIMES_ROMAN, 12, Font.NORMAL, BaseColor.GRAY))
                {
                    Alignment = Element.ALIGN_CENTER,
                    SpacingAfter = 20f
                };
                pdfDoc.Add(contactInfo);

                pdfDoc.Add(new Paragraph("\n"));

                LineSeparator lineSeparator = new LineSeparator(1f, 100f, BaseColor.LIGHT_GRAY, Element.ALIGN_CENTER, -2);
                pdfDoc.Add(new Chunk(lineSeparator));
                pdfDoc.Add(new Paragraph("\n"));

                Paragraph subjectHeader = new Paragraph("Objet :", new Font(Font.FontFamily.TIMES_ROMAN, 14, Font.BOLD, BaseColor.BLACK))
                {
                    SpacingAfter = 5f
                };
                pdfDoc.Add(subjectHeader);

                Paragraph subjectContent = new Paragraph(message.Subject, new Font(Font.FontFamily.TIMES_ROMAN, 12, Font.NORMAL, BaseColor.BLACK))
                {
                    SpacingAfter = 15f
                };
                pdfDoc.Add(subjectContent);

                Paragraph dateHeader = new Paragraph("Date :", new Font(Font.FontFamily.TIMES_ROMAN, 14, Font.BOLD, BaseColor.BLACK))
                {
                    SpacingAfter = 5f
                };
                pdfDoc.Add(dateHeader);

                Paragraph dateContent = new Paragraph(message.DateSent.ToString("dd/MM/yyyy HH:mm"), new Font(Font.FontFamily.TIMES_ROMAN, 12, Font.NORMAL, BaseColor.BLACK))
                {
                    SpacingAfter = 15f
                };
                pdfDoc.Add(dateContent);

                Paragraph contentHeader = new Paragraph("Contenu :", new Font(Font.FontFamily.TIMES_ROMAN, 14, Font.BOLD, BaseColor.BLACK))
                {
                    SpacingAfter = 5f
                };
                pdfDoc.Add(contentHeader);

                Paragraph contentBody = new Paragraph(message.Body, new Font(Font.FontFamily.TIMES_ROMAN, 12, Font.NORMAL, BaseColor.BLACK))
                {
                    SpacingAfter = 20f
                };
                pdfDoc.Add(contentBody);

                Paragraph footer = new Paragraph("Merci de nous avoir choisis. Nous restons à votre disposition pour toute question.", new Font(Font.FontFamily.TIMES_ROMAN, 12, Font.ITALIC, BaseColor.GRAY))
                {
                    Alignment = Element.ALIGN_CENTER,
                    SpacingBefore = 30f
                };
                pdfDoc.Add(footer);
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Erreur lors de la génération du PDF : {ex.Message}";
                return RedirectToAction("Mails");
            }
            finally
            {
                pdfDoc.Close();
            }

            stream.Position = 0;
            return File(stream, "application/pdf", "Confirmation_Message.pdf");
        }
        private string HashPassword(string password)
        {
            if (string.IsNullOrWhiteSpace(password))
            {
                throw new ArgumentNullException(nameof(password), "Le mot de passe ne peut pas être nul ou vide.");
            }

            return Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes(password));
        }

        private bool VerifyPassword(string enteredPassword, string storedPasswordHash)
        {
            if (string.IsNullOrWhiteSpace(enteredPassword) || string.IsNullOrWhiteSpace(storedPasswordHash))
            {
                return false;
            }

            return storedPasswordHash == HashPassword(enteredPassword);
        }


        public ActionResult Profil()
        {
            if (Session["UserEmail"] == null)
            {
                TempData["ErrorMessage"] = "Vous devez être connecté pour accéder à votre profil.";
                return RedirectToAction("Login");
            }

            string userEmail = Session["UserEmail"].ToString();
            var user = db.Users.FirstOrDefault(u => u.Email == userEmail);

            if (user == null)
            {
                TempData["ErrorMessage"] = "Utilisateur introuvable.";
                return RedirectToAction("Login");
            }

            return View(user); 
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult ChangePassword(string ancienMotDePasse, string nouveauMotDePasse, string confirmerMotDePasse)
        {
            if (Session["UserEmail"] == null)
            {
                TempData["ErrorMessage"] = "Vous devez être connecté pour modifier votre mot de passe.";
                return RedirectToAction("Login");
            }

            string userEmail = Session["UserEmail"].ToString();
            var user = db.Users.FirstOrDefault(u => u.Email == userEmail);

            if (user == null || !VerifyPassword(ancienMotDePasse, user.PasswordHash))
            {
                TempData["ErrorMessage"] = "Le mot de passe actuel est incorrect.";
                return RedirectToAction("Profil");
            }

            if (nouveauMotDePasse != confirmerMotDePasse)
            {
                TempData["ErrorMessage"] = "Les mots de passe ne correspondent pas.";
                return RedirectToAction("Profil");
            }

            user.PasswordHash = HashPassword(nouveauMotDePasse);
            db.SaveChanges();

            TempData["SuccessMessage"] = "Votre mot de passe a été modifié avec succès.";
            return RedirectToAction("Profil");
        }
    }
}
