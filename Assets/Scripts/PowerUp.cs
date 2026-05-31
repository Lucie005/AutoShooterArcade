using UnityEngine;

public enum PowerUpType
{
    FireRate,
    BulletSpeed,
    MultiShot,
    Damage,
    ExtraLife,
    Bomb,
    MoveSpeed 
}

public class PowerUp : MonoBehaviour
{
    [Header("Mouvement")]
    public float speed = 8f;
    public float lifetime = 10f;

    [Header("Attraction")]
    public float attractRadius = 6f; // rayon de la zone d'aspiration

    [Header("Type")]
    public PowerUpType type = PowerUpType.FireRate;
    public float value = 0.05f;

    private float targetX;
    private Transform player;
    private bool isAttracted = false;

    private void Start()
    {
        targetX = transform.position.x;
        player = GameObject.FindWithTag("Player").transform;
        Destroy(gameObject, lifetime);
    }

    private void Update()
    {
        if (player == null) return;

        float distToPlayer = Vector3.Distance(transform.position,
                                               player.position);

        // Si le joueur est dans le rayon : aspiration directe vers lui
        if (distToPlayer <= attractRadius)
        {
            isAttracted = true;
        }

        if (isAttracted)
        {
            // Fonce directement vers le joueur
            transform.position = Vector3.MoveTowards(
                transform.position,
                player.position,
                speed * 2f * Time.deltaTime // x2 vitesse quand aspiré
            );
        }
        else
        {
            // Avance normalement tout droit sur Z
            Vector3 pos = transform.position;
            pos.z -= speed * Time.deltaTime;
            pos.x = targetX;
            transform.position = pos;
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        switch (type)
        {
            case PowerUpType.MoveSpeed:
                PlayerController controller = other.GetComponent<PlayerController>();
                if (controller != null) controller.IncreaseSpeed(value);
                Debug.Log("Vitesse augmentée !");
                break;

            case PowerUpType.ExtraLife:
                if (GameManager.Instance != null)
                    GameManager.Instance.AddHealth(1);
                break;

            case PowerUpType.Bomb:
                if (GameManager.Instance != null)
                    GameManager.Instance.AddBomb();
                break;

            default:
                PlayerShooter shooter = other.GetComponent<PlayerShooter>();
                if (shooter != null)
                    shooter.ApplyPowerUp(type, value);
                break;
        }

        Destroy(gameObject);
    }

    private void OnBecameInvisible()
    {
        Destroy(gameObject);
    }

    // Visualise le rayon d'attraction dans l'éditeur (boule bleue)
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(transform.position, attractRadius);
    }
}