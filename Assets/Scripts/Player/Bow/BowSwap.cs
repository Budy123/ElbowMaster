using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BowSwap:MonoBehaviour
{
	[System.Serializable]
    public struct BowData
    {
		public GameObject bow;
        public GameObject toolUI;
        public GameObject toolCollider;
		public GameObject stateUI;

        public bool toolDefaultDirIsRight;

		public TouchObject conTouch;
		public XRControllerManager con;
    }

	[SerializeField] private BowData[] bowDatas = new BowData[bowDataNum];
	private const int bowDataNum = 2;
	private bool currentDirIsRight = true;

    private void Start()
    {
		if (!bowDatas.Length.Equals(bowDataNum))
			DebugLogs.GameWarning("BowDataNumer Is Valid");
		currentDirIsRight = !Option.instance.IsRight;
		DebugLogs.GameLog("currentDirIsRight : " + !Option.instance.IsRight);
		SetBowDataPos(Option.instance.IsRight);

		for (int i = 0; i < bowDatas.Length; i++)
			bowDatas[i].toolUI.SetActive(false);
	}

	private void SwapObjectPos(GameObject a, GameObject b)
    {
		Vector3 pos = a.transform.position;
		a.transform.position = b.transform.position; 
		b.transform.position = pos; 
    }

    public void SetStateUI(bool isActive)
    {
		for (int i = 0; i < bowDatas.Length; i++)
        {
            if (isActive)
            {
				bowDatas[i].stateUI.SetActive(bowDatas[i].toolDefaultDirIsRight.Equals(Option.instance.IsRight));
            }
            else
            {
				bowDatas[i].stateUI.SetActive(false);
			}
		}	
    }


	public void SetBowDataPos(bool isRight)
	{
		bool eqaulOrder = isRight.Equals(currentDirIsRight);
		DebugLogs.GameLog("equal Order : " + eqaulOrder);
		if (eqaulOrder) return;
		DebugLogs.GameLog("not return");
		currentDirIsRight = isRight;
		int deactiveData = -1;
		int activeData = -1;

		if (!bowDatas[0].toolDefaultDirIsRight.Equals(isRight))
		{
			SwapObjectPos(bowDatas[0].toolUI, bowDatas[1].toolUI);
			SwapObjectPos(bowDatas[0].toolCollider, bowDatas[1].toolCollider);
		}


		for (int i = 0; i < bowDataNum; i++)
		{
			bool isEqual = isRight.Equals(bowDatas[i].toolDefaultDirIsRight);
			DebugLogs.GameLog("is Equal? " +  isEqual);
			bowDatas[i].stateUI.SetActive(isEqual);
			DebugLogs.GameLog("UI : " + bowDatas[i].stateUI);
			if (isEqual)
				activeData = i;
			else
				deactiveData = i;
		}


		bowDatas[activeData].bow.SetActive(true);
		bowDatas[deactiveData].bow.SetActive(false);
	}

	public void CheckHand()
	{
		bool isRight = Option.instance.IsRight;
		int activeData = isRight ? 1 : 0;

		if (bowDatas[activeData].conTouch.touchObject != null
			&& (bowDatas[activeData].con.XRButtons[UnityEngine.XR.CommonUsages.triggerButton].isActive 
			|| bowDatas[activeData].con.XRButtons[UnityEngine.XR.CommonUsages.gripButton].isActive))
		{
			bowDatas[activeData].bow.SetActive(false);
		}
		else
		{
			bowDatas[activeData].bow.SetActive(true);
		}
	}
}
