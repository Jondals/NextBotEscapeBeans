using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

public class ColorPaletteGenerator : MonoBehaviour
{
    [Header("Botón Prefab y Panel")]
    public Button colorButtonPrefab;
    public RectTransform buttonPanel;

    [Header("Botones y Grid")]
    public int numberOfButtons = 50;
    public int columns = 10;
    public Vector2 spacing = new Vector2(5, 5);
    public Vector2 buttonSize = new Vector2(50, 50);

    [Header("Jugador")]
    public Renderer[] playerRenderers;

    private void Start()
    {
        if (buttonPanel == null || colorButtonPrefab == null || playerRenderers.Length == 0) return;

        GridLayoutGroup grid = buttonPanel.GetComponent<GridLayoutGroup>();
        if (grid == null)
            grid = buttonPanel.gameObject.AddComponent<GridLayoutGroup>();

        grid.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
        grid.constraintCount = columns;
        grid.spacing = spacing;
        grid.childAlignment = TextAnchor.MiddleCenter;
        grid.startAxis = GridLayoutGroup.Axis.Horizontal;
        grid.cellSize = buttonSize;

        List<Color> colorPalette = GenerateUniqueColors(numberOfButtons);

        foreach (Color c in colorPalette)
        {
            Button b = Instantiate(colorButtonPrefab, buttonPanel);
            b.transform.localScale = Vector3.one;

            Image img = b.GetComponent<Image>();
            if (img != null)
                img.color = c;

            b.onClick.AddListener(() => SetPlayerColor(c));
        }

        if (GameSettings.Instance != null)
            SetPlayerColor(GameSettings.Instance.PlayerColor);
    }

    private List<Color> GenerateUniqueColors(int count)
    {
        List<Color> colors = new List<Color>();
        float hueStep = 1f / count;

        for (int i = 0; i < count; i++)
        {
            float hue = i * hueStep;
            float saturation = Random.Range(0.7f, 1f);
            float value = Random.Range(0.7f, 1f);
            colors.Add(Color.HSVToRGB(hue, saturation, value));
        }

        return colors;
    }

    private void SetPlayerColor(Color c)
    {
        foreach (Renderer r in playerRenderers)
        {
            if (r != null)
            {
                // Material independiente para cada instancia
                if (!r.material.name.EndsWith("(Instance)"))
                    r.material = new Material(r.material);

                r.material.color = c;
            }
        }

        if (GameSettings.Instance != null)
            GameSettings.Instance.SetPlayerColor(c);
    }
}
