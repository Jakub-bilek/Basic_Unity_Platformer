using UnityEngine;
using UnityEngine.Events; // Nutné pro UnityEvent (to okénko v Inspectoru)

public class TriggerArea : MonoBehaviour
{
    [Header("Nastavení spuštìní")]
    public bool aktivovatHned = true; // Má se akce stát okamitì po doteku?
    public ActionClock spojeneHodiny; // Odkaz na hodiny, pokud chceme zpodìní

    [Header("Seznam akcí (Pøiøaï v Inspectoru!)")]
    public UnityEvent udalostPriVstupu; // Tady v Unity pøetahuješ skripty

    // Spustí se, kdy do Triggeru (BoxCollider2D s IsTrigger) nìco vejde
    private void OnTriggerEnter2D(Collider2D collision)
    {
        // Diagnostickı log: Vypíše vše, co se nás dotkne
        Debug.Log("TriggerArea [" + gameObject.name + "]: Dotyk s objektem: " + collision.gameObject.name);

        // Kontrola, jestli má ten objekt Tag "Player" (nastavuje se v Inspectoru nahoøe)
        if (collision.CompareTag("Player"))
        {
            Debug.Log("TriggerArea: HRÁÈ POTVRZEN!");

            if (aktivovatHned)
            {
                // Zkontrolujeme, jestli jsi v Inspectoru do seznamu nìco pøidal
                if (udalostPriVstupu.GetPersistentEventCount() > 0)
                {
                    Debug.Log("TriggerArea: Spouštím Invoke (vyvolávám akce v seznamu)...");
                    udalostPriVstupu.Invoke(); // Toto odpálí napø. Appearing.ObjevitVse
                }
                else
                {
                    // Toto se vypíše, pokud jsi zapomnìl na [+] a pøiøazení funkce
                    Debug.LogWarning("TriggerArea: Hráè vešel, ale seznam AKCÍ v Inspectoru je PRÁZDNİ!");
                }
            }

            // Pokud jsou napojené hodiny (ActionClock), øekneme jim, a zaènou tikat
            if (spojeneHodiny != null)
            {
                Debug.Log("TriggerArea: Spouštím ActionClock.");
                spojeneHodiny.SpustitHodiny();
            }
        }
    }
}