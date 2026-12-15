using UnityEngine;
using UnityEngine.Events;

public class NPCInteraction : MonoBehaviour, Interactable
{
    [Header("Settings")]
    [SerializeField] private string NPCName = "NPC";
    [SerializeField] private DialogueLine[] dialogo, secondDialogue;
    [SerializeField] private Sprite NPCDialoguePicture;
    [SerializeField] private bool imGasStationWorker;
    [SerializeField] private bool dancing = true;


    [Header("Refs")]
    [SerializeField] private GameObject WarningSymbol;
    [SerializeField] private AudioSource Sound;
    [SerializeField] private UnityEvent startEventsWhenAlreadyInteracted;
    [SerializeField] private Animator animator;

    private DialogueManager manager;

    private bool introductionDone = false;

    private void Start()
    {
        manager = DialogueManager.Instance;

        if (imGasStationWorker)
        {
            introductionDone =
            PlayerPrefs.GetInt("GasStationIntroductionDone", 0) == 1;
        }

        if (introductionDone)
        {
            startEventsWhenAlreadyInteracted?.Invoke();
        }

        if (WarningSymbol != null)
            WarningSymbol.SetActive(!introductionDone);

        if (animator && dancing)
            animator.SetBool("dancing", true);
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
        if (imGasStationWorker) PlayerPrefs.SetInt("GasStationIntroductionDone", 1);
        if (WarningSymbol != null) WarningSymbol.SetActive(false);

        bool doSecondDialogue = introductionDone && secondDialogue.Length > 0;
        manager.StartDialogue(NPCName, doSecondDialogue ? secondDialogue : dialogo, NPCDialoguePicture);
        introductionDone = true;
    }
}