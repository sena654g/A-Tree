using UnityEngine;
using TMPro;
public class PlayerController : MonoBehaviour
{
    public float cameraDistance = 4f;
    public float cameraCollisionOffset = 0.2f;
    public float speed = 6f;
    public float jumpForce = 7f;
    public float mouseSensitivity = 2f;
    public float turnSmoothTime = 0.1f;
    public float gravity = -10f;
    private float turnSmoothVelocity;
    private float xRotation = 0f;
    private float yRotation = 0f;
    public Transform cameraPivot;
    public Transform cam;
    private Rigidbody rb;
    private bool isGrounded;
    Animator animator;
    private Vector3 startPos;
    Vector3 currentVelocity;
    public float acceleration = 15f;
    public float deceleration = 10f;

    [Header("足音")]
    public AudioSource footstepAudioSource;

    [Header("ジャンプ音")]
    public AudioSource jumpAudioSource;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        animator = GetComponent<Animator>();
        Cursor.lockState = CursorLockMode.Locked;
        startPos = transform.position;

        if (footstepAudioSource != null)
        {
            footstepAudioSource.loop = true;
        }
    }
    void Update()
    {
        if (PauseMenu.IsPaused) return; // ← これを一番上に追加
        // --- マウス回転 ---
        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity;
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity;
        yRotation += mouseX;
        xRotation -= mouseY;
        xRotation = Mathf.Clamp(xRotation, -70f, 70f);
        // --- 移動入力 ---
        Vector3 direction = new Vector3(Input.GetAxisRaw("Horizontal"), 0f, Input.GetAxisRaw("Vertical")).normalized;
        Vector3 move = Vector3.zero;
        if (direction.magnitude >= 0.1f)
        {
            float targetAngle = Mathf.Atan2(direction.x, direction.z) * Mathf.Rad2Deg + cam.eulerAngles.y;
            float angle = Mathf.SmoothDampAngle(transform.eulerAngles.y, targetAngle, ref turnSmoothVelocity, turnSmoothTime);
            transform.rotation = Quaternion.Euler(0f, angle, 0f);
            Vector3 moveDir = Quaternion.Euler(0f, targetAngle, 0f) * Vector3.forward;
            move = moveDir * speed;
        }
        cameraPivot.rotation = Quaternion.Euler(xRotation, yRotation, 0f);
        rb.MovePosition(rb.position + move * Time.deltaTime);
        // ジャンプ
        if (Input.GetButtonDown("Jump") && isGrounded)
        {
            rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);

            if (jumpAudioSource != null)
            {
                jumpAudioSource.Play();
            }
        }
        animator.SetFloat("Speed", move.magnitude);
        animator.SetBool("IsGrounded", isGrounded);

        if (transform.position.y < -10f)
        {
            Respawn();
        }
        HandleCameraCollision();
        rb.linearVelocity += Vector3.up * gravity * Time.deltaTime;//

        // 足音の再生制御
        UpdateFootsteps(move.magnitude);
    }
    void Respawn()
    {
        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;
        transform.position = startPos;
    }
    void HandleCameraCollision()
    {
        Vector3 dir = (cam.position - cameraPivot.position).normalized;
        RaycastHit hit;
        if (Physics.Raycast(cameraPivot.position, dir, out hit, cameraDistance))
        {
            cam.localPosition = new Vector3(0, 0, -(hit.distance - cameraCollisionOffset));
        }
        else
        {
            cam.localPosition = new Vector3(0, 0, -cameraDistance);
        }
    }
    void OnCollisionStay(Collision collision)
    {
        foreach (ContactPoint contact in collision.contacts)
        {
            if (contact.normal.y > 0.5f)
            {
                isGrounded = true;
                return;
            }
        }
    }
    void OnCollisionExit(Collision collision)
    {
        isGrounded = false;
    }

    void UpdateFootsteps(float moveMagnitude)
    {
        if (footstepAudioSource == null) return;

        bool isMoving = moveMagnitude > 0.1f && isGrounded;

        if (isMoving && !footstepAudioSource.isPlaying)
        {
            footstepAudioSource.Play();
        }
        else if (!isMoving && footstepAudioSource.isPlaying)
        {
            footstepAudioSource.Stop();
        }
    }

    void OnFootstep()
    {
        // 何もしない（警告を消すためだめの空実装）
    }
}