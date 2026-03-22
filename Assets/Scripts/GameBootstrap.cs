using UnityEngine;

public class GameBootstrap : MonoBehaviour
{
    public GameObject H1mobileControlsRoot; // MobileControls root object for Helicopter 1
    public GameObject H2mobileControlsRoot; // MobileControls root object for Helicopter 2
    public HelicopterController player1; // Reference to Player 1 helicopter controller
    public HelicopterController player2; // Reference to Player 2 helicopter controller

    void Start()
    {
        // Read the selected control scheme from saved menu settings
        bool mobile = MainMenuUI.IsMobileControls();

        // Enable/disable mobile control UI roots based on the selected control scheme
        if (H1mobileControlsRoot) H1mobileControlsRoot.SetActive(mobile);
        if (H2mobileControlsRoot) H2mobileControlsRoot.SetActive(mobile);

        // Player 1 controller input source
        if (player1) player1.useExternalInput = mobile;

        // Player 2 controller input source
        if (player2) player2.useExternalInput = mobile;
    }
}