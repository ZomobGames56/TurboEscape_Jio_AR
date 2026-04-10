using UnityEngine;

public class SimpleRayCastScript : MonoBehaviour
{
    public Camera mainCamera; // Assign your main camera in the Inspector
    public GameObject target;
    void Update()
    {
        if (Input.GetMouseButtonDown(0)) // Detect left mouse button click
        {
            Ray ray = mainCamera.ScreenPointToRay(Input.mousePosition);
            RaycastHit hit;

            if (Physics.Raycast(ray, out hit, Mathf.Infinity))
            {
                target.transform.position = hit.point;
            }
        }
    }
}

