// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: Wardraft.Combat
[DefaultExecutionOrder(1200)]
public class HealthWatch : MonoBehaviour // TypeDefIndex: 1679
{
	// Fields
	[SerializeField]
	[Tooltip("Left controller (empty = found automatically: the left HandGrabber). Only used without a player model.")]
	private Transform leftController; // 0x20
	[Tooltip("No player model: watch position in the left controller's space (m).")]
	public Vector3 localPosition; // 0x28
	[Tooltip("No player model: watch rotation in the controller's space.")]
	public Vector3 localEuler; // 0x34
	[Tooltip("How far from the wrist joint toward the elbow the watch sits (m, at model scale 1): on the sleeve cuff.")]
	[Header("On the player model's wrist")]
	public float backFromWrist; // 0x40
	[Tooltip("How far out from the forearm bone the watch centre sits (m, at model scale 1). (fixes_1122) The case rests on the closed strap, which hugs the sleeve: the sleeve under the strap reaches 27.8-32.7 mm from the bone over 54 arm / wrist poses (ArtSource/Watch/arm_section.py), strap 0.9 mm off it + 2.4 mm thick, the case's underside 5 mm under its centre = 40.9 mm (build_watch.py prints it; was 48 mm = an 11 mm gap).")]
	public float aboveSleeve; // 0x44
	[Header("Face (mm)")]
	[Tooltip("Case size along the forearm x across the wrist (m).")]
	public Vector2 caseSize; // 0x48
	public float caseThickness; // 0x50
	[Tooltip("At or below this HP the bar is yellow / red.")]
	public int warnAt; // 0x54
	[Tooltip("At or below this HP the bar is yellow / red.")]
	public int badAt; // 0x58
	private Transform watch; // 0x60
	private RectTransform barFill; // 0x68
	private Image barFillImage; // 0x70
	private Image infinityImage; // 0x78
	private Image grenadeImage; // 0x80
	private TextMeshProUGUI hpText; // 0x88
	private TextMeshProUGUI ammoText; // 0x90
	private TextMeshProUGUI spareText; // 0x98
	private TextMeshProUGUI grenadeText; // 0xA0
	private TextMeshProUGUI hpLabel; // 0xA8
	private TextMeshProUGUI slashText; // 0xB0
	private TextMeshProUGUI gainText; // 0xB8
	private float gainUntil; // 0xC0
	private int gainShown; // 0xC4
	[CompilerGenerated]
	private int <GainsShown>k__BackingField; // 0xC8
	private int shownHp; // 0xCC
	private int shownMag; // 0xD0
	private int shownChamber; // 0xD4
	private int shownSpare; // 0xD8
	private int shownGrenades; // 0xDC
	private PlayerModelRig rig; // 0xE0
	private float nextRigSearch; // 0xE8
	[CompilerGenerated]
	private RectTransform <Display>k__BackingField; // 0xF0
	[CompilerGenerated]
	private GameObject <HealthPage>k__BackingField; // 0xF8
	[CompilerGenerated]
	private static HealthWatch <Instance>k__BackingField; // 0x0
	public static Func<bool> KeepWhileDead; // 0x8
	[CompilerGenerated]
	private bool <OnModelWrist>k__BackingField; // 0x100

	// Properties
	public int GainsShown { get; set; }
	public string GainShownText { get; }
	public Transform Watch { get; }
	public RectTransform Display { get; set; }
	public GameObject HealthPage { get; set; }
	public static HealthWatch Instance { get; set; }
	public Vector3 FaceCenter { get; }
	public bool OnModelWrist { get; set; }
	public bool Shown { get; }
	public string ShownText { get; }
	public string AmmoShown { get; }
	public bool InfinityShown { get; }
	public string SpareShown { get; }
	public string GrenadesShown { get; }
	public float BarFill { get; }
	public Color BarColor { get; }
	public TMP_FontAsset Font { get; }
	public int CanvasCount { get; }

	// Methods

	public void ShowGain(int amount)
	{
		bool bVar1;
		Wardraft_Combat_CombatSettings_o *pWVar2;
		MethodInfo *method_00;
		UnityEngine_Transform_o *x;
		TMPro_TextMeshProUGUI_o *pTVar3;
		float fVar4;

		x = this.watch;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Equality(x,null);
		if (bVar1) {
			Wardraft_Combat_HealthWatch.Build(this,method_00);
		}
		pTVar3 = this.gainText;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Equality(pTVar3,null);
		if ((-1 < amount) && (!bVar1)) {
			pTVar3 = this.gainText;
			this.gainShown = amount;
			if (pTVar3 != null) {
				if (amount < 1) {
					TMPro_TMP_Text.SetText(pTVar3,"MAX",true);
				}
				else {
					TMPro_TMP_Text.SetText(pTVar3,"+{0}",(float)amount);
				}
				if (this.gainText != null) {
					UnityEngine_Behaviour.set_enabled(this.gainText,true);
					fVar4 = UnityEngine_Time.get_time();
					pWVar2 = Wardraft_Combat_CombatSettings.Get();
					if (pWVar2 != null) {
						this.gainUntil = fVar4 + pWVar2.siphonTextTime;
						this._GainsShown_k__BackingField = this._GainsShown_k__BackingField + 1;
						return;
					}
				}
			}
			ThrowNullReferenceException();
		}
		return;
	}

	[CompilerGenerated]
	public int get_GainsShown()
	{
		return this._GainsShown_k__BackingField;
	}

	[CompilerGenerated]
	private void set_GainsShown(int value)
	{
		this._GainsShown_k__BackingField = value;
		return;
	}

	public string get_GainShownText()
	{
		bool bVar1;
		System_String_o *pSVar2;
		MethodInfo *extraout_x1;
		TMPro_TextMeshProUGUI_o *pTVar3;

		pTVar3 = this.gainText;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Inequality(pTVar3,null);
		if (!bVar1) {
			return "";
		}
		if (this.gainText != null) {
			bVar1 = UnityEngine_Behaviour.get_enabled(this.gainText);
			if (!bVar1) {
				return "";
			}
			pTVar3 = this.gainText;
			if (pTVar3 != null) {
				pSVar2 =  (*(pTVar3.klass.vtable)._65_get_text.methodPtr) (pTVar3,(pTVar3.klass.vtable)._65_get_text.method);
				return pSVar2;
			}
		}
		ThrowNullReferenceException();
	}

	private void UpdateGain()
	{
		bool bVar1;
		Wardraft_Combat_CombatSettings_o *pWVar2;
		MethodInfo *extraout_x1;
		TMPro_TextMeshProUGUI_o *pTVar3;
		float fVar4;
		float fVar5;

		pTVar3 = this.gainText;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Equality(pTVar3,null);
		if (!bVar1) {
			if (this.gainText != null) {
				bVar1 = UnityEngine_Behaviour.get_enabled(this.gainText);
				if (!bVar1) {
					return;
				}
				fVar5 = this.gainUntil;
				fVar4 = UnityEngine_Time.get_time();
				fVar5 = fVar5 - fVar4;
				if (fVar5 <= 0.0) {
					pTVar3 = this.gainText;
					if (pTVar3 != null) {
						if (pcRam0000000005e1ad28 == (code *)0x0) {
							pcRam0000000005e1ad28 = (code *)func_0x026009d0(&UNK_01171856 /* constant table: int[] {1953066581, 1735279993, 778399337, 1634231618} */);
						}
						(*pcRam0000000005e1ad28)(pTVar3,0);
						return;
					}
				}
				else {
					pWVar2 = Wardraft_Combat_CombatSettings.Get();
					if ((pWVar2 != null) && (pTVar3 = this.gainText, pTVar3 != null)) {
						fVar5 = fVar5 / 0.35;
						if (fVar5 < 0.0) {
							fVar5 = 0.0;
						}
						(*(pTVar3.klass.vtable)._23_set_color.methodPtr) ((pWVar2.siphonTextColor).r,(pWVar2.siphonTextColor).g, (pWVar2.siphonTextColor).b,fVar5 * (pWVar2.siphonTextColor).a,pTVar3, (pTVar3.klass.vtable)._23_set_color.method);
						return;
					}
				}
			}
			ThrowNullReferenceException();
		}
		return;
	}

	public Transform get_Watch()
	{
		return this.watch;
	}

	[CompilerGenerated]
	public RectTransform get_Display()
	{
		return this._Display_k__BackingField;
	}

	[CompilerGenerated]
	private void set_Display(RectTransform value)
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		UnityEngine_RectTransform_o **ppUVar4;

		ppUVar4 = &this._Display_k__BackingField;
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

	[CompilerGenerated]
	public GameObject get_HealthPage()
	{
		return this._HealthPage_k__BackingField;
	}

	[CompilerGenerated]
	private void set_HealthPage(GameObject value)
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		UnityEngine_GameObject_o **ppUVar4;

		ppUVar4 = &this._HealthPage_k__BackingField;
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

