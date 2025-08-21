using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Optimization;
using System.Web.Routing;

namespace hotel
{
    public class MvcApplication : System.Web.HttpApplication
    {
        protected void Application_Start()
        {
            // Enregistrement des zones (si nécessaire, pour les projets complexes avec des modules différents)
            AreaRegistration.RegisterAllAreas();

            // Enregistrement des filtres globaux (par exemple, pour la gestion des erreurs ou la sécurité)
            FilterConfig.RegisterGlobalFilters(GlobalFilters.Filters);

            // Enregistrement des routes (gère les URL pour correspondre aux actions dans les contrôleurs)
            RouteConfig.RegisterRoutes(RouteTable.Routes);

            // Enregistrement des bundles (permet d'optimiser et combiner les fichiers CSS et JavaScript)
            BundleConfig.RegisterBundles(BundleTable.Bundles);
        }
    }
}
