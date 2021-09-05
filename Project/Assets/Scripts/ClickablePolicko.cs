using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using System.Collections;
 
public enum ClickButton
{
    Left,
    Right,
    Middle
}

public class ClickablePolicko : MonoBehaviour, IPointerClickHandler 
{
    public Vector2Int pos;
    private Image image;
    private static readonly float hoverColor = 0.9f;
    private static readonly float clickColor = 0.8f;
    private static readonly float normalColor = 1.0f;
    private bool isAnimatingClick;
    public bool hoveringOverThis { private get; set; }
    
    private void Awake()
    {
        image = GetComponent<Image>();
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if(eventData.button == PointerEventData.InputButton.Left)
        {
            if(GameScript.GetAnimateClick(ClickButton.Left, pos) == true)
            {
                StartCoroutine(AnimateClick());
                GameManager.audio.Play("click1");
            }

            GameScript.Click(ClickButton.Left, pos);
        }
        else if(eventData.button == PointerEventData.InputButton.Right)
        {
            if(GameScript.GetAnimateClick(ClickButton.Right, pos) == true)
            {
                StartCoroutine(AnimateClick());
                GameManager.audio.Play("click1");
            }

            GameScript.Click(ClickButton.Right, pos);
        }
        else if(eventData.button == PointerEventData.InputButton.Middle)
        {
            if(GameScript.GetAnimateClick(ClickButton.Middle, pos) == true)
            {
                StartCoroutine(AnimateClick());
                GameManager.audio.Play("click1");
            }
            
            GameScript.Click(ClickButton.Middle, pos);
        }
    }

    public void Update()
    {
        if(isAnimatingClick == true) return;

        if(hoveringOverThis == true)
        {
            if(GameScript.GetAnimateClick(ClickButton.Right, pos) == true) 
            {
                image.color = new Color(hoverColor, hoverColor, hoverColor, 1f);
            }
        }
        else if(hoveringOverThis == false)
        {
            image.color = new Color(normalColor, normalColor, normalColor, 1f);
        }
    }

    public IEnumerator AnimateClick()
    {
        var baseTimer = 0.15f;
        var currentTimer = 0f;

        isAnimatingClick = true;

        while(currentTimer < baseTimer)
        {
            var lerpedColor = Mathf.Lerp(clickColor, normalColor, currentTimer / baseTimer);
            image.color = new Color(lerpedColor, lerpedColor, lerpedColor, 1f);

            currentTimer += Time.deltaTime;

            if(lerpedColor >= hoverColor && hoveringOverThis == true)
            {
                currentTimer = baseTimer;
            }

            yield return null;
        }
    
        isAnimatingClick = false;
    }
}