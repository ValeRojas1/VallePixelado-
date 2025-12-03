using UnityEngine;
using UnityEngine.Tilemaps;

public class GridBuildingSystem : MonoBehaviour
{
    [Header("Referencias de Tilemaps")]
    public Tilemap terrainMap;
    public Tilemap highlightMap;
    public TileBase highlightTile;
    
    [Header("Objetos Colocables")]
    public GameObject[] buildableObjects; // Hábitats, alimento, agua
    
    private Vector3Int currentGridPosition;
    private Vector3Int previousGridPosition;
    private GameObject previewObject;
    private int selectedObjectIndex = -1;
    
    void Update()
    {
        // Obtener posición del mouse en el grid
        Vector3 mouseWorldPos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        currentGridPosition = terrainMap.WorldToCell(mouseWorldPos);
        
        // Resaltar celda actual
        if (currentGridPosition != previousGridPosition)
        {
            highlightMap.SetTile(previousGridPosition, null);
            highlightMap.SetTile(currentGridPosition, highlightTile);
            previousGridPosition = currentGridPosition;
        }
        
        // Colocar objeto al hacer clic
        if (Input.GetMouseButtonDown(0) && selectedObjectIndex >= 0)
        {
            PlaceObject();
        }
    }
    
    void PlaceObject()
    {
        // Verificar si hay terreno en esa posición
        if (!terrainMap.HasTile(currentGridPosition))
            return;
            
        // Verificar si ya hay algo colocado ahí
        Vector3 worldPosition = terrainMap.GetCellCenterWorld(currentGridPosition);
        Collider2D existingObject = Physics2D.OverlapPoint(worldPosition);
        
        if (existingObject != null)
            return;
        
        // Instanciar el objeto seleccionado
        GameObject newObject = Instantiate(
            buildableObjects[selectedObjectIndex],
            worldPosition,
            Quaternion.identity
        );
    }
    
    public void SelectObject(int index)
    {
        selectedObjectIndex = index;
    }
}
