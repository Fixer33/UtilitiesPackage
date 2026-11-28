using UnityEngine;

namespace Utilities.Extensions
{
    public static class AudioSourceExtensions
    {
        /// <summary>Plays a copy of <paramref name="audioSource"/> at a world position and destroys the copy when it stops.</summary>
        public static void InstantiateAtPoint(this AudioSource audioSource, Vector3 position) =>
            InstantiateAtPoint(audioSource, position, Quaternion.identity);

        /// <summary>Plays a copy of <paramref name="audioSource"/> at a world position and rotation and destroys the copy when it stops.</summary>
        public static void InstantiateAtPoint(this AudioSource audioSource, Vector3 position, Quaternion rotation)
        {
            if (audioSource == null)
                return;

            var instance = Object.Instantiate(audioSource, position, rotation);
            instance.loop = false;
            instance.Play();
            _ = DestroyOnPlaybackEnd(instance);

            static async Awaitable DestroyOnPlaybackEnd(AudioSource source)
            {
                while (source && source.isPlaying)
                    await Awaitable.EndOfFrameAsync();

                if (source)
                    Object.Destroy(source.gameObject);
            }
        }
    }
}
