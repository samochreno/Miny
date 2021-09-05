using UnityEngine;

public class PolickoSpawnAnimation : MonoBehaviour
{
    private float maxScale;
    private float baseTimer = 0.5f;
    private float overflowTimer;
    private float overflowScale;
    private RectTransform rectTransform;
    private bool scaleIn = true;
    private bool doScale = false;
    private float currentTimer;
    private float currentOverflowTimer;

    private void Start()
    {
        rectTransform = GetComponent<RectTransform>();
        overflowTimer = baseTimer * 0.25f;
    }

    private void Update()
    {
        if(doScale == false) return;

        if(scaleIn == true)
        {
            if(currentTimer < baseTimer)
            {
                var scale = Mathf.Lerp(0, overflowScale, currentTimer / baseTimer);
                rectTransform.sizeDelta = new Vector2(scale, scale);

                currentTimer += Time.deltaTime;
            }
            else if(currentTimer > baseTimer && currentOverflowTimer < overflowTimer)
            {
                var scale = Mathf.Lerp(overflowScale, maxScale, currentOverflowTimer / overflowTimer);
                rectTransform.sizeDelta = new Vector2(scale, scale);

                currentOverflowTimer += Time.deltaTime;
            }
            else
            {
                doScale = false;
            }
        }
        else if(scaleIn == false)
        {
            if(currentTimer < baseTimer)
            {
                var scale = Mathf.Lerp(maxScale, 0, currentTimer / baseTimer);
                rectTransform.sizeDelta = new Vector2(scale, scale);

                currentTimer += Time.deltaTime;
            }
            else
            {
                doScale = false;
            }
        }
    }

    public void StartScale(bool inputScaleIn)
    {
        scaleIn = inputScaleIn;
        doScale = true;
        maxScale = GameManager.grid.cellSize.x;
        currentTimer = 0f;
        overflowScale = maxScale * 1.05f;
        currentOverflowTimer = 0;
        currentTimer = 0f;
    }


    private float GetProgress(float inputTimer, float inputBaseTimer)
    {
        return inputTimer * 100 / inputBaseTimer;
    }
}