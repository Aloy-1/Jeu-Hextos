using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ControleCamera : MonoBehaviour
{
    // Définition de la vitesse de déplacement de la caméra
    private float vitesse = 1f;
    // Limites de déplacement de la caméra sur les axes X et Y
    private Vector2 limiteX = new Vector2(-31.36f, 3.87f);
    private Vector2 limiteY = new Vector2(-0.6f, 17.51f);


    // Update is called once per frame
    void Update()
    {
        // Appel de la méthode Deplacer à chaque frame pour gérer le déplacement
        Deplacer();
    }

    // Méthode pour gérer le déplacement de la caméra
    void Deplacer()
    {
        // Récupérer les valeurs d'entrée pour l'axe horizontal (flèches gauche/droite)
        float horizontal = Input.GetAxis("Horizontal");
        // Récupérer les valeurs d'entrée pour l'axe vertical (flèches haut/bas
        float vertical = Input.GetAxis("Vertical");

        // Vérifier si la caméra peut se déplacer à gauche (en fonction de la position et de la limite à gauche)
        if ((transform.position.x > limiteX.x) && (horizontal < 0))
        {
            // Déplacer la caméra vers la gauche si elle est au-dessus de la limite gauche
            transform.position += new Vector3(horizontal * vitesse, 0f , 0f);
        }

        // Vérifier si la caméra peut se déplacer à droite (en fonction de la position et de la limite à droite)
        if ((transform.position.x < limiteX.y) && (horizontal > 0))
        {
            // Déplacer la caméra vers la droite si elle est en-dessous de la limite droite
            transform.position += new Vector3(horizontal * vitesse, 0f, 0f);
        }
        // Vérifier si la caméra peut se déplacer vers le haut (en fonction de la position et de la limite du haut)
        if ((transform.position.y < limiteY.y) && (vertical > 0))
        {
            // Déplacer la caméra vers le haut si elle est en-dessous de la limite haute
            transform.position += new Vector3(0f, vertical * vitesse, 0f);
        }

        // Vérifier si la caméra peut se déplacer vers le bas (en fonction de la position et de la limite du bas)
        if ((transform.position.y > limiteY.x) && (vertical < 0))
        {
            // Déplacer la caméra vers le bas si elle est au-dessus de la limite basse
            transform.position += new Vector3(0f, vertical * vitesse, 0f);
        }
        
    }
}
