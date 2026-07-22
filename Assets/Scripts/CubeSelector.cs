using UnityEngine;

public class CubeSelector : MonoBehaviour
{
    [SerializeField] private ClickInput _clickInput;

    private void OnEnable() => _clickInput.OnClick += HandleClick;
    private void OnDisable() => _clickInput.OnClick -= HandleClick;
    
    private void HandleClick()
    {
        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);

        if (Physics.Raycast(ray, out RaycastHit hit))
        {
            if (hit.transform.gameObject.TryGetComponent(out Cube cube))
            {
                cube.HandleClick();
            }
        }
    }
}
