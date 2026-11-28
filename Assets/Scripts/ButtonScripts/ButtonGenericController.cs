using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using TMPro;
using UnityEngine.EventSystems;

public class ButtonGenericController : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerDownHandler, IPointerUpHandler
{
    [Header("Função do botão")]
    [SerializeField] private UnityEvent buttonEvent;
    private Button button;


    [Header("Cor do texto")]
    [SerializeField] private TMP_Text text;
    [SerializeField] private Color normalColor = Color.white;
    [SerializeField] private Color activeColor = Color.black;

    private bool isHovering;
    private bool isPressed;

    private void Awake()
    {
        button = GetComponent<Button>();
        if (text == null) text = GetComponentInChildren<TMP_Text>();
    }

    private void Start()
    {
        UpdateColor();
    }

    private void OnEnable()
    {
        if (buttonEvent == null) return;

        button.onClick.AddListener(RunEvent); 
    }

    private void OnDisable()
    {
        if (buttonEvent == null) return;

        button.onClick.RemoveListener(RunEvent);
    }

    private void RunEvent()
    {
        buttonEvent?.Invoke();
    }

    public void OnPointerEnter(PointerEventData e) { isHovering = true; UpdateColor(); }
    public void OnPointerExit(PointerEventData e) { isHovering = false; UpdateColor(); }
    public void OnPointerDown(PointerEventData e) { isPressed = true; UpdateColor(); }
    public void OnPointerUp(PointerEventData e) { isPressed = false; UpdateColor(); }

    private void UpdateColor()
    {
        if (text != null) text.color = (isHovering || isPressed) ? activeColor : normalColor;
    }

}
