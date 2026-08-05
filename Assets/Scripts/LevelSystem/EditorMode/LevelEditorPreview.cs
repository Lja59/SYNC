using UnityEngine;
using UnityEngine.Tilemaps;
public class LevelEditorPreview : MonoBehaviour
{
    [SerializeField] private Tilemap tilemap;
    [SerializeField] private TileBase previewTile;

    public void SetupPreview(int width, int height)
    {
        ClearPreview();

        for (int x = 0; x < width; x++)
            for (int y = 0; y < height; y++)
                tilemap.SetTile(new Vector3Int(x, y), previewTile);
        tilemap.gameObject.SetActive(true);
    }

    public void ClearPreview()
    {
        tilemap.gameObject.SetActive(false);
        tilemap.ClearAllTiles();
    }
}