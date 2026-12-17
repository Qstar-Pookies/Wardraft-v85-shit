// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: Wardraft.Combat
[DefaultExecutionOrder(1150)]
public class DeathScreen : MonoBehaviour // TypeDefIndex: 1659
{
	// Fields
	[CompilerGenerated]
	private static DeathScreen <Instance>k__BackingField; // 0x0
	private Transform panel; // 0x20
	private TextMeshPro title; // 0x28
	private TextMeshPro countdown; // 0x30
	private TextMeshPro label; // 0x38
	private MeshRenderer plate; // 0x40
	private MeshRenderer greyQuad; // 0x48
	private Material greyMaterial; // 0x50
	private Vector3 followDir; // 0x58
	private float grey; // 0x64
	private float greyTarget; // 0x68
	private float greySpeed; // 0x6C
	private float respawnAt; // 0x70
	private int shownNumber; // 0x74
	[CompilerGenerated]
	private int <Ticks>k__BackingField; // 0x78
	[CompilerGenerated]
	private int <Whooshes>k__BackingField; // 0x7C
	private static readonly int AmountId; // 0x8
	private TextMeshPro heading; // 0x80
	private TextMeshPro footer; // 0x88
	private MeshRenderer skull; // 0x90
	private Mesh ringMesh; // 0x98
	private float shownAt; // 0xA0
	private float ringFraction; // 0xA4
	private MaterialPropertyBlock mpb; // 0xA8
	private static readonly int MainTexId; // 0xC

	// Properties
	public static DeathScreen Instance { get; set; }
	public bool Visible { get; }
	public string Title { get; }
	public string CountdownText { get; }
	public float Grey { get; }
	public bool GreyQuadOn { get; }
	public Transform Panel { get; }
	public int Ticks { get; set; }
	public int Whooshes { get; set; }
	public TMP_FontAsset Font { get; }
	private static DeathScreenSettings S { get; }
	public float RingFraction { get; }
	public string Heading { get; }

	// Methods

