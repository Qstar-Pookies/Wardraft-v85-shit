// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: Wardraft.Match
public sealed class MatchWatch : MonoBehaviour // TypeDefIndex: 536
{
	// Fields
	private HealthWatch watch; // 0x20
	private TextMeshProUGUI timeText; // 0x28
	private int shownSecs; // 0x30
	[CompilerGenerated]
	private static MatchWatch <Instance>k__BackingField; // 0x0

	// Properties
	private static DeathmatchSettings S { get; }
	public static MatchWatch Instance { get; set; }
	public bool MatchPageShown { get; }

	// Methods

	private static DeathmatchSettings get_S()
	{
		bool bVar1;
		Wardraft_Match_DeathmatchSettings_o *pWVar2;

		pWVar2 = Wardraft_Match_DeathmatchSettings.cached;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Equality(pWVar2,null);
		if (bVar1) {
			pWVar2 =  UnityEngine_Resources.Load<object>("DeathmatchSettings",  Method_UnityEngine_Resources_Load<DeathmatchSettings>__);
			Wardraft_Match_DeathmatchSettings.cached = pWVar2;
			func_0x026009b8(Wardraft_Match_DeathmatchSettings_TypeInfo.static_fields,pWVar2);
		}
		pWVar2 = Wardraft_Match_DeathmatchSettings.cached;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Equality(pWVar2,null);
		if (bVar1) {
			pWVar2 =  UnityEngine_ScriptableObject.CreateInstance<object>( Method_UnityEngine_ScriptableObject_CreateInstance<DeathmatchSettings>__);
			Wardraft_Match_DeathmatchSettings.cached = pWVar2;
			func_0x026009b8(Wardraft_Match_DeathmatchSettings_TypeInfo.static_fields,pWVar2);
		}
		return Wardraft_Match_DeathmatchSettings.cached;
	}

	[CompilerGenerated]
	public static MatchWatch get_Instance()
	{
		return Wardraft_Match_MatchWatch._Instance_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_Instance(MatchWatch value)
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_Match_MatchWatch_StaticFields *pWVar4;

		Wardraft_Match_MatchWatch._Instance_k__BackingField = value;
		pWVar4 = Wardraft_Match_MatchWatch_TypeInfo.static_fields;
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

	[RuntimeInitializeOnLoadMethod(0)]
	private static void Install()
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		UnityEngine_Object_o *pUVar4;
		Wardraft_Match_MatchWatch_StaticFields *pWVar5;
		Wardraft_Match_MatchWatch_o *pWVar6;

		pWVar6 = Wardraft_Match_MatchWatch._Instance_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar3 = UnityEngine_Object.op_Inequality(pWVar6,null);
		if (!bVar3) {
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pUVar4 =  UnityEngine_Object.FindObjectOfType<object>( Method_UnityEngine_Object_FindObjectOfType<MatchWatch>__);
			bVar3 = UnityEngine_Object.op_Inequality(pUVar4,null);
			if (!bVar3) {
				pUVar4 = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
				UnityEngine_GameObject.ctor(pUVar4,"[MatchWatch]");
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				UnityEngine_Object.DontDestroyOnLoad(pUVar4);
				if (pUVar4 != null) {
					pWVar6 =  UnityEngine_GameObject.AddComponent<object>(pUVar4,  Method_UnityEngine_GameObject_AddComponent<MatchWatch>__);
					Wardraft_Match_MatchWatch._Instance_k__BackingField = pWVar6;
					pWVar5 = Wardraft_Match_MatchWatch_TypeInfo.static_fields;
					if (iRam0000000006032b30 != 0) {
						puVar1 = (ulong *)(((ulong)pWVar5 >> 0x12 & 0x7fff) * 8 + 0x5e66b08);
						do {
							cVar2 = '\x01';
							bVar3 = (bool)ExclusiveMonitorPass(puVar1,0x10);
							if (bVar3) {
								*puVar1 = *puVar1 | 1L << ((ulong)pWVar5 >> 0xc & 0x3f);
								cVar2 = ExclusiveMonitorsStatus();
							}
						} while (cVar2 != '\0');
					}
					return;
				}
				ThrowNullReferenceException();
			}
		}
		return;
	}

