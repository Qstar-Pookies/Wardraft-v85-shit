// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
private sealed class HitMarkerX.Marker // TypeDefIndex: 1684
{
	// Fields
	public MeshRenderer renderer; // 0x10
	public Vector3 point; // 0x18
	public float born; // 0x24
	public bool kill; // 0x28
	public bool active; // 0x29

	// Methods

	public void .ctor()
	{
		return;
	}
}

// Namespace: Wardraft.Combat
[DefaultExecutionOrder(1170)]
public class HitMarkerX : MonoBehaviour // TypeDefIndex: 1685
{
	// Fields
	private static HitMarkerX instance; // 0x0
	private readonly List<HitMarkerX.Marker> markers; // 0x20
	private MaterialPropertyBlock mpb; // 0x28
	private Mesh mesh; // 0x30
	private HitMarkerX.Marker newest; // 0x38
	private static readonly int ColorId; // 0x8
	[CompilerGenerated]
	private int <Shown>k__BackingField; // 0x40
	[CompilerGenerated]
	private int <KillsMarked>k__BackingField; // 0x44
	[CompilerGenerated]
	private int <KillsShownLate>k__BackingField; // 0x48

	// Properties
	private static CombatSettings S { get; }
	public int Shown { get; set; }
	public int KillsMarked { get; set; }
	public bool NewestVisible { get; }
	public bool NewestIsKill { get; }
	public Vector3 NewestPoint { get; }
	public float NewestScale { get; }
	public int KillsShownLate { get; set; }

	// Methods

