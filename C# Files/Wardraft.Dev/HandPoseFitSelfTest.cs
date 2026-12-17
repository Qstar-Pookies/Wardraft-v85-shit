// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
[CompilerGenerated]
private struct HandPoseFitSelfTest.<>c__DisplayClass16_0 // TypeDefIndex: 1046
{
	// Fields
	public bool must; // 0x0
	public bool approved; // 0x1
	public StringBuilder report; // 0x8
	public int fails; // 0x10
}

// Namespace: Wardraft.Dev
public class HandPoseFitSelfTest : MonoBehaviour // TypeDefIndex: 1047
{
	// Fields
	public static readonly string[] Fitted; // 0x0
	[CompilerGenerated]
	private static string <LastReport>k__BackingField; // 0x8
	[CompilerGenerated]
	private static int <Failures>k__BackingField; // 0x10
	private static readonly FieldInfo PulledRotationField; // 0x18
	private static readonly FieldInfo TriggerField; // 0x20
	private static HandPoseFit.Hands mainHands; // 0x28
	[TupleElementNames(new[] { "mm", "why" })]
	private static readonly Dictionary<string, ValueTuple<float, string>> ClipAllowance; // 0x30
	private static readonly FieldInfo RockPivotField; // 0x38
	private static readonly FieldInfo RockAngleField; // 0x40
	private static readonly FieldInfo LoadingPortField; // 0x48

	// Properties
	public static string LastReport { get; set; }
	public static int Failures { get; set; }

	// Methods

