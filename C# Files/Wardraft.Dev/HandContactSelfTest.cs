// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
[CompilerGenerated]
private struct HandContactSelfTest.<>c__DisplayClass14_0 // TypeDefIndex: 1021
{
	// Fields
	public int fails; // 0x0
	public StringBuilder report; // 0x8
}

// Namespace: 
[CompilerGenerated]
private struct HandContactSelfTest.<>c__DisplayClass14_1 // TypeDefIndex: 1022
{
	// Fields
	public HandGrabPoint hp; // 0x0
}

// Namespace: 
[CompilerGenerated]
private struct HandContactSelfTest.<>c__DisplayClass14_2 // TypeDefIndex: 1023
{
	// Fields
	public bool info; // 0x0
}

// Namespace: 
[CompilerGenerated]
private struct HandContactSelfTest.<>c__DisplayClass14_3 // TypeDefIndex: 1024
{
	// Fields
	public string hand; // 0x0
}

// Namespace: Wardraft.Dev
public class HandContactSelfTest : MonoBehaviour // TypeDefIndex: 1025
{
	// Fields
	private static readonly string[] InfoOnly; // 0x0
	[CompilerGenerated]
	private static string <LastReport>k__BackingField; // 0x8
	[CompilerGenerated]
	private static int <Failures>k__BackingField; // 0x10
	private static readonly FieldInfo PulledRotationField; // 0x18
	private static readonly FieldInfo TriggerField; // 0x20

	// Properties
	public static string LastReport { get; set; }
	public static int Failures { get; set; }

	// Methods

