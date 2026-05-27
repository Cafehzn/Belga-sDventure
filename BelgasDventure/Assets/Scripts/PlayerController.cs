using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    [Header("Player Config")]
    private PlayerController player;
    private CharacterController controller;
    [SerializeField] private float speedMoviment = 3f;
    [SerializeField] private float gravity = -9.81f;
    public float playerHP = 100f;
    public float currentHP;

    private Vector2 moveInput;
    private Vector3 velocity;

    [Header("Animation")]
    private Animator anim;
    public bool Walking;
    public bool Death = false;
    private bool getDamage;

    [Header("Camera")]
    [SerializeField] private GameObject playerCamera;

    [Header("Particles")]
    [SerializeField] private ParticleSystem fxAtack;
    private bool isAttacking;

    [Header("Attack")]
    public Transform hitBox;
    [Range(0.2f, 1f)]
    public float hitRange = 0.5f;
    [SerializeField] private LayerMask hitLayer;
    [SerializeField] private Collider[] hitInfo;
    public int amoutDmg;

    private void Start()
    {
        controller = GetComponent<CharacterController>();
        anim = GetComponent<Animator>();
    }
    private void Update()
    {
        if (Death) return;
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
        if (Death) return;

        if (!isAttacking)
        {
            anim.SetTrigger("triggerAtack");
            fxAtack.Emit(1);
            isAttacking = true;

            hitInfo = Physics.OverlapSphere
                (hitBox.position, hitRange, hitLayer);

            foreach (Collider hit in hitInfo)
            {
                hit.gameObject.SendMessage("GetHit", amoutDmg, SendMessageOptions.DontRequireReceiver);
            }
        }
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
    private void AtackEnd()
    {
        isAttacking = false;
    }
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.purple;
        Gizmos.DrawWireSphere(hitBox.position, hitRange);
    }

    public void GetHit(float damage)
    {
        if (Death) return;

        currentHP = playerHP;
        getDamage = true;

        currentHP -= damage;

        anim.SetTrigger("Hit");

        if (playerHP <= 0)
        {
            PlayerDeath();
        }
    }

    private void PlayerDeath()
    {
        Death = true;
        getDamage = false;

        anim.SetBool("Death", true);

        controller.enabled = false;

        Destroy(gameObject, 3f);
    }
}