	public static HitMarkerX Get()
	{
		bool bVar1;
		UnityEngine_GameObject_o *this;
		Wardraft_Combat_HitMarkerX_o *pWVar2;

		if ((Wardraft_Combat_HitMarkerX_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar2 = Wardraft_Combat_HitMarkerX.instance;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar1 = UnityEngine_Object.op_Equality(pWVar2,null);
		if (bVar1) {
			this = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
			UnityEngine_GameObject.ctor(this,"[HitMarkerX]");
			pWVar2 =  UnityEngine_GameObject.AddComponent<object>(this, Method_UnityEngine_GameObject_AddComponent<HitMarkerX>__);
			if ((Wardraft_Combat_HitMarkerX_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Combat_HitMarkerX_TypeInfo);
			}
			Wardraft_Combat_HitMarkerX.instance = pWVar2;
			func_0x026009b8(Wardraft_Combat_HitMarkerX_TypeInfo.static_fields,pWVar2);
		}
		if ((Wardraft_Combat_HitMarkerX_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Combat_HitMarkerX.instance;
	}

	private static CombatSettings get_S()
	{
		bool bVar1;
		Wardraft_Combat_CombatSettings_o *pWVar2;

		pWVar2 = Wardraft_Combat_CombatSettings.cached;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Equality(pWVar2,null);
		if (bVar1) {
			pWVar2 =  UnityEngine_Resources.Load<object>("CombatSettings", Method_UnityEngine_Resources_Load<CombatSettings>__);
			Wardraft_Combat_CombatSettings.cached = pWVar2;
			func_0x026009b8(Wardraft_Combat_CombatSettings_TypeInfo.static_fields,pWVar2);
			pWVar2 = Wardraft_Combat_CombatSettings.cached;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Equality(pWVar2,null);
			if (bVar1) {
				pWVar2 =  UnityEngine_ScriptableObject.CreateInstance<object>( Method_UnityEngine_ScriptableObject_CreateInstance<CombatSettings>__);
				Wardraft_Combat_CombatSettings.cached = pWVar2;
				func_0x026009b8(Wardraft_Combat_CombatSettings_TypeInfo.static_fields,pWVar2);
			}
		}
		return Wardraft_Combat_CombatSettings.cached;
	}

	[CompilerGenerated]
	public int get_Shown()
	{
		return this._Shown_k__BackingField;
	}

	[CompilerGenerated]
	private void set_Shown(int value)
	{
		this._Shown_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public int get_KillsMarked()
	{
		return this._KillsMarked_k__BackingField;
	}

	[CompilerGenerated]
	private void set_KillsMarked(int value)
	{
		this._KillsMarked_k__BackingField = value;
		return;
	}

	public bool get_NewestVisible()
	{
		if (this.newest != null) {
			return this.newest.active != false;
		}
		return false;
	}

	public bool get_NewestIsKill()
	{
		Wardraft_Combat_HitMarkerX_Marker_o *pWVar1;

		pWVar1 = this.newest;
		if ((pWVar1 != null) && (pWVar1.active != false)) {
			return pWVar1.kill != false;
		}
		return false;
	}

	public Vector3 get_NewestPoint()
	{
		UnityEngine_Vector3_o *pUVar1;
		UnityEngine_Vector3_o *pUVar2;
		UnityEngine_Vector3_StaticFields *pUVar3;
		Wardraft_Combat_HitMarkerX_Marker_o *pWVar4;
		UnityEngine_Vector3_o UVar5;

		pWVar4 = this.newest;
		if (pWVar4 == null) {
			pUVar3 = UnityEngine_Vector3_TypeInfo.static_fields;
			pUVar1 = &pUVar3.zeroVector;
			pUVar2 = &pUVar3.zeroVector;
		}
		else {
			pUVar3 = (UnityEngine_Vector3_StaticFields *)&pWVar4.point;
			pUVar1 = &pWVar4.point;
			pUVar2 = &pWVar4.point;
		}
		UVar5.z = pUVar2.z;
		UVar5.y = pUVar1.y;
		UVar5.x = (pUVar3.zeroVector).x;
		return UVar5;
	}

	public float get_NewestScale()
	{
		bool bVar1;
		UnityEngine_Component_o *__this_00;
		UnityEngine_Transform_o *__this_01;
		MethodInfo *extraout_x1;
		UnityEngine_Object_o *x;
		float fVar2;
		UnityEngine_Vector3_o UVar3;

		fVar2 = 0.0;
		if (this.newest != null) {
			x = this.newest.renderer;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
			}
			bVar1 = UnityEngine_Object.op_Inequality(x,null);
			fVar2 = 0.0;
			if (bVar1) {
				UVar3 = UnityEngine_Transform.get_localScale(__this_01);
				fVar2 = UVar3.x;
			}
		}
		return fVar2;
	}

	private void Awake()
	{
		UnityEngine_MaterialPropertyBlock_o *__this_00;
		UnityEngine_GameObject_o *pUVar1;
		MethodInfo *extraout_x1;

		if ((Wardraft_Combat_HitMarkerX_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Combat_HitMarkerX_TypeInfo,method);
		}
		Wardraft_Combat_HitMarkerX.instance = this;
		func_0x026009b8(Wardraft_Combat_HitMarkerX_TypeInfo.static_fields,this);
		__this_00 =  func_0x02600c80(UnityEngine_MaterialPropertyBlock_TypeInfo);
		UnityEngine_MaterialPropertyBlock.ctor(__this_00);
		this.mpb = __this_00;
		func_0x026009b8(&this.mpb,__this_00);
		pUVar1 = UnityEngine_Component.get_gameObject(this);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		if (pcRam0000000005e1afa0 == (code *)0x0) {
			pcRam0000000005e1afa0 = (code *)func_0x026009d0(&UNK_0117ce9b /* constant table: int[] {1953066581, 1735279993, 778399337, 1701470799} */);
		}
		(*pcRam0000000005e1afa0)(pUVar1);
		return;
	}

	private void OnDestroy()
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_Combat_HitMarkerX_StaticFields *pWVar4;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		Wardraft_Combat_HitMarkerX_o *x;

		if ((Wardraft_Combat_HitMarkerX_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Combat_HitMarkerX_TypeInfo,method);
			method = extraout_x1_00;
		}
		x = Wardraft_Combat_HitMarkerX.instance;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar3 = UnityEngine_Object.op_Equality(x,this);
		if (bVar3) {
			if ((Wardraft_Combat_HitMarkerX_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_Combat_HitMarkerX.instance = 0x0;
			pWVar4 = Wardraft_Combat_HitMarkerX_TypeInfo.static_fields;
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
		return;
	}

	private void OnEnable()
	{
		uint uVar1;
		int iVar2;
		uint uVar3;
		UnityEngine_Events_UnityAction_o *__this_00;
		System_Delegate_o *pSVar4;
		MethodInfo *extraout_x1;
		undefined8 uVar5;
		undefined8 extraout_x1_00;
		undefined8 extraout_x1_01;
		System_Collections_Generic_List_BeforeRenderHelper_OrderBlock__o *pSVar6;
		Il2CppObject *obj;
		int iVar7;
		undefined1 auVar8 [16];
		System_Delegate_o *pSStack_68;
		ulong uStack_60;
		System_Delegate_o *apSStack_58 [2];
		bool abStack_44 [4];

		__this_00 =  func_0x02600c80(UnityEngine_Events_UnityAction_TypeInfo,method);
		UnityEngine_Events_UnityAction.ctor(__this_00,this, (longlong)Method_Wardraft_Combat_HitMarkerX_OnBeforeRender__);
		if ((UnityEngine_Application_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		uVar5 = 0;
		if ((UnityEngine_BeforeRenderHelper_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			uVar5 = extraout_x1_01;
		}
		uStack_60 = 0;
		apSStack_58[0] = 0x0;
		pSStack_68 = 0x0;
		if ((UnityEngine_BeforeRenderHelper_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		uVar1 = FUN_0543fdf8(__this_00);
		obj = UnityEngine_BeforeRenderHelper.s_OrderBlocks;
		abStack_44[0] = false;
		System_Threading_Monitor.Enter(obj,abStack_44);
		iVar7 = 0;
		do {
			if ((UnityEngine_BeforeRenderHelper_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_BeforeRenderHelper_TypeInfo);
			}
			pSVar6 = UnityEngine_BeforeRenderHelper.s_OrderBlocks;
			if (*(int *)(pSVar6 + 0x18) <= iVar7) {
		LAB_05434f38:
				apSStack_58[0] = 0x0;
				uStack_60 = (ulong)uVar1;
				pSVar4 = System_Delegate.Combine(0x0,__this_00);
				if (pSVar4 != null) {
					if (pSVar4.klass != UnityEngine_Events_UnityAction_TypeInfo) {
						ThrowInvalidCastException(pSVar4);
					}
					if (pSVar4.klass != UnityEngine_Events_UnityAction_TypeInfo) {
						apSStack_58[0] = pSVar4;
						ThrowInvalidCastException(pSVar4);
					}
				}
				apSStack_58[0] = pSVar4;
				func_0x026009b8(apSStack_58,pSVar4);
				if ((UnityEngine_BeforeRenderHelper_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pSVar6 = UnityEngine_BeforeRenderHelper.s_OrderBlocks;
				FUN_036e7ce8(pSVar6,iVar7,uStack_60,apSStack_58[0], Method_System_Collections_Generic_List<BeforeRenderHelper_OrderBlock>_Insert__);
				goto LAB_05435074;
			}
			if ((UnityEngine_BeforeRenderHelper_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_BeforeRenderHelper_TypeInfo);
				pSVar6 = UnityEngine_BeforeRenderHelper.s_OrderBlocks;
			}
			iVar2 = FUN_036e6bd4(pSVar6,iVar7, Method_System_Collections_Generic_List<BeforeRenderHelper_OrderBlock>_get_Item__);
			if ((int)uVar1 < iVar2) goto LAB_05434f38;
			if ((UnityEngine_BeforeRenderHelper_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar6 = UnityEngine_BeforeRenderHelper.s_OrderBlocks;
			uVar3 = FUN_036e6bd4(pSVar6,iVar7, Method_System_Collections_Generic_List<BeforeRenderHelper_OrderBlock>_get_Item__);
			if (uVar1 == uVar3) {
				if ((UnityEngine_BeforeRenderHelper_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pSVar6 = UnityEngine_BeforeRenderHelper.s_OrderBlocks;
				auVar8 = FUN_036e6bd4(pSVar6,iVar7, Method_System_Collections_Generic_List<BeforeRenderHelper_OrderBlock>_get_Item__);
				pSStack_68 = auVar8._8_8_;
				pSVar4 = System_Delegate.Combine(pSStack_68,__this_00);
				if (pSVar4 != null) {
					if (pSVar4.klass != UnityEngine_Events_UnityAction_TypeInfo) {
						ThrowInvalidCastException(pSVar4);
					}
					if (pSVar4.klass != UnityEngine_Events_UnityAction_TypeInfo) {
						pSStack_68 = pSVar4;
						ThrowInvalidCastException(pSVar4);
					}
				}
				pSStack_68 = pSVar4;
				func_0x026009b8(&pSStack_68,pSVar4);
				pSVar6 = UnityEngine_BeforeRenderHelper.s_OrderBlocks;
				FUN_036e6c2c(pSVar6,iVar7,auVar8._0_8_,pSStack_68, Method_System_Collections_Generic_List<BeforeRenderHelper_OrderBlock>_set_Item__);
		LAB_05435074:
				if (abStack_44[0] != false) {
					System_Threading_Monitor.Exit(obj);
				}
				return;
			}
			iVar7 = iVar7 + 1;
		} while( true );
	}

	private void OnDisable()
	{
		int iVar1;
		int iVar2;
		UnityEngine_Events_UnityAction_o *__this_00;
		System_Delegate_o *pSVar3;
		MethodInfo *extraout_x1;
		undefined8 uVar4;
		undefined8 extraout_x1_00;
		undefined8 extraout_x1_01;
		System_Collections_Generic_List_BeforeRenderHelper_OrderBlock__o *pSVar5;
		Il2CppObject *obj;
		int iVar6;
		undefined1 auVar7 [16];
		System_Delegate_o *apSStack_48 [2];
		bool abStack_34 [4];

		__this_00 =  func_0x02600c80(UnityEngine_Events_UnityAction_TypeInfo,method);
		UnityEngine_Events_UnityAction.ctor(__this_00,this, (longlong)Method_Wardraft_Combat_HitMarkerX_OnBeforeRender__);
		if ((UnityEngine_Application_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		uVar4 = 0;
		if ((UnityEngine_BeforeRenderHelper_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			uVar4 = extraout_x1_01;
		}
		apSStack_48[0] = 0x0;
		if ((UnityEngine_BeforeRenderHelper_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		iVar1 = FUN_0543fdf8(__this_00);
		obj = UnityEngine_BeforeRenderHelper.s_OrderBlocks;
		abStack_34[0] = false;
		System_Threading_Monitor.Enter(obj,abStack_34);
		iVar6 = 0;
		while( true ) {
			if ((UnityEngine_BeforeRenderHelper_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar5 = UnityEngine_BeforeRenderHelper.s_OrderBlocks;
			if (*(int *)(pSVar5 + 0x18) <= iVar6) goto LAB_05435414;
			if ((UnityEngine_BeforeRenderHelper_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pSVar5 = UnityEngine_BeforeRenderHelper.s_OrderBlocks;
			}
			iVar2 = FUN_036e6bd4(pSVar5,iVar6, Method_System_Collections_Generic_List<BeforeRenderHelper_OrderBlock>_get_Item__);
			if (iVar1 < iVar2) goto LAB_05435414;
			if ((UnityEngine_BeforeRenderHelper_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar5 = UnityEngine_BeforeRenderHelper.s_OrderBlocks;
			iVar2 = FUN_036e6bd4(pSVar5,iVar6, Method_System_Collections_Generic_List<BeforeRenderHelper_OrderBlock>_get_Item__);
			if (iVar1 == iVar2) break;
			iVar6 = iVar6 + 1;
		}
		if ((UnityEngine_BeforeRenderHelper_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pSVar5 = UnityEngine_BeforeRenderHelper.s_OrderBlocks;
		auVar7 = FUN_036e6bd4(pSVar5,iVar6, Method_System_Collections_Generic_List<BeforeRenderHelper_OrderBlock>_get_Item__);
		apSStack_48[0] = auVar7._8_8_;
		pSVar3 = System_Delegate.Remove(apSStack_48[0],__this_00);
		if (pSVar3 != null) {
			if (pSVar3.klass != UnityEngine_Events_UnityAction_TypeInfo) {
				ThrowInvalidCastException(pSVar3);
			}
			if (pSVar3.klass != UnityEngine_Events_UnityAction_TypeInfo) {
				apSStack_48[0] = pSVar3;
				ThrowInvalidCastException(pSVar3);
			}
		}
		apSStack_48[0] = pSVar3;
		func_0x026009b8(apSStack_48,pSVar3);
		pSVar5 = UnityEngine_BeforeRenderHelper.s_OrderBlocks;
		FUN_036e6c2c(pSVar5,iVar6,auVar7._0_8_,apSStack_48[0], Method_System_Collections_Generic_List<BeforeRenderHelper_OrderBlock>_set_Item__);
		if (apSStack_48[0] == null) {
			if ((UnityEngine_BeforeRenderHelper_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar5 = UnityEngine_BeforeRenderHelper.s_OrderBlocks;
			FUN_036e8740(pSVar5,iVar6, Method_System_Collections_Generic_List<BeforeRenderHelper_OrderBlock>_RemoveAt__);
		}
		LAB_05435414:
		if (abStack_34[0] != false) {
			System_Threading_Monitor.Exit(obj);
		}
		return;
	}

	public void Show(Vector3 point, bool kill = False)
	{
		UnityEngine_Color_o *pUVar1;
		UnityEngine_Color_o *pUVar2;
		UnityEngine_Color_o *pUVar3;
		bool bVar4;
		Wardraft_Combat_HitMarkerX_Marker_o *pWVar5;
		UnityEngine_GameObject_o *__this_00;
		UnityEngine_Camera_o *pUVar6;
		Wardraft_Combat_CombatSettings_o *pWVar7;
		UnityEngine_Transform_o *__this_01;
		UnityEngine_MeshRenderer_o *pUVar8;
		UnityEngine_Vector3_StaticFields *pUVar9;
		UnityEngine_Color_o *pUVar10;
		UnityEngine_MaterialPropertyBlock_o *pUVar11;
		UnityEngine_Transform_o *__this_02;
		float fVar12;
		float fVar13;
		float fVar14;
		float fVar15;
		float fVar16;
		float fVar17;
		float fVar18;
		float fVar19;
		float fVar20;
		float fVar21;
		float fVar22;
		UnityEngine_Vector3_o UVar23;
		UnityEngine_Vector3_o UVar24;
		UnityEngine_Quaternion_o rotation;
		UnityEngine_Color_o value;
		UnityEngine_Vector3_o upwards;

		pWVar5 = Wardraft_Combat_HitMarkerX.Take(this,(ulong)kill);
		if (pWVar5 == null) {
		LAB_02c00eec:
			ThrowNullReferenceException();
		}
		(pWVar5.point).x = point.x;
		(pWVar5.point).y = point.y;
		(pWVar5.point).z = point.z;
		fVar12 = UnityEngine_Time.get_time();
		pWVar5.born = fVar12;
		pWVar5.kill = kill;
		pWVar5.active = true;
		if ((pWVar5.renderer == null) || (__this_00 = UnityEngine_Component.get_gameObject(pWVar5.renderer), __this_00 == null)) goto LAB_02c00eec;
		UnityEngine_GameObject.SetActive(__this_00,true);
		this.newest = pWVar5;
		func_0x026009b8(&this.newest,pWVar5);
		this._Shown_k__BackingField = this._Shown_k__BackingField + 1;
		if (kill) {
			this._KillsMarked_k__BackingField = this._KillsMarked_k__BackingField + 1;
		}
		pUVar6 = UnityEngine_Camera.get_main();
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar4 = UnityEngine_Object.op_Inequality(pUVar6,null);
		__this_02 = 0x0;
		if (bVar4) {
			pUVar6 = UnityEngine_Camera.get_main();
			if (pUVar6 == null) goto LAB_02c018e0;
			__this_02 = UnityEngine_Component.get_transform(pUVar6);
		}
		if ((Wardraft_Combat_HitMarkerX_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar7 = Wardraft_Combat_CombatSettings.Get();
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar4 = UnityEngine_Object.op_Inequality(__this_02,null);
		if (bVar4) {
			if (__this_02 == null) goto LAB_02c018e0;
			UVar23 = UnityEngine_Transform.get_position(__this_02);
			fVar13 = UVar23.z;
			fVar15 = UVar23.y;
			fVar12 = UVar23.x;
			if (pWVar5 == null) goto LAB_02c018e0;
		}
		else {
			if (pWVar5 == null) goto LAB_02c018e0;
			fVar12 = (pWVar5.point).x;
			fVar15 = (pWVar5.point).y;
			fVar13 = (pWVar5.point).z;
			pUVar9 = UnityEngine_Vector3_TypeInfo.static_fields;
			fVar12 = fVar12 - (pUVar9.forwardVector).x;
			fVar15 = fVar15 - (pUVar9.forwardVector).y;
			fVar13 = fVar13 - (pUVar9.forwardVector).z;
		}
		fVar20 = (pWVar5.point).x;
		fVar21 = (pWVar5.point).y;
		fVar22 = (pWVar5.point).z;
		if ((System_Math_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if (pWVar7 != null) {
			fVar20 = fVar12 - fVar20;
			fVar21 = fVar15 - fVar21;
			fVar22 = fVar13 - fVar22;
			fVar14 = (pWVar7.hitMarkerSize).y;
			fVar16 = (pWVar7.hitMarkerSize).x;
			fVar20 = SQRT(fVar22 * fVar22 + fVar20 * fVar20 + fVar21 * fVar21) * pWVar7.hitMarkerAngularSize;
			if (fVar20 <= fVar14) {
				fVar14 = fVar20;
			}
			if (fVar20 < fVar16) {
				fVar14 = fVar16;
			}
			fVar20 = UnityEngine_Time.get_time();
			fVar20 = fVar20 - pWVar5.born;
			fVar21 = 1.0;
			if (pWVar5.kill != false) {
				fVar21 = 1.5;
			}
			fVar22 = fVar20 / 0.05;
			if (fVar22 < 0.0) {
				fVar22 = 0.0;
			}
			if (pWVar5.renderer != null) {
				fVar16 = pWVar7.hitMarkerTime;
				__this_01 = UnityEngine_Component.get_transform(pWVar5.renderer);
				UVar23 = pWVar5.point;
				fVar12 = fVar12 - (pWVar5.point).x;
				fVar15 = fVar15 - (pWVar5.point).y;
				fVar13 = fVar13 - (pWVar5.point).z;
				if (fVar12 * fVar12 + fVar15 * fVar15 + fVar13 * fVar13 <= 1e-06) {
					pUVar9 = UnityEngine_Vector3_TypeInfo.static_fields;
					fVar12 = (pUVar9.forwardVector).x;
					fVar15 = (pUVar9.forwardVector).y;
					fVar13 = (pUVar9.forwardVector).z;
				}
				else {
					fVar12 = -fVar12;
					fVar15 = -fVar15;
					fVar13 = -fVar13;
				}
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar4 = UnityEngine_Object.op_Inequality(__this_02,null);
				if (bVar4) {
					if (__this_02 == null) goto LAB_02c018e0;
					UVar24 = UnityEngine_Transform.get_up(__this_02);
					fVar19 = UVar24.z;
					fVar18 = UVar24.y;
					fVar17 = UVar24.x;
				}
				else {
					pUVar9 = UnityEngine_Vector3_TypeInfo.static_fields;
					fVar17 = (pUVar9.upVector).x;
					fVar18 = (pUVar9.upVector).y;
					fVar19 = (pUVar9.upVector).z;
				}
				UVar24.y = fVar15;
				UVar24.x = fVar12;
				UVar24.z = fVar13;
				upwards.y = fVar18;
				upwards.x = fVar17;
				upwards.z = fVar19;
				rotation = UnityEngine_Quaternion.LookRotation(UVar24,upwards);
				if (__this_01 != null) {
					fVar12 = fVar22 * -0.25 + 1.25;
					UnityEngine_Transform.SetPositionAndRotation(__this_01,UVar23,rotation);
					pUVar9 = UnityEngine_Vector3_TypeInfo.static_fields;
					fVar16 = fVar16 * fVar21;
					UVar23.x = fVar12 * fVar14 * (pUVar9.oneVector).x;
					UVar23.y = fVar12 * fVar14 * (pUVar9.oneVector).y;
					UVar23.z = fVar12 * fVar14 * (pUVar9.oneVector).z;
					UnityEngine_Transform.set_localScale(__this_01,UVar23);
					if (pWVar5.kill == false) {
						pUVar10 = &pWVar7.hitMarkerColor;
						pUVar1 = &pWVar7.hitMarkerColor;
						pUVar2 = &pWVar7.hitMarkerColor;
						pUVar3 = &pWVar7.hitMarkerColor;
					}
					else {
						pUVar10 = &pWVar7.hitMarkerKillColor;
						pUVar1 = &pWVar7.hitMarkerKillColor;
						pUVar2 = &pWVar7.hitMarkerKillColor;
						pUVar3 = &pWVar7.hitMarkerKillColor;
					}
					fVar12 = fVar16 * 0.4;
					if (fVar12 <= 0.01) {
						fVar12 = 0.01;
					}
					fVar12 = (fVar20 + fVar16 * -0.6) / fVar12;
					fVar13 = fVar12;
					if (1.0 < fVar12) {
						fVar13 = 1.0;
					}
					fVar13 = 1.0 - fVar13;
					if (fVar12 < 0.0) {
						fVar13 = 1.0;
					}
					if (this.mpb != null) {
						fVar21 = pUVar3.a;
						fVar12 = pUVar2.b;
						fVar15 = pUVar1.g;
						fVar20 = pUVar10.r;
						UnityEngine_MaterialPropertyBlock.Clear(this.mpb);
						pUVar11 = this.mpb;
						if ((Wardraft_Combat_HitMarkerX_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						if (pUVar11 != null) {
							value.a = fVar13 * fVar21;
							value.g = fVar15;
							value.r = fVar20;
							value.b = fVar12;
							UnityEngine_MaterialPropertyBlock.SetColor(pUVar11,Wardraft_Combat_HitMarkerX.ColorId,value);
							pUVar8 = pWVar5.renderer;
							if (pUVar8 != null) {
								pUVar11 = this.mpb;
								if (pcRam0000000005e1a1c0 == (code *)0x0) {
									pcRam0000000005e1a1c0 = (code *)func_0x026009d0(&UNK_01165df3 /* constant table: int[] {1953066581, 1735279993, 778399337, 1684956498} */);
								}
								(*pcRam0000000005e1a1c0)(pUVar8,pUVar11);
								return;
							}
						}
					}
				}
			}
		}
		LAB_02c018e0:
		ThrowNullReferenceException();
	}

	public void MarkKill()
	{
		UnityEngine_Color_o *pUVar1;
		UnityEngine_Color_o *pUVar2;
		UnityEngine_Color_o *pUVar3;
		bool bVar4;
		UnityEngine_Camera_o *pUVar5;
		Wardraft_Combat_CombatSettings_o *pWVar6;
		UnityEngine_Transform_o *__this_00;
		UnityEngine_MeshRenderer_o *pUVar7;
		UnityEngine_Vector3_StaticFields *pUVar8;
		UnityEngine_Color_o *pUVar9;
		Wardraft_Combat_HitMarkerX_Marker_o *pWVar10;
		UnityEngine_MaterialPropertyBlock_o *pUVar11;
		UnityEngine_Transform_o *__this_01;
		float fVar12;
		float fVar13;
		float fVar14;
		float fVar15;
		float fVar16;
		float fVar17;
		float fVar18;
		float fVar19;
		float fVar20;
		float fVar21;
		float fVar22;
		UnityEngine_Vector3_o UVar23;
		UnityEngine_Vector3_o UVar24;
		UnityEngine_Quaternion_o rotation;
		UnityEngine_Color_o value;
		UnityEngine_Vector3_o upwards;

		if ((this.newest == null) || (this.newest.active == false)) {
			return;
		}
		fVar13 = UnityEngine_Time.get_time();
		pWVar10 = this.newest;
		if (0.5 < fVar13 - pWVar10.born) {
			return;
		}
		if (pWVar10.kill == false) {
			this._KillsMarked_k__BackingField = this._KillsMarked_k__BackingField + 1;
		}
		pWVar10.kill = true;
		fVar13 = UnityEngine_Time.get_time();
		pWVar10.born = fVar13;
		pWVar10 = this.newest;
		pUVar5 = UnityEngine_Camera.get_main();
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar4 = UnityEngine_Object.op_Inequality(pUVar5,null);
		__this_01 = 0x0;
		if (bVar4) {
			pUVar5 = UnityEngine_Camera.get_main();
			if (pUVar5 == null) goto LAB_02c018e0;
			__this_01 = UnityEngine_Component.get_transform(pUVar5);
		}
		if ((Wardraft_Combat_HitMarkerX_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar6 = Wardraft_Combat_CombatSettings.Get();
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar4 = UnityEngine_Object.op_Inequality(__this_01,null);
		if (bVar4) {
			if (__this_01 == null) goto LAB_02c018e0;
			UVar23 = UnityEngine_Transform.get_position(__this_01);
			fVar12 = UVar23.z;
			fVar15 = UVar23.y;
			fVar13 = UVar23.x;
			if (pWVar10 == null) goto LAB_02c018e0;
		}
		else {
			if (pWVar10 == null) goto LAB_02c018e0;
			fVar13 = (pWVar10.point).x;
			fVar15 = (pWVar10.point).y;
			fVar12 = (pWVar10.point).z;
			pUVar8 = UnityEngine_Vector3_TypeInfo.static_fields;
			fVar13 = fVar13 - (pUVar8.forwardVector).x;
			fVar15 = fVar15 - (pUVar8.forwardVector).y;
			fVar12 = fVar12 - (pUVar8.forwardVector).z;
		}
		fVar20 = (pWVar10.point).x;
		fVar21 = (pWVar10.point).y;
		fVar22 = (pWVar10.point).z;
		if ((System_Math_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if (pWVar6 != null) {
			fVar20 = fVar13 - fVar20;
			fVar21 = fVar15 - fVar21;
			fVar22 = fVar12 - fVar22;
			fVar14 = (pWVar6.hitMarkerSize).y;
			fVar16 = (pWVar6.hitMarkerSize).x;
			fVar20 = SQRT(fVar22 * fVar22 + fVar20 * fVar20 + fVar21 * fVar21) * pWVar6.hitMarkerAngularSize;
			if (fVar20 <= fVar14) {
				fVar14 = fVar20;
			}
			if (fVar20 < fVar16) {
				fVar14 = fVar16;
			}
			fVar20 = UnityEngine_Time.get_time();
			fVar20 = fVar20 - pWVar10.born;
			fVar21 = 1.0;
			if (pWVar10.kill != false) {
				fVar21 = 1.5;
			}
			fVar22 = fVar20 / 0.05;
			if (fVar22 < 0.0) {
				fVar22 = 0.0;
			}
			if (pWVar10.renderer != null) {
				fVar16 = pWVar6.hitMarkerTime;
				__this_00 = UnityEngine_Component.get_transform(pWVar10.renderer);
				UVar23 = pWVar10.point;
				fVar13 = fVar13 - (pWVar10.point).x;
				fVar15 = fVar15 - (pWVar10.point).y;
				fVar12 = fVar12 - (pWVar10.point).z;
				if (fVar13 * fVar13 + fVar15 * fVar15 + fVar12 * fVar12 <= 1e-06) {
					pUVar8 = UnityEngine_Vector3_TypeInfo.static_fields;
					fVar13 = (pUVar8.forwardVector).x;
					fVar15 = (pUVar8.forwardVector).y;
					fVar12 = (pUVar8.forwardVector).z;
				}
				else {
					fVar13 = -fVar13;
					fVar15 = -fVar15;
					fVar12 = -fVar12;
				}
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar4 = UnityEngine_Object.op_Inequality(__this_01,null);
				if (bVar4) {
					if (__this_01 == null) goto LAB_02c018e0;
					UVar24 = UnityEngine_Transform.get_up(__this_01);
					fVar19 = UVar24.z;
					fVar18 = UVar24.y;
					fVar17 = UVar24.x;
				}
				else {
					pUVar8 = UnityEngine_Vector3_TypeInfo.static_fields;
					fVar17 = (pUVar8.upVector).x;
					fVar18 = (pUVar8.upVector).y;
					fVar19 = (pUVar8.upVector).z;
				}
				UVar24.y = fVar15;
				UVar24.x = fVar13;
				UVar24.z = fVar12;
				upwards.y = fVar18;
				upwards.x = fVar17;
				upwards.z = fVar19;
				rotation = UnityEngine_Quaternion.LookRotation(UVar24,upwards);
				if (__this_00 != null) {
					fVar13 = fVar22 * -0.25 + 1.25;
					UnityEngine_Transform.SetPositionAndRotation(__this_00,UVar23,rotation);
					pUVar8 = UnityEngine_Vector3_TypeInfo.static_fields;
					fVar16 = fVar16 * fVar21;
					UVar23.x = fVar13 * fVar14 * (pUVar8.oneVector).x;
					UVar23.y = fVar13 * fVar14 * (pUVar8.oneVector).y;
					UVar23.z = fVar13 * fVar14 * (pUVar8.oneVector).z;
					UnityEngine_Transform.set_localScale(__this_00,UVar23);
					if (pWVar10.kill == false) {
						pUVar9 = &pWVar6.hitMarkerColor;
						pUVar1 = &pWVar6.hitMarkerColor;
						pUVar2 = &pWVar6.hitMarkerColor;
						pUVar3 = &pWVar6.hitMarkerColor;
					}
					else {
						pUVar9 = &pWVar6.hitMarkerKillColor;
						pUVar1 = &pWVar6.hitMarkerKillColor;
						pUVar2 = &pWVar6.hitMarkerKillColor;
						pUVar3 = &pWVar6.hitMarkerKillColor;
					}
					fVar13 = fVar16 * 0.4;
					if (fVar13 <= 0.01) {
						fVar13 = 0.01;
					}
					fVar13 = (fVar20 + fVar16 * -0.6) / fVar13;
					fVar12 = fVar13;
					if (1.0 < fVar13) {
						fVar12 = 1.0;
					}
					fVar12 = 1.0 - fVar12;
					if (fVar13 < 0.0) {
						fVar12 = 1.0;
					}
					if (this.mpb != null) {
						fVar21 = pUVar3.a;
						fVar13 = pUVar2.b;
						fVar15 = pUVar1.g;
						fVar20 = pUVar9.r;
						UnityEngine_MaterialPropertyBlock.Clear(this.mpb);
						pUVar11 = this.mpb;
						if ((Wardraft_Combat_HitMarkerX_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						if (pUVar11 != null) {
							value.a = fVar12 * fVar21;
							value.g = fVar15;
							value.r = fVar20;
							value.b = fVar13;
							UnityEngine_MaterialPropertyBlock.SetColor(pUVar11,Wardraft_Combat_HitMarkerX.ColorId,value);
							pUVar7 = pWVar10.renderer;
							if (pUVar7 != null) {
								pUVar11 = this.mpb;
								if (pcRam0000000005e1a1c0 == (code *)0x0) {
									pcRam0000000005e1a1c0 = (code *)func_0x026009d0(&UNK_01165df3 /* constant table: int[] {1953066581, 1735279993, 778399337, 1684956498} */);
								}
								(*pcRam0000000005e1a1c0)(pUVar7,pUVar11);
								return;
							}
						}
					}
				}
			}
		}
		LAB_02c018e0:
		ThrowNullReferenceException();
	}

	public void MarkKill(Vector3 point)
	{
		UnityEngine_Color_o *pUVar1;
		UnityEngine_Color_o *pUVar2;
		UnityEngine_Color_o *pUVar3;
		bool bVar4;
		UnityEngine_Camera_o *pUVar5;
		Wardraft_Combat_CombatSettings_o *pWVar6;
		UnityEngine_Transform_o *__this_00;
		UnityEngine_MeshRenderer_o *pUVar7;
		MethodInfo *in_x2;
		UnityEngine_Vector3_StaticFields *pUVar8;
		UnityEngine_Color_o *pUVar9;
		Wardraft_Combat_HitMarkerX_Marker_o *pWVar10;
		UnityEngine_MaterialPropertyBlock_o *pUVar11;
		UnityEngine_Transform_o *__this_01;
		float fVar12;
		float fVar13;
		float fVar14;
		float fVar15;
		float fVar16;
		float fVar17;
		float fVar18;
		float fVar19;
		float fVar20;
		float fVar21;
		float fVar22;
		UnityEngine_Vector3_o UVar23;
		UnityEngine_Vector3_o UVar24;
		UnityEngine_Quaternion_o rotation;
		UnityEngine_Color_o value;
		UnityEngine_Vector3_o upwards;

		if ((this.newest == null) || (this.newest.active == false)) {
		LAB_02c019c0:
			Wardraft_Combat_HitMarkerX.Show(this,point,true,in_x2);
			this._KillsShownLate_k__BackingField = this._KillsShownLate_k__BackingField + 1;
			return;
		}
		fVar13 = UnityEngine_Time.get_time();
		if (0.5 < fVar13 - this.newest.born) goto LAB_02c019c0;
		if ((this.newest == null) || (this.newest.active == false)) {
			return;
		}
		fVar13 = UnityEngine_Time.get_time();
		pWVar10 = this.newest;
		if (0.5 < fVar13 - pWVar10.born) {
			return;
		}
		if (pWVar10.kill == false) {
			this._KillsMarked_k__BackingField = this._KillsMarked_k__BackingField + 1;
		}
		pWVar10.kill = true;
		fVar13 = UnityEngine_Time.get_time();
		pWVar10.born = fVar13;
		pWVar10 = this.newest;
		pUVar5 = UnityEngine_Camera.get_main();
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar4 = UnityEngine_Object.op_Inequality(pUVar5,null);
		__this_01 = 0x0;
		if (bVar4) {
			pUVar5 = UnityEngine_Camera.get_main();
			if (pUVar5 == null) goto LAB_02c018e0;
			__this_01 = UnityEngine_Component.get_transform(pUVar5);
		}
		if ((Wardraft_Combat_HitMarkerX_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar6 = Wardraft_Combat_CombatSettings.Get();
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar4 = UnityEngine_Object.op_Inequality(__this_01,null);
		if (bVar4) {
			if (__this_01 == null) goto LAB_02c018e0;
			UVar23 = UnityEngine_Transform.get_position(__this_01);
			fVar12 = UVar23.z;
			fVar15 = UVar23.y;
			fVar13 = UVar23.x;
			if (pWVar10 == null) goto LAB_02c018e0;
		}
		else {
			if (pWVar10 == null) goto LAB_02c018e0;
			fVar13 = (pWVar10.point).x;
			fVar15 = (pWVar10.point).y;
			fVar12 = (pWVar10.point).z;
			pUVar8 = UnityEngine_Vector3_TypeInfo.static_fields;
			fVar13 = fVar13 - (pUVar8.forwardVector).x;
			fVar15 = fVar15 - (pUVar8.forwardVector).y;
			fVar12 = fVar12 - (pUVar8.forwardVector).z;
		}
		fVar20 = (pWVar10.point).x;
		fVar21 = (pWVar10.point).y;
		fVar22 = (pWVar10.point).z;
		if ((System_Math_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if (pWVar6 != null) {
			fVar20 = fVar13 - fVar20;
			fVar21 = fVar15 - fVar21;
			fVar22 = fVar12 - fVar22;
			fVar14 = (pWVar6.hitMarkerSize).y;
			fVar16 = (pWVar6.hitMarkerSize).x;
			fVar20 = SQRT(fVar22 * fVar22 + fVar20 * fVar20 + fVar21 * fVar21) * pWVar6.hitMarkerAngularSize;
			if (fVar20 <= fVar14) {
				fVar14 = fVar20;
			}
			if (fVar20 < fVar16) {
				fVar14 = fVar16;
			}
			fVar20 = UnityEngine_Time.get_time();
			fVar20 = fVar20 - pWVar10.born;
			fVar21 = 1.0;
			if (pWVar10.kill != false) {
				fVar21 = 1.5;
			}
			fVar22 = fVar20 / 0.05;
			if (fVar22 < 0.0) {
				fVar22 = 0.0;
			}
			if (pWVar10.renderer != null) {
				fVar16 = pWVar6.hitMarkerTime;
				__this_00 = UnityEngine_Component.get_transform(pWVar10.renderer);
				UVar23 = pWVar10.point;
				fVar13 = fVar13 - (pWVar10.point).x;
				fVar15 = fVar15 - (pWVar10.point).y;
				fVar12 = fVar12 - (pWVar10.point).z;
				if (fVar13 * fVar13 + fVar15 * fVar15 + fVar12 * fVar12 <= 1e-06) {
					pUVar8 = UnityEngine_Vector3_TypeInfo.static_fields;
					fVar13 = (pUVar8.forwardVector).x;
					fVar15 = (pUVar8.forwardVector).y;
					fVar12 = (pUVar8.forwardVector).z;
				}
				else {
					fVar13 = -fVar13;
					fVar15 = -fVar15;
					fVar12 = -fVar12;
				}
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar4 = UnityEngine_Object.op_Inequality(__this_01,null);
				if (bVar4) {
					if (__this_01 == null) goto LAB_02c018e0;
					UVar24 = UnityEngine_Transform.get_up(__this_01);
					fVar19 = UVar24.z;
					fVar18 = UVar24.y;
					fVar17 = UVar24.x;
				}
				else {
					pUVar8 = UnityEngine_Vector3_TypeInfo.static_fields;
					fVar17 = (pUVar8.upVector).x;
					fVar18 = (pUVar8.upVector).y;
					fVar19 = (pUVar8.upVector).z;
				}
				UVar24.y = fVar15;
				UVar24.x = fVar13;
				UVar24.z = fVar12;
				upwards.y = fVar18;
				upwards.x = fVar17;
				upwards.z = fVar19;
				rotation = UnityEngine_Quaternion.LookRotation(UVar24,upwards);
				if (__this_00 != null) {
					fVar13 = fVar22 * -0.25 + 1.25;
					UnityEngine_Transform.SetPositionAndRotation(__this_00,UVar23,rotation);
					pUVar8 = UnityEngine_Vector3_TypeInfo.static_fields;
					fVar16 = fVar16 * fVar21;
					UVar23.x = fVar13 * fVar14 * (pUVar8.oneVector).x;
					UVar23.y = fVar13 * fVar14 * (pUVar8.oneVector).y;
					UVar23.z = fVar13 * fVar14 * (pUVar8.oneVector).z;
					UnityEngine_Transform.set_localScale(__this_00,UVar23);
					if (pWVar10.kill == false) {
						pUVar9 = &pWVar6.hitMarkerColor;
						pUVar1 = &pWVar6.hitMarkerColor;
						pUVar2 = &pWVar6.hitMarkerColor;
						pUVar3 = &pWVar6.hitMarkerColor;
					}
					else {
						pUVar9 = &pWVar6.hitMarkerKillColor;
						pUVar1 = &pWVar6.hitMarkerKillColor;
						pUVar2 = &pWVar6.hitMarkerKillColor;
						pUVar3 = &pWVar6.hitMarkerKillColor;
					}
					fVar13 = fVar16 * 0.4;
					if (fVar13 <= 0.01) {
						fVar13 = 0.01;
					}
					fVar13 = (fVar20 + fVar16 * -0.6) / fVar13;
					fVar12 = fVar13;
					if (1.0 < fVar13) {
						fVar12 = 1.0;
					}
					fVar12 = 1.0 - fVar12;
					if (fVar13 < 0.0) {
						fVar12 = 1.0;
					}
					if (this.mpb != null) {
						fVar21 = pUVar3.a;
						fVar13 = pUVar2.b;
						fVar15 = pUVar1.g;
						fVar20 = pUVar9.r;
						UnityEngine_MaterialPropertyBlock.Clear(this.mpb);
						pUVar11 = this.mpb;
						if ((Wardraft_Combat_HitMarkerX_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						if (pUVar11 != null) {
							value.a = fVar12 * fVar21;
							value.g = fVar15;
							value.r = fVar20;
							value.b = fVar13;
							UnityEngine_MaterialPropertyBlock.SetColor(pUVar11,Wardraft_Combat_HitMarkerX.ColorId,value);
							pUVar7 = pWVar10.renderer;
							if (pUVar7 != null) {
								pUVar11 = this.mpb;
								if (pcRam0000000005e1a1c0 == (code *)0x0) {
									pcRam0000000005e1a1c0 = (code *)func_0x026009d0(&UNK_01165df3 /* constant table: int[] {1953066581, 1735279993, 778399337, 1684956498} */);
								}
								(*pcRam0000000005e1a1c0)(pUVar7,pUVar11);
								return;
							}
						}
					}
				}
			}
		}
		LAB_02c018e0:
		ThrowNullReferenceException();
	}

	[CompilerGenerated]
	public int get_KillsShownLate()
	{
		return this._KillsShownLate_k__BackingField;
	}

	[CompilerGenerated]
	private void set_KillsShownLate(int value)
	{
		this._KillsShownLate_k__BackingField = value;
		return;
	}

	private HitMarkerX.Marker Take()
	{
		uint uVar1;
		MethodInfo *pMVar2;
		bool bVar3;
		System_Collections_Generic_List_HitMarkerX_Marker__o *pSVar4;
		UnityEngine_GameObject_o *__this_00;
		UnityEngine_Transform_o *__this_01;
		UnityEngine_Transform_o *parent;
		UnityEngine_MeshFilter_o *__this_02;
		UnityEngine_Mesh_o *value;
		UnityEngine_Renderer_o *__this_03;
		Wardraft_Combat_CombatSettings_o *pWVar5;
		Wardraft_Combat_DeathScreenSettings_o *pWVar6;
		Wardraft_Combat_HitMarkerX_Marker_o *pWVar7;
		MethodInfo *method_00;
		UnityEngine_Material_o **ppUVar8;
		Wardraft_Combat_HitMarkerX_Marker_array *pWVar9;
		UnityEngine_Object_o *x;
		System_Collections_Generic_List_Enumerator_T__o SStack_78;
		System_Collections_Generic_List_Enumerator_T__o SStack_60;

		SStack_60._list = 0x0;
		SStack_60._index = 0;
		SStack_60._version = 0;
		SStack_60._current = 0x0;
		if (this.markers == null) {
		LAB_02c012fc:
			ThrowNullReferenceException();
		}
		System_Collections_Generic_List<object>.GetEnumerator(&SStack_78,this.markers,  Method_System_Collections_Generic_List<HitMarkerX_Marker>_GetEnumerator__);
		SStack_60._index = SStack_78._index;
		SStack_60._version = SStack_78._version;
		SStack_60._list = SStack_78._list;
		SStack_60._current = SStack_78._current;
		while (bVar3 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_60,  Method_System_Collections_Generic_List_Enumerator<HitMarkerX_Marker>_MoveNext__), bVar3) {
			pWVar7 = SStack_60._current;
			if (*(bool *)((long)SStack_60._current + 0x29) == false) goto LAB_02c01028;
		}
		System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_60,  Method_System_Collections_Generic_List_Enumerator<HitMarkerX_Marker>_Dispose__);
		pSVar4 = this.markers;
		if (pSVar4 == null) goto LAB_02c012fc;
		if (pSVar4._size < 6) {
			__this_00 = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
			UnityEngine_GameObject.ctor(__this_00,"X");
			if (__this_00 == null) goto LAB_02c012fc;
			__this_01 = UnityEngine_GameObject.get_transform(__this_00);
			parent = UnityEngine_Component.get_transform(this);
			if (__this_01 == null) goto LAB_02c012fc;
			UnityEngine_Transform.SetParent(__this_01,parent,false);
			__this_02 =  UnityEngine_GameObject.AddComponent<object>(__this_00,  Method_UnityEngine_GameObject_AddComponent<MeshFilter>__);
			value = Wardraft_Combat_HitMarkerX.Mesh(this,method_00);
			if (__this_02 == null) goto LAB_02c012fc;
			UnityEngine_MeshFilter.set_sharedMesh(__this_02,value);
			__this_03 =  UnityEngine_GameObject.AddComponent<object>(__this_00,  Method_UnityEngine_GameObject_AddComponent<MeshRenderer>__);
			if ((Wardraft_Combat_HitMarkerX_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Combat_HitMarkerX_TypeInfo);
			}
			pWVar5 = Wardraft_Combat_CombatSettings.Get();
			if (pWVar5 == null) goto LAB_02c012fc;
			x = pWVar5.hitMarkerMaterial;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar3 = UnityEngine_Object.op_Inequality(x,null);
			if (bVar3) {
				if ((Wardraft_Combat_HitMarkerX_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pWVar5 = Wardraft_Combat_CombatSettings.Get();
				if (pWVar5 == null) goto LAB_02c012fc;
				ppUVar8 = &pWVar5.hitMarkerMaterial;
			}
			else {
				pWVar6 = Wardraft_Combat_DeathScreenSettings.Get((ulong)bVar3);
				if (pWVar6 == null) goto LAB_02c012fc;
				ppUVar8 = &pWVar6.overlayMaterial;
			}
			if (__this_03 != null) {
				UnityEngine_Renderer.set_sharedMaterial(__this_03,*ppUVar8);
				UnityEngine_Renderer.set_shadowCastingMode(__this_03,0);
				UnityEngine_Renderer.set_receiveShadows(__this_03,false);
				pWVar7 =  func_0x02600c80(Wardraft_Combat_HitMarkerX_Marker_TypeInfo);
				System_Object.ctor(pWVar7);
				if (pWVar7 != null) {
					pWVar7.renderer = __this_03;
					func_0x026009b8(&pWVar7.renderer,__this_03);
					pMVar2 = Method_System_Collections_Generic_List<HitMarkerX_Marker>_Add__;
					pSVar4 = this.markers;
					if (pSVar4 != null) {
						pWVar9 = pSVar4._items;
						pSVar4._version = pSVar4._version + 1;
						if (pWVar9 != null) {
							uVar1 = pSVar4._size;
							if (uVar1 < (uint)pWVar9.Length) {
								pSVar4._size = uVar1 + 1;
								pWVar9[(int)uVar1] = pWVar7;
								func_0x026009b8(pWVar9.m_Items + (int)uVar1,pWVar7);
								return pWVar7;
							}
							System_Collections_Generic_List<object>.AddWithResize(pSVar4,pWVar7, *(MethodInfo_3555838 **)(*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70));
							return pWVar7;
						}
					}
				}
			}
			goto LAB_02c012fc;
		}
		pWVar7 =  System_Collections_Generic_List<object>.get_Item(pSVar4,0,  Method_System_Collections_Generic_List<HitMarkerX_Marker>_get_Item__);
		if (this.markers == null) goto LAB_02c012fc;
		System_Collections_Generic_List<object>.GetEnumerator(&SStack_78,this.markers,  Method_System_Collections_Generic_List<HitMarkerX_Marker>_GetEnumerator__);
		SStack_60._index = SStack_78._index;
		SStack_60._version = SStack_78._version;
		SStack_60._list = SStack_78._list;
		SStack_60._current = SStack_78._current;
		while (bVar3 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_60,  Method_System_Collections_Generic_List_Enumerator<HitMarkerX_Marker>_MoveNext__), bVar3) {
			if (*(float *)((long)SStack_60._current + 0x24) < pWVar7.born) {
				pWVar7 = SStack_60._current;
			}
		}
		LAB_02c01028:
		System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_60,  Method_System_Collections_Generic_List_Enumerator<HitMarkerX_Marker>_Dispose__);
		return pWVar7;
	}

	private void LateUpdate()
	{
		Il2CppObject *m;
		bool bVar1;
		Wardraft_Combat_CombatSettings_o *pWVar2;
		UnityEngine_GameObject_o *__this_00;
		MethodInfo *extraout_x1;
		MethodInfo *in_x2;
		float fVar3;
		float fVar4;
		float fVar5;
		System_Collections_Generic_List_Enumerator_T__o SStack_88;
		System_Collections_Generic_List_Enumerator_T__o SStack_70;

		SStack_70._list = 0x0;
		SStack_70._index = 0;
		SStack_70._version = 0;
		SStack_70._current = 0x0;
		if (this.markers == null) {
			ThrowNullReferenceException(0,method);
		}
		System_Collections_Generic_List<object>.GetEnumerator(&SStack_88,this.markers,  Method_System_Collections_Generic_List<HitMarkerX_Marker>_GetEnumerator__);
		SStack_70._index = SStack_88._index;
		SStack_70._version = SStack_88._version;
		SStack_70._list = SStack_88._list;
		SStack_70._current = SStack_88._current;
		while( true ) {
			while( true ) {
				do {
					bVar1 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_70,  Method_System_Collections_Generic_List_Enumerator<HitMarkerX_Marker>_MoveNext__);
					m = SStack_70._current;
					if (!bVar1) {
						System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_70,  Method_System_Collections_Generic_List_Enumerator<HitMarkerX_Marker>_Dispose__);
						return;
					}
				} while (*(bool *)((long)SStack_70._current + 0x29) == false);
				fVar3 = UnityEngine_Time.get_time();
				fVar5 = *(float *)((long)m + 0x24);
				if ((Wardraft_Combat_HitMarkerX_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pWVar2 = Wardraft_Combat_CombatSettings.Get();
				fVar4 = 1.0;
				if (*(bool *)((long)m + 0x28) != false) {
					fVar4 = 1.5;
				}
				if (pWVar2.hitMarkerTime * fVar4 <= fVar3 - fVar5) break;
				Wardraft_Combat_HitMarkerX.Place(this,m,in_x2);
			}
			*(bool *)((long)m + 0x29) = false;
			__this_00 = UnityEngine_Component.get_gameObject(*(UnityEngine_Component_o **)((long)m + 0x10));
			if (__this_00 == null) break;
			in_x2 = 0x0;
			UnityEngine_GameObject.SetActive(__this_00,false);
		}
		ThrowNullReferenceException();
	}

	[BeforeRenderOrder(2080)]
	private void OnBeforeRender()
	{
		bool bVar1;
		MethodInfo *extraout_x1;
		MethodInfo *in_x2;
		System_Collections_Generic_List_Enumerator_T__o SStack_38;

		SStack_38._list = 0x0;
		SStack_38._index = 0;
		SStack_38._version = 0;
		SStack_38._current = 0x0;
		if (this.markers != null) {
			System_Collections_Generic_List<object>.GetEnumerator(&SStack_38,this.markers,  Method_System_Collections_Generic_List<HitMarkerX_Marker>_GetEnumerator__);
			while( true ) {
				bVar1 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_38,  Method_System_Collections_Generic_List_Enumerator<HitMarkerX_Marker>_MoveNext__);
				if (!bVar1) {
					System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_38,  Method_System_Collections_Generic_List_Enumerator<HitMarkerX_Marker>_Dispose__);
					return;
				}
				if (SStack_38._current == null) break;
				if (*(bool *)((long)SStack_38._current + 0x29) != false) {
					Wardraft_Combat_HitMarkerX.Place(this,SStack_38._current,in_x2);
				}
			}
			ThrowNullReferenceException();
		}
		ThrowNullReferenceException(0,method);
	}

	private void Place(HitMarkerX.Marker m)
	{
		UnityEngine_Color_o *pUVar1;
		UnityEngine_Color_o *pUVar2;
		UnityEngine_Color_o *pUVar3;
		bool bVar4;
		UnityEngine_Camera_o *pUVar5;
		Wardraft_Combat_CombatSettings_o *pWVar6;
		UnityEngine_Transform_o *__this_00;
		UnityEngine_MeshRenderer_o *pUVar7;
		UnityEngine_Vector3_StaticFields *pUVar8;
		UnityEngine_Color_o *pUVar9;
		UnityEngine_MaterialPropertyBlock_o *pUVar10;
		UnityEngine_Transform_o *__this_01;
		float fVar11;
		float fVar12;
		float fVar13;
		float fVar14;
		float fVar15;
		float fVar16;
		float fVar17;
		float fVar18;
		float fVar19;
		float fVar20;
		float fVar21;
		UnityEngine_Vector3_o UVar22;
		UnityEngine_Vector3_o UVar23;
		UnityEngine_Quaternion_o rotation;
		UnityEngine_Color_o value;
		UnityEngine_Vector3_o upwards;

		pUVar5 = UnityEngine_Camera.get_main();
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar4 = UnityEngine_Object.op_Inequality(pUVar5,null);
		__this_01 = 0x0;
		if (bVar4) {
			pUVar5 = UnityEngine_Camera.get_main();
			if (pUVar5 == null) goto LAB_02c018e0;
			__this_01 = UnityEngine_Component.get_transform(pUVar5);
		}
		if ((Wardraft_Combat_HitMarkerX_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar6 = Wardraft_Combat_CombatSettings.Get();
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar4 = UnityEngine_Object.op_Inequality(__this_01,null);
		if (bVar4) {
			if (__this_01 == null) goto LAB_02c018e0;
			UVar22 = UnityEngine_Transform.get_position(__this_01);
			fVar11 = UVar22.z;
			fVar13 = UVar22.y;
			fVar15 = UVar22.x;
			if (m == null) goto LAB_02c018e0;
		}
		else {
			if (m == null) goto LAB_02c018e0;
			fVar15 = (m.point).x;
			fVar13 = (m.point).y;
			fVar11 = (m.point).z;
			pUVar8 = UnityEngine_Vector3_TypeInfo.static_fields;
			fVar15 = fVar15 - (pUVar8.forwardVector).x;
			fVar13 = fVar13 - (pUVar8.forwardVector).y;
			fVar11 = fVar11 - (pUVar8.forwardVector).z;
		}
		fVar19 = (m.point).x;
		fVar20 = (m.point).y;
		fVar21 = (m.point).z;
		if ((System_Math_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if (pWVar6 != null) {
			fVar19 = fVar15 - fVar19;
			fVar20 = fVar13 - fVar20;
			fVar21 = fVar11 - fVar21;
			fVar12 = (pWVar6.hitMarkerSize).y;
			fVar14 = (pWVar6.hitMarkerSize).x;
			fVar19 = SQRT(fVar21 * fVar21 + fVar19 * fVar19 + fVar20 * fVar20) * pWVar6.hitMarkerAngularSize;
			if (fVar19 <= fVar12) {
				fVar12 = fVar19;
			}
			if (fVar19 < fVar14) {
				fVar12 = fVar14;
			}
			fVar19 = UnityEngine_Time.get_time();
			fVar19 = fVar19 - m.born;
			fVar20 = 1.0;
			if (m.kill != false) {
				fVar20 = 1.5;
			}
			fVar21 = fVar19 / 0.05;
			if (fVar21 < 0.0) {
				fVar21 = 0.0;
			}
			if (m.renderer != null) {
				fVar14 = pWVar6.hitMarkerTime;
				__this_00 = UnityEngine_Component.get_transform(m.renderer);
				UVar22 = m.point;
				fVar15 = fVar15 - (m.point).x;
				fVar13 = fVar13 - (m.point).y;
				fVar11 = fVar11 - (m.point).z;
				if (fVar15 * fVar15 + fVar13 * fVar13 + fVar11 * fVar11 <= 1e-06) {
					pUVar8 = UnityEngine_Vector3_TypeInfo.static_fields;
					fVar15 = (pUVar8.forwardVector).x;
					fVar13 = (pUVar8.forwardVector).y;
					fVar11 = (pUVar8.forwardVector).z;
				}
				else {
					fVar15 = -fVar15;
					fVar13 = -fVar13;
					fVar11 = -fVar11;
				}
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar4 = UnityEngine_Object.op_Inequality(__this_01,null);
				if (bVar4) {
					if (__this_01 == null) goto LAB_02c018e0;
					UVar23 = UnityEngine_Transform.get_up(__this_01);
					fVar18 = UVar23.z;
					fVar17 = UVar23.y;
					fVar16 = UVar23.x;
				}
				else {
					pUVar8 = UnityEngine_Vector3_TypeInfo.static_fields;
					fVar16 = (pUVar8.upVector).x;
					fVar17 = (pUVar8.upVector).y;
					fVar18 = (pUVar8.upVector).z;
				}
				UVar23.y = fVar13;
				UVar23.x = fVar15;
				UVar23.z = fVar11;
				upwards.y = fVar17;
				upwards.x = fVar16;
				upwards.z = fVar18;
				rotation = UnityEngine_Quaternion.LookRotation(UVar23,upwards);
				if (__this_00 != null) {
					fVar15 = fVar21 * -0.25 + 1.25;
					UnityEngine_Transform.SetPositionAndRotation(__this_00,UVar22,rotation);
					pUVar8 = UnityEngine_Vector3_TypeInfo.static_fields;
					fVar14 = fVar14 * fVar20;
					UVar22.x = fVar15 * fVar12 * (pUVar8.oneVector).x;
					UVar22.y = fVar15 * fVar12 * (pUVar8.oneVector).y;
					UVar22.z = fVar15 * fVar12 * (pUVar8.oneVector).z;
					UnityEngine_Transform.set_localScale(__this_00,UVar22);
					if (m.kill == false) {
						pUVar9 = &pWVar6.hitMarkerColor;
						pUVar1 = &pWVar6.hitMarkerColor;
						pUVar2 = &pWVar6.hitMarkerColor;
						pUVar3 = &pWVar6.hitMarkerColor;
					}
					else {
						pUVar9 = &pWVar6.hitMarkerKillColor;
						pUVar1 = &pWVar6.hitMarkerKillColor;
						pUVar2 = &pWVar6.hitMarkerKillColor;
						pUVar3 = &pWVar6.hitMarkerKillColor;
					}
					fVar15 = fVar14 * 0.4;
					if (fVar15 <= 0.01) {
						fVar15 = 0.01;
					}
					fVar15 = (fVar19 + fVar14 * -0.6) / fVar15;
					fVar11 = fVar15;
					if (1.0 < fVar15) {
						fVar11 = 1.0;
					}
					fVar11 = 1.0 - fVar11;
					if (fVar15 < 0.0) {
						fVar11 = 1.0;
					}
					if (this.mpb != null) {
						fVar20 = pUVar3.a;
						fVar15 = pUVar2.b;
						fVar13 = pUVar1.g;
						fVar19 = pUVar9.r;
						UnityEngine_MaterialPropertyBlock.Clear(this.mpb);
						pUVar10 = this.mpb;
						if ((Wardraft_Combat_HitMarkerX_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						if (pUVar10 != null) {
							value.a = fVar11 * fVar20;
							value.g = fVar13;
							value.r = fVar19;
							value.b = fVar15;
							UnityEngine_MaterialPropertyBlock.SetColor(pUVar10,Wardraft_Combat_HitMarkerX.ColorId,value);
							pUVar7 = m.renderer;
							if (pUVar7 != null) {
								pUVar10 = this.mpb;
								if (pcRam0000000005e1a1c0 == (code *)0x0) {
									pcRam0000000005e1a1c0 = (code *)func_0x026009d0(&UNK_01165df3 /* constant table: int[] {1953066581, 1735279993, 778399337, 1684956498} */);
								}
								(*pcRam0000000005e1a1c0)(pUVar7,pUVar10);
								return;
							}
						}
					}
				}
			}
		}
		LAB_02c018e0:
		ThrowNullReferenceException();
	}

	private Mesh Mesh()
	{
		int iVar1;
		uint uVar2;
		uint uVar3;
		MethodInfo *pMVar4;
		float fVar5;
		float fVar6;
		bool bVar7;
		System_Collections_Generic_List_Vector3__o *__this_00;
		System_Collections_Generic_List_int__o *__this_01;
		System_Collections_Generic_IEnumerable_T__o *collection;
		System_Collections_Generic_List_Color__o *__this_02;
		MethodInfo *extraout_x1;
		UnityEngine_Vector3_array *pUVar8;
		UnityEngine_Color_array *pUVar9;
		UnityEngine_Mesh_o **ppUVar10;
		UnityEngine_Object_o *pUVar11;
		int iVar12;
		undefined1 auVar13 [16];
		float fVar14;
		float fVar15;
		float fVar16;
		float fVar17;
		UnityEngine_Vector3_o item;
		UnityEngine_Vector3_o item_00;
		UnityEngine_Vector3_o item_01;
		UnityEngine_Vector3_o item_02;
		UnityEngine_Color_o item_03;
		float fStack_a8;
		float fStack_a4;

		ppUVar10 = &this.mesh;
		pUVar11 = *ppUVar10;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar7 = UnityEngine_Object.op_Inequality(pUVar11,null);
		if (!bVar7) {
			__this_00 =  func_0x02600c80(System_Collections_Generic_List<Vector3>_TypeInfo);
			System_Collections_Generic_List<Vector3>.ctor(__this_00, Method_System_Collections_Generic_List<Vector3>__ctor__);
			__this_01 =  func_0x02600c80(System_Collections_Generic_List<int>_TypeInfo);
			System_Collections_Generic_List<int>.ctor(__this_01,Method_System_Collections_Generic_List<int>__ctor__);
			if (__this_00 != null) {
				iVar12 = 0;
				do {
					func_0x05699b70(((float)iVar12 * 90.0 + 45.0) * 0.017453292,0x3c8efa35,&fStack_a4,&fStack_a8);
					fVar6 = fStack_a4;
					fVar5 = fStack_a8;
					pMVar4 = Method_System_Collections_Generic_List<Vector3>_Add__;
					uVar2 = __this_00._size;
					pUVar8 = __this_00._items;
					__this_00._version = __this_00._version + 1;
					if (pUVar8 == null) goto LAB_02c01ff8;
					fVar17 = fStack_a8 * 0.055;
					fVar14 = fStack_a8 * 0.16;
					fVar16 = fStack_a4 * -0.055;
					fVar15 = fStack_a4 * 0.16;
					item.x = fVar14 - fVar16;
					item.y = fVar15 - fVar17;
					if (uVar2 < (uint)pUVar8.Length) {
						__this_00._size = uVar2 + 1;
						pUVar8[(int)uVar2].x = item.x;
						pUVar8[(int)uVar2].y = item.y;
						pUVar8[(int)uVar2].z = 0.0;
					}
					else {
						item.z = 0.0;
						System_Collections_Generic_List<Vector3>.AddWithResize(__this_00,item, *(MethodInfo_35CCB3C **)(*(long *)(*(long *)(pMVar4 + 0x20) + 0xc0) + 0x70));
					}
					pMVar4 = Method_System_Collections_Generic_List<Vector3>_Add__;
					pUVar8 = __this_00._items;
					__this_00._version = __this_00._version + 1;
					if (pUVar8 == null) goto LAB_02c01ff8;
					uVar3 = __this_00._size;
					item_00.x = fVar14 + fVar16;
					item_00.y = fVar15 + fVar17;
					if (uVar3 < (uint)pUVar8.Length) {
						__this_00._size = uVar3 + 1;
						pUVar8[(int)uVar3].x = item_00.x;
						pUVar8[(int)uVar3].y = item_00.y;
						pUVar8[(int)uVar3].z = 0.0;
					}
					else {
						item_00.z = 0.0;
						System_Collections_Generic_List<Vector3>.AddWithResize(__this_00,item_00, *(MethodInfo_35CCB3C **)(*(long *)(*(long *)(pMVar4 + 0x20) + 0xc0) + 0x70));
					}
					pMVar4 = Method_System_Collections_Generic_List<Vector3>_Add__;
					pUVar8 = __this_00._items;
					__this_00._version = __this_00._version + 1;
					if (pUVar8 == null) goto LAB_02c01ff8;
					uVar3 = __this_00._size;
					item_01.x = fVar5 * 0.5 + fVar16;
					item_01.y = fVar6 * 0.5 + fVar17;
					if (uVar3 < (uint)pUVar8.Length) {
						__this_00._size = uVar3 + 1;
						pUVar8[(int)uVar3].x = item_01.x;
						pUVar8[(int)uVar3].y = item_01.y;
						pUVar8[(int)uVar3].z = 0.0;
					}
					else {
						item_01.z = 0.0;
						System_Collections_Generic_List<Vector3>.AddWithResize(__this_00,item_01, *(MethodInfo_35CCB3C **)(*(long *)(*(long *)(pMVar4 + 0x20) + 0xc0) + 0x70));
					}
					pMVar4 = Method_System_Collections_Generic_List<Vector3>_Add__;
					pUVar8 = __this_00._items;
					__this_00._version = __this_00._version + 1;
					if (pUVar8 == null) goto LAB_02c01ff8;
					uVar3 = __this_00._size;
					item_02.x = fVar5 * 0.5 - fVar16;
					item_02.y = fVar6 * 0.5 - fVar17;
					if (uVar3 < (uint)pUVar8.Length) {
						__this_00._size = uVar3 + 1;
						pUVar8[(int)uVar3].x = item_02.x;
						pUVar8[(int)uVar3].y = item_02.y;
						pUVar8[(int)uVar3].z = 0.0;
					}
					else {
						item_02.z = 0.0;
						System_Collections_Generic_List<Vector3>.AddWithResize(__this_00,item_02, *(MethodInfo_35CCB3C **)(*(long *)(*(long *)(pMVar4 + 0x20) + 0xc0) + 0x70));
					}
					collection =  func_0x02600adc(int___TypeInfo,0xc);
					if (collection == null) goto LAB_02c01ff8;
					uVar3 = *(uint *)(collection + 0x18);
					if ((uVar3 == 0) || (*(uint *)(collection + 0x20) = uVar2, uVar3 == 1)) {
		LAB_02c01ff4:
						ThrowIndexOutOfRangeException();
					}
					*(uint *)(collection + 0x24) = uVar2 + 1;
					if (uVar3 < 3) goto LAB_02c01ff4;
					iVar1 = uVar2 + 2;
					*(int *)(collection + 0x28) = iVar1;
					if (((uVar3 == 3) || (*(uint *)(collection + 0x2c) = uVar2, uVar3 < 5)) || (*(int *)(collection + 0x30) = iVar1, uVar3 == 5)) goto LAB_02c01ff4;
					*(uint *)(collection + 0x34) = uVar2 + 3;
					if ((((uVar3 < 7) || (*(uint *)(collection + 0x38) = uVar2, uVar3 == 7)) || ((*(int *)(collection + 0x3c) = iVar1, uVar3 < 9 || ((*(uint *)(collection + 0x40) = uVar2 + 1, uVar3 == 9 || (*(uint *)(collection + 0x44) = uVar2, uVar3 < 0xb)))))) || (*(uint *)(collection + 0x48) = uVar2 + 3, uVar3 == 0xb)) goto LAB_02c01ff4;
					*(int *)(collection + 0x4c) = iVar1;
					if (__this_01 == null) goto LAB_02c01ff8;
					System_Collections_Generic_List<int>.AddRange(__this_01,collection, Method_System_Collections_Generic_List<int>_AddRange__);
					iVar12 = iVar12 + 1;
				} while (iVar12 != 4);
				pUVar11 = func_0x02600c80(UnityEngine_Mesh_TypeInfo);
				UnityEngine_Mesh.ctor(pUVar11);
				if (pUVar11 != null) {
					UnityEngine_Object.set_name(pUVar11,"HitMarkerX");
					*ppUVar10 = pUVar11;
					func_0x026009b8(ppUVar10,pUVar11);
					if (*ppUVar10 != null) {
						UnityEngine_Mesh.SetVertices(*ppUVar10,__this_00);
						__this_02 =  func_0x02600c80(System_Collections_Generic_List<Color>_TypeInfo);
						System_Collections_Generic_List<Color>.ctor(__this_02, Method_System_Collections_Generic_List<Color>__ctor__);
						if (0 < __this_00._size) {
							iVar12 = 0;
							auVar13 = NEON_fmov(0x3f800000,4);
							do {
								pMVar4 = Method_System_Collections_Generic_List<Color>_Add__;
								if (__this_02 == null) goto LAB_02c01ff8;
								pUVar9 = __this_02._items;
								__this_02._version = __this_02._version + 1;
								if (pUVar9 == null) goto LAB_02c01ff8;
								uVar2 = __this_02._size;
								if (uVar2 < (uint)pUVar9.Length) {
									__this_02._size = uVar2 + 1;
									pUVar9[(int)uVar2].b = (float)(int)auVar13._8_8_;
									pUVar9[(int)uVar2].a = (float)(int)((ulong)auVar13._8_8_ >> 0x20);
									pUVar9[(int)uVar2].r = (float)(int)auVar13._0_8_;
									pUVar9[(int)uVar2].g = (float)(int)((ulong)auVar13._0_8_ >> 0x20);
								}
								else {
									item_03.b = 1.0;
									item_03.a = 1.0;
									item_03.r = 1.0;
									item_03.g = 1.0;
									System_Collections_Generic_List<Color>.AddWithResize(__this_02,item_03, *(MethodInfo_34C4EC4 **) (*(long *)(*(long *)(pMVar4 + 0x20) + 0xc0) + 0x70));
								}
								iVar12 = iVar12 + 1;
							} while (iVar12 < __this_00._size);
						}
						if (*ppUVar10 != null) {
							UnityEngine_Mesh.SetColors(*ppUVar10,__this_02);
							if (*ppUVar10 != null) {
								UnityEngine_Mesh.SetTriangles(*ppUVar10,__this_01,0);
								if (*ppUVar10 != null) {
									UnityEngine_Mesh.RecalculateBounds(*ppUVar10);
									goto LAB_02c01fc0;
								}
							}
						}
					}
				}
			}
		LAB_02c01ff8:
			ThrowNullReferenceException();
		}
		LAB_02c01fc0:
		return *ppUVar10;
	}

	public void .ctor()
	{
		System_Collections_Generic_List_HitMarkerX_Marker__o *__this_00;
		MethodInfo *extraout_x1;

		__this_00 =  func_0x02600c80(System_Collections_Generic_List<HitMarkerX_Marker>_TypeInfo,method);
		System_Collections_Generic_List<object>.ctor(__this_00, Method_System_Collections_Generic_List<HitMarkerX_Marker>__ctor__);
		this.markers = __this_00;
		func_0x026009b8(&this.markers,__this_00);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return;
	}

	private static void .cctor()
	{
		int iVar1;

		iVar1 = UnityEngine_Shader.PropertyToID("_Color");
		Wardraft_Combat_HitMarkerX.ColorId = iVar1;
		return;
	}
}

