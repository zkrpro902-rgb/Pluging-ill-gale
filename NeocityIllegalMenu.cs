using System;
using System.Collections.Generic;

namespace NeocityIllegalMenu
{
    // ============================================================
    // PLUGIN MENU ILLÉGAL — NEOCITY LIFE
    // Menu graphique avec catégories pour accéder aux activités
    // illégales. S'ouvre avec F6 ou /menu
    //
    // Structure du menu :
    // 🖤 MENU ILLÉGAL
    //   ├── 💊 Drogue
    //   │     ├── Acheter drogue
    //   │     ├── Vendre drogue
    //   │     └── Mon stock
    //   ├── 🔫 Braquage
    //   │     ├── Épicerie (facile)
    //   │     ├── Station (moyen)
    //   │     ├── Bijouterie (difficile)
    //   │     └── Banque (extrême)
    //   ├── 🖤 Marché noir
    //   │     ├── Voir les items
    //   │     ├── Acheter
    //   │     └── Vendre
    //   ├── 📦 Cache d'armes
    //   │     ├── Déposer
    //   │     ├── Retirer
    //   │     └── Voir cache
    //   ├── 💵 Blanchiment
    //   └── 🚗 Chop Shop
    // ============================================================

    public class MenuState
    {
        public string Page       { get; set; } = "main"; // main / drogue / braquage / marche / cache / actions
        public string SubAction  { get; set; } = "";     // action en cours
        public string TempItem   { get; set; } = "";     // item sélectionné
        public bool   IsOpen     { get; set; } = false;
    }

    public class IllegalMenuPlugin
    {
        public string Name    => "NeocityIllegalMenu";
        public string Version => "1.0.0";
        public string Author  => "NeocityLife";

        // État du menu par joueur
        private static readonly Dictionary<string, MenuState> MenuStates = new Dictionary<string, MenuState>();

        // Référence aux données du plugin NeocityIllegal
        // (dans la réalité, ce plugin communique avec NeocityIllegal)
        private static readonly Random Rng = new Random();

        public void OnLoad()
        {
            Console.WriteLine($"[{Name}] Plugin Menu Illégal chargé — v{Version}");
        }

        public void OnUnload()
        {
            Console.WriteLine($"[{Name}] Plugin déchargé.");
        }

        // ===== EVENTS =====

        public void OnKeyPress(string pseudo, string key)
        {
            if (key == "F6") ToggleMenu(pseudo);
        }

        public void OnCommand(string pseudo, string commande, string[] args)
        {
            switch (commande.ToLower())
            {
                case "/menu":
                case "/menuillegal":
                    ToggleMenu(pseudo);
                    break;
                case "/menunav":
                    // Navigation interne (appelée par le moteur du jeu quand le joueur clique)
                    if (args.Length > 0) HandleNavigation(pseudo, args[0], args.Length > 1 ? args[1] : "");
                    break;
            }
        }

        // ===== MENU TOGGLE =====

        private void ToggleMenu(string pseudo)
        {
            EnsureState(pseudo);
            var state = MenuStates[pseudo];
            if (state.IsOpen)
            {
                CloseMenu(pseudo);
            }
            else
            {
                state.IsOpen = true;
                state.Page   = "main";
                ShowMainMenu(pseudo);
            }
        }

        private void CloseMenu(string pseudo)
        {
            EnsureState(pseudo);
            MenuStates[pseudo].IsOpen = false;
            MenuStates[pseudo].Page   = "main";
            // Fermer le menu côté client Nova Life
            SendUIClose(pseudo);
            SendMessage(pseudo, "🖤 Menu illégal fermé.");
        }

        // ===== PAGES DU MENU =====

