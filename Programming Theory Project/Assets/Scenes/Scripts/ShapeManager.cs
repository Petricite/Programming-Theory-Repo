using UnityEngine;

public class ShapeManager : MonoBehaviour
{
    public void ResetAllShapes()
    {
        var shapes = FindObjectsOfType<ShapeBase>();

        foreach (var shape in shapes)
            shape.ResetClicks();

        // Optional feedback
        if (MessageUI.Instance != null)
            MessageUI.Instance.Show("Reset!");
    }
}
