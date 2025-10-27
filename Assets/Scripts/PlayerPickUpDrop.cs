using System;
using UnityEngine;

public class PlayerPickUpDrop : MonoBehaviour
{
    [SerializeField] private Transform playerCameraTransform;
    [SerializeField] float pickUpDistance = 2f;
    [SerializeField] private LayerMask pickUpLayerMask;
    
    private ObjectGrabbable _objectGrabbable;
    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.E))
        {
            if (_objectGrabbable == null)
            {
                if (Physics.Raycast(playerCameraTransform.position, playerCameraTransform.forward, out RaycastHit raycastHit, pickUpDistance,pickUpLayerMask))
                {
                    if (raycastHit.transform.TryGetComponent(out _objectGrabbable))
                    {
                        _objectGrabbable.Grab(playerCameraTransform);
                    }
                }
            }
            else
            {
                _objectGrabbable.Drop();
                _objectGrabbable = null;
            }
        }
    }
}
