using UnityEngine;
using TMPro;

public class InteractionPromptUI : MonoBehaviour
{
    [Header("References")]
    public GameObject panel;
    public TMP_Text promptText;

    private void Start()
    {
        Hide();
    }

    public void Show(string text)
    {
        if (string.IsNullOrEmpty(text))
        {
            Hide();
            return;
        }

        if (panel != null) panel.SetActive(true);
        if (promptText != null) promptText.text = text;
    }

    public void Hide()
    {
        if (panel != null) panel.SetActive(false);
    }
}
