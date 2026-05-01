using UnityEngine;

public class ShipRadar : MonoBehaviour
{
    public float detectionRange = 100f;  // Radar range
    public int numberOfRays = 1;  // 360 degrees / numberOfRays
    public LayerMask targetLayer; 
    void Update()
    {
        float angleStep = 360f / numberOfRays;
        for (int i = 0; i < numberOfRays; i++)
        {
            float angle = i * angleStep;
            Vector3 direction = Quaternion.Euler(0, angle, 0) * transform.forward;

            Ray ray = new Ray(transform.position, direction);
            RaycastHit[] hits = Physics.RaycastAll(ray, 100f);

            foreach (RaycastHit hit in hits)
            {
                //Debug.Log("Intersection at: " + hit.point + " with " + hit.collider.name + " range " + Vector3.Distance(transform.position, hit.point) + " ray number " + i);
                Debug.DrawLine(ray.origin, hit.point, Color.cyan);
            }
        }
    }

    void OnDrawGizmos()
    {
        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(transform.position, detectionRange);  // 10f is the detection radius
    }
}
