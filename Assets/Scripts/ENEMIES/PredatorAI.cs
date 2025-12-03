using UnityEngine;

public class PredatorAI_UltraSimple : MonoBehaviour
{
    [Header("Configuración")]
    public float speed = 3f;
    public float attackDistance = 1f;
    
    private Transform target;
    private Animator animator;
    private SpriteRenderer sr;
    private bool isAttacking = false;
    
    void Start()
    {
        animator = GetComponent<Animator>();
        sr = GetComponent<SpriteRenderer>();
    }
    
    void Update()
    {
        if (isAttacking) return;
        
        FindTarget();
        
        if (target != null)
        {
            float dist = Vector2.Distance(transform.position, target.position);
            
            if (dist > attackDistance)
            {
                Vector2 direction = (target.position - transform.position).normalized;
                transform.position = Vector2.MoveTowards(transform.position, target.position, speed * Time.deltaTime);
                
                if (animator != null)
                {
                    animator.SetBool("IsMoving", true);
                }
                
                if (direction.x > 0.1f) sr.flipX = false;
                else if (direction.x < -0.1f) sr.flipX = true;
                
                Debug.DrawLine(transform.position, target.position, Color.red);
            }
            else
            {
                Attack();
            }
        }
        else
        {
            if (animator != null)
            {
                animator.SetBool("IsMoving", false);
            }
        }
    }
    
    void Attack()
    {
        isAttacking = true;
        
        if (animator != null)
        {
            animator.SetTrigger("Attack");
            animator.SetBool("IsMoving", false);
        }
        
        Debug.Log($"{gameObject.name} ATACA {target.name}");
        
        Invoke(nameof(KillTarget), 0.5f);
    }
    
    void KillTarget()
    {
        if (target != null)
        {
            string victimName = target.name;
            
            // ⭐ NOTIFICAR AL GAMEMANAGER (lobo mató un cerdito)
            if (GameManager.Instance != null)
            {
                GameManager.Instance.OnPigKilled(victimName);
            }
            
            Destroy(target.gameObject);
        }
        
        target = null;
        isAttacking = false;
    }
    
    void FindTarget()
    {
        GameObject[] pigs = GameObject.FindGameObjectsWithTag("Animal");
        
        float closestDist = Mathf.Infinity;
        GameObject closest = null;
        
        foreach (GameObject pig in pigs)
        {
            if (pig == null) continue;
            
            float dist = Vector2.Distance(transform.position, pig.transform.position);
            if (dist < closestDist)
            {
                closestDist = dist;
                closest = pig;
            }
        }
        
        if (closest != null)
        {
            target = closest.transform;
        }
    }
}