        private void ShowMainMenu(string pseudo)
        {
            MenuStates[pseudo].Page = "main";
            SendUI(pseudo, new MenuData
            {
                Titre = "🖤 MENU ILLÉGAL — NEOCITY LIFE",
                Sous  = "Choisis une catégorie",
                Items = new List<MenuItem>
                {
                    new MenuItem { Id="drogue",    Emoji="💊", Label="Drogue",         Desc="Acheter, vendre, gérer ton stock"  },
                    new MenuItem { Id="braquage",  Emoji="🔫", Label="Braquage",       Desc="Braquer des commerces de la ville" },
                    new MenuItem { Id="marche",    Emoji="🖤", Label="Marché Noir",    Desc="Acheter et vendre illégalement"    },
                    new MenuItem { Id="cache",     Emoji="📦", Label="Cache d'Armes", Desc="Gérer tes caches secrets"          },
                    new MenuItem { Id="blanchir",  Emoji="💵", Label="Blanchiment",   Desc="Convertir ton argent noir"         },
                    new MenuItem { Id="chopshop",  Emoji="🚗", Label="Chop Shop",     Desc="Démonter des voitures volées"      },
                    new MenuItem { Id="wanted",    Emoji="⭐", Label="Mon Wanted",    Desc="Voir ton niveau de recherche"      },
                    new MenuItem { Id="close",     Emoji="❌", Label="Fermer",        Desc="Fermer le menu"                    },
                }
            });
        }

        private void ShowDrogueMenu(string pseudo)
        {
            MenuStates[pseudo].Page = "drogue";
            SendUI(pseudo, new MenuData
            {
                Titre = "💊 DROGUE",
                Sous  = "Gère ton trafic",
                Items = new List<MenuItem>
                {
                    new MenuItem { Id="drogue_acheter", Emoji="🛒", Label="Acheter",   Desc="Acheter de la drogue contre argent noir" },
                    new MenuItem { Id="drogue_vendre",  Emoji="💰", Label="Vendre",    Desc="Vendre ta drogue contre argent noir"     },
                    new MenuItem { Id="drogue_stock",   Emoji="📦", Label="Mon Stock", Desc="Voir ton stock de drogues"               },
                    new MenuItem { Id="back",           Emoji="◀️", Label="Retour",    Desc="Retour au menu principal"                },
                }
            });
        }

        private void ShowDrogueAcheterMenu(string pseudo)
        {
            MenuStates[pseudo].Page      = "drogue_acheter";
            MenuStates[pseudo].SubAction = "acheter";
            SendUI(pseudo, new MenuData
            {
                Titre = "💊 ACHETER — DROGUE",
                Sous  = "Choisis ton produit",
                Items = new List<MenuItem>
                {
                    new MenuItem { Id="buy_herbe",   Emoji="🌿", Label="Herbe",    Desc="150€/unité • Stock disponible"  },
                    new MenuItem { Id="buy_cocaine",  Emoji="❄️", Label="Cocaïne", Desc="800€/unité • Stock limité"      },
                    new MenuItem { Id="buy_meth",     Emoji="💎", Label="Méth",    Desc="600€/unité • Stock limité"      },
                    new MenuItem { Id="buy_pilules",  Emoji="💊", Label="Pilules", Desc="200€/unité • Stock disponible"  },
                    new MenuItem { Id="back_drogue",  Emoji="◀️", Label="Retour",  Desc="Retour"                         },
                }
            });
        }

        private void ShowDrogueVendreMenu(string pseudo)
        {
            MenuStates[pseudo].Page      = "drogue_vendre";
            MenuStates[pseudo].SubAction = "vendre";
            SendUI(pseudo, new MenuData
            {
                Titre = "💰 VENDRE — DROGUE",
                Sous  = "Choisis quoi vendre",
                Items = new List<MenuItem>
                {
                    new MenuItem { Id="sell_herbe",   Emoji="🌿", Label="Herbe",    Desc="~112€/unité (75% prix marché)" },
                    new MenuItem { Id="sell_cocaine",  Emoji="❄️", Label="Cocaïne", Desc="~600€/unité (75% prix marché)" },
                    new MenuItem { Id="sell_meth",     Emoji="💎", Label="Méth",    Desc="~450€/unité (75% prix marché)" },
                    new MenuItem { Id="sell_pilules",  Emoji="💊", Label="Pilules", Desc="~150€/unité (75% prix marché)" },
                    new MenuItem { Id="back_drogue",   Emoji="◀️", Label="Retour",  Desc="Retour"                        },
                }
            });
        }

