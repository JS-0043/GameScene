using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class SettingsController : MonoBehaviour, IPointerDownHandler, IDragHandler
{
    public Image volumeBarImage;
    public GameObject soundOnIcon;
    public GameObject soundOffIcon;
    private RectTransform _barRect;

    void Awake()
    {
        if (volumeBarImage != null)
            _barRect = volumeBarImage.rectTransform;
    }
    
    void Start()
    {
        float vol = AudioManager.Instance.GetBgmVolume();

        if (volumeBarImage != null)
        {
            volumeBarImage.fillAmount = vol;
        }
        UpdateIcons(vol);
    }

    void OnVolumeChanged(float value)
    {
        ApplyVolume(value);
    }

    public void OnPointerDown(PointerEventData e) => HandlePointer(e);
    public void OnDrag       (PointerEventData e) => HandlePointer(e);

    private void HandlePointer(PointerEventData e)
    {
        if (_barRect == null) return;

        Vector2 local;
        if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(
                _barRect, e.position, e.pressEventCamera, out local))
            return;

        float halfW = _barRect.rect.width * 0.5f;
        float pct   = Mathf.Clamp01(Mathf.InverseLerp(-halfW, halfW, local.x));

        ApplyVolume(pct);
    }

    private void ApplyVolume(float value)
    {
        // 1) set AudioManager
        AudioManager.Instance.SetBgmVolume(value);

        // 2) update visuals
        if (volumeBarImage != null)
            volumeBarImage.fillAmount = value;

        UpdateIcons(value);
    }

    void UpdateIcons(float volume)
    {
        bool isOn = volume > 0f;
        soundOnIcon .SetActive(isOn);
        soundOffIcon.SetActive(!isOn);
    }
}
