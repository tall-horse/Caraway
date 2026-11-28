using OddJelly.CarvedKingdoms;
using UnityEngine;

public class TestCommandCentre : MonoBehaviour
{
    private bool _isInPlacingMode = false;
    private HexBoard _hexBoard;
    [SerializeField] private CarvedTeam[] _tiles;
    private CarvedTeam _tileToPlace = null;
    private GameObject _previewTile = null;
    [SerializeField] private Material previewMaterial = null;

    private void Awake()
    {
        _hexBoard = FindAnyObjectByType<HexBoard>();
    }

    void Update()
    {
        if (Input.GetKeyUp(KeyCode.Alpha1))
        {
            if (_isInPlacingMode == true)
                return;
            _isInPlacingMode = true;
            _tileToPlace = _tiles[0];
            _previewTile = Instantiate(_tileToPlace.gameObject, Vector3.zero, Quaternion.identity);
            ApplyPreviewMaterial(_previewTile, previewMaterial);
        }

        if (Input.GetMouseButtonUp(0))
        {
            Vector2Int cell = GetCellUnderMouse();
            if (_tileToPlace != null)
            {
                _hexBoard.PlaceTile(_tileToPlace.gameObject, cell, 0);
                Destroy(_previewTile);
                _tileToPlace = null;
                _previewTile = null;
                _isInPlacingMode = false;
            }
        }

        if (_previewTile != null)
        {
            Vector2Int cell = GetCellUnderMouse();
            Vector3 position = HexBoard.CellToLocal(cell);
            _previewTile.transform.position = position;
        }
    }

    /// <summary>
    /// Returns the axial cell that is underneath the current mouse position.
    /// </summary>
    private Vector2Int GetCellUnderMouse()
    {
        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);

        Plane boardPlane = new Plane(Vector3.up, 0f);

        if (!boardPlane.Raycast(ray, out float distance))
            return default;

        Vector3 hitWorldPos = ray.GetPoint(distance);

        return HexBoard.LocalToCell(hitWorldPos);
    }

    private void ApplyPreviewMaterial(GameObject tile, Material previewMaterial)
    {
        Renderer renderer = tile.GetComponent<Renderer>();
        if (renderer != null)
        {
            renderer.material = previewMaterial;
        }
    }
}
