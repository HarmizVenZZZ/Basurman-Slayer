using UnityEngine;

public class PTestA : MonoBehaviour
{
    public float speed = 2;
    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.D)) transform.position += Vector3.right * speed;
        if (Input.GetKeyDown(KeyCode.A)) transform.position += Vector3.left * speed;
    }
    private void OnCollisionEnter(Collision collision)
    {
        Debug.Log("Enter A");
    }
    private void OnTriggerEnter(Collider other)
    {
        Debug.Log("Trigger A");
    }
}
