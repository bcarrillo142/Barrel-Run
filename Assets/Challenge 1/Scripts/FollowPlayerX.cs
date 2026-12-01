using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FollowPlayerX : MonoBehaviour
{
    public GameObject plane;
    private Vector3 offset = new Vector3(0, 5, -10); // achter en boven het vliegtuig

    // Update is called once per frame
    void Update()
    {
        // volg het vliegtuig
        transform.position = plane.transform.position + offset;

        // kijk altijd naar het vliegtuig
        transform.LookAt(plane.transform);
    }
}
