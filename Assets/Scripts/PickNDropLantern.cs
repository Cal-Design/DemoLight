using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class PickNDropLantern : MonoBehaviour
{
    public GameObject LanternGameObject;
    public Camera mainCamera;
    public bool isDroped;

    // Update is called once per frame
    void Update()
    {
        if (LanternGameObject && mainCamera)
        {
            if (Input.GetKeyUp(KeyCode.Tab))
            {
                if (isDroped)
                {
                    Debug.Log("LanternPickUp");
                    LanternGameObject.transform.position = mainCamera.transform.position;
                    LanternGameObject.transform.rotation = mainCamera.transform.rotation;
                    LanternGameObject.transform.SetParent(mainCamera.transform);
                }
                else
                {
                    Debug.Log("LanternDrop");
                    LanternGameObject.transform.SetParent(null);
                }
                isDroped = !isDroped;
            }
        }
    }
}
