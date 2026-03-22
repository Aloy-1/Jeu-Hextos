using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Dynamite : MonoBehaviour
{
// Référence à l'Animator pour contrôler les animations
    public Animator animator;

    // Variable pour savoir si l'explosion a eu lieu
    private bool explosion = false;

    // Référence à l'AudioSource pour jouer des sons
    public AudioSource audio;

    // Position cible de la bombe (où elle doit se rendre)
    public Vector3 positionCible;

    // Position de départ de la bombe (là où elle est lancée)
    public Vector3 positionDepart;

    // Direction du déplacement de la bombe (calculée en fonction des positions)
    private Vector3 directionDuDeplacement;

    // Durée du déplacement de la bombe, utilisée pour le calcul du mouvement
    private float dureeDuDeplacement;

    // Temps écoulé depuis que la bombe a été lancée (utilisé pour animer le déplacement)
    private float tempsEcoule = 0f;

    // Vitesse à laquelle la bombe se déplace
    private float vitesseBombe = 5f;

    // Rayon d'attaque de la bombe (distance à laquelle elle inflige des dégâts)
    private float rayonAttaque = 5f;

    // Dégâts infligés par la bombe lorsqu'elle explose
    public float degats;

    // Valeur de la gravité pour simuler un mouvement parabolique
    private float gravite = 9.8f;

    // Paramètre de la courbure de la trajectoire de la bombe
    private float courbure = 2f;

    // Date de création de la bombe (temps auquel elle a été instanciée)
    private float dateCreation;
    
    
    // Start is called before the first frame update
    void Start()
    {
        animator = GetComponent<Animator>();
        audio = GetComponent<AudioSource>();
        ParametrerLeMouvement();
        dateCreation = Time.time;
    }

    // Update is called once per frame
    void Update()
    {
        // Appelle la méthode UpdateMouvement à chaque frame
        UpdateMouvement();
    }
    
    void exploser()
    {
        // Joue un son d'explosion avec AudioSource
        audio.PlayOneShot(audio.clip);
        // Inflige des dégâts (probablement à des cibles dans la zone d'explosion)
        InfligerDegats();
        
        // Déclenche une animation d'explosion
        animator.SetTrigger("explosion");
        
        // Détruit l'objet (la bombe) après 1 seconde pour permettre à l'animation de jouer
        Destroy(gameObject, 1f);
        
    }

    void InfligerDegats()
    {
        // Récupérer les colliders à proximité de position
        Collider2D[] colliders = Physics2D.OverlapCircleAll(positionCible, rayonAttaque);
        
        // Vérifier chaque collider un par un 
        foreach (var collider in colliders)
        {
            // Vérifier s'il s'agit d'une unité
            if (collider.TryGetComponent(out Unite unite))
            {
                // Faire subir des dégats
                unite.SubirDegats(degats);

            }
        } 
    }

    void ParametrerLeMouvement()
    {
        // Positionne la bombe à sa position de départ
        transform.position = positionDepart;
        
        // Calcule la direction du déplacement en normalisant le vecteur qui va de la position actuelle à la cible
        directionDuDeplacement = (- transform.position + positionCible).normalized;
        
        // Calcule la durée du déplacement en fonction de la distance entre la position de départ et la cible,
        // et de la vitesse de la bombe
        dureeDuDeplacement = Vector3.Distance(transform.position, positionCible) / vitesseBombe;
    }
    void UpdateMouvement()
    {
        // Si le temps écoulé depuis la création de la bombe est supérieur à la durée du déplacement,
        // cela signifie que la bombe a atteint sa cible
        if (Time.time - dateCreation > dureeDuDeplacement)
        {
            // Si l'explosion n'a pas encore eu lieu
            if (!explosion)
            {
                // Déclenche l'explosion
                exploser();
                
                // Marque que l'explosion a eu lieu pour éviter de la déclencher plusieurs fois
                explosion = true;
            }
        }
        else
        {
            // Sinon, met à jour la position de la bombe en fonction de son mouvement
            Mouvement();
        }
    }
    void Mouvement()
    {
        // Augmente le temps écoulé à chaque frame
        tempsEcoule += Time.deltaTime;
        
        // Calcule la position horizontale de la bombe en fonction du temps écoulé et de la vitesse
        Vector3 positionDansLePlan = positionDepart + directionDuDeplacement * (tempsEcoule * vitesseBombe);
        
        // Calcule la hauteur de la trajectoire en fonction du temps écoulé, de la gravité et de la courbure
        float hauteur = (-gravite / 2) * Mathf.Pow(tempsEcoule, 2) + (gravite / 2) * tempsEcoule * dureeDuDeplacement;
        
        // Applique la hauteur calculée à la position horizontale pour obtenir la trajectoire parabolique
        Vector3 positionSurParabole = new Vector3(positionDansLePlan.x, positionDansLePlan.y + (courbure * hauteur), 0);
        
        // Met à jour la position de la bombe avec la nouvelle trajectoire calculée
        transform.position = positionSurParabole;
    }
    
}
