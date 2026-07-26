using UnityEngine;

public class PlayerAttack : MonoBehaviour
{
    public int damage = 1;
    public float attackRange = 3f;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            // Ищем всех врагов в радиусе
            Collider[] hitColliders = Physics.OverlapSphere(transform.position, attackRange);

            foreach (var hitCollider in hitColliders)
            {
                Enemy enemy = hitCollider.GetComponent<Enemy>();
                if (enemy != null)
                {
                    enemy.TakeDamage(damage);
                    Debug.Log("Атака по врагу!");
                    return; // атакуем только одного врага за раз
                }
            }

            Debug.Log("Нет врагов в радиусе атаки");
        }
    }
}