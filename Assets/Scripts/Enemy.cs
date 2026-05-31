using UnityEngine;

public class Enemy : MonoBehaviour
{
    [Header("Stats")]
    public float speed = 3f;
    public int health = 1;

    [Header("Drop")]
    public GameObject[] dropPrefabs;
    [Range(0f, 1f)]
    public float dropChance = 0.3f;

    [Header("Ligne de danger")]
    public float dangerLineZ = -23f; // même Z que le joueur

    private bool hasCrossedLine = false;

    // Variables pour l'animation
    private bool isDead = false;
    private Animator animator;

    private void Start()
    {
        // Va chercher l'Animator (qu'il soit sur ce parent ou sur l'enfant 3D)
        animator = GetComponentInChildren<Animator>();
    }

    private void Update()
    {
        // S'il est mort ou qu'il danse, il ne fait plus rien
        if (isDead) return;

        MoveForward();
        CheckDangerLine();
    }

    private void MoveForward()
    {
        Vector3 pos = transform.position;
        pos.z -= speed * Time.deltaTime;
        transform.position = pos;
    }

    private void CheckDangerLine()
    {
        if (!hasCrossedLine && transform.position.z <= dangerLineZ)
        {
            hasCrossedLine = true;
            if (GameManager.Instance != null)
                GameManager.Instance.TakeDamage(1);

            // L'ennemi qui touche la ligne explose/disparaît
            Destroy(gameObject);
        }
    }

    public void TakeDamage(int dmg)
    {
        // On évite de tuer un ennemi qui est déjà en train de mourir
        if (isDead) return;

        health -= dmg;
        if (health <= 0) Die();
    }

    private void Die()
    {
        isDead = true; // Stoppe le mouvement

        // On désactive la collision pour que les balles passent au travers
        Collider col = GetComponent<Collider>();
        if (col != null) col.enabled = false;

        if (GameManager.Instance != null)
            GameManager.Instance.AddScore(10);

        // On lance l'animation de mort
        if (animator != null)
            animator.SetTrigger("Die");

        if (dropPrefabs != null && dropPrefabs.Length > 0
            && Random.value <= dropChance)
        {
            int idx = Random.Range(0, dropPrefabs.Length);
            if (dropPrefabs[idx] != null)
                Instantiate(dropPrefabs[idx], transform.position,
                            Quaternion.identity);
        }

        // On détruit l'objet au bout de 0.75 secondes au lieu d'immédiatement
        Destroy(gameObject, 0.75f);
    }

    // Fonction appelée quand le joueur perd
    public void Dance()
    {
        if (health <= 0) return; // Si l'ennemi est déjà en train de mourir, il ne danse pas

        isDead = true; // Stoppe le mouvement

        if (animator != null)
        {
            // On dit à l'animation de s'animer même si le jeu est en pause (TimeScale = 0)
            animator.updateMode = AnimatorUpdateMode.UnscaledTime;
            animator.SetTrigger("Dance");
        }
    }
}