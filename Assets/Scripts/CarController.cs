using UnityEngine;

public class CarController : MonoBehaviour
{
    public float aceleracion = 1.5f;
    public float desaceleracion = 2f;
    public float velocidadMaxima = 5f;
    public float velocidadGiro = 50f;

    private float velocidadActual = 0f;

    public bool moveForward = false;
    public bool moveBackwards = false;
    public bool rotateLeft = false;
    public bool rotateRight = false;

    void Update()
    {
        if (moveForward)
        {
            velocidadActual += aceleracion * Time.deltaTime;
        }

        if (moveBackwards)
        {
            velocidadActual -= aceleracion * Time.deltaTime;
        }

        velocidadActual = Mathf.Clamp(velocidadActual, -velocidadMaxima, velocidadMaxima);

        if (!moveForward && !moveBackwards)
        {
            if (velocidadActual > 0)
                velocidadActual -= desaceleracion * Time.deltaTime;
            else if (velocidadActual < 0)
                velocidadActual += desaceleracion * Time.deltaTime;

            //if (Mathf.Abs(velocidadActual) < 0.05f)
            //    velocidadActual = 0;
        }

        transform.Translate(Vector3.forward * velocidadActual * Time.deltaTime);

        if (rotateLeft)
        {
            transform.Rotate(Vector3.up, -velocidadGiro * Time.deltaTime * velocidadActual);
        }
        if (rotateRight)
        {
            transform.Rotate(Vector3.up, velocidadGiro * Time.deltaTime * velocidadActual);
        }
    }

    public void SetMoveForward(bool isMoving) => moveForward = isMoving;
    public void SetRotateLeft(bool isMoving) => rotateLeft = isMoving;
    public void SetRotateRight(bool isMoving) => rotateRight = isMoving;
    public void SetMoveBackwards(bool isMoving) => moveBackwards = isMoving;
}
