using UnityEngine;

public class line : MonoBehaviour
{

    [SerializeField] private Transform A;
    [SerializeField] private Transform B;
    [SerializeField] private Transform C;
    [SerializeField] private Transform D;
    [SerializeField] private LineRenderer lr;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        lr = GetComponent<LineRenderer>();

        lr.positionCount = 5;
        lr.startWidth = 0.1f;
        lr.endWidth = 0.1f;

        lr.useWorldSpace = true;
    }

    // Update is called once per frame
    void Update()
    {
         lr.SetPosition(0, A.position);
         lr.SetPosition(1, B.position);
         lr.SetPosition(2, C.position);
         lr.SetPosition(3, D.position);
         lr.SetPosition(4, A.position);
    }
}
