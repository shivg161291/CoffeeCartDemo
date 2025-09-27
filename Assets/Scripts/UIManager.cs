using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance;

    public GameObject interactPanel;  
    public Button interactButton;
    public TextMeshProUGUI processingBeans;
    private System.Action interactAction;

    void Awake()
    {
        Instance = this;
        interactPanel.SetActive(false);
        interactButton.onClick.AddListener(() =>
        {
            interactAction?.Invoke();
            HideInteract();
        });
    }

    public void ShowInteract(System.Action action, string msg)
    {
        interactPanel.GetComponentInChildren<TextMeshProUGUI>().text = msg;
        interactAction = action;
        interactPanel.SetActive(true);
    }

    public void HideInteract()
    {
        interactAction = null;
        interactPanel.SetActive(false);
    }

    public void ShowProcessingBeansPanel()
    {
        processingBeans.gameObject.SetActive(true);
    }
    public void HideProcessingBeansPanel()
    {
        processingBeans.gameObject.SetActive(false);
    }

}
