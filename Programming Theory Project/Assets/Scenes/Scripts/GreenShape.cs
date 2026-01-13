using UnityEngine;

public class GreenShape : ShapeBase
{
    private void Start()
    {
        Initialize("Green Sphere", Color.green);
    }

    protected override void DisplayText(string message)
    {
        MessageUI.Instance.Show($"🌿 {message} Green means go!");
        Debug.Log(message);
    }
}
