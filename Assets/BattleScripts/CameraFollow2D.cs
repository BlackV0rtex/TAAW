using UnityEngine;

[RequireComponent(typeof(Camera))] // Гарантирует, что скрипт не повесят на игрока
public class CameraFollow2D : MonoBehaviour
{
    [Header("Настройки")]
    public Transform target;
    public float smoothSpeed = 5f;
    public Vector3 offset = new Vector3(0f, 1f, -10f);

    [Header("Зум")]
    public float zoomSpeed = 5f;
    public float minZoom = 3f;
    public float maxZoom = 10f;
    public float zoomSmoothness = 10f;

    private Camera cam;
    private float targetZoom;

    private void Start()
    {
        cam = GetComponent<Camera>();
        cam.orthographic = true; // Принудительно включаем 2D-режим

        if (target == null)
        {
            GameObject player = GameObject.FindWithTag("Player");
            if (player != null) target = player.transform;
        }

        targetZoom = cam.orthographicSize;
    }

    private void LateUpdate()
    {
        if (target == null) return;

        // 1. ПРИНУДИТЕЛЬНО ставим Z камеры в -10 (чтобы она всегда видела 2D-слой)
        float targetZ = -10f; 

        // 2. Считаем позицию (берем X и Y игрока + смещение)
        Vector3 desiredPosition = new Vector3(target.position.x + offset.x, target.position.y + offset.y, targetZ);
        
        // Плавно двигаем камеру
        transform.position = Vector3.Lerp(transform.position, desiredPosition, smoothSpeed * Time.deltaTime);

        // 3. Зум
        float scroll = Input.GetAxis("Mouse ScrollWheel");
        if (scroll != 0f)
        {
            targetZoom -= scroll * zoomSpeed;
            targetZoom = Mathf.Clamp(targetZoom, minZoom, maxZoom);
        }

        cam.orthographicSize = Mathf.Lerp(cam.orthographicSize, targetZoom, zoomSmoothness * Time.deltaTime);
    }
}