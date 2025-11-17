using TMPro;
using UnityEngine;

public class MessageManager : MonoBehaviour
{
    public static MessageManager Instance;
    [SerializeField] private TextMeshProUGUI messageText;
    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
    }
    void Start()
    {
        ShowMessage("¡Bienvenido a la granja!");
    }
    public void ShowMessage(string message)
    {
        messageText.text = message;
        CancelInvoke("ClearMessage");
        Invoke("ClearMessage", 2f); // Clear message after 2 seconds
    }
    private void ClearMessage()
    {
        messageText.text = "";
    }
}
