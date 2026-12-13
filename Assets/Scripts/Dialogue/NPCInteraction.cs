using UnityEngine;

public class NPCInteraction : MonoBehaviour, Interactable
{

    [Header("Datos del NPC")]
    [SerializeField] private string NPCName = "NPC";
    [SerializeField] private DialogueLine[] dialogo, secondDialogue;
    [SerializeField] private Sprite NPCDialoguePicture; 

    [Header("Refs")]
    [SerializeField] private GameObject WarningSymbol;
    [SerializeField] private GameObject ExitDoor;
    [SerializeField] public AudioSource Sound;

    private DialogueManager manager;

    private bool introductionDone = false;
    private bool imGasStationWorker;

    private void Start()
    {
        manager = DialogueManager.Instance;

        if (imGasStationWorker)
        {
            introductionDone =
            PlayerPrefs.GetInt("GasStationIntroductionDone", 0) == 1;
        }

        if (WarningSymbol != null) WarningSymbol.SetActive(!introductionDone);
        if (ExitDoor != null) ExitDoor.SetActive(introductionDone);
    }
    public void Interact()
    {
        if (manager == null)
        {
            Debug.LogWarning("Dialogue Manager Not Found!");
            return;
        }

        if (manager.IsOnDialogue() || !manager.CooldownGone)
            return;

        if (Sound != null)
            Sound.Play();
        if (imGasStationWorker) PlayerPrefs.SetInt("IntroductionDone", 1);
        if (WarningSymbol != null) WarningSymbol.SetActive(false);
        if (ExitDoor != null) ExitDoor.SetActive(true);

        bool doSecondDialogue = introductionDone && secondDialogue.Length > 0;
        manager.StartDialogue(NPCName, doSecondDialogue ? secondDialogue : dialogo, NPCDialoguePicture);
        introductionDone = true;
    }
}