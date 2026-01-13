using UnityEngine;

public abstract class ShapeBase : MonoBehaviour
{
    // Encapsulation: properties (getters/setters)
    public string ShapeName { get; private set; }
    public Color ShapeColor { get; private set; }
    public int TimesClicked { get; private set; }

    // Abstraction: one init method to avoid repeating setup in each child
    protected void Initialize(string shapeName, Color shapeColor)
    {
        ShapeName = shapeName;
        ShapeColor = shapeColor;
        ApplyColor(shapeColor);
    }

    // Abstraction: shared behavior
    private void ApplyColor(Color color)
    {
        var renderer = GetComponent<Renderer>();
        if (renderer != null)
        {
            renderer.material.color = color;
        }
    }

    public void Clicked()
    {
        TimesClicked++;
        HandleClick();
    }

    // Polymorphism: children can override behavior
    protected virtual void HandleClick()
    {
        DisplayText($"{ShapeName} clicked {TimesClicked} times.");
    }

    // Polymorphism: children override this to print different text
    protected abstract void DisplayText(string message);

    public void ResetClicks()
    {
        TimesClicked = 0;
        HandleClick();
    }

}
