using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FollowPlayerX : MonoBehaviour
{
    public GameObject plane;
    private Vector3 offset;

    // Start is called before the first frame update
    void Start()
    {
        offset = new Vector3(-10, 2, 0);
    }

    // Update is called once per frame
    void LateUpdate()
    {
        transform.position = plane.transform.position + plane.transform.rotation * offset;
        
    }
}
