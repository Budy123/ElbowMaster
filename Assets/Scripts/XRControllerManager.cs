using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class XRControllerManager : MonoBehaviour
{
    [SerializeField] private XRControlManager controlManager;
    [SerializeField] private DeviceType deviceType;
    private XRDevice device;

    private void Start()
    {
        if (!FindDevice())
        {
            Debug.LogError("Cannot Find Device");
        }
    }

    private bool FindDevice()
    {
        XRDevice[] xrDevices = controlManager.devices;
        for(int i = 0; i < xrDevices.Length; i++)
        {
            if(xrDevices[i].deviceType == deviceType)
            {
                device = xrDevices[i];
                return true;
            }
        }
        return false;
    }
}
