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
    private bool TryGetDeviceProc(InputDeviceCharacteristics device, out InputDevice value)
    {
        List<InputDevice> devices = new List<InputDevice>();

        InputDevices.GetDevicesWithCharacteristics(device, devices);

        if (devices.Count > 0)
        {
            value = devices[0];
            return true;
        }

        // 값이 없으면 쓰레기 값을 넘겨줌
        value = new InputDevice();
        return false;
    }

    public bool SetDevice()
    {
        InputDeviceCharacteristics input;
        switch (deviceType)
        {
            case DeviceType.HMD:
                input = InputDeviceCharacteristics.HeadMounted;
                break;
            case DeviceType.R_HAND:
                input = InputDeviceCharacteristics.Right | InputDeviceCharacteristics.Controller;
                break;
            case DeviceType.L_HAND:
                input = InputDeviceCharacteristics.Left | InputDeviceCharacteristics.Controller;
                break;
            default:
                input = InputDeviceCharacteristics.None;
                break;
        }

        if (!TryGetDeviceProc(input, out device))
        {
            Debug.LogError("Device is not Detected : " + deviceType);
            return false;
        }

        return true;
    }
}
public class XRControlManager : MonoBehaviour
{
    [SerializeField]private XRDevice[] devices;

    private void Start()
    {
        ConnectDevices();
        Debug.Log("기기 연결 상태 : " + isPresent());
    }

    /// <summary>
    /// 기기가 연결되어 있는지 체크하는 함수. from Unity.
    /// </summary>
    /// <returns></returns>
    public static bool isPresent()
    {
        var xrDisplaySubsystems = new List<XRDisplaySubsystem>();
        SubsystemManager.GetInstances<XRDisplaySubsystem>(xrDisplaySubsystems);
        foreach (var xrDisplay in xrDisplaySubsystems)
        {
            if (xrDisplay.running)
            {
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
                Debug.LogError("Device is Missing");
            }
        }
    }

    void Update()
    {
        /*if (!isPresent())
        {
            Debug.LogError("Device is not Detected!");
            Debug.LogError("Try to Reconnecting...");
            ConnectDevices();
            return;
        }*/

        /**
         * Boolean: 버튼 누른 여부
         * Float: Axis Range 0 ~ 1
         * Vector2: Touchpad 움직임 -1 ~ 1
         */
        //targetDevice.TryGetFeatureValue(CommonUsages.primaryButton, out bool primaryButtonValue);
        //if (primaryButtonValue)
        //   Debug.Log("Pressing primary button");

        //targetDevice.TryGetFeatureValue(CommonUsages.trigger, out float triggerValue);
        //if (triggerValue > 0.1F)
        //   Debug.Log("Trigger pressed " + triggerValue);


        //targetDevice.TryGetFeatureValue(CommonUsages.primary2DAxis, out Vector2 primary2DAxisValue);
        //if (primary2DAxisValue != Vector2.zero)
        //    Debug.Log("Primary Touchpad " + primary2DAxisValue);

        /*for (int i = 0; i < devices.Length; i++)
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
        }*/

        //HMD의 정보
        InputDevice headMountDisplay = UnityEngine.XR.InputDevices.GetDeviceAtXRNode(UnityEngine.XR.XRNode.Head);
        if (headMountDisplay.TryGetFeatureValue(CommonUsages.devicePosition, out Vector3 headMountDisplayPosition))
        {
            //cameraTransform.localPosition = headMountDisplayPosition;
        }
        if (headMountDisplay.TryGetFeatureValue(CommonUsages.deviceRotation, out Quaternion headMountDisplayRotation))
        {
            //cameraTransform.localRotation = headMountDisplayRotation;
        }

        // Right Hand
        InputDevice rightHandController = UnityEngine.XR.InputDevices.GetDeviceAtXRNode(UnityEngine.XR.XRNode.RightHand);
        if (rightHandController.TryGetFeatureValue(CommonUsages.devicePosition, out Vector3 rightHandControllerPosition))
        {
            //rightHandControllerTransform.localPosition = rightHandControllerPosition;
        }
        if (rightHandController.TryGetFeatureValue(CommonUsages.deviceRotation, out Quaternion rightHandControllerRotation))
        {
            //rightHandControllerTransform.localRotation = rightHandControllerRotation;
        }

        // Left Hand
        InputDevice leftHandController = UnityEngine.XR.InputDevices.GetDeviceAtXRNode(UnityEngine.XR.XRNode.LeftHand);
        if (leftHandController.TryGetFeatureValue(CommonUsages.devicePosition, out Vector3 leftHandControllerPosition))
        {
            //leftHandControllerTransform.localPosition = leftHandControllerPosition;
        }
        if (leftHandController.TryGetFeatureValue(CommonUsages.deviceRotation, out Quaternion leftHandControllerRotation))
        {
            //leftHandControllerTransform.localRotation = leftHandControllerRotation;
        }
    }


}
