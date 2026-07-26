using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public float moveSpeed = 5f;
    private CharacterController controller;
    private Transform cam;

    void Start()
    {
        controller = GetComponent<CharacterController>();
        cam = Camera.main.transform;
    }

    void Update()
    {
        float h = Input.GetAxisRaw("Horizontal");
        float v = Input.GetAxisRaw("Vertical");

        // Направления камеры (без наклона)
        Vector3 forward = cam.forward;
        Vector3 right = cam.right;
        forward.y = 0;
        right.y = 0;
        forward.Normalize();
        right.Normalize();

        // Вектор движения (строго по вертикалям камеры)
        Vector3 direction = (forward * v + right * h).normalized;

        // Блокировка диагонали (строго вверх/вниз/влево/вправо)
        if (h != 0 && v != 0)
        {
            // Приоритет вертикали (вверх/вниз) над горизонталью
            h = 0;
            direction = (forward * v + right * h).normalized;
        }

        if (direction.magnitude > 0.1f)
        {
            controller.Move(direction * moveSpeed * Time.deltaTime);
            transform.rotation = Quaternion.LookRotation(direction);
        }
    }
}