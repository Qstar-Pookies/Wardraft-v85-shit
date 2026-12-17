// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
public sealed class ColliderAudit.Result // TypeDefIndex: 835
{
	// Fields
	public int total; // 0x10
	public int whitelisted; // 0x14
	public int visible; // 0x18
	public int visibleExempt; // 0x1C
	public readonly List<string> tooBig; // 0x20
	public readonly List<string> orphans; // 0x28
	public readonly List<string> noCollider; // 0x30

	// Properties
	public bool AllZero { get; }

	// Methods

	public string Summary(int n = 8)
	{
		int iVar1;
		int iVar2;
		System_Object_array *args;
		Il2CppObject *pIVar3;
		long lVar4;
		System_String_o *pSVar5;
		Il2CppObject *arg1;
		Il2CppObject *arg2;
		System_String_o *str1;
		System_Text_StringBuilder_o *__this_00;
		System_Collections_Generic_List_string__o *pSVar6;
		System_Collections_Generic_List_T__o *pSVar7;
		undefined8 uVar8;
		int iStack_5c;
		int iStack_58;
		int iStack_54;
		int iStack_50;
		int iStack_4c;
		int iStack_48;
		int iStack_44;

		args = func_0x02600adc(object___TypeInfo,4);
		iStack_44 = this.total;
		pIVar3 = func_0x02600b74(int_TypeInfo,&iStack_44);
		if (args == null) goto LAB_02904678;
		if ((pIVar3 != null) && (lVar4 = func_0x02600b70(pIVar3,(((args.obj).klass)._1).element_class), lVar4 == 0)) {
		LAB_02904680:
			uVar8 = func_0x02600cac();
			FUN_02600b5c(uVar8,0);
		}
		if ((int)args.Length != 0) {
			args[0] = pIVar3;
			func_0x026009b8(args.m_Items,pIVar3);
			iStack_48 = this.whitelisted;
			pIVar3 = func_0x02600b74(int_TypeInfo,&iStack_48);
			if ((pIVar3 != null) && (lVar4 = func_0x02600b70(pIVar3,(((args.obj).klass)._1).element_class), lVar4 == 0)) goto LAB_02904680;
			if (1 < (uint)args.Length) {
				args[1] = pIVar3;
				func_0x026009b8(args.m_Items + 1,pIVar3);
				if (this.tooBig == null) goto LAB_02904678;
				iStack_4c = this.tooBig._size;
				pIVar3 = func_0x02600b74(int_TypeInfo,&iStack_4c);
				if ((pIVar3 != null) && (lVar4 = func_0x02600b70(pIVar3,(((args.obj).klass)._1).element_class), lVar4 == 0)) goto LAB_02904680;
				if ((uint)args.Length < 3) goto LAB_0290467c;
				args[2] = pIVar3;
				func_0x026009b8(args.m_Items + 2,pIVar3);
				if (this.orphans == null) goto LAB_02904678;
				iStack_50 = this.orphans._size;
				pIVar3 = func_0x02600b74(int_TypeInfo,&iStack_50);
				if ((pIVar3 != null) && (lVar4 = func_0x02600b70(pIVar3,(((args.obj).klass)._1).element_class), lVar4 == 0)) goto LAB_02904680;
				if ((uint)args.Length < 4) goto LAB_0290467c;
				args[3] = pIVar3;
				func_0x026009b8(args.m_Items + 3,pIVar3);
				pSVar5 = System_String.Format("colliders checked {0} (whitelisted {1}), too-big {2}, orphans {3}; ",args);
				iStack_54 = this.visible;
				pIVar3 = func_0x02600b74(int_TypeInfo,&iStack_54);
				iStack_58 = this.visibleExempt;
				arg1 = func_0x02600b74(int_TypeInfo,&iStack_58);
				if (this.noCollider != null) {
					iStack_5c = this.noCollider._size;
					arg2 = func_0x02600b74(int_TypeInfo,&iStack_5c);
					str1 = System_String.Format("visible objects {0} (exempt scenery / hazard visuals {1}), without a collider {2}",pIVar3,arg1,arg2);
					pSVar5 = System_String.Concat(pSVar5,str1);
					__this_00 =  func_0x02600c80(System_Text_StringBuilder_TypeInfo);
					System_Text_StringBuilder.ctor(__this_00,pSVar5);
					pSVar6 = this.tooBig;
					if (pSVar6 != null) {
						iVar2 = pSVar6._size;
						if (0 < iVar2) {
							iVar1 = n;
							if (iVar2 <= n) {
								iVar1 = iVar2;
							}
							pSVar7 = System_Collections_Generic_List<object>.GetRange(pSVar6,0,iVar1,  Method_System_Collections_Generic_List<string>_GetRange__);
							pSVar5 = System_String.Join("; ", pSVar7);
							pSVar5 = System_String.Concat("\n  too-big: ",pSVar5);
							if (__this_00 == null) goto LAB_02904678;
							System_Text_StringBuilder.Append(__this_00,pSVar5);
						}
						pSVar6 = this.orphans;
						if (pSVar6 != null) {
							iVar2 = pSVar6._size;
							if (0 < iVar2) {
								iVar1 = n;
								if (iVar2 <= n) {
									iVar1 = iVar2;
								}
								pSVar7 = System_Collections_Generic_List<object>.GetRange(pSVar6,0,iVar1,  Method_System_Collections_Generic_List<string>_GetRange__);
								pSVar5 = System_String.Join("; ",  pSVar7);
								pSVar5 = System_String.Concat("\n  orphans: ",pSVar5);
								if (__this_00 == null) goto LAB_02904678;
								System_Text_StringBuilder.Append(__this_00,pSVar5);
							}
							pSVar6 = this.noCollider;
							if (pSVar6 != null) {
								iVar2 = pSVar6._size;
								if (iVar2 < 1) {
									if (__this_00 == null) goto LAB_02904678;
								}
								else {
									if (iVar2 <= n) {
										n = iVar2;
									}
									pSVar7 = System_Collections_Generic_List<object>.GetRange(pSVar6,0,n,  Method_System_Collections_Generic_List<string>_GetRange__);
									pSVar5 = System_String.Join("; ",  pSVar7);
									pSVar5 = System_String.Concat("\n  no collider: ",pSVar5);
									if (__this_00 == null) goto LAB_02904678;
									System_Text_StringBuilder.Append(__this_00,pSVar5);
								}
								pSVar5 =  (*(__this_00.klass.vtable)._3_ToString.methodPtr) (__this_00,(__this_00.klass.vtable)._3_ToString.method);
								return pSVar5;
							}
						}
					}
				}
		LAB_02904678:
				ThrowNullReferenceException();
			}
		}
		LAB_0290467c:
		ThrowIndexOutOfRangeException();
	}

