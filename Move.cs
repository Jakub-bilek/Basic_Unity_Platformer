using UnityEngine;
using System.Collections;

public class Move : MonoBehaviour
{
    // PUBLIC: Objekty, které budeme v Unity ovládat (pøetáhni je do seznamu).
    public GameObject[] objektyKPresunu;

    [Header("Cílové hodnoty")]
    public Vector3 cilovaPozice;
    public Vector3 cilovaRotace;
    public Vector3 cilovyScale = new Vector3(1, 1, 1);

    [Header("Èasování")]
    public float dobaPohybu = 1.0f;

    // Funkce, kterou vybereš v TriggerArea: Move -> PresunVsePlynule
    public void PresunVsePlynule()
    {
        Debug.Log("Move: Spouštím plynulý pøesun.");
        foreach (GameObject obj in objektyKPresunu)
        {
            if (obj != null) StartCoroutine(PlynulyPohyb(obj));
        }
    }

    // COROUTINE: Funkce pro plynulý pøechod v èase (IEnumerator).
    IEnumerator PlynulyPohyb(GameObject obj)
    {
        Vector3 startPozice = obj.transform.position;
        Quaternion startRotace = obj.transform.rotation;
        Vector3 startScale = obj.transform.localScale;
        Quaternion konecnaRotace = Quaternion.Euler(cilovaRotace);

        float cas = 0;

        while (cas < dobaPohybu)
        {
            float t = cas / dobaPohybu;

            // LERP: Lineární interpolace (plynulý výpoèet pozice mezi startem a cílem).
            obj.transform.position = Vector3.Lerp(startPozice, cilovaPozice, t);
            obj.transform.rotation = Quaternion.Lerp(startRotace, konecnaRotace, t);
            obj.transform.localScale = Vector3.Lerp(startScale, cilovyScale, t);

            cas += Time.deltaTime;
            yield return null; // Poèká na další snímek (frame).
        }

        // Zajistíme, že na konci bude objekt pøesnì tam, kde má být.
        obj.transform.position = cilovaPozice;
        obj.transform.rotation = konecnaRotace;
        obj.transform.localScale = cilovyScale;
    }
} 