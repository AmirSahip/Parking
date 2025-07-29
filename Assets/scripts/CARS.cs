using UnityEngine;

public class CARS : MonoBehaviour
{
    public float speed = 5f;
    private Rigidbody _rb;
    private bool isMoving = false;

    void Start()
    {
        _rb = GetComponent<Rigidbody>();
    }

    void OnMouseDown()
    {
        Debug.Log("Машина нажата!");
        isMoving = true;
    }

    void FixedUpdate()
    {
        if (isMoving)
        {
            _rb.MovePosition(transform.position + transform.forward * speed * Time.fixedDeltaTime);
        }
    }
}