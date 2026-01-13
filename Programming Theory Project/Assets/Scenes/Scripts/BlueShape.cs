using UnityEngine;

public class BlueShape : ShapeBase
{
    private void Start()
    {
        Initialize("Blue Capsule", Color.blue);
    }

    protected override void DisplayText(string message)
    {
        MessageUI.Instance.Show($"💧 {message} Feeling blue.");
        Debug.Log(message);
    }
}
