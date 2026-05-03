using UnityEngine;

// rangeCircle, aoeCursor 오브젝트에 부착
// 코드로 픽셀아트 원을 생성해서 SpriteRenderer에 적용
[RequireComponent(typeof(SpriteRenderer))]
public class PixelCircleIndicator : MonoBehaviour
{
    [Header("Style")]
    public int textureSize = 64;
    public int lineThickness = 2;
    public Color circleColor = new Color(1f, 1f, 1f, 1f);  // RGB만 사용
    [Range(0f, 1f)] public float alphaMin = 0f;    // 중심 알파
    [Range(0f, 1f)] public float alphaMax = 0.8f;  // 테두리 알파

    private SpriteRenderer sr;

    private void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
        sr.sprite = BuildCircleSprite();
    }

    private Sprite BuildCircleSprite()
    {
        Texture2D tex = new Texture2D(textureSize, textureSize, TextureFormat.RGBA32, false);
        tex.filterMode = FilterMode.Point;
        tex.wrapMode = TextureWrapMode.Clamp;

        Color[] pixels = new Color[textureSize * textureSize];
        float cx = textureSize / 2f;
        float cy = textureSize / 2f;
        float radius = cx - lineThickness - 1;

        for (int y = 0; y < textureSize; y++)
        {
            for (int x = 0; x < textureSize; x++)
            {
                float dist = Mathf.Sqrt((x - cx) * (x - cx) + (y - cy) * (y - cy));

                float t = dist / radius; // 0(중심) ~ 1(테두리)
                float alpha = Mathf.Lerp(alphaMin, alphaMax, t);
                pixels[y * textureSize + x] = dist <= radius + lineThickness
                    ? new Color(circleColor.r, circleColor.g, circleColor.b, alpha)
                    : Color.clear;
            }
        }

        tex.SetPixels(pixels);
        tex.Apply();

        // PPU = textureSize → 스프라이트 기본 크기가 정확히 1x1 유닛
        // PlayerInputHandler에서 scale = radius * 2 로 설정하면 딱 맞음
        return Sprite.Create(tex, new Rect(0, 0, textureSize, textureSize), new Vector2(0.5f, 0.5f), textureSize);
    }
}
