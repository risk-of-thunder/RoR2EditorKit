using UnityEditor;
using UnityEngine;

namespace RoR2.Editor
{
    internal class HitBoxGizmoDrawer
    {
        private static Mesh cubeMesh = Resources.GetBuiltinResource<Mesh>("Cube.fbx");
        [DrawGizmo(GizmoType.Selected, typeof(HitBox))]
        private static void DrawGizmos(HitBox hitBox, GizmoType gizmoType)
        {
            Gizmos.color = Color.red;
            if (hitBox.showAsSphere)
            {
                var radius = Mathf.Max(hitBox.transform.lossyScale.x, hitBox.transform.lossyScale.y, hitBox.transform.lossyScale.z);
                Gizmos.DrawWireSphere(hitBox.transform.position, radius);
            } else 
            {
                Gizmos.DrawWireMesh(cubeMesh, hitBox.transform.position, hitBox.transform.rotation, hitBox.transform.lossyScale);
            }        
        }
    }
}
