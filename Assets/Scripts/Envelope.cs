using UnityEngine;

public class Envelope : MonoBehaviour
{
    [TextArea(2, 4)]
    public string noteText; 
    
    public int envelopeIndex; // 0, 1, 2, 3, 4
    public Envelope nextEnvelope; // reference to the next envelope in sequence
    
    private void Start() {
        // Hide all envelopes except the first one
        if (envelopeIndex != 0) {
            gameObject.SetActive(false);
        }
    }
    
    public void Collect() {
        EnvelopeUI.Instance.Show(noteText);
        Level2Manager.Instance.ReadEnvelope(noteText);
        
        // Reveal next envelope
        if (nextEnvelope != null) {
            nextEnvelope.gameObject.SetActive(true);
        }
        
        Destroy(gameObject);
    }
}
