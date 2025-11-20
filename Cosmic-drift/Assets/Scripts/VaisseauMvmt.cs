using UnityEngine;

public class CarMovementCollision : MonoBehaviour
{
    public float speed = 5f;
    private float direction = 1f; 

    void Start()
    {
        
    }

    void Update()
    {
        // Le mouvement de la voiture
        transform.Translate(Vector2.left * speed * direction * Time.deltaTime);
    }

    //Appelé quand la voiture touche les murs
    private void OnTriggerEnter2D(Collider2D other)
    {
        
        if (other.CompareTag("Wall"))
        {
            direction *= -1;
            FlipCar();
        }
    }

    //Tourne la voiture
    void FlipCar()
    {
        Vector3 scale = transform.localScale;
        scale.x *= -1;
        transform.localScale = scale;
    }
}