using UnityEngine;

public class BombSkill : MonoBehaviour
{
    [Header("Explosion")]
    public float explosionRadius = 15f;
    public float explosionDuration = 0.5f;

    // Appelé par le bouton UI
    public void UseBomb()
    {
        if (GameManager.Instance == null) return;
        if (!GameManager.Instance.UseBomb()) return;

        StartCoroutine(ExplodeRoutine());
    }

    private System.Collections.IEnumerator ExplodeRoutine()
    {
        // Crée une sphère visuelle d'explosion
        GameObject vfx = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        vfx.transform.position = transform.position;
        vfx.transform.localScale = Vector3.zero;
        Destroy(vfx.GetComponent<Collider>());

        // Couleur orange
        Renderer r = vfx.GetComponent<Renderer>();
        r.material.color = new Color(1f, 0.5f, 0f, 0.5f);

        float elapsed = 0f;
        float targetScale = explosionRadius * 2f;

        // Détruit tous les ennemis dans le rayon
        Collider[] hits = Physics.OverlapSphere(transform.position,
                                                 explosionRadius);
        foreach (Collider hit in hits)
        {
            Enemy enemy = hit.GetComponent<Enemy>();
            if (enemy != null)
            {
                GameManager.Instance.AddScore(10);
                Destroy(hit.gameObject);
            }
        }

        // Animation d'expansion
        while (elapsed < explosionDuration)
        {
            elapsed += Time.deltaTime;
            float scale = Mathf.Lerp(0f, targetScale,
                                      elapsed / explosionDuration);
            vfx.transform.localScale = Vector3.one * scale;
            yield return null;
        }

        Destroy(vfx);
    }
}