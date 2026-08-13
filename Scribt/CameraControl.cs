using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class CameraControl : MonoBehaviour
{
    // Start is called before the first frame update


    public GameObject Now;

    private Vector3 OriginalPosition;
    private GameManager gameManager;
    public Transform Targetpos;

    public bool Lock = false;
    public float ControlX = 11;
    public float ControlY = 12;
    public float ControlZ = -8;

    public float MaxControlX = 11;
    public float MaxControlY = 12;
    public float MaxControlZ = -8;

    public float X = 11;
    public float Y = 12;
    public float Z = -8;
    public Pointer pointer;
    public float rate = 1f;



    public float smoothSpeed = 5f; // Add this field at the top
    public bool AutoLock = false;


    void Start()
    {
        OriginalPosition = this.transform.position;
        gameManager = FindAnyObjectByType<GameManager>().GetComponent<GameManager>();
        Now = GameObject.FindWithTag("Enemy");
        pointer = FindAnyObjectByType<Pointer>();
    }

    // Update is called once per frame
    void Update()
    {
        HandleEscapeKey();

        if (Lock)
        {
            HandleLockMode();
        }
        else
        {
            HandleFreeMode();
        }
    }


        public void Onclick(GameObject NewTarget)
        {
            Now = NewTarget;
            Targetpos = Now.transform;
            Lock = true;
        }

    void HandleEscapeKey()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            AutoLock = false;
            Lock = false;
            Targetpos = null;
            gameManager.ChangeControl(null);

            if (pointer != null && pointer.currentPointer != null)
            {
                Destroy(pointer.currentPointer);
            }
        }
    }

    void HandleLockMode()
    {
        if (Now == null)
        {
            Now = GameObject.FindWithTag("Enemy");
            if (Now != null)
            {
                Targetpos = Now.transform;
                gameManager.ChangeControl(Now);
            }
        }

        if (Targetpos != null)
        {
            AutoLock = false;
            Control(Targetpos);
        }
    }

    void HandleFreeMode()
    {
        if (!AutoLock)
        {
            if (Targetpos != null)
            {
                Control(Targetpos);
            }
            else
            {

                transform.position = Vector3.Lerp(transform.position, OriginalPosition + new Vector3(ControlX, ControlY, ControlZ), Time.deltaTime * smoothSpeed);
            }
        }
        else
        {
            transform.position = Vector3.Lerp(transform.position, OriginalPosition, Time.deltaTime * smoothSpeed);
        }

        if (Input.GetKey(KeyCode.S) && ControlX < MaxControlX)
        {
            ControlX += rate;
        }
        if (Input.GetKey(KeyCode.LeftShift)&& ControlY < MaxControlY)
        {
            ControlY += rate;
        }
        if (Input.GetKey(KeyCode.D) && ControlZ < MaxControlZ)
        {
            ControlZ += rate;

            
        }
        if (Input.GetKey(KeyCode.LeftControl) && ControlY > -MaxControlY)
        {
            ControlY -= rate;
        }
        if (Input.GetKey(KeyCode.W) && ControlX > -MaxControlX)
        {
            ControlX -= rate;
        }
        if (Input.GetKey(KeyCode.A) && ControlZ > -MaxControlZ)
        {
            ControlZ -= rate;
        }
        
    }



    public void Control(Transform Tar)
    {
        Vector3 desiredPosition = new Vector3(
            Tar.position.x + X,
            Tar.position.y + Y,
            Tar.position.z + Z
        );
        transform.position = Vector3.Lerp(transform.position, desiredPosition, Time.deltaTime * smoothSpeed);
    }

}
