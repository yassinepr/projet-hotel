using System.Web.Mvc;
using System.Collections.Generic;
using System;

namespace hotel.Controllers
{
    public class ChatbotController : Controller
    {
        [HttpPost]
        public JsonResult GetResponse(string userMessage)
        {
            string response = "";

            userMessage = userMessage.ToLower();

            var keywords = new Dictionary<string, List<string>>
            {
                { "tarif", new List<string> { "tarif", "prix", "coût", "frais" } },
                { "disponibilité", new List<string> { "disponibilité", "dispo", "réserver" } },
                { "services", new List<string> { "services", "service", "facilité", "équipements" } },
                { "check-in", new List<string> { "check-in", "arrivée", "enregistrement" } },
                { "check-out", new List<string> { "check-out", "départ", "sortie" } },
                { "annulation", new List<string> { "annulation", "remboursement", "annuler", "annulations" } },
                { "restaurant", new List<string> { "restaurant", "repas", "dîner", "déjeuner", "petit-déjeuner" } },
                { "gym", new List<string> { "gym", "salle de sport", "sport", "fitness", "musculation" } },
                { "piscine", new List<string> { "piscine", "natation", "baignade", "bassin" } },
                { "enfants", new List<string> { "enfants", "famille", "familial", "bébé", "jeune", "enfant" } },
                { "parking", new List<string> { "parking", "stationnement", "voiture" } },
                { "animaux", new List<string> { "animaux", "chien", "chat", "animal", "compagnie" } }
            };

            foreach (var keyword in keywords)
            {
                foreach (var word in keyword.Value)
                {
                    if (IsSimilar(userMessage, word))
                    {
                        response = GetResponseForKeyword(keyword.Key);
                        return Json(new { response });
                    }
                }
            }

            response = "Je suis votre assistant virtuel et je suis là pour vous aider avec diverses informations. Vous pouvez me poser des questions sur :\n"
                     + "- Les tarifs des chambres et les offres disponibles\n"
                     + "- La disponibilité des chambres\n"
                     + "- Les services proposés (Wi-Fi, petit déjeuner, parking, piscine, etc.)\n"
                     + "- Les horaires d'arrivée et de départ\n"
                     + "- Les options de restauration et la salle de sport\n"
                     + "- La politique d'annulation et de remboursement\n"
                     + "- Les installations pour les familles et enfants\n"
                     + "- La politique concernant les animaux de compagnie\n"
                     + "N'hésitez pas à poser votre question pour que je puisse vous aider !";

            return Json(new { response });
        }

        private string GetResponseForKeyword(string keyword)
        {
            switch (keyword)
            {
                case "tarif":
                    return "Les tarifs des chambres commencent à partir de 100$ par nuit.";
                case "disponibilité":
                    return "Pour vérifier la disponibilité, veuillez consulter la page 'Nos Chambres'.";
                case "services":
                    return "Nous offrons les services suivants : Wi-Fi, petit déjeuner, parking, et piscine.";
                case "check-in":
                    return "L'heure d'arrivée (check-in) est à partir de 14h00.";
                case "check-out":
                    return "L'heure de départ (check-out) est jusqu'à 12h00.";
                case "annulation":
                    return "Notre politique d'annulation permet un remboursement intégral si l'annulation est effectuée 24 heures avant la date d'arrivée.";
                case "restaurant":
                    return "Nous avons un restaurant sur place qui propose des repas pour le petit déjeuner, le déjeuner et le dîner.";
                case "gym":
                    return "Notre salle de sport est ouverte de 6h00 à 22h00 tous les jours.";
                case "piscine":
                    return "La piscine est ouverte de 8h00 à 20h00, et elle est accessible gratuitement pour tous nos clients.";
                case "enfants":
                    return "Nous avons des chambres familiales et proposons des services adaptés pour les enfants, comme des lits bébé sur demande.";
                case "parking":
                    return "Nous disposons d'un parking gratuit pour nos clients. Il est accessible 24h/24.";
                case "animaux":
                    return "Nous acceptons les animaux de compagnie avec un supplément de 20$ par nuit.";
                default:
                    return "Je ne suis pas sûr de bien comprendre votre question. Pourriez-vous préciser ?";
            }
        }

        private bool IsSimilar(string userMessage, string keyword)
        {
            foreach (var word in userMessage.Split(' '))
            {
                if (LevenshteinDistance(word, keyword) <= 2)
                {
                    return true;
                }
            }
            return false;
        }

        private int LevenshteinDistance(string a, string b)
        {
            int[,] costs = new int[a.Length + 1, b.Length + 1];

            for (int i = 0; i <= a.Length; i++)
                costs[i, 0] = i;
            for (int j = 0; j <= b.Length; j++)
                costs[0, j] = j;

            for (int i = 1; i <= a.Length; i++)
            {
                for (int j = 1; j <= b.Length; j++)
                {
                    int cost = (a[i - 1] == b[j - 1]) ? 0 : 1;
                    costs[i, j] = Math.Min(
                        Math.Min(costs[i - 1, j] + 1, costs[i, j - 1] + 1),
                        costs[i - 1, j - 1] + cost);
                }
            }

            return costs[a.Length, b.Length];
        }
    }
}
