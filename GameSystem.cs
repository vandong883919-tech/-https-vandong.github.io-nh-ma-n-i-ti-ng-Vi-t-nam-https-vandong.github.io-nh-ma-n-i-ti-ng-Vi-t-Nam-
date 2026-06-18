using UnityEngine;
using System.Collections.Generic;

public class GameSystem : MonoBehaviour
{
    [Header("Player Movement")]
    public float moveSpeed = 5f;
    public Camera playerCam;
    private CharacterController charController;

    [Header("Flashlight")]
    public GameObject lightSource;
    private bool isFlashlightOn = false;

    [Header("Ghost Spawner")]
    public GameObject ghostPrefab;
    public float minSpawnTime = 10f;
    public float maxSpawnTime = 20f;
    private float nextSpawnTime;

    void Start() {
        charController = GetComponent<CharacterController>();
        nextSpawnTime = Random.Range(minSpawnTime, maxSpawnTime);
    }

    void Update()
    {
        // 1. DI CHUYỂN
        float x = Input.GetAxis("Horizontal");
        float z = Input.GetAxis("Vertical");
        charController.Move((transform.right * x + transform.forward * z) * moveSpeed * Time.deltaTime);

        // 2. ĐÈN PIN (Phím F)
        if (Input.GetKeyDown(KeyCode.F)) {
            isFlashlightOn = !isFlashlightOn;
            lightSource.SetActive(isFlashlightOn);
        }

        // 3. TƯƠNG TÁC (Phím E)
        if (Input.GetKeyDown(KeyCode.E)) {
            if (Physics.Raycast(playerCam.transform.position, playerCam.transform.forward, out RaycastHit hit, 3f)) {
                hit.collider.GetComponent<DoorObject>()?.Interact();
            }
        }

        // 4. MA XUẤT HIỆN NGẪU NHIÊN
        nextSpawnTime -= Time.deltaTime;
        if (nextSpawnTime <= 0) {
            SpawnGhost();
            nextSpawnTime = Random.Range(minSpawnTime, maxSpawnTime);
        }
    }

    void SpawnGhost() {
        Vector3 randomPos = transform.position + (Random.onUnitSphere * 8f);
        randomPos.y = 0; // Đảm bảo ma đứng trên mặt đất
        GameObject ghost = Instantiate(ghostPrefab, randomPos, Quaternion.identity);
        Destroy(ghost, 5f); // Ma biến mất sau 5 giây để tạo sự ám ảnh
        Debug.Log("Ma đã xuất hiện!");
    }
}

// 5. SCRIPT CỬA (Để chung file cho dễ quản lý)
public class DoorObject : MonoBehaviour 
{
    private bool isOpen = false;
    public void Interact() {
        isOpen = !isOpen;
        transform.Rotate(0, isOpen ? 90 : -90, 0);
    }
}
