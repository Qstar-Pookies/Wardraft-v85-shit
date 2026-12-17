// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
private class BugFixPlayTests.Watch : MonoBehaviour // TypeDefIndex: 806
{
	// Fields
	public int contacts; // 0x20

	// Methods

	private void OnCollisionEnter(Collision c)
	{
		this.contacts = this.contacts + 1;
		return;
	}

	private void OnCollisionStay(Collision c)
	{
		this.contacts = this.contacts + 1;
		return;
	}

	public void .ctor()
	{
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return;
	}
}

// Namespace: 
private class BugFixPlayTests.FakeTransport : IMapEventTransport // TypeDefIndex: 807
{
	// Fields
	[CompilerGenerated]
	private int <LocalActor>k__BackingField; // 0x10
	[CompilerGenerated]
	private int <MasterActor>k__BackingField; // 0x14
	[TupleElementNames(new[] { "code", "payload", "target" })]
	public readonly List<ValueTuple<MapEventCode, byte[], int>> sent; // 0x18

	// Properties
	public bool Online { get; }
	public int LocalActor { get; set; }
	public int MasterActor { get; set; }
	public int ServerTimeMs { get; }

	// Methods

	public bool get_Online()
	{
		return true;
	}

	[CompilerGenerated]
	public int get_LocalActor()
	{
		return this._LocalActor_k__BackingField;
	}

