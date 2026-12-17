// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: Wardraft.Interaction
[CreateAssetMenu(menuName = "WARDRAFT/Hand Pose Library", fileName = "HandPoseLibrary")]
public class HandPoseLibrary : ScriptableObject // TypeDefIndex: 671
{
	// Fields
	public const string ResourcePath = "HandPoseLibrary";
	[Tooltip("Network id = position in this list + 1 (0 = no pose / empty hand).")]
	public List<HandPose> poses; // 0x18
	private static HandPoseLibrary instance; // 0x0
	private static Dictionary<HandPose, byte> ids; // 0x8

	// Properties
	public static HandPoseLibrary Instance { get; }

	// Methods

	public static HandPoseLibrary get_Instance()
	{
		bool bVar1;
		Wardraft_Interaction_HandPoseLibrary_o *pWVar2;

		pWVar2 = Wardraft_Interaction_HandPoseLibrary.instance;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Equality(pWVar2,null);
		if (bVar1) {
			pWVar2 =  UnityEngine_Resources.Load<object>("HandPoseLibrary", Method_UnityEngine_Resources_Load<HandPoseLibrary>__);
			Wardraft_Interaction_HandPoseLibrary.instance = pWVar2;
			func_0x026009b8(Wardraft_Interaction_HandPoseLibrary_TypeInfo.static_fields,pWVar2);
		}
		return Wardraft_Interaction_HandPoseLibrary.instance;
	}

