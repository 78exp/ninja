using UnityEngine;

public class DragAndDrop : MonoBehaviour
{
    private bool _isDragging = false;
    private Rigidbody2D _rb;
    private Animator _animator;
    private Vector2 _offset;
    private float _zCoord;
    private CraftStation _currentStation;

    private void Awake()
    {
        _animator = GetComponentInChildren<Animator>();
        _rb = GetComponent<Rigidbody2D>();
    }

    private void OnMouseDown()
    {
        _animator.SetBool("catch", true);
        StartDragging();

        // Освобождаем текущую станцию
        if (_currentStation != null)
        {
            _currentStation.ReleaseWorker();
            _currentStation = null;
        }
    }

    private void OnMouseUp()
    {
        _animator.SetBool("catch", false);
        StopDragging();
        TryAssignToStation();
    }

    private void StartDragging()
    {
        _isDragging = true;
        _zCoord = Camera.main.WorldToScreenPoint(transform.position).z;
        Vector3 mouseWorldPos = GetMouseWorldPos();
        _offset = (Vector2)(transform.position - mouseWorldPos);
    }

    private void StopDragging()
    {
        _isDragging = false;
    }

    private void FixedUpdate()
    {
        if (_isDragging)
        {
            Vector2 mouseWorldPos = (Vector2)GetMouseWorldPos();
            Vector2 targetPosition = mouseWorldPos + _offset;
            _rb.MovePosition(targetPosition);
        }
    }

    private Vector3 GetMouseWorldPos()
    {
        Vector3 mousePoint = Input.mousePosition;
        mousePoint.z = _zCoord;
        return Camera.main.ScreenToWorldPoint(mousePoint);
    }

    private void TryAssignToStation()
    {
        // Проверяем все коллайдеры в точке где находится рабочий
        Collider2D[] colliders = Physics2D.OverlapPointAll(transform.position);

        foreach (Collider2D collider in colliders)
        {
            CraftStation station = collider.GetComponent<CraftStation>();
            if (station != null && !station.IsOccupied)
            {
                station.AssignWorker(this);
                _currentStation = station;
                break;
            }
        }
    }
}