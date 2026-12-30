using UnityEngine;
using Kornaaa.Player;
using Kornaaa.World;

namespace Kornaaa.Core
{
    /// <summary>
    /// Uzun koşularda float hassasiyet titremesini (jitter) önlemek için
    /// belirli mesafede tüm dünyayı, oyuncuyu, kamerayı ve kovalayanı Z=0'a kaydırır.
    /// </summary>
    public sealed class FloatingOrigin : MonoBehaviour
    {
        [SerializeField] private float shiftThresholdZ = 480f;
        [SerializeField] private PlayerController player;
        [SerializeField] private CameraFollow cameraFollow;
        [SerializeField] private ChaserController chaserController;
        [SerializeField] private TrackGenerator trackGenerator;

        private void LateUpdate()
        {
            if (player == null)
            {
                return;
            }

            float currentZ = player.transform.position.z;
            if (currentZ < shiftThresholdZ)
            {
                return;
            }

            Vector3 delta = new Vector3(0f, 0f, -shiftThresholdZ);

            player.ShiftPosition(delta);

            if (cameraFollow != null)
            {
                cameraFollow.ShiftPosition(delta);
            }

            if (chaserController != null)
            {
                chaserController.ShiftPosition(delta);
            }

            if (trackGenerator != null)
            {
                trackGenerator.ShiftOrigin(delta);
            }
        }
    }
}
