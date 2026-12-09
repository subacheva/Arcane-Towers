using UnityEngine;

namespace ArcaneTowers.SakuraArt
{
    public class KoiDrift : MonoBehaviour
    {
        public float speed = 0.35f;
        public float range = 1.25f;
        public float phase;
        private Vector3 startPosition;
        private void Start() { startPosition = transform.localPosition; }
        private void Update()
        {
            float time = Time.time * speed + phase;
            transform.localPosition = startPosition + new Vector3(Mathf.Sin(time) * range, 0f, Mathf.Sin(time * 0.64f) * 0.35f);
            transform.localRotation = Quaternion.Euler(-90f, 0f, Mathf.Sin(time * 0.72f) * 12f);
        }
    }
}
