using UnityEngine;

public static class VectorUtility
{
    // Projects a vector onto a plane defined by its normal.
    public static Vector3 ProjectOnPlane(Vector3 vectorToProject, Vector3 planeNormal)
    {
        return vectorToProject - planeNormal * Vector3.Dot(vectorToProject, planeNormal);
    }
}
