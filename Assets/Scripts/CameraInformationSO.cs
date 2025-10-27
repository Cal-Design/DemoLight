using UnityEngine;

[CreateAssetMenu(fileName = "CameraInformationSO", menuName = "Scriptable Objects/CameraInformationSO")]
public class CameraInformationSO : ScriptableObject
{
    public Vector3 MyLightPosition;
    public Vector3 MyLightDirection;
    public float MyLightAngle;
}
