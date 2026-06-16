using UnityEngine;
using System.Collections;

[RequireComponent(typeof(Rigidbody))]
public class BallController : MonoBehaviour
{
    public enum BallState { Idle, EnemyServe, PlayerCourtBounce, PlayerReturned, OutOfBounds }
    public BallState currentState = BallState.Idle;

    [Header("Bounce Settings (Floor)")]
    [SerializeField] private float bounceHeightFactor = 0.8f; // Qué tan alto rebota respecto a la velocidad de caída
    [SerializeField] private float bounceSpeedRetention = 0.75f; // Cuánta velocidad horizontal mantiene

    [Header("Audio & Visuals (Optional)")]
    [SerializeField] private GameObject hitEffect;

    private Rigidbody rb;
    private Vector3 targetPosition;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    /// <summary>
    /// Lanza la pelota hacia un objetivo exacto describiendo una parábola.
    /// </summary>
    public void LaunchTowards(Vector3 target, float duration, BallState newState)
    {
        currentState = newState;
        targetPosition = target;

        // Ponemos el Rigidbody en Kinematic mientras vuela para control absoluto si se desea,
        // pero para que use la gravedad de Unity de forma predictiva lo dejamos no-kinematic con la velocidad exacta.
        rb.isKinematic = false;
        rb.velocity = CalculateVelocityToTarget(transform.position, target, duration);
    }

    /// <summary>
    /// Ecuación cinemática: v = (Δx / t) - (0.5 * g * t)
    /// </summary>
    private Vector3 CalculateVelocityToTarget(Vector3 start, Vector3 end, float time)
    {
        Vector3 distance = end - start;
        Vector3 distanceXZ = distance;
        distanceXZ.y = 0f; // Distancia en el plano horizontal

        float sX = distanceXZ.magnitude;
        float sY = distance.y;

        // Velocidad horizontal constante
        float V_x = sX / time;

        // Velocidad vertical afectada por la gravedad de Unity
        float V_y = (sY / time) - (0.5f * Physics.gravity.y * time);

        // Recomponer el vector de velocidad
        Vector3 velocityTarget = distanceXZ.normalized * V_x;
        velocityTarget.y = V_y;

        return velocityTarget;
    }

    private void OnCollisionEnter(Collision collision)
    {
        // 1. REBOTE EN EL PISO (Cancha del jugador)
        if (collision.gameObject.CompareTag("Floor") && currentState == BallState.EnemyServe)
        {
            // Guardamos la velocidad justo antes del impacto
            Vector3 currentVelocity = rb.velocity;

            // CORRECCIÓN 1: Si Unity ya frenó la pelota en este frame, usamos las velocidades relativas del impacto
            if (Mathf.Abs(currentVelocity.y) < 0.1f)
            {
                currentVelocity = collision.relativeVelocity;
            }

            // Calculamos las nuevas velocidades artificiales
            float newVy = Mathf.Abs(currentVelocity.y) * bounceHeightFactor;
            float newVx = currentVelocity.x * bounceSpeedRetention;
            float newVz = currentVelocity.z * bounceSpeedRetention;

            // CORRECCIÓN 2: Limpiamos fuerzas acumuladas del Rigidbody para evitar fricciones raras
            rb.angularVelocity = Vector3.zero;
            rb.velocity = Vector3.zero;

            // CORRECCIÓN 3: Despegamos la pelota un milímetro del piso para romper el contacto físico continuo
            transform.position += Vector3.up * 0.05f;

            // Aplicamos la nueva velocidad de rebote
            rb.velocity = new Vector3(newVx, newVy, newVz);

            // Cambiamos el estado para que el jugador ahora pueda pegarle
            currentState = BallState.PlayerCourtBounce;
            return;
        }
    }

    public void ResetBall(Vector3 position)
    {
        rb.velocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;
        transform.position = position;
        currentState = BallState.Idle;
    }
}