	[CompilerGenerated]
	public static DeathScreen get_Instance()
	{
		if ((Wardraft_Combat_DeathScreen_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Combat_DeathScreen._Instance_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_Instance(DeathScreen value)
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_Combat_DeathScreen_StaticFields *pWVar4;
		MethodInfo *extraout_x1;

		if ((Wardraft_Combat_DeathScreen_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Combat_DeathScreen_TypeInfo,method);
		}
		Wardraft_Combat_DeathScreen._Instance_k__BackingField = value;
		pWVar4 = Wardraft_Combat_DeathScreen_TypeInfo.static_fields;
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

	public bool get_Visible()
	{
		bool bVar1;
		undefined1 uVar2;
		UnityEngine_GameObject_o *pUVar3;
		MethodInfo *extraout_x1;
		UnityEngine_Transform_o *x;

		x = this.panel;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Inequality(x,null);
		if (bVar1) {
			if ((this.panel != null) && (pUVar3 = UnityEngine_Component.get_gameObject(this.panel), pUVar3 != null)) {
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

	public string get_Title()
	{
		bool bVar1;
		System_String_o *pSVar2;
		MethodInfo *extraout_x1;
		TMPro_TextMeshPro_o *pTVar3;

		pTVar3 = this.title;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Inequality(pTVar3,null);
		if (bVar1) {
			pTVar3 = this.title;
			if (pTVar3 != null) {
				pSVar2 =  (*(pTVar3.klass.vtable)._65_get_text.methodPtr) (pTVar3,(pTVar3.klass.vtable)._65_get_text.method);
				return pSVar2;
			}
			ThrowNullReferenceException();
		}
		return "";
	}

	public string get_CountdownText()
	{
		bool bVar1;
		System_String_o *pSVar2;
		MethodInfo *extraout_x1;
		TMPro_TextMeshPro_o *pTVar3;

		pTVar3 = this.countdown;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Inequality(pTVar3,null);
		if (bVar1) {
			pTVar3 = this.countdown;
			if (pTVar3 != null) {
				pSVar2 =  (*(pTVar3.klass.vtable)._65_get_text.methodPtr) (pTVar3,(pTVar3.klass.vtable)._65_get_text.method);
				return pSVar2;
			}
			ThrowNullReferenceException();
		}
		return "";
	}

	public float get_Grey()
	{
		return this.grey;
	}

	public bool get_GreyQuadOn()
	{
		bool bVar1;
		undefined1 uVar2;
		UnityEngine_MeshRenderer_o *pUVar3;
		MethodInfo *extraout_x1;
		UnityEngine_Object_o *x;

		x = this.greyQuad;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Inequality(x,null);
		if (bVar1) {
			pUVar3 = this.greyQuad;
			if (pUVar3 != null) {
				if (pcRam0000000005e1a1e0 == (code *)0x0) {
					pcRam0000000005e1a1e0 = (code *)func_0x026009d0(&UNK_0118eb3a /* constant table: int[] {1953066581, 1735279993, 778399337, 1684956498} */);
				}
				uVar2 = (*pcRam0000000005e1a1e0)(pUVar3);
				return (bool)uVar2;
			}
			ThrowNullReferenceException();
		}
		return false;
	}

	public Transform get_Panel()
	{
		return this.panel;
	}

	[CompilerGenerated]
	public int get_Ticks()
	{
		return this._Ticks_k__BackingField;
	}

	[CompilerGenerated]
	private void set_Ticks(int value)
	{
		this._Ticks_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public int get_Whooshes()
	{
		return this._Whooshes_k__BackingField;
	}

	[CompilerGenerated]
	private void set_Whooshes(int value)
	{
		this._Whooshes_k__BackingField = value;
		return;
	}

	public TMP_FontAsset get_Font()
	{
		bool bVar1;
		TMPro_TMP_FontAsset_o *pTVar2;
		MethodInfo *extraout_x1;
		TMPro_TextMeshPro_o *x;

		x = this.title;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Inequality(x,null);
		pTVar2 = 0x0;
		if (bVar1) {
			pTVar2 = this.title.m_fontAsset;
		}
		return pTVar2;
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
		Wardraft_Combat_DeathScreen_StaticFields *pWVar4;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;

		if ((Wardraft_Combat_DeathScreen_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Combat_DeathScreen_TypeInfo,method);
			method = extraout_x1_00;
		}
		if ((Wardraft_Combat_DeathScreen_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Combat_DeathScreen_TypeInfo,method);
		}
		Wardraft_Combat_DeathScreen._Instance_k__BackingField = this;
		pWVar4 = Wardraft_Combat_DeathScreen_TypeInfo.static_fields;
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
		Wardraft_Combat_DeathScreen_StaticFields *pWVar4;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		Wardraft_Combat_DeathScreen_o *x;

		if ((Wardraft_Combat_DeathScreen_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Combat_DeathScreen_TypeInfo,method);
			method = extraout_x1_00;
		}
		if ((Wardraft_Combat_DeathScreen_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Combat_DeathScreen_TypeInfo,method);
			method = extraout_x1_02;
		}
		x = Wardraft_Combat_DeathScreen._Instance_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar3 = UnityEngine_Object.op_Equality(x,this);
		if (bVar3) {
			if ((Wardraft_Combat_DeathScreen_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Combat_DeathScreen_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_Combat_DeathScreen._Instance_k__BackingField = 0x0;
			pWVar4 = Wardraft_Combat_DeathScreen_TypeInfo.static_fields;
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
		bool bVar1;
		UnityEngine_Events_UnityAction_o *__this_00;
		System_Action_o *__this_01;
		System_Delegate_o *pSVar2;
		System_Action_o *pSVar3;
		MethodInfo *extraout_x1;
		System_Action_o *a;

		__this_00 =  func_0x02600c80(UnityEngine_Events_UnityAction_TypeInfo,method);
		UnityEngine_Events_UnityAction.ctor(__this_00,this, (longlong)Method_Wardraft_Combat_DeathScreen_OnBeforeRender__);
		if ((UnityEngine_Application_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		UnityEngine_Application.add_onBeforeRender(__this_00);
		__this_01 = func_0x02600c80(System_Action_TypeInfo);
		System_Action.ctor(__this_01,this, (longlong)Method_Wardraft_Combat_DeathScreen_ResetInstant__);
		if ((Wardraft_Combat_ScreenFx_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Combat_ScreenFx_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		a = Wardraft_Combat_ScreenFx.EffectsReset;
		do {
			pSVar2 = System_Delegate.Combine(a,__this_01);
			if (pSVar2 != null) {
				if (pSVar2.klass != System_Action_TypeInfo) {
					ThrowInvalidCastException(pSVar2);
				}
			}
			if ((Wardraft_Combat_ScreenFx_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar3 =  func_0x025c3720(&Wardraft_Combat_ScreenFx.EffectsReset,pSVar2, a);
			bVar1 = a != pSVar3;
			a = pSVar3;
		} while (bVar1);
		return;
	}

	private void OnDisable()
	{
		bool bVar1;
		UnityEngine_Events_UnityAction_o *__this_00;
		System_Action_o *__this_01;
		System_Delegate_o *pSVar2;
		System_Action_o *pSVar3;
		MethodInfo *extraout_x1;
		System_Action_o *source;

		__this_00 =  func_0x02600c80(UnityEngine_Events_UnityAction_TypeInfo,method);
		UnityEngine_Events_UnityAction.ctor(__this_00,this, (longlong)Method_Wardraft_Combat_DeathScreen_OnBeforeRender__);
		if ((UnityEngine_Application_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		UnityEngine_Application.remove_onBeforeRender(__this_00);
		__this_01 = func_0x02600c80(System_Action_TypeInfo);
		System_Action.ctor(__this_01,this, (longlong)Method_Wardraft_Combat_DeathScreen_ResetInstant__);
		if ((Wardraft_Combat_ScreenFx_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Combat_ScreenFx_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		source = Wardraft_Combat_ScreenFx.EffectsReset;
		do {
			pSVar2 = System_Delegate.Remove(source,__this_01);
			if (pSVar2 != null) {
				if (pSVar2.klass != System_Action_TypeInfo) {
					ThrowInvalidCastException(pSVar2);
				}
			}
			if ((Wardraft_Combat_ScreenFx_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar3 =  func_0x025c3720(&Wardraft_Combat_ScreenFx.EffectsReset,pSVar2, source);
			bVar1 = source != pSVar3;
			source = pSVar3;
		} while (bVar1);
		return;
	}

	private void ResetInstant()
	{
		bool bVar1;
		UnityEngine_GameObject_o *__this_00;
		UnityEngine_MeshRenderer_o *pUVar2;
		MethodInfo *extraout_x1;
		UnityEngine_Transform_o *x;
		UnityEngine_Object_o *x_00;

		x = this.panel;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Inequality(x,null);
		if (bVar1) {
			if ((this.panel == null) || (__this_00 = UnityEngine_Component.get_gameObject(this.panel), __this_00 == null)) goto LAB_02bea0f8;
			UnityEngine_GameObject.SetActive(__this_00,false);
		}
		this.grey = 0.0;
		this.greyTarget = 0.0;
		x_00 = this.greyQuad;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(x_00,null);
		if (!bVar1) {
			return;
		}
		pUVar2 = this.greyQuad;
		if (pUVar2 != null) {
			if (pcRam0000000005e1a1e8 == (code *)0x0) {
				pcRam0000000005e1a1e8 = (code *)func_0x026009d0(&UNK_0117476c /* constant table: int[] {1953066581, 1735279993, 778399337, 1684956498} */);
			}
			(*pcRam0000000005e1a1e8)(pUVar2,0);
			return;
		}
		LAB_02bea0f8:
		ThrowNullReferenceException();
	}

	public void Show(string titleText, float respawnTime)
	{
		System_String_o *pSVar1;
		bool bVar2;
		TMPro_TextMeshPro_o *pTVar3;
		Wardraft_Combat_DeathScreenSettings_o *pWVar4;
		MethodInfo *method_00;
		Wardraft_Combat_DeathScreen_o *__this_00;
		UnityEngine_GameObject_o *__this_01;
		MethodInfo *method_01;
		MethodInfo *method_02;
		MethodInfo *method_03;
		MethodInfo *extraout_x1;
		MethodInfo *pMVar5;
		UnityEngine_Vector3_StaticFields *pUVar6;
		UnityEngine_Transform_o *pUVar7;
		float fVar8;
		float fVar9;
		float fVar10;
		UnityEngine_Vector3_o UVar11;

		pUVar7 = this.panel;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = UnityEngine_Object.op_Equality(pUVar7,null);
		if (bVar2) {
			Wardraft_Combat_DeathScreen.Build(this,method_01);
		}
		pTVar3 = this.title;
		if (pTVar3 != null) {
			pSVar1 = "";
			if (titleText != null) {
				pSVar1 = titleText;
			}
			(*(pTVar3.klass.vtable)._66_set_text.methodPtr) (pTVar3,pSVar1,(pTVar3.klass.vtable)._66_set_text.method);
			pTVar3 = this.heading;
			if ((Wardraft_Combat_DeathScreen_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar4 = Wardraft_Combat_DeathScreenSettings.Get();
			if ((pWVar4 != null) && (pTVar3 != null)) {
				(*(pTVar3.klass.vtable)._66_set_text.methodPtr) (pTVar3,pWVar4.deathHeading,(pTVar3.klass.vtable)._66_set_text.method);
				this.respawnAt = respawnTime;
				fVar8 = UnityEngine_Time.get_time();
				this.shownAt = fVar8;
				this.ringFraction = -1.0;
				this.shownNumber = -1;
				pUVar7 = Wardraft_Combat_DeathScreen.Cam(method_00);
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Object_TypeInfo);
				}
				bVar2 = UnityEngine_Object.op_Inequality(pUVar7,null);
				if (bVar2) {
					if (pUVar7 == null) goto LAB_02bea2f0;
					UVar11 = UnityEngine_Transform.get_forward(pUVar7);
					UVar11 = Wardraft_Combat_DeathScreen.Flatten(__this_00,UVar11,method_02);
					fVar10 = UVar11.z;
					fVar9 = UVar11.y;
					fVar8 = UVar11.x;
				}
				else {
					pUVar6 = UnityEngine_Vector3_TypeInfo.static_fields;
					fVar8 = (pUVar6.forwardVector).x;
					fVar9 = (pUVar6.forwardVector).y;
					fVar10 = (pUVar6.forwardVector).z;
				}
				pUVar7 = this.panel;
				(this.followDir).x = fVar8;
				(this.followDir).y = fVar9;
				(this.followDir).z = fVar10;
				if ((pUVar7 != null) && (__this_01 = UnityEngine_Component.get_gameObject(pUVar7), __this_01 != null)) {
					pMVar5 = 0x0;
					UnityEngine_GameObject.SetActive(__this_01,true);
					Wardraft_Combat_DeathScreen.UpdateCountdown(this,method_03);
					Wardraft_Combat_DeathScreen.Follow(this,true,pMVar5);
					pMVar5 = 0x1;
					Wardraft_Combat_DeathScreen.EnsureGreyQuad(this,pMVar5);
					if ((Wardraft_Combat_DeathScreen_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pWVar4 = Wardraft_Combat_DeathScreenSettings.Get();
					if ((pWVar4 != null) && (this != null)) {
						this.greyTarget = pWVar4.desaturation;
						if (pWVar4.desaturateFadeIn <= 0.0) {
							fVar8 = 1000.0;
						}
						else {
							fVar8 = pWVar4.desaturation;
							if (pWVar4.desaturation <= 0.01) {
								fVar8 = 0.01;
							}
							fVar8 = fVar8 / pWVar4.desaturateFadeIn;
						}
						if (this != null) {
							this.greySpeed = fVar8;
							return;
						}
					}
					ThrowNullReferenceException();
				}
			}
		}
		LAB_02bea2f0:
		ThrowNullReferenceException();
	}

	public void Prewarm()
	{
		System_String_o **ppSVar1;
		undefined1 auVar2 [12];
		undefined1 auVar3 [12];
		undefined1 auVar4 [12];
		undefined1 auVar5 [12];
		undefined1 auVar6 [12];
		undefined1 auVar7 [12];
		undefined1 auVar8 [12];
		undefined1 auVar9 [12];
		undefined1 auVar10 [12];
		undefined1 auVar11 [12];
		UnityEngine_Color_o top;
		UnityEngine_Color_o top_00;
		UnityEngine_Color_o color;
		UnityEngine_Color_o edge;
		UnityEngine_Color_o color_00;
		UnityEngine_Color_o color_01;
		UnityEngine_Color_o color_02;
		UnityEngine_Color_o color_03;
		undefined4 uVar12;
		undefined4 uVar13;
		undefined4 uVar14;
		undefined4 uVar15;
		undefined4 uVar16;
		undefined4 uVar17;
		undefined4 uVar18;
		undefined4 uVar19;
		undefined4 uVar20;
		undefined4 uVar21;
		undefined4 uVar22;
		undefined4 uVar23;
		undefined4 uVar24;
		undefined4 uVar25;
		bool bVar26;
		Wardraft_Combat_DeathScreenSettings_o *__this_00;
		UnityEngine_GameObject_o *pUVar27;
		UnityEngine_MeshRenderer_o *pUVar28;
		TMPro_TextMeshPro_o *pTVar29;
		MethodInfo *extraout_x1;
		MethodInfo *pMVar30;
		int iVar31;
		undefined4 uVar32;
		undefined4 uVar33;
		undefined4 uVar34;
		undefined4 uVar35;
		undefined4 uVar36;
		undefined4 uVar37;
		undefined4 uVar38;
		UnityEngine_Transform_o *pUVar39;
		UnityEngine_Transform_o **ppUVar40;
		UnityEngine_Transform_o *__this_01;
		TMPro_TextMeshPro_o **ppTVar41;
		UnityEngine_MeshRenderer_o **ppUVar42;
		System_String_o *name;
		UnityEngine_Material_o *pUVar43;
		float w;
		float fVar44;
		float fVar45;
		UnityEngine_Color_o color_04;
		UnityEngine_Vector3_o value;
		UnityEngine_Vector2_o size;
		UnityEngine_Vector2_o size_00;
		UnityEngine_Vector2_o size_01;
		UnityEngine_Vector2_o size_02;
		UnityEngine_Vector2_o size_03;
		UnityEngine_Color_o centre;
		UnityEngine_Color_o color_05;
		UnityEngine_Mesh_o *pUStack_b8;
		UnityEngine_Mesh_o *pUStack_b0;
		UnityEngine_Mesh_o *pUStack_a8;
		UnityEngine_Mesh_o *pUStack_a0;
		UnityEngine_Mesh_o *pUStack_98;
		UnityEngine_Mesh_o *pUStack_90;
		UnityEngine_Mesh_o *pUStack_88;

		pUVar39 = this.panel;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar26 = UnityEngine_Object.op_Equality(pUVar39,null);
		if (!bVar26) {
			return;
		}
		pUStack_90 = 0x0;
		pUStack_88 = 0x0;
		pUStack_a0 = 0x0;
		pUStack_98 = 0x0;
		pUStack_b0 = 0x0;
		pUStack_a8 = 0x0;
		pUStack_b8 = 0x0;
		if ((Wardraft_Combat_DeathScreen_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		__this_00 = Wardraft_Combat_DeathScreenSettings.Get();
		pUVar27 = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
		UnityEngine_GameObject.ctor(pUVar27,"[DeathScreen]");
		if (pUVar27 != null) {
			pUVar39 = UnityEngine_GameObject.get_transform(pUVar27);
			ppUVar40 = &this.panel;
			*ppUVar40 = pUVar39;
			func_0x026009b8(ppUVar40,pUVar39);
			__this_01 = *ppUVar40;
			pUVar39 = UnityEngine_Component.get_transform(this);
			if ((__this_01 != null) && (UnityEngine_Transform.SetParent(__this_01,pUVar39,false), __this_00 != null)) {
				w = (__this_00.panelSize).x;
				fVar44 = (__this_00.panelSize).y;
				pUVar39 = *ppUVar40;
				pUVar43 = __this_00.frostMaterial;
				if ((Wardraft_Combat_FrostUi_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pUVar28 = Wardraft_Combat_FrostUi.Part(pUVar39,"Glass",pUVar43,0xfd2,&pUStack_88);
				uVar38 = (__this_00.panelTop).b;
				uVar12 = (__this_00.panelTop).r;
				uVar13 = (__this_00.panelTop).g;
				top.g = (float)uVar13;
				top.r = (float)uVar12;
				top.b = (float)uVar38;
				top.a = (__this_00.panelTop).a;
				Wardraft_Combat_FrostUi.RoundedRect(pUStack_88,w,fVar44,__this_00.panelCornerRadius,__this_00.panelBottom,top,0.002, 0.12,6);
				if ((pUVar28 != null) && (pUVar39 = UnityEngine_Component.get_transform(pUVar28), pUVar39 != null)) {
					fVar45 = fVar44 * 0.5;
					UnityEngine_Transform.set_localPosition(pUVar39,(UnityEngine_Vector3_o)(ZEXT412(0x3b83126f) << 0x40));
					this.plate = pUVar28;
					func_0x026009b8(&this.plate,pUVar28);
					pMVar30 = 0xfd3;
					Wardraft_Combat_FrostUi.Part(this.panel,"Border",__this_00.uiMaterial,0xfd3,&pUStack_90);
					uVar32 = (__this_00.borderTop).b;
					uVar14 = (__this_00.borderTop).r;
					uVar15 = (__this_00.borderTop).g;
					top_00.g = (float)uVar15;
					top_00.r = (float)uVar14;
					top_00.b = (float)uVar32;
					top_00.a = (__this_00.borderTop).a;
					Wardraft_Combat_FrostUi.RoundedBorder(pUStack_90,w,fVar44,__this_00.panelCornerRadius,__this_00.borderWidth, __this_00.borderBottom,top_00,6);
					uVar33 = (__this_00.titleColor).b;
					uVar16 = (__this_00.titleColor).r;
					uVar17 = (__this_00.titleColor).g;
					color.g = (float)uVar17;
					color.r = (float)uVar16;
					size.x = w + -0.1;
					color.b = (float)uVar33;
					color.a = (__this_00.titleColor).a;
					auVar2._4_8_ = 0;
					auVar2._0_4_ = fVar45 + -0.095;
					size.y = 0.12;
					pTVar29 = Wardraft_Combat_DeathScreen.Text(this,"Heading",(UnityEngine_Vector3_o)(auVar2 << 0x20), size,__this_00.headingSize,color,false,pMVar30);
					ppTVar41 = &this.heading;
					*ppTVar41 = pTVar29;
					func_0x026009b8(ppTVar41);
					pTVar29 = *ppTVar41;
					if (pTVar29 != null) {
						(*(pTVar29.klass.vtable)._66_set_text.methodPtr) (pTVar29,__this_00.deathHeading,(pTVar29.klass.vtable)._66_set_text.method);
						Wardraft_Combat_DeathScreenSettings.Style(__this_00,*ppTVar41,true,0);
						if (*ppTVar41 != null) {
							TMPro_TMP_Text.set_enableAutoSizing(*ppTVar41,true);
							if (*ppTVar41 != null) {
								TMPro_TMP_Text.set_fontSizeMax(*ppTVar41,__this_00.headingSize);
								if (*ppTVar41 != null) {
									TMPro_TMP_Text.set_fontSizeMin(*ppTVar41,__this_00.headingSize * 0.5);
									if (*ppTVar41 != null) {
										TMPro_TMP_Text.set_characterSpacing(*ppTVar41,2.0);
										pUVar28 = Wardraft_Combat_FrostUi.Part(*ppUVar40,"SkullDisc",__this_00.uiMaterial,0xfd4, &pUStack_98);
										edge.b = 0.03;
										edge.r = 0.02;
										edge.g = 0.025;
										edge.a = 0.35;
										centre.b = 0.03;
										centre.a = 0.55;
										centre.r = 0.02;
										centre.g = 0.025;
										Wardraft_Combat_FrostUi.Disc(pUStack_98,__this_00.panelSkullSize * 0.72,centre,edge,0x28);
										if ((pUVar28 != null) && (pUVar39 = UnityEngine_Component.get_transform(pUVar28), pUVar39 != null)) {
											fVar44 = fVar45 + -0.205;
											auVar3._4_8_ = 0;
											auVar3._0_4_ = fVar44;
											UnityEngine_Transform.set_localPosition(pUVar39,(UnityEngine_Vector3_o)(auVar3 << 0x20));
											pUVar28 = Wardraft_Combat_FrostUi.Part(*ppUVar40,"SkullRing",__this_00.uiMaterial,0xfd5,&pUStack_a0);
											color_04.b = 1.0;
											color_04.a = 0.22;
											color_04.r = 1.0;
											color_04.g = 1.0;
											Wardraft_Combat_FrostUi.Arc(pUStack_a0,__this_00.panelSkullSize * 0.72,0.0018,1.0,color_04,0x30);
											if ((pUVar28 != null) && (pUVar39 = UnityEngine_Component.get_transform(pUVar28), pUVar39 != null)) {
												auVar4._4_8_ = 0;
												auVar4._0_4_ = fVar44;
												UnityEngine_Transform.set_localPosition(pUVar39,(UnityEngine_Vector3_o)(auVar4 << 0x20));
												pMVar30 = 0xfd7;
												pUVar28 = Wardraft_Combat_FrostUi.Part(this.panel,"Skull",__this_00.uiMaterial,0xfd7,&pUStack_a8);
												ppUVar42 = &this.skull;
												*ppUVar42 = pUVar28;
												func_0x026009b8(ppUVar42,pUVar28);
												color_05.b = 1.0;
												color_05.a = 1.0;
												color_05.r = 1.0;
												color_05.g = 1.0;
												Wardraft_Combat_FrostUi.Quad(pUStack_a8,__this_00.panelSkullSize,__this_00.panelSkullSize, color_05);
												if ((*ppUVar42 != null) && (pUVar39 = UnityEngine_Component.get_transform(*ppUVar42), pUVar39 != null)) {
													auVar5._4_8_ = 0;
													auVar5._0_4_ = fVar44;
													UnityEngine_Transform.set_localPosition(pUVar39,(UnityEngine_Vector3_o)(auVar5 << 0x20));
													Wardraft_Combat_DeathScreen.SetTexture(this,this.skull, __this_00.skullTexture,pMVar30);
													uVar34 = (__this_00.subColor).b;
													uVar18 = (__this_00.subColor).r;
													uVar19 = (__this_00.subColor).g;
													color_00.g = (float)uVar19;
													color_00.r = (float)uVar18;
													size_00.x = w + -0.12;
													color_00.b = (float)uVar34;
													color_00.a = (__this_00.subColor).a;
													auVar6._4_8_ = 0;
													auVar6._0_4_ = fVar45 + -0.3;
													size_00.y = 0.1;
													pTVar29 = Wardraft_Combat_DeathScreen.Text(this,"Cause", (UnityEngine_Vector3_o)(auVar6 << 0x20),size_00, __this_00.causeSize,color_00,true,pMVar30);
													ppTVar41 = &this.title;
													*ppTVar41 = pTVar29;
													func_0x026009b8(ppTVar41,pTVar29);
													if (*ppTVar41 != null) {
														TMPro_TMP_Text.set_enableAutoSizing(*ppTVar41,true);
														if (*ppTVar41 != null) {
															TMPro_TMP_Text.set_fontSizeMax(*ppTVar41,__this_00.causeSize);
															if (*ppTVar41 != null) {
																TMPro_TMP_Text.set_fontSizeMin(*ppTVar41,__this_00.causeSize * 0.6);
																if (*ppTVar41 != null) {
																	TMPro_TMP_Text.set_overflowMode(*ppTVar41,1);
																	pUVar28 = Wardraft_Combat_FrostUi.Part(*ppUVar40,"RingTrack", __this_00.uiMaterial,0xfd4,&pUStack_b0);
																	Wardraft_Combat_FrostUi.Arc(pUStack_b0,__this_00.ringRadius,__this_00.ringThickness,1.0,__this_00.ringTrackColor,0x60);
																	if ((pUVar28 != null) && (pUVar39 = UnityEngine_Component.get_transform(pUVar28), pUVar39 != null)) {
																		fVar44 = fVar45 + -0.47;
																		auVar7._4_8_ = 0;
																		auVar7._0_4_ = fVar44;
																		UnityEngine_Transform.set_localPosition(pUVar39,(UnityEngine_Vector3_o)(auVar7 << 0x20));
																		pMVar30 = 0xfd5;
																		pUVar28 = Wardraft_Combat_FrostUi.Part(this.panel,"Ring", __this_00.uiMaterial,0xfd5,&this.ringMesh);
																		if ((pUVar28 != null) && (pUVar39 = UnityEngine_Component.get_transform(pUVar28), pUVar39 != null)) {
																			auVar8._4_8_ = 0;
																			auVar8._0_4_ = fVar44;
																			UnityEngine_Transform.set_localPosition(pUVar39,(UnityEngine_Vector3_o)(auVar8 << 0x20));
																			uVar35 = (__this_00.ringColor).b;
																			uVar20 = (__this_00.ringColor).r;
																			uVar21 = (__this_00.ringColor).g;
																			color_01.g = (float)uVar21;
																			color_01.r = (float)uVar20;
																			size_01.x = __this_00.ringRadius * 1.7;
																			color_01.b = (float)uVar35;
																			color_01.a = (__this_00.ringColor).a;
																			auVar9._4_8_ = 0;
																			auVar9._0_4_ = fVar44 + 0.026;
																			size_01.y = 0.04;
																			pTVar29 = Wardraft_Combat_DeathScreen.Text(this,"RingLabel", (UnityEngine_Vector3_o)(auVar9 << 0x20), size_01,__this_00.ringLabelSize,color_01, false,pMVar30);
																			ppTVar41 = &this.label;
																			*ppTVar41 = pTVar29;
																			func_0x026009b8(ppTVar41,pTVar29);
																			pTVar29 = *ppTVar41;
																			if (pTVar29 != null) {
																				(*(pTVar29.klass.vtable)._66_set_text.methodPtr) (pTVar29,__this_00.ringLabel, (pTVar29.klass.vtable)._66_set_text.method);
																				if (*ppTVar41 != null) {
																					TMPro_TMP_Text.set_characterSpacing(*ppTVar41,6.0);
																					uVar36 = (__this_00.countdownColor).b;
																					uVar22 = (__this_00.countdownColor).r;
																					uVar23 = (__this_00.countdownColor).g;
																					color_02.g = (float)uVar23;
																					color_02.r = (float)uVar22;
																					size_02.x = __this_00.ringRadius * 1.7;
																					color_02.b = (float)uVar36;
																					color_02.a = (__this_00.countdownColor).a;
																					auVar10._4_8_ = 0;
																					auVar10._0_4_ = fVar44 + -0.016;
																					size_02.y = 0.08;
																					pTVar29 = Wardraft_Combat_DeathScreen.Text(this,"Countdown", (UnityEngine_Vector3_o) (auVar10 << 0x20),size_02, __this_00.ringTimeSize,color_02,false, pMVar30);
																					this.countdown = pTVar29;
																					func_0x026009b8();
																					uVar37 = (__this_00.subColor).b;
																					uVar24 = (__this_00.subColor).r;
																					uVar25 = (__this_00.subColor).g;
																					color_03.g = (float)uVar25;
																					color_03.r = (float)uVar24;
																					size_03.x = w + -0.3;
																					color_03.b = (float)uVar37;
																					color_03.a = (__this_00.subColor).a;
																					auVar11._4_8_ = 0;
																					auVar11._0_4_ = 0.055 - fVar45;
																					size_03.y = 0.05;
																					pTVar29 = Wardraft_Combat_DeathScreen.Text(this,"Footer", (UnityEngine_Vector3_o) (auVar11 << 0x20),size_03, __this_00.footerSize,color_03,false, pMVar30);
																					ppTVar41 = &this.footer;
																					*ppTVar41 = pTVar29;
																					func_0x026009b8(ppTVar41,pTVar29);
																					pTVar29 = *ppTVar41;
																					if (pTVar29 != null) {
																						(*(pTVar29.klass.vtable)._66_set_text.methodPtr) (pTVar29,__this_00.deployingText, (pTVar29.klass.vtable)._66_set_text.method);
																						pTVar29 = *ppTVar41;
																						if (pTVar29 != null) {
																							(*(pTVar29.klass.vtable)._106_ForceMeshUpdate. methodPtr)(pTVar29,0,0, (pTVar29.klass.vtable). _106_ForceMeshUpdate.method);
																							pTVar29 = *ppTVar41;
																							if (pTVar29 != null) {
																								fVar44 = (float)(*(pTVar29.klass.vtable). _84_get_preferredWidth.methodPtr) (pTVar29,(pTVar29.klass. vtable). _84_get_preferredWidth.method);
																								pUVar39 = *ppUVar40;
																								if (w + -0.34 <= fVar44) {
																									fVar44 = w + -0.34;
																								}
																								iVar31 = -1;
																								do {
																									ppSVar1 = &"FooterLineL";
																									if (-1 < iVar31) {
																										ppSVar1 = &"FooterLineR";
																									}
																									name = *ppSVar1;
																									pUVar43 = __this_00.uiMaterial;
																									if ((Wardraft_Combat_FrostUi_TypeInfo._2). cctor_finished == 0) {
																										func_0x02600b6c();
																									}
																									pUVar28 = Wardraft_Combat_FrostUi.Part(pUVar39,name,pUVar43,0xfd6, &pUStack_b8);
																									Wardraft_Combat_FrostUi.Line(pUStack_b8,0.085,0.0022, __this_00.footerLineColor, SUB41((uint)iVar31 >> 0x1f,0),0 < iVar31);
																									if ((pUVar28 == null) || (pUVar39 = UnityEngine_Component.get_transform(pUVar28), pUVar39 == null)) goto LAB_02beadb8;
																									value.x = (fVar44 * 0.5 + 0.025 + 0.0425) * (float)iVar31;
																									value.y = 0.055 - fVar45;
																									value.z = 0.0;
																									UnityEngine_Transform.set_localPosition(pUVar39,value);
																									pUVar39 = *ppUVar40;
																									bVar26 = iVar31 < 0;
																									iVar31 = iVar31 + 2;
																								} while (bVar26);
																								if ((pUVar39 != null) && (pUVar27 = UnityEngine_Component.get_gameObject( pUVar39), pUVar27 != null)) {
																									UnityEngine_GameObject.SetActive(pUVar27,false);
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
				}
			}
		}
		LAB_02beadb8:
		ThrowNullReferenceException();
	}

	public void CollectWarmRenderers(List<Renderer> into)
	{
		ulong *puVar1;
		uint uVar2;
		char cVar3;
		MethodInfo *pMVar4;
		bool bVar5;
		UnityEngine_Renderer_o **ppUVar6;
		System_Object_array *collection;
		System_Collections_Generic_List_Renderer__o *extraout_x1;
		System_Collections_Generic_List_Renderer__o *method_00;
		MethodInfo *method_01;
		UnityEngine_MeshRenderer_o *pUVar7;
		UnityEngine_Renderer_array *pUVar8;
		UnityEngine_Transform_o *x;
		UnityEngine_Object_o *x_00;

		method_00 = into;
		Wardraft_Combat_DeathScreen.Prewarm(this,method_00);
		Wardraft_Combat_DeathScreen.EnsureGreyQuad(this,method_01);
		x = this.panel;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar5 = UnityEngine_Object.op_Inequality(x,null);
		if (bVar5) {
			if ((this.panel == null) || (collection = UnityEngine_Component.GetComponentsInChildren<object>(this.panel,true,  Method_UnityEngine_Component_GetComponentsInChildren<MeshRenderer>__), into == null)) goto LAB_02beb988;
			System_Collections_Generic_List<object>.AddRange(into, collection, Method_System_Collections_Generic_List<Renderer>_AddRange__);
		}
		x_00 = this.greyQuad;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar5 = UnityEngine_Object.op_Inequality(x_00,null);
		pMVar4 = Method_System_Collections_Generic_List<Renderer>_Add__;
		if (!bVar5) {
			return;
		}
		if (into != null) {
			pUVar7 = this.greyQuad;
			pUVar8 = into._items;
			into._version = into._version + 1;
			if (pUVar8 != null) {
				uVar2 = into._size;
				if (uVar2 < (uint)pUVar8.Length) {
					into._size = uVar2 + 1;
					ppUVar6 = pUVar8.m_Items + (int)uVar2;
					*ppUVar6 = pUVar7;
				}
				else {
					uVar2 = into._size;
					FUN_03655e08(into,uVar2 + 1, *(undefined8 *) (*(long *)(*(long *)(*(long *)(*(long *)(*(long *)(pMVar4 + 0x20) + 0xc0) + 0x70) + 0x20) + 0xc0) + 0x78));
					pUVar8 = into._items;
					into._size = uVar2 + 1;
					ppUVar6 = pUVar8.m_Items + (int)uVar2;
					*ppUVar6 = pUVar7;
				}
				if (iRam0000000006032b30 != 0) {
					puVar1 = (ulong *)(((ulong)ppUVar6 >> 0x12 & 0x7fff) * 8 + 0x5e66b08);
					do {
						cVar3 = '\x01';
						bVar5 = (bool)ExclusiveMonitorPass(puVar1,0x10);
						if (bVar5) {
							*puVar1 = *puVar1 | 1L << ((ulong)ppUVar6 >> 0xc & 0x3f);
							cVar3 = ExclusiveMonitorsStatus();
						}
					} while (cVar3 != '\0');
				}
				return;
			}
		}
		LAB_02beb988:
		ThrowNullReferenceException();
	}

	public void Hide()
	{
		bool bVar1;
		Wardraft_Combat_DeathScreenSettings_o *pWVar2;
		UnityEngine_GameObject_o *__this_00;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *method_00;
		UnityEngine_Transform_o *x;
		float fVar3;

		x = this.panel;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Inequality(x,null);
		if (bVar1) {
			UnityEngine_GameObject.SetActive(__this_00,false);
		}
		method_00 = 0x0;
		Wardraft_Combat_DeathScreen.EnsureGreyQuad(this,method_00);
		if ((Wardraft_Combat_DeathScreen_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar2 = Wardraft_Combat_DeathScreenSettings.Get();
		if ((this != null) && (this.greyTarget = 0.0, pWVar2 != null)) {
			if (pWVar2.desaturateFadeOut <= 0.0) {
				fVar3 = 1000.0;
			}
			else {
				fVar3 = pWVar2.desaturation;
				if (pWVar2.desaturation <= 0.01) {
					fVar3 = 0.01;
				}
				fVar3 = fVar3 / pWVar2.desaturateFadeOut;
			}
			if (this != null) {
				this.greySpeed = fVar3;
				return;
			}
		}
		ThrowNullReferenceException();
	}

	public void SetGrey(bool on)
	{
		Wardraft_Combat_DeathScreenSettings_o *pWVar1;
		MethodInfo *method_00;
		MethodInfo *extraout_x1;
		float *pfVar2;
		float fVar3;

		method_00 = (ulong)on;
		Wardraft_Combat_DeathScreen.EnsureGreyQuad(this,method_00);
		if ((Wardraft_Combat_DeathScreen_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar1 = Wardraft_Combat_DeathScreenSettings.Get();
		if (on) {
			if ((pWVar1 == null) || (this == null)) goto LAB_02beb78c;
			this.greyTarget = pWVar1.desaturation;
			pfVar2 = &pWVar1.desaturateFadeIn;
		}
		else {
			if ((this == null) || (this.greyTarget = 0.0, pWVar1 == null)) goto LAB_02beb78c;
			pfVar2 = &pWVar1.desaturateFadeOut;
		}
		if (*pfVar2 <= 0.0) {
			fVar3 = 1000.0;
		}
		else {
			fVar3 = pWVar1.desaturation;
			if (pWVar1.desaturation <= 0.01) {
				fVar3 = 0.01;
			}
			fVar3 = fVar3 / *pfVar2;
		}
		if (this != null) {
			this.greySpeed = fVar3;
			return;
		}
		LAB_02beb78c:
		ThrowNullReferenceException();
	}

	public void PlayWhoosh()
	{
		bool bVar1;
		Wardraft_Combat_DeathScreenSettings_o *pWVar2;
		Wardraft_Audio_SoundSet_o *__this_00;
		UnityEngine_AudioClip_o *value;
		UnityEngine_AudioSource_o *__this_01;
		MethodInfo *extraout_x1;
		MethodInfo *method_00;
		MethodInfo *extraout_x1_00;
		System_Action_AudioSource__SoundSet__o *pSVar3;
		float fVar4;
		float fVar5;

		this._Whooshes_k__BackingField = this._Whooshes_k__BackingField + 1;
		if ((Wardraft_Combat_DeathScreen_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Combat_DeathScreen_TypeInfo,method);
		}
		pWVar2 = Wardraft_Combat_DeathScreenSettings.Get();
		__this_00 = pWVar2.respawnWhoosh;
		method_00 = 0x2;
		if (__this_00 != null) {
			value = Wardraft_Audio_SoundSet.Pick(__this_00,method_00);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar1 = UnityEngine_Object.op_Equality(value,null);
			if (!bVar1) {
				__this_01 = Wardraft_Audio_SfxPool.Next();
				UnityEngine_AudioSource.set_spatialBlend(__this_01,0.0);
				UnityEngine_AudioSource.set_panStereo(__this_01,0.0);
				UnityEngine_AudioSource.set_clip(__this_01,value);
				fVar5 = __this_00.pitch;
				fVar4 = UnityEngine_Random.Range(-__this_00.pitchRandom,__this_00.pitchRandom);
				UnityEngine_AudioSource.set_pitch(__this_01,fVar5 * (fVar4 + 1.0));
				fVar5 = __this_00.volume;
				fVar4 = UnityEngine_Random.Range(0.0,__this_00.volumeRandom);
				fVar4 = fVar5 * 1.0 * (1.0 - fVar4);
				if (1.0 < fVar4) {
					fVar4 = 1.0;
				}
				UnityEngine_AudioSource.set_volume(__this_01,fVar4);
				if ((Wardraft_Audio_AudioMix_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_Audio_AudioMix.Route(__this_01,2);
				UnityEngine_AudioSource.Play(__this_01);
				pSVar3 = Wardraft_Audio_SfxPool.Played;
				if (pSVar3 != null) {
					(*(code *)pSVar3.invoke_impl)(pSVar3.method_code,__this_01,__this_00,pSVar3.method);
					return;
				}
			}
		}
		return;
	}

	private void Update()
	{
		int item;
		int item_00;
		UnityEngine_Color_o c;
		UnityEngine_Color_o c_00;
		bool bVar1;
		uint uVar2;
		Wardraft_Combat_DeathScreenSettings_o *pWVar3;
		Wardraft_Combat_FrostUi_c *pWVar4;
		MethodInfo *pMVar5;
		System_Collections_Generic_List_int__o *__this_00;
		undefined8 *puVar6;
		ulong uVar7;
		System_String_o *pSVar8;
		MethodInfo *method_00;
		MethodInfo *extraout_x1;
		MethodInfo *method_01;
		System_Int32_array *pSVar9;
		long lVar10;
		int *piVar11;
		UnityEngine_Object_o *pUVar12;
		UnityEngine_ILogger_o *pUVar13;
		int iVar14;
		int iVar15;
		float fVar16;
		float fVar17;
		float fVar18;
		float fVar19;
		float fVar20;
		float fVar21;
		undefined8 unaff_d12;
		UnityEngine_Vector2_o p;
		UnityEngine_Vector2_o UVar22;

		fVar20 = this.grey;
		fVar19 = this.greyTarget;
		if (fVar20 != fVar19) {
			fVar21 = this.greySpeed;
			fVar16 = UnityEngine_Time.get_unscaledDeltaTime();
			fVar18 = fVar21 * fVar16;
			fVar17 = fVar18;
			if (fVar19 - fVar20 < 0.0) {
				fVar17 = -(fVar21 * fVar16);
			}
			fVar17 = fVar20 + fVar17;
			if (ABS(fVar19 - fVar20) <= fVar18) {
				fVar17 = fVar19;
			}
			this.grey = fVar17;
			Wardraft_Combat_DeathScreen.ApplyGrey(this,method_00);
			method = extraout_x1;
		}
		bVar1 = Wardraft_Combat_DeathScreen.get_Visible(this,method);
		if (!bVar1) {
			return;
		}
		Wardraft_Combat_DeathScreen.UpdateCountdown(this,method_01);
		pUVar12 = this.ringMesh;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Equality(pUVar12,null);
		if (!bVar1) {
			fVar20 = this.respawnAt;
			fVar19 = fVar20 - this.shownAt;
			if (fVar19 <= 0.01) {
				fVar19 = 0.01;
			}
			fVar17 = UnityEngine_Time.get_time();
			fVar19 = (fVar20 - fVar17) / fVar19;
			if (fVar19 < 0.0) {
				fVar19 = 0.0;
			}
			if (0.0005 <= ABS(fVar19 - this.ringFraction)) {
				this.ringFraction = fVar19;
				pUVar12 = this.ringMesh;
				if ((Wardraft_Combat_DeathScreen_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pWVar3 = Wardraft_Combat_DeathScreenSettings.Get();
				if (pWVar3 != null) {
					fVar20 = pWVar3.ringRadius;
					pWVar3 = Wardraft_Combat_DeathScreenSettings.Get();
					if (pWVar3 != null) {
						fVar17 = pWVar3.ringThickness;
						pWVar3 = Wardraft_Combat_DeathScreenSettings.Get();
						if (pWVar3 != null) {
							c_00 = pWVar3.ringColor;
							c = pWVar3.ringColor;
							if ((Wardraft_Combat_FrostUi_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c(Wardraft_Combat_FrostUi_TypeInfo);
							}
							pWVar4 = Wardraft_Combat_FrostUi_TypeInfo;
							if ((Wardraft_Combat_FrostUi_TypeInfo._2).cctor_finished == 0) {
								pWVar4 = func_0x02600b6c();
							}
							Wardraft_Combat_FrostUi.Begin(pWVar4);
							if ((0.0 <= fVar19) && ((fVar16 = 1.0, 1.0 < fVar19 || (fVar16 = fVar19, 0.0005 < fVar19)))) {
								if ((System_Math_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								iVar15 = -0x80000000;
								if ((float)(int)(fVar16 * 96.0) != INFINITY) {
									iVar15 = (int)(fVar16 * 96.0);
								}
								fVar17 = fVar17 * 0.5;
								fVar19 = fVar20 - fVar17;
								if (iVar15 < 3) {
									iVar15 = 2;
								}
								iVar14 = 0;
								fVar17 = fVar17 + fVar20;
								do {
									func_0x05699b70((90.0 - (fVar16 * 360.0 * (float)iVar14) / (float)iVar15) * 0.017453292,&stack0xffffffffffffffbc,&stack0xffffffffffffffb8);
									fVar20 = (float)((ulong)unaff_d12 >> 0x20);
									UVar22 = UnityEngine_Vector2.zeroVector;
									pWVar4 = Wardraft_Combat_FrostUi_TypeInfo;
									if ((Wardraft_Combat_FrostUi_TypeInfo._2).cctor_finished == 0) {
										pWVar4 = func_0x02600b6c();
									}
									p.x = fVar19 * (float)unaff_d12;
									p.y = fVar19 * fVar20;
									uVar2 = Wardraft_Combat_FrostUi.Add(p,c,UVar22,pWVar4);
									pMVar5 = (ulong)uVar2;
									UVar22.x = fVar17 * (float)unaff_d12;
									UVar22.y = fVar17 * fVar20;
									Wardraft_Combat_FrostUi.Add(UVar22,c_00,UnityEngine_Vector2.zeroVector, pMVar5);
									iVar14 = iVar14 + 1;
								} while (iVar14 <= iVar15);
								iVar14 = 3;
								do {
									if ((Wardraft_Combat_FrostUi_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									pMVar5 = Method_System_Collections_Generic_List<int>_Add__;
									__this_00 = Wardraft_Combat_FrostUi.T;
									if (__this_00 == null) {
		LAB_02bf8a24:
										ThrowNullReferenceException();
									}
									pSVar9 = __this_00._items;
									__this_00._version = __this_00._version + 1;
									if (pSVar9 == null) goto LAB_02bf8a24;
									uVar2 = __this_00._size;
									if (uVar2 < (uint)pSVar9.Length) {
										__this_00._size = uVar2 + 1;
										pSVar9[(int)uVar2] = iVar14 + -3;
									}
									else {
										System_Collections_Generic_List<int>.AddWithResize(__this_00,iVar14 + -3, *(MethodInfo_34F3304 **) (*(long *)(*(long *)(pMVar5 + 0x20) + 0xc0) + 0x70));
										__this_00 = Wardraft_Combat_FrostUi.T;
										if (__this_00 == null) goto LAB_02bf8a24;
									}
									pMVar5 = Method_System_Collections_Generic_List<int>_Add__;
									pSVar9 = __this_00._items;
									__this_00._version = __this_00._version + 1;
									if (pSVar9 == null) goto LAB_02bf8a24;
									uVar2 = __this_00._size;
									item = iVar14 + -1;
									if (uVar2 < (uint)pSVar9.Length) {
										__this_00._size = uVar2 + 1;
										pSVar9[(int)uVar2] = item;
									}
									else {
										System_Collections_Generic_List<int>.AddWithResize(__this_00,item, *(MethodInfo_34F3304 **) (*(long *)(*(long *)(pMVar5 + 0x20) + 0xc0) + 0x70));
										__this_00 = Wardraft_Combat_FrostUi.T;
										if (__this_00 == null) goto LAB_02bf8a24;
									}
									pMVar5 = Method_System_Collections_Generic_List<int>_Add__;
									pSVar9 = __this_00._items;
									__this_00._version = __this_00._version + 1;
									if (pSVar9 == null) goto LAB_02bf8a24;
									uVar2 = __this_00._size;
									item_00 = iVar14 + -2;
									if (uVar2 < (uint)pSVar9.Length) {
										__this_00._size = uVar2 + 1;
										pSVar9[(int)uVar2] = item_00;
									}
									else {
										System_Collections_Generic_List<int>.AddWithResize(__this_00,item_00, *(MethodInfo_34F3304 **) (*(long *)(*(long *)(pMVar5 + 0x20) + 0xc0) + 0x70));
										__this_00 = Wardraft_Combat_FrostUi.T;
										if (__this_00 == null) goto LAB_02bf8a24;
									}
									pMVar5 = Method_System_Collections_Generic_List<int>_Add__;
									pSVar9 = __this_00._items;
									__this_00._version = __this_00._version + 1;
									if (pSVar9 == null) goto LAB_02bf8a24;
									uVar2 = __this_00._size;
									if (uVar2 < (uint)pSVar9.Length) {
										__this_00._size = uVar2 + 1;
										pSVar9[(int)uVar2] = item_00;
									}
									else {
										System_Collections_Generic_List<int>.AddWithResize(__this_00,item_00, *(MethodInfo_34F3304 **) (*(long *)(*(long *)(pMVar5 + 0x20) + 0xc0) + 0x70));
										__this_00 = Wardraft_Combat_FrostUi.T;
										if (__this_00 == null) goto LAB_02bf8a24;
									}
									pMVar5 = Method_System_Collections_Generic_List<int>_Add__;
									pSVar9 = __this_00._items;
									__this_00._version = __this_00._version + 1;
									if (pSVar9 == null) goto LAB_02bf8a24;
									uVar2 = __this_00._size;
									if (uVar2 < (uint)pSVar9.Length) {
										__this_00._size = uVar2 + 1;
										pSVar9[(int)uVar2] = item;
									}
									else {
										System_Collections_Generic_List<int>.AddWithResize(__this_00,item, *(MethodInfo_34F3304 **) (*(long *)(*(long *)(pMVar5 + 0x20) + 0xc0) + 0x70));
										__this_00 = Wardraft_Combat_FrostUi.T;
										if (__this_00 == null) goto LAB_02bf8a24;
									}
									pMVar5 = Method_System_Collections_Generic_List<int>_Add__;
									pSVar9 = __this_00._items;
									__this_00._version = __this_00._version + 1;
									if (pSVar9 == null) goto LAB_02bf8a24;
									uVar2 = __this_00._size;
									if (uVar2 < (uint)pSVar9.Length) {
										__this_00._size = uVar2 + 1;
										pSVar9[(int)uVar2] = iVar14;
									}
									else {
										System_Collections_Generic_List<int>.AddWithResize(__this_00,iVar14, *(MethodInfo_34F3304 **) (*(long *)(*(long *)(pMVar5 + 0x20) + 0xc0) + 0x70));
									}
									iVar15 = iVar15 + -1;
									iVar14 = iVar14 + 2;
								} while (iVar15 != 0);
							}
							if ((Wardraft_Combat_FrostUi_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							UnityEngine_Mesh.Clear(pUVar12);
							if ((Wardraft_Combat_FrostUi_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							UnityEngine_Mesh.SetVertices(pUVar12, Wardraft_Combat_FrostUi.V);
							UnityEngine_Mesh.SetColors(pUVar12, Wardraft_Combat_FrostUi.C);
							UnityEngine_Mesh.SetUVs(pUVar12,0, Wardraft_Combat_FrostUi.U);
							UnityEngine_Mesh.SetUVs(pUVar12,1, Wardraft_Combat_FrostUi.U2);
							UnityEngine_Mesh.SetTriangles(pUVar12, Wardraft_Combat_FrostUi.T,0);
							if (pcRam0000000005e1a6f0 == (code *)0x0) {
								pcRam0000000005e1a6f0 = (code *)func_0x026009d0(&UNK_0116e866 /* constant table: int[] {1953066581, 1735279993, 778399337, 1752393037} */);
							}
							uVar7 = (*pcRam0000000005e1a6f0)(pUVar12);
							if ((uVar7 & 1) != 0) {
								if (pcRam0000000005e1a718 == (code *)0x0) {
									pcRam0000000005e1a718 = (code *)func_0x026009d0(&UNK_01161386 /* constant table: int[] {1953066581, 1735279993, 778399337, 1752393037} */);
								}
								(*pcRam0000000005e1a718)(pUVar12,0);
								return;
							}
							pSVar8 = UnityEngine_Object.get_name(pUVar12);
							pSVar8 = System_String.Format("Not allowed to call RecalculateBounds() on mesh '{0}'",pSVar8);
							if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c(UnityEngine_Debug_TypeInfo);
							}
							if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							pUVar13 = UnityEngine_Debug.s_Logger;
							lVar10 = *(long *)pUVar13;
							uVar7 = (ulong)*(ushort *)(lVar10 + 0x12e);
							if (uVar7 != 0) {
								piVar11 = (int *)(*(long *)(lVar10 + 0xb0) + 8);
								do {
									if (*(UnityEngine_ILogger_c **)(piVar11 + -2) == UnityEngine_ILogger_TypeInfo) {
										puVar6 = (undefined8 *)(lVar10 + (long)(*piVar11 + 3) * 0x10 + 0x138);
										goto LAB_054392a0;
									}
									uVar7 = uVar7 - 1;
									piVar11 = piVar11 + 4;
								} while (uVar7 != 0);
							}
							puVar6 = (undefined8 *)func_0x025e35b8(pUVar13,UnityEngine_ILogger_TypeInfo,3);
		LAB_054392a0:
							(*(code *)*puVar6)(pUVar13,0,pSVar8,puVar6[1]);
							return;
						}
					}
				}
				ThrowNullReferenceException();
			}
		}
		return;
	}

	private void LateUpdate()
	{
		bool bVar1;
		Wardraft_Combat_DeathScreen_c *pWVar2;
		UnityEngine_Transform_o *pUVar3;
		Wardraft_Combat_DeathScreen_o *__this_00;
		Wardraft_Combat_DeathScreenSettings_o *pWVar4;
		MethodInfo *method_00;
		UnityEngine_Vector3_StaticFields *pUVar5;
		UnityEngine_Transform_o *pUVar6;
		float fVar7;
		float fVar8;
		double dVar9;
		undefined4 uVar10;
		float fVar11;
		undefined4 uVar12;
		float fVar13;
		float fVar14;
		float fVar15;
		undefined4 uVar16;
		undefined4 uVar17;
		float fVar18;
		float fVar19;
		UnityEngine_Vector3_o UVar20;
		UnityEngine_Vector3_o UVar21;
		UnityEngine_Vector3_o forward;
		float fStack_30;
		float fStack_2c;

		bVar1 = Wardraft_Combat_DeathScreen.get_Visible(this,method);
		if (!bVar1) {
			return;
		}
		pWVar2 = Wardraft_Combat_DeathScreen_TypeInfo;
		if ((Wardraft_Combat_DeathScreen_TypeInfo._2).cctor_finished == 0) {
			pWVar2 = func_0x02600b6c();
		}
		pUVar3 = Wardraft_Combat_DeathScreen.Cam(pWVar2);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar1 = UnityEngine_Object.op_Equality(pUVar3,null);
		if (bVar1) {
			return;
		}
		if (pUVar3 != null) {
			UVar20 = UnityEngine_Transform.get_forward(pUVar3);
			UVar20 = Wardraft_Combat_DeathScreen.Flatten(__this_00,UVar20,method_00);
			fVar8 = UVar20.z;
			fVar18 = UVar20.y;
			fVar15 = UVar20.x;
			fVar11 = (this.followDir).x;
			fVar13 = (this.followDir).y;
			fVar14 = (this.followDir).z;
			if ((System_Math_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			fVar7 = SQRT((fVar8 * fVar8 + fVar15 * fVar15 + fVar18 * fVar18) * (fVar14 * fVar14 + fVar11 * fVar11 + fVar13 * fVar13));
			fVar19 = 0.0;
			if (1e-15 <= fVar7) {
				fVar7 = (fVar8 * fVar14 + fVar15 * fVar11 + fVar18 * fVar13) / fVar7;
				if (fVar7 < -1.0) {
					fVar7 = -1.0;
				}
				if ((System_Math_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				dVar9 = (double)FUN_05699c10((double)fVar7);
				fVar19 = (float)dVar9 * 57.29578;
			}
			if ((Wardraft_Combat_DeathScreen_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar4 = Wardraft_Combat_DeathScreenSettings.Get();
			if (pWVar4 != null) {
				if (fVar19 <= pWVar4.followDeadZone) {
		LAB_02beb68c:
					pWVar2 = Wardraft_Combat_DeathScreen_TypeInfo;
					if ((Wardraft_Combat_DeathScreen_TypeInfo._2).cctor_finished == 0) {
						pWVar2 = func_0x02600b6c();
					}
					pUVar3 = Wardraft_Combat_DeathScreen.Cam(pWVar2);
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(UnityEngine_Object_TypeInfo);
					}
					bVar1 = UnityEngine_Object.op_Equality(pUVar3,null);
					if (!bVar1) {
						pUVar6 = this.panel;
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar1 = UnityEngine_Object.op_Equality(pUVar6,null);
						if (!bVar1) {
							if ((Wardraft_Combat_DeathScreen_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							pWVar4 = Wardraft_Combat_DeathScreenSettings.Get();
							if (pUVar3 != null) {
								UVar20 = UnityEngine_Transform.get_position(pUVar3);
								if (pWVar4 != null) {
									fVar15 = (this.followDir).z;
									uVar16 = (this.followDir).x;
									uVar17 = (this.followDir).y;
									fVar18 = pWVar4.distance;
									fVar8 = pWVar4.dropBelowEyes;
									pUVar6 = this.panel;
									pUVar5 = UnityEngine_Vector3_TypeInfo.static_fields;
									uVar10 = (pUVar5.upVector).x;
									uVar12 = (pUVar5.upVector).y;
									fVar14 = (pUVar5.upVector).z;
									fVar11 = (UVar20.x + (float)uVar16 * fVar18) - (float)uVar10 * fVar8;
									fVar13 = (UVar20.y + (float)uVar17 * fVar18) - (float)uVar12 * fVar8;
									UVar21 = UnityEngine_Transform.get_position(pUVar3);
									forward.y = fVar13 - UVar21.y;
									forward.x = fVar11 - UVar21.x;
									forward.z = ((UVar20.z + fVar15 * fVar18) - fVar14 * fVar8) - UVar21.z;
									UnityEngine_Quaternion.LookRotation(forward,UnityEngine_Vector3.upVector);
									if (pUVar6 != null) {
										_fStack_30 = CONCAT44(fVar13,fVar11);
										if (pcRam0000000005e1b380 == (code *)0x0) {
											pcRam0000000005e1b380 = (code *)func_0x026009d0(&UNK_011749d7 /* constant table: int[] {1953066581, 1735279993, 778399337, 1851880020} */,0);
										}
										(*pcRam0000000005e1b380)(pUVar6,&fStack_30,&stack0xffffffffffffffc0);
										return;
									}
								}
							}
							ThrowNullReferenceException();
						}
					}
					return;
				}
				if ((Wardraft_Combat_DeathScreen_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pWVar4 = Wardraft_Combat_DeathScreenSettings.Get();
				if (pWVar4 != null) {
					fVar18 = pWVar4.followRate;
					fVar15 = UnityEngine_Time.get_unscaledDeltaTime();
					pWVar4 = Wardraft_Combat_DeathScreenSettings.Get();
					if (pWVar4 != null) {
						fVar15 = (float)func_0x05699b80(fVar15 * -fVar18 * (fVar19 / pWVar4.followDeadZone));
						UVar20 = UnityEngine_Vector3.Slerp(this.followDir,UVar20,1.0 - fVar15);
						fVar8 = UVar20.z;
						fVar18 = UVar20.y;
						fVar15 = UVar20.x;
						if ((System_Math_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						fVar11 = SQRT(fVar8 * fVar8 + fVar15 * fVar15 + fVar18 * fVar18);
						if (fVar11 <= 1e-05) {
							pUVar5 = UnityEngine_Vector3_TypeInfo.static_fields;
							fVar15 = (pUVar5.zeroVector).x;
							fVar18 = (pUVar5.zeroVector).y;
							fVar8 = (pUVar5.zeroVector).z;
						}
						else {
							fVar15 = fVar15 / fVar11;
							fVar18 = fVar18 / fVar11;
							fVar8 = fVar8 / fVar11;
						}
						(this.followDir).x = fVar15;
						(this.followDir).y = fVar18;
						(this.followDir).z = fVar8;
						goto LAB_02beb68c;
					}
				}
			}
		}
		ThrowNullReferenceException();
	}

	[BeforeRenderOrder(2060)]
	private void OnBeforeRender()
	{
		bool bVar1;
		Wardraft_Combat_DeathScreen_c *method_00;
		UnityEngine_Transform_o *__this_00;
		Wardraft_Combat_DeathScreenSettings_o *pWVar2;
		UnityEngine_Vector3_StaticFields *pUVar3;
		UnityEngine_Transform_o *pUVar4;
		float fVar5;
		undefined4 uVar6;
		float fVar7;
		undefined4 uVar8;
		float fVar9;
		float fVar10;
		float fVar11;
		undefined4 uVar12;
		undefined4 uVar13;
		float fVar14;
		UnityEngine_Vector3_o UVar15;
		UnityEngine_Vector3_o UVar16;
		UnityEngine_Vector3_o forward;
		float fStack_30;
		float fStack_2c;

		bVar1 = Wardraft_Combat_DeathScreen.get_Visible(this,method);
		if (!bVar1) {
			return;
		}
		method_00 = Wardraft_Combat_DeathScreen_TypeInfo;
		if ((Wardraft_Combat_DeathScreen_TypeInfo._2).cctor_finished == 0) {
			method_00 = func_0x02600b6c();
		}
		__this_00 = Wardraft_Combat_DeathScreen.Cam(method_00);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar1 = UnityEngine_Object.op_Equality(__this_00,null);
		if (!bVar1) {
			pUVar4 = this.panel;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Equality(pUVar4,null);
			if (!bVar1) {
				if ((Wardraft_Combat_DeathScreen_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pWVar2 = Wardraft_Combat_DeathScreenSettings.Get();
				if (__this_00 != null) {
					UVar15 = UnityEngine_Transform.get_position(__this_00);
					if (pWVar2 != null) {
						fVar11 = (this.followDir).z;
						uVar12 = (this.followDir).x;
						uVar13 = (this.followDir).y;
						fVar14 = pWVar2.distance;
						fVar5 = pWVar2.dropBelowEyes;
						pUVar4 = this.panel;
						pUVar3 = UnityEngine_Vector3_TypeInfo.static_fields;
						uVar6 = (pUVar3.upVector).x;
						uVar8 = (pUVar3.upVector).y;
						fVar10 = (pUVar3.upVector).z;
						fVar7 = (UVar15.x + (float)uVar12 * fVar14) - (float)uVar6 * fVar5;
						fVar9 = (UVar15.y + (float)uVar13 * fVar14) - (float)uVar8 * fVar5;
						UVar16 = UnityEngine_Transform.get_position(__this_00);
						forward.y = fVar9 - UVar16.y;
						forward.x = fVar7 - UVar16.x;
						forward.z = ((UVar15.z + fVar11 * fVar14) - fVar10 * fVar5) - UVar16.z;
						UnityEngine_Quaternion.LookRotation(forward,UnityEngine_Vector3.upVector);
						if (pUVar4 != null) {
							_fStack_30 = CONCAT44(fVar9,fVar7);
							if (pcRam0000000005e1b380 == (code *)0x0) {
								pcRam0000000005e1b380 = (code *)func_0x026009d0(&UNK_011749d7 /* constant table: int[] {1953066581, 1735279993, 778399337, 1851880020} */,0);
							}
							(*pcRam0000000005e1b380)(pUVar4,&fStack_30,&stack0xffffffffffffffc0);
							return;
						}
					}
				}
				ThrowNullReferenceException();
			}
		}
		return;
	}

	private void UpdateCountdown()
	{
		uint uVar1;
		uint uVar2;
		System_String_o *pSVar3;
		System_String_o *str2;
		Wardraft_Combat_DeathScreenSettings_o *pWVar4;
		TMPro_TextMeshPro_o *pTVar5;
		float fVar6;
		float fVar7;
		int iStack_34;

		fVar7 = this.respawnAt;
		fVar6 = UnityEngine_Time.get_time();
		fVar7 = fVar7 - fVar6;
		if ((System_Math_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		uVar2 = 0x80000000;
		if ((float)(int)fVar7 != INFINITY) {
			uVar2 = (int)fVar7;
		}
		uVar1 = uVar2 & ((int)uVar2 >> 0x1f ^ 0xffffffffU);
		if (uVar1 != this.shownNumber) {
			if ((int)uVar1 < 1) {
				uVar2 = 1;
			}
			pTVar5 = this.countdown;
			iStack_34 = (int)uVar2 / 0x3c;
			this.shownNumber = uVar1;
			pSVar3 = System_Int32.ToString((int)&iStack_34);
			iStack_34 = (int)uVar2 % 0x3c;
			str2 = System_Int32.ToString((int)&iStack_34,"00");
			pSVar3 = System_String.Concat(pSVar3,":",str2);
			if (pTVar5 == null) {
		LAB_02beb36c:
				ThrowNullReferenceException();
			}
			(*(pTVar5.klass.vtable)._66_set_text.methodPtr) (pTVar5,pSVar3,(pTVar5.klass.vtable)._66_set_text.method);
			if (0 < (int)uVar1) {
				iStack_34 = this._Ticks_k__BackingField;
				this._Ticks_k__BackingField = iStack_34 + 1;
				if ((Wardraft_Combat_DeathScreen_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pWVar4 = Wardraft_Combat_DeathScreenSettings.Get();
				if (pWVar4 == null) goto LAB_02beb36c;
				Wardraft_Audio_SfxPool.Play2D(pWVar4.tick,1.0,2);
			}
		}
		return;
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

	private Vector3 Flatten(Vector3 forward)
	{
		Wardraft_Combat_DeathScreenSettings_o *pWVar1;
		MethodInfo *extraout_x1;
		UnityEngine_Vector3_StaticFields *pUVar2;
		float fVar3;
		float fVar4;
		float fVar5;
		float fVar6;
		float fVar7;
		float fVar8;
		float fVar9;
		float fVar10;
		float fVar11;
		float fVar12;
		float fVar13;
		UnityEngine_Vector3_o UVar14;
		UnityEngine_Quaternion_o UVar15;
		UnityEngine_Vector3_o axis;

		fVar7 = forward.z;
		fVar5 = forward.y;
		fVar4 = forward.x;
		if ((Wardraft_Combat_DeathScreen_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Combat_DeathScreen_TypeInfo,method);
		}
		pWVar1 = Wardraft_Combat_DeathScreenSettings.Get();
		if (pWVar1 != null) {
			fVar13 = pWVar1.maxPitch;
			pUVar2 = UnityEngine_Vector3_TypeInfo.static_fields;
			fVar12 = (pUVar2.upVector).x;
			fVar10 = (pUVar2.upVector).y;
			fVar8 = (pUVar2.upVector).z;
			fVar3 = fVar8 * fVar8 + fVar12 * fVar12 + fVar10 * fVar10;
			fVar9 = fVar4;
			fVar11 = fVar5;
			fVar6 = fVar7;
			if (UnityEngine_Mathf.Epsilon <= fVar3) {
				fVar6 = fVar7 * fVar8 + fVar4 * fVar12 + fVar5 * fVar10;
				fVar9 = fVar4 - (fVar12 * fVar6) / fVar3;
				fVar11 = fVar5 - (fVar10 * fVar6) / fVar3;
				fVar6 = fVar7 - (fVar8 * fVar6) / fVar3;
			}
			if (fVar9 * fVar9 + fVar11 * fVar11 + fVar6 * fVar6 < 0.0001) {
				pUVar2 = UnityEngine_Vector3_TypeInfo.static_fields;
				fVar9 = (pUVar2.forwardVector).x;
				fVar11 = (pUVar2.forwardVector).y;
				fVar6 = (pUVar2.forwardVector).z;
			}
			if ((System_Math_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			fVar8 = SQRT(fVar6 * fVar6 + fVar9 * fVar9 + fVar11 * fVar11);
			if (fVar8 <= 1e-05) {
				pUVar2 = UnityEngine_Vector3_TypeInfo.static_fields;
				fVar9 = (pUVar2.zeroVector).x;
				fVar11 = (pUVar2.zeroVector).y;
				fVar6 = (pUVar2.zeroVector).z;
			}
			else {
				fVar9 = fVar9 / fVar8;
				fVar11 = fVar11 / fVar8;
				fVar6 = fVar6 / fVar8;
			}
			fVar4 = (float)func_0x0290275c(fVar9,fVar11,fVar6,fVar4,fVar5,fVar7,0);
			fVar5 = fVar13;
			if (fVar4 <= fVar13) {
				fVar5 = fVar4;
			}
			pUVar2 = UnityEngine_Vector3_TypeInfo.static_fields;
			if (fVar4 < -fVar13) {
				fVar5 = -fVar13;
			}
			fVar7 = (pUVar2.upVector).x;
			fVar13 = (pUVar2.upVector).y;
			fVar4 = (pUVar2.upVector).z;
			axis.x = fVar6 * fVar13 - fVar11 * fVar4;
			axis.y = fVar9 * fVar4 - fVar6 * fVar7;
			axis.z = fVar11 * fVar7 - fVar9 * fVar13;
			UVar15 = UnityEngine_Quaternion.AngleAxis(fVar5,axis);
			fVar13 = UVar15.w;
			fVar7 = UVar15.z;
			fVar5 = UVar15.y;
			fVar4 = UVar15.x;
			fVar10 = fVar5 + fVar5;
			fVar12 = fVar7 + fVar7;
			fVar3 = fVar4 * (fVar4 + fVar4);
			fVar8 = fVar13 * (fVar4 + fVar4);
			UVar14.x = fVar6 * (fVar4 * fVar12 + fVar13 * fVar10) + fVar11 * (fVar4 * fVar10 - fVar13 * fVar12) + fVar9 * (1.0 - (fVar5 * fVar10 + fVar7 * fVar12));
			UVar14.y = fVar6 * (fVar5 * fVar12 - fVar8) + fVar9 * (fVar4 * fVar10 + fVar13 * fVar12) + fVar11 * (1.0 - (fVar3 + fVar7 * fVar12));
			UVar14.z = fVar9 * (fVar4 * fVar12 - fVar13 * fVar10) + fVar11 * (fVar5 * fVar12 + fVar8) + fVar6 * (1.0 - (fVar3 + fVar5 * fVar10));
			return UVar14;
		}
		ThrowNullReferenceException();
	}

	private void Follow(bool snap)
	{
		bool bVar1;
		Wardraft_Combat_DeathScreen_c *pWVar2;
		UnityEngine_Transform_o *pUVar3;
		Wardraft_Combat_DeathScreen_o *__this_00;
		Wardraft_Combat_DeathScreenSettings_o *pWVar4;
		MethodInfo *method_00;
		UnityEngine_Vector3_StaticFields *pUVar5;
		UnityEngine_Transform_o *pUVar6;
		float fVar7;
		float fVar8;
		double dVar9;
		undefined4 uVar10;
		undefined4 uVar11;
		float fVar12;
		float fVar13;
		undefined4 uVar14;
		undefined4 uVar15;
		float fVar16;
		float fVar17;
		float fVar18;
		float fVar19;
		UnityEngine_Vector3_o UVar20;
		UnityEngine_Vector3_o UVar21;
		UnityEngine_Vector3_o forward;

		pWVar2 = Wardraft_Combat_DeathScreen_TypeInfo;
		if ((Wardraft_Combat_DeathScreen_TypeInfo._2).cctor_finished == 0) {
			pWVar2 = func_0x02600b6c();
		}
		pUVar3 = Wardraft_Combat_DeathScreen.Cam(pWVar2);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar1 = UnityEngine_Object.op_Equality(pUVar3,null);
		if (bVar1) {
			return;
		}
		if (pUVar3 != null) {
			UVar20 = UnityEngine_Transform.get_forward(pUVar3);
			UVar20 = Wardraft_Combat_DeathScreen.Flatten(__this_00,UVar20,method_00);
			fVar8 = UVar20.z;
			fVar16 = UVar20.y;
			fVar13 = UVar20.x;
			if (snap) {
				(this.followDir).x = fVar13;
				(this.followDir).y = fVar16;
				(this.followDir).z = fVar8;
		LAB_02beb68c:
				pWVar2 = Wardraft_Combat_DeathScreen_TypeInfo;
				if ((Wardraft_Combat_DeathScreen_TypeInfo._2).cctor_finished == 0) {
					pWVar2 = func_0x02600b6c();
				}
				pUVar3 = Wardraft_Combat_DeathScreen.Cam(pWVar2);
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Object_TypeInfo);
				}
				bVar1 = UnityEngine_Object.op_Equality(pUVar3,null);
				if (!bVar1) {
					pUVar6 = this.panel;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar1 = UnityEngine_Object.op_Equality(pUVar6,null);
					if (!bVar1) {
						if ((Wardraft_Combat_DeathScreen_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pWVar4 = Wardraft_Combat_DeathScreenSettings.Get();
						if (pUVar3 != null) {
							UVar20 = UnityEngine_Transform.get_position(pUVar3);
							if (pWVar4 != null) {
								fVar13 = (this.followDir).z;
								uVar14 = (this.followDir).x;
								uVar15 = (this.followDir).y;
								fVar16 = pWVar4.distance;
								fVar8 = pWVar4.dropBelowEyes;
								pUVar6 = this.panel;
								pUVar5 = UnityEngine_Vector3_TypeInfo.static_fields;
								uVar10 = (pUVar5.upVector).x;
								uVar11 = (pUVar5.upVector).y;
								fVar12 = (pUVar5.upVector).z;
								UVar21 = UnityEngine_Transform.get_position(pUVar3);
								forward.y = ((UVar20.y + (float)uVar15 * fVar16) - (float)uVar11 * fVar8) - UVar21.y;
								forward.x = ((UVar20.x + (float)uVar14 * fVar16) - (float)uVar10 * fVar8) - UVar21.x;
								forward.z = ((UVar20.z + fVar13 * fVar16) - fVar12 * fVar8) - UVar21.z;
								UnityEngine_Quaternion.LookRotation(forward,UnityEngine_Vector3.upVector);
								if (pUVar6 != null) {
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
			fVar12 = (this.followDir).x;
			fVar18 = (this.followDir).y;
			fVar19 = (this.followDir).z;
			if ((System_Math_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			fVar7 = SQRT((fVar8 * fVar8 + fVar13 * fVar13 + fVar16 * fVar16) * (fVar19 * fVar19 + fVar12 * fVar12 + fVar18 * fVar18));
			fVar17 = 0.0;
			if (1e-15 <= fVar7) {
				fVar7 = (fVar8 * fVar19 + fVar13 * fVar12 + fVar16 * fVar18) / fVar7;
				if (fVar7 < -1.0) {
					fVar7 = -1.0;
				}
				if ((System_Math_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				dVar9 = (double)FUN_05699c10((double)fVar7);
				fVar17 = (float)dVar9 * 57.29578;
			}
			if ((Wardraft_Combat_DeathScreen_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar4 = Wardraft_Combat_DeathScreenSettings.Get();
			if (pWVar4 != null) {
				if (fVar17 <= pWVar4.followDeadZone) goto LAB_02beb68c;
				if ((Wardraft_Combat_DeathScreen_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pWVar4 = Wardraft_Combat_DeathScreenSettings.Get();
				if (pWVar4 != null) {
					fVar16 = pWVar4.followRate;
					fVar13 = UnityEngine_Time.get_unscaledDeltaTime();
					pWVar4 = Wardraft_Combat_DeathScreenSettings.Get();
					if (pWVar4 != null) {
						fVar13 = (float)func_0x05699b80(fVar13 * -fVar16 * (fVar17 / pWVar4.followDeadZone));
						UVar20 = UnityEngine_Vector3.Slerp(this.followDir,UVar20,1.0 - fVar13);
						fVar8 = UVar20.z;
						fVar16 = UVar20.y;
						fVar13 = UVar20.x;
						if ((System_Math_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						fVar12 = SQRT(fVar8 * fVar8 + fVar13 * fVar13 + fVar16 * fVar16);
						if (fVar12 <= 1e-05) {
							pUVar5 = UnityEngine_Vector3_TypeInfo.static_fields;
							fVar13 = (pUVar5.zeroVector).x;
							fVar16 = (pUVar5.zeroVector).y;
							fVar8 = (pUVar5.zeroVector).z;
						}
						else {
							fVar13 = fVar13 / fVar12;
							fVar16 = fVar16 / fVar12;
							fVar8 = fVar8 / fVar12;
						}
						(this.followDir).x = fVar13;
						(this.followDir).y = fVar16;
						(this.followDir).z = fVar8;
						goto LAB_02beb68c;
					}
				}
			}
		}
		ThrowNullReferenceException();
	}

	private void Place()
	{
		bool bVar1;
		Wardraft_Combat_DeathScreen_c *method_00;
		UnityEngine_Transform_o *__this_00;
		Wardraft_Combat_DeathScreenSettings_o *pWVar2;
		MethodInfo *extraout_x1;
		UnityEngine_Vector3_StaticFields *pUVar3;
		UnityEngine_Transform_o *pUVar4;
		float fVar5;
		undefined4 uVar6;
		undefined4 uVar7;
		float fVar8;
		float fVar9;
		undefined4 uVar10;
		undefined4 uVar11;
		float fVar12;
		UnityEngine_Vector3_o UVar13;
		UnityEngine_Vector3_o UVar14;
		UnityEngine_Vector3_o forward;

		method_00 = Wardraft_Combat_DeathScreen_TypeInfo;
		if ((Wardraft_Combat_DeathScreen_TypeInfo._2).cctor_finished == 0) {
			method_00 =  func_0x02600b6c(Wardraft_Combat_DeathScreen_TypeInfo,method);
		}
		__this_00 = Wardraft_Combat_DeathScreen.Cam(method_00);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar1 = UnityEngine_Object.op_Equality(__this_00,null);
		if (!bVar1) {
			pUVar4 = this.panel;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Equality(pUVar4,null);
			if (!bVar1) {
				if ((Wardraft_Combat_DeathScreen_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pWVar2 = Wardraft_Combat_DeathScreenSettings.Get();
				if (__this_00 != null) {
					UVar13 = UnityEngine_Transform.get_position(__this_00);
					if (pWVar2 != null) {
						fVar9 = (this.followDir).z;
						uVar10 = (this.followDir).x;
						uVar11 = (this.followDir).y;
						fVar12 = pWVar2.distance;
						fVar5 = pWVar2.dropBelowEyes;
						pUVar4 = this.panel;
						pUVar3 = UnityEngine_Vector3_TypeInfo.static_fields;
						uVar6 = (pUVar3.upVector).x;
						uVar7 = (pUVar3.upVector).y;
						fVar8 = (pUVar3.upVector).z;
						UVar14 = UnityEngine_Transform.get_position(__this_00);
						forward.y = ((UVar13.y + (float)uVar11 * fVar12) - (float)uVar7 * fVar5) - UVar14.y;
						forward.x = ((UVar13.x + (float)uVar10 * fVar12) - (float)uVar6 * fVar5) - UVar14.x;
						forward.z = ((UVar13.z + fVar9 * fVar12) - fVar8 * fVar5) - UVar14.z;
						UnityEngine_Quaternion.LookRotation(forward,UnityEngine_Vector3.upVector);
						if (pUVar4 != null) {
							if (pcRam0000000005e1b380 == (code *)0x0) {
								pcRam0000000005e1b380 = (code *)func_0x026009d0(&UNK_011749d7 /* constant table: int[] {1953066581, 1735279993, 778399337, 1851880020} */,0);
							}
							(*pcRam0000000005e1b380)(pUVar4,&stack0xffffffffffffffd0,&stack0xffffffffffffffc0);
							return;
						}
					}
				}
				ThrowNullReferenceException();
			}
		}
		return;
	}

	private void EnsureGreyQuad()
	{
		float fVar1;
		undefined1 auVar2 [12];
		bool bVar3;
		UnityEngine_Camera_o *__this_00;
		Wardraft_Combat_DeathScreenSettings_o *pWVar4;
		UnityEngine_Object_o *__this_01;
		UnityEngine_Object_o *obj;
		UnityEngine_Transform_o *pUVar5;
		UnityEngine_Transform_o *parent;
		UnityEngine_MeshRenderer_o *pUVar6;
		UnityEngine_Material_o *__this_02;
		MethodInfo *extraout_x1;
		UnityEngine_MeshRenderer_o **ppUVar7;
		UnityEngine_Object_o *pUVar8;
		UnityEngine_Material_o **ppUVar9;
		float fVar10;
		UnityEngine_Vector3_o value;

		ppUVar7 = &this.greyQuad;
		pUVar8 = *ppUVar7;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar3 = UnityEngine_Object.op_Inequality(pUVar8,null);
		if (!bVar3) {
			__this_00 = UnityEngine_Camera.get_main();
			if ((Wardraft_Combat_DeathScreen_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Combat_DeathScreen_TypeInfo);
			}
			pWVar4 = Wardraft_Combat_DeathScreenSettings.Get();
			if (pWVar4 == null) {
		LAB_02bebcf0:
				ThrowNullReferenceException();
			}
			pUVar8 = pWVar4.desaturateMaterial;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar3 = UnityEngine_Object.op_Equality(__this_00,null);
			if (!bVar3) {
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar3 = UnityEngine_Object.op_Equality(pUVar8,null);
				if (!bVar3) {
					__this_01 =  UnityEngine_GameObject.CreatePrimitive(5);
					if (__this_01 != null) {
						UnityEngine_Object.set_name(__this_01,"[DeathGrey]");
						obj =  UnityEngine_GameObject.GetComponent<object>(__this_01,  Method_UnityEngine_GameObject_GetComponent<Collider>__);
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(UnityEngine_Object_TypeInfo);
						}
						UnityEngine_Object.Destroy(obj);
						pUVar5 = UnityEngine_GameObject.get_transform(__this_01);
						if ((__this_00 != null) && (parent = UnityEngine_Component.get_transform(__this_00), pUVar5 != null)) {
							UnityEngine_Transform.SetParent(pUVar5,parent,false);
							fVar10 = UnityEngine_Camera.get_nearClipPlane(__this_00);
							pUVar5 = UnityEngine_GameObject.get_transform(__this_01);
							if (pUVar5 != null) {
								fVar1 = fVar10 * 3.2;
								if (fVar10 * 3.2 <= 0.055) {
									fVar1 = 0.055;
								}
								auVar2._4_8_ = 0;
								auVar2._0_4_ = fVar1;
								UnityEngine_Transform.set_localPosition(pUVar5,(UnityEngine_Vector3_o)(auVar2 << 0x40));
								pUVar5 = UnityEngine_GameObject.get_transform(__this_01);
								if (pUVar5 != null) {
									UnityEngine_Transform.set_localRotation(pUVar5,UnityEngine_Quaternion.identityQuaternion);
									pUVar5 = UnityEngine_GameObject.get_transform(__this_01);
									if (pUVar5 != null) {
										value.x = fVar1 * 6.0;
										value.y = value.x;
										value.z = 1.0;
										UnityEngine_Transform.set_localScale(pUVar5,value);
										pUVar6 =  UnityEngine_GameObject.GetComponent<object>(__this_01,  Method_UnityEngine_GameObject_GetComponent<MeshRenderer>__);
										this.greyQuad = pUVar6;
										func_0x026009b8(ppUVar7,pUVar6);
										__this_02 =  func_0x02600c80(UnityEngine_Material_TypeInfo);
										UnityEngine_Material.ctor(__this_02,pUVar8);
										ppUVar9 = &this.greyMaterial;
										*ppUVar9 = __this_02;
										func_0x026009b8(ppUVar9,__this_02);
										if (this.greyQuad != null) {
											UnityEngine_Renderer.set_sharedMaterial(this.greyQuad,*ppUVar9);
											if (*ppUVar7 != null) {
												UnityEngine_Renderer.set_shadowCastingMode(*ppUVar7,0);
												if (*ppUVar7 != null) {
													UnityEngine_Renderer.set_receiveShadows(*ppUVar7,false);
													pUVar6 = *ppUVar7;
													if (pUVar6 != null) {
														if (pcRam0000000005e1a1e8 == (code *)0x0) {
															pcRam0000000005e1a1e8 = (code *)func_0x026009d0(&UNK_0117476c /* constant table: int[] {1953066581, 1735279993, 778399337, 1684956498} */);
														}
														(*pcRam0000000005e1a1e8)(pUVar6,0);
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
					goto LAB_02bebcf0;
				}
			}
		}
		return;
	}

	private void ApplyGrey()
	{
		int iVar1;
		bool bVar2;
		MethodInfo *extraout_x1;
		UnityEngine_Object_o *x;
		UnityEngine_Material_o *pUVar3;
		float fVar4;

		x = this.greyQuad;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar2 = UnityEngine_Object.op_Equality(x,null);
		if (bVar2) {
			return;
		}
		if (this.greyQuad != null) {
			fVar4 = this.grey;
			bVar2 = UnityEngine_Renderer.get_enabled(this.greyQuad);
			if (0.001 < fVar4 != bVar2) {
				if (this.greyQuad == null) goto LAB_02bebfa8;
				UnityEngine_Renderer.set_enabled(this.greyQuad,0.001 < fVar4);
			}
			if (fVar4 <= 0.001) {
				return;
			}
			pUVar3 = this.greyMaterial;
			if ((Wardraft_Combat_DeathScreen_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if (pUVar3 != null) {
				fVar4 = this.grey;
				iVar1 = Wardraft_Combat_DeathScreen.AmountId;
				if (pcRam0000000005e1a4b8 == (code *)0x0) {
					pcRam0000000005e1a4b8 = (code *)func_0x026009d0(&UNK_01169562 /* constant table: int[] {1953066581, 1735279993, 778399337, 1702125901} */);
				}
				(*pcRam0000000005e1a4b8)(fVar4,pUVar3,iVar1);
				return;
			}
		}
		LAB_02bebfa8:
		ThrowNullReferenceException();
	}

	private void Build()
	{
		bool bVar1;
		System_String_o **ppSVar2;
		undefined1 auVar3 [12];
		undefined1 auVar4 [12];
		undefined1 auVar5 [12];
		undefined1 auVar6 [12];
		undefined1 auVar7 [12];
		undefined1 auVar8 [12];
		undefined1 auVar9 [12];
		undefined1 auVar10 [12];
		undefined1 auVar11 [12];
		undefined1 auVar12 [12];
		UnityEngine_Color_o top;
		UnityEngine_Color_o top_00;
		UnityEngine_Color_o color;
		UnityEngine_Color_o edge;
		UnityEngine_Color_o color_00;
		UnityEngine_Color_o color_01;
		UnityEngine_Color_o color_02;
		UnityEngine_Color_o color_03;
		undefined4 uVar13;
		undefined4 uVar14;
		undefined4 uVar15;
		undefined4 uVar16;
		undefined4 uVar17;
		undefined4 uVar18;
		undefined4 uVar19;
		undefined4 uVar20;
		undefined4 uVar21;
		undefined4 uVar22;
		undefined4 uVar23;
		undefined4 uVar24;
		undefined4 uVar25;
		undefined4 uVar26;
		Wardraft_Combat_DeathScreenSettings_o *__this_00;
		UnityEngine_GameObject_o *pUVar27;
		UnityEngine_Transform_o *pUVar28;
		UnityEngine_MeshRenderer_o *pUVar29;
		TMPro_TextMeshPro_o *pTVar30;
		MethodInfo *extraout_x1;
		MethodInfo *pMVar31;
		int iVar32;
		undefined4 uVar33;
		undefined4 uVar34;
		undefined4 uVar35;
		undefined4 uVar36;
		undefined4 uVar37;
		undefined4 uVar38;
		undefined4 uVar39;
		UnityEngine_Transform_o **ppUVar40;
		UnityEngine_Transform_o *__this_01;
		TMPro_TextMeshPro_o **ppTVar41;
		UnityEngine_MeshRenderer_o **ppUVar42;
		System_String_o *name;
		UnityEngine_Material_o *pUVar43;
		float w;
		float fVar44;
		float fVar45;
		UnityEngine_Vector3_o value;
		UnityEngine_Color_o color_04;
		UnityEngine_Vector2_o size;
		UnityEngine_Vector2_o size_00;
		UnityEngine_Vector2_o size_01;
		UnityEngine_Vector2_o size_02;
		UnityEngine_Vector2_o size_03;
		UnityEngine_Color_o centre;
		UnityEngine_Color_o color_05;
		UnityEngine_Mesh_o *pUStack_b8;
		UnityEngine_Mesh_o *pUStack_b0;
		UnityEngine_Mesh_o *pUStack_a8;
		UnityEngine_Mesh_o *pUStack_a0;
		UnityEngine_Mesh_o *pUStack_98;
		UnityEngine_Mesh_o *pUStack_90;
		UnityEngine_Mesh_o *pUStack_88;

		pUStack_90 = 0x0;
		pUStack_88 = 0x0;
		pUStack_a0 = 0x0;
		pUStack_98 = 0x0;
		pUStack_b0 = 0x0;
		pUStack_a8 = 0x0;
		pUStack_b8 = 0x0;
		if ((Wardraft_Combat_DeathScreen_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Combat_DeathScreen_TypeInfo,method);
		}
		__this_00 = Wardraft_Combat_DeathScreenSettings.Get();
		pUVar27 = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
		UnityEngine_GameObject.ctor(pUVar27,"[DeathScreen]");
		if (pUVar27 != null) {
			pUVar28 = UnityEngine_GameObject.get_transform(pUVar27);
			ppUVar40 = &this.panel;
			*ppUVar40 = pUVar28;
			func_0x026009b8(ppUVar40,pUVar28);
			__this_01 = *ppUVar40;
			pUVar28 = UnityEngine_Component.get_transform(this);
			if ((__this_01 != null) && (UnityEngine_Transform.SetParent(__this_01,pUVar28,false), __this_00 != null)) {
				w = (__this_00.panelSize).x;
				fVar44 = (__this_00.panelSize).y;
				pUVar28 = *ppUVar40;
				pUVar43 = __this_00.frostMaterial;
				if ((Wardraft_Combat_FrostUi_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pUVar29 = Wardraft_Combat_FrostUi.Part(pUVar28,"Glass",pUVar43,0xfd2,&pUStack_88);
				uVar39 = (__this_00.panelTop).b;
				uVar13 = (__this_00.panelTop).r;
				uVar14 = (__this_00.panelTop).g;
				top.g = (float)uVar14;
				top.r = (float)uVar13;
				top.b = (float)uVar39;
				top.a = (__this_00.panelTop).a;
				Wardraft_Combat_FrostUi.RoundedRect(pUStack_88,w,fVar44,__this_00.panelCornerRadius,__this_00.panelBottom,top,0.002, 0.12,6);
				if ((pUVar29 != null) && (pUVar28 = UnityEngine_Component.get_transform(pUVar29), pUVar28 != null)) {
					fVar45 = fVar44 * 0.5;
					UnityEngine_Transform.set_localPosition(pUVar28,(UnityEngine_Vector3_o)(ZEXT412(0x3b83126f) << 0x40));
					this.plate = pUVar29;
					func_0x026009b8(&this.plate,pUVar29);
					pMVar31 = 0xfd3;
					Wardraft_Combat_FrostUi.Part(this.panel,"Border",__this_00.uiMaterial,0xfd3,&pUStack_90);
					uVar33 = (__this_00.borderTop).b;
					uVar15 = (__this_00.borderTop).r;
					uVar16 = (__this_00.borderTop).g;
					top_00.g = (float)uVar16;
					top_00.r = (float)uVar15;
					top_00.b = (float)uVar33;
					top_00.a = (__this_00.borderTop).a;
					Wardraft_Combat_FrostUi.RoundedBorder(pUStack_90,w,fVar44,__this_00.panelCornerRadius,__this_00.borderWidth, __this_00.borderBottom,top_00,6);
					uVar34 = (__this_00.titleColor).b;
					uVar17 = (__this_00.titleColor).r;
					uVar18 = (__this_00.titleColor).g;
					color.g = (float)uVar18;
					color.r = (float)uVar17;
					size.x = w + -0.1;
					color.b = (float)uVar34;
					color.a = (__this_00.titleColor).a;
					auVar3._4_8_ = 0;
					auVar3._0_4_ = fVar45 + -0.095;
					size.y = 0.12;
					pTVar30 = Wardraft_Combat_DeathScreen.Text(this,"Heading",(UnityEngine_Vector3_o)(auVar3 << 0x20), size,__this_00.headingSize,color,false,pMVar31);
					ppTVar41 = &this.heading;
					*ppTVar41 = pTVar30;
					func_0x026009b8(ppTVar41);
					pTVar30 = *ppTVar41;
					if (pTVar30 != null) {
						(*(pTVar30.klass.vtable)._66_set_text.methodPtr) (pTVar30,__this_00.deathHeading,(pTVar30.klass.vtable)._66_set_text.method);
						Wardraft_Combat_DeathScreenSettings.Style(__this_00,*ppTVar41,true,0);
						if (*ppTVar41 != null) {
							TMPro_TMP_Text.set_enableAutoSizing(*ppTVar41,true);
							if (*ppTVar41 != null) {
								TMPro_TMP_Text.set_fontSizeMax(*ppTVar41,__this_00.headingSize);
								if (*ppTVar41 != null) {
									TMPro_TMP_Text.set_fontSizeMin(*ppTVar41,__this_00.headingSize * 0.5);
									if (*ppTVar41 != null) {
										TMPro_TMP_Text.set_characterSpacing(*ppTVar41,2.0);
										pUVar29 = Wardraft_Combat_FrostUi.Part(*ppUVar40,"SkullDisc",__this_00.uiMaterial,0xfd4, &pUStack_98);
										edge.b = 0.03;
										edge.r = 0.02;
										edge.g = 0.025;
										edge.a = 0.35;
										centre.b = 0.03;
										centre.a = 0.55;
										centre.r = 0.02;
										centre.g = 0.025;
										Wardraft_Combat_FrostUi.Disc(pUStack_98,__this_00.panelSkullSize * 0.72,centre,edge,0x28);
										if ((pUVar29 != null) && (pUVar28 = UnityEngine_Component.get_transform(pUVar29), pUVar28 != null)) {
											fVar44 = fVar45 + -0.205;
											auVar4._4_8_ = 0;
											auVar4._0_4_ = fVar44;
											UnityEngine_Transform.set_localPosition(pUVar28,(UnityEngine_Vector3_o)(auVar4 << 0x20));
											pUVar29 = Wardraft_Combat_FrostUi.Part(*ppUVar40,"SkullRing",__this_00.uiMaterial,0xfd5,&pUStack_a0);
											color_04.b = 1.0;
											color_04.a = 0.22;
											color_04.r = 1.0;
											color_04.g = 1.0;
											Wardraft_Combat_FrostUi.Arc(pUStack_a0,__this_00.panelSkullSize * 0.72,0.0018,1.0,color_04,0x30);
											if ((pUVar29 != null) && (pUVar28 = UnityEngine_Component.get_transform(pUVar29), pUVar28 != null)) {
												auVar5._4_8_ = 0;
												auVar5._0_4_ = fVar44;
												UnityEngine_Transform.set_localPosition(pUVar28,(UnityEngine_Vector3_o)(auVar5 << 0x20));
												pMVar31 = 0xfd7;
												pUVar29 = Wardraft_Combat_FrostUi.Part(this.panel,"Skull",__this_00.uiMaterial,0xfd7,&pUStack_a8);
												ppUVar42 = &this.skull;
												*ppUVar42 = pUVar29;
												func_0x026009b8(ppUVar42,pUVar29);
												color_05.b = 1.0;
												color_05.a = 1.0;
												color_05.r = 1.0;
												color_05.g = 1.0;
												Wardraft_Combat_FrostUi.Quad(pUStack_a8,__this_00.panelSkullSize,__this_00.panelSkullSize, color_05);
												if ((*ppUVar42 != null) && (pUVar28 = UnityEngine_Component.get_transform(*ppUVar42), pUVar28 != null)) {
													auVar6._4_8_ = 0;
													auVar6._0_4_ = fVar44;
													UnityEngine_Transform.set_localPosition(pUVar28,(UnityEngine_Vector3_o)(auVar6 << 0x20));
													Wardraft_Combat_DeathScreen.SetTexture(this,this.skull, __this_00.skullTexture,pMVar31);
													uVar35 = (__this_00.subColor).b;
													uVar19 = (__this_00.subColor).r;
													uVar20 = (__this_00.subColor).g;
													color_00.g = (float)uVar20;
													color_00.r = (float)uVar19;
													size_00.x = w + -0.12;
													color_00.b = (float)uVar35;
													color_00.a = (__this_00.subColor).a;
													auVar7._4_8_ = 0;
													auVar7._0_4_ = fVar45 + -0.3;
													size_00.y = 0.1;
													pTVar30 = Wardraft_Combat_DeathScreen.Text(this,"Cause", (UnityEngine_Vector3_o)(auVar7 << 0x20),size_00, __this_00.causeSize,color_00,true,pMVar31);
													ppTVar41 = &this.title;
													*ppTVar41 = pTVar30;
													func_0x026009b8(ppTVar41,pTVar30);
													if (*ppTVar41 != null) {
														TMPro_TMP_Text.set_enableAutoSizing(*ppTVar41,true);
														if (*ppTVar41 != null) {
															TMPro_TMP_Text.set_fontSizeMax(*ppTVar41,__this_00.causeSize);
															if (*ppTVar41 != null) {
																TMPro_TMP_Text.set_fontSizeMin(*ppTVar41,__this_00.causeSize * 0.6);
																if (*ppTVar41 != null) {
																	TMPro_TMP_Text.set_overflowMode(*ppTVar41,1);
																	pUVar29 = Wardraft_Combat_FrostUi.Part(*ppUVar40,"RingTrack", __this_00.uiMaterial,0xfd4,&pUStack_b0);
																	Wardraft_Combat_FrostUi.Arc(pUStack_b0,__this_00.ringRadius,__this_00.ringThickness,1.0,__this_00.ringTrackColor,0x60);
																	if ((pUVar29 != null) && (pUVar28 = UnityEngine_Component.get_transform(pUVar29), pUVar28 != null)) {
																		fVar44 = fVar45 + -0.47;
																		auVar8._4_8_ = 0;
																		auVar8._0_4_ = fVar44;
																		UnityEngine_Transform.set_localPosition(pUVar28,(UnityEngine_Vector3_o)(auVar8 << 0x20));
																		pMVar31 = 0xfd5;
																		pUVar29 = Wardraft_Combat_FrostUi.Part(this.panel,"Ring", __this_00.uiMaterial,0xfd5,&this.ringMesh);
																		if ((pUVar29 != null) && (pUVar28 = UnityEngine_Component.get_transform(pUVar29), pUVar28 != null)) {
																			auVar9._4_8_ = 0;
																			auVar9._0_4_ = fVar44;
																			UnityEngine_Transform.set_localPosition(pUVar28,(UnityEngine_Vector3_o)(auVar9 << 0x20));
																			uVar36 = (__this_00.ringColor).b;
																			uVar21 = (__this_00.ringColor).r;
																			uVar22 = (__this_00.ringColor).g;
																			color_01.g = (float)uVar22;
																			color_01.r = (float)uVar21;
																			size_01.x = __this_00.ringRadius * 1.7;
																			color_01.b = (float)uVar36;
																			color_01.a = (__this_00.ringColor).a;
																			auVar10._4_8_ = 0;
																			auVar10._0_4_ = fVar44 + 0.026;
																			size_01.y = 0.04;
																			pTVar30 = Wardraft_Combat_DeathScreen.Text(this,"RingLabel", (UnityEngine_Vector3_o)(auVar10 << 0x20), size_01,__this_00.ringLabelSize,color_01, false,pMVar31);
																			ppTVar41 = &this.label;
																			*ppTVar41 = pTVar30;
																			func_0x026009b8(ppTVar41,pTVar30);
																			pTVar30 = *ppTVar41;
																			if (pTVar30 != null) {
																				(*(pTVar30.klass.vtable)._66_set_text.methodPtr) (pTVar30,__this_00.ringLabel, (pTVar30.klass.vtable)._66_set_text.method);
																				if (*ppTVar41 != null) {
																					TMPro_TMP_Text.set_characterSpacing(*ppTVar41,6.0);
																					uVar37 = (__this_00.countdownColor).b;
																					uVar23 = (__this_00.countdownColor).r;
																					uVar24 = (__this_00.countdownColor).g;
																					color_02.g = (float)uVar24;
																					color_02.r = (float)uVar23;
																					size_02.x = __this_00.ringRadius * 1.7;
																					color_02.b = (float)uVar37;
																					color_02.a = (__this_00.countdownColor).a;
																					auVar11._4_8_ = 0;
																					auVar11._0_4_ = fVar44 + -0.016;
																					size_02.y = 0.08;
																					pTVar30 = Wardraft_Combat_DeathScreen.Text(this,"Countdown", (UnityEngine_Vector3_o) (auVar11 << 0x20),size_02, __this_00.ringTimeSize,color_02,false, pMVar31);
																					this.countdown = pTVar30;
																					func_0x026009b8();
																					uVar38 = (__this_00.subColor).b;
																					uVar25 = (__this_00.subColor).r;
																					uVar26 = (__this_00.subColor).g;
																					color_03.g = (float)uVar26;
																					color_03.r = (float)uVar25;
																					size_03.x = w + -0.3;
																					color_03.b = (float)uVar38;
																					color_03.a = (__this_00.subColor).a;
																					auVar12._4_8_ = 0;
																					auVar12._0_4_ = 0.055 - fVar45;
																					size_03.y = 0.05;
																					pTVar30 = Wardraft_Combat_DeathScreen.Text(this,"Footer", (UnityEngine_Vector3_o) (auVar12 << 0x20),size_03, __this_00.footerSize,color_03,false, pMVar31);
																					ppTVar41 = &this.footer;
																					*ppTVar41 = pTVar30;
																					func_0x026009b8(ppTVar41,pTVar30);
																					pTVar30 = *ppTVar41;
																					if (pTVar30 != null) {
																						(*(pTVar30.klass.vtable)._66_set_text.methodPtr) (pTVar30,__this_00.deployingText, (pTVar30.klass.vtable)._66_set_text.method);
																						pTVar30 = *ppTVar41;
																						if (pTVar30 != null) {
																							(*(pTVar30.klass.vtable)._106_ForceMeshUpdate. methodPtr)(pTVar30,0,0, (pTVar30.klass.vtable). _106_ForceMeshUpdate.method);
																							pTVar30 = *ppTVar41;
																							if (pTVar30 != null) {
																								fVar44 = (float)(*(pTVar30.klass.vtable). _84_get_preferredWidth.methodPtr) (pTVar30,(pTVar30.klass. vtable). _84_get_preferredWidth.method);
																								pUVar28 = *ppUVar40;
																								if (w + -0.34 <= fVar44) {
																									fVar44 = w + -0.34;
																								}
																								iVar32 = -1;
																								do {
																									ppSVar2 = &"FooterLineL";
																									if (-1 < iVar32) {
																										ppSVar2 = &"FooterLineR";
																									}
																									name = *ppSVar2;
																									pUVar43 = __this_00.uiMaterial;
																									if ((Wardraft_Combat_FrostUi_TypeInfo._2). cctor_finished == 0) {
																										func_0x02600b6c();
																									}
																									pUVar29 = Wardraft_Combat_FrostUi.Part(pUVar28,name,pUVar43,0xfd6, &pUStack_b8);
																									Wardraft_Combat_FrostUi.Line(pUStack_b8,0.085,0.0022, __this_00.footerLineColor, SUB41((uint)iVar32 >> 0x1f,0),0 < iVar32);
																									if ((pUVar29 == null) || (pUVar28 = UnityEngine_Component.get_transform(pUVar29), pUVar28 == null)) goto LAB_02beadb8;
																									value.x = (fVar44 * 0.5 + 0.025 + 0.0425) * (float)iVar32;
																									value.y = 0.055 - fVar45;
																									value.z = 0.0;
																									UnityEngine_Transform.set_localPosition(pUVar28,value);
																									pUVar28 = *ppUVar40;
																									bVar1 = iVar32 < 0;
																									iVar32 = iVar32 + 2;
																								} while (bVar1);
																								if ((pUVar28 != null) && (pUVar27 = UnityEngine_Component.get_gameObject( pUVar28), pUVar27 != null)) {
																									UnityEngine_GameObject.SetActive(pUVar27,false);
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
				}
			}
		}
		LAB_02beadb8:
		ThrowNullReferenceException();
	}

	public float get_RingFraction()
	{
		return this.ringFraction;
	}

	public string get_Heading()
	{
		bool bVar1;
		System_String_o *pSVar2;
		MethodInfo *extraout_x1;
		TMPro_TextMeshPro_o *pTVar3;

		pTVar3 = this.heading;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Inequality(pTVar3,null);
		if (bVar1) {
			pTVar3 = this.heading;
			if (pTVar3 != null) {
				pSVar2 =  (*(pTVar3.klass.vtable)._65_get_text.methodPtr) (pTVar3,(pTVar3.klass.vtable)._65_get_text.method);
				return pSVar2;
			}
			ThrowNullReferenceException();
		}
		return "";
	}

	private void SetTexture(Renderer r, Texture tex)
	{
		bool bVar1;
		UnityEngine_MaterialPropertyBlock_o *pUVar2;
		UnityEngine_MaterialPropertyBlock_o **ppUVar3;

		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Equality(r,null);
		if (bVar1) {
			return;
		}
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Equality(tex,null);
		if (bVar1) {
			return;
		}
		ppUVar3 = &this.mpb;
		pUVar2 = *ppUVar3;
		if (pUVar2 == null) {
			pUVar2 =  func_0x02600c80(UnityEngine_MaterialPropertyBlock_TypeInfo);
			UnityEngine_MaterialPropertyBlock.ctor(pUVar2);
			*ppUVar3 = pUVar2;
			func_0x026009b8(ppUVar3,pUVar2);
			pUVar2 = *ppUVar3;
			if (pUVar2 == null) goto LAB_02bec844;
		}
		UnityEngine_MaterialPropertyBlock.Clear(pUVar2);
		pUVar2 = *ppUVar3;
		if ((Wardraft_Combat_DeathScreen_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((pUVar2 != null) && (UnityEngine_MaterialPropertyBlock.SetTexture(pUVar2,Wardraft_Combat_DeathScreen.MainTexId,tex), r != null)) {
			pUVar2 = *ppUVar3;
			if (pcRam0000000005e1a1c0 == (code *)0x0) {
				pcRam0000000005e1a1c0 = (code *)func_0x026009d0(&UNK_01165df3 /* constant table: int[] {1953066581, 1735279993, 778399337, 1684956498} */);
			}
			(*pcRam0000000005e1a1c0)(r,pUVar2);
			return;
		}
		LAB_02bec844:
		ThrowNullReferenceException();
	}

	private void UpdateRing()
	{
		int item;
		int item_00;
		UnityEngine_Color_o c;
		UnityEngine_Color_o c_00;
		bool bVar1;
		uint uVar2;
		Wardraft_Combat_DeathScreenSettings_o *pWVar3;
		Wardraft_Combat_FrostUi_c *pWVar4;
		MethodInfo *pMVar5;
		System_Collections_Generic_List_int__o *__this_00;
		undefined8 *puVar6;
		ulong uVar7;
		System_String_o *pSVar8;
		MethodInfo *extraout_x1;
		System_Int32_array *pSVar9;
		long lVar10;
		int *piVar11;
		UnityEngine_Object_o *pUVar12;
		UnityEngine_ILogger_o *pUVar13;
		int iVar14;
		int iVar15;
		float fVar16;
		float fVar17;
		float fVar18;
		float fVar19;
		undefined8 unaff_d12;
		UnityEngine_Vector2_o p;
		UnityEngine_Vector2_o UVar20;

		pUVar12 = this.ringMesh;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Equality(pUVar12,null);
		if (!bVar1) {
			fVar18 = this.respawnAt;
			fVar16 = fVar18 - this.shownAt;
			if (fVar16 <= 0.01) {
				fVar16 = 0.01;
			}
			fVar17 = UnityEngine_Time.get_time();
			fVar16 = (fVar18 - fVar17) / fVar16;
			if (fVar16 < 0.0) {
				fVar16 = 0.0;
			}
			if (0.0005 <= ABS(fVar16 - this.ringFraction)) {
				this.ringFraction = fVar16;
				pUVar12 = this.ringMesh;
				if ((Wardraft_Combat_DeathScreen_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pWVar3 = Wardraft_Combat_DeathScreenSettings.Get();
				if (pWVar3 != null) {
					fVar18 = pWVar3.ringRadius;
					pWVar3 = Wardraft_Combat_DeathScreenSettings.Get();
					if (pWVar3 != null) {
						fVar17 = pWVar3.ringThickness;
						pWVar3 = Wardraft_Combat_DeathScreenSettings.Get();
						if (pWVar3 != null) {
							c_00 = pWVar3.ringColor;
							c = pWVar3.ringColor;
							if ((Wardraft_Combat_FrostUi_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c(Wardraft_Combat_FrostUi_TypeInfo);
							}
							pWVar4 = Wardraft_Combat_FrostUi_TypeInfo;
							if ((Wardraft_Combat_FrostUi_TypeInfo._2).cctor_finished == 0) {
								pWVar4 = func_0x02600b6c();
							}
							Wardraft_Combat_FrostUi.Begin(pWVar4);
							if ((0.0 <= fVar16) && ((fVar19 = 1.0, 1.0 < fVar16 || (fVar19 = fVar16, 0.0005 < fVar16)))) {
								if ((System_Math_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								iVar15 = -0x80000000;
								if ((float)(int)(fVar19 * 96.0) != INFINITY) {
									iVar15 = (int)(fVar19 * 96.0);
								}
								fVar17 = fVar17 * 0.5;
								fVar16 = fVar18 - fVar17;
								if (iVar15 < 3) {
									iVar15 = 2;
								}
								iVar14 = 0;
								fVar17 = fVar17 + fVar18;
								do {
									func_0x05699b70((90.0 - (fVar19 * 360.0 * (float)iVar14) / (float)iVar15) * 0.017453292,&stack0xffffffffffffffbc,&stack0xffffffffffffffb8);
									fVar18 = (float)((ulong)unaff_d12 >> 0x20);
									UVar20 = UnityEngine_Vector2.zeroVector;
									pWVar4 = Wardraft_Combat_FrostUi_TypeInfo;
									if ((Wardraft_Combat_FrostUi_TypeInfo._2).cctor_finished == 0) {
										pWVar4 = func_0x02600b6c();
									}
									p.x = fVar16 * (float)unaff_d12;
									p.y = fVar16 * fVar18;
									uVar2 = Wardraft_Combat_FrostUi.Add(p,c,UVar20,pWVar4);
									pMVar5 = (ulong)uVar2;
									UVar20.x = fVar17 * (float)unaff_d12;
									UVar20.y = fVar17 * fVar18;
									Wardraft_Combat_FrostUi.Add(UVar20,c_00,UnityEngine_Vector2.zeroVector, pMVar5);
									iVar14 = iVar14 + 1;
								} while (iVar14 <= iVar15);
								iVar14 = 3;
								do {
									if ((Wardraft_Combat_FrostUi_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									pMVar5 = Method_System_Collections_Generic_List<int>_Add__;
									__this_00 = Wardraft_Combat_FrostUi.T;
									if (__this_00 == null) {
		LAB_02bf8a24:
										ThrowNullReferenceException();
									}
									pSVar9 = __this_00._items;
									__this_00._version = __this_00._version + 1;
									if (pSVar9 == null) goto LAB_02bf8a24;
									uVar2 = __this_00._size;
									if (uVar2 < (uint)pSVar9.Length) {
										__this_00._size = uVar2 + 1;
										pSVar9[(int)uVar2] = iVar14 + -3;
									}
									else {
										System_Collections_Generic_List<int>.AddWithResize(__this_00,iVar14 + -3, *(MethodInfo_34F3304 **) (*(long *)(*(long *)(pMVar5 + 0x20) + 0xc0) + 0x70));
										__this_00 = Wardraft_Combat_FrostUi.T;
										if (__this_00 == null) goto LAB_02bf8a24;
									}
									pMVar5 = Method_System_Collections_Generic_List<int>_Add__;
									pSVar9 = __this_00._items;
									__this_00._version = __this_00._version + 1;
									if (pSVar9 == null) goto LAB_02bf8a24;
									uVar2 = __this_00._size;
									item = iVar14 + -1;
									if (uVar2 < (uint)pSVar9.Length) {
										__this_00._size = uVar2 + 1;
										pSVar9[(int)uVar2] = item;
									}
									else {
										System_Collections_Generic_List<int>.AddWithResize(__this_00,item, *(MethodInfo_34F3304 **) (*(long *)(*(long *)(pMVar5 + 0x20) + 0xc0) + 0x70));
										__this_00 = Wardraft_Combat_FrostUi.T;
										if (__this_00 == null) goto LAB_02bf8a24;
									}
									pMVar5 = Method_System_Collections_Generic_List<int>_Add__;
									pSVar9 = __this_00._items;
									__this_00._version = __this_00._version + 1;
									if (pSVar9 == null) goto LAB_02bf8a24;
									uVar2 = __this_00._size;
									item_00 = iVar14 + -2;
									if (uVar2 < (uint)pSVar9.Length) {
										__this_00._size = uVar2 + 1;
										pSVar9[(int)uVar2] = item_00;
									}
									else {
										System_Collections_Generic_List<int>.AddWithResize(__this_00,item_00, *(MethodInfo_34F3304 **) (*(long *)(*(long *)(pMVar5 + 0x20) + 0xc0) + 0x70));
										__this_00 = Wardraft_Combat_FrostUi.T;
										if (__this_00 == null) goto LAB_02bf8a24;
									}
									pMVar5 = Method_System_Collections_Generic_List<int>_Add__;
									pSVar9 = __this_00._items;
									__this_00._version = __this_00._version + 1;
									if (pSVar9 == null) goto LAB_02bf8a24;
									uVar2 = __this_00._size;
									if (uVar2 < (uint)pSVar9.Length) {
										__this_00._size = uVar2 + 1;
										pSVar9[(int)uVar2] = item_00;
									}
									else {
										System_Collections_Generic_List<int>.AddWithResize(__this_00,item_00, *(MethodInfo_34F3304 **) (*(long *)(*(long *)(pMVar5 + 0x20) + 0xc0) + 0x70));
										__this_00 = Wardraft_Combat_FrostUi.T;
										if (__this_00 == null) goto LAB_02bf8a24;
									}
									pMVar5 = Method_System_Collections_Generic_List<int>_Add__;
									pSVar9 = __this_00._items;
									__this_00._version = __this_00._version + 1;
									if (pSVar9 == null) goto LAB_02bf8a24;
									uVar2 = __this_00._size;
									if (uVar2 < (uint)pSVar9.Length) {
										__this_00._size = uVar2 + 1;
										pSVar9[(int)uVar2] = item;
									}
									else {
										System_Collections_Generic_List<int>.AddWithResize(__this_00,item, *(MethodInfo_34F3304 **) (*(long *)(*(long *)(pMVar5 + 0x20) + 0xc0) + 0x70));
										__this_00 = Wardraft_Combat_FrostUi.T;
										if (__this_00 == null) goto LAB_02bf8a24;
									}
									pMVar5 = Method_System_Collections_Generic_List<int>_Add__;
									pSVar9 = __this_00._items;
									__this_00._version = __this_00._version + 1;
									if (pSVar9 == null) goto LAB_02bf8a24;
									uVar2 = __this_00._size;
									if (uVar2 < (uint)pSVar9.Length) {
										__this_00._size = uVar2 + 1;
										pSVar9[(int)uVar2] = iVar14;
									}
									else {
										System_Collections_Generic_List<int>.AddWithResize(__this_00,iVar14, *(MethodInfo_34F3304 **) (*(long *)(*(long *)(pMVar5 + 0x20) + 0xc0) + 0x70));
									}
									iVar15 = iVar15 + -1;
									iVar14 = iVar14 + 2;
								} while (iVar15 != 0);
							}
							if ((Wardraft_Combat_FrostUi_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							UnityEngine_Mesh.Clear(pUVar12);
							if ((Wardraft_Combat_FrostUi_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							UnityEngine_Mesh.SetVertices(pUVar12, Wardraft_Combat_FrostUi.V);
							UnityEngine_Mesh.SetColors(pUVar12, Wardraft_Combat_FrostUi.C);
							UnityEngine_Mesh.SetUVs(pUVar12,0, Wardraft_Combat_FrostUi.U);
							UnityEngine_Mesh.SetUVs(pUVar12,1, Wardraft_Combat_FrostUi.U2);
							UnityEngine_Mesh.SetTriangles(pUVar12, Wardraft_Combat_FrostUi.T,0);
							if (pcRam0000000005e1a6f0 == (code *)0x0) {
								pcRam0000000005e1a6f0 = (code *)func_0x026009d0(&UNK_0116e866 /* constant table: int[] {1953066581, 1735279993, 778399337, 1752393037} */);
							}
							uVar7 = (*pcRam0000000005e1a6f0)(pUVar12);
							if ((uVar7 & 1) != 0) {
								if (pcRam0000000005e1a718 == (code *)0x0) {
									pcRam0000000005e1a718 = (code *)func_0x026009d0(&UNK_01161386 /* constant table: int[] {1953066581, 1735279993, 778399337, 1752393037} */);
								}
								(*pcRam0000000005e1a718)(pUVar12,0);
								return;
							}
							pSVar8 = UnityEngine_Object.get_name(pUVar12);
							pSVar8 = System_String.Format("Not allowed to call RecalculateBounds() on mesh '{0}'",pSVar8);
							if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c(UnityEngine_Debug_TypeInfo);
							}
							if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							pUVar13 = UnityEngine_Debug.s_Logger;
							lVar10 = *(long *)pUVar13;
							uVar7 = (ulong)*(ushort *)(lVar10 + 0x12e);
							if (uVar7 != 0) {
								piVar11 = (int *)(*(long *)(lVar10 + 0xb0) + 8);
								do {
									if (*(UnityEngine_ILogger_c **)(piVar11 + -2) == UnityEngine_ILogger_TypeInfo) {
										puVar6 = (undefined8 *)(lVar10 + (long)(*piVar11 + 3) * 0x10 + 0x138);
										goto LAB_054392a0;
									}
									uVar7 = uVar7 - 1;
									piVar11 = piVar11 + 4;
								} while (uVar7 != 0);
							}
							puVar6 = (undefined8 *)func_0x025e35b8(pUVar13,UnityEngine_ILogger_TypeInfo,3);
		LAB_054392a0:
							(*(code *)*puVar6)(pUVar13,0,pSVar8,puVar6[1]);
							return;
						}
					}
				}
				ThrowNullReferenceException();
			}
		}
		return;
	}

	private TextMeshPro Text(string objectName, Vector3 local, Vector2 size, float fontSize, Color color, bool wrap)
	{
		bool bVar1;
		Wardraft_Combat_DeathScreenSettings_o *pWVar2;
		UnityEngine_GameObject_o *__this_00;
		UnityEngine_Transform_o *pUVar3;
		TMPro_TextMeshPro_o *__this_01;
		UnityEngine_RectTransform_o *__this_02;
		UnityEngine_Renderer_o *__this_03;
		UnityEngine_Vector4_StaticFields *pUVar4;
		TMPro_TMP_FontAsset_o *x;
		UnityEngine_Object_o *x_00;

		if ((Wardraft_Combat_DeathScreen_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar2 = Wardraft_Combat_DeathScreenSettings.Get();
		__this_00 = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
		UnityEngine_GameObject.ctor(__this_00,objectName);
		if ((__this_00 != null) && (pUVar3 = UnityEngine_GameObject.get_transform(__this_00), pUVar3 != null)) {
			UnityEngine_Transform.SetParent(pUVar3,this.panel,false);
			pUVar3 = UnityEngine_GameObject.get_transform(__this_00);
			if (pUVar3 != null) {
				UnityEngine_Transform.set_localPosition(pUVar3,local);
				__this_01 =  UnityEngine_GameObject.AddComponent<object>(__this_00,  Method_UnityEngine_GameObject_AddComponent<TextMeshPro>__);
				if (pWVar2 != null) {
					x = pWVar2.font;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar1 = UnityEngine_Object.op_Inequality(x,null);
					if (bVar1) {
						if (__this_01 == null) goto LAB_02bec6f0;
						TMPro_TMP_Text.set_font(__this_01,pWVar2.font);
					}
					x_00 = pWVar2.textMaterial;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar1 = UnityEngine_Object.op_Inequality(x_00,null);
					if (bVar1) {
						if (__this_01 == null) goto LAB_02bec6f0;
						(*(__this_01.klass.vtable)._68_set_fontSharedMaterial.methodPtr) (__this_01,pWVar2.textMaterial, (__this_01.klass.vtable)._68_set_fontSharedMaterial.method);
					}
					else if (__this_01 == null) goto LAB_02bec6f0;
					TMPro_TMP_Text.set_fontSize(__this_01,fontSize);
					TMPro_TMP_Text.set_alignment(__this_01,0x202);
					TMPro_TMP_Text.set_enableWordWrapping(__this_01,wrap);
					TMPro_TMP_Text.set_overflowMode(__this_01,0);
					(*(__this_01.klass.vtable)._23_set_color.methodPtr) (color.r,color.g,color.b,color.a,__this_01, (__this_01.klass.vtable)._23_set_color.method);
					__this_02 = TMPro_TMP_Text.get_rectTransform(__this_01);
					if (__this_02 != null) {
						UnityEngine_RectTransform.set_sizeDelta(__this_02,size);
						pUVar4 = UnityEngine_Vector4_TypeInfo.static_fields;
						(*(__this_01.klass.vtable)._74_set_margin.methodPtr) ((pUVar4.zeroVector).x,(pUVar4.zeroVector).y,(pUVar4.zeroVector).z, (pUVar4.zeroVector).w,__this_01, (__this_01.klass.vtable)._74_set_margin.method);
						__this_03 =  UnityEngine_Component.GetComponent<object>(__this_01,  Method_UnityEngine_Component_GetComponent<MeshRenderer>__);
						if (__this_03 != null) {
							UnityEngine_Renderer.set_shadowCastingMode(__this_03,0);
							UnityEngine_Renderer.set_receiveShadows(__this_03,false);
							return __this_01;
						}
					}
				}
			}
		}
		LAB_02bec6f0:
		ThrowNullReferenceException();
	}

	public void .ctor()
	{
		this.greySpeed = 1.0;
		this.shownNumber = -1;
		this.ringFraction = -1.0;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return;
	}

	private static void .cctor()
	{
		int iVar1;

		iVar1 = UnityEngine_Shader.PropertyToID("_Amount");
		Wardraft_Combat_DeathScreen.AmountId = iVar1;
		iVar1 = UnityEngine_Shader.PropertyToID("_MainTex");
		Wardraft_Combat_DeathScreen.MainTexId = iVar1;
		return;
	}
}