        private void ShowBraquageMenu(string pseudo)
        {
            MenuStates[pseudo].Page = "braquage";
            SendUI(pseudo, new MenuData
            {
                Titre = "🔫 BRAQUAGE",
                Sous  = "Choisis ta cible — plus c'est risqué, plus le gain est élevé",
                Items = new List<MenuItem>
                {
                    new MenuItem { Id="braquer_epicerie",   Emoji="🏪", Label="Épicerie",   Desc="500-1500€ • Risque 20% • Cooldown 30min"  },
                    new MenuItem { Id="braquer_station",    Emoji="⛽", Label="Station",    Desc="800-2500€ • Risque 30% • Cooldown 30min"  },
                    new MenuItem { Id="braquer_bijouterie", Emoji="💍", Label="Bijouterie", Desc="2000-6000€ • Risque 40% • Cooldown 30min" },
                    new MenuItem { Id="braquer_banque",     Emoji="🏦", Label="Banque",     Desc="5000-15000€ • Risque 50% • Cooldown 30min"},
                    new MenuItem { Id="back",               Emoji="◀️", Label="Retour",     Desc="Retour au menu principal"                 },
                }
            });
        }

        private void ShowMarcheMenu(string pseudo)
        {
            MenuStates[pseudo].Page = "marche";
            SendUI(pseudo, new MenuData
            {
                Titre = "🖤 MARCHÉ NOIR",
                Sous  = "Les prix fluctuent toutes les heures",
                Items = new List<MenuItem>
                {
                    new MenuItem { Id="marche_liste",   Emoji="📋", Label="Voir les items", Desc="Liste complète des items disponibles" },
                    new MenuItem { Id="marche_acheter", Emoji="🛒", Label="Acheter",        Desc="Acheter des items contre argent noir"  },
                    new MenuItem { Id="marche_vendre",  Emoji="💰", Label="Vendre",         Desc="Vendre tes items (70% du prix)"        },
                    new MenuItem { Id="back",           Emoji="◀️", Label="Retour",         Desc="Retour au menu principal"              },
                }
            });
        }

        private void ShowMarcheAcheterMenu(string pseudo)
        {
            MenuStates[pseudo].Page = "marche_acheter";
            SendUI(pseudo, new MenuData
            {
                Titre = "🛒 ACHETER — MARCHÉ NOIR",
                Sous  = "Choisis une catégorie",
                Items = new List<MenuItem>
                {
                    new MenuItem { Id="marche_buy_drogue",   Emoji="💊", Label="Drogues",    Desc="Herbe, cocaïne, méth, pilules"    },
                    new MenuItem { Id="marche_buy_arme",     Emoji="🔫", Label="Armes",      Desc="Couteau, pistolet, fusil, munitions" },
                    new MenuItem { Id="marche_buy_doc",      Emoji="📄", Label="Documents",  Desc="Fausse carte ID, faux permis"     },
                    new MenuItem { Id="marche_buy_pieces",   Emoji="🔧", Label="Pièces",     Desc="Pièces auto, moteurs volés"       },
                    new MenuItem { Id="back_marche",         Emoji="◀️", Label="Retour",     Desc="Retour"                           },
                }
            });
        }

        private void ShowCacheMenu(string pseudo)
        {
            MenuStates[pseudo].Page = "cache";
            SendUI(pseudo, new MenuData
            {
                Titre = "📦 CACHE D'ARMES",
                Sous  = "Gère tes caches secrets dans la ville",
                Items = new List<MenuItem>
                {
                    new MenuItem { Id="cache_voir",    Emoji="👁️", Label="Voir un cache",   Desc="Inspecter le contenu d'un cache" },
                    new MenuItem { Id="cache_deposer", Emoji="📥", Label="Déposer",         Desc="Déposer des objets dans un cache" },
                    new MenuItem { Id="cache_retirer", Emoji="📤", Label="Retirer",         Desc="Récupérer des objets d'un cache"  },
                    new MenuItem { Id="cache_zones",   Emoji="🗺️", Label="Zones disponibles",Desc="Voir toutes les zones de cache" },
                    new MenuItem { Id="back",          Emoji="◀️", Label="Retour",          Desc="Retour au menu principal"         },
                }
            });
        }

