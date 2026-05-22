using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    [Header("Player Config")]
    private CharacterController controller;
    [SerializeField] private float speedMoviment = 3f;
    [SerializeField] private float gravity = -9.81f;

    private Vector2 moveInput;
    private Vector3 velocity;

    [Header("Animation")]
    private Animator anim;
    public bool Walking;

    [Header("Camera")]
    [SerializeField] private GameObject playerCamera;

    [Header("Particles")]
    [SerializeField] private ParticleSystem fxAtack;
    private bool isAttacking;

    private void Start()
    {
        controller = GetComponent<CharacterController>();
        anim = GetComponent<Animator>();
    }
    private void Update()
    {
        PlayerMoviment();
    }
    public void OnAttack()
    {
        PlayerAtack();
    }
    public void OnMove(InputValue value)
    {
        moveInput = value.Get<Vector2>();
    }
    private void PlayerMoviment()
    {
        Vector3 direction =
            new Vector3(moveInput.x, 0, moveInput.y);
        controller.Move
            (direction * speedMoviment * Time.deltaTime);

        if (direction.magnitude > 0.1f)
        {
            Walking = true;

            float targetAngle = Mathf.Atan2(direction.x, direction.z) * Mathf.Rad2Deg;//calcule angle based on direction
            Quaternion targetRotation = Quaternion.Euler(0, targetAngle, 0);//smooth the rotation

            //Charater rotation based on moviment
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, Time.deltaTime * 10f);
        }
        else
        {
            Walking = false;
        }

        if (controller.isGrounded && velocity.y < 0)
        {
            velocity.y = -2f;
        }

        velocity.y += gravity * Time.deltaTime;
        controller.Move(velocity * Time.deltaTime);

        anim.SetBool("Walking", Walking);
    }

    private void PlayerAtack()
    {
        anim.SetTrigger("triggerAtack");
        fxAtack.Emit(1);
        isAttacking = true;
    }

    private void OnTriggerEnter(Collider other)
    {
        switch (other.gameObject.tag)
        {
            case "CamTrigger":
                playerCamera.SetActive(true);
                break;
        }
    }
    private void OnTriggerExit(Collider other)
    {
        switch (other.gameObject.tag)
        { 
            case "CamTrigger":
                playerCamera.SetActive(false);
                break;
        }
    }
}
