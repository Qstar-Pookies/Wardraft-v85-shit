// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
[CompilerGenerated]
private struct HandHoldRuntimeSelfTest.<>c__DisplayClass12_0 // TypeDefIndex: 1026
{
	// Fields
	public StringBuilder report; // 0x0
	public int fails; // 0x8
	public LocalHandInput input; // 0x10
	public HandPoseFit.Hands hands; // 0x18
}

// Namespace: Wardraft.Dev
public class HandHoldRuntimeSelfTest : MonoBehaviour // TypeDefIndex: 1027
{
	// Fields
	[CompilerGenerated]
	private static string <LastReport>k__BackingField; // 0x0
	[CompilerGenerated]
	private static int <Failures>k__BackingField; // 0x8
	private static readonly PropertyInfo HeldProp; // 0x10
	private static readonly FieldInfo RigField; // 0x18
	private static readonly MethodInfo LateUpdateMethod; // 0x20

	// Properties
	public static string LastReport { get; set; }
	public static int Failures { get; set; }

	// Methods

	[CompilerGenerated]
	public static string get_LastReport()
	{
		if ((Wardraft_Dev_HandHoldRuntimeSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_HandHoldRuntimeSelfTest._LastReport_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_LastReport(string value)
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_Dev_HandHoldRuntimeSelfTest_StaticFields *pWVar4;
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_HandHoldRuntimeSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_HandHoldRuntimeSelfTest_TypeInfo,method);
		}
		Wardraft_Dev_HandHoldRuntimeSelfTest._LastReport_k__BackingField = value;
		pWVar4 = Wardraft_Dev_HandHoldRuntimeSelfTest_TypeInfo.static_fields;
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
	public static int get_Failures()
	{
		if ((Wardraft_Dev_HandHoldRuntimeSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_HandHoldRuntimeSelfTest._Failures_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_Failures(int value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_HandHoldRuntimeSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_HandHoldRuntimeSelfTest_TypeInfo,method);
		}
		Wardraft_Dev_HandHoldRuntimeSelfTest._Failures_k__BackingField = value;
		return;
	}

	[ContextMenu("Run Test")]
	public void Run()
	{
		Wardraft_Dev_HandHoldRuntimeSelfTest_c *method_00;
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

		method_00 = Wardraft_Dev_HandHoldRuntimeSelfTest_TypeInfo;
		if ((Wardraft_Dev_HandHoldRuntimeSelfTest_TypeInfo._2).cctor_finished == 0) {
			method_00 =  func_0x02600b6c(Wardraft_Dev_HandHoldRuntimeSelfTest_TypeInfo,method);
		}
		pSVar1 = Wardraft_Dev_HandHoldRuntimeSelfTest.RunAll(method_00);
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
		System_String_o **ppSVar1;
		Wardraft_Interaction_HandGrabber_o *pWVar2;
		char cVar3;
		char cVar4;
		ushort uVar5;
		ushort uVar6;
		ushort uVar7;
		Wardraft_Interaction_HandGrabber_o **ppWVar8;
		Wardraft_Interaction_HandGrabber_o *this;
		Il2CppType *handle;
		Wardraft_Interaction_IHandInteractable_c *pWVar9;
		Wardraft_Dev_HandPoseFit_Hands_o *pWVar10;
		bool bVar11;
		int iVar12;
		System_Text_StringBuilder_o *pSVar13;
		UnityEngine_GameObject_o *pUVar14;
		UnityEngine_Object_o *__this_00;
		UnityEngine_Transform_o *pUVar15;
		UnityEngine_Object_o *__this_01;
		UnityEngine_Transform_o *pUVar16;
		UnityEngine_GameObject_o *__this_02;
		System_Type_o *pSVar17;
		System_Reflection_FieldInfo_o *pSVar18;
		Il2CppObject *pIVar19;
		UnityEngine_Transform_o *pUVar20;
		Wardraft_Network_Items_ItemPrefabLibrary_o *__this_03;
		long lVar21;
		UnityEngine_GameObject_o *pUVar22;
		UnityEngine_Object_o *pUVar23;
		Wardraft_Interaction_HandGrabPoint_o *pWVar24;
		long lVar25;
		System_String_array *values;
		System_String_o *pSVar26;
		System_Reflection_PropertyInfo_o *pSVar27;
		Il2CppObject *pIVar28;
		VirtualInvokeData *pVVar29;
		Wardraft_Player_ArmIK_o *pWVar30;
		Wardraft_Dev_HandPoseFit_o *pWVar31;
		UnityEngine_Transform_o *pUVar32;
		UnityEngine_Transform_o *right;
		Wardraft_Dev_HandPoseFit_o *extraout_x0;
		System_String_o *pSVar33;
		Wardraft_Dev_HandPoseFit_o *extraout_x0_00;
		System_Object_array *pSVar34;
		UnityEngine_Component_o *__this_04;
		Wardraft_Dev_HandPoseFit_o *__this_05;
		undefined8 uVar35;
		long lVar36;
		Wardraft_Interaction_Grabbable_o *__this_06;
		long lVar37;
		System_String_o *pSVar38;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *pMVar39;
		MethodInfo *in_x5;
		uint uVar40;
		Il2CppClass *pIVar41;
		ulong uVar42;
		Wardraft_Player_PlayerModelRig_o *pWVar43;
		UnityEngine_Vector3_StaticFields *pUVar44;
		Wardraft_Dev_HandPoseFit_c *pWVar45;
		UnityEngine_Quaternion_StaticFields *pUVar46;
		ulong uVar47;
		ulong uVar48;
		long lVar49;
		long lVar50;
		ulong uVar51;
		float *pfVar52;
		int *piVar53;
		ulong uVar54;
		float fVar55;
		float extraout_s0;
		float extraout_s0_00;
		undefined4 uVar56;
		float fVar57;
		float fVar58;
		float fVar59;
		float fVar61;
		float fVar62;
		float fVar63;
		float fVar64;
		float fVar66;
		float fVar67;
		float fVar68;
		float fVar69;
		float fVar70;
		float fVar71;
		float fVar72;
		float fVar73;
		UnityEngine_Quaternion_o UVar74;
		UnityEngine_Quaternion_o UVar75;
		UnityEngine_Quaternion_o value;
		UnityEngine_Quaternion_o rotation;
		UnityEngine_Quaternion_o value_00;
		UnityEngine_Quaternion_o value_01;
		UnityEngine_Quaternion_o rotation_00;
		UnityEngine_Quaternion_o value_02;
		UnityEngine_Quaternion_o rotation_01;
		UnityEngine_Quaternion_o rotation_02;
		UnityEngine_Vector3_o UVar76;
		UnityEngine_Vector3_o UVar77;
		UnityEngine_Vector3_o UVar78;
		UnityEngine_Vector3_o euler;
		UnityEngine_Vector3_o euler_00;
		UnityEngine_Vector3_o value_03;
		UnityEngine_Vector3_o UVar79;
		UnityEngine_Vector3_o euler_01;
		UnityEngine_Vector3_o position;
		UnityEngine_Vector3_o value_04;
		UnityEngine_Vector3_o value_05;
		UnityEngine_Vector3_o euler_02;
		UnityEngine_Vector3_o position_00;
		UnityEngine_Vector3_o position_01;
		UnityEngine_Vector3_o value_06;
		UnityEngine_Vector3_o value_07;
		UnityEngine_Vector3_o item1;
		UnityEngine_Vector3_o euler_03;
		UnityEngine_Vector3_o position_02;
		UnityEngine_Vector3_o item2;
		float fStack_2dc;
		float fStack_2d8;
		float fStack_2d4;
		Wardraft_Interaction_HandGrabber_o *pWStack_2b8;
		Wardraft_Interaction_HandGrabber_o *pWStack_2b0;
		long lStack_2a8;
		System_String_o *pSStack_2a0;
		float fStack_294;
		undefined8 uStack_290;
		Il2CppObject *pIStack_288;
		float fStack_280;
		float fStack_27c;
		float fStack_278;
		float fStack_274;
		float fStack_270;
		float fStack_26c;
		float fStack_268;
		float fStack_264;
		Wardraft_Dev_HandPoseFit_o *pWStack_260;
		float fStack_254;
		float fStack_250;
		float fStack_24c;
		float fStack_248;
		float fStack_244;
		Il2CppObject *pIStack_240;
		Il2CppObject *pIStack_238;
		float fStack_230;
		float fStack_22c;
		Il2CppObject *pIStack_220;
		Il2CppObject *pIStack_218;
		float fStack_210;
		float fStack_20c;
		Il2CppObject *pIStack_200;
		Il2CppObject *pIStack_1f8;
		float fStack_1f0;
		float fStack_1ec;
		Il2CppObject *pIStack_1e0;
		Il2CppObject *pIStack_1d8;
		float fStack_1d0;
		float fStack_1cc;
		undefined1 auStack_1c0 [8];
		Il2CppObject *pIStack_1b8;
		undefined8 uStack_1b0;
		Il2CppObject *pIStack_1a0;
		Il2CppObject *pIStack_198;
		float fStack_190;
		float fStack_18c;
		undefined1 auStack_180 [8];
		Il2CppObject *pIStack_178;
		undefined8 uStack_170;
		Il2CppObject *pIStack_160;
		Il2CppObject *pIStack_158;
		float fStack_150;
		float fStack_14c;
		undefined1 auStack_140 [8];
		Il2CppObject *pIStack_138;
		undefined8 uStack_130;
		System_ValueTuple_object__object__o SStack_120;
		System_ValueTuple_object__object__o SStack_110;
		System_ValueTuple_object__object__o SStack_100;
		System_ValueTuple_object__object__o SStack_f0;
		System_ValueTuple_object__object__o SStack_e0;
		Il2CppObject *pIStack_d0;
		Il2CppObject *pIStack_c8;
		System_Text_StringBuilder_o *pSStack_c0;
		ulong uStack_b8;
		Wardraft_Player_LocalHandInput_o *pWStack_b0;
		Wardraft_Dev_HandPoseFit_Hands_o *pWStack_a8;
		float fVar60;
		float fVar65;

		pWStack_b0 = 0x0;
		uStack_b8 = 0;
		pWStack_a8 = 0x0;
		pIStack_c8 = 0x0;
		pIStack_d0 = 0x0;
		pSVar13 = func_0x02600c80(System_Text_StringBuilder_TypeInfo);
		System_Text_StringBuilder.ctor(pSVar13,"[HandHoldRuntimeSelfTest]\n");
		pSStack_c0 = pSVar13;
		func_0x026009b8(&pSStack_c0,pSVar13);
		uStack_b8 = uStack_b8 & 0xffffffff00000000;
		pUVar14 =  UnityEngine_Resources.Load<object>("PhotonVR/Player", Method_UnityEngine_Resources_Load<GameObject>__);
		pMVar39 = extraout_x1;
		if ((Wardraft_Dev_HandPoseFit_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_HandPoseFit_TypeInfo);
			pMVar39 = extraout_x1_00;
		}
		pWStack_a8 = Wardraft_Dev_HandPoseFit.CreateHands(pUVar14,pMVar39);
		func_0x026009b8(&pWStack_a8);
		__this_00 = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
		UnityEngine_GameObject.ctor(__this_00,"__HandHoldTest");
		if (__this_00 != null) {
			UnityEngine_Object.set_hideFlags(__this_00,0x34);
			UnityEngine_GameObject.SetActive(__this_00,false);
			pUVar15 = UnityEngine_GameObject.get_transform(__this_00);
			if (pUVar15 != null) {
				UnityEngine_Transform.set_position(pUVar15,(UnityEngine_Vector3_o)ZEXT812(0x437a000000000000));
				__this_01 = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
				UnityEngine_GameObject.ctor(__this_01,"__HandHoldCtrls");
				if (__this_01 != null) {
					UnityEngine_Object.set_hideFlags(__this_01,0x34);
					UnityEngine_GameObject.SetActive(__this_01,false);
					pUVar14 = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
					UnityEngine_GameObject.ctor(pUVar14,"Left");
					if (pUVar14 != null) {
						pUVar15 = UnityEngine_GameObject.get_transform(pUVar14);
						pUVar16 = UnityEngine_GameObject.get_transform(__this_01);
						if (pUVar15 != null) {
							UnityEngine_Transform.SetParent(pUVar15,pUVar16);
							__this_02 = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
							UnityEngine_GameObject.ctor(__this_02,"Right");
							if (__this_02 != null) {
								pUVar15 = UnityEngine_GameObject.get_transform(__this_02);
								pUVar16 = UnityEngine_GameObject.get_transform(__this_01);
								if (pUVar15 != null) {
									UnityEngine_Transform.SetParent(pUVar15,pUVar16);
									pWStack_2b0 =  UnityEngine_GameObject.AddComponent<object>(pUVar14, Method_UnityEngine_GameObject_AddComponent<HandGrabber>__);
									pWStack_2b8 =  UnityEngine_GameObject.AddComponent<object>(__this_02,  Method_UnityEngine_GameObject_AddComponent<HandGrabber>__);
									handle = Wardraft_Interaction_HandGrabber_var;
									if ((System_Type_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c(System_Type_TypeInfo);
									}
									pSVar17 = System_Type.GetTypeFromHandle((System_RuntimeTypeHandle_o)handle);
									if (pSVar17 != null) {
										pSVar18 =  (*(pSVar17.klass.vtable)._87_unknown.methodPtr) (pSVar17,"handNode",0x24, (pSVar17.klass.vtable)._87_unknown.method);
										auStack_140._0_4_ = 4;
										pIVar19 =  func_0x02600b74(UnityEngine_XR_XRNode_TypeInfo,auStack_140);
										if (((pSVar18 != null) && (System_Reflection_FieldInfo.SetValue(pSVar18,pWStack_2b0,pIVar19), pWStack_a8 != null)) && (pWStack_a8.root != null)) {
											pWStack_b0 =  UnityEngine_GameObject.AddComponent<object>(pWStack_a8.root,  Method_UnityEngine_GameObject_AddComponent<LocalHandInput>__);
											func_0x026009b8(&pWStack_b0);
											if ((Wardraft_Dev_HandHoldRuntimeSelfTest_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c();
											}
											if (((pWStack_a8 != null) && (pSVar18 = Wardraft_Dev_HandHoldRuntimeSelfTest. RigField, pSVar18 != null)) && ((System_Reflection_FieldInfo.SetValue(pSVar18,pWStack_b0, pWStack_a8.rig), pWStack_b0 != 0x0 && (Wardraft_Player_LocalHandInput.Init(pWStack_b0,pWStack_2b0,pWStack_2b8), pWStack_a8 != null)))) {
												pWVar43 = pWStack_a8.rig;
												pUVar15 = pWStack_a8.head;
												pUVar16 = UnityEngine_GameObject.get_transform(pUVar14);
												pUVar20 = UnityEngine_GameObject.get_transform(__this_02);
												if (pWVar43 != null) {
													Wardraft_Player_PlayerModelRig.SetLocalSources(pWVar43,pUVar15,pUVar16,pUVar20);
													__this_03 = Wardraft_Network_Items_ItemPrefabLibrary.Get();
													lVar21 = func_0x02600adc(System_ValueTuple<string,_string>___TypeInfo,8);
													pIStack_138 = 0x0;
													auStack_140 = (undefined1  [8])0x0;
													System_ValueTuple<object,_object>.ctor(auStack_140, "Harrow12", "Pump/PumpGrabPoint",  Method_System_ValueTuple<string,_string>__ctor__);
													*(Il2CppObject **)(lVar21 + 0x28) = pIStack_138;
													*(undefined8 *)(lVar21 + 0x20) = auStack_140;
													func_0x026009b8((undefined8 *)(lVar21 + 0x20),0);
													pIStack_178 = 0x0;
													auStack_180 = (undefined1  [8])0x0;
													System_ValueTuple<object,_object>.ctor(auStack_180, "MartenC5", "Foregrip/HandguardGrip",  Method_System_ValueTuple<string,_string>__ctor__);
													*(Il2CppObject **)(lVar21 + 0x38) = pIStack_178;
													*(undefined8 *)(lVar21 + 0x30) = auStack_180;
													func_0x026009b8((undefined8 *)(lVar21 + 0x30),0);
													auStack_1c0 = (undefined1  [8])0x0;
													pIStack_1b8 = 0x0;
													System_ValueTuple<object,_object>.ctor(auStack_1c0, "Taiga39", "Foregrip/HandguardGrip",  Method_System_ValueTuple<string,_string>__ctor__);
													*(Il2CppObject **)(lVar21 + 0x48) = pIStack_1b8;
													*(undefined8 *)(lVar21 + 0x40) = auStack_1c0;
													func_0x026009b8((undefined8 *)(lVar21 + 0x40),0);
													SStack_e0.Item2 = 0x0;
													SStack_e0.Item1 = 0x0;
													System_ValueTuple<object,_object>.ctor(&SStack_e0,"MartenC5", "ChargingHandle/HandleGrabPoint",  Method_System_ValueTuple<string,_string>__ctor__);
													*(Il2CppObject **)(lVar21 + 0x58) = SStack_e0.Item2;
													*(undefined8 *)(lVar21 + 0x50) = SStack_e0.Item1;
													func_0x026009b8((undefined8 *)(lVar21 + 0x50),0);
													SStack_f0.Item2 = 0x0;
													SStack_f0.Item1 = 0x0;
													System_ValueTuple<object,_object>.ctor(&SStack_f0,"Taiga39", "Carrier/HandleGrabPoint",  Method_System_ValueTuple<string,_string>__ctor__);
													*(Il2CppObject **)(lVar21 + 0x68) = SStack_f0.Item2;
													*(undefined8 *)(lVar21 + 0x60) = SStack_f0.Item1;
													func_0x026009b8((undefined8 *)(lVar21 + 0x60),0);
													SStack_100.Item2 = 0x0;
													SStack_100.Item1 = 0x0;
													System_ValueTuple<object,_object>.ctor(&SStack_100,"WrenPDW", "Foregrip/VerticalGrip",  Method_System_ValueTuple<string,_string>__ctor__);
													*(Il2CppObject **)(lVar21 + 0x78) = SStack_100.Item2;
													*(undefined8 *)(lVar21 + 0x70) = SStack_100.Item1;
													func_0x026009b8((undefined8 *)(lVar21 + 0x70),0);
													SStack_110.Item2 = 0x0;
													SStack_110.Item1 = 0x0;
													System_ValueTuple<object,_object>.ctor(&SStack_110,"StoatA2", "SupportCup",  Method_System_ValueTuple<string,_string>__ctor__);
													*(Il2CppObject **)(lVar21 + 0x88) = SStack_110.Item2;
													*(undefined8 *)(lVar21 + 0x80) = SStack_110.Item1;
													func_0x026009b8((undefined8 *)(lVar21 + 0x80),0);
													SStack_120.Item2 = 0x0;
													SStack_120.Item1 = 0x0;
													System_ValueTuple<object,_object>.ctor(&SStack_120,"Glock", "SupportCup",  Method_System_ValueTuple<string,_string>__ctor__);
													*(Il2CppObject **)(lVar21 + 0x98) = SStack_120.Item2;
													*(undefined8 *)(lVar21 + 0x90) = SStack_120.Item1;
													func_0x026009b8((undefined8 *)(lVar21 + 0x90),0);
													if (0 < *(int *)(lVar21 + 0x18)) {
														uVar54 = 0;
														do {
															lVar25 = lVar21 + uVar54 * 0x10;
															pSStack_2a0 = *(System_String_o **)(lVar25 + 0x20);
															pSVar26 = *(System_String_o **)(lVar25 + 0x28);
															iVar12 = Wardraft_Network_Items_ItemPrefabLibrary.IndexOf(__this_03,pSStack_2a0);
															pUVar22 = Wardraft_Network_Items_ItemPrefabLibrary.Prefab(__this_03,iVar12);
															pUVar15 = UnityEngine_GameObject.get_transform(__this_00);
															if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
																func_0x02600b6c();
															}
															pUVar23 =  UnityEngine_Object.Instantiate<object>(pUVar22,pUVar15,  Method_UnityEngine_Object_Instantiate<GameObject>__);
															pUVar15 = UnityEngine_GameObject.get_transform(pUVar23);
															UnityEngine_Transform.set_localPosition(pUVar15,UnityEngine_Vector3. zeroVector);
															pUVar15 = UnityEngine_GameObject.get_transform(pUVar23);
															UVar74 = UnityEngine_Quaternion.Internal_FromEulerRad((UnityEngine_Vector3_o)(ZEXT412(0x3f060a92) << 0x20));
															UnityEngine_Transform.set_localRotation(pUVar15,UVar74);
															uStack_290 = pUVar23;
															pUVar15 = UnityEngine_GameObject.get_transform(pUVar23);
															pUVar15 = UnityEngine_Transform.Find(pUVar15,pSVar26);
															pWVar24 =  UnityEngine_Component.GetComponent<object>(pUVar15,  Method_UnityEngine_Component_GetComponent<HandGrabPoint>__);
															lVar25 = func_0x02600adc(bool___TypeInfo,2);
															*(undefined1 *)(lVar25 + 0x20) = 1;
															if (0 < *(int *)(lVar25 + 0x18)) {
																fVar55 = 0.0;
																lStack_2a8 = lVar25;
																do {
																	cVar3 = *(char *)(lVar25 + (int)fVar55 + 0x20);
																	pWVar2 = pWStack_2b8;
																	this = pWStack_2b0;
																	if (cVar3 == '\0') {
																		pWVar2 = pWStack_2b0;
																		this = pWStack_2b8;
																	}
																	fStack_294 = fVar55;
																	values = func_0x02600adc(string___TypeInfo,6);
																	values[0] = pSStack_2a0;
																	func_0x026009b8();
																	values[1] = " ";
																	func_0x026009b8();
																	pSVar26 = UnityEngine_Object.get_name(pWVar24);
																	values[2] = pSVar26;
																	func_0x026009b8();
																	values[3] = " (";
																	func_0x026009b8();
																	ppSVar1 = &"left";
																	if (cVar3 == '\0') {
																		ppSVar1 = &"right";
																	}
																	values[4] = *ppSVar1;
																	func_0x026009b8();
																	values[5] = " hand)";
																	func_0x026009b8();
																	pSVar26 = System_String.Concat(values);
																	pUVar15 = UnityEngine_GameObject.get_transform(uStack_290);
																	pUVar16 = pWStack_a8.head;
																	UVar76 = UnityEngine_Transform.TransformPoint(pUVar15,0.0,0.12,-0.55);
																	UVar74 = UnityEngine_Transform.get_rotation(pUVar15);
																	UnityEngine_Transform.SetPositionAndRotation(pUVar16,UVar76,UVar74);
																	pUVar16 = UnityEngine_Component.get_transform(pWVar2);
																	UVar76 = UnityEngine_Transform.TransformPoint(pUVar15,0.0,-0.08,-0.13);
																	UVar74 = UnityEngine_Transform.get_rotation(pUVar15);
																	UnityEngine_Transform.SetPositionAndRotation(pUVar16,UVar76,UVar74);
																	if ((Wardraft_Dev_HandHoldRuntimeSelfTest_TypeInfo._2). cctor_finished == 0) {
																		func_0x02600b6c();
																	}
																	pSVar27 = Wardraft_Dev_HandHoldRuntimeSelfTest_TypeInfo. static_fields.HeldProp;
																	System_Reflection_PropertyInfo.SetValue(pSVar27,pWVar2,null);
																	pUVar16 = UnityEngine_Component.get_transform(pWVar24);
																	UVar76 = UnityEngine_Transform.get_position(pUVar16);
																	pUVar16 = UnityEngine_Component.get_transform(pWVar24);
																	UVar77 = UnityEngine_Transform.get_forward(pUVar16);
																	fStack_248 = UVar77.z;
																	fStack_244 = UVar77.y;
																	fStack_24c = pWVar24.slideLength;
																	UVar78 = UnityEngine_Transform.get_right(pUVar15);
																	fStack_254 = UVar78.y;
																	fStack_250 = UVar78.x;
																	pWStack_260 =  CONCAT44(pWStack_260._4_4_,UVar78.z);
																	UVar78 = UnityEngine_Transform.get_up(pUVar15);
																	fStack_26c = UVar78.z;
																	fStack_268 = UVar78.y;
																	fStack_264 = UVar78.x;
																	UVar74 = UnityEngine_Transform.get_rotation(pUVar15);
																	fVar57 = UVar74.w;
																	fVar71 = UVar74.z;
																	fVar58 = UVar74.y;
																	fVar55 = UVar74.x;
																	UVar78.y = *(undefined4 *) (&UNK_01157d68 /* constant table: float[] {-0.4363323, 0.4363323, -20, 0} or int[] {-1092655373, 1054828275, -1046478848, 0} */ + (ulong)(cVar3 != '\0') * 4);
																	UVar78.z = *(float *)(&UNK_01156e80 /* constant table: float[] {-1.22173, 1.22173, 0.999891, 0.01299858} or int[] {-1080270422, 1067213226, 1065351388, 1012201475} */ + (ulong)(cVar3 != '\0') * 4);
																	UVar78.x = -0.17453292;
																	fStack_27c = UVar77.x;
																	fStack_278 = UVar76.z;
																	fStack_274 = UVar76.y;
																	fStack_270 = UVar76.x;
																	UVar74 = UnityEngine_Quaternion.Internal_FromEulerRad(UVar78);
																	fVar62 = UVar74.w;
																	fVar73 = UVar74.z;
																	fVar63 = UVar74.y;
																	fVar69 = UVar74.x;
																	pUVar16 = UnityEngine_Component.get_transform(this);
																	fStack_24c = fStack_24c * 0.4;
																	fVar61 = *(float *)(&UNK_01156740 /* constant table: float[] {0.02, -0.02, 0, -20} or int[] {1017370378, -1130113270, 0, -1046478848} */ + (ulong)(cVar3 != '\0') * 4);
																	UVar74.x = (fVar58 * fVar73 + fVar57 * fVar69 + fVar55 * fVar62) - fVar71 * fVar63;
																	UVar74.y = (fVar71 * fVar69 + fVar57 * fVar63 + fVar58 * fVar62) - fVar55 * fVar73;
																	UVar74.z = (fVar55 * fVar63 + fVar57 * fVar73 + fVar71 * fVar62) - fVar58 * fVar69;
																	UVar76.x = (fStack_270 + fStack_27c * fStack_24c + fVar61 * fStack_250) - fStack_264 * 0.01;
																	UVar76.y = (fStack_274 + fStack_244 * fStack_24c + fVar61 * fStack_254) - fStack_268 * 0.01;
																	UVar76.z = (fStack_278 + fStack_248 * fStack_24c + fVar61 * pWStack_260._0_4_) - fStack_26c * 0.01;
																	UVar74.w = ((fVar57 * fVar62 - fVar55 * fVar69) - fVar58 * fVar63) - fVar71 * fVar73;
																	fStack_270 = UVar76.z;
																	fStack_26c = UVar76.y;
																	fStack_268 = UVar76.x;
																	fStack_250 = UVar74.w;
																	fStack_24c = UVar74.x;
																	fStack_248 = UVar74.y;
																	fStack_244 = UVar74.z;
																	UnityEngine_Transform.SetPositionAndRotation(pUVar16,UVar76,UVar74);
																	pIVar19 = UnityEngine_Component.GetComponentInParent<object>(pWVar24,true, 

																										Method_UnityEngine_Component_GetComponentInParent<GunForegrip>__);
																	if ((pIVar19 == null) && (pIVar19 = UnityEngine_Component.GetComponentInParent<object>(pWVar24,true, 

																										Method_UnityEngine_Component_GetComponentInParent<GunSlide>__), pIVar19 == null)) {
																		ThrowNullReferenceException();
																	}
																	pWVar9 = Wardraft_Interaction_IHandInteractable_TypeInfo;
																	pIVar28 =  func_0x02600b70(pIVar19, Wardraft_Interaction_IHandInteractable_TypeInfo);
																	if (pIVar28 == null) {
																		ThrowInvalidCastException(pIVar19,pWVar9);
																	}
																	pIVar41 = pIVar28.klass;
																	uVar5._0_1_ = (pIVar41._2).rank;
																	uVar5._1_1_ = (pIVar41._2).minimumAlignment;
																	uVar51 = (ulong)uVar5;
																	pIStack_288 = pIVar28;
																	if (uVar51 != 0) {
																		piVar53 = &((pIVar41._1).interfaceOffsets).offset;
																		do {
																			if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar53 + -2)). interfaceType ==  Wardraft_Interaction_IHandInteractable_TypeInfo) {
																				pVVar29 = pIVar41.vtable + (*piVar53 + 2);
																				goto LAB_0299015c;
																			}
																			uVar51 = uVar51 - 1;
																			piVar53 = piVar53 + 4;
																		} while (uVar51 != 0);
																	}
																	pVVar29 = (VirtualInvokeData *) func_0x025e35b8(pIVar28, Wardraft_Interaction_IHandInteractable_TypeInfo,2);
		LAB_0299015c:
																	(*pVVar29.methodPtr)(pIStack_288,this,pVVar29.method);
																	if ((Wardraft_Dev_HandHoldRuntimeSelfTest_TypeInfo._2). cctor_finished == 0) {
																		func_0x02600b6c();
																	}
																	pSVar27 = Wardraft_Dev_HandHoldRuntimeSelfTest_TypeInfo. static_fields.HeldProp;
																	pMVar39 = 0x0;
																	System_Reflection_PropertyInfo.SetValue(pSVar27,this,pIStack_288);
																	pWVar30 = Wardraft_Player_PlayerModelRig.Arm(pWStack_a8.rig,cVar3 != '\0');
																	pUVar16 = pWVar30.hand;
																	Wardraft_Dev_HandHoldRuntimeSelfTest.<RunAll>g__Step_12_1(&pSStack_c0);
																	UVar76 = UnityEngine_Transform.get_position(pUVar16);
																	UVar76 = UnityEngine_Transform.InverseTransformPoint(pUVar15,UVar76);
																	fStack_254 = UVar76.z;
																	fStack_264 = UVar76.x;
																	pWStack_260 =  CONCAT44(pWStack_260._4_4_,UVar76.y);
																	UVar74 = UnityEngine_Transform.get_rotation(pUVar15);
																	UVar74 = UnityEngine_Quaternion.Inverse(UVar74);
																	fVar71 = UVar74.w;
																	fVar55 = UVar74.x;
																	UVar75 = UnityEngine_Transform.get_rotation(pUVar16);
																	fVar73 = UVar75.w;
																	fVar63 = UVar75.z;
																	fVar58 = UVar75.y;
																	fVar69 = UVar75.x;
																	if (pWVar24.keepControllerRotation == false) {
																		lVar25 = func_0x02600adc(System_ValueTuple<Vector3,_Vector3>___TypeInfo,3);
																		pIStack_138 = 0x0;
																		auStack_140 = (undefined1  [8])0x0;
																		uStack_130._0_4_ = 0.0;
																		uStack_130._4_4_ = 0.0;
																		System_ValueTuple<Vector3,_Vector3>.ctor(auStack_140, (UnityEngine_Vector3_o)ZEXT412(0x3d75c28f), (UnityEngine_Vector3_o)ZEXT412(0),  Method_System_ValueTuple<Vector3,_Vector3>__ctor__);
																		pIStack_158 = pIStack_138;
																		pIStack_160 = auStack_140;
																		fStack_150 = (float)uStack_130;
																		fStack_14c = uStack_130._4_4_;
																		fStack_278 = UVar74.y;
																		fStack_274 = UVar74.z;
																		*(undefined8 *)(lVar25 + 0x30) = uStack_130;
																		*(Il2CppObject **)(lVar25 + 0x28) = pIStack_138;
																		*(undefined1 (*) [8])(lVar25 + 0x20) = auStack_140;
																		pIStack_178 = 0x0;
																		auStack_180 = (undefined1  [8])0x0;
																		uStack_170._0_4_ = 0.0;
																		uStack_170._4_4_ = 0.0;
																		System_ValueTuple<Vector3,_Vector3>.ctor(auStack_180, (UnityEngine_Vector3_o) (ZEXT812(0x3cf5c28fbd4ccccd) << 0x20), (UnityEngine_Vector3_o)ZEXT412(0x41f00000),  Method_System_ValueTuple<Vector3,_Vector3>__ctor__);
																		pIStack_198 = pIStack_178;
																		pIStack_1a0 = auStack_180;
																		fStack_190 = (float)uStack_170;
																		fStack_18c = uStack_170._4_4_;
																		*(undefined8 *)(lVar25 + 0x48) = uStack_170;
																		*(Il2CppObject **)(lVar25 + 0x40) = pIStack_178;
																		*(undefined1 (*) [8])(lVar25 + 0x38) = auStack_180;
																		auStack_1c0 = (undefined1  [8])0x0;
																		pIStack_1b8 = 0x0;
																		uStack_1b0._0_4_ = 0.0;
																		uStack_1b0._4_4_ = 0.0;
																		UVar77.z = -0.05;
																		UVar77.x = -0.04;
																		UVar77.y = 0.03;
																		UVar79.z = -35.0;
																		UVar79.x = 0.0;
																		UVar79.y = 40.0;
																		System_ValueTuple<Vector3,_Vector3>.ctor(auStack_1c0, UVar77,UVar79,  Method_System_ValueTuple<Vector3,_Vector3>__ctor__);
																		pIStack_1d8 = pIStack_1b8;
																		pIStack_1e0 = auStack_1c0;
																		fStack_1d0 = (float)uStack_1b0;
																		fStack_1cc = uStack_1b0._4_4_;
																		uVar40 = (uint)*(ulong *)(lVar25 + 0x18);
																		*(undefined8 *)(lVar25 + 0x60) = uStack_1b0;
																		*(Il2CppObject **)(lVar25 + 0x58) = pIStack_1b8;
																		*(undefined1 (*) [8])(lVar25 + 0x50) = auStack_1c0;
																		if ((int)uVar40 < 1) {
																			fVar63 = 0.0;
																			fVar57 = 0.0;
																		}
																		else {
																			fVar62 = fStack_278 * fVar63;
																			fStack_27c = fStack_278 * fVar69;
																			fVar61 = fStack_278 * fVar58;
																			fStack_278 = (fStack_274 * fVar69 + fVar71 * fVar58 + fStack_278 * fVar73) - fVar55 * fVar63;
																			fStack_27c = (fVar55 * fVar58 + fVar71 * fVar63 + fStack_274 * fVar73) - fStack_27c;
																			uVar51 = 0;
																			uVar42 = *(ulong *)(lVar25 + 0x18) & 0xffffffff;
																			pfVar52 = (float *)(lVar25 + 0x34);
																			fVar57 = 0.0;
																			fStack_280 = ((fVar71 * fVar73 - fVar55 * fVar69) - fVar61) - fStack_274 * fVar63;
																			fVar63 = 0.0;
																			fStack_274 = (fVar62 + fVar71 * fVar69 + fVar55 * fVar73) - fStack_274 * fVar58;
																			do {
																				fVar55 = pfVar52[-5];
																				fVar69 = pfVar52[-4];
																				fVar58 = pfVar52[-3];
																				fVar71 = pfVar52[-2];
																				fVar73 = pfVar52[-1];
																				fVar62 = *pfVar52;
																				pUVar20 = UnityEngine_Component.get_transform(this);
																				UVar76 = UnityEngine_Transform.TransformVector(pUVar15,fVar55,fVar69,fVar58);
																				euler_01.x = fVar71 * 0.017453292;
																				euler_01.y = fVar73 * 0.017453292;
																				euler_01.z = fVar62 * 0.017453292;
																				UVar74 = UnityEngine_Quaternion.Internal_FromEulerRad(euler_01);
																				fVar71 = UVar74.w;
																				fVar58 = UVar74.z;
																				fVar69 = UVar74.y;
																				fVar55 = UVar74.x;
																				UVar75.w = ((fStack_250 * fVar71 - fStack_24c * fVar55) - fStack_248 * fVar69) - fStack_244 * fVar58;
																				UVar75.z = (fStack_24c * fVar69 + fStack_250 * fVar58 + fStack_244 * fVar71) - fStack_248 * fVar55;
																				UVar75.y = (fStack_244 * fVar55 + fStack_250 * fVar69 + fStack_248 * fVar71) - fStack_24c * fVar58;
																				UVar75.x = (fStack_248 * fVar58 + fStack_250 * fVar55 + fStack_24c * fVar71) - fStack_244 * fVar69;
																				position.y = fStack_26c + UVar76.y;
																				position.x = fStack_268 + UVar76.x;
																				position.z = fStack_270 + UVar76.z;
																				UnityEngine_Transform.SetPositionAndRotation(pUVar20,position,UVar75);
																				if ((Wardraft_Dev_HandHoldRuntimeSelfTest_TypeInfo._2). cctor_finished == 0) {
																					func_0x02600b6c();
																				}
																				Wardraft_Dev_HandHoldRuntimeSelfTest.<RunAll>g__Step_12_1(&pSStack_c0);
																				UVar76 = UnityEngine_Transform.get_position(pUVar16);
																				UVar76 = UnityEngine_Transform.InverseTransformPoint(pUVar15,UVar76);
																				if ((System_Math_TypeInfo._2).cctor_finished == 0) {
																					func_0x02600b6c();
																				}
																				fVar55 = UVar76.x - fStack_264;
																				fVar69 = UVar76.y - pWStack_260._0_4_;
																				fVar58 = UVar76.z - fStack_254;
																				fVar55 = SQRT(fVar58 * fVar58 + fVar55 * fVar55 + fVar69 * fVar69) * 1000.0;
																				if (fVar57 <= fVar55) {
																					fVar57 = fVar55;
																				}
																				UVar74 = UnityEngine_Transform.get_rotation(pUVar15);
																				UVar74 = UnityEngine_Quaternion.Inverse(UVar74);
																				fVar61 = UVar74.w;
																				fVar73 = UVar74.z;
																				fVar58 = UVar74.y;
																				fVar55 = UVar74.x;
																				UVar74 = UnityEngine_Transform.get_rotation(pUVar16);
																				fVar66 = UVar74.w;
																				fVar62 = UVar74.z;
																				fVar71 = UVar74.y;
																				fVar69 = UVar74.x;
																				fVar55 = (float)NEON_fminnm(ABS(fStack_280 * (((fVar61 * fVar66 - fVar55 * fVar69) - fVar58 * fVar71) - fVar73 * fVar62) + fStack_27c * ((fVar55 * fVar71 + fVar61 * fVar62 + fVar73 * fVar66) - fVar58 * fVar69) + fStack_274 * ((fVar58 * fVar62 + fVar61 * fVar69 + fVar55 * fVar66) - fVar73 * fVar71) + fStack_278 * ((fVar73 * fVar69 + fVar61 * fVar71 + fVar58 * fVar66) - fVar55 * fVar62)),0x3f800000);
																				fVar69 = 0.0;
																				if (fVar55 <= 0.999999) {
																					fVar55 = (float)func_0x05699b20();
																					fVar69 = (fVar55 + fVar55) * 57.29578;
																				}
																				uVar42 = (ulong)*(uint *)(lVar25 + 0x18);
																				uVar51 = uVar51 + 1;
																				if (fVar63 <= fVar69) {
																					fVar63 = fVar69;
																				}
																				pfVar52 = pfVar52 + 6;
																			} while ((long)uVar51 < (long)(int)*(uint *)(lVar25 + 0x18));
																		}
																		auStack_140._0_4_ = fVar57;
																		pIVar19 =  func_0x02600b74(float_TypeInfo,auStack_140);
																		auStack_180._0_4_ = fVar63;
																		pIVar28 =  func_0x02600b74(float_TypeInfo,auStack_180);
																		pSVar33 = System_String.Format("{0}: visible hand stays locked on the gun while the controller moves 7 cm / turns 40 deg (moved {1:F2} mm, turned {2:F2} deg)",pSVar26,pIVar19,pIVar28);
																		if ((Wardraft_Dev_HandHoldRuntimeSelfTest_TypeInfo._2). cctor_finished == 0) {
																			func_0x02600b6c();
																		}
																		Wardraft_Dev_HandHoldRuntimeSelfTest.<RunAll>g__Check_12_0(fVar63 < 0.5 && fVar57 < 0.5,pSVar33,&pSStack_c0);
																		pUVar23 =  UnityEngine_Component.GetComponentInParent<object>(pWVar24,true, 

																										Method_UnityEngine_Component_GetComponentInParent<GunSlide>__);
																		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
																			func_0x02600b6c();
																		}
																		bVar11 = UnityEngine_Object.op_Inequality(pUVar23,null);
																		if (bVar11) {
																			pUVar20 = UnityEngine_Component.get_transform(pUVar23);
																			UVar76 = UnityEngine_Transform.get_localPosition(pUVar20);
																			pUVar20 = UnityEngine_Component.get_transform(pUVar23);
																			fVar55 = *(float *)&pUVar23[2].klass;
																			pUVar44 = UnityEngine_Vector3_TypeInfo.static_fields;
																			value_04.z = UVar76.z + fVar55 * (pUVar44.backVector).z;
																			value_04.y = UVar76.y + fVar55 * (pUVar44.backVector).y;
																			value_04.x = UVar76.x + fVar55 * (pUVar44.backVector).x;
																			UnityEngine_Transform.set_localPosition(pUVar20,value_04);
																			if ((Wardraft_Dev_HandHoldRuntimeSelfTest_TypeInfo._2). cctor_finished == 0) {
																				func_0x02600b6c();
																			}
																			Wardraft_Dev_HandHoldRuntimeSelfTest.<RunAll>g__Step_12_1(&pSStack_c0);
																			UVar77 = UnityEngine_Transform.get_position(pUVar16);
																			UVar77 = UnityEngine_Transform.InverseTransformPoint(pUVar15,UVar77);
																			pUVar15 = UnityEngine_Component.get_transform(pUVar23);
																			UnityEngine_Transform.set_localPosition(pUVar15,UVar76);
																			fVar69 = UVar77.y - pWStack_260._0_4_;
																			fVar58 = UVar77.z - fStack_254;
																			fVar55 = UVar77.x - fStack_264;
																			fVar55 = fVar55 * fVar55;
																			fVar69 = fVar69 * fVar69;
																			if (0.0005 <= ABS(fVar58 + *(float *)&pUVar23[2].klass)) {
																				bVar11 = false;
																			}
																			else {
																				if ((System_Math_TypeInfo._2).cctor_finished == 0) {
																					func_0x02600b6c();
																				}
																				bVar11 = SQRT(fVar55 + fVar69) < 0.0005;
																			}
																			pSVar34 =  func_0x02600adc(object___TypeInfo,4);
																			pSVar34[0] = pSVar26;
																			func_0x026009b8(pSVar34.m_Items,pSVar26);
																			auStack_140._0_4_ = *(float *)&pUVar23[2].klass * 100.0;
																			pIVar19 =  func_0x02600b74(float_TypeInfo,auStack_140);
																			pSVar34[1] = pIVar19;
																			func_0x026009b8(pSVar34.m_Items + 1,pIVar19);
																			auStack_180._0_4_ = fVar58 * 1000.0;
																			pIVar19 =  func_0x02600b74(float_TypeInfo,auStack_180);
																			pSVar34[2] = pIVar19;
																			func_0x026009b8(pSVar34.m_Items + 2,pIVar19);
																			if ((System_Math_TypeInfo._2).cctor_finished == 0) {
																				func_0x02600b6c();
																			}
																			auStack_1c0._0_4_ = SQRT(fVar55 + fVar69) * 1000.0;
																			pIVar19 =  func_0x02600b74(float_TypeInfo,auStack_1c0);
																			pSVar34[3] = pIVar19;
																			func_0x026009b8(pSVar34.m_Items + 3,pIVar19);
																			pSVar26 = System_String.Format("{0}: pumped back {1:F0} cm, the hand slides with it (moved {2:F1} mm along the bore, {3:F2} mm sideways)",pSVar34);
																			if ((Wardraft_Dev_HandHoldRuntimeSelfTest_TypeInfo._2). cctor_finished == 0) {
																				func_0x02600b6c();
																			}
																			Wardraft_Dev_HandHoldRuntimeSelfTest.<RunAll>g__Check_12_0(bVar11,pSVar26,&pSStack_c0);
																		}
																	}
																	else {
																		pUVar20 = UnityEngine_Component.get_transform(pWVar24);
																		UVar76 = Wardraft_Interaction_HandGrabPoint.GetPosition(pWVar24,cVar3 != '\0');
																		UVar76 = UnityEngine_Transform.TransformPoint(pUVar20,UVar76.x,UVar76.y,UVar76.z);
																		fStack_26c = UVar76.z;
																		fStack_268 = UVar76.y;
																		fStack_264 = UVar76.x;
																		pWVar31 =  func_0x02600c80(Wardraft_Dev_HandPoseFit_TypeInfo);
																		Wardraft_Dev_HandPoseFit.ctor(pWVar31,uStack_290, 0x0,pMVar39);
																		pWStack_260 = pWVar31;
																		lVar25 = func_0x02600adc(bool___TypeInfo,1);
																		iVar12 = (int)*(ulong *)(lVar25 + 0x18);
																		*(char *)(lVar25 + 0x20) = cVar3;
																		if (0 < iVar12) {
																			uVar51 = 0;
																			uVar42 = *(ulong *)(lVar25 + 0x18) & 0xffffffff;
																			do {
																				pWVar10 = pWStack_a8;
																				cVar4 = *(char *)(lVar25 + 0x20 + uVar51);
																				if ((Wardraft_Dev_HandPoseFit_TypeInfo._2).cctor_finished == 0) {
																					func_0x02600b6c();
																				}
																				pMVar39 = (ulong)(cVar4 != '\0');
																				Wardraft_Dev_HandPoseFit.Pose(pWVar10,pWVar24,cVar4 != '\0',0.0, (System_Nullable_Vector3__o)ZEXT816(0),in_x5);
																				Wardraft_Dev_HandPoseFit.MeasureThickness(pWStack_a8,cVar4 != '\0',pMVar39);
																				uVar42 = (ulong)*(uint *)(lVar25 + 0x18);
																				uVar51 = uVar51 + 1;
																			} while ((long)uVar51 < (long)(int)*(uint *)(lVar25 + 0x18));
																		}
																		pWVar43 = pWStack_a8.rig;
																		pUVar20 = pWStack_a8.head;
																		pUVar32 = UnityEngine_GameObject.get_transform(pUVar14);
																		right = UnityEngine_GameObject.get_transform(__this_02);
																		Wardraft_Player_PlayerModelRig.SetLocalSources(pWVar43,pUVar20,pUVar32,right);
																		if ((Wardraft_Dev_HandHoldRuntimeSelfTest_TypeInfo._2). cctor_finished == 0) {
																			func_0x02600b6c();
																		}
																		Wardraft_Dev_HandHoldRuntimeSelfTest.<RunAll>g__Step_12_1(&pSStack_c0);
																		UVar74 = Wardraft_Player_PlayerModelRig.HandAnatomyRotation(pWStack_a8.rig,cVar3 != '\0');
																		fStack_270 = UVar74.y;
																		fStack_27c = UVar74.x;
																		fStack_278 = UVar74.z;
																		fStack_274 = UVar74.w;
																		UVar74 = Wardraft_Player_PlayerModelRig.HandAnatomyRotation(pWStack_a8.rig,cVar3 != '\0');
																		pUVar20 = UnityEngine_Component.get_transform(this);
																		UVar75 = UnityEngine_Transform.get_rotation(pUVar20);
																		fVar63 = UVar75.w;
																		fVar58 = UVar75.z;
																		fVar69 = UVar75.y;
																		fVar55 = UVar75.x;
																		pWVar43 = pWStack_a8.rig;
																		fVar57 = (pWVar43.handRotationOffset).y;
																		fVar62 = (pWVar43.handRotationOffset).z;
																		fVar73 = -fVar62;
																		fVar71 = -fVar57;
																		if (cVar3 == '\0') {
																			fVar73 = fVar62;
																			fVar71 = fVar57;
																		}
																		euler.x = (pWVar43.handRotationOffset).x * 0.017453292;
																		euler.y = fVar71 * 0.017453292;
																		euler.z = fVar73 * 0.017453292;
																		UVar75 = UnityEngine_Quaternion.Internal_FromEulerRad(euler);
																		fVar62 = UVar75.w;
																		fVar57 = UVar75.z;
																		fVar73 = UVar75.y;
																		fVar71 = UVar75.x;
																		fVar55 = (float)NEON_fminnm(ABS(UVar74.w * (((fVar63 * fVar62 - fVar55 * fVar71) - fVar69 * fVar73) - fVar58 * fVar57) + UVar74.z * ((fVar55 * fVar73 + fVar63 * fVar57 + fVar58 * fVar62) - fVar69 * fVar71) + UVar74.x * ((fVar69 * fVar57 + fVar63 * fVar71 + fVar55 * fVar62) - fVar58 * fVar73) + UVar74.y * ((fVar58 * fVar71 + fVar63 * fVar73 + fVar69 * fVar62) - fVar55 * fVar57)),0x3f800000);
																		fVar69 = 0.0;
																		pWVar31 = extraout_x0;
																		if (fVar55 <= 0.999999) {
																			pWVar31 = func_0x05699b20();
																			fVar69 = (extraout_s0 + extraout_s0) * 57.29578;
																		}
																		UVar76 = Wardraft_Dev_HandPoseFit.PinchCenter(pWVar31,pWStack_a8,cVar3 != '\0', right);
																		if ((System_Math_TypeInfo._2).cctor_finished == 0) {
																			func_0x02600b6c();
																		}
																		fVar55 = UVar76.x - fStack_264;
																		fVar58 = UVar76.y - fStack_268;
																		fVar63 = UVar76.z - fStack_26c;
																		fVar55 = SQRT(fVar63 * fVar63 + fVar55 * fVar55 + fVar58 * fVar58) * 1000.0;
																		auStack_140._0_4_ = fVar69;
																		pIVar19 =  func_0x02600b74(float_TypeInfo,auStack_140);
																		auStack_180._0_4_ = fVar55;
																		pIVar28 =  func_0x02600b74(float_TypeInfo,auStack_180);
																		pSVar33 = System_String.Format("{0}: at the grab the hand has the controller's own rotation ({1:F2} deg off) and pinches the part (pinch centre {2:F2} mm from it)",pSVar26,pIVar19,pIVar28);
																		if ((Wardraft_Dev_HandHoldRuntimeSelfTest_TypeInfo._2). cctor_finished == 0) {
																			func_0x02600b6c();
																		}
																		Wardraft_Dev_HandHoldRuntimeSelfTest.<RunAll>g__Check_12_0(fVar69 < 0.5 && fVar55 < 1.0,pSVar33,&pSStack_c0);
																		pUVar20 = UnityEngine_Component.get_transform(this);
																		euler_00.z = 0.34906584;
																		euler_00.x = 0.34906584;
																		euler_00.y = -0.34906584;
																		UVar74 = UnityEngine_Quaternion.Internal_FromEulerRad(euler_00);
																		fVar63 = UVar74.w;
																		fVar58 = UVar74.z;
																		fVar69 = UVar74.y;
																		fVar55 = UVar74.x;
																		value.w = ((fStack_250 * fVar63 - fStack_24c * fVar55) - fStack_248 * fVar69) - fStack_244 * fVar58;
																		value.z = (fStack_24c * fVar69 + fStack_250 * fVar58 + fStack_244 * fVar63) - fStack_248 * fVar55;
																		value.y = (fStack_244 * fVar55 + fStack_250 * fVar69 + fStack_248 * fVar63) - fStack_24c * fVar58;
																		value.x = (fStack_248 * fVar58 + fStack_250 * fVar55 + fStack_24c * fVar63) - fStack_244 * fVar69;
																		UnityEngine_Transform.set_rotation(pUVar20,value);
																		Wardraft_Dev_HandHoldRuntimeSelfTest.<RunAll>g__Step_12_1(&pSStack_c0);
																		pUVar20 = UnityEngine_Component.get_transform(this);
																		UVar74 = UnityEngine_Transform.get_rotation(pUVar20);
																		UVar74 = UnityEngine_Quaternion.Inverse(UVar74);
																		fVar63 = UVar74.w;
																		fVar58 = UVar74.z;
																		fVar69 = UVar74.y;
																		fVar55 = UVar74.x;
																		fStack_280 = 0.999999;
																		UVar74 = Wardraft_Player_PlayerModelRig.HandAnatomyRotation(pWStack_a8.rig,cVar3 != '\0');
																		fVar67 = UVar74.w;
																		fVar64 = UVar74.z;
																		fVar59 = UVar74.y;
																		fVar61 = UVar74.x;
																		rotation.y = fStack_248;
																		rotation.x = fStack_24c;
																		rotation.w = fStack_250;
																		rotation.z = fStack_244;
																		UVar74 = UnityEngine_Quaternion.Inverse(rotation);
																		fVar62 = fStack_274;
																		fVar57 = fStack_278;
																		fVar73 = fStack_27c;
																		fVar71 = fStack_280;
																		fVar68 = UVar74.w;
																		fVar65 = UVar74.z;
																		fVar60 = UVar74.y;
																		fVar66 = UVar74.x;
																		fVar55 = (float)NEON_fminnm(ABS((((fVar63 * fVar67 - fVar55 * fVar61) - fVar69 * fVar59) - fVar58 * fVar64) * (((fStack_274 * fVar68 - fStack_27c * fVar66) - fStack_270 * fVar60) - fStack_278 * fVar65) + ((fVar55 * fVar59 + fVar63 * fVar64 + fVar58 * fVar67) - fVar69 * fVar61) * ((fStack_270 * fVar66 + fStack_278 * fVar68 + fStack_274 * fVar65) - fStack_27c * fVar60) + ((fVar69 * fVar64 + fVar63 * fVar61 + fVar55 * fVar67) - fVar58 * fVar59) * ((fStack_278 * fVar60 + fStack_27c * fVar68 + fStack_274 * fVar66) - fStack_270 * fVar65) + ((fVar58 * fVar61 + fVar63 * fVar59 + fVar69 * fVar67) - fVar55 * fVar64) * ((fStack_27c * fVar65 + fStack_270 * fVar68 + fStack_274 * fVar60) - fStack_278 * fVar66)),0x3f800000);
																		fVar69 = 0.0;
																		pWVar31 = extraout_x0_00;
																		if (fVar55 <= fStack_280) {
																			pWVar31 = func_0x05699b20();
																			fVar69 = (extraout_s0_00 + extraout_s0_00) * 57.29578;
																		}
																		UVar76 = Wardraft_Dev_HandPoseFit.PinchCenter(pWVar31,pWStack_a8,cVar3 != '\0', pIVar28);
																		if ((System_Math_TypeInfo._2).cctor_finished == 0) {
																			func_0x02600b6c();
																		}
																		fVar55 = UVar76.x - fStack_264;
																		fVar58 = UVar76.y - fStack_268;
																		fVar63 = UVar76.z - fStack_26c;
																		fVar55 = SQRT(fVar63 * fVar63 + fVar55 * fVar55 + fVar58 * fVar58) * 1000.0;
																		pSVar34 =  func_0x02600adc(object___TypeInfo,4);
																		if ((pSVar26 != null) && (lVar25 = func_0x02600b70(pSVar26,(((pSVar34.obj).klass)._1). element_class), lVar25 == 0))
																		{
																			uVar35 = func_0x02600cac();
																			FUN_02600b5c(uVar35,0);
																		}
																		pSVar34[0] = pSVar26;
																		func_0x026009b8(pSVar34.m_Items,pSVar26);
																		pUVar20 = UnityEngine_Component.get_transform(this);
																		UVar74 = UnityEngine_Transform.get_rotation(pUVar20);
																		fVar58 = (float)NEON_fminnm(ABS(fStack_250 * UVar74.w + fStack_244 * UVar74.z + fStack_24c * UVar74.x + fStack_248 * UVar74.y),0x3f800000);
																		fVar63 = 0.0;
																		if (fVar58 <= fVar71) {
																			fVar58 = (float)func_0x05699b20();
																			fVar63 = (fVar58 + fVar58) * 57.29578;
																		}
																		auStack_140._0_4_ = fVar63;
																		pIVar19 =  func_0x02600b74(float_TypeInfo,auStack_140);
																		if ((pIVar19 != null) && (lVar25 = func_0x02600b70(pIVar19,(((pSVar34.obj).klass)._1). element_class), lVar25 == 0))
																		{
																			uVar35 = func_0x02600cac();
																			FUN_02600b5c(uVar35,0);
																		}
																		pSVar34[1] = pIVar19;
																		func_0x026009b8(pSVar34.m_Items + 1,pIVar19);
																		auStack_180._0_4_ = fVar69;
																		pIVar19 =  func_0x02600b74(float_TypeInfo,auStack_180);
																		if ((pIVar19 != null) && (lVar25 = func_0x02600b70(pIVar19,(((pSVar34.obj).klass)._1). element_class), lVar25 == 0))
																		{
																			uVar35 = func_0x02600cac();
																			FUN_02600b5c(uVar35,0);
																		}
																		pSVar34[2] = pIVar19;
																		func_0x026009b8(pSVar34.m_Items + 2,pIVar19);
																		auStack_1c0._0_4_ = fVar55;
																		pIVar19 =  func_0x02600b74(float_TypeInfo,auStack_1c0);
																		if ((pIVar19 != null) && (lVar25 = func_0x02600b70(pIVar19,(((pSVar34.obj).klass)._1). element_class), lVar25 == 0))
																		{
																			uVar35 = func_0x02600cac();
																			FUN_02600b5c(uVar35,0);
																		}
																		pSVar34[3] = pIVar19;
																		func_0x026009b8(pSVar34.m_Items + 3,pIVar19);
																		pSVar33 = System_String.Format("{0}: controller turned {1:F0} deg, the hand follows it ({2:F2} deg off), pinch stays on the part ({3:F2} mm)",pSVar34);
																		if ((Wardraft_Dev_HandHoldRuntimeSelfTest_TypeInfo._2). cctor_finished == 0) {
																			func_0x02600b6c();
																		}
																		Wardraft_Dev_HandHoldRuntimeSelfTest.<RunAll>g__Check_12_0(fVar69 < 0.5 && fVar55 < 1.0,pSVar33,&pSStack_c0);
																		pUVar20 = UnityEngine_Component.get_transform(this);
																		UVar74 = UnityEngine_Quaternion.AngleAxis(160.0,UnityEngine_Vector3_TypeInfo. static_fields.upVector);
																		fVar63 = UVar74.w;
																		fVar58 = UVar74.z;
																		fVar69 = UVar74.y;
																		fVar55 = UVar74.x;
																		value_00.w = ((fStack_250 * fVar63 - fStack_24c * fVar55) - fStack_248 * fVar69) - fStack_244 * fVar58;
																		value_00.z = (fStack_24c * fVar69 + fStack_250 * fVar58 + fStack_244 * fVar63) - fStack_248 * fVar55;
																		value_00.y = (fStack_244 * fVar55 + fStack_250 * fVar69 + fStack_248 * fVar63) - fStack_24c * fVar58;
																		value_00.x = (fStack_248 * fVar58 + fStack_250 * fVar55 + fStack_24c * fVar63) - fStack_244 * fVar69;
																		UnityEngine_Transform.set_rotation(pUVar20,value_00);
																		Wardraft_Dev_HandHoldRuntimeSelfTest.<RunAll>g__Step_12_1(&pSStack_c0);
																		UVar74 = Wardraft_Player_PlayerModelRig.HandAnatomyRotation(pWStack_a8.rig,cVar3 != '\0');
																		fVar69 = 0.0;
																		fVar55 = (float)NEON_fminnm(ABS(fVar62 * UVar74.w + fVar57 * UVar74.z + fVar73 * UVar74.x + fStack_270 * UVar74.y),0x3f800000);
																		if (fVar55 <= fVar71) {
																			fVar55 = (float)func_0x05699b20();
																			fVar69 = (fVar55 + fVar55) * 57.29578;
																		}
																		fVar55 = pWVar24.maxTurnFromGrab;
																		SStack_e0.Item1 = CONCAT44(SStack_e0.Item1._4_4_,fVar55);
																		pIVar19 =  func_0x02600b74(float_TypeInfo,&SStack_e0);
																		SStack_f0.Item1 = CONCAT44(SStack_f0.Item1._4_4_,fVar69);
																		pIVar28 =  func_0x02600b74(float_TypeInfo,&SStack_f0);
																		pSVar33 = System_String.Format("{0}: controller flipped 160 deg, the hand turns at most {1:F0} deg ({2:F1} deg)",pSVar26,pIVar19,pIVar28);
																		Wardraft_Dev_HandHoldRuntimeSelfTest.<RunAll>g__Check_12_0(fVar69 <= fVar55 + 0.5,pSVar33,&pSStack_c0);
																		pUVar20 = UnityEngine_Component.get_transform(this);
																		value_01.y = fStack_248;
																		value_01.x = fStack_24c;
																		value_01.w = fStack_250;
																		value_01.z = fStack_244;
																		UnityEngine_Transform.set_rotation(pUVar20,value_01);
																		__this_04 =  UnityEngine_Component.GetComponentInParent<object>(pWVar24,true, 

																										Method_UnityEngine_Component_GetComponentInParent<GunSlide>__);
																		pUVar20 = UnityEngine_Component.get_transform(__this_04);
																		UVar76 = UnityEngine_Transform.get_localPosition(pUVar20);
																		pUVar20 = UnityEngine_Component.get_transform(__this_04);
																		fVar55 = *(float *)&__this_04[2].klass;
																		pUVar44 = UnityEngine_Vector3_TypeInfo.static_fields;
																		value_03.z = UVar76.z + fVar55 * (pUVar44.backVector).z;
																		value_03.y = UVar76.y + fVar55 * (pUVar44.backVector).y;
																		value_03.x = UVar76.x + fVar55 * (pUVar44.backVector).x;
																		UnityEngine_Transform.set_localPosition(pUVar20,value_03);
																		Wardraft_Dev_HandHoldRuntimeSelfTest.<RunAll>g__Step_12_1(&pSStack_c0);
																		pUVar20 = UnityEngine_Component.get_transform(pWVar24);
																		UVar77 = Wardraft_Interaction_HandGrabPoint.GetPosition(pWVar24,cVar3 != '\0');
																		UVar77 = UnityEngine_Transform.TransformPoint(pUVar20,UVar77.x,UVar77.y,UVar77.z);
																		fStack_248 = UVar77.y;
																		fStack_244 = UVar77.x;
																		UVar78 = Wardraft_Dev_HandPoseFit.PinchCenter(__this_05,pWStack_a8,cVar3 != '\0', pIVar28);
																		if ((System_Math_TypeInfo._2).cctor_finished == 0) {
																			func_0x02600b6c();
																		}
																		UVar79 = UnityEngine_Transform.get_position(pUVar16);
																		UVar79 = UnityEngine_Transform.InverseTransformPoint(pUVar15,UVar79);
																		pUVar15 = UnityEngine_Component.get_transform(__this_04);
																		UnityEngine_Transform.set_localPosition(pUVar15,UVar76);
																		fVar58 = UVar78.z - UVar77.z;
																		fVar55 = UVar78.x - fStack_244;
																		fVar69 = UVar78.y - fStack_248;
																		fVar55 = SQRT(fVar58 * fVar58 + fVar55 * fVar55 + fVar69 * fVar69) * 1000.0;
																		fVar69 = UVar79.z - fStack_254;
																		if (1.0 <= fVar55) {
																			bVar11 = false;
																		}
																		else {
																			bVar11 = ABS(fVar69 + *(float *)&__this_04[2].klass) < 0.001;
																		}
																		pSVar34 =  func_0x02600adc(object___TypeInfo,4);
																		if ((pSVar26 != null) && (lVar25 = func_0x02600b70(pSVar26,(((pSVar34.obj).klass)._1). element_class), lVar25 == 0))
																		{
																			uVar35 = func_0x02600cac();
																			FUN_02600b5c(uVar35,0);
																		}
																		pSVar34[0] = pSVar26;
																		func_0x026009b8(pSVar34.m_Items,pSVar26);
																		auStack_140._0_4_ = *(float *)&__this_04[2].klass * 100.0;
																		pIVar19 =  func_0x02600b74(float_TypeInfo,auStack_140);
																		if ((pIVar19 != null) && (lVar25 = func_0x02600b70(pIVar19,(((pSVar34.obj).klass)._1). element_class), lVar25 == 0))
																		{
																			uVar35 = func_0x02600cac();
																			FUN_02600b5c(uVar35,0);
																		}
																		pSVar34[1] = pIVar19;
																		func_0x026009b8(pSVar34.m_Items + 1,pIVar19);
																		auStack_180._0_4_ = fVar69 * 1000.0;
																		pIVar19 =  func_0x02600b74(float_TypeInfo,auStack_180);
																		if ((pIVar19 != null) && (lVar25 = func_0x02600b70(pIVar19,(((pSVar34.obj).klass)._1). element_class), lVar25 == 0))
																		{
																			uVar35 = func_0x02600cac();
																			FUN_02600b5c(uVar35,0);
																		}
																		pSVar34[2] = pIVar19;
																		func_0x026009b8(pSVar34.m_Items + 2,pIVar19);
																		auStack_1c0._0_4_ = fVar55;
																		pIVar19 =  func_0x02600b74(float_TypeInfo,auStack_1c0);
																		if ((pIVar19 != null) && (lVar25 = func_0x02600b70(pIVar19,(((pSVar34.obj).klass)._1). element_class), lVar25 == 0))
																		{
																			uVar35 = func_0x02600cac();
																			FUN_02600b5c(uVar35,0);
																		}
																		pSVar34[3] = pIVar19;
																		func_0x026009b8(pSVar34.m_Items + 3,pIVar19);
																		pSVar26 = System_String.Format("{0}: handle pulled back {1:F1} cm along its rail, the hand moves with it ({2:F1} mm) and keeps pinching it ({3:F2} mm)",pSVar34);
																		if ((Wardraft_Dev_HandHoldRuntimeSelfTest_TypeInfo._2). cctor_finished == 0) {
																			func_0x02600b6c();
																		}
																		Wardraft_Dev_HandHoldRuntimeSelfTest.<RunAll>g__Check_12_0(bVar11,pSVar26,&pSStack_c0);
																		pWVar45 = pWStack_260.klass;
																		uVar6._0_1_ = (pWVar45._2).rank;
																		uVar6._1_1_ = (pWVar45._2).minimumAlignment;
																		uVar51 = (ulong)uVar6;
																		if (uVar51 != 0) {
																			piVar53 = &((pWVar45._1).interfaceOffsets).offset;
																			do {
																				if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar53 + -2)). interfaceType == System_IDisposable_TypeInfo) {
																					pVVar29 = &(pWVar45.vtable)._0_Equals + *piVar53;
																					goto LAB_02991690;
																				}
																				uVar51 = uVar51 - 1;
																				piVar53 = piVar53 + 4;
																			} while (uVar51 != 0);
																		}
																		pVVar29 = (VirtualInvokeData *) func_0x025e35b8(pWStack_260,System_IDisposable_TypeInfo, 0);
		LAB_02991690:
																		(*pVVar29.methodPtr)(pWStack_260,pVVar29.method);
																	}
																	fVar55 = fStack_294;
																	lVar25 = lStack_2a8;
																	pUVar23 = uStack_290;
																	pUVar44 = UnityEngine_Vector3_TypeInfo.static_fields;
																	pIVar41 = pIStack_288.klass;
																	fVar63 = (pUVar44.zeroVector).x;
																	fVar58 = (pUVar44.zeroVector).y;
																	fVar69 = (pUVar44.zeroVector).z;
																	uVar7._0_1_ = (pIVar41._2).rank;
																	uVar7._1_1_ = (pIVar41._2).minimumAlignment;
																	uVar51 = (ulong)uVar7;
																	if (uVar51 != 0) {
																		piVar53 = &((pIVar41._1).interfaceOffsets).offset;
																		do {
																			if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar53 + -2)). interfaceType ==  Wardraft_Interaction_IHandInteractable_TypeInfo) {
																				pVVar29 = pIVar41.vtable + (*piVar53 + 3);
																				goto LAB_02991bb0;
																			}
																			uVar51 = uVar51 - 1;
																			piVar53 = piVar53 + 4;
																		} while (uVar51 != 0);
																	}
																	pVVar29 = (VirtualInvokeData *) func_0x025e35b8(pIStack_288,

																										Wardraft_Interaction_IHandInteractable_TypeInfo,3);
		LAB_02991bb0:
																	(*pVVar29.methodPtr) (fVar63,fVar58,fVar69,fVar63,fVar58,fVar69,pIStack_288, this,pVVar29.method);
																	if ((Wardraft_Dev_HandHoldRuntimeSelfTest_TypeInfo._2). cctor_finished == 0) {
																		func_0x02600b6c();
																	}
																	pSVar27 = Wardraft_Dev_HandHoldRuntimeSelfTest_TypeInfo. static_fields.HeldProp;
																	System_Reflection_PropertyInfo.SetValue(pSVar27,this,null);
																	Wardraft_Dev_HandHoldRuntimeSelfTest.<RunAll>g__Step_12_1(&pSStack_c0);
																	fVar55 = (float)((int)fVar55 + 1);
																} while ((int)fVar55 < *(int *)(lVar25 + 0x18));
															}
															if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
																func_0x02600b6c();
															}
															UnityEngine_Object.DestroyImmediate(pUVar23);
															uVar54 = uVar54 + 1;
														} while ((long)uVar54 < (long)*(int *)(lVar21 + 0x18));
													}
													lVar21 = func_0x02600adc(string___TypeInfo,3);
													*(System_String_o **)(lVar21 + 0x20) = "MartenC5Mag";
													func_0x026009b8();
													*(System_String_o **)(lVar21 + 0x28) = "Taiga39Mag";
													func_0x026009b8();
													*(System_String_o **)(lVar21 + 0x30) = "Harrow12Shell";
													func_0x026009b8();
													if (0 < (int)*(ulong *)(lVar21 + 0x18)) {
														fStack_294 = 0.03;
														uVar54 = 0;
														uVar51 = *(ulong *)(lVar21 + 0x18) & 0xffffffff;
														do {
															pSVar26 = *(System_String_o **)(lVar21 + uVar54 * 8 + 0x20);
															lVar25 = func_0x02600adc(bool___TypeInfo,2);
															uVar40 = (uint)*(ulong *)(lVar25 + 0x18);
															*(undefined1 *)(lVar25 + 0x21) = 1;
															if (0 < (int)uVar40) {
																uVar51 = 0;
																uVar42 = *(ulong *)(lVar25 + 0x18) & 0xffffffff;
																do {
																	uVar40 = (uint)*(byte *)(lVar25 + uVar51 + 0x20);
																	pIStack_288 = CONCAT44(pIStack_288._4_4_,uVar40);
																	ppSVar1 = &"left";
																	if (uVar40 == 0) {
																		ppSVar1 = &"right";
																	}
																	ppWVar8 = &pWStack_2b0;
																	if (uVar40 == 0) {
																		ppWVar8 = &pWStack_2b8;
																	}
																	pWVar2 = *ppWVar8;
																	pSVar33 = System_String.Concat(pSVar26," (",*ppSVar1, " hand)");
																	pIStack_c8 = 0x0;
																	pIStack_d0 = 0x0;
																	pUVar46 = UnityEngine_Quaternion_TypeInfo.static_fields;
																	fStack_2d4 = (pUVar46.identityQuaternion).x;
																	fStack_2d8 = (pUVar46.identityQuaternion).y;
																	fStack_2dc = (pUVar46.identityQuaternion).z;
																	fVar55 = (pUVar46.identityQuaternion).w;
																	lVar36 = func_0x02600adc(UnityEngine_Quaternion___TypeInfo,3);
																	UVar74 = UnityEngine_Quaternion.Internal_FromEulerRad((UnityEngine_Vector3_o) (ZEXT412(0x3fc90fdb) << 0x40));
																	*(float *)(lVar36 + 0x20) = UVar74.x;
																	*(float *)(lVar36 + 0x24) = UVar74.y;
																	*(float *)(lVar36 + 0x28) = UVar74.z;
																	*(float *)(lVar36 + 0x2c) = UVar74.w;
																	UVar74 = UnityEngine_Quaternion.Internal_FromEulerRad((UnityEngine_Vector3_o) (ZEXT812(0xbfc90fdb40060a92) << 0x20));
																	*(float *)(lVar36 + 0x30) = UVar74.x;
																	*(float *)(lVar36 + 0x34) = UVar74.y;
																	*(float *)(lVar36 + 0x38) = UVar74.z;
																	*(float *)(lVar36 + 0x3c) = UVar74.w;
																	UVar74 = UnityEngine_Quaternion.Internal_FromEulerRad((UnityEngine_Vector3_o) ZEXT812(0x3f32b8c240490fdb));
																	uVar40 = (uint)*(ulong *)(lVar36 + 0x18);
																	*(float *)(lVar36 + 0x40) = UVar74.x;
																	*(float *)(lVar36 + 0x44) = UVar74.y;
																	*(float *)(lVar36 + 0x48) = UVar74.z;
																	*(float *)(lVar36 + 0x4c) = UVar74.w;
																	if ((int)uVar40 < 1) {
																		fVar58 = 0.0;
																		fVar69 = 0.0;
																		uStack_290 =  ((ulong)uStack_290._4_4_ << 0x20);
																	}
																	else {
																		uVar42 = 0;
																		uVar56 = *(undefined4 *) (&UNK_011580c8 /* constant table: float[] {0.2617994, -0.2617994} or int[] {1048971922, -1098511726, 5, 1} */ + (ulong)((int)pIStack_288 != 0) * 4);
																		uVar47 = *(ulong *)(lVar36 + 0x18) & 0xffffffff;
																		fVar63 = *(float *)(&UNK_01157898 /* constant table: float[] {0.2, -0.2, 0, 0.002} or int[] {1045220557, -1102263091, 0, 990057071} */ + (ulong)((int)pIStack_288 != 0) * 4);
																		fVar69 = 0.0;
																		fVar58 = 0.0;
																		uStack_290 =  ((ulong)uStack_290._4_4_ << 0x20);
																		do {
																			fStack_24c = fVar69;
																			UVar74 = * (lVar36 + uVar42 * 0x10 + 0x20);
																			iVar12 = Wardraft_Network_Items_ItemPrefabLibrary.IndexOf(__this_03,pSVar26);
																			pUVar22 = Wardraft_Network_Items_ItemPrefabLibrary.Prefab(__this_03,iVar12);
																			pUVar15 = UnityEngine_GameObject.get_transform(__this_00);
																			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
																				func_0x02600b6c();
																			}
																			pUVar23 =  UnityEngine_Object.Instantiate<object>(pUVar22,pUVar15, 

																										Method_UnityEngine_Object_Instantiate<GameObject>__);
																			pUVar15 = UnityEngine_GameObject.get_transform(pUVar23);
																			value_05.z = 0.4;
																			value_05.x = 0.3;
																			value_05.y = -0.9;
																			UnityEngine_Transform.set_localPosition(pUVar15,value_05);
																			pUVar15 = UnityEngine_GameObject.get_transform(pUVar23);
																			UnityEngine_Transform.set_localRotation(pUVar15,UVar74);
																			__this_06 =  UnityEngine_GameObject.GetComponent<object>(pUVar23, 

																										Method_UnityEngine_GameObject_GetComponent<Grabbable>__);
																			if (__this_06 == null) {
																				fStack_244 = fVar58;
																				ThrowNullReferenceException();
																			}
																			pUVar15 = Wardraft_Interaction_Grabbable.SnapPointFor(__this_06,(int)pIStack_288 != 0);
																			if (pUVar15 == null) {
																				fStack_244 = fVar58;
																				ThrowNullReferenceException();
																			}
																			pWVar24 =  UnityEngine_Component.GetComponent<object>(pUVar15, 

																										Method_UnityEngine_Component_GetComponent<HandGrabPoint>__);
																			pWVar10 = pWStack_a8;
																			if ((Wardraft_Dev_HandPoseFit_TypeInfo._2).cctor_finished == 0)
																			{
																				func_0x02600b6c();
																			}
																			pMVar39 = (ulong)((int)pIStack_288 != 0);
																			Wardraft_Dev_HandPoseFit.Pose(pWVar10,pWVar24,(int)pIStack_288 != 0,0.0, (System_Nullable_Vector3__o)ZEXT816(0),in_x5);
																			Wardraft_Dev_HandPoseFit.MeasureThickness(pWStack_a8,(int)pIStack_288 != 0,pMVar39);
																			euler_02.y = (float)uVar56;
																			euler_02.x = 0.34906584;
																			euler_02.z = 0.0;
																			UVar74 = UnityEngine_Quaternion.Internal_FromEulerRad(euler_02);
																			fStack_264 = UVar74.w;
																			fStack_254 = UVar74.y;
																			fStack_250 = UVar74.x;
																			pWStack_260 =  CONCAT44(pWStack_260._4_4_,UVar74.z);
																			if (pWVar2 == null) {
																				fStack_244 = fVar58;
																				ThrowNullReferenceException();
																			}
																			pUVar16 = UnityEngine_Component.get_transform(pWVar2);
																			pUVar20 = UnityEngine_GameObject.get_transform(pUVar23);
																			UVar76 = UnityEngine_Transform.get_position(pUVar20);
																			pUVar44 = UnityEngine_Vector3_TypeInfo.static_fields;
																			position_00.z = UVar76.z + (pUVar44.upVector).z * fStack_294;
																			position_00.y = UVar76.y + (pUVar44.upVector).y * fStack_294;
																			position_00.x = UVar76.x + (pUVar44.upVector).x * fStack_294;
																			rotation_01.y = fStack_254;
																			rotation_01.x = fStack_250;
																			rotation_01.w = fStack_264;
																			rotation_01.z = pWStack_260._0_4_;
																			UnityEngine_Transform.SetPositionAndRotation(pUVar16,position_00,rotation_01);
																			if (pWStack_a8 == null) {
																				fStack_244 = fVar58;
																				ThrowNullReferenceException();
																			}
																			pUVar20 = pWStack_a8.head;
																			pUVar16 = UnityEngine_Component.get_transform(pWVar2);
																			UVar76 = UnityEngine_Transform.get_position(pUVar16);
																			UVar74 = UnityEngine_Quaternion.Internal_FromEulerRad((UnityEngine_Vector3_o)ZEXT412(0x3f060a92));
																			position_01.x = fVar63 + UVar76.x;
																			position_01.y = UVar76.y + 0.35;
																			position_01.z = UVar76.z + -0.4;
																			UnityEngine_Transform.SetPositionAndRotation(pUVar20,position_01,UVar74);
																			pUVar16 = UnityEngine_GameObject.get_transform(pUVar23);
																			pUVar20 = UnityEngine_Component.get_transform(pWVar2);
																			UnityEngine_Transform.SetParent(pUVar16,pUVar20,true);
																			pUVar16 = UnityEngine_GameObject.get_transform(pUVar23);
																			UVar74 = UnityEngine_Transform.get_rotation(pUVar16);
																			UVar74 = UnityEngine_Quaternion.Inverse(UVar74);
																			fVar61 = UVar74.w;
																			fStack_244 = UVar74.z;
																			fVar73 = UVar74.y;
																			fVar69 = UVar74.x;
																			UVar74 = UnityEngine_Transform.get_rotation(pUVar15);
																			fVar66 = UVar74.w;
																			fVar62 = UVar74.z;
																			fVar57 = UVar74.y;
																			fVar71 = UVar74.x;
																			pUVar16 = UnityEngine_GameObject.get_transform(pUVar23);
																			pUVar20 = UnityEngine_Component.get_transform(pWVar2);
																			UVar74 = UnityEngine_Transform.get_rotation(pUVar20);
																			fStack_26c = UVar74.w;
																			fStack_248 = UVar74.z;
																			fStack_270 = UVar74.y;
																			fStack_268 = UVar74.x;
																			rotation_00.x = (fVar73 * fVar62 + fVar61 * fVar71 + fVar69 * fVar66) - fStack_244 * fVar57;
																			rotation_00.y = (fStack_244 * fVar71 + fVar61 * fVar57 + fVar73 * fVar66) - fVar69 * fVar62;
																			rotation_00.z = (fVar69 * fVar57 + fVar61 * fVar62 + fStack_244 * fVar66) - fVar73 * fVar71;
																			rotation_00.w = ((fVar61 * fVar66 - fVar69 * fVar71) - fVar73 * fVar57) - fStack_244 * fVar62;
																			UVar74 = UnityEngine_Quaternion.Inverse(rotation_00);
																			fVar57 = UVar74.w;
																			fVar73 = UVar74.z;
																			fVar71 = UVar74.y;
																			fVar69 = UVar74.x;
																			value_02.w = ((fStack_26c * fVar57 - fStack_268 * fVar69) - fStack_270 * fVar71) - fStack_248 * fVar73;
																			value_02.z = (fStack_268 * fVar71 + fStack_26c * fVar73 + fStack_248 * fVar57) - fStack_270 * fVar69;
																			value_02.y = (fStack_248 * fVar69 + fStack_26c * fVar71 + fStack_270 * fVar57) - fStack_268 * fVar73;
																			value_02.x = (fStack_270 * fVar73 + fStack_26c * fVar69 + fStack_268 * fVar57) - fStack_248 * fVar71;
																			UnityEngine_Transform.set_rotation(pUVar16,value_02);
																			pUVar16 = UnityEngine_GameObject.get_transform(pUVar23);
																			if (pUVar16 == null) {
																				fStack_244 = fVar58;
																				ThrowNullReferenceException();
																			}
																			UVar76 = UnityEngine_Transform.get_position(pUVar16);
																			pUVar20 = UnityEngine_Component.get_transform(pWVar2);
																			UVar77 = UnityEngine_Transform.get_position(pUVar20);
																			UVar78 = UnityEngine_Transform.get_position(pUVar15);
																			value_06.x = UVar76.x + (UVar77.x - UVar78.x);
																			value_06.y = UVar76.y + (UVar77.y - UVar78.y);
																			value_06.z = UVar76.z + (UVar77.z - UVar78.z);
																			UnityEngine_Transform.set_position(pUVar16,value_06);
																			if ((Wardraft_Dev_HandHoldRuntimeSelfTest_TypeInfo._2). cctor_finished == 0) {
																				func_0x02600b6c();
																			}
																			pSVar27 = Wardraft_Dev_HandHoldRuntimeSelfTest_TypeInfo. static_fields.HeldProp;
																			System_Reflection_PropertyInfo.SetValue(pSVar27,pWVar2, __this_06);
																			if (pWStack_a8 == null) {
																				fStack_244 = fVar58;
																				ThrowNullReferenceException();
																			}
																			pWVar43 = pWStack_a8.rig;
																			pUVar15 = pWStack_a8.head;
																			pUVar16 = UnityEngine_GameObject.get_transform(pUVar14);
																			pUVar20 = UnityEngine_GameObject.get_transform(__this_02);
																			Wardraft_Player_PlayerModelRig.SetLocalSources(pWVar43,pUVar15,pUVar16,pUVar20);
																			if (pWStack_a8 == null) {
																				fStack_244 = fVar58;
																				ThrowNullReferenceException();
																			}
																			if (pWStack_a8.rig == null)
																			{
																				fStack_244 = fVar58;
																				ThrowNullReferenceException();
																			}
																			pWVar30 = Wardraft_Player_PlayerModelRig.Arm(pWStack_a8.rig,(int)pIStack_288 != 0);
																			pUVar16 = pWVar30.hand;
																			Wardraft_Dev_HandHoldRuntimeSelfTest.<RunAll>g__Step_12_2(&pSStack_c0);
																			pUVar15 = UnityEngine_GameObject.get_transform(pUVar23);
																			if (pUVar16 == null) {
																				fStack_244 = fVar58;
																				ThrowNullReferenceException();
																			}
																			UVar76 = UnityEngine_Transform.get_position(pUVar16);
																			if (pUVar15 == null) {
																				fStack_244 = fVar58;
																				ThrowNullReferenceException();
																			}
																			UVar76 = UnityEngine_Transform.InverseTransformPoint(pUVar15,UVar76);
																			fStack_270 = UVar76.z;
																			fStack_26c = UVar76.y;
																			fStack_268 = UVar76.x;
																			pUVar15 = UnityEngine_GameObject.get_transform(pUVar23);
																			UVar74 = UnityEngine_Transform.get_rotation(pUVar15);
																			UVar74 = UnityEngine_Quaternion.Inverse(UVar74);
																			fStack_278 = UVar74.z;
																			fStack_27c = UVar74.y;
																			fStack_280 = UVar74.x;
																			pSStack_2a0 =  CONCAT44(pSStack_2a0._4_4_,UVar74.w);
																			UVar74 = UnityEngine_Transform.get_rotation(pUVar16);
																			pWVar10 = pWStack_a8;
																			fVar57 = UVar74.w;
																			fVar73 = UVar74.y;
																			fVar71 = UVar74.x;
																			lStack_2a8 = CONCAT44(lStack_2a8._4_4_,UVar74.z);
																			if ((Wardraft_Dev_HandPoseFit_TypeInfo._2).cctor_finished == 0)
																			{
																				func_0x02600b6c();
																			}
																			Wardraft_Dev_HandPoseFit.Pose(pWVar10,pWVar24,(int)pIStack_288 != 0,0.0, (System_Nullable_Vector3__o)ZEXT816(0),in_x5);
																			pUVar15 = UnityEngine_GameObject.get_transform(pUVar23);
																			UVar76 = UnityEngine_Transform.get_position(pUVar16);
																			if (pUVar15 == null) {
																				fStack_244 = fVar58;
																				ThrowNullReferenceException();
																			}
																			UVar76 = UnityEngine_Transform.InverseTransformPoint(pUVar15,UVar76);
																			if ((System_Math_TypeInfo._2).cctor_finished == 0) {
																				func_0x02600b6c();
																			}
																			fVar69 = UVar76.x - fStack_268;
																			fVar62 = UVar76.y - fStack_26c;
																			fVar61 = UVar76.z - fStack_270;
																			fVar62 = SQRT(fVar61 * fVar61 + fVar69 * fVar69 + fVar62 * fVar62) * 1000.0;
																			fVar69 = (float)uStack_290;
																			if ((float)uStack_290 <= fVar62) {
																				fVar69 = fVar62;
																			}
																			uStack_290 =  CONCAT44(uStack_290._4_4_,fVar69);
																			if (pWStack_a8 == null) {
																				fStack_244 = fVar58;
																				ThrowNullReferenceException();
																			}
																			pWVar43 = pWStack_a8.rig;
																			pUVar15 = pWStack_a8.head;
																			pUVar20 = UnityEngine_GameObject.get_transform(pUVar14);
																			pUVar32 = UnityEngine_GameObject.get_transform(__this_02);
																			Wardraft_Player_PlayerModelRig.SetLocalSources(pWVar43,pUVar15,pUVar20,pUVar32);
																			Wardraft_Dev_HandHoldRuntimeSelfTest.<RunAll>g__Step_12_2(&pSStack_c0);
																			pUVar15 = UnityEngine_Component.get_transform(pWVar2);
																			UVar76 = UnityEngine_Transform.get_position(pUVar16);
																			if (pUVar15 == null) {
																				fStack_244 = fVar58;
																				ThrowNullReferenceException();
																			}
																			UVar76 = UnityEngine_Transform.InverseTransformPoint(pUVar15,UVar76);
																			pUVar15 = UnityEngine_Component.get_transform(pWVar2);
																			UVar74 = UnityEngine_Transform.get_rotation(pUVar15);
																			UVar74 = UnityEngine_Quaternion.Inverse(UVar74);
																			fVar65 = UVar74.w;
																			fVar60 = UVar74.z;
																			fVar66 = UVar74.y;
																			fVar62 = UVar74.x;
																			fStack_274 = UVar76.x;
																			fStack_248 = UVar76.y;
																			fStack_244 = UVar76.z;
																			UVar74 = UnityEngine_Transform.get_rotation(pUVar16);
																			fVar69 = fStack_24c;
																			fVar67 = UVar74.w;
																			fVar64 = UVar74.z;
																			fVar59 = UVar74.y;
																			fVar61 = UVar74.x;
																			fVar72 = (fVar62 * fVar59 + fVar65 * fVar64 + fVar60 * fVar67) - fVar66 * fVar61;
																			fVar70 = (fVar66 * fVar64 + fVar65 * fVar61 + fVar62 * fVar67) - fVar60 * fVar59;
																			fVar68 = (fVar60 * fVar61 + fVar65 * fVar59 + fVar66 * fVar67) - fVar62 * fVar64;
																			fVar62 = ((fVar65 * fVar67 - fVar62 * fVar61) - fVar66 * fVar59) - fVar60 * fVar64;
																			if (pIStack_d0._0_1_ == false) {
																				pIStack_138 = 0x0;
																				auStack_140 = (undefined1  [8])0x0;
																				value_07.y = fStack_248;
																				value_07.x = fStack_274;
																				value_07.z = fStack_244;
																				System_Nullable<Vector3>.ctor(auStack_140,value_07,  Method_System_Nullable<Vector3>__ctor__);
																				pIStack_c8 = pIStack_138;
																				pIStack_d0 = auStack_140;
																				fStack_2dc = fVar72;
																				fStack_2d8 = fVar68;
																				fStack_2d4 = fVar70;
																				fVar55 = fVar62;
																			}
																			else {
																				lVar37 = func_0x02600adc(float___TypeInfo,3);
																				if (lVar37 == 0) {
																					fStack_244 = fVar58;
																					ThrowNullReferenceException();
																				}
																				if (*(int *)(lVar37 + 0x18) == 0) {
																					fStack_244 = fVar58;
																					ThrowIndexOutOfRangeException();
																				}
																				*(float *)(lVar37 + 0x20) = fVar69;
																				UVar76 = System_Nullable<Vector3>.get_Value(&pIStack_d0, 

																										Method_System_Nullable<Vector3>_get_Value__);
																				if ((System_Math_TypeInfo._2).cctor_finished == 0) {
																					func_0x02600b6c();
																				}
																				uVar47 = *(ulong *)(lVar37 + 0x18);
																				uVar40 = (uint)uVar47;
																				fVar69 = fStack_274 - UVar76.x;
																				fVar61 = fStack_248 - UVar76.y;
																				fVar66 = fStack_244 - UVar76.z;
																				fVar61 = SQRT(fVar66 * fVar66 + fVar69 * fVar69 + fVar61 * fVar61) * 1000.0;
																				fVar69 = (float)NEON_fminnm(ABS(fVar55 * fVar62 + fStack_2dc * fVar72 + fStack_2d4 * fVar70 + fStack_2d8 * fVar68), 0x3f800000);
																				fVar62 = 0.0;
																				*(float *)(lVar37 + 0x24) = fVar61;
																				if (fVar69 <= 0.999999) {
																					fVar69 = (float)func_0x05699b20();
																					fVar62 = (fVar69 + fVar69) * 57.29578;
																				}
																				if (uVar40 < 3) {
																					fStack_244 = fVar58;
																					ThrowIndexOutOfRangeException();
																				}
																				fVar69 = *(float *)(lVar37 + 0x20);
																				*(float *)(lVar37 + 0x28) = fVar62;
																				if (1 < (int)uVar40) {
																					if (fVar61 <= fVar69) {
																						fVar61 = fVar69;
																					}
																					fVar69 = fVar61;
																					lVar49 = (uVar47 & 0xffffffff) - 2;
																					if (lVar49 != 0) {
																						pfVar52 = (float *)(lVar37 + 0x28);
																						do {
																							fVar62 = *pfVar52;
																							if (*pfVar52 <= fVar69) {
																								fVar62 = fVar69;
																							}
																							fVar69 = fVar62;
																							lVar49 = lVar49 + -1;
																							pfVar52 = pfVar52 + 1;
																						} while (lVar49 != 0);
																					}
																				}
																			}
																			fStack_24c = fVar69;
																			lVar37 = func_0x02600adc(System_ValueTuple<Vector3,_Vector3>___TypeInfo,3);
																			pIStack_138 = 0x0;
																			auStack_140 = (undefined1  [8])0x0;
																			uStack_130._0_4_ = 0.0;
																			uStack_130._4_4_ = 0.0;
																			System_ValueTuple<Vector3,_Vector3>.ctor(auStack_140, (UnityEngine_Vector3_o)ZEXT412(0x3d8f5c29), UnityEngine_Vector3. zeroVector,  Method_System_ValueTuple<Vector3,_Vector3>__ctor__);
																			pIStack_1f8 = pIStack_138;
																			pIStack_200 = auStack_140;
																			fStack_1f0 = (float)uStack_130;
																			fStack_1ec = uStack_130._4_4_;
																			*(undefined8 *)(lVar37 + 0x30) = uStack_130;
																			*(Il2CppObject **)(lVar37 + 0x28) = pIStack_138;
																			*(undefined1 (*) [8])(lVar37 + 0x20) = auStack_140;
																			pIStack_178 = 0x0;
																			auStack_180 = (undefined1  [8])0x0;
																			uStack_170._0_4_ = 0.0;
																			uStack_170._4_4_ = 0.0;
																			System_ValueTuple<Vector3,_Vector3>.ctor(auStack_180, (UnityEngine_Vector3_o) (ZEXT812(0x3d23d70abd4ccccd) << 0x20), (UnityEngine_Vector3_o)ZEXT412(0x420c0000),  Method_System_ValueTuple<Vector3,_Vector3>__ctor__);
																			pIStack_218 = pIStack_178;
																			pIStack_220 = auStack_180;
																			fStack_210 = (float)uStack_170;
																			fStack_20c = uStack_170._4_4_;
																			*(undefined8 *)(lVar37 + 0x48) = uStack_170;
																			*(Il2CppObject **)(lVar37 + 0x40) = pIStack_178;
																			*(undefined1 (*) [8])(lVar37 + 0x38) = auStack_180;
																			auStack_1c0 = (undefined1  [8])0x0;
																			pIStack_1b8 = 0x0;
																			uStack_1b0._0_4_ = 0.0;
																			uStack_1b0._4_4_ = 0.0;
																			item1.y = fStack_294;
																			item1.x = -0.04;
																			item1.z = -0.05;
																			item2.z = -40.0;
																			item2.x = -20.0;
																			item2.y = 50.0;
																			System_ValueTuple<Vector3,_Vector3>.ctor(auStack_1c0, item1,item2,  Method_System_ValueTuple<Vector3,_Vector3>__ctor__);
																			pIStack_238 = pIStack_1b8;
																			pIStack_240 = auStack_1c0;
																			fStack_230 = (float)uStack_1b0;
																			fStack_22c = uStack_1b0._4_4_;
																			uVar40 = (uint)*(ulong *)(lVar37 + 0x18);
																			*(undefined8 *)(lVar37 + 0x60) = uStack_1b0;
																			*(Il2CppObject **)(lVar37 + 0x58) = pIStack_1b8;
																			*(undefined1 (*) [8])(lVar37 + 0x50) = auStack_1c0;
																			if (0 < (int)uVar40) {
																				fVar69 = fStack_27c * fVar57;
																				fVar62 = fStack_280 * (float)lStack_2a8;
																				fVar61 = fStack_27c * fVar73;
																				fStack_274 = (fStack_27c * (float)lStack_2a8 + pSStack_2a0._0_4_ * fVar71 + fStack_280 * fVar57) - fStack_278 * fVar73;
																				fStack_27c = (fStack_280 * fVar73 + pSStack_2a0._0_4_ * (float)lStack_2a8 + fStack_278 * fVar57) - fStack_27c * fVar71;
																				uVar47 = 0;
																				fStack_280 = ((pSStack_2a0._0_4_ * fVar57 - fStack_280 * fVar71) - fVar61) - fStack_278 * (float)lStack_2a8;
																				uVar48 = *(ulong *)(lVar37 + 0x18) & 0xffffffff;
																				fStack_278 = (fStack_278 * fVar71 + pSStack_2a0._0_4_ * fVar73 + fVar69) - fVar62;
																				do {
																					fStack_244 = fVar58;
																					lVar49 = lVar37 + uVar47 * 0x18;
																					fStack_248 = *(float *)(lVar49 + 0x20);
																					fVar73 = *(float *)(lVar49 + 0x24);
																					fVar57 = *(float *)(lVar49 + 0x28);
																					fVar58 = *(float *)(lVar49 + 0x2c);
																					fVar71 = *(float *)(lVar49 + 0x30);
																					fVar69 = *(float *)(lVar49 + 0x34);
																					pUVar15 = UnityEngine_Component.get_transform(pWVar2);
																					pUVar20 = UnityEngine_Component.get_transform(pWVar2);
																					UVar76 = UnityEngine_Transform.get_position(pUVar20);
																					euler_03.x = fVar58 * 0.017453292;
																					euler_03.y = fVar71 * 0.017453292;
																					euler_03.z = fVar69 * 0.017453292;
																					UVar74 = UnityEngine_Quaternion.Internal_FromEulerRad(euler_03);
																					fVar69 = fStack_244;
																					fVar61 = UVar74.w;
																					fVar62 = UVar74.z;
																					fVar71 = UVar74.y;
																					fVar58 = UVar74.x;
																					rotation_02.w = ((fStack_264 * fVar61 - fStack_250 * fVar58) - fStack_254 * fVar71) - pWStack_260._0_4_ * fVar62;
																					rotation_02.z = (fStack_250 * fVar71 + fStack_264 * fVar62 + pWStack_260._0_4_ * fVar61) - fStack_254 * fVar58;
																					rotation_02.y = (pWStack_260._0_4_ * fVar58 + fStack_264 * fVar71 + fStack_254 * fVar61) - fStack_250 * fVar62;
																					rotation_02.x = (fStack_254 * fVar62 + fStack_264 * fVar58 + fStack_250 * fVar61) - pWStack_260._0_4_ * fVar71;
																					position_02.y = fVar73 + UVar76.y;
																					position_02.x = fStack_248 + UVar76.x;
																					position_02.z = fVar57 + UVar76.z;
																					UnityEngine_Transform.SetPositionAndRotation(pUVar15,position_02,rotation_02);
																					if ((Wardraft_Dev_HandHoldRuntimeSelfTest_TypeInfo._2). cctor_finished == 0) {
																						func_0x02600b6c();
																					}
																					Wardraft_Dev_HandHoldRuntimeSelfTest.<RunAll>g__Step_12_2(&pSStack_c0);
																					lVar49 = func_0x02600adc(float___TypeInfo,3);
																					*(float *)(lVar49 + 0x20) = fVar69;
																					pUVar15 = UnityEngine_GameObject.get_transform(pUVar23);
																					UVar76 = UnityEngine_Transform.get_position(pUVar16);
																					UVar76 = UnityEngine_Transform.InverseTransformPoint(pUVar15,UVar76);
																					if ((System_Math_TypeInfo._2).cctor_finished == 0) {
																						func_0x02600b6c();
																					}
																					fVar69 = UVar76.x - fStack_268;
																					fVar58 = UVar76.y - fStack_26c;
																					fVar71 = UVar76.z - fStack_270;
																					*(float *)(lVar49 + 0x24) = SQRT(fVar71 * fVar71 + fVar69 * fVar69 + fVar58 * fVar58) * 1000.0;
																					pUVar15 = UnityEngine_GameObject.get_transform(pUVar23);
																					UVar74 = UnityEngine_Transform.get_rotation(pUVar15);
																					UVar74 = UnityEngine_Quaternion.Inverse(UVar74);
																					fVar61 = UVar74.w;
																					fVar57 = UVar74.z;
																					fVar71 = UVar74.y;
																					fVar69 = UVar74.x;
																					UVar74 = UnityEngine_Transform.get_rotation(pUVar16);
																					fVar66 = UVar74.w;
																					fVar62 = UVar74.z;
																					fVar73 = UVar74.y;
																					fVar58 = UVar74.x;
																					fVar69 = (float)NEON_fminnm(ABS(fStack_280 * (((fVar61 * fVar66 - fVar69 * fVar58) - fVar71 * fVar73) - fVar57 * fVar62) + fStack_27c * ((fVar69 * fVar73 + fVar61 * fVar62 + fVar57 * fVar66) - fVar71 * fVar58) + fStack_274 * ((fVar71 * fVar62 + fVar61 * fVar58 + fVar69 * fVar66) - fVar57 * fVar73) + fStack_278 * ((fVar57 * fVar58 + fVar61 * fVar73 + fVar71 * fVar66) - fVar69 * fVar62)),0x3f800000);
																					fVar71 = 0.0;
																					if (fVar69 <= 0.999999) {
																						fVar69 = (float)func_0x05699b20();
																						fVar71 = (fVar69 + fVar69) * 57.29578;
																					}
																					uVar40 = (uint)*(ulong *)(lVar49 + 0x18);
																					fVar58 = *(float *)(lVar49 + 0x20);
																					*(float *)(lVar49 + 0x28) = fVar71;
																					if (1 < (int)uVar40) {
																						lVar50 = (*(ulong *)(lVar49 + 0x18) & 0xffffffff) - 1;
																						pfVar52 = (float *)(lVar49 + 0x24);
																						do {
																							fVar69 = *pfVar52;
																							if (*pfVar52 <= fVar58) {
																								fVar69 = fVar58;
																							}
																							fVar58 = fVar69;
																							lVar50 = lVar50 + -1;
																							pfVar52 = pfVar52 + 1;
																						} while (lVar50 != 0);
																					}
																					uVar48 = (ulong)*(uint *)(lVar37 + 0x18);
																					uVar47 = uVar47 + 1;
																					fVar69 = fStack_24c;
																				} while ((long)uVar47 < (long)(int)*(uint *)(lVar37 + 0x18));
																			}
																			if ((Wardraft_Dev_HandHoldRuntimeSelfTest_TypeInfo._2). cctor_finished == 0) {
																				func_0x02600b6c();
																			}
																			pSVar27 = Wardraft_Dev_HandHoldRuntimeSelfTest_TypeInfo. static_fields.HeldProp;
																			System_Reflection_PropertyInfo.SetValue(pSVar27,pWVar2,null);
																			Wardraft_Dev_HandHoldRuntimeSelfTest.<RunAll>g__Step_12_2(&pSStack_c0);
																			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
																				func_0x02600b6c();
																			}
																			UnityEngine_Object.DestroyImmediate(pUVar23);
																			uVar42 = uVar42 + 1;
																			uVar47 = (ulong)*(uint *)(lVar36 + 0x18);
																		} while ((long)uVar42 < (long)(int)*(uint *)(lVar36 + 0x18));
																	}
																	auStack_140._0_4_ = (float)uStack_290;
																	pIVar19 =  func_0x02600b74(float_TypeInfo,auStack_140);
																	pSVar38 = System_String.Format("{0}: the in-game hand sits exactly in the fitted hold ({1:F2} mm off)",pSVar33, pIVar19);
																	if ((Wardraft_Dev_HandHoldRuntimeSelfTest_TypeInfo._2). cctor_finished == 0) {
																		func_0x02600b6c();
																	}
																	Wardraft_Dev_HandHoldRuntimeSelfTest.<RunAll>g__Check_12_0((float)uStack_290 < 0.5,pSVar38,&pSStack_c0);
																	auStack_180._0_4_ = fVar69;
																	pIVar19 =  func_0x02600b74(float_TypeInfo,auStack_180);
																	pSVar38 = System_String.Format("{0}: picked up lying 3 different ways, always the same hold in the hand (worst {1:F2} mm / deg): no flips",pSVar33, pIVar19);
																	Wardraft_Dev_HandHoldRuntimeSelfTest.<RunAll>g__Check_12_0(fVar69 < 0.5,pSVar38,&pSStack_c0);
																	auStack_1c0._0_4_ = fVar58;
																	pIVar19 =  func_0x02600b74(float_TypeInfo,auStack_1c0);
																	pSVar33 = System_String.Format("{0}: visible hand stays locked on the item while the controller moves 7 cm / turns 65 deg (worst {1:F2} mm / deg)",pSVar33, pIVar19);
																	Wardraft_Dev_HandHoldRuntimeSelfTest.<RunAll>g__Check_12_0(fVar58 < 0.5,pSVar33,&pSStack_c0);
																	uVar42 = (ulong)*(uint *)(lVar25 + 0x18);
																	uVar51 = uVar51 + 1;
																} while ((long)uVar51 < (long)(int)*(uint *)(lVar25 + 0x18));
															}
															uVar51 = (ulong)*(uint *)(lVar21 + 0x18);
															uVar54 = uVar54 + 1;
														} while ((long)uVar54 < (long)(int)*(uint *)(lVar21 + 0x18));
													}
													if (pWStack_a8 != null) {
														Wardraft_Dev_HandPoseFit_Hands.Destroy(pWStack_a8);
														if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
															func_0x02600b6c();
														}
														UnityEngine_Object.DestroyImmediate(__this_00);
														UnityEngine_Object.DestroyImmediate(__this_01);
														pSVar13 = pSStack_c0;
														pSVar26 = "ALL PASSED";
														if ((int)uStack_b8 != 0) {
															auStack_140._0_4_ = (int)uStack_b8;
															pIVar19 = func_0x02600b74(int_TypeInfo,auStack_140);
															pSVar26 = System_String.Format("{0} FAILED",pIVar19);
														}
														if (pSVar13 != null) {
															System_Text_StringBuilder.AppendLine(pSVar13,pSVar26);
															iVar12 = (int)uStack_b8;
															if ((Wardraft_Dev_HandHoldRuntimeSelfTest_TypeInfo._2).cctor_finished == 0) {
																func_0x02600b6c();
															}
															if ((Wardraft_Dev_HandHoldRuntimeSelfTest_TypeInfo._2).cctor_finished == 0) {
																func_0x02600b6c();
															}
															Wardraft_Dev_HandHoldRuntimeSelfTest. _Failures_k__BackingField = iVar12;
															if (pSStack_c0 != null) {
																pSVar26 =  (*(pSStack_c0.klass.vtable)._3_ToString.methodPtr) (pSStack_c0, (pSStack_c0.klass.vtable)._3_ToString.method);
																if ((Wardraft_Dev_HandHoldRuntimeSelfTest_TypeInfo._2).cctor_finished == 0) {
																	func_0x02600b6c();
																}
																Wardraft_Dev_HandHoldRuntimeSelfTest. _LastReport_k__BackingField = pSVar26;
																func_0x026009b8(Wardraft_Dev_HandHoldRuntimeSelfTest_TypeInfo. static_fields,pSVar26);
																if ((Wardraft_Dev_HandHoldRuntimeSelfTest_TypeInfo._2).cctor_finished == 0) {
																	func_0x02600b6c();
																}
																return Wardraft_Dev_HandHoldRuntimeSelfTest. _LastReport_k__BackingField;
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

	public void .ctor()
	{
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
		Wardraft_Dev_HandHoldRuntimeSelfTest_StaticFields *pWVar4;

		Wardraft_Dev_HandHoldRuntimeSelfTest._LastReport_k__BackingField = "";
		pWVar4 = Wardraft_Dev_HandHoldRuntimeSelfTest_TypeInfo.static_fields;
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
	internal static void <RunAll>g__Check|12_0(bool ok, string what, ref HandHoldRuntimeSelfTest.<>c__DisplayClass12_0 )
	{
		System_String_o **ppSVar1;
		System_String_o *value;
		System_Text_StringBuilder_o *this;

		ppSVar1 = &"  PASS  ";
		if ((param_1 & 1) == 0) {
			ppSVar1 = &"  FAIL  ";
		}
		this = *param_3;
		value = System_String.Concat(*ppSVar1,param_2);
		if (this != null) {
			System_Text_StringBuilder.AppendLine(this,value);
			if ((param_1 & 1) == 0) {
				*(int *)(param_3 + 1) = *(int *)(param_3 + 1) + 1;
			}
			return;
		}
		ThrowNullReferenceException();
	}

	[CompilerGenerated]
	internal static void <RunAll>g__Step|12_1(ref HandHoldRuntimeSelfTest.<>c__DisplayClass12_0 )
	{
		long lVar1;
		undefined1 auVar2 [12];
		bool bVar3;
		System_Reflection_MethodInfo_o *this;
		Wardraft_Player_PlayerModelRig_o *__this_00;
		UnityEngine_Transform_o *__this_01;
		MethodInfo *pMVar4;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *in_x5;
		bool *pbVar5;
		System_Action_o *pSVar6;
		UnityEngine_Transform_o *pUVar7;
		Wardraft_Player_ArmIK_o *pWVar8;
		UnityEngine_Transform_o *pUVar9;
		float fVar10;
		float fVar11;
		float fVar12;
		float fVar13;
		float fVar17;
		float fVar18;
		float fVar19;
		float fVar20;
		float fVar21;
		float fVar22;
		float fVar23;
		float fVar24;
		UnityEngine_Vector3_o UVar25;
		UnityEngine_Vector3_o UVar26;
		UnityEngine_Vector3_o UVar27;
		UnityEngine_Vector3_o value;
		UnityEngine_Quaternion_o UVar28;
		UnityEngine_Quaternion_o rotation;
		UnityEngine_Quaternion_o value_00;
		UnityEngine_Quaternion_o value_01;
		UnityEngine_Quaternion_o bodyRot;
		UnityEngine_Quaternion_o bodyRot_00;
		UnityEngine_Quaternion_o b;
		Wardraft_Player_PlayerModelRig_HandTargetOverride_o WStack_110;
		Wardraft_Player_PlayerModelRig_HandTargetOverride_o WStack_e0;
		Wardraft_Player_PlayerModelRig_HandTargetOverride_o WStack_b0;
		float fVar14;
		float fVar15;
		float fVar16;

		if ((Wardraft_Dev_HandHoldRuntimeSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		this = Wardraft_Dev_HandHoldRuntimeSelfTest.LateUpdateMethod;
		if (this == null) {
		LAB_02994208:
			ThrowNullReferenceException();
		}
		System_Reflection_MethodBase.Invoke(this,*(Il2CppObject **)(param_1 + 0x10), 0x0);
		if ((*(long *)(param_1 + 0x18) == 0) || (__this_00 = *(Wardraft_Player_PlayerModelRig_o **)(*(long *)(param_1 + 0x18) + 0x10), __this_00 == null)) goto LAB_02994208;
		pMVar4 = 0x0;
		if ((__this_00.initialized == false) && (Wardraft_Player_PlayerModelRig.Init(__this_00,pMVar4), __this_00.initialized == false)) {
			return;
		}
		pUVar7 = __this_00.headSource;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar3 = UnityEngine_Object.op_Inequality(pUVar7,null);
		lVar1 = 0xd8;
		if (!bVar3) {
			lVar1 = 0x20;
		}
		pUVar7 = *(UnityEngine_Transform_o **)((long)&__this_00.klass + lVar1);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar3 = UnityEngine_Object.op_Equality(pUVar7,null);
		if (bVar3) {
			return;
		}
		fVar23 = __this_00.yaw;
		pMVar4 = extraout_x1_00;
		if ((Wardraft_Player_PlayerModelRig_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			pMVar4 = extraout_x1_01;
		}
		fVar23 = Wardraft_Player_PlayerModelRig.HeadYaw(pUVar7,fVar23,pMVar4);
		if (__this_00.yawInitialized == false) {
			__this_00.yaw = fVar23;
			__this_00.yawInitialized = true;
		}
		fVar10 = __this_00.yaw - fVar23;
		fVar10 = fVar10 + (float)(int)(fVar10 / 360.0) * -360.0;
		fVar11 = __this_00.maxTorsoTwist;
		if (fVar10 < 0.0) {
			fVar10 = 0.0;
		}
		fVar15 = fVar10 + -360.0;
		if (fVar10 <= 180.0) {
			fVar15 = fVar10;
		}
		if (fVar11 < ABS(fVar15)) {
			if (fVar15 < 0.0) {
				fVar11 = -fVar11;
			}
			__this_00.yaw = fVar23 + fVar11;
		}
		pUVar9 = __this_00.headSource;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar3 = UnityEngine_Object.op_Inequality(pUVar9,null);
		if (bVar3) {
			if ((Wardraft_Player_PlayerModelRig_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pbVar5 = &Wardraft_Player_PlayerModelRig.LocalDiving;
		}
		else {
			pbVar5 = &__this_00.RemoteDiving;
		}
		fVar23 = 0.0;
		if (*pbVar5 != false) {
			fVar23 = 1.0;
		}
		__this_00.diveBlend = fVar23;
		if (fVar23 <= 0.0) {
			__this_00.diveRotInit = false;
		}
		else {
			if (pUVar7 == null) goto LAB_02baae3c;
			UVar28 = UnityEngine_Transform.get_rotation(pUVar7);
			(__this_00.diveRot).x = UVar28.x;
			(__this_00.diveRot).y = UVar28.y;
			(__this_00.diveRot).z = UVar28.z;
			(__this_00.diveRot).w = UVar28.w;
			__this_00.diveRotInit = true;
		}
		if (__this_00.torsoBone != null) {
			UnityEngine_Transform.set_localRotation(__this_00.torsoBone,__this_00.torsoBindLocal);
			if (__this_00.neckBone != null) {
				UnityEngine_Transform.set_localRotation(__this_00.neckBone,__this_00.neckBindLocal);
				if (__this_00.headBone != null) {
					UnityEngine_Transform.set_localRotation(__this_00.headBone,__this_00.headBindLocal);
					if (__this_00.leftArm != null) {
						Wardraft_Player_ArmIK.ResetToBind(__this_00.leftArm);
						if (__this_00.rightArm != null) {
							Wardraft_Player_ArmIK.ResetToBind(__this_00.rightArm);
							auVar2._4_8_ = 0;
							auVar2._0_4_ = __this_00.yaw * 0.017453292;
							UVar28 = UnityEngine_Quaternion.Internal_FromEulerRad((UnityEngine_Vector3_o)(auVar2 << 0x20));
							fVar16 = UVar28.w;
							fVar15 = UVar28.z;
							fVar11 = UVar28.y;
							fVar23 = UVar28.x;
							fVar10 = __this_00.diveBlend;
							if (0.0 < fVar10) {
								UVar28 = UnityEngine_Quaternion.Slerp(UVar28,__this_00.diveRot, fVar10 * fVar10 * (3.0 - (fVar10 + fVar10)));
								fVar16 = UVar28.w;
								fVar15 = UVar28.z;
								fVar11 = UVar28.y;
								fVar23 = UVar28.x;
							}
							(__this_00._BodyRotation_k__BackingField).x = fVar23;
							(__this_00._BodyRotation_k__BackingField).y = fVar11;
							(__this_00._BodyRotation_k__BackingField).z = fVar15;
							(__this_00._BodyRotation_k__BackingField).w = fVar16;
							if (pUVar7 != null) {
								UVar25 = UnityEngine_Transform.TransformPoint(pUVar7,(__this_00.headBoneOffset).x,(__this_00.headBoneOffset).y,(__this_00.headBoneOffset).z);
								pUVar9 = UnityEngine_Component.get_transform(__this_00);
								if (pUVar9 != null) {
									UVar28.y = fVar11;
									UVar28.x = fVar23;
									UVar28.w = fVar16;
									UVar28.z = fVar15;
									UnityEngine_Transform.set_rotation(pUVar9,UVar28);
									pUVar9 = UnityEngine_Component.get_transform(__this_00);
									__this_01 = UnityEngine_Component.get_transform(__this_00);
									if (__this_01 != null) {
										UVar26 = UnityEngine_Transform.TransformVector(__this_01,(__this_00.headBoneBindModelPos).x, (__this_00.headBoneBindModelPos).y, (__this_00.headBoneBindModelPos).z);
										if (pUVar9 != null) {
											UVar27.z = UVar25.z - UVar26.z;
											UVar27.y = UVar25.y - UVar26.y;
											UVar27.x = UVar25.x - UVar26.x;
											UnityEngine_Transform.set_position(pUVar9,UVar27);
											UVar28 = UnityEngine_Transform.get_rotation(pUVar7);
											fVar19 = UVar28.w;
											fVar17 = UVar28.z;
											fVar13 = UVar28.y;
											fVar10 = UVar28.x;
											rotation.y = fVar11;
											rotation.x = fVar23;
											rotation.w = fVar16;
											rotation.z = fVar15;
											UVar28 = UnityEngine_Quaternion.Inverse(rotation);
											fVar20 = UVar28.w;
											fVar18 = UVar28.z;
											fVar14 = UVar28.y;
											fVar12 = UVar28.x;
											pUVar9 = __this_00.neckBone;
											b.y = (fVar17 * fVar12 + fVar19 * fVar14 + fVar13 * fVar20) - fVar10 * fVar18;
											b.x = (fVar13 * fVar18 + fVar19 * fVar12 + fVar10 * fVar20) - fVar17 * fVar14;
											b.w = ((fVar19 * fVar20 - fVar10 * fVar12) - fVar13 * fVar14) - fVar17 * fVar18;
											b.z = (fVar10 * fVar14 + fVar19 * fVar18 + fVar17 * fVar20) - fVar13 * fVar12;
											UVar28 = UnityEngine_Quaternion.Slerp(UnityEngine_Quaternion. identityQuaternion,b,__this_00.neckShare);
											fVar14 = UVar28.w;
											fVar13 = UVar28.z;
											fVar12 = UVar28.y;
											fVar10 = UVar28.x;
											if (pUVar9 != null) {
												fVar17 = (__this_00.neckBindModel).x;
												fVar18 = (__this_00.neckBindModel).w;
												fVar20 = (__this_00.neckBindModel).z;
												fVar21 = (__this_00.neckBindModel).y;
												fVar19 = (fVar11 * fVar20 + fVar16 * fVar17 + fVar23 * fVar18) - fVar15 * fVar21;
												fVar22 = (fVar15 * fVar17 + fVar16 * fVar21 + fVar11 * fVar18) - fVar23 * fVar20;
												fVar24 = (fVar23 * fVar21 + fVar16 * fVar20 + fVar15 * fVar18) - fVar11 * fVar17;
												fVar17 = ((fVar16 * fVar18 - fVar23 * fVar17) - fVar11 * fVar21) - fVar15 * fVar20;
												value_00.w = ((fVar14 * fVar17 - fVar10 * fVar19) - fVar12 * fVar22) - fVar13 * fVar24;
												value_00.z = (fVar10 * fVar22 + fVar14 * fVar24 + fVar13 * fVar17) - fVar12 * fVar19;
												value_00.y = (fVar13 * fVar19 + fVar14 * fVar22 + fVar12 * fVar17) - fVar10 * fVar24;
												value_00.x = (fVar12 * fVar24 + fVar14 * fVar19 + fVar10 * fVar17) - fVar13 * fVar22;
												UnityEngine_Transform.set_rotation(pUVar9,value_00);
												pUVar9 = UnityEngine_Component.get_transform(__this_00);
												if (pUVar9 != null) {
													UVar26 = UnityEngine_Transform.get_position(pUVar9);
													if (__this_00.headBone != null) {
														UVar27 = UnityEngine_Transform.get_position(__this_00.headBone);
														value.z = UVar26.z + (UVar25.z - UVar27.z);
														value.x = UVar26.x + (UVar25.x - UVar27.x);
														value.y = UVar26.y + (UVar25.y - UVar27.y);
														UnityEngine_Transform.set_position(pUVar9,value);
														pUVar9 = __this_00.headBone;
														UVar28 = UnityEngine_Transform.get_rotation(pUVar7);
														fVar14 = UVar28.w;
														fVar13 = UVar28.z;
														fVar12 = UVar28.y;
														fVar10 = UVar28.x;
														if (pUVar9 != null) {
															fVar17 = (__this_00.headBindModel).w;
															fVar18 = (__this_00.headBindModel).x;
															fVar19 = (__this_00.headBindModel).y;
															fVar20 = (__this_00.headBindModel).z;
															value_01.w = ((fVar14 * fVar17 - fVar10 * fVar18) - fVar12 * fVar19) - fVar13 * fVar20;
															value_01.z = (fVar10 * fVar19 + fVar14 * fVar20 + fVar13 * fVar17) - fVar12 * fVar18;
															value_01.y = (fVar13 * fVar18 + fVar14 * fVar19 + fVar12 * fVar17) - fVar10 * fVar20;
															value_01.x = (fVar12 * fVar20 + fVar14 * fVar18 + fVar10 * fVar17) - fVar13 * fVar19;
															UnityEngine_Transform.set_rotation(pUVar9,value_01);
															pWVar8 = __this_00.rightArm;
															pUVar7 = __this_00.rightSource;
															if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
																func_0x02600b6c();
															}
															bVar3 = UnityEngine_Object.op_Inequality(pUVar7, 0x0);
															WStack_e0._24_8_ = *(undefined8 *)&(__this_00.rightOverride).localPosition.z;
															WStack_e0.localPosition.x = (__this_00.rightOverride).localPosition.x;
															WStack_e0.localPosition.y = (__this_00.rightOverride).localPosition.y;
															WStack_e0._40_8_ = *(undefined8 *)&(__this_00.rightOverride).localRotation.w;
															WStack_e0.localRotation.y = (__this_00.rightOverride).localRotation.y;
															WStack_e0.localRotation.z = (__this_00.rightOverride).localRotation.z;
															WStack_e0.reference = (__this_00.rightOverride).reference;
															WStack_e0.active = (__this_00.rightOverride).active;
															WStack_e0._1_7_ = *(undefined7 *)&(__this_00.rightOverride).field_0x1;
															lVar1 = 0xe8;
															if (!bVar3) {
																lVar1 = 0x30;
															}
															bodyRot.y = fVar11;
															bodyRot.x = fVar23;
															bodyRot.w = fVar16;
															bodyRot.z = fVar15;
															WStack_b0._0_8_ = WStack_e0._0_8_;
															WStack_b0.reference = WStack_e0.reference;
															WStack_b0.localPosition._0_8_ = WStack_e0.localPosition._0_8_;
															WStack_b0._24_8_ = WStack_e0._24_8_;
															WStack_b0.localRotation._4_8_ = WStack_e0.localRotation._4_8_;
															WStack_b0._40_8_ = WStack_e0._40_8_;
															Wardraft_Player_PlayerModelRig.SolveArm(__this_00,pWVar8, *(UnityEngine_Transform_o **) ((long)&__this_00.klass + lVar1),&WStack_e0,false,bodyRot, in_x5);
															pWVar8 = __this_00.leftArm;
															pUVar7 = __this_00.leftSource;
															if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
																func_0x02600b6c();
															}
															bVar3 = UnityEngine_Object.op_Inequality(pUVar7, 0x0);
															WStack_110._24_8_ = *(undefined8 *)&(__this_00.leftOverride).localPosition.z;
															WStack_110.localPosition.x = (__this_00.leftOverride).localPosition.x;
															WStack_110.localPosition.y = (__this_00.leftOverride).localPosition.y;
															WStack_110._40_8_ = *(undefined8 *)&(__this_00.leftOverride).localRotation.w;
															WStack_110.localRotation.y = (__this_00.leftOverride).localRotation.y;
															WStack_110.localRotation.z = (__this_00.leftOverride).localRotation.z;
															WStack_110.reference = (__this_00.leftOverride).reference;
															WStack_110.active = (__this_00.leftOverride).active;
															WStack_110._1_7_ = *(undefined7 *)&(__this_00.leftOverride).field_0x1;
															lVar1 = 0xe0;
															if (!bVar3) {
																lVar1 = 0x28;
															}
															bodyRot_00.y = fVar11;
															bodyRot_00.x = fVar23;
															bodyRot_00.w = fVar16;
															bodyRot_00.z = fVar15;
															Wardraft_Player_PlayerModelRig.SolveArm(__this_00,pWVar8, *(UnityEngine_Transform_o **) ((long)&__this_00.klass + lVar1),&WStack_110,true, bodyRot_00,in_x5);
															if (__this_00.leftFingers != null) {
																Wardraft_Player_FingerCurl.Apply(__this_00.leftFingers,-1.0,__this_00.emptyOpenPose, __this_00.emptyFistPose);
																if (__this_00.rightFingers != null) {
																	Wardraft_Player_FingerCurl.Apply(__this_00.rightFingers,-1.0,__this_00.emptyOpenPose, __this_00.emptyFistPose);
																	pSVar6 = __this_00.Solved;
																	if (pSVar6 == null) {
																		return;
																	}
																	(*(code *)pSVar6.invoke_impl)(pSVar6.method_code,pSVar6.method);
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
		LAB_02baae3c:
		ThrowNullReferenceException();
	}

	[CompilerGenerated]
	internal static void <RunAll>g__Step|12_2(ref HandHoldRuntimeSelfTest.<>c__DisplayClass12_0 )
	{
		long lVar1;
		undefined1 auVar2 [12];
		bool bVar3;
		System_Reflection_MethodInfo_o *this;
		Wardraft_Player_PlayerModelRig_o *__this_00;
		UnityEngine_Transform_o *__this_01;
		MethodInfo *pMVar4;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *in_x5;
		bool *pbVar5;
		System_Action_o *pSVar6;
		UnityEngine_Transform_o *pUVar7;
		Wardraft_Player_ArmIK_o *pWVar8;
		UnityEngine_Transform_o *pUVar9;
		float fVar10;
		float fVar11;
		float fVar12;
		float fVar13;
		float fVar17;
		float fVar18;
		float fVar19;
		float fVar20;
		float fVar21;
		float fVar22;
		float fVar23;
		float fVar24;
		UnityEngine_Vector3_o UVar25;
		UnityEngine_Vector3_o UVar26;
		UnityEngine_Vector3_o UVar27;
		UnityEngine_Vector3_o value;
		UnityEngine_Quaternion_o UVar28;
		UnityEngine_Quaternion_o rotation;
		UnityEngine_Quaternion_o value_00;
		UnityEngine_Quaternion_o value_01;
		UnityEngine_Quaternion_o bodyRot;
		UnityEngine_Quaternion_o bodyRot_00;
		UnityEngine_Quaternion_o b;
		Wardraft_Player_PlayerModelRig_HandTargetOverride_o WStack_110;
		Wardraft_Player_PlayerModelRig_HandTargetOverride_o WStack_e0;
		Wardraft_Player_PlayerModelRig_HandTargetOverride_o WStack_b0;
		float fVar14;
		float fVar15;
		float fVar16;

		if ((Wardraft_Dev_HandHoldRuntimeSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		this = Wardraft_Dev_HandHoldRuntimeSelfTest.LateUpdateMethod;
		if (this == null) {
		LAB_02994500:
			ThrowNullReferenceException();
		}
		System_Reflection_MethodBase.Invoke(this,*(Il2CppObject **)(param_1 + 0x10), 0x0);
		if ((*(long *)(param_1 + 0x18) == 0) || (__this_00 = *(Wardraft_Player_PlayerModelRig_o **)(*(long *)(param_1 + 0x18) + 0x10), __this_00 == null)) goto LAB_02994500;
		pMVar4 = 0x0;
		if ((__this_00.initialized == false) && (Wardraft_Player_PlayerModelRig.Init(__this_00,pMVar4), __this_00.initialized == false)) {
			return;
		}
		pUVar7 = __this_00.headSource;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar3 = UnityEngine_Object.op_Inequality(pUVar7,null);
		lVar1 = 0xd8;
		if (!bVar3) {
			lVar1 = 0x20;
		}
		pUVar7 = *(UnityEngine_Transform_o **)((long)&__this_00.klass + lVar1);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar3 = UnityEngine_Object.op_Equality(pUVar7,null);
		if (bVar3) {
			return;
		}
		fVar23 = __this_00.yaw;
		pMVar4 = extraout_x1_00;
		if ((Wardraft_Player_PlayerModelRig_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			pMVar4 = extraout_x1_01;
		}
		fVar23 = Wardraft_Player_PlayerModelRig.HeadYaw(pUVar7,fVar23,pMVar4);
		if (__this_00.yawInitialized == false) {
			__this_00.yaw = fVar23;
			__this_00.yawInitialized = true;
		}
		fVar10 = __this_00.yaw - fVar23;
		fVar10 = fVar10 + (float)(int)(fVar10 / 360.0) * -360.0;
		fVar11 = __this_00.maxTorsoTwist;
		if (fVar10 < 0.0) {
			fVar10 = 0.0;
		}
		fVar15 = fVar10 + -360.0;
		if (fVar10 <= 180.0) {
			fVar15 = fVar10;
		}
		if (fVar11 < ABS(fVar15)) {
			if (fVar15 < 0.0) {
				fVar11 = -fVar11;
			}
			__this_00.yaw = fVar23 + fVar11;
		}
		pUVar9 = __this_00.headSource;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar3 = UnityEngine_Object.op_Inequality(pUVar9,null);
		if (bVar3) {
			if ((Wardraft_Player_PlayerModelRig_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pbVar5 = &Wardraft_Player_PlayerModelRig.LocalDiving;
		}
		else {
			pbVar5 = &__this_00.RemoteDiving;
		}
		fVar23 = 0.0;
		if (*pbVar5 != false) {
			fVar23 = 1.0;
		}
		__this_00.diveBlend = fVar23;
		if (fVar23 <= 0.0) {
			__this_00.diveRotInit = false;
		}
		else {
			if (pUVar7 == null) goto LAB_02baae3c;
			UVar28 = UnityEngine_Transform.get_rotation(pUVar7);
			(__this_00.diveRot).x = UVar28.x;
			(__this_00.diveRot).y = UVar28.y;
			(__this_00.diveRot).z = UVar28.z;
			(__this_00.diveRot).w = UVar28.w;
			__this_00.diveRotInit = true;
		}
		if (__this_00.torsoBone != null) {
			UnityEngine_Transform.set_localRotation(__this_00.torsoBone,__this_00.torsoBindLocal);
			if (__this_00.neckBone != null) {
				UnityEngine_Transform.set_localRotation(__this_00.neckBone,__this_00.neckBindLocal);
				if (__this_00.headBone != null) {
					UnityEngine_Transform.set_localRotation(__this_00.headBone,__this_00.headBindLocal);
					if (__this_00.leftArm != null) {
						Wardraft_Player_ArmIK.ResetToBind(__this_00.leftArm);
						if (__this_00.rightArm != null) {
							Wardraft_Player_ArmIK.ResetToBind(__this_00.rightArm);
							auVar2._4_8_ = 0;
							auVar2._0_4_ = __this_00.yaw * 0.017453292;
							UVar28 = UnityEngine_Quaternion.Internal_FromEulerRad((UnityEngine_Vector3_o)(auVar2 << 0x20));
							fVar16 = UVar28.w;
							fVar15 = UVar28.z;
							fVar11 = UVar28.y;
							fVar23 = UVar28.x;
							fVar10 = __this_00.diveBlend;
							if (0.0 < fVar10) {
								UVar28 = UnityEngine_Quaternion.Slerp(UVar28,__this_00.diveRot, fVar10 * fVar10 * (3.0 - (fVar10 + fVar10)));
								fVar16 = UVar28.w;
								fVar15 = UVar28.z;
								fVar11 = UVar28.y;
								fVar23 = UVar28.x;
							}
							(__this_00._BodyRotation_k__BackingField).x = fVar23;
							(__this_00._BodyRotation_k__BackingField).y = fVar11;
							(__this_00._BodyRotation_k__BackingField).z = fVar15;
							(__this_00._BodyRotation_k__BackingField).w = fVar16;
							if (pUVar7 != null) {
								UVar25 = UnityEngine_Transform.TransformPoint(pUVar7,(__this_00.headBoneOffset).x,(__this_00.headBoneOffset).y,(__this_00.headBoneOffset).z);
								pUVar9 = UnityEngine_Component.get_transform(__this_00);
								if (pUVar9 != null) {
									UVar28.y = fVar11;
									UVar28.x = fVar23;
									UVar28.w = fVar16;
									UVar28.z = fVar15;
									UnityEngine_Transform.set_rotation(pUVar9,UVar28);
									pUVar9 = UnityEngine_Component.get_transform(__this_00);
									__this_01 = UnityEngine_Component.get_transform(__this_00);
									if (__this_01 != null) {
										UVar26 = UnityEngine_Transform.TransformVector(__this_01,(__this_00.headBoneBindModelPos).x, (__this_00.headBoneBindModelPos).y, (__this_00.headBoneBindModelPos).z);
										if (pUVar9 != null) {
											UVar27.z = UVar25.z - UVar26.z;
											UVar27.y = UVar25.y - UVar26.y;
											UVar27.x = UVar25.x - UVar26.x;
											UnityEngine_Transform.set_position(pUVar9,UVar27);
											UVar28 = UnityEngine_Transform.get_rotation(pUVar7);
											fVar19 = UVar28.w;
											fVar17 = UVar28.z;
											fVar13 = UVar28.y;
											fVar10 = UVar28.x;
											rotation.y = fVar11;
											rotation.x = fVar23;
											rotation.w = fVar16;
											rotation.z = fVar15;
											UVar28 = UnityEngine_Quaternion.Inverse(rotation);
											fVar20 = UVar28.w;
											fVar18 = UVar28.z;
											fVar14 = UVar28.y;
											fVar12 = UVar28.x;
											pUVar9 = __this_00.neckBone;
											b.y = (fVar17 * fVar12 + fVar19 * fVar14 + fVar13 * fVar20) - fVar10 * fVar18;
											b.x = (fVar13 * fVar18 + fVar19 * fVar12 + fVar10 * fVar20) - fVar17 * fVar14;
											b.w = ((fVar19 * fVar20 - fVar10 * fVar12) - fVar13 * fVar14) - fVar17 * fVar18;
											b.z = (fVar10 * fVar14 + fVar19 * fVar18 + fVar17 * fVar20) - fVar13 * fVar12;
											UVar28 = UnityEngine_Quaternion.Slerp(UnityEngine_Quaternion. identityQuaternion,b,__this_00.neckShare);
											fVar14 = UVar28.w;
											fVar13 = UVar28.z;
											fVar12 = UVar28.y;
											fVar10 = UVar28.x;
											if (pUVar9 != null) {
												fVar17 = (__this_00.neckBindModel).x;
												fVar18 = (__this_00.neckBindModel).w;
												fVar20 = (__this_00.neckBindModel).z;
												fVar21 = (__this_00.neckBindModel).y;
												fVar19 = (fVar11 * fVar20 + fVar16 * fVar17 + fVar23 * fVar18) - fVar15 * fVar21;
												fVar22 = (fVar15 * fVar17 + fVar16 * fVar21 + fVar11 * fVar18) - fVar23 * fVar20;
												fVar24 = (fVar23 * fVar21 + fVar16 * fVar20 + fVar15 * fVar18) - fVar11 * fVar17;
												fVar17 = ((fVar16 * fVar18 - fVar23 * fVar17) - fVar11 * fVar21) - fVar15 * fVar20;
												value_00.w = ((fVar14 * fVar17 - fVar10 * fVar19) - fVar12 * fVar22) - fVar13 * fVar24;
												value_00.z = (fVar10 * fVar22 + fVar14 * fVar24 + fVar13 * fVar17) - fVar12 * fVar19;
												value_00.y = (fVar13 * fVar19 + fVar14 * fVar22 + fVar12 * fVar17) - fVar10 * fVar24;
												value_00.x = (fVar12 * fVar24 + fVar14 * fVar19 + fVar10 * fVar17) - fVar13 * fVar22;
												UnityEngine_Transform.set_rotation(pUVar9,value_00);
												pUVar9 = UnityEngine_Component.get_transform(__this_00);
												if (pUVar9 != null) {
													UVar26 = UnityEngine_Transform.get_position(pUVar9);
													if (__this_00.headBone != null) {
														UVar27 = UnityEngine_Transform.get_position(__this_00.headBone);
														value.z = UVar26.z + (UVar25.z - UVar27.z);
														value.x = UVar26.x + (UVar25.x - UVar27.x);
														value.y = UVar26.y + (UVar25.y - UVar27.y);
														UnityEngine_Transform.set_position(pUVar9,value);
														pUVar9 = __this_00.headBone;
														UVar28 = UnityEngine_Transform.get_rotation(pUVar7);
														fVar14 = UVar28.w;
														fVar13 = UVar28.z;
														fVar12 = UVar28.y;
														fVar10 = UVar28.x;
														if (pUVar9 != null) {
															fVar17 = (__this_00.headBindModel).w;
															fVar18 = (__this_00.headBindModel).x;
															fVar19 = (__this_00.headBindModel).y;
															fVar20 = (__this_00.headBindModel).z;
															value_01.w = ((fVar14 * fVar17 - fVar10 * fVar18) - fVar12 * fVar19) - fVar13 * fVar20;
															value_01.z = (fVar10 * fVar19 + fVar14 * fVar20 + fVar13 * fVar17) - fVar12 * fVar18;
															value_01.y = (fVar13 * fVar18 + fVar14 * fVar19 + fVar12 * fVar17) - fVar10 * fVar20;
															value_01.x = (fVar12 * fVar20 + fVar14 * fVar18 + fVar10 * fVar17) - fVar13 * fVar19;
															UnityEngine_Transform.set_rotation(pUVar9,value_01);
															pWVar8 = __this_00.rightArm;
															pUVar7 = __this_00.rightSource;
															if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
																func_0x02600b6c();
															}
															bVar3 = UnityEngine_Object.op_Inequality(pUVar7, 0x0);
															WStack_e0._24_8_ = *(undefined8 *)&(__this_00.rightOverride).localPosition.z;
															WStack_e0.localPosition.x = (__this_00.rightOverride).localPosition.x;
															WStack_e0.localPosition.y = (__this_00.rightOverride).localPosition.y;
															WStack_e0._40_8_ = *(undefined8 *)&(__this_00.rightOverride).localRotation.w;
															WStack_e0.localRotation.y = (__this_00.rightOverride).localRotation.y;
															WStack_e0.localRotation.z = (__this_00.rightOverride).localRotation.z;
															WStack_e0.reference = (__this_00.rightOverride).reference;
															WStack_e0.active = (__this_00.rightOverride).active;
															WStack_e0._1_7_ = *(undefined7 *)&(__this_00.rightOverride).field_0x1;
															lVar1 = 0xe8;
															if (!bVar3) {
																lVar1 = 0x30;
															}
															bodyRot.y = fVar11;
															bodyRot.x = fVar23;
															bodyRot.w = fVar16;
															bodyRot.z = fVar15;
															WStack_b0._0_8_ = WStack_e0._0_8_;
															WStack_b0.reference = WStack_e0.reference;
															WStack_b0.localPosition._0_8_ = WStack_e0.localPosition._0_8_;
															WStack_b0._24_8_ = WStack_e0._24_8_;
															WStack_b0.localRotation._4_8_ = WStack_e0.localRotation._4_8_;
															WStack_b0._40_8_ = WStack_e0._40_8_;
															Wardraft_Player_PlayerModelRig.SolveArm(__this_00,pWVar8, *(UnityEngine_Transform_o **) ((long)&__this_00.klass + lVar1),&WStack_e0,false,bodyRot, in_x5);
															pWVar8 = __this_00.leftArm;
															pUVar7 = __this_00.leftSource;
															if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
																func_0x02600b6c();
															}
															bVar3 = UnityEngine_Object.op_Inequality(pUVar7, 0x0);
															WStack_110._24_8_ = *(undefined8 *)&(__this_00.leftOverride).localPosition.z;
															WStack_110.localPosition.x = (__this_00.leftOverride).localPosition.x;
															WStack_110.localPosition.y = (__this_00.leftOverride).localPosition.y;
															WStack_110._40_8_ = *(undefined8 *)&(__this_00.leftOverride).localRotation.w;
															WStack_110.localRotation.y = (__this_00.leftOverride).localRotation.y;
															WStack_110.localRotation.z = (__this_00.leftOverride).localRotation.z;
															WStack_110.reference = (__this_00.leftOverride).reference;
															WStack_110.active = (__this_00.leftOverride).active;
															WStack_110._1_7_ = *(undefined7 *)&(__this_00.leftOverride).field_0x1;
															lVar1 = 0xe0;
															if (!bVar3) {
																lVar1 = 0x28;
															}
															bodyRot_00.y = fVar11;
															bodyRot_00.x = fVar23;
															bodyRot_00.w = fVar16;
															bodyRot_00.z = fVar15;
															Wardraft_Player_PlayerModelRig.SolveArm(__this_00,pWVar8, *(UnityEngine_Transform_o **) ((long)&__this_00.klass + lVar1),&WStack_110,true, bodyRot_00,in_x5);
															if (__this_00.leftFingers != null) {
																Wardraft_Player_FingerCurl.Apply(__this_00.leftFingers,-1.0,__this_00.emptyOpenPose, __this_00.emptyFistPose);
																if (__this_00.rightFingers != null) {
																	Wardraft_Player_FingerCurl.Apply(__this_00.rightFingers,-1.0,__this_00.emptyOpenPose, __this_00.emptyFistPose);
																	pSVar6 = __this_00.Solved;
																	if (pSVar6 == null) {
																		return;
																	}
																	(*(code *)pSVar6.invoke_impl)(pSVar6.method_code,pSVar6.method);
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
		LAB_02baae3c:
		ThrowNullReferenceException();
	}
}

