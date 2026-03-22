using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Sapeur : Unite  // Déclare une nouvelle classe Sapeur qui hérite de la classe Unite.
{
    // Déclare une variable privée de type GameObject, sérialisée dans l'éditeur Unity pour assigner le prefab du projectile.
    [SerializeField] private GameObject projectilePrefab;  

    // Redéfinit la méthode AssignerAttributs() de la classe parente, probablement pour attribuer les caractéristiques spécifiques du Sapeur.
    protected override void AssignerAttributs()  
    {
        // Définit la valeur maximale de points de vie du Sapeur à 110.
        pointsVieMax = 110f;  

        // Initialise les points de vie actuels du Sapeur à la valeur maximale.
        pointsVie = pointsVieMax;  

        // Définit la vitesse de déplacement du Sapeur à 8 unités.
        vitesseDeplacement =5f;  

        // Définit le délai entre chaque attaque à 1,5 secondes.
        delaiAttaque = 1.5f;  

        // Définit la portée d'attaque du Sapeur à 5 unités.
        distanceAttaque = 5f;  

        // Définit un vecteur représentant la force d'attaque, avec une composante X de 15 et une composante Y de 20.
        force = new Vector2(15f, 20f);  

        // Définit le rayon de l'attaque du Sapeur à 3 unités.
        rayonAttaque = 3f;  
    }

    // Redéfinit la méthode InfligerDegats() de la classe parente, qui inflige des dégâts à une position donnée.
    protected override void InfligerDegats(Vector2 position, float degats)  
    {

        // Commenté : cette ligne pourrait être une référence à une méthode qui infligerait des dégâts directement à l'unité cible (mais elle est désactivée).
        //Lui infliger des dégâtsunite.SubirDegats(degats);  

        // Crée une instance du projectile à la position de l'objet actuel, sans rotation (Quaternion.identity) et récupère le composant Dynamite attaché à ce projectile.
        Dynamite dynamite = Instantiate(projectilePrefab, transform.position, Quaternion.identity).GetComponent<Dynamite>();  

        // Définit la position cible du projectile Dynamite (l'endroit où il doit se rendre).
        dynamite.positionCible = position;  

        // Définit la position de départ du projectile Dynamite (la position de l'objet Sapeur).
        dynamite.positionDepart = transform.position;  

        // Assigne la valeur des dégâts au projectile Dynamite.
        dynamite.degats = degats;  
    }
}
