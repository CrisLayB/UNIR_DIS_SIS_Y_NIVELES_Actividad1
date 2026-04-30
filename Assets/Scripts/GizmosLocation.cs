using UnityEngine;

public class GizmosLocation : MonoBehaviour
{
    [Header("Gizmo Configuration")]
    [SerializeField] private Color gizmoColor = Color.white;
    [SerializeField] private float gizmoRadius = 0.5f;
    [SerializeField] private bool showLabel = true;
    [SerializeField] private string label = "";

    private void OnDrawGizmos()
    {
        Gizmos.color = gizmoColor;
        Gizmos.DrawWireSphere(transform.position, gizmoRadius);

#if UNITY_EDITOR
        if (showLabel)
        {
            string displayLabel = string.IsNullOrEmpty(label) ? gameObject.name : label;
            UnityEditor.Handles.color = gizmoColor;
            UnityEditor.Handles.Label(transform.position + Vector3.up * (gizmoRadius + 0.15f), displayLabel);
        }
#endif
    }
}
