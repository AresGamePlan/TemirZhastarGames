using UnityEngine;

public class Player : MonoBehaviour
{
    public Transform cameraTransform;
    public float Speed = 6f;
    public float ForceJump = 10f;
    public Transform spine002; // Перетащите сюда кость spine_002 в инспекторе

    public Transform LeftSholder, RightSholder;

    [Header("Настройки наклона")]
    [Range(0, 1)] public float spineBendWeight = 0.5f; // Сила изгиба (0.5 — золотая середина)
    [Range(-45, 45)] public float SholderOffSet = 0f;

    // Флаги
    private bool IsGrounded = false;



    private Vector3 _directionMove = Vector3.zero;

    // Компоненты
    private Rigidbody _rb;
    private Animator _animator;
    

    private void Start()
    {
        _rb = GetComponent<Rigidbody>();
        _animator = GetComponent<Animator>();
    }

    private void Update()
    {
        SyncWithCamera();
        CheckMoveDirection();
        CheckJumping();
        CheckIsFalling();

        if (Input.GetButtonDown("Submit"))
        {
            SitInCar();
        }
    }

    private void FixedUpdate()
    {
        SetMoveDirection();
    }

    private void SyncWithCamera()
    {
        if (cameraTransform == null) return;

        Vector3 targetRotation = cameraTransform.eulerAngles;
        targetRotation.x = 0;
        targetRotation.z = 0;
        transform.eulerAngles = targetRotation;
    }

    private void CheckMoveDirection()
    {
        float moveX = Input.GetAxis("Horizontal");
        float moveZ = Input.GetAxis("Vertical");

        Vector3 moveInput = (transform.forward * moveZ + transform.right * moveX).normalized;

        _directionMove = moveInput * Speed;
        _directionMove.y = _rb.velocity.y;

        bool isMoving = (moveX != 0 || moveZ != 0);
        _animator.SetBool("IsRun", isMoving);
    }

    private void SetMoveDirection()
    {
        _rb.velocity = _directionMove;
    }

    private void CheckJumping()
    {
        if (Input.GetButtonDown("Jump") && IsGrounded)
        {
            _rb.AddForce(Vector3.up * ForceJump, ForceMode.Impulse);
            _animator.SetBool("IsJumping", true);
        }
        else _animator.SetBool("IsJumping", false);
    }

    private void CheckIsFalling()
    {
        if (_rb.velocity.y <= -2f && !IsGrounded)
        {
            _animator.SetBool("IsFalling", true);
        }
        else
        {
            _animator.SetBool("IsFalling", false);
        }

    }

    private void SitInCar()
    {
        Ray ray = new Ray(Camera.main.transform.position, Camera.main.transform.forward);
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit, 1f))
        {
            if (hit.collider.tag == "Car")
            {
                hit.collider.GetComponent<SitToCar>().StartCar();
            }
            Debug.Log("Попали в: " + hit.collider.name);

        }
    }

    private void OnTriggerStay(Collider other)
    {
        IsGrounded = true;
        _animator.SetBool("IsGrounded", true);
    }
    private void OnTriggerExit(Collider other)
    {
        IsGrounded = false;
        _animator.SetBool("IsGrounded", false);
    }
}