        private void ShowBlanchimentMenu(string pseudo)
        {
            MenuStates[pseudo].Page = "blanchir";
            SendUI(pseudo, new MenuData
            {
                Titre = "💵 BLANCHIMENT D'ARGENT",
                Sous  = "Convertis ton argent noir en argent légal • Commission 30% • Cooldown 1h",
                Items = new List<MenuItem>
                {
                    new MenuItem { Id="blanchir_500",   Emoji="💵", Label="500€",    Desc="Reçois 350€ légal"    },
                    new MenuItem { Id="blanchir_1000",  Emoji="💵", Label="1 000€",  Desc="Reçois 700€ légal"    },
                    new MenuItem { Id="blanchir_5000",  Emoji="💵", Label="5 000€",  Desc="Reçois 3 500€ légal"  },
                    new MenuItem { Id="blanchir_10000", Emoji="💵", Label="10 000€", Desc="Reçois 7 000€ légal"  },
                    new MenuItem { Id="blanchir_custom",Emoji="✏️", Label="Montant custom", Desc="Entrer un montant" },
                    new MenuItem { Id="back",           Emoji="◀️", Label="Retour",  Desc="Retour au menu principal" },
                }
            });
        }

        private void ShowWantedMenu(string pseudo)
        {
            MenuStates[pseudo].Page = "wanted";
            // Simuler le niveau wanted — à adapter avec les vraies données
            int niveau = 0; // Récupérer depuis NeocityIllegal
            string stars = new string('⭐', niveau) + new string('☆', 5 - niveau);
            string msg = niveau == 0 ? "Tu es en règle ✅" :
                         niveau <= 2 ? "⚠️ La police te cherche" :
                         niveau <= 4 ? "🚨 Tu es activement recherché !" :
                                       "🔴 RECHERCHÉ NIVEAU MAX !";
            SendUI(pseudo, new MenuData
            {
                Titre = "⭐ MON NIVEAU RECHERCHÉ",
                Sous  = $"{stars} — {msg}",
                Items = new List<MenuItem>
                {
                    new MenuItem { Id="back", Emoji="◀️", Label="Retour", Desc="Retour au menu principal" },
                }
            });
        }

        // ===== NAVIGATION =====

