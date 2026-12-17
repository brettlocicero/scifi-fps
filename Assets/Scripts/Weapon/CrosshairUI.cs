using UnityEngine;

public class CrosshairUI : MonoBehaviour
{
    [SerializeField] RectTransform top;
    [SerializeField] RectTransform bottom;
    [SerializeField] RectTransform left;
    [SerializeField] RectTransform right;
    [SerializeField] float baseGap = 10f;
    [SerializeField] float kickAmount = 15f;
    [SerializeField] float maxSpread = 60f;
    [SerializeField] float returnSpeed = 10f;

    float spread;

    public void Kick(float recoil)
    {
        spread = Mathf.Min(spread + kickAmount * recoil, maxSpread);
    }

    void Update()
    {
        spread = Mathf.Lerp(spread, 0f, returnSpeed * Time.deltaTime);

        float gap = baseGap + spread;

        top.anchoredPosition = new Vector2(0f, gap);
        bottom.anchoredPosition = new Vector2(0f, -gap);
        left.anchoredPosition = new Vector2(-gap, 0f);
        right.anchoredPosition = new Vector2(gap, 0f);
    }
}