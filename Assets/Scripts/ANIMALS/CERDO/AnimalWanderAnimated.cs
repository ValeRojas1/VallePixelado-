using UnityEngine;

public class AnimalWanderAnimated : MonoBehaviour
{
    [Header("Configuración")]
    public float wanderSpeed = 1.5f;
    public float changeInterval = 2.0f;
    
    private Animator animator;
    private Rigidbody2D rb;
    private SpriteRenderer sr;
    
    private Vector2 movementDirection;
    private float timer;
    
    void Start()
    {
        animator = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();
        sr = GetComponent<SpriteRenderer>();
        
        rb.gravityScale = 0;
        rb.freezeRotation = true;
        
        PickNewDirection();
    }
    
    void Update()
    {
        rb.linearVelocity = movementDirection * wanderSpeed;
        
        timer += Time.deltaTime;
        if (timer >= changeInterval)
        {
            PickNewDirection();
            timer = 0;
        }
        
        UpdateAnimations();
        ClampPosition();
    }
    
    void PickNewDirection()
    {
        int randomDir = Random.Range(0, 5);
        
        switch (randomDir)
        {
            case 0: movementDirection = Vector2.up; break;
            case 1: movementDirection = Vector2.down; break;
            case 2: movementDirection = Vector2.left; break;
            case 3: movementDirection = Vector2.right; break;
            case 4: movementDirection = Vector2.zero; break;
        }
    }
    
    void UpdateAnimations()
    {
        if (animator == null) return;
        
        bool isMoving = movementDirection.magnitude > 0.1f;
        animator.SetBool("IsMoving", isMoving);
        
        animator.SetFloat("MoveX", movementDirection.x);
        animator.SetFloat("MoveY", movementDirection.y);
        
        // SIN flipX - el Animator maneja las direcciones
    }
    
    void ClampPosition()
    {
        float x = Mathf.Clamp(transform.position.x, -45f, 45f);
        float y = Mathf.Clamp(transform.position.y, -45f, 45f);
        transform.position = new Vector2(x, y);
    }
}
