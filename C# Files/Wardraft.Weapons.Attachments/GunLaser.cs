// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: Wardraft.Weapons.Attachments
[DefaultExecutionOrder(30020)]
public sealed class GunLaser : MonoBehaviour // TypeDefIndex: 173
{
	// Fields
	[Tooltip("The lens the beam leaves from (child of the laser module).")]
	public Transform emitter; // 0x20
	public MeshRenderer beam; // 0x28
	public MeshRenderer dot; // 0x30
	[Tooltip("Longest beam (m).")]
	public float maxRange; // 0x38
	[Tooltip("Dot size: this many radians across at any distance (min / max metres).")]
	public float dotAngle; // 0x3C
	public Vector2 dotSizeLimits; // 0x40
	public const float WidthScale = 1.65;
	public const float DotScale = 1.3;
	private Gun gun; // 0x48
	private static readonly RaycastHit[] hits; // 0x0
	private static int grabbableLayer; // 0x8
	[CompilerGenerated]
	private Vector3 <DotPoint>k__BackingField; // 0x50
	[CompilerGenerated]
	private bool <DotOnSurface>k__BackingField; // 0x5C
	[CompilerGenerated]
	private Collider <DotCollider>k__BackingField; // 0x60
	private GunAttachments attachments; // 0x68
	private bool frameDirty; // 0x70
	private Vector3 emitLocal; // 0x74
	private Vector3 dirLocal; // 0x80
	public const float ZeroDistance = 15;
	[CompilerGenerated]
	private Vector3 <BeamStart>k__BackingField; // 0x8C
	[CompilerGenerated]
	private float <BeamStartOffset>k__BackingField; // 0x98
	[CompilerGenerated]
	private Vector3 <BeamDir>k__BackingField; // 0x9C
	public const float OwnBodyReach = 0.3;
	private Func<Collider, bool> holderFilter; // 0xA8
	private static int hitboxLayer; // 0xC
	public const float HolderDotDistance = 0.08;
	public static Nullable<bool> TestLocalHeld; // 0x10
	private Grabbable grabbable; // 0xB0
	private MaterialPropertyBlock mpb; // 0xB8
	private float shownPull; // 0xC0
	private static readonly int NearPullId; // 0x14
	[CompilerGenerated]
	private Vector3 <DotSprite>k__BackingField; // 0xC4

	// Properties
	public Vector3 DotPoint { get; set; }
	public bool DotOnSurface { get; set; }
	public Collider DotCollider { get; set; }
	public Vector3 BeamStart { get; set; }
	public float BeamStartOffset { get; set; }
	public Vector3 BeamDir { get; set; }
	public Vector3 DotSprite { get; set; }
	public bool BeamShown { get; }
	public bool DotShown { get; }
	public bool InHand { get; }

	// Methods

	[CompilerGenerated]
	public Vector3 get_DotPoint()
	{
		return this._DotPoint_k__BackingField;
	}

	[CompilerGenerated]
	private void set_DotPoint(Vector3 value)
	{
		(this._DotPoint_k__BackingField).x = value.x;
		(this._DotPoint_k__BackingField).y = value.y;
		(this._DotPoint_k__BackingField).z = value.z;
		return;
	}

	[CompilerGenerated]
	public bool get_DotOnSurface()
	{
		return this._DotOnSurface_k__BackingField;
	}

