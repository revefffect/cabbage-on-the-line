using UnityEngine;

namespace CabbageOnTheLine
{
    [RequireComponent(typeof(Rigidbody))]
    public sealed class PlayerMovement : MonoBehaviour
    {
        [SerializeField] private Round round;
        [SerializeField] private Animator courier;
        [SerializeField, Min(0f)] private float speed = 5.2f;
        private Rigidbody body;

        private void Awake() => body = GetComponent<Rigidbody>();

        private void FixedUpdate()
        {
            Vector3 direction = Vector3.zero;
            if (round && round.IsPlaying)
            {
                float x = Input.GetAxisRaw("Horizontal");
                float z = Input.GetAxisRaw("Vertical");
                direction = Vector3.ClampMagnitude(new Vector3(x, 0f, z), 1f);
            }

            body.linearVelocity = direction * speed + Vector3.up * body.linearVelocity.y;
            if (!courier)
                return;

            bool walking = direction != Vector3.zero;
            courier.SetBool("Walking", walking);
            if (walking)
                courier.transform.rotation = Quaternion.LookRotation(direction);
        }
    }
}
