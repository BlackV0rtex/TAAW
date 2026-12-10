using UnityEngine;

public class CameraScript : MonoBehaviour
{
    public Camera camera1;
    public Camera camera2;

    private void Start()
    {
        SwitchToWorld();
    }

    public void SwitchToBattle()
    {
        camera1.gameObject.SetActive(false);
        camera2.gameObject.SetActive(true);
    }

    public void SwitchToWorld()
    {
        camera1.gameObject.SetActive(true);
        camera2.gameObject.SetActive(false);
    }
}