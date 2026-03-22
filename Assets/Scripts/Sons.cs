using System.Collections;
using System.Collections.Generic;
using UnityEngine;


[RequireComponent(typeof(AudioSource))]
public class Sons : MonoBehaviour
{
// Tableau contenant les clips audio à jouer.
    public AudioClip[] clipAJouer; 

// Indice pour parcourir les clips audio.
    private int i = 0; 

// Variable pour contrôler le moment où le prochain clip audio doit être joué.
    private float nextClip = 0f; 

// Référence à l'AudioSource qui va jouer les clips.
    public AudioSource audio;

// Start is called before the first frame update
    void Start()
    {
        // Obtient le composant AudioSource attaché à l'objet.
        audio = GetComponent<AudioSource>(); 
    
        // Définit le clip audio initial à jouer (le premier clip du tableau).
        audio.clip = clipAJouer[i]; 
    }

// Update is called once per frame
    void Update()
    {
        // Appelle la fonction JouerAudio à chaque frame pour vérifier si un nouveau clip doit être joué.
        JouerAudio();
    }

// Méthode qui prépare le prochain clip à jouer.
    void AudioAJOuer()
    {
        // Définit le clip actuel à partir de l'indice 'i' du tableau _myClip.
        audio.clip = clipAJouer[i];
    }

// Méthode qui gère la lecture des clips audio en fonction du temps.
    void JouerAudio()
    {
        // Vérifie si le temps actuel (Time.time) a dépassé 'nextClip'.
        if(Time.time > nextClip) 
        {
            // Prépare à jouer le prochain clip audio.
            AudioAJOuer(); 

            // Définit 'nextClip' pour que le prochain clip soit joué après la durée du clip actuel.
            nextClip = Time.time + audio.clip.length; 

            // Joue le clip audio actuellement défini dans 'audio.clip'.
            audio.Play();

            // Incrémente l'indice pour passer au clip suivant.
            i++; 

            // Vérifie si l'indice dépasse la longueur du tableau de clips audio.
            if(i > clipAJouer.Length - 1) 
                // Si l'indice dépasse la taille du tableau, réinitialise 'i' à 0 pour recommencer au début.
                i = 0; 
        }
    }

    
}
