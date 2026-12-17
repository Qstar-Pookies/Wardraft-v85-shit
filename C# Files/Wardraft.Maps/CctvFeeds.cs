// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: Wardraft.Maps
[DefaultExecutionOrder(900)]
public class CctvFeeds : MonoBehaviour // TypeDefIndex: 571
{
	// Fields
	public CctvMonitor[] monitors; // 0x20
	[Tooltip("The rooms with feed monitors (map-local footprints).")]
	public MapRoom[] rooms; // 0x28
	[Tooltip("Map-local boxes (the CCTV building + a margin): the feeds update live while the local head is inside one; elsewhere every screen keeps its last frame.")]
	public Bounds[] liveZones; // 0x30
	[CompilerGenerated]
	private static int <RendersTotal>k__BackingField; // 0x0
	[CompilerGenerated]
	private static bool <LocalInRoom>k__BackingField; // 0x4
	[CompilerGenerated]
	private static bool <LocalLive>k__BackingField; // 0x5
	public static Nullable<bool> TestInRoom; // 0x6
	[CompilerGenerated]
	private int[] <RendersPerCamera>k__BackingField; // 0x38
	private RenderTexture[] rts; // 0x40
	private int lastRenderFrame; // 0x48
	private int warmNext; // 0x4C
	private float startAt; // 0x50
	private float[] nextAt; // 0x58
	private Camera cam; // 0x60
	private MapBreakables map; // 0x68
	[CompilerGenerated]
	private bool <Warmed>k__BackingField; // 0x70
	public const int MinFramesBetweenRenders = 3;

	// Properties
	public static int RendersTotal { get; set; }
	public static bool LocalInRoom { get; set; }
	public static bool LocalLive { get; set; }
	public int[] RendersPerCamera { get; set; }
	public bool Warmed { get; set; }

	// Methods

