using UnityEngine;

public class NewMonoBehaviourScript : MonoBehaviour
{
    public float speed = 5f;

    public Rigidbody2D rb;
    public Animator anim;

    void FixedUpdate()
    {
        float horizontal = Input.GetAxisRaw("Horizontal");
        float vertical = Input.GetAxisRaw("Vertical");

        // Envia os valores DIRETOS para o animator
        anim.SetFloat("horizontal", horizontal);
        anim.SetFloat("vertical", vertical);

        // Movimento do player
        rb.linearVelocity = new Vector2(horizontal, vertical).normalized * speed;
    }
}