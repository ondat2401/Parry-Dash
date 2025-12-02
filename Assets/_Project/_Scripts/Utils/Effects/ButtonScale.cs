/* Auto-refactored file
 * Project namespace: OTD.Utils.Effects
 * Note: This file was automatically moved into the OTD utils structure and wrapped with namespace.
 * Please review manually for complex constructs (partial classes, multiple namespaces, conditional compilation).
 */

using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using DG.Tweening;


namespace OTD.Utils.Effects
{
[RequireComponent(typeof(RectTransform))]
public class ButtonScale : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerExitHandler
{
    private Tween tween;
    private RectTransform _rectTransform;
    [SerializeField] float scaleTime = 0.2f;
    [SerializeField] Vector2 scaleSize = new Vector2(0.9f, 0.9f);
    [SerializeField] Ease scaleEase = Ease.InOutQuad;
    void Awake()
    {
        _rectTransform = GetComponent<RectTransform>();
    }
    public void OnPointerDown(PointerEventData eventData)
    {
        tween?.Kill();
        tween = _rectTransform.DOScale(scaleSize, scaleTime).SetEase(scaleEase);
    }
    public void OnPointerUp(PointerEventData eventData)
    {
        tween?.Kill();
        tween = _rectTransform.DOScale(Vector2.one, scaleTime).SetEase(scaleEase);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        tween?.Kill();
        tween = _rectTransform.DOScale(Vector2.one, scaleTime).SetEase(scaleEase);
    }
}
}