	public static bool IsInfoOnly(string key, string point)
	{
		int iVar1;
		System_String_o *value;
		System_String_array *array;

		if ((Wardraft_Dev_HandContactSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		array = Wardraft_Dev_HandContactSelfTest.InfoOnly;
		value = System_String.Concat(key,"/",point);
		iVar1 = System_Array.IndexOf<object>(array,value, Method_System_Array_IndexOf<string>__);
		return (bool)((byte)~(byte)((uint)iVar1 >> 0x18) >> 7);
	}

	[CompilerGenerated]
	public static string get_LastReport()
	{
		if ((Wardraft_Dev_HandContactSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_HandContactSelfTest._LastReport_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_LastReport(string value)
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		System_String_o **ppSVar4;
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_HandContactSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_HandContactSelfTest_TypeInfo,method);
		}
		ppSVar4 = &Wardraft_Dev_HandContactSelfTest._LastReport_k__BackingField;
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
		if ((Wardraft_Dev_HandContactSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_HandContactSelfTest._Failures_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_Failures(int value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_HandContactSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_HandContactSelfTest_TypeInfo,method);
		}
		Wardraft_Dev_HandContactSelfTest._Failures_k__BackingField = value;
		return;
	}

	[ContextMenu("Run Test")]
	public void Run()
	{
		System_String_o *pSVar1;
		undefined8 *puVar2;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		undefined8 uVar3;
		undefined8 extraout_x1_01;
		undefined8 extraout_x1_02;
		long lVar4;
		ulong uVar5;
		int *piVar6;
		UnityEngine_ILogger_o *pUVar7;

		if ((Wardraft_Dev_HandContactSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			method = extraout_x1_00;
		}
		pSVar1 = Wardraft_Dev_HandContactSelfTest.RunAll(0x0,method);
		if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Debug_TypeInfo);
		}
		uVar3 = 0;
		if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			uVar3 = extraout_x1_02;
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

	public static string RunAll(string only)
	{
		bool bVar1;
		int iVar2;
		System_Text_StringBuilder_o *this;
		Wardraft_Network_Items_ItemPrefabLibrary_o *__this_00;
		UnityEngine_GameObject_o *playerPrefab;
		Wardraft_Dev_HandPoseFit_Hands_o *__this_01;
		Wardraft_Dev_HandPoseFit_Hands_o *__this_02;
		UnityEngine_Object_o *__this_03;
		UnityEngine_Transform_o *pUVar3;
		UnityEngine_Object_o *pUVar4;
		System_String_o *pSVar5;
		Il2CppObject *arg0;
		System_String_o **ppSVar6;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *method_00;
		MethodInfo *extraout_x1_02;
		MethodInfo *extraout_x1_03;
		MethodInfo *pMVar7;
		MethodInfo *in_x5;
		Wardraft_Network_Items_ItemPrefabLibrary_Entry_array *pWVar8;
		int iVar9;
		int index;
		int iStack_64;

		this = func_0x02600c80(System_Text_StringBuilder_TypeInfo,method);
		System_Text_StringBuilder.ctor(this,"[HandContactSelfTest] per digit: gap = skin to the item surface (mm), sink = deepest inside (mm). touch <= 4, sink <= 2\n");
		__this_00 = Wardraft_Network_Items_ItemPrefabLibrary.Get();
		playerPrefab =  UnityEngine_Resources.Load<object>("PhotonVR/Player", Method_UnityEngine_Resources_Load<GameObject>__);
		pMVar7 = extraout_x1_00;
		if ((Wardraft_Dev_HandPoseFit_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_HandPoseFit_TypeInfo);
			pMVar7 = extraout_x1_01;
		}
		__this_01 = Wardraft_Dev_HandPoseFit.CreateHands(playerPrefab,pMVar7);
		__this_02 = Wardraft_Dev_HandPoseFit.CreateHands(playerPrefab,method_00);
		__this_03 = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
		UnityEngine_GameObject.ctor(__this_03,"__ContactTestItems");
		if (__this_03 != null) {
			UnityEngine_Object.set_hideFlags(__this_03,0x34);
			UnityEngine_GameObject.SetActive(__this_03,false);
			pUVar3 = UnityEngine_GameObject.get_transform(__this_03);
			if (pUVar3 != null) {
				UnityEngine_Transform.set_position(pUVar3,(UnityEngine_Vector3_o)ZEXT812(0x4348000000000000));
				pWVar8 = __this_00.items;
				if (pWVar8 != null) {
					index = 0;
					iVar9 = 0;
					do {
						if ((int)pWVar8.Length <= index) {
							if ((__this_01 != null) && (Wardraft_Dev_HandPoseFit_Hands.Destroy(__this_01), __this_02 != null)) {
								Wardraft_Dev_HandPoseFit_Hands.Destroy(__this_02);
								if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								UnityEngine_Object.DestroyImmediate(__this_03);
								pSVar5 = "ALL PASSED";
								if (iVar9 != 0) {
									iStack_64 = iVar9;
									arg0 = func_0x02600b74(int_TypeInfo,&iStack_64);
									pSVar5 = System_String.Format("{0} FAILED",arg0);
								}
								if (this != null) {
									System_Text_StringBuilder.AppendLine(this,pSVar5);
									if ((Wardraft_Dev_HandContactSelfTest_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									if ((Wardraft_Dev_HandContactSelfTest_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									Wardraft_Dev_HandContactSelfTest._Failures_k__BackingField = iVar9;
									pSVar5 =  (*(this.klass.vtable)._3_ToString.methodPtr) (this,(this.klass.vtable)._3_ToString.method);
									if ((Wardraft_Dev_HandContactSelfTest_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									ppSVar6 = &Wardraft_Dev_HandContactSelfTest. _LastReport_k__BackingField;
									*ppSVar6 = pSVar5;
									func_0x026009b8(ppSVar6,pSVar5);
									if ((Wardraft_Dev_HandContactSelfTest_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									if ((Wardraft_Dev_HandContactSelfTest_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									System_IO_File.WriteAllText("Logs/handcontact.txt", Wardraft_Dev_HandContactSelfTest. _LastReport_k__BackingField);
									if ((Wardraft_Dev_HandContactSelfTest_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									if ((Wardraft_Dev_HandContactSelfTest_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									return Wardraft_Dev_HandContactSelfTest. _LastReport_k__BackingField;
								}
							}
							goto LAB_02986840;
						}
						pUVar4 =  Wardraft_Network_Items_ItemPrefabLibrary.Prefab(__this_00,index);
						pSVar5 = Wardraft_Network_Items_ItemPrefabLibrary.Key(__this_00,index);
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar1 = UnityEngine_Object.op_Equality(pUVar4,null);
						if ((!bVar1) && ((only == 0x0 || (bVar1 = System_String.op_Inequality(pSVar5,only), !bVar1)))) {
							if ((Wardraft_Dev_HandPoseFitSelfTest_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							iVar2 = System_Array.IndexOf<object>( Wardraft_Dev_HandPoseFitSelfTest.Fitted, pSVar5, Method_System_Array_IndexOf<string>__);
							if (-1 < iVar2) {
								pUVar3 = UnityEngine_GameObject.get_transform(__this_03);
								if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								pUVar4 =  UnityEngine_Object.Instantiate<object>(pUVar4,pUVar3,  Method_UnityEngine_Object_Instantiate<GameObject>__);
								pUVar3 = UnityEngine_GameObject.get_transform(pUVar4);
								UnityEngine_Transform.set_localPosition(pUVar3,UnityEngine_Vector3.zeroVector);
								pUVar3 = UnityEngine_GameObject.get_transform(pUVar4);
								UnityEngine_Transform.set_localRotation(pUVar3,UnityEngine_Quaternion.identityQuaternion);
								pMVar7 = extraout_x1_02;
								if ((Wardraft_Dev_HandPoseFit_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
									pMVar7 = extraout_x1_03;
								}
								Wardraft_Dev_HandPoseFit.SeatGripMag(pUVar4,pMVar7);
								if ((Wardraft_Dev_HandContactSelfTest_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								iVar2 = Wardraft_Dev_HandContactSelfTest.CheckItem(pUVar4,pSVar5,__this_01,__this_02, this,in_x5);
								iVar9 = iVar2 + iVar9;
								if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								UnityEngine_Object.DestroyImmediate(pUVar4);
							}
						}
						pWVar8 = __this_00.items;
						index = index + 1;
					} while (pWVar8 != null);
				}
				ThrowNullReferenceException();
			}
		}
		LAB_02986840:
		ThrowNullReferenceException();
	}

	private static int CheckItem(GameObject inst, string key, HandPoseFit.Hands hands, HandPoseFit.Hands mainHands, StringBuilder report)
	{
		System_String_o **ppSVar1;
		System_String_o **ppSVar2;
		byte bVar3;
		char cVar4;
		ushort uVar5;
		ushort uVar6;
		ushort uVar7;
		System_Nullable_Vector3__o along;
		System_Text_StringBuilder_o *pSVar8;
		bool bVar9;
		bool bVar10;
		bool bVar11;
		bool bVar12;
		float kind;
		int iVar13;
		System_Object_array *pSVar14;
		UnityEngine_Object_o *pUVar15;
		System_Reflection_FieldInfo_o *pSVar16;
		UnityEngine_Transform_o *pUVar17;
		UnityEngine_Vector3_StaticFields *pUVar18;
		long lVar19;
		System_String_o *pSVar20;
		Wardraft_Dev_HandPoseFit_o *pWVar21;
		VirtualInvokeData *pVVar22;
		System_Collections_Generic_Dictionary_TKey__TValue__o *pSVar23;
		Il2CppObject *pIVar24;
		System_String_o *pSVar25;
		System_Object_array *pSVar26;
		long lVar27;
		Wardraft_Dev_HandPoseFit_o *this;
		undefined8 uVar28;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		System_Boolean_array *pSVar29;
		MethodInfo *method_00;
		uint uVar30;
		ulong uVar31;
		ulong uVar32;
		Wardraft_Dev_HandPoseFit_c *pWVar33;
		int *piVar34;
		Wardraft_Interaction_HandPose_o *x;
		System_String_array *array;
		UnityEngine_Object_o *pUVar35;
		UnityEngine_Transform_o *__this_00;
		ulong uVar36;
		Wardraft_Interaction_HandGrabPoint_o *pWVar37;
		MethodInfo *pMVar38;
		float fVar39;
		float fVar40;
		float fVar42;
		float fVar44;
		float fVar45;
		float fVar47;
		float fVar48;
		float fVar49;
		UnityEngine_Vector3_o UVar50;
		UnityEngine_Vector3_o UVar51;
		UnityEngine_Vector3_o value;
		UnityEngine_Quaternion_o value_00;
		UnityEngine_Quaternion_o UVar52;
		Wardraft_Dev_HandContact_Result_o WVar53;
		undefined1 auStack_120 [4];
		float fStack_11c;
		System_String_o *pSStack_118;
		float fStack_f4;
		float fStack_e4;
		System_String_o *pSStack_c8;
		MethodInfo aMStack_c0 [8];
		Wardraft_Interaction_HandGrabPoint_o *pWStack_b8;
		ulong uStack_b0;
		System_Text_StringBuilder_o *pSStack_a8;
		float fVar41;
		float fVar43;
		float fVar46;

		pWStack_b8 = 0x0;
		uStack_b0 = 0;
		pSStack_c8 = 0x0;
		pSStack_a8 = report;
		func_0x026009b8(&pSStack_a8,report);
		uStack_b0 = uStack_b0 & 0xffffffff00000000;
		if ((inst != null) && (pSVar14 = UnityEngine_GameObject.GetComponentsInChildren<object>(inst,true,  Method_UnityEngine_GameObject_GetComponentsInChildren<HandGrabPoint>__), pSVar14 != null)) {
			if (pSVar14.Length == 0) {
				uStack_b0._0_4_ = 0;
			}
			else {
				if (pSStack_a8 == null) goto LAB_02988e38;
				System_Text_StringBuilder.AppendLine(pSStack_a8,key);
				pUVar15 =  UnityEngine_GameObject.GetComponentInChildren<object>(inst,true,  Method_UnityEngine_GameObject_GetComponentInChildren<GunTriggerVisual>__);
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Object_TypeInfo);
				}
				bVar9 = UnityEngine_Object.op_Inequality(pUVar15,null);
				__this_00 = 0x0;
				if (bVar9) {
					if ((Wardraft_Dev_HandContactSelfTest_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pSVar16 = Wardraft_Dev_HandContactSelfTest.TriggerField;
					if (pSVar16 == null) goto LAB_02988e38;
					pUVar17 =  (*(pSVar16.klass.vtable)._25_unknown.methodPtr) (pSVar16,pUVar15,(pSVar16.klass.vtable)._25_unknown.method);
					__this_00 = pUVar17;
					if (pUVar17 != null) {
						bVar3 = (UnityEngine_Transform_TypeInfo._2).naturalAligment;
						if (((pUVar17.klass._2).naturalAligment < bVar3) || ((pUVar17.klass._2).typeHierarchy[(ulong)bVar3 - 1] != UnityEngine_Transform_TypeInfo)) goto LAB_02988e48;
					}
				}
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar9 = UnityEngine_Object.op_Inequality(pUVar15,null);
				if (bVar9) {
					if ((Wardraft_Dev_HandContactSelfTest_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pSVar16 = Wardraft_Dev_HandContactSelfTest.PulledRotationField;
					if ((pSVar16 == null) || (pUVar17 =  (*(pSVar16.klass.vtable)._25_unknown.methodPtr) (pSVar16,pUVar15,(pSVar16.klass.vtable)._25_unknown.method), pUVar17 == null)) goto LAB_02988e38;
					if ((pUVar17.klass._1).element_class != (UnityEngine_Vector3_TypeInfo._1).element_class)
					{
		LAB_02988e48:
						ThrowInvalidCastException(pUVar17);
					}
					pUVar18 = (UnityEngine_Vector3_StaticFields *)func_0x02600b78();
				}
				else {
					pUVar18 = UnityEngine_Vector3_TypeInfo.static_fields;
				}
				fVar47 = (pUVar18.zeroVector).x;
				fVar48 = (pUVar18.zeroVector).y;
				fVar49 = (pUVar18.zeroVector).z;
				lVar19 = func_0x02600adc(bool___TypeInfo,2);
				if (lVar19 == 0) goto LAB_02988e38;
				uVar30 = (uint)*(ulong *)(lVar19 + 0x18);
				if (uVar30 < 2) {
		LAB_02988e34:
					ThrowIndexOutOfRangeException();
				}
				*(undefined1 *)(lVar19 + 0x21) = 1;
				if (0 < (int)uVar30) {
					uVar36 = 0;
					uVar31 = *(ulong *)(lVar19 + 0x18) & 0xffffffff;
					do {
						if ((uVar31 <= uVar36) || ((int)pSVar14.Length == 0)) goto LAB_02988e34;
						cVar4 = *(char *)(lVar19 + 0x20 + uVar36);
						pWVar37 = pSVar14[0];
						if ((Wardraft_Dev_HandPoseFit_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar9 = cVar4 != '\0';
						pMVar38 = (ulong)bVar9;
						Wardraft_Dev_HandPoseFit.Pose(hands,pWVar37,bVar9,0.0,(System_Nullable_Vector3__o)ZEXT816(0),method);
						Wardraft_Dev_HandPoseFit.MeasureThickness(hands,bVar9,pMVar38);
						uVar31 = (ulong)*(uint *)(lVar19 + 0x18);
						uVar36 = uVar36 + 1;
					} while ((long)uVar36 < (long)(int)*(uint *)(lVar19 + 0x18));
				}
				pUVar15 =  UnityEngine_GameObject.GetComponent<object>(inst, Method_UnityEngine_GameObject_GetComponent<Grabbable>__);
				if (0 < (int)pSVar14.Length) {
					uVar36 = 0;
					uVar31 = pSVar14.Length & 0xffffffff;
					do {
						if (uVar31 <= uVar36) goto LAB_02988e34;
						pWStack_b8 = pSVar14[uVar36];
						func_0x026009b8(&pWStack_b8);
						if (pWStack_b8 == null) goto LAB_02988e38;
						x = pWStack_b8.pose;
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar9 = UnityEngine_Object.op_Equality(x,null);
						pWVar37 = pWStack_b8;
						if (!bVar9) {
							pMVar38 = extraout_x1;
							if ((Wardraft_Dev_HandPoseFit_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
								pMVar38 = extraout_x1_00;
							}
							kind = (float)Wardraft_Dev_HandPoseFit.KindOf(pWVar37,pMVar38);
							if ((Wardraft_Dev_HandContactSelfTest_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c(Wardraft_Dev_HandContactSelfTest_TypeInfo);
							}
							if (pWStack_b8 == null) goto LAB_02988e38;
							array = Wardraft_Dev_HandContactSelfTest.InfoOnly;
							pSVar20 = UnityEngine_Object.get_name(pWStack_b8);
							pMVar38 = 0x0;
							pSVar20 = System_String.Concat(key,"/",pSVar20);
							iVar13 = System_Array.IndexOf<object>(array,pSVar20, Method_System_Array_IndexOf<string>__);
							aMStack_c0[0] = (MethodInfo)((byte)~(byte)((uint)iVar13 >> 0x18) >> 7);
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							bVar9 = UnityEngine_Object.op_Inequality(pUVar15,null);
							if (bVar9) {
								if (pUVar15 == null) goto LAB_02988e38;
								pUVar35 = pUVar15[1].m_CachedPtr;
								if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								bVar9 = UnityEngine_Object.op_Inequality(pUVar35,null);
								if (!bVar9) goto LAB_02987d48;
								if (pWStack_b8 == null) goto LAB_02988e38;
								pUVar17 = UnityEngine_Component.get_transform(pWStack_b8);
								pUVar35 = pUVar15[1].monitor;
								if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c(UnityEngine_Object_TypeInfo);
								}
								bVar9 = UnityEngine_Object.op_Equality(pUVar17,pUVar35);
							}
							else {
		LAB_02987d48:
								bVar9 = false;
							}
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							bVar10 = UnityEngine_Object.op_Inequality(pUVar15,null);
							if (bVar10) {
								if (pUVar15 == null) goto LAB_02988e38;
								pUVar35 = pUVar15[1].m_CachedPtr;
								if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								bVar10 = UnityEngine_Object.op_Inequality(pUVar35,null);
								if (!bVar10) goto LAB_02987de4;
								if (pWStack_b8 == null) goto LAB_02988e38;
								pUVar17 = UnityEngine_Component.get_transform(pWStack_b8);
								pUVar35 = pUVar15[1].m_CachedPtr;
								if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c(UnityEngine_Object_TypeInfo);
								}
								bVar10 = UnityEngine_Object.op_Equality(pUVar17,pUVar35);
							}
							else {
		LAB_02987de4:
								bVar10 = false;
							}
							lVar19 = func_0x02600adc(bool___TypeInfo,2);
							if (lVar19 == 0) goto LAB_02988e38;
							uVar30 = (uint)*(ulong *)(lVar19 + 0x18);
							if (uVar30 < 2) goto LAB_02988e34;
							*(undefined1 *)(lVar19 + 0x21) = 1;
							if (0 < (int)uVar30) {
								uVar31 = 0;
								uVar32 = *(ulong *)(lVar19 + 0x18) & 0xffffffff;
								do {
									if (uVar32 <= uVar31) goto LAB_02988e34;
									bVar3 = *(byte *)(lVar19 + uVar31 + 0x20);
									if (((bVar9 & bVar3) == 0) && ((bVar10 & bVar3 == 0) == 0)) {
										ppSVar1 = &"L";
										if (bVar3 == 0) {
											ppSVar1 = &"R";
										}
										pSStack_c8 = *ppSVar1;
										func_0x026009b8(&pSStack_c8);
										if (kind == 5.60519e-45) {
											if ((pUVar15 == null) || (pUVar15[1].monitor == null)) goto LAB_02988e38;
											pWVar37 =  UnityEngine_Component.GetComponent<object>(pUVar15[1].monitor,  Method_UnityEngine_Component_GetComponent<HandGrabPoint>__);
											if ((Wardraft_Dev_HandPoseFit_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c(Wardraft_Dev_HandPoseFit_TypeInfo);
											}
											method_00 = 0x0;
											Wardraft_Dev_HandPoseFit.Pose(mainHands,pWVar37,bVar3 == 0,0.0, (System_Nullable_Vector3__o)ZEXT816(0),method);
											pWVar21 =  func_0x02600c80(Wardraft_Dev_HandPoseFit_TypeInfo);
											pMVar38 = 0x0;
											Wardraft_Dev_HandPoseFit.ctor(pWVar21,inst,0x0,method_00);
											Wardraft_Dev_HandPoseFit.AddHandMesh(pWVar21,mainHands,pMVar38);
											pWVar37 = pWStack_b8;
											if ((Wardraft_Dev_HandPoseFit_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c();
											}
											pMVar38 = 0x0;
											Wardraft_Dev_HandPoseFit.Pose(hands,pWVar37,bVar3 != 0,0.0,(System_Nullable_Vector3__o)ZEXT816(0), method);
											if ((Wardraft_Dev_HandContact_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c();
											}
											WVar53 = Wardraft_Dev_HandContact.Measure(pWVar21,hands,bVar3 != 0,4,pMVar38);
											if ((Wardraft_Dev_HandContactSelfTest_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c();
											}
											pMVar38 = &uStack_b0;
											method = aMStack_c0;
											Wardraft_Dev_HandContactSelfTest.<CheckItem>g__Log_14_0(WVar53.d,WVar53.must,"(cup on gun + shooting hand)",pMVar38,&pWStack_b8,method,&pSStack_c8);
											pWVar33 = pWVar21.klass;
											uVar5._0_1_ = (pWVar33._2).rank;
											uVar5._1_1_ = (pWVar33._2).minimumAlignment;
											uVar32 = (ulong)uVar5;
											if (uVar32 != 0) {
												piVar34 = &((pWVar33._1).interfaceOffsets).offset;
												do {
													if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar34 + -2)).interfaceType == System_IDisposable_TypeInfo) {
														pVVar22 = &(pWVar33.vtable)._0_Equals + *piVar34;
														goto LAB_0298802c;
													}
													uVar32 = uVar32 - 1;
													piVar34 = piVar34 + 4;
												} while (uVar32 != 0);
											}
											pVVar22 = (VirtualInvokeData *) func_0x025e35b8(pWVar21,System_IDisposable_TypeInfo,0);
		LAB_0298802c:
											(*pVVar22.methodPtr)(pWVar21,pVVar22.method);
										}
										else {
											if (kind == 0.0) {
												if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
													func_0x02600b6c();
												}
												bVar11 = UnityEngine_Object.op_Inequality(__this_00, 0x0);
											}
											else {
												bVar11 = false;
											}
											pUVar17 = 0x0;
											if (bVar11 != false) {
												pUVar17 = __this_00;
											}
											pWVar21 =  func_0x02600c80(Wardraft_Dev_HandPoseFit_TypeInfo);
											Wardraft_Dev_HandPoseFit.ctor(pWVar21,inst,pUVar17,pMVar38);
											pWVar37 = pWStack_b8;
											if ((Wardraft_Dev_HandPoseFit_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c();
											}
											pMVar38 = 0x0;
											Wardraft_Dev_HandPoseFit.Pose(hands,pWVar37,bVar3 != 0,0.0,(System_Nullable_Vector3__o)ZEXT816(0), method);
											if ((Wardraft_Dev_HandContact_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c();
											}
											WVar53 = Wardraft_Dev_HandContact.Measure(pWVar21,hands,bVar3 != 0,(int)kind,pMVar38);
											pSVar29 = WVar53.must;
											pSVar20 = UnityEngine_Object.get_name(pWStack_b8);
											bVar12 = System_String.op_Equality(pSVar20,"SlideGrabPoint");
											if (bVar12) {
												if ((Wardraft_Dev_HandPoseFit_TypeInfo._2).cctor_finished == 0) {
													func_0x02600b6c();
												}
												pSVar23 =  Wardraft_Dev_HandPoseFit.SlideSerrations;
												bVar12 = System_Collections_Generic_Dictionary<object,_ValueTuple<float,_float,_float,_float,_float>>.ContainsKey(pSVar23,key,  Method_System_Collections_Generic_Dictionary<string,_ValueTuple<float,_float,_float,_float,_float>>_ContainsKey__);
												if (bVar12) {
													uVar30 = (uint)pSVar29.Length;
													pSVar29[2] = true;
													pSVar29[3] = true;
												}
											}
											auStack_120 = (undefined1  [4])kind;
											pIVar24 =  func_0x02600b74(Wardraft_Dev_GrabKind_TypeInfo,auStack_120);
											pSVar20 = System_String.Format("({0})",pIVar24);
											if ((Wardraft_Dev_HandContactSelfTest_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c();
											}
											pMVar38 = &uStack_b0;
											method = aMStack_c0;
											Wardraft_Dev_HandContactSelfTest.<CheckItem>g__Log_14_0(WVar53.d,pSVar29,pSVar20,pMVar38,&pWStack_b8,method,&pSStack_c8);
											pSVar25 = UnityEngine_Object.get_name(pWStack_b8);
											pSVar20 = 0x0;
											bVar12 = System_String.op_Equality(pSVar25,"SlideGrabPoint");
											if (bVar12) {
												if ((Wardraft_Dev_HandPoseFit_TypeInfo._2).cctor_finished == 0) {
													func_0x02600b6c();
												}
												pSVar23 =  Wardraft_Dev_HandPoseFit.SlideSerrations;
												pSVar20 =  Method_System_Collections_Generic_Dictionary<string,_ValueTuple<float,_float,_float,_float,_float>>_ContainsKey__;
												bVar12 = System_Collections_Generic_Dictionary<object,_ValueTuple<float,_float,_float,_float,_float>>.ContainsKey(pSVar23,key,  Method_System_Collections_Generic_Dictionary<string,_ValueTuple<float,_float,_float,_float,_float>>_ContainsKey__);
												if (bVar12) {
													pUVar17 = UnityEngine_Component.get_transform(pWStack_b8);
													pMVar38 = (ulong)(uint)kind;
													Wardraft_Dev_HandPoseFit.Evaluate(auStack_120,pWVar21,hands, bVar3 != 0,(int)kind,1.0,pUVar17,method);
													pSVar8 = pSStack_a8;
													fVar44 = fStack_f4;
													if ((4.0 < fStack_f4) && (((byte)aMStack_c0[0] & 1) == 0)) {
														uStack_b0 = CONCAT44(uStack_b0._4_4_,(int)uStack_b0 + 1);
													}
													pSVar26 = func_0x02600adc(object___TypeInfo,4);
													pSVar20 = "  {0,-4} {1} {2} pinches the rear serrations from both sides: off by {3:F1} (<= 4)";
													ppSVar1 = &"PASS";
													if (4.0 < fVar44) {
														ppSVar1 = &"FAIL";
													}
													pSVar25 = *ppSVar1;
													pSVar26[0] = pSVar25;
													func_0x026009b8(pSVar26.m_Items,pSVar25);
													pSVar25 = UnityEngine_Object.get_name(pWStack_b8);
													pSVar26[1] = pSVar25;
													func_0x026009b8(pSVar26.m_Items + 1,pSVar25);
													pSVar25 = pSStack_c8;
													pSVar26[2] = pSVar25;
													func_0x026009b8(pSVar26.m_Items + 2,pSVar25);
													auStack_120 = (undefined1  [4])fVar44;
													pIVar24 = func_0x02600b74(float_TypeInfo,auStack_120);
													pSVar26[3] = pIVar24;
													func_0x026009b8(pSVar26.m_Items + 3,pIVar24);
													pSVar25 = System_String.Format(pSVar20,pSVar26);
													pSVar20 = 0x0;
													System_Text_StringBuilder.AppendLine(pSVar8,pSVar25);
												}
											}
											if (kind == 0.0) {
												pUVar17 = UnityEngine_Component.get_transform(pWStack_b8);
												pMVar38 = 0x0;
												Wardraft_Dev_HandPoseFit.Evaluate(auStack_120,pWVar21,hands, bVar3 != 0,0,1.0,pUVar17,method);
												pSVar8 = pSStack_a8;
												fVar44 = fStack_e4;
												if ((0.0 < fStack_e4) && (((byte)aMStack_c0[0] & 1) == 0)) {
													uStack_b0 = CONCAT44(uStack_b0._4_4_,(int)uStack_b0 + 1);
												}
												pSVar26 = func_0x02600adc(object___TypeInfo,4);
												pSVar20 = "  {0,-4} {1} {2} thumb wraps the grip: deficit {3:F1} mm (tip >= 4 mm past the centre plane on the far side, <= 10 mm under the grip point)";
												ppSVar1 = &"FAIL";
												if (((byte)aMStack_c0[0] & 1) != 0) {
													ppSVar1 = &"info";
												}
												ppSVar2 = &"PASS";
												if (0.0 < fVar44) {
													ppSVar2 = ppSVar1;
												}
												pSVar25 = *ppSVar2;
												pSVar26[0] = pSVar25;
												func_0x026009b8(pSVar26.m_Items,pSVar25);
												pSVar25 = UnityEngine_Object.get_name(pWStack_b8);
												pSVar26[1] = pSVar25;
												func_0x026009b8(pSVar26.m_Items + 1,pSVar25);
												pSVar25 = pSStack_c8;
												pSVar26[2] = pSVar25;
												func_0x026009b8(pSVar26.m_Items + 2,pSVar25);
												auStack_120 = (undefined1  [4])fVar44;
												pIVar24 = func_0x02600b74(float_TypeInfo,auStack_120);
												pSVar26[3] = pIVar24;
												func_0x026009b8(pSVar26.m_Items + 3,pIVar24);
												pSVar25 = System_String.Format(pSVar20,pSVar26);
												pSVar20 = 0x0;
												System_Text_StringBuilder.AppendLine(pSVar8,pSVar25);
											}
											pWVar37 = pWStack_b8;
											if (0.0 < pWStack_b8.slideLength) {
												pUVar17 = UnityEngine_Component.get_transform(pWStack_b8);
												UVar50 = UnityEngine_Transform.get_position(pUVar17);
												pUVar17 = UnityEngine_Component.get_transform(pWStack_b8);
												UVar51 = UnityEngine_Transform.get_forward(pUVar17);
												fVar44 = pWStack_b8.slideLength;
												auStack_120 = (undefined1  [4])0x0;
												fStack_11c = 0.0;
												pSStack_118 = 0x0;
												value.x = UVar50.x + UVar51.x * fVar44;
												value.y = UVar50.y + UVar51.y * fVar44;
												value.z = UVar50.z + UVar51.z * fVar44;
												System_Nullable<Vector3>.ctor(auStack_120,value, Method_System_Nullable<Vector3>__ctor__);
												if ((Wardraft_Dev_HandPoseFit_TypeInfo._2).cctor_finished == 0) {
													func_0x02600b6c();
												}
												along.value.x = fStack_11c;
												along._0_4_ = auStack_120;
												along.value._4_8_ = pSStack_118;
												pSVar20 = pSStack_118;
												Wardraft_Dev_HandPoseFit.Pose(hands,pWVar37,bVar3 != 0,0.0,along,method);
												if ((Wardraft_Dev_HandContact_TypeInfo._2).cctor_finished == 0) {
													func_0x02600b6c();
												}
												WVar53 = Wardraft_Dev_HandContact.Measure(pWVar21,hands,bVar3 != 0,(int)kind,pSVar20);
												if ((Wardraft_Dev_HandContactSelfTest_TypeInfo._2).cctor_finished == 0) {
													func_0x02600b6c();
												}
												pMVar38 = &uStack_b0;
												method = aMStack_c0;
												pSVar20 = "(far end of the slide line)";
												Wardraft_Dev_HandContactSelfTest.<CheckItem>g__Log_14_0(WVar53.d,WVar53.must,"(far end of the slide line)",pMVar38,&pWStack_b8, method,&pSStack_c8);
											}
											if (bVar11 != false) {
												value_00 = UnityEngine_Transform.get_localRotation(__this_00);
												fVar45 = value_00.w;
												fVar42 = value_00.z;
												fVar40 = value_00.y;
												fVar44 = value_00.x;
												UVar50.y = fVar48 * 0.017453292;
												UVar50.x = fVar47 * 0.017453292;
												UVar50.z = fVar49 * 0.017453292;
												UVar52 = UnityEngine_Quaternion.Internal_FromEulerRad(UVar50);
												fVar46 = UVar52.w;
												fVar43 = UVar52.z;
												fVar41 = UVar52.y;
												fVar39 = UVar52.x;
												UVar52.x = (fVar40 * fVar43 + fVar45 * fVar39 + fVar44 * fVar46) - fVar42 * fVar41;
												UVar52.y = (fVar42 * fVar39 + fVar45 * fVar41 + fVar40 * fVar46) - fVar44 * fVar43;
												UVar52.z = (fVar44 * fVar41 + fVar45 * fVar43 + fVar42 * fVar46) - fVar40 * fVar39;
												UVar52.w = ((fVar45 * fVar46 - fVar44 * fVar39) - fVar40 * fVar41) - fVar42 * fVar43;
												UnityEngine_Transform.set_localRotation(__this_00,UVar52);
												Wardraft_Dev_HandPoseFit.SyncTrigger(pWVar21,__this_00,pSVar20);
												if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
													func_0x02600b6c();
												}
												UnityEngine_Physics.SyncTransforms();
												this =  func_0x02600c80(Wardraft_Dev_HandPoseFit_TypeInfo);
												Wardraft_Dev_HandPoseFit.ctor(this,inst,__this_00,pMVar38);
												pWVar37 = pWStack_b8;
												if ((Wardraft_Dev_HandPoseFit_TypeInfo._2).cctor_finished == 0) {
													func_0x02600b6c();
												}
												pMVar38 = 0x0;
												Wardraft_Dev_HandPoseFit.Pose(hands,pWVar37,bVar3 != 0,1.0,(System_Nullable_Vector3__o)ZEXT816(0),method);
												if ((Wardraft_Dev_HandContact_TypeInfo._2).cctor_finished == 0) {
													func_0x02600b6c();
												}
												WVar53 = Wardraft_Dev_HandContact.Measure(this,hands,bVar3 != 0,(int)kind,pMVar38);
												if ((Wardraft_Dev_HandContactSelfTest_TypeInfo._2).cctor_finished == 0) {
													func_0x02600b6c();
												}
												pMVar38 = &uStack_b0;
												method = aMStack_c0;
												Wardraft_Dev_HandContactSelfTest.<CheckItem>g__Log_14_0(WVar53.d,WVar53.must,"(trigger fully pulled)",pMVar38,&pWStack_b8, method,&pSStack_c8);
												if (this != null) {
													pWVar33 = this.klass;
													uVar6._0_1_ = (pWVar33._2).rank;
													uVar6._1_1_ = (pWVar33._2).minimumAlignment;
													uVar32 = (ulong)uVar6;
													if (uVar32 != 0) {
														piVar34 = &((pWVar33._1).interfaceOffsets).offset;
														do {
															if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar34 + -2)).interfaceType == System_IDisposable_TypeInfo) {
																pVVar22 = &(pWVar33.vtable)._0_Equals + *piVar34;
																goto LAB_02988990;
															}
															uVar32 = uVar32 - 1;
															piVar34 = piVar34 + 4;
														} while (uVar32 != 0);
													}
													pVVar22 = (VirtualInvokeData *) func_0x025e35b8(this,System_IDisposable_TypeInfo,0);
		LAB_02988990:
													(*pVVar22.methodPtr)(this,pVVar22.method);
												}
												UnityEngine_Transform.set_localRotation(__this_00,value_00);
											}
											if (pWVar21 != null) {
												pWVar33 = pWVar21.klass;
												uVar7._0_1_ = (pWVar33._2).rank;
												uVar7._1_1_ = (pWVar33._2).minimumAlignment;
												uVar32 = (ulong)uVar7;
												if (uVar32 != 0) {
													piVar34 = &((pWVar33._1).interfaceOffsets).offset;
													do {
														if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar34 + -2)).interfaceType == System_IDisposable_TypeInfo) {
															pVVar22 = &(pWVar33.vtable)._0_Equals + *piVar34;
															goto LAB_02988a34;
														}
														uVar32 = uVar32 - 1;
														piVar34 = piVar34 + 4;
													} while (uVar32 != 0);
												}
												pVVar22 = (VirtualInvokeData *) func_0x025e35b8(pWVar21,System_IDisposable_TypeInfo,0);
		LAB_02988a34:
												(*pVVar22.methodPtr)(pWVar21,pVVar22.method);
											}
										}
									}
									uVar32 = (ulong)*(uint *)(lVar19 + 0x18);
									uVar31 = uVar31 + 1;
								} while ((long)uVar31 < (long)(int)*(uint *)(lVar19 + 0x18));
							}
						}
						uVar36 = uVar36 + 1;
						uVar30 = (uint)pSVar14.Length;
						uVar31 = (ulong)uVar30;
					} while ((long)uVar36 < (long)(int)uVar30);
				}
			}
			return (int)uStack_b0;
		}
		LAB_02988e38:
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
		long lVar4;
		undefined8 *puVar5;

		lVar4 = func_0x02600adc(string___TypeInfo,5);
		if (lVar4 != 0) {
			if (*(int *)(lVar4 + 0x18) != 0) {
				puVar5 = (undefined8 *)(lVar4 + 0x20);
				*puVar5 = "Badger/SupportCup";
				if (iRam0000000006032b30 != 0) {
					puVar1 = (ulong *)(((ulong)puVar5 >> 0x12 & 0x7fff) * 8 + 0x5e66b08);
					do {
						cVar2 = '\x01';
						bVar3 = (bool)ExclusiveMonitorPass(puVar1,0x10);
						if (bVar3) {
							*puVar1 = *puVar1 | 1L << ((ulong)puVar5 >> 0xc & 0x3f);
							cVar2 = ExclusiveMonitorsStatus();
						}
					} while (cVar2 != '\0');
				}
				return;
			}
			ThrowIndexOutOfRangeException();
		}
		ThrowNullReferenceException();
	}

	[CompilerGenerated]
	internal static void <CheckItem>g__Log|14_0(HandContact.Result r, string what, ref HandContactSelfTest.<>c__DisplayClass14_0 , ref HandContactSelfTest.<>c__DisplayClass14_1 , ref HandContactSelfTest.<>c__DisplayClass14_2 , ref HandContactSelfTest.<>c__DisplayClass14_3 )
	{
		bool bVar1;
		System_Object_array *args;
		long lVar2;
		undefined8 uVar3;
		System_Boolean_array *extraout_x1;
		System_String_o **ppSVar4;
		System_Text_StringBuilder_o *this;
		Il2CppObject *pIVar5;
		System_String_o *pSVar6;
		Wardraft_Dev_HandContact_Digit_array *pWStack_60;
		System_Boolean_array *pSStack_58;
		Wardraft_Dev_HandContact_Result_o WStack_50;

		WStack_50.d = param_1;
		WStack_50.must = param_2;
		bVar1 = Wardraft_Dev_HandContact_Result.get_Ok(&WStack_50,param_2);
		pSVar6 = "FAIL";
		if (bVar1) {
			ppSVar4 = &"PASS";
		LAB_0298b02c:
			pSVar6 = *ppSVar4;
		}
		else {
			if (*param_6 != '\0') {
				ppSVar4 = &"info";
				goto LAB_0298b02c;
			}
			*param_4 = *param_4 + 1;
		}
		this = *(System_Text_StringBuilder_o **)(param_4 + 2);
		args = func_0x02600adc(object___TypeInfo,5);
		if (args == null) {
		LAB_0298b1f0:
			ThrowNullReferenceException();
		}
		if ((pSVar6 != null) && (lVar2 = func_0x02600b70(pSVar6,(((args.obj).klass)._1).element_class), lVar2 == 0)) goto LAB_0298b1e4;
		if ((int)args.Length == 0) goto LAB_0298b1e0;
		args[0] = pSVar6;
		func_0x026009b8(args.m_Items,pSVar6);
		if (*param_5 == null) goto LAB_0298b1f0;
		pSVar6 = UnityEngine_Object.get_name(*param_5);
		if ((pSVar6 != null) && (lVar2 = func_0x02600b70(pSVar6,(((args.obj).klass)._1).element_class), lVar2 == 0)) {
		LAB_0298b1e4:
			uVar3 = func_0x02600cac();
			FUN_02600b5c(uVar3,0);
		}
		if (1 < (uint)args.Length) {
			args[1] = pSVar6;
			func_0x026009b8(args.m_Items + 1,pSVar6);
			pIVar5 = *param_7;
			if ((pIVar5 != null) && (lVar2 = func_0x02600b70(pIVar5,(((args.obj).klass)._1).element_class), lVar2 == 0)) goto LAB_0298b1e4;
			if (2 < (uint)args.Length) {
				args[2] = pIVar5;
				func_0x026009b8(args.m_Items + 2,pIVar5);
				if ((param_3 != null) && (lVar2 = func_0x02600b70(param_3,(((args.obj).klass)._1).element_class), lVar2 == 0)) goto LAB_0298b1e4;
				if (3 < (uint)args.Length) {
					args[3] = param_3;
					func_0x026009b8(args.m_Items + 3,param_3);
					pSStack_58 = WStack_50.must;
					pWStack_60 = WStack_50.d;
					pIVar5 =  func_0x02600b74(Wardraft_Dev_HandContact_Result_TypeInfo,&pWStack_60);
					if ((pIVar5 != null) && (lVar2 = func_0x02600b70(pIVar5,(((args.obj).klass)._1).element_class), lVar2 == 0)) goto LAB_0298b1e4;
					if (4 < (uint)args.Length) {
						args[4] = pIVar5;
						func_0x026009b8(args.m_Items + 4,pIVar5);
						pSVar6 = System_String.Format("  {0,-4} {1} {2} {3}: {4}",args);
						if (this != null) {
							System_Text_StringBuilder.AppendLine(this,pSVar6);
							return;
						}
						goto LAB_0298b1f0;
					}
				}
			}
		}
		LAB_0298b1e0:
		ThrowIndexOutOfRangeException();
	}
}