	[CompilerGenerated]
	public static HealthWatch get_Instance()
	{
		return Wardraft_Combat_HealthWatch._Instance_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_Instance(HealthWatch value)
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_Combat_HealthWatch_StaticFields *pWVar4;

		Wardraft_Combat_HealthWatch._Instance_k__BackingField = value;
		pWVar4 = Wardraft_Combat_HealthWatch_TypeInfo.static_fields;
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

	private void Awake()
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_Combat_HealthWatch_StaticFields *pWVar4;

		Wardraft_Combat_HealthWatch._Instance_k__BackingField = this;
		pWVar4 = Wardraft_Combat_HealthWatch_TypeInfo.static_fields;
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

	public Vector3 get_FaceCenter()
	{
		UnityEngine_Vector3_o UVar1;
		bool bVar2;
		MethodInfo *extraout_x1;
		UnityEngine_Transform_o *pUVar3;
		undefined8 uStack_40;
		float fStack_38;
		undefined4 uStack_30;
		float fStack_2c;
		undefined4 uStack_28;

		pUVar3 = this.watch;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar2 = UnityEngine_Object.op_Inequality(pUVar3,null);
		if (bVar2) {
			pUVar3 = this.watch;
			if (pUVar3 != null) {
				fStack_2c = this.caseThickness * 0.5;
				uStack_30 = 0;
				uStack_28 = 0;
				fStack_38 = 0.0;
				uStack_40 = 0;
				if (pcRam0000000005e1b3c0 == (code *)0x0) {
					pcRam0000000005e1b3c0 = (code *)func_0x026009d0(&UNK_011769b7 /* constant table: int[] {1953066581, 1735279993, 778399337, 1851880020} */,0);
				}
				(*pcRam0000000005e1b3c0)(pUVar3,&uStack_30,&uStack_40);
				UVar1.z = fStack_38;
				UVar1.x = (float)(undefined4)uStack_40;
				UVar1.y = (float)uStack_40._4_4_;
				return UVar1;
			}
			ThrowNullReferenceException();
		}
		return UnityEngine_Vector3.zeroVector;
	}

	public static TextMeshProUGUI MakeText(RectTransform parent, string name, Vector2 topLeft, Vector2 size, float fontSize, TextAlignmentOptions align)
	{
		Il2CppType *handle;
		bool bVar1;
		Wardraft_Combat_CombatSettings_o *pWVar2;
		System_Type_array *components;
		System_Type_o *pSVar3;
		long lVar4;
		UnityEngine_GameObject_o *this;
		UnityEngine_Transform_o *__this_00;
		UnityEngine_RectTransform_o *rt;
		TMPro_TextMeshProUGUI_o *__this_01;
		undefined8 uVar5;
		UnityEngine_RectTransform_c *extraout_x1;
		UnityEngine_RectTransform_c *method_00;
		UnityEngine_Vector4_StaticFields *pUVar6;
		TMPro_TMP_FontAsset_o *pTVar7;

		pWVar2 = Wardraft_Combat_CombatSettings.Get();
		components = func_0x02600adc(System_Type___TypeInfo,1);
		handle = UnityEngine_RectTransform_var;
		if ((System_Type_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(System_Type_TypeInfo);
		}
		pSVar3 = System_Type.GetTypeFromHandle((System_RuntimeTypeHandle_o)handle);
		if (components != null) {
			if ((pSVar3 != null) && (lVar4 = func_0x02600b70(pSVar3,(((components.obj).klass)._1).element_class), lVar4 == 0))
			{
				uVar5 = func_0x02600cac();
				FUN_02600b5c(uVar5,0);
			}
			components[0] = pSVar3;
			func_0x026009b8(components.m_Items,pSVar3);
			this = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
			UnityEngine_GameObject.ctor(this,name,components);
			if ((this != null) && (__this_00 = UnityEngine_GameObject.get_transform(this), __this_00 != null)) {
				UnityEngine_Transform.SetParent(__this_00,parent,false);
				rt =  UnityEngine_GameObject.get_transform(this);
				method_00 = extraout_x1;
				if (rt != null) {
					method_00 = UnityEngine_RectTransform_TypeInfo;
					if (rt.klass != UnityEngine_RectTransform_TypeInfo) {
						ThrowInvalidCastException();
					}
				}
				Wardraft_Combat_HealthWatch.Corner(rt,topLeft,size,method_00);
				__this_01 =  UnityEngine_GameObject.AddComponent<object>(this, Method_UnityEngine_GameObject_AddComponent<TextMeshProUGUI>__);
				if (pWVar2 != null) {
					pTVar7 = pWVar2.watchFont;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar1 = UnityEngine_Object.op_Inequality(pTVar7,null);
					if (bVar1) {
						if (__this_01 == null) goto LAB_02bfbeac;
						TMPro_TMP_Text.set_font(__this_01,pWVar2.watchFont);
					}
					else if (__this_01 == null) goto LAB_02bfbeac;
					TMPro_TMP_Text.set_fontSize(__this_01,fontSize);
					pTVar7 = pWVar2.watchFont;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar1 = UnityEngine_Object.op_Inequality(pTVar7,null);
					TMPro_TMP_Text.set_fontStyle(__this_01,~(uint)bVar1 & 1);
					TMPro_TMP_Text.set_alignment(__this_01,align);
					TMPro_TMP_Text.set_enableWordWrapping(__this_01,false);
					TMPro_TMP_Text.set_overflowMode(__this_01,0);
					(*(__this_01.klass.vtable)._23_set_color.methodPtr) ((pWVar2.watchText).r,(pWVar2.watchText).g,(pWVar2.watchText).b, (pWVar2.watchText).a,__this_01,(__this_01.klass.vtable)._23_set_color.method);
					(*(__this_01.klass.vtable)._25_set_raycastTarget.methodPtr) (__this_01,0,(__this_01.klass.vtable)._25_set_raycastTarget.method);
					pUVar6 = UnityEngine_Vector4_TypeInfo.static_fields;
					(*(__this_01.klass.vtable)._74_set_margin.methodPtr) ((pUVar6.zeroVector).x,(pUVar6.zeroVector).y,(pUVar6.zeroVector).z, (pUVar6.zeroVector).w,__this_01,(__this_01.klass.vtable)._74_set_margin.method);
					return __this_01;
				}
			}
		}
		LAB_02bfbeac:
		ThrowNullReferenceException();
	}

	[CompilerGenerated]
	public bool get_OnModelWrist()
	{
		return this._OnModelWrist_k__BackingField;
	}

	[CompilerGenerated]
	private void set_OnModelWrist(bool value)
	{
		this._OnModelWrist_k__BackingField = value;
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
		UnityEngine_Events_UnityAction.ctor(__this_00,this, (longlong)Method_Wardraft_Combat_HealthWatch_OnBeforeRender__);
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
		bool bVar1;
		System_Delegate_o *pSVar2;
		System_Action_o *pSVar3;
		UnityEngine_Events_UnityAction_o *__this_00;
		System_Action_o *pSVar4;
		MethodInfo *extraout_x1;
		System_Action_o *a;
		Wardraft_Player_PlayerModelRig_o **ppWVar5;
		Wardraft_Player_PlayerModelRig_o *pWVar6;

		__this_00 =  func_0x02600c80(UnityEngine_Events_UnityAction_TypeInfo,method);
		UnityEngine_Events_UnityAction.ctor(__this_00,this, (longlong)Method_Wardraft_Combat_HealthWatch_OnBeforeRender__);
		if ((UnityEngine_Application_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		UnityEngine_Application.remove_onBeforeRender(__this_00);
		ppWVar5 = &this.rig;
		pWVar6 = *ppWVar5;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Equality(pWVar6,null);
		if (!bVar1) {
			pWVar6 = *ppWVar5;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Inequality(pWVar6,null);
			if (bVar1) {
				pWVar6 = this.rig;
				pSVar4 = func_0x02600c80(System_Action_TypeInfo);
				System_Action.ctor(pSVar4,this,(longlong)Method_Wardraft_Combat_HealthWatch_Place__);
				if (pWVar6 == null) goto LAB_02bfc1bc;
				Wardraft_Player_PlayerModelRig.remove_Solved(pWVar6,pSVar4);
			}
			*ppWVar5 = 0x0;
			func_0x026009b8(ppWVar5,0);
			pWVar6 = *ppWVar5;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Inequality(pWVar6,null);
			if (bVar1) {
				pWVar6 = this.rig;
				pSVar4 = func_0x02600c80(System_Action_TypeInfo);
				System_Action.ctor(pSVar4,this,(longlong)Method_Wardraft_Combat_HealthWatch_Place__);
				if (pWVar6 != null) {
					a = pWVar6.Solved;
					while ((pSVar2 = System_Delegate.Combine(a,pSVar4), pSVar2 == 0x0 || (pSVar2.klass == System_Action_TypeInfo))) {
						pSVar3 = func_0x025c3720(&pWVar6.Solved,pSVar2,a);
						bVar1 = a == pSVar3;
						a = pSVar3;
						if (bVar1) {
							return;
						}
					}
					ThrowInvalidCastException(pSVar2);
				}
		LAB_02bfc1bc:
				ThrowNullReferenceException();
			}
		}
		return;
	}

	private void Hook(PlayerModelRig r)
	{
		bool bVar1;
		System_Delegate_o *pSVar2;
		System_Action_o *pSVar3;
		System_Action_o *pSVar4;
		System_Action_o *a;
		Wardraft_Player_PlayerModelRig_o **ppWVar5;
		Wardraft_Player_PlayerModelRig_o *pWVar6;

		ppWVar5 = &this.rig;
		pWVar6 = *ppWVar5;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Equality(pWVar6,r);
		if (!bVar1) {
			pWVar6 = *ppWVar5;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Inequality(pWVar6,null);
			if (bVar1) {
				pWVar6 = this.rig;
				pSVar4 = func_0x02600c80(System_Action_TypeInfo);
				System_Action.ctor(pSVar4,this,(longlong)Method_Wardraft_Combat_HealthWatch_Place__);
				if (pWVar6 == null) goto LAB_02bfc1bc;
				Wardraft_Player_PlayerModelRig.remove_Solved(pWVar6,pSVar4);
			}
			*ppWVar5 = r;
			func_0x026009b8(ppWVar5,r);
			pWVar6 = *ppWVar5;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Inequality(pWVar6,null);
			if (bVar1) {
				pWVar6 = this.rig;
				pSVar4 = func_0x02600c80(System_Action_TypeInfo);
				System_Action.ctor(pSVar4,this,(longlong)Method_Wardraft_Combat_HealthWatch_Place__);
				if (pWVar6 != null) {
					a = pWVar6.Solved;
					while ((pSVar2 = System_Delegate.Combine(a,pSVar4), pSVar2 == 0x0 || (pSVar2.klass == System_Action_TypeInfo))) {
						pSVar3 = func_0x025c3720(&pWVar6.Solved,pSVar2,a);
						bVar1 = a == pSVar3;
						a = pSVar3;
						if (bVar1) {
							return;
						}
					}
					ThrowInvalidCastException(pSVar2);
				}
		LAB_02bfc1bc:
				ThrowNullReferenceException();
			}
		}
		return;
	}

	private PlayerModelRig FindLocalRig()
	{
		uint uVar1;
		bool bVar2;
		System_Object_array *pSVar3;
		UnityEngine_Object_o *x;
		Wardraft_Player_PlayerModelRig_o *__this_00;
		uint uVar4;
		float fVar5;

		fVar5 = UnityEngine_Time.get_unscaledTime();
		if (this.nextRigSearch <= fVar5) {
			fVar5 = UnityEngine_Time.get_unscaledTime();
			this.nextRigSearch = fVar5 + 0.5;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar3 = UnityEngine_Object.FindObjectsOfType<object>( Method_UnityEngine_Object_FindObjectsOfType<PlayerModelRig>__);
			if (pSVar3 == null) {
		LAB_02bfc304:
				ThrowNullReferenceException();
			}
			uVar1 = (uint)pSVar3.Length;
			if (0 < (int)uVar1) {
				uVar4 = 0;
				do {
					__this_00 = pSVar3[(int)uVar4];
					if (__this_00 == null) goto LAB_02bfc304;
					x =  UnityEngine_Component.GetComponent<object>(__this_00,  Method_UnityEngine_Component_GetComponent<FirstPersonVisibility>__);
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(UnityEngine_Object_TypeInfo);
					}
					bVar2 = UnityEngine_Object.op_Inequality(x,null);
					if (bVar2) {
						if (x == null) goto LAB_02bfc304;
						if (*(char *)((long)&x[2].monitor + 4) != '\0') {
							return __this_00;
						}
					}
					uVar1 = (uint)pSVar3.Length;
					uVar4 = uVar4 + 1;
				} while ((int)uVar4 < (int)uVar1);
			}
		}
		return 0x0;
	}

	private void LateUpdate()
	{
		bool bVar1;
		byte bVar2;
		Wardraft_Combat_CombatSettings_o *pWVar3;
		UnityEngine_GameObject_o *pUVar4;
		int hp;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *method_00;
		MethodInfo *extraout_x1_02;
		MethodInfo *extraout_x1_03;
		MethodInfo *pMVar5;
		MethodInfo *pMVar6;
		System_Func_bool__o *pSVar7;
		TMPro_TextMeshProUGUI_o *pTVar8;
		Wardraft_Player_PlayerModelRig_o *pWVar9;
		UnityEngine_Transform_o **ppUVar10;
		Wardraft_Combat_CombatNetwork_o *pWVar11;
		UnityEngine_Transform_o *pUVar12;
		float fVar13;
		float fVar14;

		pWVar9 = this.rig;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		pMVar5 = 0x0;
		bVar1 = UnityEngine_Object.op_Equality(pWVar9,null);
		pMVar6 = extraout_x1_00;
		if (bVar1) {
		LAB_02bfc398:
			pWVar9 = Wardraft_Combat_HealthWatch.FindLocalRig(this,pMVar6);
			Wardraft_Combat_HealthWatch.Hook(this,pWVar9,pMVar5);
		}
		else {
			if (this.rig == null) goto LAB_02bfc5c0;
			bVar1 = UnityEngine_Behaviour.get_isActiveAndEnabled(this.rig);
			pMVar6 = extraout_x1_01;
			if (!bVar1) goto LAB_02bfc398;
		}
		pWVar9 = this.rig;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Equality(pWVar9,null);
		if (bVar1) {
			ppUVar10 = &this.leftController;
			pUVar12 = *ppUVar10;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Equality(pUVar12,null);
			if (bVar1) {
				pUVar12 = Wardraft_Combat_HealthWatch.FindLeft(0x1);
				*ppUVar10 = pUVar12;
				func_0x026009b8(ppUVar10,pUVar12);
			}
		}
		pWVar9 = this.rig;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Equality(pWVar9,null);
		if (bVar1) {
			pUVar12 = this.leftController;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Equality(pUVar12,null);
			if (bVar1) {
				return;
			}
		}
		pUVar12 = this.watch;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pMVar6 = 0x0;
		bVar1 = UnityEngine_Object.op_Equality(pUVar12,null);
		if (bVar1) {
			Wardraft_Combat_HealthWatch.Build(this,method_00);
		}
		if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar11 = Wardraft_Combat_CombatNetwork._Main_k__BackingField;
		if ((pWVar11 == null) || (pWVar11._LocalDead_k__BackingField == false)) {
			bVar2 = 0;
		}
		else {
			pSVar7 = Wardraft_Combat_HealthWatch.KeepWhileDead;
			if (pSVar7 == null) {
				bVar2 = 1;
			}
			else {
				bVar2 = (*(code *)pSVar7.invoke_impl)(pSVar7.method_code,pSVar7.method);
				bVar2 = bVar2 ^ 1;
			}
		}
		if ((this.watch != null) && (pUVar4 = UnityEngine_Component.get_gameObject(this.watch), pUVar4 != null)) {
			bVar1 = UnityEngine_GameObject.get_activeSelf(pUVar4);
			pMVar5 = extraout_x1_02;
			if (((bVar2 ^ bVar1) & 1) == 0) {
				if ((this.watch == null) || (pUVar4 = UnityEngine_Component.get_gameObject(this.watch), pUVar4 == null)) goto LAB_02bfc5c0;
				pMVar6 = 0x0;
				UnityEngine_GameObject.SetActive(pUVar4,(bool)(~bVar2 & 1));
				pMVar5 = extraout_x1_03;
			}
			if ((bVar2 & 1) != 0) {
				return;
			}
			Wardraft_Combat_HealthWatch.Place(this,pMVar5);
			if (pWVar11 == null) {
				hp = 100;
			}
			else {
				hp = pWVar11._LocalHealth_k__BackingField;
			}
			Wardraft_Combat_HealthWatch.Refresh(this,hp,pMVar6);
			pTVar8 = this.gainText;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Equality(pTVar8,null);
			if (!bVar1) {
				if (this.gainText != null) {
					bVar1 = UnityEngine_Behaviour.get_enabled(this.gainText);
					if (!bVar1) {
						return;
					}
					fVar14 = this.gainUntil;
					fVar13 = UnityEngine_Time.get_time();
					fVar14 = fVar14 - fVar13;
					if (fVar14 <= 0.0) {
						pTVar8 = this.gainText;
						if (pTVar8 != null) {
							if (pcRam0000000005e1ad28 == (code *)0x0) {
								pcRam0000000005e1ad28 = (code *)func_0x026009d0(&UNK_01171856 /* constant table: int[] {1953066581, 1735279993, 778399337, 1634231618} */);
							}
							(*pcRam0000000005e1ad28)(pTVar8,0);
							return;
						}
					}
					else {
						pWVar3 = Wardraft_Combat_CombatSettings.Get();
						if ((pWVar3 != null) && (pTVar8 = this.gainText, pTVar8 != null)) {
							fVar14 = fVar14 / 0.35;
							if (fVar14 < 0.0) {
								fVar14 = 0.0;
							}
							(*(pTVar8.klass.vtable)._23_set_color.methodPtr) ((pWVar3.siphonTextColor).r,(pWVar3.siphonTextColor).g, (pWVar3.siphonTextColor).b,fVar14 * (pWVar3.siphonTextColor).a,pTVar8, (pTVar8.klass.vtable)._23_set_color.method);
							return;
						}
					}
				}
				ThrowNullReferenceException();
			}
			return;
		}
		LAB_02bfc5c0:
		ThrowNullReferenceException();
	}

	public bool get_Shown()
	{
		bool bVar1;
		undefined1 uVar2;
		UnityEngine_GameObject_o *pUVar3;
		MethodInfo *extraout_x1;
		UnityEngine_Transform_o *x;

		x = this.watch;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Inequality(x,null);
		if (bVar1) {
			if ((this.watch != null) && (pUVar3 = UnityEngine_Component.get_gameObject(this.watch), pUVar3 != null)) {
				if (pcRam0000000005e1ae10 == (code *)0x0) {
					pcRam0000000005e1ae10 = (code *)func_0x026009d0(&UNK_011614ed /* constant table: int[] {1953066581, 1735279993, 778399337, 1701667143} */);
				}
				uVar2 = (*pcRam0000000005e1ae10)(pUVar3);
				return (bool)uVar2;
			}
			ThrowNullReferenceException();
		}
		return false;
	}

	private void Refresh(int hp)
	{
		UnityEngine_Color_o *pUVar1;
		UnityEngine_Color_o *pUVar2;
		UnityEngine_Color_o *pUVar3;
		bool bVar4;
		int iVar5;
		Wardraft_Combat_CombatSettings_o *pWVar6;
		UnityEngine_UI_Image_o *pUVar7;
		TMPro_TextMeshProUGUI_o *pTVar8;
		Wardraft_Weapons_GrenadeBelt_o *__this_00;
		UnityEngine_Color_o *pUVar9;
		undefined8 uVar10;
		ulong uVar11;
		undefined8 uVar12;
		ulong uVar13;
		undefined8 uVar14;
		undefined8 uVar15;
		float fVar16;
		float fVar17;
		float fVar18;
		float fVar19;
		UnityEngine_Vector2_o value;
		undefined8 uStack_58;

		uStack_58 = 0;
		pWVar6 = Wardraft_Combat_CombatSettings.Get();
		if (this.shownHp != hp) {
			this.shownHp = hp;
			if (this.hpText == null) goto LAB_02bfd3e0;
			fVar17 = (float)hp;
			method = 0x0;
			TMPro_TMP_Text.SetText(this.hpText,"{0}",fVar17);
			if (pWVar6 == null) goto LAB_02bfd3e0;
			iVar5 = pWVar6.maxHealth;
			if (iVar5 < 2) {
				iVar5 = 1;
			}
			if (this.barFill == null) goto LAB_02bfd3e0;
			fVar18 = fVar17 / (float)iVar5;
			if (fVar17 / (float)iVar5 < 0.0) {
				fVar18 = 0.0;
			}
			value.y = 1.0;
			value.x = fVar18;
			UnityEngine_RectTransform.set_anchorMax(this.barFill,value);
			if (this.badAt < hp) {
				iVar5 = this.warnAt;
				if (iVar5 < hp) {
					uVar15._0_4_ = (pWVar6.watchGood).b;
					uVar15._4_4_ = (pWVar6.watchGood).a;
					uVar14._0_4_ = (pWVar6.watchGood).r;
					uVar14._4_4_ = (pWVar6.watchGood).g;
					uVar12._0_4_ = (pWVar6.watchWarn).b;
					uVar12._4_4_ = (pWVar6.watchWarn).a;
					uVar10._0_4_ = (pWVar6.watchWarn).r;
					uVar10._4_4_ = (pWVar6.watchWarn).g;
					fVar16 = (float)iVar5;
					fVar18 = 0.0;
					if (fVar16 != (float)(iVar5 + 0x14)) {
						fVar17 = (fVar17 - fVar16) / ((float)(iVar5 + 0x14) - fVar16);
						fVar18 = 0.0;
						if (0.0 <= fVar17) {
							fVar18 = fVar17;
						}
					}
				}
				else {
					uVar15._0_4_ = (pWVar6.watchWarn).b;
					uVar15._4_4_ = (pWVar6.watchWarn).a;
					uVar14._0_4_ = (pWVar6.watchWarn).r;
					uVar14._4_4_ = (pWVar6.watchWarn).g;
					uVar12._0_4_ = (pWVar6.watchBad).b;
					uVar12._4_4_ = (pWVar6.watchBad).a;
					uVar10._0_4_ = (pWVar6.watchBad).r;
					uVar10._4_4_ = (pWVar6.watchBad).g;
					fVar16 = (float)this.badAt;
					fVar18 = 0.0;
					if (fVar16 != (float)iVar5) {
						fVar17 = (fVar17 - fVar16) / ((float)iVar5 - fVar16);
						fVar18 = 0.0;
						if (0.0 <= fVar17) {
							fVar18 = fVar17;
						}
					}
				}
				fVar17 = (float)((ulong)uVar10 >> 0x20);
				fVar16 = (float)((ulong)uVar12 >> 0x20);
				uVar11 = CONCAT44(fVar17 + ((float)((ulong)uVar14 >> 0x20) - fVar17) * fVar18, (float)uVar10 + ((float)uVar14 - (float)uVar10) * fVar18);
				uVar13 = CONCAT44(fVar16 + ((float)((ulong)uVar15 >> 0x20) - fVar16) * fVar18, (float)uVar12 + ((float)uVar15 - (float)uVar12) * fVar18);
			}
			else {
				uVar13._0_4_ = (pWVar6.watchBad).b;
				uVar13._4_4_ = (pWVar6.watchBad).a;
				uVar11._0_4_ = (pWVar6.watchBad).r;
				uVar11._4_4_ = (pWVar6.watchBad).g;
			}
			pUVar7 = this.barFillImage;
			if (pUVar7 == null) goto LAB_02bfd3e0;
			(*(pUVar7.klass.vtable)._23_set_color.methodPtr) (uVar11,uVar11 >> 0x20,uVar13 & 0xffffffff,uVar13 >> 0x20,pUVar7, (pUVar7.klass.vtable)._23_set_color.method);
			pTVar8 = this.hpText;
			if (this.badAt < hp) {
				pUVar9 = &pWVar6.watchText;
				pUVar1 = &pWVar6.watchText;
				pUVar2 = &pWVar6.watchText;
				pUVar3 = &pWVar6.watchText;
			}
			else {
				pUVar9 = &pWVar6.watchBad;
				pUVar1 = &pWVar6.watchBad;
				pUVar2 = &pWVar6.watchBad;
				pUVar3 = &pWVar6.watchBad;
			}
			if (pTVar8 == null) goto LAB_02bfd3e0;
			(*(pTVar8.klass.vtable)._23_set_color.methodPtr) (pUVar9.r,pUVar1.g,pUVar2.b,pUVar3.a,pTVar8, (pTVar8.klass.vtable)._23_set_color.method);
		}
		Wardraft_Combat_HealthWatch.CurrentAmmo((int *)((long)&uStack_58 + 4),(int *)&uStack_58,method);
		iVar5 = uStack_58._4_4_;
		if ((uStack_58._4_4_ != this.shownMag) || ((int)uStack_58 != this.shownChamber)) {
			pTVar8 = this.ammoText;
			this.shownMag = uStack_58._4_4_;
			this.shownChamber = (int)uStack_58;
			if (uStack_58 < 0) {
				if (pTVar8 == null) goto LAB_02bfd3e0;
				TMPro_TMP_Text.SetText(pTVar8,"--",true);
		LAB_02bfd180:
				pTVar8 = this.ammoText;
		LAB_02bfd184:
				if (pWVar6 == null) goto LAB_02bfd3e0;
				pUVar9 = &pWVar6.watchText;
				pUVar1 = &pWVar6.watchText;
				pUVar2 = &pWVar6.watchText;
				pUVar3 = &pWVar6.watchText;
			}
			else {
				if (pTVar8 == null) goto LAB_02bfd3e0;
				if (0 < (int)uStack_58) {
					TMPro_TMP_Text.SetText(pTVar8,"{0}+1",(float)uStack_58._4_4_);
					goto LAB_02bfd180;
				}
				TMPro_TMP_Text.SetText(pTVar8,"{0}",(float)uStack_58._4_4_);
				pTVar8 = this.ammoText;
				if (iVar5 != 0) goto LAB_02bfd184;
				if (pWVar6 == null) goto LAB_02bfd3e0;
				pUVar9 = &pWVar6.watchBad;
				pUVar1 = &pWVar6.watchBad;
				pUVar2 = &pWVar6.watchBad;
				pUVar3 = &pWVar6.watchBad;
			}
			if (pTVar8 == null) goto LAB_02bfd3e0;
			(*(pTVar8.klass.vtable)._23_set_color.methodPtr) (pUVar9.r,pUVar1.g,pUVar2.b,pUVar3.a,pTVar8, (pTVar8.klass.vtable)._23_set_color.method);
		}
		iVar5 = Wardraft_Holster_GameModeRules.get_SpareMags();
		if (iVar5 != this.shownSpare) {
			this.shownSpare = iVar5;
			if (this.infinityImage == null) goto LAB_02bfd3e0;
			UnityEngine_Behaviour.set_enabled(this.infinityImage,iVar5 == -1);
			if (this.spareText == null) goto LAB_02bfd3e0;
			UnityEngine_Behaviour.set_enabled(this.spareText,(iVar5 == -1) != -2 < iVar5);
			pTVar8 = this.slashText;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar4 = UnityEngine_Object.op_Inequality(pTVar8,null);
			if (bVar4) {
				if (this.slashText == null) goto LAB_02bfd3e0;
				UnityEngine_Behaviour.set_enabled(this.slashText,-2 < iVar5);
			}
			if (-1 < iVar5) {
				if (this.spareText == null) goto LAB_02bfd3e0;
				TMPro_TMP_Text.SetText(this.spareText,"{0}",(float)iVar5);
			}
		}
		if ((Wardraft_Weapons_GrenadeBelt_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		__this_00 = Wardraft_Weapons_GrenadeBelt.get_Main();
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar4 = UnityEngine_Object.op_Inequality(__this_00,null);
		if (bVar4) {
			if (__this_00 == null) goto LAB_02bfd3e0;
			iVar5 = Wardraft_Weapons_GrenadeBelt.get_Available(__this_00);
		}
		else {
			iVar5 = 0;
		}
		if (iVar5 == this.shownGrenades) {
			return;
		}
		this.shownGrenades = iVar5;
		if ((this.grenadeText != null) && (TMPro_TMP_Text.SetText(this.grenadeText,"{0}",(float)iVar5), pWVar6 != null)) {
			if (iVar5 < 1) {
				fVar17 = 0.35;
			}
			else {
				fVar17 = (pWVar6.watchText).a;
			}
			pTVar8 = this.grenadeText;
			if (pTVar8 != null) {
				fVar19 = (pWVar6.watchText).r;
				fVar16 = (pWVar6.watchText).g;
				fVar18 = (pWVar6.watchText).b;
				(*(pTVar8.klass.vtable)._23_set_color.methodPtr) (fVar19,fVar16,fVar18,fVar17,pTVar8,(pTVar8.klass.vtable)._23_set_color.method);
				pUVar7 = this.grenadeImage;
				if (pUVar7 != null) {
					(*(pUVar7.klass.vtable)._23_set_color.methodPtr) (fVar19,fVar16,fVar18,fVar17,pUVar7,(pUVar7.klass.vtable)._23_set_color.method);
					return;
				}
			}
		}
		LAB_02bfd3e0:
		ThrowNullReferenceException();
	}

	public static void CurrentAmmo(out int mag, out int chamber)
	{
		Wardraft_Interaction_HandGrabber_o *pWVar1;
		bool bVar2;
		int iVar3;
		System_Collections_Generic_List_HandGrabber__o *this;
		Wardraft_Weapons_Gun_o *x;
		uint uVar4;
		Wardraft_Interaction_HandGrabber_o *hand;
		Wardraft_Interaction_HandGrabber_o *hand_00;
		Wardraft_Weapons_Revolver_o *x_00;
		Wardraft_Weapons_MagazineWell_o *x_01;
		Wardraft_Weapons_Magazine_o *pWVar5;
		Wardraft_Weapons_TubeMagazine_o *x_02;
		System_Collections_Generic_List_Enumerator_T__o SStack_88;
		System_Collections_Generic_List_Enumerator_T__o SStack_70;

		SStack_70._list = 0x0;
		SStack_70._index = 0;
		SStack_70._version = 0;
		SStack_70._current = 0x0;
		*mag = -1;
		*chamber = -1;
		if ((Wardraft_Interaction_HandGrabber_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		this = Wardraft_Interaction_HandGrabber.All;
		if (this == null) {
		LAB_02bfd76c:
			ThrowNullReferenceException();
		}
		System_Collections_Generic_List<object>.GetEnumerator(&SStack_88,this,  Method_System_Collections_Generic_List<HandGrabber>_GetEnumerator__);
		SStack_70._index = SStack_88._index;
		SStack_70._version = SStack_88._version;
		SStack_70._list = SStack_88._list;
		SStack_70._current = SStack_88._current;
		pWVar1 = 0x0;
		hand_00 = 0x0;
		while (hand = pWVar1, bVar2 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_70,  Method_System_Collections_Generic_List_Enumerator<HandGrabber>_MoveNext__), bVar2) {
			pWVar1 = SStack_70._current;
			if (*(int *)((long)SStack_70._current + 0x20) != 5) {
				pWVar1 = hand;
				hand_00 = SStack_70._current;
			}
		}
		System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_70,  Method_System_Collections_Generic_List_Enumerator<HandGrabber>_Dispose__);
		if ((Wardraft_Holster_AmmoPouch_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		x = Wardraft_Holster_AmmoPouch.HeldGun(hand);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar2 = UnityEngine_Object.op_Equality(x,null);
		if (bVar2) {
			if ((Wardraft_Holster_AmmoPouch_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			x = Wardraft_Holster_AmmoPouch.HeldGun(hand_00);
		}
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = UnityEngine_Object.op_Equality(x,null);
		if (bVar2) {
			return;
		}
		if (x == null) goto LAB_02bfd76c;
		x_00 = x.revolver;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = UnityEngine_Object.op_Inequality(x_00,null);
		if (bVar2) {
			if (x.revolver == null) goto LAB_02bfd76c;
			iVar3 = Wardraft_Weapons_Revolver.get_LoadedCount(x.revolver);
			uVar4 = 0;
			*mag = iVar3;
			goto LAB_02bfd748;
		}
		x_01 = x.magazineWell;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = UnityEngine_Object.op_Inequality(x_01,null);
		if (bVar2) {
			if (x.magazineWell == null) goto LAB_02bfd76c;
			pWVar5 = x.magazineWell._Current_k__BackingField;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = UnityEngine_Object.op_Inequality(pWVar5,null);
			if (!bVar2) goto LAB_02bfd73c;
			if ((x.magazineWell == null) || (pWVar5 = x.magazineWell._Current_k__BackingField, pWVar5 == null)) goto LAB_02bfd76c;
			iVar3 = pWVar5._Rounds_k__BackingField;
		}
		else {
			x_02 = x.tube;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = UnityEngine_Object.op_Inequality(x_02,null);
			if (bVar2) {
				if (x.tube == null) goto LAB_02bfd76c;
				iVar3 = x.tube._Rounds_k__BackingField;
			}
			else {
		LAB_02bfd73c:
				iVar3 = 0;
			}
		}
		*mag = iVar3;
		uVar4 = (uint)x._HasRoundChambered_k__BackingField;
		LAB_02bfd748:
		*chamber = uVar4;
		return;
	}

	[BeforeRenderOrder(2100)]
	private void OnBeforeRender()
	{
		bool bVar1;
		Wardraft_Player_ArmIK_o *pWVar2;
		MethodInfo *extraout_x1;
		UnityEngine_Vector3_StaticFields *pUVar3;
		UnityEngine_Transform_o *pUVar4;
		Wardraft_Player_PlayerModelRig_o *x;
		UnityEngine_Transform_o **ppUVar5;
		float fVar6;
		float fVar7;
		float fVar8;
		float fVar9;
		float fVar10;
		float fVar11;
		float fVar12;
		float fVar13;
		float fVar14;
		UnityEngine_Vector3_o UVar15;
		UnityEngine_Vector3_o UVar16;
		UnityEngine_Vector3_o euler;
		UnityEngine_Vector3_o position;
		UnityEngine_Quaternion_o UVar17;
		UnityEngine_Vector3_o upwards;

		pUVar4 = this.watch;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Equality(pUVar4,null);
		if (!bVar1) {
			x = this.rig;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Inequality(x,null);
			if (bVar1) {
				if (this.rig == null) goto LAB_02bfcee0;
				pWVar2 = Wardraft_Player_PlayerModelRig.Arm(this.rig,true);
				if (pWVar2 != null) {
					pUVar4 = pWVar2.foreArm;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar1 = UnityEngine_Object.op_Inequality(pUVar4,null);
					if (bVar1) {
						pUVar4 = pWVar2.hand;
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar1 = UnityEngine_Object.op_Inequality(pUVar4,null);
						if (bVar1) {
							if ((this.rig != null) && (pUVar4 = UnityEngine_Component.get_transform(this.rig), pUVar4 != null)) {
								UVar15 = UnityEngine_Transform.get_lossyScale(pUVar4);
								fVar6 = UVar15.x;
								if (pWVar2.hand != null) {
									UVar15 = UnityEngine_Transform.get_position(pWVar2.hand);
									if (pWVar2.foreArm != null) {
										UVar16 = UnityEngine_Transform.get_position(pWVar2.foreArm);
										fVar9 = UVar15.x - UVar16.x;
										fVar10 = UVar15.y - UVar16.y;
										fVar12 = UVar15.z - UVar16.z;
										if (fVar12 * fVar12 + fVar9 * fVar9 + fVar10 * fVar10 < 1e-08) {
											if ((this.rig == null) || (pUVar4 = UnityEngine_Component.get_transform(this.rig), pUVar4 == null)) goto LAB_02bfcee0;
											UVar16 = UnityEngine_Transform.get_right(pUVar4);
											fVar12 = UVar16.z;
											fVar10 = UVar16.y;
											fVar9 = UVar16.x;
										}
										if ((System_Math_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
										}
										fVar7 = SQRT(fVar12 * fVar12 + fVar9 * fVar9 + fVar10 * fVar10);
										if (fVar7 <= 1e-05) {
											pUVar3 = UnityEngine_Vector3_TypeInfo.static_fields;
											fVar9 = (pUVar3.zeroVector).x;
											fVar10 = (pUVar3.zeroVector).y;
											fVar12 = (pUVar3.zeroVector).z;
										}
										else {
											fVar9 = fVar9 / fVar7;
											fVar10 = fVar10 / fVar7;
											fVar12 = fVar12 / fVar7;
										}
										if (this.rig != null) {
											UVar17 = Wardraft_Player_PlayerModelRig.HandAnatomyRotation(this.rig,true);
											UVar16 = UnityEngine_Quaternion.op_Multiply(UVar17,UnityEngine_Vector3. leftVector);
											fVar13 = UVar16.z;
											fVar11 = UVar16.y;
											fVar7 = UVar16.x;
											fVar14 = fVar12 * fVar12 + fVar9 * fVar9 + fVar10 * fVar10;
											if (UnityEngine_Mathf.Epsilon <= fVar14) {
												fVar8 = fVar12 * fVar13 + fVar9 * fVar7 + fVar10 * fVar11;
												fVar7 = fVar7 - (fVar9 * fVar8) / fVar14;
												fVar11 = fVar11 - (fVar10 * fVar8) / fVar14;
												fVar13 = fVar13 - (fVar12 * fVar8) / fVar14;
											}
											if (fVar7 * fVar7 + fVar11 * fVar11 + fVar13 * fVar13 < 1e-06) {
												if (cRam0000000005e09137 == '\0') {
													func_0x02600a0c(&UnityEngine_Vector3_TypeInfo);
													cRam0000000005e09137 = '\x01';
													bVar1 = cRam0000000005e09131 == '\0';
												}
												else {
													bVar1 = false;
												}
												pUVar3 = UnityEngine_Vector3_TypeInfo.static_fields;
												fVar7 = (pUVar3.upVector).x;
												fVar11 = (pUVar3.upVector).y;
												fVar13 = (pUVar3.upVector).z;
												if (bVar1) {
													func_0x02600a0c(&UnityEngine_Mathf_TypeInfo);
													cRam0000000005e09131 = '\x01';
												}
												if (UnityEngine_Mathf.Epsilon <= fVar14) {
													fVar8 = fVar12 * fVar13 + fVar9 * fVar7 + fVar10 * fVar11;
													fVar7 = fVar7 - (fVar9 * fVar8) / fVar14;
													fVar11 = fVar11 - (fVar10 * fVar8) / fVar14;
													fVar13 = fVar13 - (fVar12 * fVar8) / fVar14;
												}
											}
											if ((System_Math_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c();
											}
											fVar14 = SQRT(fVar13 * fVar13 + fVar7 * fVar7 + fVar11 * fVar11);
											if (fVar14 <= 1e-05) {
												pUVar3 = UnityEngine_Vector3_TypeInfo.static_fields;
												fVar7 = (pUVar3.zeroVector).x;
												fVar11 = (pUVar3.zeroVector).y;
												fVar13 = (pUVar3.zeroVector).z;
											}
											else {
												fVar7 = fVar7 / fVar14;
												fVar11 = fVar11 / fVar14;
												fVar13 = fVar13 / fVar14;
											}
											fVar14 = this.backFromWrist;
											fVar8 = this.aboveSleeve;
											UVar16.x = fVar10 * fVar13 - fVar12 * fVar11;
											UVar16.y = fVar12 * fVar7 - fVar9 * fVar13;
											UVar16.z = fVar9 * fVar11 - fVar10 * fVar7;
											upwards.y = fVar11;
											upwards.x = fVar7;
											upwards.z = fVar13;
											UVar17 = UnityEngine_Quaternion.LookRotation(UVar16,upwards);
											if (this.watch != null) {
												fVar14 = fVar6 * fVar14;
												fVar8 = fVar6 * fVar8;
												position.z = (UVar15.z - fVar12 * fVar14) + fVar13 * fVar8;
												position.y = (UVar15.y - fVar10 * fVar14) + fVar11 * fVar8;
												position.x = (UVar15.x - fVar9 * fVar14) + fVar7 * fVar8;
												UnityEngine_Transform.SetPositionAndRotation(this.watch,position,UVar17);
												pUVar4 = this.watch;
												if (pUVar4 != null) {
													pUVar3 = UnityEngine_Vector3_TypeInfo.static_fields;
													UVar15.z = fVar6 * (pUVar3.oneVector).z;
													UVar15.y = fVar6 * (pUVar3.oneVector).y;
													UVar15.x = fVar6 * (pUVar3.oneVector).x;
													UnityEngine_Transform.set_localScale(pUVar4,UVar15);
													this._OnModelWrist_k__BackingField = true;
													return;
												}
											}
										}
									}
								}
							}
							goto LAB_02bfcee0;
						}
					}
				}
			}
			ppUVar5 = &this.leftController;
			pUVar4 = *ppUVar5;
			this._OnModelWrist_k__BackingField = false;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Equality(pUVar4,null);
			if (bVar1) {
				pUVar4 = Wardraft_Combat_HealthWatch.FindLeft(0x1);
				*ppUVar5 = pUVar4;
				func_0x026009b8(ppUVar5,pUVar4);
			}
			pUVar4 = *ppUVar5;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Inequality(pUVar4,null);
			if (bVar1) {
				if (this.leftController != null) {
					pUVar4 = this.watch;
					UnityEngine_Transform.TransformPoint(this.leftController,(this.localPosition).x,(this.localPosition).y, (this.localPosition).z);
					if (this.leftController != null) {
						UnityEngine_Transform.get_rotation(this.leftController);
						euler.x = (this.localEuler).x * 0.017453292;
						euler.y = (this.localEuler).y * 0.017453292;
						euler.z = (this.localEuler).z * 0.017453292;
						UnityEngine_Quaternion.Internal_FromEulerRad(euler);
						if (pUVar4 != null) {
							if (pcRam0000000005e1b380 == (code *)0x0) {
								pcRam0000000005e1b380 = (code *)func_0x026009d0(&UNK_011749d7 /* constant table: int[] {1953066581, 1735279993, 778399337, 1851880020} */,0);
							}
							(*pcRam0000000005e1b380)(pUVar4,&stack0xffffffffffffffd0,&stack0xffffffffffffffc0);
							return;
						}
					}
				}
		LAB_02bfcee0:
				ThrowNullReferenceException();
			}
		}
		return;
	}

	public void Place()
	{
		bool bVar1;
		Wardraft_Player_ArmIK_o *pWVar2;
		MethodInfo *extraout_x1;
		UnityEngine_Vector3_StaticFields *pUVar3;
		UnityEngine_Transform_o *pUVar4;
		Wardraft_Player_PlayerModelRig_o *x;
		UnityEngine_Transform_o **ppUVar5;
		float fVar6;
		float fVar7;
		float fVar8;
		float fVar9;
		float fVar10;
		float fVar11;
		float fVar12;
		float fVar13;
		float fVar14;
		UnityEngine_Vector3_o UVar15;
		UnityEngine_Vector3_o UVar16;
		UnityEngine_Vector3_o euler;
		UnityEngine_Vector3_o position;
		UnityEngine_Quaternion_o UVar17;
		UnityEngine_Vector3_o upwards;

		pUVar4 = this.watch;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Equality(pUVar4,null);
		if (!bVar1) {
			x = this.rig;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Inequality(x,null);
			if (bVar1) {
				if (this.rig == null) goto LAB_02bfcee0;
				pWVar2 = Wardraft_Player_PlayerModelRig.Arm(this.rig,true);
				if (pWVar2 != null) {
					pUVar4 = pWVar2.foreArm;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar1 = UnityEngine_Object.op_Inequality(pUVar4,null);
					if (bVar1) {
						pUVar4 = pWVar2.hand;
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar1 = UnityEngine_Object.op_Inequality(pUVar4,null);
						if (bVar1) {
							if ((this.rig != null) && (pUVar4 = UnityEngine_Component.get_transform(this.rig), pUVar4 != null)) {
								UVar15 = UnityEngine_Transform.get_lossyScale(pUVar4);
								fVar6 = UVar15.x;
								if (pWVar2.hand != null) {
									UVar15 = UnityEngine_Transform.get_position(pWVar2.hand);
									if (pWVar2.foreArm != null) {
										UVar16 = UnityEngine_Transform.get_position(pWVar2.foreArm);
										fVar9 = UVar15.x - UVar16.x;
										fVar10 = UVar15.y - UVar16.y;
										fVar12 = UVar15.z - UVar16.z;
										if (fVar12 * fVar12 + fVar9 * fVar9 + fVar10 * fVar10 < 1e-08) {
											if ((this.rig == null) || (pUVar4 = UnityEngine_Component.get_transform(this.rig), pUVar4 == null)) goto LAB_02bfcee0;
											UVar16 = UnityEngine_Transform.get_right(pUVar4);
											fVar12 = UVar16.z;
											fVar10 = UVar16.y;
											fVar9 = UVar16.x;
										}
										if ((System_Math_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
										}
										fVar7 = SQRT(fVar12 * fVar12 + fVar9 * fVar9 + fVar10 * fVar10);
										if (fVar7 <= 1e-05) {
											pUVar3 = UnityEngine_Vector3_TypeInfo.static_fields;
											fVar9 = (pUVar3.zeroVector).x;
											fVar10 = (pUVar3.zeroVector).y;
											fVar12 = (pUVar3.zeroVector).z;
										}
										else {
											fVar9 = fVar9 / fVar7;
											fVar10 = fVar10 / fVar7;
											fVar12 = fVar12 / fVar7;
										}
										if (this.rig != null) {
											UVar17 = Wardraft_Player_PlayerModelRig.HandAnatomyRotation(this.rig,true);
											UVar16 = UnityEngine_Quaternion.op_Multiply(UVar17,UnityEngine_Vector3. leftVector);
											fVar13 = UVar16.z;
											fVar11 = UVar16.y;
											fVar7 = UVar16.x;
											fVar14 = fVar12 * fVar12 + fVar9 * fVar9 + fVar10 * fVar10;
											if (UnityEngine_Mathf.Epsilon <= fVar14) {
												fVar8 = fVar12 * fVar13 + fVar9 * fVar7 + fVar10 * fVar11;
												fVar7 = fVar7 - (fVar9 * fVar8) / fVar14;
												fVar11 = fVar11 - (fVar10 * fVar8) / fVar14;
												fVar13 = fVar13 - (fVar12 * fVar8) / fVar14;
											}
											if (fVar7 * fVar7 + fVar11 * fVar11 + fVar13 * fVar13 < 1e-06) {
												if (cRam0000000005e09137 == '\0') {
													func_0x02600a0c(&UnityEngine_Vector3_TypeInfo);
													cRam0000000005e09137 = '\x01';
													bVar1 = cRam0000000005e09131 == '\0';
												}
												else {
													bVar1 = false;
												}
												pUVar3 = UnityEngine_Vector3_TypeInfo.static_fields;
												fVar7 = (pUVar3.upVector).x;
												fVar11 = (pUVar3.upVector).y;
												fVar13 = (pUVar3.upVector).z;
												if (bVar1) {
													func_0x02600a0c(&UnityEngine_Mathf_TypeInfo);
													cRam0000000005e09131 = '\x01';
												}
												if (UnityEngine_Mathf.Epsilon <= fVar14) {
													fVar8 = fVar12 * fVar13 + fVar9 * fVar7 + fVar10 * fVar11;
													fVar7 = fVar7 - (fVar9 * fVar8) / fVar14;
													fVar11 = fVar11 - (fVar10 * fVar8) / fVar14;
													fVar13 = fVar13 - (fVar12 * fVar8) / fVar14;
												}
											}
											if ((System_Math_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c();
											}
											fVar14 = SQRT(fVar13 * fVar13 + fVar7 * fVar7 + fVar11 * fVar11);
											if (fVar14 <= 1e-05) {
												pUVar3 = UnityEngine_Vector3_TypeInfo.static_fields;
												fVar7 = (pUVar3.zeroVector).x;
												fVar11 = (pUVar3.zeroVector).y;
												fVar13 = (pUVar3.zeroVector).z;
											}
											else {
												fVar7 = fVar7 / fVar14;
												fVar11 = fVar11 / fVar14;
												fVar13 = fVar13 / fVar14;
											}
											fVar14 = this.backFromWrist;
											fVar8 = this.aboveSleeve;
											UVar16.x = fVar10 * fVar13 - fVar12 * fVar11;
											UVar16.y = fVar12 * fVar7 - fVar9 * fVar13;
											UVar16.z = fVar9 * fVar11 - fVar10 * fVar7;
											upwards.y = fVar11;
											upwards.x = fVar7;
											upwards.z = fVar13;
											UVar17 = UnityEngine_Quaternion.LookRotation(UVar16,upwards);
											if (this.watch != null) {
												fVar14 = fVar6 * fVar14;
												fVar8 = fVar6 * fVar8;
												position.z = (UVar15.z - fVar12 * fVar14) + fVar13 * fVar8;
												position.y = (UVar15.y - fVar10 * fVar14) + fVar11 * fVar8;
												position.x = (UVar15.x - fVar9 * fVar14) + fVar7 * fVar8;
												UnityEngine_Transform.SetPositionAndRotation(this.watch,position,UVar17);
												pUVar4 = this.watch;
												if (pUVar4 != null) {
													pUVar3 = UnityEngine_Vector3_TypeInfo.static_fields;
													UVar15.z = fVar6 * (pUVar3.oneVector).z;
													UVar15.y = fVar6 * (pUVar3.oneVector).y;
													UVar15.x = fVar6 * (pUVar3.oneVector).x;
													UnityEngine_Transform.set_localScale(pUVar4,UVar15);
													this._OnModelWrist_k__BackingField = true;
													return;
												}
											}
										}
									}
								}
							}
							goto LAB_02bfcee0;
						}
					}
				}
			}
			ppUVar5 = &this.leftController;
			pUVar4 = *ppUVar5;
			this._OnModelWrist_k__BackingField = false;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Equality(pUVar4,null);
			if (bVar1) {
				pUVar4 = Wardraft_Combat_HealthWatch.FindLeft(0x1);
				*ppUVar5 = pUVar4;
				func_0x026009b8(ppUVar5,pUVar4);
			}
			pUVar4 = *ppUVar5;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Inequality(pUVar4,null);
			if (bVar1) {
				if (this.leftController != null) {
					pUVar4 = this.watch;
					UnityEngine_Transform.TransformPoint(this.leftController,(this.localPosition).x,(this.localPosition).y, (this.localPosition).z);
					if (this.leftController != null) {
						UnityEngine_Transform.get_rotation(this.leftController);
						euler.x = (this.localEuler).x * 0.017453292;
						euler.y = (this.localEuler).y * 0.017453292;
						euler.z = (this.localEuler).z * 0.017453292;
						UnityEngine_Quaternion.Internal_FromEulerRad(euler);
						if (pUVar4 != null) {
							if (pcRam0000000005e1b380 == (code *)0x0) {
								pcRam0000000005e1b380 = (code *)func_0x026009d0(&UNK_011749d7 /* constant table: int[] {1953066581, 1735279993, 778399337, 1851880020} */,0);
							}
							(*pcRam0000000005e1b380)(pUVar4,&stack0xffffffffffffffd0,&stack0xffffffffffffffc0);
							return;
						}
					}
				}
		LAB_02bfcee0:
				ThrowNullReferenceException();
			}
		}
		return;
	}

	private static Transform FindLeft()
	{
		bool bVar1;
		System_Collections_Generic_List_HandGrabber__o *this;
		UnityEngine_Transform_o *pUVar2;
		System_Collections_Generic_List_Enumerator_T__o SStack_38;

		SStack_38._list = 0x0;
		SStack_38._index = 0;
		SStack_38._version = 0;
		SStack_38._current = 0x0;
		if ((Wardraft_Interaction_HandGrabber_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		this = Wardraft_Interaction_HandGrabber.All;
		System_Collections_Generic_List<object>.GetEnumerator(&SStack_38,this,  Method_System_Collections_Generic_List<HandGrabber>_GetEnumerator__);
		do {
			bVar1 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_38,  Method_System_Collections_Generic_List_Enumerator<HandGrabber>_MoveNext__);
			if (!bVar1) {
				pUVar2 = 0x0;
				goto LAB_02bfc6b0;
			}
		} while (*(int *)&(((long)SStack_38._current + 0x18)).monitor != 4);
		pUVar2 = UnityEngine_Component.get_transform(SStack_38._current);
		LAB_02bfc6b0:
		System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_38,  Method_System_Collections_Generic_List_Enumerator<HandGrabber>_Dispose__);
		return pUVar2;
	}

	private void Build()
	{
		int iVar1;
		undefined1 auVar2 [12];
		undefined1 auVar3 [12];
		Il2CppType *handle;
		UnityEngine_RectTransform_c *pUVar4;
		bool bVar5;
		Wardraft_Combat_CombatSettings_o *s;
		UnityEngine_GameObject_o *pUVar6;
		UnityEngine_Transform_o *pUVar7;
		UnityEngine_MeshFilter_o *pUVar8;
		UnityEngine_Renderer_o *pUVar9;
		UnityEngine_Object_o *obj;
		System_Type_array *pSVar10;
		System_Type_o *pSVar11;
		long lVar12;
		UnityEngine_Canvas_o *__this_00;
		UnityEngine_RectTransform_o *__this_01;
		TMPro_TextMeshProUGUI_o *pTVar13;
		UnityEngine_UI_Image_o *pUVar14;
		UnityEngine_UI_Image_o *__this_02;
		UnityEngine_RectTransform_o *pUVar15;
		System_String_o *pSVar16;
		undefined8 uVar17;
		MethodInfo *method_00;
		UnityEngine_Mesh_o *pUVar18;
		MethodInfo *method_01;
		MethodInfo *method_02;
		MethodInfo *method_03;
		MethodInfo *method_04;
		MethodInfo *method_05;
		MethodInfo *pMVar19;
		Wardraft_Combat_CombatSettings_o *method_06;
		MethodInfo *in_x4;
		int iVar20;
		UnityEngine_Vector3_StaticFields *pUVar21;
		UnityEngine_Transform_o **ppUVar22;
		TMPro_TextMeshProUGUI_o **ppTVar23;
		UnityEngine_Object_o *pUVar24;
		UnityEngine_RectTransform_o **ppUVar25;
		float fVar26;
		UnityEngine_Vector3_o value;
		UnityEngine_Vector3_o value_00;
		UnityEngine_Quaternion_o value_01;
		UnityEngine_Vector2_o value_02;
		UnityEngine_Vector2_o topLeft;
		UnityEngine_Vector2_o topLeft_00;
		UnityEngine_Vector2_o topLeft_01;
		UnityEngine_Vector2_o UVar27;
		UnityEngine_Color_o color;
		UnityEngine_Color_o color_00;
		int iStack_54;

		s = Wardraft_Combat_CombatSettings.Get();
		pUVar6 = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
		UnityEngine_GameObject.ctor(pUVar6,"[HealthWatch]");
		if (pUVar6 != null) {
			pUVar7 = UnityEngine_GameObject.get_transform(pUVar6);
			ppUVar22 = &this.watch;
			*ppUVar22 = pUVar7;
			func_0x026009b8(ppUVar22,pUVar7);
			pUVar6 = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
			UnityEngine_GameObject.ctor(pUVar6,"Case");
			if ((pUVar6 != null) && (pUVar7 = UnityEngine_GameObject.get_transform(pUVar6), pUVar7 != null)) {
				UnityEngine_Transform.SetParent(pUVar7,*ppUVar22,false);
				pUVar8 =  UnityEngine_GameObject.AddComponent<object>(pUVar6, Method_UnityEngine_GameObject_AddComponent<MeshFilter>__);
				if (s != null) {
					pUVar24 = s.watchCaseMesh;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar5 = UnityEngine_Object.op_Inequality(pUVar24,null);
					if (bVar5) {
						pUVar18 = s.watchCaseMesh;
					}
					else {
						pUVar18 = Wardraft_Combat_HealthWatch.RoundedBox((this.caseSize).x,this.caseThickness,(this.caseSize).y,0.006,3,method_00);
					}
					if (pUVar8 != null) {
						UnityEngine_MeshFilter.set_sharedMesh(pUVar8,pUVar18);
						pUVar9 =  UnityEngine_GameObject.AddComponent<object>(pUVar6, Method_UnityEngine_GameObject_AddComponent<MeshRenderer>__);
						if (pUVar9 != null) {
							UnityEngine_Renderer.set_sharedMaterial(pUVar9,s.watchMaterial);
							UnityEngine_Renderer.set_shadowCastingMode(pUVar9,0);
							pUVar6 = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
							UnityEngine_GameObject.ctor(pUVar6,"Face");
							if ((pUVar6 != null) && (pUVar7 = UnityEngine_GameObject.get_transform(pUVar6), pUVar7 != null)) {
								UnityEngine_Transform.SetParent(pUVar7,*ppUVar22,false);
								pUVar7 = UnityEngine_GameObject.get_transform(pUVar6);
								if (pUVar7 != null) {
									auVar2._4_8_ = 0;
									auVar2._0_4_ = this.caseThickness * 0.5 + 0.0002;
									UnityEngine_Transform.set_localPosition(pUVar7,(UnityEngine_Vector3_o)(auVar2 << 0x20));
									pUVar8 =  UnityEngine_GameObject.AddComponent<object>(pUVar6, Method_UnityEngine_GameObject_AddComponent<MeshFilter>__);
									pUVar18 = Wardraft_Combat_HealthWatch.RoundedBox((this.caseSize).x + -0.004,0.0004, (this.caseSize).y + -0.004,0.0045,3,method_01);
									if (pUVar8 != null) {
										UnityEngine_MeshFilter.set_sharedMesh(pUVar8,pUVar18);
										pUVar9 =  UnityEngine_GameObject.AddComponent<object>(pUVar6, Method_UnityEngine_GameObject_AddComponent<MeshRenderer>__);
										pUVar24 = s.watchFaceMaterial;
										if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c(UnityEngine_Object_TypeInfo);
										}
										bVar5 = UnityEngine_Object.op_Inequality(pUVar24,null);
										if (pUVar9 != null) {
											lVar12 = 0xf0;
											if (!bVar5) {
												lVar12 = 0xd8;
											}
											UnityEngine_Renderer.set_sharedMaterial(pUVar9,*(UnityEngine_Material_o **)((long)&s.klass + lVar12));
											UnityEngine_Renderer.set_shadowCastingMode(pUVar9,0);
											pUVar24 = s.watchStrapMesh;
											if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c();
											}
											bVar5 = UnityEngine_Object.op_Inequality(pUVar24,null);
											if (bVar5) {
												pUVar24 =  func_0x02600c80(UnityEngine_GameObject_TypeInfo);
												UnityEngine_GameObject.ctor(pUVar24,"Strap");
												if ((pUVar24 == null) || (pUVar7 = UnityEngine_GameObject.get_transform(pUVar24), pUVar7 == null)) goto LAB_02bfb714;
												UnityEngine_Transform.SetParent(pUVar7,*ppUVar22,false);
												pUVar8 =  UnityEngine_GameObject.AddComponent<object>(pUVar24,  Method_UnityEngine_GameObject_AddComponent<MeshFilter>__);
												if (pUVar8 == null) goto LAB_02bfb714;
												UnityEngine_MeshFilter.set_sharedMesh(pUVar8,s.watchStrapMesh);
												UnityEngine_GameObject.AddComponent<object>(pUVar24,  Method_UnityEngine_GameObject_AddComponent<MeshRenderer>__);
											}
											else {
												pUVar24 =  UnityEngine_GameObject.CreatePrimitive(3);
												if (pUVar24 == null) goto LAB_02bfb714;
												UnityEngine_Object.set_name(pUVar24,"Strap");
												obj =  UnityEngine_GameObject.GetComponent<object>(pUVar24,  Method_UnityEngine_GameObject_GetComponent<Collider>__);
												if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
													func_0x02600b6c(UnityEngine_Object_TypeInfo);
												}
												UnityEngine_Object.Destroy(obj);
												pUVar7 = UnityEngine_GameObject.get_transform(pUVar24);
												if (pUVar7 == null) goto LAB_02bfb714;
												UnityEngine_Transform.SetParent(pUVar7,*ppUVar22,false);
												pUVar7 = UnityEngine_GameObject.get_transform(pUVar24);
												if (pUVar7 == null) goto LAB_02bfb714;
												UnityEngine_Transform.set_localPosition(pUVar7,(UnityEngine_Vector3_o)(ZEXT412(0xbc54fdf4) << 0x20));
												pUVar7 = UnityEngine_GameObject.get_transform(pUVar24);
												if (pUVar7 == null) goto LAB_02bfb714;
												value.z = 0.064;
												value.x = 0.022;
												value.y = 0.026;
												UnityEngine_Transform.set_localScale(pUVar7,value);
											}
											pUVar9 =  UnityEngine_GameObject.GetComponent<object>(pUVar24,  Method_UnityEngine_GameObject_GetComponent<MeshRenderer>__);
											if (pUVar9 != null) {
												UnityEngine_Renderer.set_sharedMaterial(pUVar9,s.watchMaterial);
												UnityEngine_Renderer.set_shadowCastingMode(pUVar9,0);
												iStack_54 = 0;
												pSVar10 = func_0x02600adc(System_Type___TypeInfo,1);
												handle = UnityEngine_RectTransform_var;
												if ((System_Type_TypeInfo._2).cctor_finished == 0) {
													func_0x02600b6c(System_Type_TypeInfo);
												}
												pSVar11 = System_Type.GetTypeFromHandle((System_RuntimeTypeHandle_o)handle);
												if (pSVar10 != null) {
													if ((pSVar11 != null) && (lVar12 = func_0x02600b70(pSVar11,(((pSVar10.obj).klass)._1). element_class), lVar12 == 0)) {
		LAB_02bff188:
														uVar17 = func_0x02600cac();
														FUN_02600b5c(uVar17,0);
													}
													if ((int)pSVar10.Length == 0) {
		LAB_02bff17c:
														ThrowIndexOutOfRangeException();
													}
													pSVar10[0] = pSVar11;
													func_0x026009b8(pSVar10.m_Items,pSVar11);
													pUVar6 =  func_0x02600c80(UnityEngine_GameObject_TypeInfo);
													UnityEngine_GameObject.ctor(pUVar6,"Display",pSVar10);
													if ((pUVar6 != null) && (pUVar7 = UnityEngine_GameObject.get_transform(pUVar6), pUVar7 != null)) {
														UnityEngine_Transform.SetParent(pUVar7,this.watch,false);
														pUVar7 = UnityEngine_GameObject.get_transform(pUVar6);
														if (pUVar7 != null) {
															auVar3._4_8_ = 0;
															auVar3._0_4_ = this.caseThickness * 0.5 + 0.0007;
															UnityEngine_Transform.set_localPosition(pUVar7,(UnityEngine_Vector3_o)(auVar3 << 0x20));
															pUVar7 = UnityEngine_GameObject.get_transform(pUVar6);
															value_01 = UnityEngine_Quaternion.Internal_FromEulerRad((UnityEngine_Vector3_o)ZEXT412(0x3fc90fdb));
															if (pUVar7 != null) {
																UnityEngine_Transform.set_localRotation(pUVar7,value_01);
																pUVar7 = UnityEngine_GameObject.get_transform(pUVar6);
																if (pUVar7 != null) {
																	pUVar21 = UnityEngine_Vector3_TypeInfo.static_fields;
																	value_00.z = (pUVar21.oneVector).z * 0.001;
																	value_00.y = (pUVar21.oneVector).y * 0.001;
																	value_00.x = (pUVar21.oneVector).x * 0.001;
																	UnityEngine_Transform.set_localScale(pUVar7,value_00);
																	__this_00 =  UnityEngine_GameObject.AddComponent<object>(pUVar6,

																										Method_UnityEngine_GameObject_AddComponent<Canvas>__);
																	if (__this_00 != null) {
																		UnityEngine_Canvas.set_renderMode(__this_00,2);
																		__this_01 =  UnityEngine_GameObject.get_transform(pUVar6);
																		if (__this_01 != null) {
																			if (__this_01.klass != UnityEngine_RectTransform_TypeInfo) {
		LAB_02bff180:
																				ThrowInvalidCastException(__this_01);
																			}
																			value_02.x = ((this.caseSize).x + -0.005) * 1000.0;
																			value_02.y = ((this.caseSize).y + -0.005) * 1000.0;
																			UnityEngine_RectTransform.set_sizeDelta(__this_01,value_02);
																			this._Display_k__BackingField = __this_01;
																			func_0x026009b8(&this._Display_k__BackingField,__this_01);
																			pSVar10 =  func_0x02600adc(System_Type___TypeInfo,1);
																			pSVar11 = System_Type.GetTypeFromHandle((System_RuntimeTypeHandle_o) UnityEngine_RectTransform_var);
																			if (pSVar10 != null) {
																				if ((pSVar11 != null) && (lVar12 = func_0x02600b70(pSVar11,(((pSVar10.obj).klass). _1).element_class), lVar12 == 0)) goto LAB_02bff188;
																				if ((int)pSVar10.Length == 0) goto LAB_02bff17c;
																				pSVar10[0] = pSVar11;
																				func_0x026009b8(pSVar10.m_Items,pSVar11);
																				pUVar6 =  func_0x02600c80(UnityEngine_GameObject_TypeInfo);
																				UnityEngine_GameObject.ctor(pUVar6,"HealthPage",pSVar10);
																				if ((pUVar6 != null) && (pUVar7 = UnityEngine_GameObject.get_transform(pUVar6), pUVar7 != null)) {
																					UnityEngine_Transform.SetParent(pUVar7,__this_01,false);
																					__this_01 =  UnityEngine_GameObject.get_transform(pUVar6);
																					if ((__this_01 != null) && (__this_01.klass != UnityEngine_RectTransform_TypeInfo)) goto LAB_02bff180;
																					if (__this_01 != null) {
																						UnityEngine_RectTransform.set_anchorMin(__this_01, UnityEngine_Vector2. zeroVector);
																						UnityEngine_RectTransform.set_anchorMax(__this_01, UnityEngine_Vector2. oneVector);
																						UVar27 = UnityEngine_Vector2. zeroVector;
																						UnityEngine_RectTransform.set_offsetMax(__this_01, UnityEngine_Vector2. zeroVector);
																						UnityEngine_RectTransform.set_offsetMin(__this_01,UVar27);
																						this._HealthPage_k__BackingField = pUVar6;
																						func_0x026009b8(&this._HealthPage_k__BackingField, pUVar6);
																						pTVar13 = Wardraft_Combat_HealthWatch.Text(__this_01,"HP", (UnityEngine_Vector2_o) 0xbf80000040000000, (UnityEngine_Vector2_o) 0x4160000041b00000,13.5,0x101,s,in_x4);
																						this.hpText = pTVar13;
																						func_0x026009b8();
																						pTVar13 = Wardraft_Combat_HealthWatch.Text(__this_01,"HPLabel", (UnityEngine_Vector2_o) 0xc060000041b40000, (UnityEngine_Vector2_o) 0x40c0000041200000,4.2,0x101,s,in_x4);
																						ppTVar23 = &this.hpLabel;
																						*ppTVar23 = pTVar13;
																						func_0x026009b8(ppTVar23);
																						pTVar13 = *ppTVar23;
																						if (pTVar13 != null) {
																							pMVar19 = (pTVar13.klass.vtable)._66_set_text.method;
																							(*(pTVar13.klass.vtable)._66_set_text.methodPtr) (pTVar13,"HP");
																							if ((s != null) && (pTVar13 = *ppTVar23, pTVar13 != null)) {
																								(*(pTVar13.klass.vtable)._23_set_color.methodPtr) ((s.watchText).r,(s.watchText).g, (s.watchText).b,0x3f19999a,pTVar13, (pTVar13.klass.vtable)._23_set_color. method);
																								UVar27.y = 3.6;
																								UVar27.x = value_02.x + -4.0;
																								color.b = 0.12;
																								color.a = 1.0;
																								color.r = 0.12;
																								color.g = 0.14;
																								pUVar14 = Wardraft_Combat_HealthWatch.Box(__this_01,"BarTrack", (UnityEngine_Vector2_o) 0xc168000040000000,UVar27,color, pMVar19);
																								__this_02 = Wardraft_Combat_HealthWatch.Box(pUVar14,"BarFill", UnityEngine_Vector2_TypeInfo. static_fields.zeroVector, UnityEngine_Vector2_TypeInfo. static_fields.zeroVector, s.watchGood,pMVar19);
																								if (__this_02 != null) {
																									pUVar15 =  UnityEngine_Component.get_transform( __this_02);
																									pUVar4 = UnityEngine_RectTransform_TypeInfo;
																									if (pUVar15 == null) {
																										this.barFill = 0x0;
																									}
																									else if ((pUVar15.klass != UnityEngine_RectTransform_TypeInfo) || (this.barFill = pUVar15, pUVar15.klass != pUVar4)) {
																										ThrowInvalidCastException(pUVar15);
																									}
																									ppUVar25 = &this.barFill;
																									func_0x026009b8(ppUVar25,pUVar15);
																									pUVar15 = *ppUVar25;
																									if (pUVar15 != null) {
																										UnityEngine_RectTransform.set_anchorMin(pUVar15,UnityEngine_Vector2_TypeInfo. static_fields.zeroVector);
																										pUVar15 = *ppUVar25;
																										if (pUVar15 != null)
																										{
																											UnityEngine_RectTransform.set_anchorMax(pUVar15,UnityEngine_Vector2_TypeInfo .static_fields.oneVector);
																											pUVar15 = *ppUVar25;
																											if (pUVar15 != null) {
																												UVar27 = UnityEngine_Vector2_TypeInfo. static_fields.zeroVector;
																												UnityEngine_RectTransform.set_offsetMax(pUVar15, UnityEngine_Vector2. zeroVector);
																										UnityEngine_RectTransform.set_offsetMin(pUVar15,UVar27);
																										this.barFillImage = __this_02;
																										func_0x026009b8(&this.barFillImage,__this_02);
																										iVar1 = s.healthChunk;
																										if (iVar1 < 2) {
																											iVar1 = 1;
																										}
																										iVar20 = s.maxHealth;
																										iStack_54 = iVar1;
																										if (iVar1 < iVar20) {
																											do {
																												fVar26 = (float)iStack_54;
																												if (iVar20 < 2) {
																													iVar20 = 1;
																												}
																												pSVar16 = System_Int32.ToString((int)&iStack_54);
																												pMVar19 = 0x0;
																												pSVar16 = System_String.Concat("Chunk", pSVar16);
																												topLeft.x = ((value_02.x + -4.0) * fVar26) / (float)iVar20 + -0.3;
																												topLeft.y = 0.0;
																												color_00.b = 0.05;
																												color_00.a = 0.85;
																												color_00.r = 0.05;
																												color_00.g = 0.06;
																												Wardraft_Combat_HealthWatch.Box(pUVar14,pSVar16,topLeft, (UnityEngine_Vector2_o) 0x406666663f19999a,color_00,pMVar19);
																												iStack_54 = iStack_54 + iVar1;
																												iVar20 = s.maxHealth;
																											} while (iStack_54 < iVar20);
																										}
																										pTVar13 = Wardraft_Combat_HealthWatch.Text(__this_01, "Gain", (UnityEngine_Vector2_o) 0xbfe6666641d40000, (UnityEngine_Vector2_o) 0x40e0000041500000,5.2,0x101, s,in_x4);
																										ppTVar23 = &this.gainText;
																										*ppTVar23 = pTVar13;
																										func_0x026009b8(ppTVar23,pTVar13);
																										pTVar13 = *ppTVar23;
																										if (pTVar13 != null) {
																											(*(pTVar13.klass.vtable)._23_set_color. methodPtr)((s.siphonTextColor).r, (s.siphonTextColor).g, (s.siphonTextColor).b, (s.siphonTextColor).a,pTVar13, (pTVar13.klass.vtable). _23_set_color.method);
																											pTVar13 = *ppTVar23;
																											if (pTVar13 != null) {
																												(*(pTVar13.klass.vtable)._66_set_text. methodPtr)(pTVar13,"", (pTVar13.klass.vtable). _66_set_text.method);
																												if (*ppTVar23 != null) {
																													UnityEngine_Behaviour.set_enabled( *ppTVar23,false);
																													pTVar13 = Wardraft_Combat_HealthWatch.Text(__this_01, "Ammo", (UnityEngine_Vector2_o) 0xc1a000003fc00000, (UnityEngine_Vector2_o) 0x4110000041580000,8.5, 0x104,s,in_x4);
																													ppTVar23 = &this.ammoText;
																													*ppTVar23 = pTVar13;
																													func_0x026009b8(ppTVar23,pTVar13);
																													Wardraft_Combat_HealthWatch.Fit(*ppTVar23,8.5,4.5,method_02);
																													pTVar13 = Wardraft_Combat_HealthWatch.Text(__this_01, "Slash", (UnityEngine_Vector2_o) 0xc1a000004174cccd, (UnityEngine_Vector2_o) 0x4110000040266666,8.5, 0x102,s,in_x4);
																													this.slashText = pTVar13;
																													func_0x026009b8(&this.slashText,pTVar13);
																													if (pTVar13 != null) {
																														(*(pTVar13.klass.vtable)._66_set_text. methodPtr)(pTVar13,"/",(pTVar13.klass.vtable). _66_set_text.method);
																														(*(pTVar13.klass.vtable)._23_set_color. methodPtr)((s.watchText).r, (s.watchText).g, (s.watchText).b,0x3ee66666, pTVar13,(pTVar13.klass. vtable)._23_set_color .method);
																														method_06 = s;
																														pTVar13 = Wardraft_Combat_HealthWatch.Text(__this_01,"Spare", (UnityEngine_Vector2_o) 0xc1a000004191999a, (UnityEngine_Vector2_o) 0x411000004109999a,8.5,0x101,s,in_x4);
																										ppTVar23 = &this.spareText;
																										*ppTVar23 = pTVar13;
																										func_0x026009b8(ppTVar23,pTVar13);
																										Wardraft_Combat_HealthWatch.Fit(*ppTVar23,8.5,4.5,method_03);
																										pUVar14 = Wardraft_Combat_HealthWatch.Icon(__this_01, "Infinity", (UnityEngine_Vector2_o) 0xc1b0000041940000, (UnityEngine_Vector2_o) 0x40a6666641080000, s.watchInfinityIcon, s.watchText, method_06);
																										this.infinityImage = pUVar14;
																										func_0x026009b8();
																										topLeft_00.x = value_02.x + -12.0;
																										topLeft_00.y = -20.8;
																										pUVar14 = Wardraft_Combat_HealthWatch.Icon(__this_01, "GrenadeIcon", topLeft_00, (UnityEngine_Vector2_o) 0x40d3333340a00000, s.watchGrenadeIcon, s.watchText, method_06);
																										this.grenadeImage = pUVar14;
																										func_0x026009b8();
																										topLeft_01.x = value_02.x + -6.5;
																										topLeft_01.y = -20.0;
																										pTVar13 = Wardraft_Combat_HealthWatch.Text(__this_01, "Grenades", topLeft_01, (UnityEngine_Vector2_o) 0x4110000040a00000,8.5,0x101, s,in_x4);
																										ppTVar23 = &this.grenadeText;
																										*ppTVar23 = pTVar13;
																										func_0x026009b8(ppTVar23,pTVar13);
																										Wardraft_Combat_HealthWatch.Fit(*ppTVar23,8.5,4.5,method_04);
																										Wardraft_Combat_HealthWatch.Fit(this.hpText,13.5,7.0,method_05);
																										return;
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
																				}
																			}
																		}
																	}
																}
															}
														}
													}
												}
												ThrowNullReferenceException();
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
		LAB_02bfb714:
		ThrowNullReferenceException();
	}

	private void BuildCanvas(CombatSettings s)
	{
		int iVar1;
		undefined1 auVar2 [12];
		Il2CppType *handle;
		UnityEngine_RectTransform_c *pUVar3;
		System_Type_array *pSVar4;
		System_Type_o *pSVar5;
		long lVar6;
		UnityEngine_GameObject_o *pUVar7;
		UnityEngine_Transform_o *pUVar8;
		UnityEngine_Canvas_o *__this_00;
		UnityEngine_RectTransform_o *__this_01;
		TMPro_TextMeshProUGUI_o *pTVar9;
		UnityEngine_UI_Image_o *pUVar10;
		UnityEngine_UI_Image_o *__this_02;
		UnityEngine_RectTransform_o *pUVar11;
		System_String_o *pSVar12;
		undefined8 uVar13;
		MethodInfo *method_00;
		MethodInfo *method_01;
		MethodInfo *method_02;
		MethodInfo *method_03;
		MethodInfo *pMVar14;
		Wardraft_Combat_CombatSettings_o *method_04;
		MethodInfo *in_x4;
		int iVar15;
		UnityEngine_Vector3_StaticFields *pUVar16;
		TMPro_TextMeshProUGUI_o **ppTVar17;
		UnityEngine_RectTransform_o **ppUVar18;
		float fVar19;
		UnityEngine_Vector3_o value;
		UnityEngine_Vector2_o UVar20;
		UnityEngine_Vector2_o value_00;
		UnityEngine_Vector2_o topLeft;
		UnityEngine_Vector2_o topLeft_00;
		UnityEngine_Vector2_o topLeft_01;
		UnityEngine_Quaternion_o value_01;
		UnityEngine_Color_o color;
		UnityEngine_Color_o color_00;
		int iStack_54;

		iStack_54 = 0;
		pSVar4 = func_0x02600adc(System_Type___TypeInfo,1);
		handle = UnityEngine_RectTransform_var;
		if ((System_Type_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(System_Type_TypeInfo);
		}
		pSVar5 = System_Type.GetTypeFromHandle((System_RuntimeTypeHandle_o)handle);
		if (pSVar4 != null) {
			if ((pSVar5 != null) && (lVar6 = func_0x02600b70(pSVar5,(((pSVar4.obj).klass)._1).element_class), lVar6 == 0)) {
		LAB_02bff188:
				uVar13 = func_0x02600cac();
				FUN_02600b5c(uVar13,0);
			}
			if ((int)pSVar4.Length == 0) {
		LAB_02bff17c:
				ThrowIndexOutOfRangeException();
			}
			pSVar4[0] = pSVar5;
			func_0x026009b8(pSVar4.m_Items,pSVar5);
			pUVar7 = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
			UnityEngine_GameObject.ctor(pUVar7,"Display",pSVar4);
			if ((pUVar7 != null) && (pUVar8 = UnityEngine_GameObject.get_transform(pUVar7), pUVar8 != null)) {
				UnityEngine_Transform.SetParent(pUVar8,this.watch,false);
				pUVar8 = UnityEngine_GameObject.get_transform(pUVar7);
				if (pUVar8 != null) {
					auVar2._4_8_ = 0;
					auVar2._0_4_ = this.caseThickness * 0.5 + 0.0007;
					UnityEngine_Transform.set_localPosition(pUVar8,(UnityEngine_Vector3_o)(auVar2 << 0x20));
					pUVar8 = UnityEngine_GameObject.get_transform(pUVar7);
					value_01 = UnityEngine_Quaternion.Internal_FromEulerRad((UnityEngine_Vector3_o)ZEXT412(0x3fc90fdb));
					if (pUVar8 != null) {
						UnityEngine_Transform.set_localRotation(pUVar8,value_01);
						pUVar8 = UnityEngine_GameObject.get_transform(pUVar7);
						if (pUVar8 != null) {
							pUVar16 = UnityEngine_Vector3_TypeInfo.static_fields;
							value.z = (pUVar16.oneVector).z * 0.001;
							value.y = (pUVar16.oneVector).y * 0.001;
							value.x = (pUVar16.oneVector).x * 0.001;
							UnityEngine_Transform.set_localScale(pUVar8,value);
							__this_00 =  UnityEngine_GameObject.AddComponent<object>(pUVar7, Method_UnityEngine_GameObject_AddComponent<Canvas>__);
							if (__this_00 != null) {
								UnityEngine_Canvas.set_renderMode(__this_00,2);
								__this_01 =  UnityEngine_GameObject.get_transform(pUVar7);
								if (__this_01 != null) {
									if (__this_01.klass != UnityEngine_RectTransform_TypeInfo) {
		LAB_02bff180:
										ThrowInvalidCastException(__this_01);
									}
									value_00.x = ((this.caseSize).x + -0.005) * 1000.0;
									value_00.y = ((this.caseSize).y + -0.005) * 1000.0;
									UnityEngine_RectTransform.set_sizeDelta(__this_01,value_00);
									this._Display_k__BackingField = __this_01;
									func_0x026009b8(&this._Display_k__BackingField,__this_01);
									pSVar4 = func_0x02600adc(System_Type___TypeInfo,1);
									pSVar5 = System_Type.GetTypeFromHandle((System_RuntimeTypeHandle_o)UnityEngine_RectTransform_var);
									if (pSVar4 != null) {
										if ((pSVar5 != null) && (lVar6 = func_0x02600b70(pSVar5,(((pSVar4.obj).klass)._1).element_class), lVar6 == 0)) goto LAB_02bff188;
										if ((int)pSVar4.Length == 0) goto LAB_02bff17c;
										pSVar4[0] = pSVar5;
										func_0x026009b8(pSVar4.m_Items,pSVar5);
										pUVar7 =  func_0x02600c80(UnityEngine_GameObject_TypeInfo);
										UnityEngine_GameObject.ctor(pUVar7,"HealthPage",pSVar4);
										if ((pUVar7 != null) && (pUVar8 = UnityEngine_GameObject.get_transform(pUVar7), pUVar8 != null)) {
											UnityEngine_Transform.SetParent(pUVar8,__this_01,false);
											__this_01 =  UnityEngine_GameObject.get_transform(pUVar7);
											if ((__this_01 != null) && (__this_01.klass != UnityEngine_RectTransform_TypeInfo)) goto LAB_02bff180;
											if (__this_01 != null) {
												UnityEngine_RectTransform.set_anchorMin(__this_01,UnityEngine_Vector2.zeroVector);
												UnityEngine_RectTransform.set_anchorMax(__this_01,UnityEngine_Vector2.oneVector);
												UVar20 = UnityEngine_Vector2.zeroVector;
												UnityEngine_RectTransform.set_offsetMax(__this_01,UnityEngine_Vector2.zeroVector);
												UnityEngine_RectTransform.set_offsetMin(__this_01,UVar20);
												this._HealthPage_k__BackingField = pUVar7;
												func_0x026009b8(&this._HealthPage_k__BackingField,pUVar7);
												pTVar9 = Wardraft_Combat_HealthWatch.Text(__this_01,"HP", (UnityEngine_Vector2_o)0xbf80000040000000, (UnityEngine_Vector2_o)0x4160000041b00000,13.5,0x101,s, in_x4);
												this.hpText = pTVar9;
												func_0x026009b8();
												pTVar9 = Wardraft_Combat_HealthWatch.Text(__this_01,"HPLabel", (UnityEngine_Vector2_o)0xc060000041b40000, (UnityEngine_Vector2_o)0x40c0000041200000,4.2,0x101,s, in_x4);
												ppTVar17 = &this.hpLabel;
												*ppTVar17 = pTVar9;
												func_0x026009b8(ppTVar17);
												pTVar9 = *ppTVar17;
												if (pTVar9 != null) {
													pMVar14 = (pTVar9.klass.vtable)._66_set_text.method;
													(*(pTVar9.klass.vtable)._66_set_text.methodPtr) (pTVar9,"HP");
													if ((s != null) && (pTVar9 = *ppTVar17, pTVar9 != null)) {
														(*(pTVar9.klass.vtable)._23_set_color.methodPtr) ((s.watchText).r,(s.watchText).g,(s.watchText).b,0x3f19999a, pTVar9,(pTVar9.klass.vtable)._23_set_color.method);
														UVar20.y = 3.6;
														UVar20.x = value_00.x + -4.0;
														color.b = 0.12;
														color.a = 1.0;
														color.r = 0.12;
														color.g = 0.14;
														pUVar10 = Wardraft_Combat_HealthWatch.Box(__this_01,"BarTrack", (UnityEngine_Vector2_o)0xc168000040000000,UVar20, color,pMVar14);
														__this_02 = Wardraft_Combat_HealthWatch.Box(pUVar10,"BarFill", UnityEngine_Vector2. zeroVector, UnityEngine_Vector2. zeroVector,s.watchGood,pMVar14);
														if (__this_02 != null) {
															pUVar11 =  UnityEngine_Component.get_transform(__this_02);
															pUVar3 = UnityEngine_RectTransform_TypeInfo;
															if (pUVar11 == null) {
																this.barFill = 0x0;
															}
															else if ((pUVar11.klass != UnityEngine_RectTransform_TypeInfo) || (this.barFill = pUVar11, pUVar11.klass != pUVar3)) {
																ThrowInvalidCastException(pUVar11);
															}
															ppUVar18 = &this.barFill;
															func_0x026009b8(ppUVar18,pUVar11);
															pUVar11 = *ppUVar18;
															if (pUVar11 != null) {
																UnityEngine_RectTransform.set_anchorMin(pUVar11,UnityEngine_Vector2. zeroVector);
																pUVar11 = *ppUVar18;
																if (pUVar11 != null) {
																	UnityEngine_RectTransform.set_anchorMax(pUVar11,UnityEngine_Vector2. oneVector);
																	pUVar11 = *ppUVar18;
																	if (pUVar11 != null) {
																		UVar20 = UnityEngine_Vector2.zeroVector;
																		UnityEngine_RectTransform.set_offsetMax(pUVar11,UnityEngine_Vector2. zeroVector);
																		UnityEngine_RectTransform.set_offsetMin(pUVar11,UVar20);
																		this.barFillImage = __this_02;
																		func_0x026009b8(&this.barFillImage,__this_02);
																		iVar1 = s.healthChunk;
																		if (iVar1 < 2) {
																			iVar1 = 1;
																		}
																		iVar15 = s.maxHealth;
																		iStack_54 = iVar1;
																		if (iVar1 < iVar15) {
																			do {
																				fVar19 = (float)iStack_54;
																				if (iVar15 < 2) {
																					iVar15 = 1;
																				}
																				pSVar12 = System_Int32.ToString((int)&iStack_54);
																				pMVar14 = 0x0;
																				pSVar12 = System_String.Concat("Chunk",pSVar12);
																				topLeft.x = ((value_00.x + -4.0) * fVar19) / (float)iVar15 + -0.3;
																				topLeft.y = 0.0;
																				color_00.b = 0.05;
																				color_00.a = 0.85;
																				color_00.r = 0.05;
																				color_00.g = 0.06;
																				Wardraft_Combat_HealthWatch.Box(pUVar10,pSVar12,topLeft, (UnityEngine_Vector2_o)0x406666663f19999a,color_00, pMVar14);
																				iStack_54 = iStack_54 + iVar1;
																				iVar15 = s.maxHealth;
																			} while (iStack_54 < iVar15);
																		}
																		pTVar9 = Wardraft_Combat_HealthWatch.Text(__this_01,"Gain", (UnityEngine_Vector2_o)0xbfe6666641d40000, (UnityEngine_Vector2_o)0x40e0000041500000,5.2, 0x101,s,in_x4);
																		ppTVar17 = &this.gainText;
																		*ppTVar17 = pTVar9;
																		func_0x026009b8(ppTVar17,pTVar9);
																		pTVar9 = *ppTVar17;
																		if (pTVar9 != null) {
																			(*(pTVar9.klass.vtable)._23_set_color.methodPtr) ((s.siphonTextColor).r,(s.siphonTextColor).g, (s.siphonTextColor).b,(s.siphonTextColor).a,pTVar9, (pTVar9.klass.vtable)._23_set_color.method);
																			pTVar9 = *ppTVar17;
																			if (pTVar9 != null) {
																				(*(pTVar9.klass.vtable)._66_set_text.methodPtr) (pTVar9,"", (pTVar9.klass.vtable)._66_set_text.method);
																				if (*ppTVar17 != null) {
																					UnityEngine_Behaviour.set_enabled(*ppTVar17,false);
																					pTVar9 = Wardraft_Combat_HealthWatch.Text(__this_01,"Ammo", (UnityEngine_Vector2_o) 0xc1a000003fc00000, (UnityEngine_Vector2_o) 0x4110000041580000,8.5,0x104,s,in_x4);
																					ppTVar17 = &this.ammoText;
																					*ppTVar17 = pTVar9;
																					func_0x026009b8(ppTVar17,pTVar9);
																					Wardraft_Combat_HealthWatch.Fit(*ppTVar17,8.5,4.5,method_00);
																					pTVar9 = Wardraft_Combat_HealthWatch.Text(__this_01,"Slash", (UnityEngine_Vector2_o) 0xc1a000004174cccd, (UnityEngine_Vector2_o) 0x4110000040266666,8.5,0x102,s,in_x4);
																					this.slashText = pTVar9;
																					func_0x026009b8(&this.slashText,pTVar9);
																					if (pTVar9 != null) {
																						(*(pTVar9.klass.vtable)._66_set_text.methodPtr) (pTVar9,"/", (pTVar9.klass.vtable)._66_set_text.method);
																						(*(pTVar9.klass.vtable)._23_set_color.methodPtr) ((s.watchText).r,(s.watchText).g, (s.watchText).b,0x3ee66666,pTVar9, (pTVar9.klass.vtable)._23_set_color.method);
																						method_04 = s;
																						pTVar9 = Wardraft_Combat_HealthWatch.Text(__this_01,"Spare", (UnityEngine_Vector2_o) 0xc1a000004191999a, (UnityEngine_Vector2_o) 0x411000004109999a,8.5,0x101,s,in_x4);
																						ppTVar17 = &this.spareText;
																						*ppTVar17 = pTVar9;
																						func_0x026009b8(ppTVar17,pTVar9);
																						Wardraft_Combat_HealthWatch.Fit(*ppTVar17,8.5,4.5,method_01);
																						pUVar10 = Wardraft_Combat_HealthWatch.Icon(__this_01,"Infinity", (UnityEngine_Vector2_o) 0xc1b0000041940000, (UnityEngine_Vector2_o) 0x40a6666641080000, s.watchInfinityIcon,s.watchText, method_04);
																						this.infinityImage = pUVar10;
																						func_0x026009b8();
																						topLeft_00.x = value_00.x + -12.0;
																						topLeft_00.y = -20.8;
																						pUVar10 = Wardraft_Combat_HealthWatch.Icon(__this_01,"GrenadeIcon", topLeft_00, (UnityEngine_Vector2_o) 0x40d3333340a00000, s.watchGrenadeIcon,s.watchText, method_04);
																						this.grenadeImage = pUVar10;
																						func_0x026009b8();
																						topLeft_01.x = value_00.x + -6.5;
																						topLeft_01.y = -20.0;
																						pTVar9 = Wardraft_Combat_HealthWatch.Text(__this_01,"Grenades", topLeft_01, (UnityEngine_Vector2_o) 0x4110000040a00000,8.5,0x101,s,in_x4);
																						ppTVar17 = &this.grenadeText;
																						*ppTVar17 = pTVar9;
																						func_0x026009b8(ppTVar17,pTVar9);
																						Wardraft_Combat_HealthWatch.Fit(*ppTVar17,8.5,4.5,method_02);
																						Wardraft_Combat_HealthWatch.Fit(this.hpText,13.5,7.0,method_03);
																						return;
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
										}
									}
								}
							}
						}
					}
				}
			}
		}
		ThrowNullReferenceException();
	}

	private static void Fit(TextMeshProUGUI t, float max, float min)
	{
		TMPro_TMP_Text.set_enableAutoSizing(t,true);
		TMPro_TMP_Text.set_fontSizeMax(t,max);
		TMPro_TMP_Text.set_fontSizeMin(t,min);
		if (t.m_lineHeight == 4.2039e-45) {
			return;
		}
		t.m_lineHeight = 4.2039e-45;
		*(undefined1 *)&t.m_marginLeft = 1;
		(*(t.klass.vtable)._28_SetVerticesDirty.methodPtr) (t,(t.klass.vtable)._28_SetVerticesDirty.method,0);
		(*(t.klass.vtable)._27_SetLayoutDirty.methodPtr)(t,(t.klass.vtable)._27_SetLayoutDirty.method);
		return;
	}

	private static TextMeshProUGUI Text(RectTransform parent, string name, Vector2 topLeft, Vector2 size, float fontSize, TextAlignmentOptions align, CombatSettings s)
	{
		Il2CppType *handle;
		bool bVar1;
		System_Type_array *components;
		System_Type_o *pSVar2;
		long lVar3;
		UnityEngine_GameObject_o *this;
		UnityEngine_Transform_o *__this_00;
		UnityEngine_RectTransform_o *rt;
		TMPro_TextMeshProUGUI_o *__this_01;
		undefined8 uVar4;
		UnityEngine_RectTransform_c *extraout_x1;
		UnityEngine_RectTransform_c *method_00;
		UnityEngine_Vector4_StaticFields *pUVar5;
		TMPro_TMP_FontAsset_o *pTVar6;

		components = func_0x02600adc(System_Type___TypeInfo,1);
		handle = UnityEngine_RectTransform_var;
		if ((System_Type_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(System_Type_TypeInfo);
		}
		pSVar2 = System_Type.GetTypeFromHandle((System_RuntimeTypeHandle_o)handle);
		if (components != null) {
			if ((pSVar2 != null) && (lVar3 = func_0x02600b70(pSVar2,(((components.obj).klass)._1).element_class), lVar3 == 0))
			{
				uVar4 = func_0x02600cac();
				FUN_02600b5c(uVar4,0);
			}
			components[0] = pSVar2;
			func_0x026009b8(components.m_Items,pSVar2);
			this = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
			UnityEngine_GameObject.ctor(this,name,components);
			if ((this != null) && (__this_00 = UnityEngine_GameObject.get_transform(this), __this_00 != null)) {
				UnityEngine_Transform.SetParent(__this_00,parent,false);
				rt =  UnityEngine_GameObject.get_transform(this);
				method_00 = extraout_x1;
				if (rt != null) {
					method_00 = UnityEngine_RectTransform_TypeInfo;
					if (rt.klass != UnityEngine_RectTransform_TypeInfo) {
						ThrowInvalidCastException();
					}
				}
				Wardraft_Combat_HealthWatch.Corner(rt,topLeft,size,method_00);
				__this_01 =  UnityEngine_GameObject.AddComponent<object>(this, Method_UnityEngine_GameObject_AddComponent<TextMeshProUGUI>__);
				if (s != null) {
					pTVar6 = s.watchFont;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar1 = UnityEngine_Object.op_Inequality(pTVar6,null);
					if (bVar1) {
						if (__this_01 == null) goto LAB_02bfbeac;
						TMPro_TMP_Text.set_font(__this_01,s.watchFont);
					}
					else if (__this_01 == null) goto LAB_02bfbeac;
					TMPro_TMP_Text.set_fontSize(__this_01,fontSize);
					pTVar6 = s.watchFont;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar1 = UnityEngine_Object.op_Inequality(pTVar6,null);
					TMPro_TMP_Text.set_fontStyle(__this_01,~(uint)bVar1 & 1);
					TMPro_TMP_Text.set_alignment(__this_01,align);
					TMPro_TMP_Text.set_enableWordWrapping(__this_01,false);
					TMPro_TMP_Text.set_overflowMode(__this_01,0);
					(*(__this_01.klass.vtable)._23_set_color.methodPtr) ((s.watchText).r,(s.watchText).g,(s.watchText).b,(s.watchText).a,__this_01, (__this_01.klass.vtable)._23_set_color.method);
					(*(__this_01.klass.vtable)._25_set_raycastTarget.methodPtr) (__this_01,0,(__this_01.klass.vtable)._25_set_raycastTarget.method);
					pUVar5 = UnityEngine_Vector4_TypeInfo.static_fields;
					(*(__this_01.klass.vtable)._74_set_margin.methodPtr) ((pUVar5.zeroVector).x,(pUVar5.zeroVector).y,(pUVar5.zeroVector).z, (pUVar5.zeroVector).w,__this_01,(__this_01.klass.vtable)._74_set_margin.method);
					return __this_01;
				}
			}
		}
		LAB_02bfbeac:
		ThrowNullReferenceException();
	}

	private static Image Box(RectTransform parent, string name, Vector2 topLeft, Vector2 size, Color color)
	{
		Il2CppType *handle;
		System_Type_array *components;
		System_Type_o *pSVar1;
		long lVar2;
		UnityEngine_GameObject_o *this;
		UnityEngine_Transform_o *__this_00;
		UnityEngine_RectTransform_o *rt;
		UnityEngine_UI_Image_o *pUVar3;
		undefined8 uVar4;
		UnityEngine_RectTransform_c *extraout_x1;
		UnityEngine_RectTransform_c *method_00;
		undefined4 in_register_00005084;
		undefined4 in_register_000050a4;
		undefined4 in_register_000050c4;
		undefined4 in_register_000050e4;

		components = func_0x02600adc(System_Type___TypeInfo,1);
		handle = UnityEngine_RectTransform_var;
		if ((System_Type_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(System_Type_TypeInfo);
		}
		pSVar1 = System_Type.GetTypeFromHandle((System_RuntimeTypeHandle_o)handle);
		if (components != null) {
			if ((pSVar1 != null) && (lVar2 = func_0x02600b70(pSVar1,(((components.obj).klass)._1).element_class), lVar2 == 0))
			{
				uVar4 = func_0x02600cac();
				FUN_02600b5c(uVar4,0);
			}
			components[0] = pSVar1;
			func_0x026009b8(components.m_Items,pSVar1);
			this = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
			UnityEngine_GameObject.ctor(this,name,components);
			if ((this != null) && (__this_00 = UnityEngine_GameObject.get_transform(this), __this_00 != null)) {
				UnityEngine_Transform.SetParent(__this_00,parent,false);
				rt =  UnityEngine_GameObject.get_transform(this);
				method_00 = extraout_x1;
				if (rt != null) {
					method_00 = UnityEngine_RectTransform_TypeInfo;
					if (rt.klass != UnityEngine_RectTransform_TypeInfo) {
						ThrowInvalidCastException();
					}
				}
				Wardraft_Combat_HealthWatch.Corner(rt,topLeft,size,method_00);
				pUVar3 =  UnityEngine_GameObject.AddComponent<object>(this, Method_UnityEngine_GameObject_AddComponent<Image>__);
				if (pUVar3 != null) {
					(*(pUVar3.klass).vtable[0x17].methodPtr) (CONCAT44(in_register_00005084,color.r),CONCAT44(in_register_000050a4,color.g), CONCAT44(in_register_000050c4,color.b),CONCAT44(in_register_000050e4,color.a), pUVar3,(pUVar3.klass).vtable[0x17].method);
					(*(pUVar3.klass).vtable[0x19].methodPtr) (pUVar3,0,(pUVar3.klass).vtable[0x19].method);
					return pUVar3;
				}
			}
		}
		ThrowNullReferenceException();
	}

	private static Image Box(Image parent, string name, Vector2 topLeft, Vector2 size, Color color)
	{
		Il2CppType *handle;
		System_Type_array *components;
		System_Type_o *pSVar1;
		long lVar2;
		UnityEngine_GameObject_o *this;
		UnityEngine_Transform_o *__this_00;
		UnityEngine_RectTransform_o *rt;
		UnityEngine_UI_Image_o *pUVar3;
		undefined8 uVar4;
		UnityEngine_Transform_o *parent_00;
		UnityEngine_RectTransform_c *extraout_x1;
		UnityEngine_RectTransform_c *method_00;

		parent_00 = UnityEngine_Component.get_transform(parent);
		if (parent_00 != null) {
			if (parent_00.klass != UnityEngine_RectTransform_TypeInfo) {
				ThrowInvalidCastException();
			}
		}
		components = func_0x02600adc(System_Type___TypeInfo,1);
		handle = UnityEngine_RectTransform_var;
		if ((System_Type_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(System_Type_TypeInfo);
		}
		pSVar1 = System_Type.GetTypeFromHandle((System_RuntimeTypeHandle_o)handle);
		if (components != null) {
			if ((pSVar1 != null) && (lVar2 = func_0x02600b70(pSVar1,(((components.obj).klass)._1).element_class), lVar2 == 0))
			{
				uVar4 = func_0x02600cac();
				FUN_02600b5c(uVar4,0);
			}
			components[0] = pSVar1;
			func_0x026009b8(components.m_Items,pSVar1);
			this = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
			UnityEngine_GameObject.ctor(this,name,components);
			if ((this != null) && (__this_00 = UnityEngine_GameObject.get_transform(this), __this_00 != null)) {
				UnityEngine_Transform.SetParent(__this_00,parent_00,false);
				rt =  UnityEngine_GameObject.get_transform(this);
				method_00 = extraout_x1;
				if (rt != null) {
					method_00 = UnityEngine_RectTransform_TypeInfo;
					if (rt.klass != UnityEngine_RectTransform_TypeInfo) {
						ThrowInvalidCastException();
					}
				}
				Wardraft_Combat_HealthWatch.Corner(rt,topLeft,size,method_00);
				pUVar3 =  UnityEngine_GameObject.AddComponent<object>(this, Method_UnityEngine_GameObject_AddComponent<Image>__);
				if (pUVar3 != null) {
					(*(pUVar3.klass).vtable[0x17].methodPtr) (color.r,color.g,color.b,color.a,pUVar3, (pUVar3.klass).vtable[0x17].method);
					(*(pUVar3.klass).vtable[0x19].methodPtr) (pUVar3,0,(pUVar3.klass).vtable[0x19].method);
					return pUVar3;
				}
			}
		}
		ThrowNullReferenceException();
	}

	private static Image Icon(RectTransform parent, string name, Vector2 topLeft, Vector2 size, Sprite sprite, Color color)
	{
		UnityEngine_UI_Image_o *this;

		this = Wardraft_Combat_HealthWatch.Box(parent,name,topLeft,size,color,sprite);
		if (this != null) {
			UnityEngine_UI_Image.set_sprite(this,sprite);
			UnityEngine_UI_Image.set_preserveAspect(this,true);
			return this;
		}
		ThrowNullReferenceException();
	}

	private static void Corner(RectTransform rt, Vector2 topLeft, Vector2 size)
	{
		if (rt != null) {
			UnityEngine_RectTransform.set_anchorMax(rt,(UnityEngine_Vector2_o)0x3f80000000000000);
			UnityEngine_RectTransform.set_anchorMin(rt,(UnityEngine_Vector2_o)0x3f80000000000000);
			UnityEngine_RectTransform.set_pivot(rt,(UnityEngine_Vector2_o)0x3f80000000000000);
			UnityEngine_RectTransform.set_anchoredPosition(rt,topLeft);
			if (pcRam0000000005e1b288 == (code *)0x0) {
				pcRam0000000005e1b288 = (code *)func_0x026009d0(&UNK_011615e2 /* constant table: int[] {1953066581, 1735279993, 778399337, 1952671058} */,0);
			}
			(*pcRam0000000005e1b288)(rt,&stack0xffffffffffffffe8);
			return;
		}
		ThrowNullReferenceException();
	}

	private static Mesh RoundedBox(float sx, float sy, float sz, float r, int n)
	{
		int iVar1;
		long lVar2;
		uint uVar3;
		uint uVar4;
		undefined1 auVar5 [12];
		undefined1 auVar6 [12];
		bool bVar7;
		System_Collections_Generic_List_Vector2__o *this;
		long lVar8;
		System_Collections_Generic_List_Vector3__o *__this_00;
		System_Collections_Generic_List_int__o *__this_01;
		UnityEngine_Object_o *__this_02;
		MethodInfo *extraout_x1;
		UnityEngine_Vector2_array *pUVar9;
		UnityEngine_Vector3_array *pUVar10;
		System_Int32_array *pSVar11;
		MethodInfo *pMVar12;
		int iVar13;
		int iVar14;
		ulong uVar15;
		float fVar16;
		float fVar17;
		float fVar18;
		float fVar19;
		float fVar20;
		float fVar21;
		UnityEngine_Vector3_o item;
		UnityEngine_Vector3_o item_00;
		UnityEngine_Vector3_o item_01;
		UnityEngine_Vector3_o item_02;
		UnityEngine_Vector3_o item_03;
		UnityEngine_Vector3_o item_04;
		UnityEngine_Vector2_o UVar22;
		UnityEngine_Vector2_o UVar23;
		System_Collections_Generic_List_Enumerator_T__o SStack_d8;
		undefined1 auStack_c0 [16];
		undefined8 uStack_b0;
		float fStack_98;
		float fStack_94;

		auStack_c0._0_8_ = 0x0;
		auStack_c0._8_4_ = 0;
		auStack_c0._12_4_ = 0;
		uStack_b0 = 0x0;
		this =  func_0x02600c80(System_Collections_Generic_List<Vector2>_TypeInfo,method);
		System_Collections_Generic_List<Vector2>.ctor(this,Method_System_Collections_Generic_List<Vector2>__ctor__);
		lVar8 = func_0x02600adc(UnityEngine_Vector2___TypeInfo,4);
		if (lVar8 == 0) goto LAB_02bfe484;
		uVar3 = *(uint *)(lVar8 + 0x18);
		if (uVar3 != 0) {
			fVar16 = sx * 0.5 - r;
			fVar17 = sz * 0.5 - r;
			*(float *)(lVar8 + 0x20) = fVar16;
			*(float *)(lVar8 + 0x24) = fVar17;
			if (uVar3 != 1) {
				*(float *)(lVar8 + 0x28) = -fVar16;
				*(float *)(lVar8 + 0x2c) = fVar17;
				if (2 < uVar3) {
					*(float *)(lVar8 + 0x30) = -fVar16;
					*(float *)(lVar8 + 0x34) = -fVar17;
					if (uVar3 != 3) {
						uVar15 = 0;
						*(float *)(lVar8 + 0x38) = fVar16;
						*(float *)(lVar8 + 0x3c) = -fVar17;
						do {
							if (-1 < n) {
								lVar2 = lVar8 + uVar15 * 8;
								iVar13 = 0;
								do {
									if (*(uint *)(lVar8 + 0x18) <= uVar15) goto LAB_02bfe488;
									fVar16 = *(float *)(lVar2 + 0x20);
									fVar17 = *(float *)(lVar2 + 0x24);
									func_0x05699b70(((float)(int)uVar15 * 90.0 + ((float)iVar13 * 90.0) / (float)n) * 0.017453292,&fStack_94,&fStack_98);
									pMVar12 = Method_System_Collections_Generic_List<Vector2>_Add__;
									if (this == null) goto LAB_02bfe484;
									pUVar9 = this._items;
									this._version = this._version + 1;
									if (pUVar9 == null) goto LAB_02bfe484;
									uVar3 = this._size;
									UVar22.x = fStack_98 * r + fVar16;
									UVar22.y = fStack_94 * r + fVar17;
									if (uVar3 < (uint)pUVar9.Length) {
										this._size = uVar3 + 1;
										pUVar9[(int)uVar3].x = UVar22.x;
										pUVar9[(int)uVar3].y = UVar22.y;
									}
									else {
										System_Collections_Generic_List<Vector2>.AddWithResize(this,UVar22, *(MethodInfo_35CA264 **) (*(long *)(*(long *)(pMVar12 + 0x20) + 0xc0) + 0x70));
									}
									iVar13 = iVar13 + 1;
								} while (iVar13 <= n);
							}
							uVar15 = uVar15 + 1;
						} while (uVar15 != 4);
						__this_00 =  func_0x02600c80(System_Collections_Generic_List<Vector3>_TypeInfo);
						System_Collections_Generic_List<Vector3>.ctor(__this_00, Method_System_Collections_Generic_List<Vector3>__ctor__);
						__this_01 =  func_0x02600c80(System_Collections_Generic_List<int>_TypeInfo);
						System_Collections_Generic_List<int>.ctor(__this_01, Method_System_Collections_Generic_List<int>__ctor__);
						pMVar12 = Method_System_Collections_Generic_List<Vector3>_Add__;
						if ((this != null) && (__this_00 != null)) {
							uVar3 = __this_00._size;
							iVar13 = this._size;
							pUVar10 = __this_00._items;
							__this_00._version = __this_00._version + 1;
							if (pUVar10 != null) {
								fVar16 = sy * 0.5;
								if (uVar3 < (uint)pUVar10.Length) {
									__this_00._size = uVar3 + 1;
									pUVar10[(int)uVar3].x = 0.0;
									pUVar10[(int)uVar3].y = fVar16;
									pUVar10[(int)uVar3].z = 0.0;
								}
								else {
									auVar5._4_8_ = 0;
									auVar5._0_4_ = fVar16;
									System_Collections_Generic_List<Vector3>.AddWithResize(__this_00,(UnityEngine_Vector3_o)(auVar5 << 0x20), *(MethodInfo_35CCB3C **) (*(long *)(*(long *)(pMVar12 + 0x20) + 0xc0) + 0x70));
								}
								System_Collections_Generic_List<Vector2>.GetEnumerator(&SStack_d8,this,  Method_System_Collections_Generic_List<Vector2>_GetEnumerator__);
								auStack_c0._8_4_ = SStack_d8._index;
								auStack_c0._12_4_ = SStack_d8._version;
								auStack_c0._0_8_ = SStack_d8._list;
								uStack_b0 = SStack_d8._current;
								while( true ) {
									bVar7 = System_Collections_Generic_List_Enumerator<Vector2>.MoveNext(auStack_c0,  Method_System_Collections_Generic_List_Enumerator<Vector2>_MoveNext__);
									pMVar12 = Method_System_Collections_Generic_List<Vector3>_Add__;
									if (!bVar7) break;
									pUVar10 = __this_00._items;
									__this_00._version = __this_00._version + 1;
									uVar4 = __this_00._size;
									if (uVar4 < (uint)pUVar10.Length) {
										__this_00._size = uVar4 + 1;
										pUVar10[(int)uVar4].x = (float)uStack_b0;
										pUVar10[(int)uVar4].y = fVar16;
										pUVar10[(int)uVar4].z = uStack_b0._4_4_;
									}
									else {
										item.y = fVar16;
										item.x = (float)uStack_b0;
										item.z = uStack_b0._4_4_;
										System_Collections_Generic_List<Vector3>.AddWithResize(__this_00,item, *(MethodInfo_35CCB3C **) (*(long *)(*(long *)(pMVar12 + 0x20) + 0xc0) + 0x70));
									}
								}
								System_Collections_Generic_List_Enumerator<Vector2>.Dispose(auStack_c0,  Method_System_Collections_Generic_List_Enumerator<Vector2>_Dispose__);
								if (0 < iVar13) {
									if (__this_01 == null) goto LAB_02bfe484;
									iVar14 = 1;
									do {
										pMVar12 = Method_System_Collections_Generic_List<int>_Add__;
										pSVar11 = __this_01._items;
										__this_01._version = __this_01._version + 1;
										if (pSVar11 == null) goto LAB_02bfe484;
										uVar4 = __this_01._size;
										if (uVar4 < (uint)pSVar11.Length) {
											__this_01._size = uVar4 + 1;
											pSVar11[(int)uVar4] = uVar3;
										}
										else {
											System_Collections_Generic_List<int>.AddWithResize(__this_01,uVar3, *(MethodInfo_34F3304 **) (*(long *)(*(long *)(pMVar12 + 0x20) + 0xc0) + 0x70));
											pSVar11 = __this_01._items;
											pMVar12 = Method_System_Collections_Generic_List<int>_Add__;
										}
										iVar1 = 0;
										if (iVar14 != iVar13) {
											iVar1 = iVar14;
										}
										__this_01._version = __this_01._version + 1;
										if (pSVar11 == null) goto LAB_02bfe484;
										uVar4 = __this_01._size;
										iVar1 = iVar1 + uVar3 + 1;
										if (uVar4 < (uint)pSVar11.Length) {
											__this_01._size = uVar4 + 1;
											pSVar11[(int)uVar4] = iVar1;
											__this_01._version = __this_01._version + 1;
										}
										else {
											System_Collections_Generic_List<int>.AddWithResize(__this_01,iVar1, *(MethodInfo_34F3304 **) (*(long *)(*(long *)(pMVar12 + 0x20) + 0xc0) + 0x70));
											pMVar12 = Method_System_Collections_Generic_List<int>_Add__;
											pSVar11 = __this_01._items;
											__this_01._version = __this_01._version + 1;
											if (pSVar11 == null) goto LAB_02bfe484;
										}
										uVar4 = __this_01._size;
										if (uVar4 < (uint)pSVar11.Length) {
											__this_01._size = uVar4 + 1;
											pSVar11[(int)uVar4] = uVar3 + iVar14;
										}
										else {
											System_Collections_Generic_List<int>.AddWithResize(__this_01,uVar3 + iVar14, *(MethodInfo_34F3304 **) (*(long *)(*(long *)(pMVar12 + 0x20) + 0xc0) + 0x70));
										}
										iVar14 = iVar14 + 1;
									} while (iVar14 - iVar13 != 1);
								}
								pMVar12 = Method_System_Collections_Generic_List<Vector3>_Add__;
								uVar3 = __this_00._size;
								pUVar10 = __this_00._items;
								__this_00._version = __this_00._version + 1;
								if (pUVar10 != null) {
									fVar17 = -fVar16;
									if (uVar3 < (uint)pUVar10.Length) {
										__this_00._size = uVar3 + 1;
										pUVar10[(int)uVar3].x = 0.0;
										pUVar10[(int)uVar3].y = fVar17;
										pUVar10[(int)uVar3].z = 0.0;
									}
									else {
										auVar6._4_8_ = 0;
										auVar6._0_4_ = fVar17;
										System_Collections_Generic_List<Vector3>.AddWithResize(__this_00,(UnityEngine_Vector3_o)(auVar6 << 0x20), *(MethodInfo_35CCB3C **) (*(long *)(*(long *)(pMVar12 + 0x20) + 0xc0) + 0x70));
									}
									System_Collections_Generic_List<Vector2>.GetEnumerator(&SStack_d8,this,  Method_System_Collections_Generic_List<Vector2>_GetEnumerator__);
									auStack_c0._8_4_ = SStack_d8._index;
									auStack_c0._12_4_ = SStack_d8._version;
									auStack_c0._0_8_ = SStack_d8._list;
									uStack_b0 = SStack_d8._current;
									while( true ) {
										bVar7 = System_Collections_Generic_List_Enumerator<Vector2>.MoveNext(auStack_c0,  Method_System_Collections_Generic_List_Enumerator<Vector2>_MoveNext__);
										pMVar12 = Method_System_Collections_Generic_List<Vector3>_Add__;
										if (!bVar7) break;
										pUVar10 = __this_00._items;
										__this_00._version = __this_00._version + 1;
										uVar4 = __this_00._size;
										if (uVar4 < (uint)pUVar10.Length) {
											__this_00._size = uVar4 + 1;
											pUVar10[(int)uVar4].x = (float)uStack_b0;
											pUVar10[(int)uVar4].y = fVar17;
											pUVar10[(int)uVar4].z = uStack_b0._4_4_;
										}
										else {
											item_00.y = fVar17;
											item_00.x = (float)uStack_b0;
											item_00.z = uStack_b0._4_4_;
											System_Collections_Generic_List<Vector3>.AddWithResize(__this_00,item_00, *(MethodInfo_35CCB3C **) (*(long *)(*(long *)(pMVar12 + 0x20) + 0xc0) + 0x70));
										}
									}
									System_Collections_Generic_List_Enumerator<Vector2>.Dispose(auStack_c0,  Method_System_Collections_Generic_List_Enumerator<Vector2>_Dispose__);
									if (0 < iVar13) {
										if (__this_01 == null) goto LAB_02bfe484;
										iVar14 = 1;
										do {
											pMVar12 = Method_System_Collections_Generic_List<int>_Add__;
											pSVar11 = __this_01._items;
											__this_01._version = __this_01._version + 1;
											if (pSVar11 == null) goto LAB_02bfe484;
											uVar4 = __this_01._size;
											if (uVar4 < (uint)pSVar11.Length) {
												__this_01._size = uVar4 + 1;
												pSVar11[(int)uVar4] = uVar3;
												__this_01._version = __this_01._version + 1;
											}
											else {
												System_Collections_Generic_List<int>.AddWithResize(__this_01,uVar3, *(MethodInfo_34F3304 **) (*(long *)(*(long *)(pMVar12 + 0x20) + 0xc0) + 0x70));
												pMVar12 = Method_System_Collections_Generic_List<int>_Add__;
												pSVar11 = __this_01._items;
												__this_01._version = __this_01._version + 1;
												if (pSVar11 == null) goto LAB_02bfe484;
											}
											uVar4 = __this_01._size;
											if (uVar4 < (uint)pSVar11.Length) {
												__this_01._size = uVar4 + 1;
												pSVar11[(int)uVar4] = uVar3 + iVar14;
											}
											else {
												System_Collections_Generic_List<int>.AddWithResize(__this_01,uVar3 + iVar14, *(MethodInfo_34F3304 **) (*(long *)(*(long *)(pMVar12 + 0x20) + 0xc0) + 0x70));
												pSVar11 = __this_01._items;
												pMVar12 = Method_System_Collections_Generic_List<int>_Add__;
											}
											iVar1 = 0;
											if (iVar14 != iVar13) {
												iVar1 = iVar14;
											}
											__this_01._version = __this_01._version + 1;
											if (pSVar11 == null) goto LAB_02bfe484;
											uVar4 = __this_01._size;
											iVar1 = iVar1 + uVar3 + 1;
											if (uVar4 < (uint)pSVar11.Length) {
												__this_01._size = uVar4 + 1;
												pSVar11[(int)uVar4] = iVar1;
											}
											else {
												System_Collections_Generic_List<int>.AddWithResize(__this_01,iVar1, *(MethodInfo_34F3304 **) (*(long *)(*(long *)(pMVar12 + 0x20) + 0xc0) + 0x70));
											}
											iVar14 = iVar14 + 1;
										} while (iVar14 - iVar13 != 1);
										if (0 < iVar13) {
											iVar14 = 1;
											do {
												UVar22 = System_Collections_Generic_List<Vector2>.get_Item(this,iVar14 + -1,  Method_System_Collections_Generic_List<Vector2>_get_Item__);
												iVar1 = 0;
												if (iVar14 != iVar13) {
													iVar1 = iVar14;
												}
												UVar23 = System_Collections_Generic_List<Vector2>.get_Item(this,iVar1,  Method_System_Collections_Generic_List<Vector2>_get_Item__);
												pMVar12 = Method_System_Collections_Generic_List<Vector3>_Add__;
												uVar3 = __this_00._size;
												pUVar10 = __this_00._items;
												__this_00._version = __this_00._version + 1;
												if (pUVar10 == null) goto LAB_02bfe484;
												fVar19 = UVar22.x;
												fVar18 = UVar22.y;
												if (uVar3 < (uint)pUVar10.Length) {
													__this_00._size = uVar3 + 1;
													pUVar10[(int)uVar3].x = fVar19;
													pUVar10[(int)uVar3].y = fVar16;
													pUVar10[(int)uVar3].z = fVar18;
												}
												else {
													item_01.y = fVar16;
													item_01.x = fVar19;
													item_01.z = fVar18;
													System_Collections_Generic_List<Vector3>.AddWithResize(__this_00,item_01, *(MethodInfo_35CCB3C **) (*(long *)(*(long *)(pMVar12 + 0x20) + 0xc0) + 0x70));
												}
												pMVar12 = Method_System_Collections_Generic_List<Vector3>_Add__;
												pUVar10 = __this_00._items;
												__this_00._version = __this_00._version + 1;
												if (pUVar10 == null) goto LAB_02bfe484;
												uVar4 = __this_00._size;
												fVar21 = UVar23.x;
												fVar20 = UVar23.y;
												if (uVar4 < (uint)pUVar10.Length) {
													__this_00._size = uVar4 + 1;
													pUVar10[(int)uVar4].x = fVar21;
													pUVar10[(int)uVar4].y = fVar16;
													pUVar10[(int)uVar4].z = fVar20;
												}
												else {
													item_02.y = fVar16;
													item_02.x = fVar21;
													item_02.z = fVar20;
													System_Collections_Generic_List<Vector3>.AddWithResize(__this_00,item_02, *(MethodInfo_35CCB3C **) (*(long *)(*(long *)(pMVar12 + 0x20) + 0xc0) + 0x70));
												}
												pMVar12 = Method_System_Collections_Generic_List<Vector3>_Add__;
												pUVar10 = __this_00._items;
												__this_00._version = __this_00._version + 1;
												if (pUVar10 == null) goto LAB_02bfe484;
												uVar4 = __this_00._size;
												if (uVar4 < (uint)pUVar10.Length) {
													__this_00._size = uVar4 + 1;
													pUVar10[(int)uVar4].x = fVar21;
													pUVar10[(int)uVar4].y = fVar17;
													pUVar10[(int)uVar4].z = fVar20;
												}
												else {
													item_03.y = fVar17;
													item_03.x = fVar21;
													item_03.z = fVar20;
													System_Collections_Generic_List<Vector3>.AddWithResize(__this_00,item_03, *(MethodInfo_35CCB3C **) (*(long *)(*(long *)(pMVar12 + 0x20) + 0xc0) + 0x70));
												}
												pMVar12 = Method_System_Collections_Generic_List<Vector3>_Add__;
												pUVar10 = __this_00._items;
												__this_00._version = __this_00._version + 1;
												if (pUVar10 == null) goto LAB_02bfe484;
												uVar4 = __this_00._size;
												if (uVar4 < (uint)pUVar10.Length) {
													__this_00._size = uVar4 + 1;
													pUVar10[(int)uVar4].x = fVar19;
													pUVar10[(int)uVar4].y = fVar17;
													pUVar10[(int)uVar4].z = fVar18;
												}
												else {
													item_04.y = fVar17;
													item_04.x = fVar19;
													item_04.z = fVar18;
													System_Collections_Generic_List<Vector3>.AddWithResize(__this_00,item_04, *(MethodInfo_35CCB3C **) (*(long *)(*(long *)(pMVar12 + 0x20) + 0xc0) + 0x70));
												}
												pMVar12 = Method_System_Collections_Generic_List<int>_Add__;
												pSVar11 = __this_01._items;
												__this_01._version = __this_01._version + 1;
												if (pSVar11 == null) goto LAB_02bfe484;
												uVar4 = __this_01._size;
												if (uVar4 < (uint)pSVar11.Length) {
													__this_01._size = uVar4 + 1;
													pSVar11[(int)uVar4] = uVar3;
													__this_01._version = __this_01._version + 1;
												}
												else {
													System_Collections_Generic_List<int>.AddWithResize(__this_01,uVar3, *(MethodInfo_34F3304 **) (*(long *)(*(long *)(pMVar12 + 0x20) + 0xc0) + 0x70));
													pMVar12 = Method_System_Collections_Generic_List<int>_Add__;
													pSVar11 = __this_01._items;
													__this_01._version = __this_01._version + 1;
													if (pSVar11 == null) goto LAB_02bfe484;
												}
												uVar4 = __this_01._size;
												if (uVar4 < (uint)pSVar11.Length) {
													__this_01._size = uVar4 + 1;
													pSVar11[(int)uVar4] = uVar3 + 1;
													__this_01._version = __this_01._version + 1;
												}
												else {
													System_Collections_Generic_List<int>.AddWithResize(__this_01,uVar3 + 1, *(MethodInfo_34F3304 **) (*(long *)(*(long *)(pMVar12 + 0x20) + 0xc0) + 0x70));
													pMVar12 = Method_System_Collections_Generic_List<int>_Add__;
													pSVar11 = __this_01._items;
													__this_01._version = __this_01._version + 1;
													if (pSVar11 == null) goto LAB_02bfe484;
												}
												uVar4 = __this_01._size;
												iVar1 = uVar3 + 2;
												if (uVar4 < (uint)pSVar11.Length) {
													__this_01._size = uVar4 + 1;
													pSVar11[(int)uVar4] = iVar1;
													__this_01._version = __this_01._version + 1;
												}
												else {
													System_Collections_Generic_List<int>.AddWithResize(__this_01,iVar1, *(MethodInfo_34F3304 **) (*(long *)(*(long *)(pMVar12 + 0x20) + 0xc0) + 0x70));
													pMVar12 = Method_System_Collections_Generic_List<int>_Add__;
													pSVar11 = __this_01._items;
													__this_01._version = __this_01._version + 1;
													if (pSVar11 == null) goto LAB_02bfe484;
												}
												uVar4 = __this_01._size;
												if (uVar4 < (uint)pSVar11.Length) {
													__this_01._size = uVar4 + 1;
													pSVar11[(int)uVar4] = uVar3;
													__this_01._version = __this_01._version + 1;
												}
												else {
													System_Collections_Generic_List<int>.AddWithResize(__this_01,uVar3, *(MethodInfo_34F3304 **) (*(long *)(*(long *)(pMVar12 + 0x20) + 0xc0) + 0x70));
													pMVar12 = Method_System_Collections_Generic_List<int>_Add__;
													pSVar11 = __this_01._items;
													__this_01._version = __this_01._version + 1;
													if (pSVar11 == null) goto LAB_02bfe484;
												}
												uVar4 = __this_01._size;
												if (uVar4 < (uint)pSVar11.Length) {
													__this_01._size = uVar4 + 1;
													pSVar11[(int)uVar4] = iVar1;
													__this_01._version = __this_01._version + 1;
												}
												else {
													System_Collections_Generic_List<int>.AddWithResize(__this_01,iVar1, *(MethodInfo_34F3304 **) (*(long *)(*(long *)(pMVar12 + 0x20) + 0xc0) + 0x70));
													pMVar12 = Method_System_Collections_Generic_List<int>_Add__;
													pSVar11 = __this_01._items;
													__this_01._version = __this_01._version + 1;
													if (pSVar11 == null) goto LAB_02bfe484;
												}
												uVar4 = __this_01._size;
												if (uVar4 < (uint)pSVar11.Length) {
													__this_01._size = uVar4 + 1;
													pSVar11[(int)uVar4] = uVar3 + 3;
												}
												else {
													System_Collections_Generic_List<int>.AddWithResize(__this_01,uVar3 + 3, *(MethodInfo_34F3304 **) (*(long *)(*(long *)(pMVar12 + 0x20) + 0xc0) + 0x70));
												}
												iVar14 = iVar14 + 1;
											} while (iVar14 - iVar13 != 1);
										}
									}
									__this_02 = func_0x02600c80(UnityEngine_Mesh_TypeInfo);
									UnityEngine_Mesh.ctor(__this_02);
									if (__this_02 != null) {
										UnityEngine_Object.set_name(__this_02,"WatchCase");
										UnityEngine_Mesh.SetVertices(__this_02,__this_00);
										UnityEngine_Mesh.SetTriangles(__this_02,__this_01,0);
										UnityEngine_Mesh.RecalculateNormals(__this_02);
										UnityEngine_Mesh.RecalculateBounds(__this_02);
										return __this_02;
									}
								}
							}
						}
		LAB_02bfe484:
						ThrowNullReferenceException();
					}
				}
			}
		}
		LAB_02bfe488:
		ThrowIndexOutOfRangeException();
	}

	public string get_ShownText()
	{
		bool bVar1;
		System_String_o *pSVar2;
		MethodInfo *extraout_x1;
		TMPro_TextMeshProUGUI_o *pTVar3;

		pTVar3 = this.hpText;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Inequality(pTVar3,null);
		if (bVar1) {
			pTVar3 = this.hpText;
			if (pTVar3 != null) {
				pSVar2 =  (*(pTVar3.klass.vtable)._65_get_text.methodPtr) (pTVar3,(pTVar3.klass.vtable)._65_get_text.method);
				return pSVar2;
			}
			ThrowNullReferenceException();
		}
		return "";
	}

	public string get_AmmoShown()
	{
		bool bVar1;
		System_String_o *pSVar2;
		MethodInfo *extraout_x1;
		TMPro_TextMeshProUGUI_o *pTVar3;

		pTVar3 = this.ammoText;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Inequality(pTVar3,null);
		if (bVar1) {
			pTVar3 = this.ammoText;
			if (pTVar3 != null) {
				pSVar2 =  (*(pTVar3.klass.vtable)._65_get_text.methodPtr) (pTVar3,(pTVar3.klass.vtable)._65_get_text.method);
				return pSVar2;
			}
			ThrowNullReferenceException();
		}
		return "";
	}

	public bool get_InfinityShown()
	{
		bool bVar1;
		undefined1 uVar2;
		MethodInfo *extraout_x1;
		UnityEngine_UI_Image_o *pUVar3;

		pUVar3 = this.infinityImage;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Inequality(pUVar3,null);
		if (bVar1) {
			pUVar3 = this.infinityImage;
			if (pUVar3 != null) {
				if (pcRam0000000005e1ad20 == (code *)0x0) {
					pcRam0000000005e1ad20 = (code *)func_0x026009d0(&UNK_011614c8 /* constant table: int[] {1953066581, 1735279993, 778399337, 1634231618} */);
				}
				uVar2 = (*pcRam0000000005e1ad20)(pUVar3);
				return (bool)uVar2;
			}
			ThrowNullReferenceException();
		}
		return false;
	}

	public string get_SpareShown()
	{
		bool bVar1;
		System_String_o *pSVar2;
		MethodInfo *extraout_x1;
		TMPro_TextMeshProUGUI_o *pTVar3;

		pTVar3 = this.spareText;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Inequality(pTVar3,null);
		if (!bVar1) {
			return "";
		}
		if (this.spareText != null) {
			bVar1 = UnityEngine_Behaviour.get_enabled(this.spareText);
			if (!bVar1) {
				return "";
			}
			pTVar3 = this.spareText;
			if (pTVar3 != null) {
				pSVar2 =  (*(pTVar3.klass.vtable)._65_get_text.methodPtr) (pTVar3,(pTVar3.klass.vtable)._65_get_text.method);
				return pSVar2;
			}
		}
		ThrowNullReferenceException();
	}

	public string get_GrenadesShown()
	{
		bool bVar1;
		System_String_o *pSVar2;
		MethodInfo *extraout_x1;
		TMPro_TextMeshProUGUI_o *pTVar3;

		pTVar3 = this.grenadeText;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Inequality(pTVar3,null);
		if (bVar1) {
			pTVar3 = this.grenadeText;
			if (pTVar3 != null) {
				pSVar2 =  (*(pTVar3.klass.vtable)._65_get_text.methodPtr) (pTVar3,(pTVar3.klass.vtable)._65_get_text.method);
				return pSVar2;
			}
			ThrowNullReferenceException();
		}
		return "";
	}

	public float get_BarFill()
	{
		bool bVar1;
		MethodInfo *extraout_x1;
		UnityEngine_RectTransform_o *x;
		float fVar2;
		UnityEngine_Vector2_o UVar3;

		x = this.barFill;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Inequality(x,null);
		fVar2 = -1.0;
		if (bVar1) {
			UVar3 = UnityEngine_RectTransform.get_anchorMax(this.barFill);
			fVar2 = UVar3.x;
		}
		return fVar2;
	}

	public Color get_BarColor()
	{
		bool bVar1;
		MethodInfo *extraout_x1;
		UnityEngine_UI_Image_o *pUVar2;
		undefined4 in_s1;
		undefined4 in_s2;
		undefined4 in_s3;
		UnityEngine_Color_o UVar3;

		pUVar2 = this.barFillImage;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Inequality(pUVar2,null);
		if (bVar1) {
			pUVar2 = this.barFillImage;
			if (pUVar2 != null) {
				UVar3.r = (*(pUVar2.klass.vtable)._22_get_color.methodPtr) (pUVar2,(pUVar2.klass.vtable)._22_get_color.method);
				UVar3.g = (float)in_s1;
				UVar3.a = (float)in_s3;
				UVar3.b = (float)in_s2;
				return UVar3;
			}
			ThrowNullReferenceException();
		}
		return (UnityEngine_Color_o)ZEXT816(0);
	}

	public TMP_FontAsset get_Font()
	{
		bool bVar1;
		TMPro_TMP_FontAsset_o *pTVar2;
		MethodInfo *extraout_x1;
		TMPro_TextMeshProUGUI_o *x;

		x = this.hpText;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Inequality(x,null);
		pTVar2 = 0x0;
		if (bVar1) {
			pTVar2 = this.hpText.m_fontAsset;
		}
		return pTVar2;
	}

	public int get_CanvasCount()
	{
		bool bVar1;
		int iVar2;
		System_Object_array *pSVar3;
		MethodInfo *extraout_x1;
		UnityEngine_Transform_o *x;

		x = this.watch;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Inequality(x,null);
		if (bVar1) {
			iVar2 = (int)pSVar3.Length;
		}
		else {
			iVar2 = 0;
		}
		return iVar2;
	}

	public void .ctor()
	{
		*(undefined8 *)&(this.localPosition).z = 0xbdeb851f;
		(this.localPosition).x = -0.03;
		(this.localPosition).y = 0.022;
		this.caseThickness = 0.009;
		this.warnAt = 0x3c;
		this.badAt = 0x1e;
		this.gainUntil = -1.0;
		this.backFromWrist = 0.035;
		this.aboveSleeve = 0.0409;
		(this.localEuler).y = 0.0;
		(this.localEuler).z = 70.0;
		(this.caseSize).x = 0.046;
		(this.caseSize).y = 0.036;
		this.shownChamber = -1;
		this.shownSpare = -3;
		this.shownHp = -1;
		this.shownMag = -2;
		this.shownGrenades = -1;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return;
	}
}

