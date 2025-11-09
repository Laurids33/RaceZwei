using TMPro;
using UnityEngine;

public class Countdown : MonoBehaviour
{
    int countdownZahl = 5;
    public TextMeshProUGUI countdownAnzeige;
    public float zeitStartGesamt = 0;

    void Start()
    {
        countdownAnzeige.text = "" + countdownZahl;
        Invoke(nameof(HerunterZaehlen), 1);
    }

    void HerunterZaehlen()
    {
        countdownZahl--;
        countdownAnzeige.text = "" + countdownZahl;
        if (countdownZahl >= 1)
        {
            Invoke(nameof(HerunterZaehlen), 1);
        }
        else
        {
            zeitStartGesamt = Time.time;
            countdownAnzeige.text = "Und los ...";
            Invoke(nameof(Ausblenden), 3);
        }
    }

    void Ausblenden()
    {
        countdownAnzeige.text = "";
    }
}
