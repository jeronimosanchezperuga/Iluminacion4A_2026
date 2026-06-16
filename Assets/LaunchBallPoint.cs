using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LaunchBallPoint : MonoBehaviour
{
    BallController ballController;
    public Transform puntoPiqueCanchaJugador;
    // Start is called before the first frame update
    void Start()
    {
        ballController = FindObjectOfType<BallController>();
             
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            // Ejemplo de saque enemigo:
            // Manda la pelota de la posición actual del enemigo al centro de la cancha del jugador en 1.5 segundos
            ballController.LaunchTowards(puntoPiqueCanchaJugador.position, 1.5f, BallController.BallState.EnemyServe);
        }
    }
}
