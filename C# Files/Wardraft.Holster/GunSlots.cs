// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: Wardraft.Holster
[DefaultExecutionOrder(950)]
public class GunSlots : MonoBehaviour, IHandZone, IStowRack // TypeDefIndex: 699
{
	// Fields
	[SerializeField]
	private PlayerModelRig rig; // 0x20
	public const int Left = 0;
	public const int Right = 1;
	public static readonly List<GunSlots> Local; // 0x0
	[CompilerGenerated]
	private bool <IsLocal>k__BackingField; // 0x28
	[CompilerGenerated]
	private int <ZoneTicks>k__BackingField; // 0x2C
	private readonly Grabbable[] items; // 0x30
	private readonly StowLayout.Shape[] shapes; // 0x38
	private readonly Dictionary<Transform, int> savedLayers; // 0x40
	private HandGrabber leftHand; // 0x48
	private HandGrabber rightHand; // 0x50
	private readonly bool[] wasInside; // 0x58
	private readonly Vector3[,] relHistory; // 0x60
	private readonly Vector3[] lastRel; // 0x68
	private readonly bool[] relInit; // 0x70
	private int relIndex; // 0x78
	[CompilerGenerated]
	private int <Stows>k__BackingField; // 0x7C
	[CompilerGenerated]
	private int <Draws>k__BackingField; // 0x80
	[CompilerGenerated]
	private int <SoundsPlayed>k__BackingField; // 0x84
	[CompilerGenerated]
	private int <HardThrows>k__BackingField; // 0x88
	private KnifeHolster hip; // 0x90

	// Properties
	public bool IsLocal { get; set; }
	public PlayerModelRig Rig { get; }
	public int ZoneTicks { get; set; }
	private static HolsterSettings S { get; }
	public int Stows { get; set; }
	public int Draws { get; set; }
	public int SoundsPlayed { get; set; }
	public int HardThrows { get; set; }
	private KnifeHolster Hip { get; }

	// Methods

	[CompilerGenerated]
	public bool get_IsLocal()
	{
		return this._IsLocal_k__BackingField;
	}

	[CompilerGenerated]
	private void set_IsLocal(bool value)
	{
		this._IsLocal_k__BackingField = value;
		return;
	}

	public Grabbable Slot(int slot)
	{
		Wardraft_Interaction_Grabbable_array *pWVar1;

		pWVar1 = this.items;
		if ((uint)slot < (uint)pWVar1.Length) {
			return pWVar1[slot];
		}
		ThrowIndexOutOfRangeException();
	}

	public PlayerModelRig get_Rig()
	{
		return this.rig;
	}

	[CompilerGenerated]
	public int get_ZoneTicks()
	{
		return this._ZoneTicks_k__BackingField;
	}

	[CompilerGenerated]
	private void set_ZoneTicks(int value)
	{
		this._ZoneTicks_k__BackingField = value;
		return;
	}

	private static HolsterSettings get_S()
	{
		bool bVar1;
		Wardraft_Holster_HolsterSettings_o *pWVar2;

		pWVar2 = Wardraft_Holster_HolsterSettings.cached;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Equality(pWVar2,null);
		if (bVar1) {
			pWVar2 =  UnityEngine_Resources.Load<object>("HolsterSettings", Method_UnityEngine_Resources_Load<HolsterSettings>__);
			Wardraft_Holster_HolsterSettings.cached = pWVar2;
			func_0x026009b8(Wardraft_Holster_HolsterSettings_TypeInfo.static_fields,pWVar2);
			pWVar2 = Wardraft_Holster_HolsterSettings.cached;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Equality(pWVar2,null);
			if (bVar1) {
				pWVar2 =  UnityEngine_ScriptableObject.CreateInstance<object>( Method_UnityEngine_ScriptableObject_CreateInstance<HolsterSettings>__);
				Wardraft_Holster_HolsterSettings.cached = pWVar2;
				func_0x026009b8(Wardraft_Holster_HolsterSettings_TypeInfo.static_fields,pWVar2);
			}
		}
		return Wardraft_Holster_HolsterSettings.cached;
	}

	private void Reset()
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_Player_PlayerModelRig_o *pWVar4;
		Wardraft_Player_PlayerModelRig_o **ppWVar5;

