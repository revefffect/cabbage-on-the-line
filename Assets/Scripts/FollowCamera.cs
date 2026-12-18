using UnityEngine;

namespace CabbageOnTheLine
{
    [RequireComponent(typeof(Camera))]
    public sealed class FollowCamera : MonoBehaviour
    {
        [SerializeField] private Transform player;
        [SerializeField] private Round round;
        [SerializeField] private Vector3 offset = new(0f, 14f, -10f);
        [SerializeField, Min(1f)] private float size = 8.5f;
        [SerializeField, Min(0.01f)] private float smoothTime = 0.14f;

        private Camera view;

        private void Awake() => view = GetComponent<Camera>();

        private void LateUpdate()
        {
            if (!player || !round || !round.IsPlaying)
                return;

            float t = 1f - Mathf.Exp(-Time.deltaTime / smoothTime);
            transform.position = Vector3.Lerp(transform.position, player.position + offset, t);
            transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(-offset), t);
            view.orthographicSize = Mathf.Lerp(view.orthographicSize, size, t);
        }
    }
}
