using UnityEngine;

public class Screensaver : MonoBehaviour
{

    [SerializeField] RectTransform thisTransform;
    [SerializeField] float speed = 300f;
    
    private Vector2 direction;
    private RectTransform parentRect;

    void Start()
    {
        parentRect = thisTransform.parent.parent as RectTransform;

        float angle = Random.Range(0f, 360f);
        direction = new Vector2(Mathf.Cos(angle * Mathf.Deg2Rad), Mathf.Sin(angle * Mathf.Deg2Rad));
    }

    void Update()
    {
        Vector3 pos = thisTransform.localPosition;
        pos += (Vector3)(direction * speed * Time.deltaTime);

        Rect bounds = parentRect.rect;

        Vector2 size = Vector2.Scale(thisTransform.rect.size, thisTransform.localScale);
        Vector2 pivot = thisTransform.pivot;

        float minX = bounds.xMin + size.x * pivot.x;
        float maxX = bounds.xMax - size.x * (1f - pivot.x);
        float minY = bounds.yMin + size.y * pivot.y;
        float maxY = bounds.yMax - size.y * (1f - pivot.y);

        if (pos.x < minX)      { pos.x = minX; direction.x =  Mathf.Abs(direction.x); }
        else if (pos.x > maxX) { pos.x = maxX; direction.x = -Mathf.Abs(direction.x); }

        if (pos.y < minY)      { pos.y = minY; direction.y =  Mathf.Abs(direction.y); }
        else if (pos.y > maxY) { pos.y = maxY; direction.y = -Mathf.Abs(direction.y); }

        thisTransform.localPosition = pos;
    }
}
