using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.UI;

public class SaveButton : MonoBehaviour
{
    [SerializeField] private Button _button;

    private SaveSystem _saveSystem;

    private void Construct(SaveSystem saveSystem)
    {
        _saveSystem = saveSystem;
    }

    private void Start()
    {
        _button.onClick.AddListener(Save);
    }

    private void Save()
    {
        SaveAsync().Forget();
    }

    private async UniTask SaveAsync()
    {
        await _saveSystem.SaveAsync(_saveSystem.CurrentSlotId);
    }
}