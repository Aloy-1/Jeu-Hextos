using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Ce script permet de trier automatiquement l'ordre d'affichage des objets 2D en fonction de leur position verticale (axe Y)
public class AutomaticSorting : MonoBehaviour
{
    // Référence au SpriteRenderer du GameObject
    [SerializeField] SpriteRenderer spriteRenderer;
    // Start is called before the first frame update
    void Start()
    {
        // Si le SpriteRenderer n'est pas assigné dans l'inspecteur, on tente de le récupérer automatiquement
        if(!spriteRenderer) spriteRenderer = GetComponent<SpriteRenderer>();
    }

    // Update is called once per frame
    void Update()
    {
        // Calcul de l'ordre de tri basé sur la position Y du GameObject
        // La position Y est multipliée par 10 et ensuite arrondie pour obtenir un entier
        // Le signe est inversé (multiplication par -1) pour que les objets plus bas dans l'espace aient un ordre de tri plus élevé
        spriteRenderer.sortingOrder = Mathf.RoundToInt(transform.position.y * 10f) * -1;
    }
}
