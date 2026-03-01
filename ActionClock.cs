using UnityEngine;
using UnityEngine.Events;
using System.Collections.Generic;

public class ActionClock : MonoBehaviour
{
    // SYSTEM.SERIALIZABLE: Umožòuje vidìt tuto strukturu v Inspectoru.
    [System.Serializable]
    public class Udalost
    {
        public string nazev;
        public float casOdSpusteni;
        public UnityEvent akce;
        [HideInInspector] public bool hotovo;
    }

    public List<Udalost> udalosti = new List<Udalost>();
    private float timer;
    private bool beziHodiny = false;

    // Zavolá se z TriggerArea.
    public void SpustitHodiny()
    {
        beziHodiny = true;
    }

    // VOID UPDATE: Bìží každý snímek hry.
    void Update()
    {
        if (!beziHodiny) return;

        // TIME.DELTATIME: Èas mezi aktuálním a pøedchozím snímkem.
        timer += Time.deltaTime;

        foreach (var u in udalosti)
        {
            if (!u.hotovo && timer >= u.casOdSpusteni)
            {
                u.akce.Invoke();
                u.hotovo = true;
                Debug.Log("ActionClock: Akce " + u.nazev + " spuštìna.");
            }
        }
    }
}