using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [Header("Mouvement")]
    public float moveSpeed = 8f;
    public float horizontalLimit = 13f;

    // Pour le drag tactile
    private float lastTouchX;
    private bool isTouching = false;

    private float baseMoveSpeed;

    private void Start()
    {
        baseMoveSpeed = moveSpeed; // Sauvegarde la vitesse de base au démarrage
    }

    public void ResetStats()
    {
        moveSpeed = baseMoveSpeed; // Remet à zéro
    }

    private void Update()
    {
        HandleMovement();
    }

    private void HandleMovement()
    {
        float input = 0f;

        // MOBILE : détection du doigt
        if (Input.touchCount > 0)
        {
            Touch touch = Input.GetTouch(0);

            if (touch.phase == TouchPhase.Began)
            {
                // Mémorise la position du doigt au premier contact
                lastTouchX = touch.position.x;
                isTouching = true;
            }
            else if (touch.phase == TouchPhase.Moved && isTouching)
            {
                // Calcule le déplacement du doigt
                float deltaX = touch.position.x - lastTouchX;
                lastTouchX = touch.position.x;

                // Convertit les pixels écran en unités Unity
                input = deltaX / Screen.width * 20f;
            }
            else if (touch.phase == TouchPhase.Ended)
            {
                isTouching = false;
            }
        }

        // ÉDITEUR : clavier pour tester dans Unity sans téléphone
#if UNITY_EDITOR
        float keyInput = 0f;
        if (Input.GetKey(KeyCode.LeftArrow) || Input.GetKey(KeyCode.A)) keyInput = -1f;
        else if (Input.GetKey(KeyCode.RightArrow) || Input.GetKey(KeyCode.D)) keyInput = 1f;

        if (keyInput != 0f) input = keyInput;
#endif

        // Applique le mouvement
        Vector3 pos = transform.position;
        pos.x += input * moveSpeed * Time.deltaTime;
        pos.x = Mathf.Clamp(pos.x, -horizontalLimit, horizontalLimit);
        transform.position = pos;
    }

    // Fonction appelée par le PowerUp de vitesse
    public void IncreaseSpeed(float bonus)
    {
        moveSpeed += bonus;
        // On limite la vitesse maximum pour que le joueur ne devienne pas incontrôlable
        moveSpeed = Mathf.Min(moveSpeed, 15f);
    }
}