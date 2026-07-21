using System.Threading;
using UnityEngine;

public class PlayerInput : MonoBehaviour
{
    private void Update()
    {
        OnMouseClick();
    }

    private void OnMouseClick()
    {
        if (Input.GetMouseButtonDown(0))
        {
            RaycastHit hit;
            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);

            if (Physics.Raycast(ray, out hit))
            {
                if (hit.transform.gameObject.TryGetComponent(out Cube cube))
                {
                    cube.HandleClick();
                }
            }
        }
    }
}
