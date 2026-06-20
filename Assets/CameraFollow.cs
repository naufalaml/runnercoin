using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform player;
    public float offsetX = 3f;

    private bool isLocked = false;
    private float lockedX;

    void LateUpdate()
    {
        if (isLocked)
        {
            // kamera tetap di posisi arena saat boss fight
            transform.position = new Vector3(lockedX, transform.position.y, transform.position.z);
        }
        else
        {
            transform.position = new Vector3(player.position.x + offsetX, transform.position.y, transform.position.z);
        }
    }

    // dipanggil saat boss fight dimulai — kamera berhenti ikut player
    public void LockCamera()
    {
        isLocked = true;
        // kunci di posisi antara player dan arena kanan
        lockedX = player.position.x + offsetX + 2f;
    }
}