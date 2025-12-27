using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.U2D.Animation;

public class Player : MonoBehaviour
{
    Rigidbody2D rb;

    SpriteRenderer playerSprite;
    public Sprite marioStanding;
    public Sprite marioRunning;
    public Sprite marioSkidding;
    public Sprite marioJumping;

    public float speed= 3f;
    public float jumpForce = 8f;

    // mario toca la tierra
    bool isGrounded = false;

    // mario es chico
    bool isBig = false;

    public float minSpeed = -5f;
    public float maxSpeed = 5f;
    public float acceleration = 20f;
    public float decceleration = 30f;

    // Deteccion de suelo

    // Transform que sirve como punto de referencia.
    // Es un GameObject vacío hijo del Player, colocado debajo de los pies.
    // Solo usamos su posición para saber dónde comprobar el suelo.
    public Transform groundCheck;

    // Tamaño de la caja de detección del suelo.
    // Vector2(x, y):
    // x = ancho de la caja
    // y = alto de la caja (muy bajo para no detectar paredes).
    // SerializeField permite editarlo en el Inspector aunque sea private.
    [SerializeField] private Vector2 groundCheckSize = new Vector2(0.8f, 0.1f);

    // LayerMask que filtra qué layers cuentan como suelo.
    // Solo los colliders que estén en esta layer (ground) serán detectados.
    public LayerMask groundLayer;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // dar acceso libre al Rigidbody2D en unity desde C#
        rb = GetComponent<Rigidbody2D>();
        // dar acceso libre al SpriteRenderer en unity desde C#
        playerSprite = GetComponent<SpriteRenderer>();
    }

    // Update is called once per frame
    void Update()
    {
        // Physics2D.OverlapBox() Comprueba si una caja invisible debajo del jugador
        // está tocando algún collider de la layer groundLayer.
        // - groundCheck.position -> centro de la caja
        // - groundCheckSize      -> tamaño de la caja
        // - 0f                  -> rotación (sin rotar)
        // - groundLayer          -> filtro de capas
        // Devuelve true si hay suelo, false si no.
        isGrounded = Physics2D.OverlapBox(groundCheck.position, groundCheckSize, 0f, groundLayer);
        Move();
        Jump();
        SpriteStateCheck();
    }

    private void Jump()
    {
        // al presionar space y si Player esta en el piso
        if(Keyboard.current.spaceKey.wasPressedThisFrame && isGrounded)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
            isGrounded = false;
        }
    }

    private void Move()
    {
        float move = 0f;
        float sprintMult = 1f;

        // multiplicador de velocidad al shift
        if (Keyboard.current.shiftKey.isPressed && isGrounded) sprintMult= 1.5f;
        // mover <- a , d ->
        if (Keyboard.current.aKey.isPressed) move = -1f * sprintMult;
        if (Keyboard.current.dKey.isPressed) move = 1f * sprintMult;

        // velocidad maxima objetivo
        float targetSpeed = move * maxSpeed * sprintMult;

        // calculo de la tasa de aceleracion.
        // si hay input :acelerar, si no: desacelerar


        float accelRate;
        if (isGrounded)
        {
            accelRate = (Mathf.Abs(move) > 0.01f) ? acceleration : decceleration;
        }
        else
        {
            accelRate = (Mathf.Abs(move) > 0.01f) ? acceleration * 0.5f : 0f;
        }

            // llegar a targetSpeed gradualmente
            // rb.linearVelocity.x          velocidad actual
            // targetSpeed,                 velocidad deseada
            // accelRate* Time.deltaTime    qué tan rápido cambia
            float newX = Mathf.MoveTowards(rb.linearVelocity.x, targetSpeed, accelRate * Time.deltaTime);

        rb.linearVelocity = new Vector2(newX, rb.linearVelocity.y);

        // girar horizontalmente el sprite segun la velocidad en x de Player
        if (rb.linearVelocity.x > 0.1f) playerSprite.flipX = false;
        else if (rb.linearVelocity.x < -0.1f) playerSprite.flipX = true;
    }

    private void SpriteStateCheck()
    {
        if (!isGrounded)
        {
            playerSprite.sprite = marioJumping;
        }
        else if(Mathf.Abs(rb.linearVelocity.x) > 0.1f){
            playerSprite.sprite = marioRunning;
        }
        else
        {
            playerSprite.sprite = marioStanding;
        }
    }

    // ---------- DEBUG VISUAL (SOLO EN EDITOR) ----------

    // Dibuja una caja roja en la escena cuando el Player está seleccionado.
    // Sirve para ver visualmente el área real del groundCheck
    // y ajustar posición o tamaño sin probar a ciegas.
    void OnDrawGizmosSelected()
    {
        // Evita errores si groundCheck no está asignado
        if (groundCheck == null) return;

        Gizmos.color = Color.red;

        // Dibuja la caja con la misma posición y tamaño del OverlapBox
        Gizmos.DrawWireCube(groundCheck.position, groundCheckSize);
    }
}
