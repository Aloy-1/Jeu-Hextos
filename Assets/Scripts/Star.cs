     using System.Collections;
    using System.Collections.Generic;
    using UnityEngine;

    public class Star : MonoBehaviour
    {
        // Liste des états du state machine
        enum Etats
        {
            patrouille,
            rechercheCible,
            combat
        }

        // L'état actuel de l'unité (attente, marche, combat)
        [SerializeField] Etats etatActuel;
        Unite unite;

        // Cible ennemi que l'unité pourchasse
        Unite nemesis;

        // La destination initiale de l'unité
        Vector2 destinationInitiale;

        // Composant Animator pour gérer les animations

        void Start()
        {
            // Initialisation de l'état actuel de l'unité à "attente" au début du jeu
            etatActuel = Etats.patrouille;
            
            // Récupération de la référence au composant "Unite" attaché au même GameObject
            unite = GetComponent<Unite>();
      
            
        }

        void Update()
        {
            // Mise à jour de l'état de l'unité à chaque frame
            switch (etatActuel)
            {
                case Etats.patrouille:
                    // Si l'état actuel est "attente", on appelle la méthode pour gérer cet état
                    Update_EtatPatrouille();
                    break;
                case Etats.rechercheCible:
                    // Si l'état actuel est "marche", on appelle la méthode pour gérer cet état
                    Update_EtatRechercheCible();
                    break;
                case Etats.combat:
                    // Si l'état actuel est "combat", on appelle la méthode pour gérer cet état
                    Update_EtatCombat();
                    break;
            }
        }

        void Update_EtatPatrouille()
        {
            // Déclare une variable pour stocker la tour ennemie la plus proche
            TourRavitaillement tourLaPlusProche = null;
            
            // Déclare une variable pour la distance minimale entre l'unité et une tour ennemie
            float distanceMin = 0f;


            // Variable pour vérifier si la première tour ennemie a été trouvée
            bool premiereTourTrouvee = false;

            // Trouver une tour n'appartenant pas à mon équipe > S'y diriger
            foreach (var tour in unite.equipe.tours)
            {
                // Comparer le propriétaire de la tour à mon équipe
                if (tour.proprietaire != unite.equipe)
                {
                    // Calcule la distance entre l'unité et la tour
                    float distance = Vector2.Distance(unite.transform.position, tour.transform.position);
                    
                    // Si c'est la première tour ennemie trouvée
                    if (!premiereTourTrouvee)
                    {
                        // On enregistre la distance minimale et la tour ennemie
                        // Première tour ennemie trouvée
                        distanceMin = distance;
                        tourLaPlusProche = tour;
                        premiereTourTrouvee = true;
                    }
                    else if (distance < distanceMin)
                    {
                        // Si la tour actuelle est plus proche que la précédente, on la sélectionne comme la plus proche
                        distanceMin = distance;
                        tourLaPlusProche = tour;
                    }
                    
                }
            }

            if (tourLaPlusProche != null)
            {
                // Si une tour ennemie a été trouvée, on définit la destination de l'unité vers la position de la tour
                unite.SetDestination(tourLaPlusProche.transform.position);
                
                // Réinitialise la référence à la tour la plus proche (afin de ne pas répéter le processus)
                etatActuel = Etats.rechercheCible;
              

            }
            
            else
            {
                // Si aucune tour ennemie n'a été trouvée, cherche des unités ennemies à attaquer
                Unite[] collider = FindObjectsOfType<Unite>();
                
                // Parcourt toutes les unités présentes dans le jeu
                foreach (var element in collider)
                {
                    // Si l'unité actuelle ne fait pas partie de la même équipe que l'élément, c'est une unité ennemie
                    if (unite.equipe != element.equipe)
                    {
                        // Définir la destination de l'unité vers la position de l'ennemi
                        unite.SetDestination(element.transform.position);
                        
                        // Changer l'état de l'unité pour 'marche', car l'unité se déplace vers un ennemi
                        etatActuel = Etats.rechercheCible;
                    }
                }
                
            }
        
        }
        
        

        void Update_EtatRechercheCible()
        {
            // Détecte toutes les unités ennemies dans un rayon de 2 unités autour de l'unité
            Collider2D[] collider = Physics2D.OverlapCircleAll(unite.transform.position, 2f);
            
            // Déclare les variables pour trouver l'unité ennemie la plus faible
            Unite uniteLePlusFaible = null;
            float pointVieMin = 0f;
            List<Unite> unites = new List<Unite>();

            // Parcourt tous les objets détectés dans le rayon et vérifie si ce sont des unités ennemies vivantes
            foreach (var element in collider)
            {
                Unite autreUnite = element.GetComponent<Unite>();
                // Si l'unité est ennemie et vivante, on l'ajoute à la liste
                if (autreUnite != null && autreUnite.equipe != unite.equipe && autreUnite.pointsVie > 0)
                {
                    unites.Add(autreUnite);
                }
            }
            // Si des unités ennemies ont été détectées
            if (unites.Count > 0)
            {
                // On prend la vie de la première unité comme référence pour les comparaisons
                pointVieMin = unites[0].pointsVie;
                
                // Recherche l'unité avec le moins de points de vie
                foreach (var autreUnite in unites)
                {
                    if (autreUnite.pointsVie < pointVieMin)
                    {
                        pointVieMin = autreUnite.pointsVie;
                        uniteLePlusFaible = autreUnite;
                    }
                    
                }
                // Si plusieurs unités ont le même nombre de points de vie minimum, on garde la première
                if (pointVieMin == unites[0].pointsVie)
                {
                    uniteLePlusFaible = unites[0];
                }
                
                // Si une unité ennemie a été trouvée
                if (uniteLePlusFaible != null)
                {
                    // On assigne l'unité la plus faible comme cible à attaquer (nemesis)
                    nemesis = uniteLePlusFaible;
                    
                    // Sauvegarde de la destination actuelle de l'unité pour y revenir plus tard si nécessaire
                    destinationInitiale = unite.agent.destination;
                    
                    // L'unité passe à l'état "combat" pour attaquer la cible
                    etatActuel = Etats.combat;
                    
                    return; // Important : ne pas tester l’arrivée à destination dans ce cas
                }
            }
            else
            {
                // Si aucune unité ennemie n'a été trouvée, l'unité retourne à l'état "attente"
                etatActuel = Etats.patrouille;
            }
            
            // On vide la liste des unités ennemies pour la réutiliser dans la prochaine itération
            unites.Clear();
            
            
        }


        void Update_EtatCombat()
        {
            // Tant que ma cible est en vie
            if (nemesis != null)
            {
                // Se déplacer vers elle
                unite.SetDestination(nemesis.transform.position);

                // Tenter de l'attaquer
                unite.Attaquer(nemesis.transform.position);


                return;
            }

            // Si la cible meurt, je continue vers ma destination initiale
            unite.SetDestination(destinationInitiale);
            etatActuel = Etats.patrouille;

        }

        // Indique si l'unité à atteint sa destination
        bool UniteAtteintDestination()
        {
            // Vérifier qu'il n'y a pas un chemin en cours de calcul
            if (!unite.agent.pathPending)
            {
                
                return unite.agent.remainingDistance <= unite.agent.stoppingDistance;
               
            }

            return false;
        }
    }
