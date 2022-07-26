using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR;

public enum DeviceType
{
    NONE,
    HMD,
    R_HAND,
    L_HAND
}
[System.Serializable]
public class XRDevice
{
    [Tooltip("구분용")] public string name;
    [Tooltip("할당 필요")] public Transform transform;
    [HideInInspector] public InputDevice device;
    [Tooltip("설정 필요")] public DeviceType deviceType;
    [HideInInspector] public Vector3 velocity;

    public XRDevice(Transform t, InputDevice d)
    {
        device = d;
        transform = t;
    }

    /// <summary>
    /// 해당 디바이스를 가져오도록 시도함. 실패시 false 반환.
    /// </summary>
    /// <param name="device"></param>
    /// <param name="value"></param>
    /// <returns></returns>
    private bool TryGetDeviceProc(XRNode device, out InputDevice value)
    {
        InputDevice devices = new InputDevice();

        devices = InputDevices.GetDeviceAtXRNode(device);

        if(devices != null)
        {
            value = devices;
            return true;
        }  

        // 값이 없으면 쓰레기 값을 넘겨줌
        value = new InputDevice();
        return false;
    }

    public bool SetDevice()
    {
        XRNode input = XRNode.Head;
        switch (deviceType)
        {
            case DeviceType.HMD:
                input = XRNode.Head;
                break;
            case DeviceType.R_HAND:
                input = XRNode.RightHand;
                break;
            case DeviceType.L_HAND:
                input = XRNode.LeftHand;
                break;
            default:
                DebugLogs.GameLog("DeviceType is NULL");
                break;
        }

        if (!TryGetDeviceProc(input, out device))
        {
            DebugLogs.GameError("Device is not Detected : " + deviceType);
            return false;
        }

        return true;
    }
}
public class XRControlManager : MonoBehaviour
{
    [SerializeField] private XRDevice[] devices;
    public XRDevice[] Devices { get { return devices; } }
    [SerializeField] private GameObject cameraOffset;
    [SerializeField] private Vector3 cameraOffsetValue;

    private void Start()
    {
        ConnectDevices();
        DebugLogs.GameLog("기기 연결 상태 : " + isPresent());
        SetOffset(cameraOffset, cameraOffsetValue);
    }

    private void SetOffset(GameObject target, Vector3 vec)
    {
        target.transform.position = vec;
    }

    public XRDevice FindDevice(DeviceType type)
    {
        for(int i = 0; i < devices.Length; i++)
        {
            if (devices[i].deviceType.Equals(type))
            {
                return devices[i];
            }
        }

        return null;
    }

    /// <summary>
    /// 기기가 연결되어 있는지 체크하는 함수. from Unity.
    /// </summary>
    /// <returns></returns>
    public bool isPresent()
    {
        var xrDisplaySubsystems = new List<XRDisplaySubsystem>();
        SubsystemManager.GetInstances<XRDisplaySubsystem>(xrDisplaySubsystems);
        foreach (var xrDisplay in xrDisplaySubsystems)
        {
            if (xrDisplay.running) // 기기가 잘 돌아가고 있다면
            {
                for(int i = 0; i < devices.Length; i++) // 모든 디바이스가 잘 연결되었는지 체크
                {
                    if (!devices[i].device.isValid)
                        return false;
                }
                return true;
            }
        }
        return false;
    }

    private void ConnectDevices()
    {
        for (int i = 0; i < devices.Length; i++)
        {
            if(!devices[i].SetDevice()){ // 디바이스 연결이 실패했을 경우
                DebugLogs.GameError("Device is Missing");
            }
            else
            {
                if (devices[i].deviceType.Equals(DeviceType.L_HAND) || devices[i].deviceType.Equals(DeviceType.R_HAND))
                    devices[i].transform.gameObject.GetComponent<XRControllerManager>().SetInput();
            }
        }
    }

    void Update()
    {
        if (!isPresent())
        {
            DebugLogs.GameWarning("Device is not Detected! Try to Reconnecting...");
            ConnectDevices();
            return;
        }

        /**
         * Boolean: 버튼 누른 여부
         * Float: Axis Range 0 ~ 1
         * Vector2: Touchpad 움직임 -1 ~ 1
         */
        /*targetDevice.TryGetFeatureValue(CommonUsages.primaryButton, out bool primaryButtonValue);
        if (primaryButtonValue)
           Debug.Log("Pressing primary button");

        targetDevice.TryGetFeatureValue(CommonUsages.trigger, out float triggerValue);
        if (triggerValue > 0.1F)
           Debug.Log("Trigger pressed " + triggerValue);


        targetDevice.TryGetFeatureValue(CommonUsages.primary2DAxis, out Vector2 primary2DAxisValue);
        if (primary2DAxisValue != Vector2.zero)
            Debug.Log("Primary Touchpad " + primary2DAxisValue);*/

        for (int i = 0; i < devices.Length; i++)
        {
            InputDevice device = devices[i].device;
            if (device.TryGetFeatureValue(CommonUsages.devicePosition, out Vector3 devicePosition))
            {
                devices[i].transform.localPosition = devicePosition;
            }
            if (device.TryGetFeatureValue(CommonUsages.deviceRotation, out Quaternion deviceRotation))
            {
                devices[i].transform.localRotation = deviceRotation;
            }
            if (device.TryGetFeatureValue(CommonUsages.deviceVelocity, out Vector3 deviceVelocity))
            {
                devices[i].velocity = deviceVelocity;
            }
        }
    }
}
