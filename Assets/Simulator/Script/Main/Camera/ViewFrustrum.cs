using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ViewFrustrum : MonoBehaviour
{
    public float horizontalOblique = 0.0f;
    public float verticalOblique = 0.0f;
    public bool setEveryFrame = false;
    // Start is called before the first frame update
    void Start()
    {
        setObliqueFrustrum(horizontalOblique, verticalOblique);
    }

    // Update is called once per frame
    void Update()
    {
        if(setEveryFrame)
        {
            setObliqueFrustrum(horizontalOblique, verticalOblique);
        }
    }

    void setObliqueFrustrum(float h, float v) 
    {
        Matrix4x4 mat = GetComponent<Camera>().projectionMatrix;
        mat[0, 2] = h;
        mat[1, 2] = v;
        GetComponent<Camera>().projectionMatrix = mat;
    }
}
