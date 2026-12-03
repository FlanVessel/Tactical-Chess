using UnityEngine;
using TMPro;

public class UnitHealth : MonoBehaviour
{
    [SerializeField] private TMP_Text healthText;

    private PerUnit _unit;
    private int _lastHealth = -1;

    private void Awake()
    {
        _unit = GetComponent<PerUnit>();
    }

    private void LateUpdate()
    {
        _lastHealth = _unit.CurrentHealth;
        healthText.text = $"{_lastHealth}/{_unit.Health}";
    }
}
