using System;
using UnityEngine;

public class CubeSelector : MonoBehaviour
{
    [SerializeField] private ClickInput _clickInput;

    private void OnEnable() => _clickInput.OnClick += HandleClick;
    private void OnDisable() => _clickInput.OnClick -= HandleClick;

    public event Action<Cube> OnCubeSelected;

    private void HandleClick()
    {
        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);

        if (Physics.Raycast(ray, out RaycastHit hit))
        {
            if (hit.transform.TryGetComponent(out Cube cube))
            {
                OnCubeSelected?.Invoke(cube);
            }
        }
    }
}
