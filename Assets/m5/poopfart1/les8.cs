using UnityEngine;

public class les8 : MonoBehaviour
{
    [SerializeField] Transform[] Points;
    [SerializeField] pLine[] Lines;
    [SerializeField] GVector[] Vectors;
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        Vectors[0].transform.position = Points[0].position;
        Vectors[0].vec = Points[1].position - Points[0].position;
    }
}
