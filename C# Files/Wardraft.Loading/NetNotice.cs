// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: Wardraft.Loading
public sealed class NetNotice : MonoBehaviour // TypeDefIndex: 663
{
	// Fields
	private static NetNotice instance; // 0x0
	private TextMeshPro text; // 0x20
	private Transform root; // 0x28
	private float until; // 0x30
	private string message; // 0x38
	private Vector3 placedFwd; // 0x40
	[CompilerGenerated]
	private static string <Last>k__BackingField; // 0x8
	[CompilerGenerated]
	private static int <Shown>k__BackingField; // 0x10
	public static Func<bool> OnlineNow; // 0x18

	// Properties
	public static string Current { get; }
	public static string Last { get; set; }
	public static int Shown { get; set; }
	private bool Visible { get; }

	// Methods

	public static string get_Current()
	{
		bool bVar1;
		System_String_o **ppSVar2;
		Wardraft_Loading_NetNotice_o *pWVar3;
		float fVar4;

		if ((Wardraft_Loading_NetNotice_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar3 = Wardraft_Loading_NetNotice.instance;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar1 = UnityEngine_Object.op_Inequality(pWVar3,null);
		if (bVar1) {
			if ((Wardraft_Loading_NetNotice_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar3 = Wardraft_Loading_NetNotice.instance;
			if (pWVar3 == null) {
		LAB_02863ba4:
				ThrowNullReferenceException();
			}
			fVar4 = UnityEngine_Time.get_unscaledTime();
			if (fVar4 < pWVar3.until) {
				if ((Wardraft_Loading_NetNotice_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pWVar3 = Wardraft_Loading_NetNotice.instance;
				if (pWVar3 == null) goto LAB_02863ba4;
				ppSVar2 = &pWVar3.message;
				goto LAB_02863b94;
			}
		}
		ppSVar2 = &"";
		LAB_02863b94:
		return *ppSVar2;
	}

	[CompilerGenerated]
	public static string get_Last()
	{
		if ((Wardraft_Loading_NetNotice_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Loading_NetNotice._Last_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_Last(string value)
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		System_String_o **ppSVar4;
		MethodInfo *extraout_x1;

		if ((Wardraft_Loading_NetNotice_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Loading_NetNotice_TypeInfo,method);
		}
		ppSVar4 = &Wardraft_Loading_NetNotice._Last_k__BackingField;
		*ppSVar4 = value;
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

	[CompilerGenerated]
	public static int get_Shown()
	{
		if ((Wardraft_Loading_NetNotice_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Loading_NetNotice._Shown_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_Shown(int value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Loading_NetNotice_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Loading_NetNotice_TypeInfo,method);
		}
		Wardraft_Loading_NetNotice._Shown_k__BackingField = value;
		return;
	}

	private bool get_Visible()
	{
		float fVar1;

		fVar1 = UnityEngine_Time.get_unscaledTime();
		return fVar1 < this.until;
	}

	public static void Show(string msg, float seconds = 6)
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		UnityEngine_Object_o *target;
		Wardraft_Loading_NetNotice_StaticFields *pWVar4;
		Wardraft_Loading_NetNotice_o *pWVar5;

		bVar3 = System_String.IsNullOrEmpty(msg);
		if (bVar3) {
			return;
		}
		if ((UnityEngine_Application_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar3 = UnityEngine_Application.get_isPlaying();
		if ((Wardraft_Loading_NetNotice_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Loading_NetNotice_TypeInfo);
		}
		if (!bVar3) {
			if ((Wardraft_Loading_NetNotice_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar4 = (Wardraft_Loading_NetNotice_StaticFields *) &Wardraft_Loading_NetNotice._Last_k__BackingField;
			*(System_String_o **)pWVar4 = msg;
		code_r0x026009b8:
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
		pWVar5 = Wardraft_Loading_NetNotice.instance;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar3 = UnityEngine_Object.op_Equality(pWVar5,null);
		if (bVar3) {
			target = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
			UnityEngine_GameObject.ctor(target,"[NetNotice]");
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			UnityEngine_Object.DontDestroyOnLoad(target);
			if (target != null) {
				pWVar5 =  UnityEngine_GameObject.AddComponent<object>(target,  Method_UnityEngine_GameObject_AddComponent<NetNotice>__);
				if ((Wardraft_Loading_NetNotice_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Loading_NetNotice_TypeInfo);
				}
				Wardraft_Loading_NetNotice.instance = pWVar5;
				pWVar4 = Wardraft_Loading_NetNotice_TypeInfo.static_fields;
				goto code_r0x026009b8;
			}
		}
		else {
			if ((Wardraft_Loading_NetNotice_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar5 = Wardraft_Loading_NetNotice.instance;
			if (pWVar5 != null) {
				bVar3 = System_String.op_Equality(msg,pWVar5.message);
				if (bVar3) {
					if ((Wardraft_Loading_NetNotice_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					if (Wardraft_Loading_NetNotice.instance == null) goto LAB_02864208;
					UnityEngine_Time.get_unscaledTime();
				}
				if ((Wardraft_Loading_NetNotice_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pWVar5 = Wardraft_Loading_NetNotice.instance;
				if (pWVar5 != null) {
					pWVar4 = (Wardraft_Loading_NetNotice_StaticFields *)&pWVar5.message;
					*(System_String_o **)pWVar4 = msg;
					goto code_r0x026009b8;
				}
			}
		}
		LAB_02864208:
		ThrowNullReferenceException();
	}

	public static void Hide()
	{
		bool bVar1;
		Wardraft_Loading_NetNotice_o *pWVar2;

		if ((Wardraft_Loading_NetNotice_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar2 = Wardraft_Loading_NetNotice.instance;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar1 = UnityEngine_Object.op_Inequality(pWVar2,null);
		if (bVar1) {
			if ((Wardraft_Loading_NetNotice_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar2 = Wardraft_Loading_NetNotice.instance;
			pWVar2.until = -1.0;
		}
		return;
	}

	private void Build()
	{
		Wardraft_Combat_DeathScreenSettings_o *pWVar1;
		UnityEngine_GameObject_o *pUVar2;
		UnityEngine_Transform_o *pUVar3;
		TMPro_TextMeshPro_o *pTVar4;
		TMPro_TextMeshPro_o **ppTVar5;
		UnityEngine_Transform_o **ppUVar6;
		UnityEngine_Transform_o *__this_00;
		UnityEngine_MeshRenderer_o *pUStack_40;
		UnityEngine_MeshRenderer_o *pUStack_38;

		pUStack_40 = 0x0;
		pUStack_38 = 0x0;
		pWVar1 = Wardraft_Combat_DeathScreenSettings.Get();
		pUVar2 = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
		UnityEngine_GameObject.ctor(pUVar2,"Plate");
		if (pUVar2 != null) {
			pUVar3 = UnityEngine_GameObject.get_transform(pUVar2);
			ppUVar6 = &this.root;
			*ppUVar6 = pUVar3;
			func_0x026009b8(ppUVar6,pUVar3);
			__this_00 = *ppUVar6;
			pUVar3 = UnityEngine_Component.get_transform(this);
			if (__this_00 != null) {
				UnityEngine_Transform.SetParent(__this_00,pUVar3,false);
				pUVar3 = *ppUVar6;
				if ((Wardraft_Match_MatchUi_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_Match_MatchUi.Panel(pUVar3,0.62,0.085,0x1374,&pUStack_38,&pUStack_40);
				if (pWVar1 != null) {
					pTVar4 = Wardraft_Match_MatchUi.Text(this.root,"Text", (UnityEngine_Vector3_o)(ZEXT412(0xbb03126f) << 0x40), (UnityEngine_Vector2_o)0x3d8f5c293f147ae1,pWVar1.causeSize * 0.8, pWVar1.footerSize * 0.7,pWVar1.titleColor,0x202,true,0x1379);
					ppTVar5 = &this.text;
					*ppTVar5 = pTVar4;
					func_0x026009b8(ppTVar5,pTVar4);
					if (*ppTVar5 != null) {
						TMPro_TMP_Text.set_characterSpacing(*ppTVar5,3.0);
						if ((*ppUVar6 != null) && (pUVar2 = UnityEngine_Component.get_gameObject(*ppUVar6), pUVar2 != null)) {
							UnityEngine_GameObject.SetActive(pUVar2,false);
							return;
						}
					}
				}
			}
		}
		ThrowNullReferenceException();
	}

	private void Place(bool snap)
	{
		bool bVar1;
		UnityEngine_Camera_o *x;
		UnityEngine_Transform_o *pUVar2;
		UnityEngine_Vector3_StaticFields *pUVar3;
		float fVar4;
		float fVar5;
		float fVar6;
		float fVar7;
		float fVar8;
		float fVar9;
		float fVar10;
		float fVar11;
		UnityEngine_Vector3_o UVar12;
		UnityEngine_Vector3_o b;

		x = UnityEngine_Camera.get_main();
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar1 = UnityEngine_Object.op_Equality(x,null);
		if (bVar1) {
			return;
		}
		if ((x == null) || (pUVar2 = UnityEngine_Component.get_transform(x), pUVar2 == null)) goto LAB_028648f8;
		UVar12 = UnityEngine_Transform.get_forward(pUVar2);
		fVar8 = UVar12.z;
		fVar7 = UVar12.y;
		fVar6 = UVar12.x;
		pUVar3 = UnityEngine_Vector3_TypeInfo.static_fields;
		fVar11 = (pUVar3.upVector).x;
		fVar10 = (pUVar3.upVector).y;
		fVar9 = (pUVar3.upVector).z;
		fVar4 = fVar9 * fVar9 + fVar11 * fVar11 + fVar10 * fVar10;
		if (UnityEngine_Mathf.Epsilon <= fVar4) {
			fVar5 = fVar8 * fVar9 + fVar6 * fVar11 + fVar7 * fVar10;
			fVar6 = fVar6 - (fVar11 * fVar5) / fVar4;
			fVar7 = fVar7 - (fVar10 * fVar5) / fVar4;
			fVar8 = fVar8 - (fVar9 * fVar5) / fVar4;
		}
		if (fVar6 * fVar6 + fVar7 * fVar7 + fVar8 * fVar8 < 0.0001) {
			pUVar2 = UnityEngine_Component.get_transform(x);
			if (pUVar2 == null) goto LAB_028648f8;
			UVar12 = UnityEngine_Transform.get_up(pUVar2);
			fVar8 = UVar12.z;
			fVar7 = UVar12.y;
			fVar6 = UVar12.x;
			pUVar3 = UnityEngine_Vector3_TypeInfo.static_fields;
			fVar11 = (pUVar3.upVector).x;
			fVar10 = (pUVar3.upVector).y;
			fVar9 = (pUVar3.upVector).z;
			fVar4 = fVar9 * fVar9 + fVar11 * fVar11 + fVar10 * fVar10;
			if (UnityEngine_Mathf.Epsilon <= fVar4) {
				fVar5 = fVar8 * fVar9 + fVar6 * fVar11 + fVar7 * fVar10;
				fVar6 = fVar6 - (fVar11 * fVar5) / fVar4;
				fVar7 = fVar7 - (fVar10 * fVar5) / fVar4;
				fVar8 = fVar8 - (fVar9 * fVar5) / fVar4;
			}
		}
		if ((System_Math_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		fVar9 = SQRT(fVar8 * fVar8 + fVar6 * fVar6 + fVar7 * fVar7);
		if (fVar9 <= 1e-05) {
			pUVar3 = UnityEngine_Vector3_TypeInfo.static_fields;
			fVar6 = (pUVar3.zeroVector).x;
			fVar7 = (pUVar3.zeroVector).y;
			fVar8 = (pUVar3.zeroVector).z;
			if (snap) goto LAB_02864790;
		LAB_02864708:
			UVar12 = this.placedFwd;
			fVar9 = UnityEngine_Time.get_unscaledDeltaTime();
			fVar9 = (float)func_0x05699b80(fVar9 * -3.0);
			b.y = fVar7;
			b.x = fVar6;
			b.z = fVar8;
			UVar12 = UnityEngine_Vector3.Slerp(UVar12,b,1.0 - fVar9);
			fVar8 = UVar12.z;
			fVar7 = UVar12.y;
			fVar6 = UVar12.x;
		}
		else {
			fVar6 = fVar6 / fVar9;
			fVar7 = fVar7 / fVar9;
			fVar8 = fVar8 / fVar9;
			if (!snap) goto LAB_02864708;
		LAB_02864790:
			if (this == null) goto LAB_028648f8;
		}
		(this.placedFwd).x = fVar6;
		(this.placedFwd).y = fVar7;
		(this.placedFwd).z = fVar8;
		pUVar2 = UnityEngine_Component.get_transform(x);
		if (pUVar2 != null) {
			UnityEngine_Transform.get_position(pUVar2);
			pUVar2 = UnityEngine_Component.get_transform(this);
			UVar12 = this.placedFwd;
			UnityEngine_Quaternion.LookRotation(UVar12,UnityEngine_Vector3.upVector);
			if (pUVar2 != null) {
				if (pcRam0000000005e1b380 == (code *)0x0) {
					pcRam0000000005e1b380 = (code *)func_0x026009d0(&UNK_011749d7 /* constant table: int[] {1953066581, 1735279993, 778399337, 1851880020} */,0);
				}
				(*pcRam0000000005e1b380)(pUVar2,&stack0xffffffffffffffd0,&stack0xffffffffffffffc0);
				return;
			}
		}
		LAB_028648f8:
		ThrowNullReferenceException();
	}

	private void LateUpdate()
	{
		bool bVar1;
		bool bVar2;
		UnityEngine_Camera_o *x;
		UnityEngine_Transform_o *pUVar3;
		ulong uVar4;
		UnityEngine_GameObject_o *pUVar5;
		MethodInfo *method_00;
		UnityEngine_Vector3_StaticFields *pUVar6;
		System_Func_bool__o *pSVar7;
		float fVar8;
		float fVar9;
		float fVar10;
		float fVar11;
		float fVar12;
		float fVar13;
		float fVar14;
		float fVar15;
		UnityEngine_Quaternion_o UVar16;
		UnityEngine_Vector3_o UVar17;
		UnityEngine_Vector3_o b;
		undefined8 uStack_40;

		fVar9 = UnityEngine_Time.get_unscaledTime();
		if ((fVar9 < this.until) && ((bVar1 = System_String.op_Equality(this.message,"NO INTERNET CONNECTION"), bVar1 || (bVar1 = System_String.op_Equality(this.message,"CONNECTION LOST"), bVar1)))) {
			if ((Wardraft_Loading_NetNotice_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar7 = Wardraft_Loading_NetNotice.OnlineNow;
			if (pSVar7 != null) {
				if ((Wardraft_Loading_NetNotice_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					pSVar7 = Wardraft_Loading_NetNotice.OnlineNow;
					if (pSVar7 == null) goto LAB_02864ba4;
				}
				uVar4 = (*(code *)pSVar7.invoke_impl)(pSVar7.method_code,pSVar7.method);
				if ((uVar4 & 1) != 0) {
					this.until = -1.0;
				}
			}
		}
		fVar9 = UnityEngine_Time.get_unscaledTime();
		if (this.until <= fVar9) {
			bVar1 = false;
		}
		else {
			if ((Wardraft_Loading_LoadingScreen_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = Wardraft_Loading_LoadingScreen.get_Active();
			if (bVar1) {
				fVar11 = this.until;
				fVar9 = UnityEngine_Time.get_unscaledDeltaTime();
				bVar1 = false;
				this.until = fVar11 + fVar9;
			}
			else {
				bVar1 = true;
			}
		}
		if ((this.root == null) || (pUVar5 = UnityEngine_Component.get_gameObject(this.root), pUVar5 == null)) {
		LAB_02864ba4:
			ThrowNullReferenceException();
		}
		bVar2 = UnityEngine_GameObject.get_activeSelf(pUVar5);
		if (bVar1 == bVar2) {
			if (bVar1 == false) {
				return;
			}
		}
		else {
			if ((this.root == null) || (pUVar5 = UnityEngine_Component.get_gameObject(this.root), pUVar5 == null)) goto LAB_02864ba4;
			method_00 = 0x0;
			UnityEngine_GameObject.SetActive(pUVar5,bVar1);
			if (bVar1 == false) {
				return;
			}
			Wardraft_Loading_NetNotice.Place(this,true,method_00);
		}
		x = UnityEngine_Camera.get_main();
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar1 = UnityEngine_Object.op_Equality(x,null);
		if (bVar1) {
			return;
		}
		if ((x != null) && (pUVar3 = UnityEngine_Component.get_transform(x), pUVar3 != null)) {
			UVar17 = UnityEngine_Transform.get_forward(pUVar3);
			fVar12 = UVar17.z;
			fVar11 = UVar17.y;
			fVar9 = UVar17.x;
			pUVar6 = UnityEngine_Vector3_TypeInfo.static_fields;
			fVar15 = (pUVar6.upVector).x;
			fVar14 = (pUVar6.upVector).y;
			fVar13 = (pUVar6.upVector).z;
			fVar8 = fVar13 * fVar13 + fVar15 * fVar15 + fVar14 * fVar14;
			if (UnityEngine_Mathf.Epsilon <= fVar8) {
				fVar10 = fVar12 * fVar13 + fVar9 * fVar15 + fVar11 * fVar14;
				fVar9 = fVar9 - (fVar15 * fVar10) / fVar8;
				fVar11 = fVar11 - (fVar14 * fVar10) / fVar8;
				fVar12 = fVar12 - (fVar13 * fVar10) / fVar8;
			}
			if (fVar9 * fVar9 + fVar11 * fVar11 + fVar12 * fVar12 < 0.0001) {
				pUVar3 = UnityEngine_Component.get_transform(x);
				if (pUVar3 == null) goto LAB_028648f8;
				UVar17 = UnityEngine_Transform.get_up(pUVar3);
				fVar12 = UVar17.z;
				fVar11 = UVar17.y;
				fVar9 = UVar17.x;
				pUVar6 = UnityEngine_Vector3_TypeInfo.static_fields;
				fVar15 = (pUVar6.upVector).x;
				fVar14 = (pUVar6.upVector).y;
				fVar13 = (pUVar6.upVector).z;
				fVar8 = fVar13 * fVar13 + fVar15 * fVar15 + fVar14 * fVar14;
				if (UnityEngine_Mathf.Epsilon <= fVar8) {
					fVar10 = fVar12 * fVar13 + fVar9 * fVar15 + fVar11 * fVar14;
					fVar9 = fVar9 - (fVar15 * fVar10) / fVar8;
					fVar11 = fVar11 - (fVar14 * fVar10) / fVar8;
					fVar12 = fVar12 - (fVar13 * fVar10) / fVar8;
				}
			}
			if ((System_Math_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			fVar13 = SQRT(fVar12 * fVar12 + fVar9 * fVar9 + fVar11 * fVar11);
			if (fVar13 <= 1e-05) {
				pUVar6 = UnityEngine_Vector3_TypeInfo.static_fields;
				fVar9 = (pUVar6.zeroVector).x;
				fVar11 = (pUVar6.zeroVector).y;
				fVar12 = (pUVar6.zeroVector).z;
			}
			else {
				fVar9 = fVar9 / fVar13;
				fVar11 = fVar11 / fVar13;
				fVar12 = fVar12 / fVar13;
			}
			UVar17 = this.placedFwd;
			fVar13 = UnityEngine_Time.get_unscaledDeltaTime();
			fVar13 = (float)func_0x05699b80(fVar13 * -3.0);
			b.y = fVar11;
			b.x = fVar9;
			b.z = fVar12;
			UVar17 = UnityEngine_Vector3.Slerp(UVar17,b,1.0 - fVar13);
			(this.placedFwd).x = UVar17.x;
			(this.placedFwd).y = UVar17.y;
			(this.placedFwd).z = UVar17.z;
			pUVar3 = UnityEngine_Component.get_transform(x);
			if (pUVar3 != null) {
				UnityEngine_Transform.get_position(pUVar3);
				pUVar3 = UnityEngine_Component.get_transform(this);
				UVar17 = this.placedFwd;
				UVar16 = UnityEngine_Quaternion.LookRotation(UVar17,UnityEngine_Vector3.upVector);
				if (pUVar3 != null) {
					uStack_40 = UVar16._0_8_;
					if (pcRam0000000005e1b380 == (code *)0x0) {
						pcRam0000000005e1b380 = (code *)func_0x026009d0(&UNK_011749d7 /* constant table: int[] {1953066581, 1735279993, 778399337, 1851880020} */,0);
					}
					(*pcRam0000000005e1b380)(pUVar3,&stack0xffffffffffffffd0,&uStack_40);
					return;
				}
			}
		}
		LAB_028648f8:
		ThrowNullReferenceException();
	}

	public void .ctor()
	{
		this.until = -1.0;
		this.message = "";
		func_0x026009b8();
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return;
	}

	private static void .cctor()
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		System_String_o **ppSVar4;

		ppSVar4 = &Wardraft_Loading_NetNotice._Last_k__BackingField;
		*ppSVar4 = "";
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
}