	public bool get_AllZero()
	{
		undefined1 auVar1 [16];

		auVar1._8_8_ = method;
		auVar1._0_8_ = this;
		if (this.tooBig != null) {
			if (this.tooBig._size != 0) {
				return false;
			}
			if (this.orphans != null) {
				if (this.orphans._size != 0) {
					return false;
				}
				if (this.noCollider != null) {
					return this.noCollider._size == 0;
				}
			}
		}
		ThrowNullReferenceException(auVar1._0_8_,auVar1._8_8_);
	}

	public void .ctor()
	{
		System_Collections_Generic_List_string__o *pSVar1;
		MethodInfo *extraout_x1;

		pSVar1 =  func_0x02600c80(System_Collections_Generic_List<string>_TypeInfo,method);
		System_Collections_Generic_List<object>.ctor(pSVar1, Method_System_Collections_Generic_List<string>__ctor__);
		this.tooBig = pSVar1;
		func_0x026009b8(&this.tooBig,pSVar1);
		pSVar1 =  func_0x02600c80(System_Collections_Generic_List<string>_TypeInfo);
		System_Collections_Generic_List<object>.ctor(pSVar1, Method_System_Collections_Generic_List<string>__ctor__);
		this.orphans = pSVar1;
		func_0x026009b8(&this.orphans,pSVar1);
		pSVar1 =  func_0x02600c80(System_Collections_Generic_List<string>_TypeInfo);
		System_Collections_Generic_List<object>.ctor(pSVar1, Method_System_Collections_Generic_List<string>__ctor__);
		this.noCollider = pSVar1;
		func_0x026009b8(&this.noCollider,pSVar1);
		return;
	}
}

// Namespace: Wardraft.Dev
public static class ColliderAudit // TypeDefIndex: 836
{
	// Fields
	private static readonly Dictionary<Mesh, Bounds> vb; // 0x0

	// Methods