	[CompilerGenerated]
	public void set_LocalActor(int value)
	{
		this._LocalActor_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public int get_MasterActor()
	{
		return this._MasterActor_k__BackingField;
	}

	[CompilerGenerated]
	public void set_MasterActor(int value)
	{
		this._MasterActor_k__BackingField = value;
		return;
	}

	public int get_ServerTimeMs()
	{
		int iVar1;
		float fVar2;
		double dVar3;
		double dVar4;
		double dStack_28;

		fVar2 = UnityEngine_Time.get_time();
		if ((System_Math_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		dVar4 = (double)(fVar2 * 1000.0);
		dVar3 = (double)func_0x05699b50(dVar4,&dStack_28);
		if (0.0 <= fVar2 * 1000.0) {
			if (dVar3 != 0.5) {
				dStack_28 = (double)(long)(dVar4 + 0.5);
				goto LAB_028ed874;
			}
			dVar3 = 1.0;
		}
		else {
			if (dVar3 != -0.5) {
				dStack_28 = (double)(long)(dVar4 + -0.5);
				goto LAB_028ed874;
			}
			dVar3 = -1.0;
		}
		if (((long)dStack_28 & 1U) != 0) {
			dStack_28 = dStack_28 + dVar3;
		}
		LAB_028ed874:
		iVar1 = -0x80000000;
		if (dStack_28 != INFINITY) {
			iVar1 = (int)dStack_28;
		}
		return iVar1;
	}

	public void Send(MapEventCode code, byte[] payload, int targetActor)
	{
		uint uVar1;
		MethodInfo *pMVar2;
		System_ValueTuple_MapEventCode__byte____int__array *pSVar3;
		System_Collections_Generic_List_ValueTuple_MapEventCode__byte____int___o *__this_00;
		System_ValueTuple_ByteEnum__object__int__o SStack_98;
		System_ValueTuple_ByteEnum__object__int__o SStack_80;
		System_ValueTuple_ByteEnum__object__int__o SStack_60;

		__this_00 = this.sent;
		SStack_98.Item1 = 0;
		SStack_98._1_7_ = 0;
		SStack_98.Item2 = 0x0;
		SStack_98.Item3 = 0;
		SStack_98._20_4_ = 0;
		System_ValueTuple<ByteEnum,_object,_int>.ctor(&SStack_98,code,&payload.obj,targetActor, Method_System_ValueTuple<MapEventCode,_byte[],_int>__ctor__);
		pMVar2 = Method_System_Collections_Generic_List<ValueTuple<MapEventCode,_byte[],_int>>_Add__;
		if (__this_00 != null)
		{
			SStack_80.Item2 = SStack_98.Item2;
			SStack_80.Item1 = SStack_98.Item1;
			SStack_80._1_7_ = SStack_98._1_7_;
			SStack_80.Item3 = SStack_98.Item3;
			SStack_80._20_4_ = SStack_98._20_4_;
			pSVar3 = __this_00._items;
			__this_00._version = __this_00._version + 1;
			if (pSVar3 != null) {
				uVar1 = __this_00._size;
				if (uVar1 < (uint)pSVar3.Length) {
					__this_00._size = uVar1 + 1;
					pSVar3[(int)uVar1].Item3 = SStack_98.Item3;
					*(undefined4 *)&pSVar3[(int)uVar1].field_0x14 = SStack_98._20_4_;
					pSVar3[(int)uVar1].Item2 = SStack_98.Item2;
					pSVar3[(int)uVar1].Item1 = SStack_98.Item1;
					*(undefined7 *)&pSVar3[(int)uVar1].field_0x1 = SStack_98._1_7_;
					func_0x026009b8(&pSVar3[(int)uVar1].Item2,0);
				}
				else {
					SStack_60.Item2 = SStack_98.Item2;
					SStack_60.Item1 = SStack_98.Item1;
					SStack_60._1_7_ = SStack_98._1_7_;
					SStack_60.Item3 = SStack_98.Item3;
					SStack_60._20_4_ = SStack_98._20_4_;
					System_Collections_Generic_List<ValueTuple<ByteEnum,_object,_int>>.AddWithResize(__this_00,&SStack_60, *(MethodInfo_3475694 **)(*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70));
				}
				return;
			}
		}
		ThrowNullReferenceException();
	}

	public void .ctor()
	{
		System_Collections_Generic_List_ValueTuple_MapEventCode__byte____int___o *__this_00;
		MethodInfo *extraout_x1;

		this._LocalActor_k__BackingField = 2;
		this._MasterActor_k__BackingField = 1;
		__this_00 =  func_0x02600c80(System_Collections_Generic_List<ValueTuple<MapEventCode,_byte[],_int>>_TypeInfo,method);
		System_Collections_Generic_List<ValueTuple<ByteEnum,_object,_int>>.ctor(__this_00,  Method_System_Collections_Generic_List<ValueTuple<MapEventCode,_byte[],_int>>__ctor__);
		this.sent = __this_00;
		func_0x026009b8(&this.sent,__this_00);
		return;
	}
}

// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class BugFixPlayTests.<>c // TypeDefIndex: 808
{
	// Fields
	public static readonly BugFixPlayTests.<>c <>9; // 0x0
	[TupleElementNames(new[] { "code", "payload", "target" })]
	public static Predicate<ValueTuple<MapEventCode, byte[], int>> <>9__22_0; // 0x8

	// Methods

	private static void .cctor()
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_Dev_BugFixPlayTests___c_o *this;
		Wardraft_Dev_BugFixPlayTests___c_StaticFields *pWVar4;

		this =  func_0x02600c80(Wardraft_Dev_BugFixPlayTests_<>c_TypeInfo);
		System_Object.ctor(this);
		Wardraft_Dev_BugFixPlayTests_<>c.__9 = this;
		pWVar4 = Wardraft_Dev_BugFixPlayTests_<>c_TypeInfo.static_fields;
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

	public void .ctor()
	{
		return;
	}

	internal bool <Breaks>b__22_0(ValueTuple<MapEventCode, byte[], int> s)
	{
		return s.Item1 == 0xaf;
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class BugFixPlayTests.<>c__DisplayClass19_0 // TypeDefIndex: 809
{
	// Fields
	public Vector3 p0; // 0x10
	public Vector3 v0; // 0x1C

	// Methods

	public void .ctor()
	{
		return;
	}

	internal Vector3 <Throws>b__0(float t)
	{
		MethodInfo *extraout_x1;
		float fVar1;
		undefined4 uVar2;
		undefined4 uVar3;
		float fVar4;
		undefined4 uVar5;
		undefined4 uVar6;
		float fVar7;
		UnityEngine_Vector3_o UVar8;
		UnityEngine_Vector3_o UVar9;

		uVar2 = (this.p0).x;
		uVar3 = (this.p0).y;
		fVar4 = (this.p0).z;
		uVar5 = (this.v0).x;
		uVar6 = (this.v0).y;
		fVar7 = (this.v0).z;
		if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Physics_TypeInfo,method);
		}
		UVar8 = UnityEngine_Physics.get_gravity();
		fVar1 = t * 0.5 * t;
		UVar9.x = (float)uVar2 + (float)uVar5 * t + UVar8.x * fVar1;
		UVar9.z = fVar4 + fVar7 * t + fVar1 * UVar8.z;
		UVar9.y = (float)uVar3 + (float)uVar6 * t + UVar8.y * fVar1;
		return UVar9;
	}

	internal Vector3 <Throws>b__1(float t)
	{
		MethodInfo *extraout_x1;
		float fVar1;
		float fVar2;
		float fVar3;
		UnityEngine_Vector3_o UVar4;
		UnityEngine_Vector3_o UVar5;

		fVar3 = (this.v0).x;
		fVar1 = (this.v0).y;
		fVar2 = (this.v0).z;
		if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Physics_TypeInfo,method);
		}
		UVar4 = UnityEngine_Physics.get_gravity();
		UVar5.y = fVar1 + UVar4.y * t;
		UVar5.x = fVar3 + UVar4.x * t;
		UVar5.z = fVar2 + UVar4.z * t;
		return UVar5;
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class BugFixPlayTests.<>c__DisplayClass23_0 // TypeDefIndex: 810
{
	// Fields
	public GameObject root; // 0x10
	public SkinnedMeshRenderer full; // 0x18
	public Mesh baked; // 0x20
	public CorpseView corpse; // 0x28

	// Methods

	public void .ctor()
	{
		return;
	}

	internal Transform <Wounds>g__T|0(string n, Vector3 p)
	{
		UnityEngine_GameObject_o *__this_00;
		UnityEngine_Transform_o *__this_01;
		UnityEngine_Transform_o *parent;
		UnityEngine_Quaternion_o value;

		__this_00 = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
		UnityEngine_GameObject.ctor(__this_00,n);
		if (__this_00 != null) {
			__this_01 = UnityEngine_GameObject.get_transform(__this_00);
			if ((this.root != null) && (parent = UnityEngine_GameObject.get_transform(this.root), __this_01 != null)) {
				UnityEngine_Transform.SetParent(__this_01,parent,false);
				UnityEngine_Transform.set_position(__this_01,p);
				value = UnityEngine_Quaternion.LookRotation(UnityEngine_Vector3.backVector);
				UnityEngine_Transform.set_rotation(__this_01,value);
				return __this_01;
			}
		}
		ThrowNullReferenceException();
	}

	internal float <Wounds>g__SurfaceDist|1(Vector3 p)
	{
		int iVar1;
		uint uVar2;
		uint uVar3;
		UnityEngine_Vector3_o c;
		UnityEngine_Vector3_o a;
		UnityEngine_Vector3_array *pUVar4;
		System_Int32_array *pSVar5;
		UnityEngine_Transform_o *__this_00;
		Wardraft_Dev_BugFixPlayTests_c *method_00;
		float fVar6;
		uint uVar7;
		float fVar8;
		float fVar9;
		float fVar10;
		UnityEngine_Vector3_o p_00;
		UnityEngine_Vector3_o UVar11;

		if (this.full != null) {
			UnityEngine_SkinnedMeshRenderer.BakeMesh(this.full,this.baked,true);
			if (this.baked != null) {
				pUVar4 = UnityEngine_Mesh.get_vertices(this.baked);
				if (this.baked != null) {
					pSVar5 = UnityEngine_Mesh.get_triangles(this.baked);
					if ((this.full != null) && (__this_00 = UnityEngine_Component.get_transform(this.full), __this_00 != null)) {
						p_00 = UnityEngine_Transform.InverseTransformPoint(__this_00,p);
						if (pSVar5 != null) {
							uVar2 = (uint)pSVar5.Length;
							if ((int)uVar2 < 1) {
								fVar6 = 3.4028235e+38;
							}
							else {
								uVar7 = 2;
								fVar6 = 3.4028235e+38;
								do {
									if (uVar2 <= uVar7 - 2) {
		LAB_028edfa0:
										ThrowIndexOutOfRangeException();
									}
									if (pUVar4 == null) goto LAB_028edfa4;
									uVar3 = (uint)pUVar4.Length;
									if ((((uVar3 <= (uint)pSVar5[(int)(uVar7 - 2)]) || (uVar2 <= uVar7 - 1)) || (uVar3 <= (uint)pSVar5[(int)(uVar7 - 1)])) || ((uVar2 <= uVar7 || (uVar3 <= (uint)pSVar5[(int)uVar7])))) goto LAB_028edfa0;
									a = pUVar4[pSVar5[(int)(uVar7 - 2)]];
									UVar11 = pUVar4[pSVar5[(int)(uVar7 - 1)]];
									c = pUVar4[pSVar5[(int)uVar7]];
									method_00 = Wardraft_Dev_BugFixPlayTests_TypeInfo;
									if ((Wardraft_Dev_BugFixPlayTests_TypeInfo._2).cctor_finished == 0) {
										method_00 = func_0x02600b6c();
									}
									UVar11 = Wardraft_Dev_BugFixPlayTests.ClosestOnTri(p_00,a,UVar11,c,method_00);
									fVar8 = UVar11.x - p_00.x;
									fVar9 = UVar11.y - p_00.y;
									fVar10 = UVar11.z - p_00.z;
									uVar2 = (uint)pSVar5.Length;
									fVar8 = fVar10 * fVar10 + fVar8 * fVar8 + fVar9 * fVar9;
									iVar1 = uVar7 + 1;
									if (fVar8 <= fVar6) {
										fVar6 = fVar8;
									}
									uVar7 = uVar7 + 3;
								} while (iVar1 < (int)uVar2);
							}
							return SQRT(fVar6);
						}
					}
				}
			}
		}
		LAB_028edfa4:
		ThrowNullReferenceException();
	}

	internal Transform <Wounds>b__2(Transform lb)
	{
		bool bVar1;
		Wardraft_Combat_CorpseView_o *pWVar2;
		System_String_o *key;
		MethodInfo *method_00;
		UnityEngine_Transform_o *pUVar3;
		System_Collections_Generic_Dictionary_string__Transform__o *__this_00;
		UnityEngine_Transform_o *pUStack_40;
		UnityEngine_Transform_o *apUStack_38 [2];

		pWVar2 = this.corpse;
		pUStack_40 = 0x0;
		apUStack_38[0] = 0x0;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Equality(lb,null);
		if (!bVar1) {
			pUVar3 = pWVar2.liveRoot;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Equality(pUVar3,null);
			if (!bVar1) {
				if (pWVar2.mapCache != null)
				{
					method_00 = apUStack_38;
					bVar1 = System_Collections_Generic_Dictionary<object,_object>.TryGetValue( pWVar2.mapCache,lb,(Il2CppObject **)method_00,  Method_System_Collections_Generic_Dictionary<Transform,_Transform>_TryGetValue__);
					pUVar3 = apUStack_38[0];
					if (bVar1) {
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						method_00 = 0x0;
						bVar1 = UnityEngine_Object.op_Inequality(pUVar3,null);
						if (bVar1) {
							return apUStack_38[0];
						}
					}
					__this_00 = pWVar2.copyByPath;
					pUVar3 = pWVar2.liveRoot;
					if ((Wardraft_Combat_CorpseView_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					key = Wardraft_Combat_CorpseView.PathOf(lb,pUVar3,method_00);
					if (__this_00 != null) {
						bVar1 = System_Collections_Generic_Dictionary<object,_object>.TryGetValue(__this_00, key,(Il2CppObject **)&pUStack_40,  Method_System_Collections_Generic_Dictionary<string,_Transform>_TryGetValue__);
						pUVar3 = pUStack_40;
						if (!bVar1) {
							pUVar3 = 0x0;
						}
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(UnityEngine_Object_TypeInfo);
						}
						bVar1 = UnityEngine_Object.op_Inequality(pUVar3,null);
						if (!bVar1) {
							return pUVar3;
						}
						if (pWVar2.mapCache != null) {
							System_Collections_Generic_Dictionary<object,_object>.set_Item(pWVar2.mapCache, lb,pUVar3,  Method_System_Collections_Generic_Dictionary<Transform,_Transform>_set_Item__);
							return pUVar3;
						}
					}
				}
				ThrowNullReferenceException();
			}
		}
		return 0x0;
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class BugFixPlayTests.<Breaks>d__22 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 811
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public BugFixPlayTests <>4__this; // 0x20
	private MapBreakables <mb>5__2; // 0x28
	private MapDoors <md>5__3; // 0x30
	private IMapEventTransport <oldT>5__4; // 0x38
	private BugFixPlayTests.FakeTransport <fake>5__5; // 0x40
	private List<BreakableGlass> <panes>5__6; // 0x48
	private BreakableGlass <g>5__7; // 0x50
	private Transform <knife>5__8; // 0x58
	private int <live0>5__9; // 0x60
	private int <rebuilt0>5__10; // 0x64
	private int <crash0>5__11; // 0x68
	private GlassBreakRecord <rec>5__12; // 0x6C
	private Vector3 <n>5__13; // 0x94
	private Vector3 <c>5__14; // 0xA0
	private bool <waited>5__15; // 0xAC
	private float <t0>5__16; // 0xB0

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	public void .ctor(int <>1__state)
	{
		System_Object.ctor(this);
		this.__1__state = __1__state;
		return;
	}

	[DebuggerHidden]
	private void System.IDisposable.Dispose()
	{
		return;
	}

	private bool MoveNext()
	{
		Wardraft_Dev_BugFixPlayTests_o *pWVar1;
		UnityEngine_LayerMask_o mask;
		int iVar2;
		int paneId;
		bool bVar3;
		bool bVar4;
		uint uVar5;
		int iVar6;
		int iVar7;
		System_Collections_IEnumerator_o *pSVar8;
		System_Object_array *args;
		long lVar9;
		UnityEngine_Object_o *pUVar10;
		System_Collections_Generic_List_BreakableGlass__o *pSVar11;
		Wardraft_Network_Items_ItemPrefabLibrary_o *__this_00;
		UnityEngine_GameObject_o *pUVar12;
		Wardraft_Weapons_Bullet_o *__this_01;
		Wardraft_Maps_BreakableGlass_o *pWVar13;
		System_Byte_array *pSVar14;
		Il2CppObject *pIVar15;
		System_String_o *pSVar16;
		Wardraft_Maps_CctvHitPart_o *__this_02;
		Wardraft_Network_Items_NetWriter_o *pWVar17;
		Wardraft_Dev_BugFixPlayTests_FakeTransport_o *__this_03;
		Wardraft_Dev_BugFixPlayTests_FakeTransport_o *extraout_x0;
		Wardraft_Dev_BugFixPlayTests_FakeTransport_o *pWVar18;
		System_Predicate_ValueTuple_MapEventCode__byte____int___o **ppSVar19;
		Il2CppObject *pIVar20;
		Wardraft_Dev_BugFixPlayTests_FakeTransport_o *extraout_x0_00;
		Wardraft_Dev_BugFixPlayTests_FakeTransport_o *__this_04;
		undefined8 uVar21;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *method_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *method_01;
		MethodInfo *extraout_x1_03;
		MethodInfo *extraout_x1_04;
		MethodInfo *method_02;
		MethodInfo *extraout_x1_05;
		MethodInfo *extraout_x1_06;
		MethodInfo *method_03;
		MethodInfo *extraout_x1_07;
		MethodInfo *method_04;
		MethodInfo *extraout_x1_08;
		MethodInfo *extraout_x1_09;
		MethodInfo *extraout_x1_10;
		MethodInfo *method_05;
		MethodInfo *extraout_x1_11;
		MethodInfo *method_06;
		undefined4 extraout_var;
		undefined4 extraout_var_00;
		MethodInfo *method_07;
		MethodInfo *in_x3;
		MethodInfo *pMVar22;
		Wardraft_Maps_BreakableGlass_array *pWVar23;
		Wardraft_Maps_MapBreakables_o *pWVar24;
		ulong uVar25;
		System_Collections_Generic_List_ValueTuple_MapEventCode__byte____int___o *pSVar26;
		Wardraft_Maps_IMapEventTransport_o *pWVar27;
		Wardraft_Dev_BugFixPlayTests_o *__this_05;
		System_Text_StringBuilder_o *log;
		Wardraft_Maps_MapBreakables_o **ppWVar28;
		Wardraft_Maps_BreakableGlass_o **ppWVar29;
		Il2CppClass *pIVar30;
		Wardraft_Maps_CctvCamera_o *__this_06;
		Wardraft_Maps_RollDoor_o *__this_07;
		Wardraft_Maps_MapDoors_o **ppWVar31;
		Wardraft_Maps_MapDoors_o *x;
		Wardraft_Dev_BugFixPlayTests_FakeTransport_o **ppWVar32;
		Wardraft_Maps_CctvCamera_array *pWVar33;
		UnityEngine_Transform_o *pUVar34;
		Wardraft_Maps_RollDoor_array *pWVar35;
		Wardraft_Maps_RollDoor_o *__this_08;
		Wardraft_Maps_IMapEventTransport_o **ppWVar36;
		Wardraft_Dev_BugFixPlayTests_o *pWVar37;
		ulong uVar38;
		System_Collections_Generic_List_BreakableGlass__o **ppSVar39;
		System_Predicate_ValueTuple_MapEventCode__byte____int___o *pSVar40;
		Wardraft_Dev_BugFixPlayTests___c_o *pWVar41;
		undefined8 uVar42;
		Wardraft_Maps_BreakableGlass_array *pWVar43;
		float fVar44;
		float fVar45;
		float fVar46;
		float fVar47;
		undefined4 uVar48;
		undefined4 uVar49;
		undefined4 uVar50;
		undefined4 uVar52;
		undefined8 uVar51;
		float fVar53;
		undefined4 uVar54;
		undefined4 uVar55;
		float fVar56;
		UnityEngine_Vector3_o from;
		UnityEngine_Vector3_o UVar57;
		UnityEngine_Vector3_o forward;
		UnityEngine_Vector3_o position;
		UnityEngine_Vector3_o initialVelocity;
		UnityEngine_Vector2_o UVar58;
		UnityEngine_Quaternion_o rotation;
		undefined1 auVar59 [16];
		UnityEngine_Vector3_o to;
		UnityEngine_Vector3_o to_00;
		Wardraft_Maps_DoorRecord_o WVar60;
		Wardraft_Maps_GlassBreakRecord_o WStack_270;
		Wardraft_Maps_GlassBreakRecord_o WStack_248;
		Wardraft_Maps_GlassBreakRecord_o WStack_220;
		int iStack_1f8;
		undefined4 uStack_1f4;
		Wardraft_Maps_GlassBreakRecord_o WStack_1f0;
		Wardraft_Maps_GlassBreakRecord_o WStack_1c0;
		UnityEngine_RaycastHit_o UStack_190;
		Wardraft_Weapons_ShotContext_o WStack_160;
		Wardraft_Maps_GlassBreakRecord_o WStack_130;
		undefined2 uStack_104;
		undefined1 uStack_102;
		Wardraft_Maps_GlassBreakRecord_o WStack_100;
		Wardraft_Maps_GlassBreakRecord_o WStack_d0;

		WStack_d0.timeMs = 0;
		WStack_d0.actor = 0;
		WStack_100.timeMs = 0;
		WStack_100.actor = 0;
		uStack_102 = 0;
		uStack_104 = 0;
		WStack_130.timeMs = 0;
		WStack_130.actor = 0;
		WStack_160._32_8_ = 0;
		WStack_d0.impact.x = 0.0;
		WStack_d0.impact.y = 0.0;
		WStack_d0.id = 0;
		WStack_d0.cause = 0;
		WStack_d0._5_3_ = 0;
		WStack_d0.vec.z = 0.0;
		WStack_d0.seed = 0;
		WStack_d0.vec.x = 0.0;
		WStack_d0.vec.y = 0.0;
		WStack_100.impact.x = 0.0;
		WStack_100.impact.y = 0.0;
		WStack_100.id = 0;
		WStack_100.cause = 0;
		WStack_100._5_3_ = 0;
		WStack_100.vec.z = 0.0;
		WStack_100.seed = 0;
		WStack_100.vec.x = 0.0;
		WStack_100.vec.y = 0.0;
		WStack_130.impact.x = 0.0;
		WStack_130.impact.y = 0.0;
		WStack_130.id = 0;
		WStack_130.cause = 0;
		WStack_130._5_3_ = 0;
		WStack_130.vec.z = 0.0;
		WStack_130.seed = 0;
		WStack_130.vec.x = 0.0;
		WStack_130.vec.y = 0.0;
		WStack_160.gun = 0x0;
		WStack_160.data = 0x0;
		WStack_160.origin.y = 0.0;
		WStack_160.origin.z = 0.0;
		WStack_160.sequence = 0;
		WStack_160._18_2_ = 0;
		WStack_160.origin.x = 0.0;
		UStack_190.m_UV.y = 0.0;
		UStack_190.m_Collider = 0;
		UStack_190.m_UV.x = 0.0;
		UStack_190.m_Point.z = 0.0;
		UStack_190.m_Normal.x = 0.0;
		UStack_190.m_Point.x = 0.0;
		UStack_190.m_Point.y = 0.0;
		UStack_190.m_FaceID = 0;
		UStack_190.m_Distance = 0.0;
		UStack_190.m_Normal.y = 0.0;
		UStack_190.m_Normal.z = 0.0;
		if (5 < (uint)this.__1__state) {
			return false;
		}
		__this_05 = this.__4__this;
		switch(this.__1__state) {
		case 0:
			this.__1__state = -1;
			if (__this_05 != null) {
				log = __this_05.log;
				if ((Wardraft_Dev_WinterMapSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pSVar8 = Wardraft_Dev_WinterMapSelfTest.EnsureWinter(log);
				this.__2__current = pSVar8;
				func_0x026009b8(&this.__2__current,pSVar8);
				this.__1__state = 1;
				return true;
			}
			break;
		case 1:
			this.__1__state = -1;
			if ((Wardraft_Maps_MapBreakables_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Maps_MapBreakables_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			ppWVar28 = &this._mb_5__2;
			*ppWVar28 = Wardraft_Maps_MapBreakables._Current_k__BackingField;
			func_0x026009b8(ppWVar28);
			if ((Wardraft_Maps_MapDoors_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Maps_MapDoors_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			ppWVar31 = &this._md_5__3;
			*ppWVar31 = Wardraft_Maps_MapDoors._Current_k__BackingField;
			func_0x026009b8(ppWVar31);
			pWVar24 = this._mb_5__2;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar4 = UnityEngine_Object.op_Equality(pWVar24,null);
			if (!bVar4) {
				x = *ppWVar31;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar4 = UnityEngine_Object.op_Equality(x,null);
				if (!bVar4) {
					if ((Wardraft_Maps_MapEvents_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					ppWVar36 = &this._oldT_5__4;
					*ppWVar36 = Wardraft_Maps_MapEvents.Transport;
					func_0x026009b8(ppWVar36);
					auVar59 = func_0x02600c80(Wardraft_Dev_BugFixPlayTests_FakeTransport_TypeInfo);
					pWVar18 = auVar59._0_8_;
					Wardraft_Dev_BugFixPlayTests_FakeTransport.ctor(pWVar18,auVar59._8_8_);
					ppWVar32 = &this._fake_5__5;
					*ppWVar32 = pWVar18;
					func_0x026009b8(ppWVar32,pWVar18);
					Wardraft_Maps_MapEvents.Transport = *ppWVar32;
					func_0x026009b8(Wardraft_Maps_MapEvents_TypeInfo.static_fields);
					pSVar11 =  func_0x02600c80(System_Collections_Generic_List<BreakableGlass>_TypeInfo);
					System_Collections_Generic_List<object>.ctor(pSVar11,  Method_System_Collections_Generic_List<BreakableGlass>__ctor__);
					ppSVar39 = &this._panes_5__6;
					*ppSVar39 = pSVar11;
					func_0x026009b8(ppSVar39,pSVar11);
					if ((this._mb_5__2 == null) || (pWVar43 = this._mb_5__2.glass, pWVar43 == null)) break;
					if (0 < (int)pWVar43.Length) {
						uVar38 = 0;
						uVar25 = pWVar43.Length & 0xffffffff;
						do {
							if (uVar25 <= uVar38) goto code_r0x028f00b4;
							pWVar13 = pWVar43[uVar38];
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							bVar4 = UnityEngine_Object.op_Inequality(pWVar13,null);
							pMVar22 = Method_System_Collections_Generic_List<BreakableGlass>_Add__;
							if (bVar4) {
								if (pWVar13 == null) goto code_r0x028f00b0;
								if (pWVar13._Broken_k__BackingField == false) {
									pSVar11 = *ppSVar39;
									if (pSVar11 == null) goto code_r0x028f00b0;
									pWVar23 = pSVar11._items;
									pSVar11._version = pSVar11._version + 1;
									if (pWVar23 == null) goto code_r0x028f00b0;
									uVar5 = pSVar11._size;
									if (uVar5 < (uint)pWVar23.Length) {
										pSVar11._size = uVar5 + 1;
										pWVar23[(int)uVar5] = pWVar13;
										func_0x026009b8(pWVar23.m_Items + (int)uVar5,pWVar13);
									}
									else {
										System_Collections_Generic_List<object>.AddWithResize(pSVar11, pWVar13, *(MethodInfo_3555838 **) (*(long *)(*(long *)(pMVar22 + 0x20) + 0xc0) + 0x70));
									}
								}
							}
							uVar5 = (uint)pWVar43.Length;
							uVar25 = (ulong)uVar5;
							uVar38 = uVar38 + 1;
						} while ((long)uVar38 < (long)(int)uVar5);
					}
					pSVar11 = *ppSVar39;
					if (pSVar11 == null) break;
					if (pSVar11._size < 4) {
						if (__this_05 == null) break;
						Wardraft_Dev_BugFixPlayTests.Check(__this_05,false,"need 4 intact panes",in_x3);
						pWVar27 = *ppWVar36;
						if ((Wardraft_Maps_MapEvents_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						Wardraft_Maps_MapEvents.Transport = pWVar27;
						goto code_r0x028efea4;
					}
					pWVar13 =  System_Collections_Generic_List<object>.get_Item(pSVar11,0,  Method_System_Collections_Generic_List<BreakableGlass>_get_Item__);
					ppWVar29 = &this._g_5__7;
					*ppWVar29 = pWVar13;
					func_0x026009b8(ppWVar29,pWVar13);
					pUVar12 = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
					UnityEngine_GameObject.ctor(pUVar12,"__copyKnife");
					if (pUVar12 == null) break;
					pUVar34 = UnityEngine_GameObject.get_transform(pUVar12);
					this._knife_5__8 = pUVar34;
					func_0x026009b8(&this._knife_5__8,pUVar34);
					if ((this._g_5__7 == null) || (pUVar34 = UnityEngine_Component.get_transform(this._g_5__7), pUVar34 == null)) break;
					UVar57 = UnityEngine_Transform.get_forward(pUVar34);
					fVar56 = UVar57.z;
					fVar53 = UVar57.y;
					fVar44 = UVar57.x;
					if ((*ppWVar29 == null) || (pUVar34 = UnityEngine_Component.get_transform(*ppWVar29), pUVar34 == null)) break;
					UVar57 = UnityEngine_Transform.get_position(pUVar34);
					pWVar24 = *ppWVar28;
					if (pWVar24 == null) break;
					pUVar34 = this._knife_5__8;
					this._live0_5__9 = pWVar24._LiveBreaks_k__BackingField;
					this._rebuilt0_5__10 = pWVar24._Rebuilt_k__BackingField;
					this._crash0_5__11 = pWVar24._ShattersPlayed_k__BackingField;
					if ((Wardraft_Weapons_ThrownBreak_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					from.y = fVar53 * 0.25 + UVar57.y;
					from.x = fVar44 * 0.25 + UVar57.x;
					from.z = fVar56 * 0.25 + UVar57.z;
					to_00.y = UVar57.y - fVar53 * 0.15;
					to_00.x = UVar57.x - fVar44 * 0.15;
					to_00.z = UVar57.z - fVar56 * 0.15;
					bVar4 = Wardraft_Weapons_ThrownBreak.CopyMoved(pUVar34,from,to_00,0.013888889,false);
					pWVar13 = *ppWVar29;
					if (bVar4) {
						if (pWVar13 == null) break;
						if (pWVar13._Broken_k__BackingField == false) goto code_r0x028eff44;
						if (*ppWVar28 == null) break;
						bVar4 = (*ppWVar28)._LiveBreaks_k__BackingField == this._live0_5__9 + 1;
					}
					else {
						if (pWVar13 == null) break;
		code_r0x028eff44:
						bVar4 = false;
					}
					WStack_1c0.id = pWVar13.id;
					pIVar15 = func_0x02600b74(int_TypeInfo,&WStack_1c0);
					if (*ppWVar29 != null) {
						uStack_1f4 = CONCAT31(uStack_1f4._1_3_,(*ppWVar29)._Broken_k__BackingField);
						pIVar20 = func_0x02600b74(bool_TypeInfo,&uStack_1f4);
						pMVar22 = 0x0;
						pSVar16 = System_String.Format("remote knife COPY reaching pane {0}: broken in that frame ({1}), pieces + crash here",pIVar15,pIVar20);
						if (__this_05 != null) {
							Wardraft_Dev_BugFixPlayTests.Check(__this_05,bVar4,pSVar16,pMVar22);
							uStack_102 = 0;
							uStack_104 = 0;
							pWVar13 = *ppWVar29;
							if (pWVar13 != null) {
								iVar7 = pWVar13.id;
								UVar58 = Wardraft_Maps_BreakableGlass.ToPane(pWVar13,UVar57);
								if (*ppWVar29 != null) {
									iVar6 = (*ppWVar29).id;
									if ((Wardraft_Maps_MapBreakables_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									uVar5 = Wardraft_Maps_MapBreakables.GlassSeed(iVar6);
									if (*ppWVar32 != null) {
										iVar6 = Wardraft_Dev_BugFixPlayTests_FakeTransport.get_ServerTimeMs((ulong)uVar5, method_07);
										(this._rec_5__12).id = iVar7;
										(this._rec_5__12).cause = 2;
										this.__2__current = 0x0;
										(this._rec_5__12).impact.x = UVar58.x + 0.02;
										(this._rec_5__12).impact.y = UVar58.y + -0.01;
										(this._rec_5__12).vec.x = -fVar44;
										(this._rec_5__12).vec.y = -fVar53;
										(this._rec_5__12).vec.z = -fVar56;
										(this._rec_5__12).seed = uVar5;
										(this._rec_5__12).timeMs = iVar6 + -0x78;
										*(undefined2 *)&(this._rec_5__12).field_0x5 = uStack_104;
										(this._rec_5__12).field_0x7 = uStack_102;
										(this._rec_5__12).actor = 0;
										func_0x026009b8(&this.__2__current,0);
										this.__1__state = 2;
										return true;
									}
								}
							}
						}
					}
					break;
				}
			}
			if (__this_05 != null) {
				Wardraft_Dev_BugFixPlayTests.Check(__this_05,false,"needs Map_Winter (breakables + doors)",in_x3);
				return false;
			}
			break;
		case 2:
			WStack_1c0.impact = (this._rec_5__12).impact;
			WStack_1c0.id = (this._rec_5__12).id;
			WStack_1c0.cause = (this._rec_5__12).cause;
			WStack_1c0._5_3_ = *(undefined3 *)&(this._rec_5__12).field_0x5;
			WStack_1c0._24_8_ = *(undefined8 *)&(this._rec_5__12).vec.z;
			WStack_1c0.vec.x = (this._rec_5__12).vec.x;
			WStack_1c0.vec.y = (this._rec_5__12).vec.y;
			WStack_1c0.timeMs = (this._rec_5__12).timeMs;
			WStack_1c0.actor = (this._rec_5__12).actor;
			this.__1__state = -1;
			if ((Wardraft_Dev_BugFixPlayTests_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				method = extraout_x1_00;
			}
			WStack_1f0.impact = WStack_1c0.impact;
			WStack_1f0.id = WStack_1c0.id;
			WStack_1f0.cause = WStack_1c0.cause;
			WStack_1f0._5_3_ = WStack_1c0._5_3_;
			WStack_1f0.vec.z = WStack_1c0.vec.z;
			WStack_1f0.seed = WStack_1c0.seed;
			WStack_1f0.vec.x = WStack_1c0.vec.x;
			WStack_1f0.vec.y = WStack_1c0.vec.y;
			WStack_1f0.timeMs = WStack_1c0.timeMs;
			WStack_1f0.actor = WStack_1c0.actor;
			pSVar14 = Wardraft_Dev_BugFixPlayTests.GlassMsg(&WStack_1f0,method);
			if ((Wardraft_Maps_MapEvents_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Maps_MapEvents_TypeInfo);
			}
			Wardraft_Maps_MapEvents.Receive(3,0xab,pSVar14);
			pWVar24 = this._mb_5__2;
			if (pWVar24 != null) {
				if ((pWVar24._Rebuilt_k__BackingField == this._rebuilt0_5__10) && (pWVar24._LiveBreaks_k__BackingField == this._live0_5__9 + 1)) {
					if (pWVar24._ShattersPlayed_k__BackingField == this._crash0_5__11 + 1) {
						if (this._g_5__7 == null) break;
						bVar4 = Wardraft_Maps_MapBreakables.TryGetRecord(pWVar24,this._g_5__7.id,&WStack_d0);
						if (bVar4) {
							bVar4 = WStack_d0.actor == 3;
						}
						else {
							bVar4 = false;
						}
					}
					else {
						bVar4 = false;
					}
				}
				else {
					bVar4 = false;
				}
				args = func_0x02600adc(object___TypeInfo,4);
				if (this._mb_5__2 != null) {
					WStack_1c0.id = this._mb_5__2._Rebuilt_k__BackingField - this._rebuilt0_5__10;
					pIVar15 = func_0x02600b74(int_TypeInfo,&WStack_1c0);
					if (args != null) {
						if ((pIVar15 != null) && (lVar9 = func_0x02600b70(pIVar15,(((args.obj).klass)._1).element_class), lVar9 == 0))
						{
		code_r0x028f00b8:
							uVar21 = func_0x02600cac();
							FUN_02600b5c(uVar21,0);
						}
						if ((int)args.Length == 0) {
		code_r0x028f00b4:
							ThrowIndexOutOfRangeException();
						}
						args[0] = pIVar15;
						func_0x026009b8(args.m_Items,pIVar15);
						if (this._mb_5__2 != null) {
							uStack_1f4 = this._mb_5__2._LiveBreaks_k__BackingField - this._live0_5__9;
							pIVar15 = func_0x02600b74(int_TypeInfo,&uStack_1f4);
							if ((pIVar15 != null) && (lVar9 = func_0x02600b70(pIVar15,(((args.obj).klass)._1).element_class), lVar9 == 0)) goto code_r0x028f00b8;
							if ((uint)args.Length < 2) goto code_r0x028f00b4;
							args[1] = pIVar15;
							func_0x026009b8(args.m_Items + 1,pIVar15);
							if (this._mb_5__2 != null) {
								iStack_1f8 = this._mb_5__2._ShattersPlayed_k__BackingField - this._crash0_5__11;
								pIVar15 = func_0x02600b74(int_TypeInfo,&iStack_1f8);
								if ((pIVar15 != null) && (lVar9 = func_0x02600b70(pIVar15,(((args.obj).klass)._1).element_class), lVar9 == 0)) goto code_r0x028f00b8;
								if ((uint)args.Length < 3) goto code_r0x028f00b4;
								args[2] = pIVar15;
								func_0x026009b8(args.m_Items + 2,pIVar15);
								ppWVar29 = &this._g_5__7;
								if ((*ppWVar29 != null) && (this._mb_5__2 != null)) {
									pMVar22 = 0x0;
									bVar3 = Wardraft_Maps_MapBreakables.TryGetRecord(this._mb_5__2,(*ppWVar29).id,&WStack_100);
									pSVar16 = "the thrower's record then CONFIRMS it: no rebuild ({0}), no second break / crash ({1} / {2}), agreed record = theirs (actor {3})";
									iVar7 = WStack_100.actor;
									if (!bVar3) {
										iVar7 = -1;
									}
									WStack_1c0.id = iVar7;
									pIVar15 = func_0x02600b74(int_TypeInfo,&WStack_1c0);
									if ((pIVar15 != null) && (lVar9 = func_0x02600b70(pIVar15,(((args.obj).klass)._1).element_class), lVar9 == 0)) goto code_r0x028f00b8;
									if ((uint)args.Length < 4) goto code_r0x028f00b4;
									args[3] = pIVar15;
									func_0x026009b8(args.m_Items + 3,pIVar15);
									pSVar16 = System_String.Format(pSVar16,args);
									if (__this_05 != null) {
										Wardraft_Dev_BugFixPlayTests.Check(__this_05,bVar4,pSVar16,pMVar22);
										pUVar34 = this._knife_5__8;
										if (pUVar34 != null) {
											pUVar10 =  UnityEngine_Component.get_gameObject(pUVar34);
											if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c(UnityEngine_Object_TypeInfo);
											}
											UnityEngine_Object.Destroy(pUVar10);
											this._g_5__7 = 0x0;
											func_0x026009b8(ppWVar29,0);
											this._knife_5__8 = 0x0;
											func_0x026009b8(&this._knife_5__8,0);
											(this._rec_5__12).timeMs = 0;
											(this._rec_5__12).actor = 0;
											(this._rec_5__12).impact.x = 0.0;
											(this._rec_5__12).impact.y = 0.0;
											(this._rec_5__12).id = 0;
											(this._rec_5__12).cause = 0;
											*(undefined3 *)&(this._rec_5__12).field_0x5 = 0;
											*(undefined8 *)&(this._rec_5__12).vec.z = 0;
											(this._rec_5__12).vec.x = 0.0;
											(this._rec_5__12).vec.y = 0.0;
											if (this._panes_5__6 != null) {
												pWVar13 =  System_Collections_Generic_List<object>.get_Item( this._panes_5__6,1,  Method_System_Collections_Generic_List<BreakableGlass>_get_Item__);
												*ppWVar29 = pWVar13;
												func_0x026009b8(ppWVar29,pWVar13);
												if ((*ppWVar29 != null) && (pUVar34 = UnityEngine_Component.get_transform(*ppWVar29), pUVar34 != null)) {
													UVar57 = UnityEngine_Transform.get_forward(pUVar34);
													pWVar13 = this._g_5__7;
													(this._n_5__13).x = UVar57.x;
													(this._n_5__13).y = UVar57.y;
													(this._n_5__13).z = UVar57.z;
													if ((pWVar13 != null) && (pUVar34 = UnityEngine_Component.get_transform(pWVar13), pUVar34 != null)) {
														UVar57 = UnityEngine_Transform.get_position(pUVar34);
														(this._c_5__14).x = UVar57.x;
														(this._c_5__14).y = UVar57.y;
														(this._c_5__14).z = UVar57.z;
														uStack_104 = 0;
														uStack_102 = 0;
														pWVar13 = this._g_5__7;
														if (pWVar13 != null) {
															iVar7 = pWVar13.id;
															UVar58 = Wardraft_Maps_BreakableGlass.ToPane(pWVar13,UVar57);
															if (this._g_5__7 != null) {
																uVar50 = (this._n_5__13).x;
																uVar52 = (this._n_5__13).y;
																fVar44 = (this._n_5__13).z;
																iVar6 = this._g_5__7.id;
																if ((Wardraft_Maps_MapBreakables_TypeInfo._2).cctor_finished == 0) {
																	func_0x02600b6c();
																}
																uVar5 = Wardraft_Maps_MapBreakables.GlassSeed(iVar6);
																if (this._fake_5__5 != null) {
																	uVar51._0_4_ = -(float)uVar50;
																	uVar51._4_4_ = -(float)uVar52;
																	WStack_220.timeMs = Wardraft_Dev_BugFixPlayTests_FakeTransport.get_ServerTimeMs( (ulong)uVar5,method_00);
																	uStack_1f4 = CONCAT22(CONCAT11(uStack_1f4._3_1_,uStack_102), uStack_104);
																	pMVar22 = extraout_x1_01;
																	if ((Wardraft_Dev_BugFixPlayTests_TypeInfo._2).cctor_finished == 0)
																	{
																		func_0x02600b6c(Wardraft_Dev_BugFixPlayTests_TypeInfo);
																		pMVar22 = extraout_x1_02;
																	}
																	WStack_220.cause = 2;
																	WStack_220._5_2_ = (undefined2)uStack_1f4;
																	WStack_220._7_1_ = uStack_1f4._2_1_;
																	WStack_220.actor = 0;
																	WStack_220.id = iVar7;
																	WStack_220.impact = UVar58;
																	WStack_220.vec._0_8_ = uVar51;
																	WStack_220.vec.z = -fVar44;
																	WStack_220.seed = uVar5;
																	pSVar14 = Wardraft_Dev_BugFixPlayTests.GlassMsg(&WStack_220,pMVar22);
																	if ((Wardraft_Maps_MapEvents_TypeInfo._2).cctor_finished == 0) {
																		func_0x02600b6c(Wardraft_Maps_MapEvents_TypeInfo);
																	}
																	Wardraft_Maps_MapEvents.Receive(3,0xab,pSVar14);
																	if (*ppWVar29 != null) {
																		this._waited_5__15 = (bool)((*ppWVar29)._Broken_k__BackingField ^ 1);
																		pIVar15 =  func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
																		UnityEngine_WaitForSeconds.ctor(pIVar15,0.2);
																		this.__2__current = pIVar15;
																		func_0x026009b8(&this.__2__current,pIVar15);
																		this.__1__state = 3;
																		return true;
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
			break;
		case 3:
			ppWVar29 = &this._g_5__7;
			this.__1__state = -1;
			if (*ppWVar29 == null) break;
			bVar4 = (*ppWVar29)._Broken_k__BackingField;
			pUVar12 = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
			UnityEngine_GameObject.ctor(pUVar12,"__copyKnife2");
			if (pUVar12 == null) break;
			pUVar34 = UnityEngine_GameObject.get_transform(pUVar12);
			fVar44 = (this._c_5__14).y;
			fVar53 = (this._c_5__14).z;
			fVar56 = (this._n_5__13).x;
			fVar45 = (this._n_5__13).y;
			fVar47 = (this._n_5__13).z;
			fVar46 = (this._c_5__14).x;
			if ((Wardraft_Weapons_ThrownBreak_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			UVar57.y = fVar44 + fVar45 * 0.3;
			UVar57.x = fVar46 + fVar56 * 0.3;
			UVar57.z = fVar53 + fVar47 * 0.3;
			to.y = fVar44 - fVar45 * 0.1;
			to.x = fVar46 - fVar56 * 0.1;
			to.z = fVar53 - fVar47 * 0.1;
			Wardraft_Weapons_ThrownBreak.CopyMoved(pUVar34,UVar57,to,0.013888889,false);
			if ((this._waited_5__15 & (bVar4 ^ 1U)) == 0) {
		code_r0x028eea78:
				bVar4 = false;
			}
			else {
				pWVar13 = *ppWVar29;
				if (pWVar13 == null) break;
				if (pWVar13._Broken_k__BackingField == false) goto code_r0x028eea78;
				if (this._mb_5__2 == null) break;
				in_x3 = 0x0;
				bVar4 = Wardraft_Maps_MapBreakables.TryGetRecord(this._mb_5__2,pWVar13.id,&WStack_130);
				if (bVar4) {
					bVar4 = WStack_130.actor == 3;
				}
				else {
					bVar4 = false;
				}
			}
			if ((__this_05 == null) || (Wardraft_Dev_BugFixPlayTests.Check(__this_05,bVar4,"record before the copy: the pane waits (0.2 s later still whole), breaks the moment the copy reaches it, with the thrower's record",in_x3), pUVar34 == null)) break;
			pUVar10 =  UnityEngine_Component.get_gameObject(pUVar34);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			UnityEngine_Object.Destroy(pUVar10);
			this._g_5__7 = 0x0;
			func_0x026009b8(ppWVar29,0);
			pSVar11 = this._panes_5__6;
			*(undefined8 *)&(this._n_5__13).z = 0;
			(this._n_5__13).x = 0.0;
			(this._n_5__13).y = 0.0;
			(this._c_5__14).y = 0.0;
			(this._c_5__14).z = 0.0;
			if (pSVar11 == null) break;
			pWVar13 =  System_Collections_Generic_List<object>.get_Item(pSVar11,2,  Method_System_Collections_Generic_List<BreakableGlass>_get_Item__);
			*ppWVar29 = pWVar13;
			func_0x026009b8(ppWVar29,pWVar13);
			uStack_102 = 0;
			uStack_104 = 0;
			pWVar13 = *ppWVar29;
			if (pWVar13 == null) break;
			iVar7 = pWVar13.id;
			if (cRam0000000005e092cf == '\0') {
				func_0x02600a0c(&UnityEngine_Vector2_TypeInfo);
				cRam0000000005e092cf = '\x01';
				pWVar13 = *ppWVar29;
			}
			if (pWVar13 == null) break;
			UVar58 = UnityEngine_Vector2.zeroVector;
			pUVar34 = UnityEngine_Component.get_transform(pWVar13);
			if (pUVar34 == null) break;
			UVar57 = UnityEngine_Transform.get_forward(pUVar34);
			if (*ppWVar29 == null) break;
			iVar6 = (*ppWVar29).id;
			if ((Wardraft_Maps_MapBreakables_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			uVar5 = Wardraft_Maps_MapBreakables.GlassSeed(iVar6);
			if (this._fake_5__5 == null) break;
			iVar6 = Wardraft_Dev_BugFixPlayTests_FakeTransport.get_ServerTimeMs((ulong)uVar5,method_01);
			fVar44 = UnityEngine_Time.get_time();
			this._t0_5__16 = fVar44;
			WStack_1c0.id._2_1_ = uStack_102;
			WStack_1c0.id._0_2_ = uStack_104;
			pMVar22 = extraout_x1_03;
			if ((Wardraft_Dev_BugFixPlayTests_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pMVar22 = extraout_x1_04;
			}
			WStack_248.cause = 2;
			WStack_248._5_2_ = (undefined2)WStack_1c0.id;
			WStack_248._7_1_ = WStack_1c0.id._2_1_;
			WStack_248.actor = 0;
			WStack_248.id = iVar7;
			WStack_248.impact = UVar58;
			WStack_248.vec.x = -UVar57.x;
			WStack_248.vec.y = -UVar57.y;
			WStack_248.vec.z = -UVar57.z;
			WStack_248.seed = uVar5;
			WStack_248.timeMs = iVar6;
			pSVar14 = Wardraft_Dev_BugFixPlayTests.GlassMsg(&WStack_248,pMVar22);
			if ((Wardraft_Maps_MapEvents_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Maps_MapEvents_TypeInfo);
			}
			Wardraft_Maps_MapEvents.Receive(3,0xab,pSVar14);
			goto code_r0x028eefe8;
		case 4:
			this.__1__state = -1;
		code_r0x028eefe8:
			ppWVar29 = &this._g_5__7;
			pWVar13 = *ppWVar29;
			if (pWVar13 == null) break;
			if (pWVar13._Broken_k__BackingField == false) {
				fVar44 = UnityEngine_Time.get_time();
				if (fVar44 - this._t0_5__16 < 2.0) {
					this.__2__current = 0x0;
					func_0x026009b8(&this.__2__current,0);
					iVar7 = 4;
					goto code_r0x028ef310;
				}
				pWVar13 = *ppWVar29;
				if (pWVar13 == null) break;
			}
			if (pWVar13._Broken_k__BackingField == false) {
				bVar4 = false;
			}
			else {
				fVar44 = UnityEngine_Time.get_time();
				bVar4 = fVar44 - this._t0_5__16 <= 0.70000005;
			}
			fVar44 = UnityEngine_Time.get_time();
			WStack_1c0.id = (int)(fVar44 - this._t0_5__16);
			pIVar15 = func_0x02600b74(float_TypeInfo,&WStack_1c0);
			uStack_1f4 = 0x3f19999a;
			pIVar20 = func_0x02600b74(float_TypeInfo,&uStack_1f4);
			pMVar22 = 0x0;
			pSVar16 = System_String.Format("record without a copy: broken after {0:F2} s (<= {1} s)",pIVar15,pIVar20);
			if (__this_05 == null) break;
			Wardraft_Dev_BugFixPlayTests.Check(__this_05,bVar4,pSVar16,pMVar22);
			this._g_5__7 = 0x0;
			func_0x026009b8(ppWVar29,0);
			if (this._panes_5__6 == null) break;
			pWVar13 =  System_Collections_Generic_List<object>.get_Item(this._panes_5__6,3,  Method_System_Collections_Generic_List<BreakableGlass>_get_Item__);
			*ppWVar29 = pWVar13;
			func_0x026009b8(ppWVar29,pWVar13);
			if ((*ppWVar29 == null) || (pUVar34 = UnityEngine_Component.get_transform(*ppWVar29), pUVar34 == null)) break;
			UVar57 = UnityEngine_Transform.get_forward(pUVar34);
			pWVar13 = this._g_5__7;
			(this._c_5__14).x = UVar57.x;
			(this._c_5__14).y = UVar57.y;
			(this._c_5__14).z = UVar57.z;
			if ((pWVar13 == null) || (pUVar34 = UnityEngine_Component.get_transform(pWVar13), pUVar34 == null)) break;
			UVar57 = UnityEngine_Transform.get_position(pUVar34);
			(this._n_5__13).x = UVar57.x;
			(this._n_5__13).y = UVar57.y;
			(this._n_5__13).z = UVar57.z;
			__this_00 = Wardraft_Network_Items_ItemPrefabLibrary.Get();
			if (__this_00 == null) break;
			iVar7 = Wardraft_Network_Items_ItemPrefabLibrary.IndexOf(__this_00,"Glock");
			pUVar12 = Wardraft_Network_Items_ItemPrefabLibrary.Prefab(__this_00,iVar7);
			if (((pUVar12 == null) || (pIVar15 = UnityEngine_GameObject.GetComponent<object>(pUVar12, Method_UnityEngine_GameObject_GetComponent<Gun>__), pIVar15 == null)) || (pIVar30 = pIVar15[2].klass, pIVar30 == null)) break;
			fVar46 = (this._n_5__13).z;
			fVar44 = (this._c_5__14).x;
			fVar56 = (this._n_5__13).x;
			fVar45 = (this._n_5__13).y;
			fVar53 = (this._c_5__14).y;
			fVar47 = (this._c_5__14).z;
			pIVar15 = *(Il2CppObject **)&(pIVar30._1).this_arg.bits;
			forward.x = -fVar44;
			forward.y = -fVar53;
			forward.z = -fVar47;
			rotation = UnityEngine_Quaternion.LookRotation(forward);
			if ((Wardraft_Effects_PrefabPool_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			position.y = fVar45 + fVar53 * 3.0;
			position.x = fVar56 + fVar44 * 3.0;
			position.z = fVar46 + fVar47 * 3.0;
			__this_01 =  Wardraft_Effects_PrefabPool.Spawn<object>(pIVar15,position,rotation,0x40, Method_Wardraft_Effects_PrefabPool_Spawn<Bullet>__);
			fVar44 = *(float *)&(pIVar30._1).element_class;
			uVar48 = (this._c_5__14).x;
			uVar49 = (this._c_5__14).y;
			fVar53 = (this._c_5__14).z;
			mask.m_Mask = *(int *)((long)&(pIVar30._1).castClass + 4);
			WStack_160._32_8_ = 0;
			WStack_160.origin.y = 0.0;
			WStack_160.origin.z = 0.0;
			WStack_160.sequence = 0;
			WStack_160._18_2_ = 0;
			WStack_160.origin.x = 0.0;
			WStack_160.gun = 0x0;
			WStack_160.data = pIVar30;
			func_0x026009b8(&WStack_160,pIVar30);
			WStack_160._32_8_ = WStack_160._32_8_ & 0xffffffffffffff00;
			if (__this_01 == null) break;
			initialVelocity.z = fVar44 * -fVar53;
			initialVelocity.x = -(float)uVar48 * fVar44;
			initialVelocity.y = -(float)uVar49 * fVar44;
			Wardraft_Weapons_Bullet.Launch(__this_01,initialVelocity,1.0,mask,&WStack_160);
			fVar44 = UnityEngine_Time.get_time();
			this._t0_5__16 = fVar44;
		code_r0x028ef2cc:
			ppWVar29 = &this._g_5__7;
			if (*ppWVar29 == null) break;
			if (((*ppWVar29)._Broken_k__BackingField == false) && (fVar44 = UnityEngine_Time.get_time(), fVar44 - this._t0_5__16 < 1.0)) {
				this.__2__current = 0x0;
				func_0x026009b8(&this.__2__current,0);
				iVar7 = 5;
		code_r0x028ef310:
				this.__1__state = iVar7;
				return true;
			}
			fVar44 = UnityEngine_Time.get_time();
			pWVar24 = this._mb_5__2;
			if (pWVar24 == null) break;
			fVar53 = this._t0_5__16;
			iVar7 = pWVar24._ShattersPlayed_k__BackingField;
			iVar6 = pWVar24._Rebuilt_k__BackingField;
			uStack_102 = 0;
			uStack_104 = 0;
			pWVar13 = *ppWVar29;
			if (pWVar13 == null) break;
			iVar2 = pWVar13.id;
			UVar58 = Wardraft_Maps_BreakableGlass.ToPane(pWVar13,this._n_5__13);
			if (this._g_5__7 == null) break;
			uVar54 = (this._c_5__14).x;
			uVar55 = (this._c_5__14).y;
			fVar56 = (this._c_5__14).z;
			paneId = this._g_5__7.id;
			if ((Wardraft_Maps_MapBreakables_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			uVar5 = Wardraft_Maps_MapBreakables.GlassSeed(paneId);
			if (this._fake_5__5 == null) break;
			uVar21._0_4_ = -(float)uVar54;
			uVar21._4_4_ = -(float)uVar55;
			WStack_270.timeMs = Wardraft_Dev_BugFixPlayTests_FakeTransport.get_ServerTimeMs((ulong)uVar5,method_02);
			WStack_270.timeMs = WStack_270.timeMs + -0x1e;
			WStack_1c0.id._2_1_ = uStack_102;
			WStack_1c0.id._0_2_ = uStack_104;
			pMVar22 = extraout_x1_05;
			if ((Wardraft_Dev_BugFixPlayTests_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Dev_BugFixPlayTests_TypeInfo);
				pMVar22 = extraout_x1_06;
			}
			WStack_270.cause = 0;
			WStack_270._5_2_ = (undefined2)WStack_1c0.id;
			WStack_270._7_1_ = WStack_1c0.id._2_1_;
			WStack_270.actor = 0;
			WStack_270.id = iVar2;
			WStack_270.impact = UVar58;
			WStack_270.vec._0_8_ = uVar21;
			WStack_270.vec.z = -fVar56;
			WStack_270.seed = uVar5;
			pSVar14 = Wardraft_Dev_BugFixPlayTests.GlassMsg(&WStack_270,pMVar22);
			if ((Wardraft_Maps_MapEvents_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Maps_MapEvents_TypeInfo);
			}
			pMVar22 = 0x0;
			Wardraft_Maps_MapEvents.Receive(3,0xab,pSVar14);
			if (*ppWVar29 == null) break;
			bVar4 = (*ppWVar29)._Broken_k__BackingField;
			fVar44 = fVar44 - fVar53;
			pWVar1 = 0x0;
			if (bVar4 != false) {
				pWVar1 = __this_05;
			}
			bVar3 = false;
			pWVar37 = __this_05;
			if ((fVar44 < 0.1) && (bVar4 != false)) {
				pWVar24 = this._mb_5__2;
				if (pWVar24 == null) break;
				pWVar37 = pWVar1;
				if (pWVar24._ShattersPlayed_k__BackingField == iVar7) {
					bVar3 = pWVar24._Rebuilt_k__BackingField == iVar6;
				}
				else {
					bVar3 = false;
				}
			}
			WStack_1c0.id = (int)(fVar44 * 1000.0);
			pIVar15 = func_0x02600b74(float_TypeInfo,&WStack_1c0);
			pSVar16 = System_String.Format("remote bullet COPY breaks the pane when it reaches it ({0:F0} ms), the shooter's record only confirms (no 2nd crash / rebuild)",pIVar15);
			if (pWVar37 == null) break;
			Wardraft_Dev_BugFixPlayTests.Check(pWVar37,bVar3,pSVar16,pMVar22);
			this._g_5__7 = 0x0;
			func_0x026009b8(ppWVar29,0);
			pWVar24 = this._mb_5__2;
			*(undefined8 *)&(this._n_5__13).z = 0;
			(this._n_5__13).x = 0.0;
			(this._n_5__13).y = 0.0;
			(this._c_5__14).y = 0.0;
			(this._c_5__14).z = 0.0;
			if ((pWVar24 == null) || (pWVar33 = pWVar24.cameras, pWVar33 == null)) break;
			if (0 < (int)pWVar33.Length) {
				uVar38 = 0;
				uVar25 = pWVar33.Length & 0xffffffff;
				do {
					if (uVar25 <= uVar38) goto code_r0x028f00b4;
					__this_06 = pWVar33[uVar38];
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar4 = UnityEngine_Object.op_Inequality(__this_06,null);
					if (bVar4) {
						if (__this_06 == null) goto code_r0x028f00b0;
						if (__this_06._Broken_k__BackingField == false) goto code_r0x028ef5a0;
					}
					uVar5 = (uint)pWVar33.Length;
					uVar25 = (ulong)uVar5;
					uVar38 = uVar38 + 1;
				} while ((long)uVar38 < (long)(int)uVar5);
			}
			__this_06 = 0x0;
		code_r0x028ef5a0:
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar4 = UnityEngine_Object.op_Inequality(__this_06,null);
			if (bVar4) {
				if (__this_06 == null) break;
				pUVar34 = __this_06.view;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar4 = UnityEngine_Object.op_Inequality(pUVar34,null);
				if (!bVar4) goto code_r0x028ef7a0;
				__this_02 =  UnityEngine_Component.GetComponentInChildren<object>(__this_06,  Method_UnityEngine_Component_GetComponentInChildren<CctvHitPart>__);
				iVar7 = __this_06._Breaks_k__BackingField;
				UStack_190.m_Point.z = 0.0;
				UStack_190.m_Normal.x = 0.0;
				UStack_190.m_Point.x = 0.0;
				UStack_190.m_Point.y = 0.0;
				UStack_190.m_FaceID = 0;
				UStack_190.m_Normal.y = 0.0;
				UStack_190.m_Normal.z = 0.0;
				UStack_190.m_UV.y = 0.0;
				UStack_190.m_Collider = 0;
				UStack_190.m_Distance = 0.0;
				UStack_190.m_UV.x = 0.0;
				if (__this_02 == null) break;
				Wardraft_Maps_CctvHitPart.OnBulletHit(__this_02,&UStack_190,UnityEngine_Vector3.downVector,false);
				bVar4 = __this_06._Broken_k__BackingField;
				pWVar17 =  func_0x02600c80(Wardraft_Network_Items_NetWriter_TypeInfo);
				Wardraft_Network_Items_NetWriter.ctor(pWVar17);
				if (pWVar17 == null) break;
				Wardraft_Network_Items_NetWriter.Byte(pWVar17,(byte)__this_06.id);
				Wardraft_Network_Items_NetWriter.Bool(pWVar17,true);
				if (this._fake_5__5 == null) break;
				iVar6 = Wardraft_Dev_BugFixPlayTests_FakeTransport.get_ServerTimeMs(__this_03,method_03);
				Wardraft_Network_Items_NetWriter.Int(pWVar17,iVar6 + -0x28);
				iVar6 = __this_06.id;
				if ((Wardraft_Maps_MapBreakables_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				iVar6 = Wardraft_Maps_MapBreakables.CameraSeed(iVar6);
				Wardraft_Network_Items_NetWriter.UShort(pWVar17,(short)iVar6);
				Wardraft_Network_Items_NetWriter.Byte(pWVar17,0);
				Wardraft_Network_Items_NetWriter.Direction(pWVar17,UnityEngine_Vector3.downVector);
				pSVar14 = Wardraft_Network_Items_NetWriter.ToArray(pWVar17);
				if ((Wardraft_Maps_MapEvents_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Maps_MapEvents_TypeInfo);
				}
				Wardraft_Maps_MapEvents.Receive(3,0xac,pSVar14);
				if (bVar4 == false) {
					bVar4 = false;
				}
				else {
					bVar4 = __this_06._Breaks_k__BackingField == iVar7 + 1;
				}
				pSVar16 = Wardraft_Maps_CctvCamera.get_Label(__this_06);
				WStack_1c0.id = __this_06._Breaks_k__BackingField - iVar7;
				pIVar15 = func_0x02600b74(int_TypeInfo,&WStack_1c0);
				pMVar22 = 0x0;
				pSVar16 = System_String.Format("remote bullet COPY breaks camera {0} at once; the shooter's message confirms it (breaks +{1})",pSVar16,pIVar15);
				if (__this_05 == null) break;
			}
			else {
		code_r0x028ef7a0:
				if (__this_05 == null) break;
				bVar4 = false;
				pSVar16 = "no working camera to test";
			}
			Wardraft_Dev_BugFixPlayTests.Check(__this_05,bVar4,pSVar16,pMVar22);
			if ((this._md_5__3 != null) && (pWVar35 = this._md_5__3.doors, pWVar35 != null)) {
				pWVar18 = extraout_x0;
				pMVar22 = extraout_x1_07;
				if (0 < (int)pWVar35.Length) {
					uVar38 = 0;
					uVar25 = pWVar35.Length & 0xffffffff;
					do {
						if (uVar25 <= uVar38) goto code_r0x028f00b4;
						__this_07 = pWVar35[uVar38];
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar4 = UnityEngine_Object.op_Inequality(__this_07,null);
						pWVar18 = (ulong)bVar4;
						pMVar22 = method_04;
						if (bVar4) {
							if ((this._fake_5__5 == null) || (iVar7 = Wardraft_Dev_BugFixPlayTests_FakeTransport.get_ServerTimeMs(0x1,method_04), __this_07 == null)) goto code_r0x028f00b0;
							bVar4 = Wardraft_Maps_RollDoor.IdleAt(__this_07,iVar7);
							pWVar18 = (ulong)bVar4;
							pMVar22 = extraout_x1_08;
							if (bVar4) goto code_r0x028ef8b4;
						}
						uVar5 = (uint)pWVar35.Length;
						uVar25 = (ulong)uVar5;
						uVar38 = uVar38 + 1;
					} while ((long)uVar38 < (long)(int)uVar5);
				}
				__this_07 = 0x0;
		code_r0x028ef8b4:
				if (this._fake_5__5 != null) {
					iVar7 = Wardraft_Dev_BugFixPlayTests_FakeTransport.get_ServerTimeMs(pWVar18,pMVar22);
					if ((this._fake_5__5 != null) && (pSVar26 = this._fake_5__5.sent, pSVar26 != null)) {
						iVar6 = pSVar26._size;
						pSVar26._size = 0;
						pSVar26._version = pSVar26._version + 1;
						if (0 < iVar6) {
							System_Array.Clear(pSVar26._items,0,iVar6);
						}
						if (((this._md_5__3 != null) && (Wardraft_Maps_MapDoors.RequestToggle(this._md_5__3,__this_07), __this_07 != null)) && (this._fake_5__5 != null)) {
							bVar4 = __this_07._Moving_k__BackingField;
							pSVar26 = this._fake_5__5.sent;
							if ((Wardraft_Dev_BugFixPlayTests_<>c_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							pSVar40 = Wardraft_Dev_BugFixPlayTests_<>c.__9__22_0;
							if (pSVar40 == null) {
								if ((Wardraft_Dev_BugFixPlayTests_<>c_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								pWVar41 = Wardraft_Dev_BugFixPlayTests_<>c.__9;
								pSVar40 =  func_0x02600c80(System_Predicate<ValueTuple<MapEventCode,_byte[],_int>>_TypeInfo);
								FUN_0391f3d0(pSVar40,pWVar41,Method_Wardraft_Dev_BugFixPlayTests_<>c_<Breaks>b__22_0__,0);
								ppSVar19 = &Wardraft_Dev_BugFixPlayTests_<>c.__9__22_0;
								*ppSVar19 = pSVar40;
								func_0x026009b8(ppSVar19,pSVar40);
							}
							if (pSVar26 != null) {
								FUN_03575e4c(&WStack_1c0,pSVar26,pSVar40, Method_System_Collections_Generic_List<ValueTuple<MapEventCode,_byte[],_int>>_Find__);
								UVar58 = WStack_1c0.impact;
								uVar42._0_1_ = (__this_07._Record_k__BackingField).targetOpen;
								uVar42._1_3_ = *(undefined3 *)&(__this_07._Record_k__BackingField).field_0x1;
								uVar42._4_4_ = (__this_07._Record_k__BackingField).startMs;
								iVar6 = (__this_07._Record_k__BackingField).presser;
								pWVar17 =  func_0x02600c80(Wardraft_Network_Items_NetWriter_TypeInfo);
								Wardraft_Network_Items_NetWriter.ctor(pWVar17);
								if (pWVar17 != null) {
									Wardraft_Network_Items_NetWriter.Byte(pWVar17,1);
									Wardraft_Network_Items_NetWriter.Byte(pWVar17,(byte)__this_07.id);
									Wardraft_Network_Items_NetWriter.Bool(pWVar17,(bool)((undefined1)uVar42 & 1));
									Wardraft_Network_Items_NetWriter.Int(pWVar17,uVar42._4_4_);
									Wardraft_Network_Items_NetWriter.Int(pWVar17,iVar6);
									pSVar14 = Wardraft_Network_Items_NetWriter.ToArray(pWVar17);
									if ((Wardraft_Maps_MapEvents_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c(Wardraft_Maps_MapEvents_TypeInfo);
									}
									Wardraft_Maps_MapEvents.Receive(1,0xb0,pSVar14);
									bVar3 = false;
									if ((bVar4 != false) && (UVar58 != (UnityEngine_Vector2_o)0x0)) {
										if (*(int *)((long)UVar58 + 0x18) < 5) {
											bVar3 = false;
										}
										else {
											bVar3 = (__this_07._Record_k__BackingField).startMs == uVar42._4_4_;
										}
									}
									WStack_1c0.id._0_1_ = bVar4;
									pIVar15 = func_0x02600b74(bool_TypeInfo,&WStack_1c0);
									pSVar16 = "door press (non-master): moving in the same frame ({0}), press time sent ({1} bytes), master's echo = no change";
									if (UVar58 == (UnityEngine_Vector2_o)0x0) {
										iVar6 = 0;
									}
									else {
										iVar6 = *(int *)((long)UVar58 + 0x18);
									}
									WStack_1c0.id = iVar6;
									pIVar20 = func_0x02600b74(int_TypeInfo,&WStack_1c0);
									pMVar22 = 0x0;
									pSVar16 = System_String.Format(pSVar16,pIVar15,pIVar20);
									if (__this_05 != null) {
										Wardraft_Dev_BugFixPlayTests.Check(__this_05,bVar3,pSVar16,pMVar22);
										pWVar17 =  func_0x02600c80(Wardraft_Network_Items_NetWriter_TypeInfo);
										Wardraft_Network_Items_NetWriter.ctor(pWVar17);
										if (pWVar17 != null) {
											Wardraft_Network_Items_NetWriter.Byte(pWVar17,1);
											Wardraft_Network_Items_NetWriter.Byte(pWVar17,(byte)__this_07.id);
											uVar5 = ~(uint)uVar42 & 1;
											Wardraft_Network_Items_NetWriter.Bool(pWVar17,SUB41(uVar5,0));
											Wardraft_Network_Items_NetWriter.Int(pWVar17,iVar7 + -100000);
											Wardraft_Network_Items_NetWriter.Int(pWVar17,1);
											pSVar14 = Wardraft_Network_Items_NetWriter.ToArray(pWVar17);
											if ((Wardraft_Maps_MapEvents_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c(Wardraft_Maps_MapEvents_TypeInfo);
											}
											pMVar22 = 0x0;
											Wardraft_Maps_MapEvents.Receive(1,0xb0,pSVar14);
											if ((*(uint *)&__this_07._Record_k__BackingField & 1) == uVar5) {
												bVar4 = __this_07._Moving_k__BackingField == false;
											}
											else {
												bVar4 = false;
											}
											if (__this_05 != null) {
												Wardraft_Dev_BugFixPlayTests.Check(__this_05,bVar4,"refused press: the door goes back to the master's state",pMVar22);
												if (this._fake_5__5 != null)
												{
													this._fake_5__5._LocalActor_k__BackingField = 1;
													if ((this._md_5__3 != null) && (pWVar35 = this._md_5__3.doors, pWVar35 != null)) {
														pWVar18 = extraout_x0_00;
														pMVar22 = extraout_x1_09;
														if (0 < (int)pWVar35.Length) {
															uVar38 = 0;
															uVar25 = pWVar35.Length & 0xffffffff;
															do {
																if (uVar25 <= uVar38) goto code_r0x028f00b4;
																__this_08 = pWVar35[uVar38];
																if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
																	func_0x02600b6c();
																}
																bVar4 = UnityEngine_Object.op_Inequality(__this_08, 0x0);
																pWVar18 = (ulong)bVar4;
																pMVar22 = extraout_x1_10;
																if (bVar4) {
																	if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
																		func_0x02600b6c();
																	}
																	bVar4 = UnityEngine_Object.op_Inequality(__this_08, __this_07);
																	pWVar18 =  (ulong)bVar4;
																	pMVar22 = method_05;
																	if (bVar4) {
																		if ((this._fake_5__5 == null) || (iVar7 = Wardraft_Dev_BugFixPlayTests_FakeTransport.get_ServerTimeMs(0x1,method_05), __this_08 == null)) goto code_r0x028f00b0;
																		bVar4 = Wardraft_Maps_RollDoor.IdleAt(__this_08,iVar7);
																		pWVar18 =  (ulong)bVar4;
																		pMVar22 = extraout_x1_11;
																		if (bVar4) goto code_r0x028efcf8;
																	}
																}
																uVar5 = (uint)pWVar35.Length;
																uVar25 = (ulong)uVar5;
																uVar38 = uVar38 + 1;
															} while ((long)uVar38 < (long)(int)uVar5);
														}
														__this_08 = 0x0;
		code_r0x028efcf8:
														if (this._fake_5__5 != null) {
															iVar7 = Wardraft_Dev_BugFixPlayTests_FakeTransport.get_ServerTimeMs(pWVar18,pMVar22);
															pWVar17 =  func_0x02600c80(Wardraft_Network_Items_NetWriter_TypeInfo);
															Wardraft_Network_Items_NetWriter.ctor(pWVar17);
															if ((__this_08 != null) && (pWVar17 != null)) {
																Wardraft_Network_Items_NetWriter.Byte(pWVar17,(byte)__this_08.id);
																Wardraft_Network_Items_NetWriter.Int(pWVar17,iVar7 + -0x50);
																pSVar14 = Wardraft_Network_Items_NetWriter.ToArray(pWVar17);
																if ((Wardraft_Maps_MapEvents_TypeInfo._2).cctor_finished == 0) {
																	func_0x02600b6c(Wardraft_Maps_MapEvents_TypeInfo);
																}
																pMVar22 = 0x0;
																Wardraft_Maps_MapEvents.Receive(2,0xaf,pSVar14);
																if (__this_08._Moving_k__BackingField == false) {
																	bVar4 = false;
																}
																else {
																	bVar4 = (__this_08._Record_k__BackingField).presser == 2 && iVar7 + -0x50 == (__this_08._Record_k__BackingField).startMs;
																}
																if (this._fake_5__5 != null) {
																	iVar7 = Wardraft_Dev_BugFixPlayTests_FakeTransport.get_ServerTimeMs(__this_04,method_06);
																	WStack_1c0.id = iVar7 - (__this_08._Record_k__BackingField).startMs;
																	pIVar15 = func_0x02600b74(int_TypeInfo,&WStack_1c0);
																	pSVar16 = System_String.Format("master starts the move from the presser's press time ({0} ms ago) = what the presser already shows",pIVar15);
																	Wardraft_Dev_BugFixPlayTests.Check(__this_05,bVar4,pSVar16,pMVar22);
																	WVar60 = Wardraft_Maps_DoorRecord.get_StartOpen();
																	if (this._fake_5__5 != null) {
																		iVar7 = Wardraft_Dev_BugFixPlayTests_FakeTransport.get_ServerTimeMs(WVar60._0_8_,  CONCAT44(extraout_var,WVar60.presser));
																		Wardraft_Maps_RollDoor.Apply(__this_07,WVar60,iVar7,false,false);
																		WVar60 = Wardraft_Maps_DoorRecord.get_StartOpen();
																		if (this._fake_5__5 != null) {
																			iVar7 = Wardraft_Dev_BugFixPlayTests_FakeTransport.get_ServerTimeMs(WVar60._0_8_,  CONCAT44(extraout_var_00,WVar60.presser));
																			Wardraft_Maps_RollDoor.Apply(__this_08,WVar60,iVar7,false,false);
																			pWVar27 = this._oldT_5__4;
																			if ((Wardraft_Maps_MapEvents_TypeInfo._2).cctor_finished == 0)
																			{
																				func_0x02600b6c();
																			}
																			Wardraft_Maps_MapEvents.Transport = pWVar27;
		code_r0x028efea4:
																			func_0x026009b8(Wardraft_Maps_MapEvents_TypeInfo.static_fields, pWVar27);
																			return false;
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
			break;
		case 5:
			this.__1__state = -1;
			goto code_r0x028ef2cc;
		}
		code_r0x028f00b0:
		ThrowNullReferenceException();
	}

	[DebuggerHidden]
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current()
	{
		return this.__2__current;
	}

	[DebuggerHidden]
	private void System.Collections.IEnumerator.Reset()
	{
		System_NotSupportedException_o *__this_00;
		undefined8 uVar1;

		func_0x02600a20(&System_NotSupportedException_TypeInfo);
		__this_00 = func_0x02600c80();
		System_NotSupportedException.ctor(__this_00);
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_BugFixPlayTests_<Breaks>d__22_System_Collections_IEnumerator_Reset__);
		FUN_02600b5c(__this_00,uVar1);
	}

	[DebuggerHidden]
	private object System.Collections.IEnumerator.get_Current()
	{
		return this.__2__current;
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class BugFixPlayTests.<Reconnect>d__26 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 812
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public BugFixPlayTests <>4__this; // 0x20
	private FusionSession <s>5__2; // 0x28
	private float <t0>5__3; // 0x30
	private string <session>5__4; // 0x38
	private float <t1>5__5; // 0x40
	private bool <reconnecting>5__6; // 0x44

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	public void .ctor(int <>1__state)
	{
		System_Object.ctor(this);
		this.__1__state = __1__state;
		return;
	}

	[DebuggerHidden]
	private void System.IDisposable.Dispose()
	{
		return;
	}

	private bool MoveNext()
	{
		bool bVar1;
		int iVar2;
		Fusion_NetworkRunner_o *__this_00;
		UnityEngine_WaitForSecondsRealtime_o *__this_01;
		System_String_o *pSVar3;
		System_Object_array *args;
		long lVar4;
		Il2CppObject *pIVar5;
		undefined8 uVar6;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *in_x3;
		System_String_o **ppSVar7;
		Wardraft_Dev_BugFixPlayTests_o *__this_02;
		System_Text_StringBuilder_o *__this_03;
		Wardraft_Network_FusionSession_o **ppWVar8;
		Wardraft_Network_FusionSession_o *x;
		float fVar9;
		int iStack_40;
		undefined1 auStack_3c [4];
		float fStack_38;
		int iStack_34;

		if (3 < (uint)this.__1__state) {
			return false;
		}
		__this_02 = this.__4__this;
		switch(this.__1__state) {
		case 0:
			this.__1__state = -1;
			if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Network_FusionSession_TypeInfo,method);
				method = extraout_x1_00;
			}
			if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Network_FusionSession_TypeInfo,method);
			}
			ppWVar8 = &this._s_5__2;
			*ppWVar8 = Wardraft_Network_FusionSession._Main_k__BackingField;
			func_0x026009b8(ppWVar8);
			x = *ppWVar8;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Equality(x,null);
			if (!bVar1) {
				fVar9 = UnityEngine_Time.get_realtimeSinceStartup();
				this._t0_5__3 = fVar9;
				goto code_r0x028f02d8;
			}
			if (__this_02 == null) goto code_r0x028f0724;
			ppSVar7 = &"no FusionSession";
			break;
		case 1:
			this.__1__state = -1;
		code_r0x028f02d8:
			if (this._s_5__2 == null) goto code_r0x028f0724;
			bVar1 = Wardraft_Network_FusionSession.get_InOnlineSession(this._s_5__2);
			if ((!bVar1) && (fVar9 = UnityEngine_Time.get_realtimeSinceStartup(), fVar9 - this._t0_5__3 < 30.0)) {
				this.__2__current = 0x0;
				func_0x026009b8(&this.__2__current,0);
				this.__1__state = 1;
				return true;
			}
			if (this._s_5__2 == null) goto code_r0x028f0724;
			bVar1 = Wardraft_Network_FusionSession.get_InOnlineSession(this._s_5__2);
			if (bVar1) {
				if (this._s_5__2 != null) {
					pSVar3 = Wardraft_Network_FusionSession.get_SessionName(this._s_5__2);
					ppSVar7 = &this._session_5__4;
					*ppSVar7 = pSVar3;
					func_0x026009b8(ppSVar7,pSVar3);
					if ((this._s_5__2 != null) && (iVar2 = Wardraft_Network_FusionSession.get_LocalActor(this._s_5__2), __this_02 != null)) {
						__this_03 = __this_02.log;
						pSVar3 = *ppSVar7;
						iStack_34 = iVar2;
						pIVar5 = func_0x02600b74(int_TypeInfo,&iStack_34);
						pSVar3 = System_String.Format("  online in session '{0}' as actor {1}",pSVar3,pIVar5);
						if (__this_03 != null) {
							System_Text_StringBuilder.AppendLine(__this_03,pSVar3);
							if ((this._s_5__2 != null) && (__this_00 = this._s_5__2._Runner_k__BackingField, __this_00 != null)) {
								Fusion_NetworkRunner.Shutdown(__this_00,true,0x12,false);
								fVar9 = UnityEngine_Time.get_realtimeSinceStartup();
								this._t1_5__5 = fVar9;
								__this_01 =  func_0x02600c80(UnityEngine_WaitForSecondsRealtime_TypeInfo);
								UnityEngine_WaitForSecondsRealtime.ctor(__this_01,0.5);
								this.__2__current = __this_01;
								func_0x026009b8(&this.__2__current,__this_01);
								this.__1__state = 2;
								return true;
							}
						}
					}
				}
				goto code_r0x028f0724;
			}
			if (__this_02 == null) goto code_r0x028f0724;
			ppSVar7 = &"not online (needs an online session in the editor)";
			break;
		case 2:
			this.__1__state = -1;
			if (this._s_5__2 == null) goto code_r0x028f0724;
			bVar1 = Wardraft_Network_FusionSession.get_Reconnecting(this._s_5__2);
			if (bVar1) {
				bVar1 = true;
			}
			else {
				if (this._s_5__2 == null) goto code_r0x028f0724;
				bVar1 = this._s_5__2._State_k__BackingField != 0;
			}
			this._reconnecting_5__6 = bVar1;
			goto code_r0x028f046c;
		case 3:
			this.__1__state = -1;
		code_r0x028f046c:
			if (this._s_5__2 == null) goto code_r0x028f0724;
			bVar1 = Wardraft_Network_FusionSession.get_InOnlineSession(this._s_5__2);
			if ((!bVar1) && (fVar9 = UnityEngine_Time.get_realtimeSinceStartup(), fVar9 - this._t1_5__5 < 40.0)) {
				this.__2__current = 0x0;
				func_0x026009b8(&this.__2__current,0);
				this.__1__state = 3;
				return true;
			}
			if (this._reconnecting_5__6 == false) {
		code_r0x028f0500:
				bVar1 = false;
			}
			else {
				if (this._s_5__2 == null) goto code_r0x028f0724;
				bVar1 = Wardraft_Network_FusionSession.get_InOnlineSession(this._s_5__2);
				if (!bVar1) goto code_r0x028f0500;
				if (this._s_5__2 == null) goto code_r0x028f0724;
				pSVar3 = Wardraft_Network_FusionSession.get_SessionName(this._s_5__2);
				bVar1 = System_String.op_Equality(pSVar3,this._session_5__4);
			}
			args = func_0x02600adc(object___TypeInfo,5);
			if ((this._s_5__2 == null) || (args == null)) goto code_r0x028f0724;
			pSVar3 = this._s_5__2._LastDisconnectReason_k__BackingField;
			if ((pSVar3 != null) && (lVar4 = func_0x02600b70(pSVar3,(((args.obj).klass)._1).element_class), lVar4 == 0)) {
		code_r0x028f072c:
				uVar6 = func_0x02600cac();
				FUN_02600b5c(uVar6,0);
			}
			if ((int)args.Length == 0) {
		code_r0x028f0728:
				ThrowIndexOutOfRangeException();
			}
			args[0] = pSVar3;
			func_0x026009b8(args.m_Items,pSVar3);
			fStack_38 = UnityEngine_Time.get_realtimeSinceStartup();
			fStack_38 = fStack_38 - this._t1_5__5;
			pIVar5 = func_0x02600b74(float_TypeInfo,&fStack_38);
			if ((pIVar5 != null) && (lVar4 = func_0x02600b70(pIVar5,(((args.obj).klass)._1).element_class), lVar4 == 0)) goto code_r0x028f072c;
			if ((uint)args.Length < 2) goto code_r0x028f0728;
			args[1] = pIVar5;
			func_0x026009b8(args.m_Items + 1,pIVar5);
			if (this._s_5__2 == null) {
		code_r0x028f0724:
				ThrowNullReferenceException();
			}
			pSVar3 = Wardraft_Network_FusionSession.get_SessionName(this._s_5__2);
			if ((pSVar3 != null) && (lVar4 = func_0x02600b70(pSVar3,(((args.obj).klass)._1).element_class), lVar4 == 0)) goto code_r0x028f072c;
			if ((uint)args.Length < 3) goto code_r0x028f0728;
			args[2] = pSVar3;
			func_0x026009b8(args.m_Items + 2,pSVar3);
			if (this._s_5__2 == null) goto code_r0x028f0724;
			pSVar3 = Wardraft_Network_FusionSession.get_SessionName(this._s_5__2);
			auStack_3c[0] = System_String.op_Equality(pSVar3,this._session_5__4);
			pIVar5 = func_0x02600b74(bool_TypeInfo,auStack_3c);
			if ((pIVar5 != null) && (lVar4 = func_0x02600b70(pIVar5,(((args.obj).klass)._1).element_class), lVar4 == 0)) goto code_r0x028f072c;
			if ((uint)args.Length < 4) goto code_r0x028f0728;
			args[3] = pIVar5;
			func_0x026009b8(args.m_Items + 3,pIVar5);
			if (this._s_5__2 == null) goto code_r0x028f0724;
			iStack_40 = Wardraft_Network_FusionSession.get_LocalActor(this._s_5__2);
			pIVar5 = func_0x02600b74(int_TypeInfo,&iStack_40);
			if ((pIVar5 != null) && (lVar4 = func_0x02600b70(pIVar5,(((args.obj).klass)._1).element_class), lVar4 == 0)) goto code_r0x028f072c;
			if ((uint)args.Length < 5) goto code_r0x028f0728;
			args[4] = pIVar5;
			func_0x026009b8(args.m_Items + 4,pIVar5);
			pSVar3 = System_String.Format("after an unexpected disconnect ({0}) it rejoined by itself in {1:F1} s: session '{2}' (same: {3}), now actor {4}",args);
			if (__this_02 == null) goto code_r0x028f0724;
			goto code_r0x028f0704;
		}
		pSVar3 = *ppSVar7;
		bVar1 = false;
		code_r0x028f0704:
		Wardraft_Dev_BugFixPlayTests.Check(__this_02,bVar1,pSVar3,in_x3);
		return false;
	}

	[DebuggerHidden]
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current()
	{
		return this.__2__current;
	}

	[DebuggerHidden]
	private void System.Collections.IEnumerator.Reset()
	{
		System_NotSupportedException_o *__this_00;
		undefined8 uVar1;

		func_0x02600a20(&System_NotSupportedException_TypeInfo);
		__this_00 = func_0x02600c80();
		System_NotSupportedException.ctor(__this_00);
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_BugFixPlayTests_<Reconnect>d__26_System_Collections_IEnumerator_Reset__);
		FUN_02600b5c(__this_00,uVar1);
	}

	[DebuggerHidden]
	private object System.Collections.IEnumerator.get_Current()
	{
		return this.__2__current;
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class BugFixPlayTests.<Throws>d__19 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 813
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public BugFixPlayTests <>4__this; // 0x20
	private BugFixPlayTests.<>c__DisplayClass19_0 <>8__1; // 0x28
	private ItemNetwork <net>5__2; // 0x30
	private NetworkDemoDriver <demo>5__3; // 0x38
	private Vector3 <o>5__4; // 0x40
	private Vector3[] <spots>5__5; // 0x50
	private int <throws>5__6; // 0x58
	private int <stops>5__7; // 0x5C
	private int <rescues0>5__8; // 0x60
	private int <oldFalse>5__9; // 0x64
	private int <oldSampled>5__10; // 0x68
	private int <impacts>5__11; // 0x6C
	private List<string> <lines>5__12; // 0x70
	private NetworkedGrabbable <copy>5__13; // 0x78
	private NetworkedGrabbable <ng>5__14; // 0x80
	private MethodInfo <interp>5__15; // 0x88
	private int <delay>5__16; // 0x90
	private Func<float, Vector3> <P>5__17; // 0x98
	private int <baseMs>5__18; // 0xA0
	private Vector3 <last>5__19; // 0xA4
	private bool <froze>5__20; // 0xB0
	private float <worstOff>5__21; // 0xB4
	private int <frames>5__22; // 0xB8
	private float <tStart>5__23; // 0xBC
	private string[] <>7__wrap23; // 0xC0
	private int <>7__wrap24; // 0xC8
	private string <key>5__26; // 0xD0
	private Vector3[] <>7__wrap26; // 0xD8
	private int <>7__wrap27; // 0xE0
	private Vector3 <sp>5__29; // 0xE4
	private Vector3 <start>5__30; // 0xF0
	private int <k>5__31; // 0xFC
	private float <yaw>5__32; // 0x100
	private float <pitch>5__33; // 0x104
	private float <speed>5__34; // 0x108
	private Vector3 <dir>5__35; // 0x10C
	private NetworkedGrabbable <item>5__36; // 0x118
	private Rigidbody <body>5__37; // 0x120
	private BugFixPlayTests.Watch <w>5__38; // 0x128
	private int <r0>5__39; // 0x130
	private int <i0>5__40; // 0x134
	private Vector3 <prevV>5__41; // 0x138
	private int <prevContacts>5__42; // 0x144
	private bool <stopped>5__43; // 0x148
	private string <why>5__44; // 0x150
	private float <t0>5__45; // 0x158
	private List<Vector3> <path>5__46; // 0x160

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	public void .ctor(int <>1__state)
	{
		System_Object.ctor(this);
		this.__1__state = __1__state;
		return;
	}

	[DebuggerHidden]
	private void System.IDisposable.Dispose()
	{
		return;
	}

	private bool MoveNext()
	{
		UnityEngine_Rigidbody_o **ppUVar1;
		uint uVar2;
		ushort uVar3;
		ushort uVar4;
		long lVar5;
		Il2CppType *handle;
		Wardraft_Interaction_ItemWorldGuard_c *pWVar6;
		MethodInfo *pMVar7;
		bool bVar8;
		int iVar9;
		System_Collections_IEnumerator_o *pSVar10;
		UnityEngine_GameObject_o *__this_00;
		Wardraft_Dev_BugFixPlayTests_Watch_o *pWVar11;
		Wardraft_Interaction_ItemWorldGuard_o *__this_01;
		System_Type_o *pSVar12;
		System_Reflection_MethodInfo_o *__this_02;
		System_Reflection_MethodInfo_o *pSVar13;
		UnityEngine_Rigidbody_o *pUVar14;
		long lVar15;
		VirtualInvokeData *pVVar16;
		UnityEngine_Transform_o *pUVar17;
		System_Array_o *array;
		System_Object_array *pSVar18;
		long lVar19;
		Il2CppObject *pIVar20;
		Il2CppObject *pIVar21;
		Il2CppObject *pIVar22;
		System_String_o *pSVar23;
		UnityEngine_Collider_o *pUVar24;
		UnityEngine_Transform_o *pUVar25;
		UnityEngine_WaitForFixedUpdate_o *pUVar26;
		undefined8 uVar27;
		MethodInfo *extraout_x1;
		MethodInfo *in_x3;
		char cVar28;
		byte bVar29;
		int iVar30;
		uint uVar31;
		Wardraft_Interaction_Grabbable_o *pWVar32;
		Wardraft_Dev_BugFixPlayTests___c__DisplayClass19_0_o *pWVar33;
		Wardraft_Network_Items_IItemTransport_c *pWVar34;
		System_Func_float__Vector3__o *pSVar35;
		ulong uVar36;
		UnityEngine_Quaternion_StaticFields *pUVar37;
		Wardraft_Interaction_ItemWorldGuard_StaticFields *pWVar38;
		ulong uVar39;
		UnityEngine_Vector3_array *pUVar40;
		System_String_array *pSVar41;
		int *piVar42;
		System_Collections_Generic_List_Vector3__o *pSVar43;
		Wardraft_Dev_NetworkDemoDriver_o *pWVar44;
		System_Collections_Generic_List_string__o *pSVar45;
		System_Text_StringBuilder_o *pSVar46;
		int iVar47;
		Wardraft_Network_Items_ItemNetwork_o **ppWVar48;
		Wardraft_Maps_MapDefinition_o *x;
		Wardraft_Network_Items_IItemTransport_o *pWVar49;
		Wardraft_Network_Items_ItemNetwork_o *pWVar50;
		Wardraft_Network_Items_NetworkedGrabbable_o **ppWVar51;
		System_Func_float__Vector3__o **ppSVar52;
		Wardraft_Dev_NetworkDemoDriver_o **ppWVar53;
		Wardraft_Dev_BugFixPlayTests_o *__this_03;
		Wardraft_Network_Items_NetworkedGrabbable_o *pWVar54;
		byte bVar55;
		undefined4 uVar56;
		undefined4 uVar57;
		float fVar58;
		double dVar59;
		System_Collections_Generic_List_T__o *pSVar60;
		undefined4 uVar61;
		float fVar62;
		undefined4 uVar64;
		System_Collections_Generic_List_T__o *pSVar63;
		undefined4 uVar65;
		undefined4 uVar66;
		float fVar67;
		double dVar68;
		float fVar69;
		float fVar70;
		float fVar71;
		float fVar72;
		float fVar73;
		UnityEngine_Quaternion_o UVar74;
		UnityEngine_Vector3_o value;
		UnityEngine_Vector3_o item;
		UnityEngine_Vector3_o UVar75;
		UnityEngine_Vector3_o position;
		UnityEngine_Vector3_o euler;
		UnityEngine_Vector3_o UVar76;
		UnityEngine_Vector3_o position_00;
		float fStack_1f0;
		undefined4 uStack_1ec;
		undefined4 uStack_1e8;
		Wardraft_Network_Items_ItemNetwork_SpawnOptions_o WStack_1e0;
		int iStack_1a4;
		int iStack_1a0;
		int iStack_19c;
		uint uStack_198;
		float fStack_194;
		Wardraft_Network_Items_ItemNetwork_SpawnOptions_o WStack_190;
		System_Collections_Generic_List_Enumerator_T__o SStack_160;
		System_Collections_Generic_List_Enumerator_T__o SStack_140;
		UnityEngine_RaycastHit_o UStack_120;
		UnityEngine_RaycastHit_o UStack_f0;
		undefined8 uStack_c0;
		undefined4 uStack_b8;
		undefined4 uStack_b4;
		undefined7 uStack_b0;
		long lStack_a8;

		lVar5 = tpidr_el0;
		lStack_a8 = *(long *)(lVar5 + 0x28);
		SStack_140._list = 0x0;
		SStack_140._index = 0;
		SStack_140._version = 0;
		UStack_f0.m_UV.y = 0.0;
		UStack_f0.m_Collider = 0;
		UStack_f0.m_UV.x = 0.0;
		UStack_f0.m_Point.z = 0.0;
		UStack_f0.m_Normal.x = 0.0;
		UStack_f0.m_Point.x = 0.0;
		UStack_f0.m_Point.y = 0.0;
		UStack_f0.m_FaceID = 0;
		UStack_f0.m_Distance = 0.0;
		UStack_f0.m_Normal.y = 0.0;
		UStack_f0.m_Normal.z = 0.0;
		UStack_120.m_UV.y = 0.0;
		UStack_120.m_Collider = 0;
		UStack_120.m_UV.x = 0.0;
		UStack_120.m_Point.z = 0.0;
		UStack_120.m_Normal.x = 0.0;
		UStack_120.m_Point.x = 0.0;
		UStack_120.m_Point.y = 0.0;
		UStack_120.m_FaceID = 0;
		UStack_120.m_Distance = 0.0;
		UStack_120.m_Normal.y = 0.0;
		UStack_120.m_Normal.z = 0.0;
		SStack_140._current = 0x0;
		if (7 < (uint)this.__1__state) {
		LAB_028f2928:
			bVar8 = false;
			goto LAB_028f2968;
		}
		__this_03 = this.__4__this;
		switch(this.__1__state) {
		case 0:
			this.__1__state = -1;
			pWVar33 =  func_0x02600c80(Wardraft_Dev_BugFixPlayTests_<>c__DisplayClass19_0_TypeInfo);
			System_Object.ctor(pWVar33);
			this.__8__1 = pWVar33;
			func_0x026009b8(&this.__8__1,pWVar33);
			if (__this_03 == null) goto LAB_028f2554;
			pSVar46 = __this_03.log;
			if ((Wardraft_Dev_WinterMapSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar10 = Wardraft_Dev_WinterMapSelfTest.EnsureWinter(pSVar46);
			this.__2__current = pSVar10;
			func_0x026009b8(&this.__2__current,pSVar10);
			bVar8 = true;
			this.__1__state = 1;
			goto LAB_028f2968;
		case 1:
			this.__1__state = -1;
			ppWVar48 = &this._net_5__2;
			*ppWVar48 = Wardraft_Network_Items_ItemNetwork._Main_k__BackingField;
			func_0x026009b8(ppWVar48);
			pSVar23 = "needs the offline Winter session";
			if (*ppWVar48 != null) {
				x = Wardraft_Maps_MapState._Current_k__BackingField;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar8 = UnityEngine_Object.op_Equality(x,null);
				pSVar23 = "needs the offline Winter session";
				if (!bVar8) {
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pWVar44 =  UnityEngine_Object.FindObjectOfType<object>( Method_UnityEngine_Object_FindObjectOfType<NetworkDemoDriver>__);
					ppWVar53 = &this._demo_5__3;
					*ppWVar53 = pWVar44;
					func_0x026009b8(ppWVar53,pWVar44);
					bVar8 = UnityEngine_Object.op_Inequality(*ppWVar53,null);
					if (bVar8) {
						if (*ppWVar53 == null) goto LAB_028f2554;
						UnityEngine_Behaviour.set_enabled(*ppWVar53,false);
					}
					if ((x == null) || (pUVar17 = UnityEngine_Component.get_transform(x), pUVar17 == null)) goto LAB_028f2554;
					UVar75 = UnityEngine_Transform.get_position(pUVar17);
					(this._o_5__4).x = UVar75.x;
					(this._o_5__4).y = UVar75.y;
					(this._o_5__4).z = UVar75.z;
					pUVar40 = func_0x02600adc(UnityEngine_Vector3___TypeInfo,4);
					if (pUVar40 == null) goto LAB_028f2554;
					uVar31 = (uint)pUVar40.Length;
					if (uVar31 != 0) {
						pUVar40[0].z = 0.0;
						pUVar40[0].x = 0.0;
						pUVar40[0].y = 2.2;
						if (uVar31 != 1) {
							pUVar40[1].z = -30.0;
							pUVar40[1].x = -30.0;
							pUVar40[1].y = 2.2;
							if (2 < uVar31) {
								pUVar40[2].z = 25.0;
								pUVar40[2].x = 30.0;
								pUVar40[2].y = 2.2;
								if (uVar31 != 3) {
									pUVar40[3].z = 30.0;
									pUVar40[3].x = -20.0;
									pUVar40[3].y = 6.0;
									this._spots_5__5 = pUVar40;
									func_0x026009b8();
									pSVar41 = func_0x02600adc(string___TypeInfo,3);
									if (pSVar41 == null) goto LAB_028f2554;
									if ((int)pSVar41.Length != 0) {
										pSVar41[0] = "Knife";
										func_0x026009b8(pSVar41.m_Items);
										if (1 < (uint)pSVar41.Length) {
											pSVar41[1] = "Glock";
											func_0x026009b8(pSVar41.m_Items + 1);
											if (2 < (uint)pSVar41.Length) {
												pSVar41[2] = "GlockMag";
												func_0x026009b8();
												this._throws_5__6 = 0;
												this._stops_5__7 = 0;
												if ((Wardraft_Interaction_ItemWorldGuard_TypeInfo._2).cctor_finished == 0) {
													func_0x02600b6c();
												}
												iVar9 = Wardraft_Interaction_ItemWorldGuard.Rescues;
												this._oldSampled_5__10 = 0;
												this._impacts_5__11 = 0;
												this._rescues0_5__8 = iVar9;
												this._oldFalse_5__9 = 0;
												pSVar45 =  func_0x02600c80(System_Collections_Generic_List<string>_TypeInfo);
												System_Collections_Generic_List<object>.ctor(pSVar45,  Method_System_Collections_Generic_List<string>__ctor__);
												this._lines_5__12 = pSVar45;
												func_0x026009b8(&this._lines_5__12,pSVar45);
												this.__7__wrap23 = pSVar41;
												func_0x026009b8(&this.__7__wrap23,pSVar41);
												uVar31 = 0;
												this.__7__wrap24 = 0;
												while( true ) {
													pSVar41 = this.__7__wrap23;
													if (pSVar41 == null) break;
													uVar2 = (uint)pSVar41.Length;
													if ((int)uVar2 <= (int)uVar31) {
														this.__7__wrap23 = 0x0;
														func_0x026009b8(&this.__7__wrap23,0);
														if (this._lines_5__12 != null) {
															System_Collections_Generic_List<object>.GetEnumerator(&SStack_160,  this._lines_5__12,  Method_System_Collections_Generic_List<string>_GetEnumerator__);
															SStack_140._index = SStack_160._index;
															SStack_140._version = SStack_160._version;
															SStack_140._list = SStack_160._list;
															SStack_140._current = SStack_160._current;
															while (bVar8 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_140, 

																										Method_System_Collections_Generic_List_Enumerator<string>_MoveNext__), bVar8) {
																System_Text_StringBuilder.AppendLine(__this_03.log,SStack_140._current);
															}
															System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_140,  Method_System_Collections_Generic_List_Enumerator<string>_Dispose__);
															if (this._throws_5__6 < 0x60) {
																bVar8 = false;
															}
															else {
																bVar8 = this._stops_5__7 == 0;
															}
															pSVar18 = func_0x02600adc(object___TypeInfo,4);
															fStack_1f0 = (float)this._throws_5__6;
															pIVar20 = func_0x02600b74(int_TypeInfo,&fStack_1f0);
															if (pSVar18 == null) break;
															if ((pIVar20 != null) && (lVar15 = func_0x02600b70(pIVar20,(((pSVar18.obj).klass)._1). element_class), lVar15 == 0)) goto LAB_028f2ca0;
															if ((int)pSVar18.Length == 0) goto LAB_028f2c9c;
															pSVar18[0] = pIVar20;
															func_0x026009b8(pSVar18.m_Items,pIVar20);
															fStack_194 = (float)this._stops_5__7;
															pIVar20 = func_0x02600b74(int_TypeInfo,&fStack_194);
															if ((pIVar20 != null) && (lVar15 = func_0x02600b70(pIVar20,(((pSVar18.obj).klass)._1). element_class), lVar15 == 0)) goto LAB_028f2ca0;
															if ((uint)pSVar18.Length < 2) goto LAB_028f2c9c;
															pSVar18[1] = pIVar20;
															func_0x026009b8(pSVar18.m_Items + 1,pIVar20);
															if ((Wardraft_Interaction_ItemWorldGuard_TypeInfo._2).cctor_finished == 0) {
																func_0x02600b6c();
															}
															uStack_198 = Wardraft_Interaction_ItemWorldGuard_TypeInfo.static_fields .Rescues - this._rescues0_5__8;
															pIVar20 = func_0x02600b74(int_TypeInfo,&uStack_198);
															if ((pIVar20 != null) && (lVar15 = func_0x02600b70(pIVar20,(((pSVar18.obj).klass)._1). element_class), lVar15 == 0)) goto LAB_028f2ca0;
															if ((uint)pSVar18.Length < 3) goto LAB_028f2c9c;
															pSVar18[2] = pIVar20;
															func_0x026009b8(pSVar18.m_Items + 2,pIVar20);
															iStack_19c = this._impacts_5__11;
															pIVar20 = func_0x02600b74(int_TypeInfo,&iStack_19c);
															if ((pIVar20 != null) && (lVar15 = func_0x02600b70(pIVar20,(((pSVar18.obj).klass)._1). element_class), lVar15 == 0)) goto LAB_028f2ca0;
															if ((uint)pSVar18.Length < 4) goto LAB_028f2c9c;
															pSVar18[3] = pIVar20;
															func_0x026009b8(pSVar18.m_Items + 3,pIVar20);
															pSVar23 = System_String.Format("{0} hard throws (knife / gun / mag, 16-26 m/s, 6-30 deg up, 4 spots x 12 directions) across Map_Winter: {1} mid-air stops, world-guard rewinds {2}, {3} hard wall impacts finished on the wall (bounced, not stopped)",pSVar18);
															if (__this_03 == null) break;
															Wardraft_Dev_BugFixPlayTests.Check(__this_03,bVar8,pSVar23,in_x3);
															iStack_1a0 = this._oldFalse_5__9;
															pSVar46 = __this_03.log;
															pIVar20 = func_0x02600b74(int_TypeInfo,&iStack_1a0);
															iStack_1a4 = this._oldSampled_5__10;
															pIVar21 = func_0x02600b74(int_TypeInfo,&iStack_1a4);
															pSVar23 = System_String.Format("    (the OLD 0.1 s chord test would have stopped {0} of these {1} flights in mid-air: their chord cut an edge the real arc cleared)",pIVar20,pIVar21);
															if (pSVar46 == null) break;
															System_Text_StringBuilder.AppendLine(pSVar46,pSVar23);
															pWVar50 = this._net_5__2;
															fVar58 = (this._o_5__4).x;
															fVar67 = (this._o_5__4).y;
															fVar69 = (this._o_5__4).z;
															SStack_160._index = 0;
															SStack_160._version = 0;
															SStack_160._current = 0x0;
															SStack_160._list = 0x0;
															uStack_c0 = 0;
															uStack_b8 = 0;
															uStack_b4 = 0;
															uStack_b0 = 0;
															if (pWVar50 == null) break;
															WStack_1e0.grabWith._1_7_ = 0;
															WStack_1e0.chambered = false;
															WStack_1e0._17_3_ = 0;
															WStack_1e0.rounds = 0;
															position_00.y = fVar67 + 30.0;
															bVar8 = true;
															position_00.x = fVar58 + 0.0;
															position_00.z = fVar69 + 0.0;
															WStack_1e0.exactPose = true;
															WStack_1e0.insertMag = 0x0;
															WStack_1e0.holdStill = false;
															WStack_1e0._1_3_ = 0;
															WStack_1e0.tag = 0;
															WStack_1e0._25_8_ = 0;
															WStack_1e0.reserve._0_1_ = 0;
															WStack_1e0._41_7_ = 0;
															pWVar54 = Wardraft_Network_Items_ItemNetwork.Spawn(pWVar50,"Knife",position_00, UnityEngine_Quaternion. identityQuaternion,&WStack_1e0);
															this._copy_5__13 = pWVar54;
															func_0x026009b8();
															this.__2__current = 0x0;
															func_0x026009b8(&this.__2__current,0);
															this.__1__state = 5;
															goto LAB_028f2968;
														}
														break;
													}
													if (uVar2 <= uVar31) goto LAB_028f2c9c;
													this._key_5__26 = pSVar41[(int)uVar31];
													func_0x026009b8();
													this.__7__wrap26 = this._spots_5__5;
													func_0x026009b8(&this.__7__wrap26);
													uVar31 = 0;
													this.__7__wrap27 = 0;
													while( true ) {
														pUVar40 = this.__7__wrap26;
														if (pUVar40 == null) goto LAB_028f2554;
														uVar2 = (uint)pUVar40.Length;
														if ((int)uVar2 <= (int)uVar31) break;
														if (uVar2 <= uVar31) goto LAB_028f2c9c;
														fVar58 = pUVar40[(int)uVar31].x;
														fVar67 = pUVar40[(int)uVar31].y;
														fVar69 = pUVar40[(int)uVar31].z;
														fVar70 = fVar58 + (this._o_5__4).x;
														fVar73 = fVar67 + (this._o_5__4).y;
														fVar71 = fVar69 + (this._o_5__4).z;
														(this._sp_5__29).x = fVar58;
														(this._sp_5__29).y = fVar67;
														(this._sp_5__29).z = fVar69;
														(this._start_5__30).x = fVar70;
														(this._start_5__30).y = fVar73;
														(this._start_5__30).z = fVar71;
														if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
															func_0x02600b6c();
														}
														position.y = fVar73;
														position.x = fVar70;
														position.z = fVar71;
														bVar8 = UnityEngine_Physics.CheckSphere(position,0.4,1,1);
														if (!bVar8) {
															iVar9 = 0;
															this._k_5__31 = 0;
															goto code_r0x028f2708;
														}
		code_r0x028f2604:
														uVar31 = this.__7__wrap27 + 1;
														this.__7__wrap27 = uVar31;
													}
													this.__7__wrap26 = 0x0;
													func_0x026009b8(&this.__7__wrap26,0);
													this._key_5__26 = 0x0;
													func_0x026009b8(&this._key_5__26,0);
													uVar31 = this.__7__wrap24 + 1;
													this.__7__wrap24 = uVar31;
												}
												goto LAB_028f2554;
											}
										}
									}
								}
							}
						}
					}
					goto LAB_028f2c9c;
				}
			}
		joined_r0x028f2914:
			if (__this_03 == null) goto LAB_028f2554;
			Wardraft_Dev_BugFixPlayTests.Check(__this_03,false,pSVar23,in_x3);
			goto LAB_028f2928;
		case 2:
			this.__1__state = -1;
			if ((this._item_5__36 == null) || (pWVar32 = this._item_5__36._Grabbable_k__BackingField, pWVar32 == null)) goto LAB_028f2554;
			ppUVar1 = &this._body_5__37;
			this._body_5__37 = pWVar32.body;
			func_0x026009b8(ppUVar1);
			if ((this._item_5__36 == null) || (__this_00 = UnityEngine_Component.get_gameObject(this._item_5__36), __this_00 == null)) goto LAB_028f2554;
			pWVar11 =  UnityEngine_GameObject.AddComponent<object>(__this_00,  Method_UnityEngine_GameObject_AddComponent<BugFixPlayTests_Watch>__);
			this._w_5__38 = pWVar11;
			func_0x026009b8(&this._w_5__38);
			if ((this._item_5__36 == null) || (pWVar32 = this._item_5__36._Grabbable_k__BackingField, pWVar32 == null)) goto LAB_028f2554;
			__this_01 =  UnityEngine_Component.GetComponent<object>(pWVar32,  Method_UnityEngine_Component_GetComponent<ItemWorldGuard>__);
			if (__this_01 != null) {
				Wardraft_Interaction_ItemWorldGuard.MarkValid(__this_01);
			}
			if (*ppUVar1 == null) goto LAB_028f2554;
			UnityEngine_Rigidbody.set_isKinematic(*ppUVar1,false);
			if (this._body_5__37 == null) goto LAB_028f2554;
			fVar58 = this._speed_5__34;
			UVar76.z = fVar58 * (this._dir_5__35).z;
			UVar76.y = fVar58 * (this._dir_5__35).y;
			UVar76.x = fVar58 * (this._dir_5__35).x;
			UnityEngine_Rigidbody.set_velocity(this._body_5__37,UVar76);
			pUVar14 = this._body_5__37;
			UVar75 = UnityEngine_Random.get_insideUnitSphere();
			if (pUVar14 == null) goto LAB_028f2554;
			value.z = UVar75.z * 8.0;
			value.y = UVar75.y * 8.0;
			value.x = UVar75.x * 8.0;
			UnityEngine_Rigidbody.set_angularVelocity(pUVar14,value);
			this._throws_5__6 = this._throws_5__6 + 1;
			if ((Wardraft_Interaction_ItemWorldGuard_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar38 = Wardraft_Interaction_ItemWorldGuard_TypeInfo.static_fields;
			this._r0_5__39 = pWVar38.Rescues;
			this._i0_5__40 = pWVar38.ImpactsResolved;
			if (this._body_5__37 == null) goto LAB_028f2554;
			UVar75 = UnityEngine_Rigidbody.get_velocity(this._body_5__37);
			(this._prevV_5__41).x = UVar75.x;
			(this._prevV_5__41).y = UVar75.y;
			(this._prevV_5__41).z = UVar75.z;
			this._prevContacts_5__42 = 0;
			this._stopped_5__43 = false;
			this._why_5__44 = "";
			func_0x026009b8(&this._why_5__44);
			fVar58 = UnityEngine_Time.get_time();
			this._t0_5__45 = fVar58;
			pSVar43 =  func_0x02600c80(System_Collections_Generic_List<Vector3>_TypeInfo);
			System_Collections_Generic_List<Vector3>.ctor(pSVar43,Method_System_Collections_Generic_List<Vector3>__ctor__);
			bVar8 = System_String.op_Equality(this._key_5__26,"Knife");
			if (bVar8) {
				if ((this._item_5__36 == null) || (pUVar17 = UnityEngine_Component.get_transform(this._item_5__36), pUVar17 == null)) goto LAB_028f2554;
				UVar75 = UnityEngine_Transform.get_position(pUVar17);
				fVar69 = UVar75.z;
				fVar67 = UVar75.y;
				fVar58 = UVar75.x;
			}
			else {
				if (*ppUVar1 == null) goto LAB_028f2554;
				UVar75 = UnityEngine_Rigidbody.get_worldCenterOfMass(*ppUVar1);
				fVar69 = UVar75.z;
				fVar67 = UVar75.y;
				fVar58 = UVar75.x;
			}
			pMVar7 = Method_System_Collections_Generic_List<Vector3>_Add__;
			if (pSVar43 == null) goto LAB_028f2554;
			pUVar40 = pSVar43._items;
			pSVar43._version = pSVar43._version + 1;
			if (pUVar40 == null) goto LAB_028f2554;
			uVar31 = pSVar43._size;
			if (uVar31 < (uint)pUVar40.Length) {
				pSVar43._size = uVar31 + 1;
				pUVar40[(int)uVar31].x = fVar58;
				pUVar40[(int)uVar31].y = fVar67;
				pUVar40[(int)uVar31].z = fVar69;
			}
			else {
				item.y = fVar67;
				item.x = fVar58;
				item.z = fVar69;
				System_Collections_Generic_List<Vector3>.AddWithResize(pSVar43,item, *(MethodInfo_35CCB3C **)(*(long *)(*(long *)(pMVar7 + 0x20) + 0xc0) + 0x70));
			}
			this._path_5__46 = pSVar43;
			func_0x026009b8(&this._path_5__46,pSVar43);
		code_r0x028f1fbc:
			fVar58 = UnityEngine_Time.get_time();
			if (4.0 <= fVar58 - this._t0_5__45) goto code_r0x028f200c;
			pUVar26 =  func_0x02600c80(UnityEngine_WaitForFixedUpdate_TypeInfo);
			UnityEngine_WaitForFixedUpdate.ctor(pUVar26);
			this.__2__current = pUVar26;
			func_0x026009b8(&this.__2__current,pUVar26);
			iVar9 = 3;
			break;
		case 3:
			this.__1__state = -1;
			pSVar43 = this._path_5__46;
			bVar8 = System_String.op_Equality(this._key_5__26,"Knife");
			if (bVar8) {
				if ((this._item_5__36 == null) || (pUVar17 = UnityEngine_Component.get_transform(this._item_5__36), pUVar17 == null)) goto LAB_028f2554;
				UVar75 = UnityEngine_Transform.get_position(pUVar17);
				fVar69 = UVar75.z;
				fVar67 = UVar75.y;
				fVar58 = UVar75.x;
			}
			else {
				if (this._body_5__37 == null) goto LAB_028f2554;
				UVar75 = UnityEngine_Rigidbody.get_worldCenterOfMass(this._body_5__37);
				fVar69 = UVar75.z;
				fVar67 = UVar75.y;
				fVar58 = UVar75.x;
			}
			pMVar7 = Method_System_Collections_Generic_List<Vector3>_Add__;
			if (pSVar43 == null) goto LAB_028f2554;
			pUVar40 = pSVar43._items;
			pSVar43._version = pSVar43._version + 1;
			if (pUVar40 == null) goto LAB_028f2554;
			uVar31 = pSVar43._size;
			if (uVar31 < (uint)pUVar40.Length) {
				pSVar43._size = uVar31 + 1;
				pUVar40[(int)uVar31].x = fVar58;
				pUVar40[(int)uVar31].y = fVar67;
				pUVar40[(int)uVar31].z = fVar69;
			}
			else {
				UVar75.y = fVar67;
				UVar75.x = fVar58;
				UVar75.z = fVar69;
				System_Collections_Generic_List<Vector3>.AddWithResize(pSVar43,UVar75, *(MethodInfo_35CCB3C **)(*(long *)(*(long *)(pMVar7 + 0x20) + 0xc0) + 0x70));
			}
			if (this._body_5__37 == null) goto LAB_028f2554;
			UVar75 = UnityEngine_Rigidbody.get_velocity(this._body_5__37);
			fVar69 = UVar75.z;
			fVar67 = UVar75.y;
			fVar58 = UVar75.x;
			if (this._w_5__38 == null) goto LAB_028f2554;
			iVar9 = this._w_5__38.contacts;
			iVar47 = this._prevContacts_5__42;
			this._prevContacts_5__42 = iVar9;
			if ((Wardraft_Interaction_ItemWorldGuard_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			iVar30 = Wardraft_Interaction_ItemWorldGuard.ImpactsResolved;
			if (iVar30 != this._i0_5__40) {
				if ((Wardraft_Interaction_ItemWorldGuard_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					iVar30 = Wardraft_Interaction_ItemWorldGuard.ImpactsResolved;
				}
				this._i0_5__40 = iVar30;
				this._impacts_5__11 = this._impacts_5__11 + 1;
				if (this._body_5__37 == null) goto LAB_028f2554;
				UVar75 = UnityEngine_Rigidbody.get_worldCenterOfMass(this._body_5__37);
				if ((Wardraft_Interaction_ItemPlacement_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				iVar9 = Wardraft_Interaction_ItemPlacement.get_WorldMask();
				if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Physics_TypeInfo);
				}
				bVar8 = UnityEngine_Physics.CheckSphere(UVar75,0.35,iVar9,1);
				if (!bVar8) {
					this._stopped_5__43 = true;
					if ((Wardraft_Interaction_ItemWorldGuard_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pSVar23 = System_String.Concat("impact resolved in mid-air: ", Wardraft_Interaction_ItemWorldGuard.LastRescue);
					this._why_5__44 = pSVar23;
					func_0x026009b8(&this._why_5__44);
				}
		code_r0x028f1fb0:
				(this._prevV_5__41).x = fVar58;
				(this._prevV_5__41).y = fVar67;
				(this._prevV_5__41).z = fVar69;
				goto code_r0x028f1fbc;
			}
			if (iVar9 == iVar47) {
				fVar71 = (this._prevV_5__41).x;
				fVar73 = (this._prevV_5__41).y;
				fVar70 = (this._prevV_5__41).z;
				if ((System_Math_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if (5.0 < SQRT(fVar71 * fVar71 + fVar73 * fVar73 + fVar70 * fVar70)) {
					if ((System_Math_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
						cVar28 = cRam0000000005e0912f;
					}
					else {
						cVar28 = '\x01';
					}
					if (cVar28 == '\0') {
						func_0x02600a0c(&System_Math_TypeInfo);
						cRam0000000005e0912f = '\x01';
					}
					fVar72 = (this._prevV_5__41).x;
					fVar71 = (this._prevV_5__41).y;
					fVar73 = (this._prevV_5__41).z;
					fVar70 = SQRT(fVar69 * fVar69 + fVar58 * fVar58 + fVar67 * fVar67);
					if ((System_Math_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					if (fVar70 < SQRT(fVar72 * fVar72 + fVar71 * fVar71 + fVar73 * fVar73) * 0.5) {
						this._stopped_5__43 = true;
						fVar72 = (this._prevV_5__41).x;
						fVar71 = (this._prevV_5__41).y;
						fVar73 = (this._prevV_5__41).z;
						if ((System_Math_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						uStack_c0 = CONCAT44(uStack_c0._4_4_, SQRT(fVar72 * fVar72 + fVar71 * fVar71 + fVar73 * fVar73));
						pIVar20 = func_0x02600b74(float_TypeInfo,&uStack_c0);
						if ((System_Math_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						fStack_1f0 = fVar70;
						pIVar21 = func_0x02600b74(float_TypeInfo,&fStack_1f0);
						if (this._body_5__37 == null) goto LAB_028f2554;
						UVar75 = UnityEngine_Rigidbody.get_position(this._body_5__37);
						uVar65 = (this._o_5__4).x;
						uVar66 = (this._o_5__4).y;
						SStack_160._list =  CONCAT44(UVar75.y - (float)uVar66,UVar75.x - (float)uVar65);
						SStack_160._index = (int)(UVar75.z - (this._o_5__4).z);
						pIVar22 = func_0x02600b74(UnityEngine_Vector3_TypeInfo,&SStack_160);
						pSVar23 = System_String.Format("speed {0:F1} -> {1:F1} m/s with no contact at {2}",pIVar20,pIVar21,pIVar22);
						this._why_5__44 = pSVar23;
						func_0x026009b8(&this._why_5__44);
					}
				}
			}
			if ((Wardraft_Interaction_ItemWorldGuard_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar6 = Wardraft_Interaction_ItemWorldGuard_TypeInfo;
			pWVar38 = Wardraft_Interaction_ItemWorldGuard_TypeInfo.static_fields;
			if (pWVar38.Rescues != this._r0_5__39) {
				this._stopped_5__43 = true;
				if ((pWVar6._2).cctor_finished == 0) {
					func_0x02600b6c();
					pWVar38 = Wardraft_Interaction_ItemWorldGuard_TypeInfo.static_fields;
				}
				pSVar23 = System_String.Concat("world guard put it back: ",pWVar38.LastRescue);
				this._why_5__44 = pSVar23;
				func_0x026009b8(&this._why_5__44);
				this._r0_5__39 = Wardraft_Interaction_ItemWorldGuard.Rescues;
			}
			if (this._stopped_5__43 == false) {
				if (this._w_5__38 == null) goto LAB_028f2554;
				if (0 < this._w_5__38.contacts) {
					if ((System_Math_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					if (SQRT(fVar69 * fVar69 + fVar58 * fVar58 + fVar67 * fVar67) < 0.3) goto code_r0x028f200c;
				}
				goto code_r0x028f1fb0;
			}
		code_r0x028f200c:
			if (this._stopped_5__43 != false) {
				pSVar45 = this._lines_5__12;
				this._stops_5__7 = this._stops_5__7 + 1;
				pSVar18 = func_0x02600adc(object___TypeInfo,6);
				if (pSVar18 == null) goto LAB_028f2554;
				pSVar23 = this._key_5__26;
				if ((pSVar23 != null) && (lVar15 = func_0x02600b70(pSVar23,(((pSVar18.obj).klass)._1).element_class), lVar15 == 0)) {
		LAB_028f2ca0:
					uVar27 = func_0x02600cac();
					FUN_02600b5c(uVar27,0);
				}
				if ((int)pSVar18.Length == 0) {
		LAB_028f2c9c:
					ThrowIndexOutOfRangeException();
				}
				pSVar18[0] = pSVar23;
				func_0x026009b8(pSVar18.m_Items,pSVar23);
				SStack_160._list = *(System_Collections_Generic_List_T__o **)&this._sp_5__29;
				SStack_160._index = (int)(this._sp_5__29).z;
				pIVar20 = func_0x02600b74(UnityEngine_Vector3_TypeInfo,&SStack_160);
				if ((pIVar20 != null) && (lVar15 = func_0x02600b70(pIVar20,(((pSVar18.obj).klass)._1).element_class), lVar15 == 0)) goto LAB_028f2ca0;
				if ((uint)pSVar18.Length < 2) goto LAB_028f2c9c;
				pSVar18[1] = pIVar20;
				func_0x026009b8(pSVar18.m_Items + 1,pIVar20);
				uStack_c0 = CONCAT44(uStack_c0._4_4_,this._yaw_5__32);
				pIVar20 = func_0x02600b74(float_TypeInfo,&uStack_c0);
				if ((pIVar20 != null) && (lVar15 = func_0x02600b70(pIVar20,(((pSVar18.obj).klass)._1).element_class), lVar15 == 0)) goto LAB_028f2ca0;
				if ((uint)pSVar18.Length < 3) goto LAB_028f2c9c;
				pSVar18[2] = pIVar20;
				func_0x026009b8(pSVar18.m_Items + 2,pIVar20);
				fStack_1f0 = this._pitch_5__33;
				pIVar20 = func_0x02600b74(float_TypeInfo,&fStack_1f0);
				if ((pIVar20 != null) && (lVar15 = func_0x02600b70(pIVar20,(((pSVar18.obj).klass)._1).element_class), lVar15 == 0)) goto LAB_028f2ca0;
				if ((uint)pSVar18.Length < 4) goto LAB_028f2c9c;
				pSVar18[3] = pIVar20;
				func_0x026009b8(pSVar18.m_Items + 3,pIVar20);
				fStack_194 = this._speed_5__34;
				pIVar20 = func_0x02600b74(float_TypeInfo,&fStack_194);
				if ((pIVar20 != null) && (lVar15 = func_0x02600b70(pIVar20,(((pSVar18.obj).klass)._1).element_class), lVar15 == 0)) goto LAB_028f2ca0;
				if ((uint)pSVar18.Length < 5) goto LAB_028f2c9c;
				pSVar18[4] = pIVar20;
				func_0x026009b8(pSVar18.m_Items + 4,pIVar20);
				pSVar23 = this._why_5__44;
				if ((pSVar23 != null) && (lVar15 = func_0x02600b70(pSVar23,(((pSVar18.obj).klass)._1).element_class), lVar15 == 0)) goto LAB_028f2ca0;
				if ((uint)pSVar18.Length < 6) goto LAB_028f2c9c;
				pSVar18[5] = pSVar23;
				func_0x026009b8(pSVar18.m_Items + 5,pSVar23);
				pSVar23 = System_String.Format("    {0} from {1} yaw {2:F0} pitch {3:F0} {4:F0} m/s: {5}",pSVar18);
				pMVar7 = Method_System_Collections_Generic_List<string>_Add__;
				if (pSVar45 == null) goto LAB_028f2554;
				pSVar41 = pSVar45._items;
				pSVar45._version = pSVar45._version + 1;
				if (pSVar41 == null) goto LAB_028f2554;
				uVar31 = pSVar45._size;
				if (uVar31 < (uint)pSVar41.Length) {
					pSVar45._size = uVar31 + 1;
					pSVar41[(int)uVar31] = pSVar23;
					func_0x026009b8();
				}
				else {
					System_Collections_Generic_List<object>.AddWithResize(pSVar45,pSVar23, *(MethodInfo_3555838 **)(*(long *)(*(long *)(pMVar7 + 0x20) + 0xc0) + 0x70));
				}
			}
			if ((Wardraft_Interaction_ItemPlacement_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			iVar9 = Wardraft_Interaction_ItemPlacement.get_WorldMask();
			pSVar43 = this._path_5__46;
			if (pSVar43 != null) {
				iVar47 = 5;
				do {
					if (pSVar43._size <= iVar47) {
		code_r0x028f2518:
						this._oldSampled_5__10 = this._oldSampled_5__10 + 1;
						if (this._net_5__2 != null) {
							Wardraft_Network_Items_ItemNetwork.Despawn(this._net_5__2,this._item_5__36);
							this.__2__current = 0x0;
							func_0x026009b8(&this.__2__current,0);
							iVar9 = 4;
							goto code_r0x028f2960;
						}
						break;
					}
					UVar75 = System_Collections_Generic_List<Vector3>.get_Item(pSVar43,iVar47 + -5,  Method_System_Collections_Generic_List<Vector3>_get_Item__);
					if (this._path_5__46 == null) break;
					UVar76 = System_Collections_Generic_List<Vector3>.get_Item(this._path_5__46,iVar47,  Method_System_Collections_Generic_List<Vector3>_get_Item__);
					if ((System_Math_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					fVar58 = UVar76.x - UVar75.x;
					fVar67 = UVar76.y - UVar75.y;
					fVar69 = UVar76.z - UVar75.z;
					if (SQRT(fVar69 * fVar69 + fVar58 * fVar58 + fVar67 * fVar67) < 0.3) goto code_r0x028f2518;
					if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar8 = UnityEngine_Physics.Linecast(UVar75,UVar76,&UStack_f0,iVar9,1);
					if (bVar8) {
						pUVar24 = UnityEngine_RaycastHit.get_collider(&UStack_f0);
						if (pUVar24 == null) break;
						pUVar17 = UnityEngine_Component.get_transform(pUVar24);
						if ((this._item_5__36 == null) || (pUVar25 = UnityEngine_Component.get_transform(this._item_5__36), pUVar17 == null)) break;
						bVar8 = UnityEngine_Transform.IsChildOf(pUVar17,pUVar25);
						bVar55 = ~bVar8 & 1;
					}
					else {
						bVar55 = 0;
					}
					if (iVar47 < -0x7ffffffc) {
						if (bVar55 != 0) {
		code_r0x028f250c:
							this._oldFalse_5__9 = this._oldFalse_5__9 + 1;
							goto code_r0x028f2518;
						}
					}
					else {
						iVar30 = iVar47 + -4;
						do {
							if (this._path_5__46 == null) goto LAB_028f2554;
							UVar75 = System_Collections_Generic_List<Vector3>.get_Item(this._path_5__46,iVar30 + -1,  Method_System_Collections_Generic_List<Vector3>_get_Item__);
							if (this._path_5__46 == null) goto LAB_028f2554;
							UVar76 = System_Collections_Generic_List<Vector3>.get_Item(this._path_5__46,iVar30,  Method_System_Collections_Generic_List<Vector3>_get_Item__);
							if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							bVar8 = UnityEngine_Physics.Linecast(UVar75,UVar76,&UStack_120,iVar9,1);
							if (bVar8) {
								pUVar24 = UnityEngine_RaycastHit.get_collider(&UStack_120);
								if (pUVar24 == null) goto LAB_028f2554;
								pUVar17 = UnityEngine_Component.get_transform(pUVar24);
								if ((this._item_5__36 == null) || (pUVar25 = UnityEngine_Component.get_transform(this._item_5__36), pUVar17 == null)) goto LAB_028f2554;
								bVar8 = UnityEngine_Transform.IsChildOf(pUVar17,pUVar25);
								bVar29 = ~bVar8 & 1;
							}
							else {
								bVar29 = 0;
							}
							iVar30 = iVar30 + 1;
						} while ((iVar30 <= iVar47) && (bVar29 == 0));
						if ((bVar55 != 0) && (bVar29 == 0)) goto code_r0x028f250c;
						if (bVar29 != 0) goto code_r0x028f2518;
					}
					pSVar43 = this._path_5__46;
					iVar47 = iVar47 + 5;
				} while (pSVar43 != null);
			}
			goto LAB_028f2554;
		case 4:
			this.__1__state = -1;
			*(undefined8 *)&(this._dir_5__35).z = 0;
			(this._dir_5__35).x = 0.0;
			(this._dir_5__35).y = 0.0;
			*(undefined4 *)((long)&this._item_5__36 + 4) = 0;
			func_0x026009b8(&this._item_5__36,0);
			this._body_5__37 = 0x0;
			func_0x026009b8(&this._body_5__37,0);
			this._w_5__38 = 0x0;
			func_0x026009b8(&this._w_5__38,0);
			(this._prevV_5__41).z = 0.0;
			(this._prevV_5__41).x = 0.0;
			(this._prevV_5__41).y = 0.0;
			this._why_5__44 = 0x0;
			func_0x026009b8(&this._why_5__44,0);
			this._path_5__46 = 0x0;
			func_0x026009b8(&this._path_5__46,0);
			iVar9 = this._k_5__31 + 1;
			this._k_5__31 = iVar9;
			if (0xb < iVar9) {
				*(undefined8 *)&(this._sp_5__29).z = 0;
				(this._sp_5__29).x = 0.0;
				(this._sp_5__29).y = 0.0;
				(this._start_5__30).y = 0.0;
				(this._start_5__30).z = 0.0;
				goto code_r0x028f2604;
			}
		code_r0x028f2708:
			fVar58 = (float)FUN_05699b10((this._sp_5__29).x * 7.0,0x41f00000);
			fVar58 = (float)iVar9 * 30.0 + fVar58;
			this._speed_5__34 = (float)(iVar9 % 4) * 3.3 + 16.0;
			fVar67 = (float)(iVar9 % 3) * 12.0 + 6.0;
			this._yaw_5__32 = fVar58;
			this._pitch_5__33 = fVar67;
			euler.x = fVar67 * -0.017453292;
			euler.y = fVar58 * 0.017453292;
			euler.z = 0.0;
			UVar74 = UnityEngine_Quaternion.Internal_FromEulerRad(euler);
			UVar76 = UnityEngine_Quaternion.op_Multiply(UVar74,UnityEngine_Vector3.forwardVector);
			pWVar50 = this._net_5__2;
			pSVar23 = this._key_5__26;
			UVar75 = this._start_5__30;
			(this._dir_5__35).x = UVar76.x;
			(this._dir_5__35).y = UVar76.y;
			(this._dir_5__35).z = UVar76.z;
			UVar74 = UnityEngine_Quaternion.LookRotation(UVar76);
			SStack_160._index = 0;
			SStack_160._version = 0;
			SStack_160._current = 0x0;
			SStack_160._list = 0x0;
			uStack_c0 = 0;
			uStack_b8 = 0;
			uStack_b4 = 0;
			uStack_b0 = 0;
			if (pWVar50 == null) goto LAB_028f2554;
			WStack_190.grabWith._1_7_ = 0;
			WStack_190.insertMag = 0x0;
			WStack_190.holdStill = false;
			WStack_190._1_3_ = 0;
			WStack_190.tag = 0;
			WStack_190._25_8_ = 0;
			in_x3 = 0x0;
			WStack_190.exactPose = true;
			WStack_190.chambered = false;
			WStack_190._17_3_ = 0;
			WStack_190.rounds = 0;
			WStack_190.reserve._0_1_ = 0;
			WStack_190._41_7_ = 0;
			pWVar54 = Wardraft_Network_Items_ItemNetwork.Spawn(pWVar50,pSVar23,UVar75,UVar74,&WStack_190);
			this._item_5__36 = pWVar54;
			func_0x026009b8(&this._item_5__36);
			pWVar54 = this._item_5__36;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar8 = UnityEngine_Object.op_Equality(pWVar54,null);
			if (bVar8) {
				pSVar23 = System_String.Concat(this._key_5__26,": spawn failed");
				goto joined_r0x028f2914;
			}
			pUVar26 =  func_0x02600c80(UnityEngine_WaitForFixedUpdate_TypeInfo);
			UnityEngine_WaitForFixedUpdate.ctor(pUVar26);
			this.__2__current = pUVar26;
			func_0x026009b8(&this.__2__current,pUVar26);
			iVar9 = 2;
			break;
		case 5:
			ppWVar51 = &this._ng_5__14;
			*ppWVar51 = this._copy_5__13;
			this.__1__state = -1;
			func_0x026009b8(ppWVar51);
			handle = Wardraft_Network_Items_NetworkedGrabbable_var;
			if ((System_Type_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar12 = System_Type.GetTypeFromHandle((System_RuntimeTypeHandle_o)handle);
			if (pSVar12 == null) goto LAB_028f2554;
			__this_02 = System_Type.GetMethod(pSVar12,"AddSnapshot",0x24);
			pSVar12 = System_Type.GetTypeFromHandle((System_RuntimeTypeHandle_o)Wardraft_Network_Items_NetworkedGrabbable_var);
			if (pSVar12 == null) goto LAB_028f2554;
			pSVar13 = System_Type.GetMethod(pSVar12,"Interpolate",0x24);
			this._interp_5__15 = pSVar13;
			func_0x026009b8(&this._interp_5__15,pSVar13);
			if (((this._copy_5__13 == null) || (pWVar32 = this._copy_5__13._Grabbable_k__BackingField, pWVar32 == null)) || (pUVar14 = pWVar32.body, pUVar14 == null)) goto LAB_028f2554;
			UnityEngine_Rigidbody.set_isKinematic(pUVar14,true);
			pWVar33 = this.__8__1;
			if (pWVar33 == null) goto LAB_028f2554;
			uVar61 = (this._o_5__4).x;
			uVar64 = (this._o_5__4).y;
			uVar27 = 0;
			(pWVar33.p0).z = (this._o_5__4).z + 0.0;
			(pWVar33.p0).x = (float)uVar61 + 0.0;
			(pWVar33.p0).y = (float)uVar64 + 30.0;
			pWVar33 = this.__8__1;
			if (pWVar33 == null) goto LAB_028f2554;
			(pWVar33.v0).z = 0.0;
			(pWVar33.v0).x = 20.0;
			(pWVar33.v0).y = 6.0;
			if (*ppWVar51 == null) goto LAB_028f2554;
			iVar9 = Wardraft_Network_Items_NetworkedGrabbable.get_DelayMs(*ppWVar51);
			this._delay_5__16 = iVar9;
			pWVar33 = this.__8__1;
			pSVar35 = func_0x02600c80(System_Func<float,_Vector3>_TypeInfo);
			FUN_0463b09c(pSVar35,pWVar33, Method_Wardraft_Dev_BugFixPlayTests_<>c__DisplayClass19_0_<Throws>b__0__,0);
			ppSVar52 = &this._P_5__17;
			*ppSVar52 = pSVar35;
			func_0x026009b8(ppSVar52,pSVar35);
			pWVar33 = this.__8__1;
			lVar15 = func_0x02600c80(System_Func<float,_Vector3>_TypeInfo);
			FUN_0463b09c(lVar15,pWVar33, Method_Wardraft_Dev_BugFixPlayTests_<>c__DisplayClass19_0_<Throws>b__1__,0);
			if ((this._net_5__2 == null) || (pWVar49 = this._net_5__2._Transport_k__BackingField, pWVar49 == null)) goto LAB_028f2554;
			pWVar34 = pWVar49.klass;
			uVar3._0_1_ = (pWVar34._2).rank;
			uVar3._1_1_ = (pWVar34._2).minimumAlignment;
			uVar39 = (ulong)uVar3;
			if (uVar39 != 0) {
				piVar42 = &((pWVar34._1).interfaceOffsets).offset;
				do {
					if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar42 + -2)).interfaceType == Wardraft_Network_Items_IItemTransport_TypeInfo) {
						pVVar16 = pWVar34.vtable + (*piVar42 + 5);
						goto code_r0x028f15bc;
					}
					uVar39 = uVar39 - 1;
					piVar42 = piVar42 + 4;
				} while (uVar39 != 0);
			}
			pVVar16 = (VirtualInvokeData *) func_0x025e35b8(pWVar49,Wardraft_Network_Items_IItemTransport_TypeInfo,5);
		code_r0x028f15bc:
			iVar9 = (*pVVar16.methodPtr)(pWVar49,pVVar16.method);
			this._baseMs_5__18 = iVar9 - this._delay_5__16;
			array = func_0x02600adc(float___TypeInfo,4);
			System_Runtime_CompilerServices_RuntimeHelpers.InitializeArray(array, _Field_<PrivateImplementationDetails>_1F33E75EBD8099A688A829F8F5573D1308FD16D72DE5E79481D1920FFFE2B070);
			if (array == null) goto LAB_028f2554;
			if (0 < (int)*(ulong *)(array + 0x18)) {
				uVar39 = 0;
				uVar36 = *(ulong *)(array + 0x18) & 0xffffffff;
				do {
					if (uVar36 <= uVar39) goto LAB_028f2c9c;
					fVar58 = *(float *)(array + uVar39 * 4 + 0x20);
					pWVar54 = this._ng_5__14;
					pSVar18 = func_0x02600adc(object___TypeInfo,5);
					iVar9 = this._baseMs_5__18;
					if ((System_Math_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					dVar68 = (double)(fVar58 * 1000.0);
					dVar59 = (double)func_0x05699b50(dVar68,&SStack_160);
					if (0.0 <= fVar58 * 1000.0) {
						if (dVar59 == 0.5) {
							pSVar63 = ((double)SStack_160._list + 1.0);
							goto code_r0x028f16f0;
						}
						pSVar60 = (long)(dVar68 + 0.5);
					}
					else if (dVar59 == -0.5) {
						pSVar63 = ((double)SStack_160._list + -1.0);
		code_r0x028f16f0:
						pSVar60 = SStack_160._list;
						if (((long)(double)SStack_160._list & 1U) != 0) {
							pSVar60 = pSVar63;
						}
					}
					else {
						pSVar60 = (long)(dVar68 + -0.5);
					}
					uVar56 = 0;
					iVar47 = -0x80000000;
					if ((double)pSVar60 != INFINITY) {
						iVar47 = (int)(double)pSVar60;
					}
					fStack_194 = (float)(iVar47 + iVar9);
					pIVar20 = func_0x02600b74(int_TypeInfo,&fStack_194);
					if (pSVar18 == null) goto LAB_028f2554;
					if ((pIVar20 != null) && (lVar19 = func_0x02600b70(pIVar20,(((pSVar18.obj).klass)._1).element_class), lVar19 == 0)) goto LAB_028f2ca0;
					if ((int)pSVar18.Length == 0) goto LAB_028f2c9c;
					pSVar18[0] = pIVar20;
					func_0x026009b8(pSVar18.m_Items,pIVar20);
					pSVar35 = *ppSVar52;
					if (pSVar35 == null) goto LAB_028f2554;
					uVar57 = (*(code *)pSVar35.invoke_impl)(fVar58,pSVar35.method_code,pSVar35.method);
					uStack_c0 = CONCAT44(uVar56,uVar57);
					uStack_b8 = (undefined4)uVar27;
					pIVar20 = func_0x02600b74(UnityEngine_Vector3_TypeInfo,&uStack_c0);
					if ((pIVar20 != null) && (lVar19 = func_0x02600b70(pIVar20,(((pSVar18.obj).klass)._1).element_class), lVar19 == 0)) goto LAB_028f2ca0;
					if ((uint)pSVar18.Length < 2) goto LAB_028f2c9c;
					pSVar18[1] = pIVar20;
					func_0x026009b8(pSVar18.m_Items + 1,pIVar20);
					pUVar37 = UnityEngine_Quaternion_TypeInfo.static_fields;
					SStack_160._index = (int)(pUVar37.identityQuaternion).z;
					SStack_160._version = (int)(pUVar37.identityQuaternion).w;
					SStack_160._list = *(System_Collections_Generic_List_T__o **)&pUVar37.identityQuaternion;
					pIVar20 = func_0x02600b74(UnityEngine_Quaternion_TypeInfo,&SStack_160);
					if ((pIVar20 != null) && (lVar19 = func_0x02600b70(pIVar20,(((pSVar18.obj).klass)._1).element_class), lVar19 == 0)) goto LAB_028f2ca0;
					if ((uint)pSVar18.Length < 3) goto LAB_028f2c9c;
					pSVar18[2] = pIVar20;
					func_0x026009b8(pSVar18.m_Items + 2,pIVar20);
					uStack_198 = uStack_198 & 0xffffff00;
					pIVar20 = func_0x02600b74(bool_TypeInfo,&uStack_198);
					if ((pIVar20 != null) && (lVar19 = func_0x02600b70(pIVar20,(((pSVar18.obj).klass)._1).element_class), lVar19 == 0)) goto LAB_028f2ca0;
					if ((uint)pSVar18.Length < 4) goto LAB_028f2c9c;
					pSVar18[3] = pIVar20;
					func_0x026009b8(pSVar18.m_Items + 3,pIVar20);
					if (lVar15 == 0) goto LAB_028f2554;
					fStack_1f0 = (float)(**(code **)(lVar15 + 0x18)) (fVar58,*(undefined8 *)(lVar15 + 0x40), *(undefined8 *)(lVar15 + 0x28));
					uStack_1e8 = (undefined4)uVar27;
					uStack_1ec = uVar56;
					pIVar20 = func_0x02600b74(UnityEngine_Vector3_TypeInfo,&fStack_1f0);
					if ((pIVar20 != null) && (lVar19 = func_0x02600b70(pIVar20,(((pSVar18.obj).klass)._1).element_class), lVar19 == 0)) goto LAB_028f2ca0;
					if ((uint)pSVar18.Length < 5) goto LAB_028f2c9c;
					pSVar18[4] = pIVar20;
					func_0x026009b8(pSVar18.m_Items + 4,pIVar20);
					if (__this_02 == null) goto LAB_028f2554;
					System_Reflection_MethodBase.Invoke(__this_02,pWVar54,pSVar18);
					uVar36 = (ulong)*(uint *)(array + 0x18);
					uVar39 = uVar39 + 1;
				} while ((long)uVar39 < (long)(int)*(uint *)(array + 0x18));
			}
			if ((this._copy_5__13 == null) || (pUVar17 = UnityEngine_Component.get_transform(this._copy_5__13), pUVar17 == null)) goto LAB_028f2554;
			UVar75 = UnityEngine_Transform.get_position(pUVar17);
			(this._last_5__19).x = UVar75.x;
			(this._last_5__19).y = UVar75.y;
			(this._last_5__19).z = UVar75.z;
			this._froze_5__20 = false;
			this._worstOff_5__21 = 0.0;
			this._frames_5__22 = 0;
			fVar58 = UnityEngine_Time.get_time();
			this._tStart_5__23 = fVar58;
			goto code_r0x028f197c;
		case 6:
			this.__1__state = -1;
			if (this._interp_5__15 == null) goto LAB_028f2554;
			System_Reflection_MethodBase.Invoke(this._interp_5__15, this._ng_5__14,null);
			if ((this._net_5__2 == null) || (pWVar49 = this._net_5__2._Transport_k__BackingField, pWVar49 == null)) goto LAB_028f2554;
			pWVar34 = pWVar49.klass;
			uVar4._0_1_ = (pWVar34._2).rank;
			uVar4._1_1_ = (pWVar34._2).minimumAlignment;
			uVar39 = (ulong)uVar4;
			if (uVar39 != 0) {
				piVar42 = &((pWVar34._1).interfaceOffsets).offset;
				do {
					if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar42 + -2)).interfaceType == Wardraft_Network_Items_IItemTransport_TypeInfo) {
						pVVar16 = pWVar34.vtable + (*piVar42 + 5);
						goto code_r0x028f1410;
					}
					uVar39 = uVar39 - 1;
					piVar42 = piVar42 + 4;
				} while (uVar39 != 0);
			}
			pVVar16 = (VirtualInvokeData *) func_0x025e35b8(pWVar49,Wardraft_Network_Items_IItemTransport_TypeInfo,5);
		code_r0x028f1410:
			iVar9 = (*pVVar16.methodPtr)(pWVar49,pVVar16.method);
			if (this._copy_5__13 == null) goto LAB_028f2554;
			iVar47 = this._delay_5__16;
			iVar30 = this._baseMs_5__18;
			pUVar17 = UnityEngine_Component.get_transform(this._copy_5__13);
			if (pUVar17 == null) goto LAB_028f2554;
			fVar70 = (float)((iVar9 - iVar47) - iVar30) / 1000.0;
			UVar75 = UnityEngine_Transform.get_position(pUVar17);
			fVar69 = UVar75.z;
			fVar67 = UVar75.y;
			fVar58 = UVar75.x;
			if (0.02 <= fVar70) {
				fVar71 = (this._last_5__19).x;
				fVar72 = (this._last_5__19).y;
				fVar73 = (this._last_5__19).z;
				fVar71 = fVar58 - fVar71;
				fVar72 = fVar67 - fVar72;
				fVar73 = fVar69 - fVar73;
				if ((System_Math_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				fVar62 = 0.001;
				fVar73 = fVar73 * fVar73;
				if (SQRT(fVar71 * fVar71 + fVar72 * fVar72 + fVar73) < 0.001) {
					this._froze_5__20 = true;
				}
				pSVar35 = this._P_5__17;
				if (pSVar35 == null) goto LAB_028f2554;
				fVar71 = this._worstOff_5__21;
				uVar56 = NEON_fminnm(fVar70,0x3f4ccccd);
				fVar70 = (float)(*(code *)pSVar35.invoke_impl)(uVar56,pSVar35.method_code,pSVar35.method);
				if ((System_Math_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				iVar9 = this._frames_5__22;
				fVar70 = SQRT((fVar69 - fVar73) * (fVar69 - fVar73) + (fVar58 - fVar70) * (fVar58 - fVar70) + (fVar67 - fVar62) * (fVar67 - fVar62));
				if (fVar71 <= fVar70) {
					fVar71 = fVar70;
				}
				(this._last_5__19).x = fVar58;
				(this._last_5__19).y = fVar67;
				(this._last_5__19).z = fVar69;
				this._worstOff_5__21 = fVar71;
				this._frames_5__22 = iVar9 + 1;
			}
			else {
				(this._last_5__19).x = fVar58;
				(this._last_5__19).y = fVar67;
				(this._last_5__19).z = fVar69;
			}
		code_r0x028f197c:
			fVar58 = UnityEngine_Time.get_time();
			if (0.6 <= fVar58 - this._tStart_5__23) {
				if ((this._froze_5__20 == false) && (10 < this._frames_5__22)) {
					bVar8 = this._worstOff_5__21 < 0.08;
				}
				else {
					bVar8 = false;
				}
				fStack_1f0 = (float)CONCAT31(fStack_1f0._1_3_,this._froze_5__20);
				pIVar20 = func_0x02600b74(bool_TypeInfo,&fStack_1f0);
				SStack_160._list =  CONCAT44(SStack_160._list._4_4_,this._worstOff_5__21 * 100.0);
				pIVar21 = func_0x02600b74(float_TypeInfo,&SStack_160);
				uStack_c0 = CONCAT44(uStack_c0._4_4_,this._frames_5__22);
				pIVar22 = func_0x02600b74(int_TypeInfo,&uStack_c0);
				pSVar23 = System_String.Format("network copy of a thrown knife, stream packet lost + a late one: kept flying its arc every frame for 0.6 s (froze: {0}), worst {1:F1} cm off the real path ({2} frames)",pIVar20,pIVar21,pIVar22);
				if (__this_03 == null) {
		LAB_028f2554:
					ThrowNullReferenceException();
				}
				Wardraft_Dev_BugFixPlayTests.Check(__this_03,bVar8,pSVar23,pIVar22);
				if (this._net_5__2 == null) goto LAB_028f2554;
				Wardraft_Network_Items_ItemNetwork.Despawn(this._net_5__2,this._copy_5__13);
				pWVar44 = this._demo_5__3;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar8 = UnityEngine_Object.op_Inequality(pWVar44,null);
				if (bVar8) {
					if (this._demo_5__3 == null) goto LAB_028f2554;
					UnityEngine_Behaviour.set_enabled(this._demo_5__3,true);
				}
				this.__2__current = 0x0;
				func_0x026009b8(&this.__2__current,0);
				iVar9 = 7;
			}
			else {
				this.__2__current = 0x0;
				func_0x026009b8(&this.__2__current,0);
				iVar9 = 6;
			}
			break;
		case 7:
			bVar8 = false;
			this.__1__state = -1;
			goto LAB_028f2968;
		}
		code_r0x028f2960:
		this.__1__state = iVar9;
		bVar8 = true;
		LAB_028f2968:
		if (*(long *)(lVar5 + 0x28) != lStack_a8) {
			FUN_05699c00();
		}
		return bVar8;
	}

	[DebuggerHidden]
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current()
	{
		return this.__2__current;
	}

	[DebuggerHidden]
	private void System.Collections.IEnumerator.Reset()
	{
		System_NotSupportedException_o *__this_00;
		undefined8 uVar1;

		func_0x02600a20(&System_NotSupportedException_TypeInfo);
		__this_00 = func_0x02600c80();
		System_NotSupportedException.ctor(__this_00);
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_BugFixPlayTests_<Throws>d__19_System_Collections_IEnumerator_Reset__);
		FUN_02600b5c(__this_00,uVar1);
	}

	[DebuggerHidden]
	private object System.Collections.IEnumerator.get_Current()
	{
		return this.__2__current;
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class BugFixPlayTests.<Wounds>d__23 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 814
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	private BugFixPlayTests.<>c__DisplayClass23_0 <>8__1; // 0x20
	public BugFixPlayTests <>4__this; // 0x28
	private GameObject <go>5__2; // 0x30
	private PlayerModelRig <rig>5__3; // 0x38
	private PlayerHitboxes <hb>5__4; // 0x40
	private WoundMarks <wm>5__5; // 0x48
	private Transform <hand>5__6; // 0x50
	private Vector3 <handLocalWound>5__7; // 0x58
	private List<Vector3> <after>5__8; // 0x68
	private SkinnedMeshRenderer <cr>5__9; // 0x70

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	public void .ctor(int <>1__state)
	{
		System_Object.ctor(this);
		this.__1__state = __1__state;
		return;
	}

	[DebuggerHidden]
	private void System.IDisposable.Dispose()
	{
		return;
	}

	private bool MoveNext()
	{
		UnityEngine_Vector3_o *pUVar1;
		uint uVar2;
		int iVar3;
		byte bVar4;
		byte bVar5;
		undefined8 uVar6;
		undefined8 uVar7;
		bool bVar8;
		bool bVar9;
		int iVar10;
		UnityEngine_GameObject_o *pUVar11;
		UnityEngine_GameObject_o *pUVar12;
		UnityEngine_GameObject_o *__this_00;
		UnityEngine_Transform_o *pUVar13;
		Wardraft_Combat_PlayerHitboxes_o *pWVar14;
		UnityEngine_SkinnedMeshRenderer_o **ppUVar15;
		System_Object_array *pSVar16;
		UnityEngine_Renderer_o *pUVar17;
		UnityEngine_Material_array *pUVar18;
		System_Collections_Generic_List_Vector3__o *pSVar19;
		UnityEngine_Transform_o *pUVar20;
		Il2CppObject *pIVar21;
		Il2CppObject *pIVar22;
		System_String_o *pSVar23;
		System_Func_Transform__Transform__o *map;
		System_Collections_Generic_List_Vector3__o *pSVar24;
		UnityEngine_MaterialPropertyBlock_o *pUVar25;
		System_String_o *str1;
		UnityEngine_Mesh_o *__this_01;
		long lVar26;
		Il2CppObject *arg2;
		Wardraft_Combat_CorpseView_o *pWVar27;
		UnityEngine_Object_o *pUVar28;
		MethodInfo *extraout_x1;
		MethodInfo *method_00;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *extraout_x1_03;
		MethodInfo *method_01;
		MethodInfo *in_x3;
		MethodInfo *pMVar29;
		UnityEngine_Object_c *pUVar30;
		UnityEngine_Vector3_StaticFields *pUVar31;
		ulong uVar32;
		uint uVar33;
		UnityEngine_GameObject_o **ppUVar34;
		UnityEngine_SkinnedMeshRenderer_o *pUVar35;
		UnityEngine_Transform_o **ppUVar36;
		Wardraft_Combat_WoundMarks_o **ppWVar37;
		Wardraft_Dev_BugFixPlayTests___c__DisplayClass23_0_o *pWVar38;
		Wardraft_Combat_WoundMarks_o *pWVar39;
		Wardraft_Combat_CorpseView_o **ppWVar40;
		System_Collections_Generic_List_Vector3__o **ppSVar41;
		UnityEngine_Mesh_o **ppUVar42;
		Wardraft_Dev_BugFixPlayTests_o *__this_02;
		Wardraft_Combat_PlayerHitboxes_o **ppWVar43;
		Wardraft_Player_PlayerModelRig_o *pWVar44;
		ulong uVar45;
		undefined8 *puVar46;
		float fVar47;
		undefined4 uVar48;
		double dVar49;
		float fVar50;
		undefined4 uVar51;
		undefined4 uVar52;
		float fVar53;
		double dVar54;
		float fVar55;
		UnityEngine_Vector3_o p;
		UnityEngine_Vector3_o p_00;
		UnityEngine_Vector3_o UVar56;
		UnityEngine_Vector3_o UVar57;
		UnityEngine_Vector3_o position;
		UnityEngine_Vector3_o value;
		System_ValueTuple_int__object__o SStack_110;
		System_ValueTuple_int__object__o SStack_100;
		System_ValueTuple_int__object__o SStack_f0;
		System_ValueTuple_int__object__o SStack_e0;
		float fStack_c4;
		UnityEngine_Vector3_o UStack_c0;
		UnityEngine_Vector3_o UStack_b0;

		UStack_b0.z = 0.0;
		UStack_b0.x = 0.0;
		UStack_b0.y = 0.0;
		UStack_c0.z = 0.0;
		UStack_c0.x = 0.0;
		UStack_c0.y = 0.0;
		fStack_c4 = 0.0;
		if (7 < (uint)this.__1__state) {
			return false;
		}
		__this_02 = this.__4__this;
		switch(this.__1__state) {
		case 0:
			this.__1__state = -1;
			pWVar38 =  func_0x02600c80(Wardraft_Dev_BugFixPlayTests_<>c__DisplayClass23_0_TypeInfo,method);
			System_Object.ctor(pWVar38);
			this.__8__1 = pWVar38;
			func_0x026009b8(&this.__8__1,pWVar38);
			this.__2__current = 0x0;
			func_0x026009b8(&this.__2__current,0);
			this.__1__state = 1;
			return true;
		case 1:
			this.__1__state = -1;
			pUVar11 =  UnityEngine_Resources.Load<object>("PhotonVR/Player", Method_UnityEngine_Resources_Load<GameObject>__);
			pWVar38 = this.__8__1;
			pUVar12 = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
			UnityEngine_GameObject.ctor(pUVar12,"__WoundTest");
			if (pWVar38 != null) {
				ppUVar34 = &pWVar38.root;
				*ppUVar34 = pUVar12;
				func_0x026009b8(ppUVar34,pUVar12);
				if (((this.__8__1 != null) && (pUVar12 = this.__8__1.root, pUVar12 != null)) && (pUVar20 = UnityEngine_GameObject.get_transform(pUVar12), pUVar20 != null)) {
					UnityEngine_Transform.set_position(pUVar20,(UnityEngine_Vector3_o)ZEXT812(0x4448000000000000));
					pUVar12 = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
					UnityEngine_GameObject.ctor(pUVar12,"h");
					if (pUVar12 != null) {
						UnityEngine_GameObject.SetActive(pUVar12,false);
						pUVar20 = UnityEngine_GameObject.get_transform(pUVar12);
						if (((((this.__8__1 != null) && (__this_00 = this.__8__1.root, __this_00 != null)) && (pUVar13 = UnityEngine_GameObject.get_transform(__this_00), pUVar20 != null)) && ((UnityEngine_Transform.SetParent(pUVar20,pUVar13,false), pUVar11 != 0x0 && (pUVar20 = UnityEngine_GameObject.get_transform(pUVar11), pUVar20 != null)))) && (pUVar20 = UnityEngine_Transform.Find(pUVar20,"PlayerModel"), pUVar20 != null)) {
							pUVar11 = UnityEngine_Component.get_gameObject(pUVar20);
							pUVar20 = UnityEngine_GameObject.get_transform(pUVar12);
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c(UnityEngine_Object_TypeInfo);
							}
							pMVar29 = Method_UnityEngine_Object_Instantiate<GameObject>__;
							pUVar11 =  UnityEngine_Object.Instantiate<object>(pUVar11,pUVar20,  Method_UnityEngine_Object_Instantiate<GameObject>__);
							ppUVar34 = &this._go_5__2;
							*ppUVar34 = pUVar11;
							func_0x026009b8(ppUVar34,pUVar11);
							if ((*ppUVar34 != null) && (pSVar16 = UnityEngine_GameObject.GetComponents<object>(*ppUVar34,  Method_UnityEngine_GameObject_GetComponents<MonoBehaviour>__), pSVar16 != null)) {
								if (0 < (int)pSVar16.Length) {
									uVar45 = 0;
									uVar32 = pSVar16.Length & 0xffffffff;
									do {
										if (uVar32 <= uVar45) goto code_r0x028f4710;
										pUVar28 = pSVar16[uVar45];
										if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
										}
										pMVar29 = 0x0;
										bVar8 = UnityEngine_Object.op_Inequality(pUVar28,null);
										if (bVar8) {
											if (pUVar28 != null) {
												pUVar30 = pUVar28.klass;
												bVar4 = (pUVar30._2).naturalAligment;
												bVar5 = (Wardraft_Player_PlayerModelRig_TypeInfo._2).naturalAligment;
												if (((bVar5 <= bVar4) && ((pUVar30._2).typeHierarchy[(ulong)bVar5 - 1] == Wardraft_Player_PlayerModelRig_TypeInfo)) || (((bVar5 = (Wardraft_Combat_PlayerHitboxes_TypeInfo._2).naturalAligment, bVar5 <= bVar4 && ((pUVar30._2).typeHierarchy[(ulong)bVar5 - 1] == Wardraft_Combat_PlayerHitboxes_TypeInfo)) || ((bVar5 = (Wardraft_Combat_WoundMarks_TypeInfo._2).naturalAligment, bVar5 <= bVar4 && ((pUVar30._2).typeHierarchy[(ulong)bVar5 - 1] == Wardraft_Combat_WoundMarks_TypeInfo)))))) goto code_r0x028f3380;
											}
											if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c();
											}
											UnityEngine_Object.DestroyImmediate(pUVar28);
										}
		code_r0x028f3380:
										uVar2 = (uint)pSVar16.Length;
										uVar32 = (ulong)uVar2;
										uVar45 = uVar45 + 1;
									} while ((long)uVar45 < (long)(int)uVar2);
								}
								if (*ppUVar34 != null) {
									pWVar44 =  UnityEngine_GameObject.GetComponent<object>(*ppUVar34,  Method_UnityEngine_GameObject_GetComponent<PlayerModelRig>__);
									this._rig_5__3 = pWVar44;
									func_0x026009b8(&this._rig_5__3,pWVar44);
									if (((this.__8__1 != null) && (pUVar11 = this.__8__1.root, pUVar11 != null)) && (pUVar20 = UnityEngine_GameObject.get_transform(pUVar11), pUVar20 != null)) {
										UVar57 = UnityEngine_Transform.get_position(pUVar20);
										if (this.__8__1 != null)
										{
											pWVar44 = this._rig_5__3;
											pUVar31 = UnityEngine_Vector3_TypeInfo.static_fields;
											fVar47 = UVar57.x + (pUVar31.upVector).x * 1.6;
											fVar53 = UVar57.y + (pUVar31.upVector).y * 1.6;
											fVar55 = UVar57.z + (pUVar31.upVector).z * 1.6;
											UVar57.y = fVar53;
											UVar57.x = fVar47;
											UVar57.z = fVar55;
											pUVar20 = Wardraft_Dev_BugFixPlayTests_<>c__DisplayClass23_0.<Wounds>g__T_0(this.__8__1,"H",UVar57,pMVar29);
											if (pWVar44 != null) {
												ppUVar36 = &pWVar44.headTarget;
												*ppUVar36 = pUVar20;
												func_0x026009b8(ppUVar36,pUVar20);
												if (this.__8__1 != null) {
													pWVar44 = this._rig_5__3;
													fVar53 = fVar53 + -0.6;
													fVar55 = fVar55 + -0.1;
													p.x = fVar47 + 0.4;
													p.y = fVar53;
													p.z = fVar55;
													pUVar20 = Wardraft_Dev_BugFixPlayTests_<>c__DisplayClass23_0.<Wounds>g__T_0(this.__8__1,"L",p,pMVar29);
													if (pWVar44 != null) {
														ppUVar36 = &pWVar44.leftHandTarget;
														*ppUVar36 = pUVar20;
														func_0x026009b8(ppUVar36,pUVar20);
														if (this.__8__1 != null) {
															pWVar44 = this._rig_5__3;
															p_00.x = fVar47 + -0.4;
															p_00.y = fVar53;
															p_00.z = fVar55;
															pUVar20 = Wardraft_Dev_BugFixPlayTests_<>c__DisplayClass23_0.<Wounds>g__T_0(this.__8__1,"R",p_00,pMVar29);
															if (pWVar44 != null) {
																ppUVar36 = &pWVar44.rightHandTarget;
																*ppUVar36 = pUVar20;
																func_0x026009b8(ppUVar36,pUVar20);
																if (*ppUVar34 != null) {
																	pUVar20 = UnityEngine_GameObject.get_transform(*ppUVar34);
																	if (((this.__8__1 != null) && (pUVar11 = this.__8__1.root, pUVar11 != null)) && (pUVar13 = UnityEngine_GameObject.get_transform(pUVar11), pUVar20 != null)) {
																		UnityEngine_Transform.SetParent(pUVar20,pUVar13,true);
																		UnityEngine_GameObject.SetActive(pUVar12,true);
																		this.__2__current = 0x0;
																		func_0x026009b8(&this.__2__current,0);
																		this.__1__state = 2;
																		return true;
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
			break;
		case 2:
			this.__2__current = 0x0;
			this.__1__state = -1;
			func_0x026009b8(&this.__2__current,0);
			iVar10 = 3;
			goto code_r0x028f46d0;
		case 3:
			this.__2__current = 0x0;
			this.__1__state = -1;
			func_0x026009b8(&this.__2__current,0);
			iVar10 = 4;
			goto code_r0x028f46d0;
		case 4:
			this.__1__state = -1;
			if (this._go_5__2 == null) break;
			pWVar14 =  UnityEngine_GameObject.GetComponent<object>(this._go_5__2,  Method_UnityEngine_GameObject_GetComponent<PlayerHitboxes>__);
			ppWVar43 = &this._hb_5__4;
			*ppWVar43 = pWVar14;
			func_0x026009b8(ppWVar43,pWVar14);
			if (this._go_5__2 == null) break;
			pWVar39 =  UnityEngine_GameObject.GetComponent<object>(this._go_5__2,  Method_UnityEngine_GameObject_GetComponent<WoundMarks>__);
			ppWVar37 = &this._wm_5__5;
			*ppWVar37 = pWVar39;
			func_0x026009b8(ppWVar37,pWVar39);
			if (this.__8__1 == null) break;
			ppUVar15 = &this.__8__1.full;
			*ppUVar15 = 0x0;
			func_0x026009b8(ppUVar15,0);
			if ((this._go_5__2 == null) || (pSVar16 = UnityEngine_GameObject.GetComponentsInChildren<object>(this._go_5__2,true,  Method_UnityEngine_GameObject_GetComponentsInChildren<SkinnedMeshRenderer>__), pSVar16 == null)) break;
			uVar2 = (uint)pSVar16.Length;
			if (0 < (int)uVar2) {
				uVar33 = 0;
				do {
					if (uVar2 <= uVar33) goto code_r0x028f4710;
					pUVar28 = pSVar16[(int)uVar33];
					if ((pUVar28 == null) || (pSVar23 = UnityEngine_Object.get_name(pUVar28), pSVar23 == null)) goto code_r0x028f470c;
					iVar10 = System_String.IndexOf(pSVar23,"Headless",5);
					if (iVar10 < 0) {
						if (this.__8__1 == null) goto code_r0x028f470c;
						ppUVar15 = &this.__8__1.full;
						*ppUVar15 = pUVar28;
						func_0x026009b8(ppUVar15,pUVar28);
					}
					uVar2 = (uint)pSVar16.Length;
					uVar33 = uVar33 + 1;
				} while ((int)uVar33 < (int)uVar2);
			}
			if (this.__8__1 == null) break;
			pUVar28 = this.__8__1.full;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar8 = UnityEngine_Object.op_Inequality(pUVar28,null);
			if (bVar8) {
				if (((this.__8__1 == null) || (pUVar17 = this.__8__1.full, pUVar17 == null)) || (pUVar18 = UnityEngine_Renderer.get_sharedMaterials(pUVar17), pUVar18 == null)) break;
				if ((int)pUVar18.Length == 0) goto code_r0x028f4710;
				if ((pUVar18[0] == null) || (pUVar28 =  UnityEngine_Material.get_shader(pUVar18[0]), pUVar28 == null)) break;
				pSVar23 = UnityEngine_Object.get_name(pUVar28);
				bVar8 = System_String.op_Equality(pSVar23,"WARDRAFT/PlayerSkin");
			}
			else {
				bVar8 = false;
			}
			if (this.__8__1 == null) break;
			pUVar28 = this.__8__1.full;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar9 = UnityEngine_Object.op_Inequality(pUVar28,null);
			pSVar23 = "player body uses the wound shader (";
			str1 = "none";
			if (bVar9) {
				if (((this.__8__1 == null) || (pUVar17 = this.__8__1.full, pUVar17 == null)) || (pUVar18 = UnityEngine_Renderer.get_sharedMaterials(pUVar17), pUVar18 == null)) break;
				if ((int)pUVar18.Length == 0) goto code_r0x028f4710;
				if ((pUVar18[0] == null) || (pUVar28 =  UnityEngine_Material.get_shader(pUVar18[0]), pUVar28 == null)) break;
				str1 = UnityEngine_Object.get_name(pUVar28);
			}
			pMVar29 = 0x0;
			pSVar23 = System_String.Concat(pSVar23,str1,")");
			if (__this_02 == null) break;
			Wardraft_Dev_BugFixPlayTests.Check(__this_02,bVar8,pSVar23,pMVar29);
			pWVar38 = this.__8__1;
			__this_01 = func_0x02600c80(UnityEngine_Mesh_TypeInfo);
			UnityEngine_Mesh.ctor(__this_01);
			if (pWVar38 == null) break;
			ppUVar42 = &pWVar38.baked;
			*ppUVar42 = __this_01;
			func_0x026009b8(ppUVar42,__this_01);
			lVar26 = func_0x02600adc(System_ValueTuple<int,_string>___TypeInfo,4);
			SStack_e0._0_8_ = 0.0;
			SStack_e0.Item2 = 0x0;
			System_ValueTuple<int,_object>.ctor(&SStack_e0,7,"right hand", Method_System_ValueTuple<int,_string>__ctor__);
			if (lVar26 == 0) break;
			if (*(int *)(lVar26 + 0x18) == 0) {
		code_r0x028f4710:
				ThrowIndexOutOfRangeException();
			}
			*(Il2CppObject **)(lVar26 + 0x28) = SStack_e0.Item2;
			*(undefined8 *)(lVar26 + 0x20) = SStack_e0._0_8_;
			func_0x026009b8(lVar26 + 0x28,0);
			SStack_f0.Item1 = 0;
			SStack_f0._4_4_ = 0;
			SStack_f0.Item2 = 0x0;
			System_ValueTuple<int,_object>.ctor(&SStack_f0,0,"head", Method_System_ValueTuple<int,_string>__ctor__);
			if (*(uint *)(lVar26 + 0x18) < 2) goto code_r0x028f4710;
			*(Il2CppObject **)(lVar26 + 0x38) = SStack_f0.Item2;
			*(undefined8 *)(lVar26 + 0x30) = SStack_f0._0_8_;
			func_0x026009b8(lVar26 + 0x38,0);
			SStack_100.Item1 = 0;
			SStack_100._4_4_ = 0;
			SStack_100.Item2 = 0x0;
			System_ValueTuple<int,_object>.ctor(&SStack_100,1,"chest", Method_System_ValueTuple<int,_string>__ctor__);
			if (*(uint *)(lVar26 + 0x18) < 3) goto code_r0x028f4710;
			*(Il2CppObject **)(lVar26 + 0x48) = SStack_100.Item2;
			*(undefined8 *)(lVar26 + 0x40) = SStack_100._0_8_;
			func_0x026009b8(lVar26 + 0x48,0);
			SStack_110.Item1 = 0;
			SStack_110._4_4_ = 0;
			SStack_110.Item2 = 0x0;
			System_ValueTuple<int,_object>.ctor(&SStack_110,3,"left forearm", Method_System_ValueTuple<int,_string>__ctor__);
			if (*(uint *)(lVar26 + 0x18) < 4) goto code_r0x028f4710;
			*(Il2CppObject **)(lVar26 + 0x58) = SStack_110.Item2;
			*(undefined8 *)(lVar26 + 0x50) = SStack_110._0_8_;
			func_0x026009b8(lVar26 + 0x58,0);
			if (0 < (int)*(ulong *)(lVar26 + 0x18)) {
				uVar45 = 0;
				uVar32 = *(ulong *)(lVar26 + 0x18) & 0xffffffff;
				puVar46 = (undefined8 *)(lVar26 + 0x28);
				do {
					if (uVar32 <= uVar45) goto code_r0x028f4710;
					if (*ppWVar43 == null) goto code_r0x028f470c;
					iVar10 = *(int *)(puVar46 + -1);
					pIVar21 = *puVar46;
					pUVar20 = Wardraft_Combat_PlayerHitboxes.Bone(*ppWVar43,iVar10);
					if (*ppWVar43 == null) goto code_r0x028f470c;
					Wardraft_Combat_PlayerHitboxes.GetPart(*ppWVar43,iVar10,&UStack_b0,&UStack_c0,&fStack_c4);
					fVar53 = UStack_b0.z;
					uVar7 = UStack_b0._0_8_;
					fVar47 = UStack_c0.z;
					uVar6 = UStack_c0._0_8_;
					pMVar29 = extraout_x1_02;
					if (this.__8__1 == null) goto code_r0x028f470c;
					pUVar1 = &UnityEngine_Vector3.backVector;
					uVar51 = pUVar1.x;
					uVar52 = pUVar1.y;
					UVar57 = *pUVar1;
					UVar56.x = ((float)uVar7 + (float)uVar6) * 0.5 + (float)uVar51 * fStack_c4;
					fVar55 = (SUB84(uVar7,4) + SUB84(uVar6,4)) * 0.5 + (float)uVar52 * fStack_c4;
					fVar53 = (fVar53 + fVar47) * 0.5 + (UnityEngine_Vector3.backVector).z * fStack_c4;
					UVar56.y = fVar55;
					UVar56.z = fVar53;
					fVar47 = Wardraft_Dev_BugFixPlayTests_<>c__DisplayClass23_0.<Wounds>g__SurfaceDist_1(this.__8__1,UVar56,pMVar29);
					pWVar39 = *ppWVar37;
					if ((pWVar39 == null) || (pUVar20 == null)) goto code_r0x028f470c;
					iVar10 = pWVar39.count;
					position.y = fVar55;
					position.x = UVar56.x;
					position.z = fVar53;
					UVar56 = UnityEngine_Transform.InverseTransformPoint(pUVar20,position);
					UVar57 = UnityEngine_Transform.InverseTransformDirection(pUVar20,UVar57);
					Wardraft_Combat_WoundMarks.Add(pWVar39,pUVar20,UVar56,UVar57,false);
					if ((*ppWVar37 == null) || (pSVar19 = Wardraft_Combat_WoundMarks.WorldPoints(*ppWVar37), pSVar19 == null)) goto code_r0x028f470c;
					UVar57 = System_Collections_Generic_List<Vector3>.get_Item(pSVar19,pSVar19._size + -1,  Method_System_Collections_Generic_List<Vector3>_get_Item__);
					if (this.__8__1 == null) goto code_r0x028f470c;
					fVar53 = Wardraft_Dev_BugFixPlayTests_<>c__DisplayClass23_0.<Wounds>g__SurfaceDist_1(this.__8__1,UVar57,method_01);
					if (*ppWVar37 == null) goto code_r0x028f470c;
					iVar3 = (*ppWVar37).count;
					SStack_e0.Item1 = (int)(fVar53 * 1000.0);
					pIVar22 = func_0x02600b74(float_TypeInfo,&SStack_e0);
					SStack_f0.Item1 = (int)(fVar47 * 1000.0);
					arg2 = func_0x02600b74(float_TypeInfo,&SStack_f0);
					pSVar23 = System_String.Format("{0} hit: wound {1:F1} mm from the visible surface (the hitbox-surface spot was {2:F0} mm off it = the old floating blob)",pIVar21,pIVar22,arg2);
					Wardraft_Dev_BugFixPlayTests.Check(__this_02,fVar53 < 0.004 && iVar3 == iVar10 + 1,pSVar23,arg2);
					uVar32 = (ulong)*(uint *)(lVar26 + 0x18);
					uVar45 = uVar45 + 1;
					puVar46 = puVar46 + 2;
				} while ((long)uVar45 < (long)(int)*(uint *)(lVar26 + 0x18));
			}
			pUVar25 =  func_0x02600c80(UnityEngine_MaterialPropertyBlock_TypeInfo);
			UnityEngine_MaterialPropertyBlock.ctor(pUVar25);
			if (((this.__8__1 == null) || (pUVar17 = this.__8__1.full, pUVar17 == null)) || (UnityEngine_Renderer.GetPropertyBlock(pUVar17,pUVar25), pUVar25 == null)) break;
			fVar47 = (float)FUN_05443944(pUVar25,"_WoundCount",0);
			if ((System_Math_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			dVar54 = (double)fVar47;
			dVar49 = (double)func_0x05699b50(dVar54,&SStack_e0);
			if (0.0 <= fVar47) {
				if (dVar49 == 0.5) {
					dVar49 = 1.0;
					goto code_r0x028f4350;
				}
				dVar54 = (double)(long)(dVar54 + 0.5);
			}
			else if (dVar49 == -0.5) {
				dVar49 = -1.0;
		code_r0x028f4350:
				dVar54 = (double)SStack_e0._0_8_;
				if (((long)(double)SStack_e0._0_8_ & 1U) != 0) {
					dVar54 = (double)SStack_e0._0_8_ + dVar49;
				}
			}
			else {
				dVar54 = (double)(long)(dVar54 + -0.5);
			}
			iVar10 = -0x80000000;
			if (dVar54 != INFINITY) {
				iVar10 = (int)dVar54;
			}
			if (*ppWVar37 != null) {
				iVar3 = (*ppWVar37).count;
				uVar48 = FUN_05443944(pUVar25,"_WoundCount",0);
				SStack_e0.Item1 = uVar48;
				pIVar21 = func_0x02600b74(float_TypeInfo,&SStack_e0);
				if (*ppWVar37 != null) {
					SStack_f0.Item1 = (*ppWVar37).count;
					pIVar22 = func_0x02600b74(int_TypeInfo,&SStack_f0);
					pMVar29 = 0x0;
					pSVar23 = System_String.Format("body shader has {0} wounds = {1}",pIVar21,pIVar22);
					Wardraft_Dev_BugFixPlayTests.Check(__this_02,iVar10 == iVar3,pSVar23,pMVar29);
					if (*ppWVar43 != null) {
						pUVar20 = Wardraft_Combat_PlayerHitboxes.Bone(*ppWVar43,7);
						ppUVar36 = &this._hand_5__6;
						*ppUVar36 = pUVar20;
						func_0x026009b8(ppUVar36,pUVar20);
						if (this._wm_5__5 != null) {
							pUVar20 = *ppUVar36;
							pSVar19 = Wardraft_Combat_WoundMarks.WorldPoints(this._wm_5__5);
							if ((pSVar19 != null) && (UVar57 = System_Collections_Generic_List<Vector3>.get_Item(pSVar19,0,  Method_System_Collections_Generic_List<Vector3>_get_Item__), pUVar20 != null)) {
								UVar57 = UnityEngine_Transform.InverseTransformPoint(pUVar20,UVar57);
								pWVar44 = this._rig_5__3;
								(this._handLocalWound_5__7).x = UVar57.x;
								(this._handLocalWound_5__7).y = UVar57.y;
								(this._handLocalWound_5__7).z = UVar57.z;
								if ((pWVar44 != null) && (pUVar20 = pWVar44.rightHandTarget, pUVar20 != null)) {
									UVar57 = UnityEngine_Transform.get_position(pUVar20);
									value.x = UVar57.x + -0.2;
									value.y = UVar57.y + 0.3;
									value.z = UVar57.z + -0.2;
									UnityEngine_Transform.set_position(pUVar20,value);
									this.__2__current = 0x0;
									func_0x026009b8(&this.__2__current,0);
									iVar10 = 5;
									goto code_r0x028f46d0;
								}
							}
						}
					}
				}
			}
			break;
		case 5:
			this.__2__current = 0x0;
			this.__1__state = -1;
			func_0x026009b8(&this.__2__current,0);
			iVar10 = 6;
		code_r0x028f46d0:
			this.__1__state = iVar10;
			return true;
		case 6:
			this.__1__state = -1;
			if (this._hand_5__6 != null) {
				UVar57 = UnityEngine_Transform.TransformPoint(this._hand_5__6,(this._handLocalWound_5__7).x, (this._handLocalWound_5__7).y,(this._handLocalWound_5__7).z);
				if ((this._wm_5__5 != null) && (pSVar19 = Wardraft_Combat_WoundMarks.WorldPoints(this._wm_5__5), pSVar19 != null)) {
					UVar56 = System_Collections_Generic_List<Vector3>.get_Item(pSVar19,0,  Method_System_Collections_Generic_List<Vector3>_get_Item__);
					fVar55 = UVar57.x - UVar56.x;
					fVar53 = UVar57.y - UVar56.y;
					fVar47 = UVar57.z - UVar56.z;
					if ((System_Math_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					if (0.0005 <= SQRT(fVar47 * fVar47 + fVar55 * fVar55 + fVar53 * fVar53)) {
						bVar8 = false;
					}
					else {
						if (this._wm_5__5 == null) break;
						pWVar38 = this.__8__1;
						pSVar19 = Wardraft_Combat_WoundMarks.WorldPoints(this._wm_5__5);
						if ((pSVar19 == null) || (UVar57 = System_Collections_Generic_List<Vector3>.get_Item(pSVar19,0,  Method_System_Collections_Generic_List<Vector3>_get_Item__), pWVar38 == null)) break;
						fVar47 = Wardraft_Dev_BugFixPlayTests_<>c__DisplayClass23_0.<Wounds>g__SurfaceDist_1(pWVar38,UVar57,method_00);
						bVar8 = fVar47 < 0.006;
					}
					if (__this_02 != null) {
						Wardraft_Dev_BugFixPlayTests.Check(__this_02,bVar8,"the hand wound moves with the hand and stays on it",in_x3);
						pWVar39 = this._wm_5__5;
						iVar10 = 10;
						do {
							if (this._hb_5__4 == null) goto code_r0x028f470c;
							pUVar20 = Wardraft_Combat_PlayerHitboxes.Bone(this._hb_5__4,1);
							pUVar31 = UnityEngine_Vector3_TypeInfo.static_fields;
							UVar57 = pUVar31.zeroVector;
							if (cRam0000000005e09133 == '\0') {
								func_0x02600a0c(&UnityEngine_Vector3_TypeInfo);
								cRam0000000005e09133 = '\x01';
								pUVar31 = UnityEngine_Vector3_TypeInfo.static_fields;
							}
							if (pWVar39 == null) goto code_r0x028f470c;
							Wardraft_Combat_WoundMarks.Add(pWVar39,pUVar20,UVar57,pUVar31.forwardVector,false);
							pWVar39 = this._wm_5__5;
							iVar10 = iVar10 + -1;
						} while (iVar10 != 0);
						if (pWVar39 != null) {
							iVar10 = pWVar39.count;
							SStack_e0.Item1 = 8;
							pIVar21 = func_0x02600b74(int_TypeInfo,&SStack_e0);
							if (this._wm_5__5 != null) {
								SStack_f0.Item1 = this._wm_5__5.count;
								pIVar22 = func_0x02600b74(int_TypeInfo,&SStack_f0);
								pMVar29 = 0x0;
								pSVar23 = System_String.Format("max {0} wounds per player ({1})",pIVar21,pIVar22);
								Wardraft_Dev_BugFixPlayTests.Check(__this_02,iVar10 == 8,pSVar23,pMVar29);
								pWVar38 = this.__8__1;
								if ((Wardraft_Combat_CorpseView_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								pWVar27 = Wardraft_Combat_CorpseView.Create("__woundCorpse");
								if (pWVar38 != null) {
									ppWVar40 = &pWVar38.corpse;
									*ppWVar40 = pWVar27;
									func_0x026009b8(ppWVar40,pWVar27);
									if (this._wm_5__5 != null) {
										pSVar19 = Wardraft_Combat_WoundMarks.WorldPoints(this._wm_5__5);
										pWVar38 = this.__8__1;
										if (pWVar38 != null) {
											pWVar27 = pWVar38.corpse;
											pUVar35 = pWVar38.full;
											pWVar44 = this._rig_5__3;
											pUVar31 = UnityEngine_Vector3_TypeInfo.static_fields;
											UVar57 = pUVar31.forwardVector;
											if (cRam0000000005e09062 == '\0') {
												func_0x02600a0c(&UnityEngine_Vector3_TypeInfo);
												cRam0000000005e09062 = '\x01';
												pUVar31 = UnityEngine_Vector3_TypeInfo.static_fields;
											}
											if (pWVar27 != null) {
												Wardraft_Combat_CorpseView.Show(pWVar27,pUVar35,pWVar44,UVar57,5.0,1,0x0,(UnityEngine_Vector3_o)ZEXT412(0),pUVar31.zeroVector,false);
												pWVar39 = this._wm_5__5;
												pWVar38 = this.__8__1;
												map =  func_0x02600c80(System_Func<Transform,_Transform>_TypeInfo);
												System_Func<object,_object>.ctor(map,pWVar38, (longlong) Method_Wardraft_Dev_BugFixPlayTests_<>c__DisplayClass23_0_<Wounds>b__2__,null);
												if (((this.__8__1 != null) && (pWVar27 = this.__8__1.corpse, pWVar27 != null)) && (pUVar20 = Wardraft_Combat_CorpseView.get_BodyTransform(pWVar27), pWVar39 != null)) {
													Wardraft_Combat_WoundMarks.MoveTo(pWVar39,map,pUVar20);
													if (this._wm_5__5 != null) {
														pSVar24 = Wardraft_Combat_WoundMarks.WorldPoints(this._wm_5__5);
														ppSVar41 = &this._after_5__8;
														*ppSVar41 = pSVar24;
														func_0x026009b8(ppSVar41,pSVar24);
														if ((pSVar19 != null) && (pSVar24 = *ppSVar41, pSVar24 != null)) {
															iVar10 = 0;
															fVar47 = 0.0;
															do {
																iVar3 = pSVar19._size;
																if (pSVar24._size <= pSVar19._size) {
																	iVar3 = pSVar24._size;
																}
																if (iVar3 <= iVar10) {
																	if ((this.__8__1 == null) || (pWVar27 = this.__8__1.corpse, pWVar27 == null)) break;
																	pUVar35 =  UnityEngine_Component.GetComponentInChildren<object>(pWVar27, 

																										Method_UnityEngine_Component_GetComponentInChildren<SkinnedMeshRenderer>__);
																	ppUVar15 = &this._cr_5__9;
																	*ppUVar15 = pUVar35;
																	func_0x026009b8(ppUVar15,pUVar35);
																	pUVar25 =  func_0x02600c80(UnityEngine_MaterialPropertyBlock_TypeInfo);
																	UnityEngine_MaterialPropertyBlock.ctor(pUVar25);
																	if (*ppUVar15 == null) break;
																	UnityEngine_Renderer.GetPropertyBlock(*ppUVar15,pUVar25);
																	if (*ppSVar41 == null) break;
																	iVar10 = (*ppSVar41)._size;
																	bVar8 = false;
																	if ((iVar10 == pSVar19._size) && (fVar47 < 0.01)) {
																		if (pUVar25 == null) break;
																		fVar53 = (float)FUN_05443944(pUVar25,"_WoundCount",0);
																		if ((System_Math_TypeInfo._2).cctor_finished == 0) {
																			func_0x02600b6c();
																		}
																		dVar54 = (double)fVar53;
																		dVar49 = (double)func_0x05699b50(dVar54,&SStack_e0);
																		if (0.0 <= fVar53) {
																			if (dVar49 == 0.5) {
																				dVar49 = 1.0;
																				goto code_r0x028f4458;
																			}
																			dVar54 = (double)(long)(dVar54 + 0.5);
																		}
																		else if (dVar49 == -0.5) {
																			dVar49 = -1.0;
		code_r0x028f4458:
																			dVar54 = (double)SStack_e0._0_8_;
																			if (((long)(double)SStack_e0._0_8_ & 1U) != 0) {
																				dVar54 = (double)SStack_e0._0_8_ + dVar49;
																			}
																		}
																		else {
																			dVar54 = (double)(long)(dVar54 + -0.5);
																		}
																		if (*ppSVar41 == null) break;
																		iVar10 = (*ppSVar41)._size;
																		iVar3 = -0x80000000;
																		if (dVar54 != INFINITY) {
																			iVar3 = (int)dVar54;
																		}
																		bVar8 = iVar3 == iVar10;
																	}
																	SStack_e0.Item1 = iVar10;
																	pIVar21 = func_0x02600b74(int_TypeInfo,&SStack_e0);
																	SStack_f0.Item1 = (int)(fVar47 * 1000.0);
																	pIVar22 = func_0x02600b74(float_TypeInfo,&SStack_f0);
																	pMVar29 = 0x0;
																	pSVar23 = System_String.Format("death: {0} wounds moved to the ragdoll at the same spots (worst {1:F1} mm), the ragdoll's shader shows them",pIVar21,pIVar22);
																	Wardraft_Dev_BugFixPlayTests.Check(__this_02,bVar8,pSVar23,pMVar29);
																	pIVar21 =  func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
																	UnityEngine_WaitForSeconds.ctor(pIVar21,0.8);
																	this.__2__current = pIVar21;
																	func_0x026009b8(&this.__2__current,pIVar21);
																	iVar10 = 7;
																	goto code_r0x028f46d0;
																}
																UVar57 = System_Collections_Generic_List<Vector3>.get_Item(pSVar19,iVar10,  Method_System_Collections_Generic_List<Vector3>_get_Item__);
																if (*ppSVar41 == null) break;
																UVar56 = System_Collections_Generic_List<Vector3>.get_Item(*ppSVar41,iVar10,  Method_System_Collections_Generic_List<Vector3>_get_Item__);
																if ((System_Math_TypeInfo._2).cctor_finished == 0) {
																	func_0x02600b6c();
																}
																fVar53 = UVar57.x - UVar56.x;
																fVar55 = UVar57.y - UVar56.y;
																fVar50 = UVar57.z - UVar56.z;
																pSVar24 = *ppSVar41;
																fVar53 = SQRT(fVar50 * fVar50 + fVar53 * fVar53 + fVar55 * fVar55);
																if (fVar47 <= fVar53) {
																	fVar47 = fVar53;
																}
																iVar10 = iVar10 + 1;
															} while (pSVar24 != null);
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
			break;
		case 7:
			this.__1__state = -1;
			if (this._after_5__8 != null) {
				if (this._after_5__8._size < 1) {
					bVar8 = false;
				}
				else {
					if (this._wm_5__5 == null) break;
					pUVar35 = this._cr_5__9;
					pSVar19 = Wardraft_Combat_WoundMarks.WorldPoints(this._wm_5__5);
					if (pSVar19 == null) break;
					UVar57 = System_Collections_Generic_List<Vector3>.get_Item(pSVar19,0,  Method_System_Collections_Generic_List<Vector3>_get_Item__);
					pMVar29 = extraout_x1_00;
					if ((Wardraft_Dev_BugFixPlayTests_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
						pMVar29 = extraout_x1_01;
					}
					fVar47 = Wardraft_Dev_BugFixPlayTests.SurfaceDistOn(pUVar35,UVar57,pMVar29);
					bVar8 = fVar47 < 0.012;
				}
				if (__this_02 != null) {
					Wardraft_Dev_BugFixPlayTests.Check(__this_02,bVar8,"after falling, the wound is still on the ragdoll's surface",in_x3);
					if (this._wm_5__5 != null) {
						Wardraft_Combat_WoundMarks.Clear(this._wm_5__5);
						if (this._wm_5__5 != null) {
							Wardraft_Dev_BugFixPlayTests.Check(__this_02,this._wm_5__5.count == 0,"respawn clears them",in_x3);
							if ((this.__8__1 != null) && (pWVar27 = this.__8__1.corpse, pWVar27 != null)) {
								Wardraft_Combat_CorpseView.Hide(pWVar27);
								if ((this.__8__1 != null) && (pWVar27 = this.__8__1.corpse, pWVar27 != null))
								{
									pUVar28 =  UnityEngine_Component.get_gameObject(pWVar27);
									if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c(UnityEngine_Object_TypeInfo);
									}
									UnityEngine_Object.Destroy(pUVar28);
									if (this.__8__1 != null) {
										UnityEngine_Object.Destroy(this.__8__1.root);
										if (this.__8__1 != null)
										{
											UnityEngine_Object.Destroy(this.__8__1.baked);
											return false;
										}
									}
								}
							}
						}
					}
				}
			}
		}
		code_r0x028f470c:
		ThrowNullReferenceException();
	}

	[DebuggerHidden]
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current()
	{
		return this.__2__current;
	}

	[DebuggerHidden]
	private void System.Collections.IEnumerator.Reset()
	{
		System_NotSupportedException_o *__this_00;
		undefined8 uVar1;

		func_0x02600a20(&System_NotSupportedException_TypeInfo);
		__this_00 = func_0x02600c80();
		System_NotSupportedException.ctor(__this_00);
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_BugFixPlayTests_<Wounds>d__23_System_Collections_IEnumerator_Reset__);
		FUN_02600b5c(__this_00,uVar1);
	}

	[DebuggerHidden]
	private object System.Collections.IEnumerator.get_Current()
	{
		return this.__2__current;
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class BugFixPlayTests.<Wrap>d__16 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 815
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public BugFixPlayTests <>4__this; // 0x20
	public IEnumerator body; // 0x28

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	public void .ctor(int <>1__state)
	{
		System_Object.ctor(this);
		this.__1__state = __1__state;
		return;
	}

	[DebuggerHidden]
	private void System.IDisposable.Dispose()
	{
		return;
	}

	private bool MoveNext()
	{
		int iVar1;
		System_String_o *pSVar2;
		System_Text_StringBuilder_o *pSVar3;
		Il2CppObject *arg0;
		UnityEngine_Object_o *obj;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		Wardraft_Dev_BugFixPlayTests_o *__this_00;
		System_Text_StringBuilder_o **ppSVar4;
		int iStack_24;

		__this_00 = this.__4__this;
		if (this.__1__state == 1) {
			this.__1__state = -1;
			if (__this_00 != null) {
				iVar1 = __this_00.fails;
				if ((Wardraft_Dev_BugFixPlayTests_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Dev_BugFixPlayTests_TypeInfo,method);
					method = extraout_x1_00;
				}
				if ((Wardraft_Dev_BugFixPlayTests_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Dev_BugFixPlayTests_TypeInfo,method);
				}
				Wardraft_Dev_BugFixPlayTests._Failures_k__BackingField = iVar1;
				pSVar3 = __this_00.log;
				pSVar2 = "ALL PASSED";
				if (__this_00.fails != 0) {
					iStack_24 = __this_00.fails;
					arg0 = func_0x02600b74(int_TypeInfo,&iStack_24);
					pSVar2 = System_String.Format("{0} FAILED",arg0);
				}
				if (pSVar3 != null) {
					System_Text_StringBuilder.AppendLine(pSVar3,pSVar2);
					pSVar3 = __this_00.log;
					if (pSVar3 != null) {
						pSVar2 =  (*(pSVar3.klass.vtable)._3_ToString.methodPtr) (pSVar3,(pSVar3.klass.vtable)._3_ToString.method);
						if ((Wardraft_Dev_BugFixPlayTests_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(Wardraft_Dev_BugFixPlayTests_TypeInfo);
						}
						if ((Wardraft_Dev_BugFixPlayTests_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						Wardraft_Dev_BugFixPlayTests._LastReport_k__BackingField = pSVar2;
						func_0x026009b8(Wardraft_Dev_BugFixPlayTests_TypeInfo.static_fields,pSVar2);
						if ((Wardraft_Dev_BugFixPlayTests_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pSVar2 = Wardraft_Dev_BugFixPlayTests._LastReport_k__BackingField;
						if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(UnityEngine_Debug_TypeInfo);
						}
						UnityEngine_Debug.Log(pSVar2);
						System_IO_Directory.CreateDirectory("Logs");
						pSVar2 = System_String.Concat("Logs/bugfix_",__this_00.testName,".txt");
						if ((Wardraft_Dev_BugFixPlayTests_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						if ((Wardraft_Dev_BugFixPlayTests_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						System_IO_File.WriteAllText(pSVar2,Wardraft_Dev_BugFixPlayTests. _LastReport_k__BackingField);
						if ((Wardraft_Dev_BugFixPlayTests_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						if ((Wardraft_Dev_BugFixPlayTests_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						Wardraft_Dev_BugFixPlayTests._Running_k__BackingField = false;
						obj =  UnityEngine_Component.get_gameObject(__this_00);
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(UnityEngine_Object_TypeInfo);
						}
						UnityEngine_Object.Destroy(obj);
						return false;
					}
				}
			}
		}
		else {
			if (this.__1__state != 0) {
				return false;
			}
			this.__1__state = -1;
			if (__this_00 != null) {
				__this_00.fails = 0;
				pSVar2 = System_String.Concat("=== ",__this_00.testName," ===\n");
				pSVar3 = func_0x02600c80(System_Text_StringBuilder_TypeInfo);
				System_Text_StringBuilder.ctor(pSVar3,pSVar2);
				ppSVar4 = &__this_00.log;
				*ppSVar4 = pSVar3;
				func_0x026009b8(ppSVar4,pSVar3);
				pSVar3 = *ppSVar4;
				if (pSVar3 != null) {
					pSVar2 =  (*(pSVar3.klass.vtable)._3_ToString.methodPtr) (pSVar3,(pSVar3.klass.vtable)._3_ToString.method);
					if ((Wardraft_Dev_BugFixPlayTests_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(Wardraft_Dev_BugFixPlayTests_TypeInfo);
					}
					if ((Wardraft_Dev_BugFixPlayTests_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					Wardraft_Dev_BugFixPlayTests._LastReport_k__BackingField = pSVar2;
					func_0x026009b8(Wardraft_Dev_BugFixPlayTests_TypeInfo.static_fields,pSVar2);
					this.__2__current = this.body;
					func_0x026009b8(&this.__2__current);
					this.__1__state = 1;
					return true;
				}
			}
		}
		ThrowNullReferenceException();
	}

	[DebuggerHidden]
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current()
	{
		return this.__2__current;
	}

	[DebuggerHidden]
	private void System.Collections.IEnumerator.Reset()
	{
		System_NotSupportedException_o *__this_00;
		undefined8 uVar1;

		func_0x02600a20(&System_NotSupportedException_TypeInfo);
		__this_00 = func_0x02600c80();
		System_NotSupportedException.ctor(__this_00);
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_BugFixPlayTests_<Wrap>d__16_System_Collections_IEnumerator_Reset__);
		FUN_02600b5c(__this_00,uVar1);
	}

	[DebuggerHidden]
	private object System.Collections.IEnumerator.get_Current()
	{
		return this.__2__current;
	}
}

// Namespace: Wardraft.Dev
public class BugFixPlayTests : MonoBehaviour // TypeDefIndex: 816
{
	// Fields
	[CompilerGenerated]
	private static string <LastReport>k__BackingField; // 0x0
	[CompilerGenerated]
	private static bool <Running>k__BackingField; // 0x8
	[CompilerGenerated]
	private static int <Failures>k__BackingField; // 0xC
	private StringBuilder log; // 0x20
	private int fails; // 0x28
	private string testName; // 0x30

	// Properties
	public static string LastReport { get; set; }
	public static bool Running { get; set; }
	public static int Failures { get; set; }

	// Methods

	[CompilerGenerated]
	public static string get_LastReport()
	{
		if ((Wardraft_Dev_BugFixPlayTests_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_BugFixPlayTests._LastReport_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_LastReport(string value)
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_Dev_BugFixPlayTests_StaticFields *pWVar4;
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_BugFixPlayTests_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_BugFixPlayTests_TypeInfo,method);
		}
		Wardraft_Dev_BugFixPlayTests._LastReport_k__BackingField = value;
		pWVar4 = Wardraft_Dev_BugFixPlayTests_TypeInfo.static_fields;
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
	public static bool get_Running()
	{
		if ((Wardraft_Dev_BugFixPlayTests_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_BugFixPlayTests._Running_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_Running(bool value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_BugFixPlayTests_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_BugFixPlayTests_TypeInfo,method);
		}
		Wardraft_Dev_BugFixPlayTests._Running_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public static int get_Failures()
	{
		if ((Wardraft_Dev_BugFixPlayTests_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_BugFixPlayTests._Failures_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_Failures(int value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_BugFixPlayTests_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_BugFixPlayTests_TypeInfo,method);
		}
		Wardraft_Dev_BugFixPlayTests._Failures_k__BackingField = value;
		return;
	}

	public static void Start(string which)
	{
		bool bVar1;
		System_String_o *name;
		UnityEngine_GameObject_o *this;
		Wardraft_Dev_BugFixPlayTests_o *__this_00;
		System_Collections_IEnumerator_o *pSVar2;
		ulong uVar3;
		undefined8 uVar4;
		undefined8 uVar5;
		MethodInfo *method_00;
		MethodInfo *method_01;
		MethodInfo *method_02;
		MethodInfo *method_03;

		name = System_String.Concat("__BugFixPlayTests_",which);
		this = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
		UnityEngine_GameObject.ctor(this,name);
		__this_00.testName = which;
		func_0x026009b8(&__this_00.testName,which);
		method_03 = 0x0;
		bVar1 = System_String.op_Equality(which,"throws");
		if (bVar1) {
			pSVar2 = Wardraft_Dev_BugFixPlayTests.Throws(__this_00,method_00);
		}
		else {
			method_03 = 0x0;
			bVar1 = System_String.op_Equality(which,"breaks");
			if (bVar1) {
				pSVar2 = Wardraft_Dev_BugFixPlayTests.Breaks(__this_00,method_01);
			}
			else {
				method_03 = 0x0;
				bVar1 = System_String.op_Equality(which,"wounds");
				if (bVar1) {
					pSVar2 = Wardraft_Dev_BugFixPlayTests.Wounds(__this_00,method_02);
				}
				else {
					pSVar2 = Wardraft_Dev_BugFixPlayTests.Reconnect(__this_00,method_02);
				}
			}
		}
		if ((Wardraft_Dev_BugFixPlayTests_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Dev_BugFixPlayTests_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		Wardraft_Dev_BugFixPlayTests._Running_k__BackingField = true;
		pSVar2 = Wardraft_Dev_BugFixPlayTests.Wrap(__this_00,pSVar2,method_03);
		if (pSVar2 == null) {
			func_0x02600a20(&System_NullReferenceException_TypeInfo,0,0);
			uVar4 = func_0x02600c80();
			uVar5 = func_0x02600a20(&"routine is null");
			FUN_04b526d4(uVar4,uVar5,0);
		}
		else {
			if (pcRam0000000005e1aed0 == (code *)0x0) {
				pcRam0000000005e1aed0 = (code *)func_0x026009d0(&UNK_0116cc75 /* constant table: int[] {1953066581, 1735279993, 778399337, 1869508429} */);
			}
			uVar3 = (*pcRam0000000005e1aed0)(__this_00);
			if ((uVar3 & 1) != 0) {
				if (pcRam0000000005e1aee0 == (code *)0x0) {
					pcRam0000000005e1aee0 = (code *)func_0x026009d0(&UNK_01178275 /* constant table: int[] {1953066581, 1735279993, 778399337, 1869508429} */);
				}
				(*pcRam0000000005e1aee0)(__this_00,pSVar2);
				return;
			}
			func_0x02600a20(&System_ArgumentException_TypeInfo);
			uVar4 = func_0x02600c80();
			uVar5 = func_0x02600a20(&"Coroutines can only be stopped on a MonoBehaviour");
			FUN_04aa56bc(uVar4,uVar5,0);
		}
		uVar5 = func_0x02600a20(&Method_UnityEngine_MonoBehaviour_StartCoroutine__);
		FUN_02600b5c(uVar4,uVar5);
	}

	[IteratorStateMachine(typeof(BugFixPlayTests.<Wrap>d__16))]
	private IEnumerator Wrap(IEnumerator body)
	{
		System_Collections_IEnumerator_o *__this_00;

		__this_00 =  func_0x02600c80(Wardraft_Dev_BugFixPlayTests_<Wrap>d__16_TypeInfo);
		System_Object.ctor(__this_00);
		*(undefined4 *)&__this_00.field_0x10 = 0;
		__this_00[1].monitor = this;
		func_0x026009b8(&__this_00[1].monitor,this);
		*(System_Collections_IEnumerator_o **)&__this_00[1].field_0x10 = body;
		func_0x026009b8(&__this_00[1].field_0x10,body);
		return __this_00;
	}

	private void Check(bool ok, string what)
	{
		ulong *puVar1;
		System_String_o **ppSVar2;
		char cVar3;
		bool bVar4;
		System_String_o *pSVar5;
		Wardraft_Dev_BugFixPlayTests_StaticFields *pWVar6;
		System_Text_StringBuilder_o *pSVar7;

		ppSVar2 = &"  PASS  ";
		if (!ok) {
			ppSVar2 = &"  FAIL  ";
		}
		pSVar7 = this.log;
		pSVar5 = System_String.Concat(*ppSVar2,what);
		if (pSVar7 != null) {
			System_Text_StringBuilder.AppendLine(pSVar7,pSVar5);
			if (!ok) {
				this.fails = this.fails + 1;
			}
			pSVar7 = this.log;
			if (pSVar7 != null) {
				pSVar5 =  (*(pSVar7.klass.vtable)._3_ToString.methodPtr) (pSVar7,(pSVar7.klass.vtable)._3_ToString.method);
				if ((Wardraft_Dev_BugFixPlayTests_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Dev_BugFixPlayTests_TypeInfo);
				}
				if ((Wardraft_Dev_BugFixPlayTests_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_Dev_BugFixPlayTests._LastReport_k__BackingField = pSVar5;
				pWVar6 = Wardraft_Dev_BugFixPlayTests_TypeInfo.static_fields;
				if (iRam0000000006032b30 != 0) {
					puVar1 = (ulong *)(((ulong)pWVar6 >> 0x12 & 0x7fff) * 8 + 0x5e66b08);
					do {
						cVar3 = '\x01';
						bVar4 = (bool)ExclusiveMonitorPass(puVar1,0x10);
						if (bVar4) {
							*puVar1 = *puVar1 | 1L << ((ulong)pWVar6 >> 0xc & 0x3f);
							cVar3 = ExclusiveMonitorsStatus();
						}
					} while (cVar3 != '\0');
				}
				return;
			}
		}
		ThrowNullReferenceException();
	}

	[IteratorStateMachine(typeof(BugFixPlayTests.<Throws>d__19))]
	private IEnumerator Throws()
	{
		System_Collections_IEnumerator_o *__this_00;
		MethodInfo *extraout_x1;

		__this_00 =  func_0x02600c80(Wardraft_Dev_BugFixPlayTests_<Throws>d__19_TypeInfo,method);
		System_Object.ctor(__this_00);
		*(undefined4 *)&__this_00.field_0x10 = 0;
		__this_00[1].monitor = this;
		func_0x026009b8(&__this_00[1].monitor,this);
		return __this_00;
	}

	private static byte[] GlassMsg(GlassBreakRecord r)
	{
		System_Byte_array *dst;
		Wardraft_Network_Items_NetWriter_o *this;
		MethodInfo *extraout_x1;

		this =  func_0x02600c80(Wardraft_Network_Items_NetWriter_TypeInfo,method);
		Wardraft_Network_Items_NetWriter.ctor(this);
		if (this != null) {
			Wardraft_Network_Items_NetWriter.Byte(this,1);
			Wardraft_Network_Items_NetWriter.UShort(this,(short)r.id);
			Wardraft_Network_Items_NetWriter.Byte(this,r.cause);
			Wardraft_Network_Items_NetWriter.Float(this,(r.impact).x);
			Wardraft_Network_Items_NetWriter.Float(this,(r.impact).y);
			Wardraft_Network_Items_NetWriter.Vector3(this,r.vec);
			Wardraft_Network_Items_NetWriter.UShort(this,(short)r.seed);
			Wardraft_Network_Items_NetWriter.Int(this,r.timeMs);
			dst = func_0x02600adc(byte___TypeInfo,this._Length_k__BackingField);
			System_Buffer.BlockCopy(this.buffer,0,dst,0, this._Length_k__BackingField);
			return dst;
		}
		ThrowNullReferenceException();
	}

	[IteratorStateMachine(typeof(BugFixPlayTests.<Breaks>d__22))]
	private IEnumerator Breaks()
	{
		System_Collections_IEnumerator_o *__this_00;
		MethodInfo *extraout_x1;

		__this_00 =  func_0x02600c80(Wardraft_Dev_BugFixPlayTests_<Breaks>d__22_TypeInfo,method);
		System_Object.ctor(__this_00);
		*(undefined4 *)&__this_00.field_0x10 = 0;
		__this_00[1].monitor = this;
		func_0x026009b8(&__this_00[1].monitor,this);
		return __this_00;
	}

	[IteratorStateMachine(typeof(BugFixPlayTests.<Wounds>d__23))]
	private IEnumerator Wounds()
	{
		System_Collections_IEnumerator_o *__this_00;
		MethodInfo *extraout_x1;

		__this_00 =  func_0x02600c80(Wardraft_Dev_BugFixPlayTests_<Wounds>d__23_TypeInfo,method);
		System_Object.ctor(__this_00);
		*(undefined4 *)&__this_00.field_0x10 = 0;
		*(Wardraft_Dev_BugFixPlayTests_o **)&__this_00[1].field_0x10 = this;
		func_0x026009b8(&__this_00[1].field_0x10,this);
		return __this_00;
	}

	private static float SurfaceDistOn(SkinnedMeshRenderer r, Vector3 p)
	{
		int iVar1;
		uint uVar2;
		uint uVar3;
		UnityEngine_Vector3_o c;
		UnityEngine_Vector3_o a;
		UnityEngine_Object_o *obj;
		UnityEngine_Vector3_array *pUVar4;
		System_Int32_array *pSVar5;
		UnityEngine_Transform_o *this;
		Wardraft_Dev_BugFixPlayTests_c *method_00;
		MethodInfo *extraout_x1;
		float fVar6;
		uint uVar7;
		float fVar8;
		float fVar9;
		float fVar10;
		UnityEngine_Vector3_o p_00;
		UnityEngine_Vector3_o UVar11;

		obj = func_0x02600c80(UnityEngine_Mesh_TypeInfo,method);
		UnityEngine_Mesh.ctor(obj);
		if ((r != null) && (UnityEngine_SkinnedMeshRenderer.BakeMesh(r,obj,true), obj != null)) {
			pUVar4 = UnityEngine_Mesh.get_vertices(obj);
			pSVar5 = UnityEngine_Mesh.get_triangles(obj);
			this = UnityEngine_Component.get_transform(r);
			if (this != null) {
				p_00 = UnityEngine_Transform.InverseTransformPoint(this,p);
				if (pSVar5 != null) {
					uVar2 = (uint)pSVar5.Length;
					if ((int)uVar2 < 1) {
						fVar6 = 3.4028235e+38;
					}
					else {
						uVar7 = 2;
						fVar6 = 3.4028235e+38;
						do {
							if (uVar2 <= uVar7 - 2) {
		LAB_028ed488:
								ThrowIndexOutOfRangeException();
							}
							if (pUVar4 == null) goto LAB_028ed48c;
							uVar3 = (uint)pUVar4.Length;
							if ((((uVar3 <= (uint)pSVar5[(int)(uVar7 - 2)]) || (uVar2 <= uVar7 - 1)) || (uVar3 <= (uint)pSVar5[(int)(uVar7 - 1)])) || ((uVar2 <= uVar7 || (uVar3 <= (uint)pSVar5[(int)uVar7])))) goto LAB_028ed488;
							a = pUVar4[pSVar5[(int)(uVar7 - 2)]];
							UVar11 = pUVar4[pSVar5[(int)(uVar7 - 1)]];
							c = pUVar4[pSVar5[(int)uVar7]];
							method_00 = Wardraft_Dev_BugFixPlayTests_TypeInfo;
							if ((Wardraft_Dev_BugFixPlayTests_TypeInfo._2).cctor_finished == 0) {
								method_00 = func_0x02600b6c();
							}
							UVar11 = Wardraft_Dev_BugFixPlayTests.ClosestOnTri(p_00,a,UVar11,c,method_00);
							fVar8 = UVar11.x - p_00.x;
							fVar9 = UVar11.y - p_00.y;
							fVar10 = UVar11.z - p_00.z;
							uVar2 = (uint)pSVar5.Length;
							fVar8 = fVar10 * fVar10 + fVar8 * fVar8 + fVar9 * fVar9;
							iVar1 = uVar7 + 1;
							if (fVar8 <= fVar6) {
								fVar6 = fVar8;
							}
							uVar7 = uVar7 + 3;
						} while (iVar1 < (int)uVar2);
					}
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					UnityEngine_Object.Destroy(obj);
					return SQRT(fVar6);
				}
			}
		}
		LAB_028ed48c:
		ThrowNullReferenceException();
	}

	private static Vector3 ClosestOnTri(Vector3 p, Vector3 a, Vector3 b, Vector3 c)
	{
		undefined8 uVar1;
		float fVar2;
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
		float fVar14;
		float fVar15;
		float fVar16;
		float fVar17;
		float fVar18;
		float fVar19;
		float fVar20;
		UnityEngine_Vector3_o UVar21;

		fVar9 = a.z;
		fVar7 = a.y;
		fVar6 = a.x;
		fVar4 = p.z;
		fVar2 = p.y;
		fVar10 = p.x;
		fVar12 = b.x - fVar6;
		fVar13 = b.y - fVar7;
		fVar11 = b.z - fVar9;
		fVar14 = c.x - fVar6;
		fVar15 = c.y - fVar7;
		fVar8 = c.z - fVar9;
		fVar18 = (fVar4 - fVar9) * fVar11 + (fVar10 - fVar6) * fVar12 + (fVar2 - fVar7) * fVar13;
		fVar16 = (fVar4 - fVar9) * fVar8 + (fVar10 - fVar6) * fVar14 + (fVar2 - fVar7) * fVar15;
		if ((0.0 < fVar18) || (0.0 < fVar16)) {
			fVar19 = fVar11 * (fVar4 - b.z) + fVar12 * (fVar10 - b.x) + fVar13 * (fVar2 - b.y);
			fVar20 = (fVar4 - b.z) * fVar8 + (fVar10 - b.x) * fVar14 + (fVar2 - b.y) * fVar15;
			if ((fVar19 < 0.0) || (uVar1 = b._0_8_, fVar5 = b.z, fVar19 < fVar20)) {
				fVar17 = fVar18 * fVar20 - fVar19 * fVar16;
				if ((0.0 < fVar19) || ((fVar18 < 0.0 || (0.0 < fVar17)))) {
					fVar3 = fVar8 * (fVar4 - c.z) + fVar14 * (fVar10 - c.x) + fVar15 * (fVar2 - c.y);
					fVar10 = fVar11 * (fVar4 - c.z) + fVar12 * (fVar10 - c.x) + fVar13 * (fVar2 - c.y);
					if ((0.0 <= fVar3) && (uVar1 = c._0_8_, fVar5 = c.z, fVar10 <= fVar3)) goto LAB_028ed62c;
					fVar18 = fVar10 * fVar16 - fVar18 * fVar3;
					if (((0.0 < fVar3) || (fVar16 < 0.0)) || (0.0 < fVar18)) {
						fVar16 = fVar19 * fVar3 - fVar10 * fVar20;
						if (((0.0 < fVar16) || (fVar20 = fVar20 - fVar19, fVar20 < 0.0)) || (fVar10 - fVar3 < 0.0)) {
							fVar10 = 1.0 / (fVar17 + fVar16 + fVar18);
							fVar18 = fVar18 * fVar10;
							fVar17 = fVar17 * fVar10;
							fVar5 = fVar8 * fVar17 + fVar9 + fVar11 * fVar18;
							uVar1 = CONCAT44(fVar15 * fVar17 + fVar7 + fVar13 * fVar18, fVar14 * fVar17 + fVar6 + fVar12 * fVar18);
						}
						else {
							fVar20 = fVar20 / (fVar20 + (fVar10 - fVar3));
							fVar5 = b.z + (c.z - b.z) * fVar20;
							uVar1 = CONCAT44(b.y + (c.y - b.y) * fVar20,b.x + (c.x - b.x) * fVar20);
						}
						goto LAB_028ed62c;
					}
					fVar16 = fVar16 / (fVar16 - fVar3);
					fVar12 = fVar14 * fVar16;
					fVar13 = fVar15 * fVar16;
					fVar11 = fVar8 * fVar16;
				}
				else {
					fVar18 = fVar18 / (fVar18 - fVar19);
					fVar12 = fVar12 * fVar18;
					fVar13 = fVar13 * fVar18;
					fVar11 = fVar11 * fVar18;
				}
				fVar5 = fVar9 + fVar11;
				uVar1 = CONCAT44(fVar7 + fVar13,fVar6 + fVar12);
			}
		}
		else {
			uVar1 = a._0_8_;
			fVar5 = fVar9;
		}
		LAB_028ed62c:
		UVar21.z = fVar5;
		UVar21.x = (float)(int)uVar1;
		UVar21.y = (float)(int)((ulong)uVar1 >> 0x20);
		return UVar21;
	}

	[IteratorStateMachine(typeof(BugFixPlayTests.<Reconnect>d__26))]
	private IEnumerator Reconnect()
	{
		System_Collections_IEnumerator_o *__this_00;
		MethodInfo *extraout_x1;

		__this_00 =  func_0x02600c80(Wardraft_Dev_BugFixPlayTests_<Reconnect>d__26_TypeInfo,method);
		System_Object.ctor(__this_00);
		*(undefined4 *)&__this_00.field_0x10 = 0;
		__this_00[1].monitor = this;
		func_0x026009b8(&__this_00[1].monitor,this);
		return __this_00;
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
		Wardraft_Dev_BugFixPlayTests_StaticFields *pWVar4;

		Wardraft_Dev_BugFixPlayTests._LastReport_k__BackingField = "";
		pWVar4 = Wardraft_Dev_BugFixPlayTests_TypeInfo.static_fields;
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

