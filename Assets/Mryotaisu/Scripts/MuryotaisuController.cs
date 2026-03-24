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
        public float gravity = 3; // gravity

        public float rotas = 5; // Speed of rotation

        public float startKocchi = 2; // Distance to camera for Kocchiflag firing <●><●>

        float second; // Time Measurement

        int key = 0;
        string state;
        string prevState;

        private CharacterController controller;
        private Vector3 moveDirection = Vector3.zero;
        
        public bool movementLocked = false;
        
        // Wind
        private Vector3 windDir = Vector3.zero;
        private float windStrength = 0f;
        private Vector3 windVelocity;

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
                if (animator != null && !animator.GetBool("danceFlag"))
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
                    moveDirection.y = jumpSpeed;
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

            // final movement direction (player's intended direction)
            Vector3 playerIntendedDir = (camForward * v + camRight * h).normalized;
            
            // Calculate wind effect on horizontal plane
            Vector3 windEffect = windDir.normalized * windStrength;
            windEffect.y = 0; // Keep wind horizontal only
            
            // Combine player movement with wind
            Vector3 finalMovement = Vector3.zero;
            
            if (playerIntendedDir.magnitude > 0.1f)
            {
                // Player is trying to move - combine their speed with wind
                finalMovement = (playerIntendedDir * speed + windEffect) * Time.deltaTime;
                
                // Rotate player toward their INTENDED direction (not the final movement)
                // This makes it feel like they're struggling against or being helped by wind
                Quaternion targetRot = Quaternion.LookRotation(playerIntendedDir);
                transform.rotation = Quaternion.Slerp(transform.rotation, targetRot, rotas * Time.deltaTime);
                
                // Apply the combined horizontal movement
                controller.Move(finalMovement);
            }
            else if (windStrength > 0.1f)
            {
                // Player is idle - wind pushes them slowly
                finalMovement = windEffect * Time.deltaTime;
                controller.Move(finalMovement);
            }

            // Apply gravity separately
            moveDirection.y -= gravity * Time.deltaTime;
            controller.Move(new Vector3(0, moveDirection.y, 0) * Time.deltaTime);
        }
        
        public void EnterWind(Vector3 dir, float strength)
        {
            windDir = dir;
            windStrength = strength;
        }

        public void ExitWind()
        {
            windDir = Vector3.zero;
            windStrength = 0f;
        }
        
        public void FaceCameraAndDance()
        {
            if (animator != null)
            {
                animator.SetBool("walkFlag", false);
                animator.SetBool("jumpFlag", false);
                animator.SetBool("idleFlag", false);
                animator.SetBool("danceFlag", true);
            }

            StartCoroutine(FaceCameraSmoothly());
        }

        private IEnumerator FaceCameraSmoothly()
        {
            Transform cam = Camera.main.transform;

            while (true)
            {
                Vector3 lookDir = cam.position - transform.position;
                lookDir.y = 0f; // keep upright

                if (lookDir.sqrMagnitude > 0.001f)
                {
                    Quaternion targetRot = Quaternion.LookRotation(lookDir);
                    transform.rotation = Quaternion.Slerp(
                        transform.rotation,
                        targetRot,
                        Time.deltaTime * rotas
                    );
                }

                yield return null;
            }
        }
        
        public void TeleportTo(Vector3 targetPosition)
        {
            if (controller == null)
                controller = GetComponent<CharacterController>();

            moveDirection = Vector3.zero;

            controller.enabled = false;
            transform.position = targetPosition;
            controller.enabled = true;
        }
    }
}