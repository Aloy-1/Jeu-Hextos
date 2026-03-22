// Déclare les bibliothèques nécessaires.
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

// Définition de la classe TourRavitaillement héritant de MonoBehaviour
public class TourRavitaillement : MonoBehaviour
{
    // Propriétaire de la tour (de type Equipe)
    public Equipe proprietaire { get; private set; }

    // Tableau de tours de ravitaillement dans la scène
    public TourRavitaillement[] tours { get; private set; }
    
    // Liste des unités qui se trouvent à proximité de la tour
    public List<Unite> unites { get; private set; }

    // Rayon de détection autour de la tour
    private float rayonDetection = 1f;

    public Equipe humains;
    public Equipe goblins;

    public GameObject anneau;
    
    
    
    private SpriteRenderer spriteRenderer;
    // Listes pour séparer les unités humaines et gobelines
    private List<Unite> unitesHumain;
    private List<Unite> uniteGoblins;

    // Start is called before the first frame update
    void Start()
    {
        // Initialisation des listes
        unites = new List<Unite>();
        unitesHumain = new List<Unite>();
        uniteGoblins = new List<Unite>();
        
        spriteRenderer = anneau.GetComponent<SpriteRenderer>();

        // Appelle la fonction "VerifierPossession" toutes les 1 seconde, à partir de 1 seconde
        InvokeRepeating("VerifierPossession", 1f, 1f);
    }

    // Update is called once per frame
    void Update()
    {
        // Aucune logique ici pour l'instant
    }

    // Fonction qui vérifie la possession de la tour par une équipe
    void VerifierPossession()
    {
        // Récupère tous les colliders à proximité de la tour dans un rayon de détection
        Collider2D[] colliders = Physics2D.OverlapCircleAll(transform.position, rayonDetection);
        
        // Parcours tous les objets trouvés dans le rayon de détection
        foreach (var element in colliders)
        {
            // Récupère le composant "Unite" de chaque objet détecté
            Unite unite = element.GetComponent<Unite>();

            // Si l'objet a bien un composant "Unite", on l'ajoute à la liste des unités
            if (unite != null)
            {
                unites.Add(unite);
            }
        }

        // Si au moins une unité a été détectée à proximité
        if (unites.Count > 0)
        {
            // Parcourt les autres unités détectées
            for (int i = 0; i < unites.Count; i++)
            {
                // Si l'unité actuelle appartient à l'équipe des humains, on l'ajoute à la liste des unités humaines
                if (unites[i].equipe == humains)
                {
                    unitesHumain.Add(unites[i]);// Ajoute l'unité à la liste des unités humaines
                    
                }
                // Si l'unité actuelle n'appartient pas à l'équipe des humains, elle appartient donc aux gobelins
                else
                {
                    uniteGoblins.Add(unites[i]);
                }
            }
            

            // Si le nombre de gobelins est supérieur à celui des humains, la tour est possédée par les gobelins
            if (uniteGoblins.Count > unitesHumain.Count)
            {
                proprietaire = goblins;
                spriteRenderer.color = Color.yellow; 
            }
            // Si le nombre de gobelins est inférieur à celui des humains, la tour est possédée par les humains
            else if (uniteGoblins.Count < unitesHumain.Count)
            {
                proprietaire = humains;
                spriteRenderer.color = Color.blue;
            }
            // Si les deux équipes ont un nombre égal d'unités, la tour n'a pas de propriétaire
            else
            {
                proprietaire = null;
            }
        }
        
        // Vide toutes les listes utilisées pour les unités et les groupes d'unités
        unites.Clear();
        unitesHumain.Clear();
        uniteGoblins.Clear();
    }
}
