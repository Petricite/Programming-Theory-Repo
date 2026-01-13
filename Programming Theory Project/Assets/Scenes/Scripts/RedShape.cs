using UnityEngine;

public class RedShape : ShapeBase
{
    private void Start()
    {
        Initialize("Red Cube", Color.red);
    }

    protected override void DisplayText(string message)
    {
        MessageUI.Instance.Show($"🔥 {message} I am the RED one!");
        Debug.Log(message);
    }
}