	[CompilerGenerated]
	private void set_DotOnSurface(bool value)
	{
		this._DotOnSurface_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public Collider get_DotCollider()
	{
		return this._DotCollider_k__BackingField;
	}

	[CompilerGenerated]
	private void set_DotCollider(Collider value)
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		UnityEngine_Collider_o **ppUVar4;

		ppUVar4 = &this._DotCollider_k__BackingField;
		*ppUVar4 = value;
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

	public void Setup(Gun g)
	{
		bool bVar1;
		System_Action_o *pSVar2;
		Wardraft_Interaction_Grabbable_o *pWVar3;
		MethodInfo *pMVar4;
		Wardraft_Weapons_Attachments_GunAttachments_o **ppWVar5;
		Wardraft_Weapons_Attachments_GunAttachments_o *pWVar6;

		ppWVar5 = &this.attachments;
		pWVar6 = *ppWVar5;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(pWVar6,null);
		if (bVar1) {
			pWVar6 = this.attachments;
			pSVar2 = func_0x02600c80(System_Action_TypeInfo);
			pMVar4 = Method_Wardraft_Weapons_Attachments_GunLaser_MarkPartsDirty__;
			System_Action.ctor(pSVar2,this, (longlong)Method_Wardraft_Weapons_Attachments_GunLaser_MarkPartsDirty__);
			if (pWVar6 == null) goto LAB_029b6cec;
			Wardraft_Weapons_Attachments_GunAttachments.remove_Changed(pWVar6,pSVar2,pMVar4);
		}
		this.gun = g;
		func_0x026009b8(&this.gun,g);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(g,null);
		pWVar3 = 0x0;
		if (bVar1) {
			if (g == null) goto LAB_029b6cec;
			pWVar3 =  UnityEngine_Component.GetComponent<object>(g, Method_UnityEngine_Component_GetComponent<Grabbable>__);
		}
		this.grabbable = pWVar3;
		func_0x026009b8();
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(g,null);
		pWVar6 = 0x0;
		if (bVar1) {
			if (g == null) goto LAB_029b6cec;
			pWVar6 =  UnityEngine_Component.GetComponent<object>(g,  Method_UnityEngine_Component_GetComponent<GunAttachments>__);
		}
		*ppWVar5 = pWVar6;
		func_0x026009b8(ppWVar5);
		pWVar6 = *ppWVar5;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(pWVar6,null);
		if ((bVar1) && (bVar1 = UnityEngine_Behaviour.get_isActiveAndEnabled(this), bVar1)) {
			pWVar6 = this.attachments;
			pSVar2 = func_0x02600c80(System_Action_TypeInfo);
			pMVar4 = Method_Wardraft_Weapons_Attachments_GunLaser_MarkPartsDirty__;
			System_Action.ctor(pSVar2,this, (longlong)Method_Wardraft_Weapons_Attachments_GunLaser_MarkPartsDirty__);
			if (pWVar6 == null) {
		LAB_029b6cec:
				ThrowNullReferenceException();
			}
			Wardraft_Weapons_Attachments_GunAttachments.add_Changed(pWVar6,pSVar2,pMVar4);
		}
		this.frameDirty = true;
		return;
	}

	[CompilerGenerated]
	public Vector3 get_BeamStart()
	{
		return this._BeamStart_k__BackingField;
	}

	[CompilerGenerated]
	private void set_BeamStart(Vector3 value)
	{
		(this._BeamStart_k__BackingField).x = value.x;
		(this._BeamStart_k__BackingField).y = value.y;
		(this._BeamStart_k__BackingField).z = value.z;
		return;
	}

	[CompilerGenerated]
	public float get_BeamStartOffset()
	{
		return this._BeamStartOffset_k__BackingField;
	}

	[CompilerGenerated]
	private void set_BeamStartOffset(float value)
	{
		this._BeamStartOffset_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public Vector3 get_BeamDir()
	{
		return this._BeamDir_k__BackingField;
	}

	[CompilerGenerated]
	private void set_BeamDir(Vector3 value)
	{
		(this._BeamDir_k__BackingField).x = value.x;
		(this._BeamDir_k__BackingField).y = value.y;
		(this._BeamDir_k__BackingField).z = value.z;
		return;
	}

	private void MarkPartsDirty()
	{
		this.frameDirty = true;
		return;
	}

	private void RebuildFrame()
	{
		bool bVar1;
		UnityEngine_Transform_o *t;
		UnityEngine_Vector3_StaticFields *pUVar2;
		Wardraft_Weapons_Gun_o *__this_00;
		ulong uVar3;
		undefined8 uVar4;
		undefined4 uVar5;
		undefined4 uVar6;
		float fVar7;
		float fVar8;
		undefined8 uVar9;
		UnityEngine_Vector3_o UVar10;
		UnityEngine_Transform_o *pUStack_68;
		UnityEngine_Vector3_o UStack_60;
		UnityEngine_Vector3_o UStack_50;
		byte abStack_34 [4];

		UStack_50.z = 0.0;
		UStack_50.x = 0.0;
		UStack_50.y = 0.0;
		UStack_60.z = 0.0;
		pUStack_68 = 0x0;
		UStack_60.x = 0.0;
		UStack_60.y = 0.0;
		abStack_34[0] = 0;
		this.frameDirty = false;
		if (this.gun != null) {
			UVar10 = Wardraft_Weapons_Gun.LocalPoint(this.gun,this.emitter);
			__this_00 = this.gun;
			(this.emitLocal).x = UVar10.x;
			(this.emitLocal).y = UVar10.y;
			(this.emitLocal).z = UVar10.z;
			if (__this_00 != null) {
				t = Wardraft_Weapons_Gun.get_BoreTipTransform(__this_00);
				UVar10 = Wardraft_Weapons_Gun.LocalPoint(__this_00,t);
				if (this.gun != null) {
					pUVar2 = UnityEngine_Vector3_TypeInfo.static_fields;
					fVar8 = (pUVar2.forwardVector).z;
					uVar3._0_4_ = (pUVar2.forwardVector).x;
					uVar3._4_4_ = (pUVar2.forwardVector).y;
					bVar1 = Wardraft_Weapons_Gun.SightLine(this.gun,&UStack_60,&UStack_50,abStack_34,&pUStack_68);
					uVar3 = UStack_50._0_8_ ^ (UStack_50._0_8_ ^ uVar3) & ~CONCAT44((int)((uint)bVar1 << 0x1f) >> 0x1f,(int)((uint)bVar1 << 0x1f) >> 0x1f);
					uVar4 = NEON_fmov(0x41700000,4);
					uVar5 = (this.emitLocal).x;
					uVar6 = (this.emitLocal).y;
					fVar7 = UStack_50.z;
					if (!bVar1) {
						fVar7 = fVar8;
					}
					uVar9._0_4_ = (UVar10.x + (float)uVar3 * (float)uVar4) - (float)uVar5;
					uVar9._4_4_ = (UVar10.y + (float)(uVar3 >> 0x20) * (float)((ulong)uVar4 >> 0x20)) - (float)uVar6;
					fVar7 = (UVar10.z + fVar7 * 15.0) - (this.emitLocal).z;
					UStack_60._0_8_ = uVar9;
					UStack_60.z = fVar7;
					if ((System_Math_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					fVar8 = SQRT(fVar7 * fVar7 + (float)uVar9 * (float)uVar9 + uVar9._4_4_ * uVar9._4_4_);
					if (fVar8 <= 1e-05) {
						pUVar2 = UnityEngine_Vector3_TypeInfo.static_fields;
						uVar4._0_4_ = (pUVar2.zeroVector).x;
						uVar4._4_4_ = (pUVar2.zeroVector).y;
						fVar7 = (pUVar2.zeroVector).z;
					}
					else {
						uVar4 = CONCAT44(uVar9._4_4_ / fVar8,(float)uVar9 / fVar8);
						fVar7 = fVar7 / fVar8;
					}
					(this.dirLocal).x = (float)(int)uVar4;
					(this.dirLocal).y = (float)(int)((ulong)uVar4 >> 0x20);
					(this.dirLocal).z = fVar7;
					return;
				}
			}
		}
		ThrowNullReferenceException();
	}

	private void Awake()
	{
		bool bVar1;
		Wardraft_Interaction_Grabbable_o *pWVar2;
		UnityEngine_MeshRenderer_o *pUVar3;
		MethodInfo *extraout_x1;
		Wardraft_Weapons_Gun_o **ppWVar4;
		UnityEngine_Object_o *pUVar5;
		Wardraft_Weapons_Gun_o *pWVar6;

		ppWVar4 = &this.gun;
		pWVar6 = *ppWVar4;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Equality(pWVar6,null);
		if (bVar1) {
			pWVar6 =  UnityEngine_Component.GetComponentInParent<object>(this,  Method_UnityEngine_Component_GetComponentInParent<Gun>__);
			this.gun = pWVar6;
			func_0x026009b8(ppWVar4,pWVar6);
		}
		pWVar6 = *ppWVar4;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(pWVar6,null);
		if (bVar1) {
			if (*ppWVar4 == null) goto LAB_029b7a9c;
			pWVar2 =  UnityEngine_Component.GetComponent<object>(*ppWVar4, Method_UnityEngine_Component_GetComponent<Grabbable>__);
			this.grabbable = pWVar2;
			func_0x026009b8();
		}
		pUVar5 = this.beam;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(pUVar5,null);
		if (bVar1) {
			if (this.beam == null) goto LAB_029b7a9c;
			UnityEngine_Renderer.set_shadowCastingMode(this.beam,0);
		}
		pUVar5 = this.dot;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(pUVar5,null);
		if (!bVar1) {
			return;
		}
		pUVar3 = this.dot;
		if (pUVar3 != null) {
			if (pcRam0000000005e1a200 == (code *)0x0) {
				pcRam0000000005e1a200 = (code *)func_0x026009d0(&UNK_0116c8b7 /* constant table: int[] {1953066581, 1735279993, 778399337, 1684956498} */);
			}
			(*pcRam0000000005e1a200)(pUVar3,0);
			return;
		}
		LAB_029b7a9c:
		ThrowNullReferenceException();
	}

	private void OnEnable()
	{
		bool bVar1;
		uint uVar2;
		int iVar3;
		uint uVar4;
		System_Action_o *pSVar5;
		UnityEngine_Events_UnityAction_o *__this_00;
		System_Delegate_o *pSVar6;
		MethodInfo *extraout_x1;
		undefined8 uVar7;
		undefined8 extraout_x1_00;
		undefined8 extraout_x1_01;
		MethodInfo *pMVar8;
		System_Collections_Generic_List_BeforeRenderHelper_OrderBlock__o *pSVar9;
		Il2CppObject *obj;
		int iVar10;
		Wardraft_Weapons_Attachments_GunAttachments_o *pWVar11;
		UnityEngine_Object_o *x;
		UnityEngine_Renderer_o *__this_01;
		Wardraft_Weapons_Gun_o *x_00;
		undefined1 auVar12 [16];
		System_Delegate_o *pSStack_68;
		ulong uStack_60;
		System_Delegate_o *apSStack_58 [2];
		bool abStack_44 [4];

		pWVar11 = this.attachments;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Inequality(pWVar11,null);
		if (bVar1) {
			pWVar11 = this.attachments;
			pSVar5 = func_0x02600c80(System_Action_TypeInfo);
			pMVar8 = Method_Wardraft_Weapons_Attachments_GunLaser_MarkPartsDirty__;
			System_Action.ctor(pSVar5,this, (longlong)Method_Wardraft_Weapons_Attachments_GunLaser_MarkPartsDirty__);
			if (pWVar11 == null) goto LAB_029b7c7c;
			Wardraft_Weapons_Attachments_GunAttachments.remove_Changed(pWVar11,pSVar5,pMVar8);
			pWVar11 = this.attachments;
			pSVar5 = func_0x02600c80(System_Action_TypeInfo);
			pMVar8 = Method_Wardraft_Weapons_Attachments_GunLaser_MarkPartsDirty__;
			System_Action.ctor(pSVar5,this, (longlong)Method_Wardraft_Weapons_Attachments_GunLaser_MarkPartsDirty__);
			if (pWVar11 == null) goto LAB_029b7c7c;
			Wardraft_Weapons_Attachments_GunAttachments.add_Changed(pWVar11,pSVar5,pMVar8);
		}
		this.frameDirty = true;
		x = this.beam;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(x,null);
		if (bVar1) {
			__this_01 = this.beam;
			x_00 = this.gun;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Equality(x_00,null);
			if (__this_01 == null) {
		LAB_029b7c7c:
				ThrowNullReferenceException();
			}
			UnityEngine_Renderer.set_enabled(__this_01,bVar1);
		}
		__this_00 =  func_0x02600c80(UnityEngine_Events_UnityAction_TypeInfo);
		UnityEngine_Events_UnityAction.ctor(__this_00,this, (longlong)Method_Wardraft_Weapons_Attachments_GunLaser_OnBeforeRender__);
		if ((UnityEngine_Application_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		uVar7 = 0;
		if ((UnityEngine_BeforeRenderHelper_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			uVar7 = extraout_x1_01;
		}
		uStack_60 = 0;
		apSStack_58[0] = 0x0;
		pSStack_68 = 0x0;
		if ((UnityEngine_BeforeRenderHelper_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		uVar2 = FUN_0543fdf8(__this_00);
		obj = UnityEngine_BeforeRenderHelper.s_OrderBlocks;
		abStack_44[0] = false;
		System_Threading_Monitor.Enter(obj,abStack_44);
		iVar10 = 0;
		do {
			if ((UnityEngine_BeforeRenderHelper_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_BeforeRenderHelper_TypeInfo);
			}
			pSVar9 = UnityEngine_BeforeRenderHelper.s_OrderBlocks;
			if (*(int *)(pSVar9 + 0x18) <= iVar10) {
		LAB_05434f38:
				apSStack_58[0] = 0x0;
				uStack_60 = (ulong)uVar2;
				pSVar6 = System_Delegate.Combine(0x0,__this_00);
				if (pSVar6 != null) {
					if (pSVar6.klass != UnityEngine_Events_UnityAction_TypeInfo) {
						ThrowInvalidCastException(pSVar6);
					}
					if (pSVar6.klass != UnityEngine_Events_UnityAction_TypeInfo) {
						apSStack_58[0] = pSVar6;
						ThrowInvalidCastException(pSVar6);
					}
				}
				apSStack_58[0] = pSVar6;
				func_0x026009b8(apSStack_58,pSVar6);
				if ((UnityEngine_BeforeRenderHelper_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pSVar9 = UnityEngine_BeforeRenderHelper.s_OrderBlocks;
				FUN_036e7ce8(pSVar9,iVar10,uStack_60,apSStack_58[0], Method_System_Collections_Generic_List<BeforeRenderHelper_OrderBlock>_Insert__);
				goto LAB_05435074;
			}
			if ((UnityEngine_BeforeRenderHelper_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_BeforeRenderHelper_TypeInfo);
				pSVar9 = UnityEngine_BeforeRenderHelper.s_OrderBlocks;
			}
			iVar3 = FUN_036e6bd4(pSVar9,iVar10, Method_System_Collections_Generic_List<BeforeRenderHelper_OrderBlock>_get_Item__);
			if ((int)uVar2 < iVar3) goto LAB_05434f38;
			if ((UnityEngine_BeforeRenderHelper_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar9 = UnityEngine_BeforeRenderHelper.s_OrderBlocks;
			uVar4 = FUN_036e6bd4(pSVar9,iVar10, Method_System_Collections_Generic_List<BeforeRenderHelper_OrderBlock>_get_Item__);
			if (uVar2 == uVar4) {
				if ((UnityEngine_BeforeRenderHelper_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pSVar9 = UnityEngine_BeforeRenderHelper.s_OrderBlocks;
				auVar12 = FUN_036e6bd4(pSVar9,iVar10, Method_System_Collections_Generic_List<BeforeRenderHelper_OrderBlock>_get_Item__);
				pSStack_68 = auVar12._8_8_;
				pSVar6 = System_Delegate.Combine(pSStack_68,__this_00);
				if (pSVar6 != null) {
					if (pSVar6.klass != UnityEngine_Events_UnityAction_TypeInfo) {
						ThrowInvalidCastException(pSVar6);
					}
					if (pSVar6.klass != UnityEngine_Events_UnityAction_TypeInfo) {
						pSStack_68 = pSVar6;
						ThrowInvalidCastException(pSVar6);
					}
				}
				pSStack_68 = pSVar6;
				func_0x026009b8(&pSStack_68,pSVar6);
				pSVar9 = UnityEngine_BeforeRenderHelper.s_OrderBlocks;
				FUN_036e6c2c(pSVar9,iVar10,auVar12._0_8_,pSStack_68, Method_System_Collections_Generic_List<BeforeRenderHelper_OrderBlock>_set_Item__);
		LAB_05435074:
				if (abStack_44[0] != false) {
					System_Threading_Monitor.Exit(obj);
				}
				return;
			}
			iVar10 = iVar10 + 1;
		} while( true );
	}

	private void OnDisable()
	{
		bool bVar1;
		UnityEngine_Events_UnityAction_o *__this_00;
		System_Action_o *__this_01;
		UnityEngine_MeshRenderer_o *pUVar2;
		MethodInfo *extraout_x1;
		MethodInfo *method_00;
		Wardraft_Weapons_Attachments_GunAttachments_o *pWVar3;
		UnityEngine_Object_o *pUVar4;

		__this_00 =  func_0x02600c80(UnityEngine_Events_UnityAction_TypeInfo,method);
		UnityEngine_Events_UnityAction.ctor(__this_00,this, (longlong)Method_Wardraft_Weapons_Attachments_GunLaser_OnBeforeRender__);
		if ((UnityEngine_Application_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		UnityEngine_Application.remove_onBeforeRender(__this_00);
		pWVar3 = this.attachments;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(pWVar3,null);
		if (bVar1) {
			pWVar3 = this.attachments;
			__this_01 = func_0x02600c80(System_Action_TypeInfo);
			method_00 = Method_Wardraft_Weapons_Attachments_GunLaser_MarkPartsDirty__;
			System_Action.ctor(__this_01,this, (longlong)Method_Wardraft_Weapons_Attachments_GunLaser_MarkPartsDirty__);
			if (pWVar3 == null) goto LAB_029b7e40;
			Wardraft_Weapons_Attachments_GunAttachments.remove_Changed(pWVar3,__this_01,method_00);
		}
		pUVar4 = this.beam;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(pUVar4,null);
		if (bVar1) {
			if (this.beam == null) goto LAB_029b7e40;
			UnityEngine_Renderer.set_enabled(this.beam,false);
		}
		pUVar4 = this.dot;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(pUVar4,null);
		if (!bVar1) {
			return;
		}
		pUVar2 = this.dot;
		if (pUVar2 != null) {
			if (pcRam0000000005e1a1e8 == (code *)0x0) {
				pcRam0000000005e1a1e8 = (code *)func_0x026009d0(&UNK_0117476c /* constant table: int[] {1953066581, 1735279993, 778399337, 1684956498} */);
			}
			(*pcRam0000000005e1a1e8)(pUVar2,0);
			return;
		}
		LAB_029b7e40:
		ThrowNullReferenceException();
	}

	private void LateUpdate()
	{
		bool bVar1;
		int mask;
		UnityEngine_Collider_o *pUVar2;
		UnityEngine_Renderer_o *__this_00;
		UnityEngine_Transform_o *pUVar3;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *extraout_x1_03;
		MethodInfo *extraout_x1_04;
		MethodInfo *extraout_x1_05;
		MethodInfo *extraout_x1_06;
		MethodInfo *method_00;
		MethodInfo *pMVar4;
		MethodInfo *in_x3;
		UnityEngine_Vector3_StaticFields *pUVar5;
		System_Func_Collider__bool__o *pSVar6;
		byte bVar7;
		Wardraft_Weapons_Gun_o *x;
		Wardraft_Weapons_GunData_o *pWVar8;
		UnityEngine_Transform_o *pUVar9;
		Wardraft_Interaction_Grabbable_o *x_00;
		UnityEngine_Object_o *pUVar10;
		System_Func_Collider__bool__o **ppSVar11;
		float fVar12;
		float fVar15;
		float fVar16;
		float fVar17;
		float fVar18;
		float fVar19;
		float fVar20;
		UnityEngine_Vector3_o UVar21;
		UnityEngine_Vector3_o UVar22;
		UnityEngine_Vector3_o UVar23;
		UnityEngine_Vector3_o forward;
		UnityEngine_Quaternion_o rotation;
		UnityEngine_RaycastHit_o UStack_b0;
		float fVar13;
		float fVar14;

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
		x = this.gun;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Equality(x,null);
		if (bVar1) {
			return;
		}
		if (this.gun == null) goto LAB_029b8634;
		pWVar8 = this.gun.data;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Equality(pWVar8,null);
		if (bVar1) {
			return;
		}
		pUVar9 = this.emitter;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Equality(pUVar9,null);
		if (bVar1) {
			return;
		}
		pMVar4 = extraout_x1_00;
		if ((Wardraft_Interaction_HandGrabber_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			pMVar4 = extraout_x1_01;
		}
		if ((Wardraft_Interaction_HandGrabber_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			pMVar4 = extraout_x1_03;
		}
		if (Wardraft_Interaction_HandGrabber.focusFrozen == false) {
		LAB_029b8020:
			bVar7 = 0;
		}
		else {
			x_00 = this.grabbable;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Inequality(x_00,null);
			pMVar4 = extraout_x1_04;
			if (!bVar1) goto LAB_029b8020;
			if (this.grabbable == null) goto LAB_029b8634;
			bVar1 = Wardraft_Interaction_Grabbable.get_IsHeld(this.grabbable);
			pMVar4 = extraout_x1_05;
			if (!bVar1) goto LAB_029b8020;
			if ((Wardraft_Weapons_Attachments_GunLaser_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pMVar4 = extraout_x1_06;
			}
			bVar7 = (Wardraft_Weapons_Attachments_GunLaser.TestLocalHeld).hasValue ^ 1;
		}
		bVar1 = Wardraft_Weapons_Attachments_GunLaser.get_InHand(this,pMVar4);
		if (bVar7 == 0 && (~bVar1 & 1U) == 0) {
			if (this.frameDirty != false) {
				Wardraft_Weapons_Attachments_GunLaser.RebuildFrame(this,method_00);
			}
			if ((this.gun != null) && (pUVar9 = UnityEngine_Component.get_transform(this.gun), pUVar9 != null)) {
				UVar21 = UnityEngine_Transform.TransformPoint(pUVar9,(this.emitLocal).x,(this.emitLocal).y,(this.emitLocal).z);
				fVar14 = UVar21.z;
				fVar13 = UVar21.y;
				fVar15 = UVar21.x;
				UVar22 = UnityEngine_Transform.TransformDirection(pUVar9,(this.dirLocal).x,(this.dirLocal).y,(this.dirLocal).z);
				fVar17 = UVar22.z;
				fVar16 = UVar22.y;
				fVar18 = UVar22.x;
				if ((System_Math_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				fVar12 = SQRT(fVar17 * fVar17 + fVar18 * fVar18 + fVar16 * fVar16);
				if (fVar12 <= 1e-05) {
					pUVar5 = UnityEngine_Vector3_TypeInfo.static_fields;
					fVar18 = (pUVar5.zeroVector).x;
					fVar16 = (pUVar5.zeroVector).y;
					fVar17 = (pUVar5.zeroVector).z;
				}
				else {
					fVar18 = fVar18 / fVar12;
					fVar16 = fVar16 / fVar12;
					fVar17 = fVar17 / fVar12;
				}
				ppSVar11 = &this.holderFilter;
				pSVar6 = *ppSVar11;
				(this._BeamStart_k__BackingField).x = fVar15;
				(this._BeamStart_k__BackingField).y = fVar13;
				(this._BeamStart_k__BackingField).z = fVar14;
				this._BeamStartOffset_k__BackingField = 0.0;
				(this._BeamDir_k__BackingField).x = fVar18;
				(this._BeamDir_k__BackingField).y = fVar16;
				(this._BeamDir_k__BackingField).z = fVar17;
				if (pSVar6 == null) {
					pSVar6 =  func_0x02600c80(System_Func<Collider,_bool>_TypeInfo);
					in_x3 = 0x0;
					System_Func<object,_bool>.ctor(pSVar6,this, (longlong)Method_Wardraft_Weapons_Attachments_GunLaser_IsHolderBody__, 0x0);
					this.holderFilter = pSVar6;
					func_0x026009b8(ppSVar11,pSVar6);
				}
				if ((this.gun != null) && (pWVar8 = this.gun.data, pWVar8 != null)) {
					fVar12 = this.maxRange;
					mask = UnityEngine_LayerMask.op_Implicit((UnityEngine_LayerMask_o)(pWVar8.bulletHitMask).m_Mask);
					pSVar6 = *ppSVar11;
					if ((Wardraft_Weapons_Attachments_GunLaser_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(Wardraft_Weapons_Attachments_GunLaser_TypeInfo);
					}
					UVar22.y = fVar16;
					UVar22.x = fVar18;
					UVar22.z = fVar17;
					bVar1 = Wardraft_Weapons_Attachments_GunLaser.Cast(UVar21,UVar22,fVar12,mask,&UStack_b0,pSVar6,in_x3);
					if (bVar1) {
						UVar22 = UnityEngine_RaycastHit.get_point(&UStack_b0);
						fVar12 = UVar22.z;
						fVar20 = UVar22.y;
						fVar19 = UVar22.x;
						this._DotOnSurface_k__BackingField = true;
						pUVar2 = UnityEngine_RaycastHit.get_collider(&UStack_b0);
						this._DotCollider_k__BackingField = pUVar2;
						func_0x026009b8(&this._DotCollider_k__BackingField,pUVar2);
						pUVar10 = this.dot;
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pMVar4 = 0x0;
						bVar1 = UnityEngine_Object.op_Inequality(pUVar10,null);
						if (bVar1) {
							if (this.dot == null) goto LAB_029b8634;
							bVar1 = UnityEngine_Renderer.get_enabled(this.dot);
							if (!bVar1) {
								if (this.dot == null) goto LAB_029b8634;
								pMVar4 = 0x0;
								UnityEngine_Renderer.set_enabled(this.dot,true);
							}
							UVar23 = UnityEngine_RaycastHit.get_normal(&UStack_b0);
							pUVar2 = UnityEngine_RaycastHit.get_collider(&UStack_b0);
							Wardraft_Weapons_Attachments_GunLaser.PlaceDot(this,UVar22,UVar23,pUVar2,pMVar4);
						}
					}
					else {
						this._DotCollider_k__BackingField = 0x0;
						fVar12 = this.maxRange;
						this._DotOnSurface_k__BackingField = false;
						func_0x026009b8(&this._DotCollider_k__BackingField,0);
						pUVar10 = this.dot;
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						fVar19 = fVar15 + fVar18 * fVar12;
						fVar20 = fVar13 + fVar16 * fVar12;
						fVar12 = fVar14 + fVar17 * fVar12;
						bVar1 = UnityEngine_Object.op_Inequality(pUVar10,null);
						if (bVar1) {
							if (this.dot == null) goto LAB_029b8634;
							bVar1 = UnityEngine_Renderer.get_enabled(this.dot);
							if (bVar1) {
								if (this.dot == null) goto LAB_029b8634;
								UnityEngine_Renderer.set_enabled(this.dot,false);
							}
						}
					}
					(this._DotPoint_k__BackingField).x = fVar19;
					(this._DotPoint_k__BackingField).y = fVar20;
					(this._DotPoint_k__BackingField).z = fVar12;
					pUVar10 = this.beam;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar1 = UnityEngine_Object.op_Inequality(pUVar10,null);
					if (!bVar1) {
						return;
					}
					if ((System_Math_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					__this_00 = this.beam;
					if (__this_00 != null) {
						fVar15 = SQRT((fVar14 - fVar12) * (fVar14 - fVar12) + (fVar13 - fVar20) * (fVar13 - fVar20) + (fVar15 - fVar19) * (fVar15 - fVar19));
						if (fVar15 < 0.001) {
							UnityEngine_Renderer.set_enabled(__this_00,false);
							return;
						}
						bVar1 = UnityEngine_Renderer.get_enabled(__this_00);
						if (!bVar1) {
							if (this.beam == null) goto LAB_029b8634;
							UnityEngine_Renderer.set_enabled(this.beam,true);
						}
						pUVar3 = UnityEngine_Component.get_transform(this);
						if (pUVar3 != null) {
							UVar22 = UnityEngine_Transform.get_lossyScale(pUVar3);
							if (this.beam != null) {
								pUVar3 = UnityEngine_Component.get_transform(this.beam);
								UVar23 = UnityEngine_Transform.get_up(pUVar9);
								forward.y = fVar16;
								forward.x = fVar18;
								forward.z = fVar17;
								rotation = UnityEngine_Quaternion.LookRotation(forward,UVar23);
								if (pUVar3 != null) {
									UnityEngine_Transform.SetPositionAndRotation(pUVar3,UVar21,rotation);
									if ((this.beam != null) && (pUVar9 = UnityEngine_Component.get_transform(this.beam), pUVar9 != null)) {
										UVar21.z = fVar15 / UVar22.x;
										UVar21.x = 1.0;
										UVar21.y = 1.0;
										UnityEngine_Transform.set_localScale(pUVar9,UVar21);
										return;
									}
								}
							}
						}
					}
				}
			}
		LAB_029b8634:
			ThrowNullReferenceException();
		}
		pUVar10 = this.beam;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(pUVar10,null);
		if (bVar1) {
			if (this.beam == null) goto LAB_029b8634;
			bVar1 = UnityEngine_Renderer.get_enabled(this.beam);
			if (bVar1) {
				if (this.beam == null) goto LAB_029b8634;
				UnityEngine_Renderer.set_enabled(this.beam,false);
			}
		}
		pUVar10 = this.dot;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(pUVar10,null);
		if (bVar1) {
			if (this.dot == null) goto LAB_029b8634;
			bVar1 = UnityEngine_Renderer.get_enabled(this.dot);
			if (bVar1) {
				if (this.dot == null) goto LAB_029b8634;
				UnityEngine_Renderer.set_enabled(this.dot,false);
			}
		}
		this._DotCollider_k__BackingField = 0x0;
		this._DotOnSurface_k__BackingField = false;
		func_0x026009b8(&this._DotCollider_k__BackingField,0);
		return;
	}

	[BeforeRenderOrder(3000)]
	private void OnBeforeRender()
	{
		bool bVar1;
		int mask;
		UnityEngine_Collider_o *pUVar2;
		UnityEngine_Renderer_o *__this_00;
		UnityEngine_Transform_o *pUVar3;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *extraout_x1_03;
		MethodInfo *extraout_x1_04;
		MethodInfo *extraout_x1_05;
		MethodInfo *extraout_x1_06;
		MethodInfo *method_00;
		MethodInfo *pMVar4;
		MethodInfo *in_x3;
		UnityEngine_Vector3_StaticFields *pUVar5;
		System_Func_Collider__bool__o *pSVar6;
		byte bVar7;
		Wardraft_Weapons_Gun_o *x;
		Wardraft_Weapons_GunData_o *pWVar8;
		UnityEngine_Transform_o *pUVar9;
		Wardraft_Interaction_Grabbable_o *x_00;
		UnityEngine_Object_o *pUVar10;
		System_Func_Collider__bool__o **ppSVar11;
		float fVar12;
		float fVar15;
		float fVar16;
		float fVar17;
		float fVar18;
		float fVar19;
		float fVar20;
		UnityEngine_Vector3_o UVar21;
		UnityEngine_Vector3_o UVar22;
		UnityEngine_Vector3_o UVar23;
		UnityEngine_Vector3_o forward;
		UnityEngine_Quaternion_o rotation;
		UnityEngine_RaycastHit_o UStack_b0;
		float fVar13;
		float fVar14;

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
		x = this.gun;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Equality(x,null);
		if (bVar1) {
			return;
		}
		if (this.gun == null) goto LAB_029b8634;
		pWVar8 = this.gun.data;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Equality(pWVar8,null);
		if (bVar1) {
			return;
		}
		pUVar9 = this.emitter;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Equality(pUVar9,null);
		if (bVar1) {
			return;
		}
		pMVar4 = extraout_x1_00;
		if ((Wardraft_Interaction_HandGrabber_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			pMVar4 = extraout_x1_01;
		}
		if ((Wardraft_Interaction_HandGrabber_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			pMVar4 = extraout_x1_03;
		}
		if (Wardraft_Interaction_HandGrabber.focusFrozen == false) {
		LAB_029b8020:
			bVar7 = 0;
		}
		else {
			x_00 = this.grabbable;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Inequality(x_00,null);
			pMVar4 = extraout_x1_04;
			if (!bVar1) goto LAB_029b8020;
			if (this.grabbable == null) goto LAB_029b8634;
			bVar1 = Wardraft_Interaction_Grabbable.get_IsHeld(this.grabbable);
			pMVar4 = extraout_x1_05;
			if (!bVar1) goto LAB_029b8020;
			if ((Wardraft_Weapons_Attachments_GunLaser_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pMVar4 = extraout_x1_06;
			}
			bVar7 = (Wardraft_Weapons_Attachments_GunLaser.TestLocalHeld).hasValue ^ 1;
		}
		bVar1 = Wardraft_Weapons_Attachments_GunLaser.get_InHand(this,pMVar4);
		if (bVar7 == 0 && (~bVar1 & 1U) == 0) {
			if (this.frameDirty != false) {
				Wardraft_Weapons_Attachments_GunLaser.RebuildFrame(this,method_00);
			}
			if ((this.gun != null) && (pUVar9 = UnityEngine_Component.get_transform(this.gun), pUVar9 != null)) {
				UVar21 = UnityEngine_Transform.TransformPoint(pUVar9,(this.emitLocal).x,(this.emitLocal).y,(this.emitLocal).z);
				fVar14 = UVar21.z;
				fVar13 = UVar21.y;
				fVar15 = UVar21.x;
				UVar22 = UnityEngine_Transform.TransformDirection(pUVar9,(this.dirLocal).x,(this.dirLocal).y,(this.dirLocal).z);
				fVar17 = UVar22.z;
				fVar16 = UVar22.y;
				fVar18 = UVar22.x;
				if ((System_Math_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				fVar12 = SQRT(fVar17 * fVar17 + fVar18 * fVar18 + fVar16 * fVar16);
				if (fVar12 <= 1e-05) {
					pUVar5 = UnityEngine_Vector3_TypeInfo.static_fields;
					fVar18 = (pUVar5.zeroVector).x;
					fVar16 = (pUVar5.zeroVector).y;
					fVar17 = (pUVar5.zeroVector).z;
				}
				else {
					fVar18 = fVar18 / fVar12;
					fVar16 = fVar16 / fVar12;
					fVar17 = fVar17 / fVar12;
				}
				ppSVar11 = &this.holderFilter;
				pSVar6 = *ppSVar11;
				(this._BeamStart_k__BackingField).x = fVar15;
				(this._BeamStart_k__BackingField).y = fVar13;
				(this._BeamStart_k__BackingField).z = fVar14;
				this._BeamStartOffset_k__BackingField = 0.0;
				(this._BeamDir_k__BackingField).x = fVar18;
				(this._BeamDir_k__BackingField).y = fVar16;
				(this._BeamDir_k__BackingField).z = fVar17;
				if (pSVar6 == null) {
					pSVar6 =  func_0x02600c80(System_Func<Collider,_bool>_TypeInfo);
					in_x3 = 0x0;
					System_Func<object,_bool>.ctor(pSVar6,this, (longlong)Method_Wardraft_Weapons_Attachments_GunLaser_IsHolderBody__, 0x0);
					this.holderFilter = pSVar6;
					func_0x026009b8(ppSVar11,pSVar6);
				}
				if ((this.gun != null) && (pWVar8 = this.gun.data, pWVar8 != null)) {
					fVar12 = this.maxRange;
					mask = UnityEngine_LayerMask.op_Implicit((UnityEngine_LayerMask_o)(pWVar8.bulletHitMask).m_Mask);
					pSVar6 = *ppSVar11;
					if ((Wardraft_Weapons_Attachments_GunLaser_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(Wardraft_Weapons_Attachments_GunLaser_TypeInfo);
					}
					UVar22.y = fVar16;
					UVar22.x = fVar18;
					UVar22.z = fVar17;
					bVar1 = Wardraft_Weapons_Attachments_GunLaser.Cast(UVar21,UVar22,fVar12,mask,&UStack_b0,pSVar6,in_x3);
					if (bVar1) {
						UVar22 = UnityEngine_RaycastHit.get_point(&UStack_b0);
						fVar12 = UVar22.z;
						fVar20 = UVar22.y;
						fVar19 = UVar22.x;
						this._DotOnSurface_k__BackingField = true;
						pUVar2 = UnityEngine_RaycastHit.get_collider(&UStack_b0);
						this._DotCollider_k__BackingField = pUVar2;
						func_0x026009b8(&this._DotCollider_k__BackingField,pUVar2);
						pUVar10 = this.dot;
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pMVar4 = 0x0;
						bVar1 = UnityEngine_Object.op_Inequality(pUVar10,null);
						if (bVar1) {
							if (this.dot == null) goto LAB_029b8634;
							bVar1 = UnityEngine_Renderer.get_enabled(this.dot);
							if (!bVar1) {
								if (this.dot == null) goto LAB_029b8634;
								pMVar4 = 0x0;
								UnityEngine_Renderer.set_enabled(this.dot,true);
							}
							UVar23 = UnityEngine_RaycastHit.get_normal(&UStack_b0);
							pUVar2 = UnityEngine_RaycastHit.get_collider(&UStack_b0);
							Wardraft_Weapons_Attachments_GunLaser.PlaceDot(this,UVar22,UVar23,pUVar2,pMVar4);
						}
					}
					else {
						this._DotCollider_k__BackingField = 0x0;
						fVar12 = this.maxRange;
						this._DotOnSurface_k__BackingField = false;
						func_0x026009b8(&this._DotCollider_k__BackingField,0);
						pUVar10 = this.dot;
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						fVar19 = fVar15 + fVar18 * fVar12;
						fVar20 = fVar13 + fVar16 * fVar12;
						fVar12 = fVar14 + fVar17 * fVar12;
						bVar1 = UnityEngine_Object.op_Inequality(pUVar10,null);
						if (bVar1) {
							if (this.dot == null) goto LAB_029b8634;
							bVar1 = UnityEngine_Renderer.get_enabled(this.dot);
							if (bVar1) {
								if (this.dot == null) goto LAB_029b8634;
								UnityEngine_Renderer.set_enabled(this.dot,false);
							}
						}
					}
					(this._DotPoint_k__BackingField).x = fVar19;
					(this._DotPoint_k__BackingField).y = fVar20;
					(this._DotPoint_k__BackingField).z = fVar12;
					pUVar10 = this.beam;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar1 = UnityEngine_Object.op_Inequality(pUVar10,null);
					if (!bVar1) {
						return;
					}
					if ((System_Math_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					__this_00 = this.beam;
					if (__this_00 != null) {
						fVar15 = SQRT((fVar14 - fVar12) * (fVar14 - fVar12) + (fVar13 - fVar20) * (fVar13 - fVar20) + (fVar15 - fVar19) * (fVar15 - fVar19));
						if (fVar15 < 0.001) {
							UnityEngine_Renderer.set_enabled(__this_00,false);
							return;
						}
						bVar1 = UnityEngine_Renderer.get_enabled(__this_00);
						if (!bVar1) {
							if (this.beam == null) goto LAB_029b8634;
							UnityEngine_Renderer.set_enabled(this.beam,true);
						}
						pUVar3 = UnityEngine_Component.get_transform(this);
						if (pUVar3 != null) {
							UVar22 = UnityEngine_Transform.get_lossyScale(pUVar3);
							if (this.beam != null) {
								pUVar3 = UnityEngine_Component.get_transform(this.beam);
								UVar23 = UnityEngine_Transform.get_up(pUVar9);
								forward.y = fVar16;
								forward.x = fVar18;
								forward.z = fVar17;
								rotation = UnityEngine_Quaternion.LookRotation(forward,UVar23);
								if (pUVar3 != null) {
									UnityEngine_Transform.SetPositionAndRotation(pUVar3,UVar21,rotation);
									if ((this.beam != null) && (pUVar9 = UnityEngine_Component.get_transform(this.beam), pUVar9 != null)) {
										UVar21.z = fVar15 / UVar22.x;
										UVar21.x = 1.0;
										UVar21.y = 1.0;
										UnityEngine_Transform.set_localScale(pUVar9,UVar21);
										return;
									}
								}
							}
						}
					}
				}
			}
		LAB_029b8634:
			ThrowNullReferenceException();
		}
		pUVar10 = this.beam;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(pUVar10,null);
		if (bVar1) {
			if (this.beam == null) goto LAB_029b8634;
			bVar1 = UnityEngine_Renderer.get_enabled(this.beam);
			if (bVar1) {
				if (this.beam == null) goto LAB_029b8634;
				UnityEngine_Renderer.set_enabled(this.beam,false);
			}
		}
		pUVar10 = this.dot;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(pUVar10,null);
		if (bVar1) {
			if (this.dot == null) goto LAB_029b8634;
			bVar1 = UnityEngine_Renderer.get_enabled(this.dot);
			if (bVar1) {
				if (this.dot == null) goto LAB_029b8634;
				UnityEngine_Renderer.set_enabled(this.dot,false);
			}
		}
		this._DotCollider_k__BackingField = 0x0;
		this._DotOnSurface_k__BackingField = false;
		func_0x026009b8(&this._DotCollider_k__BackingField,0);
		return;
	}

	public static bool Transparent(Collider c)
	{
		bool bVar1;
		int iVar2;
		UnityEngine_GameObject_o *this;
		Wardraft_Interaction_Grabbable_o *__this_00;
		UnityEngine_Object_o *x;
		MethodInfo *extraout_x1;

		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Equality(c,null);
		if (bVar1) {
			return false;
		}
		if ((Wardraft_Weapons_Attachments_GunLaser_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if (Wardraft_Weapons_Attachments_GunLaser.grabbableLayer == -2) {
			iVar2 = UnityEngine_LayerMask.NameToLayer("Grabbable");
			if ((Wardraft_Weapons_Attachments_GunLaser_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Weapons_Attachments_GunLaser_TypeInfo);
			}
			Wardraft_Weapons_Attachments_GunLaser.grabbableLayer = iVar2;
		}
		if ((c != null) && (this = UnityEngine_Component.get_gameObject(c), this != null)) {
			iVar2 = UnityEngine_GameObject.get_layer(this);
			if ((Wardraft_Weapons_Attachments_GunLaser_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Weapons_Attachments_GunLaser_TypeInfo);
			}
			if (iVar2 == Wardraft_Weapons_Attachments_GunLaser.grabbableLayer) {
				__this_00 =  UnityEngine_Component.GetComponentInParent<object>(c,  Method_UnityEngine_Component_GetComponentInParent<Grabbable>__);
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Object_TypeInfo);
				}
				bVar1 = UnityEngine_Object.op_Inequality(__this_00,null);
				if (bVar1) {
					if (__this_00 == null) goto LAB_029b8850;
					bVar1 = Wardraft_Interaction_Grabbable.get_IsHeld(__this_00);
					if (bVar1) {
						return true;
					}
					if (__this_00._HeldElsewhere_k__BackingField != false) {
						return true;
					}
					if (__this_00._IsAttached_k__BackingField != false) {
						return true;
					}
				}
			}
			x =  UnityEngine_Component.GetComponent<object>(c, Method_UnityEngine_Component_GetComponent<BreakableGlass>__);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar1 = UnityEngine_Object.op_Inequality(x,null);
			if (bVar1) {
				return true;
			}
			iVar2 = Wardraft_Effects_ImpactSurface.Of(c,1);
			return iVar2 == 8;
		}
		LAB_029b8850:
		ThrowNullReferenceException();
	}

	public static bool Cast(Vector3 o, Vector3 d, float range, int mask, out RaycastHit hit)
	{
		undefined8 *puVar1;
		uint uVar2;
		bool bVar3;
		bool bVar4;
		byte bVar5;
		uint uVar6;
		undefined4 uVar7;
		UnityEngine_Collider_o *c;
		MethodInfo *method_00;
		UnityEngine_Vector2_o UVar8;
		UnityEngine_RaycastHit_array *pUVar9;
		ulong uVar10;
		long lVar11;
		float fVar12;
		float fVar13;
		undefined8 uVar14;
		undefined8 uVar15;
		undefined8 uVar16;
		undefined8 uVar17;
		undefined4 in_register_000050c4;
		undefined8 unaff_d8;
		undefined8 uStack_68;

		if ((Wardraft_Weapons_Attachments_GunLaser_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		uStack_68 = unaff_d8;
		if ((Wardraft_Weapons_Attachments_GunLaser_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pUVar9 = Wardraft_Weapons_Attachments_GunLaser.hits;
		if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Physics_TypeInfo);
		}
		uVar6 = UnityEngine_Physics.RaycastNonAlloc(o,d,pUVar9,range,mask,1);
		uVar10 = 0;
		bVar3 = false;
		*(undefined8 *)&(hit.m_Point).z = 0;
		(hit.m_Point).x = 0.0;
		(hit.m_Point).y = 0.0;
		hit.m_FaceID = 0;
		hit.m_Distance = 0.0;
		(hit.m_Normal).y = 0.0;
		(hit.m_Normal).z = 0.0;
		*(undefined8 *)&(hit.m_UV).y = 0;
		hit.m_Distance = 0.0;
		(hit.m_UV).x = 0.0;
		fVar13 = 3.4028235e+38;
		lVar11 = 0x20;
		do {
			if ((Wardraft_Weapons_Attachments_GunLaser_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pUVar9 = Wardraft_Weapons_Attachments_GunLaser.hits;
			if (pUVar9 == null) goto LAB_029b8c34;
			uVar2 = (uint)pUVar9.Length;
			if ((uVar6 & ((int)uVar6 >> 0x1f ^ 0xffffffffU)) == uVar10) {
				if ((uVar6 == uVar2) && ((bool)(bVar3 ^ 1))) {
					if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					uVar7 = FUN_054a8f40();
					uStack_68 = CONCAT44(uStack_68._4_4_,uVar7);
					bVar5 = FUN_054a96ec(o.x,o.y,o.z,d.x,d.y,d.z,CONCAT44(in_register_000050c4,range),&uStack_68,hit,mask,1);
					return (bool)(bVar5 & 1);
				}
				return bVar3;
			}
			if (uVar2 <= uVar10) goto LAB_029b8c38;
			fVar12 = UnityEngine_RaycastHit.get_distance(((long)pUVar9.m_Items + lVar11 + -0x20));
			if (fVar12 < fVar13) {
				if ((Wardraft_Weapons_Attachments_GunLaser_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pUVar9 = Wardraft_Weapons_Attachments_GunLaser.hits;
				if (pUVar9 == null) goto LAB_029b8c34;
				if ((uint)pUVar9.Length <= uVar10) goto LAB_029b8c38;
				c = UnityEngine_RaycastHit.get_collider(((long)pUVar9.m_Items + lVar11 + -0x20));
				bVar4 = Wardraft_Weapons_Attachments_GunLaser.Transparent(c,method_00);
				if (!bVar4) {
					if ((Wardraft_Weapons_Attachments_GunLaser_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pUVar9 = Wardraft_Weapons_Attachments_GunLaser.hits;
					if (pUVar9 == null) {
		LAB_029b8c34:
						ThrowNullReferenceException();
					}
					if ((uint)pUVar9.Length <= uVar10) {
		LAB_029b8c38:
						ThrowIndexOutOfRangeException();
					}
					fVar13 = UnityEngine_RaycastHit.get_distance(((long)pUVar9.m_Items + lVar11 + -0x20));
					pUVar9 = Wardraft_Weapons_Attachments_GunLaser.hits;
					if (pUVar9 == null) goto LAB_029b8c34;
					if ((uint)pUVar9.Length <= uVar10) goto LAB_029b8c38;
					puVar1 = (undefined8 *)((long)pUVar9.m_Items + lVar11 + -0x20);
					UVar8 = *(puVar1 + 4);
					uVar17 = puVar1[1];
					uVar16 = *puVar1;
					uVar15 = puVar1[3];
					uVar14 = puVar1[2];
					bVar3 = true;
					hit.m_Collider = *(int *)(puVar1 + 5);
					hit.m_UV = UVar8;
					*(undefined8 *)&(hit.m_Point).z = uVar17;
					(hit.m_Point).x = (float)(int)uVar16;
					(hit.m_Point).y = (float)(int)((ulong)uVar16 >> 0x20);
					hit.m_FaceID = (int)uVar15;
					hit.m_Distance = (float)(int)((ulong)uVar15 >> 0x20);
					(hit.m_Normal).y = (float)(int)uVar14;
					(hit.m_Normal).z = (float)(int)((ulong)uVar14 >> 0x20);
				}
			}
			uVar10 = uVar10 + 1;
			lVar11 = lVar11 + 0x2c;
		} while( true );
	}

	public static bool Cast(Vector3 o, Vector3 d, float range, int mask, out RaycastHit hit, Func<Collider, bool> skipOwner)
	{
		undefined8 *puVar1;
		uint uVar2;
		bool bVar3;
		bool bVar4;
		byte bVar5;
		uint uVar6;
		UnityEngine_Collider_o *pUVar7;
		ulong uVar8;
		MethodInfo *method_00;
		UnityEngine_Vector2_o UVar9;
		UnityEngine_RaycastHit_array *pUVar10;
		ulong uVar11;
		long lVar12;
		float fVar13;
		float fVar14;
		undefined8 uVar15;
		undefined8 uVar16;
		undefined8 uVar17;
		undefined8 uVar18;
		undefined4 in_register_000050c4;

		if ((Wardraft_Weapons_Attachments_GunLaser_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pUVar10 = Wardraft_Weapons_Attachments_GunLaser.hits;
		if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Physics_TypeInfo);
		}
		uVar6 = UnityEngine_Physics.RaycastNonAlloc(o,d,pUVar10,range,mask,1);
		uVar11 = 0;
		bVar3 = false;
		*(undefined8 *)&(hit.m_Point).z = 0;
		(hit.m_Point).x = 0.0;
		(hit.m_Point).y = 0.0;
		hit.m_FaceID = 0;
		hit.m_Distance = 0.0;
		(hit.m_Normal).y = 0.0;
		(hit.m_Normal).z = 0.0;
		*(undefined8 *)&(hit.m_UV).y = 0;
		hit.m_Distance = 0.0;
		(hit.m_UV).x = 0.0;
		fVar14 = 3.4028235e+38;
		lVar12 = 0x20;
		do {
			if ((Wardraft_Weapons_Attachments_GunLaser_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pUVar10 = Wardraft_Weapons_Attachments_GunLaser.hits;
			if (pUVar10 == null) goto LAB_029b8c34;
			uVar2 = (uint)pUVar10.Length;
			if ((uVar6 & ((int)uVar6 >> 0x1f ^ 0xffffffffU)) == uVar11) {
				if ((uVar6 == uVar2) && ((bool)(bVar3 ^ 1))) {
					if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					FUN_054a8f40();
					bVar5 = FUN_054a96ec(o.x,o.y,o.z,d.x,d.y,d.z,CONCAT44(in_register_000050c4,range), &stack0xffffffffffffff98,hit,mask,1);
					return (bool)(bVar5 & 1);
				}
				return bVar3;
			}
			if (uVar2 <= uVar11) goto LAB_029b8c38;
			fVar13 = UnityEngine_RaycastHit.get_distance(((long)pUVar10.m_Items + lVar12 + -0x20));
			if (fVar13 < fVar14) {
				if ((Wardraft_Weapons_Attachments_GunLaser_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pUVar10 = Wardraft_Weapons_Attachments_GunLaser.hits;
				if (pUVar10 == null) goto LAB_029b8c34;
				if ((uint)pUVar10.Length <= uVar11) goto LAB_029b8c38;
				pUVar7 = UnityEngine_RaycastHit.get_collider(((long)pUVar10.m_Items + lVar12 + -0x20));
				bVar4 = Wardraft_Weapons_Attachments_GunLaser.Transparent(pUVar7,method_00);
				if (!bVar4) {
					if (skipOwner != null) {
						if ((Wardraft_Weapons_Attachments_GunLaser_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pUVar10 = Wardraft_Weapons_Attachments_GunLaser.hits;
						if (pUVar10 == null) goto LAB_029b8c34;
						if ((uint)pUVar10.Length <= uVar11) goto LAB_029b8c38;
						pUVar7 = UnityEngine_RaycastHit.get_collider(((long)pUVar10.m_Items + lVar12 + -0x20));
						uVar8 = (*(code *)skipOwner.invoke_impl)(skipOwner.method_code,pUVar7,skipOwner.method);
						if ((uVar8 & 1) != 0) goto LAB_029b8b80;
					}
					if ((Wardraft_Weapons_Attachments_GunLaser_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pUVar10 = Wardraft_Weapons_Attachments_GunLaser.hits;
					if (pUVar10 == null) {
		LAB_029b8c34:
						ThrowNullReferenceException();
					}
					if ((uint)pUVar10.Length <= uVar11) {
		LAB_029b8c38:
						ThrowIndexOutOfRangeException();
					}
					fVar14 = UnityEngine_RaycastHit.get_distance(((long)pUVar10.m_Items + lVar12 + -0x20));
					pUVar10 = Wardraft_Weapons_Attachments_GunLaser.hits;
					if (pUVar10 == null) goto LAB_029b8c34;
					if ((uint)pUVar10.Length <= uVar11) goto LAB_029b8c38;
					puVar1 = (undefined8 *)((long)pUVar10.m_Items + lVar12 + -0x20);
					UVar9 = *(puVar1 + 4);
					uVar18 = puVar1[1];
					uVar17 = *puVar1;
					uVar16 = puVar1[3];
					uVar15 = puVar1[2];
					bVar3 = true;
					hit.m_Collider = *(int *)(puVar1 + 5);
					hit.m_UV = UVar9;
					*(undefined8 *)&(hit.m_Point).z = uVar18;
					(hit.m_Point).x = (float)(int)uVar17;
					(hit.m_Point).y = (float)(int)((ulong)uVar17 >> 0x20);
					hit.m_FaceID = (int)uVar16;
					hit.m_Distance = (float)(int)((ulong)uVar16 >> 0x20);
					(hit.m_Normal).y = (float)(int)uVar15;
					(hit.m_Normal).z = (float)(int)((ulong)uVar15 >> 0x20);
				}
			}
		LAB_029b8b80:
			uVar11 = uVar11 + 1;
			lVar12 = lVar12 + 0x2c;
		} while( true );
	}

	private bool IsHolderBody(Collider c)
	{
		bool bVar1;
		int iVar2;
		UnityEngine_Transform_o *pUVar3;
		UnityEngine_Transform_o *pUVar4;
		UnityEngine_GameObject_o *__this_00;
		UnityEngine_Object_o *x;
		Wardraft_Weapons_Gun_o *pWVar5;
		Wardraft_Weapons_Magazine_o *x_00;
		Wardraft_Weapons_MagazineWell_o *pWVar6;
		Wardraft_Interaction_Grabbable_o *pWVar7;
		float fVar8;
		float fVar9;
		float fVar10;
		UnityEngine_Vector3_o UVar11;
		UnityEngine_Vector3_o UVar12;

		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Equality(c,null);
		if (bVar1) {
			return false;
		}
		pWVar5 = this.gun;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(pWVar5,null);
		x_00 = 0x0;
		if (bVar1) {
			if (this.gun == null) goto LAB_029b9028;
			pWVar6 = this.gun.magazineWell;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Inequality(pWVar6,null);
			x_00 = 0x0;
			if (bVar1) {
				if ((this.gun == null) || (pWVar6 = this.gun.magazineWell, pWVar6 == null)) goto LAB_029b9028;
				x_00 = pWVar6._Current_k__BackingField;
			}
		}
		pWVar5 = this.gun;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(pWVar5,null);
		if (bVar1) {
			if (c == null) goto LAB_029b9028;
			pUVar3 = UnityEngine_Component.get_transform(c);
			if ((this.gun == null) || (pUVar4 = UnityEngine_Component.get_transform(this.gun), pUVar3 == null)) goto LAB_029b9028;
			bVar1 = UnityEngine_Transform.IsChildOf(pUVar3,pUVar4);
			if (bVar1) {
				return true;
			}
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Inequality(x_00,null);
			if (bVar1) {
				pUVar3 = UnityEngine_Component.get_transform(c);
				if ((x_00 == null) || (pUVar4 = UnityEngine_Component.get_transform(x_00), pUVar3 == null)) goto LAB_029b9028;
				bVar1 = UnityEngine_Transform.IsChildOf(pUVar3,pUVar4);
				if (bVar1) {
					return true;
				}
			}
		}
		if ((Wardraft_Weapons_Attachments_GunLaser_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if (Wardraft_Weapons_Attachments_GunLaser.hitboxLayer == -2) {
			iVar2 = UnityEngine_LayerMask.NameToLayer("Hitbox");
			if ((Wardraft_Weapons_Attachments_GunLaser_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Weapons_Attachments_GunLaser_TypeInfo);
			}
			Wardraft_Weapons_Attachments_GunLaser.hitboxLayer = iVar2;
		}
		if ((c == null) || (__this_00 = UnityEngine_Component.get_gameObject(c), __this_00 == null)) goto LAB_029b9028;
		iVar2 = UnityEngine_GameObject.get_layer(__this_00);
		if ((Wardraft_Weapons_Attachments_GunLaser_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Weapons_Attachments_GunLaser_TypeInfo);
		}
		if (iVar2 == Wardraft_Weapons_Attachments_GunLaser.hitboxLayer) {
			x =  UnityEngine_Component.GetComponentInParent<object>(c,  Method_UnityEngine_Component_GetComponentInParent<PlayerCombatState>__);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar1 = UnityEngine_Object.op_Equality(x,null);
			if (bVar1) {
				return false;
			}
			pWVar7 = this.grabbable;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Inequality(pWVar7,null);
			if (bVar1) {
				if (this.grabbable == null) goto LAB_029b9028;
				bVar1 = Wardraft_Interaction_Grabbable.get_IsHeld(this.grabbable);
				if (bVar1) {
					if (x != null) {
						return *(char *)((long)&x[3].monitor + 4) != '\0';
					}
					goto LAB_029b9028;
				}
			}
			pWVar7 = this.grabbable;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Inequality(pWVar7,null);
			if (bVar1) {
				if (this.grabbable != null) {
					if (this.grabbable._HeldElsewhere_k__BackingField == false) {
						return false;
					}
					if (x != null) {
						if (*(char *)((long)&x[3].monitor + 4) != '\0') {
							return false;
						}
						if ((this.gun != null) && (pUVar3 = UnityEngine_Component.get_transform(this.gun), pUVar3 != null)) {
							UVar11 = UnityEngine_Transform.get_position(pUVar3);
							UVar11 = UnityEngine_Collider.ClosestPoint(c,UVar11);
							if ((this.gun != null) && (pUVar3 = UnityEngine_Component.get_transform(this.gun), pUVar3 != null)) {
								UVar12 = UnityEngine_Transform.get_position(pUVar3);
								fVar8 = UVar11.x - UVar12.x;
								fVar9 = UVar11.y - UVar12.y;
								fVar10 = UVar11.z - UVar12.z;
								return fVar10 * fVar10 + fVar8 * fVar8 + fVar9 * fVar9 < 0.09;
							}
						}
					}
				}
		LAB_029b9028:
				ThrowNullReferenceException();
			}
		}
		return false;
	}

	private void PlaceDot(Vector3 end, Vector3 normal, Collider c)
	{
		System_Nullable_bool__o SVar1;
		bool bVar2;
		int iVar3;
		UnityEngine_Camera_o *__this_00;
		UnityEngine_Transform_o *pUVar4;
		UnityEngine_GameObject_o *__this_01;
		UnityEngine_Transform_o *__this_02;
		UnityEngine_MeshRenderer_o *pUVar5;
		Wardraft_Interaction_Grabbable_o *x;
		UnityEngine_MaterialPropertyBlock_o **ppUVar6;
		UnityEngine_MaterialPropertyBlock_o *pUVar7;
		float fVar8;
		float fVar9;
		float fVar10;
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
		float fVar22;
		UnityEngine_Vector3_o UVar23;
		UnityEngine_Vector3_o position;
		UnityEngine_Vector3_o value;
		UnityEngine_Quaternion_o rotation;

		fVar13 = end.z;
		fVar18 = end.y;
		fVar20 = end.x;
		__this_00 = UnityEngine_Camera.get_main();
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar2 = UnityEngine_Object.op_Inequality(__this_00,null);
		if (bVar2) {
			if ((__this_00 == null) || (pUVar4 = UnityEngine_Component.get_transform(__this_00), pUVar4 == null)) goto LAB_029b9630;
			UVar23 = UnityEngine_Transform.get_position(pUVar4);
			fVar16 = UVar23.z;
			fVar22 = UVar23.y;
			fVar21 = UVar23.x;
		}
		else {
			fVar21 = fVar20 - (normal.x + normal.x);
			fVar22 = fVar18 - (normal.y + normal.y);
			fVar16 = fVar13 - (normal.z + normal.z);
		}
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = UnityEngine_Object.op_Inequality(__this_00,null);
		if (bVar2) {
			if (__this_00 == null) goto LAB_029b9630;
			fVar8 = UnityEngine_Camera.get_nearClipPlane(__this_00);
		}
		else {
			fVar8 = 0.01;
		}
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = UnityEngine_Object.op_Inequality(__this_00,null);
		if (bVar2) {
			if (__this_00 == null) goto LAB_029b9630;
			fVar9 = UnityEngine_Camera.get_farClipPlane(__this_00);
		}
		else {
			fVar9 = 1000.0;
		}
		fVar19 = fVar21 - fVar20;
		fVar17 = fVar22 - fVar18;
		fVar15 = fVar16 - fVar13;
		if ((System_Math_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		fVar10 = SQRT(fVar15 * fVar15 + fVar19 * fVar19 + fVar17 * fVar17);
		if (fVar10 <= 0.0001) {
			fVar10 = 0.0001;
		}
		fVar11 = (this.dotSizeLimits).x * 1.3;
		fVar12 = (this.dotSizeLimits).y * 1.3;
		fVar14 = fVar10 * this.dotAngle * 1.3;
		if (fVar14 <= fVar12) {
			fVar12 = fVar14;
		}
		if (fVar14 < fVar11) {
			fVar12 = fVar11;
		}
		if ((Wardraft_Weapons_Attachments_GunLaser_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if (Wardraft_Weapons_Attachments_GunLaser.hitboxLayer == -2) {
			iVar3 = UnityEngine_LayerMask.NameToLayer("Hitbox");
			if ((Wardraft_Weapons_Attachments_GunLaser_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Weapons_Attachments_GunLaser_TypeInfo);
			}
			Wardraft_Weapons_Attachments_GunLaser.hitboxLayer = iVar3;
		}
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = UnityEngine_Object.op_Inequality(c,null);
		fVar11 = 0.0;
		if (bVar2) {
			if ((c == null) || (__this_01 = UnityEngine_Component.get_gameObject(c), __this_01 == null)) goto LAB_029b9630;
			iVar3 = UnityEngine_GameObject.get_layer(__this_01);
			if ((Wardraft_Weapons_Attachments_GunLaser_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Weapons_Attachments_GunLaser_TypeInfo);
			}
			fVar11 = 0.06;
			if (iVar3 != Wardraft_Weapons_Attachments_GunLaser.hitboxLayer) {
				fVar11 = 0.0;
			}
		}
		fVar11 = fVar12 * 0.5 + 0.003 + fVar11;
		if (fVar10 * 0.5 <= fVar11) {
			fVar11 = fVar10 * 0.5;
		}
		fVar14 = fVar10 - fVar11;
		fVar9 = fVar9 * 0.9;
		fVar19 = fVar19 / fVar10;
		fVar17 = fVar17 / fVar10;
		fVar15 = fVar15 / fVar10;
		if (fVar14 <= fVar9) {
			fVar9 = fVar8 * 3.0;
			if (fVar14 < fVar9) goto LAB_029b93f0;
			fVar20 = fVar20 + fVar19 * fVar11;
			fVar18 = fVar18 + fVar17 * fVar11;
			fVar16 = fVar13 + fVar15 * fVar11;
		}
		else {
			fVar12 = fVar12 * (fVar9 / fVar14);
		LAB_029b93f0:
			fVar20 = fVar21 - fVar19 * fVar9;
			fVar18 = fVar22 - fVar17 * fVar9;
			fVar16 = fVar16 - fVar15 * fVar9;
		}
		if (this.dot == null) goto LAB_029b9630;
		pUVar4 = UnityEngine_Component.get_transform(this.dot);
		UVar23.x = -fVar19;
		UVar23.y = -fVar17;
		UVar23.z = -fVar15;
		rotation = UnityEngine_Quaternion.LookRotation(UVar23);
		if (pUVar4 == null) goto LAB_029b9630;
		position.y = fVar18;
		position.x = fVar20;
		position.z = fVar16;
		UnityEngine_Transform.SetPositionAndRotation(pUVar4,position,rotation);
		if (this.dot == null) goto LAB_029b9630;
		pUVar4 = UnityEngine_Component.get_transform(this.dot);
		__this_02 = UnityEngine_Component.get_transform(this);
		if (__this_02 == null) goto LAB_029b9630;
		UVar23 = UnityEngine_Transform.get_lossyScale(__this_02);
		if (pUVar4 == null) goto LAB_029b9630;
		fVar13 = UVar23.x;
		if (UVar23.x <= 1e-05) {
			fVar13 = 1e-05;
		}
		value.x = fVar12 / fVar13;
		value.y = value.x;
		value.z = value.x;
		UnityEngine_Transform.set_localScale(pUVar4,value);
		(this._DotSprite_k__BackingField).x = fVar20;
		(this._DotSprite_k__BackingField).y = fVar18;
		(this._DotSprite_k__BackingField).z = fVar16;
		if ((Wardraft_Weapons_Attachments_GunLaser_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		SVar1 = Wardraft_Weapons_Attachments_GunLaser.TestLocalHeld;
		if (((ushort)SVar1 & 0xff) == 0) {
			x = this.grabbable;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = UnityEngine_Object.op_Inequality(x,null);
			fVar20 = 0.0;
			if (bVar2) {
				if (this.grabbable == null) goto LAB_029b9630;
				bVar2 = Wardraft_Interaction_Grabbable.get_IsHeld(this.grabbable);
				if (bVar2) goto LAB_029b9554;
			}
		}
		else {
			fVar20 = 0.0;
			if (0xff < (ushort)SVar1) {
		LAB_029b9554:
				fVar20 = 0.08;
			}
		}
		if (fVar20 == this.shownPull) {
			return;
		}
		ppUVar6 = &this.mpb;
		pUVar7 = *ppUVar6;
		this.shownPull = fVar20;
		if (pUVar7 == null) {
			pUVar7 =  func_0x02600c80(UnityEngine_MaterialPropertyBlock_TypeInfo);
			UnityEngine_MaterialPropertyBlock.ctor(pUVar7);
			*ppUVar6 = pUVar7;
			func_0x026009b8(ppUVar6,pUVar7);
			pUVar7 = *ppUVar6;
		}
		if ((Wardraft_Weapons_Attachments_GunLaser_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if (pUVar7 != null) {
			UnityEngine_MaterialPropertyBlock.SetFloat(pUVar7,Wardraft_Weapons_Attachments_GunLaser.NearPullId, fVar20);
			pUVar5 = this.dot;
			if (pUVar5 != null) {
				pUVar7 = *ppUVar6;
				if (pcRam0000000005e1a1c0 == (code *)0x0) {
					pcRam0000000005e1a1c0 = (code *)func_0x026009d0(&UNK_01165df3 /* constant table: int[] {1953066581, 1735279993, 778399337, 1684956498} */);
				}
				(*pcRam0000000005e1a1c0)(pUVar5,pUVar7);
				return;
			}
		}
		LAB_029b9630:
		ThrowNullReferenceException();
	}

	[CompilerGenerated]
	public Vector3 get_DotSprite()
	{
		return this._DotSprite_k__BackingField;
	}

	[CompilerGenerated]
	private void set_DotSprite(Vector3 value)
	{
		(this._DotSprite_k__BackingField).x = value.x;
		(this._DotSprite_k__BackingField).y = value.y;
		(this._DotSprite_k__BackingField).z = value.z;
		return;
	}

	public bool get_BeamShown()
	{
		bool bVar1;
		undefined1 uVar2;
		UnityEngine_GameObject_o *pUVar3;
		MethodInfo *extraout_x1;
		UnityEngine_Object_o *x;

		x = this.beam;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Inequality(x,null);
		if (!bVar1) {
			return false;
		}
		if (this.beam != null) {
			bVar1 = UnityEngine_Renderer.get_enabled(this.beam);
			if (!bVar1) {
				return false;
			}
			if ((this.beam != null) && (pUVar3 = UnityEngine_Component.get_gameObject(this.beam), pUVar3 != null)) {
				if (pcRam0000000005e1ae18 == (code *)0x0) {
					pcRam0000000005e1ae18 = (code *)func_0x026009d0(&UNK_0118724a /* constant table: int[] {1953066581, 1735279993, 778399337, 1701667143} */);
				}
				uVar2 = (*pcRam0000000005e1ae18)(pUVar3);
				return (bool)uVar2;
			}
		}
		ThrowNullReferenceException();
	}

	public bool get_DotShown()
	{
		bool bVar1;
		undefined1 uVar2;
		UnityEngine_GameObject_o *pUVar3;
		MethodInfo *extraout_x1;
		UnityEngine_Object_o *x;

		x = this.dot;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Inequality(x,null);
		if (!bVar1) {
			return false;
		}
		if (this.dot != null) {
			bVar1 = UnityEngine_Renderer.get_enabled(this.dot);
			if (!bVar1) {
				return false;
			}
			if ((this.dot != null) && (pUVar3 = UnityEngine_Component.get_gameObject(this.dot), pUVar3 != null)) {
				if (pcRam0000000005e1ae18 == (code *)0x0) {
					pcRam0000000005e1ae18 = (code *)func_0x026009d0(&UNK_0118724a /* constant table: int[] {1953066581, 1735279993, 778399337, 1701667143} */);
				}
				uVar2 = (*pcRam0000000005e1ae18)(pUVar3);
				return (bool)uVar2;
			}
		}
		ThrowNullReferenceException();
	}

	public bool get_InHand()
	{
		bool bVar1;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		Wardraft_Interaction_Grabbable_o *pWVar2;

		if ((Wardraft_Weapons_Attachments_GunLaser_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Weapons_Attachments_GunLaser_TypeInfo,method);
			method = extraout_x1_00;
		}
		if ((Wardraft_Weapons_Attachments_GunLaser.TestLocalHeld).hasValue == false) {
			pWVar2 = this.grabbable;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
			}
			bVar1 = UnityEngine_Object.op_Equality(pWVar2,null);
			if (!bVar1) {
				if (this.grabbable != null) {
					bVar1 = Wardraft_Interaction_Grabbable.get_IsHeld(this.grabbable);
					pWVar2 = this.grabbable;
					if (bVar1) {
						if (pWVar2 == null) goto LAB_029b988c;
					}
					else {
						if (pWVar2 == null) goto LAB_029b988c;
						if (pWVar2._HeldElsewhere_k__BackingField == false) {
							return false;
						}
					}
					return pWVar2._IsStowed_k__BackingField == false;
				}
		LAB_029b988c:
				ThrowNullReferenceException();
			}
		}
		return true;
	}

	public void UpdateNow()
	{
		bool bVar1;
		int mask;
		UnityEngine_Collider_o *pUVar2;
		UnityEngine_Renderer_o *__this_00;
		UnityEngine_Transform_o *pUVar3;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *extraout_x1_03;
		MethodInfo *extraout_x1_04;
		MethodInfo *extraout_x1_05;
		MethodInfo *extraout_x1_06;
		MethodInfo *method_00;
		MethodInfo *pMVar4;
		MethodInfo *in_x3;
		UnityEngine_Vector3_StaticFields *pUVar5;
		System_Func_Collider__bool__o *pSVar6;
		byte bVar7;
		Wardraft_Weapons_Gun_o *x;
		Wardraft_Weapons_GunData_o *pWVar8;
		UnityEngine_Transform_o *pUVar9;
		Wardraft_Interaction_Grabbable_o *x_00;
		UnityEngine_Object_o *pUVar10;
		System_Func_Collider__bool__o **ppSVar11;
		float fVar12;
		float fVar15;
		float fVar16;
		float fVar17;
		float fVar18;
		float fVar19;
		float fVar20;
		UnityEngine_Vector3_o UVar21;
		UnityEngine_Vector3_o UVar22;
		UnityEngine_Vector3_o UVar23;
		UnityEngine_Vector3_o forward;
		UnityEngine_Quaternion_o rotation;
		UnityEngine_RaycastHit_o UStack_b0;
		float fVar13;
		float fVar14;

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
		x = this.gun;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Equality(x,null);
		if (bVar1) {
			return;
		}
		if (this.gun == null) goto LAB_029b8634;
		pWVar8 = this.gun.data;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Equality(pWVar8,null);
		if (bVar1) {
			return;
		}
		pUVar9 = this.emitter;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Equality(pUVar9,null);
		if (bVar1) {
			return;
		}
		pMVar4 = extraout_x1_00;
		if ((Wardraft_Interaction_HandGrabber_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			pMVar4 = extraout_x1_01;
		}
		if ((Wardraft_Interaction_HandGrabber_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			pMVar4 = extraout_x1_03;
		}
		if (Wardraft_Interaction_HandGrabber.focusFrozen == false) {
		LAB_029b8020:
			bVar7 = 0;
		}
		else {
			x_00 = this.grabbable;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Inequality(x_00,null);
			pMVar4 = extraout_x1_04;
			if (!bVar1) goto LAB_029b8020;
			if (this.grabbable == null) goto LAB_029b8634;
			bVar1 = Wardraft_Interaction_Grabbable.get_IsHeld(this.grabbable);
			pMVar4 = extraout_x1_05;
			if (!bVar1) goto LAB_029b8020;
			if ((Wardraft_Weapons_Attachments_GunLaser_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pMVar4 = extraout_x1_06;
			}
			bVar7 = (Wardraft_Weapons_Attachments_GunLaser.TestLocalHeld).hasValue ^ 1;
		}
		bVar1 = Wardraft_Weapons_Attachments_GunLaser.get_InHand(this,pMVar4);
		if (bVar7 == 0 && (~bVar1 & 1U) == 0) {
			if (this.frameDirty != false) {
				Wardraft_Weapons_Attachments_GunLaser.RebuildFrame(this,method_00);
			}
			if ((this.gun != null) && (pUVar9 = UnityEngine_Component.get_transform(this.gun), pUVar9 != null)) {
				UVar21 = UnityEngine_Transform.TransformPoint(pUVar9,(this.emitLocal).x,(this.emitLocal).y,(this.emitLocal).z);
				fVar14 = UVar21.z;
				fVar13 = UVar21.y;
				fVar15 = UVar21.x;
				UVar22 = UnityEngine_Transform.TransformDirection(pUVar9,(this.dirLocal).x,(this.dirLocal).y,(this.dirLocal).z);
				fVar17 = UVar22.z;
				fVar16 = UVar22.y;
				fVar18 = UVar22.x;
				if ((System_Math_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				fVar12 = SQRT(fVar17 * fVar17 + fVar18 * fVar18 + fVar16 * fVar16);
				if (fVar12 <= 1e-05) {
					pUVar5 = UnityEngine_Vector3_TypeInfo.static_fields;
					fVar18 = (pUVar5.zeroVector).x;
					fVar16 = (pUVar5.zeroVector).y;
					fVar17 = (pUVar5.zeroVector).z;
				}
				else {
					fVar18 = fVar18 / fVar12;
					fVar16 = fVar16 / fVar12;
					fVar17 = fVar17 / fVar12;
				}
				ppSVar11 = &this.holderFilter;
				pSVar6 = *ppSVar11;
				(this._BeamStart_k__BackingField).x = fVar15;
				(this._BeamStart_k__BackingField).y = fVar13;
				(this._BeamStart_k__BackingField).z = fVar14;
				this._BeamStartOffset_k__BackingField = 0.0;
				(this._BeamDir_k__BackingField).x = fVar18;
				(this._BeamDir_k__BackingField).y = fVar16;
				(this._BeamDir_k__BackingField).z = fVar17;
				if (pSVar6 == null) {
					pSVar6 =  func_0x02600c80(System_Func<Collider,_bool>_TypeInfo);
					in_x3 = 0x0;
					System_Func<object,_bool>.ctor(pSVar6,this, (longlong)Method_Wardraft_Weapons_Attachments_GunLaser_IsHolderBody__, 0x0);
					this.holderFilter = pSVar6;
					func_0x026009b8(ppSVar11,pSVar6);
				}
				if ((this.gun != null) && (pWVar8 = this.gun.data, pWVar8 != null)) {
					fVar12 = this.maxRange;
					mask = UnityEngine_LayerMask.op_Implicit((UnityEngine_LayerMask_o)(pWVar8.bulletHitMask).m_Mask);
					pSVar6 = *ppSVar11;
					if ((Wardraft_Weapons_Attachments_GunLaser_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(Wardraft_Weapons_Attachments_GunLaser_TypeInfo);
					}
					UVar22.y = fVar16;
					UVar22.x = fVar18;
					UVar22.z = fVar17;
					bVar1 = Wardraft_Weapons_Attachments_GunLaser.Cast(UVar21,UVar22,fVar12,mask,&UStack_b0,pSVar6,in_x3);
					if (bVar1) {
						UVar22 = UnityEngine_RaycastHit.get_point(&UStack_b0);
						fVar12 = UVar22.z;
						fVar20 = UVar22.y;
						fVar19 = UVar22.x;
						this._DotOnSurface_k__BackingField = true;
						pUVar2 = UnityEngine_RaycastHit.get_collider(&UStack_b0);
						this._DotCollider_k__BackingField = pUVar2;
						func_0x026009b8(&this._DotCollider_k__BackingField,pUVar2);
						pUVar10 = this.dot;
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pMVar4 = 0x0;
						bVar1 = UnityEngine_Object.op_Inequality(pUVar10,null);
						if (bVar1) {
							if (this.dot == null) goto LAB_029b8634;
							bVar1 = UnityEngine_Renderer.get_enabled(this.dot);
							if (!bVar1) {
								if (this.dot == null) goto LAB_029b8634;
								pMVar4 = 0x0;
								UnityEngine_Renderer.set_enabled(this.dot,true);
							}
							UVar23 = UnityEngine_RaycastHit.get_normal(&UStack_b0);
							pUVar2 = UnityEngine_RaycastHit.get_collider(&UStack_b0);
							Wardraft_Weapons_Attachments_GunLaser.PlaceDot(this,UVar22,UVar23,pUVar2,pMVar4);
						}
					}
					else {
						this._DotCollider_k__BackingField = 0x0;
						fVar12 = this.maxRange;
						this._DotOnSurface_k__BackingField = false;
						func_0x026009b8(&this._DotCollider_k__BackingField,0);
						pUVar10 = this.dot;
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						fVar19 = fVar15 + fVar18 * fVar12;
						fVar20 = fVar13 + fVar16 * fVar12;
						fVar12 = fVar14 + fVar17 * fVar12;
						bVar1 = UnityEngine_Object.op_Inequality(pUVar10,null);
						if (bVar1) {
							if (this.dot == null) goto LAB_029b8634;
							bVar1 = UnityEngine_Renderer.get_enabled(this.dot);
							if (bVar1) {
								if (this.dot == null) goto LAB_029b8634;
								UnityEngine_Renderer.set_enabled(this.dot,false);
							}
						}
					}
					(this._DotPoint_k__BackingField).x = fVar19;
					(this._DotPoint_k__BackingField).y = fVar20;
					(this._DotPoint_k__BackingField).z = fVar12;
					pUVar10 = this.beam;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar1 = UnityEngine_Object.op_Inequality(pUVar10,null);
					if (!bVar1) {
						return;
					}
					if ((System_Math_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					__this_00 = this.beam;
					if (__this_00 != null) {
						fVar15 = SQRT((fVar14 - fVar12) * (fVar14 - fVar12) + (fVar13 - fVar20) * (fVar13 - fVar20) + (fVar15 - fVar19) * (fVar15 - fVar19));
						if (fVar15 < 0.001) {
							UnityEngine_Renderer.set_enabled(__this_00,false);
							return;
						}
						bVar1 = UnityEngine_Renderer.get_enabled(__this_00);
						if (!bVar1) {
							if (this.beam == null) goto LAB_029b8634;
							UnityEngine_Renderer.set_enabled(this.beam,true);
						}
						pUVar3 = UnityEngine_Component.get_transform(this);
						if (pUVar3 != null) {
							UVar22 = UnityEngine_Transform.get_lossyScale(pUVar3);
							if (this.beam != null) {
								pUVar3 = UnityEngine_Component.get_transform(this.beam);
								UVar23 = UnityEngine_Transform.get_up(pUVar9);
								forward.y = fVar16;
								forward.x = fVar18;
								forward.z = fVar17;
								rotation = UnityEngine_Quaternion.LookRotation(forward,UVar23);
								if (pUVar3 != null) {
									UnityEngine_Transform.SetPositionAndRotation(pUVar3,UVar21,rotation);
									if ((this.beam != null) && (pUVar9 = UnityEngine_Component.get_transform(this.beam), pUVar9 != null)) {
										UVar21.z = fVar15 / UVar22.x;
										UVar21.x = 1.0;
										UVar21.y = 1.0;
										UnityEngine_Transform.set_localScale(pUVar9,UVar21);
										return;
									}
								}
							}
						}
					}
				}
			}
		LAB_029b8634:
			ThrowNullReferenceException();
		}
		pUVar10 = this.beam;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(pUVar10,null);
		if (bVar1) {
			if (this.beam == null) goto LAB_029b8634;
			bVar1 = UnityEngine_Renderer.get_enabled(this.beam);
			if (bVar1) {
				if (this.beam == null) goto LAB_029b8634;
				UnityEngine_Renderer.set_enabled(this.beam,false);
			}
		}
		pUVar10 = this.dot;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(pUVar10,null);
		if (bVar1) {
			if (this.dot == null) goto LAB_029b8634;
			bVar1 = UnityEngine_Renderer.get_enabled(this.dot);
			if (bVar1) {
				if (this.dot == null) goto LAB_029b8634;
				UnityEngine_Renderer.set_enabled(this.dot,false);
			}
		}
		this._DotCollider_k__BackingField = 0x0;
		this._DotOnSurface_k__BackingField = false;
		func_0x026009b8(&this._DotCollider_k__BackingField,0);
		return;
	}

	public void .ctor()
	{
		this.frameDirty = true;
		this.maxRange = 150.0;
		this.dotAngle = 0.004;
		(this.dotSizeLimits).x = 0.006;
		(this.dotSizeLimits).y = 0.25;
		this.shownPull = -1.0;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return;
	}

	private static void .cctor()
	{
		int iVar1;
		UnityEngine_RaycastHit_array *pUVar2;
		Wardraft_Weapons_Attachments_GunLaser_StaticFields *pWVar3;

		pUVar2 = func_0x02600adc(UnityEngine_RaycastHit___TypeInfo,0x10);
		Wardraft_Weapons_Attachments_GunLaser.hits = pUVar2;
		func_0x026009b8(Wardraft_Weapons_Attachments_GunLaser_TypeInfo.static_fields,pUVar2);
		pWVar3 = Wardraft_Weapons_Attachments_GunLaser_TypeInfo.static_fields;
		pWVar3.grabbableLayer = -2;
		pWVar3.hitboxLayer = -2;
		iVar1 = UnityEngine_Shader.PropertyToID("_NearPull");
		Wardraft_Weapons_Attachments_GunLaser.NearPullId = iVar1;
		return;
	}
}

