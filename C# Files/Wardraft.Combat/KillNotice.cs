// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: Wardraft.Combat
[DefaultExecutionOrder(1160)]
public class KillNotice : MonoBehaviour // TypeDefIndex: 1687
{
	// Fields
	private static KillNotice instance; // 0x0
	private Transform card; // 0x20
	private TextMeshPro nameText; // 0x28
	private TextMeshPro streakText; // 0x30
	private TextMeshPro gunText; // 0x38
	private TextMeshPro siphonText; // 0x40
	private MeshRenderer glassR; // 0x48
	private MeshRenderer borderR; // 0x50
	private MeshRenderer skullR; // 0x58
	private MeshRenderer iconR; // 0x60
	private Mesh glass; // 0x68
	private Mesh border; // 0x70
	private Mesh skullMesh; // 0x78
	private Mesh iconMesh; // 0x80
	private MaterialPropertyBlock mpb; // 0x88
	private Vector3 followDir; // 0x90
	private bool hasDir; // 0x9C
	private float born; // 0xA0
	private float pulseAt; // 0xA4
	private bool showing; // 0xA8
	private Vector2 cardSize; // 0xAC
	private static readonly int ColorId; // 0x8
	private static readonly int MainTexId; // 0xC
	public readonly KillStreak Streak; // 0xB8
	[CompilerGenerated]
	private int <Shown>k__BackingField; // 0xC0
	[CompilerGenerated]
	private int <CardsBuilt>k__BackingField; // 0xC4
	private string siphonLine; // 0xC8
	[CompilerGenerated]
	private int <SiphonShown>k__BackingField; // 0xD0
	public static bool DeferCard; // 0x10
	private string pendingName; // 0xD8
	private string pendingStreak; // 0xE0
	private string pendingWeapon; // 0xE8
	private Texture2D pendingIcon; // 0xF0
	private int pendingFrame; // 0xF8
	private bool hasPending; // 0xFC
	private Texture2D currentIcon; // 0x100

	// Properties
	private static DeathScreenSettings S { get; }
	public int Count { get; }
	public int Shown { get; set; }
	public int CardsBuilt { get; set; }
	public string StreakText { get; }
	public string WeaponText { get; }
	public bool WeaponIconShown { get; }
	public Vector2 CardSize { get; }
	public int SiphonShown { get; set; }
	public string SiphonText { get; }
	public bool CardPending { get; }

	// Methods

