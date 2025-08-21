using System.Web.Mvc;
using System.Web.Routing;

namespace hotel
{
    public class RouteConfig
    {
        public static void RegisterRoutes(RouteCollection routes)
        {
            routes.IgnoreRoute("{resource}.axd/{*pathInfo}");

            // Route spécifique pour la réservation
            routes.MapRoute(
                name: "Reserver",
                url: "Home/Reserver/{chambreId}",
                defaults: new { controller = "Home", action = "Reserver", chambreId = UrlParameter.Optional }
            );

            // Route pour l'administrateur
            routes.MapRoute(
                name: "Admin",
                url: "Admin/{action}/{id}",
                defaults: new { controller = "Admin", action = "Home", id = UrlParameter.Optional }
            );

            // Route pour les mails de l'utilisateur
            routes.MapRoute(
                name: "UserMails",
                url: "User/Mails",
                defaults: new { controller = "Account", action = "Mails" }
            );

            // Route pour supprimer un message de l'utilisateur
            routes.MapRoute(
                name: "DeleteMessage",
                url: "User/DeleteMessage/{id}",
                defaults: new { controller = "Account", action = "DeleteMessage", id = UrlParameter.Optional }
            );

            // Route par défaut
            routes.MapRoute(
                name: "Default",
                url: "{controller}/{action}/{id}",
                defaults: new { controller = "Admin", action = "Home", id = UrlParameter.Optional }
            );
        }
    }
}
