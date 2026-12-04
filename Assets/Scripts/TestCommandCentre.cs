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

    // Track rotation state - stores the current turn count (0-5) for 60° increments
    private int _currentRotation = 0;

    private void Awake()
    {
        _hexBoard = FindAnyObjectByType<HexBoard>();
    }

    void Update()
    {
        // Key '1' - select/cancel tile to start aiming where to place it
        if (_isInPlacingMode == false && Input.GetKeyDown(KeyCode.Alpha1))
        {
            if (_isInPlacingMode == false)
            {
                Debug.Log("start aiming");
                _isInPlacingMode = true;
                _tileToPlace = _tiles[0];

                // Keep track of rotation starting from 0
                _currentRotation = 0;

                Vector3 position = HexBoard.CellToLocal(GetCellUnderMouse());
                _previewTile = Instantiate(_tileToPlace.gameObject, position, Quaternion.identity);
                ApplyPreviewMaterial(_previewTile, previewMaterial);
            }
            else
            {
                Debug.Log("stop aiming");
                _isInPlacingMode = false;
                _tileToPlace = null;

                // Destroy preview if still exists
                if (_previewTile != null)
                {
                    Destroy(_previewTile);
                    _previewTile = null;
                    _currentRotation = 0;
                }
            }
        }

        // Rotate on right-click while in placing mode (button 1 = right click)
        if (_previewTile != null && _isInPlacingMode)
        {
            if (Input.GetMouseButtonDown(1))
            {
                _currentRotation = (_currentRotation + 1) % 6;

                Vector3 position = HexBoard.CellToLocal(GetCellUnderMouse());
                _previewTile.transform.position = position;
                _previewTile.transform.rotation = Quaternion.Euler(0, _currentRotation * 60f, 0);
            }
        }

        // Left-click placement (button 0) - place the tile with the rotation you chose
        if (_tileToPlace != null)
        {
            if (Input.GetMouseButtonDown(0))
            {
                Vector2Int cell = GetCellUnderMouse();
                _hexBoard.PlaceTile(_tileToPlace.gameObject, cell, _currentRotation);
                Destroy(_previewTile);

                // Reset state after placement
                _previewTile = null;
                _tileToPlace = null;
                _isInPlacingMode = false;
                _currentRotation = 0;
            }
        }

        // Keep preview at mouse position while hovering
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