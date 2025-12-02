using UnityEngine;

// Direction for parry
public enum ParryDir { Left, Right, Up, DiagLeft, DiagRight }

public class PlayerParry : MonoBehaviour
{
    public int perfectParryFrames = 2;

    private int parryFrameCounter = -1;
    private bool isHolding = false;
    private ParryDir currentParryDir;

    [Header("Shields")]
    public GameObject shieldLeft;
    public GameObject shieldRight;
    public GameObject shieldUp;
    public GameObject shieldDiagLeft;
    public GameObject shieldDiagRight;

    void Update()
    {
        HandleInput();
        UpdatePerfectFrames();
    }

    void HandleInput()
    {
        // Press
        if (Input.GetKeyDown(KeyCode.J)) StartHold(ParryDir.Left);
        if (Input.GetKeyDown(KeyCode.L)) StartHold(ParryDir.Right);
        if (Input.GetKeyDown(KeyCode.I)) StartHold(ParryDir.Up);
        if (Input.GetKeyDown(KeyCode.U)) StartHold(ParryDir.DiagLeft);
        if (Input.GetKeyDown(KeyCode.O)) StartHold(ParryDir.DiagRight);

        // Release
        if (Input.GetKeyUp(KeyCode.J)) EndHold();
        if (Input.GetKeyUp(KeyCode.L)) EndHold();
        if (Input.GetKeyUp(KeyCode.I)) EndHold();
        if (Input.GetKeyUp(KeyCode.U)) EndHold();
        if (Input.GetKeyUp(KeyCode.O)) EndHold();
    }

    // When key pressed
    void StartHold(ParryDir dir)
    {
        DisableAllShields();
        isHolding = true;
        currentParryDir = dir;
        parryFrameCounter = 0; // perfect window starts here

        ActivateShield(dir);
    }

    // When key released
    void EndHold()
    {
        isHolding = false;
        parryFrameCounter = -1;
        DisableAllShields();
    }

    void UpdatePerfectFrames()
    {
        if (!isHolding) return;
        parryFrameCounter++;
    }

    public bool TryParry(ParryDir bulletDir)
    {
        if (!isHolding) return false;
        if (bulletDir != currentParryDir) return false;

        bool perfect = parryFrameCounter <= perfectParryFrames;

        Debug.Log(perfect ? "PERFECT PARRY!" : "PARRY BLOCK");

        // Không tắt shield vì người chơi còn đang giữ nút
        return true;
    }

    void ActivateShield(ParryDir dir)
    {
        switch (dir)
        {
            case ParryDir.Left: shieldLeft.SetActive(true); break;
            case ParryDir.Right: shieldRight.SetActive(true); break;
            case ParryDir.Up: shieldUp.SetActive(true); break;
            case ParryDir.DiagLeft: shieldDiagLeft.SetActive(true); break;
            case ParryDir.DiagRight: shieldDiagRight.SetActive(true); break;
        }
    }

    void DisableAllShields()
    {
        shieldLeft.SetActive(false);
        shieldRight.SetActive(false);
        shieldUp.SetActive(false);
        shieldDiagLeft.SetActive(false);
        shieldDiagRight.SetActive(false);
    }
}
