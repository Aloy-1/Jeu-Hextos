using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

/// <summary>
/// Ce qui n'est pas autorisés:
/// ---------------------------
/// 1. Modifier les noms et les paramètres des fonctions
///
/// Ce qui est autorisés:
/// 1. Modifier le contenu d'une fonction
/// 2. Créer des surcharges au fonction 
/// </summary>
public class Unite : MonoBehaviour
{
       // Attributs de l'unité

    // Référence à l'AudioSource pour jouer des sons liés à l'unité.
    public AudioSource audioSource;
    
    // Clip audio joué lorsqu'une unité attaque.
    public AudioClip clipAttaque;

    // Clip audio joué lorsqu'une unité meurt.
    public AudioClip clipMort;

    // Clip audio joué lorsqu'un fantassin subit des dégâts.
    public AudioClip clipDegat;

    // Propriété pour les points de vie actuels de l'unité.
    public float pointsVie { get; protected set; }

    // Propriété pour les points de vie maximaux de l'unité.
    public float pointsVieMax { get; protected set; }

    // Propriété pour la vitesse de déplacement de l'unité.
    public float vitesseDeplacement { get; protected set; }

    // Propriété pour la force d'attaque de l'unité (représentée par un vecteur 2D).
    public Vector2 force { get; protected set; }

    // Propriété pour le délai entre deux attaques consécutives.
    public float delaiAttaque { get; protected set; }

    // Propriété pour la portée d'attaque de l'unité.
    public float distanceAttaque { get; protected set; }

    // Propriété pour le rayon d'attaque de l'unité.
    public float rayonAttaque { get; protected set; }

    // Référence au composant NavMeshAgent de l'unité pour la gestion de la navigation.
    public NavMeshAgent agent { get; private set; }

    // Référence à l'unité cible que cette unité va attaquer ou poursuivre.
    Unite cible;

    // Timestamp du moment de la dernière attaque effectuée par l'unité.
    public float tsDerniereAttaque { get; private set; }

    // Timestamp du moment de la dernière création de l'unité.
    public float tsCreation { get; private set; }

    // Propriété pour assigner l'équipe de l'unité.
    public Equipe equipe { get; private set; }

    // Référence à l'Animator pour animer l'unité.
    public Animator animator { get; private set; }

    // Référence au SpriteRenderer pour gérer l'apparence visuelle de l'unité.
    public SpriteRenderer spriteRenderer { get; private set; }
    
   
    

    public void SetEquipe(Equipe _equipe)
    {
        // Assigne l'équipe de l'unité avec l'équipe passée en argument.
        equipe = _equipe;
    }

    void Start()
    {
        // Appelle la méthode AssignerAttributs pour initialiser les attributs spécifiques de l'unité.
        AssignerAttributs();
    
        // Récupère le composant NavMeshAgent attaché à l'unité pour la gestion de la navigation.
        agent = GetComponent<NavMeshAgent>();
    
        // Définit la vitesse de déplacement de l'agent (l'unité) en utilisant la variable vitesseDeplacement.
        agent.speed = vitesseDeplacement;
    
        // Récupère le composant SpriteRenderer attaché à l'unité pour gérer son rendu graphique.
        spriteRenderer = GetComponent<SpriteRenderer>();
    
        // Récupère le composant AudioSource attaché à l'unité pour jouer des sons.
        audioSource = GetComponent<AudioSource>();

        // Enregistre le moment de la création de l'unité (au moment de l'initialisation).
        tsCreation = Time.time;
    
        // Récupère le composant Animator attaché à l'unité pour gérer l'animation de l'unité.
        animator = GetComponent<Animator>();
    }

    protected virtual void AssignerAttributs()
    {
        // Définit la valeur maximale des points de vie de l'unité à 100.
        pointsVieMax = 100f;
    
        // Initialise les points de vie de l'unité à la valeur maximale.
        pointsVie = pointsVieMax;
    
        // Définit la vitesse de déplacement de l'unité à 3 unités.
        vitesseDeplacement = 3f;
    
        // Définit le délai entre deux attaques consécutives à 1,5 seconde.
        delaiAttaque = 1.5f;
    
        // Définit la distance d'attaque de l'unité à 1,5 unité.
        distanceAttaque = 1.5f;
    
        // Définit la force d'attaque de l'unité avec un vecteur (X: 15, Y: 20).
        force = new Vector2(15f, 20f);
    
        // Définit le rayon d'attaque de l'unité à 1,5 unité.
        rayonAttaque = 1.5f;
    }