	public static bool Whitelisted(Collider c)
	{
		System_String_o *pSVar1;
		bool bVar2;
		undefined1 uVar3;
		System_String_o *pSVar4;
		long *plVar5;
		undefined8 uVar6;
		undefined8 uVar7;

		if (c != null) {
			bVar2 = UnityEngine_Collider.get_isTrigger(c);
			if (bVar2) {
				return true;
			}
			pSVar4 = UnityEngine_Object.get_name(c);
			pSVar1 = "Barrier_";
			if (pSVar4 != null) {
				if ("Barrier_" == null) {
					func_0x02600a20(&System_ArgumentNullException_TypeInfo,0,0);
					uVar6 = func_0x02600c80();
					uVar7 = func_0x02600a20(&"value");
					FUN_04a9ebd0(uVar6,uVar7,0);
					uVar7 = func_0x02600a20(&Method_System_String_StartsWith__);
					FUN_02600b5c(uVar6,uVar7);
				}
				if (pSVar1 == null) {
					func_0x02600a20(&System_ArgumentNullException_TypeInfo);
					uVar6 = func_0x02600c80();
					uVar7 = func_0x02600a20(&"value");
					FUN_04a9ebd0(uVar6,uVar7,0);
					uVar7 = func_0x02600a20(&Method_System_String_StartsWith__);
					FUN_02600b5c(uVar6,uVar7);
				}
				if ((pSVar4 == pSVar1) || (pSVar1._stringLength == 0)) {
					return true;
				}
				if ((System_Globalization_CultureInfo_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				plVar5 = (long *)FUN_04b03eb8(0);
				if ((plVar5 != (long *)0x0) && (plVar5 = (long *)(**(code **)(*plVar5 + 0x1f8))(plVar5,*(undefined8 *)(*plVar5 + 0x200)), plVar5 != (long *)0x0)) {
					uVar3 = (**(code **)(*plVar5 + 0x1c8)) (plVar5,pSVar4,pSVar1,0,*(undefined8 *)(*plVar5 + 0x1d0));
					return (bool)uVar3;
				}
				ThrowNullReferenceException();
			}
		}
		ThrowNullReferenceException();
	}

	public static bool VisibleExempt(Transform t, Transform root)
	{
		bool bVar1;
		System_String_o *pSVar2;

		if ((t != null) && (pSVar2 = UnityEngine_Object.get_name(t), pSVar2 != null)) {
			bVar1 = System_String.StartsWith(pSVar2,"Rock_Out");
			if (!bVar1) {
				pSVar2 = UnityEngine_Object.get_name(t);
				if (pSVar2 == null) goto LAB_029034cc;
				bVar1 = System_String.StartsWith(pSVar2,"Coil_BarbedWire");
				if (!bVar1) {
					pSVar2 = UnityEngine_Object.get_name(t);
					if (pSVar2 == null) goto LAB_029034cc;
					bVar1 = System_String.StartsWith(pSVar2,"Shards_");
					if (!bVar1) {
						pSVar2 = UnityEngine_Object.get_name(t);
						bVar1 = System_String.op_Equality(pSVar2,"Cctv_LedGlow");
						if (!bVar1) {
							pSVar2 = UnityEngine_Object.get_name(t);
							bVar1 = System_String.op_Equality(pSVar2,"DoorButtonCap");
							if (!bVar1) {
								pSVar2 = UnityEngine_Object.get_name(t);
								if (pSVar2 != null) {
									bVar1 = System_String.StartsWith(pSVar2,"ZiplineCable_");
									if (bVar1) {
										return true;
									}
									while( true ) {
										if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
										}
										bVar1 = UnityEngine_Object.op_Inequality(t,null);
										if (!bVar1) {
											return false;
										}
										if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
										}
										bVar1 = UnityEngine_Object.op_Inequality(t,root);
										if (!bVar1) {
											return false;
										}
										if (t == null) break;
										pSVar2 = UnityEngine_Object.get_name(t);
										bVar1 = System_String.op_Equality(pSVar2,"Scenery");
										if (bVar1) {
											return true;
										}
										pSVar2 = UnityEngine_Object.get_name(t);
										bVar1 = System_String.op_Equality(pSVar2,"SnowFx");
										if (bVar1) {
											return true;
										}
										t = UnityEngine_Transform.get_parent(t);
									}
								}
								goto LAB_029034cc;
							}
						}
					}
				}
			}
			return true;
		}
		LAB_029034cc:
		ThrowNullReferenceException();
	}

	private static string Path(Transform t, Transform root)
	{
		bool bVar1;
		System_String_o *str2;
		System_String_o *str0;

		if (t != null) {
			str2 = UnityEngine_Object.get_name(t);
			while( true ) {
				t = UnityEngine_Transform.get_parent(t);
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar1 = UnityEngine_Object.op_Inequality(t,null);
				if (!bVar1) {
					return str2;
				}
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar1 = UnityEngine_Object.op_Inequality(t,root);
				if (!bVar1) {
					return str2;
				}
				if (str2 == null) break;
				if (99 < str2._stringLength) {
					return str2;
				}
				if (t == null) break;
				str0 = UnityEngine_Object.get_name(t);
				str2 = System_String.Concat(str0,"/",str2);
			}
		}
		ThrowNullReferenceException();
	}

