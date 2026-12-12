using UnityEngine;

public class Platform : MonoBehaviour
{
    [Header("Variables")]
    [Range(5f, 20f)]
    [SerializeField]
    protected float jumpForce;

   protected virtual void OnCollisionEnter2D(Collision2D col)
   {
      if (col.relativeVelocity.y < 0.0f)
      {
            if (col.gameObject.TryGetComponent<Rigidbody2D>(out Rigidbody2D rb))
            {
              rb.linearVelocityY = jumpForce;
            }
      }


   }

   
}
