using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using TMPro;
using TMPro.EditorUtilities;
using UnityEngine.UI;

public class GestionUI : MonoBehaviour
{

    // Déclare une référence au texte qui affiche le nombre de tours possédés par l'équipe des Humains
    public TMP_Text humainsNbreToursPossedees;
    // Déclare une référence au texte qui affiche le nombre de vies des Humains
    public TMP_Text nbreVieHumain;
    // Déclare une référence au texte qui affiche le nombre d'unités des Humains
    public TMP_Text nbreUnitesHumain;
    // Déclare une référence au texte qui affiche le nombre de tours possédés par l'équipe des Goblins
    public TMP_Text goblinsNbreToursPossedees;
    // Déclare une référence au texte qui affiche le nombre de vies des Goblins
    public TMP_Text nbreVieGoblin;
    // Déclare une référence au texte qui affiche le nombre d'unités des Goblins
    public TMP_Text nbreUnitesGoblin;
    // Déclare une référence à l'objet représentant l'équipe Goblin
    public Equipe Goblin;
    // Déclare une référence à l'objet représentant l'équipe Humain
    public Equipe Humain;
    // Déclare une référence au texte qui affiche le temps de jeu
    public TMP_Text tempsDeJeu;
    // Déclare une référence au texte qui affiche le nombre de vies de l'équipe victorieuse
    public TMP_Text nbreDeVieEquipeVictorieuse;
    // Déclare une variable pour compter le temps écoulé
    public float compteurTemps;
    // Déclare une référence au GameObject UI à afficher à la fin du jeu
    public GameObject UIFin;
    // Booléen qui indique si la partie est terminée (false au début)
    bool finJeu = false;
    
	   
    
    
    
    // Start is called before the first frame update
    void Start()
    {
        UIFin.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        pointageEquipe();
    }

    void pointageEquipe()
    {


        if ( finJeu == false)
        {
            // Mise à jour du texte affichant le nombre de tours possédés par les gobelins
            goblinsNbreToursPossedees.text = "Tours: " + Goblin.ObtenirNombreTour().ToString();
            // Mise à jour du texte affichant le nombre de vies restantes des gobelins
            nbreVieGoblin.text = "Vie: " + Goblin.nbViesRestantes.ToString();
            // Mise à jour du texte affichant le nombre d'unités restantes des gobelins
            nbreUnitesGoblin.text = "Unités: " +  Goblin.unites.Count.ToString();
            // Mise à jour du texte affichant le nombre de tours possédés par les humains
            humainsNbreToursPossedees.text = "Tours: " + Humain.ObtenirNombreTour().ToString();
            // Mise à jour du texte affichant le nombre de vies restantes des humains
            nbreVieHumain.text = "Vie: " + Humain.nbViesRestantes.ToString();
            // Mise à jour du texte affichant le nombre d'unités restantes des humains
            nbreUnitesHumain.text = "Unités: " +  Humain.unites.Count.ToString();
                  
            // Incrémentation du compteur de temps à chaque frame
            compteurTemps += Time.deltaTime;
            // Calcul des secondes restantes en utilisant le reste de la division par 60
            int seconds = ((int)compteurTemps % 60);
            // Calcul des minutes restantes en utilisant la division entière par 60
            int minutes = ((int)compteurTemps / 60);

            // Formatage du temps sous la forme "MM:SS" (minutes:secondes)
            string t = string.Format("{0:00}:{1:00}", minutes, seconds);
            // Mise à jour du texte affichant le temps de jeu
            tempsDeJeu.text = t;
            
            
            // Vérification si le jeu est terminé (si les vies d'une équipe sont égales ou inférieures à 0)
            if (Humain.nbViesRestantes <= 0 || Goblin.nbViesRestantes <= 0)
            {
                // Définir la variable de fin de jeu sur "true" et afficher l'UI de fin de jeu
                finJeu = true;
                UIFin.SetActive(true);

                // Si les deux équipes ont perdu toutes leurs vies (égalité)
                if (Humain.nbViesRestantes <= 0 && Goblin.nbViesRestantes <= 0)
                {
                    nbreDeVieEquipeVictorieuse.text = "Égalité entre les Goblins et les Humains";
                }
                // Si les humains ont perdu mais les gobelins ont des vies restantes
                else if (Humain.nbViesRestantes <= 0 && Goblin.nbViesRestantes > 0)
                {
                    nbreDeVieEquipeVictorieuse.text = "Victoire des Goblins :" + " " + Goblin.nbViesRestantes.ToString() + " " + "Vie(s)";
                }
                // Si les gobelins ont perdu mais les humains ont des vies restantes
                else if (Humain.nbViesRestantes > 0 && Goblin.nbViesRestantes <= 0)
                {
                    nbreDeVieEquipeVictorieuse.text = "Victoire des Humains :" + " " + Humain.nbViesRestantes.ToString() + " " + "Vie(s)";
                }
                // Si les gobelins ont plus de vies que les humains
                else if (Humain.nbViesRestantes < Goblin.nbViesRestantes )
                {
                    nbreDeVieEquipeVictorieuse.text = "Victoire des Goblins :" + Goblin.nbViesRestantes.ToString() +  " " + "Vie(s)";
                }
                // Si les humains ont plus de vies que les gobelins
                else if (Humain.nbViesRestantes > Goblin.nbViesRestantes )
                {
                    nbreDeVieEquipeVictorieuse.text = "Victoire des Humains :" + Humain.nbViesRestantes.ToString() +  " " + "Vie(s)";
                }
                
            }
            
        }
        

        
    }
}
