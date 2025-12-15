using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class PlayerMotor3D : MonoBehaviour
{
    public float speed = 3.5f;
    public float gravity = -9.81f;
    public Transform cam;
    CharacterController controller;
    Vector3 velocity;

    void Awake(){ controller = GetComponent<CharacterController>(); }

    void Update()
    {
        float h = Input.GetAxis("Horizontal");
        float v = Input.GetAxis("Vertical");
        Vector3 dir = new Vector3(h, 0, v);
        if (dir.magnitude > 0.1f)
        {
            // move relative to camera
            Vector3 forward = cam ? Vector3.Scale(cam.forward, new Vector3(1,0,1)).normalized : Vector3.forward;
            Vector3 right = cam ? cam.right : Vector3.right;
            Vector3 move = (forward * v + right * h).normalized;
            controller.Move(move * speed * Time.deltaTime);
            transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(move), 10 * Time.deltaTime);
        }
        // gravity
        if (controller.isGrounded && velocity.y < 0) velocity.y = -2f;
        velocity.y += gravity * Time.deltaTime;
        controller.Move(velocity * Time.deltaTime);
    }
}
