using UnityEngine;

public class GVector : MonoBehaviour
{
    
    public Vector3 vec = new Vector3(1, 3, 0);

    [SerializeField] Transform head;
    [SerializeField] LineRenderer lr;

    void Start()
    {
        
    }

    void Update()
    {
        lr.SetPosition(1, new Vector3(vec.magnitude, 0, 0));
        head.localPosition = new Vector3(vec.magnitude, 0, 0);
        transform.rotation = Quaternion.Euler(0, 0, Mathf.Atan2(vec.y, vec.x));

    }
}
