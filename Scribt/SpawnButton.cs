using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.AI;

public class SpawnButton : MonoBehaviour
{
    public GameObject PrefabToSpawn;
    public int Many = 5;
    public Button button;
    public Text text;
    public LayerMask groundLayer; // assign this to your ground/NavMesh layer in Inspector

    private bool isWaitingToSpawn = false;

    void Start()
    {

        text.text = Many.ToString();
        button.onClick.AddListener(ArmNextSpawn);
        
    }

    void Update()
    {
        if (isWaitingToSpawn && Input.GetKeyDown(KeyCode.Mouse0)) // Mouse1 clicked
        {
            TrySpawnAtMousePosition();
        }
    }

    void ArmNextSpawn()
    {
        if (Many > 0)
        {
            isWaitingToSpawn = true;
        }
    }

    void TrySpawnAtMousePosition()
    {
        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        RaycastHit hit;

        // Raycast to ground layer
        if (Physics.Raycast(ray, out hit, 250f, groundLayer))
        {
            Instantiate(PrefabToSpawn, hit.point, Quaternion.identity);
            Many--;
            text.text = Many.ToString();
            
        }
        isWaitingToSpawn = false;
    }
}
