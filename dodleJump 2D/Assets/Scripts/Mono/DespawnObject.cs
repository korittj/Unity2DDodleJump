using UnityEngine;

public class DespawnObject : MonoBehaviour
{
    private void OnBecameInvisible()
    {
        if (Camera.main == null) return;
        if (transform.position.y < Camera.main.transform.position.y - 10)
        {
            Destroy(gameObject);
        }

    }

}
