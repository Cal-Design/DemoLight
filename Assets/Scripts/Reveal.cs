using UnityEngine;
using UnityEngine.ProBuilder;
using UnityEngine.Serialization;

[ExecuteInEditMode]
public class Reveal : MonoBehaviour
{
    public float scale;
    public float seuil;
    [SerializeField]private MeshRenderer _meshRenderer;
    [SerializeField] private Light spotLight;
    private Vector3 _myLightPosition;
    private Vector3 _myLightDirection;
    private float _myLightAngle;
    //[SerializeField] private Collider _myCollider;
    
    private MeshFilter _meshFilter;
    void OnValidate()
    {
        _meshRenderer.sharedMaterial = GetComponent<Renderer>().sharedMaterial;
        //_myCollider = GetComponent<Collider>();
        _meshFilter =  GetComponent<MeshFilter>();
    }
	void Update ()
    {
        _myLightPosition = spotLight.transform.position;
        _myLightDirection = -spotLight.transform.forward;
        _myLightAngle = spotLight.spotAngle;
        _meshRenderer.material.SetVector("_MyLightPosition", _myLightPosition);
        _meshRenderer.material.SetVector("_MyLightDirection", _myLightDirection);
        _meshRenderer.material.SetFloat("_MyLightAngle", _myLightAngle);

        Vector3 dir = Vector3.Normalize(_myLightPosition - transform.position);
        scale = Vector3.Dot(dir, Vector3.Normalize(_myLightDirection));
        seuil = Mathf.Cos(_myLightAngle * (3.14f / 360));
        if(scale > seuil)
        {
            //_myCollider.isTrigger = false;
        } else
        {
            //_myCollider.isTrigger = true;
        }
    }

    void OnDrawGizmos()
    {
        Gizmos.DrawMesh(_meshFilter.sharedMesh, transform.position, transform.rotation, transform.localScale);
    }
}