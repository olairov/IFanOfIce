using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using TMPro;

public class DialogoConVoz : MonoBehaviour
{
    public TMP_Text textoUI;
    public AudioSource audioSource;
    public AudioClip[] sonidosVoz;
    public float velocidadTexto = 0.03f;
    public int NumOfLettersBetweenSounds = 2;

    public void MostrarDialogo(string texto)
    {
        StopAllCoroutines();
        StartCoroutine(EscribirTexto(texto));
    }

    private IEnumerator EscribirTexto(string texto)
    {
        textoUI.text = "";
        int contador = 0;

        foreach (char letra in texto)
        {
            textoUI.text += letra;

            // Solo reproducir sonido en letras (no espacios) y cada N letras
            if (letra != ' ' && contador % NumOfLettersBetweenSounds == 0)
            {
                ReproducirSonidoVoz();
            }

            contador++;
            yield return new WaitForSeconds(velocidadTexto);
        }
    }

    private void ReproducirSonidoVoz()
    {
        AudioClip clip = sonidosVoz[Random.Range(0, sonidosVoz.Length)];
        audioSource.pitch = Random.Range(0.9f, 1.1f); // variación para que no suene repetitivo
        audioSource.PlayOneShot(clip);
    }
}