	public static byte GetId(HandPose pose)
	{
		bool bVar1;
		Wardraft_Interaction_HandPoseLibrary_o *x;
		System_Collections_Generic_Dictionary_TKey__TValue__o *pSVar2;
		System_String_o *pSVar3;
		MethodInfo *extraout_x1;
		byte abStack_24 [4];

		abStack_24[0] = 0;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Equality(pose,null);
		if (bVar1) {
			return 0;
		}
		x = Wardraft_Interaction_HandPoseLibrary.get_Instance();
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar1 = UnityEngine_Object.op_Equality(x,null);
		if (bVar1) {
			return 0;
		}
		pSVar2 =  Wardraft_Interaction_HandPoseLibrary.ids;
		if (pSVar2 == null) {
			Wardraft_Interaction_HandPoseLibrary.BuildIds();
			pSVar2 =  Wardraft_Interaction_HandPoseLibrary.ids;
			if (pSVar2 == null) goto LAB_0286c4ec;
		}
		bVar1 = System_Collections_Generic_Dictionary<object,_byte>.TryGetValue(pSVar2,pose,abStack_24,  Method_System_Collections_Generic_Dictionary<HandPose,_byte>_TryGetValue__);
		if (bVar1) {
			return abStack_24[0];
		}
		if (pose != null) {
			pSVar3 = UnityEngine_Object.get_name(pose);
			pSVar3 = System_String.Concat("[HandPoseLibrary] '",pSVar3,"' is not in the HandPoseLibrary, so other players won't see it.");
			if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Debug_TypeInfo);
			}
			UnityEngine_Debug.LogWarning(pSVar3,pose);
			pSVar2 =  Wardraft_Interaction_HandPoseLibrary.ids;
			if (pSVar2 != null) {
				System_Collections_Generic_Dictionary<object,_byte>.set_Item(pSVar2,pose,0,  Method_System_Collections_Generic_Dictionary<HandPose,_byte>_set_Item__);
				return 0;
			}
		}
		LAB_0286c4ec:
		ThrowNullReferenceException();
	}

	public static HandPose GetPose(byte id)
	{
		uint uVar1;
		bool bVar2;
		MethodInfo *method_00;
		Wardraft_Interaction_HandPoseLibrary_o *pWVar3;
		System_Collections_Generic_List_HandPose__o *pSVar4;
		Wardraft_Interaction_HandPose_array *pWVar5;

		method_00 = (ulong)id;
		if (id != 0) {
			pWVar3 = Wardraft_Interaction_HandPoseLibrary.get_Instance(method_00);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar2 = UnityEngine_Object.op_Equality(pWVar3,null);
			if (!bVar2) {
				pWVar3 = Wardraft_Interaction_HandPoseLibrary.instance;
				if ((int)(uint)id <= pSVar4._size) {
					uVar1 = id - 1;
					if ((uint)pSVar4._size <= uVar1) {
						FUN_04b71db8(0,uVar1,Method_System_Collections_Generic_List<HandPose>_get_Item__);
					}
					pWVar5 = pSVar4._items;
					if (pWVar5 != null) {
						if (uVar1 < (uint)pWVar5.Length) {
							return pWVar5[(int)uVar1];
						}
						ThrowIndexOutOfRangeException();
					}
					ThrowNullReferenceException();
				}
			}
		}
		return 0x0;
	}

	private static void BuildIds()
	{
		bool bVar1;
		System_Collections_Generic_Dictionary_TKey__TValue__o *pSVar2;
		System_Collections_Generic_Dictionary_HandPose__byte__o **ppSVar3;
		System_Collections_Generic_List_HandPose__o *pSVar4;
		UnityEngine_Object_o *x;
		Il2CppObject *pIVar5;
		Wardraft_Interaction_HandPoseLibrary_o *pWVar6;
		uint index;

		pSVar2 =  func_0x02600c80(System_Collections_Generic_Dictionary<HandPose,_byte>_TypeInfo);
		System_Collections_Generic_Dictionary<object,_byte>.ctor(pSVar2, Method_System_Collections_Generic_Dictionary<HandPose,_byte>__ctor__);
		ppSVar3 = &Wardraft_Interaction_HandPoseLibrary.ids;
		*ppSVar3 = pSVar2;
		func_0x026009b8(ppSVar3,pSVar2);
		pWVar6 = Wardraft_Interaction_HandPoseLibrary.instance;
		if (pWVar6 != null) {
			index = 0;
			while (pSVar4 = pWVar6.poses, pSVar4 != null) {
				if ((0xfe < index) || (pSVar4._size <= (int)index)) {
					return;
				}
				x =  System_Collections_Generic_List<object>.get_Item(pSVar4,index,  Method_System_Collections_Generic_List<HandPose>_get_Item__);
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Object_TypeInfo);
				}
				bVar1 = UnityEngine_Object.op_Inequality(x,null);
				if (bVar1) {
					pWVar6 = Wardraft_Interaction_HandPoseLibrary.instance;
					if ((pWVar6 == null) || (pSVar4 = pWVar6.poses, pSVar4 == null)) break;
					pSVar2 =  Wardraft_Interaction_HandPoseLibrary.ids;
					pIVar5 = System_Collections_Generic_List<object>.get_Item(pSVar4,index,  Method_System_Collections_Generic_List<HandPose>_get_Item__);
					if (pSVar2 == null) break;
					bVar1 = System_Collections_Generic_Dictionary<object,_byte>.ContainsKey(pSVar2,pIVar5,  Method_System_Collections_Generic_Dictionary<HandPose,_byte>_ContainsKey__);
					if (!bVar1) {
						pWVar6 = Wardraft_Interaction_HandPoseLibrary.instance;
						if ((pWVar6 == null) || (pSVar4 = pWVar6.poses, pSVar4 == null)) break;
						pSVar2 =  Wardraft_Interaction_HandPoseLibrary.ids;
						pIVar5 = System_Collections_Generic_List<object>.get_Item(pSVar4,index,  Method_System_Collections_Generic_List<HandPose>_get_Item__);
						if (pSVar2 == null) break;
						System_Collections_Generic_Dictionary<object,_byte>.set_Item(pSVar2,pIVar5,(char)index + 1,  Method_System_Collections_Generic_Dictionary<HandPose,_byte>_set_Item__);
					}
				}
				index = index + 1;
				pWVar6 = Wardraft_Interaction_HandPoseLibrary.instance;
				if (pWVar6 == null) break;
			}
		}
		ThrowNullReferenceException();
	}

	public static void InvalidateIds()
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		System_Collections_Generic_Dictionary_HandPose__byte__o **ppSVar4;

		ppSVar4 = &Wardraft_Interaction_HandPoseLibrary.ids;
		*ppSVar4 = 0x0;
		if (iRam0000000006032b30 != 0) {
			puVar1 = (ulong *)(((ulong)ppSVar4 >> 0x12 & 0x7fff) * 8 + 0x5e66b08);
			do {
				cVar2 = '\x01';
				bVar3 = (bool)ExclusiveMonitorPass(puVar1,0x10);
				if (bVar3) {
					*puVar1 = *puVar1 | 1L << ((ulong)ppSVar4 >> 0xc & 0x3f);
					cVar2 = ExclusiveMonitorsStatus();
				}
			} while (cVar2 != '\0');
		}
		return;
	}

	private void OnValidate()
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		System_Collections_Generic_Dictionary_HandPose__byte__o **ppSVar4;

		ppSVar4 = &Wardraft_Interaction_HandPoseLibrary.ids;
		*ppSVar4 = 0x0;
		if (iRam0000000006032b30 != 0) {
			puVar1 = (ulong *)(((ulong)ppSVar4 >> 0x12 & 0x7fff) * 8 + 0x5e66b08);
			do {
				cVar2 = '\x01';
				bVar3 = (bool)ExclusiveMonitorPass(puVar1,0x10);
				if (bVar3) {
					*puVar1 = *puVar1 | 1L << ((ulong)ppSVar4 >> 0xc & 0x3f);
					cVar2 = ExclusiveMonitorsStatus();
				}
			} while (cVar2 != '\0');
		}
		return;
	}

	public void .ctor()
	{
		System_Collections_Generic_List_HandPose__o *__this_00;
		MethodInfo *extraout_x1;

		__this_00 =  func_0x02600c80(System_Collections_Generic_List<HandPose>_TypeInfo,method);
		System_Collections_Generic_List<object>.ctor(__this_00, Method_System_Collections_Generic_List<HandPose>__ctor__);
		this.poses = __this_00;
		func_0x026009b8(&this.poses,__this_00);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		System_Object.ctor(this);
		if (pcRam0000000005e1af20 == (code *)0x0) {
			pcRam0000000005e1af20 = (code *)func_0x026009d0(&UNK_0118d55e /* constant table: int[] {1953066581, 1735279993, 778399337, 1769104211} */);
		}
		(*pcRam0000000005e1af20)(this);
		return;
	}
}

