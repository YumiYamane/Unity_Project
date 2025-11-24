using UnityEngine;

public class Envelope : MonoBehaviour
{
    [TextArea(2, 4)]
    public string noteText; // what is written inside
    
    public void Collect() {
        EnvelopeUI.Instance.Show(noteText);
        Level2Manager.Instance.ReadEnvelope(noteText);
        Destroy(gameObject);
    }
}