		pWVar4 =  UnityEngine_Component.GetComponent<object>(this,  Method_UnityEngine_Component_GetComponent<PlayerModelRig>__);
		ppWVar5 = &this.rig;
		*ppWVar5 = pWVar4;
		if (iRam0000000006032b30 != 0) {
			puVar1 = (ulong *)(((ulong)ppWVar5 >> 0x12 & 0x7fff) * 8 + 0x5e66b08);
			do {
				cVar2 = '\x01';
				bVar3 = (bool)ExclusiveMonitorPass(puVar1,0x10);
				if (bVar3) {
					*puVar1 = *puVar1 | 1L << ((ulong)ppWVar5 >> 0xc & 0x3f);
					cVar2 = ExclusiveMonitorsStatus();
				}
			} while (cVar2 != '\0');
		}
		return;
	}

	private void Awake()
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		MethodInfo *extraout_x1;
		Wardraft_Player_PlayerModelRig_o **ppWVar4;
		Wardraft_Player_PlayerModelRig_o *pWVar5;

		ppWVar4 = &this.rig;
		pWVar5 = *ppWVar4;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar3 = UnityEngine_Object.op_Equality(pWVar5,null);
		if (bVar3) {
			pWVar5 =  UnityEngine_Component.GetComponent<object>(this,  Method_UnityEngine_Component_GetComponent<PlayerModelRig>__);
			this.rig = pWVar5;
			if (iRam0000000006032b30 != 0) {
				puVar1 = (ulong *)(((ulong)ppWVar4 >> 0x12 & 0x7fff) * 8 + 0x5e66b08);
				do {
					cVar2 = '\x01';
					bVar3 = (bool)ExclusiveMonitorPass(puVar1,0x10);
					if (bVar3) {
						*puVar1 = *puVar1 | 1L << ((ulong)ppWVar4 >> 0xc & 0x3f);
						cVar2 = ExclusiveMonitorsStatus();
					}
				} while (cVar2 != '\0');
			}
			return;
		}
		return;
	}

	private void OnEnable()
	{
		ulong *puVar1;
		uint uVar2;
		char cVar3;
		MethodInfo *pMVar4;
		bool bVar5;
		System_Action_o *__this_00;
		System_Collections_Generic_List_object__o *__this_01;
		System_Collections_Generic_List_GunSlots__o *pSVar6;
		MethodInfo *extraout_x1;
		Wardraft_Holster_GunSlots_array *pWVar7;
		Wardraft_Player_PlayerModelRig_o *pWVar8;

		pWVar8 = this.rig;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar5 = UnityEngine_Object.op_Inequality(pWVar8,null);
		if (bVar5) {
			pWVar8 = this.rig;
			__this_00 = func_0x02600c80(System_Action_TypeInfo);
			System_Action.ctor(__this_00,this, (longlong)Method_Wardraft_Holster_GunSlots_PlaceItems__);
			if (pWVar8 == null) goto LAB_0287fa78;
			Wardraft_Player_PlayerModelRig.add_Solved(pWVar8,__this_00);
		}
		if (this._IsLocal_k__BackingField == false) {
			return;
		}
		if ((Wardraft_Interaction_HandZones_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		Wardraft_Interaction_HandZones.Register(this);
		if ((Wardraft_Holster_GunSlots_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		__this_01 =  Wardraft_Holster_GunSlots.Local;
		if (__this_01 != null) {
			bVar5 = System_Collections_Generic_List<object>.Contains(__this_01,this,  Method_System_Collections_Generic_List<GunSlots>_Contains__);
			if (bVar5) {
				return;
			}
			if ((Wardraft_Holster_GunSlots_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pMVar4 = Method_System_Collections_Generic_List<GunSlots>_Add__;
			pSVar6 = Wardraft_Holster_GunSlots.Local;
			if (pSVar6 != null) {
				pWVar7 = pSVar6._items;
				pSVar6._version = pSVar6._version + 1;
				if (pWVar7 != null) {
					uVar2 = pSVar6._size;
					if (uVar2 < *(uint *)(pWVar7 + 0x18)) {
						pSVar6._size = uVar2 + 1;
						pWVar7 = pWVar7 + (long)(int)uVar2 * 8 + 0x20;
						*(Wardraft_Holster_GunSlots_o **)pWVar7 = this;
					}
					else {
						uVar2 = pSVar6._size;
						FUN_03655e08(pSVar6,uVar2 + 1, *(undefined8 *) (*(long *)(*(long *)(*(long *)(*(long *)(*(long *)(pMVar4 + 0x20) + 0xc0) + 0x70) + 0x20) + 0xc0) + 0x78));
						pWVar7 = pSVar6._items;
						pSVar6._size = uVar2 + 1;
						pWVar7 = pWVar7 + (long)(int)uVar2 * 8 + 0x20;
						*(Wardraft_Holster_GunSlots_o **)pWVar7 = this;
					}
					if (iRam0000000006032b30 != 0) {
						puVar1 = (ulong *)(((ulong)pWVar7 >> 0x12 & 0x7fff) * 8 + 0x5e66b08);
						do {
							cVar3 = '\x01';
							bVar5 = (bool)ExclusiveMonitorPass(puVar1,0x10);
							if (bVar5) {
								*puVar1 = *puVar1 | 1L << ((ulong)pWVar7 >> 0xc & 0x3f);
								cVar3 = ExclusiveMonitorsStatus();
							}
						} while (cVar3 != '\0');
					}
					return;
				}
			}
		}
		LAB_0287fa78:
		ThrowNullReferenceException();
	}

	private void OnDisable()
	{
		bool bVar1;
		int index;
		System_Action_o *__this_00;
		System_Collections_Generic_List_object__o *__this_01;
		MethodInfo *extraout_x1;
		MethodInfo_355700C *method_00;
		Wardraft_Player_PlayerModelRig_o *pWVar2;

		pWVar2 = this.rig;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Inequality(pWVar2,null);
		if (bVar1) {
			pWVar2 = this.rig;
			__this_00 = func_0x02600c80(System_Action_TypeInfo);
			System_Action.ctor(__this_00,this, (longlong)Method_Wardraft_Holster_GunSlots_PlaceItems__);
			if (pWVar2 == null) goto LAB_0287fbc0;
			Wardraft_Player_PlayerModelRig.remove_Solved(pWVar2,__this_00);
		}
		if ((Wardraft_Interaction_HandZones_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		Wardraft_Interaction_HandZones.Unregister(this);
		if ((Wardraft_Holster_GunSlots_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		__this_01 =  Wardraft_Holster_GunSlots.Local;
		if (__this_01 != null) {
			method_00 = 0x0;
			index = FUN_0333e27c(__this_01._items,this,0,__this_01._size, *(undefined8 *) (*(long *)(*(long *)(*(long *)(*(long *)(*(long *)(Method_System_Collections_Generic_List<GunSlots>_Remove__ + 0x20) + 0xc0) + 0xd0) + 0x20) + 0xc0) + 0x158));
			if (-1 < index) {
				System_Collections_Generic_List<object>.RemoveAt(__this_01,index,method_00);
			}
			return;
		}
		LAB_0287fbc0:
		ThrowNullReferenceException();
	}

	private void OnDestroy()
	{
		bool bVar1;
		MethodInfo *method_00;
		Wardraft_Interaction_Grabbable_array *pWVar2;
		Wardraft_Interaction_Grabbable_o *pWVar3;
		ulong uVar4;
		long lVar5;

		uVar4 = 0;
		lVar5 = 0x20;
		do {
			pWVar2 = this.items;
			if (pWVar2 == null) goto LAB_0287fd58;
			if ((uint)pWVar2.Length <= uVar4) goto LAB_0287fd5c;
			pWVar3 = pWVar2[uVar4];
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			method_00 = 0x0;
			bVar1 = UnityEngine_Object.op_Equality(pWVar3,null);
			if (!bVar1) {
				if (this._IsLocal_k__BackingField != false) {
					pWVar2 = this.items;
					if (pWVar2 == null) goto LAB_0287fd58;
					if ((uint)pWVar2.Length <= uVar4) goto LAB_0287fd5c;
					Wardraft_Holster_GunSlots.RestoreLayers(this,pWVar2[uVar4],method_00);
					pWVar2 = this.items;
					if (pWVar2 == null) goto LAB_0287fd58;
					if ((uint)pWVar2.Length <= uVar4) goto LAB_0287fd5c;
					if (pWVar2[uVar4] == null) goto LAB_0287fd58;
					bVar1 = Wardraft_Interaction_Grabbable.get_StowedLocally(pWVar2[uVar4]);
					if (bVar1) {
						pWVar2 = this.items;
						if (pWVar2 == null) goto LAB_0287fd58;
						if ((uint)pWVar2.Length <= uVar4) goto LAB_0287fd5c;
						pWVar3 = pWVar2[uVar4];
						if (pWVar3 == null) goto LAB_0287fd58;
						Wardraft_Interaction_Grabbable.DropFromStow(pWVar3,UnityEngine_Vector3.zeroVector, 0x0);
					}
				}
				pWVar2 = this.items;
				if (pWVar2 == null) {
		LAB_0287fd58:
					ThrowNullReferenceException();
				}
				if ((uint)pWVar2.Length <= uVar4) {
		LAB_0287fd5c:
					ThrowIndexOutOfRangeException();
				}
				pWVar2[uVar4] = 0x0;
				func_0x026009b8((long)pWVar2.m_Items + lVar5 + -0x20,0);
			}
			uVar4 = uVar4 + 1;
			lVar5 = lVar5 + 8;
			if (uVar4 == 2) {
				return;
			}
		} while( true );
	}

	public void SetLocal(HandGrabber left, HandGrabber right)
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_Interaction_HandGrabber_o **ppWVar4;

		ppWVar4 = &this.leftHand;
		*ppWVar4 = left;
		if (iRam0000000006032b30 != 0) {
			puVar1 = (ulong *)(((ulong)ppWVar4 >> 0x12 & 0x7fff) * 8 + 0x5e66b08);
			do {
				cVar2 = '\x01';
				bVar3 = (bool)ExclusiveMonitorPass(puVar1,0x10);
				if (bVar3) {
					*puVar1 = *puVar1 | 1L << ((ulong)ppWVar4 >> 0xc & 0x3f);
					cVar2 = ExclusiveMonitorsStatus();
				}
			} while (cVar2 != '\0');
		}
		return;
	}

	private bool Mine(HandGrabber hand)
	{
		byte bVar1;
		bool bVar2;
		Wardraft_Interaction_HandGrabber_o *pWVar3;

		if (this._IsLocal_k__BackingField != false) {
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = UnityEngine_Object.op_Inequality(hand,null);
			if (bVar2) {
				pWVar3 = this.leftHand;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar2 = UnityEngine_Object.op_Equality(hand,pWVar3);
				if (bVar2) {
					return true;
				}
				pWVar3 = this.rightHand;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if (hand == 0x0 && pWVar3 == null) {
					bVar1 = 1;
				}
				else {
					if (pWVar3 == null) {
						pWVar3 = hand;
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
					}
					else {
						if (hand != null) {
							bVar1 = hand == pWVar3;
							goto LAB_05467224;
						}
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
					}
					bVar1 = FUN_05467298(pWVar3);
					bVar1 = bVar1 ^ 1;
				}
		LAB_05467224:
				return (bool)(bVar1 & 1);
			}
		}
		return false;
	}

	private Quaternion ZoneYaw()
	{
		UnityEngine_Quaternion_o UVar1;
		bool bVar2;
		UnityEngine_Transform_o *__this_00;
		MethodInfo *extraout_x1;
		Wardraft_Player_PlayerModelRig_o *x;
		undefined8 uStack_30;
		undefined8 uStack_28;

		x = this.rig;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar2 = UnityEngine_Object.op_Inequality(x,null);
		if (((!bVar2) || (this = this.rig, this != null)) && (__this_00 = UnityEngine_Component.get_transform(this), __this_00 != null)) {
			UnityEngine_Transform.get_eulerAngles(__this_00);
			uStack_30 = 0;
			uStack_28 = 0;
			if (pcRam0000000005e1ab08 == (code *)0x0) {
				pcRam0000000005e1ab08 = (code *)func_0x026009d0(&UNK_0118a4f9 /* constant table: int[] {1953066581, 1735279993, 778399337, 1952544081} */);
			}
			(*pcRam0000000005e1ab08)(&stack0xffffffffffffffe0,&uStack_30);
			UVar1.z = (float)(undefined4)uStack_28;
			UVar1.w = (float)uStack_28._4_4_;
			UVar1.x = (float)(undefined4)uStack_30;
			UVar1.y = (float)uStack_30._4_4_;
			return UVar1;
		}
		ThrowNullReferenceException();
	}

	private Vector3 HeadCenterWorld()
	{
		bool bVar1;
		Wardraft_Holster_GunSlots_c *method_00;
		Wardraft_Holster_HolsterSettings_o *pWVar2;
		MethodInfo *extraout_x1;
		MethodInfo *method_01;
		Wardraft_Player_PlayerModelRig_o *pWVar3;
		UnityEngine_Transform_o *pUVar4;
		float fVar5;
		float fVar6;
		float fVar7;
		UnityEngine_Vector3_o UVar8;
		UnityEngine_Vector3_o UVar9;
		UnityEngine_Quaternion_o rotation;

		pWVar3 = this.rig;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Inequality(pWVar3,null);
		pUVar4 = 0x0;
		if (bVar1) {
			if (this.rig == null) goto LAB_028806c4;
			pUVar4 = Wardraft_Player_PlayerModelRig.get_HeadSource(this.rig);
		}
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(pUVar4,null);
		if (bVar1) {
			method_00 = Wardraft_Holster_GunSlots_TypeInfo;
			if ((Wardraft_Holster_GunSlots_TypeInfo._2).cctor_finished == 0) {
				method_00 = func_0x02600b6c();
			}
			pWVar2 = Wardraft_Holster_HolsterSettings.Get(method_00);
			if ((pWVar2 == null) || (pUVar4 == null)) {
		LAB_028806c4:
				ThrowNullReferenceException();
			}
			UVar8 = UnityEngine_Transform.TransformPoint(pUVar4,(pWVar2.headCenterOffset).x,(pWVar2.headCenterOffset).y, (pWVar2.headCenterOffset).z);
			fVar7 = UVar8.z;
			fVar6 = UVar8.y;
			fVar5 = UVar8.x;
		}
		else {
			pWVar3 = this.rig;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Inequality(pWVar3,null);
			pWVar3 = this;
			if (((bVar1) && (pWVar3 = this.rig, this.rig == null)) || (pUVar4 = UnityEngine_Component.get_transform(pWVar3), pUVar4 == null)) goto LAB_028806c4;
			UVar8 = UnityEngine_Transform.get_position(pUVar4);
			rotation = Wardraft_Holster_GunSlots.ZoneYaw(this,method_01);
			UVar9 = UnityEngine_Quaternion.op_Multiply(rotation,(UnityEngine_Vector3_o)(ZEXT412(0x3ed70a3d) << 0x20));
			fVar5 = UVar8.x + UVar9.x;
			fVar6 = UVar8.y + UVar9.y;
			fVar7 = UVar8.z + UVar9.z;
		}
		UVar8.y = fVar6;
		UVar8.x = fVar5;
		UVar8.z = fVar7;
		return UVar8;
	}

	public Vector3 ZoneLocal(Vector3 world)
	{
		MethodInfo *method_00;
		float fVar1;
		float fVar2;
		float fVar3;
		float fVar4;
		float fVar5;
		float fVar6;
		float fVar7;
		float fVar8;
		float fVar9;
		float fVar10;
		float fVar11;
		UnityEngine_Vector3_o UVar12;
		UnityEngine_Quaternion_o UVar13;

		UVar13 = Wardraft_Holster_GunSlots.ZoneYaw(this,method);
		UVar13 = UnityEngine_Quaternion.Inverse(UVar13);
		fVar4 = UVar13.w;
		fVar3 = UVar13.z;
		fVar2 = UVar13.y;
		fVar1 = UVar13.x;
		UVar12 = Wardraft_Holster_GunSlots.HeadCenterWorld(this,method_00);
		fVar5 = world.x - UVar12.x;
		fVar6 = world.y - UVar12.y;
		fVar7 = world.z - UVar12.z;
		fVar9 = fVar2 + fVar2;
		fVar10 = fVar3 + fVar3;
		fVar11 = fVar1 * (fVar1 + fVar1);
		fVar8 = fVar4 * (fVar1 + fVar1);
		UVar12.x = fVar7 * (fVar1 * fVar10 + fVar4 * fVar9) + fVar6 * (fVar1 * fVar9 - fVar4 * fVar10) + fVar5 * (1.0 - (fVar2 * fVar9 + fVar3 * fVar10));
		UVar12.y = fVar7 * (fVar2 * fVar10 - fVar8) + fVar5 * (fVar1 * fVar9 + fVar4 * fVar10) + fVar6 * (1.0 - (fVar11 + fVar3 * fVar10));
		UVar12.z = fVar5 * (fVar1 * fVar10 - fVar4 * fVar9) + fVar6 * (fVar2 * fVar10 + fVar8) + fVar7 * (1.0 - (fVar11 + fVar2 * fVar9));
		return UVar12;
	}

	public Vector3 ZoneWorld(Vector3 local)
	{
		MethodInfo *method_00;
		UnityEngine_Vector3_o UVar1;
		UnityEngine_Vector3_o UVar2;
		UnityEngine_Vector3_o UVar3;
		UnityEngine_Quaternion_o rotation;

		UVar1 = Wardraft_Holster_GunSlots.HeadCenterWorld(this,method);
		rotation = Wardraft_Holster_GunSlots.ZoneYaw(this,method_00);
		UVar2 = UnityEngine_Quaternion.op_Multiply(rotation,local);
		UVar3.x = UVar1.x + UVar2.x;
		UVar3.y = UVar1.y + UVar2.y;
		UVar3.z = UVar1.z + UVar2.z;
		return UVar3;
	}

	public static bool InBackArea(Vector3 p)
	{
		bool bVar1;
		Wardraft_Holster_GunSlots_c *method_00;
		Wardraft_Holster_HolsterSettings_o *pWVar2;

		method_00 = Wardraft_Holster_GunSlots_TypeInfo;
		if ((Wardraft_Holster_GunSlots_TypeInfo._2).cctor_finished == 0) {
			method_00 = func_0x02600b6c();
		}
		pWVar2 = Wardraft_Holster_HolsterSettings.Get(method_00);
		if (pWVar2 != null) {
			if ((((-pWVar2.slotZoneBehind < p.z) || (p.z < -pWVar2.slotZoneMaxBack)) || (p.y < -pWVar2.slotZoneBelow)) || (pWVar2.slotZoneAbove < p.y)) {
				bVar1 = false;
			}
			else {
				bVar1 = ABS(p.x) <= pWVar2.slotZoneSideMax;
			}
			return bVar1;
		}
		ThrowNullReferenceException();
	}

	public int ZoneAt(Vector3 handWorld, bool wantOccupied)
	{
		bool bVar1;
		Wardraft_Holster_GunSlots_c *pWVar2;
		Wardraft_Holster_HolsterSettings_o *pWVar3;
		MethodInfo *method_00;
		MethodInfo *extraout_x1;
		Wardraft_Interaction_Grabbable_array *pWVar4;
		uint uVar5;
		Wardraft_Interaction_Grabbable_o *pWVar6;
		float fVar7;
		UnityEngine_Vector3_o p;

		method_00 = (ulong)wantOccupied;
		p = Wardraft_Holster_GunSlots.ZoneLocal(this,handWorld,method_00);
		fVar7 = p.x;
		pWVar2 = Wardraft_Holster_GunSlots_TypeInfo;
		if ((Wardraft_Holster_GunSlots_TypeInfo._2).cctor_finished == 0) {
			pWVar2 = func_0x02600b6c();
		}
		bVar1 = Wardraft_Holster_GunSlots.InBackArea(p,pWVar2);
		if (!bVar1) {
			return -1;
		}
		pWVar4 = this.items;
		if (pWVar4 != null) {
			if ((uint)pWVar4.Length <= (uint)(0.0 <= fVar7)) {
		LAB_02880a28:
				ThrowIndexOutOfRangeException();
			}
			pWVar6 = pWVar4[0.0 <= fVar7];
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Inequality(pWVar6,null);
			if (bVar1 == wantOccupied) {
				return (uint)(0.0 <= fVar7);
			}
			pWVar2 = Wardraft_Holster_GunSlots_TypeInfo;
			if ((Wardraft_Holster_GunSlots_TypeInfo._2).cctor_finished == 0) {
				pWVar2 = func_0x02600b6c();
			}
			pWVar3 = Wardraft_Holster_HolsterSettings.Get(pWVar2);
			if (pWVar3 != null) {
				if (ABS(fVar7) <= pWVar3.slotZoneCenterBand) {
					pWVar4 = this.items;
					if (pWVar4 == null) goto LAB_02880a24;
					uVar5 = (uint)(fVar7 < 0.0);
					if ((uint)pWVar4.Length <= uVar5) goto LAB_02880a28;
					pWVar6 = pWVar4[uVar5];
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar1 = UnityEngine_Object.op_Inequality(pWVar6,null);
					if (bVar1 == wantOccupied) {
						return (uint)(fVar7 < 0.0);
					}
				}
				return -1;
			}
		}
		LAB_02880a24:
		ThrowNullReferenceException();
	}

	public Vector3 ZoneCenterWorld(int slot)
	{
		MethodInfo *method_00;
		undefined4 uVar1;
		UnityEngine_Vector3_o UVar2;
		UnityEngine_Vector3_o UVar3;
		UnityEngine_Vector3_o UVar4;
		UnityEngine_Quaternion_o rotation;

		if (this != null) {
			uVar1 = *(undefined4 *)(&UNK_01156e50 /* constant table: float[] {0.17, -0.17, 0} or int[] {1043207291, -1104276357, 0, 901} */ + (ulong)(slot == 0) * 4);
			UVar2 = Wardraft_Holster_GunSlots.HeadCenterWorld(this,(ulong)(uint)slot);
			rotation = Wardraft_Holster_GunSlots.ZoneYaw(this,method_00);
			UVar3.y = -0.08;
			UVar3.x = (float)uVar1;
			UVar3.z = -0.17;
			UVar3 = UnityEngine_Quaternion.op_Multiply(rotation,UVar3);
			UVar4.x = UVar2.x + UVar3.x;
			UVar4.y = UVar2.y + UVar3.y;
			UVar4.z = UVar2.z + UVar3.z;
			return UVar4;
		}
		ThrowNullReferenceException();
	}

	public Vector3 ShoulderWorld(int slot)
	{
		float fVar1;
		UnityEngine_Vector3_o UVar2;
		bool bVar3;
		Wardraft_Holster_GunSlots_c *method_00;
		Wardraft_Holster_HolsterSettings_o *pWVar4;
		UnityEngine_Transform_o *pUVar5;
		Wardraft_Player_PlayerModelRig_o *x;
		undefined8 unaff_x30;
		float fVar6;
		float fVar7;
		undefined8 unaff_d8;
		float fVar8;
		float fStack_30;
		float fStack_2c;
		float fStack_28;
		undefined4 uStack_24;

		fStack_30 = (float)unaff_d8;
		fStack_2c = (float)((ulong)unaff_d8 >> 0x20);
		fStack_28 = (float)unaff_x30;
		uStack_24 = (undefined4)((ulong)unaff_x30 >> 0x20);
		method_00 = Wardraft_Holster_GunSlots_TypeInfo;
		if ((Wardraft_Holster_GunSlots_TypeInfo._2).cctor_finished == 0) {
			method_00 = func_0x02600b6c();
		}
		pWVar4 = Wardraft_Holster_HolsterSettings.Get(method_00);
		if (pWVar4 != null) {
			fVar6 = (pWVar4.shoulderSoundPoint).x;
			fVar8 = (pWVar4.shoulderSoundPoint).y;
			fVar7 = (pWVar4.shoulderSoundPoint).z;
			x = this.rig;
			fVar1 = -fVar6;
			if (slot != 0) {
				fVar1 = fVar6;
			}
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar3 = UnityEngine_Object.op_Inequality(x,null);
			if (bVar3) {
				if ((this.rig != null) && (pUVar5 = UnityEngine_Component.get_transform(this.rig), pUVar5 != null)) {
					fStack_30 = fVar1;
					fStack_2c = fVar8;
					fStack_28 = fVar7;
					if (pcRam0000000005e1b3c0 == (code *)0x0) {
						pcRam0000000005e1b3c0 = (code *)func_0x026009d0(&UNK_011769b7 /* constant table: int[] {1953066581, 1735279993, 778399337, 1851880020} */,0);
					}
					(*pcRam0000000005e1b3c0)(pUVar5,&fStack_30,&stack0xffffffffffffffc0);
					return (UnityEngine_Vector3_o)ZEXT812(0);
				}
			}
			else {
				pUVar5 = UnityEngine_Component.get_transform(this);
				if (pUVar5 != null) {
					fStack_28 = 0.0;
					fStack_30 = 0.0;
					fStack_2c = 0.0;
					if (pcRam0000000005e1b320 == (code *)0x0) {
						pcRam0000000005e1b320 = (code *)func_0x026009d0(&UNK_0118be61 /* constant table: int[] {1953066581, 1735279993, 778399337, 1851880020} */,0);
					}
					(*pcRam0000000005e1b320)(pUVar5,&fStack_30);
					UVar2.y = fStack_2c;
					UVar2.x = fStack_30;
					UVar2.z = fStack_28;
					return UVar2;
				}
			}
		}
		ThrowNullReferenceException();
	}

	private void TrackRelativeSpeed()
	{
		uint uVar1;
		int iVar2;
		int iVar3;
		bool bVar4;
		bool bVar5;
		int iVar6;
		UnityEngine_Transform_o *__this_00;
		MethodInfo *extraout_x1;
		System_Boolean_array *pSVar7;
		UnityEngine_Vector3_array *pUVar8;
		UnityEngine_Vector3_StaticFields *pUVar9;
		long lVar10;
		ulonglong uVar11;
		ulong uVar12;
		UnityEngine_Object_o *x;
		UnityEngine_Vector3_array *pUVar13;
		float fVar14;
		float fVar15;
		float fVar16;
		float fVar17;
		float fVar18;
		float fVar19;
		float fVar20;
		UnityEngine_Vector3_o UVar21;
		UnityEngine_Vector3_o UVar22;

		UVar21 = Wardraft_Holster_GunSlots.HeadCenterWorld(this,method);
		fVar14 = UnityEngine_Time.get_deltaTime();
		uVar12 = 0;
		bVar5 = true;
		do {
			bVar4 = bVar5;
			lVar10 = 0x48;
			if (!bVar4) {
				lVar10 = 0x50;
			}
			x = *(UnityEngine_Object_o **)((long)&this.klass + lVar10);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar5 = UnityEngine_Object.op_Equality(x,null);
			if (!bVar5) {
				if ((x == null) || (__this_00 = UnityEngine_Component.get_transform(x), __this_00 == null)) goto LAB_02880e28;
				UVar22 = UnityEngine_Transform.get_position(__this_00);
				pSVar7 = this.relInit;
				if (pSVar7 == null) goto LAB_02880e28;
				if ((uint)pSVar7.Length <= uVar12) {
		LAB_02880e2c:
					ThrowIndexOutOfRangeException();
				}
				pUVar13 = this.relHistory;
				uVar1 = this.relIndex;
				fVar18 = UVar22.x - UVar21.x;
				fVar19 = UVar22.y - UVar21.y;
				fVar20 = UVar22.z - UVar21.z;
				if ((pSVar7[uVar12] == false) || (fVar14 <= 0.0)) {
					pUVar9 = UnityEngine_Vector3_TypeInfo.static_fields;
					fVar15 = (pUVar9.zeroVector).x;
					fVar16 = (pUVar9.zeroVector).y;
					fVar17 = (pUVar9.zeroVector).z;
				}
				else {
					pUVar8 = this.lastRel;
					if (pUVar8 == null) goto LAB_02880e28;
					if ((uint)pUVar8.Length <= uVar12) goto LAB_02880e2c;
					fVar15 = (fVar18 - pUVar8[uVar12].x) / fVar14;
					fVar16 = (fVar19 - pUVar8[uVar12].y) / fVar14;
					fVar17 = (fVar20 - pUVar8[uVar12].z) / fVar14;
				}
				if (pUVar13 == null) goto LAB_02880e28;
				if (((uint)pUVar13.bounds.length <= (uint)uVar12) || (uVar11 = pUVar13.bounds[1].length, (uint)uVar11 <= uVar1)) goto LAB_02880e2c;
				lVar10 = (long)(int)uVar1 + uVar11 * (long)(int)(uint)uVar12;
				pUVar13[lVar10].x = fVar15;
				pUVar13[lVar10].y = fVar16;
				pUVar13[lVar10].z = fVar17;
				pUVar13 = this.lastRel;
				if (pUVar13 == null) goto LAB_02880e28;
				if ((uint)pUVar13.Length <= uVar12) goto LAB_02880e2c;
				pUVar13[uVar12].x = fVar18;
				pUVar13[uVar12].y = fVar19;
				pUVar13[uVar12].z = fVar20;
				pSVar7 = this.relInit;
				if (pSVar7 == null) goto LAB_02880e28;
				if ((uint)pSVar7.Length <= uVar12) goto LAB_02880e2c;
				pSVar7[uVar12] = true;
			}
			uVar12 = 1;
			bVar5 = false;
		} while (bVar4);
		if (this.relHistory != null) {
			iVar2 = this.relIndex;
			iVar6 = System_Array.GetLength(this.relHistory,1);
			iVar2 = iVar2 + 1;
			iVar3 = 0;
			if (iVar6 != 0) {
				iVar3 = iVar2 / iVar6;
			}
			this.relIndex = iVar2 - iVar3 * iVar6;
			return;
		}
		LAB_02880e28:
		ThrowNullReferenceException();
	}

	public float RelativeHandSpeed(HandGrabber hand)
	{
		bool bVar1;
		uint uVar2;
		UnityEngine_Vector3_StaticFields *pUVar3;
		UnityEngine_Vector3_array *pUVar4;
		ulong uVar5;
		ulong uVar6;
		long lVar7;
		Wardraft_Interaction_HandGrabber_o *pWVar8;
		long lVar9;
		float fVar10;
		undefined4 uVar11;
		undefined4 uVar12;
		float fVar13;
		float fVar14;
		float fVar15;
		undefined8 uVar16;

		pWVar8 = this.leftHand;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Equality(hand,pWVar8);
		lVar9 = 0;
		if (!bVar1) {
			pWVar8 = this.rightHand;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Equality(hand,pWVar8);
			if (!bVar1) {
				return 0.0;
			}
			lVar9 = 1;
		}
		if (this.relHistory == null) {
		LAB_02881008:
			ThrowNullReferenceException();
		}
		pUVar3 = UnityEngine_Vector3_TypeInfo.static_fields;
		fVar13 = (pUVar3.zeroVector).x;
		uVar16._0_4_ = (pUVar3.zeroVector).y;
		uVar16._4_4_ = (pUVar3.zeroVector).z;
		uVar2 = System_Array.GetLength(this.relHistory,1);
		if (0 < (int)uVar2) {
			pUVar4 = this.relHistory;
			if (pUVar4 == null) goto LAB_02881008;
			uVar5 = 0;
			do {
				lVar7 = uVar5 + lVar9 * uVar6;
				uVar11 = pUVar4[lVar7].y;
				uVar12 = pUVar4[lVar7].z;
				uVar5 = uVar5 + 1;
				fVar13 = fVar13 + pUVar4[lVar7].x;
				uVar16 = CONCAT44((float)((ulong)uVar16 >> 0x20) + (float)uVar12,(float)uVar16 + (float)uVar11);
			} while (uVar2 != uVar5);
		}
		fVar10 = (float)(int)uVar2;
		fVar14 = (float)uVar16 / fVar10;
		fVar15 = (float)((ulong)uVar16 >> 0x20) / fVar10;
		if ((System_Math_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return SQRT((fVar13 / fVar10) * (fVar13 / fVar10) + fVar14 * fVar14 + fVar15 * fVar15);
	}

	public bool TryGrab(HandGrabber hand)
	{
		bool bVar1;
		uint slot;
		UnityEngine_Transform_o *__this_00;
		Wardraft_Holster_GunSlots_c *method_00;
		Wardraft_Holster_HolsterSettings_o *pWVar2;
		MethodInfo *method_01;
		MethodInfo *in_x3;
		Wardraft_Interaction_Grabbable_array *pWVar3;
		Wardraft_Interaction_Grabbable_o *item;
		float amplitude;
		UnityEngine_Vector3_o handWorld;

		bVar1 = Wardraft_Holster_GunSlots.Mine(this,hand,method);
		if (!bVar1) {
			return false;
		}
		if (hand != null) {
			if (hand._Held_k__BackingField != null) {
				return false;
			}
			__this_00 = UnityEngine_Component.get_transform(hand);
			if (__this_00 != null) {
				handWorld = UnityEngine_Transform.get_position(__this_00);
				slot = Wardraft_Holster_GunSlots.ZoneAt(this,handWorld,true,method);
				if ((int)slot < 0) {
					return false;
				}
				pWVar3 = this.items;
				if (pWVar3 != null) {
					if ((uint)pWVar3.Length <= slot) {
		LAB_02881218:
						ThrowIndexOutOfRangeException();
					}
					item = pWVar3[(int)slot];
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar1 = UnityEngine_Object.op_Equality(item,null);
					if (!bVar1) {
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						method_01 = 0x0;
						bVar1 = UnityEngine_Object.op_Equality(hand,null);
						if (!bVar1) {
							if (hand != null) {
								if (hand._Held_k__BackingField != null) {
									return false;
								}
								pWVar3 = this.items;
								if (pWVar3 != null) {
									if ((uint)pWVar3.Length <= slot) goto LAB_02881218;
									pWVar3[(int)slot] = 0x0;
									func_0x026009b8(pWVar3.m_Items + (int)slot,0);
									Wardraft_Holster_GunSlots.RestoreLayers(this,item,method_01);
									if (item != null) {
										Wardraft_Interaction_Grabbable.Draw(item,hand);
										method_00 = Wardraft_Holster_GunSlots_TypeInfo;
										if ((Wardraft_Holster_GunSlots_TypeInfo._2).cctor_finished == 0) {
											method_00 = func_0x02600b6c();
										}
										pWVar2 = Wardraft_Holster_HolsterSettings.Get(method_00);
										if (pWVar2 != null) {
											amplitude = pWVar2.drawAmplitude;
											pWVar2 = Wardraft_Holster_HolsterSettings.Get(pWVar2);
											if (pWVar2 != null) {
												Wardraft_Interaction_HandGrabber.Haptic(hand,amplitude,pWVar2.drawDuration);
												Wardraft_Holster_GunSlots.PlaySound(this,slot,true,in_x3);
												this._Draws_k__BackingField = this._Draws_k__BackingField + 1;
												return true;
											}
										}
									}
								}
							}
							goto LAB_02881214;
						}
					}
					return false;
				}
		LAB_02881214:
				ThrowNullReferenceException();
			}
		}
		ThrowNullReferenceException();
	}

	public bool DrawTo(int slot, HandGrabber hand)
	{
		bool bVar1;
		Wardraft_Holster_GunSlots_c *method_00;
		Wardraft_Holster_HolsterSettings_o *pWVar2;
		MethodInfo *method_01;
		Wardraft_Interaction_Grabbable_array *pWVar3;
		Wardraft_Interaction_Grabbable_o *item;
		float amplitude;

		pWVar3 = this.items;
		if (pWVar3 == null) {
		LAB_02881214:
			ThrowNullReferenceException();
		}
		if ((uint)pWVar3.Length <= (uint)slot) {
		LAB_02881218:
			ThrowIndexOutOfRangeException();
		}
		item = pWVar3[slot];
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Equality(item,null);
		if (!bVar1) {
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			method_01 = 0x0;
			bVar1 = UnityEngine_Object.op_Equality(hand,null);
			if (!bVar1) {
				if (hand != null) {
					if (hand._Held_k__BackingField != null) {
						return false;
					}
					pWVar3 = this.items;
					if (pWVar3 != null) {
						if ((uint)pWVar3.Length <= (uint)slot) goto LAB_02881218;
						pWVar3[slot] = 0x0;
						func_0x026009b8(pWVar3.m_Items + slot,0);
						Wardraft_Holster_GunSlots.RestoreLayers(this,item,method_01);
						if (item != null) {
							Wardraft_Interaction_Grabbable.Draw(item,hand);
							method_00 = Wardraft_Holster_GunSlots_TypeInfo;
							if ((Wardraft_Holster_GunSlots_TypeInfo._2).cctor_finished == 0) {
								method_00 = func_0x02600b6c();
							}
							pWVar2 = Wardraft_Holster_HolsterSettings.Get(method_00);
							if (pWVar2 != null) {
								amplitude = pWVar2.drawAmplitude;
								pWVar2 = Wardraft_Holster_HolsterSettings.Get(pWVar2);
								if (pWVar2 != null) {
									Wardraft_Interaction_HandGrabber.Haptic(hand,amplitude,pWVar2.drawDuration);
									Wardraft_Holster_GunSlots.PlaySound(this,slot,true,method);
									this._Draws_k__BackingField = this._Draws_k__BackingField + 1;
									return true;
								}
							}
						}
					}
				}
				goto LAB_02881214;
			}
		}
		return false;
	}

	[CompilerGenerated]
	public int get_Stows()
	{
		return this._Stows_k__BackingField;
	}

	[CompilerGenerated]
	private void set_Stows(int value)
	{
		this._Stows_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public int get_Draws()
	{
		return this._Draws_k__BackingField;
	}

	[CompilerGenerated]
	private void set_Draws(int value)
	{
		this._Draws_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public int get_SoundsPlayed()
	{
		return this._SoundsPlayed_k__BackingField;
	}

	[CompilerGenerated]
	private void set_SoundsPlayed(int value)
	{
		this._SoundsPlayed_k__BackingField = value;
		return;
	}

	public void PlaySound(int slot, bool draw)
	{
		long lVar1;
		long lVar2;
		bool bVar3;
		Wardraft_Holster_GunSlots_c *method_00;
		Wardraft_Holster_HolsterSettings_o *pWVar4;
		MethodInfo *method_01;
		Wardraft_Audio_SoundSet_o *set;
		UnityEngine_Vector3_o position;

		method_01 = (ulong)draw;
		method_00 = Wardraft_Holster_GunSlots_TypeInfo;
		if ((Wardraft_Holster_GunSlots_TypeInfo._2).cctor_finished == 0) {
			method_00 = func_0x02600b6c();
		}
		pWVar4 = Wardraft_Holster_HolsterSettings.Get(method_00);
		position = Wardraft_Holster_GunSlots.ShoulderWorld(this,slot,method_01);
		if (pWVar4 != null) {
			lVar1 = 0x120;
			if (!draw) {
				lVar1 = 0x110;
			}
			lVar2 = 0x128;
			if (!draw) {
				lVar2 = 0x118;
			}
			set = *(Wardraft_Audio_SoundSet_o **)((long)&pWVar4.klass + lVar2);
			bVar3 = Wardraft_Audio_SfxPool.PlayWithRolloff(*(Wardraft_Audio_SoundSet_o **)((long)&pWVar4.klass + lVar1),position,1.0,1, pWVar4.soundRolloff);
			Wardraft_Audio_SfxPool.PlayWithRolloff(set,position,1.0,1,pWVar4.soundRolloff);
			if (bVar3) {
				this._SoundsPlayed_k__BackingField = this._SoundsPlayed_k__BackingField + 1;
			}
			return;
		}
		ThrowNullReferenceException();
	}

	public bool TryRelease(HandGrabber hand, IHandInteractable held)
	{
		byte bVar1;
		bool bVar2;
		int slot;
		UnityEngine_Transform_o *__this_00;
		Wardraft_Holster_GunSlots_c *method_00;
		Wardraft_Holster_HolsterSettings_o *pWVar3;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *method_01;
		Wardraft_Interaction_IHandInteractable_o *method_02;
		MethodInfo *in_x4;
		float fVar4;
		UnityEngine_Vector3_o handWorld;

		method_02 = held;
		bVar2 = Wardraft_Holster_GunSlots.Mine(this,hand,method_02);
		if ((bVar2) && (held != null)) {
			bVar1 = (Wardraft_Interaction_Grabbable_TypeInfo._2).naturalAligment;
			if ((bVar1 <= (held.klass._2).naturalAligment) && ((held.klass._2).typeHierarchy[(ulong)bVar1 - 1] == Wardraft_Interaction_Grabbable_TypeInfo)) {
				method_01 = extraout_x1;
				if ((Wardraft_Holster_GunSlots_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					method_01 = extraout_x1_00;
				}
				bVar2 = Wardraft_Holster_GunSlots.CanStow(held,method_01);
				if (bVar2) {
					if ((hand != null) && (__this_00 = UnityEngine_Component.get_transform(hand), __this_00 != null)) {
						handWorld = UnityEngine_Transform.get_position(__this_00);
						slot = Wardraft_Holster_GunSlots.ZoneAt(this,handWorld,false,method_02);
						if (slot < 0) {
							return false;
						}
						fVar4 = Wardraft_Holster_GunSlots.RelativeHandSpeed(this,hand,method_02);
						method_00 = Wardraft_Holster_GunSlots_TypeInfo;
						if ((Wardraft_Holster_GunSlots_TypeInfo._2).cctor_finished == 0) {
							method_00 = func_0x02600b6c();
						}
						pWVar3 = Wardraft_Holster_HolsterSettings.Get(method_00);
						if (pWVar3 != null) {
							if (fVar4 <= pWVar3.stowMaxReleaseSpeed) {
								Wardraft_Holster_GunSlots.Stow(this,slot,held,hand,in_x4);
								return true;
							}
							this._HardThrows_k__BackingField = this._HardThrows_k__BackingField + 1;
							return false;
						}
					}
					ThrowNullReferenceException();
				}
			}
		}
		return false;
	}

	[CompilerGenerated]
	public int get_HardThrows()
	{
		return this._HardThrows_k__BackingField;
	}

	[CompilerGenerated]
	private void set_HardThrows(int value)
	{
		this._HardThrows_k__BackingField = value;
		return;
	}

	public static bool CanStow(Grabbable g)
	{
		bool bVar1;
		UnityEngine_Object_o *x;
		MethodInfo *extraout_x1;

		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Inequality(g,null);
		if (bVar1) {
			x =  UnityEngine_Component.GetComponent<object>(g, Method_UnityEngine_Component_GetComponent<Gun>__);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar1 = UnityEngine_Object.op_Inequality(x,null);
			if ((bVar1) && (g._IsAttached_k__BackingField == false)) {
				return g._HeldElsewhere_k__BackingField == false;
			}
		}
		return false;
	}

	public bool Stow(int slot, Grabbable item, HandGrabber hand)
	{
		bool bVar1;
		long lVar2;
		Wardraft_Holster_GunSlots_c *method_00;
		Wardraft_Holster_HolsterSettings_o *pWVar3;
		undefined8 uVar4;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *method_01;
		MethodInfo *method_02;
		MethodInfo *pMVar5;
		Wardraft_Interaction_HandGrabber_o *method_03;
		Wardraft_Interaction_Grabbable_array *pWVar6;
		Wardraft_Interaction_Grabbable_o *x;
		Wardraft_Holster_StowLayout_Shape_array *pWVar7;
		float amplitude;
		Wardraft_Holster_StowLayout_Shape_o WStack_80;

		method_03 = hand;
		if (this._IsLocal_k__BackingField == false) {
			return false;
		}
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Equality(item,null);
		if (bVar1) {
			return false;
		}
		pWVar6 = this.items;
		if (pWVar6 == null) goto LAB_02881804;
		if ((uint)pWVar6.Length <= (uint)slot) {
		LAB_02881808:
			ThrowIndexOutOfRangeException();
		}
		x = pWVar6[slot];
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(x,null);
		if (bVar1) {
			return false;
		}
		pMVar5 = extraout_x1;
		if ((Wardraft_Holster_GunSlots_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			pMVar5 = extraout_x1_00;
		}
		bVar1 = Wardraft_Holster_GunSlots.CanStow(item,pMVar5);
		if (!bVar1) {
			return false;
		}
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(hand,null);
		if (bVar1) {
			if (item == null) goto LAB_02881804;
		}
		else {
			if (item == null) goto LAB_02881804;
			hand = item._Holder_k__BackingField;
		}
		pMVar5 = 0x0;
		Wardraft_Interaction_Grabbable.Stow(item,slot);
		pWVar6 = this.items;
		if (pWVar6 != null) {
			lVar2 = func_0x02600b70(item,(((pWVar6.obj).klass)._1).element_class);
			if (lVar2 == 0) {
				uVar4 = func_0x02600cac();
				FUN_02600b5c(uVar4,0);
			}
			if ((uint)pWVar6.Length <= (uint)slot) goto LAB_02881808;
			pWVar6[slot] = item;
			func_0x026009b8(pWVar6.m_Items + slot,item);
			pWVar7 = this.shapes;
			Wardraft_Holster_StowLayout.Measure(&WStack_80,item,method_01);
			if (pWVar7 != null) {
				if ((uint)pWVar7.Length <= (uint)slot) goto LAB_02881808;
				*(undefined8 *)&pWVar7[slot].gunToCanonical.w = WStack_80._36_8_;
				pWVar7[slot].gunToCanonical.y = WStack_80.gunToCanonical.y;
				pWVar7[slot].gunToCanonical.z = WStack_80.gunToCanonical.z;
				*(undefined8 *)&pWVar7[slot].bounds.m_Center.z = WStack_80.bounds._8_8_;
				pWVar7[slot].bounds.m_Center.x = WStack_80.bounds.m_Center.x;
				pWVar7[slot].bounds.m_Center.y = WStack_80.bounds.m_Center.y;
				pWVar7[slot].gunToCanonical.x = WStack_80.gunToCanonical.x;
				pWVar7[slot].gunToCanonical.y = WStack_80.gunToCanonical.y;
				pWVar7[slot].bounds.m_Extents.y = WStack_80.bounds.m_Extents.y;
				pWVar7[slot].bounds.m_Extents.z = WStack_80.bounds.m_Extents.z;
				Wardraft_Holster_GunSlots.HideFromOwnCamera(this,item,pMVar5);
				Wardraft_Holster_GunSlots.PlaceItems(this,method_02);
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar1 = UnityEngine_Object.op_Inequality(hand,null);
				if (!bVar1) {
		LAB_028817e0:
					Wardraft_Holster_GunSlots.PlaySound(this,slot,false,method_03);
					this._Stows_k__BackingField = this._Stows_k__BackingField + 1;
					return true;
				}
				method_00 = Wardraft_Holster_GunSlots_TypeInfo;
				if ((Wardraft_Holster_GunSlots_TypeInfo._2).cctor_finished == 0) {
					method_00 = func_0x02600b6c();
				}
				pWVar3 = Wardraft_Holster_HolsterSettings.Get(method_00);
				if (pWVar3 != null) {
					amplitude = pWVar3.stowAmplitude;
					pWVar3 = Wardraft_Holster_HolsterSettings.Get(pWVar3);
					if ((pWVar3 != null) && (hand != null)) {
						Wardraft_Interaction_HandGrabber.Haptic(hand,amplitude,pWVar3.stowDuration);
						goto LAB_028817e0;
					}
				}
			}
		}
		LAB_02881804:
		ThrowNullReferenceException();
	}

	public List<Grabbable> DropAll()
	{
		uint uVar1;
		bool bVar2;
		bool bVar3;
		System_Collections_Generic_List_Grabbable__o *__this_00;
		UnityEngine_Transform_o *pathFrom;
		Wardraft_Interaction_Grabbable_o **ppWVar4;
		MethodInfo *extraout_x1;
		Wardraft_Interaction_HandGrabber_o *__;
		MethodInfo *in_x2;
		MethodInfo *pMVar5;
		ulong uVar6;
		Wardraft_Interaction_Grabbable_array *pWVar7;
		Wardraft_Interaction_Grabbable_o *__this_01;

		__this_00 =  func_0x02600c80(System_Collections_Generic_List<Grabbable>_TypeInfo,method);
		System_Collections_Generic_List<object>.ctor(__this_00, Method_System_Collections_Generic_List<Grabbable>__ctor__);
		pathFrom = Wardraft_Weapons_LocalPlayerHead.Get(0x0,__,in_x2);
		uVar6 = 0;
		bVar2 = true;
		do {
			pWVar7 = this.items;
			if (pWVar7 == null) goto LAB_02882754;
			ppWVar4 = pWVar7.m_Items + uVar6;
			__this_01 = *ppWVar4;
			*ppWVar4 = 0x0;
			func_0x026009b8(ppWVar4,0);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pMVar5 = 0x0;
			bVar3 = UnityEngine_Object.op_Equality(__this_01,null);
			if (!bVar3) {
				if (__this_01 == null) goto LAB_02882754;
				bVar3 = Wardraft_Interaction_Grabbable.get_StowedLocally(__this_01);
				if (bVar3) {
					Wardraft_Holster_GunSlots.RestoreLayers(this,__this_01,pMVar5);
					Wardraft_Interaction_Grabbable.DropFromStow(__this_01,UnityEngine_Vector3.zeroVector,pathFrom);
					pMVar5 = Method_System_Collections_Generic_List<Grabbable>_Add__;
					if (__this_00 == null) {
		LAB_02882754:
						ThrowNullReferenceException();
					}
					pWVar7 = __this_00._items;
					__this_00._version = __this_00._version + 1;
					if (pWVar7 == null) goto LAB_02882754;
					uVar1 = __this_00._size;
					if (uVar1 < (uint)pWVar7.Length) {
						__this_00._size = uVar1 + 1;
						pWVar7[(int)uVar1] = __this_01;
						func_0x026009b8(pWVar7.m_Items + (int)uVar1,__this_01);
					}
					else {
						System_Collections_Generic_List<object>.AddWithResize(__this_00, __this_01, *(MethodInfo_3555838 **)(*(long *)(*(long *)(pMVar5 + 0x20) + 0xc0) + 0x70));
					}
				}
			}
			uVar6 = 1;
			bVar3 = !bVar2;
			bVar2 = false;
			if (bVar3) {
				return __this_00;
			}
		} while( true );
	}

	private void Update()
	{
		undefined8 *puVar1;
		bool bVar2;
		Wardraft_Interaction_Grabbable_o *__this_00;
		Wardraft_Holster_GunSlots_c *method_00;
		Wardraft_Holster_HolsterSettings_o *pWVar3;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		Wardraft_Interaction_HandGrabber_o *hand;
		MethodInfo *pMVar4;
		MethodInfo *in_x3;
		Wardraft_Interaction_Grabbable_array *pWVar5;
		System_Boolean_array *pSVar6;
		UnityEngine_Object_o *pUVar7;
		ulong uVar8;
		long lVar9;
		float amplitude;

		if (this._IsLocal_k__BackingField == false) {
			return;
		}
		uVar8 = 0;
		lVar9 = 0x20;
		do {
			pWVar5 = this.items;
			if (pWVar5 == null) goto LAB_028828fc;
			if ((uint)pWVar5.Length <= uVar8) goto LAB_02882900;
			pUVar7 = *(UnityEngine_Object_o **)((long)pWVar5.m_Items + lVar9 + -0x20);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pMVar4 = 0x0;
			bVar2 = UnityEngine_Object.op_Inequality(pUVar7,null);
			if (bVar2) {
				pWVar5 = this.items;
				if (pWVar5 == null) goto LAB_028828fc;
				if ((uint)pWVar5.Length <= uVar8) goto LAB_02882900;
				__this_00 = *(Wardraft_Interaction_Grabbable_o **)((long)pWVar5.m_Items + lVar9 + -0x20);
				if (__this_00 == null) goto LAB_028828fc;
				bVar2 = Wardraft_Interaction_Grabbable.get_StowedLocally(__this_00);
				if (bVar2) goto LAB_02882808;
				pWVar5 = this.items;
				if (pWVar5 == null) goto LAB_028828fc;
				if ((uint)pWVar5.Length <= uVar8) goto LAB_02882900;
				Wardraft_Holster_GunSlots.RestoreLayers(this,*(Wardraft_Interaction_Grabbable_o **) ((long)pWVar5.m_Items + lVar9 + -0x20),pMVar4);
				pWVar5 = this.items;
				if (pWVar5 == null) goto LAB_028828fc;
				if ((uint)pWVar5.Length <= uVar8) goto LAB_02882900;
		LAB_02882898:
				puVar1 = (undefined8 *)((long)pWVar5.m_Items + lVar9 + -0x20);
				*puVar1 = 0;
				func_0x026009b8(puVar1,0);
				pMVar4 = extraout_x1_00;
			}
			else {
		LAB_02882808:
				pWVar5 = this.items;
				if (pWVar5 == null) {
		LAB_028828fc:
					ThrowNullReferenceException();
				}
				if ((uint)pWVar5.Length <= uVar8) {
		LAB_02882900:
					ThrowIndexOutOfRangeException();
				}
				pUVar7 = *(UnityEngine_Object_o **)((long)pWVar5.m_Items + lVar9 + -0x20);
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar2 = UnityEngine_Object.op_Equality(pUVar7,null);
				pMVar4 = extraout_x1;
				if (bVar2) {
					pWVar5 = this.items;
					if (pWVar5 == null) goto LAB_028828fc;
					if ((uint)pWVar5.Length <= uVar8) goto LAB_02882900;
					if (*(long *)((long)pWVar5.m_Items + lVar9 + -0x20) != 0) goto LAB_02882898;
				}
			}
			lVar9 = lVar9 + 8;
			uVar8 = uVar8 + 1;
		} while (lVar9 != 0x30);
		Wardraft_Holster_GunSlots.TrackRelativeSpeed(this,pMVar4);
		Wardraft_Holster_GunSlots.ZoneHint(this,this.leftHand,0,in_x3);
		hand = this.rightHand;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pMVar4 = 0x0;
		bVar2 = UnityEngine_Object.op_Equality(hand,null);
		if (!bVar2) {
			bVar2 = Wardraft_Holster_GunSlots.WouldAct(this,hand,pMVar4);
			if (bVar2) {
				pSVar6 = this.wasInside;
				if (pSVar6 == null) goto LAB_02882a9c;
				if ((uint)pSVar6.Length < 2) goto LAB_02882aa0;
				if (pSVar6[1] == false) {
					if ((Wardraft_Interaction_HandGrabber_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					if ((Wardraft_Interaction_HandGrabber_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					if (Wardraft_Interaction_HandGrabber._InputBlocked_k__BackingField == false) {
						method_00 = Wardraft_Holster_GunSlots_TypeInfo;
						if ((Wardraft_Holster_GunSlots_TypeInfo._2).cctor_finished == 0) {
							method_00 = func_0x02600b6c();
						}
						pWVar3 = Wardraft_Holster_HolsterSettings.Get(method_00);
						if (pWVar3 == null) goto LAB_02882a9c;
						amplitude = pWVar3.slotHintAmplitude;
						pWVar3 = Wardraft_Holster_HolsterSettings.Get(pWVar3);
						if ((pWVar3 == null) || (hand == null)) goto LAB_02882a9c;
						Wardraft_Interaction_HandGrabber.Haptic(hand,amplitude,pWVar3.slotHintDuration);
						this._ZoneTicks_k__BackingField = this._ZoneTicks_k__BackingField + 1;
					}
				}
			}
			pSVar6 = this.wasInside;
			if (pSVar6 == null) {
		LAB_02882a9c:
				ThrowNullReferenceException();
			}
			if ((uint)pSVar6.Length < 2) {
		LAB_02882aa0:
				ThrowIndexOutOfRangeException();
			}
			pSVar6[1] = bVar2;
		}
		return;
	}

	public bool WouldAct(HandGrabber hand)
	{
		byte bVar1;
		bool bVar2;
		int iVar3;
		UnityEngine_Transform_o *pUVar4;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *method_00;
		MethodInfo *method_01;
		Wardraft_Interaction_Grabbable_o *g;
		float fVar5;
		UnityEngine_Vector3_o UVar8;
		float fVar6;
		float fVar7;

		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		method_01 = 0x0;
		bVar2 = UnityEngine_Object.op_Equality(hand,null);
		if (bVar2) goto LAB_02882ba8;
		if (hand == null) {
		LAB_02882bec:
			ThrowNullReferenceException();
		}
		g = hand._Held_k__BackingField;
		if (g == null) {
			pUVar4 = UnityEngine_Component.get_transform(hand);
			if (pUVar4 == null) goto LAB_02882bec;
			UVar8 = UnityEngine_Transform.get_position(pUVar4);
			fVar7 = UVar8.z;
			fVar6 = UVar8.y;
			fVar5 = UVar8.x;
			bVar2 = true;
		LAB_02882bd0:
			UVar8.y = fVar6;
			UVar8.x = fVar5;
			UVar8.z = fVar7;
			iVar3 = Wardraft_Holster_GunSlots.ZoneAt(this,UVar8,bVar2,method_01);
			bVar2 = (bool)((byte)~(byte)((uint)iVar3 >> 0x18) >> 7);
		}
		else {
			bVar1 = (Wardraft_Interaction_Grabbable_TypeInfo._2).naturalAligment;
			if ((bVar1 <= (g.klass._2).naturalAligment) && ((g.klass._2).typeHierarchy[(ulong)bVar1 - 1] == Wardraft_Interaction_Grabbable_TypeInfo)) {
				method_00 = extraout_x1;
				if ((Wardraft_Holster_GunSlots_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					method_00 = extraout_x1_00;
				}
				bVar2 = Wardraft_Holster_GunSlots.CanStow(g,method_00);
				if (bVar2) {
					pUVar4 = UnityEngine_Component.get_transform(hand);
					if (pUVar4 == null) goto LAB_02882bec;
					UVar8 = UnityEngine_Transform.get_position(pUVar4);
					fVar7 = UVar8.z;
					fVar6 = UVar8.y;
					fVar5 = UVar8.x;
					bVar2 = false;
					goto LAB_02882bd0;
				}
			}
		LAB_02882ba8:
			bVar2 = false;
		}
		return bVar2;
	}

	private void ZoneHint(HandGrabber hand, int index)
	{
		bool bVar1;
		Wardraft_Holster_GunSlots_c *method_00;
		Wardraft_Holster_HolsterSettings_o *pWVar2;
		MethodInfo *method_01;
		System_Boolean_array *pSVar3;
		float amplitude;

		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		method_01 = 0x0;
		bVar1 = UnityEngine_Object.op_Equality(hand,null);
		if (!bVar1) {
			bVar1 = Wardraft_Holster_GunSlots.WouldAct(this,hand,method_01);
			if (bVar1) {
				pSVar3 = this.wasInside;
				if (pSVar3 == null) goto LAB_02882a9c;
				if ((uint)pSVar3.Length <= (uint)index) goto LAB_02882aa0;
				if (pSVar3[index] == false) {
					if ((Wardraft_Interaction_HandGrabber_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					if ((Wardraft_Interaction_HandGrabber_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					if (Wardraft_Interaction_HandGrabber._InputBlocked_k__BackingField == false) {
						method_00 = Wardraft_Holster_GunSlots_TypeInfo;
						if ((Wardraft_Holster_GunSlots_TypeInfo._2).cctor_finished == 0) {
							method_00 = func_0x02600b6c();
						}
						pWVar2 = Wardraft_Holster_HolsterSettings.Get(method_00);
						if (pWVar2 == null) goto LAB_02882a9c;
						amplitude = pWVar2.slotHintAmplitude;
						pWVar2 = Wardraft_Holster_HolsterSettings.Get(pWVar2);
						if ((pWVar2 == null) || (hand == null)) goto LAB_02882a9c;
						Wardraft_Interaction_HandGrabber.Haptic(hand,amplitude,pWVar2.slotHintDuration);
						this._ZoneTicks_k__BackingField = this._ZoneTicks_k__BackingField + 1;
					}
				}
			}
			pSVar3 = this.wasInside;
			if (pSVar3 == null) {
		LAB_02882a9c:
				ThrowNullReferenceException();
			}
			if ((uint)pSVar3.Length <= (uint)index) {
		LAB_02882aa0:
				ThrowIndexOutOfRangeException();
			}
			pSVar3[index] = bVar1;
		}
		return;
	}

	private KnifeHolster get_Hip()
	{
		bool bVar1;
		MethodInfo *extraout_x1;
		Wardraft_Holster_KnifeHolster_o **ppWVar2;
		Wardraft_Holster_KnifeHolster_o *pWVar3;

		ppWVar2 = &this.hip;
		pWVar3 = *ppWVar2;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Inequality(pWVar3,null);
		if (bVar1) {
			pWVar3 = *ppWVar2;
		}
		else {
			pWVar3 =  UnityEngine_Component.GetComponent<object>(this,  Method_UnityEngine_Component_GetComponent<KnifeHolster>__);
			this.hip = pWVar3;
			func_0x026009b8(ppWVar2,pWVar3);
		}
		return pWVar3;
	}

	public void ShowStowed(int slot, Grabbable item)
	{
		undefined8 *puVar1;
		bool bVar2;
		Wardraft_Holster_KnifeHolster_o *pWVar3;
		undefined8 uVar4;
		MethodInfo *method_00;
		MethodInfo *extraout_x1;
		MethodInfo *method_01;
		MethodInfo *method_02;
		MethodInfo *method_03;
		Wardraft_Interaction_Grabbable_array *pWVar5;
		UnityEngine_Transform_o *pUVar6;
		Wardraft_Interaction_Grabbable_o *pWVar7;
		UnityEngine_Object_o *x;
		Wardraft_Holster_StowLayout_Shape_array *pWVar8;
		long lVar9;
		long lVar10;
		Wardraft_Holster_StowLayout_Shape_o WStack_80;

		method_00 = (ulong)(uint)slot;
		if (slot == 2) {
			pWVar3 = Wardraft_Holster_GunSlots.get_Hip(this,method_00);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar2 = UnityEngine_Object.op_Inequality(pWVar3,null);
			if (!bVar2) {
				return;
			}
			pWVar3 = Wardraft_Holster_GunSlots.get_Hip(this,method_01);
			if (pWVar3 != null) {
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar2 = UnityEngine_Object.op_Equality(item,null);
				if (bVar2) {
					return;
				}
				pWVar3.stowed = item;
				func_0x026009b8(&pWVar3.stowed,item);
				pUVar6 = pWVar3.sheath;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar2 = UnityEngine_Object.op_Equality(pUVar6,null);
				if (!bVar2) {
					pWVar7 = pWVar3.stowed;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar2 = UnityEngine_Object.op_Equality(pWVar7,null);
					if (!bVar2) {
						pWVar7 = pWVar3.stowed;
						if (pWVar7 != null) {
							if (pWVar7._IsStowed_k__BackingField == false) {
								return;
							}
							pUVar6 = UnityEngine_Component.get_transform(pWVar7);
							if (pWVar3.sheath != null) {
								UnityEngine_Transform.get_position(pWVar3.sheath);
								if ((pWVar3.sheath != null) && (UnityEngine_Transform.get_rotation(pWVar3.sheath), pUVar6 != null)) {
									if (pcRam0000000005e1b380 == (code *)0x0) {
										pcRam0000000005e1b380 = (code *)func_0x026009d0(&UNK_011749d7 /* constant table: int[] {1953066581, 1735279993, 778399337, 1851880020} */,0);
									}
									(*pcRam0000000005e1b380)(pUVar6,&stack0xffffffffffffffd0,&stack0xffffffffffffffc0);
									return;
								}
							}
						}
						ThrowNullReferenceException();
					}
				}
				return;
			}
		}
		else {
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = UnityEngine_Object.op_Equality(item,null);
			if (1 < (uint)slot) {
				return;
			}
			if (bVar2) {
				return;
			}
			pWVar5 = this.items;
			if (pWVar5 != null) {
				if ((uint)pWVar5.Length <= (uint)slot) {
		LAB_02882f58:
					ThrowIndexOutOfRangeException();
				}
				pWVar7 = pWVar5[(uint)slot];
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar2 = UnityEngine_Object.op_Inequality(pWVar7,null);
				if (bVar2) {
					pWVar5 = this.items;
					if (pWVar5 == null) goto LAB_02882eb4;
					if ((uint)pWVar5.Length <= (uint)slot) goto LAB_02882f58;
					pWVar7 = pWVar5[(uint)slot];
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar2 = UnityEngine_Object.op_Inequality(pWVar7,item);
					if (bVar2) {
						pWVar5 = this.items;
						if (pWVar5 == null) goto LAB_02882eb4;
						if ((uint)pWVar5.Length <= (uint)slot) goto LAB_02882f58;
						if (pWVar5[(uint)slot] == null) goto LAB_02882eb4;
						Wardraft_Interaction_Grabbable.HideStowedView(pWVar5[(uint)slot]);
					}
				}
				pWVar5 = this.items;
				if (pWVar5 != null) {
					lVar9 = -2;
					lVar10 = 0x20;
					do {
						if (lVar10 == 0x30) {
							if ((uint)pWVar5.Length <= (uint)slot) goto LAB_02882f58;
							pWVar5[(uint)slot] = item;
							func_0x026009b8(pWVar5.m_Items + (uint)slot,item);
							pWVar8 = this.shapes;
							Wardraft_Holster_StowLayout.Measure(&WStack_80,item,method_02);
							if (pWVar8 != null) {
								if ((uint)slot < (uint)pWVar8.Length) {
									*(undefined8 *)&pWVar8[(uint)slot].gunToCanonical.w = WStack_80._36_8_;
									pWVar8[(uint)slot].gunToCanonical.y = WStack_80.gunToCanonical.y;
									pWVar8[(uint)slot].gunToCanonical.z = WStack_80.gunToCanonical.z;
									*(undefined8 *)&pWVar8[(uint)slot].bounds.m_Center.z = WStack_80.bounds._8_8_;
									pWVar8[(uint)slot].bounds.m_Center.x = WStack_80.bounds.m_Center.x;
									pWVar8[(uint)slot].bounds.m_Center.y = WStack_80.bounds.m_Center.y;
									pWVar8[(uint)slot].gunToCanonical.x = WStack_80.gunToCanonical.x;
									pWVar8[(uint)slot].gunToCanonical.y = WStack_80.gunToCanonical.y;
									pWVar8[(uint)slot].bounds.m_Extents.y = WStack_80.bounds.m_Extents.y;
									pWVar8[(uint)slot].bounds.m_Extents.z = WStack_80.bounds.m_Extents.z;
									Wardraft_Holster_GunSlots.PlaceItems(this,method_03);
									return;
								}
								goto LAB_02882f58;
							}
							break;
						}
						if ((ulong)(uint)pWVar5.Length <= lVar9 + 2U) goto LAB_02882f58;
						x = *(UnityEngine_Object_o **)((long)pWVar5.m_Items + lVar10 + -0x20);
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar2 = UnityEngine_Object.op_Equality(x,item);
						if (bVar2) {
							pWVar5 = this.items;
							if (pWVar5 == null) break;
							if ((ulong)(uint)pWVar5.Length <= lVar9 + 2U) goto LAB_02882f58;
							puVar1 = (undefined8 *)((long)pWVar5.m_Items + lVar10 + -0x20);
							*puVar1 = 0;
							func_0x026009b8(puVar1,0);
						}
						pWVar5 = this.items;
						lVar10 = lVar10 + 8;
						lVar9 = lVar9 + 1;
					} while (pWVar5 != null);
				}
			}
		}
		LAB_02882eb4:
		ThrowNullReferenceException();
	}

	public void ClearStowed(int slot, Grabbable item)
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		bool bVar4;
		Wardraft_Interaction_Grabbable_o **ppWVar5;
		Wardraft_Holster_KnifeHolster_o *pWVar6;
		MethodInfo *method_00;
		MethodInfo *extraout_x1;
		MethodInfo *method_01;
		Wardraft_Interaction_Grabbable_array *pWVar7;
		Wardraft_Interaction_Grabbable_o *pWVar8;
		ulong uVar9;

		method_00 = (ulong)(uint)slot;
		if (slot == 2) {
			pWVar6 = Wardraft_Holster_GunSlots.get_Hip(this,method_00);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar4 = UnityEngine_Object.op_Inequality(pWVar6,null);
			if (bVar4) {
				pWVar6 = Wardraft_Holster_GunSlots.get_Hip(this,method_01);
				if (pWVar6 != null) {
					ppWVar5 = &pWVar6.stowed;
					pWVar8 = *ppWVar5;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar4 = UnityEngine_Object.op_Equality(pWVar8,item);
					if (!bVar4) {
						return;
					}
					*ppWVar5 = 0x0;
		code_r0x026009b8:
					if (iRam0000000006032b30 != 0) {
						puVar1 = (ulong *)(((ulong)ppWVar5 >> 0x12 & 0x7fff) * 8 + 0x5e66b08);
						do {
							cVar2 = '\x01';
							bVar4 = (bool)ExclusiveMonitorPass(puVar1,0x10);
							if (bVar4) {
								*puVar1 = *puVar1 | 1L << ((ulong)ppWVar5 >> 0xc & 0x3f);
								cVar2 = ExclusiveMonitorsStatus();
							}
						} while (cVar2 != '\0');
					}
					return;
				}
		LAB_02883138:
				ThrowNullReferenceException();
			}
		}
		else {
			uVar9 = 0;
			bVar4 = true;
			do {
				bVar3 = bVar4;
				pWVar7 = this.items;
				if (pWVar7 == null) goto LAB_02883138;
				if ((uint)pWVar7.Length <= uVar9) {
		LAB_0288313c:
					ThrowIndexOutOfRangeException();
				}
				pWVar8 = pWVar7[uVar9];
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar4 = UnityEngine_Object.op_Equality(pWVar8,item);
				if (bVar4) {
					pWVar7 = this.items;
					if (pWVar7 == null) goto LAB_02883138;
					if ((uint)pWVar7.Length <= uVar9) goto LAB_0288313c;
					ppWVar5 = pWVar7.m_Items + uVar9;
					*ppWVar5 = 0x0;
					goto code_r0x026009b8;
				}
				uVar9 = 1;
				bVar4 = false;
			} while (bVar3);
		}
		return;
	}

	public void PlayStowSound(int slot, bool draw)
	{
		long lVar1;
		float volumeScale;
		bool bVar2;
		Wardraft_Holster_KnifeHolster_o *pWVar3;
		Wardraft_Weapons_KnifeSettings_o *pWVar4;
		Wardraft_Holster_HolsterSettings_o *pWVar5;
		MethodInfo *method_00;
		MethodInfo *extraout_x1;
		MethodInfo *method_01;
		MethodInfo *method_02;
		MethodInfo *method_03;
		Wardraft_Audio_SoundSet_o *pWVar6;
		UnityEngine_Vector3_o UVar7;

		method_00 = (ulong)(uint)slot;
		if (slot == 2) {
			pWVar3 = Wardraft_Holster_GunSlots.get_Hip(this,method_00);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar2 = UnityEngine_Object.op_Inequality(pWVar3,null);
			if (bVar2) {
				pWVar3 = Wardraft_Holster_GunSlots.get_Hip(this,method_01);
				if ((Wardraft_Holster_KnifeHolster_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pWVar4 = Wardraft_Weapons_KnifeSettings.Get();
				if (pWVar4 != null) {
					pWVar6 = pWVar4.sheathSound;
					UVar7 = Wardraft_Holster_KnifeHolster.get_HipWorld(pWVar3,method_02);
					volumeScale = 1.0;
					if (!draw) {
						volumeScale = 0.9;
					}
					if ((Wardraft_Holster_KnifeHolster_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pWVar4 = Wardraft_Weapons_KnifeSettings.Get();
					if (pWVar4 != null) {
						bVar2 = Wardraft_Audio_SfxPool.PlayWithRolloff(pWVar6,UVar7,volumeScale,1,pWVar4.soundRolloff);
						pWVar5 = Wardraft_Holster_HolsterSettings.Get((ulong)bVar2);
						if (pWVar5 != null) {
							lVar1 = 0x128;
							if (!draw) {
								lVar1 = 0x118;
							}
							pWVar6 = *(Wardraft_Audio_SoundSet_o **)((long)&pWVar5.klass + lVar1);
							UVar7 = Wardraft_Holster_KnifeHolster.get_HipWorld(pWVar3,method_03);
							if ((Wardraft_Holster_KnifeHolster_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							pWVar4 = Wardraft_Weapons_KnifeSettings.Get();
							if (pWVar4 != null) {
								Wardraft_Audio_SfxPool.PlayWithRolloff(pWVar6,UVar7,0.8,1,pWVar4.soundRolloff);
								if (draw) {
									pWVar3._Draws_k__BackingField = pWVar3._Draws_k__BackingField + 1;
								}
								else {
									pWVar3._Stows_k__BackingField = pWVar3._Stows_k__BackingField + 1;
								}
								return;
							}
						}
					}
				}
				ThrowNullReferenceException();
			}
		}
		else if ((uint)slot < 2) {
			Wardraft_Holster_GunSlots.PlaySound(this,slot,draw,method);
			if (draw) {
				this._Draws_k__BackingField = this._Draws_k__BackingField + 1;
			}
			else {
				this._Stows_k__BackingField = this._Stows_k__BackingField + 1;
			}
		}
		return;
	}

	public bool TryGetPlacement(int slot, out StowLayout.Placement placement)
	{
		bool bVar1;
		MethodInfo *method_00;
		Wardraft_Interaction_Grabbable_array *pWVar2;
		Wardraft_Interaction_Grabbable_o *x;
		Wardraft_Holster_StowLayout_Placement_o WStack_68;

		(placement.max).z = 0.0;
		*(undefined8 *)&(placement.rotation).w = 0;
		(placement.rotation).y = 0.0;
		(placement.rotation).z = 0.0;
		(placement.max).x = 0.0;
		(placement.max).y = 0.0;
		(placement.min).y = 0.0;
		(placement.min).z = 0.0;
		*(undefined8 *)&(placement.position).z = 0;
		(placement.position).x = 0.0;
		(placement.position).y = 0.0;
		pWVar2 = this.items;
		if (pWVar2 != null) {
			if ((uint)slot < (uint)pWVar2.Length) {
				x = pWVar2[slot];
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				method_00 = 0x0;
				bVar1 = UnityEngine_Object.op_Equality(x,null);
				if (!bVar1) {
					Wardraft_Holster_GunSlots.Placement(&WStack_68,this,slot,method_00);
					(placement.max).z = WStack_68.max.z;
					*(undefined8 *)&(placement.rotation).w = WStack_68._24_8_;
					(placement.rotation).y = WStack_68.rotation.y;
					(placement.rotation).z = WStack_68.rotation.z;
					(placement.max).x = WStack_68.max.x;
					(placement.max).y = WStack_68.max.y;
					(placement.min).y = WStack_68.min.y;
					(placement.min).z = WStack_68.min.z;
					*(undefined8 *)&(placement.position).z = WStack_68._8_8_;
					(placement.position).x = WStack_68.position.x;
					(placement.position).y = WStack_68.position.y;
				}
				return (bool)(~bVar1 & 1);
			}
			ThrowIndexOutOfRangeException();
		}
		ThrowNullReferenceException();
	}

	private StowLayout.Placement Placement(int slot)
	{
		float fVar1;
		float fVar2;
		float fVar3;
		float fVar4;
		bool bVar5;
		Wardraft_Holster_GunSlots_c *method_00;
		Wardraft_Holster_HolsterSettings_o *pWVar6;
		MethodInfo *method_01;
		Wardraft_Holster_StowLayout_Shape_array *pWVar7;
		Wardraft_Interaction_Grabbable_array *pWVar8;
		Wardraft_Interaction_Grabbable_o *x;
		UnityEngine_Vector3_o *pUVar9;
		undefined4 uVar10;
		undefined4 uVar11;
		undefined8 uVar12;
		undefined4 uVar13;
		undefined4 uVar14;
		undefined4 uVar16;
		undefined4 uVar17;
		undefined8 uVar15;
		undefined4 uVar18;
		undefined4 uVar19;
		undefined4 uVar20;
		undefined8 uVar21;
		float fVar22;
		float fVar23;
		undefined8 uVar24;
		Wardraft_Holster_StowLayout_Shape_o WStack_190;
		Wardraft_Holster_StowLayout_Shape_o WStack_160;
		Wardraft_Holster_StowLayout_Shape_o WStack_130;
		Wardraft_Holster_StowLayout_Placement_o WStack_f8;
		UnityEngine_Vector3_o aUStack_c0 [2];
		float fStack_a8;
		UnityEngine_Vector3_o aUStack_a0 [2];
		float fStack_88;

		pWVar7 = this.shapes;
		if (pWVar7 == null) goto LAB_0288378c;
		if ((int)pWVar7.Length == 0) goto LAB_02883790;
		WStack_130._36_8_ = *(undefined8 *)&pWVar7[0].gunToCanonical.w;
		uVar10 = pWVar7[0].gunToCanonical.z;
		WStack_130.bounds._8_8_ = *(undefined8 *)&pWVar7[0].bounds.m_Center.z;
		WStack_130.bounds.m_Center.x = pWVar7[0].bounds.m_Center.x;
		WStack_130.bounds.m_Center.y = pWVar7[0].bounds.m_Center.y;
		uVar13 = pWVar7[0].gunToCanonical.x;
		uVar16 = pWVar7[0].gunToCanonical.y;
		WStack_130.bounds.m_Extents.y = pWVar7[0].bounds.m_Extents.y;
		WStack_130.bounds.m_Extents.z = pWVar7[0].bounds.m_Extents.z;
		WStack_130.gunToCanonical.x = (float)uVar13;
		WStack_130.gunToCanonical.y = (float)uVar16;
		WStack_130.gunToCanonical.z = (float)uVar10;
		Wardraft_Holster_StowLayout.Place(&WStack_f8,&WStack_130,0,0.0,method);
		uVar15 = WStack_f8.max._4_8_;
		fVar2 = WStack_f8.max.x;
		uVar12 = WStack_f8.min._4_8_;
		fVar1 = WStack_f8.min.x;
		aUStack_a0[0].x = WStack_f8.position.x;
		aUStack_a0[0].y = WStack_f8.position.y;
		aUStack_a0[1].z = WStack_f8.rotation.z;
		fStack_88 = WStack_f8.rotation.w;
		if (slot == 0) {
			pUVar9 = aUStack_a0;
			uVar21 = WStack_f8.min._4_8_;
			uVar24 = WStack_f8.max._4_8_;
			fVar22 = WStack_f8.min.x;
			fVar23 = WStack_f8.max.x;
			goto LAB_02883744;
		}
		pWVar7 = this.shapes;
		if (pWVar7 != null) {
			if (1 < (uint)pWVar7.Length) {
				WStack_160._36_8_ = *(undefined8 *)&pWVar7[1].gunToCanonical.w;
				uVar11 = pWVar7[1].gunToCanonical.z;
				uVar14 = pWVar7[1].gunToCanonical.x;
				uVar17 = pWVar7[1].gunToCanonical.y;
				WStack_160.bounds.m_Extents.y = pWVar7[1].bounds.m_Extents.y;
				WStack_160.bounds.m_Extents.z = pWVar7[1].bounds.m_Extents.z;
				WStack_160.bounds._8_8_ = *(undefined8 *)&pWVar7[1].bounds.m_Center.z;
				WStack_160.bounds.m_Center.x = pWVar7[1].bounds.m_Center.x;
				WStack_160.bounds.m_Center.y = pWVar7[1].bounds.m_Center.y;
				WStack_160.gunToCanonical.x = (float)uVar14;
				WStack_160.gunToCanonical.y = (float)uVar17;
				WStack_160.gunToCanonical.z = (float)uVar11;
				Wardraft_Holster_StowLayout.Place(&WStack_f8,&WStack_160,1,0.0,method);
				uVar24 = WStack_f8.max._4_8_;
				fVar23 = WStack_f8.max.x;
				uVar21 = WStack_f8.min._4_8_;
				fVar22 = WStack_f8.min.x;
				aUStack_c0[0].x = WStack_f8.position.x;
				aUStack_c0[0].y = WStack_f8.position.y;
				aUStack_c0[1].z = WStack_f8.rotation.z;
				fStack_a8 = WStack_f8.rotation.w;
				pWVar8 = this.items;
				if (pWVar8 == null) goto LAB_0288378c;
				if ((int)pWVar8.Length != 0) {
					x = pWVar8[0];
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					method_01 = 0x0;
					pUVar9 = aUStack_c0;
					bVar5 = UnityEngine_Object.op_Inequality(x,null);
					if ((float)uVar21 < (float)uVar15) {
						if (((((float)uVar12 < (float)uVar24) && (fVar22 < fVar2)) && (fVar1 < fVar23)) && (bVar5)) {
							method_00 = Wardraft_Holster_GunSlots_TypeInfo;
							if ((Wardraft_Holster_GunSlots_TypeInfo._2).cctor_finished == 0) {
								method_00 = func_0x02600b6c();
							}
							pWVar6 = Wardraft_Holster_HolsterSettings.Get(method_00);
							if ((pWVar6 == null) || (pWVar7 = this.shapes, pWVar7 == null)) goto LAB_0288378c;
							if ((uint)pWVar7.Length < 2) goto LAB_02883790;
							WStack_190.bounds._8_8_ = *(undefined8 *)&pWVar7[1].bounds.m_Center.z;
							WStack_190.bounds.m_Center.x = pWVar7[1].bounds.m_Center.x;
							WStack_190.bounds.m_Center.y = pWVar7[1].bounds.m_Center.y;
							WStack_190._36_8_ = *(undefined8 *)&pWVar7[1].gunToCanonical.w;
							uVar18 = pWVar7[1].gunToCanonical.z;
							uVar19 = pWVar7[1].gunToCanonical.x;
							uVar20 = pWVar7[1].gunToCanonical.y;
							WStack_190.bounds.m_Extents.y = pWVar7[1].bounds.m_Extents.y;
							WStack_190.bounds.m_Extents.z = pWVar7[1].bounds.m_Extents.z;
							pUVar9 = aUStack_c0;
							WStack_190.gunToCanonical.x = (float)uVar19;
							WStack_190.gunToCanonical.y = (float)uVar20;
							WStack_190.gunToCanonical.z = (float)uVar18;
							Wardraft_Holster_StowLayout.Place(&WStack_f8,&WStack_190,1, (SUB84(uVar24,4) - SUB84(uVar12,4)) + pWVar6.layerGap,method_01);
							aUStack_c0[0].x = WStack_f8.position.x;
							aUStack_c0[0].y = WStack_f8.position.y;
							aUStack_c0[1].z = WStack_f8.rotation.z;
							fStack_a8 = WStack_f8.rotation.w;
							uVar21 = WStack_f8.min._4_8_;
							uVar24 = WStack_f8.max._4_8_;
							fVar22 = WStack_f8.min.x;
							fVar23 = WStack_f8.max.x;
						}
					}
		LAB_02883744:
					uVar12 = *(undefined8 *)&pUVar9.z;
					fVar3 = pUVar9.x;
					fVar4 = pUVar9.y;
					uVar15 = *(undefined8 *)&pUVar9[1].z;
					fVar1 = pUVar9[1].x;
					fVar2 = pUVar9[1].y;
					(__return_storage_ptr__.min).x = fVar22;
					(__return_storage_ptr__.min).y = (float)uVar21;
					(__return_storage_ptr__.min).z = SUB84(uVar21,4);
					(__return_storage_ptr__.max).x = fVar23;
					(__return_storage_ptr__.rotation).z = (float)(int)uVar15;
					(__return_storage_ptr__.rotation).w = (float)(int)((ulong)uVar15 >> 0x20);
					(__return_storage_ptr__.rotation).x = fVar1;
					(__return_storage_ptr__.rotation).y = fVar2;
					*(undefined8 *)&(__return_storage_ptr__.position).z = uVar12;
					(__return_storage_ptr__.position).x = fVar3;
					(__return_storage_ptr__.position).y = fVar4;
					(__return_storage_ptr__.max).y = (float)uVar24;
					(__return_storage_ptr__.max).z = SUB84(uVar24,4);
					return;
				}
			}
		LAB_02883790:
			ThrowIndexOutOfRangeException();
		}
		LAB_0288378c:
		ThrowNullReferenceException();
	}

	private void PlaceItems()
	{
		bool bVar1;
		float fVar2;
		float fVar3;
		float fVar4;
		float fVar5;
		bool bVar6;
		UnityEngine_Transform_o *__this_00;
		UnityEngine_Transform_o *__this_01;
		MethodInfo *extraout_x1;
		MethodInfo *method_00;
		Wardraft_Interaction_Grabbable_array *pWVar7;
		Wardraft_Player_PlayerModelRig_o *x;
		ulong uVar8;
		Wardraft_Interaction_Grabbable_o *x_00;
		float fVar9;
		float fVar10;
		float fVar11;
		float fVar12;
		UnityEngine_Vector3_o position;
		UnityEngine_Quaternion_o UVar13;
		Wardraft_Holster_StowLayout_Placement_o WStack_a8;

		x = this.rig;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar6 = UnityEngine_Object.op_Equality(x,null);
		if (!bVar6) {
			if (this.rig == null) {
		LAB_02882564:
				ThrowNullReferenceException();
			}
			__this_00 = UnityEngine_Component.get_transform(this.rig);
			uVar8 = 0;
			bVar6 = true;
			do {
				bVar1 = bVar6;
				pWVar7 = this.items;
				if (pWVar7 == null) goto LAB_02882564;
				x_00 = pWVar7[uVar8];
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				method_00 = 0x0;
				bVar6 = UnityEngine_Object.op_Equality(x_00,null);
				if (!bVar6) {
					if (x_00 == null) goto LAB_02882564;
					if (x_00._IsStowed_k__BackingField != false) {
						Wardraft_Holster_GunSlots.Placement(&WStack_a8,this,(int)uVar8,method_00);
						fVar5 = WStack_a8.rotation.w;
						fVar4 = WStack_a8.rotation.z;
						fVar3 = WStack_a8.rotation.y;
						fVar2 = WStack_a8.rotation.x;
						fVar11 = WStack_a8.position.z;
						fVar10 = WStack_a8.position.y;
						fVar9 = WStack_a8.position.x;
						__this_01 = UnityEngine_Component.get_transform(x_00);
						if (__this_00 == null) goto LAB_02882564;
						position = UnityEngine_Transform.TransformPoint(__this_00,fVar9,fVar10,fVar11);
						UVar13 = UnityEngine_Transform.get_rotation(__this_00);
						fVar12 = UVar13.w;
						fVar11 = UVar13.z;
						fVar10 = UVar13.y;
						fVar9 = UVar13.x;
						if (__this_01 == null) goto LAB_02882564;
						UVar13.w = ((fVar5 * fVar12 - fVar2 * fVar9) - fVar3 * fVar10) - fVar4 * fVar11;
						UVar13.z = (fVar3 * fVar9 + fVar4 * fVar12 + fVar5 * fVar11) - fVar2 * fVar10;
						UVar13.y = (fVar2 * fVar11 + fVar3 * fVar12 + fVar5 * fVar10) - fVar4 * fVar9;
						UVar13.x = (fVar4 * fVar10 + fVar2 * fVar12 + fVar5 * fVar9) - fVar3 * fVar11;
						UnityEngine_Transform.SetPositionAndRotation(__this_01,position,UVar13);
					}
				}
				uVar8 = 1;
				bVar6 = false;
			} while (bVar1);
		}
		return;
	}

	private void HideFromOwnCamera(Grabbable item)
	{
		uint uVar1;
		bool bVar2;
		int value;
		int value_00;
		System_Object_array *pSVar3;
		UnityEngine_Transform_o *__this_00;
		UnityEngine_GameObject_o *pUVar4;
		System_Collections_Generic_Dictionary_Transform__int__o *__this_01;
		uint uVar5;

		value = UnityEngine_LayerMask.NameToLayer("FirstPersonHidden");
		if (-1 < value) {
			if ((item == null) || (pSVar3 = UnityEngine_Component.GetComponentsInChildren<object>(item,true,  Method_UnityEngine_Component_GetComponentsInChildren<Renderer>__), pSVar3 == null)) {
		LAB_02882354:
				ThrowNullReferenceException();
			}
			uVar1 = (uint)pSVar3.Length;
			if (0 < (int)uVar1) {
				uVar5 = 0;
				do {
					if (pSVar3[(int)uVar5] == null) goto LAB_02882354;
					__this_00 = UnityEngine_Component.get_transform(pSVar3[(int)uVar5]);
					if (this.savedLayers == null) goto LAB_02882354;
					bVar2 = System_Collections_Generic_Dictionary<object,_int>.ContainsKey( this.savedLayers,__this_00,  Method_System_Collections_Generic_Dictionary<Transform,_int>_ContainsKey__);
					if (bVar2) {
						if (__this_00 == null) goto LAB_02882354;
					}
					else {
						if (__this_00 == null) goto LAB_02882354;
						__this_01 = this.savedLayers;
						pUVar4 = UnityEngine_Component.get_gameObject(__this_00);
						if ((pUVar4 == null) || (value_00 = UnityEngine_GameObject.get_layer(pUVar4), __this_01 == null)) goto LAB_02882354;
						System_Collections_Generic_Dictionary<object,_int>.set_Item(__this_01, __this_00,value_00,  Method_System_Collections_Generic_Dictionary<Transform,_int>_set_Item__);
					}
					pUVar4 = UnityEngine_Component.get_gameObject(__this_00);
					if (pUVar4 == null) goto LAB_02882354;
					UnityEngine_GameObject.set_layer(pUVar4,value);
					uVar1 = (uint)pSVar3.Length;
					uVar5 = uVar5 + 1;
				} while ((int)uVar5 < (int)uVar1);
			}
		}
		return;
	}

	private void RestoreLayers(Grabbable item)
	{
		uint uVar1;
		MethodInfo *pMVar2;
		Il2CppObject *x;
		bool bVar3;
		bool bVar4;
		int iVar5;
		System_Object_array *pSVar6;
		UnityEngine_Transform_o *__this_00;
		UnityEngine_GameObject_o *__this_01;
		System_Collections_Generic_List_object__o *__this_02;
		uint uVar8;
		System_Collections_Generic_Dictionary_Enumerator_TKey__TValue__o SStack_b0;
		System_Collections_Generic_List_Enumerator_T__o SStack_88;
		System_Collections_Generic_Dictionary_Enumerator_TKey__TValue__o SStack_70;
		int iStack_44;
		System_Object_array *pSVar7;

		iStack_44 = 0;
		SStack_70._getEnumeratorRetType = 0;
		SStack_70._36_4_ = 0;
		SStack_70._version = 0;
		SStack_70._index = 0;
		SStack_70._dictionary = 0x0;
		SStack_70._current.value = 0x0;
		SStack_70._current.key = 0x0;
		SStack_88._list = 0x0;
		SStack_88._index = 0;
		SStack_88._version = 0;
		SStack_88._current = 0x0;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar3 = UnityEngine_Object.op_Equality(item,null);
		if (bVar3) {
			return;
		}
		if ((item != null) && (pSVar6 = UnityEngine_Component.GetComponentsInChildren<object>(item,true,  Method_UnityEngine_Component_GetComponentsInChildren<Renderer>__), pSVar6 != null)) {
			uVar1 = (uint)pSVar6.Length;
			if (0 < (int)uVar1) {
				uVar8 = 0;
				pSVar7 = pSVar6;
				do {
					if (uVar1 <= uVar8) {
						ThrowIndexOutOfRangeException(pSVar7);
					}
					if (pSVar6[(int)uVar8] == null) goto LAB_02880118;
					__this_00 = UnityEngine_Component.get_transform(pSVar6[(int)uVar8]);
					if (this.savedLayers == null) goto LAB_02880118;
					bVar4 = System_Collections_Generic_Dictionary<object,_int>.TryGetValue( this.savedLayers,__this_00,&iStack_44,  Method_System_Collections_Generic_Dictionary<Transform,_int>_TryGetValue__);
					bVar3 = false;
					if (bVar4) {
						if ((__this_00 == null) || (__this_01 = UnityEngine_Component.get_gameObject(__this_00), __this_01 == null)) goto LAB_02880118;
						UnityEngine_GameObject.set_layer(__this_01,iStack_44);
						if (this.savedLayers == null) goto LAB_02880118;
						bVar3 = System_Collections_Generic_Dictionary<object,_int>.Remove( this.savedLayers,__this_00,  Method_System_Collections_Generic_Dictionary<Transform,_int>_Remove__);
					}
					pSVar7 = (ulong)bVar3;
					uVar1 = (uint)pSVar6.Length;
					uVar8 = uVar8 + 1;
				} while ((int)uVar8 < (int)uVar1);
			}
			if (this.savedLayers != null) {
				iVar5 = System_Collections_Generic_Dictionary<object,_int>.get_Count(this.savedLayers, Method_System_Collections_Generic_Dictionary<Transform,_int>_get_Count__);
				if (iVar5 < 0x41) {
					return;
				}
				__this_02 =  func_0x02600c80(System_Collections_Generic_List<Transform>_TypeInfo);
				System_Collections_Generic_List<object>.ctor(__this_02, Method_System_Collections_Generic_List<Transform>__ctor__);
				if (this.savedLayers != null) {
					System_Collections_Generic_Dictionary<object,_int>.GetEnumerator(&SStack_b0, this.savedLayers,  Method_System_Collections_Generic_Dictionary<Transform,_int>_GetEnumerator__);
					SStack_70._version = SStack_b0._version;
					SStack_70._index = SStack_b0._index;
					SStack_70._dictionary = SStack_b0._dictionary;
					SStack_70._current.value = SStack_b0._current.value;
					SStack_70._current.key = SStack_b0._current.key;
					SStack_70._getEnumeratorRetType = SStack_b0._getEnumeratorRetType;
					SStack_70._36_4_ = SStack_b0._36_4_;
					while (bVar3 = System_Collections_Generic_Dictionary_Enumerator<object,_int>.MoveNext(&SStack_70,  Method_System_Collections_Generic_Dictionary_Enumerator<Transform,_int>_MoveNext__), x = SStack_70._current.key, bVar3) {
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar3 = UnityEngine_Object.op_Equality(x,null);
						pMVar2 = Method_System_Collections_Generic_List<Transform>_Add__;
						if (bVar3) {
							pSVar6 = __this_02._items;
							__this_02._version = __this_02._version + 1;
							uVar1 = __this_02._size;
							if (uVar1 < (uint)pSVar6.Length) {
								__this_02._size = uVar1 + 1;
								pSVar6[(int)uVar1] = x;
								func_0x026009b8(pSVar6.m_Items + (int)uVar1,x);
							}
							else {
								System_Collections_Generic_List<object>.AddWithResize(__this_02,x, *(MethodInfo_3555838 **)(*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70));
							}
						}
					}
					System_Collections_Generic_Dictionary_Enumerator<object,_int>.Dispose(&SStack_70,  Method_System_Collections_Generic_Dictionary_Enumerator<Transform,_int>_Dispose__);
					if (__this_02 != null) {
						System_Collections_Generic_List<object>.GetEnumerator(&SStack_88,__this_02,  Method_System_Collections_Generic_List<Transform>_GetEnumerator__);
						while( true ) {
							bVar3 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_88,  Method_System_Collections_Generic_List_Enumerator<Transform>_MoveNext__);
							if (!bVar3) {
								System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_88,  Method_System_Collections_Generic_List_Enumerator<Transform>_Dispose__);
								return;
							}
							if (this.savedLayers == null) break;
							System_Collections_Generic_Dictionary<object,_int>.Remove(this.savedLayers, SStack_88._current,  Method_System_Collections_Generic_Dictionary<Transform,_int>_Remove__);
						}
						ThrowNullReferenceException();
					}
				}
			}
		}
		LAB_02880118:
		ThrowNullReferenceException();
	}

	public static bool IsLeft(HandGrabber h)
	{
		bool bVar1;
		MethodInfo *extraout_x1;

		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Inequality(h,null);
		if (bVar1) {
			bVar1 = h.handNode == 4;
		}
		else {
			bVar1 = false;
		}
		return bVar1;
	}

	public void .ctor()
	{
		Wardraft_Interaction_Grabbable_array *pWVar1;
		Wardraft_Holster_StowLayout_Shape_array *pWVar2;
		System_Collections_Generic_Dictionary_Transform__int__o *__this_00;
		System_Boolean_array *pSVar3;
		UnityEngine_Vector3_array *pUVar4;
		undefined8 uStack_60;
		undefined8 uStack_58;

		pWVar1 =  func_0x02600adc(Wardraft_Interaction_Grabbable___TypeInfo,2);
		this.items = pWVar1;
		func_0x026009b8();
		pWVar2 =  func_0x02600adc(Wardraft_Holster_StowLayout_Shape___TypeInfo,2);
		this.shapes = pWVar2;
		func_0x026009b8();
		__this_00 =  func_0x02600c80(System_Collections_Generic_Dictionary<Transform,_int>_TypeInfo);
		System_Collections_Generic_Dictionary<object,_int>.ctor(__this_00,  Method_System_Collections_Generic_Dictionary<Transform,_int>__ctor__);
		this.savedLayers = __this_00;
		func_0x026009b8(&this.savedLayers,__this_00);
		pSVar3 = func_0x02600adc(bool___TypeInfo,2);
		this.wasInside = pSVar3;
		func_0x026009b8();
		uStack_58 = 6;
		uStack_60 = 2;
		pUVar4 = func_0x02600ae4(UnityEngine_Vector3____TypeInfo,&uStack_60);
		this.relHistory = pUVar4;
		func_0x026009b8();
		pUVar4 = func_0x02600adc(UnityEngine_Vector3___TypeInfo,2);
		this.lastRel = pUVar4;
		func_0x026009b8();
		pSVar3 = func_0x02600adc(bool___TypeInfo,2);
		this.relInit = pSVar3;
		func_0x026009b8();
		UnityEngine_MonoBehaviour.ctor(this);
		return;
	}

	private static void .cctor()
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		System_Collections_Generic_List_object__o *this;
		Wardraft_Holster_GunSlots_StaticFields *pWVar4;

		this =  func_0x02600c80(System_Collections_Generic_List<GunSlots>_TypeInfo);
		System_Collections_Generic_List<object>.ctor(this,Method_System_Collections_Generic_List<GunSlots>__ctor__);
		Wardraft_Holster_GunSlots.Local = this;
		pWVar4 = Wardraft_Holster_GunSlots_TypeInfo.static_fields;
		if (iRam0000000006032b30 != 0) {
			puVar1 = (ulong *)(((ulong)pWVar4 >> 0x12 & 0x7fff) * 8 + 0x5e66b08);
			do {
				cVar2 = '\x01';
				bVar3 = (bool)ExclusiveMonitorPass(puVar1,0x10);
				if (bVar3) {
					*puVar1 = *puVar1 | 1L << ((ulong)pWVar4 >> 0xc & 0x3f);
					cVar2 = ExclusiveMonitorsStatus();
				}
			} while (cVar2 != '\0');
		}
		return;
	}
}

