using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Projects.Core.EventBus;
namespace Projects.Core.GameBus
{
    public class EventBusUI : MonoBehaviour
    {
        [SerializeField] private TMP_Text _statusText;
        [SerializeField] private Slider _hpSlider;
        private void OnEnable()
        {
            GenericEventBus<PlayerDamgeEvent>.Subscribe(OnPlayerDamaged);
            GenericEventBus<FishCaughtEvent>.Subscribe(OnFishCaught);
        }

        private void OnDisable()
        {
            GenericEventBus<PlayerDamgeEvent>.Unsubscribe(OnPlayerDamaged);
            GenericEventBus<FishCaughtEvent>.Unsubscribe(OnFishCaught);
        }

        private void OnPlayerDamaged(PlayerDamgeEvent e)
        {
            if (_hpSlider != null)
                _hpSlider.value = e.healthPoint > 0f ? e.currentHealth / e.healthPoint : 0f;

            if (_statusText != null)
                _statusText.SetText("HP: {0:0}/{1:0} (-{2:0})", e.currentHealth, e.healthPoint, e.damage);
        }

        private void OnFishCaught(FishCaughtEvent e)
        {
            if (_statusText != null)
                _statusText.text = $"Caught: {e.fishName} (+{e.score})";
        }
    }
}