	public static KillNotice Get()
	{
		bool bVar1;
		UnityEngine_GameObject_o *this;
		Wardraft_Combat_KillNotice_o *pWVar2;

		if ((Wardraft_Combat_KillNotice_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar2 = Wardraft_Combat_KillNotice.instance;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar1 = UnityEngine_Object.op_Equality(pWVar2,null);
		if (bVar1) {
			this = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
			UnityEngine_GameObject.ctor(this,"[KillNotice]");
			pWVar2 =  UnityEngine_GameObject.AddComponent<object>(this, Method_UnityEngine_GameObject_AddComponent<KillNotice>__);
			if ((Wardraft_Combat_KillNotice_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Combat_KillNotice_TypeInfo);
			}
			Wardraft_Combat_KillNotice.instance = pWVar2;
			func_0x026009b8(Wardraft_Combat_KillNotice_TypeInfo.static_fields,pWVar2);
		}
		if ((Wardraft_Combat_KillNotice_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Combat_KillNotice.instance;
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

	public int get_Count()
	{
		return (int)this.showing;
	}

	public string TextOf(int i)
	{
		TMPro_TextMeshPro_o *pTVar1;
		System_String_o *pSVar2;

		if ((i == 0) && (this.showing != false)) {
			pTVar1 = this.nameText;
			if (pTVar1 != null) {
				pSVar2 =  (*(pTVar1.klass.vtable)._65_get_text.methodPtr) (pTVar1,(pTVar1.klass.vtable)._65_get_text.method);
				return pSVar2;
			}
			ThrowNullReferenceException();
		}
		return "";
	}

	public float AlphaOf(int i)
	{
		if ((i == 0) && (this.showing != false)) {
			if (this.nameText != null) {
				return (this.nameText.m_fontColor).b;
			}
			ThrowNullReferenceException();
		}
		return 0.0;
	}

	public Transform RowTransform(int i)
	{
		if ((i == 0) && (this.showing != false)) {
			return this.card;
		}
		return 0x0;
	}

	public int LinesOf(int i)
	{
		int iVar1;
		long lVar2;

		if ((i == 0) && (this.showing != false)) {
			iVar1 = *(int *)(lVar2 + 0x2c);
			if (iVar1 < 2) {
				iVar1 = 1;
			}
		}
		else {
			iVar1 = 0;
		}
		return iVar1;
	}

	public float WidthOf(int i)
	{
		if ((i == 0) && (this.showing != false)) {
			return (this.cardSize).x;
		}
		return 0.0;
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
	public int get_CardsBuilt()
	{
		return this._CardsBuilt_k__BackingField;
	}

	[CompilerGenerated]
	private void set_CardsBuilt(int value)
	{
		this._CardsBuilt_k__BackingField = value;
		return;
	}

	public string get_StreakText()
	{
		bool bVar1;
		UnityEngine_GameObject_o *__this_00;
		TMPro_TextMeshPro_o *pTVar2;
		System_String_o *pSVar3;

		if (this.showing == false) {
			return "";
		}
		if ((this.streakText != null) && (__this_00 = UnityEngine_Component.get_gameObject(this.streakText), __this_00 != null)) {
			bVar1 = UnityEngine_GameObject.get_activeSelf(__this_00);
			if (!bVar1) {
				return "";
			}
			pTVar2 = this.streakText;
			if (pTVar2 != null) {
				pSVar3 =  (*(pTVar2.klass.vtable)._65_get_text.methodPtr) (pTVar2,(pTVar2.klass.vtable)._65_get_text.method);
				return pSVar3;
			}
		}
		ThrowNullReferenceException();
	}

	public string get_WeaponText()
	{
		TMPro_TextMeshPro_o *pTVar1;
		System_String_o *pSVar2;
		MethodInfo *extraout_x1;

		if (this.showing != false) {
			pTVar1 = this.gunText;
			if (pTVar1 != null) {
				pSVar2 =  (*(pTVar1.klass.vtable)._65_get_text.methodPtr) (pTVar1,(pTVar1.klass.vtable)._65_get_text.method);
				return pSVar2;
			}
			ThrowNullReferenceException(0,method);
		}
		return "";
	}

	public bool get_WeaponIconShown()
	{
		bool bVar1;
		undefined1 uVar2;
		UnityEngine_GameObject_o *pUVar3;
		MethodInfo *extraout_x1;
		UnityEngine_Object_o *x;

		if (this.showing != false) {
			x = this.iconR;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
			}
			bVar1 = UnityEngine_Object.op_Inequality(x,null);
			if (bVar1) {
				if ((this.iconR != null) && (pUVar3 = UnityEngine_Component.get_gameObject(this.iconR), pUVar3 != null)) {
					if (pcRam0000000005e1ae10 == (code *)0x0) {
						pcRam0000000005e1ae10 = (code *)func_0x026009d0(&UNK_011614ed /* constant table: int[] {1953066581, 1735279993, 778399337, 1701667143} */);
					}
					uVar2 = (*pcRam0000000005e1ae10)(pUVar3);
					return (bool)uVar2;
				}
				ThrowNullReferenceException();
			}
		}
		return false;
	}

	public Vector2 get_CardSize()
	{
		return this.cardSize;
	}

	private void Awake()
	{
		UnityEngine_MaterialPropertyBlock_o *__this_00;
		MethodInfo *method_00;
		Wardraft_Combat_DeathScreenSettings_o *pWVar1;
		MethodInfo *extraout_x1;
		Wardraft_Combat_KillStreak_o *pWVar2;

		if ((Wardraft_Combat_KillNotice_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Combat_KillNotice_TypeInfo,method);
		}
		Wardraft_Combat_KillNotice.instance = this;
		func_0x026009b8(Wardraft_Combat_KillNotice_TypeInfo.static_fields,this);
		__this_00 =  func_0x02600c80(UnityEngine_MaterialPropertyBlock_TypeInfo);
		UnityEngine_MaterialPropertyBlock.ctor(__this_00);
		this.mpb = __this_00;
		method_00 = func_0x026009b8(&this.mpb,__this_00);
		pWVar2 = this.Streak;
		pWVar1 = Wardraft_Combat_DeathScreenSettings.Get(method_00);
		if ((pWVar1 != null) && (pWVar2 != null)) {
			pWVar2.Window = pWVar1.killStreakWindow;
			return;
		}
		ThrowNullReferenceException();
	}

	private void OnDestroy()
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_Combat_KillNotice_StaticFields *pWVar4;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		Wardraft_Combat_KillNotice_o *x;

		if ((Wardraft_Combat_KillNotice_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Combat_KillNotice_TypeInfo,method);
			method = extraout_x1_00;
		}
		x = Wardraft_Combat_KillNotice.instance;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar3 = UnityEngine_Object.op_Equality(x,this);
		if (bVar3) {
			if ((Wardraft_Combat_KillNotice_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_Combat_KillNotice.instance = 0x0;
			pWVar4 = Wardraft_Combat_KillNotice_TypeInfo.static_fields;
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
		UnityEngine_Events_UnityAction.ctor(__this_00,this, (longlong)Method_Wardraft_Combat_KillNotice_OnBeforeRender__);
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
		UnityEngine_Events_UnityAction.ctor(__this_00,this, (longlong)Method_Wardraft_Combat_KillNotice_OnBeforeRender__);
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

	public void ResetStreak()
	{
		Wardraft_Combat_KillStreak_o *pWVar1;

		pWVar1 = this.Streak;
		if (pWVar1 != null) {
			pWVar1._Count_k__BackingField = 0;
			pWVar1._LastKillTime_k__BackingField = -INFINITY;
			return;
		}
		ThrowNullReferenceException();
	}

	public void Prewarm()
	{
		bool bVar1;
		Wardraft_Combat_KillNotice_c *method_00;
		Wardraft_Combat_DeathScreenSettings_o *__this_00;
		UnityEngine_GameObject_o *pUVar2;
		UnityEngine_MeshRenderer_o *pUVar3;
		TMPro_TextMeshPro_o *pTVar4;
		Wardraft_Combat_CombatSettings_o *pWVar5;
		MethodInfo *extraout_x1;
		MethodInfo *method_01;
		MethodInfo *method_02;
		MethodInfo *method_03;
		MethodInfo *in_x5;
		UnityEngine_Transform_o *pUVar6;
		UnityEngine_Transform_o **ppUVar7;
		UnityEngine_Transform_o *__this_01;
		UnityEngine_MeshRenderer_o **ppUVar8;
		TMPro_TextMeshPro_o **ppTVar9;
		UnityEngine_Material_o *pUVar10;
		TMPro_TextMeshPro_o **ppTVar11;
		float fVar12;
		UnityEngine_Color_o color;

		pUVar6 = this.card;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Equality(pUVar6,null);
		if (bVar1) {
			method_00 = Wardraft_Combat_KillNotice_TypeInfo;
			if ((Wardraft_Combat_KillNotice_TypeInfo._2).cctor_finished == 0) {
				method_00 = func_0x02600b6c();
			}
			__this_00 = Wardraft_Combat_DeathScreenSettings.Get(method_00);
			this._CardsBuilt_k__BackingField = this._CardsBuilt_k__BackingField + 1;
			pUVar2 = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
			UnityEngine_GameObject.ctor(pUVar2,"KillCard");
			if (pUVar2 != null) {
				pUVar6 = UnityEngine_GameObject.get_transform(pUVar2);
				ppUVar7 = &this.card;
				*ppUVar7 = pUVar6;
				func_0x026009b8(ppUVar7,pUVar6);
				__this_01 = *ppUVar7;
				pUVar6 = UnityEngine_Component.get_transform(this);
				if ((__this_01 != null) && (UnityEngine_Transform.SetParent(__this_01,pUVar6,false), __this_00 != null)) {
					pUVar6 = *ppUVar7;
					pUVar10 = __this_00.frostMaterial;
					if ((Wardraft_Combat_FrostUi_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pUVar3 = Wardraft_Combat_FrostUi.Part(pUVar6,"Glass",pUVar10,0xfd8,&this.glass,in_x5);
					ppUVar8 = &this.glassR;
					*ppUVar8 = pUVar3;
					func_0x026009b8(ppUVar8,pUVar3);
					if ((*ppUVar8 != null) && (pUVar6 = UnityEngine_Component.get_transform(*ppUVar8), pUVar6 != null)) {
						UnityEngine_Transform.set_localPosition(pUVar6,(UnityEngine_Vector3_o)(ZEXT412(0x3b03126f) << 0x40));
						pUVar3 = Wardraft_Combat_FrostUi.Part(this.card,"Border",__this_00.uiMaterial,0xfd9, &this.border,in_x5);
						this.borderR = pUVar3;
						func_0x026009b8();
						pUVar3 = Wardraft_Combat_FrostUi.Part(this.card,"Skull",__this_00.uiMaterial,0xfda, &this.skullMesh,in_x5);
						this.skullR = pUVar3;
						func_0x026009b8();
						color.b = 1.0;
						color.a = 1.0;
						color.r = 1.0;
						color.g = 1.0;
						Wardraft_Combat_FrostUi.Quad(this.skullMesh,__this_00.popupSkullSize,__this_00.popupSkullSize,color, method_01);
						pUVar10 = __this_00.uiMaterial;
						method_03 = &this.iconMesh;
						pUVar3 = Wardraft_Combat_FrostUi.Part(this.card,"WeaponIcon",pUVar10,0xfda, (UnityEngine_Mesh_o **)method_03,in_x5);
						this.iconR = pUVar3;
						func_0x026009b8();
						pTVar4 = Wardraft_Combat_KillNotice.Text(this,"Streak",__this_00.popupStreakSize, __this_00.streakColor,3.0,pUVar10);
						ppTVar9 = &this.streakText;
						*ppTVar9 = pTVar4;
						func_0x026009b8(ppTVar9,pTVar4);
						pTVar4 = Wardraft_Combat_KillNotice.Text(this,"Name",__this_00.popupNameSize, __this_00.titleColor,2.0,pUVar10);
						ppTVar11 = &this.nameText;
						*ppTVar11 = pTVar4;
						func_0x026009b8(ppTVar11,pTVar4);
						Wardraft_Combat_DeathScreenSettings.Style(__this_00,*ppTVar9,true,0,method_03);
						method_02 = 0x1;
						Wardraft_Combat_DeathScreenSettings.Style(__this_00,*ppTVar11,true,0,method_03);
						pTVar4 = Wardraft_Combat_KillNotice.Text(this,"Weapon",__this_00.popupGunSize, __this_00.subColor,2.0,method_02);
						this.gunText = pTVar4;
						func_0x026009b8();
						fVar12 = __this_00.popupGunSize;
						pWVar5 = Wardraft_Combat_CombatSettings.Get();
						if (pWVar5 != null) {
							pTVar4 = Wardraft_Combat_KillNotice.Text(this,"Siphon",fVar12 * 1.05,pWVar5.siphonTextColor, 2.0,method_02);
							ppTVar9 = &this.siphonText;
							*ppTVar9 = pTVar4;
							func_0x026009b8(ppTVar9,pTVar4);
							Wardraft_Combat_DeathScreenSettings.Style(__this_00,*ppTVar9,true,0,method_03);
							if ((*ppTVar9 != null) && (pUVar2 = UnityEngine_Component.get_gameObject(*ppTVar9), pUVar2 != null)) {
								UnityEngine_GameObject.SetActive(pUVar2,false);
								if ((*ppUVar7 != null) && (pUVar2 = UnityEngine_Component.get_gameObject(*ppUVar7), pUVar2 != null)) {
									if (pcRam0000000005e1ae08 == (code *)0x0) {
										pcRam0000000005e1ae08 = (code *)func_0x026009d0(&UNK_01187218 /* constant table: int[] {1953066581, 1735279993, 778399337, 1701667143} */);
									}
									(*pcRam0000000005e1ae08)(pUVar2,0);
									return;
								}
							}
						}
					}
				}
			}
			ThrowNullReferenceException();
		}
		return;
	}

	public void HideNow()
	{
		bool bVar1;
		UnityEngine_GameObject_o *pUVar2;
		MethodInfo *extraout_x1;
		UnityEngine_Transform_o *x;

		this.showing = false;
		this.hasPending = false;
		x = this.card;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Inequality(x,null);
		if (bVar1) {
			if ((this.card != null) && (pUVar2 = UnityEngine_Component.get_gameObject(this.card), pUVar2 != null)) {
				if (pcRam0000000005e1ae08 == (code *)0x0) {
					pcRam0000000005e1ae08 = (code *)func_0x026009d0(&UNK_01187218 /* constant table: int[] {1953066581, 1735279993, 778399337, 1701667143} */);
				}
				(*pcRam0000000005e1ae08)(pUVar2,0);
				return;
			}
			ThrowNullReferenceException();
		}
		return;
	}

	public void ShowSiphon(int gained)
	{
		bool bVar1;
		System_String_o *pSVar2;
		MethodInfo *method_00;
		System_String_o *method_01;
		UnityEngine_Transform_o *x;
		TMPro_TextMeshPro_o *x_00;
		float fVar3;
		int iStack_24;

		iStack_24 = gained;
		if (this.showing != false) {
			x = this.card;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Equality(x,null);
			if (!bVar1) {
				x_00 = this.siphonText;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				method_01 = 0x0;
				bVar1 = UnityEngine_Object.op_Equality(x_00,null);
				if (!bVar1) {
					pSVar2 = "HP FULL";
					if (0 < gained) {
						pSVar2 = System_Int32.ToString((int)&iStack_24);
						method_01 = " HP";
						pSVar2 = System_String.Concat("+",pSVar2," HP");
					}
					this.siphonLine = pSVar2;
					func_0x026009b8();
					this._SiphonShown_k__BackingField = this._SiphonShown_k__BackingField + 1;
					Wardraft_Combat_KillNotice.Layout(this,this.currentIcon,method_01);
					fVar3 = UnityEngine_Time.get_time();
					this.pulseAt = fVar3;
					Wardraft_Combat_KillNotice.Apply(this,method_00);
				}
			}
		}
		return;
	}

	[CompilerGenerated]
	public int get_SiphonShown()
	{
		return this._SiphonShown_k__BackingField;
	}

	[CompilerGenerated]
	private void set_SiphonShown(int value)
	{
		this._SiphonShown_k__BackingField = value;
		return;
	}

	public string get_SiphonText()
	{
		bool bVar1;
		UnityEngine_GameObject_o *__this_00;
		System_String_o *pSVar2;
		MethodInfo *extraout_x1;
		TMPro_TextMeshPro_o *pTVar3;

		if (this.showing != false) {
			pTVar3 = this.siphonText;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
			}
			bVar1 = UnityEngine_Object.op_Inequality(pTVar3,null);
			if (bVar1) {
				if ((this.siphonText != null) && (__this_00 = UnityEngine_Component.get_gameObject(this.siphonText), __this_00 != null)) {
					bVar1 = UnityEngine_GameObject.get_activeSelf(__this_00);
					if (!bVar1) {
						return "";
					}
					pTVar3 = this.siphonText;
					if (pTVar3 != null) {
						pSVar2 =  (*(pTVar3.klass.vtable)._65_get_text.methodPtr) (pTVar3,(pTVar3.klass.vtable)._65_get_text.method);
						return pSVar2;
					}
				}
				ThrowNullReferenceException();
			}
		}
		return "";
	}

	public int ShowKill(KillInfo k, string victimName)
	{
		int count;
		int iVar1;
		Wardraft_Combat_KillNotice_c *method_00;
		Wardraft_Combat_DeathScreenSettings_o *s;
		System_String_o *pSVar2;
		System_String_o *pSVar3;
		UnityEngine_Texture2D_o *pUVar4;
		MethodInfo *method_01;
		MethodInfo *method_02;
		Wardraft_Combat_KillStreak_o *__this_00;
		float time;
		Wardraft_Combat_KillInfo_o WStack_90;
		Wardraft_Combat_KillInfo_o WStack_70;
		System_String_o *pSStack_48;

		pSStack_48 = 0x0;
		method_00 = Wardraft_Combat_KillNotice_TypeInfo;
		if ((Wardraft_Combat_KillNotice_TypeInfo._2).cctor_finished == 0) {
			method_00 = func_0x02600b6c();
		}
		s = Wardraft_Combat_DeathScreenSettings.Get(method_00);
		if ((s != null) && (__this_00 = this.Streak, __this_00 != null)) {
			__this_00.Window = s.killStreakWindow;
			time = UnityEngine_Time.get_time();
			count = Wardraft_Combat_KillStreak.RegisterKill(__this_00,time);
			WStack_70.cause = k.cause;
			WStack_70.self = k.self;
			WStack_70.headshot = k.headshot;
			WStack_70._11_1_ = k.field_0xb;
			WStack_70.time = k.time;
			WStack_70.victim = k.victim;
			WStack_70.killer = k.killer;
			WStack_70.thrown = k.thrown;
			WStack_70._25_7_ = *(undefined7 *)&k.field_0x19;
			WStack_70.weapon = k.weapon;
			if ((Wardraft_Combat_DeathMessages_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Combat_DeathMessages_TypeInfo);
			}
			WStack_90.cause = WStack_70.cause;
			WStack_90.self = WStack_70.self;
			WStack_90.headshot = WStack_70.headshot;
			WStack_90._11_1_ = WStack_70._11_1_;
			WStack_90.time = WStack_70.time;
			WStack_90.victim = WStack_70.victim;
			WStack_90.killer = WStack_70.killer;
			WStack_90.thrown = WStack_70.thrown;
			WStack_90._25_7_ = WStack_70._25_7_;
			WStack_90.weapon = WStack_70.weapon;
			pSVar2 = Wardraft_Combat_DeathMessages.PopupWeapon(&WStack_90,s,&pSStack_48);
			method_02 = 0x0;
			pSVar3 = Wardraft_Combat_DeathMessages.PopupName(victimName,s);
			this.pendingName = pSVar3;
			func_0x026009b8();
			pSVar3 = Wardraft_Combat_DeathScreenSettings.StreakLabel(s,count,method_02);
			this.pendingStreak = pSVar3;
			func_0x026009b8();
			this.pendingWeapon = pSVar2;
			func_0x026009b8(&this.pendingWeapon,pSVar2);
			pUVar4 = Wardraft_Combat_DeathScreenSettings.IconFor(s,pSStack_48,method_02);
			this.pendingIcon = pUVar4;
			func_0x026009b8(&this.pendingIcon,pUVar4);
			iVar1 = UnityEngine_Time.get_frameCount();
			this.pendingFrame = iVar1;
			this.hasPending = true;
			if (Wardraft_Combat_KillNotice.DeferCard == false) {
				Wardraft_Combat_KillNotice.PresentPending(this,method_01);
			}
			return count;
		}
		ThrowNullReferenceException();
	}

	public bool get_CardPending()
	{
		return this.hasPending;
	}

	private void PresentPending()
	{
		System_String_o *pSVar1;
		Wardraft_Combat_KillNotice_o *pWVar2;
		Wardraft_Combat_KillNotice_o *pWVar3;
		System_String_o *pSVar4;
		System_String_o *value;
		System_String_o *pSVar5;
		UnityEngine_Texture2D_o *icon;
		bool bVar6;
		bool bVar7;
		Wardraft_Combat_KillNotice_c *pWVar8;
		Wardraft_Combat_DeathScreenSettings_o *pWVar9;
		UnityEngine_GameObject_o *pUVar10;
		TMPro_TextMeshPro_o *pTVar11;
		MethodInfo *method_00;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *pMVar12;
		UnityEngine_Vector3_StaticFields *pUVar13;
		UnityEngine_Transform_o *pUVar14;
		UnityEngine_Transform_o *pUVar15;
		float fVar16;
		float fVar17;
		float fVar18;
		float fVar19;
		float fVar20;
		float fVar21;
		UnityEngine_Vector3_o UVar22;
		UnityEngine_Vector3_o UVar23;
		UnityEngine_Vector3_o UVar24;
		UnityEngine_Vector3_o forward;
		UnityEngine_Quaternion_o rotation;

		if (this.hasPending == false) {
			return;
		}
		pSVar4 = this.pendingName;
		pSVar5 = this.pendingStreak;
		value = this.pendingWeapon;
		icon = this.pendingIcon;
		this.hasPending = false;
		pWVar8 = Wardraft_Combat_KillNotice_TypeInfo;
		if ((Wardraft_Combat_KillNotice_TypeInfo._2).cctor_finished == 0) {
			pWVar8 = func_0x02600b6c();
		}
		pWVar9 = Wardraft_Combat_DeathScreenSettings.Get(pWVar8);
		pUVar15 = this.card;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar6 = UnityEngine_Object.op_Equality(pUVar15,null);
		if (bVar6) {
			Wardraft_Combat_KillNotice.Build(this,method_00);
		}
		this._Shown_k__BackingField = this._Shown_k__BackingField + 1;
		if (this.showing == false) {
			bVar6 = false;
		}
		else {
			fVar16 = UnityEngine_Time.get_time();
			if (pWVar9 == null) goto LAB_02c0447c;
			bVar6 = fVar16 - this.born < pWVar9.killNoticePop + pWVar9.killNoticeStay;
		}
		this.showing = true;
		if ((this.card != null) && (pUVar10 = UnityEngine_Component.get_gameObject(this.card), pUVar10 != null)) {
			UnityEngine_GameObject.SetActive(pUVar10,true);
			if (this.streakText != null) {
				pUVar10 = UnityEngine_Component.get_gameObject(this.streakText);
				bVar7 = System_String.IsNullOrEmpty(pSVar5);
				if (pUVar10 != null) {
					UnityEngine_GameObject.SetActive(pUVar10,(bool)(~bVar7 & 1));
					pTVar11 = this.streakText;
					if (pTVar11 != null) {
						pSVar1 = "";
						if (pSVar5 != null) {
							pSVar1 = pSVar5;
						}
						(*(pTVar11.klass.vtable)._66_set_text.methodPtr) (pTVar11,pSVar1,(pTVar11.klass.vtable)._66_set_text.method);
						pTVar11 = this.nameText;
						if (pTVar11 != null) {
							pSVar5 = "";
							if (pSVar4 != null) {
								pSVar5 = pSVar4;
							}
							(*(pTVar11.klass.vtable)._66_set_text.methodPtr) (pTVar11,pSVar5,(pTVar11.klass.vtable)._66_set_text.method);
							pTVar11 = this.gunText;
							if (pTVar11 != null) {
								pSVar4 = "";
								if (value != null) {
									pSVar4 = value;
								}
								(*(pTVar11.klass.vtable)._66_set_text.methodPtr) (pTVar11,pSVar4,(pTVar11.klass.vtable)._66_set_text.method);
								if (this.gunText != null) {
									pUVar10 = UnityEngine_Component.get_gameObject(this.gunText);
									bVar7 = System_String.IsNullOrEmpty(value);
									if (pUVar10 != null) {
										UnityEngine_GameObject.SetActive(pUVar10,(bool)(~bVar7 & 1));
										this.siphonLine = "";
										func_0x026009b8(&this.siphonLine);
										if (this.iconR != null) {
											pUVar10 = UnityEngine_Component.get_gameObject(this.iconR);
											if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c(UnityEngine_Object_TypeInfo);
											}
											bVar7 = UnityEngine_Object.op_Inequality(icon,null);
											if (pUVar10 != null) {
												pMVar12 = 0x0;
												UnityEngine_GameObject.SetActive(pUVar10,bVar7);
												this.currentIcon = icon;
												func_0x026009b8(&this.currentIcon,icon);
												Wardraft_Combat_KillNotice.Layout(this,icon,pMVar12);
												pWVar2 = this;
												if (bVar6) {
													pWVar2 = 0x0;
												}
												pWVar3 = 0x0;
												if (bVar6) {
													pWVar3 = this;
												}
												fVar16 = UnityEngine_Time.get_time();
												if (bVar6) {
													if ((pWVar9 != null) && (pWVar3 != null)) {
														pWVar3.born = fVar16 - pWVar9.killNoticePop;
														fVar17 = UnityEngine_Time.get_time();
														pMVar12 = extraout_x1_00;
		LAB_02c04444:
														this.pulseAt = fVar17;
														if (this.hasDir == false) {
															Wardraft_Combat_KillNotice.SnapDir(this,pMVar12);
															pMVar12 = extraout_x1_01;
														}
														Wardraft_Combat_KillNotice.Apply(this,pMVar12);
														pWVar8 = Wardraft_Combat_KillNotice_TypeInfo;
														if ((Wardraft_Combat_KillNotice_TypeInfo._2).cctor_finished == 0) {
															pWVar8 = func_0x02600b6c();
														}
														pUVar15 = Wardraft_Combat_KillNotice.Cam(pWVar8);
														if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
															func_0x02600b6c(UnityEngine_Object_TypeInfo);
														}
														bVar6 = UnityEngine_Object.op_Equality(pUVar15, 0x0);
														if (!bVar6) {
															pUVar14 = this.card;
															if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
																func_0x02600b6c();
															}
															bVar6 = UnityEngine_Object.op_Equality(pUVar14, 0x0);
															if (!bVar6) {
																pWVar8 = Wardraft_Combat_KillNotice_TypeInfo;
																if ((Wardraft_Combat_KillNotice_TypeInfo._2).cctor_finished == 0) {
																	pWVar8 = func_0x02600b6c();
																}
																pWVar9 = Wardraft_Combat_DeathScreenSettings.Get(pWVar8);
																if (pWVar9 != null) {
																	fVar16 = (this.followDir).x;
																	fVar17 = (this.followDir).y;
																	fVar18 = (this.followDir).z;
																	pUVar13 = UnityEngine_Vector3_TypeInfo.static_fields;
																	fVar19 = (pUVar13.upVector).x;
																	fVar20 = (pUVar13.upVector).y;
																	fVar21 = (pUVar13.upVector).z;
																	UVar22.z = fVar19 * fVar17 - fVar20 * fVar16;
																	UVar22.y = fVar21 * fVar16 - fVar19 * fVar18;
																	UVar22.x = fVar20 * fVar18 - fVar21 * fVar17;
																	rotation = UnityEngine_Quaternion.AngleAxis(pWVar9.killNoticeBelow,UVar22);
																	UVar22 = UnityEngine_Quaternion.op_Multiply(rotation,this.followDir);
																	if (pUVar15 != null) {
																		UVar23 = UnityEngine_Transform.get_position(pUVar15);
																		fVar16 = pWVar9.killNoticeDistance;
																		pUVar14 = UnityEngine_Component.get_transform(this);
																		UVar24 = UnityEngine_Transform.get_position(pUVar15);
																		forward.y = (UVar23.y + UVar22.y * fVar16) - UVar24.y;
																		forward.x = (UVar23.x + UVar22.x * fVar16) - UVar24.x;
																		forward.z = (UVar23.z + UVar22.z * fVar16) - UVar24.z;
																		UnityEngine_Quaternion.LookRotation(forward,UnityEngine_Vector3. upVector);
																		if (pUVar14 != null) {
																			if (pcRam0000000005e1b380 == (code *)0x0) {
																				pcRam0000000005e1b380 = (code *)func_0x026009d0(&UNK_011749d7 /* constant table: int[] {1953066581, 1735279993, 778399337, 1851880020} */,0);
																			}
																			(*pcRam0000000005e1b380) (pUVar14,&stack0xffffffffffffffd0, &stack0xffffffffffffffc0);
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
												else if (pWVar2 != null) {
													fVar17 = -999.0;
													pWVar2.born = fVar16;
													pMVar12 = extraout_x1;
													goto LAB_02c04444;
												}
											}
										}
									}
								}
							}
						}
					}
				}
			}
		}
		LAB_02c0447c:
		ThrowNullReferenceException();
	}

	public void Show(string line)
	{
		System_String_o *pSVar1;
		Wardraft_Combat_KillNotice_o *pWVar2;
		Wardraft_Combat_KillNotice_o *pWVar3;
		System_String_o *value;
		bool bVar4;
		bool bVar5;
		Wardraft_Combat_KillNotice_c *pWVar6;
		Wardraft_Combat_DeathScreenSettings_o *pWVar7;
		UnityEngine_GameObject_o *pUVar8;
		TMPro_TextMeshPro_o *pTVar9;
		MethodInfo *method_00;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *pMVar10;
		UnityEngine_Vector3_StaticFields *pUVar11;
		UnityEngine_Transform_o *pUVar12;
		UnityEngine_Transform_o *pUVar13;
		float fVar14;
		float fVar15;
		float fVar16;
		float fVar17;
		float fVar18;
		float fVar19;
		UnityEngine_Vector3_o UVar20;
		UnityEngine_Vector3_o UVar21;
		UnityEngine_Vector3_o UVar22;
		UnityEngine_Vector3_o forward;
		UnityEngine_Quaternion_o rotation;

		this.hasPending = false;
		value = "";
		pWVar6 = Wardraft_Combat_KillNotice_TypeInfo;
		if ((Wardraft_Combat_KillNotice_TypeInfo._2).cctor_finished == 0) {
			pWVar6 = func_0x02600b6c();
		}
		pWVar7 = Wardraft_Combat_DeathScreenSettings.Get(pWVar6);
		pUVar13 = this.card;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar4 = UnityEngine_Object.op_Equality(pUVar13,null);
		if (bVar4) {
			Wardraft_Combat_KillNotice.Build(this,method_00);
		}
		this._Shown_k__BackingField = this._Shown_k__BackingField + 1;
		if (this.showing == false) {
			bVar4 = false;
		}
		else {
			fVar14 = UnityEngine_Time.get_time();
			if (pWVar7 == null) goto LAB_02c0447c;
			bVar4 = fVar14 - this.born < pWVar7.killNoticePop + pWVar7.killNoticeStay;
		}
		this.showing = true;
		if ((this.card != null) && (pUVar8 = UnityEngine_Component.get_gameObject(this.card), pUVar8 != null)) {
			UnityEngine_GameObject.SetActive(pUVar8,true);
			if (this.streakText != null) {
				pUVar8 = UnityEngine_Component.get_gameObject(this.streakText);
				bVar5 = System_String.IsNullOrEmpty(value);
				if (pUVar8 != null) {
					UnityEngine_GameObject.SetActive(pUVar8,(bool)(~bVar5 & 1));
					pTVar9 = this.streakText;
					if (pTVar9 != null) {
						pSVar1 = "";
						if (value != null) {
							pSVar1 = value;
						}
						(*(pTVar9.klass.vtable)._66_set_text.methodPtr) (pTVar9,pSVar1,(pTVar9.klass.vtable)._66_set_text.method);
						pTVar9 = this.nameText;
						if (pTVar9 != null) {
							pSVar1 = "";
							if (line != null) {
								pSVar1 = line;
							}
							(*(pTVar9.klass.vtable)._66_set_text.methodPtr) (pTVar9,pSVar1,(pTVar9.klass.vtable)._66_set_text.method);
							pTVar9 = this.gunText;
							if (pTVar9 != null) {
								pSVar1 = "";
								if (value != null) {
									pSVar1 = value;
								}
								(*(pTVar9.klass.vtable)._66_set_text.methodPtr) (pTVar9,pSVar1,(pTVar9.klass.vtable)._66_set_text.method);
								if (this.gunText != null) {
									pUVar8 = UnityEngine_Component.get_gameObject(this.gunText);
									bVar5 = System_String.IsNullOrEmpty(value);
									if (pUVar8 != null) {
										UnityEngine_GameObject.SetActive(pUVar8,(bool)(~bVar5 & 1));
										this.siphonLine = "";
										func_0x026009b8(&this.siphonLine);
										if (this.iconR != null) {
											pUVar8 = UnityEngine_Component.get_gameObject(this.iconR);
											if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c(UnityEngine_Object_TypeInfo);
											}
											bVar5 = UnityEngine_Object.op_Inequality(0x0,null);
											if (pUVar8 != null) {
												pMVar10 = 0x0;
												UnityEngine_GameObject.SetActive(pUVar8,bVar5);
												this.currentIcon = 0x0;
												func_0x026009b8(&this.currentIcon,0);
												Wardraft_Combat_KillNotice.Layout(this,0x0,pMVar10);
												pWVar2 = this;
												if (bVar4) {
													pWVar2 = 0x0;
												}
												pWVar3 = 0x0;
												if (bVar4) {
													pWVar3 = this;
												}
												fVar14 = UnityEngine_Time.get_time();
												if (bVar4) {
													if ((pWVar7 != null) && (pWVar3 != null)) {
														pWVar3.born = fVar14 - pWVar7.killNoticePop;
														fVar15 = UnityEngine_Time.get_time();
														pMVar10 = extraout_x1_00;
		LAB_02c04444:
														this.pulseAt = fVar15;
														if (this.hasDir == false) {
															Wardraft_Combat_KillNotice.SnapDir(this,pMVar10);
															pMVar10 = extraout_x1_01;
														}
														Wardraft_Combat_KillNotice.Apply(this,pMVar10);
														pWVar6 = Wardraft_Combat_KillNotice_TypeInfo;
														if ((Wardraft_Combat_KillNotice_TypeInfo._2).cctor_finished == 0) {
															pWVar6 = func_0x02600b6c();
														}
														pUVar13 = Wardraft_Combat_KillNotice.Cam(pWVar6);
														if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
															func_0x02600b6c(UnityEngine_Object_TypeInfo);
														}
														bVar4 = UnityEngine_Object.op_Equality(pUVar13, 0x0);
														if (!bVar4) {
															pUVar12 = this.card;
															if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
																func_0x02600b6c();
															}
															bVar4 = UnityEngine_Object.op_Equality(pUVar12, 0x0);
															if (!bVar4) {
																pWVar6 = Wardraft_Combat_KillNotice_TypeInfo;
																if ((Wardraft_Combat_KillNotice_TypeInfo._2).cctor_finished == 0) {
																	pWVar6 = func_0x02600b6c();
																}
																pWVar7 = Wardraft_Combat_DeathScreenSettings.Get(pWVar6);
																if (pWVar7 != null) {
																	fVar14 = (this.followDir).x;
																	fVar15 = (this.followDir).y;
																	fVar16 = (this.followDir).z;
																	pUVar11 = UnityEngine_Vector3_TypeInfo.static_fields;
																	fVar17 = (pUVar11.upVector).x;
																	fVar18 = (pUVar11.upVector).y;
																	fVar19 = (pUVar11.upVector).z;
																	UVar20.z = fVar17 * fVar15 - fVar18 * fVar14;
																	UVar20.y = fVar19 * fVar14 - fVar17 * fVar16;
																	UVar20.x = fVar18 * fVar16 - fVar19 * fVar15;
																	rotation = UnityEngine_Quaternion.AngleAxis(pWVar7.killNoticeBelow,UVar20);
																	UVar20 = UnityEngine_Quaternion.op_Multiply(rotation,this.followDir);
																	if (pUVar13 != null) {
																		UVar21 = UnityEngine_Transform.get_position(pUVar13);
																		fVar14 = pWVar7.killNoticeDistance;
																		pUVar12 = UnityEngine_Component.get_transform(this);
																		UVar22 = UnityEngine_Transform.get_position(pUVar13);
																		forward.y = (UVar21.y + UVar20.y * fVar14) - UVar22.y;
																		forward.x = (UVar21.x + UVar20.x * fVar14) - UVar22.x;
																		forward.z = (UVar21.z + UVar20.z * fVar14) - UVar22.z;
																		UnityEngine_Quaternion.LookRotation(forward,UnityEngine_Vector3. upVector);
																		if (pUVar12 != null) {
																			if (pcRam0000000005e1b380 == (code *)0x0) {
																				pcRam0000000005e1b380 = (code *)func_0x026009d0(&UNK_011749d7 /* constant table: int[] {1953066581, 1735279993, 778399337, 1851880020} */,0);
																			}
																			(*pcRam0000000005e1b380) (pUVar12,&stack0xffffffffffffffd0, &stack0xffffffffffffffc0);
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
												else if (pWVar2 != null) {
													fVar15 = -999.0;
													pWVar2.born = fVar14;
													pMVar10 = extraout_x1;
													goto LAB_02c04444;
												}
											}
										}
									}
								}
							}
						}
					}
				}
			}
		}
		LAB_02c0447c:
		ThrowNullReferenceException();
	}

	private void Present(string name, string streakLine, string weapon, Texture2D icon)
	{
		System_String_o *pSVar1;
		Wardraft_Combat_KillNotice_o *pWVar2;
		Wardraft_Combat_KillNotice_o *pWVar3;
		bool bVar4;
		bool bVar5;
		Wardraft_Combat_KillNotice_c *pWVar6;
		Wardraft_Combat_DeathScreenSettings_o *pWVar7;
		UnityEngine_GameObject_o *pUVar8;
		TMPro_TextMeshPro_o *pTVar9;
		MethodInfo *method_00;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *pMVar10;
		UnityEngine_Vector3_StaticFields *pUVar11;
		UnityEngine_Transform_o *pUVar12;
		UnityEngine_Transform_o *pUVar13;
		float fVar14;
		float fVar15;
		float fVar16;
		float fVar17;
		float fVar18;
		float fVar19;
		UnityEngine_Vector3_o UVar20;
		UnityEngine_Vector3_o UVar21;
		UnityEngine_Vector3_o UVar22;
		UnityEngine_Vector3_o forward;
		UnityEngine_Quaternion_o rotation;

		pWVar6 = Wardraft_Combat_KillNotice_TypeInfo;
		if ((Wardraft_Combat_KillNotice_TypeInfo._2).cctor_finished == 0) {
			pWVar6 = func_0x02600b6c();
		}
		pWVar7 = Wardraft_Combat_DeathScreenSettings.Get(pWVar6);
		pUVar13 = this.card;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar4 = UnityEngine_Object.op_Equality(pUVar13,null);
		if (bVar4) {
			Wardraft_Combat_KillNotice.Build(this,method_00);
		}
		this._Shown_k__BackingField = this._Shown_k__BackingField + 1;
		if (this.showing == false) {
			bVar4 = false;
		}
		else {
			fVar14 = UnityEngine_Time.get_time();
			if (pWVar7 == null) goto LAB_02c0447c;
			bVar4 = fVar14 - this.born < pWVar7.killNoticePop + pWVar7.killNoticeStay;
		}
		this.showing = true;
		if ((this.card != null) && (pUVar8 = UnityEngine_Component.get_gameObject(this.card), pUVar8 != null)) {
			UnityEngine_GameObject.SetActive(pUVar8,true);
			if (this.streakText != null) {
				pUVar8 = UnityEngine_Component.get_gameObject(this.streakText);
				bVar5 = System_String.IsNullOrEmpty(streakLine);
				if (pUVar8 != null) {
					UnityEngine_GameObject.SetActive(pUVar8,(bool)(~bVar5 & 1));
					pTVar9 = this.streakText;
					if (pTVar9 != null) {
						pSVar1 = "";
						if (streakLine != null) {
							pSVar1 = streakLine;
						}
						(*(pTVar9.klass.vtable)._66_set_text.methodPtr) (pTVar9,pSVar1,(pTVar9.klass.vtable)._66_set_text.method);
						pTVar9 = this.nameText;
						if (pTVar9 != null) {
							pSVar1 = "";
							if (name != null) {
								pSVar1 = name;
							}
							(*(pTVar9.klass.vtable)._66_set_text.methodPtr) (pTVar9,pSVar1,(pTVar9.klass.vtable)._66_set_text.method);
							pTVar9 = this.gunText;
							if (pTVar9 != null) {
								pSVar1 = "";
								if (weapon != null) {
									pSVar1 = weapon;
								}
								(*(pTVar9.klass.vtable)._66_set_text.methodPtr) (pTVar9,pSVar1,(pTVar9.klass.vtable)._66_set_text.method);
								if (this.gunText != null) {
									pUVar8 = UnityEngine_Component.get_gameObject(this.gunText);
									bVar5 = System_String.IsNullOrEmpty(weapon);
									if (pUVar8 != null) {
										UnityEngine_GameObject.SetActive(pUVar8,(bool)(~bVar5 & 1));
										this.siphonLine = "";
										func_0x026009b8(&this.siphonLine);
										if (this.iconR != null) {
											pUVar8 = UnityEngine_Component.get_gameObject(this.iconR);
											if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c(UnityEngine_Object_TypeInfo);
											}
											bVar5 = UnityEngine_Object.op_Inequality(icon,null);
											if (pUVar8 != null) {
												pMVar10 = 0x0;
												UnityEngine_GameObject.SetActive(pUVar8,bVar5);
												this.currentIcon = icon;
												func_0x026009b8(&this.currentIcon,icon);
												Wardraft_Combat_KillNotice.Layout(this,icon,pMVar10);
												pWVar2 = this;
												if (bVar4) {
													pWVar2 = 0x0;
												}
												pWVar3 = 0x0;
												if (bVar4) {
													pWVar3 = this;
												}
												fVar14 = UnityEngine_Time.get_time();
												if (bVar4) {
													if ((pWVar7 != null) && (pWVar3 != null)) {
														pWVar3.born = fVar14 - pWVar7.killNoticePop;
														fVar15 = UnityEngine_Time.get_time();
														pMVar10 = extraout_x1_00;
		LAB_02c04444:
														this.pulseAt = fVar15;
														if (this.hasDir == false) {
															Wardraft_Combat_KillNotice.SnapDir(this,pMVar10);
															pMVar10 = extraout_x1_01;
														}
														Wardraft_Combat_KillNotice.Apply(this,pMVar10);
														pWVar6 = Wardraft_Combat_KillNotice_TypeInfo;
														if ((Wardraft_Combat_KillNotice_TypeInfo._2).cctor_finished == 0) {
															pWVar6 = func_0x02600b6c();
														}
														pUVar13 = Wardraft_Combat_KillNotice.Cam(pWVar6);
														if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
															func_0x02600b6c(UnityEngine_Object_TypeInfo);
														}
														bVar4 = UnityEngine_Object.op_Equality(pUVar13, 0x0);
														if (!bVar4) {
															pUVar12 = this.card;
															if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
																func_0x02600b6c();
															}
															bVar4 = UnityEngine_Object.op_Equality(pUVar12, 0x0);
															if (!bVar4) {
																pWVar6 = Wardraft_Combat_KillNotice_TypeInfo;
																if ((Wardraft_Combat_KillNotice_TypeInfo._2).cctor_finished == 0) {
																	pWVar6 = func_0x02600b6c();
																}
																pWVar7 = Wardraft_Combat_DeathScreenSettings.Get(pWVar6);
																if (pWVar7 != null) {
																	fVar14 = (this.followDir).x;
																	fVar15 = (this.followDir).y;
																	fVar16 = (this.followDir).z;
																	pUVar11 = UnityEngine_Vector3_TypeInfo.static_fields;
																	fVar17 = (pUVar11.upVector).x;
																	fVar18 = (pUVar11.upVector).y;
																	fVar19 = (pUVar11.upVector).z;
																	UVar20.z = fVar17 * fVar15 - fVar18 * fVar14;
																	UVar20.y = fVar19 * fVar14 - fVar17 * fVar16;
																	UVar20.x = fVar18 * fVar16 - fVar19 * fVar15;
																	rotation = UnityEngine_Quaternion.AngleAxis(pWVar7.killNoticeBelow,UVar20);
																	UVar20 = UnityEngine_Quaternion.op_Multiply(rotation,this.followDir);
																	if (pUVar13 != null) {
																		UVar21 = UnityEngine_Transform.get_position(pUVar13);
																		fVar14 = pWVar7.killNoticeDistance;
																		pUVar12 = UnityEngine_Component.get_transform(this);
																		UVar22 = UnityEngine_Transform.get_position(pUVar13);
																		forward.y = (UVar21.y + UVar20.y * fVar14) - UVar22.y;
																		forward.x = (UVar21.x + UVar20.x * fVar14) - UVar22.x;
																		forward.z = (UVar21.z + UVar20.z * fVar14) - UVar22.z;
																		UnityEngine_Quaternion.LookRotation(forward,UnityEngine_Vector3. upVector);
																		if (pUVar12 != null) {
																			if (pcRam0000000005e1b380 == (code *)0x0) {
																				pcRam0000000005e1b380 = (code *)func_0x026009d0(&UNK_011749d7 /* constant table: int[] {1953066581, 1735279993, 778399337, 1851880020} */,0);
																			}
																			(*pcRam0000000005e1b380) (pUVar12,&stack0xffffffffffffffd0, &stack0xffffffffffffffc0);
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
												else if (pWVar2 != null) {
													fVar15 = -999.0;
													pWVar2.born = fVar14;
													pMVar10 = extraout_x1;
													goto LAB_02c04444;
												}
											}
										}
									}
								}
							}
						}
					}
				}
			}
		}
		LAB_02c0447c:
		ThrowNullReferenceException();
	}

	private void Layout(Texture2D icon)
	{
		undefined1 auVar1 [12];
		undefined1 auVar2 [12];
		undefined1 auVar3 [12];
		undefined1 auVar4 [12];
		UnityEngine_Color_o UVar5;
		undefined4 uVar6;
		undefined4 uVar7;
		bool bVar8;
		bool bVar9;
		int iVar10;
		Wardraft_Combat_KillNotice_c *method_00;
		Wardraft_Combat_DeathScreenSettings_o *pWVar11;
		UnityEngine_GameObject_o *pUVar12;
		UnityEngine_Component_o *__this_00;
		UnityEngine_Transform_o *pUVar13;
		UnityEngine_RectTransform_o *pUVar14;
		MethodInfo *method_01;
		MethodInfo *method_02;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *extraout_x1_03;
		MethodInfo *extraout_x1_04;
		MethodInfo *pMVar15;
		MethodInfo *extraout_x1_05;
		MethodInfo *method_03;
		undefined4 uVar16;
		TMPro_TextMeshPro_o *pTVar17;
		UnityEngine_Mesh_o *pUVar18;
		float fVar19;
		float fVar20;
		float fVar21;
		float fVar22;
		float fVar23;
		float fVar24;
		float fVar25;
		float fVar26;
		float fVar27;
		float fVar28;
		float fVar29;
		float fVar30;
		float fVar31;
		float fVar32;
		float fVar33;
		UnityEngine_Vector3_o value;
		UnityEngine_Vector3_o value_00;
		UnityEngine_Color_o UVar34;
		float fStack_44;

		method_00 = Wardraft_Combat_KillNotice_TypeInfo;
		if ((Wardraft_Combat_KillNotice_TypeInfo._2).cctor_finished == 0) {
			method_00 = func_0x02600b6c();
		}
		pWVar11 = Wardraft_Combat_DeathScreenSettings.Get(method_00);
		if (pWVar11 != null) {
			fVar19 = pWVar11.popupSkullSize;
			fVar32 = pWVar11.popupPadding;
			fVar20 = Wardraft_Combat_KillNotice.Fit(this.streakText,pWVar11.popupStreakSize,0.46,method_01);
			fVar21 = Wardraft_Combat_KillNotice.Fit(this.nameText,pWVar11.popupNameSize,0.46,method_02);
			if ((this.gunText != null) && (pUVar12 = UnityEngine_Component.get_gameObject(this.gunText), pUVar12 != null)) {
				bVar8 = UnityEngine_GameObject.get_activeSelf(pUVar12);
				fVar28 = 0.0;
				if (bVar8) {
					pTVar17 = this.gunText;
					fVar28 = pWVar11.popupGunSize;
					pMVar15 = extraout_x1;
					if ((Wardraft_Combat_KillNotice_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
						pMVar15 = extraout_x1_00;
					}
					fVar28 = Wardraft_Combat_KillNotice.Fit(pTVar17,fVar28,0.39000002,pMVar15);
				}
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar8 = UnityEngine_Object.op_Inequality(icon,null);
				fVar22 = 0.0;
				fVar29 = 0.0;
				if (bVar8) {
					if (icon == null) goto LAB_02c03b64;
					fVar29 = pWVar11.popupIconMaxWidth;
					iVar10 = (*(icon.klass.vtable)._4_get_width.methodPtr) (icon,(icon.klass.vtable)._4_get_width.method);
					fVar30 = pWVar11.popupIconHeight;
					fVar22 = (float)iVar10;
					if (fVar22 <= 1.0) {
						fVar22 = 1.0;
					}
					iVar10 = (*(icon.klass.vtable)._6_get_height.methodPtr) (icon,(icon.klass.vtable)._6_get_height.method);
					fVar23 = (float)iVar10;
					if (fVar23 <= 1.0) {
						fVar23 = 1.0;
					}
					fVar29 = fVar29 / fVar22;
					fVar30 = fVar30 / fVar23;
					if (fVar30 <= fVar29) {
						fVar29 = fVar30;
					}
					iVar10 = (*(icon.klass.vtable)._4_get_width.methodPtr) (icon,(icon.klass.vtable)._4_get_width.method);
					fVar22 = fVar29 * (float)iVar10;
					iVar10 = (*(icon.klass.vtable)._6_get_height.methodPtr) (icon,(icon.klass.vtable)._6_get_height.method);
					pUVar18 = this.iconMesh;
					fVar29 = fVar29 * (float)iVar10;
					pMVar15 = extraout_x1_01;
					if ((Wardraft_Combat_FrostUi_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(Wardraft_Combat_FrostUi_TypeInfo);
						pMVar15 = extraout_x1_02;
					}
					UVar34.b = 1.0;
					UVar34.a = 1.0;
					UVar34.r = 1.0;
					UVar34.g = 1.0;
					Wardraft_Combat_FrostUi.Quad(pUVar18,fVar22,fVar29,UVar34,pMVar15);
				}
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar8 = UnityEngine_Object.op_Inequality(icon,null);
				fVar30 = 0.008;
				if (fVar28 <= 0.0 || !bVar8) {
					fVar30 = 0.0;
				}
				if ((this.streakText != null) && (pUVar12 = UnityEngine_Component.get_gameObject(this.streakText), pUVar12 != null)) {
					fVar23 = fVar28 + fVar22 + fVar30;
					bVar8 = UnityEngine_GameObject.get_activeSelf(pUVar12);
					fVar31 = 0.0;
					fStack_44 = 0.0;
					if (bVar8) {
						fVar31 = pWVar11.popupStreakSize * 0.085;
					}
					if ((0.0 < fVar23) && (fVar24 = pWVar11.popupGunSize * 0.085, fStack_44 = fVar29, fVar29 <= fVar24)) {
						fStack_44 = fVar24;
					}
					fVar29 = pWVar11.popupNameSize;
					pTVar17 = this.siphonText;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar8 = UnityEngine_Object.op_Inequality(pTVar17,null);
					if (bVar8) {
						bVar8 = System_String.IsNullOrEmpty(this.siphonLine);
						bVar8 = (bool)(~bVar8 & 1);
					}
					else {
						bVar8 = false;
					}
					pTVar17 = this.siphonText;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					method_03 = 0x0;
					bVar9 = UnityEngine_Object.op_Inequality(pTVar17,null);
					pMVar15 = extraout_x1_03;
					if (bVar9) {
						if ((this.siphonText == null) || (pUVar12 = UnityEngine_Component.get_gameObject(this.siphonText), pUVar12 == null)) goto LAB_02c03b64;
						UnityEngine_GameObject.SetActive(pUVar12,bVar8);
						pTVar17 = this.siphonText;
						if (pTVar17 == null) goto LAB_02c03b64;
						method_03 = (pTVar17.klass.vtable)._66_set_text.method;
						(*(pTVar17.klass.vtable)._66_set_text.methodPtr)(pTVar17,this.siphonLine);
						pMVar15 = extraout_x1_04;
					}
					fVar24 = 0.0;
					fVar29 = fVar29 * 0.09;
					fVar33 = 0.0;
					if (bVar8 != false) {
						pTVar17 = this.siphonText;
						fVar24 = pWVar11.popupGunSize;
						if ((Wardraft_Combat_KillNotice_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
							pMVar15 = extraout_x1_05;
						}
						fVar24 = Wardraft_Combat_KillNotice.Fit(pTVar17,fVar24 * 1.05,0.46,pMVar15);
						fVar33 = pWVar11.popupGunSize * 1.05 * 0.085;
					}
					fVar25 = fStack_44 + 0.005;
					fVar26 = fVar31 + 0.002;
					if (fVar31 <= 0.0) {
						fVar26 = 0.0;
					}
					fVar27 = fVar33 + 0.005;
					if (fStack_44 <= 0.0) {
						fVar25 = 0.0;
					}
					if (fVar33 <= 0.0) {
						fVar27 = 0.0;
					}
					if (fVar20 <= fVar24) {
						fVar20 = fVar24;
					}
					if (fVar21 <= fVar23) {
						fVar21 = fVar23;
					}
					__this_00 = this.skullR;
					if (fVar20 <= fVar21) {
						fVar20 = fVar21;
					}
					fVar20 = fVar32 * 2.4 + fVar20;
					fVar21 = fVar32 + fVar29 + fVar32 + fVar19 + 0.005 + fVar26 + fVar25 + fVar27;
					if (fVar20 <= 0.2) {
						fVar20 = 0.2;
					}
					(this.cardSize).x = fVar20;
					(this.cardSize).y = fVar21;
					if ((__this_00 != null) && (pUVar13 = UnityEngine_Component.get_transform(__this_00), pUVar13 != null)) {
						fVar19 = fVar19 * 0.5;
						fVar32 = (fVar21 * 0.5 - fVar32) - fVar19;
						auVar1._4_8_ = 0;
						auVar1._0_4_ = fVar32;
						UnityEngine_Transform.set_localPosition(pUVar13,(UnityEngine_Vector3_o)(auVar1 << 0x20));
						fVar32 = fVar32 - (fVar19 + 0.005);
						if (0.0 < fVar31) {
							if ((this.streakText == null) || (pUVar14 = TMPro_TMP_Text.get_rectTransform(this.streakText), pUVar14 == null)) goto LAB_02c03b64;
							auVar2._4_8_ = 0;
							auVar2._0_4_ = fVar32 + fVar31 * -0.5;
							UnityEngine_Transform.set_localPosition(pUVar14,(UnityEngine_Vector3_o)(auVar2 << 0x20));
							fVar32 = fVar32 - (fVar31 + 0.002);
						}
						if ((this.nameText != null) && (pUVar14 = TMPro_TMP_Text.get_rectTransform(this.nameText), pUVar14 != null)) {
							auVar3._4_8_ = 0;
							auVar3._0_4_ = fVar32 + fVar29 * -0.5;
							UnityEngine_Transform.set_localPosition(pUVar14,(UnityEngine_Vector3_o)(auVar3 << 0x20));
							fVar32 = fVar32 - fVar29;
							if (0.0 < fStack_44) {
								if ((this.iconR == null) || (pUVar13 = UnityEngine_Component.get_transform(this.iconR), pUVar13 == null)) goto LAB_02c03b64;
								fVar32 = fVar32 - (fStack_44 * 0.5 + 0.005);
								value.x = fVar22 * 0.5 + fVar23 * -0.5;
								value.y = fVar32;
								value.z = 0.0;
								UnityEngine_Transform.set_localPosition(pUVar13,value);
								if ((this.gunText == null) || (pUVar14 = TMPro_TMP_Text.get_rectTransform(this.gunText), pUVar14 == null)) goto LAB_02c03b64;
								value_00.y = fVar32 + -0.001;
								value_00.x = fVar28 * 0.5 + fVar30 + fVar22 + fVar23 * -0.5;
								value_00.z = 0.0;
								UnityEngine_Transform.set_localPosition(pUVar14,value_00);
								fVar32 = fVar32 - fStack_44 * 0.5;
							}
							if (0.0 < fVar33) {
								if ((this.siphonText == null) || (pUVar14 = TMPro_TMP_Text.get_rectTransform(this.siphonText), pUVar14 == null)) goto LAB_02c03b64;
								auVar4._4_8_ = 0;
								auVar4._0_4_ = fVar32 + -0.005 + fVar33 * -0.5;
								UnityEngine_Transform.set_localPosition(pUVar14,(UnityEngine_Vector3_o)(auVar4 << 0x20));
							}
							pUVar18 = this.glass;
							UVar5 = pWVar11.popupBottom;
							UVar34 = pWVar11.popupTop;
							fVar19 = fVar21 * 0.25;
							if (0.012 < fVar21 * 0.25) {
								fVar19 = 0.012;
							}
							if ((Wardraft_Combat_FrostUi_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							Wardraft_Combat_FrostUi.RoundedRect(pUVar18,fVar20,fVar21,fVar19,UVar5,UVar34,0.0015,0.08,6,method_03);
							uVar16 = (pWVar11.popupBorderTop).b;
							uVar6 = (pWVar11.popupBorderTop).r;
							uVar7 = (pWVar11.popupBorderTop).g;
							UVar5.g = (float)uVar7;
							UVar5.r = (float)uVar6;
							UVar5.b = (float)uVar16;
							UVar5.a = (pWVar11.popupBorderTop).a;
							Wardraft_Combat_FrostUi.RoundedBorder(this.border,fVar20,fVar21,fVar19,0.0016,pWVar11.popupBorderBottom,UVar5,6,method_03);
							return;
						}
					}
				}
			}
		}
		LAB_02c03b64:
		ThrowNullReferenceException();
	}

	private static float Fit(TextMeshPro t, float size, float max)
	{
		UnityEngine_RectTransform_o *pUVar1;
		float fVar2;
		float fVar3;
		UnityEngine_Vector2_o value;
		UnityEngine_Vector2_o value_00;

		if (t != null) {
			TMPro_TMP_Text.set_fontSize(t,size);
			pUVar1 = TMPro_TMP_Text.get_rectTransform(t);
			if (pUVar1 != null) {
				value.y = 0.1;
				value.x = max;
				UnityEngine_RectTransform.set_sizeDelta(pUVar1,value);
				(*(t.klass.vtable)._106_ForceMeshUpdate.methodPtr) (t,0,0,(t.klass.vtable)._106_ForceMeshUpdate.method);
				fVar2 = (float)(*(t.klass.vtable)._84_get_preferredWidth.methodPtr) (t,(t.klass.vtable)._84_get_preferredWidth.method);
				if (max < fVar2) {
					fVar3 = ((size * max) / fVar2) * 0.98;
					fVar2 = size * 0.7;
					if (size * 0.7 <= fVar3) {
						fVar2 = fVar3;
					}
					TMPro_TMP_Text.set_fontSize(t,fVar2);
					(*(t.klass.vtable)._106_ForceMeshUpdate.methodPtr) (t,0,0,(t.klass.vtable)._106_ForceMeshUpdate.method);
					fVar3 = (float)(*(t.klass.vtable)._84_get_preferredWidth.methodPtr) (t,(t.klass.vtable)._84_get_preferredWidth.method);
					fVar2 = max;
					if (fVar3 <= max) {
						fVar2 = fVar3;
					}
				}
				pUVar1 = TMPro_TMP_Text.get_rectTransform(t);
				if (pUVar1 != null) {
					value_00.x = fVar2 + 0.01;
					value_00.y = 0.1;
					UnityEngine_RectTransform.set_sizeDelta(pUVar1,value_00);
					return fVar2;
				}
			}
		}
		ThrowNullReferenceException();
	}

	private void LateUpdate()
	{
		bool bVar1;
		int iVar2;
		UnityEngine_Transform_o *__this_00;
		Wardraft_Combat_KillNotice_c *pWVar3;
		Wardraft_Combat_DeathScreenSettings_o *pWVar4;
		UnityEngine_GameObject_o *pUVar5;
		MethodInfo *method_00;
		MethodInfo *method_01;
		MethodInfo *method_02;
		UnityEngine_Vector3_StaticFields *pUVar6;
		UnityEngine_Transform_o *pUVar7;
		float fVar8;
		float fVar9;
		float fVar10;
		float fVar11;
		float fVar12;
		float fVar13;
		UnityEngine_Vector3_o UVar14;
		UnityEngine_Vector3_o UVar15;
		UnityEngine_Vector3_o UVar16;
		UnityEngine_Vector3_o forward;
		UnityEngine_Quaternion_o rotation;
		float fStack_30;
		float fStack_2c;

		if ((this.hasPending != false) && (iVar2 = UnityEngine_Time.get_frameCount(), this.pendingFrame < iVar2)) {
			Wardraft_Combat_KillNotice.PresentPending(this,method_00);
		}
		if (this.showing == false) {
			this.hasDir = false;
			return;
		}
		pWVar3 = Wardraft_Combat_KillNotice_TypeInfo;
		if ((Wardraft_Combat_KillNotice_TypeInfo._2).cctor_finished == 0) {
			pWVar3 = func_0x02600b6c();
		}
		pWVar4 = Wardraft_Combat_DeathScreenSettings.Get(pWVar3);
		fVar8 = UnityEngine_Time.get_time();
		if (pWVar4 != null) {
			if (fVar8 - this.born < pWVar4.killNoticePop + pWVar4.killNoticeStay + pWVar4.killNoticeFade) {
				Wardraft_Combat_KillNotice.Apply(this,method_01);
				Wardraft_Combat_KillNotice.Follow(this,method_02);
				pWVar3 = Wardraft_Combat_KillNotice_TypeInfo;
				if ((Wardraft_Combat_KillNotice_TypeInfo._2).cctor_finished == 0) {
					pWVar3 = func_0x02600b6c();
				}
				__this_00 = Wardraft_Combat_KillNotice.Cam(pWVar3);
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Object_TypeInfo);
				}
				bVar1 = UnityEngine_Object.op_Equality(__this_00,null);
				if (!bVar1) {
					pUVar7 = this.card;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar1 = UnityEngine_Object.op_Equality(pUVar7,null);
					if (!bVar1) {
						pWVar3 = Wardraft_Combat_KillNotice_TypeInfo;
						if ((Wardraft_Combat_KillNotice_TypeInfo._2).cctor_finished == 0) {
							pWVar3 = func_0x02600b6c();
						}
						pWVar4 = Wardraft_Combat_DeathScreenSettings.Get(pWVar3);
						if (pWVar4 != null) {
							fVar8 = (this.followDir).x;
							fVar9 = (this.followDir).y;
							fVar10 = (this.followDir).z;
							pUVar6 = UnityEngine_Vector3_TypeInfo.static_fields;
							fVar11 = (pUVar6.upVector).x;
							fVar12 = (pUVar6.upVector).y;
							fVar13 = (pUVar6.upVector).z;
							UVar14.z = fVar11 * fVar9 - fVar12 * fVar8;
							UVar14.y = fVar13 * fVar8 - fVar11 * fVar10;
							UVar14.x = fVar12 * fVar10 - fVar13 * fVar9;
							rotation = UnityEngine_Quaternion.AngleAxis(pWVar4.killNoticeBelow,UVar14);
							UVar14 = UnityEngine_Quaternion.op_Multiply(rotation,this.followDir);
							if (__this_00 != null) {
								UVar15 = UnityEngine_Transform.get_position(__this_00);
								fVar8 = pWVar4.killNoticeDistance;
								fVar9 = UVar15.x + UVar14.x * fVar8;
								fVar10 = UVar15.y + UVar14.y * fVar8;
								pUVar7 = UnityEngine_Component.get_transform(this);
								UVar16 = UnityEngine_Transform.get_position(__this_00);
								forward.y = fVar10 - UVar16.y;
								forward.x = fVar9 - UVar16.x;
								forward.z = (UVar15.z + UVar14.z * fVar8) - UVar16.z;
								UnityEngine_Quaternion.LookRotation(forward,UnityEngine_Vector3.upVector);
								if (pUVar7 != null) {
									_fStack_30 = CONCAT44(fVar10,fVar9);
									if (pcRam0000000005e1b380 == (code *)0x0) {
										pcRam0000000005e1b380 = (code *)func_0x026009d0(&UNK_011749d7 /* constant table: int[] {1953066581, 1735279993, 778399337, 1851880020} */,0);
									}
									(*pcRam0000000005e1b380)(pUVar7,&fStack_30,&stack0xffffffffffffffc0);
									return;
								}
							}
						}
						ThrowNullReferenceException();
					}
				}
				return;
			}
			this.showing = false;
			if ((this.card != null) && (pUVar5 = UnityEngine_Component.get_gameObject(this.card), pUVar5 != null)) {
				if (pcRam0000000005e1ae08 == (code *)0x0) {
					pcRam0000000005e1ae08 = (code *)func_0x026009d0(&UNK_01187218 /* constant table: int[] {1953066581, 1735279993, 778399337, 1701667143} */);
				}
				(*pcRam0000000005e1ae08)(pUVar5,0);
				return;
			}
		}
		ThrowNullReferenceException();
	}

	[BeforeRenderOrder(2070)]
	private void OnBeforeRender()
	{
		bool bVar1;
		Wardraft_Combat_KillNotice_c *pWVar2;
		UnityEngine_Transform_o *__this_00;
		Wardraft_Combat_DeathScreenSettings_o *pWVar3;
		MethodInfo *extraout_x1;
		UnityEngine_Vector3_StaticFields *pUVar4;
		UnityEngine_Transform_o *pUVar5;
		float fVar6;
		float fVar7;
		float fVar8;
		float fVar9;
		float fVar10;
		float fVar11;
		UnityEngine_Vector3_o UVar12;
		UnityEngine_Vector3_o UVar13;
		UnityEngine_Vector3_o UVar14;
		UnityEngine_Vector3_o forward;
		UnityEngine_Quaternion_o rotation;

		if (this.showing == false) {
			return;
		}
		pWVar2 = Wardraft_Combat_KillNotice_TypeInfo;
		if ((Wardraft_Combat_KillNotice_TypeInfo._2).cctor_finished == 0) {
			pWVar2 =  func_0x02600b6c(Wardraft_Combat_KillNotice_TypeInfo,method);
		}
		__this_00 = Wardraft_Combat_KillNotice.Cam(pWVar2);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar1 = UnityEngine_Object.op_Equality(__this_00,null);
		if (!bVar1) {
			pUVar5 = this.card;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Equality(pUVar5,null);
			if (!bVar1) {
				pWVar2 = Wardraft_Combat_KillNotice_TypeInfo;
				if ((Wardraft_Combat_KillNotice_TypeInfo._2).cctor_finished == 0) {
					pWVar2 = func_0x02600b6c();
				}
				pWVar3 = Wardraft_Combat_DeathScreenSettings.Get(pWVar2);
				if (pWVar3 != null) {
					fVar6 = (this.followDir).x;
					fVar7 = (this.followDir).y;
					fVar8 = (this.followDir).z;
					pUVar4 = UnityEngine_Vector3_TypeInfo.static_fields;
					fVar9 = (pUVar4.upVector).x;
					fVar10 = (pUVar4.upVector).y;
					fVar11 = (pUVar4.upVector).z;
					UVar12.z = fVar9 * fVar7 - fVar10 * fVar6;
					UVar12.y = fVar11 * fVar6 - fVar9 * fVar8;
					UVar12.x = fVar10 * fVar8 - fVar11 * fVar7;
					rotation = UnityEngine_Quaternion.AngleAxis(pWVar3.killNoticeBelow,UVar12);
					UVar12 = UnityEngine_Quaternion.op_Multiply(rotation,this.followDir);
					if (__this_00 != null) {
						UVar13 = UnityEngine_Transform.get_position(__this_00);
						fVar6 = pWVar3.killNoticeDistance;
						pUVar5 = UnityEngine_Component.get_transform(this);
						UVar14 = UnityEngine_Transform.get_position(__this_00);
						forward.y = (UVar13.y + UVar12.y * fVar6) - UVar14.y;
						forward.x = (UVar13.x + UVar12.x * fVar6) - UVar14.x;
						forward.z = (UVar13.z + UVar12.z * fVar6) - UVar14.z;
						UnityEngine_Quaternion.LookRotation(forward,UnityEngine_Vector3.upVector);
						if (pUVar5 != null) {
							if (pcRam0000000005e1b380 == (code *)0x0) {
								pcRam0000000005e1b380 = (code *)func_0x026009d0(&UNK_011749d7 /* constant table: int[] {1953066581, 1735279993, 778399337, 1851880020} */,0);
							}
							(*pcRam0000000005e1b380)(pUVar5,&stack0xffffffffffffffd0,&stack0xffffffffffffffc0);
							return;
						}
					}
				}
				ThrowNullReferenceException();
			}
		}
		return;
	}

	private void Apply()
	{
		bool bVar1;
		Wardraft_Combat_KillNotice_c *pWVar2;
		Wardraft_Combat_DeathScreenSettings_o *pWVar3;
		UnityEngine_GameObject_o *__this_00;
		MethodInfo *extraout_x1;
		UnityEngine_MeshRenderer_o *pUVar4;
		UnityEngine_Texture_o *value;
		MethodInfo *in_x3;
		UnityEngine_Vector3_StaticFields *pUVar5;
		UnityEngine_Transform_o *__this_01;
		TMPro_TextMeshPro_o *x;
		UnityEngine_Renderer_o *r;
		UnityEngine_MaterialPropertyBlock_o *pUVar6;
		float fVar7;
		float fVar8;
		float fVar9;
		float fVar10;
		UnityEngine_Vector3_o value_00;
		UnityEngine_Color_o c;
		UnityEngine_Color_o c_00;
		UnityEngine_Color_o c_01;
		UnityEngine_Color_o value_01;

		pWVar2 = Wardraft_Combat_KillNotice_TypeInfo;
		if ((Wardraft_Combat_KillNotice_TypeInfo._2).cctor_finished == 0) {
			pWVar2 =  func_0x02600b6c(Wardraft_Combat_KillNotice_TypeInfo,method);
		}
		pWVar3 = Wardraft_Combat_DeathScreenSettings.Get(pWVar2);
		fVar7 = UnityEngine_Time.get_time();
		if (pWVar3 != null) {
			fVar9 = pWVar3.killNoticePop;
			fVar7 = fVar7 - this.born;
			fVar8 = fVar9;
			if (fVar9 <= 0.01) {
				fVar8 = 0.01;
			}
			fVar8 = fVar7 / fVar8;
			fVar10 = fVar8;
			if (1.0 < fVar8) {
				fVar10 = 1.0;
			}
			if (fVar8 < 0.0) {
				fVar10 = 0.0;
			}
			fVar8 = fVar10;
			if (fVar9 <= fVar7) {
				fVar8 = 1.0;
				fVar9 = fVar9 + pWVar3.killNoticeStay;
				if (fVar9 <= fVar7) {
					fVar8 = (fVar7 - fVar9) / pWVar3.killNoticeFade;
					fVar7 = fVar8;
					if (1.0 < fVar8) {
						fVar7 = 1.0;
					}
					if (fVar8 < 0.0) {
						fVar7 = 0.0;
					}
					if (fVar7 <= 0.0) {
						fVar7 = 0.0;
					}
					fVar7 = fVar7 * fVar7 * 3.0 - fVar7 * fVar7 * (fVar7 + fVar7);
					fVar8 = 1.0 - (fVar7 + (1.0 - fVar7) * 0.0);
				}
			}
			fVar9 = 1.0 - (1.0 - fVar10) * (1.0 - fVar10);
			fVar7 = fVar9 * 0.14999998 + 0.85;
			if (fVar9 < 0.0) {
				fVar7 = 0.85;
			}
			fVar9 = UnityEngine_Time.get_time();
			fVar9 = fVar9 - this.pulseAt;
			if (fVar9 < 0.18) {
				fVar9 = (float)func_0x05699af0((fVar9 * 3.1415927) / 0.18);
				fVar7 = fVar7 * (fVar9 * 0.07 + 1.0);
			}
			__this_01 = this.card;
			if (__this_01 != null) {
				pUVar5 = UnityEngine_Vector3_TypeInfo.static_fields;
				value_00.z = fVar7 * (pUVar5.oneVector).z;
				value_00.y = fVar7 * (pUVar5.oneVector).y;
				value_00.x = fVar7 * (pUVar5.oneVector).x;
				UnityEngine_Transform.set_localScale(__this_01,value_00);
				if (this.nameText != null) {
					TMPro_TMP_Text.set_alpha(this.nameText,fVar8);
					if (this.streakText != null) {
						TMPro_TMP_Text.set_alpha(this.streakText,fVar8);
						if (this.gunText != null) {
							TMPro_TMP_Text.set_alpha(this.gunText,fVar8 * 0.9);
							x = this.siphonText;
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							bVar1 = UnityEngine_Object.op_Inequality(x,null);
							if (bVar1) {
								if (this.siphonText == null) goto LAB_02c03ed4;
								TMPro_TMP_Text.set_alpha(this.siphonText,fVar8);
							}
							c.a = fVar8;
							c.b = 1.0;
							c.r = 1.0;
							c.g = 1.0;
							Wardraft_Combat_KillNotice.Tint(this,this.glassR,c, 0x0,in_x3);
							c_00.a = fVar8;
							c_00.b = 1.0;
							c_00.r = 1.0;
							c_00.g = 1.0;
							Wardraft_Combat_KillNotice.Tint(this,this.borderR,c_00, 0x0,in_x3);
							r = this.skullR;
							pWVar2 = Wardraft_Combat_KillNotice_TypeInfo;
							if ((Wardraft_Combat_KillNotice_TypeInfo._2).cctor_finished == 0) {
								pWVar2 = func_0x02600b6c();
							}
							pWVar3 = Wardraft_Combat_DeathScreenSettings.Get(pWVar2);
							if (pWVar3 != null) {
								c_01.a = fVar8 * 0.95;
								c_01.b = 1.0;
								c_01.r = 1.0;
								c_01.g = 1.0;
								Wardraft_Combat_KillNotice.Tint(this,r,c_01,pWVar3.skullTexture,in_x3);
								if ((this.iconR != null) && (__this_00 = UnityEngine_Component.get_gameObject(this.iconR), __this_00 != null)) {
									bVar1 = UnityEngine_GameObject.get_activeSelf(__this_00);
									if (!bVar1) {
										return;
									}
									pUVar4 = this.iconR;
									value = this.currentIcon;
									if (this.mpb != null) {
										UnityEngine_MaterialPropertyBlock.Clear(this.mpb);
										pUVar6 = this.mpb;
										if ((Wardraft_Combat_KillNotice_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
										}
										if (pUVar6 != null) {
											value_01.a = fVar8 * 0.9;
											value_01.b = 0.9;
											value_01.r = 0.86;
											value_01.g = 0.88;
											UnityEngine_MaterialPropertyBlock.SetColor(pUVar6,Wardraft_Combat_KillNotice.ColorId, value_01);
											if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c();
											}
											bVar1 = UnityEngine_Object.op_Inequality(value,null);
											if (bVar1) {
												pUVar6 = this.mpb;
												if ((Wardraft_Combat_KillNotice_TypeInfo._2).cctor_finished == 0) {
													func_0x02600b6c();
												}
												if (pUVar6 == null) goto LAB_02c04f18;
												UnityEngine_MaterialPropertyBlock.SetTexture(pUVar6,Wardraft_Combat_KillNotice. MainTexId,value);
											}
											if (pUVar4 != null) {
												pUVar6 = this.mpb;
												if (pcRam0000000005e1a1c0 == (code *)0x0) {
													pcRam0000000005e1a1c0 = (code *)func_0x026009d0(&UNK_01165df3 /* constant table: int[] {1953066581, 1735279993, 778399337, 1684956498} */);
												}
												(*pcRam0000000005e1a1c0)(pUVar4,pUVar6);
												return;
											}
										}
									}
		LAB_02c04f18:
									ThrowNullReferenceException();
								}
							}
						}
					}
				}
			}
		}
		LAB_02c03ed4:
		ThrowNullReferenceException();
	}

	private void Tint(Renderer r, Color c, Texture tex)
	{
		bool bVar1;
		UnityEngine_MaterialPropertyBlock_o *pUVar2;

		if (this.mpb != null) {
			UnityEngine_MaterialPropertyBlock.Clear(this.mpb);
			pUVar2 = this.mpb;
			if ((Wardraft_Combat_KillNotice_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if (pUVar2 != null) {
				UnityEngine_MaterialPropertyBlock.SetColor(pUVar2,Wardraft_Combat_KillNotice.ColorId,c);
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar1 = UnityEngine_Object.op_Inequality(tex,null);
				if (bVar1) {
					pUVar2 = this.mpb;
					if ((Wardraft_Combat_KillNotice_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					if (pUVar2 == null) goto LAB_02c04f18;
					UnityEngine_MaterialPropertyBlock.SetTexture(pUVar2,Wardraft_Combat_KillNotice.MainTexId,tex);
				}
				if (r != null) {
					pUVar2 = this.mpb;
					if (pcRam0000000005e1a1c0 == (code *)0x0) {
						pcRam0000000005e1a1c0 = (code *)func_0x026009d0(&UNK_01165df3 /* constant table: int[] {1953066581, 1735279993, 778399337, 1684956498} */);
					}
					(*pcRam0000000005e1a1c0)(r,pUVar2);
					return;
				}
			}
		}
		LAB_02c04f18:
		ThrowNullReferenceException();
	}

	private static Transform Cam()
	{
		bool bVar1;
		UnityEngine_Camera_o *pUVar2;
		UnityEngine_Transform_o *pUVar3;

		pUVar2 = UnityEngine_Camera.get_main();
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar1 = UnityEngine_Object.op_Inequality(pUVar2,null);
		if (bVar1) {
			pUVar2 = UnityEngine_Camera.get_main();
			if (pUVar2 != null) {
				if (pcRam0000000005e1ad48 == (code *)0x0) {
					pcRam0000000005e1ad48 = (code *)func_0x026009d0(&UNK_0118d537 /* constant table: int[] {1953066581, 1735279993, 778399337, 1886220099} */);
				}
				pUVar3 = (*pcRam0000000005e1ad48)(pUVar2);
				return pUVar3;
			}
			ThrowNullReferenceException();
		}
		return 0x0;
	}

	private static Vector3 Flat(Vector3 f)
	{
		UnityEngine_Vector3_StaticFields *pUVar1;
		float fVar2;
		float fVar3;
		float fVar4;
		float fVar5;
		float fVar6;
		float fVar7;
		float fVar8;
		float fVar9;
		UnityEngine_Vector3_o UVar10;

		fVar4 = f.z;
		fVar5 = f.y;
		fVar6 = f.x;
		pUVar1 = UnityEngine_Vector3_TypeInfo.static_fields;
		fVar9 = (pUVar1.upVector).x;
		fVar8 = (pUVar1.upVector).y;
		fVar7 = (pUVar1.upVector).z;
		fVar2 = fVar7 * fVar7 + fVar9 * fVar9 + fVar8 * fVar8;
		if (UnityEngine_Mathf.Epsilon <= fVar2) {
			fVar3 = fVar4 * fVar7 + fVar6 * fVar9 + fVar5 * fVar8;
			fVar6 = fVar6 - (fVar9 * fVar3) / fVar2;
			fVar5 = fVar5 - (fVar8 * fVar3) / fVar2;
			fVar4 = fVar4 - (fVar7 * fVar3) / fVar2;
		}
		fVar7 = fVar6 * fVar6 + fVar5 * fVar5 + fVar4 * fVar4;
		if (fVar7 <= 0.0001) {
			pUVar1 = UnityEngine_Vector3_TypeInfo.static_fields;
			fVar6 = (pUVar1.forwardVector).x;
			fVar5 = (pUVar1.forwardVector).y;
			fVar4 = (pUVar1.forwardVector).z;
		}
		else {
			if ((System_Math_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			fVar7 = SQRT(fVar7);
			if (fVar7 <= 1e-05) {
				pUVar1 = UnityEngine_Vector3_TypeInfo.static_fields;
				fVar6 = (pUVar1.zeroVector).x;
				fVar5 = (pUVar1.zeroVector).y;
				fVar4 = (pUVar1.zeroVector).z;
			}
			else {
				fVar6 = fVar6 / fVar7;
				fVar5 = fVar5 / fVar7;
				fVar4 = fVar4 / fVar7;
			}
		}
		UVar10.y = fVar5;
		UVar10.x = fVar6;
		UVar10.z = fVar4;
		return UVar10;
	}

	private void SnapDir()
	{
		bool bVar1;
		Wardraft_Combat_KillNotice_c *pWVar2;
		UnityEngine_Transform_o *__this_00;
		MethodInfo *extraout_x1;
		UnityEngine_Vector3_StaticFields *pUVar3;
		float fVar4;
		float fVar5;
		float fVar6;
		UnityEngine_Vector3_o UVar7;

		pWVar2 = Wardraft_Combat_KillNotice_TypeInfo;
		if ((Wardraft_Combat_KillNotice_TypeInfo._2).cctor_finished == 0) {
			pWVar2 =  func_0x02600b6c(Wardraft_Combat_KillNotice_TypeInfo,method);
		}
		__this_00 = Wardraft_Combat_KillNotice.Cam(pWVar2);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar1 = UnityEngine_Object.op_Inequality(__this_00,null);
		if (bVar1) {
			if (__this_00 == null) goto LAB_02c04614;
			UVar7 = UnityEngine_Transform.get_forward(__this_00);
			pWVar2 = Wardraft_Combat_KillNotice_TypeInfo;
			if ((Wardraft_Combat_KillNotice_TypeInfo._2).cctor_finished == 0) {
				pWVar2 = func_0x02600b6c();
			}
			UVar7 = Wardraft_Combat_KillNotice.Flat(UVar7,pWVar2);
			fVar6 = UVar7.z;
			fVar5 = UVar7.y;
			fVar4 = UVar7.x;
		}
		else {
			pUVar3 = UnityEngine_Vector3_TypeInfo.static_fields;
			fVar4 = (pUVar3.forwardVector).x;
			fVar5 = (pUVar3.forwardVector).y;
			fVar6 = (pUVar3.forwardVector).z;
		}
		if (this != null) {
			(this.followDir).x = fVar4;
			(this.followDir).y = fVar5;
			(this.followDir).z = fVar6;
			this.hasDir = true;
			return;
		}
		LAB_02c04614:
		ThrowNullReferenceException();
	}

	private void Follow()
	{
		bool bVar1;
		Wardraft_Combat_KillNotice_c *pWVar2;
		UnityEngine_Transform_o *__this_00;
		System_Math_c *method_00;
		Wardraft_Combat_DeathScreenSettings_o *pWVar3;
		MethodInfo *extraout_x1;
		UnityEngine_Vector3_StaticFields *pUVar4;
		float fVar5;
		float fVar6;
		double extraout_d0;
		float fVar7;
		float fVar8;
		float fVar9;
		float fVar10;
		float fVar11;
		float fVar12;
		UnityEngine_Vector3_o UVar13;

		pWVar2 = Wardraft_Combat_KillNotice_TypeInfo;
		if ((Wardraft_Combat_KillNotice_TypeInfo._2).cctor_finished == 0) {
			pWVar2 =  func_0x02600b6c(Wardraft_Combat_KillNotice_TypeInfo,method);
		}
		__this_00 = Wardraft_Combat_KillNotice.Cam(pWVar2);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar1 = UnityEngine_Object.op_Equality(__this_00,null);
		if (bVar1) {
			return;
		}
		if (__this_00 != null) {
			UVar13 = UnityEngine_Transform.get_forward(__this_00);
			pWVar2 = Wardraft_Combat_KillNotice_TypeInfo;
			if ((Wardraft_Combat_KillNotice_TypeInfo._2).cctor_finished == 0) {
				pWVar2 = func_0x02600b6c();
			}
			UVar13 = Wardraft_Combat_KillNotice.Flat(UVar13,pWVar2);
			fVar11 = UVar13.z;
			fVar6 = UVar13.y;
			fVar9 = UVar13.x;
			fVar8 = (this.followDir).x;
			fVar10 = (this.followDir).y;
			fVar12 = (this.followDir).z;
			method_00 = System_Math_TypeInfo;
			if ((System_Math_TypeInfo._2).cctor_finished == 0) {
				method_00 = func_0x02600b6c();
			}
			fVar5 = SQRT((fVar11 * fVar11 + fVar9 * fVar9 + fVar6 * fVar6) * (fVar12 * fVar12 + fVar8 * fVar8 + fVar10 * fVar10));
			fVar7 = 0.0;
			if (1e-15 <= fVar5) {
				fVar5 = (fVar11 * fVar12 + fVar8 * fVar9 + fVar6 * fVar10) / fVar5;
				if (fVar5 < -1.0) {
					fVar5 = -1.0;
				}
				if ((System_Math_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				method_00 = FUN_05699c10((double)fVar5);
				fVar7 = (float)extraout_d0 * 57.29578;
			}
			pWVar3 = Wardraft_Combat_DeathScreenSettings.Get(method_00);
			if (pWVar3 != null) {
				fVar9 = pWVar3.followDeadZone;
				if (fVar9 < fVar7) {
					pWVar2 = Wardraft_Combat_KillNotice_TypeInfo;
					if ((Wardraft_Combat_KillNotice_TypeInfo._2).cctor_finished == 0) {
						pWVar2 = func_0x02600b6c();
					}
					pWVar3 = Wardraft_Combat_DeathScreenSettings.Get(pWVar2);
					if (pWVar3 == null) goto LAB_02c04dc0;
					fVar11 = pWVar3.followRate;
					fVar6 = UnityEngine_Time.get_unscaledDeltaTime();
					fVar9 = (float)func_0x05699b80((fVar7 / fVar9) * fVar6 * -fVar11);
					UVar13 = UnityEngine_Vector3.Slerp(this.followDir,UVar13,1.0 - fVar9);
					fVar11 = UVar13.z;
					fVar6 = UVar13.y;
					fVar9 = UVar13.x;
					if ((System_Math_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					fVar8 = SQRT(fVar11 * fVar11 + fVar9 * fVar9 + fVar6 * fVar6);
					if (fVar8 <= 1e-05) {
						pUVar4 = UnityEngine_Vector3_TypeInfo.static_fields;
						fVar9 = (pUVar4.zeroVector).x;
						fVar6 = (pUVar4.zeroVector).y;
						fVar11 = (pUVar4.zeroVector).z;
					}
					else {
						fVar9 = fVar9 / fVar8;
						fVar6 = fVar6 / fVar8;
						fVar11 = fVar11 / fVar8;
					}
					(this.followDir).x = fVar9;
					(this.followDir).y = fVar6;
					(this.followDir).z = fVar11;
				}
				return;
			}
		}
		LAB_02c04dc0:
		ThrowNullReferenceException();
	}

	private void Place()
	{
		bool bVar1;
		Wardraft_Combat_KillNotice_c *pWVar2;
		UnityEngine_Transform_o *__this_00;
		Wardraft_Combat_DeathScreenSettings_o *pWVar3;
		MethodInfo *extraout_x1;
		UnityEngine_Vector3_StaticFields *pUVar4;
		UnityEngine_Transform_o *pUVar5;
		float fVar6;
		float fVar7;
		float fVar8;
		float fVar9;
		float fVar10;
		float fVar11;
		UnityEngine_Vector3_o UVar12;
		UnityEngine_Vector3_o UVar13;
		UnityEngine_Vector3_o UVar14;
		UnityEngine_Vector3_o forward;
		UnityEngine_Quaternion_o rotation;

		pWVar2 = Wardraft_Combat_KillNotice_TypeInfo;
		if ((Wardraft_Combat_KillNotice_TypeInfo._2).cctor_finished == 0) {
			pWVar2 =  func_0x02600b6c(Wardraft_Combat_KillNotice_TypeInfo,method);
		}
		__this_00 = Wardraft_Combat_KillNotice.Cam(pWVar2);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar1 = UnityEngine_Object.op_Equality(__this_00,null);
		if (!bVar1) {
			pUVar5 = this.card;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Equality(pUVar5,null);
			if (!bVar1) {
				pWVar2 = Wardraft_Combat_KillNotice_TypeInfo;
				if ((Wardraft_Combat_KillNotice_TypeInfo._2).cctor_finished == 0) {
					pWVar2 = func_0x02600b6c();
				}
				pWVar3 = Wardraft_Combat_DeathScreenSettings.Get(pWVar2);
				if (pWVar3 != null) {
					fVar6 = (this.followDir).x;
					fVar7 = (this.followDir).y;
					fVar8 = (this.followDir).z;
					pUVar4 = UnityEngine_Vector3_TypeInfo.static_fields;
					fVar9 = (pUVar4.upVector).x;
					fVar10 = (pUVar4.upVector).y;
					fVar11 = (pUVar4.upVector).z;
					UVar12.z = fVar9 * fVar7 - fVar10 * fVar6;
					UVar12.y = fVar11 * fVar6 - fVar9 * fVar8;
					UVar12.x = fVar10 * fVar8 - fVar11 * fVar7;
					rotation = UnityEngine_Quaternion.AngleAxis(pWVar3.killNoticeBelow,UVar12);
					UVar12 = UnityEngine_Quaternion.op_Multiply(rotation,this.followDir);
					if (__this_00 != null) {
						UVar13 = UnityEngine_Transform.get_position(__this_00);
						fVar6 = pWVar3.killNoticeDistance;
						pUVar5 = UnityEngine_Component.get_transform(this);
						UVar14 = UnityEngine_Transform.get_position(__this_00);
						forward.y = (UVar13.y + UVar12.y * fVar6) - UVar14.y;
						forward.x = (UVar13.x + UVar12.x * fVar6) - UVar14.x;
						forward.z = (UVar13.z + UVar12.z * fVar6) - UVar14.z;
						UnityEngine_Quaternion.LookRotation(forward,UnityEngine_Vector3.upVector);
						if (pUVar5 != null) {
							if (pcRam0000000005e1b380 == (code *)0x0) {
								pcRam0000000005e1b380 = (code *)func_0x026009d0(&UNK_011749d7 /* constant table: int[] {1953066581, 1735279993, 778399337, 1851880020} */,0);
							}
							(*pcRam0000000005e1b380)(pUVar5,&stack0xffffffffffffffd0,&stack0xffffffffffffffc0);
							return;
						}
					}
				}
				ThrowNullReferenceException();
			}
		}
		return;
	}

	private void Build()
	{
		Wardraft_Combat_KillNotice_c *method_00;
		Wardraft_Combat_DeathScreenSettings_o *__this_00;
		UnityEngine_GameObject_o *pUVar1;
		UnityEngine_Transform_o *pUVar2;
		UnityEngine_MeshRenderer_o *pUVar3;
		TMPro_TextMeshPro_o *pTVar4;
		Wardraft_Combat_CombatSettings_o *pWVar5;
		MethodInfo *extraout_x1;
		MethodInfo *method_01;
		MethodInfo *method_02;
		MethodInfo *method_03;
		MethodInfo *in_x5;
		UnityEngine_Transform_o **ppUVar6;
		UnityEngine_Transform_o *__this_01;
		UnityEngine_MeshRenderer_o **ppUVar7;
		TMPro_TextMeshPro_o **ppTVar8;
		UnityEngine_Material_o *pUVar9;
		TMPro_TextMeshPro_o **ppTVar10;
		float fVar11;
		UnityEngine_Color_o color;

		method_00 = Wardraft_Combat_KillNotice_TypeInfo;
		if ((Wardraft_Combat_KillNotice_TypeInfo._2).cctor_finished == 0) {
			method_00 =  func_0x02600b6c(Wardraft_Combat_KillNotice_TypeInfo,method);
		}
		__this_00 = Wardraft_Combat_DeathScreenSettings.Get(method_00);
		this._CardsBuilt_k__BackingField = this._CardsBuilt_k__BackingField + 1;
		pUVar1 = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
		UnityEngine_GameObject.ctor(pUVar1,"KillCard");
		if (pUVar1 != null) {
			pUVar2 = UnityEngine_GameObject.get_transform(pUVar1);
			ppUVar6 = &this.card;
			*ppUVar6 = pUVar2;
			func_0x026009b8(ppUVar6,pUVar2);
			__this_01 = *ppUVar6;
			pUVar2 = UnityEngine_Component.get_transform(this);
			if ((__this_01 != null) && (UnityEngine_Transform.SetParent(__this_01,pUVar2,false), __this_00 != null)) {
				pUVar2 = *ppUVar6;
				pUVar9 = __this_00.frostMaterial;
				if ((Wardraft_Combat_FrostUi_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pUVar3 = Wardraft_Combat_FrostUi.Part(pUVar2,"Glass",pUVar9,0xfd8,&this.glass,in_x5);
				ppUVar7 = &this.glassR;
				*ppUVar7 = pUVar3;
				func_0x026009b8(ppUVar7,pUVar3);
				if ((*ppUVar7 != null) && (pUVar2 = UnityEngine_Component.get_transform(*ppUVar7), pUVar2 != null)) {
					UnityEngine_Transform.set_localPosition(pUVar2,(UnityEngine_Vector3_o)(ZEXT412(0x3b03126f) << 0x40));
					pUVar3 = Wardraft_Combat_FrostUi.Part(this.card,"Border",__this_00.uiMaterial,0xfd9, &this.border,in_x5);
					this.borderR = pUVar3;
					func_0x026009b8();
					pUVar3 = Wardraft_Combat_FrostUi.Part(this.card,"Skull",__this_00.uiMaterial,0xfda, &this.skullMesh,in_x5);
					this.skullR = pUVar3;
					func_0x026009b8();
					color.b = 1.0;
					color.a = 1.0;
					color.r = 1.0;
					color.g = 1.0;
					Wardraft_Combat_FrostUi.Quad(this.skullMesh,__this_00.popupSkullSize,__this_00.popupSkullSize,color, method_01);
					pUVar9 = __this_00.uiMaterial;
					method_03 = &this.iconMesh;
					pUVar3 = Wardraft_Combat_FrostUi.Part(this.card,"WeaponIcon",pUVar9,0xfda, (UnityEngine_Mesh_o **)method_03,in_x5);
					this.iconR = pUVar3;
					func_0x026009b8();
					pTVar4 = Wardraft_Combat_KillNotice.Text(this,"Streak",__this_00.popupStreakSize, __this_00.streakColor,3.0,pUVar9);
					ppTVar8 = &this.streakText;
					*ppTVar8 = pTVar4;
					func_0x026009b8(ppTVar8,pTVar4);
					pTVar4 = Wardraft_Combat_KillNotice.Text(this,"Name",__this_00.popupNameSize, __this_00.titleColor,2.0,pUVar9);
					ppTVar10 = &this.nameText;
					*ppTVar10 = pTVar4;
					func_0x026009b8(ppTVar10,pTVar4);
					Wardraft_Combat_DeathScreenSettings.Style(__this_00,*ppTVar8,true,0,method_03);
					method_02 = 0x1;
					Wardraft_Combat_DeathScreenSettings.Style(__this_00,*ppTVar10,true,0,method_03);
					pTVar4 = Wardraft_Combat_KillNotice.Text(this,"Weapon",__this_00.popupGunSize,__this_00.subColor,2.0,method_02);
					this.gunText = pTVar4;
					func_0x026009b8();
					fVar11 = __this_00.popupGunSize;
					pWVar5 = Wardraft_Combat_CombatSettings.Get();
					if (pWVar5 != null) {
						pTVar4 = Wardraft_Combat_KillNotice.Text(this,"Siphon",fVar11 * 1.05,pWVar5.siphonTextColor,2.0,method_02);
						ppTVar8 = &this.siphonText;
						*ppTVar8 = pTVar4;
						func_0x026009b8(ppTVar8,pTVar4);
						Wardraft_Combat_DeathScreenSettings.Style(__this_00,*ppTVar8,true,0,method_03);
						if ((*ppTVar8 != null) && (pUVar1 = UnityEngine_Component.get_gameObject(*ppTVar8), pUVar1 != null)) {
							UnityEngine_GameObject.SetActive(pUVar1,false);
							if ((*ppUVar6 != null) && (pUVar1 = UnityEngine_Component.get_gameObject(*ppUVar6), pUVar1 != null)) {
								if (pcRam0000000005e1ae08 == (code *)0x0) {
									pcRam0000000005e1ae08 = (code *)func_0x026009d0(&UNK_01187218 /* constant table: int[] {1953066581, 1735279993, 778399337, 1701667143} */);
								}
								(*pcRam0000000005e1ae08)(pUVar1,0);
								return;
							}
						}
					}
				}
			}
		}
		ThrowNullReferenceException();
	}

	private TextMeshPro Text(string objectName, float size, Color color, float spacing)
	{
		bool bVar1;
		Wardraft_Combat_KillNotice_c *method_00;
		Wardraft_Combat_DeathScreenSettings_o *pWVar2;
		UnityEngine_GameObject_o *__this_00;
		UnityEngine_Transform_o *__this_01;
		TMPro_TextMeshPro_o *__this_02;
		UnityEngine_Renderer_o *__this_03;
		UnityEngine_Vector4_StaticFields *pUVar3;
		TMPro_TMP_FontAsset_o *x;
		UnityEngine_Object_o *x_00;
		undefined4 in_register_00005084;

		method_00 = Wardraft_Combat_KillNotice_TypeInfo;
		if ((Wardraft_Combat_KillNotice_TypeInfo._2).cctor_finished == 0) {
			method_00 = func_0x02600b6c();
		}
		pWVar2 = Wardraft_Combat_DeathScreenSettings.Get(method_00);
		__this_00 = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
		UnityEngine_GameObject.ctor(__this_00,objectName);
		if ((__this_00 != null) && (__this_01 = UnityEngine_GameObject.get_transform(__this_00), __this_01 != null)) {
			UnityEngine_Transform.SetParent(__this_01,this.card,false);
			__this_02 =  UnityEngine_GameObject.AddComponent<object>(__this_00,  Method_UnityEngine_GameObject_AddComponent<TextMeshPro>__);
			if (pWVar2 != null) {
				x = pWVar2.font;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar1 = UnityEngine_Object.op_Inequality(x,null);
				if (bVar1) {
					if (__this_02 == null) goto LAB_02c05440;
					TMPro_TMP_Text.set_font(__this_02,pWVar2.font);
				}
				x_00 = pWVar2.textMaterial;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar1 = UnityEngine_Object.op_Inequality(x_00,null);
				if (bVar1) {
					if (__this_02 == null) goto LAB_02c05440;
					(*(__this_02.klass.vtable)._68_set_fontSharedMaterial.methodPtr) (__this_02,pWVar2.textMaterial, (__this_02.klass.vtable)._68_set_fontSharedMaterial.method);
				}
				else if (__this_02 == null) goto LAB_02c05440;
				TMPro_TMP_Text.set_fontSize(__this_02,size);
				TMPro_TMP_Text.set_alignment(__this_02,0x202);
				TMPro_TMP_Text.set_enableWordWrapping(__this_02,false);
				TMPro_TMP_Text.set_overflowMode(__this_02,1);
				(*(__this_02.klass.vtable)._23_set_color.methodPtr) (color.r,color.g,color.b,CONCAT44(in_register_00005084,color.a),__this_02, (__this_02.klass.vtable)._23_set_color.method);
				TMPro_TMP_Text.set_characterSpacing(__this_02,spacing);
				pUVar3 = UnityEngine_Vector4_TypeInfo.static_fields;
				(*(__this_02.klass.vtable)._74_set_margin.methodPtr) ((pUVar3.zeroVector).x,(pUVar3.zeroVector).y,(pUVar3.zeroVector).z, (pUVar3.zeroVector).w,__this_02,(__this_02.klass.vtable)._74_set_margin.method);
				__this_03 =  UnityEngine_GameObject.GetComponent<object>(__this_00,  Method_UnityEngine_GameObject_GetComponent<MeshRenderer>__);
				if (__this_03 != null) {
					UnityEngine_Renderer.set_shadowCastingMode(__this_03,0);
					UnityEngine_Renderer.set_receiveShadows(__this_03,false);
					return __this_02;
				}
			}
		}
		LAB_02c05440:
		ThrowNullReferenceException();
	}

	public void .ctor()
	{
		Wardraft_Combat_KillStreak_o *__this_00;
		MethodInfo *extraout_x1;

		this.born = -999.0;
		this.pulseAt = -999.0;
		__this_00 =  func_0x02600c80(Wardraft_Combat_KillStreak_TypeInfo,method);
		Wardraft_Combat_KillStreak.ctor(__this_00);
		this.Streak = __this_00;
		func_0x026009b8(&this.Streak,__this_00);
		this.siphonLine = "";
		func_0x026009b8();
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return;
	}

	private static void .cctor()
	{
		int iVar1;
		Wardraft_Combat_KillNotice_StaticFields *pWVar2;

		iVar1 = UnityEngine_Shader.PropertyToID("_Color");
		Wardraft_Combat_KillNotice.ColorId = iVar1;
		iVar1 = UnityEngine_Shader.PropertyToID("_MainTex");
		pWVar2 = Wardraft_Combat_KillNotice_TypeInfo.static_fields;
		pWVar2.MainTexId = iVar1;
		pWVar2.DeferCard = true;
		return;
	}
}

