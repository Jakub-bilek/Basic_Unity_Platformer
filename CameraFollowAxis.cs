using UnityEngine;

public class CameraFollowAxis : MonoBehaviour
{
    public Transform hrac;
    public Transform limitVlevo;
    public Transform limitVpravo;
    private float fixniVyskaY;
    private Camera cam;

    void Start()
    {
        cam = GetComponent<Camera>();
        fixniVyskaY = transform.position.y;
    }

    void LateUpdate()
    {
        if (hrac == null || limitVlevo == null || limitVpravo == null) return;
        float halfWidth = cam.orthographicSize * cam.aspect;
        float minX = limitVlevo.position.x + halfWidth;
        float maxX = limitVpravo.position.x - halfWidth;
        float targetX = Mathf.Clamp(hrac.position.x, minX, maxX);
        transform.position = new Vector3(targetX, fixniVyskaY, transform.position.z);
    }
}