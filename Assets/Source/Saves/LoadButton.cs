using Cysharp.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class LoadButton : MonoBehaviour
{
    [SerializeField] private Button _button;
    [SerializeField] private TextMeshProUGUI _currentPointer;

    [field: SerializeField] public string SaveId { get; private set; }

    private SaveSystem _saveSystem;

    private void Construct(SaveSystem saveSystem)
    {
        _saveSystem = saveSystem;

        if (saveSystem.CurrentSlotId == SaveId)
            _currentPointer.transform.SetParent(transform, false);
    }

    private void Start()
    {
        _button.onClick.AddListener(LoadSave);
    }

    private void LoadSave()
    {
        LoadSaveAsync().Forget();
    }

    public async UniTask LoadSaveAsync()
    {
        await _saveSystem.SetCurrentSlotId(SaveId);

        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}