        private void HandleNavigation(string pseudo, string itemId, string extra)
        {
            EnsureState(pseudo);
            switch (itemId)
            {
                // MAIN
                case "drogue":   ShowDrogueMenu(pseudo);      break;
                case "braquage": ShowBraquageMenu(pseudo);    break;
                case "marche":   ShowMarcheMenu(pseudo);      break;
                case "cache":    ShowCacheMenu(pseudo);       break;
                case "blanchir": ShowBlanchimentMenu(pseudo); break;
                case "wanted":   ShowWantedMenu(pseudo);      break;
                case "chopshop": ExecuteChopShop(pseudo);     break;
                case "close":    CloseMenu(pseudo);           break;

                // RETOUR
                case "back":         ShowMainMenu(pseudo);   break;
                case "back_drogue":  ShowDrogueMenu(pseudo); break;
                case "back_marche":  ShowMarcheMenu(pseudo); break;

                // DROGUE
                case "drogue_acheter": ShowDrogueAcheterMenu(pseudo); break;
                case "drogue_vendre":  ShowDrogueVendreMenu(pseudo);  break;
                case "drogue_stock":   ExecuteDrogueStock(pseudo);     break;

                // DROGUE ACHETER
                case "buy_herbe":   ExecuteDrogueAction(pseudo, "acheter", "herbe");   break;
                case "buy_cocaine": ExecuteDrogueAction(pseudo, "acheter", "cocaine");  break;
                case "buy_meth":    ExecuteDrogueAction(pseudo, "acheter", "meth");    break;
                case "buy_pilules": ExecuteDrogueAction(pseudo, "acheter", "pilules"); break;

                // DROGUE VENDRE
                case "sell_herbe":   ExecuteDrogueAction(pseudo, "vendre", "herbe");   break;
                case "sell_cocaine": ExecuteDrogueAction(pseudo, "vendre", "cocaine");  break;
                case "sell_meth":    ExecuteDrogueAction(pseudo, "vendre", "meth");    break;
                case "sell_pilules": ExecuteDrogueAction(pseudo, "vendre", "pilules"); break;

                // BRAQUAGE
                case "braquer_epicerie":   ExecuteBraquage(pseudo, "epicerie");   break;
                case "braquer_station":    ExecuteBraquage(pseudo, "station");    break;
                case "braquer_bijouterie": ExecuteBraquage(pseudo, "bijouterie"); break;
                case "braquer_banque":     ExecuteBraquage(pseudo, "banque");     break;

                // MARCHÉ
                case "marche_liste":    ExecuteListeMarche(pseudo);       break;
                case "marche_acheter":  ShowMarcheAcheterMenu(pseudo);    break;
                case "marche_vendre":   ExecuteMarcheVendreMenu(pseudo);  break;
                case "marche_buy_drogue":  ExecuteListeMarche(pseudo, "Drogue");   break;
                case "marche_buy_arme":    ExecuteListeMarche(pseudo, "Arme");     break;
                case "marche_buy_doc":     ExecuteListeMarche(pseudo, "Document"); break;
                case "marche_buy_pieces":  ExecuteListeMarche(pseudo, "Chop");     break;

                // CACHE
                case "cache_voir":    SendMessage(pseudo, "💡 Tape : /cache voir <zone>"); break;
                case "cache_deposer": SendMessage(pseudo, "💡 Tape : /cache deposer <zone> <item> <qte>"); break;
                case "cache_retirer": SendMessage(pseudo, "💡 Tape : /cache retirer <zone> <item> <qte>"); break;
                case "cache_zones":   ExecuteCacheZones(pseudo); break;

                // BLANCHIMENT
                case "blanchir_500":    ExecuteBlanchiment(pseudo, 500);   break;
                case "blanchir_1000":   ExecuteBlanchiment(pseudo, 1000);  break;
                case "blanchir_5000":   ExecuteBlanchiment(pseudo, 5000);  break;
                case "blanchir_10000":  ExecuteBlanchiment(pseudo, 10000); break;
                case "blanchir_custom": SendMessage(pseudo, "💡 Tape : /blanchir <montant>"); break;

                default:
                    SendMessage(pseudo, $"❌ Action inconnue : {itemId}");
                    break;
            }
        }

        // ===== EXÉCUTION DES ACTIONS =====

        private void ExecuteDrogueAction(string pseudo, string action, string type)
        {
            // Relayer vers NeocityIllegal
            SendMessage(pseudo, $"💊 Exécution : /drogue {action} {type} ...");
            SendMessage(pseudo, $"💡 En attente de ta quantité — tape /drogue {action} {type} <quantite>");
            CloseMenu(pseudo);
        }

        private void ExecuteDrogueStock(string pseudo)
        {
            SendMessage(pseudo, "📦 Chargement de ton stock...");
            // Appeler NeocityIllegal.HandleDrogueStock
            CloseMenu(pseudo);
        }

        private void ExecuteBraquage(string pseudo, string cible)
        {
            SendMessage(pseudo, $"🔫 Braquage de {cible} en cours...");
            // Appeler NeocityIllegal.HandleBraquage
            // Dans la vraie intégration : IllegalPlugin.Instance.HandleBraquagePublic(pseudo, cible);
            int[] gains = { 500, 800, 2000, 5000 };
            int[] max   = { 1500, 2500, 6000, 15000 };
            int[] risks = { 20, 30, 40, 50 };
            int[] wanted = { 1, 2, 3, 4 };
            string[] cibles = { "epicerie", "station", "bijouterie", "banque" };
            int idx = Array.IndexOf(cibles, cible);
            bool succes = Rng.Next(100) >= risks[idx];
            if (succes)
            {
                int gain = Rng.Next(gains[idx], max[idx]);
                SendMessage(pseudo, $"✅ Braquage réussi ! +{gain}€ argent noir 💰");
            }
            else
            {
                SendMessage(pseudo, $"❌ Braquage échoué ! La police arrive !");
            }
            CloseMenu(pseudo);
        }

