using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using UnityEngine.UIElements;

public class BasePlayer : MonoBehaviour
{
    [SerializeField] protected int m_playerNumber;
    [SerializeField] protected float m_moveSpeed;
    [SerializeField] protected Vector3 m_position;
    [SerializeField] protected Vector2 m_movementDirection;
    [SerializeField] protected UnityEngine.UI.Image m_Image;
    [SerializeField] protected Animator m_animator;
    [SerializeField] protected BaseBullet[] m_bullets;
    [SerializeField] protected int[] m_ammo;
    [SerializeField] protected int m_maxHealth;
    [SerializeField] protected int m_currentHealth;
    [SerializeField] protected PlayerInput m_playerInput;
    [SerializeField] protected Rigidbody2D m_rigidBody;


    protected int m_currentBulletIdx;
    protected int m_currentBulletAmmo;

    public bool isAlive;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        isAlive = true;
        m_currentHealth = m_maxHealth;
        m_playerInput.actions["Move"].performed += ctx => HandleOnMovement(ctx.ReadValue<Vector2>());
        m_playerInput.actions["Move"].canceled += ctx => HandleOnMovement(Vector2.zero);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void FixedUpdate()
    {
        if (m_movementDirection != Vector2.zero)
        {
            transform.Translate(m_movementDirection * m_moveSpeed * Time.deltaTime);
        }
    }

    private void HandleOnMovement(Vector2 moveDirection)
    {
        m_movementDirection = moveDirection;
    }
}
