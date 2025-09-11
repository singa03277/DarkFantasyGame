using UnityEngine;

public class Movement : MonoBehaviour
{
    Rigidbody2D CharacterRb;
    [SerializeField] float MovementSpeed = 2f;

    void Awake()
    {
        CharacterRb = GetComponent<Rigidbody2D>();
    }
    void Start()
    {

    }
    void Update()
    {
        transform.position += new Vector3(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"), 0) * MovementSpeed * Time.deltaTime;
    }
}
