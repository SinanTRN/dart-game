using UnityEngine;

public class DartController : MonoBehaviour
{
    [SerializeField] float moveSpeed = 5f;
    [SerializeField] float pullBackSpeed = 2f;

    Rigidbody rb;
    Vector3 startPosition;

    float pullValue = 0f;
    bool isPulled = false;
    bool isLaunched = false;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.isKinematic = true;
        startPosition = transform.position;
    }

    void Update()
    {
        if (isLaunched) return;

        MoveDart();
        ChargeThrow();

        if (Input.GetKeyUp(KeyCode.Space))
            LaunchDart();
    }

    void MoveDart()
    {
        float x = Input.GetAxis("Horizontal");
        float y = Input.GetAxis("Vertical");

        Vector3 movement = new Vector3(x, y, 0) * moveSpeed * Time.deltaTime;
        transform.Translate(movement, Space.World);
        
        // Dart hareket ettikçe baþlangýç pozisyonunu güncelle
        if (!Input.GetKey(KeyCode.Space))
        {
            startPosition = transform.position;
        }
    }

    void ChargeThrow()
    {
        if (Input.GetKey(KeyCode.Space))
        {
            pullValue += Time.deltaTime * pullBackSpeed;
            pullValue = Mathf.Clamp(pullValue, 0f, 1.5f);

            // Z ekseninde geri çek (global pozisyon kullanarak)
            transform.position = startPosition - new Vector3(0, 0, pullValue);
            isPulled = true;
        }
    }

    void LaunchDart()
    {
        if (!isPulled) return;

        rb.isKinematic = false;
        // Z yönünde (forward) fýrlat
        rb.AddForce(Vector3.forward * (pullValue * 200f));

        isLaunched = true;
    }
}
