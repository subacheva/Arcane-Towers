using UnityEngine;

namespace ArcaneTowers.SakuraMotion
{
    // Short-lived effect on a separate visual GameObject; never affects damage.
    public sealed class SakuraMotionFx2026 : MonoBehaviour
    {
        private Sprite[] frames;
        private SpriteRenderer spriteRenderer;
        private float framesPerSecond;
        private float elapsed;

        public void Configure(Sprite[] animationFrames, float fps)
        {
            frames = animationFrames;
            framesPerSecond = Mathf.Max(1f, fps);
            spriteRenderer = GetComponent<SpriteRenderer>();
        }

        private void Update()
        {
            if (frames == null || frames.Length == 0 || spriteRenderer == null)
            {
                Destroy(gameObject);
                return;
            }
            elapsed += Time.deltaTime;
            int index = Mathf.FloorToInt(elapsed * framesPerSecond);
            if (index >= frames.Length)
            {
                Destroy(gameObject);
                return;
            }
            spriteRenderer.sprite = frames[index];
        }
    }
}
