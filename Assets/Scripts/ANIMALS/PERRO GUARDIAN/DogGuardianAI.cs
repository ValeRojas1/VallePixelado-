using UnityEngine;

public class DogGuardianAI : MonoBehaviour
{
    [Header("Configuración")]
    public float moveSpeed = 3f;
    public float attackRange = 1f;
    
    private Transform targetPredator;
    private Rigidbody2D rb;
    private SpriteRenderer sr;
    private bool isAttacking = false;
    
    // Sistema de evasión
    private Vector2 avoidDirection = Vector2.zero;
    private float avoidTimer = 0f;
    private Animator animator;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        sr = GetComponent<SpriteRenderer>();
        animator = GetComponent<Animator>();
        rb.gravityScale = 0;
        
        // Ejecutar búsqueda cada 0.5 segundos
        InvokeRepeating(nameof(FindClosestPredator), 0f, 0.5f);
    }
    
    void FindClosestPredator()
    {
        if (isAttacking) return;
        
        // CORRECCIÓN: Usamos FindGameObjectsWithTag en lugar de buscar todo.
        // Esto evita que ataque al Spawner (que es Untagged) y mejora el rendimiento.
        GameObject[] enemies = GameObject.FindGameObjectsWithTag("Predator");
        
        GameObject closest = null;
        float closestDist = Mathf.Infinity;
        
        foreach (GameObject enemy in enemies)
        {
            // Doble seguridad: ignorarse a sí mismo (aunque el perro no debería tener tag Predator)
            if (enemy == gameObject) continue;

            float dist = Vector2.Distance(transform.position, enemy.transform.position);
            
            if (dist < closestDist)
            {
                closestDist = dist;
                closest = enemy;
            }
        }
        
        if (closest != null)
        {
            targetPredator = closest.transform;
            // Debug.Log solo si cambia de objetivo para no llenar la consola
            Debug.Log($"{gameObject.name} detectó amenaza: {closest.name}");
        }
    }
    
    void Update()
    {
        // Lógica de evasión temporal
        if (avoidTimer > 0)
        {
            avoidTimer -= Time.deltaTime;
        }
        
        // Estado de Ataque
        if (isAttacking)
        {
            rb.linearVelocity = Vector2.zero; // Unity 6 usa linearVelocity
            
            if (animator != null)
            {
                animator.SetBool("IsWalking", false);
                animator.SetBool("IsAttacking", true);
            }
            return;
        }
        
        // Sin objetivo: Idle
        if (targetPredator == null)
        {
            rb.linearVelocity = Vector2.zero;
            
            if (animator != null)
            {
                animator.SetBool("IsWalking", false);
                animator.SetBool("IsAttacking", false);
            }
            return;
        }
        
        // Persecución
        float dist = Vector2.Distance(transform.position, targetPredator.position);
        
        if (dist <= attackRange)
        {
            Attack();
        }
        else
        {
            MoveToTarget();
            
            if (animator != null)
            {
                animator.SetBool("IsWalking", true);
                animator.SetBool("IsAttacking", false);
            }
        }
    }
    
    void MoveToTarget()
    {
        // Si el objetivo desapareció (lo mató otro perro), salir
        if (targetPredator == null) return;

        Vector2 direction;
        
        if (avoidTimer > 0)
        {
            direction = avoidDirection;
        }
        else
        {
            direction = (targetPredator.position - transform.position).normalized;
        }
        
        rb.linearVelocity = direction * moveSpeed;
        
        // Flip del sprite según dirección
        if (direction.x > 0) sr.flipX = false;
        else if (direction.x < 0) sr.flipX = true;
    }
    
    void Attack()
    {
        if (targetPredator == null) return;

        rb.linearVelocity = Vector2.zero;
        isAttacking = true;
        
        Debug.Log($"{gameObject.name} MORDIDA LETAL A -> {targetPredator.name}");
        Invoke(nameof(KillPredator), 0.5f);
    }
    
    void KillPredator()
    {
        // Verificar que el objetivo siga existiendo antes de destruirlo
        if (targetPredator != null)
        {
            // ⭐ DAR PUNTOS AL JUGADOR (perro mata lobo)
            if (GameManager.Instance != null)
            {
                GameManager.Instance.AddScore(GameManager.Instance.pointsPerWolfKilled);
            }
            
            Destroy(targetPredator.gameObject);
        }
        
        targetPredator = null;
        isAttacking = false;
        
        // Buscar nuevo objetivo inmediatamente
        FindClosestPredator();
    }

    
    void OnCollisionEnter2D(Collision2D collision)
    {
        // Lógica de evasión de cercas
        if (collision.gameObject.CompareTag("Fence"))
        {
            // Calcular dirección perpendicular
            Vector2 currentDir = rb.linearVelocity.normalized;
            Vector2 perpDir1 = new Vector2(-currentDir.y, currentDir.x);
            Vector2 perpDir2 = new Vector2(currentDir.y, -currentDir.x);
            
            // Raycasts para ver cuál lado está libre
            RaycastHit2D hit1 = Physics2D.Raycast(transform.position, perpDir1, 2f);
            RaycastHit2D hit2 = Physics2D.Raycast(transform.position, perpDir2, 2f);
            
            if (hit1.collider == null) avoidDirection = perpDir1;
            else if (hit2.collider == null) avoidDirection = perpDir2;
            else avoidDirection = -currentDir; // Retroceder si está encerrado
            
            avoidTimer = 1f;
            
            // Pequeño empujón para despegarse
            rb.linearVelocity = Vector2.zero;
            transform.position = (Vector2)transform.position + (-currentDir * 0.2f);
        }
    }
}