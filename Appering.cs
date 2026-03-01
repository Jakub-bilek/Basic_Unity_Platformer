using UnityEngine;
using System.Collections; // Nutné pro IEnumerator (èekání)

public class Appearing : MonoBehaviour
{
    // Seznam všech objektù, které chceme tímto skriptem ovládat
    public GameObject[] objektyKObjeveni;

    void Start()
    {
        // Log pro kontrolu, kolik objektù jsi do skriptu vložil
        Debug.Log("Appearing: Našel jsem " + objektyKObjeveni.Length + " objektù ke schování.");
        StartCoroutine(SchovejNaStartu());
    }

    // Coroutina, která schová objekty hned na zaèátku
    IEnumerator SchovejNaStartu()
    {
        // Poèkáme zlomek sekundy, aby se vše v Unity stihlo "probudit"
        yield return null;

        foreach (GameObject obj in objektyKObjeveni)
        {
            if (obj != null)
            {
                // Vypneme jen obrázek a kolize. Objekt sám dál "žije" a èeká.
                if (obj.GetComponent<SpriteRenderer>() != null)
                    obj.GetComponent<SpriteRenderer>().enabled = false;

                if (obj.GetComponent<Collider2D>() != null)
                    obj.GetComponent<Collider2D>().enabled = false;
            }
        }
        Debug.Log("Appearing: Všechny pasti byly schovány a deaktivovány.");
    }

    // Funkce, kterou musíš vybrat v TriggerArea -> Udalost Pri Vstupu
    public void ObjevitVse()
    {
        Debug.Log("Appearing: FUNKCE ObjevitVse() SPUŠTÌNA!");
        foreach (GameObject obj in objektyKObjeveni)
        {
            if (obj != null)
            {
                // Zapneme grafiku (SpriteRenderer)
                if (obj.GetComponent<SpriteRenderer>() != null)
                    obj.GetComponent<SpriteRenderer>().enabled = true;

                // Zapneme kolize (Collider2D), aby nás past mohla zabít
                if (obj.GetComponent<Collider2D>() != null)
                    obj.GetComponent<Collider2D>().enabled = true;

                Debug.Log("Appearing: Objekt " + obj.name + " se právì objevil!");
            }
        }
    }
}