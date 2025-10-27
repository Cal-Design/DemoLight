using System;
using UnityEngine;

public class ObjectGrabbable : MonoBehaviour
{
    private Camera _mainCamera;

    private void Start()
    {
        _mainCamera = Camera.main;
    }

    public void Grab(Transform grabPoint)
    {
        transform.position = _mainCamera.transform.position;
        transform.rotation = _mainCamera.transform.rotation;
        transform.SetParent(_mainCamera.transform);
        Debug.Log("LanternPickUp");
    }

    public void Drop()
    {
        transform.SetParent(null);
        Debug.Log("LanternDrop");
    }
}
