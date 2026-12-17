// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: Wardraft.Combat
[DefaultExecutionOrder(1100)]
public class DeathCam : MonoBehaviour // TypeDefIndex: 1656
{
	// Fields
	[CompilerGenerated]
	private static DeathCam <Instance>k__BackingField; // 0x0
	public static Nullable<Vector2> InputOverride; // 0x8
	[CompilerGenerated]
	private bool <Active>k__BackingField; // 0x20
	[CompilerGenerated]
	private Vector3 <CorpseCenter>k__BackingField; // 0x24
	[CompilerGenerated]
	private float <ActualDistance>k__BackingField; // 0x30
	[CompilerGenerated]
	private int <BlockedFrames>k__BackingField; // 0x34
	private Player loco; // 0x38
	private Rigidbody rb; // 0x40
	private RigidbodyInterpolation savedInterpolation; // 0x48
	private Transform head; // 0x50
	private CorpseView corpse; // 0x58
	private Vector3 fallbackCenter; // 0x60
	private Vector3 pivot; // 0x6C
	private Vector3 pivotVel; // 0x78
	private float yaw; // 0x84
	private float elevation; // 0x88
	private float wantDist; // 0x8C
	private float shownDist; // 0x90
	private float yawVel; // 0x94
	private float zoomVel; // 0x98
	private float appliedYaw; // 0x9C
	private int lastFrame; // 0xA0
	private const float PivotLift = 0.15;
	private Vector3 camSpot; // 0xA4

	// Properties
	public static DeathCam Instance { get; set; }
	public bool Active { get; set; }
	public Vector3 CameraPosition { get; }
	public Vector3 CorpseCenter { get; set; }
	public Vector3 Pivot { get; }
	public float Yaw { get; }
	public float WantedDistance { get; }
	public float ActualDistance { get; set; }
	public int BlockedFrames { get; set; }
	private static DeathScreenSettings S { get; }
	public Vector3 CameraSpot { get; }

	// Methods

