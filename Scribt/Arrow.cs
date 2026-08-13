using UnityEngine;

public class Arrow : MonoBehaviour
{
    public float damage = 10f;
    public float lifetime = 5f;
    public string IgnoreTag = "Enemy";
    public string TargetTag = "Player";
    public string TargetTag2 = "Tester"; 

    void Start()
    {
        Destroy(gameObject, lifetime);

        // ทำให้ทะลุศัตรู (IgnoreCollision กับ Enemy)
        Collider arrowCollider = GetComponent<Collider>();
        GameObject[] enemies = GameObject.FindGameObjectsWithTag(IgnoreTag);
        foreach (GameObject enemy in enemies)
        {
            Collider enemyCollider = enemy.GetComponent<Collider>();
            if (enemyCollider != null)
            {
                Physics.IgnoreCollision(arrowCollider, enemyCollider);
            }
        }
    }

    void OnCollisionEnter(Collision collision)
    {
        
        if (collision.gameObject.CompareTag(TargetTag) || collision.gameObject.CompareTag(TargetTag2))
        {
            PlayerHealth player = collision.gameObject.GetComponent<PlayerHealth>();
            EnemyHealth enemy = collision.gameObject.GetComponent<EnemyHealth>();
            if (enemy != null)
            {
                enemy.TakeDMG(damage);
            }
            if (player != null)
            {
                player.TakeDMG(damage);
            }
            Destroy(gameObject);
        }
    }
}
