using TMPro;
using UnityEngine;

public class MessageUI : MonoBehaviour
{
    public static MessageUI Instance { get; private set; }
    [SerializeField] private TextMeshProUGUI messageText;

    private void Awake()
    {
        Instance = this;
    }

    public void Show(string message)
    {
        if (messageText != null)
            messageText.text = message;
    }
}