    // Update is called once per frame
    void Update()
    {
        // Si la vitesse de l'agent est positive et supérieure à 0.1 (l'unité se déplace vers la droite).
        if (agent.velocity.x > 0.1f)
        {
            // Retourne le sprite de l'unité pour qu'elle regarde à droite (flipX à false).
            spriteRenderer.flipX = false; // regarde à droite
        }
        // Si la vitesse de l'agent est négative et inférieure à -0.1 (l'unité se déplace vers la gauche).
        else if (agent.velocity.x < -0.1f)
        {
            // Retourne le sprite de l'unité pour qu'elle regarde à gauche (flipX à true).
            spriteRenderer.flipX = true; // regarde à gauche
        }
    }

// Méthode pour assigner une cible à l'unité.
    public void setCible(Unite _cible)
    {
        // Assigne l'unité cible à la variable cible.
        cible = _cible;
    }

// Méthode pour donner une destination à l'unité.
    public void SetDestination(Vector2 destination)
    {
        // Utilise le composant NavMeshAgent pour définir la destination de l'unité.
        agent.SetDestination(destination);
    
        // Déclenche l'animation de marche (fait passer le booléen "EnMarche" à true).
        animator.SetBool("EnMarche", true);
    }

    //Vérifier s'il est possible d'attaquer
    public bool AttaqueEstPrete()
    {
        //Calculer la différence de temps ebtre maintenant et tsderniereAttaque
        //Time.time:60, tsDerniereAttaque: 55, delaiAttaque:2
        return Time.time >= tsDerniereAttaque  + delaiAttaque;
    }

    // Méthode pour effectuer une attaque à une position donnée (Vector2)
    public void Attaquer(Vector2 position)
    {
        // Si les points de vie sont inférieurs ou égaux à 0, l'attaque est annulée
        if (pointsVie <= 0)
        {
            return;
        }

     
        //Vérifier que l'attaque est prète
        if (!AttaqueEstPrete())
        {
            Debug.LogWarning("Tentative d'Attaque échouer car attaque n'est pas prete");
            return;
        }
        
        //Vérifier la distance avec la position
        if (Vector2.Distance(transform.position, position) > distanceAttaque)
        {
            Debug.LogWarning("Tentative d'attaquer échouée car distance cible trop grande"); 
            return;
        }
        
        // Si la position de l'objet (par exemple, un ennemi ou un joueur) est à gauche de la cible (position donnée),
        // cela signifie que l'objet doit faire face à la cible en retournant son sprite horizontalement.
        if (transform.position.x < position.x)
        {
            // Si l'objet est à gauche de la cible, on inverse l'orientation du sprite
            // pour qu'il fasse face à la droite (flip horizontal)
            spriteRenderer.flipX = true;
        }

        else
        {
            // Si l'objet n'est pas à gauche de la cible (il est à droite ou exactement aligné),
            // on remet l'orientation du sprite à son état initial (sans inversion)
            spriteRenderer.flipX  = false;
        }
        
        //Effectuer l'attaque
        InfligerDegats(position,Random.Range(force.x, force.y));
        
        //Modifier le tsDerniereAttaque
        tsDerniereAttaque  = Time.time;
        
        //TODO: Animation d'attaque
        audioSource.PlayOneShot(clipAttaque);// Joue l'animation sonore de l'attaque
        animator.SetTrigger("EnCombat"); // Déclenche l'animation de combat de l'attaquant
        

        
    }

    protected virtual void InfligerDegats(Vector2 position, float degats)
    {
        //Récupérer tous les colliders à proximité de la position
        Collider2D[] colliders = Physics2D.OverlapCircleAll(position, rayonAttaque);
        
        //Passer les colliders un par un pour trier 
        foreach (Collider2D element in colliders)
        {
            //Vérifier s'il s'agit d'une unité 
            Unite unite = element.GetComponent<Unite>();
            if (unite !=null)
            {
                //Vérifier qu'elle ne soit pas dans mon équipe
                if (unite.equipe != this.equipe)
                {
                    //Lui infliger des dégâts
                    unite.SubirDegats(degats);
                    audioSource.PlayOneShot(clipDegat);
                    
                }
            }
        }
    }
    
    // Coroutine pour attendre avant de détruire l'objet (l'unité)
    IEnumerator Attendre()
    {
        // Attendre pendant 1 seconde avant de détruire l'objet
        yield return new WaitForSeconds(1f); 
        //détruire l'unité
        Destroy(gameObject);
    }

    // Méthode pour appliquer des dégâts à l'unité
    public void SubirDegats(float degats)
    {
        // Si les points de vie sont déjà inférieurs ou égaux à 0, l'unité ne subit pas de dégâts
        if (pointsVie <= 0)
        {
            return;
        }
        
        // Vérifier l'immunité
        if (Time.time < tsCreation + 2f)
        {
            return;
        }
        
        //perdre des points de vies
        pointsVie -= degats;
        audioSource.PlayOneShot(clipDegat);
        
        
        //Vérifier si je suis mort
        if (pointsVie <= 0f)
        {
            //TODO: Mourir
            //Aviser l'équipe de ma mort x_x
            equipe.UniteMorte(this);
            agent.isStopped = true;
            animator.SetTrigger("EstMort");
            audioSource.PlayOneShot(clipMort);
            agent.isStopped = true;
            StartCoroutine(Attendre());
             
        }
    }

}
