using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

[System.Serializable]
public class DialogueLine
{
    [TextArea(2, 5)]
    public string lineText;
    public Speaker talkingCharacters;
    public UnityEvent playedEvents;
}

public enum Speaker
{
    NPC,
    Jugador
}

public class DialogueManager : MonoBehaviour
{
    public static DialogueManager Instance;

    [Header("Dialogue Panel")]
    [SerializeField] private CanvasGroup DialoguePanel;
    [SerializeField] private TextMeshProUGUI TalkingCharacterNameText;
    [SerializeField] private TextMeshProUGUI DialogueText;
    [SerializeField] private string playerName = "Victoria (You)";

    [Header("Talking Character Pictures")]
    [SerializeField] private Image PictureNPCImage;
    [SerializeField] private Image PicturePlayerImage;

    [SerializeField] private RectTransform NPCPicture;
    [SerializeField] private RectTransform PlayerPicture;

    [Header("Character Pictures Animation")]
    [SerializeField] private float NormalScale = 1f;
    [SerializeField] private float ActiveScale = 1.25f;
    [SerializeField] private float PopDuration = 0.25f;

    [Header("Config")]
    [SerializeField] private float LetterAppearSpeed = 0.03f;
    [SerializeField] private float CooldownBetweenDialogueUses = 0.5f;

    private Queue<DialogueLine> pendingLines;

    private string currentNPCname;
    private string currentLine;

    private bool writing = false;
    private bool dialogueIsActive = false;

    private Coroutine animNPC;
    private Coroutine animPlayer;
    private Coroutine textCoroutine;

    private float timeWhenDialogueEnded = float.MinValue;
    public bool CooldownGone => Time.time - CooldownBetweenDialogueUses >= timeWhenDialogueEnded;

    private PlayerManager playerScript;
    private IceBlock iceScript;
    private IPlayer playerInterface;
    private InputSystem_Actions input;

    private bool dialogueStartedThisFrame = false;

    private void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);

        pendingLines = new Queue<DialogueLine>();
        DialoguePanel.alpha = 0;
    }

    private void Start()
    {
        input = InputManager.inputSystem;

        NPCPicture.localScale = Vector3.one * NormalScale;
        PlayerPicture.localScale = Vector3.one * NormalScale;

        if (!GameManager.Instance) return;

        playerInterface = GameManager.Instance.playerInterface;
        playerScript = GameManager.Instance.playerManagerScript;
        iceScript = GameManager.Instance.iceScript;
    }

    private void Update()
    {
        ContinueDialogue();

        dialogueStartedThisFrame = false;
    }

    private void ContinueDialogue()
    {
        if (!dialogueIsActive || !input.UI.Submit.WasPressedThisFrame()
            || dialogueStartedThisFrame)
            return;

        if (!writing)
        {
            ShowNextLine();
            return;
        }

        // If writing, we stop it and complete the full line
        if (textCoroutine != null)
            StopCoroutine(textCoroutine);

        DialogueText.text = currentLine;
        writing = false;
    }

    public void StartDialogue(string nombreNPC, DialogueLine[] lineas, Sprite spriteNPC, Sprite spriteJugador = null)
    {
        if (dialogueIsActive)
            return;

        dialogueIsActive = true;
        dialogueStartedThisFrame = true;
        currentNPCname = nombreNPC;
        DialoguePanel.alpha = 1;

        if (playerScript)
            playerScript.LockPlayer();
        if (iceScript)
            iceScript.LockIce();
        if (playerInterface != null)
        {
            playerInterface.SetVelocity(Vector3.zero);
            playerInterface.BrakeMovement();
        }
        input.Player.Disable();

        pendingLines.Clear();

        if (spriteNPC != null)
            PictureNPCImage.sprite = spriteNPC;

        if (spriteJugador != null)
            PicturePlayerImage.sprite = spriteJugador;

        foreach (DialogueLine linea in lineas)
            pendingLines.Enqueue(linea);

        ShowNextLine();
    }

    private void ShowNextLine()
    {
        if (pendingLines.Count == 0)
        {
            EndDialogue();
            return;
        }

        DialogueLine linea = pendingLines.Dequeue();
        currentLine = linea.lineText;

        if (linea.talkingCharacters == Speaker.NPC)
        {
            TalkingCharacterNameText.text = currentNPCname;
            AnimteNPC();
        }
        else
        {
            TalkingCharacterNameText.text = playerName;
            AnimatePlayer();
        }

        linea.playedEvents?.Invoke();

        // Detenemos únicamente la corrutina de escribir texto anterior
        if (textCoroutine != null)
            StopCoroutine(textCoroutine);

        textCoroutine = StartCoroutine(WriteTextTimer(linea.lineText));
    }

    private IEnumerator WriteTextTimer(string texto)
    {
        writing = true;
        DialogueText.text = "";

        foreach (char letra in texto)
        {
            DialogueText.text += letra;
            yield return new WaitForSeconds(LetterAppearSpeed);
        }

        writing = false;
    }

    private void AnimteNPC()
    {
        if (animNPC != null)
            StopCoroutine(animNPC);

        //PlayerPicture.localScale = Vector3.one * NormalScale;
        PlayerPicture.localScale = Vector3.zero;

        animNPC = StartCoroutine(Pop(NPCPicture));
    }

    private void AnimatePlayer()
    {
        if (animPlayer != null)
            StopCoroutine(animPlayer);

        //NPCPicture.localScale = Vector3.one * NormalScale;
        NPCPicture.localScale = Vector3.zero;

        animPlayer = StartCoroutine(Pop(PlayerPicture));
    }

    private IEnumerator Pop(RectTransform retrato)
    {
        Vector3 inicio = Vector3.one * NormalScale;
        Vector3 grande = Vector3.one * ActiveScale;

        retrato.localScale = inicio;

        float tiempo = 0f;

        // Make Bigger
        while (tiempo < PopDuration * 0.5f)
        {
            tiempo += Time.deltaTime;
            float t = Mathf.SmoothStep(0, 1, tiempo / (PopDuration * 0.5f));
            retrato.localScale = Vector3.Lerp(inicio, grande, t);
            yield return null;
        }

        retrato.localScale = grande;

        tiempo = 0f;

        // Make Small
        while (tiempo < PopDuration * 0.5f)
        {
            tiempo += Time.deltaTime;
            float t = Mathf.SmoothStep(0, 1, tiempo / (PopDuration * 0.5f));
            retrato.localScale = Vector3.Lerp(grande, inicio, t);
            yield return null;
        }

        retrato.localScale = inicio;
    }

    public void EndDialogue()
    {
        timeWhenDialogueEnded = Time.time;
        dialogueIsActive = false;
        DialoguePanel.alpha = 0;

        if (playerScript)
            playerScript.UnlockPlayer();
        if (iceScript)
            iceScript.UnlockIce();
        input.Player.Enable();

        NPCPicture.localScale = Vector3.one * NormalScale;
        PlayerPicture.localScale = Vector3.one * NormalScale;
    }

    public bool IsOnDialogue()
    {
        return dialogueIsActive;
    }
}