        private void ExecuteListeMarche(string pseudo, string categorie = null)
        {
            SendMessage(pseudo, "🖤 ═══ MARCHÉ NOIR ═══");
            string[] items = categorie == null
                ? new[] { "herbe 150€", "cocaine 800€", "meth 600€", "pilules 200€", "couteau 300€", "pistolet 2500€", "fusil 4000€", "munitions 500€", "fausse_id 1500€", "faux_permis 1200€" }
                : new[] { $"Items {categorie} — tape /marche acheter <item> <qte>" };
            foreach (var i in items) SendMessage(pseudo, $"  • {i}");
        }

        private void ExecuteMarcheVendreMenu(string pseudo)
        {
            SendMessage(pseudo, "💰 Pour vendre : /marche vendre <item> <quantite>");
            CloseMenu(pseudo);
        }

        private void ExecuteCacheZones(string pseudo)
        {
            SendMessage(pseudo, "📦 Zones disponibles :");
            SendMessage(pseudo, "  • entrepot_nord");
            SendMessage(pseudo, "  • docks_sud");
            SendMessage(pseudo, "  • usine_est");
            SendMessage(pseudo, "  • foret_ouest");
        }

        private void ExecuteBlanchiment(string pseudo, int montant)
        {
            int commission = (int)(montant * 0.30);
            int net = montant - commission;
            SendMessage(pseudo, $"💵 Blanchiment de {montant}€...");
            SendMessage(pseudo, $"  Commission (30%) : -{commission}€");
            SendMessage(pseudo, $"  Tu recevras : {net}€ légal ✅");
            // Appeler NeocityIllegal.HandleBlanchiment
            CloseMenu(pseudo);
        }

        private void ExecuteChopShop(string pseudo)
        {
            SendMessage(pseudo, "🚗 Recherche d'une voiture à démonter...");
            string[] voitures = { "Citadine", "Berline", "SUV", "Sport", "Luxe" };
            int[] gains = { 550, 1050, 1750, 3500, 6000 };
            int idx = Rng.Next(voitures.Length);
            SendMessage(pseudo, $"  Voiture trouvée : {voitures[idx]}");
            SendMessage(pseudo, $"  Gain estimé : ~{gains[idx]}€ argent noir");
            SendMessage(pseudo, "✅ Démontage en cours... Tape /chopshop pour confirmer.");
            CloseMenu(pseudo);
        }

        // ===== UI HELPERS =====
        // Ces méthodes simulent l'envoi d'UI au client Nova Life
        // À adapter selon l'API réelle du jeu

        private void SendUI(string pseudo, MenuData menu)
        {
            // Dans Nova Life, utiliser l'API UI pour afficher le menu
            // Ici on simule avec des messages texte
            Console.WriteLine($"[MENU → {pseudo}] {menu.Titre}");
            Console.WriteLine($"[MENU → {pseudo}] {menu.Sous}");
            foreach (var item in menu.Items)
                Console.WriteLine($"[MENU → {pseudo}] {item.Emoji} {item.Label} — {item.Desc}");

            // Format réel Nova Life (si l'API le supporte) :
            // UIManager.ShowMenu(pseudo, menu.Titre, menu.Items);
        }

        private void SendUIClose(string pseudo)
        {
            Console.WriteLine($"[MENU → {pseudo}] CLOSE");
            // UIManager.CloseMenu(pseudo);
        }

        private void SendMessage(string pseudo, string msg)
        {
            Console.WriteLine($"[MSG → {pseudo}] {msg}");
        }

        private void EnsureState(string pseudo)
        {
            if (!MenuStates.ContainsKey(pseudo))
                MenuStates[pseudo] = new MenuState();
        }

        public void OnPlayerDisconnect(string pseudo)
        {
            MenuStates.Remove(pseudo);
        }
    }

    // ===== MODÈLES UI =====

    public class MenuData
    {
        public string          Titre { get; set; }
        public string          Sous  { get; set; }
        public List<MenuItem>  Items { get; set; } = new List<MenuItem>();
    }

    public class MenuItem
    {
        public string Id    { get; set; }
        public string Emoji { get; set; }
        public string Label { get; set; }
        public string Desc  { get; set; }
    }
}
