using UnityEngine;

public class ScrollBackground : MonoBehaviour
{
    [Header("Vitesse du vent")]
    public float speedX = 0f;    // Défilement horizontal
    public float speedY = 0.05f; // Défilement vertical (vers le haut/bas)

    private Material mat;

    void Start()
    {
        // On récupère le matériel posé sur notre objet
        mat = GetComponent<Renderer>().material;
    }

    void Update()
    {
        // On décale doucement l'image en fonction du temps
        Vector2 offset = new Vector2(Time.time * speedX, Time.time * speedY);
        mat.mainTextureOffset = offset;
    }
}