using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR;


public class XRManagement : MonoBehaviour
{
    public Transform cameraTransform;
    public Transform rightHandControllerTransform;
    public Transform leftHandControllerTransform;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        //HMDÀÇ Á¤º¸
        InputDevice headMountDisplay = UnityEngine.XR.InputDevices.GetDeviceAtXRNode(UnityEngine.XR.XRNode.Head);
        if (headMountDisplay.TryGetFeatureValue(CommonUsages.devicePosition, out Vector3 headMountDisplayPosition))
        {
            cameraTransform.localPosition = headMountDisplayPosition;
        }
        if (headMountDisplay.TryGetFeatureValue(CommonUsages.deviceRotation, out Quaternion headMountDisplayRotation))
        {
            cameraTransform.localRotation = headMountDisplayRotation;
        }

        //
        InputDevice rightHandController = UnityEngine.XR.InputDevices.GetDeviceAtXRNode(UnityEngine.XR.XRNode.RightHand);
        if (rightHandController.TryGetFeatureValue(CommonUsages.devicePosition, out Vector3 rightHandControllerPosition))
        {
            rightHandControllerTransform.localPosition = rightHandControllerPosition;
        }
        if (rightHandController.TryGetFeatureValue(CommonUsages.deviceRotation, out Quaternion rightHandControllerRotation))
        {
            rightHandControllerTransform.localRotation = rightHandControllerRotation;
        }

        //
        InputDevice leftHandController = UnityEngine.XR.InputDevices.GetDeviceAtXRNode(UnityEngine.XR.XRNode.LeftHand);
        if (leftHandController.TryGetFeatureValue(CommonUsages.devicePosition, out Vector3 leftHandControllerPosition))
        {
            leftHandControllerTransform.localPosition = leftHandControllerPosition;
        }
        if (leftHandController.TryGetFeatureValue(CommonUsages.deviceRotation, out Quaternion leftHandControllerRotation))
        {
            leftHandControllerTransform.localRotation = leftHandControllerRotation;
        }
    }
}
