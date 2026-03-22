using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

    public class Equipe : MonoBehaviour
    {

        // Propriété qui récupère ou assigne la position de l'unité de l'équipe
        public Vector3 PositionUnite { get; set; }
        
        // Références aux prefabs des unités
        public GameObject prefabFantassin;
        public GameObject prefabSapeur;
        
        // Liste des unités de l'équipe
        public List<Unite> unites = new List<Unite>();
        
        // Tableau contenant les tours de ravitaillement
        public TourRavitaillement[] tours { get; private set; }

        // Constantes pour le nombre d'unités par ravitaillement et le nombre maximal d'unités
        private const int NB_UNITES_PAR_RAVITAILLEMENT = 5;
        private const int NB_UNITES_MAX = 15;
        
        // Total des vies restantes à l'équipe
        public int nbViesRestantes = 100;
        
        void Start()
        {
            // Assigner la liste des tours de ravitaillement
            tours = FindObjectsOfType<TourRavitaillement>();
            
            // Appeler la méthode Ravitailler toutes les 15 secondes, après un délai initial de 1 seconde
            InvokeRepeating("Ravitailler", 1f, 15f);
        }


        // Cette méthode retourne le nombre de tours qui appartiennent à l'équipe actuelle
        public int ObtenirNombreTour()
        {
            // Variable pour stocker le nombre de tours possédées
            int nbToursPossedees = 0;
            
            // Parcourt chaque tour de ravitaillement dans le tableau 'tours'
            foreach (var tour in tours)
            {
                
                // Si la propriété 'proprietaire' de la tour correspond à l'équipe actuelle ('this'), on incrémente le nombre de tours possédées
                if (tour.proprietaire == this)
                {
                    nbToursPossedees++; // Incrémente le compteur des tours possédées
                }
            }
            // Retourne le nombre total de tours possédées par l'équipe
            return nbToursPossedees;
        }

        
        // Méthode pour ravitailler l'équipe en unités
        void Ravitailler()
        {
            
            
            // Créer des unités pour l'équipe, en s'assurant de ne pas dépasser la limite de 15 unités
            for (int i = 0; 
                 // La condition vérifie que l'on peut créer un nombre d'unités limité par NB_UNITES_PAR_RAVITAILLEMENT + le nombre de tours possédés
                 // et que l'on ne dépasse pas le maximum d'unités (15)
                i < NB_UNITES_PAR_RAVITAILLEMENT + this.ObtenirNombreTour()
                && unites.Count < NB_UNITES_MAX; i++
            )
            {
                // Définir une position aléatoire autour de la position actuelle de la base (l'équipe)
                PositionUnite = new Vector2( Random.Range(transform.position.x - 1.5f, transform.position.x + 1.5f) , 
                    Random.Range(transform.position.y - 1.5f, transform.position.y + 1.5f) );
                
                // Instancier une unité
                Unite newUnite;
                // Créer un fantassin si i est inférieur ou égal à 3
                if (i <=  3 )
                { 
                    // Instancie un fantassin à la position aléatoire et récupère son composant 'Unite'
                    newUnite = Instantiate(
                        prefabFantassin, 
                        PositionUnite, 
                        Quaternion.identity 
                    ).GetComponent<Unite>();
                   
                }
                else
                {
                    // Sinon, instancier un sapeur
                     newUnite = Instantiate(
                       prefabSapeur, 
                         PositionUnite, 
                        Quaternion.identity
                     ).GetComponent<Unite>();
                }
                
                //  Ajouter l'unité à la liste des unités
                unites.Add(newUnite);
                //
                // // Assigner l'équipe à l'unité
                newUnite.SetEquipe(this);
                
            } // Fin du for loop
        }

        // Méthode appelée lorsqu'une unité meurt
        public void UniteMorte(Unite defunt)
        {
            // Retirer l'unité de la liste
            unites.Remove(defunt);
            
            // Réduire le nombre de vies restante
            nbViesRestantes--;
            
            if (nbViesRestantes <= 0)
            {
                Time.timeScale = 0;
                
            }
        }
    }

