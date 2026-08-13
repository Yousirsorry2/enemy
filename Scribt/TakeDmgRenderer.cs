using System.Collections;
using UnityEngine;

public class TakeDmgRenderer : MonoBehaviour
{
    public GameObject[] gameObjects;
    public Color color = Color.red;

    public void TakeDmgRender()
    {
        foreach (GameObject obj in gameObjects)
        {
            Renderer renderer = obj.GetComponent<Renderer>();
            if (renderer != null)
            {
                foreach (Material mat in renderer.materials)
                {
                    if (mat.HasProperty("_Color"))
                        StartCoroutine(FlashMaterial(mat));
                    
                }
            }
        }
    }
    IEnumerator FlashMaterial(Material mat)
    {
        
        Color original = mat.color;

        mat.color = color;
        yield return new WaitForSeconds(0.1f);

        mat.color = Color.white;
        yield return new WaitForSeconds(0.1f);

        mat.color = original;
    }
}
