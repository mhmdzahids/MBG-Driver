using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WaypointNode : MonoBehaviour
{
    public List<WaypointNode> nextWaypoints = new List<WaypointNode>();
    public float speedLimit = 30f;
    public string laneName = "";

    private void OnDrawGizmos()
    {
        Gizmos.color = laneName == "LaneA" ? Color.green : Color.red;
        Gizmos.DrawSphere(transform.position, 0.5f);

        Gizmos.color = Color.yellow;
        foreach (var next in nextWaypoints)
        {
            if (next != null)
            {
                Gizmos.DrawLine(transform.position, next.transform.position);
                Vector3 mid = (transform.position + next.transform.position) / 2f;
                Gizmos.DrawSphere(mid, 0.15f);
            }
        }
    }
}
