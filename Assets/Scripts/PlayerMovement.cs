using UnityEngine;

public class PlayerMovement : MonoBehaviour {
    public float speed = 5f;
    private CharacterController controller;

    void Start() {
        controller = GetComponent<CharacterController>();
    }

    void Update() {
        float h = Input.GetAxis("Horizontal");
        float v = Input.GetAxis("Vertical");
        Vector3 move = new Vector3(h, 0, v);
        controller.SimpleMove(move * speed);
    }
}