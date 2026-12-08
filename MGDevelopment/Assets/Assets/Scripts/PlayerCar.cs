using UnityEngine;
using TMPro;

public class PlayerCar : MonoBehaviour
{
    [Header("Movement Settings")]
    public float moveSpeed = 15f;
    public float xBoundary = 2.2f;

    [Header("Controls")]
    public bool useTouchControls = true;

    [Header("UI Dependencies")]
    public UIManager uiManager;

    [Header("UI Control Toggle")]
    public TextMeshProUGUI controlModeButtonText;

    private float horizontalInput = 0f;
    public AudioManager audioManager;

    void Start() {
        useTouchControls = PlayerPrefs.GetInt("ApexWeaver_ControlMode", 0) == 1;
        UpdateControlText();
    }

    void Update()
    {
        if (!UIManager.isGameActive) return;

        float horizontalInput = Input.acceleration.x;

    #if UNITY_EDITOR
        if (Input.GetAxis("Horizontal") != 0)
        {
            horizontalInput = Input.GetAxis("Horizontal");
        }
    #endif

        /*
        float xOffset = horizontalInput * moveSpeed * Time.deltaTime;
        float newXPosition = Mathf.Clamp(transform.position.x + xOffset, -xBoundary, xBoundary);
        transform.position = new Vector3(newXPosition, transform.position.y, transform.position.z);
        */

        HandleInput();
        MovePlayer();
    }

    void HandleInput() {
        horizontalInput = 0f;

        if (useTouchControls) {
            if (Input.touchCount > 0) {
                Touch touch = Input.GetTouch(0);

                if (touch.position.x < Screen.width / 2f) {
                    horizontalInput = -1f;
                } else {
                    horizontalInput = 1f;
                }
            }
            #if UNITY_EDITOR
                if (Input.GetKey(KeyCode.LeftArrow) || Input.GetKey(KeyCode.A)) horizontalInput = -1f;
                if (Input.GetKey(KeyCode.RightArrow) || Input.GetKey(KeyCode.D)) horizontalInput = 1f;
            #endif
        } else {
            horizontalInput = Input.acceleration.x * 2.5f;

            #if UNITY_EDITOR
            if (Mathf.Abs(horizontalInput) < 0.05f)
            {
                horizontalInput = Input.GetAxisRaw("Horizontal");
            }
            #endif
        }
    }

    void MovePlayer() {
        Vector3 newPos = transform.position + Vector3.right * horizontalInput * moveSpeed * Time.deltaTime;
        newPos.x = Mathf.Clamp(newPos.x, -xBoundary, xBoundary);
        transform.position = newPos;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Traffic"))
        {
            #if UNITY_ANDROID || UNITY_IOS
            Handheld.Vibrate();
            #endif

            UIManager ui = FindFirstObjectByType<UIManager>();
            if (ui != null)
            {
                ui.ShowGameOver();
            }

            Time.timeScale = 0f;
            audioManager.PlayCrash();
        }
    }

    public void ToggleControlMode() {
        useTouchControls = !useTouchControls;
        PlayerPrefs.SetInt("ApexWeaver_ControlMode", useTouchControls ? 1 : 0);
        PlayerPrefs.Save();

        UpdateControlText();

        if (uiManager != null && uiManager.audioManager != null) {
            uiManager.audioManager.PlayButtonClick();
        }
    }

    public void UpdateControlText() {
        controlModeButtonText.text = useTouchControls ? "Controls: Touch" : "Controls: Tilt";
    }
}