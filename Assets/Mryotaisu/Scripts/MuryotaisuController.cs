using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Muryotaisu
{
    public class MuryotaisuController : MonoBehaviour
    {
        private Animator animator;

        public float speed = 2; // Walking speed
        public float jumpSpeed = 2; // Jump speed
        public float gravity = 1; //gravity

        public float rotas = 5; // Speed of rotation

        public float startKocchi = 2; // Distance to camera for Kocchiflag firing <●><●>

        float second; // Time Measurement

        int key = 0;
        string state;
        string prevState;

        private CharacterController controller;
        private Vector3 moveDirection = Vector3.zero;
        
        public bool movementLocked = false;

        // Start is called before the first frame update
        void Start()
        {
            animator = GetComponent<Animator>();
            controller = GetComponent<CharacterController>();
        }

        // Update is called once per frame
        void Update()
        {
            if (movementLocked)
            {
                if (animator != null)
                {
                    animator.SetBool("walkFlag", false);
                    animator.SetBool("jumpFlag", false);
                    animator.SetBool("idleFlag", true);
                }
                return;
            }

            // Smile
            if (Input.GetKey("q"))
            {
                animator.SetBool("smileFlag", true);
            } else {
                animator.SetBool("smileFlag", false);
            }

            // Kocchiminna <●><●>
            Transform mypos = this.transform;
            Vector3 Apos = mypos.position; 

            Transform campos = Camera.main.transform;
            Vector3 Bpos = campos.position; 

            float dist = Vector3.Distance(Apos, Bpos);

            if (dist < startKocchi)
            {
                animator.SetBool("kocchiFlag", true);
            } else {
                animator.SetBool("kocchiFlag", false);
            }

            if (controller.isGrounded)
            {
                // Switching idle motions
                second += Time.deltaTime;

                if (Input.GetKeyDown("space"))
                {
                    animator.SetBool("jumpFlag", true);
                    animator.SetBool("walkFlag", false);
                    animator.SetBool("idleFlag", false);
                } else if ((Input.GetKey("up")) || (Input.GetKey("right")) || (Input.GetKey("down")) || (Input.GetKey("left"))|| Input.GetKey("w") || Input.GetKey("d") || Input.GetKey("s") || Input.GetKey("a"))
                {
                    animator.SetBool("jumpFlag", false);
                    animator.SetBool("walkFlag", true);
                    animator.SetBool("idleFlag", false);
                } else if (second >= 15)
                {
                    animator.SetBool("jumpFlag", false);
                    animator.SetBool("walkFlag", false);
                    animator.SetBool("idleFlag", false);
                    animator.SetTrigger("idleBFlag");
                    second = 0;
                } else {
                    animator.SetBool("jumpFlag", false);
                    animator.SetBool("walkFlag", false);
                    animator.SetBool("idleFlag", true);
                }

                float h = Input.GetAxisRaw("Horizontal");
                float v = Input.GetAxisRaw("Vertical");

                // direction based on camera orientation
                Vector3 camForward = Camera.main.transform.forward;
                Vector3 camRight = Camera.main.transform.right;

                // remove vertical tilt
                camForward.y = 0;
                camRight.y = 0;

                camForward.Normalize();
                camRight.Normalize();

                // final movement direction
                Vector3 moveDir = (camForward * v + camRight * h).normalized;

                if (moveDir.magnitude > 0.1f)
                {
                    // rotate player toward movement direction
                    Quaternion targetRot = Quaternion.LookRotation(moveDir);
                    transform.rotation = Quaternion.Slerp(transform.rotation, targetRot, rotas * Time.deltaTime);

                    // move player
                    controller.Move(moveDir * speed * Time.deltaTime);
                }
    
                if (Input.GetKeyDown("space"))
                {
                    moveDirection.y = jumpSpeed;
                }

            }

            moveDirection.y -= gravity * Time.deltaTime;
            controller.Move(moveDirection * Time.deltaTime);

        }
    }

}