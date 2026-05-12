using UnityEngine;

public class Envelope : MonoBehaviour
{
    [TextArea(2, 4)]
    public string noteText;

    public int envelopeIndex;

    public EnvelopeType envelopeType = EnvelopeType.Normal;

    // Normal flow
    public Envelope nextEnvelope;

    // Branch flow
    public Envelope goodEnvelope;
    public Envelope badEnvelope;

    public GameObject mirrorPrefab; // Only used by BAD envelopes
    
    private bool waitingForClose = false;
    private bool _collected = false;
    
    [Header("Choice Linking")]
    public Envelope pairedEnvelope;

    private void Start()
    {
        if (envelopeIndex != 0)
            gameObject.SetActive(false);
    }

    public void Collect()
    {
        if (_collected) return;
        _collected = true;
        
        EnvelopeUI.Instance.Show(noteText);
        Level2Manager.Instance.ReadEnvelope(noteText);

        switch (envelopeType)
        {
            case EnvelopeType.Normal:
                RevealNext();
                break;

            case EnvelopeType.Branch:
                waitingForClose = true;
                EnvelopeUI.OnEnvelopeClosed += OnEnvelopeClosed;
                break;

            case EnvelopeType.Good:
                if (pairedEnvelope != null)
                    pairedEnvelope.gameObject.SetActive(false);
                RevealNext();
                break;

            case EnvelopeType.Bad:
                TriggerMirror();
                break;
        }

        gameObject.SetActive(false);
    }
    
    void OnEnvelopeClosed()
    {
        if (!waitingForClose) return;

        waitingForClose = false;
        EnvelopeUI.OnEnvelopeClosed -= OnEnvelopeClosed;

        RevealBranch();
    }

    void RevealNext()
    {
        if (nextEnvelope != null)
            nextEnvelope.gameObject.SetActive(true);
    }

    void RevealBranch()
    {
        if (ChoiceMessageUI.Instance != null)
        {
            ChoiceMessageUI.Instance.Show(
                "Two paths unfold before you.\nOnly one carries the true message."
            );
        }

        if (goodEnvelope != null)
            goodEnvelope.gameObject.SetActive(true);

        if (badEnvelope != null)
            badEnvelope.gameObject.SetActive(true);
    }

    void TriggerMirror()
    {
        if (mirrorPrefab != null)
            Instantiate(mirrorPrefab, transform.position + Vector3.forward * 1f, Quaternion.identity);
    }
    
    public void ResetEnvelope()
    {
        _collected = false;
        waitingForClose = false;
        EnvelopeUI.OnEnvelopeClosed -= OnEnvelopeClosed;
        
        if (envelopeIndex != 0)
            gameObject.SetActive(false);
        else
            gameObject.SetActive(true);
    }
}