	public static Bounds VertexBounds(Mesh m)
	{
		bool bVar1;
		System_Collections_Generic_Dictionary_TKey__TValue__o *pSVar2;
		UnityEngine_Vector3_array *pUVar3;
		MethodInfo *extraout_x1;
		UnityEngine_Vector3_StaticFields *pUVar4;
		ulong uVar5;
		float *pfVar6;
		ulong uVar7;
		undefined4 uVar8;
		undefined4 uVar9;
		ulong uVar10;
		ulong uVar11;
		float fVar12;
		float fVar13;
		float fVar15;
		ulong uVar14;
		float fVar16;
		undefined8 uVar17;
		float fVar18;
		UnityEngine_Bounds_o UStack_80;
		UnityEngine_Bounds_o UStack_60;

		UStack_80.m_Center.x = 0.0;
		UStack_80.m_Center.y = 0.0;
		UStack_80.m_Center.z = 0.0;
		UStack_80.m_Extents.x = 0.0;
		UStack_80.m_Extents.y = 0.0;
		UStack_80.m_Extents.z = 0.0;
		if ((Wardraft_Dev_ColliderAudit_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_ColliderAudit_TypeInfo,method);
		}
		pSVar2 =  Wardraft_Dev_ColliderAudit.vb;
		if (pSVar2 != null) {
			bVar1 = System_Collections_Generic_Dictionary<object,_Bounds>.TryGetValue(pSVar2,m,&UStack_80,  Method_System_Collections_Generic_Dictionary<Mesh,_Bounds>_TryGetValue__);
			if (bVar1) {
		LAB_02903814:
				(__return_storage_ptr__.m_Extents).y = UStack_80.m_Extents.y;
				(__return_storage_ptr__.m_Extents).z = UStack_80.m_Extents.z;
				*(ulong *)&(__return_storage_ptr__.m_Center).z = CONCAT44(UStack_80.m_Extents.x,UStack_80.m_Center.z);
				(__return_storage_ptr__.m_Center).x = UStack_80.m_Center.x;
				(__return_storage_ptr__.m_Center).y = UStack_80.m_Center.y;
				return;
			}
			if (m != null) {
				UnityEngine_Mesh.get_bounds(&UStack_60,m);
				UStack_80.m_Center.z = UStack_60.m_Center.z;
				UStack_80.m_Extents.x = UStack_60.m_Extents.x;
				UStack_80.m_Center.x = UStack_60.m_Center.x;
				UStack_80.m_Center.y = UStack_60.m_Center.y;
				UStack_80.m_Extents.y = UStack_60.m_Extents.y;
				UStack_80.m_Extents.z = UStack_60.m_Extents.z;
				bVar1 = UnityEngine_Mesh.get_isReadable(m);
				if (bVar1) {
					pUVar3 = UnityEngine_Mesh.get_vertices(m);
					if (pUVar3 == null) goto LAB_02903840;
					uVar5 = pUVar3.Length;
					if (uVar5 != 0) {
						if ((int)uVar5 == 0) {
		LAB_0290383c:
							ThrowIndexOutOfRangeException();
						}
						uVar17._0_4_ = pUVar3[0].x;
						uVar17._4_4_ = pUVar3[0].y;
						fVar18 = pUVar3[0].z;
						if (cRam0000000005e09062 == '\0') {
							func_0x02600a0c(&UnityEngine_Vector3_TypeInfo);
							cRam0000000005e09062 = '\x01';
							uVar5 = (ulong)(uint)pUVar3.Length;
						}
						pUVar4 = UnityEngine_Vector3_TypeInfo.static_fields;
						uVar8 = (pUVar4.zeroVector).x;
						uVar9 = (pUVar4.zeroVector).y;
						UStack_80.m_Extents.x = (float)uVar8 * 0.5;
						UStack_80.m_Extents.y = (float)uVar9 * 0.5;
						UStack_80.m_Extents.z = (pUVar4.zeroVector).z * 0.5;
						UStack_80.m_Center._0_8_ = uVar17;
						UStack_80.m_Center.z = fVar18;
						if (1 < (int)uVar5) {
							uVar7 = 1;
							pfVar6 = &pUVar3[1].z;
							do {
								UStack_80.m_Center._0_8_ = uVar17;
								UStack_80.m_Center.z = fVar18;
								if ((uVar5 & 0xffffffff) <= uVar7) goto LAB_0290383c;
								uVar11._0_4_ = ((pfVar6 + -2)).x;
								uVar11._4_4_ = ((pfVar6 + -2)).y;
								fVar12 = *pfVar6;
								fVar13 = (float)uVar17 - UStack_80.m_Extents.x;
								fVar15 = SUB84(uVar17,4) - UStack_80.m_Extents.y;
								uVar14 = CONCAT44(fVar15,fVar13);
								UStack_80.m_Extents.x = (float)uVar17 + UStack_80.m_Extents.x;
								UStack_80.m_Extents.y = SUB84(uVar17,4) + UStack_80.m_Extents.y;
								uVar10 = CONCAT44(UStack_80.m_Extents.y,UStack_80.m_Extents.x);
								fVar16 = fVar18 - UStack_80.m_Extents.z;
								if (fVar12 <= fVar18 - UStack_80.m_Extents.z) {
									fVar16 = fVar12;
								}
								uVar14 = uVar14 ^ (uVar14 ^ uVar11) & ~CONCAT44(-(uint)(fVar15 < (float)uVar11._4_4_), -(uint)(fVar13 < (float)(undefined4)uVar11));
								uVar10 = uVar10 ^ (uVar10 ^ uVar11) & ~CONCAT44(-(uint)((float)uVar11._4_4_ < UStack_80.m_Extents.y), -(uint)((float)(undefined4)uVar11 < UStack_80.m_Extents.x));
								fVar13 = fVar18 + UStack_80.m_Extents.z;
								if (fVar18 + UStack_80.m_Extents.z <= fVar12) {
									fVar13 = fVar12;
								}
								fVar18 = (float)uVar14;
								fVar12 = (float)(uVar14 >> 0x20);
								uVar7 = uVar7 + 1;
								UStack_80.m_Extents.x = ((float)uVar10 - fVar18) * 0.5;
								UStack_80.m_Extents.y = ((float)(uVar10 >> 0x20) - fVar12) * 0.5;
								UStack_80.m_Extents.z = (fVar13 - fVar16) * 0.5;
								uVar17._0_4_ = fVar18 + UStack_80.m_Extents.x;
								uVar17._4_4_ = fVar12 + UStack_80.m_Extents.y;
								fVar18 = fVar16 + UStack_80.m_Extents.z;
								pfVar6 = pfVar6 + 3;
								UStack_80.m_Center._0_8_ = uVar17;
								UStack_80.m_Center.z = fVar18;
							} while ((long)uVar7 < (long)(int)uVar5);
						}
					}
				}
				if ((Wardraft_Dev_ColliderAudit_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				UStack_60.m_Extents.x = UStack_80.m_Extents.x;
				UStack_60.m_Center.z = UStack_80.m_Center.z;
				pSVar2 =  Wardraft_Dev_ColliderAudit.vb;
				UStack_60.m_Extents.z = UStack_80.m_Extents.z;
				UStack_60.m_Extents.y = UStack_80.m_Extents.y;
				if (pSVar2 != null) {
					UStack_60.m_Center.x = UStack_80.m_Center.x;
					UStack_60.m_Center.y = UStack_80.m_Center.y;
					System_Collections_Generic_Dictionary<object,_Bounds>.set_Item(pSVar2,m,&UStack_60,  Method_System_Collections_Generic_Dictionary<Mesh,_Bounds>_set_Item__);
					goto LAB_02903814;
				}
			}
		}
		LAB_02903840:
		ThrowNullReferenceException();
	}

	public static ColliderAudit.Result Run(Transform root, float tol = 0.02)
	{
		byte bVar1;
		byte bVar2;
		uint uVar3;
		float fVar4;
		float fVar5;
		float fVar6;
		float fVar7;
		float fVar8;
		bool bVar9;
		Wardraft_Dev_ColliderAudit_Result_o *this;
		System_Object_array *pSVar10;
		UnityEngine_Object_o *x;
		UnityEngine_Object_o *x_00;
		UnityEngine_Object_o *x_01;
		UnityEngine_Mesh_o *m;
		UnityEngine_Transform_o *pUVar11;
		System_Object_array *pSVar12;
		System_String_o *pSVar13;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *extraout_x1_03;
		MethodInfo *extraout_x1_04;
		MethodInfo *extraout_x1_05;
		MethodInfo *extraout_x1_06;
		MethodInfo *extraout_x1_07;
		MethodInfo *extraout_x1_08;
		MethodInfo *pMVar14;
		MethodInfo *pMVar15;
		ulong uVar16;
		UnityEngine_Collider_c *pUVar17;
		UnityEngine_Vector3_StaticFields *pUVar18;
		System_String_array *pSVar19;
		UnityEngine_Component_o *__this_00;
		UnityEngine_Collider_o *c;
		System_Collections_Generic_List_string__o *pSVar20;
		uint uVar21;
		uint uVar22;
		ulong uVar23;
		float fVar24;
		float fVar25;
		float fVar26;
		float fVar27;
		float fVar28;
		float fVar29;
		float fVar30;
		undefined1 auVar31 [16];
		UnityEngine_Vector3_o UVar32;
		float fStack_d4;
		float fStack_d0;
		float fStack_cc;
		float fStack_c8;
		UnityEngine_Bounds_o UStack_b8;

		auVar31 = func_0x02600c80(Wardraft_Dev_ColliderAudit_Result_TypeInfo,method);
		this = auVar31._0_8_;
		Wardraft_Dev_ColliderAudit_Result.ctor(this,auVar31._8_8_);
		if ((root != null) && (pSVar10 = UnityEngine_Component.GetComponentsInChildren<object>(root,true,  Method_UnityEngine_Component_GetComponentsInChildren<Collider>__), pSVar10 != null)) {
			if (0 < (int)pSVar10.Length) {
				uVar23 = 0;
				uVar16 = pSVar10.Length & 0xffffffff;
				pMVar15 = extraout_x1_00;
				do {
					if (uVar16 <= uVar23) goto LAB_029040b0;
					if (this == null) goto LAB_029040ac;
					c = pSVar10[uVar23];
					this.total = this.total + 1;
					if ((Wardraft_Dev_ColliderAudit_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
						pMVar15 = extraout_x1_01;
					}
					bVar9 = Wardraft_Dev_ColliderAudit.Whitelisted(c,pMVar15);
					if (bVar9) {
						this.whitelisted = this.whitelisted + 1;
						pMVar15 = extraout_x1_02;
					}
					else {
						if (c == null) goto LAB_029040ac;
						x =  UnityEngine_Component.GetComponent<object>(c,  Method_UnityEngine_Component_GetComponent<MeshRenderer>__);
						x_00 =  UnityEngine_Component.GetComponent<object>(c,  Method_UnityEngine_Component_GetComponent<MeshFilter>__);
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(UnityEngine_Object_TypeInfo);
						}
						pMVar14 = 0x0;
						bVar9 = UnityEngine_Object.op_Equality(x,null);
						if (bVar9) {
		LAB_02903a90:
							pSVar20 = this.orphans;
							pUVar11 = UnityEngine_Component.get_transform(c);
							if ((Wardraft_Dev_ColliderAudit_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c(Wardraft_Dev_ColliderAudit_TypeInfo);
							}
							pSVar13 = Wardraft_Dev_ColliderAudit.Path(pUVar11,root,pMVar14);
							pMVar15 = Method_System_Collections_Generic_List<string>_Add__;
						}
						else {
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							pMVar14 = 0x0;
							bVar9 = UnityEngine_Object.op_Equality(x_00,null);
							if (bVar9) goto LAB_02903a90;
							if (x_00 == null) goto LAB_029040ac;
							x_01 =  UnityEngine_MeshFilter.get_sharedMesh(x_00);
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c(UnityEngine_Object_TypeInfo);
							}
							pMVar14 = 0x0;
							bVar9 = UnityEngine_Object.op_Equality(x_01,null);
							if (bVar9) goto LAB_02903a90;
							if (x == null) goto LAB_029040ac;
							bVar9 = UnityEngine_Renderer.get_isPartOfStaticBatch(x);
							if (bVar9) {
								UnityEngine_Renderer.get_bounds(&UStack_b8,x);
								fVar8 = UStack_b8.m_Extents.z;
								fVar7 = UStack_b8.m_Extents.y;
								fVar6 = UStack_b8.m_Extents.x;
								fVar5 = UStack_b8.m_Center.z;
								fVar4 = UStack_b8.m_Center.y;
								fVar24 = UStack_b8.m_Center.x;
								UnityEngine_Collider.get_bounds(&UStack_b8,c);
								if ((((fVar24 - fVar6) - tol <= UStack_b8.m_Center.x - UStack_b8.m_Extents.x) && ((fVar4 - fVar7) - tol <= UStack_b8.m_Center.y - UStack_b8.m_Extents.y)) && (((fVar5 - fVar8) - tol <= UStack_b8.m_Center.z - UStack_b8.m_Extents.z && ((UStack_b8.m_Center.x + UStack_b8.m_Extents.x <= fVar24 + fVar6 + tol && (UStack_b8.m_Center.y + UStack_b8.m_Extents.y <= fVar4 + fVar7 + tol)))))) {
									fStack_c8 = UStack_b8.m_Center.z + UStack_b8.m_Extents.z;
									fVar24 = fVar5 + fVar8 + tol;
									pMVar15 = extraout_x1_05;
		LAB_02903e98:
									if (fStack_c8 <= fVar24) goto LAB_02903b2c;
								}
		LAB_02903ea0:
								pSVar20 = this.tooBig;
								pUVar11 = UnityEngine_Component.get_transform(c);
								if ((Wardraft_Dev_ColliderAudit_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c(Wardraft_Dev_ColliderAudit_TypeInfo);
								}
								pSVar13 = Wardraft_Dev_ColliderAudit.Path(pUVar11,root,pMVar14);
								pMVar15 = Method_System_Collections_Generic_List<string>_Add__;
							}
							else {
								m = UnityEngine_MeshFilter.get_sharedMesh(x_00);
								pMVar15 = extraout_x1_06;
								if ((Wardraft_Dev_ColliderAudit_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c(Wardraft_Dev_ColliderAudit_TypeInfo);
									pMVar15 = extraout_x1_07;
								}
								Wardraft_Dev_ColliderAudit.VertexBounds(&UStack_b8,m,pMVar15);
								fVar8 = UStack_b8.m_Extents.z;
								fVar7 = UStack_b8.m_Extents.y;
								fVar6 = UStack_b8.m_Extents.x;
								fVar5 = UStack_b8.m_Center.z;
								fVar4 = UStack_b8.m_Center.y;
								fVar24 = UStack_b8.m_Center.x;
								pUVar17 = c.klass;
								bVar1 = (pUVar17._2).naturalAligment;
								bVar2 = (UnityEngine_BoxCollider_TypeInfo._2).naturalAligment;
								if ((bVar2 <= bVar1) && ((pUVar17._2).typeHierarchy[(ulong)bVar2 - 1] == UnityEngine_BoxCollider_TypeInfo)) {
									UVar32 = UnityEngine_BoxCollider.get_center(c);
									fStack_c8 = UVar32.z;
									fStack_cc = UVar32.y;
									fStack_d0 = UVar32.x;
									UVar32 = UnityEngine_BoxCollider.get_size(c);
									fVar29 = UVar32.z;
									fStack_d4 = UVar32.y;
									fVar30 = UVar32.x;
		LAB_02903db8:
									pUVar11 = UnityEngine_Component.get_transform(c);
									if (pUVar11 != null) {
										UVar32 = UnityEngine_Transform.get_lossyScale(pUVar11);
										fVar28 = 0.0001;
										fVar25 = ABS(UVar32.z);
										if (ABS(UVar32.z) <= 0.0001) {
											fVar25 = fVar28;
										}
										if ((fVar5 - fVar8) - tol / fVar25 <= fStack_c8 - fVar29 * 0.5) {
											fVar26 = ABS(UVar32.x);
											if (ABS(UVar32.x) <= 0.0001) {
												fVar26 = fVar28;
											}
											if ((fVar24 - fVar6) - tol / fVar26 <= fStack_d0 - fVar30 * 0.5) {
												fVar27 = ABS(UVar32.y);
												if (ABS(UVar32.y) <= 0.0001) {
													fVar27 = fVar28;
												}
												if ((((fVar4 - fVar7) - tol / fVar27 <= fStack_cc - fStack_d4 * 0.5) && (fVar30 * 0.5 + fStack_d0 <= fVar24 + fVar6 + tol / fVar26)) && (fStack_d4 * 0.5 + fStack_cc <= fVar4 + fVar7 + tol / fVar27)) {
													fStack_c8 = fVar29 * 0.5 + fStack_c8;
													fVar24 = fVar5 + fVar8 + tol / fVar25;
													pMVar15 = extraout_x1_08;
													goto LAB_02903e98;
												}
											}
										}
										goto LAB_02903ea0;
									}
									goto LAB_029040ac;
								}
								bVar2 = (UnityEngine_SphereCollider_TypeInfo._2).naturalAligment;
								if ((bVar2 <= bVar1) && ((pUVar17._2).typeHierarchy[(ulong)bVar2 - 1] == UnityEngine_SphereCollider_TypeInfo)) {
									UVar32 = UnityEngine_SphereCollider.get_center(c);
									fStack_c8 = UVar32.z;
									fStack_cc = UVar32.y;
									fStack_d0 = UVar32.x;
									pUVar18 = UnityEngine_Vector3_TypeInfo.static_fields;
									fVar30 = (pUVar18.oneVector).x;
									fStack_d4 = (pUVar18.oneVector).y;
									fVar29 = (pUVar18.oneVector).z;
									fVar25 = UnityEngine_SphereCollider.get_radius(c);
									fVar30 = fVar30 * fVar25;
									fStack_d4 = fStack_d4 * fVar25;
									fVar29 = fVar29 * fVar25;
									fVar30 = fVar30 + fVar30;
									fStack_d4 = fStack_d4 + fStack_d4;
									fVar29 = fVar29 + fVar29;
									goto LAB_02903db8;
								}
								pSVar20 = this.tooBig;
								pUVar11 = UnityEngine_Component.get_transform(c);
								if ((Wardraft_Dev_ColliderAudit_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c(Wardraft_Dev_ColliderAudit_TypeInfo);
								}
								pSVar13 = Wardraft_Dev_ColliderAudit.Path(pUVar11,root,pMVar14);
								pSVar13 = System_String.Concat(pSVar13," (not a box)");
								pMVar15 = Method_System_Collections_Generic_List<string>_Add__;
							}
						}
						Method_System_Collections_Generic_List<string>_Add__ = pMVar15;
						if (pSVar20 == null) goto LAB_029040ac;
						pSVar19 = pSVar20._items;
						pSVar20._version = pSVar20._version + 1;
						if (pSVar19 == null) goto LAB_029040ac;
						uVar3 = pSVar20._size;
						if (uVar3 < (uint)pSVar19.Length) {
							pSVar20._size = uVar3 + 1;
							pSVar19[(int)uVar3] = pSVar13;
							func_0x026009b8();
							pMVar15 = extraout_x1_03;
						}
						else {
							System_Collections_Generic_List<object>.AddWithResize(pSVar20,pSVar13, *(MethodInfo_3555838 **)(*(long *)(*(long *)(pMVar15 + 0x20) + 0xc0) + 0x70));
							pMVar15 = extraout_x1_04;
						}
					}
		LAB_02903b2c:
					uVar3 = (uint)pSVar10.Length;
					uVar16 = (ulong)uVar3;
					uVar23 = uVar23 + 1;
				} while ((long)uVar23 < (long)(int)uVar3);
			}
			pMVar15 = Method_UnityEngine_Component_GetComponentsInChildren<MeshRenderer>__;
			pSVar10 = UnityEngine_Component.GetComponentsInChildren<object>(root,true,  Method_UnityEngine_Component_GetComponentsInChildren<MeshRenderer>__);
			if (pSVar10 != null) {
				uVar3 = (uint)pSVar10.Length;
				if (0 < (int)uVar3) {
					uVar21 = 0;
					do {
						if (uVar3 <= uVar21) {
		LAB_029040b0:
							ThrowIndexOutOfRangeException();
						}
						if (this == null) goto LAB_029040ac;
						__this_00 = pSVar10[(int)uVar21];
						this.visible = this.visible + 1;
						if (__this_00 == null) goto LAB_029040ac;
						pUVar11 = UnityEngine_Component.get_transform(__this_00);
						if ((Wardraft_Dev_ColliderAudit_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(Wardraft_Dev_ColliderAudit_TypeInfo);
						}
						bVar9 = Wardraft_Dev_ColliderAudit.VisibleExempt(pUVar11,root,pMVar15);
						if (bVar9) {
							this.visibleExempt = this.visibleExempt + 1;
						}
						else {
							pSVar12 = UnityEngine_Component.GetComponents<object>(__this_00,  Method_UnityEngine_Component_GetComponents<Collider>__);
							if (pSVar12 == null) goto LAB_029040ac;
							uVar3 = (uint)pSVar12.Length;
							if (0 < (int)uVar3) {
								uVar22 = 0;
								do {
									if (uVar3 <= uVar22) goto LAB_029040b0;
									if (pSVar12[(int)uVar22] == null) goto LAB_029040ac;
									bVar9 = UnityEngine_Collider.get_isTrigger(pSVar12[(int)uVar22]);
									if (!bVar9) goto LAB_02904068;
									uVar3 = (uint)pSVar12.Length;
									uVar22 = uVar22 + 1;
								} while ((int)uVar22 < (int)uVar3);
							}
							pSVar20 = this.noCollider;
							pUVar11 = UnityEngine_Component.get_transform(__this_00);
							if ((Wardraft_Dev_ColliderAudit_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c(Wardraft_Dev_ColliderAudit_TypeInfo);
							}
							pSVar13 = Wardraft_Dev_ColliderAudit.Path(pUVar11,root,pMVar15);
							pMVar14 = Method_System_Collections_Generic_List<string>_Add__;
							if (pSVar20 == null) goto LAB_029040ac;
							pSVar19 = pSVar20._items;
							pSVar20._version = pSVar20._version + 1;
							if (pSVar19 == null) goto LAB_029040ac;
							uVar3 = pSVar20._size;
							if (uVar3 < (uint)pSVar19.Length) {
								pSVar20._size = uVar3 + 1;
								pSVar19[(int)uVar3] = pSVar13;
								func_0x026009b8();
							}
							else {
								pMVar15 = *(MethodInfo **)(*(long *)(*(long *)(pMVar14 + 0x20) + 0xc0) + 0x70);
								System_Collections_Generic_List<object>.AddWithResize(pSVar20, pSVar13,pMVar15);
							}
						}
		LAB_02904068:
						uVar3 = (uint)pSVar10.Length;
						uVar21 = uVar21 + 1;
					} while ((int)uVar21 < (int)uVar3);
				}
				return this;
			}
		}
		LAB_029040ac:
		ThrowNullReferenceException();
	}

	private static void .cctor()
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		System_Collections_Generic_Dictionary_TKey__TValue__o *this;
		Wardraft_Dev_ColliderAudit_StaticFields *pWVar4;

		this =  func_0x02600c80(System_Collections_Generic_Dictionary<Mesh,_Bounds>_TypeInfo);
		System_Collections_Generic_Dictionary<object,_Bounds>.ctor(this, Method_System_Collections_Generic_Dictionary<Mesh,_Bounds>__ctor__);
		Wardraft_Dev_ColliderAudit.vb = this;
		pWVar4 = Wardraft_Dev_ColliderAudit_TypeInfo.static_fields;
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
}

