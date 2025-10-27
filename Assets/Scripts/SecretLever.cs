using UnityEngine;

public class SecretLever : MonoBehaviour
{
    private Collider myCollider;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        myCollider = GetComponent<Collider>();
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyUp(KeyCode.E) && !myCollider.isTrigger)
        {
            Debug.LogWarning("A door opened somewhere in the dungeon...");
        }
    }
}
