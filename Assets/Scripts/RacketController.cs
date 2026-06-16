using UnityEngine;
using System.Collections.Generic;

public class RacketController : MonoBehaviour
{
    [Header("Racket Settings")]
    [SerializeField] private float minimumSwingSpeed = 1.5f; // Evita rebotes por tocar la pelota quieta
    [SerializeField] private float defaultReturnDuration = 1.2f; // Cuánto tarda la pelota en llegar al rival
    [SerializeField] private float maxValidAngle = 60f; // Ángulo máximo permitido respecto al frente (para tirar fuera)

    [Header("Court References")]
    [SerializeField] private Transform TargetZonesContainer; // Contenedor con las zonas de puntos
    [SerializeField] private Transform OutOfBoundsZone; // Transform donde irá la pelota si el tiro es malo

    private List<Transform> targetZones = new List<Transform>();
    private Vector3 lastPosition;
    private Vector3 racketVelocity;

    void Start()
    {
        // Guardamos las zonas de puntos disponibles
        foreach (Transform child in TargetZonesContainer)
        {
            targetZones.Add(child);
        }
        lastPosition = transform.position;
    }

    void Update()
    {
        // Calcular la velocidad de la raqueta frame a frame basada en la posición del control VR
        racketVelocity = (transform.position - lastPosition) / Time.deltaTime;
        lastPosition = transform.position;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Ball"))
        {
            BallController ball = other.GetComponent<BallController>();

            if (ball != null && (ball.currentState == BallController.BallState.EnemyServe || ball.currentState == BallController.BallState.PlayerCourtBounce))
            {
                // Verificar si el jugador hizo un "swing" con suficiente fuerza
                if (racketVelocity.magnitude < minimumSwingSpeed) return;

                // 1. EVALUAR DIRECCIÓN DE LA RAQUETA
                // Usamos el Forward horizontal (X, Z) de la raqueta para saber a dónde apunta
                Vector3 racketForward = transform.forward;
                racketForward.y = 0;
                racketForward.Normalize();

                // Evaluamos el ángulo respecto al "Frente Real" de la cancha (Vector3.forward o el eje de tu cancha)
                float angle = Vector3.Angle(Vector3.forward, racketForward);

                Transform chosenTarget = null;

                if (angle > maxValidAngle)
                {
                    // El golpe es muy malo o de espaldas, va afuera
                    chosenTarget = OutOfBoundsZone;
                    ball.LaunchTowards(chosenTarget.position, defaultReturnDuration, BallController.BallState.OutOfBounds);
                }
                else
                {
                    // El golpe es válido, buscamos la zona que mejor se alinee con la raqueta del jugador
                    chosenTarget = GetBestTargetZone(racketForward);

                    // Lanzamos la pelota mágicamente de forma asistida
                    ball.LaunchTowards(chosenTarget.position, defaultReturnDuration, BallController.BallState.PlayerReturned);
                }

                // Feedback Háptico opcional para VR (Añadir aquí si usas XR Toolkit)
                PlayHitEffects(other.transform.position);
            }
        }
    }

    private Transform GetBestTargetZone(Vector3 lookDirection)
    {
        Transform bestTarget = targetZones[0];
        float closestAngle = 180f;

        foreach (Transform zone in targetZones)
        {
            Vector3 directionToZone = (zone.position - transform.position);
            directionToZone.y = 0;
            directionToZone.Normalize();

            float angleToZone = Vector3.Angle(lookDirection, directionToZone);

            if (angleToZone < closestAngle)
            {
                closestAngle = angleToZone;
                bestTarget = zone;
            }
        }

        return bestTarget;
    }

    private void PlayHitEffects(Vector3 position)
    {
        // Efectos de sonido o partículas al impactar
    }

}