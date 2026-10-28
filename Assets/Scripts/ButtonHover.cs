using UnityEngine;
using UnityEngine.EventSystems;

// adapted from: https://dev.to/adrielwerlich/creating-a-simple-hover-effect-using-c-script-p76

public class ButtonHover : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    //increasing image x and y by 1.1
    [SerializeField] private Vector3 hoverScale = new Vector3(1.1f, 1.1f, 1f);
    [SerializeField] private float speed = 12f;

    private Vector3 originalScale;
    private Vector3 targetScale;

    private void Awake()
    {
        // the original scale is the scale of the button
        originalScale = transform.localScale;
        //target scale is the original scale
        targetScale = originalScale;
    }

    private void Update()
    {
        // Smoothly interpolate to the target scale
        transform.localScale = Vector3.Lerp(transform.localScale, targetScale, Time.unscaledDeltaTime * speed);
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        //when the pointer hovers over the button, the button scale will be scaled by the hover scale
        targetScale = Vector3.Scale(originalScale, hoverScale);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        //when the pointer is gone, it returns to its original scale
        targetScale = originalScale;
    }
}