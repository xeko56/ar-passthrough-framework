using UnityEngine;
using TMPro;

public class SnowballTarget : MonoBehaviour
{
    public int health = 4;
    public TextMeshPro hpText;
    public GameObject winTextObject;

    private Renderer _renderer;
    private Color _originalColor;

    void Start()
    {
        _renderer = GetComponent<Renderer>();
        _originalColor = _renderer.material.color;
        UpdateUI();
    }

    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Snowball"))
        {
            Destroy(collision.gameObject);
            health--;
            FlashHit();
            UpdateUI();
            if (health <= 0) TriggerWin();
        }
    }

    void UpdateUI()
    {
        if (hpText != null)
            hpText.text = $"HP: {health}";
        hpText.color = health <= 1 ? Color.red : Color.cyan;
    }

    void FlashHit()
    {
        _renderer.material.color = Color.yellow;
        Invoke(nameof(ResetColor), 0.15f);
    }

    void ResetColor()
    {
        if (health > 0) _renderer.material.color = _originalColor;
    }

    void TriggerWin()
    {
        _renderer.material.color = Color.gray;
        hpText.text = "DEFEATED";
        if (winTextObject != null) winTextObject.SetActive(true);
    }
}