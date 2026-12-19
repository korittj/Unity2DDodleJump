using UnityEngine;

public class DestroyeblePlatformLevel1 : Platform
{
 protected override void OnCollisionEnter2D(Collision2D col)
 {
        base.OnCollisionEnter2D(col);
        if (col.relativeVelocity.y < 0.0f) Destroy(gameObject);
    
 }
}