	[CompilerGenerated]
	public static int get_RendersTotal()
	{
		return Wardraft_Maps_CctvFeeds._RendersTotal_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_RendersTotal(int value)
	{
		Wardraft_Maps_CctvFeeds._RendersTotal_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public static bool get_LocalInRoom()
	{
		return Wardraft_Maps_CctvFeeds._LocalInRoom_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_LocalInRoom(bool value)
	{
		Wardraft_Maps_CctvFeeds._LocalInRoom_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public static bool get_LocalLive()
	{
		return Wardraft_Maps_CctvFeeds._LocalLive_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_LocalLive(bool value)
	{
		Wardraft_Maps_CctvFeeds._LocalLive_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public int[] get_RendersPerCamera()
	{
		return this._RendersPerCamera_k__BackingField;
	}

	[CompilerGenerated]
	private void set_RendersPerCamera(int[] value)
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		System_Int32_array **ppSVar4;

		ppSVar4 = &this._RendersPerCamera_k__BackingField;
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

	private void Start()
	{
		bool bVar1;
		Wardraft_Maps_MapBreakables_o *pWVar2;
		Wardraft_Maps_CctvSettings_o *s;
		MethodInfo *in_x3;
		Wardraft_Maps_CctvCamera_array *pWVar3;
		Wardraft_Maps_MapBreakables_o **ppWVar4;
		float fVar5;

		pWVar2 =  UnityEngine_Component.GetComponent<object>(this,  Method_UnityEngine_Component_GetComponent<MapBreakables>__);
		ppWVar4 = &this.map;
		*ppWVar4 = pWVar2;
		func_0x026009b8(ppWVar4,pWVar2);
		pWVar2 = *ppWVar4;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(pWVar2,null);
		if (bVar1) {
			if (*ppWVar4 == null) {
		LAB_028233b4:
				ThrowNullReferenceException();
			}
			pWVar3 = (*ppWVar4).cameras;
			if ((pWVar3 != null) && (pWVar3.Length != 0)) {
				s = Wardraft_Maps_CctvSettings.get_Active(0x1);
				if ((*ppWVar4 == null) || (pWVar3 = (*ppWVar4).cameras, pWVar3 == null)) goto LAB_028233b4;
				Wardraft_Maps_CctvFeeds.Create(this,(int)pWVar3.Length,s,in_x3);
				this.warmNext = 0;
				fVar5 = UnityEngine_Time.get_realtimeSinceStartup();
				this.startAt = fVar5;
			}
		}
		return;
	}

	[CompilerGenerated]
	public bool get_Warmed()
	{
		return this._Warmed_k__BackingField;
	}

	[CompilerGenerated]
	private void set_Warmed(bool value)
	{
		this._Warmed_k__BackingField = value;
		return;
	}

	private void OnDestroy()
	{
		uint uVar1;
		bool bVar2;
		UnityEngine_Object_o *obj;
		ulong uVar3;
		Wardraft_Maps_CctvFeeds_StaticFields *pWVar4;
		UnityEngine_RenderTexture_o *__this_00;
		UnityEngine_Camera_o *x;
		UnityEngine_RenderTexture_array *pUVar5;
		ulong uVar6;

		pUVar5 = this.rts;
		if ((pUVar5 != null) && (0 < (int)pUVar5.Length)) {
			uVar6 = 0;
			uVar3 = pUVar5.Length & 0xffffffff;
			do {
				__this_00 = pUVar5[uVar6];
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar2 = UnityEngine_Object.op_Inequality(__this_00,null);
				if (bVar2) {
					if (__this_00 == null) goto LAB_02823bac;
					UnityEngine_RenderTexture.Release(__this_00);
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					UnityEngine_Object.Destroy(__this_00);
				}
				uVar1 = (uint)pUVar5.Length;
				uVar3 = (ulong)uVar1;
				uVar6 = uVar6 + 1;
			} while ((long)uVar6 < (long)(int)uVar1);
		}
		x = this.cam;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = UnityEngine_Object.op_Inequality(x,null);
		if (bVar2) {
			if (this.cam == null) {
		LAB_02823bac:
				ThrowNullReferenceException();
			}
			obj =  UnityEngine_Component.get_gameObject(this.cam);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			UnityEngine_Object.Destroy(obj);
		}
		pWVar4 = Wardraft_Maps_CctvFeeds_TypeInfo.static_fields;
		pWVar4._LocalLive_k__BackingField = false;
		if (cRam0000000005e09aab == '\0') {
			func_0x02600a0c(&Wardraft_Maps_CctvFeeds_TypeInfo);
			cRam0000000005e09aab = '\x01';
			pWVar4 = Wardraft_Maps_CctvFeeds_TypeInfo.static_fields;
		}
		pWVar4._LocalInRoom_k__BackingField = false;
		return;
	}

	private Transform Head()
	{
		bool bVar1;
		UnityEngine_Camera_o *pUVar2;
		UnityEngine_Transform_o *pUVar3;
		MethodInfo *extraout_x1;
		GorillaLocomotion_Player_o *x;
		UnityEngine_Object_o *x_00;

		x = GorillaLocomotion_Player._instance;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(x,null);
		if (bVar1) {
			if (x == null) goto LAB_02823c6c;
			x_00 = x.headCollider;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Inequality(x_00,null);
			if (bVar1) {
				pUVar2 = x.headCollider;
				if (pUVar2 == null) goto LAB_02823c6c;
				goto LAB_02823cb0;
			}
		}
		pUVar2 = UnityEngine_Camera.get_main();
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar1 = UnityEngine_Object.op_Inequality(pUVar2,null);
		if (!bVar1) {
			return 0x0;
		}
		pUVar2 = UnityEngine_Camera.get_main();
		if (pUVar2 != null) {
		LAB_02823cb0:
			if (pcRam0000000005e1ad48 == (code *)0x0) {
				pcRam0000000005e1ad48 = (code *)func_0x026009d0(&UNK_0118d537 /* constant table: int[] {1953066581, 1735279993, 778399337, 1886220099} */);
			}
			pUVar3 = (*pcRam0000000005e1ad48)(pUVar2);
			return pUVar3;
		}
		LAB_02823c6c:
		ThrowNullReferenceException();
	}

	private bool HeadInRoom(Vector3 l)
	{
		uint uVar1;
		bool bVar2;
		ulong uVar3;
		Wardraft_Maps_MapRoom_o *x;
		Wardraft_Maps_MapRoom_array *pWVar4;
		ulong uVar5;

		pWVar4 = this.rooms;
		if ((pWVar4 != null) && (0 < (int)pWVar4.Length)) {
			uVar5 = 0;
			uVar3 = pWVar4.Length & 0xffffffff;
			do {
				x = pWVar4[uVar5];
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar2 = UnityEngine_Object.op_Inequality(x,null);
				if (bVar2) {
					if (((((x.min).x + -0.2 < l.x) && (l.x < (x.max).x + 0.2)) && ((x.min).y + -0.2 < l.z)) && (((l.z < (x.max).y + 0.2 && (x.floorY + -0.5 < l.y)) && (l.y < x.floorY + x.height + 0.3)))) {
						return true;
					}
				}
				uVar1 = (uint)pWVar4.Length;
				uVar3 = (ulong)uVar1;
				uVar5 = uVar5 + 1;
			} while ((long)uVar5 < (long)(int)uVar1);
		}
		return false;
	}

	private bool HeadInLiveZone(Vector3 l)
	{
		uint uVar1;
		bool bVar2;
		ulong uVar3;
		UnityEngine_Bounds_array *pUVar4;
		ulong uVar5;
		UnityEngine_Bounds_o *pUVar6;
		UnityEngine_Bounds_o UStack_60;

		UStack_60.m_Center.x = 0.0;
		UStack_60.m_Center.y = 0.0;
		UStack_60.m_Center.z = 0.0;
		UStack_60.m_Extents.x = 0.0;
		UStack_60.m_Extents.y = 0.0;
		UStack_60.m_Extents.z = 0.0;
		pUVar4 = this.liveZones;
		if ((pUVar4 != null) && (0 < (int)pUVar4.Length)) {
			uVar5 = 0;
			uVar3 = pUVar4.Length & 0xffffffff;
			pUVar6 = pUVar4.m_Items;
			do {
				UStack_60._8_8_ = *(undefined8 *)&(pUVar6.m_Center).z;
				UStack_60.m_Center.x = (pUVar6.m_Center).x;
				UStack_60.m_Center.y = (pUVar6.m_Center).y;
				UStack_60.m_Extents.y = (pUVar6.m_Extents).y;
				UStack_60.m_Extents.z = (pUVar6.m_Extents).z;
				bVar2 = UnityEngine_Bounds.Contains(&UStack_60,l);
				if (bVar2) {
					return true;
				}
				uVar1 = (uint)pUVar4.Length;
				uVar3 = (ulong)uVar1;
				uVar5 = uVar5 + 1;
				pUVar6 = pUVar6 + 1;
			} while ((long)uVar5 < (long)(int)uVar1);
		}
		return false;
	}

	private void LateUpdate()
	{
		uint uVar1;
		bool bVar2;
		bool bVar3;
		int iVar4;
		UnityEngine_Transform_o *pUVar5;
		UnityEngine_Transform_o *pUVar6;
		Wardraft_Maps_CctvSettings_o *s;
		System_Nullable_bool__o *__this_00;
		Wardraft_Maps_CctvFeeds_o *__this_01;
		uint uVar7;
		MethodInfo *extraout_x1;
		MethodInfo *method_00;
		MethodInfo *method_01;
		MethodInfo *method_02;
		MethodInfo *method_03;
		UnityEngine_Texture_o *feed;
		MethodInfo *in_x3;
		MethodInfo *in_x4;
		Wardraft_Maps_CctvFeeds_StaticFields *pWVar8;
		UnityEngine_RenderTexture_array *pUVar9;
		ulong uVar10;
		System_Single_array *pSVar11;
		Wardraft_Maps_MapBreakables_o **ppWVar12;
		Wardraft_Maps_CctvCamera_array *pWVar13;
		Wardraft_Maps_MapBreakables_o *pWVar14;
		Wardraft_Maps_MapDefinition_o *pWVar15;
		Wardraft_Maps_CctvMonitor_o *__this_02;
		uint uVar16;
		Wardraft_Maps_CctvMonitor_array *pWVar17;
		UnityEngine_RenderTexture_o *x;
		long lVar18;
		Wardraft_Maps_CctvCamera_o *pWVar19;
		ulong uVar20;
		float fVar21;
		float fVar22;
		float fVar23;
		UnityEngine_Vector3_o UVar24;
		UnityEngine_Vector3_o l;

		ppWVar12 = &this.map;
		pWVar14 = *ppWVar12;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar2 = UnityEngine_Object.op_Equality(pWVar14,null);
		if (bVar2) {
			pWVar14 =  UnityEngine_Component.GetComponent<object>(this,  Method_UnityEngine_Component_GetComponent<MapBreakables>__);
			this.map = pWVar14;
			func_0x026009b8(ppWVar12,pWVar14);
		}
		pWVar14 = *ppWVar12;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = UnityEngine_Object.op_Equality(pWVar14,null);
		if (bVar2) {
		LAB_028240c0:
			pWVar8 = Wardraft_Maps_CctvFeeds_TypeInfo.static_fields;
			pWVar8._LocalLive_k__BackingField = false;
			if (cRam0000000005e09aab == '\0') {
				func_0x02600a0c(&Wardraft_Maps_CctvFeeds_TypeInfo);
				cRam0000000005e09aab = '\x01';
				pWVar8 = Wardraft_Maps_CctvFeeds_TypeInfo.static_fields;
			}
			pWVar8._LocalInRoom_k__BackingField = false;
			return;
		}
		pWVar15 = Wardraft_Maps_MapState._Current_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = UnityEngine_Object.op_Equality(pWVar15,null);
		if (bVar2) goto LAB_028240c0;
		pWVar15 = Wardraft_Maps_MapState._Current_k__BackingField;
		if (pWVar15 == null) goto LAB_0282466c;
		pUVar5 = UnityEngine_Component.get_transform(pWVar15);
		pUVar6 = UnityEngine_Component.get_transform(this);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar2 = UnityEngine_Object.op_Inequality(pUVar5,pUVar6);
		if (bVar2) goto LAB_028240c0;
		s = Wardraft_Maps_CctvSettings.get_Active();
		if (*ppWVar12 == null) goto LAB_0282466c;
		pWVar13 = (*ppWVar12).cameras;
		if (pWVar13 == null) {
			return;
		}
		if (this.rts == null) {
			uVar7 = (uint)pWVar13.Length;
		LAB_02824174:
			Wardraft_Maps_CctvFeeds.Create(this,uVar7,s,in_x3);
			this.warmNext = 0;
		LAB_02824184:
			if ((Wardraft_Maps_MapRenderWarmup_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Maps_MapRenderWarmup_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Maps_MapRenderWarmup._Done_k__BackingField == false) && (fVar21 = UnityEngine_Time.get_realtimeSinceStartup(), fVar21 - this.startAt < 12.0)) {
		LAB_02824644:
				pWVar17 = this.monitors;
				if ((pWVar17 != null) && (0 < (int)pWVar17.Length)) {
					uVar20 = 0;
					uVar10 = pWVar17.Length & 0xffffffff;
					do {
						if (uVar10 <= uVar20) goto LAB_028247d8;
						__this_02 = pWVar17[uVar20];
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar2 = UnityEngine_Object.op_Equality(__this_02,null);
						if (!bVar2) {
							if (__this_02 == null) {
		LAB_028247dc:
								ThrowNullReferenceException();
							}
							uVar7 = __this_02.cam;
							if ((int)uVar7 < 0) {
		LAB_02824758:
								uVar7 = 2;
								feed = 0x0;
							}
							else {
								if (pWVar13 == null) goto LAB_028247dc;
								uVar16 = (uint)pWVar13.Length;
								if ((int)uVar16 <= (int)uVar7) goto LAB_02824758;
								if (uVar16 <= uVar7) {
		LAB_028247d8:
									ThrowIndexOutOfRangeException();
								}
								pWVar19 = pWVar13[uVar7];
								if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								bVar2 = UnityEngine_Object.op_Equality(pWVar19,null);
								if (bVar2) goto LAB_02824758;
								pUVar9 = this.rts;
								if (pUVar9 == null) goto LAB_028247dc;
								uVar7 = __this_02.cam;
								if (((uint)pUVar9.Length <= uVar7) || ((uint)pWVar13.Length <= uVar7)) goto LAB_028247d8;
								if (pWVar13[(int)uVar7] == null) goto LAB_028247dc;
								feed = pUVar9[(int)uVar7];
								uVar7 = (uint)pWVar13[(int)uVar7]._Broken_k__BackingField;
							}
							Wardraft_Maps_CctvMonitor.Show(__this_02,feed,uVar7,in_x3);
						}
						uVar7 = (uint)pWVar17.Length;
						uVar10 = (ulong)uVar7;
						uVar20 = uVar20 + 1;
					} while ((long)uVar20 < (long)(int)uVar7);
				}
				return;
			}
			uVar7 = this.warmNext;
			method_00 = (ulong)uVar7;
			if (-1 < (int)uVar7) {
				if ((int)uVar7 < (int)pWVar13.Length) {
					in_x3 = 0x0;
					Wardraft_Maps_CctvFeeds.RenderFeed(this,uVar7,s,false,in_x4);
					this.warmNext = this.warmNext + 1;
					goto LAB_02824644;
				}
				this.warmNext = -1;
				this._Warmed_k__BackingField = true;
			}
		}
		else {
			uVar7 = (uint)pWVar13.Length;
			method_00 = (ulong)uVar7;
			if ((uint)this.rts.Length != uVar7) goto LAB_02824174;
			if (-1 < this.warmNext) goto LAB_02824184;
		}
		__this_00 = &Wardraft_Maps_CctvFeeds.TestInRoom;
		if (__this_00.hasValue == false) {
			pUVar5 = Wardraft_Maps_CctvFeeds.Head(__this_00,method_00);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar2 = UnityEngine_Object.op_Inequality(pUVar5,null);
			if (bVar2) {
				pUVar6 = UnityEngine_Component.get_transform(this);
				if ((pUVar5 == null) || (UVar24 = UnityEngine_Transform.get_position(pUVar5), pUVar6 == null)) goto LAB_0282466c;
				UVar24 = UnityEngine_Transform.InverseTransformPoint(pUVar6,UVar24);
				fVar22 = UVar24.z;
				fVar23 = UVar24.y;
				fVar21 = UVar24.x;
			}
			else {
				fVar21 = 1e+06;
				fVar22 = 0.0;
				fVar23 = 0.0;
			}
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = UnityEngine_Object.op_Inequality(pUVar5,null);
			if ((bVar2) && (UVar24.y = fVar23, UVar24.x = fVar21, UVar24.z = fVar22, bVar2 = Wardraft_Maps_CctvFeeds.HeadInRoom(this,UVar24,method_01), bVar2)) {
				bVar2 = true;
				bVar3 = true;
			}
			else {
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar2 = UnityEngine_Object.op_Inequality(pUVar5,null);
				if (bVar2) {
					l.y = fVar23;
					l.x = fVar21;
					l.z = fVar22;
					bVar2 = Wardraft_Maps_CctvFeeds.HeadInLiveZone(this,l,method_02);
				}
				else {
					bVar2 = false;
				}
				bVar3 = false;
			}
		}
		else {
			bVar3 = System_Nullable<bool>.get_Value(__this_00,Method_System_Nullable<bool>_get_Value__);
			bVar2 = bVar3;
		}
		pWVar8 = Wardraft_Maps_CctvFeeds_TypeInfo.static_fields;
		pWVar8._LocalInRoom_k__BackingField = bVar3;
		if (cRam0000000005e09aaa == '\0') {
			func_0x02600a0c(&Wardraft_Maps_CctvFeeds_TypeInfo);
			cRam0000000005e09aaa = '\x01';
			pWVar8 = Wardraft_Maps_CctvFeeds_TypeInfo.static_fields;
		}
		pWVar8._LocalLive_k__BackingField = bVar2;
		pUVar9 = this.rts;
		if (pUVar9 != null) {
			lVar18 = 4;
			do {
				uVar7 = (uint)pUVar9.Length;
				uVar20 = lVar18 - 4;
				if ((long)(int)uVar7 <= (long)uVar20) {
					if (bVar2 == false) goto LAB_02824644;
					fVar21 = UnityEngine_Time.get_unscaledTime();
					pUVar5 = 0x0;
					if ((Wardraft_Maps_CctvFeeds.TestInRoom).hasValue == false) {
						pUVar5 = Wardraft_Maps_CctvFeeds.Head(__this_01,method_03);
					}
					if ((int)pWVar13.Length < 1) goto LAB_02824644;
					uVar20 = 0;
					uVar10 = pWVar13.Length & 0xffffffff;
					fVar23 = 3.4028235e+38;
					uVar7 = 0xffffffff;
					goto LAB_028244e0;
				}
				if (uVar7 <= uVar20) goto LAB_02824670;
				x = pUVar9[lVar18 + -4];
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar3 = UnityEngine_Object.op_Inequality(x,null);
				if (bVar3) {
					pUVar9 = this.rts;
					if (pUVar9 == null) break;
					if ((uint)pUVar9.Length <= uVar20) goto LAB_02824670;
					if (pUVar9[lVar18 + -4] == null) break;
					bVar3 = UnityEngine_RenderTexture.IsCreated(pUVar9[lVar18 + -4]);
					if (!bVar3) {
						pUVar9 = this.rts;
						if (pUVar9 == null) break;
						if ((uint)pUVar9.Length <= uVar20) goto LAB_02824670;
						if (pUVar9[lVar18 + -4] == null) break;
						UnityEngine_RenderTexture.Create(pUVar9[lVar18 + -4]);
						in_x3 = 0x0;
						Wardraft_Maps_CctvFeeds.RenderFeed(this,(int)lVar18 + -4,s,false,in_x4);
					}
				}
				pUVar9 = this.rts;
				lVar18 = lVar18 + 1;
			} while (pUVar9 != null);
		}
		LAB_0282466c:
		ThrowNullReferenceException();
		while( true ) {
			pWVar19 = pWVar13[uVar20];
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = UnityEngine_Object.op_Equality(pWVar19,null);
			fVar22 = fVar23;
			uVar16 = uVar7;
			if (!bVar2) {
				if ((uint)pWVar13.Length <= uVar20) goto LAB_02824670;
				pWVar19 = pWVar13[uVar20];
				if (pWVar19 == null) goto LAB_0282466c;
				if (pWVar19._Broken_k__BackingField == false) {
					pUVar6 = pWVar19.view;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar2 = UnityEngine_Object.op_Equality(pUVar6,null);
					if (!bVar2) {
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar2 = UnityEngine_Object.op_Inequality(pUVar5,null);
						if ((!bVar2) || (bVar2 = Wardraft_Maps_CctvFeeds.FeedInView(this,(uint)uVar20,pUVar5,in_x3), bVar2))
						{
							pSVar11 = this.nextAt;
							if (pSVar11 == null) goto LAB_0282466c;
							if ((uint)pSVar11.Length <= uVar20) goto LAB_02824670;
							fVar22 = pSVar11[uVar20];
							uVar16 = (uint)uVar20;
							if (fVar21 < fVar22 || fVar23 <= fVar22) {
								fVar22 = fVar23;
								uVar16 = uVar7;
							}
						}
					}
				}
			}
			fVar23 = fVar22;
			uVar1 = (uint)pWVar13.Length;
			uVar10 = (ulong)uVar1;
			uVar20 = uVar20 + 1;
			uVar7 = uVar16;
			if ((long)(int)uVar1 <= (long)uVar20) break;
		LAB_028244e0:
			if (uVar10 <= uVar20) goto LAB_02824670;
		}
		if ((-1 < (int)uVar16) && (iVar4 = UnityEngine_Time.get_frameCount(), 2 < iVar4 - this.lastRenderFrame)) {
			if ((s == null) || (pSVar11 = this.nextAt, pSVar11 == null)) goto LAB_0282466c;
			if ((uint)pSVar11.Length <= uVar16) {
		LAB_02824670:
				ThrowIndexOutOfRangeException();
			}
			fVar23 = s.fps;
			if (fVar23 <= 1.0) {
				fVar23 = 1.0;
			}
			fVar23 = 1.0 / fVar23 + pSVar11[uVar16];
			if (fVar21 <= fVar23) {
				fVar21 = fVar23;
			}
			in_x3 = 0x1;
			pSVar11[uVar16] = fVar21;
			Wardraft_Maps_CctvFeeds.RenderFeed(this,uVar16,s,true,in_x4);
		}
		goto LAB_02824644;
	}

	private bool FeedInView(int i, Transform head)
	{
		uint uVar1;
		bool bVar2;
		UnityEngine_Transform_o *__this_00;
		ulong uVar3;
		Wardraft_Maps_CctvMonitor_o *x;
		Wardraft_Maps_CctvMonitor_array *pWVar4;
		ulong uVar5;
		float fVar6;
		float fVar7;
		float fVar8;
		float fVar9;
		UnityEngine_Vector3_o UVar10;
		UnityEngine_Vector3_o UVar11;
		UnityEngine_Vector3_o UVar12;

		if (this.monitors == null) {
			return true;
		}
		if (head != null) {
			UVar10 = UnityEngine_Transform.get_position(head);
			UVar11 = UnityEngine_Transform.get_forward(head);
			pWVar4 = this.monitors;
			if (pWVar4 != null) {
				if (0 < (int)pWVar4.Length) {
					uVar5 = 0;
					uVar3 = pWVar4.Length & 0xffffffff;
					do {
						x = pWVar4[uVar5];
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar2 = UnityEngine_Object.op_Equality(x,null);
						if (!bVar2) {
							if (x == null) goto LAB_02824d40;
							if (x.cam == i) {
								__this_00 = UnityEngine_Component.get_transform(x);
								if (__this_00 == null) goto LAB_02824d40;
								UVar12 = UnityEngine_Transform.get_position(__this_00);
								if ((System_Math_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								fVar6 = UVar12.x - UVar10.x;
								fVar7 = UVar12.y - UVar10.y;
								fVar8 = UVar12.z - UVar10.z;
								fVar9 = SQRT(fVar8 * fVar8 + fVar6 * fVar6 + fVar7 * fVar7);
								if (fVar9 <= 30.0) {
									if (fVar9 < 1.5) {
										return true;
									}
									if (0.17 < UVar11.z * (fVar8 / fVar9) + UVar11.x * (fVar6 / fVar9) + UVar11.y * (fVar7 / fVar9)) {
										return true;
									}
								}
							}
						}
						uVar1 = (uint)pWVar4.Length;
						uVar3 = (ulong)uVar1;
						uVar5 = uVar5 + 1;
					} while ((long)uVar5 < (long)(int)uVar1);
				}
				return false;
			}
		}
		LAB_02824d40:
		ThrowNullReferenceException();
	}

	private void BindMonitors(CctvCamera[] cams)
	{
		uint uVar1;
		bool bVar2;
		UnityEngine_Texture_o *feed;
		uint uVar3;
		MethodInfo *in_x3;
		ulong uVar4;
		UnityEngine_RenderTexture_array *pUVar5;
		Wardraft_Maps_CctvMonitor_o *__this_00;
		Wardraft_Maps_CctvCamera_o *x;
		Wardraft_Maps_CctvMonitor_array *pWVar6;
		ulong uVar7;

		pWVar6 = this.monitors;
		if ((pWVar6 != null) && (0 < (int)pWVar6.Length)) {
			uVar7 = 0;
			uVar4 = pWVar6.Length & 0xffffffff;
			do {
				if (uVar4 <= uVar7) goto LAB_028247d8;
				__this_00 = pWVar6[uVar7];
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar2 = UnityEngine_Object.op_Equality(__this_00,null);
				if (!bVar2) {
					if (__this_00 == null) {
		LAB_028247dc:
						ThrowNullReferenceException();
					}
					uVar3 = __this_00.cam;
					if ((int)uVar3 < 0) {
		LAB_02824758:
						uVar3 = 2;
						feed = 0x0;
					}
					else {
						if (cams == null) goto LAB_028247dc;
						uVar1 = (uint)cams.Length;
						if ((int)uVar1 <= (int)uVar3) goto LAB_02824758;
						if (uVar1 <= uVar3) {
		LAB_028247d8:
							ThrowIndexOutOfRangeException();
						}
						x = cams[uVar3];
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar2 = UnityEngine_Object.op_Equality(x,null);
						if (bVar2) goto LAB_02824758;
						pUVar5 = this.rts;
						if (pUVar5 == null) goto LAB_028247dc;
						uVar3 = __this_00.cam;
						if (((uint)pUVar5.Length <= uVar3) || ((uint)cams.Length <= uVar3)) goto LAB_028247d8;
						if (cams[(int)uVar3] == null) goto LAB_028247dc;
						feed = pUVar5[(int)uVar3];
						uVar3 = (uint)cams[(int)uVar3]._Broken_k__BackingField;
					}
					Wardraft_Maps_CctvMonitor.Show(__this_00,feed,uVar3,in_x3);
				}
				uVar3 = (uint)pWVar6.Length;
				uVar4 = (ulong)uVar3;
				uVar7 = uVar7 + 1;
			} while ((long)uVar7 < (long)(int)uVar3);
		}
		return;
	}

	private void RenderFeed(int i, CctvSettings s, bool count)
	{
		uint uVar1;
		UnityEngine_Color_o value;
		bool bVar2;
		int iVar3;
		UnityEngine_Camera_o *pUVar4;
		UnityEngine_RenderTexture_array *pUVar5;
		Wardraft_Maps_CctvFeeds_StaticFields *pWVar6;
		System_Int32_array *pSVar7;
		Wardraft_Maps_CctvCamera_o *x;
		UnityEngine_Transform_o *pUVar8;
		UnityEngine_RenderTexture_o *x_00;
		Wardraft_Maps_CctvCamera_array *pWVar9;
		UnityEngine_Transform_o *__this_00;
		Wardraft_Maps_CctvCamera_o **ppWVar10;
		UnityEngine_Vector3_o position;
		UnityEngine_Quaternion_o rotation;
		UnityEngine_Color_o UStack_80;
		int aiStack_68 [2];

		aiStack_68[0] = 0;
		aiStack_68[1] = 0;
		UStack_80.r = 0.0;
		UStack_80.g = 0.0;
		UStack_80.b = 0.0;
		UStack_80.a = 0.0;
		if (this.map == null) {
		LAB_02824b2c:
			ThrowNullReferenceException();
		}
		if (-1 < i) {
			pWVar9 = this.map.cameras;
			if (pWVar9 == null) goto LAB_02824b2c;
			uVar1 = (uint)pWVar9.Length;
			if (i < (int)uVar1) {
				if ((uint)i < uVar1) {
					ppWVar10 = pWVar9.m_Items + (uint)i;
					x = *ppWVar10;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar2 = UnityEngine_Object.op_Equality(x,null);
					if (bVar2) {
						return;
					}
					if ((uint)i < (uint)pWVar9.Length) {
						if (*ppWVar10 != null) {
							pUVar8 = (*ppWVar10).view;
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							bVar2 = UnityEngine_Object.op_Equality(pUVar8,null);
							if (bVar2) {
								return;
							}
							pUVar5 = this.rts;
							if (pUVar5 != null) {
								if ((uint)i < (uint)pUVar5.Length) {
									x_00 = pUVar5[(uint)i];
									if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									bVar2 = UnityEngine_Object.op_Equality(x_00,null);
									if (bVar2) {
										return;
									}
									if ((uint)i < (uint)pWVar9.Length) {
										if ((*ppWVar10 != null) && (this.cam != null)) {
											__this_00 = (*ppWVar10).view;
											pUVar8 = UnityEngine_Component.get_transform(this.cam);
											if (__this_00 != null) {
												position = UnityEngine_Transform.get_position(__this_00);
												rotation = UnityEngine_Transform.get_rotation(__this_00);
												if (pUVar8 != null) {
													UnityEngine_Transform.SetPositionAndRotation(pUVar8,position,rotation);
													pUVar5 = this.rts;
													if (pUVar5 != null) {
														if ((uint)pUVar5.Length <= (uint)i) goto LAB_02824b30;
														if (((this.cam != null) && (UnityEngine_Camera.set_targetTexture(this.cam,pUVar5[(uint)i]), s != null)) && (this.cam != null)) {
															UnityEngine_Camera.set_fieldOfView(this.cam,s.fieldOfView);
															if (this.cam != null) {
																UnityEngine_Camera.set_farClipPlane(this.cam,s.farClip);
																pUVar4 = UnityEngine_Camera.get_main();
																Wardraft_CargoPlane_CloudFall.HeadLook(pUVar4,aiStack_68 + 1,aiStack_68,&UStack_80);
																pUVar4 = this.cam;
																iVar3 = Wardraft_Player_FirstPersonVisibility.MirrorCullingMask(aiStack_68[1]);
																if (pUVar4 != null) {
																	UnityEngine_Camera.set_cullingMask(pUVar4,iVar3);
																	if (this.cam != null) {
																		UnityEngine_Camera.set_clearFlags(this.cam,aiStack_68[0]);
																		if (this.cam != null) {
																			value.b = UStack_80.b;
																			value.a = UStack_80.a;
																			value.r = UStack_80.r;
																			value.g = UStack_80.g;
																			UnityEngine_Camera.set_backgroundColor(this.cam,value);
																			if (this.cam != null) {
																				UnityEngine_Camera.Render(this.cam);
																				if (!count) {
																					return;
																				}
																				iVar3 = UnityEngine_Time.get_frameCount();
																				this.lastRenderFrame = iVar3;
																				pWVar6 = Wardraft_Maps_CctvFeeds_TypeInfo.static_fields;
																				iVar3 = pWVar6._RendersTotal_k__BackingField;
																				if (cRam0000000005e09aae == '\0') {
																					func_0x02600a0c(&Wardraft_Maps_CctvFeeds_TypeInfo);
																					cRam0000000005e09aae = '\x01';
																					pWVar6 = Wardraft_Maps_CctvFeeds_TypeInfo.static_fields;
																				}
																				pWVar6._RendersTotal_k__BackingField = iVar3 + 1;
																				pSVar7 = this._RendersPerCamera_k__BackingField;
																				if (pSVar7 != null) {
																					if ((uint)i < (uint)pSVar7.Length) {
																						pSVar7[(uint)i] = pSVar7[(uint)i] + 1;
																						return;
																					}
																					goto LAB_02824b30;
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
										goto LAB_02824b2c;
									}
								}
								goto LAB_02824b30;
							}
						}
						goto LAB_02824b2c;
					}
				}
		LAB_02824b30:
				ThrowIndexOutOfRangeException();
			}
		}
		return;
	}

	private void Create(int n, CctvSettings s)
	{
		undefined8 *puVar1;
		int height;
		bool bVar2;
		uint uVar3;
		uint uVar4;
		uint uVar5;
		int iVar6;
		System_Single_array *pSVar7;
		System_Int32_array *pSVar8;
		UnityEngine_Texture_o *__this_00;
		System_String_o *pSVar9;
		long lVar10;
		UnityEngine_Object_o *__this_01;
		UnityEngine_Transform_o *__this_02;
		UnityEngine_Transform_o *parent;
		undefined8 uVar11;
		uint uVar12;
		UnityEngine_RenderTexture_array *pUVar13;
		long lVar14;
		UnityEngine_Camera_o **ppUVar15;
		UnityEngine_RenderTexture_array **ppUVar16;
		UnityEngine_Camera_o *pUVar17;
		UnityEngine_Camera_o *pUVar18;
		UnityEngine_RenderTexture_o *pUVar19;
		System_Single_array **ppSVar20;
		long lVar21;
		ulong uVar22;
		float fVar23;
		float fVar24;
		UnityEngine_Color_o UVar27;
		int iStack_74;
		float fVar25;
		float fVar26;

		iStack_74 = 0;
		ppUVar16 = &this.rts;
		pUVar13 = *ppUVar16;
		if (pUVar13 != null) {
			iStack_74 = 0;
			uVar3 = (uint)pUVar13.Length;
			if (0 < (int)uVar3) {
				lVar21 = 0;
				do {
					if (uVar3 <= (uint)lVar21) goto LAB_028239f0;
					pUVar19 = pUVar13[lVar21];
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar2 = UnityEngine_Object.op_Inequality(pUVar19,null);
					if (bVar2) {
						if (pUVar19 == null) goto LAB_028239ec;
						UnityEngine_RenderTexture.Release(pUVar19);
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						UnityEngine_Object.Destroy(pUVar19);
					}
					lVar21 = lVar21 + 1;
					iStack_74 = (int)lVar21;
					uVar3 = (uint)pUVar13.Length;
				} while (iStack_74 < (int)uVar3);
			}
		}
		pUVar13 =  func_0x02600adc(UnityEngine_RenderTexture___TypeInfo,n);
		this.rts = pUVar13;
		func_0x026009b8(ppUVar16,pUVar13);
		pSVar7 = func_0x02600adc(float___TypeInfo,n);
		ppSVar20 = &this.nextAt;
		*ppSVar20 = pSVar7;
		func_0x026009b8(ppSVar20,pSVar7);
		pSVar8 = func_0x02600adc(int___TypeInfo,n);
		this._RendersPerCamera_k__BackingField = pSVar8;
		func_0x026009b8(&this._RendersPerCamera_k__BackingField,pSVar8);
		if (0 < n) {
			if (s == null) goto LAB_028239ec;
			lVar14 = 8;
			lVar21 = 0x20;
			do {
				pUVar13 = *ppUVar16;
				iVar6 = s.width;
				height = s.height;
				__this_00 = func_0x02600c80(UnityEngine_RenderTexture_TypeInfo);
				UnityEngine_RenderTexture.ctor(__this_00,iVar6,height,0x10,7);
				iStack_74 = (int)lVar14 + -7;
				pSVar9 = System_Int32.ToString((int)&iStack_74);
				pSVar9 = System_String.Concat("CctvFeed_",pSVar9);
				if (__this_00 == null) goto LAB_028239ec;
				UnityEngine_Object.set_name(__this_00,pSVar9);
				UnityEngine_RenderTexture.set_antiAliasing(__this_00,1);
				UnityEngine_RenderTexture.set_useMipMap(__this_00,false);
				UnityEngine_Texture.set_filterMode(__this_00,1);
				if (pUVar13 == null) goto LAB_028239ec;
				lVar10 = func_0x02600b70(__this_00,(((pUVar13.obj).klass)._1).element_class);
				if (lVar10 == 0) {
					uVar11 = func_0x02600cac();
					FUN_02600b5c(uVar11,0);
				}
				uVar22 = lVar14 - 8;
				if ((uint)pUVar13.Length <= uVar22) {
		LAB_028239f0:
					ThrowIndexOutOfRangeException();
				}
				puVar1 = (undefined8 *)((long)pUVar13.m_Items + lVar21 + -0x20);
				*puVar1 = __this_00;
				func_0x026009b8(puVar1,__this_00);
				pUVar13 = *ppUVar16;
				if (pUVar13 == null) goto LAB_028239ec;
				if ((uint)pUVar13.Length <= uVar22) goto LAB_028239f0;
				pUVar19 = *(UnityEngine_RenderTexture_o **)((long)pUVar13.m_Items + lVar21 + -0x20);
				if (pUVar19 == null) goto LAB_028239ec;
				UnityEngine_RenderTexture.Create(pUVar19);
				pSVar7 = *ppSVar20;
				fVar23 = UnityEngine_Time.get_unscaledTime();
				if (pSVar7 == null) goto LAB_028239ec;
				if ((uint)pSVar7.Length <= uVar22) goto LAB_028239f0;
				fVar24 = s.fps;
				lVar21 = lVar21 + 8;
				if (fVar24 <= 1.0) {
					fVar24 = 1.0;
				}
				pSVar7[lVar14 + -8] = fVar23 + ((float)((int)lVar14 + -8) / fVar24) / (float)n;
				lVar14 = lVar14 + 1;
			} while (lVar14 - (ulong)(uint)n != 8);
		}
		ppUVar15 = &this.cam;
		pUVar17 = *ppUVar15;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = UnityEngine_Object.op_Equality(pUVar17,null);
		if (!bVar2) {
			return;
		}
		__this_01 = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
		UnityEngine_GameObject.ctor(__this_01,"[CctvFeedCamera]");
		if (__this_01 != null) {
			UnityEngine_Object.set_hideFlags(__this_01,0x34);
			__this_02 = UnityEngine_GameObject.get_transform(__this_01);
			parent = UnityEngine_Component.get_transform(this);
			if (__this_02 != null) {
				UnityEngine_Transform.SetParent(__this_02,parent,false);
				pUVar17 =  UnityEngine_GameObject.AddComponent<object>(__this_01,  Method_UnityEngine_GameObject_AddComponent<Camera>__);
				*ppUVar15 = pUVar17;
				func_0x026009b8(ppUVar15,pUVar17);
				if (*ppUVar15 != null) {
					UnityEngine_Behaviour.set_enabled(*ppUVar15,false);
					if (*ppUVar15 != null) {
						UnityEngine_Camera.set_stereoTargetEye(*ppUVar15,0);
						if (*ppUVar15 != null) {
							UnityEngine_Camera.set_allowMSAA(*ppUVar15,false);
							if (*ppUVar15 != null) {
								UnityEngine_Camera.set_allowHDR(*ppUVar15,false);
								if (*ppUVar15 != null) {
									UnityEngine_Camera.set_useOcclusionCulling(*ppUVar15,false);
									if (*ppUVar15 != null) {
										UnityEngine_Camera.set_nearClipPlane(*ppUVar15,0.15);
										if (*ppUVar15 != null) {
											UnityEngine_Camera.set_renderingPath(*ppUVar15,1);
											pUVar17 = UnityEngine_Camera.get_main();
											if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c(UnityEngine_Object_TypeInfo);
											}
											bVar2 = UnityEngine_Object.op_Inequality(pUVar17,null);
											if (bVar2) {
												if (pUVar17 == null) goto LAB_028239ec;
												uVar3 = UnityEngine_Camera.get_cullingMask(pUVar17);
											}
											else {
												uVar3 = 0xffffffff;
											}
											uVar4 = UnityEngine_LayerMask.NameToLayer("FirstPersonOnly");
											uVar5 = UnityEngine_LayerMask.NameToLayer("FirstPersonHidden");
											if (*ppUVar15 != null) {
												uVar12 = 0xffffffff;
												if (-1 < (int)uVar4) {
													uVar12 = ~(1 << (ulong)(uVar4 & 0x1f));
												}
												uVar4 = 0;
												if (-1 < (int)uVar5) {
													uVar4 = 1 << (ulong)(uVar5 & 0x1f);
												}
												UnityEngine_Camera.set_cullingMask(*ppUVar15,uVar4 | uVar12 & uVar3);
												pUVar18 = *ppUVar15;
												if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
													func_0x02600b6c();
												}
												bVar2 = UnityEngine_Object.op_Inequality(pUVar17,null);
												if (bVar2) {
													if (pUVar17 == null) goto LAB_028239ec;
													iVar6 = UnityEngine_Camera.get_clearFlags(pUVar17);
												}
												else {
													iVar6 = 2;
												}
												if (pUVar18 != null) {
													UnityEngine_Camera.set_clearFlags(pUVar18,iVar6);
													pUVar18 = *ppUVar15;
													if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
														func_0x02600b6c();
													}
													bVar2 = UnityEngine_Object.op_Inequality(pUVar17, 0x0);
													if (bVar2) {
														if (pUVar17 == null) goto LAB_028239ec;
														UVar27 = UnityEngine_Camera.get_backgroundColor(pUVar17);
														fVar26 = UVar27.a;
														fVar25 = UVar27.b;
														fVar24 = UVar27.g;
														fVar23 = UVar27.r;
													}
													else {
														UVar27 = UnityEngine_RenderSettings.get_fogColor();
														fVar26 = UVar27.a;
														fVar25 = UVar27.b;
														fVar24 = UVar27.g;
														fVar23 = UVar27.r;
													}
													if (pUVar18 != null) {
														UVar27.g = fVar24;
														UVar27.r = fVar23;
														UVar27.a = fVar26;
														UVar27.b = fVar25;
														UnityEngine_Camera.set_backgroundColor(pUVar18,UVar27);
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
		LAB_028239ec:
		ThrowNullReferenceException();
	}

	public void .ctor()
	{
		UnityEngine_Bounds_array *pUVar1;
		System_Int32_array *pSVar2;

		pUVar1 = func_0x02600adc(UnityEngine_Bounds___TypeInfo,0);
		this.liveZones = pUVar1;
		func_0x026009b8();
		pSVar2 = func_0x02600adc(int___TypeInfo,0);
		this._RendersPerCamera_k__BackingField = pSVar2;
		func_0x026009b8();
		this.lastRenderFrame = -10;
		this.warmNext = -1;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return;
	}
}

