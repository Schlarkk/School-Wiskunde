using UnityEngine;

public class line1 : MonoBehaviour
{

    [SerializeField] private Transform A;
    [SerializeField] private Transform B;
    [SerializeField] private LineRenderer lr;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        lr = GetComponent<LineRenderer>();

        lr.positionCount = 3;
        lr.startWidth = 0.1f;
        lr.endWidth = 0.1f;

        lr.useWorldSpace = true;
    }

    // Update is called once per frame
    void Update()
    {
         lr.SetPosition(0, A.position);
         lr.SetPosition(1, B.position);
         lr.SetPosition(3, A.position);
    }
}