	[CompilerGenerated]
	public static DeathCam get_Instance()
	{
		return Wardraft_Combat_DeathCam._Instance_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_Instance(DeathCam value)
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_Combat_DeathCam_StaticFields *pWVar4;

		Wardraft_Combat_DeathCam._Instance_k__BackingField = value;
		pWVar4 = Wardraft_Combat_DeathCam_TypeInfo.static_fields;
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

	[CompilerGenerated]
	public bool get_Active()
	{
		return this._Active_k__BackingField;
	}

	[CompilerGenerated]
	private void set_Active(bool value)
	{
		this._Active_k__BackingField = value;
		return;
	}

	public Vector3 get_CameraPosition()
	{
		UnityEngine_Vector3_o UVar1;
		bool bVar2;
		MethodInfo *extraout_x1;
		UnityEngine_Transform_o *pUVar3;
		undefined8 uStack_30;
		float fStack_28;

		pUVar3 = this.head;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar2 = UnityEngine_Object.op_Inequality(pUVar3,null);
		if (bVar2) {
			pUVar3 = this.head;
			if (pUVar3 != null) {
				fStack_28 = 0.0;
				uStack_30 = 0;
				if (pcRam0000000005e1b320 == (code *)0x0) {
					pcRam0000000005e1b320 = (code *)func_0x026009d0(&UNK_0118be61 /* constant table: int[] {1953066581, 1735279993, 778399337, 1851880020} */,0);
				}
				(*pcRam0000000005e1b320)(pUVar3,&uStack_30);
				UVar1.z = fStack_28;
				UVar1.x = (float)(undefined4)uStack_30;
				UVar1.y = (float)uStack_30._4_4_;
				return UVar1;
			}
			ThrowNullReferenceException();
		}
		return UnityEngine_Vector3.zeroVector;
	}

	[CompilerGenerated]
	public Vector3 get_CorpseCenter()
	{
		return this._CorpseCenter_k__BackingField;
	}

	[CompilerGenerated]
	private void set_CorpseCenter(Vector3 value)
	{
		(this._CorpseCenter_k__BackingField).x = value.x;
		(this._CorpseCenter_k__BackingField).y = value.y;
		(this._CorpseCenter_k__BackingField).z = value.z;
		return;
	}

	public Vector3 get_Pivot()
	{
		return this.pivot;
	}

	public float get_Yaw()
	{
		return this.yaw;
	}

	public float get_WantedDistance()
	{
		return this.wantDist;
	}

	[CompilerGenerated]
	public float get_ActualDistance()
	{
		return this._ActualDistance_k__BackingField;
	}

	[CompilerGenerated]
	private void set_ActualDistance(float value)
	{
		this._ActualDistance_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public int get_BlockedFrames()
	{
		return this._BlockedFrames_k__BackingField;
	}

	[CompilerGenerated]
	private void set_BlockedFrames(int value)
	{
		this._BlockedFrames_k__BackingField = value;
		return;
	}

	private static DeathScreenSettings get_S()
	{
		bool bVar1;
		Wardraft_Combat_DeathScreenSettings_o *pWVar2;

		pWVar2 = Wardraft_Combat_DeathScreenSettings.cached;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Equality(pWVar2,null);
		if (bVar1) {
			pWVar2 =  UnityEngine_Resources.Load<object>("DeathScreenSettings",  Method_UnityEngine_Resources_Load<DeathScreenSettings>__);
			Wardraft_Combat_DeathScreenSettings.cached = pWVar2;
			func_0x026009b8(Wardraft_Combat_DeathScreenSettings_TypeInfo.static_fields,pWVar2);
			pWVar2 = Wardraft_Combat_DeathScreenSettings.cached;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Equality(pWVar2,null);
			if (bVar1) {
				pWVar2 =  UnityEngine_ScriptableObject.CreateInstance<object>( Method_UnityEngine_ScriptableObject_CreateInstance<DeathScreenSettings>__);
				Wardraft_Combat_DeathScreenSettings.cached = pWVar2;
				func_0x026009b8(Wardraft_Combat_DeathScreenSettings_TypeInfo.static_fields,pWVar2);
			}
		}
		return Wardraft_Combat_DeathScreenSettings.cached;
	}

	private void Awake()
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_Combat_DeathCam_StaticFields *pWVar4;

		Wardraft_Combat_DeathCam._Instance_k__BackingField = this;
		pWVar4 = Wardraft_Combat_DeathCam_TypeInfo.static_fields;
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

	private void OnDestroy()
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_Combat_DeathCam_StaticFields *pWVar4;
		MethodInfo *extraout_x1;
		Wardraft_Combat_DeathCam_o *x;

		x = Wardraft_Combat_DeathCam._Instance_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar3 = UnityEngine_Object.op_Equality(x,this);
		if (bVar3) {
			Wardraft_Combat_DeathCam._Instance_k__BackingField = 0x0;
			pWVar4 = Wardraft_Combat_DeathCam_TypeInfo.static_fields;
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
		UnityEngine_Events_UnityAction.ctor(__this_00,this, (longlong)Method_Wardraft_Combat_DeathCam_OnBeforeRender__);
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
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		UnityEngine_Events_UnityAction_o *__this_00;
		MethodInfo *extraout_x1;
		UnityEngine_Rigidbody_o **ppUVar4;
		UnityEngine_Object_o *x;

		__this_00 =  func_0x02600c80(UnityEngine_Events_UnityAction_TypeInfo,method);
		UnityEngine_Events_UnityAction.ctor(__this_00,this, (longlong)Method_Wardraft_Combat_DeathCam_OnBeforeRender__);
		if ((UnityEngine_Application_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		UnityEngine_Application.remove_onBeforeRender(__this_00);
		if (this._Active_k__BackingField != false) {
			ppUVar4 = &this.rb;
			x = *ppUVar4;
			this._Active_k__BackingField = false;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar3 = UnityEngine_Object.op_Inequality(x,null);
			if (bVar3) {
				UnityEngine_Rigidbody.set_interpolation(*ppUVar4,this.savedInterpolation);
			}
			this.rb = 0x0;
			if (iRam0000000006032b30 != 0) {
				puVar1 = (ulong *)(((ulong)ppUVar4 >> 0x12 & 0x7fff) * 8 + 0x5e66b08);
				do {
					cVar2 = '\x01';
					bVar3 = (bool)ExclusiveMonitorPass(puVar1,0x10);
					if (bVar3) {
						*puVar1 = *puVar1 | 1L << ((ulong)ppUVar4 >> 0xc & 0x3f);
						cVar2 = ExclusiveMonitorsStatus();
					}
				} while (cVar2 != '\0');
			}
			return;
		}
		return;
	}

	public void Begin(Player player, CorpseView body, Vector3 groundFallback, Vector3 deathHead, Vector3 headForward)
	{
		bool bVar1;
		int iVar2;
		UnityEngine_Camera_o *pUVar3;
		UnityEngine_Transform_o *pUVar4;
		UnityEngine_Rigidbody_o *pUVar5;
		Wardraft_Combat_DeathScreenSettings_o *pWVar6;
		GorillaLocomotion_Player_o *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *extraout_x1_03;
		MethodInfo *pMVar7;
		MethodInfo *method_00;
		UnityEngine_Vector3_StaticFields *pUVar8;
		UnityEngine_Vector3_c *pUVar9;
		GorillaLocomotion_Player_o **ppGVar10;
		UnityEngine_Rigidbody_o **ppUVar11;
		GorillaLocomotion_Player_o *pGVar12;
		UnityEngine_Object_o *pUVar13;
		UnityEngine_Transform_o **ppUVar14;
		char cVar15;
		undefined4 uVar16;
		undefined8 uVar17;
		undefined4 uVar18;
		undefined4 uVar19;
		float fVar20;
		float fVar21;
		float fVar22;
		undefined4 uVar23;
		undefined4 uVar24;
		undefined4 uVar25;
		undefined4 uVar26;
		undefined4 uVar27;
		float fVar28;
		undefined4 uVar29;
		undefined4 uVar30;
		undefined4 uVar31;
		undefined4 uVar32;
		undefined4 uVar33;
		undefined4 uVar34;
		undefined4 uVar35;
		undefined4 uVar36;
		float fVar37;
		undefined4 uVar38;
		undefined4 uVar39;
		float fVar40;
		undefined4 uVar41;
		undefined4 uVar42;
		UnityEngine_Vector3_o UVar43;
		UnityEngine_Vector3_o UVar44;
		UnityEngine_Vector3_o value;
		UnityEngine_Vector2_o UVar45;
		UnityEngine_Vector3_o target;

		pGVar12 = player;
		Wardraft_Combat_DeathCam.End(this,pGVar12);
		ppGVar10 = &this.loco;
		*ppGVar10 = player;
		func_0x026009b8(ppGVar10,player);
		pGVar12 = *ppGVar10;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Equality(pGVar12,null);
		if (bVar1) {
			return;
		}
		if (*ppGVar10 == null) goto LAB_02be7bdc;
		pUVar13 = (*ppGVar10).headCollider;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(pUVar13,null);
		if (bVar1) {
			if (*ppGVar10 == null) goto LAB_02be7bdc;
			pUVar3 = (*ppGVar10).headCollider;
		joined_r0x02be758c:
			if (pUVar3 == null) goto LAB_02be7bdc;
			pUVar4 = UnityEngine_Component.get_transform(pUVar3);
		}
		else {
			pUVar3 = UnityEngine_Camera.get_main();
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar1 = UnityEngine_Object.op_Inequality(pUVar3,null);
			pUVar4 = 0x0;
			if (bVar1) {
				pUVar3 = UnityEngine_Camera.get_main();
				goto joined_r0x02be758c;
			}
		}
		ppUVar14 = &this.head;
		*ppUVar14 = pUVar4;
		func_0x026009b8(ppUVar14);
		pUVar4 = *ppUVar14;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Equality(pUVar4,null);
		if (bVar1) {
			return;
		}
		if (*ppGVar10 == null) goto LAB_02be7bdc;
		pUVar5 =  UnityEngine_Component.GetComponent<object>(*ppGVar10, Method_UnityEngine_Component_GetComponent<Rigidbody>__);
		ppUVar11 = &this.rb;
		*ppUVar11 = pUVar5;
		func_0x026009b8(ppUVar11,pUVar5);
		pUVar13 = *ppUVar11;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		method_00 = 0x0;
		bVar1 = UnityEngine_Object.op_Inequality(pUVar13,null);
		if (bVar1) {
			if (*ppUVar11 == null) goto LAB_02be7bdc;
			iVar2 = UnityEngine_Rigidbody.get_interpolation(*ppUVar11);
			this.savedInterpolation = iVar2;
			if (this.rb == null) goto LAB_02be7bdc;
			method_00 = 0x0;
			UnityEngine_Rigidbody.set_interpolation(this.rb,0);
		}
		this.corpse = body;
		func_0x026009b8(&this.corpse,body);
		pMVar7 = extraout_x1_00;
		uVar17 = NEON_fmov(0x3e800000,4);
		pUVar8 = UnityEngine_Vector3_TypeInfo.static_fields;
		uVar19 = (pUVar8.upVector).x;
		uVar25 = (pUVar8.upVector).y;
		fVar28 = (pUVar8.upVector).z;
		(this.fallbackCenter).x = groundFallback.x + (float)uVar19 * (float)uVar17;
		(this.fallbackCenter).y = groundFallback.y + (float)uVar25 * (float)((ulong)uVar17 >> 0x20);
		(this.fallbackCenter).z = groundFallback.z + fVar28 * 0.25;
		UVar43 = Wardraft_Combat_DeathCam.Center(this,pMVar7);
		(this._CorpseCenter_k__BackingField).x = UVar43.x;
		(this._CorpseCenter_k__BackingField).y = UVar43.y;
		(this._CorpseCenter_k__BackingField).z = UVar43.z;
		pUVar9 = UnityEngine_Vector3_TypeInfo;
		pUVar8 = UnityEngine_Vector3_TypeInfo.static_fields;
		uVar31 = (pUVar8.upVector).x;
		uVar33 = (pUVar8.upVector).y;
		fVar28 = (pUVar8.upVector).z;
		(this.pivot).x = UVar43.x + (float)uVar31 * 0.15;
		(this.pivot).y = UVar43.y + (float)uVar33 * 0.15;
		(this.pivot).z = UVar43.z + fVar28 * 0.15;
		cVar15 = '\x01';
		pUVar8 = pUVar9.static_fields;
		fVar28 = (pUVar8.zeroVector).y;
		fVar20 = (pUVar8.zeroVector).z;
		(this.pivotVel).x = (pUVar8.zeroVector).x;
		(this.pivotVel).y = fVar28;
		(this.pivotVel).z = fVar20;
		if (cVar15 == '\0') {
			func_0x02600a0c(&UnityEngine_Vector3_TypeInfo);
			cRam0000000005e09137 = '\x01';
			pUVar9 = UnityEngine_Vector3_TypeInfo;
		}
		pUVar8 = pUVar9.static_fields;
		fVar28 = (pUVar8.upVector).x;
		uVar35 = (pUVar8.upVector).y;
		uVar36 = (pUVar8.upVector).z;
		fVar20 = (float)uVar36 * (float)uVar36 + fVar28 * fVar28 + (float)uVar35 * (float)uVar35;
		if (UnityEngine_Mathf.Epsilon <= fVar20) {
			fVar21 = headForward.z * (float)uVar36 + headForward.x * fVar28 + headForward.y * (float)uVar35;
			headForward.x = headForward.x - (fVar28 * fVar21) / fVar20;
			headForward.y = headForward.y - ((float)uVar35 * fVar21) / fVar20;
			headForward.z = headForward.z - ((float)uVar36 * fVar21) / fVar20;
		}
		fVar28 = headForward.x * headForward.x + headForward.y * headForward.y + headForward.z * headForward.z;
		if (fVar28 <= 0.0001) {
			pUVar8 = UnityEngine_Vector3_TypeInfo.static_fields;
			fVar20 = (pUVar8.forwardVector).x;
			uVar17._0_4_ = (pUVar8.forwardVector).y;
			uVar17._4_4_ = (pUVar8.forwardVector).z;
		}
		else {
			if ((System_Math_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			fVar28 = SQRT(fVar28);
			if (fVar28 <= 1e-05) {
				pUVar8 = UnityEngine_Vector3_TypeInfo.static_fields;
				fVar20 = (pUVar8.zeroVector).x;
				uVar17._0_4_ = (pUVar8.zeroVector).y;
				uVar17._4_4_ = (pUVar8.zeroVector).z;
			}
			else {
				fVar20 = headForward.x / fVar28;
				uVar17 = CONCAT44(headForward.z / fVar28,headForward.y / fVar28);
			}
		}
		pWVar6 = Wardraft_Combat_DeathScreenSettings.Get();
		if (pWVar6 == null) {
		LAB_02be7bdc:
			ThrowNullReferenceException();
		}
		fVar28 = pWVar6.startBack;
		pUVar8 = UnityEngine_Vector3_TypeInfo.static_fields;
		fVar21 = (pUVar8.upVector).x;
		uVar41 = (pUVar8.upVector).y;
		uVar42 = (pUVar8.upVector).z;
		pWVar6 = Wardraft_Combat_DeathScreenSettings.Get();
		if (pWVar6 == null) goto LAB_02be7bdc;
		fVar22 = pWVar6.startUp;
		uVar32 = (this.pivot).y;
		uVar34 = (this.pivot).z;
		fVar40 = (float)((ulong)uVar17 >> 0x20);
		fVar37 = ((deathHead.x - fVar20 * fVar28) + fVar21 * fVar22) - (this.pivot).x;
		fVar21 = ((deathHead.y - (float)uVar17 * fVar28) + (float)uVar41 * fVar22) - (float)uVar32;
		fVar28 = ((deathHead.z - fVar40 * fVar28) + (float)uVar42 * fVar22) - (float)uVar34;
		if (fVar37 * fVar37 + fVar21 * fVar21 + fVar28 * fVar28 < 0.0001) {
			pUVar8 = UnityEngine_Vector3_TypeInfo.static_fields;
			uVar23 = (pUVar8.upVector).y;
			uVar26 = (pUVar8.upVector).z;
			fVar37 = (pUVar8.upVector).x - fVar20;
			fVar21 = (float)uVar23 - (float)uVar17;
			fVar28 = (float)uVar26 - fVar40;
		}
		fVar20 = (float)func_0x05699b90(fVar37,fVar28);
		this.yaw = fVar20 * 57.29578;
		if ((System_Math_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		fVar28 = SQRT(fVar28 * fVar28 + fVar37 * fVar37 + fVar21 * fVar21);
		if (fVar28 <= 1e-05) {
			fVar21 = (UnityEngine_Vector3.zeroVector).y;
		}
		else {
			fVar21 = fVar21 / fVar28;
		}
		if (fVar21 < -1.0) {
			fVar21 = -1.0;
		}
		fVar20 = (float)func_0x05699bc0(fVar21);
		pWVar6 = Wardraft_Combat_DeathScreenSettings.Get();
		if (pWVar6 == null) goto LAB_02be7bdc;
		fVar21 = pWVar6.minElevation;
		pWVar6 = Wardraft_Combat_DeathScreenSettings.Get();
		if (pWVar6 == null) goto LAB_02be7bdc;
		fVar20 = fVar20 * 57.29578;
		fVar22 = pWVar6.maxElevation;
		if (fVar20 <= pWVar6.maxElevation) {
			fVar22 = fVar20;
		}
		if (fVar20 < fVar21) {
			fVar22 = fVar21;
		}
		this.elevation = fVar22;
		if ((System_Math_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar6 = Wardraft_Combat_DeathScreenSettings.Get();
		if (pWVar6 == null) goto LAB_02be7bdc;
		fVar20 = pWVar6.minDistance;
		pWVar6 = Wardraft_Combat_DeathScreenSettings.Get();
		if (pWVar6 == null) goto LAB_02be7bdc;
		fVar21 = pWVar6.maxDistance;
		this._Active_k__BackingField = true;
		if (fVar28 <= fVar21) {
			fVar21 = fVar28;
		}
		if (fVar28 < fVar20) {
			fVar21 = fVar20;
		}
		this.appliedYaw = this.yaw;
		this.yawVel = 0.0;
		this.zoomVel = 0.0;
		this._BlockedFrames_k__BackingField = 0;
		this.wantDist = fVar21;
		this.shownDist = fVar21;
		this.lastFrame = -1;
		pWVar6 = Wardraft_Combat_DeathScreenSettings.Get();
		UVar45 = Wardraft_Combat_DeathCam.ReadInput(pWVar6.stickDeadZone,pWVar6);
		fVar28 = UVar45.x;
		fVar20 = 1.0;
		pMVar7 = extraout_x1_02;
		if (0.001 < pWVar6.smoothTime) {
			fVar20 = (float)func_0x05699b80(-0.0 / pWVar6.smoothTime);
			fVar20 = 1.0 - fVar20;
			pMVar7 = extraout_x1_03;
		}
		fVar21 = fVar20;
		if (1.0 < fVar20) {
			fVar21 = 1.0;
		}
		if (fVar20 < 0.0) {
			fVar21 = 0.0;
		}
		uVar24 = pWVar6.orbitSpeed;
		uVar27 = pWVar6.zoomSpeed;
		uVar29 = this.yawVel;
		uVar30 = this.zoomVel;
		fVar28 = (float)uVar29 + (fVar28 * (float)uVar24 - (float)uVar29) * fVar21;
		fVar20 = (float)uVar30 + (-UVar45.y * (float)uVar27 - (float)uVar30) * fVar21;
		this.yawVel = fVar28;
		this.zoomVel = fVar20;
		this.yaw = this.yaw + fVar28 * 0.0;
		fVar20 = this.wantDist + fVar20 * 0.0;
		fVar28 = pWVar6.maxDistance;
		if (fVar20 <= pWVar6.maxDistance) {
			fVar28 = fVar20;
		}
		if (fVar20 < pWVar6.minDistance) {
			fVar28 = pWVar6.minDistance;
		}
		this.wantDist = fVar28;
		UVar44 = Wardraft_Combat_DeathCam.Center(this,pMVar7);
		(this._CorpseCenter_k__BackingField).x = UVar44.x;
		(this._CorpseCenter_k__BackingField).y = UVar44.y;
		(this._CorpseCenter_k__BackingField).z = UVar44.z;
		UVar43 = this.pivot;
		pUVar8 = UnityEngine_Vector3_TypeInfo.static_fields;
		target.x = UVar44.x + (pUVar8.upVector).x * 0.15;
		target.y = UVar44.y + (pUVar8.upVector).y * 0.15;
		target.z = UVar44.z + (pUVar8.upVector).z * 0.15;
		UVar43 = UnityEngine_Vector3.SmoothDamp(UVar43,target,&this.pivotVel,0.12,INFINITY,0.0);
		(this.pivot).x = UVar43.x;
		(this.pivot).y = UVar43.y;
		(this.pivot).z = UVar43.z;
		uVar38 = (this._CorpseCenter_k__BackingField).x;
		uVar39 = (this._CorpseCenter_k__BackingField).y;
		fVar28 = (this._CorpseCenter_k__BackingField).z;
		pUVar8 = UnityEngine_Vector3_TypeInfo.static_fields;
		uVar16 = (pUVar8.upVector).x;
		uVar18 = (pUVar8.upVector).y;
		fVar20 = (pUVar8.upVector).z;
		(this.pivot).x = (float)uVar38 + (float)uVar16 * 0.15;
		(this.pivot).y = (float)uVar39 + (float)uVar18 * 0.15;
		(this.pivot).z = fVar28 + fVar20 * 0.15;
		UVar43 = Wardraft_Combat_DeathCam.Solve(this.pivot,this._CorpseCenter_k__BackingField,this.yaw, this.elevation,&this.shownDist,this.wantDist, (bool *)&stack0xffffffffffffffec,method_00);
		(this.camSpot).x = UVar43.x;
		(this.camSpot).y = UVar43.y;
		(this.camSpot).z = UVar43.z;
		fVar21 = (this.pivot).x;
		fVar20 = (this.pivot).y;
		fVar28 = (this.pivot).z;
		fVar21 = UVar43.x - fVar21;
		fVar20 = UVar43.y - fVar20;
		fVar28 = UVar43.z - fVar28;
		if ((System_Math_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		this._ActualDistance_k__BackingField = SQRT(fVar28 * fVar28 + fVar21 * fVar21 + fVar20 * fVar20);
		if (this.loco == null) goto LAB_02be8294;
		fVar20 = (this.camSpot).x;
		fVar21 = (this.camSpot).y;
		fVar22 = (this.camSpot).z;
		pUVar4 = UnityEngine_Component.get_transform(this.loco);
		fVar28 = this.yaw - this.appliedYaw;
		fVar28 = fVar28 + (float)(int)(fVar28 / 360.0) * -360.0;
		if (fVar28 < 0.0) {
			fVar28 = 0.0;
		}
		fVar37 = fVar28 + -360.0;
		if (fVar28 <= 180.0) {
			fVar37 = fVar28;
		}
		if (ABS(fVar37) <= 0.0001) {
			if (pUVar4 == null) goto LAB_02be8294;
		}
		else {
			if (this.head == null) goto LAB_02be8294;
			UVar43 = UnityEngine_Transform.get_position(this.head);
			if (pUVar4 == null) goto LAB_02be8294;
			UnityEngine_Transform.RotateAround(pUVar4,UVar43,UnityEngine_Vector3.upVector,fVar37);
			this.appliedYaw = this.yaw;
		}
		UVar43 = UnityEngine_Transform.get_position(pUVar4);
		if (this.head != null) {
			UVar44 = UnityEngine_Transform.get_position(this.head);
			value.x = UVar43.x + (fVar20 - UVar44.x);
			value.y = UVar43.y + (fVar21 - UVar44.y);
			value.z = UVar43.z + (fVar22 - UVar44.z);
			UnityEngine_Transform.set_position(pUVar4,value);
			pUVar13 = this.rb;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Inequality(pUVar13,null);
			if (!bVar1) {
				return;
			}
			pUVar5 = this.rb;
			UVar43 = UnityEngine_Transform.get_position(pUVar4);
			if (pUVar5 != null) {
				UnityEngine_Rigidbody.set_position(pUVar5,UVar43);
				pUVar5 = this.rb;
				UnityEngine_Transform.get_rotation(pUVar4);
				if (pUVar5 != null) {
					if (pcRam0000000005e1c5a0 == (code *)0x0) {
						pcRam0000000005e1c5a0 = (code *)func_0x026009d0(&UNK_0117d4e7 /* constant table: int[] {1953066581, 1735279993, 778399337, 1768384850} */,0);
					}
					(*pcRam0000000005e1c5a0)(pUVar5,&stack0xffffffffffffffd0);
					return;
				}
			}
		}
		LAB_02be8294:
		ThrowNullReferenceException();
	}

	public void End()
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		MethodInfo *extraout_x1;
		UnityEngine_Rigidbody_o **ppUVar4;
		UnityEngine_Object_o *x;

		if (this._Active_k__BackingField != false) {
			ppUVar4 = &this.rb;
			x = *ppUVar4;
			this._Active_k__BackingField = false;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
			}
			bVar3 = UnityEngine_Object.op_Inequality(x,null);
			if (bVar3) {
				UnityEngine_Rigidbody.set_interpolation(*ppUVar4,this.savedInterpolation);
			}
			this.rb = 0x0;
			if (iRam0000000006032b30 != 0) {
				puVar1 = (ulong *)(((ulong)ppUVar4 >> 0x12 & 0x7fff) * 8 + 0x5e66b08);
				do {
					cVar2 = '\x01';
					bVar3 = (bool)ExclusiveMonitorPass(puVar1,0x10);
					if (bVar3) {
						*puVar1 = *puVar1 | 1L << ((ulong)ppUVar4 >> 0xc & 0x3f);
						cVar2 = ExclusiveMonitorsStatus();
					}
				} while (cVar2 != '\0');
			}
			return;
		}
		return;
	}

	private Vector3 Center()
	{
		bool bVar1;
		UnityEngine_Transform_o *pUVar2;
		MethodInfo *extraout_x1;
		MethodInfo *method_00;
		MethodInfo *method_01;
		Wardraft_Combat_CorpseView_o *pWVar3;
		float fVar4;
		float fVar5;
		float fVar6;
		UnityEngine_Vector3_o UVar7;

		pWVar3 = this.corpse;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Inequality(pWVar3,null);
		if (bVar1) {
			pWVar3 = this.corpse;
			if (pWVar3 == null) {
		LAB_02be7cac:
				ThrowNullReferenceException();
			}
			if (pWVar3.active != false) {
				pUVar2 = Wardraft_Combat_CorpseView.get_BodyTransform(pWVar3,method_00);
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Object_TypeInfo);
				}
				bVar1 = UnityEngine_Object.op_Inequality(pUVar2,null);
				if (bVar1) {
					if ((this.corpse == null) || (pUVar2 = Wardraft_Combat_CorpseView.get_BodyTransform(this.corpse,method_01), pUVar2 == null)) goto LAB_02be7cac;
					UVar7 = UnityEngine_Transform.get_position(pUVar2);
					fVar6 = UVar7.z;
					fVar5 = UVar7.y;
					fVar4 = UVar7.x;
					goto LAB_02be7ca0;
				}
			}
		}
		fVar4 = (this.fallbackCenter).x;
		fVar5 = (this.fallbackCenter).y;
		fVar6 = (this.fallbackCenter).z;
		LAB_02be7ca0:
		UVar7.y = fVar5;
		UVar7.x = fVar4;
		UVar7.z = fVar6;
		return UVar7;
	}

	private void LateUpdate()
	{
		ulong *puVar1;
		char cVar2;
		float angle;
		bool bVar3;
		int iVar4;
		int iVar5;
		Wardraft_Combat_DeathScreenSettings_o *method_00;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *method_01;
		MethodInfo *extraout_x1_01;
		MethodInfo *method_02;
		UnityEngine_Vector3_StaticFields *pUVar6;
		UnityEngine_Rigidbody_o **ppUVar7;
		GorillaLocomotion_Player_o *x;
		UnityEngine_Transform_o *pUVar8;
		UnityEngine_Object_o *pUVar9;
		UnityEngine_Rigidbody_o *pUVar10;
		float fVar11;
		undefined4 uVar12;
		float fVar13;
		float fVar14;
		undefined4 uVar15;
		undefined4 uVar16;
		undefined4 uVar17;
		undefined4 uVar18;
		undefined4 uVar19;
		undefined4 uVar20;
		undefined4 uVar21;
		float fVar22;
		UnityEngine_Vector3_o UVar23;
		UnityEngine_Vector3_o UVar24;
		UnityEngine_Vector3_o value;
		UnityEngine_Vector2_o UVar25;
		UnityEngine_Vector3_o target;

		if (this._Active_k__BackingField == false) {
			return;
		}
		x = this.loco;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar3 = UnityEngine_Object.op_Equality(x,null);
		if (bVar3) {
		Wardraft_Combat_DeathCam__End:
			if (this._Active_k__BackingField == false) {
				return;
			}
			ppUVar7 = &this.rb;
			pUVar9 = *ppUVar7;
			this._Active_k__BackingField = false;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar3 = UnityEngine_Object.op_Inequality(pUVar9,null);
			if (bVar3) {
				UnityEngine_Rigidbody.set_interpolation(*ppUVar7,this.savedInterpolation);
			}
			this.rb = 0x0;
			if (iRam0000000006032b30 != 0) {
				puVar1 = (ulong *)(((ulong)ppUVar7 >> 0x12 & 0x7fff) * 8 + 0x5e66b08);
				do {
					cVar2 = '\x01';
					bVar3 = (bool)ExclusiveMonitorPass(puVar1,0x10);
					if (bVar3) {
						*puVar1 = *puVar1 | 1L << ((ulong)ppUVar7 >> 0xc & 0x3f);
						cVar2 = ExclusiveMonitorsStatus();
					}
				} while (cVar2 != '\0');
			}
			return;
		}
		pUVar8 = this.head;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		method_02 = 0x0;
		bVar3 = UnityEngine_Object.op_Equality(pUVar8,null);
		if (bVar3) goto Wardraft_Combat_DeathCam__End;
		iVar5 = this.lastFrame;
		iVar4 = UnityEngine_Time.get_frameCount();
		if (iVar5 == iVar4) {
			return;
		}
		iVar5 = UnityEngine_Time.get_frameCount();
		this.lastFrame = iVar5;
		fVar13 = UnityEngine_Time.get_deltaTime();
		method_00 = Wardraft_Combat_DeathScreenSettings.Get();
		UVar25 = Wardraft_Combat_DeathCam.ReadInput(method_00.stickDeadZone,method_00);
		fVar11 = 1.0;
		method_01 = extraout_x1;
		if (0.001 < method_00.smoothTime) {
			fVar11 = (float)func_0x05699b80(-fVar13 / method_00.smoothTime);
			fVar11 = 1.0 - fVar11;
			method_01 = extraout_x1_00;
		}
		fVar14 = fVar11;
		if (1.0 < fVar11) {
			fVar14 = 1.0;
		}
		if (fVar11 < 0.0) {
			fVar14 = 0.0;
		}
		uVar16 = method_00.orbitSpeed;
		uVar17 = method_00.zoomSpeed;
		uVar18 = this.yawVel;
		uVar19 = this.zoomVel;
		fVar11 = (float)uVar18 + (UVar25.x * (float)uVar16 - (float)uVar18) * fVar14;
		fVar14 = (float)uVar19 + (-UVar25.y * (float)uVar17 - (float)uVar19) * fVar14;
		this.yawVel = fVar11;
		this.zoomVel = fVar14;
		this.yaw = this.yaw + fVar13 * fVar11;
		fVar14 = this.wantDist + fVar13 * fVar14;
		fVar11 = method_00.maxDistance;
		if (fVar14 <= method_00.maxDistance) {
			fVar11 = fVar14;
		}
		if (fVar14 < method_00.minDistance) {
			fVar11 = method_00.minDistance;
		}
		this.wantDist = fVar11;
		UVar23 = Wardraft_Combat_DeathCam.Center(this,method_01);
		(this._CorpseCenter_k__BackingField).x = UVar23.x;
		(this._CorpseCenter_k__BackingField).y = UVar23.y;
		(this._CorpseCenter_k__BackingField).z = UVar23.z;
		UVar24 = this.pivot;
		pUVar6 = UnityEngine_Vector3_TypeInfo.static_fields;
		target.x = UVar23.x + (pUVar6.upVector).x * 0.15;
		target.y = UVar23.y + (pUVar6.upVector).y * 0.15;
		target.z = UVar23.z + (pUVar6.upVector).z * 0.15;
		UVar24 = UnityEngine_Vector3.SmoothDamp(UVar24,target,&this.pivotVel,0.12,INFINITY,fVar13);
		(this.pivot).x = UVar24.x;
		(this.pivot).y = UVar24.y;
		(this.pivot).z = UVar24.z;
		if (fVar13 <= 0.0) {
			uVar20 = (this._CorpseCenter_k__BackingField).x;
			uVar21 = (this._CorpseCenter_k__BackingField).y;
			fVar13 = (this._CorpseCenter_k__BackingField).z;
			pUVar6 = UnityEngine_Vector3_TypeInfo.static_fields;
			uVar12 = (pUVar6.upVector).x;
			uVar15 = (pUVar6.upVector).y;
			fVar11 = (pUVar6.upVector).z;
			(this.pivot).x = (float)uVar20 + (float)uVar12 * 0.15;
			(this.pivot).y = (float)uVar21 + (float)uVar15 * 0.15;
			(this.pivot).z = fVar13 + fVar11 * 0.15;
		}
		UVar24 = Wardraft_Combat_DeathCam.Solve(this.pivot,this._CorpseCenter_k__BackingField,this.yaw, this.elevation,&this.shownDist,this.wantDist, (bool *)&stack0xffffffffffffffec,method_02);
		(this.camSpot).x = UVar24.x;
		(this.camSpot).y = UVar24.y;
		(this.camSpot).z = UVar24.z;
		fVar14 = (this.pivot).x;
		fVar11 = (this.pivot).y;
		fVar13 = (this.pivot).z;
		fVar14 = UVar24.x - fVar14;
		fVar11 = UVar24.y - fVar11;
		fVar13 = UVar24.z - fVar13;
		if ((System_Math_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		this._ActualDistance_k__BackingField = SQRT(fVar13 * fVar13 + fVar14 * fVar14 + fVar11 * fVar11);
		if (this.loco == null) goto LAB_02be8294;
		fVar11 = (this.camSpot).x;
		fVar14 = (this.camSpot).y;
		fVar22 = (this.camSpot).z;
		pUVar8 = UnityEngine_Component.get_transform(this.loco);
		fVar13 = this.yaw - this.appliedYaw;
		fVar13 = fVar13 + (float)(int)(fVar13 / 360.0) * -360.0;
		if (fVar13 < 0.0) {
			fVar13 = 0.0;
		}
		angle = fVar13 + -360.0;
		if (fVar13 <= 180.0) {
			angle = fVar13;
		}
		if (ABS(angle) <= 0.0001) {
			if (pUVar8 == null) goto LAB_02be8294;
		}
		else {
			if (this.head == null) goto LAB_02be8294;
			UVar24 = UnityEngine_Transform.get_position(this.head);
			if (pUVar8 == null) goto LAB_02be8294;
			UnityEngine_Transform.RotateAround(pUVar8,UVar24,UnityEngine_Vector3.upVector,angle);
			this.appliedYaw = this.yaw;
		}
		UVar24 = UnityEngine_Transform.get_position(pUVar8);
		if (this.head != null) {
			UVar23 = UnityEngine_Transform.get_position(this.head);
			value.x = UVar24.x + (fVar11 - UVar23.x);
			value.y = UVar24.y + (fVar14 - UVar23.y);
			value.z = UVar24.z + (fVar22 - UVar23.z);
			UnityEngine_Transform.set_position(pUVar8,value);
			pUVar9 = this.rb;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar3 = UnityEngine_Object.op_Inequality(pUVar9,null);
			if (!bVar3) {
				return;
			}
			pUVar10 = this.rb;
			UVar24 = UnityEngine_Transform.get_position(pUVar8);
			if (pUVar10 != null) {
				UnityEngine_Rigidbody.set_position(pUVar10,UVar24);
				pUVar10 = this.rb;
				UnityEngine_Transform.get_rotation(pUVar8);
				if (pUVar10 != null) {
					if (pcRam0000000005e1c5a0 == (code *)0x0) {
						pcRam0000000005e1c5a0 = (code *)func_0x026009d0(&UNK_0117d4e7 /* constant table: int[] {1953066581, 1735279993, 778399337, 1768384850} */,0);
					}
					(*pcRam0000000005e1c5a0)(pUVar10,&stack0xffffffffffffffd0);
					return;
				}
			}
		}
		LAB_02be8294:
		ThrowNullReferenceException();
	}

	[BeforeRenderOrder(2050)]
	private void OnBeforeRender()
	{
		float angle;
		bool bVar1;
		MethodInfo *extraout_x1;
		GorillaLocomotion_Player_o *x;
		UnityEngine_Transform_o *pUVar2;
		UnityEngine_Object_o *x_00;
		UnityEngine_Rigidbody_o *pUVar3;
		float fVar4;
		float fVar5;
		float fVar6;
		float fVar7;
		UnityEngine_Vector3_o UVar8;
		UnityEngine_Vector3_o UVar9;
		UnityEngine_Vector3_o value;

		if (this._Active_k__BackingField == false) {
			return;
		}
		x = this.loco;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Equality(x,null);
		if (bVar1) {
			return;
		}
		pUVar2 = this.head;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Equality(pUVar2,null);
		if (bVar1) {
			return;
		}
		if (this.loco == null) goto LAB_02be8294;
		fVar5 = (this.camSpot).x;
		fVar6 = (this.camSpot).y;
		fVar7 = (this.camSpot).z;
		pUVar2 = UnityEngine_Component.get_transform(this.loco);
		fVar4 = this.yaw - this.appliedYaw;
		fVar4 = fVar4 + (float)(int)(fVar4 / 360.0) * -360.0;
		if (fVar4 < 0.0) {
			fVar4 = 0.0;
		}
		angle = fVar4 + -360.0;
		if (fVar4 <= 180.0) {
			angle = fVar4;
		}
		if (ABS(angle) <= 0.0001) {
			if (pUVar2 == null) goto LAB_02be8294;
		}
		else {
			if (this.head == null) goto LAB_02be8294;
			UVar8 = UnityEngine_Transform.get_position(this.head);
			if (pUVar2 == null) goto LAB_02be8294;
			UnityEngine_Transform.RotateAround(pUVar2,UVar8,UnityEngine_Vector3.upVector,angle);
			this.appliedYaw = this.yaw;
		}
		UVar8 = UnityEngine_Transform.get_position(pUVar2);
		if (this.head != null) {
			UVar9 = UnityEngine_Transform.get_position(this.head);
			value.x = UVar8.x + (fVar5 - UVar9.x);
			value.y = UVar8.y + (fVar6 - UVar9.y);
			value.z = UVar8.z + (fVar7 - UVar9.z);
			UnityEngine_Transform.set_position(pUVar2,value);
			x_00 = this.rb;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Inequality(x_00,null);
			if (!bVar1) {
				return;
			}
			pUVar3 = this.rb;
			UVar8 = UnityEngine_Transform.get_position(pUVar2);
			if (pUVar3 != null) {
				UnityEngine_Rigidbody.set_position(pUVar3,UVar8);
				pUVar3 = this.rb;
				UnityEngine_Transform.get_rotation(pUVar2);
				if (pUVar3 != null) {
					if (pcRam0000000005e1c5a0 == (code *)0x0) {
						pcRam0000000005e1c5a0 = (code *)func_0x026009d0(&UNK_0117d4e7 /* constant table: int[] {1953066581, 1735279993, 778399337, 1768384850} */,0);
					}
					(*pcRam0000000005e1c5a0)(pUVar3,&stack0xffffffffffffffd0);
					return;
				}
			}
		}
		LAB_02be8294:
		ThrowNullReferenceException();
	}

	private void Step(float dt)
	{
		float angle;
		bool bVar1;
		Wardraft_Combat_DeathScreenSettings_o *method_00;
		UnityEngine_Transform_o *__this_00;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *method_01;
		MethodInfo *in_x2;
		UnityEngine_Vector3_StaticFields *pUVar2;
		UnityEngine_Object_o *x;
		UnityEngine_Rigidbody_o *pUVar3;
		float fVar4;
		undefined4 uVar5;
		float fVar6;
		undefined4 uVar7;
		undefined4 uVar8;
		undefined4 uVar9;
		undefined4 uVar10;
		undefined4 uVar11;
		undefined4 uVar12;
		undefined4 uVar13;
		float fVar14;
		float fVar15;
		UnityEngine_Vector3_o UVar16;
		UnityEngine_Vector3_o UVar17;
		UnityEngine_Vector3_o value;
		UnityEngine_Vector2_o UVar18;
		UnityEngine_Vector3_o target;

		method_00 = Wardraft_Combat_DeathScreenSettings.Get();
		UVar18 = Wardraft_Combat_DeathCam.ReadInput(method_00.stickDeadZone,method_00);
		fVar4 = 1.0;
		method_01 = extraout_x1;
		if (0.001 < method_00.smoothTime) {
			fVar4 = (float)func_0x05699b80(-dt / method_00.smoothTime);
			fVar4 = 1.0 - fVar4;
			method_01 = extraout_x1_00;
		}
		fVar6 = fVar4;
		if (1.0 < fVar4) {
			fVar6 = 1.0;
		}
		if (fVar4 < 0.0) {
			fVar6 = 0.0;
		}
		uVar8 = method_00.orbitSpeed;
		uVar9 = method_00.zoomSpeed;
		uVar10 = this.yawVel;
		uVar11 = this.zoomVel;
		fVar4 = (float)uVar10 + (UVar18.x * (float)uVar8 - (float)uVar10) * fVar6;
		fVar6 = (float)uVar11 + (-UVar18.y * (float)uVar9 - (float)uVar11) * fVar6;
		this.yawVel = fVar4;
		this.zoomVel = fVar6;
		this.yaw = this.yaw + dt * fVar4;
		fVar6 = this.wantDist + dt * fVar6;
		fVar4 = method_00.maxDistance;
		if (fVar6 <= method_00.maxDistance) {
			fVar4 = fVar6;
		}
		if (fVar6 < method_00.minDistance) {
			fVar4 = method_00.minDistance;
		}
		this.wantDist = fVar4;
		UVar16 = Wardraft_Combat_DeathCam.Center(this,method_01);
		(this._CorpseCenter_k__BackingField).x = UVar16.x;
		(this._CorpseCenter_k__BackingField).y = UVar16.y;
		(this._CorpseCenter_k__BackingField).z = UVar16.z;
		UVar17 = this.pivot;
		pUVar2 = UnityEngine_Vector3_TypeInfo.static_fields;
		target.x = UVar16.x + (pUVar2.upVector).x * 0.15;
		target.y = UVar16.y + (pUVar2.upVector).y * 0.15;
		target.z = UVar16.z + (pUVar2.upVector).z * 0.15;
		UVar17 = UnityEngine_Vector3.SmoothDamp(UVar17,target,&this.pivotVel,0.12,INFINITY,dt);
		(this.pivot).x = UVar17.x;
		(this.pivot).y = UVar17.y;
		(this.pivot).z = UVar17.z;
		if (dt <= 0.0) {
			uVar12 = (this._CorpseCenter_k__BackingField).x;
			uVar13 = (this._CorpseCenter_k__BackingField).y;
			fVar4 = (this._CorpseCenter_k__BackingField).z;
			pUVar2 = UnityEngine_Vector3_TypeInfo.static_fields;
			uVar5 = (pUVar2.upVector).x;
			uVar7 = (pUVar2.upVector).y;
			fVar6 = (pUVar2.upVector).z;
			(this.pivot).x = (float)uVar12 + (float)uVar5 * 0.15;
			(this.pivot).y = (float)uVar13 + (float)uVar7 * 0.15;
			(this.pivot).z = fVar4 + fVar6 * 0.15;
		}
		UVar17 = Wardraft_Combat_DeathCam.Solve(this.pivot,this._CorpseCenter_k__BackingField,this.yaw, this.elevation,&this.shownDist,this.wantDist, (bool *)&stack0xffffffffffffffec,in_x2);
		(this.camSpot).x = UVar17.x;
		(this.camSpot).y = UVar17.y;
		(this.camSpot).z = UVar17.z;
		fVar14 = (this.pivot).x;
		fVar6 = (this.pivot).y;
		fVar4 = (this.pivot).z;
		fVar14 = UVar17.x - fVar14;
		fVar6 = UVar17.y - fVar6;
		fVar4 = UVar17.z - fVar4;
		if ((System_Math_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		this._ActualDistance_k__BackingField = SQRT(fVar4 * fVar4 + fVar14 * fVar14 + fVar6 * fVar6);
		if (this.loco == null) goto LAB_02be8294;
		fVar6 = (this.camSpot).x;
		fVar14 = (this.camSpot).y;
		fVar15 = (this.camSpot).z;
		__this_00 = UnityEngine_Component.get_transform(this.loco);
		fVar4 = this.yaw - this.appliedYaw;
		fVar4 = fVar4 + (float)(int)(fVar4 / 360.0) * -360.0;
		if (fVar4 < 0.0) {
			fVar4 = 0.0;
		}
		angle = fVar4 + -360.0;
		if (fVar4 <= 180.0) {
			angle = fVar4;
		}
		if (ABS(angle) <= 0.0001) {
			if (__this_00 == null) goto LAB_02be8294;
		}
		else {
			if (this.head == null) goto LAB_02be8294;
			UVar17 = UnityEngine_Transform.get_position(this.head);
			if (__this_00 == null) goto LAB_02be8294;
			UnityEngine_Transform.RotateAround(__this_00,UVar17,UnityEngine_Vector3.upVector,angle);
			this.appliedYaw = this.yaw;
		}
		UVar17 = UnityEngine_Transform.get_position(__this_00);
		if (this.head != null) {
			UVar16 = UnityEngine_Transform.get_position(this.head);
			value.x = UVar17.x + (fVar6 - UVar16.x);
			value.y = UVar17.y + (fVar14 - UVar16.y);
			value.z = UVar17.z + (fVar15 - UVar16.z);
			UnityEngine_Transform.set_position(__this_00,value);
			x = this.rb;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Inequality(x,null);
			if (!bVar1) {
				return;
			}
			pUVar3 = this.rb;
			UVar17 = UnityEngine_Transform.get_position(__this_00);
			if (pUVar3 != null) {
				UnityEngine_Rigidbody.set_position(pUVar3,UVar17);
				pUVar3 = this.rb;
				UnityEngine_Transform.get_rotation(__this_00);
				if (pUVar3 != null) {
					if (pcRam0000000005e1c5a0 == (code *)0x0) {
						pcRam0000000005e1c5a0 = (code *)func_0x026009d0(&UNK_0117d4e7 /* constant table: int[] {1953066581, 1735279993, 778399337, 1768384850} */,0);
					}
					(*pcRam0000000005e1c5a0)(pUVar3,&stack0xffffffffffffffd0);
					return;
				}
			}
		}
		LAB_02be8294:
		ThrowNullReferenceException();
	}

	private static Vector2 ReadInput(float dead)
	{
		bool bVar1;
		System_Nullable_Vector2__o *this;
		float fVar2;
		float fVar3;
		UnityEngine_Vector2_o UVar4;
		UnityEngine_XR_InputDevice_o UStack_50;
		UnityEngine_XR_InputDevice_o UStack_40;
		UnityEngine_Vector2_o UStack_30;
		UnityEngine_Vector2_o UStack_28;

		UStack_30.x = 0.0;
		UStack_30.y = 0.0;
		UStack_28.x = 0.0;
		UStack_28.y = 0.0;
		UStack_40 = (UnityEngine_XR_InputDevice_o)ZEXT816(0);
		UStack_50 = (UnityEngine_XR_InputDevice_o)ZEXT816(0);
		this = &Wardraft_Combat_DeathCam.InputOverride;
		if (this.hasValue == false) {
			UStack_28 = UnityEngine_Vector2.zeroVector;
			UStack_30 = UnityEngine_Vector2.zeroVector;
			UStack_40 = UnityEngine_XR_InputDevices.GetDeviceAtXRNode(5);
			UStack_50 = UnityEngine_XR_InputDevices.GetDeviceAtXRNode(4);
			bVar1 = UnityEngine_XR_InputDevice.get_isValid(&UStack_40);
			if (bVar1) {
				if ((UnityEngine_XR_CommonUsages_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				UnityEngine_XR_InputDevice.TryGetFeatureValue(&UStack_40, (UnityEngine_XR_CommonUsages.primary2DAxis). _name_k__BackingField,&UStack_28);
			}
			bVar1 = UnityEngine_XR_InputDevice.get_isValid(&UStack_50);
			if (bVar1) {
				if ((UnityEngine_XR_CommonUsages_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				UnityEngine_XR_InputDevice.TryGetFeatureValue(&UStack_50, (UnityEngine_XR_CommonUsages.primary2DAxis). _name_k__BackingField,&UStack_30);
			}
			fVar3 = 0.0;
			fVar2 = 0.0;
			if (dead < ABS(UStack_28.x)) {
				fVar2 = dead;
				if (UStack_28.x < 0.0) {
					fVar2 = -dead;
				}
				fVar2 = (UStack_28.x - fVar2) / (1.0 - dead);
			}
			if (dead < ABS(UStack_30.y)) {
				fVar3 = dead;
				if (UStack_30.y < 0.0) {
					fVar3 = -dead;
				}
				fVar3 = (UStack_30.y - fVar3) / (1.0 - dead);
			}
		}
		else {
			UVar4 = System_Nullable<Vector2>.get_Value(this,Method_System_Nullable<Vector2>_get_Value__);
			fVar3 = UVar4.y;
			fVar2 = UVar4.x;
		}
		UVar4.y = fVar3;
		UVar4.x = fVar2;
		return UVar4;
	}

	private void Place()
	{
		float angle;
		bool bVar1;
		UnityEngine_Transform_o *__this_00;
		MethodInfo *in_x2;
		UnityEngine_Object_o *x;
		UnityEngine_Rigidbody_o *pUVar2;
		float fVar3;
		float fVar4;
		float fVar5;
		float fVar6;
		UnityEngine_Vector3_o UVar7;
		UnityEngine_Vector3_o value;
		UnityEngine_Vector3_o UVar8;

		UVar8 = Wardraft_Combat_DeathCam.Solve(this.pivot,this._CorpseCenter_k__BackingField,this.yaw, this.elevation,&this.shownDist,this.wantDist, (bool *)&stack0xffffffffffffffec,in_x2);
		(this.camSpot).x = UVar8.x;
		(this.camSpot).y = UVar8.y;
		(this.camSpot).z = UVar8.z;
		fVar3 = (this.pivot).x;
		fVar4 = (this.pivot).y;
		fVar5 = (this.pivot).z;
		fVar3 = UVar8.x - fVar3;
		fVar4 = UVar8.y - fVar4;
		fVar5 = UVar8.z - fVar5;
		if ((System_Math_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		this._ActualDistance_k__BackingField = SQRT(fVar5 * fVar5 + fVar3 * fVar3 + fVar4 * fVar4);
		if (this.loco == null) goto LAB_02be8294;
		fVar4 = (this.camSpot).x;
		fVar3 = (this.camSpot).y;
		fVar6 = (this.camSpot).z;
		__this_00 = UnityEngine_Component.get_transform(this.loco);
		fVar5 = this.yaw - this.appliedYaw;
		fVar5 = fVar5 + (float)(int)(fVar5 / 360.0) * -360.0;
		if (fVar5 < 0.0) {
			fVar5 = 0.0;
		}
		angle = fVar5 + -360.0;
		if (fVar5 <= 180.0) {
			angle = fVar5;
		}
		if (ABS(angle) <= 0.0001) {
			if (__this_00 == null) goto LAB_02be8294;
		}
		else {
			if (this.head == null) goto LAB_02be8294;
			UVar8 = UnityEngine_Transform.get_position(this.head);
			if (__this_00 == null) goto LAB_02be8294;
			UnityEngine_Transform.RotateAround(__this_00,UVar8,UnityEngine_Vector3.upVector,angle);
			this.appliedYaw = this.yaw;
		}
		UVar8 = UnityEngine_Transform.get_position(__this_00);
		if (this.head != null) {
			UVar7 = UnityEngine_Transform.get_position(this.head);
			value.x = UVar8.x + (fVar4 - UVar7.x);
			value.y = UVar8.y + (fVar3 - UVar7.y);
			value.z = UVar8.z + (fVar6 - UVar7.z);
			UnityEngine_Transform.set_position(__this_00,value);
			x = this.rb;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Inequality(x,null);
			if (!bVar1) {
				return;
			}
			pUVar2 = this.rb;
			UVar8 = UnityEngine_Transform.get_position(__this_00);
			if (pUVar2 != null) {
				UnityEngine_Rigidbody.set_position(pUVar2,UVar8);
				pUVar2 = this.rb;
				UnityEngine_Transform.get_rotation(__this_00);
				if (pUVar2 != null) {
					if (pcRam0000000005e1c5a0 == (code *)0x0) {
						pcRam0000000005e1c5a0 = (code *)func_0x026009d0(&UNK_0117d4e7 /* constant table: int[] {1953066581, 1735279993, 778399337, 1768384850} */,0);
					}
					(*pcRam0000000005e1c5a0)(pUVar2,&stack0xffffffffffffffd0);
					return;
				}
			}
		}
		LAB_02be8294:
		ThrowNullReferenceException();
	}

	public Vector3 get_CameraSpot()
	{
		return this.camSpot;
	}

	private void Pin()
	{
		float angle;
		bool bVar1;
		UnityEngine_Transform_o *__this_00;
		UnityEngine_Object_o *x;
		UnityEngine_Rigidbody_o *pUVar2;
		float fVar3;
		float fVar4;
		float fVar5;
		float fVar6;
		UnityEngine_Vector3_o UVar7;
		UnityEngine_Vector3_o UVar8;
		UnityEngine_Vector3_o value;

		if (this.loco == null) goto LAB_02be8294;
		fVar4 = (this.camSpot).x;
		fVar5 = (this.camSpot).y;
		fVar6 = (this.camSpot).z;
		__this_00 = UnityEngine_Component.get_transform(this.loco);
		fVar3 = this.yaw - this.appliedYaw;
		fVar3 = fVar3 + (float)(int)(fVar3 / 360.0) * -360.0;
		if (fVar3 < 0.0) {
			fVar3 = 0.0;
		}
		angle = fVar3 + -360.0;
		if (fVar3 <= 180.0) {
			angle = fVar3;
		}
		if (ABS(angle) <= 0.0001) {
			if (__this_00 == null) goto LAB_02be8294;
		}
		else {
			if (this.head == null) goto LAB_02be8294;
			UVar7 = UnityEngine_Transform.get_position(this.head);
			if (__this_00 == null) goto LAB_02be8294;
			UnityEngine_Transform.RotateAround(__this_00,UVar7,UnityEngine_Vector3.upVector,angle);
			this.appliedYaw = this.yaw;
		}
		UVar7 = UnityEngine_Transform.get_position(__this_00);
		if (this.head != null) {
			UVar8 = UnityEngine_Transform.get_position(this.head);
			value.x = UVar7.x + (fVar4 - UVar8.x);
			value.y = UVar7.y + (fVar5 - UVar8.y);
			value.z = UVar7.z + (fVar6 - UVar8.z);
			UnityEngine_Transform.set_position(__this_00,value);
			x = this.rb;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Inequality(x,null);
			if (!bVar1) {
				return;
			}
			pUVar2 = this.rb;
			UVar7 = UnityEngine_Transform.get_position(__this_00);
			if (pUVar2 != null) {
				UnityEngine_Rigidbody.set_position(pUVar2,UVar7);
				pUVar2 = this.rb;
				UnityEngine_Transform.get_rotation(__this_00);
				if (pUVar2 != null) {
					if (pcRam0000000005e1c5a0 == (code *)0x0) {
						pcRam0000000005e1c5a0 = (code *)func_0x026009d0(&UNK_0117d4e7 /* constant table: int[] {1953066581, 1735279993, 778399337, 1768384850} */,0);
					}
					(*pcRam0000000005e1c5a0)(pUVar2,&stack0xffffffffffffffd0);
					return;
				}
			}
		}
		LAB_02be8294:
		ThrowNullReferenceException();
	}

	public static Vector3 Solve(Vector3 pivotPoint, Vector3 corpse, float yawDeg, float elevationDeg, ref float shown, float wanted, out bool blocked)
	{
		bool bVar1;
		uint uVar2;
		uint uVar3;
		Wardraft_Combat_DeathScreenSettings_o *pWVar4;
		float fVar5;
		float fVar6;
		float fVar7;
		float fVar8;
		float fVar9;
		float fVar10;
		float fVar11;
		float fVar12;
		UnityEngine_Vector3_o start;
		UnityEngine_Vector3_o UVar13;
		UnityEngine_Vector3_o direction;
		float fStack_f0;
		float fStack_ec;
		float fStack_e8;
		float fStack_e4;
		UnityEngine_RaycastHit_o UStack_e0;
		UnityEngine_RaycastHit_o UStack_b0;

		fVar9 = pivotPoint.z;
		fVar7 = pivotPoint.y;
		fVar5 = pivotPoint.x;
		UStack_b0.m_UV.y = 0.0;
		UStack_b0.m_Collider = 0;
		UStack_b0.m_UV.x = 0.0;
		UStack_b0.m_Point.z = 0.0;
		UStack_b0.m_Normal.x = 0.0;
		UStack_b0.m_Point.x = 0.0;
		UStack_b0.m_Point.y = 0.0;
		UStack_b0.m_FaceID = 0;
		UStack_b0.m_Distance = 0.0;
		UStack_b0.m_Normal.y = 0.0;
		UStack_b0.m_Normal.z = 0.0;
		UStack_e0.m_UV.y = 0.0;
		UStack_e0.m_Collider = 0;
		UStack_e0.m_UV.x = 0.0;
		UStack_e0.m_Point.z = 0.0;
		UStack_e0.m_Normal.x = 0.0;
		UStack_e0.m_Point.x = 0.0;
		UStack_e0.m_Point.y = 0.0;
		UStack_e0.m_FaceID = 0;
		UStack_e0.m_Distance = 0.0;
		UStack_e0.m_Normal.y = 0.0;
		UStack_e0.m_Normal.z = 0.0;
		pWVar4 = Wardraft_Combat_DeathScreenSettings.Get();
		if ((Wardraft_Interaction_ItemPlacement_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Interaction_ItemPlacement_TypeInfo);
		}
		uVar2 = Wardraft_Interaction_ItemPlacement.get_WorldMask();
		if ((Wardraft_Combat_PlayerCombatState_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Combat_PlayerCombatState_TypeInfo);
		}
		uVar3 = Wardraft_Combat_PlayerCombatState.get_GroundMask();
		func_0x05699b70(elevationDeg * 0.017453292,&fStack_ec,&fStack_f0);
		func_0x05699b70(yawDeg * 0.017453292,&fStack_e4,&fStack_e8);
		if (pWVar4 != null) {
			fVar10 = pWVar4.maxDistance;
			if (fVar10 <= wanted) {
				wanted = fVar10;
			}
			fVar11 = fVar7 - corpse.y;
			if (0.001 < fStack_ec) {
				fVar6 = (pWVar4.maxHeight - fVar11) / fStack_ec;
				if (fVar6 <= 0.0) {
					fVar6 = 0.0;
				}
				if (fVar6 <= wanted) {
					wanted = fVar6;
				}
			}
			uVar2 = (uVar3 | uVar2) & 0xffffbfff;
			fVar6 = fVar5 - corpse.x;
			fVar12 = fVar9 - corpse.z;
			if ((System_Math_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			fVar8 = pWVar4.wallClearance;
			*blocked = false;
			fVar10 = fVar10 - SQRT(fVar12 * fVar12 + fVar6 * fVar6 + fVar11 * fVar11);
			if (fVar10 <= wanted) {
				wanted = fVar10;
			}
			if (fVar8 <= 0.02) {
				fVar8 = 0.02;
			}
			if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			fVar6 = fStack_e4 * fStack_f0;
			fVar11 = fStack_e8 * fStack_f0;
			bVar1 = UnityEngine_Physics.CheckSphere(pivotPoint,fVar8,uVar2,1);
			fVar10 = 0.04;
			if (!bVar1) {
				fVar10 = fVar8;
			}
			if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Physics_TypeInfo);
			}
			direction.y = fStack_ec;
			direction.x = fVar6;
			direction.z = fVar11;
			bVar1 = UnityEngine_Physics.SphereCast(pivotPoint,fVar10,direction,&UStack_b0,wanted,uVar2,1);
			if (bVar1) {
				fVar12 = UnityEngine_RaycastHit.get_distance(&UStack_b0);
				*blocked = true;
				wanted = fVar12 + -0.02;
				if (wanted < 0.0) {
					wanted = 0.0;
				}
			}
			if (0.0 < wanted) {
				if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				start.y = fVar7 + fStack_ec * wanted;
				start.x = fVar5 + fVar6 * wanted;
				start.z = fVar9 + fVar11 * wanted;
				bVar1 = UnityEngine_Physics.Linecast(start,pivotPoint,&UStack_e0,uVar2,1);
				if (bVar1) {
					fVar12 = UnityEngine_RaycastHit.get_distance(&UStack_e0);
					*blocked = true;
					wanted = (wanted - fVar12) - fVar10;
					if (wanted <= 0.0) {
						wanted = 0.0;
					}
				}
			}
			fVar12 = *shown;
			fVar10 = wanted;
			if (fVar12 <= wanted) {
				fVar8 = UnityEngine_Time.get_deltaTime();
				if (fVar8 <= 0.011) {
					fVar8 = 0.011;
				}
				fVar10 = fVar8 * 2.5;
				if (wanted - fVar12 < 0.0) {
					fVar10 = -(fVar8 * 2.5);
				}
				fVar10 = fVar12 + fVar10;
				if (ABS(wanted - fVar12) <= fVar8 * 2.5) {
					fVar10 = wanted;
				}
			}
			if (wanted <= fVar10) {
				fVar10 = wanted;
			}
			UVar13.y = fVar7 + fStack_ec * fVar10;
			UVar13.x = fVar5 + fVar6 * fVar10;
			UVar13.z = fVar9 + fVar11 * fVar10;
			*shown = fVar10;
			return UVar13;
		}
		ThrowNullReferenceException();
	}

	public void .ctor()
	{
		this.lastFrame = -1;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return;
	}
}