	[CompilerGenerated]
	public static string get_LastReport()
	{
		if ((Wardraft_Dev_HandPoseFitSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_HandPoseFitSelfTest._LastReport_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_LastReport(string value)
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		System_String_o **ppSVar4;
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_HandPoseFitSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_HandPoseFitSelfTest_TypeInfo,method);
		}
		ppSVar4 = &Wardraft_Dev_HandPoseFitSelfTest._LastReport_k__BackingField;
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
	public static int get_Failures()
	{
		if ((Wardraft_Dev_HandPoseFitSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_HandPoseFitSelfTest._Failures_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_Failures(int value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_HandPoseFitSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_HandPoseFitSelfTest_TypeInfo,method);
		}
		Wardraft_Dev_HandPoseFitSelfTest._Failures_k__BackingField = value;
		return;
	}

	[ContextMenu("Run Test")]
	public void Run()
	{
		Wardraft_Dev_HandPoseFitSelfTest_c *method_00;
		System_String_o *pSVar1;
		undefined8 *puVar2;
		MethodInfo *extraout_x1;
		undefined8 uVar3;
		undefined8 extraout_x1_00;
		undefined8 extraout_x1_01;
		long lVar4;
		ulong uVar5;
		int *piVar6;
		UnityEngine_ILogger_o *pUVar7;

		method_00 = Wardraft_Dev_HandPoseFitSelfTest_TypeInfo;
		if ((Wardraft_Dev_HandPoseFitSelfTest_TypeInfo._2).cctor_finished == 0) {
			method_00 =  func_0x02600b6c(Wardraft_Dev_HandPoseFitSelfTest_TypeInfo,method);
		}
		pSVar1 = Wardraft_Dev_HandPoseFitSelfTest.RunAll(method_00);
		if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Debug_TypeInfo);
		}
		uVar3 = 0;
		if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			uVar3 = extraout_x1_01;
		}
		if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pUVar7 = UnityEngine_Debug.s_Logger;
		lVar4 = *(long *)pUVar7;
		uVar5 = (ulong)*(ushort *)(lVar4 + 0x12e);
		if (uVar5 != 0) {
			piVar6 = (int *)(*(long *)(lVar4 + 0xb0) + 8);
			do {
				if (*(UnityEngine_ILogger_c **)(piVar6 + -2) == UnityEngine_ILogger_TypeInfo) {
					puVar2 = (undefined8 *)(lVar4 + (long)(*piVar6 + 3) * 0x10 + 0x138);
					goto LAB_05438b74;
				}
				uVar5 = uVar5 - 1;
				piVar6 = piVar6 + 4;
			} while (uVar5 != 0);
		}
		puVar2 = (undefined8 *)func_0x025e35b8(pUVar7,UnityEngine_ILogger_TypeInfo,3);
		LAB_05438b74:
		(*(code *)*puVar2)(pUVar7,3,pSVar1,puVar2[1]);
		return;
	}

	public static string RunAll()
	{
		bool bVar1;
		int iVar2;
		System_Text_StringBuilder_o *this;
		Wardraft_Network_Items_ItemPrefabLibrary_o *__this_00;
		UnityEngine_GameObject_o *playerPrefab;
		Wardraft_Dev_HandPoseFit_Hands_o *pWVar3;
		Wardraft_Dev_HandPoseFit_Hands_o **ppWVar4;
		UnityEngine_Object_o *pUVar5;
		UnityEngine_Transform_o *pUVar6;
		System_String_o *pSVar7;
		Il2CppObject *arg0;
		System_String_o **ppSVar8;
		MethodInfo *in_x5;
		Wardraft_Network_Items_ItemPrefabLibrary_Entry_array *pWVar9;
		int index;
		int iVar10;
		undefined8 uStack_88;
		Wardraft_Dev_HandPoseFit_Hands_o **ppWStack_80;
		UnityEngine_Object_o **ppUStack_78;
		UnityEngine_Object_o *pUStack_70;
		Wardraft_Dev_HandPoseFit_Hands_o *pWStack_68;

		pUStack_70 = 0x0;
		this = func_0x02600c80(System_Text_StringBuilder_TypeInfo);
		System_Text_StringBuilder.ctor(this,"[HandPoseFitSelfTest]\n");
		__this_00 = Wardraft_Network_Items_ItemPrefabLibrary.Get();
		playerPrefab =  UnityEngine_Resources.Load<object>("PhotonVR/Player", Method_UnityEngine_Resources_Load<GameObject>__);
		if ((Wardraft_Dev_HandPoseFit_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_HandPoseFit_TypeInfo);
		}
		pWStack_68 = Wardraft_Dev_HandPoseFit.CreateHands(playerPrefab);
		pWVar3 = Wardraft_Dev_HandPoseFit.CreateHands(playerPrefab);
		if ((Wardraft_Dev_HandPoseFitSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_HandPoseFitSelfTest_TypeInfo);
		}
		ppWVar4 = &Wardraft_Dev_HandPoseFitSelfTest.mainHands;
		*ppWVar4 = pWVar3;
		func_0x026009b8(ppWVar4,pWVar3);
		pUVar5 = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
		UnityEngine_GameObject.ctor(pUVar5,"__PoseFitTestItems");
		if (pUVar5 != null) {
			UnityEngine_Object.set_hideFlags(pUVar5,0x34);
			pUStack_70 = pUVar5;
			UnityEngine_GameObject.SetActive(pUVar5,false);
			pUVar6 = UnityEngine_GameObject.get_transform(pUVar5);
			if (pUVar6 != null) {
				UnityEngine_Transform.set_position(pUVar6,(UnityEngine_Vector3_o)ZEXT812(0x4348000000000000));
				ppWStack_80 = &pWStack_68;
				ppUStack_78 = &pUStack_70;
				uStack_88 = 0;
				pWVar9 = __this_00.items;
				if (pWVar9 != null) {
					index = 0;
					iVar10 = 0;
					do {
						if ((int)pWVar9.Length <= index) {
							func_0x02292094(&uStack_88);
							pSVar7 = "ALL PASSED";
							if (iVar10 != 0) {
								uStack_88 = CONCAT44(uStack_88._4_4_,iVar10);
								arg0 = func_0x02600b74(int_TypeInfo,&uStack_88);
								pSVar7 = System_String.Format("{0} FAILED",arg0);
							}
							if (this != null) {
								System_Text_StringBuilder.AppendLine(this,pSVar7);
								if ((Wardraft_Dev_HandPoseFitSelfTest_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								if ((Wardraft_Dev_HandPoseFitSelfTest_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								Wardraft_Dev_HandPoseFitSelfTest._Failures_k__BackingField = iVar10;
								pSVar7 =  (*(this.klass.vtable)._3_ToString.methodPtr) (this,(this.klass.vtable)._3_ToString.method);
								if ((Wardraft_Dev_HandPoseFitSelfTest_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								ppSVar8 = &Wardraft_Dev_HandPoseFitSelfTest. _LastReport_k__BackingField;
								*ppSVar8 = pSVar7;
								func_0x026009b8(ppSVar8,pSVar7);
								if ((Wardraft_Dev_HandPoseFitSelfTest_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								return Wardraft_Dev_HandPoseFitSelfTest. _LastReport_k__BackingField;
							}
							goto LAB_0299eb4c;
						}
						pUVar5 =  Wardraft_Network_Items_ItemPrefabLibrary.Prefab(__this_00,index);
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar1 = UnityEngine_Object.op_Equality(pUVar5,null);
						if (!bVar1) {
							pSVar7 = Wardraft_Network_Items_ItemPrefabLibrary.Key(__this_00,index);
							if ((Wardraft_Dev_HandPoseFitSelfTest_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							iVar2 = System_Array.IndexOf<object>( Wardraft_Dev_HandPoseFitSelfTest.Fitted, pSVar7, Method_System_Array_IndexOf<string>__);
							pUVar6 = UnityEngine_GameObject.get_transform(pUStack_70);
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							pUVar5 =  UnityEngine_Object.Instantiate<object>(pUVar5,pUVar6,  Method_UnityEngine_Object_Instantiate<GameObject>__);
							pUVar6 = UnityEngine_GameObject.get_transform(pUVar5);
							UnityEngine_Transform.set_localPosition(pUVar6,UnityEngine_Vector3.zeroVector);
							pUVar6 = UnityEngine_GameObject.get_transform(pUVar5);
							UnityEngine_Transform.set_localRotation(pUVar6,UnityEngine_Quaternion.identityQuaternion);
							if ((Wardraft_Dev_HandPoseFit_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							Wardraft_Dev_HandPoseFit.SeatGripMag(pUVar5);
							pWVar3 = pWStack_68;
							if ((Wardraft_Dev_HandPoseFitSelfTest_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							iVar2 = Wardraft_Dev_HandPoseFitSelfTest.CheckItem(pUVar5,pSVar7, (bool)((byte)~(byte)((uint)iVar2 >> 0x18) >> 7),pWVar3,this,in_x5);
							iVar10 = iVar2 + iVar10;
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							UnityEngine_Object.DestroyImmediate(pUVar5);
						}
						pWVar9 = __this_00.items;
						index = index + 1;
					} while (pWVar9 != null);
				}
				ThrowNullReferenceException();
			}
		}
		LAB_0299eb4c:
		ThrowNullReferenceException();
	}

	private static bool OkAllowing(HandPoseFit.Result r, GrabKind kind, string key, string point, out string why)
	{
		bool bVar1;
		int iVar2;
		System_String_o *pSVar3;
		MethodInfo *pMVar4;
		System_Collections_Generic_Dictionary_TKey__TValue__o *this;
		Wardraft_Dev_HandPoseFit_Result_o WStack_110;
		Wardraft_Dev_HandPoseFit_Result_o WStack_b8;
		System_ValueTuple_float__object__o SStack_60;

		pSVar3 = key;
		SStack_60.Item1 = 0.0;
		SStack_60._4_4_ = 0;
		SStack_60.Item2 = 0x0;
		*why = "";
		func_0x026009b8(why,"");
		bVar1 = Wardraft_Dev_HandPoseFit_Result.Ok(r,kind,pSVar3);
		if (bVar1) {
			return true;
		}
		if ((Wardraft_Dev_AmmoHold_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		iVar2 = Wardraft_Dev_AmmoHold.StyleOf(key);
		if ((iVar2 == 5) && (r.maxClipMm <= 2.0)) {
			pMVar4 = 0x58;
			func_0x05699ae0(&WStack_110,r);
			WStack_110.worstFloatMm = 0.0;
			WStack_110.wrapMm = -100.0;
			bVar1 = Wardraft_Dev_HandPoseFit_Result.Ok(&WStack_110,kind,pMVar4);
			if (bVar1) {
				*why = "  [under-the-base hold: digit contact + TopMag rules]";
				pSVar3 = "  [under-the-base hold: digit contact + TopMag rules]";
				goto LAB_029a1bb0;
			}
		}
		if ((Wardraft_Dev_HandPoseFitSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		this =  Wardraft_Dev_HandPoseFitSelfTest.ClipAllowance;
		pSVar3 = System_String.Concat(key,"/",point);
		bVar1 = System_Collections_Generic_Dictionary<object,_ValueTuple<float,_object>>.TryGetValue(this,pSVar3,&SStack_60,  Method_System_Collections_Generic_Dictionary<string,_ValueTuple<float,_string>>_TryGetValue__);
		if ((!bVar1) || (2.0 < r.maxClipMm)) {
			return false;
		}
		pMVar4 = 0x58;
		func_0x05699ae0(&WStack_b8,r);
		WStack_b8.wrapMm = -100.0;
		bVar1 = Wardraft_Dev_HandPoseFit_Result.Ok(&WStack_b8,kind,pMVar4);
		if (!bVar1) {
			return false;
		}
		pSVar3 = System_String.Concat("  [wrap allowance: ",SStack_60.Item2,"]");
		*why = pSVar3;
		LAB_029a1bb0:
		func_0x026009b8(why,pSVar3);
		return true;
	}

	private static int CheckItem(GameObject inst, string key, bool must, HandPoseFit.Hands hands, StringBuilder report)
	{
		System_String_o **ppSVar1;
		byte bVar2;
		char cVar3;
		ushort uVar4;
		ushort uVar5;
		ushort uVar6;
		System_Nullable_Vector3__o along;
		undefined1 auVar7 [8];
		System_Text_StringBuilder_o *this;
		bool bVar8;
		bool bVar9;
		bool bVar10;
		bool bVar11;
		float fVar12;
		int style;
		System_Object_array *pSVar13;
		System_String_o *pSVar14;
		UnityEngine_Object_o *pUVar15;
		System_Reflection_FieldInfo_o *pSVar16;
		UnityEngine_Transform_o *pUVar17;
		float *pfVar18;
		long lVar19;
		Wardraft_Interaction_HandGrabPoint_o *point;
		Wardraft_Dev_HandPoseFit_o *pWVar20;
		System_String_o *arg0;
		Il2CppObject *pIVar21;
		System_String_o *pSVar22;
		System_Object_array *pSVar23;
		long lVar24;
		VirtualInvokeData *pVVar25;
		long lVar26;
		System_Collections_Generic_List_ValueTuple_string__float___o *__this_00;
		Il2CppObject *arg2;
		undefined8 uVar27;
		System_String_o *pSVar28;
		MethodInfo *method_00;
		uint uVar29;
		int iVar30;
		ulong uVar31;
		ulong uVar32;
		Wardraft_Dev_HandPoseFit_c *pWVar33;
		int *piVar34;
		uint uVar35;
		ulong uVar36;
		Wardraft_Interaction_HandGrabPoint_o *pWVar37;
		Wardraft_Interaction_HandPose_o *pWVar38;
		Wardraft_Dev_HandPoseFit_Hands_o *h;
		UnityEngine_Vector3_array *pUVar39;
		UnityEngine_Object_o *pUVar40;
		Wardraft_Interaction_HandPose_o *y;
		Wardraft_Player_PlayerModelRig_o *__this_01;
		float fVar41;
		float fVar42;
		float fVar43;
		float fVar44;
		float fVar45;
		float fVar46;
		float fVar47;
		float fVar48;
		float fVar49;
		float fVar50;
		float fVar51;
		float fVar52;
		UnityEngine_Vector3_o UVar53;
		UnityEngine_Vector3_o UVar54;
		UnityEngine_Vector3_o UVar55;
		UnityEngine_Vector3_o UVar56;
		Wardraft_Dev_AmmoHold_Report_o WVar57;
		UnityEngine_Quaternion_o UVar58;
		UnityEngine_Quaternion_o UVar59;
		UnityEngine_Quaternion_o value;
		float fStack_580;
		UnityEngine_Transform_o *pUStack_578;
		Wardraft_Dev_HandPoseFit_Result_o WStack_4b8;
		float fStack_460;
		float fStack_45c;
		Wardraft_Dev_HandPoseFit_Result_o WStack_458;
		System_Nullable_Vector3__o SStack_400;
		Wardraft_Dev_HandPoseFit_PinchResult_o aWStack_3f0 [2];
		Wardraft_Dev_HandPoseFit_Result_o WStack_398;
		System_Collections_Generic_List_T__o *pSStack_340;
		System_String_o *pSStack_338;
		Il2CppObject *pIStack_330;
		System_String_o *pSStack_328;
		float fStack_320;
		float fStack_31c;
		float fStack_318;
		float fStack_314;
		undefined1 auStack_310 [8];
		undefined8 uStack_308;
		undefined8 uStack_300;
		System_String_o *pSStack_2f8;
		float fStack_2f0;
		float fStack_2ec;
		float fStack_2e8;
		float fStack_2e4;
		undefined1 auStack_2b0 [8];
		System_String_o *pSStack_2a8;
		Il2CppObject *pIStack_2a0;
		System_String_o *pSStack_298;
		System_String_o *pSStack_288;
		undefined8 uStack_280;
		undefined8 uStack_278;
		undefined8 uStack_270;
		undefined8 uStack_268;
		undefined8 uStack_260;
		undefined8 uStack_258;
		undefined8 uStack_250;
		undefined8 uStack_248;
		undefined8 uStack_240;
		undefined8 uStack_238;
		undefined8 uStack_230;
		System_String_o *pSStack_228;
		undefined8 uStack_220;
		undefined8 uStack_218;
		undefined8 uStack_210;
		undefined8 uStack_208;
		undefined8 uStack_200;
		undefined8 uStack_1f8;
		undefined8 uStack_1f0;
		undefined8 uStack_1e8;
		undefined8 uStack_1e0;
		undefined8 uStack_1d8;
		undefined8 uStack_1d0;
		System_String_o *pSStack_1c8;
		undefined8 uStack_1c0;
		undefined8 uStack_1b8;
		undefined8 uStack_1b0;
		undefined8 uStack_1a8;
		undefined8 uStack_1a0;
		undefined8 uStack_198;
		undefined8 uStack_190;
		undefined8 uStack_188;
		undefined8 uStack_180;
		undefined8 uStack_178;
		undefined8 uStack_170;
		System_Collections_Generic_List_T__o *pSStack_160;
		System_String_o *pSStack_158;
		Il2CppObject *pIStack_150;
		System_String_o *pSStack_148;
		float fStack_140;
		float fStack_13c;
		float fStack_138;
		float fStack_134;
		UnityEngine_Quaternion_o UStack_130;
		Il2CppObject *pIStack_120;
		float fStack_118;
		Wardraft_Dev_HandPoseFit_Result_o WStack_110;
		undefined8 uStack_b8;
		System_Text_StringBuilder_o *pSStack_b0;
		ulong uStack_a8;

		WStack_110.digitFloatWhere = 0x0;
		fStack_118 = 0.0;
		pIStack_120 = 0x0;
		UStack_130.z = 0.0;
		UStack_130.w = 0.0;
		UStack_130.x = 0.0;
		UStack_130.y = 0.0;
		uStack_170 = 0;
		pSStack_1c8 = 0x0;
		uStack_1d0 = 0;
		pSStack_228 = 0x0;
		uStack_230 = 0;
		pSStack_288 = 0x0;
		uStack_b8 = (ulong)must;
		WStack_110.wrapLimitMm = 0.0;
		WStack_110.thumbWrapMm = 0.0;
		WStack_110.wrapMm = 0.0;
		WStack_110.cost = 0.0;
		WStack_110.digitFloatMm = 0.0;
		WStack_110._76_4_ = 0;
		WStack_110.sightBlockMm = 0.0;
		WStack_110.vfgSegMaxGapMm = 0.0;
		WStack_110.floatWhere = 0x0;
		WStack_110.worstFloatMm = 0.0;
		WStack_110._20_4_ = 0;
		WStack_110.triggerFrontMm = 0.0;
		WStack_110.unnaturalMm = 0.0;
		WStack_110.triggerGapMm = 0.0;
		WStack_110.triggerSideMm = 0.0;
		WStack_110.clipWhere = 0x0;
		WStack_110.maxClipMm = 0.0;
		WStack_110._4_4_ = 0;
		pSStack_148 = 0x0;
		pIStack_150 = 0x0;
		fStack_138 = 0.0;
		fStack_134 = 0.0;
		fStack_140 = 0.0;
		fStack_13c = 0.0;
		pSStack_158 = 0x0;
		pSStack_160 = 0x0;
		uStack_188 = 0;
		uStack_190 = 0;
		uStack_178 = 0;
		uStack_180 = 0;
		uStack_1a8 = 0;
		uStack_1b0 = 0;
		uStack_198 = 0;
		uStack_1a0 = 0;
		uStack_1b8 = 0;
		uStack_1c0 = 0;
		uStack_1e8 = 0;
		uStack_1f0 = 0;
		uStack_1d8 = 0;
		uStack_1e0 = 0;
		uStack_208 = 0;
		uStack_210 = 0;
		uStack_1f8 = 0;
		uStack_200 = 0;
		uStack_218 = 0;
		uStack_220 = 0;
		uStack_248 = 0;
		uStack_250 = 0;
		uStack_238 = 0;
		uStack_240 = 0;
		uStack_268 = 0;
		uStack_270 = 0;
		uStack_258 = 0;
		uStack_260 = 0;
		uStack_278 = 0;
		uStack_280 = 0;
		pSStack_2a8 = 0x0;
		auStack_2b0 = (undefined1  [8])0x0;
		pSStack_298 = 0x0;
		pIStack_2a0 = 0x0;
		uStack_a8 = 0;
		pSStack_b0 = report;
		func_0x026009b8(&pSStack_b0,report);
		uStack_a8 = uStack_a8 & 0xffffffff00000000;
		if ((inst != null) && (pSVar13 = UnityEngine_GameObject.GetComponentsInChildren<object>(inst,true,  Method_UnityEngine_GameObject_GetComponentsInChildren<HandGrabPoint>__), this = pSStack_b0, pSVar13 != null)) {
			if (pSVar13.Length == 0) {
				uStack_a8._0_4_ = 0;
			}
			else {
				ppSVar1 = &"  (INFO: not fitted yet)";
				if ((uStack_b8 & 1) != 0) {
					ppSVar1 = &"";
				}
				pSVar14 = System_String.Concat(key,*ppSVar1);
				if (this == null) goto LAB_029a17d4;
				System_Text_StringBuilder.AppendLine(this,pSVar14);
				uStack_b8._0_2_ = (ushort)(byte)uStack_b8;
				pUVar15 =  UnityEngine_GameObject.GetComponentInChildren<object>(inst,true,  Method_UnityEngine_GameObject_GetComponentInChildren<GunTriggerVisual>__);
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Object_TypeInfo);
				}
				bVar8 = UnityEngine_Object.op_Inequality(pUVar15,null);
				if (bVar8) {
					if ((Wardraft_Dev_HandPoseFitSelfTest_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pSVar16 = Wardraft_Dev_HandPoseFitSelfTest.TriggerField;
					if (pSVar16 == null) goto LAB_029a17d4;
					pUVar17 =  (*(pSVar16.klass.vtable)._25_unknown.methodPtr) (pSVar16,pUVar15,(pSVar16.klass.vtable)._25_unknown.method);
					pUStack_578 = pUVar17;
					if (pUVar17 != null) {
						bVar2 = (UnityEngine_Transform_TypeInfo._2).naturalAligment;
						if (((pUVar17.klass._2).naturalAligment < bVar2) || ((pUVar17.klass._2).typeHierarchy[(ulong)bVar2 - 1] != UnityEngine_Transform_TypeInfo)) goto LAB_029a17d8;
					}
				}
				else {
					pUVar17 = UnityEngine_GameObject.get_transform(inst);
					if (pUVar17 == null) goto LAB_029a17d4;
					pUStack_578 = UnityEngine_Transform.Find(pUVar17,"Trigger");
				}
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar8 = UnityEngine_Object.op_Inequality(pUVar15,null);
				if (bVar8) {
					if ((Wardraft_Dev_HandPoseFitSelfTest_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pSVar16 = Wardraft_Dev_HandPoseFitSelfTest.PulledRotationField;
					if ((pSVar16 == null) || (pUVar17 =  (*(pSVar16.klass.vtable)._25_unknown.methodPtr) (pSVar16,pUVar15,(pSVar16.klass.vtable)._25_unknown.method), pUVar17 == null)) goto LAB_029a17d4;
					if ((pUVar17.klass._1).element_class != (UnityEngine_Vector3_TypeInfo._1).element_class)
					{
		LAB_029a17d8:
						ThrowInvalidCastException(pUVar17);
					}
					pfVar18 = (float *)func_0x02600b78();
					fStack_580 = *pfVar18;
					fVar52 = pfVar18[1];
					fVar51 = pfVar18[2];
				}
				else {
					fStack_580 = 16.0;
					fVar51 = 0.0;
					fVar52 = 0.0;
				}
				lVar19 = func_0x02600adc(bool___TypeInfo,2);
				if (lVar19 == 0) goto LAB_029a17d4;
				uVar29 = (uint)*(ulong *)(lVar19 + 0x18);
				if (uVar29 < 2) {
		LAB_029a17c8:
					ThrowIndexOutOfRangeException();
				}
				*(undefined1 *)(lVar19 + 0x21) = 1;
				if (0 < (int)uVar29) {
					uVar36 = 0;
					uVar31 = *(ulong *)(lVar19 + 0x18) & 0xffffffff;
					do {
						if ((uVar31 <= uVar36) || ((int)pSVar13.Length == 0)) goto LAB_029a17c8;
						cVar3 = *(char *)(lVar19 + 0x20 + uVar36);
						pWVar37 = pSVar13[0];
						if ((Wardraft_Dev_HandPoseFit_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar8 = cVar3 != '\0';
						method = 0x0;
						Wardraft_Dev_HandPoseFit.Pose(hands,pWVar37,bVar8,0.0,(System_Nullable_Vector3__o)ZEXT816(0));
						Wardraft_Dev_HandPoseFit.MeasureThickness(hands,bVar8);
						uVar31 = (ulong)*(uint *)(lVar19 + 0x18);
						uVar36 = uVar36 + 1;
					} while ((long)uVar36 < (long)(int)*(uint *)(lVar19 + 0x18));
				}
				uVar29 = (uint)pSVar13.Length;
				if (0 < (int)uVar29) {
					uVar35 = 0;
					do {
						if (uVar29 <= uVar35) goto LAB_029a17c8;
						pWVar37 = pSVar13[(int)uVar35];
						if (pWVar37 == null) goto LAB_029a17d4;
						pSVar14 = UnityEngine_Object.get_name(pWVar37);
						if ((Wardraft_Dev_HandContactSelfTest_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(Wardraft_Dev_HandContactSelfTest_TypeInfo);
						}
						bVar8 = Wardraft_Dev_HandContactSelfTest.IsInfoOnly(key,pSVar14);
						uStack_b8._0_2_ = CONCAT11(bVar8,(byte)uStack_b8);
						if ((Wardraft_Dev_HandPoseFit_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(Wardraft_Dev_HandPoseFit_TypeInfo);
						}
						fVar12 = (float)Wardraft_Dev_HandPoseFit.KindOf(pWVar37);
						pWVar38 = pWVar37.pose;
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(UnityEngine_Object_TypeInfo);
						}
						bVar8 = UnityEngine_Object.op_Inequality(pWVar38,null);
						pSVar14 = UnityEngine_Object.get_name(pWVar37);
						pSVar14 = System_String.Concat(pSVar14,": has a hand pose");
						if ((Wardraft_Dev_HandPoseFitSelfTest_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(Wardraft_Dev_HandPoseFitSelfTest_TypeInfo);
						}
						Wardraft_Dev_HandPoseFitSelfTest.<CheckItem>g__Check_16_0(bVar8,pSVar14,&uStack_b8);
						bVar8 = UnityEngine_Object.op_Equality(pWVar37.pose,null);
						if (!bVar8) {
							if ((uStack_b8 & 1) != 0) {
								if (pWVar37.customLeftHand == false) {
		LAB_0299f358:
									bVar8 = false;
								}
								else {
									pWVar38 = pWVar37.leftPose;
									if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									bVar8 = UnityEngine_Object.op_Inequality(pWVar38,null);
									if (!bVar8) goto LAB_0299f358;
									pWVar38 = pWVar37.leftPose;
									y = pWVar37.pose;
									if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									bVar8 = UnityEngine_Object.op_Inequality(pWVar38,y);
								}
								pSVar14 = UnityEngine_Object.get_name(pWVar37);
								pSVar14 = System_String.Concat(pSVar14,": own left-hand pose + offsets (left-handed players)");
								if ((Wardraft_Dev_HandPoseFitSelfTest_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c(Wardraft_Dev_HandPoseFitSelfTest_TypeInfo);
								}
								Wardraft_Dev_HandPoseFitSelfTest.<CheckItem>g__Check_16_0(bVar8,pSVar14,&uStack_b8);
								pWVar38 = pWVar37.pose;
								if ((Wardraft_Dev_HandPoseFit_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								fVar41 = Wardraft_Dev_HandPoseFit.LimitViolation(pWVar38);
								if (fVar41 <= 0.5) {
									pWVar38 = pWVar37.leftPose;
									if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									bVar8 = UnityEngine_Object.op_Equality(pWVar38,null);
									if (bVar8) {
										bVar8 = true;
									}
									else {
										pWVar38 = pWVar37.leftPose;
										if ((Wardraft_Dev_HandPoseFit_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
										}
										fVar41 = Wardraft_Dev_HandPoseFit.LimitViolation(pWVar38);
										bVar8 = fVar41 <= 0.5;
									}
								}
								else {
									bVar8 = false;
								}
								pSVar14 = UnityEngine_Object.get_name(pWVar37);
								pSVar14 = System_String.Concat(pSVar14,": finger angles inside human joint limits");
								if ((Wardraft_Dev_HandPoseFitSelfTest_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c(Wardraft_Dev_HandPoseFitSelfTest_TypeInfo);
								}
								Wardraft_Dev_HandPoseFitSelfTest.<CheckItem>g__Check_16_0(bVar8,pSVar14,&uStack_b8);
							}
							if (fVar12 == 5.60519e-45) {
								pIVar21 = UnityEngine_GameObject.GetComponent<object>(inst, Method_UnityEngine_GameObject_GetComponent<Grabbable>__);
								if ((pIVar21 == null) || (pIVar21[2].klass == null)) goto LAB_029a17d4;
								point =  UnityEngine_Component.GetComponent<object>(pIVar21[2].klass,  Method_UnityEngine_Component_GetComponent<HandGrabPoint>__);
								lVar19 = func_0x02600adc(bool___TypeInfo,2);
								if (lVar19 == 0) goto LAB_029a17d4;
								uVar29 = (uint)*(ulong *)(lVar19 + 0x18);
								if (uVar29 < 2) goto LAB_029a17c8;
								*(undefined1 *)(lVar19 + 0x21) = 1;
								if (0 < (int)uVar29) {
									uVar36 = 0;
									uVar31 = *(ulong *)(lVar19 + 0x18) & 0xffffffff;
									do {
										if (uVar31 <= uVar36) goto LAB_029a17c8;
										cVar3 = *(char *)(lVar19 + uVar36 + 0x20);
										if ((Wardraft_Dev_HandPoseFitSelfTest_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
										}
										h = Wardraft_Dev_HandPoseFitSelfTest.mainHands;
										if ((Wardraft_Dev_HandPoseFit_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c(Wardraft_Dev_HandPoseFit_TypeInfo);
										}
										Wardraft_Dev_HandPoseFit.Pose(h,point,cVar3 == '\0',0.0,(System_Nullable_Vector3__o)ZEXT816(0));
										pWVar20 =  func_0x02600c80(Wardraft_Dev_HandPoseFit_TypeInfo);
										Wardraft_Dev_HandPoseFit.ctor(pWVar20,inst,null);
										if ((Wardraft_Dev_HandPoseFitSelfTest_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
										}
										Wardraft_Dev_HandPoseFit.AddHandMesh(pWVar20,Wardraft_Dev_HandPoseFitSelfTest. mainHands);
										if ((Wardraft_Dev_HandPoseFit_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
										}
										Wardraft_Dev_HandPoseFit.Pose(hands,pWVar37,cVar3 != '\0',0.0,(System_Nullable_Vector3__o)ZEXT816(0));
										pUVar17 = UnityEngine_Component.get_transform(pWVar37);
										method = 0x0;
										Wardraft_Dev_HandPoseFit.Evaluate(auStack_310,pWVar20,hands, cVar3 != '\0',4,1.0,pUVar17);
										method_00 = 0x58;
										func_0x05699ae0(&WStack_110,auStack_310);
										bVar8 = Wardraft_Dev_HandPoseFit_Result.Ok(&WStack_110,4,method_00);
										if (!bVar8) {
											uStack_a8 = CONCAT44(uStack_a8._4_4_, (int)uStack_a8 + (~(uint)(byte)uStack_b8 & 1));
										}
										pSVar23 = func_0x02600adc(object___TypeInfo,4);
										pSVar14 = UnityEngine_Object.get_name(pWVar37);
										pSVar23[0] = pSVar14;
										func_0x026009b8(pSVar23.m_Items,pSVar14);
										pSVar14 = "{0} (two-handed cup,{1} hand on the {2} shooting hand): {3}";
										ppSVar1 = &"left";
										if (cVar3 == '\0') {
											ppSVar1 = &"right";
										}
										pSVar22 = *ppSVar1;
										pSVar23[1] = pSVar22;
										func_0x026009b8(pSVar23.m_Items + 1,pSVar22);
										ppSVar1 = &"right";
										if (cVar3 == '\0') {
											ppSVar1 = &"left";
										}
										pSVar22 = *ppSVar1;
										pSVar23[2] = pSVar22;
										func_0x026009b8(pSVar23.m_Items + 2,pSVar22);
										func_0x05699ae0(auStack_310,&WStack_110,0x58);
										pIVar21 =  func_0x02600b74(Wardraft_Dev_HandPoseFit_Result_TypeInfo,auStack_310);
										pSVar23[3] = pIVar21;
										func_0x026009b8(pSVar23.m_Items + 3,pIVar21);
										pSVar14 = System_String.Format(pSVar14,pSVar23);
										if ((Wardraft_Dev_HandPoseFitSelfTest_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
										}
										Wardraft_Dev_HandPoseFitSelfTest.<CheckItem>g__Check_16_0(bVar8,pSVar14,&uStack_b8);
										pWVar33 = pWVar20.klass;
										uVar4._0_1_ = (pWVar33._2).rank;
										uVar4._1_1_ = (pWVar33._2).minimumAlignment;
										uVar31 = (ulong)uVar4;
										if (uVar31 != 0) {
											piVar34 = &((pWVar33._1).interfaceOffsets).offset;
											do {
												if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar34 + -2)).interfaceType == System_IDisposable_TypeInfo) {
													pVVar25 = &(pWVar33.vtable)._0_Equals + *piVar34;
													goto LAB_0299f8d0;
												}
												uVar31 = uVar31 - 1;
												piVar34 = piVar34 + 4;
											} while (uVar31 != 0);
										}
										pVVar25 = (VirtualInvokeData *) func_0x025e35b8(pWVar20,System_IDisposable_TypeInfo,0);
		LAB_0299f8d0:
										(*pVVar25.methodPtr)(pWVar20,pVVar25.method);
										uVar31 = (ulong)*(uint *)(lVar19 + 0x18);
										uVar36 = uVar36 + 1;
									} while ((long)uVar36 < (long)(int)*(uint *)(lVar19 + 0x18));
								}
							}
							else {
								if (fVar12 == 0.0) {
									if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									bVar8 = UnityEngine_Object.op_Inequality(pUStack_578,null);
									bVar8 = !bVar8;
								}
								else {
									bVar8 = true;
								}
								if (pWVar37.keepControllerRotation == false) {
									if ((Wardraft_Dev_AmmoHold_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									style = Wardraft_Dev_AmmoHold.StyleOf(key);
									Wardraft_Dev_AmmoHold.ForgetProfiles();
									pUVar15 =  UnityEngine_GameObject.GetComponent<object>(inst, Method_UnityEngine_GameObject_GetComponent<Grabbable>__);
									if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c(UnityEngine_Object_TypeInfo);
									}
									bVar9 = UnityEngine_Object.op_Inequality(pUVar15,null);
									if (bVar9) {
										if (pUVar15 == null) goto LAB_029a17d4;
										pUVar40 = pUVar15[1].m_CachedPtr;
										if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
										}
										bVar9 = UnityEngine_Object.op_Inequality(pUVar40,null);
										if (!bVar9) goto LAB_029a023c;
										pUVar17 = UnityEngine_Component.get_transform(pWVar37);
										pUVar40 = pUVar15[1].monitor;
										if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c(UnityEngine_Object_TypeInfo);
										}
										bVar9 = UnityEngine_Object.op_Equality(pUVar17,pUVar40);
									}
									else {
		LAB_029a023c:
										bVar9 = false;
									}
									if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									bVar10 = UnityEngine_Object.op_Inequality(pUVar15,null);
									if (bVar10) {
										if (pUVar15 == null) goto LAB_029a17d4;
										pUVar40 = pUVar15[1].m_CachedPtr;
										if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
										}
										bVar10 = UnityEngine_Object.op_Inequality(pUVar40,null);
										if (!bVar10) goto LAB_029a02ec;
										pUVar17 = UnityEngine_Component.get_transform(pWVar37);
										pUVar15 = pUVar15[1].m_CachedPtr;
										if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c(UnityEngine_Object_TypeInfo);
										}
										bVar10 = UnityEngine_Object.op_Equality(pUVar17,pUVar15);
									}
									else {
		LAB_029a02ec:
										bVar10 = false;
									}
									pUVar17 = 0x0;
									if (!bVar8) {
										pUVar17 = pUStack_578;
									}
									pWVar20 =  func_0x02600c80(Wardraft_Dev_HandPoseFit_TypeInfo);
									Wardraft_Dev_HandPoseFit.ctor(pWVar20,inst,pUVar17);
									lVar19 = func_0x02600adc(bool___TypeInfo,2);
									uVar29 = (uint)*(ulong *)(lVar19 + 0x18);
									*(undefined1 *)(lVar19 + 0x21) = 1;
									if (0 < (int)uVar29) {
										uVar36 = 0;
										uVar31 = *(ulong *)(lVar19 + 0x18) & 0xffffffff;
										do {
											bVar2 = *(byte *)(lVar19 + uVar36 + 0x20);
											if (((bVar9 & bVar2) == 0) && ((bVar10 & bVar2 == 0) == 0)) {
												ppSVar1 = &"left hand";
												if (bVar2 == 0) {
													ppSVar1 = &"right hand";
												}
												pSVar14 = *ppSVar1;
												if ((Wardraft_Dev_HandPoseFit_TypeInfo._2).cctor_finished == 0) {
													func_0x02600b6c();
												}
												Wardraft_Dev_HandPoseFit.Pose(hands,pWVar37,bVar2 != 0,0.0,(System_Nullable_Vector3__o)ZEXT816(0));
												if (bVar10 == false && bVar9 == false) {
		LAB_029a0480:
													pUVar17 = UnityEngine_Component.get_transform(pWVar37);
												}
												else {
													pUVar17 = UnityEngine_GameObject.get_transform(inst);
													pUVar17 = UnityEngine_Transform.Find(pUVar17,"GripPoint");
													if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
														func_0x02600b6c();
													}
													bVar11 = UnityEngine_Object.op_Inequality(pUVar17, 0x0);
													if (!bVar11) goto LAB_029a0480;
													pUVar17 = UnityEngine_GameObject.get_transform(inst);
													pUVar17 = UnityEngine_Transform.Find(pUVar17,"GripPoint");
												}
												method = 0x0;
												Wardraft_Dev_HandPoseFit.Evaluate(auStack_310,pWVar20,hands, bVar2 != 0,(int)fVar12,1.0,pUVar17);
												func_0x05699ae0(&uStack_1c0,auStack_310,0x58);
												func_0x05699ae0(auStack_310,&uStack_1c0,0x58);
												pSVar22 = UnityEngine_Object.get_name(pWVar37);
												if ((Wardraft_Dev_HandPoseFitSelfTest_TypeInfo._2).cctor_finished == 0) {
													func_0x02600b6c();
												}
												func_0x05699ae0(&WStack_398,auStack_310,0x58);
												bVar11 = Wardraft_Dev_HandPoseFitSelfTest.OkAllowing(&WStack_398,(int)fVar12,key,pSVar22,&pSStack_1c8,method);
												pSVar23 = func_0x02600adc(object___TypeInfo,5);
												pSVar22 = UnityEngine_Object.get_name(pWVar37);
												pSVar23[0] = pSVar22;
												func_0x026009b8(pSVar23.m_Items,pSVar22);
												SStack_400._0_4_ = fVar12;
												pIVar21 =  func_0x02600b74(Wardraft_Dev_GrabKind_TypeInfo,&SStack_400);
												pSVar23[1] = pIVar21;
												func_0x026009b8(pSVar23.m_Items + 1,pIVar21);
												pSVar23[2] = pSVar14;
												func_0x026009b8(pSVar23.m_Items + 2,pSVar14);
												func_0x05699ae0(aWStack_3f0,&uStack_1c0,0x58);
												pIVar21 =  func_0x02600b74(Wardraft_Dev_HandPoseFit_Result_TypeInfo,aWStack_3f0);
												pSVar23[3] = pIVar21;
												func_0x026009b8(pSVar23.m_Items + 3,pIVar21);
												pSVar22 = pSStack_1c8;
												pSVar23[4] = pSVar22;
												func_0x026009b8(pSVar23.m_Items + 4,pSVar22);
												pSVar22 = System_String.Format("{0} ({1}, {2}): {3}{4}",pSVar23);
												Wardraft_Dev_HandPoseFitSelfTest.<CheckItem>g__Check_16_0(bVar11,pSVar22,&uStack_b8);
												if (style != 0) {
													pUVar17 = UnityEngine_GameObject.get_transform(inst);
													method =  Wardraft_Interaction_HandGrabPoint.GetPose(pWVar37,bVar2 != 0);
													if ((Wardraft_Dev_AmmoHold_TypeInfo._2).cctor_finished == 0) {
														func_0x02600b6c();
													}
													WVar57 = Wardraft_Dev_AmmoHold.Measure(pWVar20,hands,bVar2 != 0,style,pUVar17, method,true,1.5);
													pSVar28 = WVar57.text;
													pSVar23 = func_0x02600adc(object___TypeInfo,4);
													pSVar22 = UnityEngine_Object.get_name(pWVar37);
													pSVar23[0] = pSVar22;
													func_0x026009b8(pSVar23.m_Items,pSVar22);
													auStack_310._0_4_ = style;
													pIVar21 =  func_0x02600b74(Wardraft_Dev_AmmoHold_Style_TypeInfo,auStack_310);
													pSVar23[1] = pIVar21;
													func_0x026009b8(pSVar23.m_Items + 1,pIVar21);
													pSVar23[2] = pSVar14;
													func_0x026009b8(pSVar23.m_Items + 2,pSVar14);
													pSVar23[3] = pSVar28;
													func_0x026009b8(pSVar23.m_Items + 3,pSVar28);
													pSVar22 = System_String.Format("{0} ({1} hold, {2}): {3}",pSVar23);
													if ((Wardraft_Dev_HandPoseFitSelfTest_TypeInfo._2).cctor_finished == 0) {
														func_0x02600b6c();
													}
													Wardraft_Dev_HandPoseFitSelfTest.<CheckItem>g__Check_16_0(WVar57._0_4_ & 1,pSVar22,&uStack_b8);
												}
												if (0.0 < pWVar37.slideLength) {
													lVar24 = func_0x02600adc(float___TypeInfo,2);
													iVar30 = (int)*(ulong *)(lVar24 + 0x18);
													*(undefined4 *)(lVar24 + 0x20) = 0x3f000000;
													*(undefined4 *)(lVar24 + 0x24) = 0x3f800000;
													if (0 < iVar30) {
														uVar31 = 0;
														uVar32 = *(ulong *)(lVar24 + 0x18) & 0xffffffff;
														do {
															fVar41 = *(float *)(lVar24 + 0x20 + uVar31 * 4);
															pUVar17 = UnityEngine_Component.get_transform(pWVar37);
															UVar53 = UnityEngine_Transform.get_position(pUVar17);
															pUVar17 = UnityEngine_Component.get_transform(pWVar37);
															UVar54 = UnityEngine_Transform.get_forward(pUVar17);
															SStack_400._0_4_ = 0.0;
															SStack_400.value.x = 0.0;
															SStack_400.value.y = 0.0;
															SStack_400.value.z = 0.0;
															fVar42 = fVar41 * pWVar37.slideLength;
															UVar55.x = UVar53.x + UVar54.x * fVar42;
															UVar55.y = UVar53.y + UVar54.y * fVar42;
															UVar55.z = UVar53.z + UVar54.z * fVar42;
															System_Nullable<Vector3>.ctor(&SStack_400,UVar55, Method_System_Nullable<Vector3>__ctor__);
															if ((Wardraft_Dev_HandPoseFit_TypeInfo._2).cctor_finished == 0) {
																func_0x02600b6c();
															}
															along.value.x = SStack_400.value.x;
															along.hasValue = SStack_400.hasValue;
															along._1_3_ = SStack_400._1_3_;
															along.value.y = SStack_400.value.y;
															along.value.z = SStack_400.value.z;
															Wardraft_Dev_HandPoseFit.Pose(hands,pWVar37,bVar2 != 0,0.0,along);
															pUVar17 = UnityEngine_Component.get_transform(pWVar37);
															method = 0x0;
															Wardraft_Dev_HandPoseFit.Evaluate(auStack_310,pWVar20, hands,bVar2 != 0,(int)fVar12,1.0,pUVar17);
															func_0x05699ae0(&uStack_220,auStack_310,0x58);
															func_0x05699ae0(auStack_310,&uStack_220,0x58);
															pSVar22 = UnityEngine_Object.get_name(pWVar37);
															if ((Wardraft_Dev_HandPoseFitSelfTest_TypeInfo._2).cctor_finished == 0)
															{
																func_0x02600b6c();
															}
															func_0x05699ae0(&WStack_458,auStack_310,0x58);
															bVar11 = Wardraft_Dev_HandPoseFitSelfTest.OkAllowing(&WStack_458,(int)fVar12,key,pSVar22,&pSStack_228, method);
															pSVar23 = func_0x02600adc(object___TypeInfo,6);
															pSVar22 = UnityEngine_Object.get_name(pWVar37);
															pSVar23[0] = pSVar22;
															func_0x026009b8(pSVar23.m_Items,pSVar22);
															fStack_45c = fVar12;
															pIVar21 =  func_0x02600b74(Wardraft_Dev_GrabKind_TypeInfo,&fStack_45c);
															pSVar23[1] = pIVar21;
															func_0x026009b8(pSVar23.m_Items + 1,pIVar21);
															pSVar23[2] = pSVar14;
															func_0x026009b8(pSVar23.m_Items + 2,pSVar14);
															fStack_460 = fVar41 * 100.0;
															pIVar21 = func_0x02600b74(float_TypeInfo,&fStack_460);
															pSVar23[3] = pIVar21;
															func_0x026009b8(pSVar23.m_Items + 3,pIVar21);
															func_0x05699ae0(aWStack_3f0,&uStack_220,0x58);
															pIVar21 =  func_0x02600b74(Wardraft_Dev_HandPoseFit_Result_TypeInfo, aWStack_3f0);
															pSVar23[4] = pIVar21;
															func_0x026009b8(pSVar23.m_Items + 4,pIVar21);
															pSVar22 = pSStack_228;
															pSVar23[5] = pSVar22;
															func_0x026009b8(pSVar23.m_Items + 5,pSVar22);
															pSVar22 = System_String.Format("{0} ({1}, {2}, {3:F0}% along): {4}{5}",pSVar23);
															Wardraft_Dev_HandPoseFitSelfTest.<CheckItem>g__Check_16_0(bVar11,pSVar22,&uStack_b8);
															uVar32 = (ulong)*(uint *)(lVar24 + 0x18);
															uVar31 = uVar31 + 1;
														} while ((long)uVar31 < (long)(int)*(uint *)(lVar24 + 0x18));
													}
												}
												if (!bVar8) {
													UVar58 = UnityEngine_Transform.get_localRotation(pUStack_578);
													fVar44 = UVar58.w;
													fVar47 = UVar58.z;
													fVar43 = UVar58.y;
													fVar41 = UVar58.x;
													UVar53.y = fVar52 * 0.017453292;
													UVar53.x = fStack_580 * 0.017453292;
													UVar53.z = fVar51 * 0.017453292;
													UVar59 = UnityEngine_Quaternion.Internal_FromEulerRad(UVar53);
													fVar45 = UVar59.w;
													fVar48 = UVar59.z;
													fVar49 = UVar59.y;
													fVar42 = UVar59.x;
													value.x = (fVar43 * fVar48 + fVar44 * fVar42 + fVar41 * fVar45) - fVar47 * fVar49;
													value.y = (fVar47 * fVar42 + fVar44 * fVar49 + fVar43 * fVar45) - fVar41 * fVar48;
													value.z = (fVar41 * fVar49 + fVar44 * fVar48 + fVar47 * fVar45) - fVar43 * fVar42;
													value.w = ((fVar44 * fVar45 - fVar41 * fVar42) - fVar43 * fVar49) - fVar47 * fVar48;
													UnityEngine_Transform.set_localRotation(pUStack_578,value);
													Wardraft_Dev_HandPoseFit.SyncTrigger(pWVar20,pUStack_578);
													if ((Wardraft_Dev_HandPoseFit_TypeInfo._2).cctor_finished == 0) {
														func_0x02600b6c();
													}
													Wardraft_Dev_HandPoseFit.Pose(hands,pWVar37,bVar2 != 0,1.0, (System_Nullable_Vector3__o)ZEXT816(0));
													pUVar17 = UnityEngine_Component.get_transform(pWVar37);
													method = 0x0;
													Wardraft_Dev_HandPoseFit.Evaluate(auStack_310,pWVar20,hands, bVar2 != 0,(int)fVar12,1.0,pUVar17);
													func_0x05699ae0(&uStack_280,auStack_310,0x58);
													UnityEngine_Transform.set_localRotation(pUStack_578,UVar58);
													Wardraft_Dev_HandPoseFit.SyncTrigger(pWVar20,pUStack_578);
													func_0x05699ae0(auStack_310,&uStack_280,0x58);
													pSVar22 = UnityEngine_Object.get_name(pWVar37);
													if ((Wardraft_Dev_HandPoseFitSelfTest_TypeInfo._2).cctor_finished == 0) {
														func_0x02600b6c();
													}
													func_0x05699ae0(&WStack_4b8,auStack_310,0x58);
													bVar11 = Wardraft_Dev_HandPoseFitSelfTest.OkAllowing(&WStack_4b8,(int)fVar12,key,pSVar22,&pSStack_288,method);
													pSVar23 = func_0x02600adc(object___TypeInfo,5);
													pSVar22 = UnityEngine_Object.get_name(pWVar37);
													pSVar23[0] = pSVar22;
													func_0x026009b8(pSVar23.m_Items,pSVar22);
													pSVar23[1] = pSVar14;
													func_0x026009b8(pSVar23.m_Items + 1,pSVar14);
													SStack_400._0_4_ = fStack_580;
													pIVar21 = func_0x02600b74(float_TypeInfo,&SStack_400);
													pSVar23[2] = pIVar21;
													func_0x026009b8(pSVar23.m_Items + 2,pIVar21);
													func_0x05699ae0(aWStack_3f0,&uStack_280,0x58);
													pIVar21 =  func_0x02600b74(Wardraft_Dev_HandPoseFit_Result_TypeInfo, aWStack_3f0);
													pSVar23[3] = pIVar21;
													func_0x026009b8(pSVar23.m_Items + 3,pIVar21);
													pSVar14 = pSStack_288;
													pSVar23[4] = pSVar14;
													func_0x026009b8(pSVar23.m_Items + 4,pSVar14);
													pSVar14 = System_String.Format("{0} ({1}, trigger fully pulled {2:F0} deg): {3}{4}",pSVar23);
													Wardraft_Dev_HandPoseFitSelfTest.<CheckItem>g__Check_16_0(bVar11,pSVar14,&uStack_b8);
												}
											}
											uVar31 = (ulong)*(uint *)(lVar19 + 0x18);
											uVar36 = uVar36 + 1;
										} while ((long)uVar36 < (long)(int)*(uint *)(lVar19 + 0x18));
									}
									if (pWVar20 != null) {
										pWVar33 = pWVar20.klass;
										uVar6._0_1_ = (pWVar33._2).rank;
										uVar6._1_1_ = (pWVar33._2).minimumAlignment;
										uVar36 = (ulong)uVar6;
										if (uVar36 != 0) {
											piVar34 = &((pWVar33._1).interfaceOffsets).offset;
											do {
												if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar34 + -2)).interfaceType == System_IDisposable_TypeInfo) {
													pVVar25 = &(pWVar33.vtable)._0_Equals + *piVar34;
													goto LAB_029a1064;
												}
												uVar36 = uVar36 - 1;
												piVar34 = piVar34 + 4;
											} while (uVar36 != 0);
										}
										pVVar25 = (VirtualInvokeData *) func_0x025e35b8(pWVar20,System_IDisposable_TypeInfo,0);
		LAB_029a1064:
										(*pVVar25.methodPtr)(pWVar20,pVVar25.method);
									}
									if ((bVar10 == false && bVar9 == false) && (((byte)uStack_b8 & style != 0) != 0)) {
										if ((Wardraft_Dev_HandPoseFitSelfTest_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
										}
										__this_00 = Wardraft_Dev_HandPoseFitSelfTest.GunClearance(inst,style,pWVar37,hands,key,method);
										if (__this_00 == null) goto LAB_029a17d4;
										System_Collections_Generic_List<ValueTuple<object,_float>>.GetEnumerator(auStack_310, __this_00,  Method_System_Collections_Generic_List<ValueTuple<string,_float>>_GetEnumerator__);
										pSStack_2a8 = uStack_308;
										auStack_2b0 = auStack_310;
										pSStack_298 = pSStack_2f8;
										pIStack_2a0 = uStack_300;
										while (bVar8 = System_Collections_Generic_List_Enumerator<ValueTuple<object,_float>>.MoveNext( auStack_2b0,  Method_System_Collections_Generic_List_Enumerator<ValueTuple<string,_float>>_MoveNext__), pIVar21 = pIStack_2a0, bVar8) {
											fVar12 = pSStack_298._0_4_;
											pSVar14 = UnityEngine_Object.get_name(pWVar37);
											auStack_310._0_4_ = fVar12;
											arg2 = func_0x02600b74(float_TypeInfo,auStack_310);
											pSVar14 = System_String.Format("{0}: hand clear of the gun {1}: worst clip {2:F1} mm",pSVar14,pIVar21,arg2);
											if ((Wardraft_Dev_HandPoseFitSelfTest_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c();
											}
											Wardraft_Dev_HandPoseFitSelfTest.<CheckItem>g__Check_16_0(fVar12 <= 2.0,pSVar14,&uStack_b8);
										}
										System_Collections_Generic_List_Enumerator<ValueTuple<object,_float>>.Dispose(auStack_2b0,  Method_System_Collections_Generic_List_Enumerator<ValueTuple<string,_float>>_Dispose__);
									}
									if ((Wardraft_Dev_AmmoHold_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									Wardraft_Dev_AmmoHold.ForgetProfiles();
								}
								else {
									fVar12 = pWVar37.pinchWidth;
									UVar53 = Wardraft_Interaction_HandGrabPoint.GetPosition(pWVar37,false);
									UVar54 = Wardraft_Interaction_HandGrabPoint.GetPosition(pWVar37,true);
									pSVar14 = UnityEngine_Object.get_name(pWVar37);
									pSVar14 = System_String.Concat(pSVar14,": part thickness for the pinch is set");
									if ((Wardraft_Dev_HandPoseFitSelfTest_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c(Wardraft_Dev_HandPoseFitSelfTest_TypeInfo);
									}
									fVar12 = fVar12 * 1000.0;
									Wardraft_Dev_HandPoseFitSelfTest.<CheckItem>g__Check_16_0(0.0 < fVar12,pSVar14,&uStack_b8);
									pWVar20 =  func_0x02600c80(Wardraft_Dev_HandPoseFit_TypeInfo);
									Wardraft_Dev_HandPoseFit.ctor(pWVar20,inst,null);
									lVar19 = func_0x02600adc(bool___TypeInfo,2);
									uVar29 = (uint)*(ulong *)(lVar19 + 0x18);
									*(undefined1 *)(lVar19 + 0x21) = 1;
									if (0 < (int)uVar29) {
										uVar36 = 0;
										uVar31 = *(ulong *)(lVar19 + 0x18) & 0xffffffff;
										do {
											cVar3 = *(char *)(lVar19 + uVar36 + 0x20);
											ppSVar1 = &"left hand";
											if (cVar3 == '\0') {
												ppSVar1 = &"right hand";
											}
											pSVar14 = *ppSVar1;
											pUVar17 = UnityEngine_Component.get_transform(pWVar37);
											fVar41 = UVar54.z;
											fVar42 = UVar54.x;
											fVar43 = UVar54.y;
											if (cVar3 == '\0') {
												fVar41 = UVar53.z;
												fVar42 = UVar53.x;
												fVar43 = UVar53.y;
											}
											UVar55 = UnityEngine_Transform.TransformPoint(pUVar17,fVar42,fVar43,fVar41);
											if ((Wardraft_Dev_HandPoseFit_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c();
											}
											method = 0x0;
											Wardraft_Dev_HandPoseFit.Pose(hands,pWVar37,cVar3 != '\0',0.0, (System_Nullable_Vector3__o)ZEXT816(0));
											Wardraft_Dev_HandPoseFit.EvaluatePinch(auStack_310,pWVar20,hands, pWVar37,cVar3 != '\0',UVar55);
											pSVar28 = pSStack_2f8;
											pIVar21 = uStack_300;
											pSVar22 = uStack_308;
											auVar7 = auStack_310;
											fVar41 = (float)auStack_310._0_4_ - fVar12;
											fVar42 = ABS((float)auStack_310._4_4_);
											fVar43 = ABS((float)uStack_308);
											bVar9 = uStack_308._4_4_ <= 2.0;
											bVar10 = uStack_300._4_4_ <= 3.0;
											bVar8 = 0.3 < (float)uStack_300;
											arg0 = UnityEngine_Object.get_name(pWVar37);
											auStack_310 = auVar7;
											uStack_308 = pSVar22;
											uStack_300 = pIVar21;
											pSStack_2f8 = pSVar28;
											pIVar21 =  func_0x02600b74(Wardraft_Dev_HandPoseFit_PinchResult_TypeInfo, auStack_310);
											pSVar22 = System_String.Format("{0} (controller pinch, {1}, typical rotation): {2}",arg0, pSVar14,pIVar21);
											if ((Wardraft_Dev_HandPoseFitSelfTest_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c();
											}
											Wardraft_Dev_HandPoseFitSelfTest.<CheckItem>g__Check_16_0(bVar8 && ((bVar9 && ((ABS(fVar41) <= 3.0 && fVar42 <= 3.0) && fVar43 <= 3.0)) && bVar10),pSVar22,&uStack_b8);
											UVar58 = Wardraft_Interaction_HandGrabPoint.GetRotation(pWVar37,cVar3 != '\0');
											fVar49 = UVar58.w;
											fVar43 = UVar58.z;
											fVar42 = UVar58.y;
											fVar41 = UVar58.x;
											if ((Wardraft_Dev_HandPoseFit_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c();
											}
											pUVar39 = Wardraft_Dev_HandPoseFit.Turns;
											if ((int)pUVar39.Length < 1) {
												fVar47 = 0.0;
												fVar48 = 0.0;
											}
											else {
												uVar31 = 0;
												uVar32 = pUVar39.Length & 0xffffffff;
												pfVar18 = &pUVar39[0].z;
												fVar48 = 0.0;
												fVar47 = 0.0;
												do {
													UVar56.x = ((pfVar18 + -2)).x * 0.017453292;
													UVar56.y = pfVar18[-1] * 0.017453292;
													UVar56.z = *pfVar18 * 0.017453292;
													UVar59 = UnityEngine_Quaternion.Internal_FromEulerRad(UVar56);
													fVar50 = UVar59.w;
													fVar46 = UVar59.z;
													fVar45 = UVar59.y;
													fVar44 = UVar59.x;
													UVar56 = Wardraft_Interaction_HandGrabPoint.GetPosition(pWVar37,cVar3 != '\0');
													UVar59.w = ((fVar49 * fVar50 - fVar41 * fVar44) - fVar42 * fVar45) - fVar43 * fVar46;
													UVar59.z = (fVar41 * fVar45 + fVar49 * fVar46 + fVar43 * fVar50) - fVar42 * fVar44;
													UVar59.y = (fVar43 * fVar44 + fVar49 * fVar45 + fVar42 * fVar50) - fVar41 * fVar46;
													UVar59.x = (fVar42 * fVar46 + fVar49 * fVar44 + fVar41 * fVar50) - fVar43 * fVar45;
													Wardraft_Interaction_HandGrabPoint.PinchPose(pWVar37,cVar3 != '\0',UVar56,UVar59,UVar58,1.0, &pIStack_120,&UStack_130);
													__this_01 = hands.rig;
													pSStack_148 = 0x0;
													pIStack_150 = 0x0;
													fStack_138 = 0.0;
													fStack_134 = 0.0;
													fStack_140 = 0.0;
													fStack_13c = 0.0;
													pSStack_158 = 0x0;
													pSStack_160 = 0x1;
													pSStack_158 =  UnityEngine_Component.get_transform(pWVar37);
													func_0x026009b8((ulong)&pSStack_160 | 8);
													pSStack_148._0_4_ = fStack_118;
													pIStack_150 = pIStack_120;
													uStack_308 = pSStack_158;
													auStack_310 = (undefined1  [8])pSStack_160;
													pSStack_2f8 = pSStack_148;
													uStack_300 = pIStack_120;
													fStack_2e8 = fStack_138;
													fStack_2e4 = fStack_134;
													fStack_2f0 = fStack_140;
													fStack_2ec = fStack_13c;
													pSStack_338 = pSStack_158;
													pSStack_340 = pSStack_160;
													pSStack_328 = pSStack_148;
													pIStack_330 = pIStack_120;
													fStack_318 = fStack_138;
													fStack_314 = fStack_134;
													fStack_320 = fStack_140;
													fStack_31c = fStack_13c;
													Wardraft_Player_PlayerModelRig.SetHandOverride(__this_01,cVar3 != '\0',  &pSStack_340);
													Wardraft_Player_PlayerModelRig.SolveImmediate(hands.rig);
													Wardraft_Dev_HandPoseFit.EvaluatePinch(aWStack_3f0,pWVar20,hands,pWVar37,cVar3 != '\0',UVar55);
													uVar29 = (uint)pUVar39.Length;
													uVar32 = (ulong)uVar29;
													uVar31 = uVar31 + 1;
													if (fVar47 <= aWStack_3f0[0].centreToTargetMm) {
														fVar47 = aWStack_3f0[0].centreToTargetMm;
													}
													if (fVar48 <= aWStack_3f0[0].clipMm) {
														fVar48 = aWStack_3f0[0].clipMm;
													}
													pfVar18 = pfVar18 + 3;
												} while ((long)uVar31 < (long)(int)uVar29);
											}
											pSVar23 = func_0x02600adc(object___TypeInfo,4);
											pSVar22 = UnityEngine_Object.get_name(pWVar37);
											pSVar23[0] = pSVar22;
											func_0x026009b8(pSVar23.m_Items,pSVar22);
											pSVar23[1] = pSVar14;
											func_0x026009b8(pSVar23.m_Items + 1,pSVar14);
											auStack_310._0_4_ = fVar47;
											pIVar21 = func_0x02600b74(float_TypeInfo,auStack_310);
											pSVar23[2] = pIVar21;
											func_0x026009b8(pSVar23.m_Items + 2,pIVar21);
											aWStack_3f0[0].openingMm = fVar48;
											pIVar21 = func_0x02600b74(float_TypeInfo,aWStack_3f0);
											pSVar23[3] = pIVar21;
											func_0x026009b8(pSVar23.m_Items + 3,pIVar21);
											pSVar14 = System_String.Format("{0} ({1}, controller turned 20 deg 6 ways): pinch centre stays {2:F1} mm from the part, worst clip {3:F1} mm",pSVar23);
											if ((Wardraft_Dev_HandPoseFitSelfTest_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c();
											}
											Wardraft_Dev_HandPoseFitSelfTest.<CheckItem>g__Check_16_0(fVar48 <= 6.0 && fVar47 <= 3.0,pSVar14,&uStack_b8);
											uVar31 = (ulong)*(uint *)(lVar19 + 0x18);
											uVar36 = uVar36 + 1;
										} while ((long)uVar36 < (long)(int)*(uint *)(lVar19 + 0x18));
									}
									if (pWVar20 != null) {
										pWVar33 = pWVar20.klass;
										uVar5._0_1_ = (pWVar33._2).rank;
										uVar5._1_1_ = (pWVar33._2).minimumAlignment;
										uVar36 = (ulong)uVar5;
										if (uVar36 != 0) {
											piVar34 = &((pWVar33._1).interfaceOffsets).offset;
											do {
												if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar34 + -2)).interfaceType == System_IDisposable_TypeInfo) {
													pVVar25 = &(pWVar33.vtable)._0_Equals + *piVar34;
													goto LAB_029a0128;
												}
												uVar36 = uVar36 - 1;
												piVar34 = piVar34 + 4;
											} while (uVar36 != 0);
										}
										pVVar25 = (VirtualInvokeData *) func_0x025e35b8(pWVar20,System_IDisposable_TypeInfo,0);
		LAB_029a0128:
										(*pVVar25.methodPtr)(pWVar20,pVVar25.method);
									}
								}
							}
						}
						uVar29 = (uint)pSVar13.Length;
						uVar35 = uVar35 + 1;
					} while ((int)uVar35 < (int)uVar29);
				}
			}
			return (int)uStack_a8;
		}
		LAB_029a17d4:
		ThrowNullReferenceException();
	}

	private static List<ValueTuple<string, float>> GunClearance(GameObject item, AmmoHold.Style style, HandGrabPoint hp, HandPoseFit.Hands hands, string itemKey)
	{
		System_String_o **ppSVar1;
		byte bVar2;
		char cVar3;
		ushort uVar4;
		System_ValueTuple_object__float__o item_00;
		System_ValueTuple_object__float__o item_01;
		UnityEngine_Quaternion_o rotation;
		MethodInfo *pMVar5;
		undefined4 item2;
		bool bVar6;
		int iVar7;
		System_Collections_Generic_List_ValueTuple_string__float___o *this;
		Wardraft_Network_Items_ItemPrefabLibrary_o *__this_00;
		System_String_o *pSVar8;
		UnityEngine_Object_o *pUVar9;
		UnityEngine_Transform_o *pUVar10;
		System_Object_array *pSVar11;
		UnityEngine_Object_o *x;
		System_Collections_Generic_List_T__o *__this_01;
		Il2CppObject *pIVar12;
		System_Reflection_FieldInfo_o *pSVar13;
		long *plVar14;
		float *pfVar15;
		Wardraft_Dev_HandPoseFit_o *__this_02;
		long lVar16;
		System_String_o *item1;
		VirtualInvokeData *pVVar17;
		uint uVar18;
		System_ValueTuple_string__float__array *pSVar19;
		ulong uVar20;
		Wardraft_Dev_HandPoseFit_c *pWVar21;
		int *piVar22;
		uint uVar23;
		System_Collections_Generic_List_ValueTuple_string__float___o *pSVar24;
		Il2CppClass *__this_03;
		UnityEngine_Component_o *__this_04;
		ulong uVar25;
		float fVar26;
		float fVar27;
		float fVar28;
		float fVar29;
		float fVar30;
		float fVar31;
		float fVar32;
		float fVar33;
		UnityEngine_Vector3_o UVar34;
		UnityEngine_Vector3_o UVar35;
		UnityEngine_Vector3_o item2_00;
		UnityEngine_Quaternion_o UVar36;
		undefined1 auStack_1b0 [24];
		System_String_o *pSStack_198;
		Il2CppObject *pIStack_190;
		float fStack_188;
		float fStack_184;
		undefined8 uStack_180;
		undefined1 auStack_150 [8];
		System_String_o *pSStack_148;
		System_String_o *pSStack_140;
		System_String_o *pSStack_138;
		Il2CppObject *pIStack_130;
		undefined8 uStack_128;
		UnityEngine_Object_o **ppUStack_120;
		UnityEngine_GameObject_o **ppUStack_118;
		undefined1 auStack_110 [8];
		System_String_o *pSStack_108;
		System_String_o *pSStack_100;
		System_String_o *pSStack_f8;
		float fStack_f0;
		undefined4 uStack_ec;
		undefined8 uStack_e8;
		float fStack_e0;
		float fStack_dc;
		UnityEngine_Object_o *pUStack_d8;
		Il2CppObject *pIStack_d0;
		System_String_o *pSStack_c8;
		System_String_o *pSStack_c0;
		System_String_o *pSStack_b8;
		Il2CppObject *pIStack_b0;
		UnityEngine_GameObject_o *pUStack_98;

		pUStack_98 = item;
		fStack_e0 = 0.0;
		fStack_dc = 0.0;
		pUStack_d8 = 0x0;
		pSStack_f8 = 0x0;
		pSStack_100 = 0x0;
		uStack_e8._0_4_ = 0.0;
		uStack_e8._4_4_ = 0.0;
		fStack_f0 = 0.0;
		uStack_ec = 0;
		pSStack_108 = 0x0;
		auStack_110 = (undefined1  [8])0x0;
		this =  func_0x02600c80(System_Collections_Generic_List<ValueTuple<string,_float>>_TypeInfo);
		System_Collections_Generic_List<ValueTuple<object,_float>>.ctor(this,  Method_System_Collections_Generic_List<ValueTuple<string,_float>>__ctor__);
		__this_00 = Wardraft_Network_Items_ItemPrefabLibrary.Get();
		if ((Wardraft_Dev_AmmoHold_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_AmmoHold_TypeInfo);
		}
		pSVar8 = Wardraft_Dev_AmmoHold.GunOf(itemKey);
		if (__this_00 == null) {
		LAB_029a2ba0:
			ThrowNullReferenceException();
		}
		iVar7 = Wardraft_Network_Items_ItemPrefabLibrary.IndexOf(__this_00,pSVar8);
		pUVar9 =  Wardraft_Network_Items_ItemPrefabLibrary.Prefab(__this_00,iVar7);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar6 = UnityEngine_Object.op_Equality(pUVar9,null);
		if (bVar6) {
			auStack_1b0._0_4_ = 0.0;
			auStack_1b0._4_4_ = 0;
			auStack_1b0._8_8_ = 0x0;
			System_ValueTuple<object,_float>.ctor(auStack_1b0, "(gun prefab missing)",99.0, Method_System_ValueTuple<string,_float>__ctor__);
			pMVar5 = Method_System_Collections_Generic_List<ValueTuple<string,_float>>_Add__;
			if (this != null) {
				item_00.Item1._4_4_ = auStack_1b0._4_4_;
				item_00.Item1._0_4_ = auStack_1b0._0_4_;
				item_00._8_8_ = auStack_1b0._8_8_;
				pSVar19 = this._items;
				this._version = this._version + 1;
				if (pSVar19 != null) {
					uVar18 = this._size;
					if (uVar18 < (uint)pSVar19.Length) {
						this._size = uVar18 + 1;
						pSVar19[(int)uVar18].Item1 = CONCAT44(auStack_1b0._4_4_,auStack_1b0._0_4_);
						*(undefined8 *)&pSVar19[(int)uVar18].Item2 = auStack_1b0._8_8_;
						func_0x026009b8(pSVar19.m_Items + (int)uVar18,0);
						return this;
					}
					System_Collections_Generic_List<ValueTuple<object,_float>>.AddWithResize(this,item_00, *(MethodInfo_346260C **)(*(long *)(*(long *)(pMVar5 + 0x20) + 0xc0) + 0x70));
					return this;
				}
			}
			goto LAB_029a2ba0;
		}
		if ((item == null) || (pUVar10 = UnityEngine_GameObject.get_transform(item), pUVar10 == null)) goto LAB_029a2ba0;
		pUVar10 = UnityEngine_Transform.get_parent(pUVar10);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		pUVar9 =  UnityEngine_Object.Instantiate<object>(pUVar9,pUVar10, Method_UnityEngine_Object_Instantiate<GameObject>__);
		pUStack_d8 = pUVar9;
		if ((pUVar9 == null) || (pUVar10 = UnityEngine_GameObject.get_transform(pUVar9), pUVar10 == null)) goto LAB_029a2ba0;
		UnityEngine_Transform.set_localPosition(pUVar10,(UnityEngine_Vector3_o)(ZEXT412(0x40000000) << 0x40));
		pUVar10 = UnityEngine_GameObject.get_transform(pUVar9);
		if (pUVar10 == null) goto LAB_029a2ba0;
		UnityEngine_Transform.set_localRotation(pUVar10,UnityEngine_Quaternion.identityQuaternion);
		ppUStack_120 = &pUStack_d8;
		uStack_128 = 0;
		ppUStack_118 = &pUStack_98;
		pSVar11 = UnityEngine_GameObject.GetComponentsInChildren<object>(pUVar9,true,  Method_UnityEngine_GameObject_GetComponentsInChildren<Magazine>__);
		uVar18 = (uint)pSVar11.Length;
		if (0 < (int)uVar18) {
			uVar23 = 0;
			do {
				__this_04 = pSVar11[(int)uVar23];
				x = UnityEngine_Component.get_gameObject(__this_04);
				pUVar9 = pUStack_d8;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar6 = UnityEngine_Object.op_Inequality(x,pUVar9);
				if (bVar6) {
					pUVar9 =  UnityEngine_Component.get_gameObject(__this_04);
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					UnityEngine_Object.DestroyImmediate(pUVar9);
				}
				uVar18 = (uint)pSVar11.Length;
				uVar23 = uVar23 + 1;
			} while ((int)uVar23 < (int)uVar18);
		}
		__this_01 =  func_0x02600c80(System_Collections_Generic_List<ValueTuple<string,_Vector3,_Quaternion>>_TypeInfo);
		System_Collections_Generic_List<ValueTuple<object,_Vector3,_Quaternion>>.ctor(__this_01,  Method_System_Collections_Generic_List<ValueTuple<string,_Vector3,_Quaternion>>__ctor__);
		if (style == 3) {
			pUVar9 =  UnityEngine_GameObject.GetComponent<object>(pUStack_d8,  Method_UnityEngine_GameObject_GetComponent<TubeMagazine>__);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar6 = UnityEngine_Object.op_Equality(pUVar9,null);
			if (bVar6) {
				iVar7 = 8;
				pSVar24 = this;
				goto LAB_029a2b34;
			}
			if ((Wardraft_Dev_HandPoseFitSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar13 = Wardraft_Dev_HandPoseFitSelfTest.LoadingPortField;
			pUVar10 =  (*(pSVar13.klass.vtable)._25_unknown.methodPtr) (pSVar13,pUVar9,(pSVar13.klass.vtable)._25_unknown.method);
			bVar2 = (UnityEngine_Transform_TypeInfo._2).naturalAligment;
			if (((pUVar10.klass._2).naturalAligment < bVar2) || ((pUVar10.klass._2).typeHierarchy[(ulong)bVar2 - 1] != UnityEngine_Transform_TypeInfo)) {
				ThrowInvalidCastException();
			}
			UVar34 = UnityEngine_Transform.get_position(pUVar10);
			pUVar10 = UnityEngine_GameObject.get_transform(pUStack_d8);
			UVar35 = UnityEngine_Transform.get_up(pUVar10);
			pUVar10 = UnityEngine_GameObject.get_transform(pUStack_d8);
			UVar36 = UnityEngine_Transform.get_rotation(pUVar10);
			pIStack_130 = 0x0;
			item2_00.x = UVar34.x - UVar35.x * 0.03;
			item2_00.y = UVar34.y - UVar35.y * 0.03;
			item2_00.z = UVar34.z - UVar35.z * 0.03;
			pSStack_148 = 0x0;
			auStack_150 = (undefined1  [8])0x0;
			pSStack_138 = 0x0;
			pSStack_140 = 0x0;
			System_ValueTuple<object,_Vector3,_Quaternion>.ctor(auStack_150, "(shell 3 cm under the loading port)",item2_00,UVar36, Method_System_ValueTuple<string,_Vector3,_Quaternion>__ctor__);
			pMVar5 = Method_System_Collections_Generic_List<ValueTuple<string,_Vector3,_Quaternion>>_Add__;
			pSStack_c8 = pSStack_148;
			pIStack_d0 = auStack_150;
			pSStack_b8 = pSStack_138;
			pSStack_c0 = pSStack_140;
			pIStack_b0 = pIStack_130;
			pSVar11 = __this_01._items;
			__this_01._version = __this_01._version + 1;
			uVar18 = __this_01._size;
			if (uVar18 < (uint)pSVar11.Length) {
				__this_01._size = uVar18 + 1;
				pSVar11[(long)(int)uVar18 * 5 + 4] = pIStack_130;
				pSVar11[(long)(int)uVar18 * 5 + 1] = pSStack_148;
				pSVar11[(long)(int)uVar18 * 5] = auStack_150;
				pSVar11[(long)(int)uVar18 * 5 + 3] = pSStack_138;
				pSVar11[(long)(int)uVar18 * 5 + 2] = pSStack_140;
				func_0x026009b8(pSVar11.m_Items + (long)(int)uVar18 * 5,0);
			}
			else {
				auStack_1b0._8_8_ = pSStack_148;
				auStack_1b0._0_4_ = auStack_150._0_4_;
				auStack_1b0._4_4_ = auStack_150._4_4_;
				pSStack_198 = pSStack_138;
				auStack_1b0._16_8_ = pSStack_140;
				pIStack_190 = pIStack_130;
				System_Collections_Generic_List<ValueTuple<object,_Vector3,_Quaternion>>.AddWithResize(__this_01,auStack_1b0, *(MethodInfo_3491080 **)(*(long *)(*(long *)(pMVar5 + 0x20) + 0xc0) + 0x70));
			}
		}
		else {
			pIVar12 = UnityEngine_GameObject.GetComponentInChildren<object>(pUStack_d8,true,  Method_UnityEngine_GameObject_GetComponentInChildren<MagazineWell>__);
			__this_03 = pIVar12[2].klass;
			UVar34 = UnityEngine_Transform.get_position(__this_03);
			UVar36 = UnityEngine_Transform.get_rotation(__this_03);
			pIStack_130 = 0x0;
			pSStack_148 = 0x0;
			auStack_150 = (undefined1  [8])0x0;
			pSStack_138 = 0x0;
			pSStack_140 = 0x0;
			System_ValueTuple<object,_Vector3,_Quaternion>.ctor(auStack_150, "(mag seated)",UVar34,UVar36, Method_System_ValueTuple<string,_Vector3,_Quaternion>__ctor__);
			pMVar5 = Method_System_Collections_Generic_List<ValueTuple<string,_Vector3,_Quaternion>>_Add__;
			pSStack_c8 = pSStack_148;
			pIStack_d0 = auStack_150;
			pSStack_b8 = pSStack_138;
			pSStack_c0 = pSStack_140;
			pIStack_b0 = pIStack_130;
			pSVar11 = __this_01._items;
			__this_01._version = __this_01._version + 1;
			uVar18 = __this_01._size;
			if (uVar18 < (uint)pSVar11.Length) {
				__this_01._size = uVar18 + 1;
				pSVar11[(long)(int)uVar18 * 5 + 4] = pIStack_130;
				pSVar11[(long)(int)uVar18 * 5 + 1] = pSStack_148;
				pSVar11[(long)(int)uVar18 * 5] = auStack_150;
				pSVar11[(long)(int)uVar18 * 5 + 3] = pSStack_138;
				pSVar11[(long)(int)uVar18 * 5 + 2] = pSStack_140;
				func_0x026009b8(pSVar11.m_Items + (long)(int)uVar18 * 5,0);
			}
			else {
				auStack_1b0._8_8_ = pSStack_148;
				auStack_1b0._0_4_ = auStack_150._0_4_;
				auStack_1b0._4_4_ = auStack_150._4_4_;
				pSStack_198 = pSStack_138;
				auStack_1b0._16_8_ = pSStack_140;
				pIStack_190 = pIStack_130;
				System_Collections_Generic_List<ValueTuple<object,_Vector3,_Quaternion>>.AddWithResize(__this_01,auStack_1b0, *(MethodInfo_3491080 **)(*(long *)(*(long *)(pMVar5 + 0x20) + 0xc0) + 0x70));
			}
			if (*(char *)((long)&pIVar12[4].monitor + 4) != '\0') {
				if ((Wardraft_Dev_HandPoseFitSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pSVar13 = Wardraft_Dev_HandPoseFitSelfTest.RockPivotField;
				plVar14 = (long *)(*(pSVar13.klass.vtable)._25_unknown.methodPtr) (pSVar13,pIVar12,(pSVar13.klass.vtable)._25_unknown.method);
				if (*(Il2CppClass **)(*plVar14 + 0x40) != (UnityEngine_Vector3_TypeInfo._1).element_class) {
					ThrowInvalidCastException();
				}
				pfVar15 = (float *)func_0x02600b78();
				pSVar13 = Wardraft_Dev_HandPoseFitSelfTest.RockAngleField;
				fVar33 = *pfVar15;
				fVar32 = pfVar15[1];
				fVar31 = pfVar15[2];
				plVar14 = (long *)(*(pSVar13.klass.vtable)._25_unknown.methodPtr) (pSVar13,pIVar12,(pSVar13.klass.vtable)._25_unknown.method);
				if (*(long *)(*plVar14 + 0x40) != *(long *)(float_TypeInfo + 0x40)) {
					ThrowInvalidCastException(plVar14);
				}
				UVar34 = UnityEngine_Vector3.rightVector;
				pfVar15 = (float *)func_0x02600b78(plVar14);
				UVar36 = UnityEngine_Quaternion.AngleAxis(-*pfVar15,UVar34);
				fVar29 = UVar36.w;
				fVar28 = UVar36.z;
				fVar27 = UVar36.y;
				fVar26 = UVar36.x;
				UVar34.x = -fVar33;
				UVar34.y = -fVar32;
				UVar34.z = -fVar31;
				UVar34 = UnityEngine_Quaternion.op_Multiply(UVar36,UVar34);
				UVar34 = UnityEngine_Transform.TransformPoint(__this_03,fVar33 + UVar34.x,fVar32 + UVar34.y, fVar31 + UVar34.z);
				UVar36 = UnityEngine_Transform.get_rotation(__this_03);
				fVar30 = UVar36.w;
				fVar33 = UVar36.z;
				fVar32 = UVar36.y;
				fVar31 = UVar36.x;
				pIStack_130 = 0x0;
				UVar36.x = (fVar28 * fVar32 + fVar26 * fVar30 + fVar29 * fVar31) - fVar27 * fVar33;
				UVar36.y = (fVar26 * fVar33 + fVar27 * fVar30 + fVar29 * fVar32) - fVar28 * fVar31;
				UVar36.z = (fVar27 * fVar31 + fVar28 * fVar30 + fVar29 * fVar33) - fVar26 * fVar32;
				UVar36.w = ((fVar29 * fVar30 - fVar26 * fVar31) - fVar27 * fVar32) - fVar28 * fVar33;
				pSStack_148 = 0x0;
				auStack_150 = (undefined1  [8])0x0;
				pSStack_138 = 0x0;
				pSStack_140 = 0x0;
				System_ValueTuple<object,_Vector3,_Quaternion>.ctor(auStack_150, "(mag hooked, rock-in start)",UVar34,UVar36, Method_System_ValueTuple<string,_Vector3,_Quaternion>__ctor__);
				pMVar5 = Method_System_Collections_Generic_List<ValueTuple<string,_Vector3,_Quaternion>>_Add__;
				pSStack_c8 = pSStack_148;
				pIStack_d0 = auStack_150;
				pSStack_b8 = pSStack_138;
				pSStack_c0 = pSStack_140;
				pIStack_b0 = pIStack_130;
				pSVar11 = __this_01._items;
				__this_01._version = __this_01._version + 1;
				uVar18 = __this_01._size;
				if (uVar18 < (uint)pSVar11.Length) {
					__this_01._size = uVar18 + 1;
					pSVar11[(long)(int)uVar18 * 5 + 4] = pIStack_130;
					pSVar11[(long)(int)uVar18 * 5 + 1] = pSStack_148;
					pSVar11[(long)(int)uVar18 * 5] = auStack_150;
					pSVar11[(long)(int)uVar18 * 5 + 3] = pSStack_138;
					pSVar11[(long)(int)uVar18 * 5 + 2] = pSStack_140;
					func_0x026009b8(pSVar11.m_Items + (long)(int)uVar18 * 5,0);
				}
				else {
					auStack_1b0._8_8_ = pSStack_148;
					auStack_1b0._0_4_ = auStack_150._0_4_;
					auStack_1b0._4_4_ = auStack_150._4_4_;
					pSStack_198 = pSStack_138;
					auStack_1b0._16_8_ = pSStack_140;
					pIStack_190 = pIStack_130;
					System_Collections_Generic_List<ValueTuple<object,_Vector3,_Quaternion>>.AddWithResize(__this_01,auStack_1b0, *(MethodInfo_3491080 **)(*(long *)(*(long *)(pMVar5 + 0x20) + 0xc0) + 0x70));
				}
			}
		}
		pUVar9 = pUStack_d8;
		__this_02 = func_0x02600c80(Wardraft_Dev_HandPoseFit_TypeInfo);
		Wardraft_Dev_HandPoseFit.ctor(__this_02,pUVar9,null);
		System_Collections_Generic_List<ValueTuple<object,_Vector3,_Quaternion>>.GetEnumerator(auStack_1b0,__this_01,  Method_System_Collections_Generic_List<ValueTuple<string,_Vector3,_Quaternion>>_GetEnumerator__);
		auStack_110 = (undefined1  [8])CONCAT44(auStack_1b0._4_4_,auStack_1b0._0_4_);
		pSStack_108 = auStack_1b0._8_8_;
		pSStack_f8 = pSStack_198;
		pSStack_100 = auStack_1b0._16_8_;
		fStack_e0 = (float)uStack_180;
		fStack_dc = SUB84(uStack_180,4);
		uStack_e8._0_4_ = fStack_188;
		uStack_e8._4_4_ = fStack_184;
		fStack_f0 = SUB84(pIStack_190,0);
		uStack_ec = (undefined4)((ulong)pIStack_190 >> 0x20);
		while (bVar6 = System_Collections_Generic_List_Enumerator<ValueTuple<object,_Vector3,_Quaternion>>.MoveNext(auStack_110,  Method_System_Collections_Generic_List_Enumerator<ValueTuple<string,_Vector3,_Quaternion>>_MoveNext__), pSVar8 = pSStack_100, bVar6) {
			UVar35.z = fStack_f0;
			UVar35._0_8_ = pSStack_f8;
			rotation.y = (float)uStack_e8;
			rotation.z = uStack_e8._4_4_;
			rotation.x = (float)uStack_ec;
			rotation.w = fStack_e0;
			pUVar10 = UnityEngine_GameObject.get_transform(pUStack_98);
			UnityEngine_Transform.SetPositionAndRotation(pUVar10,UVar35,rotation);
			lVar16 = func_0x02600adc(bool___TypeInfo,2);
			uVar18 = (uint)*(ulong *)(lVar16 + 0x18);
			*(undefined1 *)(lVar16 + 0x21) = 1;
			if (0 < (int)uVar18) {
				uVar25 = 0;
				uVar20 = *(ulong *)(lVar16 + 0x18) & 0xffffffff;
				do {
					cVar3 = *(char *)(lVar16 + 0x20 + uVar25);
					if ((Wardraft_Dev_HandPoseFit_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					Wardraft_Dev_HandPoseFit.Pose(hands,hp,cVar3 != '\0',0.0,(System_Nullable_Vector3__o)ZEXT816(0));
					ppSVar1 = &"left";
					if (cVar3 == '\0') {
						ppSVar1 = &"right";
					}
					item1 = System_String.Concat(pSVar8,", ",*ppSVar1," hand");
					if ((Wardraft_Dev_HandPoseFit_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					iVar7 = Wardraft_Dev_HandPoseFit.KindOf(hp);
					Wardraft_Dev_HandPoseFit.Evaluate(auStack_1b0,__this_02,hands,cVar3 != '\0', iVar7,1.0,null);
					item2 = auStack_1b0._0_4_;
					auStack_1b0._0_4_ = 0.0;
					auStack_1b0._4_4_ = 0;
					auStack_1b0._8_8_ = 0x0;
					System_ValueTuple<object,_float>.ctor(auStack_1b0,item1, (float)item2, Method_System_ValueTuple<string,_float>__ctor__);
					pMVar5 = Method_System_Collections_Generic_List<ValueTuple<string,_float>>_Add__;
					item_01.Item1._4_4_ = auStack_1b0._4_4_;
					item_01.Item1._0_4_ = auStack_1b0._0_4_;
					item_01._8_8_ = auStack_1b0._8_8_;
					pSVar19 = this._items;
					this._version = this._version + 1;
					uVar18 = this._size;
					if (uVar18 < (uint)pSVar19.Length) {
						this._size = uVar18 + 1;
						pSVar19[(int)uVar18].Item1 = CONCAT44(auStack_1b0._4_4_,auStack_1b0._0_4_);
						*(undefined8 *)&pSVar19[(int)uVar18].Item2 = auStack_1b0._8_8_;
						func_0x026009b8(pSVar19.m_Items + (int)uVar18,0);
					}
					else {
						System_Collections_Generic_List<ValueTuple<object,_float>>.AddWithResize(this,item_01, *(MethodInfo_346260C **)(*(long *)(*(long *)(pMVar5 + 0x20) + 0xc0) + 0x70));
					}
					uVar20 = (ulong)*(uint *)(lVar16 + 0x18);
					uVar25 = uVar25 + 1;
				} while ((long)uVar25 < (long)(int)*(uint *)(lVar16 + 0x18));
			}
		}
		System_Collections_Generic_List_Enumerator<ValueTuple<object,_Vector3,_Quaternion>>.Dispose(auStack_110,  Method_System_Collections_Generic_List_Enumerator<ValueTuple<string,_Vector3,_Quaternion>>_Dispose__);
		if (__this_02 != null) {
			pWVar21 = __this_02.klass;
			uVar4._0_1_ = (pWVar21._2).rank;
			uVar4._1_1_ = (pWVar21._2).minimumAlignment;
			uVar25 = (ulong)uVar4;
			if (uVar25 != 0) {
				piVar22 = &((pWVar21._1).interfaceOffsets).offset;
				do {
					if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar22 + -2)).interfaceType == System_IDisposable_TypeInfo) {
						pVVar17 = &(pWVar21.vtable)._0_Equals + *piVar22;
						goto LAB_029a2b18;
					}
					uVar25 = uVar25 - 1;
					piVar22 = piVar22 + 4;
				} while (uVar25 != 0);
			}
			pVVar17 = (VirtualInvokeData *)func_0x025e35b8(__this_02,System_IDisposable_TypeInfo,0);
		LAB_029a2b18:
			(*pVVar17.methodPtr)(__this_02,pVVar17.method);
		}
		iVar7 = 0x10;
		pSVar24 = 0x0;
		LAB_029a2b34:
		func_0x02292138(&uStack_128);
		if (iVar7 != 8) {
			pSVar24 = this;
		}
		return pSVar24;
	}

	public void .ctor()
	{
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return;
	}

	private static void .cctor()
	{
		System_ValueTuple_float__object__o value;
		System_ValueTuple_float__object__o value_00;
		System_ValueTuple_float__object__o value_01;
		System_ValueTuple_float__object__o value_02;
		System_ValueTuple_float__object__o value_03;
		System_ValueTuple_float__object__o value_04;
		System_ValueTuple_float__object__o value_05;
		System_ValueTuple_float__object__o value_06;
		System_ValueTuple_float__object__o value_07;
		System_ValueTuple_float__object__o value_08;
		System_ValueTuple_float__object__o value_09;
		System_ValueTuple_float__object__o value_10;
		System_ValueTuple_float__object__o value_11;
		System_ValueTuple_float__object__o value_12;
		System_ValueTuple_float__object__o value_13;
		System_ValueTuple_float__object__o value_14;
		Il2CppType *handle;
		System_String_array *pSVar1;
		System_Type_o *pSVar2;
		System_Reflection_FieldInfo_o *pSVar3;
		System_Collections_Generic_Dictionary_TKey__TValue__o *this;
		System_Collections_Generic_Dictionary_string__ValueTuple_float__string___o **ppSVar4;
		System_Reflection_FieldInfo_o **ppSVar5;
		System_ValueTuple_float__object__o SStack_160;
		System_ValueTuple_float__object__o SStack_150;
		System_ValueTuple_float__object__o SStack_140;
		System_ValueTuple_float__object__o SStack_130;
		System_ValueTuple_float__object__o SStack_120;
		System_ValueTuple_float__object__o SStack_110;
		System_ValueTuple_float__object__o SStack_100;
		System_ValueTuple_float__object__o SStack_f0;
		System_ValueTuple_float__object__o SStack_e0;
		System_ValueTuple_float__object__o SStack_d0;
		System_ValueTuple_float__object__o SStack_c0;
		System_ValueTuple_float__object__o SStack_b0;
		System_ValueTuple_float__object__o SStack_a0;
		System_ValueTuple_float__object__o SStack_90;
		System_ValueTuple_float__object__o SStack_80;
		System_ValueTuple_float__object__o SStack_70;

		pSVar1 = func_0x02600adc(string___TypeInfo,0x12);
		if (pSVar1 != null) {
			if ((int)pSVar1.Length != 0) {
				pSVar1[0] = "Harrow12";
				func_0x026009b8(pSVar1.m_Items);
				if (1 < (uint)pSVar1.Length) {
					pSVar1[1] = "Harrow12Shell";
					func_0x026009b8(pSVar1.m_Items + 1);
					if (2 < (uint)pSVar1.Length) {
						pSVar1[2] = "MartenC5";
						func_0x026009b8(pSVar1.m_Items + 2);
						if (3 < (uint)pSVar1.Length) {
							pSVar1[3] = "MartenC5Mag";
							func_0x026009b8(pSVar1.m_Items + 3);
							if (4 < (uint)pSVar1.Length) {
								pSVar1[4] = "Taiga39";
								func_0x026009b8(pSVar1.m_Items + 4);
								if (5 < (uint)pSVar1.Length) {
									pSVar1[5] = "Taiga39Mag";
									func_0x026009b8(pSVar1.m_Items + 5);
									if (6 < (uint)pSVar1.Length) {
										pSVar1[6] = "StoatA2";
										func_0x026009b8(pSVar1.m_Items + 6);
										if (7 < (uint)pSVar1.Length) {
											pSVar1[7] = "StoatA2Mag";
											func_0x026009b8(pSVar1.m_Items + 7);
											if (8 < (uint)pSVar1.Length) {
												pSVar1[8] = "WrenPDW";
												func_0x026009b8(pSVar1.m_Items + 8);
												if (9 < (uint)pSVar1.Length) {
													pSVar1[9] = "WrenPDWMag";
													func_0x026009b8(pSVar1.m_Items + 9);
													if (10 < (uint)pSVar1.Length) {
														pSVar1[10] = "Hornet50";
														func_0x026009b8(pSVar1.m_Items + 10);
														if (0xb < (uint)pSVar1.Length) {
															pSVar1[0xb] = "Hornet50Mag";
															func_0x026009b8(pSVar1.m_Items + 0xb);
															if (0xc < (uint)pSVar1.Length) {
																pSVar1[0xc] = "Osprey50";
																func_0x026009b8(pSVar1.m_Items + 0xc);
																if (0xd < (uint)pSVar1.Length) {
																	pSVar1[0xd] = "Osprey50Mag";
																	func_0x026009b8(pSVar1.m_Items + 0xd);
																	if (0xe < (uint)pSVar1.Length) {
																		pSVar1[0xe] = "Badger";
																		func_0x026009b8(pSVar1.m_Items + 0xe);
																		if (0xf < (uint)pSVar1.Length) {
																			pSVar1[0xf] = "BadgerRound";
																			func_0x026009b8(pSVar1.m_Items + 0xf);
																			if (0x10 < (uint)pSVar1.Length) {
																				pSVar1[0x10] = "Glock";
																				func_0x026009b8(pSVar1.m_Items + 0x10);
																				if (0x11 < (uint)pSVar1.Length) {
																					pSVar1[0x11] = "TEC9";
																					func_0x026009b8();
																					Wardraft_Dev_HandPoseFitSelfTest. Fitted = pSVar1;
																					func_0x026009b8(Wardraft_Dev_HandPoseFitSelfTest_TypeInfo. static_fields,pSVar1);
																					Wardraft_Dev_HandPoseFitSelfTest. _LastReport_k__BackingField = "";
																					func_0x026009b8();
																					handle = Wardraft_Weapons_GunTriggerVisual_var;
																					if ((System_Type_TypeInfo._2).cctor_finished == 0) {
																						func_0x02600b6c();
																					}
																					pSVar2 = System_Type.GetTypeFromHandle((System_RuntimeTypeHandle_o)handle);
																					if (pSVar2 != null) {
																						pSVar3 =  (*(pSVar2.klass.vtable)._87_unknown.methodPtr) (pSVar2,"pulledRotation",0x24, (pSVar2.klass.vtable)._87_unknown. method);
																						ppSVar5 = &Wardraft_Dev_HandPoseFitSelfTest_TypeInfo. static_fields.PulledRotationField;
																						*ppSVar5 = pSVar3;
																						func_0x026009b8(ppSVar5,pSVar3);
																						pSVar2 = System_Type.GetTypeFromHandle((System_RuntimeTypeHandle_o) Wardraft_Weapons_GunTriggerVisual_var);
																						if (pSVar2 != null) {
																							pSVar3 =  (*(pSVar2.klass.vtable)._87_unknown.methodPtr)(pSVar2,"trigger",0x24, (pSVar2.klass.vtable)._87_unknown.method);
																							ppSVar5 = &Wardraft_Dev_HandPoseFitSelfTest_TypeInfo. static_fields.TriggerField;
																							*ppSVar5 = pSVar3;
																							func_0x026009b8(ppSVar5,pSVar3);
																							this = func_0x02600c80(System_Collections_Generic_Dictionary<string,_ValueTuple<float,_string>>_TypeInfo);
																							System_Collections_Generic_Dictionary<object,_ValueTuple<float,_object>>.ctor(this,

																										Method_System_Collections_Generic_Dictionary<string,_ValueTuple<float,_string>>__ctor__);
																							SStack_70.Item1 = 0.0;
																							SStack_70._4_4_ = 0;
																							SStack_70.Item2 = 0x0;
																							System_ValueTuple<float,_object>.ctor(&SStack_70,3.0, "G17 grip 30 mm wide: wrap chord 1.5 mm (renders: fingers round the front strap, index on the trigger)", 

																										Method_System_ValueTuple<float,_string>__ctor__);
																							if (this != null) {
																								value_14.Item2 = SStack_70.Item2;
																								value_14.Item1 = SStack_70.Item1;
																								value_14._4_4_ = SStack_70._4_4_;
																								System_Collections_Generic_Dictionary<object,_ValueTuple<float,_object>>.Add(this, "StoatA2/GripPoint",value_14, 

																										Method_System_Collections_Generic_Dictionary<string,_ValueTuple<float,_string>>_Add__);
																								SStack_80.Item1 = 0.0;
																								SStack_80._4_4_ = 0;
																								SStack_80.Item2 = 0x0;
																								System_ValueTuple<float,_object>.ctor(&SStack_80,3.0, "original Glock grip 30 mm wide: wrap chord 2.3 mm (re-fitted 2026-11-06, both hands, pad on the trigger)", 

																										Method_System_ValueTuple<float,_string>__ctor__);
																								value_13.Item2 = SStack_80.Item2;
																								value_13.Item1 = SStack_80.Item1;
																								value_13._4_4_ = SStack_80._4_4_;
																								System_Collections_Generic_Dictionary<object,_ValueTuple<float,_object>>.Add(this, "Glock/GripPoint",value_13, 

																										Method_System_Collections_Generic_Dictionary<string,_ValueTuple<float,_string>>_Add__);
																								SStack_90.Item1 = 0.0;
																								SStack_90._4_4_ = 0;
																								SStack_90.Item2 = 0x0;
																								System_ValueTuple<float,_object>.ctor(&SStack_90,3.0, "TEC-9 grip 30 mm wide: wrap chord 2.3 mm (re-fitted 2026-11-06, both hands, pad on the trigger)", 

																										Method_System_ValueTuple<float,_string>__ctor__);
																								value_12.Item2 = SStack_90.Item2;
																								value_12.Item1 = SStack_90.Item1;
																								value_12._4_4_ = SStack_90._4_4_;
																								System_Collections_Generic_Dictionary<object,_ValueTuple<float,_object>>.Add(this, "TEC9/GripPoint",value_12, 

																										Method_System_Collections_Generic_Dictionary<string,_ValueTuple<float,_string>>_Add__);
																								SStack_a0.Item1 = 0.0;
																								SStack_a0._4_4_ = 0;
																								SStack_a0.Item2 = 0x0;
																								System_ValueTuple<float,_object>.ctor(&SStack_a0,3.0, "thin 24 mm shroud tube: the closed fingers pass round it, chord ~0.7 mm", 

																										Method_System_ValueTuple<float,_string>__ctor__);
																								value_11.Item2 = SStack_a0.Item2;
																								value_11.Item1 = SStack_a0.Item1;
																								value_11._4_4_ = SStack_a0._4_4_;
																								System_Collections_Generic_Dictionary<object,_ValueTuple<float,_object>>.Add(this, "TEC9/ShroudGrip",value_11, 

																										Method_System_Collections_Generic_Dictionary<string,_ValueTuple<float,_string>>_Add__);
																								SStack_b0.Item1 = 0.0;
																								SStack_b0._4_4_ = 0;
																								SStack_b0.Item2 = 0x0;
																								System_ValueTuple<float,_object>.ctor(&SStack_b0,3.0, "P90 grip bar inside the thumbhole: wrap chord 3.5 mm", 

																										Method_System_ValueTuple<float,_string>__ctor__);
																								value_10.Item2 = SStack_b0.Item2;
																								value_10.Item1 = SStack_b0.Item1;
																								value_10._4_4_ = SStack_b0._4_4_;
																								System_Collections_Generic_Dictionary<object,_ValueTuple<float,_object>>.Add(this, "Hornet50/GripPoint",value_10, 

																										Method_System_Collections_Generic_Dictionary<string,_ValueTuple<float,_string>>_Add__);
																								SStack_c0.Item1 = 0.0;
																								SStack_c0._4_4_ = 0;
																								SStack_c0.Item2 = 0x0;
																								System_ValueTuple<float,_object>.ctor(&SStack_c0,3.0, "MP7 grip 32 mm wide with the mag inside: wrap chord 2 mm (renders: index on the trigger, fingers round the front)", 

																										Method_System_ValueTuple<float,_string>__ctor__);
																								value_09.Item2 = SStack_c0.Item2;
																								value_09.Item1 = SStack_c0.Item1;
																								value_09._4_4_ = SStack_c0._4_4_;
																								System_Collections_Generic_Dictionary<object,_ValueTuple<float,_object>>.Add(this, "WrenPDW/GripPoint",value_09, 

																										Method_System_Collections_Generic_Dictionary<string,_ValueTuple<float,_string>>_Add__);
																								SStack_d0.Item1 = 0.0;
																								SStack_d0._4_4_ = 0;
																								SStack_d0.Item2 = 0x0;
																								System_ValueTuple<float,_object>.ctor(&SStack_d0,4.5, "1889 revolver: narrow trigger guard, the index tip rests against its inside front at rest (pulled: 2 mm)", 

																										Method_System_ValueTuple<float,_string>__ctor__);
																								value_08.Item2 = SStack_d0.Item2;
																								value_08.Item1 = SStack_d0.Item1;
																								value_08._4_4_ = SStack_d0._4_4_;
																								System_Collections_Generic_Dictionary<object,_ValueTuple<float,_object>>.Add(this, "Badger/GripPoint",value_08, 

																										Method_System_Collections_Generic_Dictionary<string,_ValueTuple<float,_string>>_Add__);
																								SStack_e0.Item1 = 0.0;
																								SStack_e0._4_4_ = 0;
																								SStack_e0.Item2 = 0x0;
																								System_ValueTuple<float,_object>.ctor(&SStack_e0,3.0, "22 mm extended mag held at the base plate: wrap chord ~0.5 mm", 

																										Method_System_ValueTuple<float,_string>__ctor__);
																								value_07.Item2 = SStack_e0.Item2;
																								value_07.Item1 = SStack_e0.Item1;
																								value_07._4_4_ = SStack_e0._4_4_;
																								System_Collections_Generic_Dictionary<object,_ValueTuple<float,_object>>.Add(this, "StoatA2Mag/GripPoint",value_07, 

																										Method_System_Collections_Generic_Dictionary<string,_ValueTuple<float,_string>>_Add__);
																								SStack_f0.Item1 = 0.0;
																								SStack_f0._4_4_ = 0;
																								SStack_f0.Item2 = 0x0;
																								System_ValueTuple<float,_object>.ctor(&SStack_f0,3.0, "22 mm extended mag held at the base plate: wrap chord ~0.5 mm", 

																										Method_System_ValueTuple<float,_string>__ctor__);
																								value_06.Item2 = SStack_f0.Item2;
																								value_06.Item1 = SStack_f0.Item1;
																								value_06._4_4_ = SStack_f0._4_4_;
																								System_Collections_Generic_Dictionary<object,_ValueTuple<float,_object>>.Add(this, "StoatA2Mag/HandSnapRight",value_06, 

																										Method_System_Collections_Generic_Dictionary<string,_ValueTuple<float,_string>>_Add__);
																								SStack_100.Item1 = 0.0;
																								SStack_100._4_4_ = 0;
																								SStack_100.Item2 = 0x0;
																								System_ValueTuple<float,_object>.ctor(&SStack_100,3.0, "22 mm extended mag held at the base plate: wrap chord ~0.5 mm", 

																										Method_System_ValueTuple<float,_string>__ctor__);
																								value_05.Item2 = SStack_100.Item2;
																								value_05.Item1 = SStack_100.Item1;
																								value_05._4_4_ = SStack_100._4_4_;
																								System_Collections_Generic_Dictionary<object,_ValueTuple<float,_object>>.Add(this, "StoatA2Mag/HandSnapLeft",value_05, 

																										Method_System_Collections_Generic_Dictionary<string,_ValueTuple<float,_string>>_Add__);
																								SStack_110.Item1 = 0.0;
																								SStack_110._4_4_ = 0;
																								SStack_110.Item2 = 0x0;
																								System_ValueTuple<float,_object>.ctor(&SStack_110,3.0, "18.6 mm PMAG held at the base plate: wrap chord ~1.7 mm", 

																										Method_System_ValueTuple<float,_string>__ctor__);
																								value_04.Item2 = SStack_110.Item2;
																								value_04.Item1 = SStack_110.Item1;
																								value_04._4_4_ = SStack_110._4_4_;
																								System_Collections_Generic_Dictionary<object,_ValueTuple<float,_object>>.Add(this, "MartenC5Mag/GripPoint",value_04, 

																										Method_System_Collections_Generic_Dictionary<string,_ValueTuple<float,_string>>_Add__);
																								SStack_120.Item1 = 0.0;
																								SStack_120._4_4_ = 0;
																								SStack_120.Item2 = 0x0;
																								System_ValueTuple<float,_object>.ctor(&SStack_120,3.0, "18.6 mm PMAG held at the base plate: wrap chord ~1.7 mm", 

																										Method_System_ValueTuple<float,_string>__ctor__);
																								value_03.Item2 = SStack_120.Item2;
																								value_03.Item1 = SStack_120.Item1;
																								value_03._4_4_ = SStack_120._4_4_;
																								System_Collections_Generic_Dictionary<object,_ValueTuple<float,_object>>.Add(this, "MartenC5Mag/HandSnapRight",value_03, 

																										Method_System_Collections_Generic_Dictionary<string,_ValueTuple<float,_string>>_Add__);
																								SStack_130.Item1 = 0.0;
																								SStack_130._4_4_ = 0;
																								SStack_130.Item2 = 0x0;
																								System_ValueTuple<float,_object>.ctor(&SStack_130,3.0, "18.6 mm PMAG held at the base plate: wrap chord ~1.7 mm", 

																										Method_System_ValueTuple<float,_string>__ctor__);
																								value_02.Item2 = SStack_130.Item2;
																								value_02.Item1 = SStack_130.Item1;
																								value_02._4_4_ = SStack_130._4_4_;
																								System_Collections_Generic_Dictionary<object,_ValueTuple<float,_object>>.Add(this, "MartenC5Mag/HandSnapLeft",value_02, 

																										Method_System_Collections_Generic_Dictionary<string,_ValueTuple<float,_string>>_Add__);
																								SStack_140.Item1 = 0.0;
																								SStack_140._4_4_ = 0;
																								SStack_140.Item2 = 0x0;
																								System_ValueTuple<float,_object>.ctor(&SStack_140,3.0, "52 mm wide M82 handguard: the palm-fingertip chord cuts the corner", 

																										Method_System_ValueTuple<float,_string>__ctor__);
																								value_01.Item2 = SStack_140.Item2;
																								value_01.Item1 = SStack_140.Item1;
																								value_01._4_4_ = SStack_140._4_4_;
																								System_Collections_Generic_Dictionary<object,_ValueTuple<float,_object>>.Add(this, "Osprey50/HandguardGrip",value_01, 

																										Method_System_Collections_Generic_Dictionary<string,_ValueTuple<float,_string>>_Add__);
																								SStack_150.Item1 = 0.0;
																								SStack_150._4_4_ = 0;
																								SStack_150.Item2 = 0x0;
																								System_ValueTuple<float,_object>.ctor(&SStack_150,3.0, "37 mm AK lower handguard: the palm-fingertip chord cuts the corner (wrap measured, hold checked in pose_checks)", 

																										Method_System_ValueTuple<float,_string>__ctor__);
																								value_00.Item2 = SStack_150.Item2;
																								value_00.Item1 = SStack_150.Item1;
																								value_00._4_4_ = SStack_150._4_4_;
																								System_Collections_Generic_Dictionary<object,_ValueTuple<float,_object>>.Add(this, "Taiga39/HandguardGrip",value_00, 

																										Method_System_Collections_Generic_Dictionary<string,_ValueTuple<float,_string>>_Add__);
																								SStack_160.Item1 = 0.0;
																								SStack_160._4_4_ = 0;
																								SStack_160.Item2 = 0x0;
																								System_ValueTuple<float,_object>.ctor(&SStack_160,6.5, "37 mm box handguard: finger base in the far-bottom corner, hidden in the wrap; the palm-fingertip chord cuts the corner", 

																										Method_System_ValueTuple<float,_string>__ctor__);
																								value.Item2 = SStack_160.Item2;
																								value.Item1 = SStack_160.Item1;
																								value._4_4_ = SStack_160._4_4_;
																								System_Collections_Generic_Dictionary<object,_ValueTuple<float,_object>>.Add(this, "MartenC5/HandguardGrip",value, 

																										Method_System_Collections_Generic_Dictionary<string,_ValueTuple<float,_string>>_Add__);
																								ppSVar4 = &Wardraft_Dev_HandPoseFitSelfTest_TypeInfo. static_fields.ClipAllowance;
																								*ppSVar4 = this;
																								func_0x026009b8(ppSVar4,this);
																								pSVar2 = System_Type.GetTypeFromHandle((System_RuntimeTypeHandle_o) Wardraft_Weapons_MagazineWell_var);
																								if (pSVar2 != null) {
																									pSVar3 =  (*(pSVar2.klass.vtable)._87_unknown. methodPtr)(pSVar2,"rockPivot", 0x24,(pSVar2.klass.vtable). _87_unknown.method);
																									ppSVar5 = &Wardraft_Dev_HandPoseFitSelfTest_TypeInfo .static_fields.RockPivotField;
																									*ppSVar5 = pSVar3;
																									func_0x026009b8(ppSVar5,pSVar3);
																									pSVar2 = System_Type.GetTypeFromHandle((System_RuntimeTypeHandle_o)

																										Wardraft_Weapons_MagazineWell_var);
																									if (pSVar2 != null) {
																										pSVar3 =  (*(pSVar2.klass.vtable)._87_unknown. methodPtr)(pSVar2,"rockAngle",0x24,(pSVar2.klass.vtable)._87_unknown.method);
																										ppSVar5 = & Wardraft_Dev_HandPoseFitSelfTest_TypeInfo. static_fields.RockAngleField;
																										*ppSVar5 = pSVar3;
																										func_0x026009b8(ppSVar5,pSVar3);
																										pSVar2 = System_Type.GetTypeFromHandle((System_RuntimeTypeHandle_o)

																										Wardraft_Weapons_TubeMagazine_var);
																										if (pSVar2 != null) {
																											pSVar3 =  (*(pSVar2.klass.vtable)._87_unknown. methodPtr)(pSVar2, "loadingPort",0x24, (pSVar2.klass.vtable)._87_unknown.method);
																										ppSVar5 = & Wardraft_Dev_HandPoseFitSelfTest_TypeInfo. static_fields.LoadingPortField;
																										*ppSVar5 = pSVar3;
																										func_0x026009b8(ppSVar5,pSVar3);
																										return;
																										}
																									}
																								}
																							}
																						}
																					}
																					goto LAB_029a3a44;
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
			ThrowIndexOutOfRangeException();
		}
		LAB_029a3a44:
		ThrowNullReferenceException();
	}

	[CompilerGenerated]
	internal static void <CheckItem>g__Check|16_0(bool ok, string what, ref HandPoseFitSelfTest.<>c__DisplayClass16_0 )
	{
		System_String_o **ppSVar1;
		System_String_o **ppSVar2;
		char cVar3;
		char cVar4;
		System_String_o *value;
		System_Text_StringBuilder_o *this;

		cVar3 = param_3[1];
		cVar4 = *param_3;
		ppSVar1 = &"FAIL";
		if (cVar3 != '\0') {
			ppSVar1 = &"info";
		}
		ppSVar2 = &"info";
		if (cVar4 != '\0') {
			ppSVar2 = ppSVar1;
		}
		ppSVar1 = &"PASS";
		if ((param_1 & 1) == 0) {
			ppSVar1 = ppSVar2;
		}
		ppSVar2 = &"";
		if (cVar3 != '\0' && (param_1 & 1) == 0) {
			ppSVar2 = &"  (approved hold: info only)";
		}
		this = *(System_Text_StringBuilder_o **)(param_3 + 8);
		value = System_String.Format("  {0,-4}  {1}{2}",*ppSVar1,param_2,*ppSVar2);
		if (this != null) {
			System_Text_StringBuilder.AppendLine(this,value);
			if (((cVar3 == '\0') && (cVar4 != '\0')) && ((param_1 & 1) == 0)) {
				*(int *)(param_3 + 0x10) = *(int *)(param_3 + 0x10) + 1;
			}
			return;
		}
		ThrowNullReferenceException();
	}
}

