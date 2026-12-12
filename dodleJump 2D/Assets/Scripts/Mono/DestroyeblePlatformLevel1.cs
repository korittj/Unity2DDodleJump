using UnityEngine;

public class DestroyeblePlatformLevel1 : Platform
{
 protected override void OnCollisionEnter2D(Collision2D col)
    {
        base.OnCollisionEnter2D(col);
        Destroy(gameObject);
    }
}
