using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum ItemType { HP_Potion, holy_Water, decoy, dagger }

public class Item : MonoBehaviour
{
	public ItemType itemType;
	[Space(5f)]
	[Header("HP Potion")]
	public int restoreHealthPoint = 10;
	[Space(5f)]
	[Header("Holy Water")]
	public float invincibleTime = 5.0f;
	[Space(5f)]
	[Header("Decoy")]
	public float aggroTime = 5.0f;
	public float aggroRange = 5.0f;
	[Space(5f)]
	[Header("Dagger")]
	public int damage = 10;
	[HideInInspector] public ObjectPool pool;

	[HideInInspector] public TouchObject controllerTouch;
	[HideInInspector] private GrabableObject go;
	[HideInInspector] private Rigidbody rb;

    //[UnityEditor.CustomEditor(typeof(Item))]
    //private class ItemInspector : UnityEditor.Editor
    //{
    //	private Item item;
    //
    //	public void OnEnable()
    //	{
    //		item = (Item)target;
    //	}
    //
    //	public override void OnInspectorGUI() 
    //	{
    //		base.OnInspectorGUI();
    //
    //		item.itemType = (ItemType)UnityEditor.EditorGUILayout.EnumPopup("Item Type", item.itemType);
    //
    //		if (item.itemType.Equals(ItemType.HP_Potion))
    //		{
    //			item.restoreHealthPoint = UnityEditor.EditorGUILayout.IntField("restore Health Point", item.restoreHealthPoint);
    //		}
    //		else if (item.itemType.Equals(ItemType.holy_Water))
    //		{
    //			item.invincibleTime = UnityEditor.EditorGUILayout.FloatField("invincible Time", item.invincibleTime);
    //		}
    //		else if (item.itemType.Equals(ItemType.decoy))
    //		{
    //			item.aggroTime = UnityEditor.EditorGUILayout.FloatField("aggro Time", item.aggroTime);
    //			item.aggroRange = UnityEditor.EditorGUILayout.FloatField("aggro Range", item.aggroRange);
    //		}
    //		else if (item.itemType.Equals(ItemType.dagger))
    //		{
    //			item.damage = UnityEditor.EditorGUILayout.IntField("damage", item.damage);
    //		}
    //	}
    //}

    private void OnEnable()
    {
		if (go == null)
			go = GetComponent<GrabableObject>();
		if (rb == null)
			rb = GetComponent<Rigidbody>();
		go.isHolding = false;
		go.isThrowing = false;
		rb.velocity = Vector3.zero;
		rb.angularVelocity = Vector3.zero;
		rb.isKinematic = false;
		rb.useGravity = true;
		if (itemType.Equals(ItemType.decoy))
			gameObject.transform.GetChild(1).gameObject.SetActive(false);
	}

    public void RemoveItem(GameObject obj, float time = 0f)
    {
		pool.DeactiveObject(obj, time);
		StartCoroutine(RemoveItem(time));
    }

	IEnumerator RemoveItem(float time)
    {
		yield return new WaitForSeconds(time * 0.99f);
		controllerTouch.GetComponent<TouchObject>().touchObject = null;
	}

	private void OnCollisionEnter(Collision collision)
	{
		if (!collision.gameObject.CompareTag("GameController") // 화살과 충돌한 물체가 컨트롤러가 아니라면
			&& !collision.gameObject.CompareTag("Bow") // 화살과 충돌한 물체가 활이 아니라면
			&& !collision.gameObject.CompareTag("Player")
			&& !collision.gameObject.CompareTag("PlayerPart")
			&& !collision.gameObject.CompareTag("Item"))
		{
			if(GetComponent<GrabableObject>().isThrowing)
			{
				if(itemType.Equals(ItemType.decoy))
				{
					DebugLogs.GameLog(collision.gameObject.name);
					Rigidbody rb = GetComponent<Rigidbody>();
					rb.velocity = Vector3.zero; //화살의 속도를 0으로 만듬
					rb.useGravity = false; //중력을 적용하지 않음
					rb.isKinematic = true; //물리적인 충돌을 일으키지 않도록 함
					
					transform.GetChild(1).gameObject.SetActive(true); //몬스터를 유인하는 히트박스를 활성화함
					transform.GetChild(1).localScale = new Vector3(aggroRange, aggroRange, aggroRange); //히트박스의 크기를 설정함
					RemoveItem(gameObject, aggroTime); //일정 시간 후 효과가 끝남
				}
				else
				{
					RemoveItem(gameObject);
				}
			}
		}
	}
}
