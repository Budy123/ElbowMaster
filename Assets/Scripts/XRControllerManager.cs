using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR;



public class XRControllerManager : MonoBehaviour
{
    #region XRInput
    public abstract class XRInput<T> : MonoBehaviour
    {
        public string inputName;
        protected InputFeatureUsage<T> usages;
        protected InputDevice device;

        virtual public void Set(InputFeatureUsage<T> _usage, InputDevice _device)
        {
            usages = _usage;
            device = _device;
        }

        abstract protected void Update();
    }
    public class XRButtonInput : XRInput<bool>
    {
        public bool isActive;

        public override void Set(InputFeatureUsage<bool> _usage, InputDevice _device)
        {
            base.Set(_usage, _device);
        }
        override protected void Update()
        {
            device.TryGetFeatureValue(usages, out bool buttonValue);
            if (buttonValue)
            {
                isActive = true;
            }
            isActive = buttonValue;
        }
    }
    public class XRAxisInput : XRInput<float>
    {
        public float value;

        override protected void Update()
        {
            device.TryGetFeatureValue(usages, out float axisValue);
            value = axisValue;
        }
    }
    public class XRAxis2DInput : XRInput<Vector2>
    {
        public Vector2 value;

        override protected void Update()
        {
            device.TryGetFeatureValue(usages, out Vector2 axis2DValue);
            value = axis2DValue;
        }
    }
    #endregion
    [SerializeField] private XRControlManager controlManager;
    [SerializeField] private DeviceType deviceType;
    private XRDevice device;
    [SerializeField] private GameObject devicePrefab;

    public Dictionary<InputFeatureUsage<bool>, XRButtonInput> XRButtons { get { return xRButtons; } }
    private Dictionary<InputFeatureUsage<bool>, XRButtonInput> xRButtons;
    public Dictionary<InputFeatureUsage<float>, XRAxisInput> XRAxies { get { return xRAxies; } }
    private Dictionary<InputFeatureUsage<float>, XRAxisInput> xRAxies;
    public Dictionary<InputFeatureUsage<Vector2>, XRAxis2DInput> XR2DAxies { get { return xR2DAxies; } }
    private Dictionary<InputFeatureUsage<Vector2>, XRAxis2DInput> xR2DAxies;

    private void Start()
    {
        if (!FindDevice())
        {
            DebugLogs.GameError("Cannot Find Device");
        }
        Initialize();
    }

    private bool FindDevice()
    {
        XRDevice[] xrDevices = controlManager.Devices;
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

    private void Initialize()
    {
        Instantiate(devicePrefab, transform);

        SetInput();
    }

    public void SetInput()
    {
        xRButtons = new Dictionary<InputFeatureUsage<bool>, XRButtonInput>();
        xRButtons.Add(CommonUsages.triggerButton, AddInput(CommonUsages.triggerButton));
        xRButtons.Add(CommonUsages.gripButton, AddInput(CommonUsages.gripButton));
        xRButtons.Add(CommonUsages.primaryButton, AddInput(CommonUsages.primaryButton));
        xRButtons.Add(CommonUsages.secondaryButton, AddInput(CommonUsages.secondaryButton));
        xRButtons.Add(CommonUsages.primary2DAxisClick, AddInput(CommonUsages.primary2DAxisClick));
        xRButtons.Add(CommonUsages.primary2DAxisTouch, AddInput(CommonUsages.primary2DAxisTouch));

        xRAxies = new Dictionary<InputFeatureUsage<float>, XRAxisInput>();
        xRAxies.Add(CommonUsages.trigger, AddInput(CommonUsages.trigger));
        xRAxies.Add(CommonUsages.grip, AddInput(CommonUsages.grip));

        xR2DAxies = new Dictionary<InputFeatureUsage<Vector2>, XRAxis2DInput>();
        xR2DAxies.Add(CommonUsages.primary2DAxis, AddInput(CommonUsages.primary2DAxis));
    }

    private XRButtonInput AddInput(InputFeatureUsage<bool> input)
    {
        XRButtonInput i = device.transform.gameObject.AddComponent<XRButtonInput>();
        i.Set(input, device.device);

        return i;
    }

    private XRAxisInput AddInput(InputFeatureUsage<float> input)
    {
        XRAxisInput i = device.transform.gameObject.AddComponent<XRAxisInput>();
        i.Set(input, device.device);

        return i;
    }

    private XRAxis2DInput AddInput(InputFeatureUsage<Vector2> input)
    {
        XRAxis2DInput i = device.transform.gameObject.AddComponent<XRAxis2DInput>();
        i.Set(input, device.device);

        return i;
    }

   /* private void Update()
    {
        foreach(XRButtonInput i in xRButtons.Values)
        {

        }
    }*/
}