	private void Awake()
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_Match_MatchWatch_StaticFields *pWVar4;
		MethodInfo *extraout_x1;
		Wardraft_Match_MatchWatch_o *x;

		x = Wardraft_Match_MatchWatch._Instance_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar3 = UnityEngine_Object.op_Equality(x,null);
		if (bVar3) {
			Wardraft_Match_MatchWatch._Instance_k__BackingField = this;
			pWVar4 = Wardraft_Match_MatchWatch_TypeInfo.static_fields;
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

	private void OnDestroy()
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_Match_MatchWatch_StaticFields *pWVar4;
		MethodInfo *extraout_x1;
		Wardraft_Match_MatchWatch_o *x;

		x = Wardraft_Match_MatchWatch._Instance_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar3 = UnityEngine_Object.op_Equality(x,this);
		if (bVar3) {
			Wardraft_Match_MatchWatch._Instance_k__BackingField = 0x0;
			pWVar4 = Wardraft_Match_MatchWatch_TypeInfo.static_fields;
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

	public bool get_MatchPageShown()
	{
		return false;
	}

	private void LateUpdate()
	{
		UnityEngine_Color_o *pUVar1;
		UnityEngine_Color_o *pUVar2;
		UnityEngine_Color_o *pUVar3;
		bool bVar4;
		bool bVar5;
		UnityEngine_GameObject_o *pUVar6;
		Wardraft_Match_DeathmatchSettings_o *pWVar7;
		Wardraft_Combat_CombatSettings_o *pWVar8;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *method_00;
		UnityEngine_Color_o *pUVar9;
		uint uVar10;
		Wardraft_Match_MatchDirector_o *__this_00;
		Wardraft_Combat_HealthWatch_o **ppWVar11;
		UnityEngine_RectTransform_o *x;
		TMPro_TextMeshProUGUI_o *pTVar12;
		Wardraft_Combat_HealthWatch_o *pWVar13;
		float fVar14;

		if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Match_MatchDirector_TypeInfo,method);
			method = extraout_x1_00;
		}
		if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Match_MatchDirector_TypeInfo,method);
			method = extraout_x1_02;
		}
		__this_00 = Wardraft_Match_MatchDirector._Instance_k__BackingField;
		ppWVar11 = &this.watch;
		pWVar13 = *ppWVar11;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar4 = UnityEngine_Object.op_Equality(pWVar13,null);
		if (bVar4) {
			*ppWVar11 = Wardraft_Combat_HealthWatch._Instance_k__BackingField;
			func_0x026009b8(ppWVar11);
		}
		pWVar13 = *ppWVar11;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar4 = UnityEngine_Object.op_Equality(pWVar13,null);
		if (bVar4) {
			return;
		}
		if (*ppWVar11 == null) {
		LAB_02805ad4:
			ThrowNullReferenceException();
		}
		x = (*ppWVar11)._Display_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar4 = UnityEngine_Object.op_Equality(x,null);
		if (bVar4) {
			return;
		}
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar4 = UnityEngine_Object.op_Equality(__this_00,null);
		if (bVar4) {
			return;
		}
		pTVar12 = this.timeText;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar4 = UnityEngine_Object.op_Equality(pTVar12,null);
		if (bVar4) {
			Wardraft_Match_MatchWatch.Build(this,method_00);
		}
		if (__this_00 == null) goto LAB_02805ad4;
		bVar4 = Wardraft_Match_MatchDirector.get_Running(__this_00);
		if (bVar4) {
			if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar4 = Wardraft_Match_MatchDirector.get_ModeActive();
			bVar4 = !bVar4;
		}
		else {
			bVar4 = true;
		}
		if ((this.timeText == null) || (pUVar6 = UnityEngine_Component.get_gameObject(this.timeText), pUVar6 == null)) goto LAB_02805ad4;
		bVar5 = UnityEngine_GameObject.get_activeSelf(pUVar6);
		if (bVar4) {
			if (!bVar5) {
				return;
			}
			if ((this.timeText != null) && (pUVar6 = UnityEngine_Component.get_gameObject(this.timeText), pUVar6 != null)) {
				if (pcRam0000000005e1ae08 == (code *)0x0) {
					pcRam0000000005e1ae08 = (code *)func_0x026009d0(&UNK_01187218 /* constant table: int[] {1953066581, 1735279993, 778399337, 1701667143} */);
				}
				(*pcRam0000000005e1ae08)(pUVar6,0);
				return;
			}
			goto LAB_02805ad4;
		}
		if (!bVar5) {
			if ((this.timeText == null) || (pUVar6 = UnityEngine_Component.get_gameObject(this.timeText), pUVar6 == null)) goto LAB_02805ad4;
			UnityEngine_GameObject.SetActive(pUVar6,true);
		}
		if (__this_00 == null) goto LAB_02805d3c;
		if (__this_00._Phase_k__BackingField == 2) {
			fVar14 = Wardraft_Match_MatchDirector.get_SecondsLeft(__this_00);
			if ((System_Math_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			uVar10 = 0x80000000;
			if ((float)(int)fVar14 != INFINITY) {
				uVar10 = (int)fVar14;
			}
		}
		else {
			uVar10 = 0xffffffff;
		}
		if (uVar10 == this.shownSecs) {
			return;
		}
		pTVar12 = this.timeText;
		this.shownSecs = uVar10;
		if (pTVar12 == null) goto LAB_02805d3c;
		if ((int)uVar10 < 0) {
			(*(pTVar12.klass.vtable)._66_set_text.methodPtr) (pTVar12,"",(pTVar12.klass.vtable)._66_set_text.method);
			pTVar12 = this.timeText;
		LAB_02805cec:
			pWVar8 = Wardraft_Combat_CombatSettings.Get();
			if (pWVar8 == null) goto LAB_02805d3c;
			pUVar9 = &pWVar8.watchText;
			pUVar1 = &pWVar8.watchText;
			pUVar2 = &pWVar8.watchText;
			pUVar3 = &pWVar8.watchText;
		}
		else {
			TMPro_TMP_Text.SetText(pTVar12,"{0}:{1:00}",(float)(uVar10 / 0x3c), (float)(uVar10 % 0x3c));
			pTVar12 = this.timeText;
			pWVar7 = Wardraft_Match_DeathmatchSettings.Get();
			if (pWVar7 == null) goto LAB_02805d3c;
			if (pWVar7.finalCountdown < (int)uVar10) goto LAB_02805cec;
			pWVar8 = Wardraft_Combat_CombatSettings.Get();
			if (pWVar8 == null) goto LAB_02805d3c;
			pUVar9 = &pWVar8.watchBad;
			pUVar1 = &pWVar8.watchBad;
			pUVar2 = &pWVar8.watchBad;
			pUVar3 = &pWVar8.watchBad;
		}
		if (pTVar12 != null) {
			(*(pTVar12.klass.vtable)._23_set_color.methodPtr) (pUVar9.r,pUVar1.g,pUVar2.b,pUVar3.a,pTVar12, (pTVar12.klass.vtable)._23_set_color.method);
			return;
		}
		LAB_02805d3c:
		ThrowNullReferenceException();
	}

	private void RefreshTime(MatchDirector dir)
	{
		UnityEngine_Color_o *pUVar1;
		UnityEngine_Color_o *pUVar2;
		UnityEngine_Color_o *pUVar3;
		TMPro_TextMeshProUGUI_o *pTVar4;
		Wardraft_Match_DeathmatchSettings_o *pWVar5;
		Wardraft_Combat_CombatSettings_o *pWVar6;
		UnityEngine_Color_o *pUVar7;
		uint uVar8;
		float fVar9;

		if (dir == null) goto LAB_02805d3c;
		if (dir._Phase_k__BackingField == 2) {
			fVar9 = Wardraft_Match_MatchDirector.get_SecondsLeft(dir);
			if ((System_Math_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			uVar8 = 0x80000000;
			if ((float)(int)fVar9 != INFINITY) {
				uVar8 = (int)fVar9;
			}
		}
		else {
			uVar8 = 0xffffffff;
		}
		if (uVar8 == this.shownSecs) {
			return;
		}
		pTVar4 = this.timeText;
		this.shownSecs = uVar8;
		if (pTVar4 == null) goto LAB_02805d3c;
		if ((int)uVar8 < 0) {
			(*(pTVar4.klass.vtable)._66_set_text.methodPtr) (pTVar4,"",(pTVar4.klass.vtable)._66_set_text.method);
			pTVar4 = this.timeText;
		LAB_02805cec:
			pWVar6 = Wardraft_Combat_CombatSettings.Get();
			if (pWVar6 == null) goto LAB_02805d3c;
			pUVar7 = &pWVar6.watchText;
			pUVar1 = &pWVar6.watchText;
			pUVar2 = &pWVar6.watchText;
			pUVar3 = &pWVar6.watchText;
		}
		else {
			TMPro_TMP_Text.SetText(pTVar4,"{0}:{1:00}",(float)(uVar8 / 0x3c), (float)(uVar8 % 0x3c));
			pTVar4 = this.timeText;
			pWVar5 = Wardraft_Match_DeathmatchSettings.Get();
			if (pWVar5 == null) goto LAB_02805d3c;
			if (pWVar5.finalCountdown < (int)uVar8) goto LAB_02805cec;
			pWVar6 = Wardraft_Combat_CombatSettings.Get();
			if (pWVar6 == null) goto LAB_02805d3c;
			pUVar7 = &pWVar6.watchBad;
			pUVar1 = &pWVar6.watchBad;
			pUVar2 = &pWVar6.watchBad;
			pUVar3 = &pWVar6.watchBad;
		}
		if (pTVar4 != null) {
			(*(pTVar4.klass.vtable)._23_set_color.methodPtr) (pUVar7.r,pUVar1.g,pUVar2.b,pUVar3.a,pTVar4, (pTVar4.klass.vtable)._23_set_color.method);
			return;
		}
		LAB_02805d3c:
		ThrowNullReferenceException();
	}

	private void Build()
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		TMPro_TextMeshProUGUI_o *pTVar4;
		TMPro_TextMeshProUGUI_o **ppTVar5;
		UnityEngine_RectTransform_o *__this_00;
		UnityEngine_Vector2_o UVar6;
		undefined1 auVar7 [16];

		auVar7._8_8_ = method;
		auVar7._0_8_ = this;
		if ((this.watch != null) && (__this_00 = this.watch._Display_k__BackingField, __this_00 != null)) {
			UVar6 = UnityEngine_RectTransform.get_sizeDelta(__this_00);
			UVar6.x = UVar6.x + -15.0;
			UVar6.y = -1.5;
			pTVar4 = Wardraft_Combat_HealthWatch.MakeText(__this_00,"MatchTime",UVar6, (UnityEngine_Vector2_o)0x40c0000041500000,4.4,0x104);
			ppTVar5 = &this.timeText;
			*ppTVar5 = pTVar4;
			if (iRam0000000006032b30 != 0) {
				puVar1 = (ulong *)(((ulong)ppTVar5 >> 0x12 & 0x7fff) * 8 + 0x5e66b08);
				do {
					cVar2 = '\x01';
					bVar3 = (bool)ExclusiveMonitorPass(puVar1,0x10);
					if (bVar3) {
						*puVar1 = *puVar1 | 1L << ((ulong)ppTVar5 >> 0xc & 0x3f);
						cVar2 = ExclusiveMonitorsStatus();
					}
				} while (cVar2 != '\0');
			}
			return;
		}
		ThrowNullReferenceException(auVar7._0_8_,auVar7._8_8_);
	}

	public void .ctor()
	{
		this.shownSecs = -2;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return;
	}
}

