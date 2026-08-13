using System.Collections;
using System.Collections.Generic;
using UnityEngine.AI;
using UnityEngine;
using UnityEngine.UI;


public class Pointer : MonoBehaviour
{
    // Start is called before the first frame update

    public GameObject pointer;
    private CameraControl cameraControl;
    

    void Start()
    {
        cameraControl = FindAnyObjectByType<CameraControl>().GetComponent<CameraControl>();
        
    }

    // Update is called once per frame
    [HideInInspector] public GameObject currentPointer;


void Update()
{
    if (Input.GetKeyDown(KeyCode.Mouse1))
    {
        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        RaycastHit hitInfo;

        if (Physics.Raycast(ray, out hitInfo))
        {
            NavMeshHit navHit;
            if (NavMesh.SamplePosition(hitInfo.point, out navHit, 1.0f, NavMesh.AllAreas))
            {
                // Destroy previous pointer if exists
                if (currentPointer != null)
                {
                    Destroy(currentPointer);
                }

                currentPointer = Instantiate(pointer, new Vector3(navHit.position.x, navHit.position.y +1.5f, navHit.position.z), Quaternion.identity);
                
                if (!cameraControl.AutoLock && !cameraControl.Lock)
                {
                    cameraControl.Targetpos = currentPointer.transform;
                }
            }
        }
    }
}

}
