using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR;



public class XRControllerManager : MonoBehaviour
{
    #region XRInput
    public abstract class XRInput<T>
    {
        public string inputName;
        protected InputFeatureUsage<T> usages;
        protected InputDevice device;

        virtual public void Set(InputFeatureUsage<T> _usage, InputDevice _device)
        {
            usages = _usage;
            device = _device;
        }

        abstract public void CheckValue();
    }
    public class XRButtonInput : XRInput<bool>
    {
        public bool isActive;

        public override void Set(InputFeatureUsage<bool> _usage, InputDevice _device)
        {
            base.Set(_usage, _device);
        }
        override public void CheckValue()
        {
            device.TryGetFeatureValue(usages, out bool buttonValue);
            //DebugLogs.GameLog(device.name + "_" + buttonValue);
            isActive = buttonValue;
        }
    }
    public class XRAxisInput : XRInput<float>
    {
        public float value;

        override public void CheckValue()
        {
            device.TryGetFeatureValue(usages, out float axisValue);
            //DebugLogs.GameLog(device.name + "_" + axisValue);
            value = axisValue;
        }
    }
    public class XRAxis2DInput : XRInput<Vector2>
    {
        public Vector2 value;

        override public void CheckValue()
        {
            device.TryGetFeatureValue(usages, out Vector2 axis2DValue);
            //DebugLogs.GameLog(device.name + "_" + axis2DValue);
            value = axis2DValue;
        }
    }

    public class XRAxis3DInput : XRInput<Vector3>
    {
        public Vector3 value;

        override public void CheckValue()
        {
            device.TryGetFeatureValue(usages, out Vector3 axis3DValue);
            //DebugLogs.GameLog(device.name + "_" + axis2DValue);
            value = axis3DValue;
        }
    }
    #endregion
    [SerializeField] private XRControlManager controlManager;
    [SerializeField] private DeviceType deviceType;
    private XRDevice device;
    [SerializeField] private GameObject devicePrefab;
    [HideInInspector] public ControllerObject controllerObject;

    public Dictionary<InputFeatureUsage<bool>, XRButtonInput> XRButtons { get { return xRButtons; } }
    private Dictionary<InputFeatureUsage<bool>, XRButtonInput> xRButtons;
    public Dictionary<InputFeatureUsage<float>, XRAxisInput> XRAxies { get { return xRAxies; } }
    private Dictionary<InputFeatureUsage<float>, XRAxisInput> xRAxies;
    public Dictionary<InputFeatureUsage<Vector2>, XRAxis2DInput> XR2DAxies { get { return xR2DAxies; } }
    private Dictionary<InputFeatureUsage<Vector2>, XRAxis2DInput> xR2DAxies;
    public Dictionary<InputFeatureUsage<Vector3>, XRAxis3DInput> XR3DAxies { get { return xR3DAxies; } }
    private Dictionary<InputFeatureUsage<Vector3>, XRAxis3DInput> xR3DAxies;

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
        controllerObject = Instantiate(devicePrefab, transform).GetComponent<ControllerObject>();
        if (controllerObject == null)
            DebugLogs.GameError("Controller Object Script is Null");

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
        xRButtons.Add(CommonUsages.menuButton, AddInput(CommonUsages.menuButton));

        xRAxies = new Dictionary<InputFeatureUsage<float>, XRAxisInput>();
        xRAxies.Add(CommonUsages.trigger, AddInput(CommonUsages.trigger));
        xRAxies.Add(CommonUsages.grip, AddInput(CommonUsages.grip));

        xR2DAxies = new Dictionary<InputFeatureUsage<Vector2>, XRAxis2DInput>();
        xR2DAxies.Add(CommonUsages.primary2DAxis, AddInput(CommonUsages.primary2DAxis));

        xR3DAxies = new Dictionary<InputFeatureUsage<Vector3>, XRAxis3DInput>();
        xR3DAxies.Add(CommonUsages.deviceVelocity, AddInput(CommonUsages.deviceVelocity));
    }

    private XRButtonInput AddInput(InputFeatureUsage<bool> input)
    {
        XRButtonInput i = new XRButtonInput();
        i.Set(input, device.device);

        return i;
    }

    private XRAxisInput AddInput(InputFeatureUsage<float> input)
    {
        XRAxisInput i = new XRAxisInput();
        i.Set(input, device.device);

        return i;
    }

    private XRAxis2DInput AddInput(InputFeatureUsage<Vector2> input)
    {
        XRAxis2DInput i = new XRAxis2DInput();
        i.Set(input, device.device);

        return i;
    }

    private XRAxis3DInput AddInput(InputFeatureUsage<Vector3> input)
    {
        XRAxis3DInput i = new XRAxis3DInput();
        i.Set(input, device.device);

        return i;
    }

    private void Update()
    {
        foreach (XRButtonInput i in xRButtons.Values)
        {
            i.CheckValue();
        }

        foreach (XRAxisInput i in xRAxies.Values)
        {
            i.CheckValue();
        }

        foreach (XRAxis2DInput i in xR2DAxies.Values)
        {
            i.CheckValue();
        }

        foreach (XRAxis3DInput i in xR3DAxies.Values)
        {
            i.CheckValue();
        }
    }
}
