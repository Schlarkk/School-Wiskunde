using UnityEngine;

public class newnew : MonoBehaviour
{

    [SerializeField] Transform A;
    [SerializeField] Transform B;

    [SerializeField] GVector GVectorA;
    [SerializeField] GVector GVectorB;

    [SerializeField] LineRenderer ler;

    Vector3 supportVector;
    Vector3 directionVector;

    void Update()
    {
        supportVector = A.position;
        GVectorA.vec = supportVector;

        directionVector = B.position - A.position;
        directionVector = directionVector.normalized;

        GVectorB.transform.localPosition = new Vector3(A.position.x, A.position.y, 0);
        GVectorB.vec = directionVector;

        ler.SetPosition(0, supportVector + -6*directionVector);
        ler.SetPosition(1, supportVector + 6*directionVector);
    }
}
