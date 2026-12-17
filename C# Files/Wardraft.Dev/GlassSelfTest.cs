// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
private sealed class GlassSelfTest.FakeNet : IMapEventTransport // TypeDefIndex: 958
{
	// Fields
	public int actor; // 0x10
	public int master; // 0x14
	[TupleElementNames(new[] { "code", "payload", "target" })]
	public readonly List<ValueTuple<MapEventCode, byte[], int>> sent; // 0x18

	// Properties
	public bool Online { get; }
	public int LocalActor { get; }
	public int MasterActor { get; }
	public int ServerTimeMs { get; }

	// Methods

	public bool get_Online()
	{
		return true;
	}

	public int get_LocalActor()
	{
		return this.actor;
	}

	public int get_MasterActor()
	{
		return this.master;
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
				goto LAB_0294a0f8;
			}
			dVar3 = 1.0;
		}
		else {
			if (dVar3 != -0.5) {
				dStack_28 = (double)(long)(dVar4 + -0.5);
				goto LAB_0294a0f8;
			}
			dVar3 = -1.0;
		}
		if (((long)dStack_28 & 1U) != 0) {
			dStack_28 = dStack_28 + dVar3;
		}
		LAB_0294a0f8:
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

		this.actor = 1;
		this.master = 1;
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
private sealed class GlassSelfTest.<>c // TypeDefIndex: 959
{
	// Fields
	public static readonly GlassSelfTest.<>c <>9; // 0x0
	public static Func<BreakableGlass, bool> <>9__27_0; // 0x8
	public static Func<MapOpening, bool> <>9__27_1; // 0x10
	public static Func<BreakableGlass, bool> <>9__27_4; // 0x18
	public static Func<BreakableGlass, int> <>9__27_5; // 0x20
	public static Func<int, bool> <>9__27_6; // 0x28
	public static Func<BreakableGlass, int> <>9__27_7; // 0x30
	public static Func<BreakableGlass, int> <>9__27_8; // 0x38
	public static Func<BreakableGlass, bool> <>9__27_9; // 0x40
	public static Func<BreakableGlass, bool> <>9__27_10; // 0x48
	public static Func<ShardDef, string> <>9__27_13; // 0x50
	public static Func<BreakableGlass, bool> <>9__27_15; // 0x58
	public static Func<BreakableGlass, bool> <>9__27_16; // 0x60
	public static Func<BreakableGlass, bool> <>9__27_18; // 0x68
	public static Func<BreakableGlass, bool> <>9__27_19; // 0x70
	[TupleElementNames(new[] { "code", "payload", "target" })]
	public static Func<ValueTuple<MapEventCode, byte[], int>, bool> <>9__27_20; // 0x78
	public static Func<BreakableGlass, bool> <>9__27_21; // 0x80
	public static Func<BreakableGlass, bool> <>9__27_22; // 0x88
	[TupleElementNames(new[] { "code", "payload", "target" })]
	public static Func<ValueTuple<MapEventCode, byte[], int>, bool> <>9__27_24; // 0x90

	// Methods

	private static void .cctor()
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_Dev_GlassSelfTest___c_o *this;
		Wardraft_Dev_GlassSelfTest___c_StaticFields *pWVar4;

		this =  func_0x02600c80(Wardraft_Dev_GlassSelfTest_<>c_TypeInfo);
		System_Object.ctor(this);
		Wardraft_Dev_GlassSelfTest_<>c.__9 = this;
		pWVar4 = Wardraft_Dev_GlassSelfTest_<>c_TypeInfo.static_fields;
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

	internal bool <RunAll>b__27_0(BreakableGlass g)
	{
		bool bVar1;
		int iVar2;
		UnityEngine_GameObject_o *__this_00;
		Wardraft_Maps_MapOpening_o *x;

		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(g,null);
		if (bVar1) {
			if (g == null) {
		LAB_0294a468:
				ThrowNullReferenceException();
			}
			if (g._Broken_k__BackingField == false) {
				if (g._Collider_k__BackingField == null) goto LAB_0294a468;
				bVar1 = UnityEngine_Collider.get_enabled(g._Collider_k__BackingField);
				if (bVar1) {
					if ((g._Collider_k__BackingField == null) || (__this_00 = UnityEngine_Component.get_gameObject(g._Collider_k__BackingField), __this_00 == null)) goto LAB_0294a468;
					iVar2 = UnityEngine_GameObject.get_layer(__this_00);
					if (iVar2 == 0) {
						if (g._Collider_k__BackingField == null) goto LAB_0294a468;
						bVar1 = UnityEngine_Collider.get_isTrigger(g._Collider_k__BackingField);
						if ((!bVar1) && (iVar2 = Wardraft_Effects_ImpactSurface.Of(g._Collider_k__BackingField,4), iVar2 == 8)) {
							x = g.opening;
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							bVar1 = UnityEngine_Object.op_Inequality(x,null);
							if (bVar1) {
								if (g.opening != null) {
									return g.opening.isOpen == false;
								}
								goto LAB_0294a468;
							}
						}
					}
				}
			}
		}
		return false;
	}

	internal bool <RunAll>b__27_1(MapOpening o)
	{
		if (o != null) {
			return o.kind == 1;
		}
		ThrowNullReferenceException();
	}

	internal bool <RunAll>b__27_4(BreakableGlass p)
	{
		bool bVar1;

		if (p != null) {
			if (p._Broken_k__BackingField == false) {
				bVar1 = false;
			}
			else {
				bVar1 = p.shards != 0x0;
			}
			return bVar1;
		}
		ThrowNullReferenceException();
	}

	internal int <RunAll>b__27_5(BreakableGlass p)
	{
		Wardraft_Maps_GlassShards_o *pWVar1;

		if ((p != null) && (pWVar1 = p.shards, this = 0x0, pWVar1 != null)) {
			if (pWVar1.pieces != null) {
				return (int)pWVar1.pieces.Length;
			}
			ThrowNullReferenceException(pWVar1,0);
		}
		ThrowNullReferenceException(this);
	}

	internal bool <RunAll>b__27_6(int c)
	{
		return c - 0xeU < 0x13;
	}

	internal int <RunAll>b__27_7(BreakableGlass p)
	{
		if ((p != null) && (p.shards != null)) {
			return p.shards._StepsRun_k__BackingField;
		}
		ThrowNullReferenceException();
	}

	internal int <RunAll>b__27_8(BreakableGlass p)
	{
		if ((p != null) && (p.shards != null)) {
			return p.shards._StepsRun_k__BackingField;
		}
		ThrowNullReferenceException();
	}

	internal bool <RunAll>b__27_9(BreakableGlass p)
	{
		bool bVar1;
		byte bVar2;
		UnityEngine_GameObject_o *pUVar3;
		UnityEngine_Object_o *x;
		Il2CppObject *pIVar4;

		if (((p != null) && (p.shards != null)) && (pUVar3 = p.shards.go, this = 0x0, pUVar3 != null)) {
			x =  UnityEngine_GameObject.GetComponentInChildren<object>(pUVar3, Method_UnityEngine_GameObject_GetComponentInChildren<Collider>__);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar1 = UnityEngine_Object.op_Equality(x,null);
			this = (ulong)bVar1;
			if (!bVar1) {
				return false;
			}
			if ((p.shards != null) && (pUVar3 = p.shards.go, this = 0x0, pUVar3 != null)) {
				pIVar4 = UnityEngine_GameObject.GetComponentInChildren<object>(pUVar3, Method_UnityEngine_GameObject_GetComponentInChildren<Rigidbody>__);
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Object_TypeInfo);
				}
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if (pIVar4 == null) {
					bVar2 = 1;
				}
				else {
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar2 = FUN_05467298(pIVar4);
					bVar2 = bVar2 ^ 1;
				}
				return (bool)(bVar2 & 1);
			}
		}
		ThrowNullReferenceException(this);
	}

	internal bool <RunAll>b__27_10(BreakableGlass p)
	{
		Wardraft_Maps_GlassShards_o *pWVar1;

		if ((p != null) && (pWVar1 = p.shards, this = 0x0, pWVar1 != null)) {
			if (pWVar1._Falling_k__BackingField != 0) {
				return false;
			}
			return pWVar1.waiting == 0;
		}
		ThrowNullReferenceException(this);
	}

	internal string <RunAll>b__27_13(ShardDef d)
	{
		long lVar1;
		undefined8 uVar2;
		System_String_o *pSVar3;
		undefined8 uVar4;
		int iVar5;
		float fVar6;
		undefined8 uStack_b0;
		undefined8 uStack_a8;
		undefined8 uStack_a0;
		undefined8 uStack_98;
		undefined8 uStack_90;
		undefined8 uStack_88;
		undefined8 uStack_80;
		undefined8 uStack_78;
		undefined8 uStack_70;
		undefined8 uStack_68;
		undefined8 uStack_60;
		undefined8 uStack_58;
		long lStack_48;

		pSVar3 = "F2";
		if (d == null) {
			ThrowNullReferenceException(this);
		}
		fVar6 = (d.centroid).x;
		uVar4 = FUN_04af30ac(0);
		if ((System_Number_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(System_Number_TypeInfo);
		}
		lVar1 = tpidr_el0;
		lStack_48 = *(long *)(lVar1 + 0x28);
		uStack_58 = 0;
		uStack_60 = 0;
		uStack_68 = 0;
		uStack_70 = 0;
		uStack_88 = 0;
		uStack_90 = 0;
		uStack_78 = 0;
		uStack_80 = 0;
		uStack_a8 = 0;
		uStack_b0 = 0;
		uStack_98 = 0;
		uStack_a0 = 0;
		FUN_049cd154(&uStack_70,&uStack_b0,0x20,0);
		if (pSVar3 == null) {
			uVar2 = 0;
			iVar5 = 0;
		}
		else {
			uVar2 = FUN_049af0d0(pSVar3,0);
			iVar5 = pSVar3._stringLength;
		}
		if ((System_Number_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pSVar3 = FUN_04b556b0(fVar6,&uStack_70,uVar2,iVar5,uVar4);
		if (pSVar3 == null) {
			pSVar3 = FUN_049cd190(&uStack_70,0);
		}
		if (*(long *)(lVar1 + 0x28) == lStack_48) {
			return pSVar3;
		}
		FUN_05699c00();
	}

	internal bool <RunAll>b__27_15(BreakableGlass p)
	{
		if (p != null) {
			return p._Broken_k__BackingField;
		}
		ThrowNullReferenceException();
	}

	internal bool <RunAll>b__27_16(BreakableGlass p)
	{
		if (p != null) {
			return p._Broken_k__BackingField;
		}
		ThrowNullReferenceException();
	}

	internal bool <RunAll>b__27_18(BreakableGlass p)
	{
		if (p != null) {
			return (p.record).cause == 3;
		}
		ThrowNullReferenceException();
	}

	internal bool <RunAll>b__27_19(BreakableGlass p)
	{
		if (p != null) {
			return p._Broken_k__BackingField == false;
		}
		ThrowNullReferenceException();
	}

	internal bool <RunAll>b__27_20(ValueTuple<MapEventCode, byte[], int> m)
	{
		return m.Item1 == 0xab;
	}

	internal bool <RunAll>b__27_21(BreakableGlass p)
	{
		if (p != null) {
			return p._Broken_k__BackingField;
		}
		ThrowNullReferenceException();
	}

	internal bool <RunAll>b__27_22(BreakableGlass p)
	{
		if (p != null) {
			return p._Broken_k__BackingField == false;
		}
		ThrowNullReferenceException();
	}

	internal bool <RunAll>b__27_24(ValueTuple<MapEventCode, byte[], int> m)
	{
		if (m.Item1 == 0xae) {
			return m.Item3 == 3;
		}
		return false;
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class GlassSelfTest.<>c__DisplayClass27_0 // TypeDefIndex: 960
{
	// Fields
	public GlassSelfTest <>4__this; // 0x10
	public List<BreakableGlass> ground; // 0x18
	public int next; // 0x20

	// Methods

	public void .ctor()
	{
		return;
	}

	internal bool <RunAll>b__2(BreakableGlass g)
	{
		bool bVar1;
		UnityEngine_Transform_o *__this_00;
		Wardraft_Maps_MapDefinition_o *pWVar2;
		UnityEngine_Vector3_o UVar3;

		if ((g != null) && (__this_00 = UnityEngine_Component.get_transform(g), __this_00 != null)) {
			UVar3 = UnityEngine_Transform.get_position(__this_00);
			if ((this.__4__this != null) && (pWVar2 = this.__4__this.map, pWVar2 != null)) {
				if (2.5 <= UVar3.y - (pWVar2.area).groundY) {
					bVar1 = false;
				}
				else {
					if (g.opening == null) goto LAB_0294a7f8;
					bVar1 = g.opening.wallThickness < 0.5;
				}
				return bVar1;
			}
		}
		LAB_0294a7f8:
		ThrowNullReferenceException();
	}

	internal BreakableGlass <RunAll>g__Take|3()
	{
		int iVar1;
		int iVar2;
		uint uVar3;
		int iVar4;
		System_Collections_Generic_List_BreakableGlass__o *pSVar5;
		MethodInfo *extraout_x1;
		Wardraft_Maps_BreakableGlass_array *pWVar6;

		iVar1 = this.next;
		pSVar5 = this.ground;
		this.next = iVar1 + 1;
		if (pSVar5 == null) {
			ThrowNullReferenceException(0,method);
		}
		iVar2 = pSVar5._size;
		iVar4 = 0;
		if (iVar2 != 0) {
			iVar4 = iVar1 / iVar2;
		}
		uVar3 = iVar1 - iVar4 * iVar2;
		if ((uint)pSVar5._size <= uVar3) {
			FUN_04b71db8(0,uVar3,Method_System_Collections_Generic_List<BreakableGlass>_get_Item__);
		}
		pWVar6 = pSVar5._items;
		if (pWVar6 != null) {
			if (uVar3 < (uint)pWVar6.Length) {
				return pWVar6[(int)uVar3];
			}
			ThrowIndexOutOfRangeException();
		}
		ThrowNullReferenceException();
	}

	internal bool <RunAll>b__17(BreakableGlass p)
	{
		bool bVar1;
		Wardraft_Maps_MapBreakables_o *__this_00;
		Wardraft_Maps_GlassBreakRecord_o WStack_40;

		WStack_40.timeMs = 0;
		WStack_40.actor = 0;
		WStack_40.impact.x = 0.0;
		WStack_40.impact.y = 0.0;
		WStack_40.id = 0;
		WStack_40.cause = 0;
		WStack_40._5_3_ = 0;
		WStack_40.vec.z = 0.0;
		WStack_40.seed = 0;
		WStack_40.vec.x = 0.0;
		WStack_40.vec.y = 0.0;
		if (p != null) {
			if (p._Broken_k__BackingField != false) {
				if ((this.__4__this == null) || (__this_00 = this.__4__this.mb, __this_00 == null)) goto LAB_0294a8d4;
				bVar1 = Wardraft_Maps_MapBreakables.TryGetRecord(__this_00,p.id,&WStack_40);
				if (bVar1) {
					return WStack_40.cause == 3;
				}
			}
			return false;
		}
		LAB_0294a8d4:
		ThrowNullReferenceException();
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class GlassSelfTest.<>c__DisplayClass27_1 // TypeDefIndex: 961
{
	// Fields
	public Bullet mine; // 0x10
	public Vector3 hitAt; // 0x18
	public bool hitSomething; // 0x24
	public Bullet copy; // 0x28
	public bool hit2; // 0x30
	public Vector3 at2; // 0x34

	// Methods

	public void .ctor()
	{
		return;
	}

	internal void <RunAll>b__11(Bullet b, Vector3 p)
	{
		bool bVar1;
		Wardraft_Weapons_Bullet_o *y;

		y = this.mine;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Equality(b,y);
		if (bVar1) {
			(this.hitAt).x = p.x;
			(this.hitAt).y = p.y;
			(this.hitAt).z = p.z;
			this.hitSomething = true;
		}
		return;
	}

	internal void <RunAll>b__12(Bullet b, Vector3 p)
	{
		bool bVar1;
		Wardraft_Weapons_Bullet_o *y;

		y = this.copy;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Equality(b,y);
		if (bVar1) {
			(this.at2).x = p.x;
			(this.at2).y = p.y;
			this.hit2 = true;
			(this.at2).z = p.z;
		}
		return;
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class GlassSelfTest.<>c__DisplayClass27_2 // TypeDefIndex: 962
{
	// Fields
	public Vector3 blast; // 0x10

	// Methods

	public void .ctor()
	{
		return;
	}

	internal float <RunAll>b__14(SpawnPoint p)
	{
		UnityEngine_Transform_o *__this_00;
		float fVar1;
		float fVar2;
		float fVar3;
		UnityEngine_Vector3_o UVar4;

		if ((p != null) && (__this_00 = UnityEngine_Component.get_transform(p), __this_00 != null)) {
			UVar4 = UnityEngine_Transform.get_position(__this_00);
			fVar1 = UVar4.x - (this.blast).x;
			fVar2 = UVar4.y - (this.blast).y;
			fVar3 = UVar4.z - (this.blast).z;
			return fVar1 * fVar1 + fVar2 * fVar2 + fVar3 * fVar3;
		}
		ThrowNullReferenceException();
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class GlassSelfTest.<>c__DisplayClass27_3 // TypeDefIndex: 963
{
	// Fields
	public BreakableGlass h; // 0x10

	// Methods

	public void .ctor()
	{
		return;
	}

	internal bool <RunAll>b__23(BreakableGlass p)
	{
		byte bVar1;
		Wardraft_Maps_BreakableGlass_o *pWVar2;

		if (p != null) {
			if (p._Broken_k__BackingField != false) {
				return false;
			}
			pWVar2 = this.h;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = FUN_0546718c(p,pWVar2);
			return (bool)(~bVar1 & 1);
		}
		ThrowNullReferenceException();
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class GlassSelfTest.<RunAll>d__27 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 964
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public GlassSelfTest <>4__this; // 0x20
	private GlassSelfTest.<>c__DisplayClass27_0 <>8__1; // 0x28
	private GlassSelfTest.<>c__DisplayClass27_1 <>8__2; // 0x30
	private GlassSelfTest.<>c__DisplayClass27_2 <>8__3; // 0x38
	private GlassSelfTest.<>c__DisplayClass27_3 <>8__4; // 0x40
	private MapBoundsGuard <guard>5__2; // 0x48
	private Player <loco>5__3; // 0x50
	private BreakableGlass[] <panes>5__4; // 0x58
	private Knife <knife>5__5; // 0x60
	private List<BreakableGlass> <made>5__6; // 0x68
	private int <steps0>5__7; // 0x70
	private IMapEventTransport <keep>5__8; // 0x78
	private GlassSelfTest.FakeNet <fake>5__9; // 0x80
	private BreakableGlass <g>5__10; // 0x88
	private Vector3 <n>5__11; // 0x90
	private Action<Bullet, Vector3> <dev>5__12; // 0xA0
	private BreakableGlass <g2>5__13; // 0xA8
	private Vector3 <n2>5__14; // 0xB0
	private Action<Bullet, Vector3> <dev2>5__15; // 0xC0
	private int <i>5__16; // 0xC8
	private ItemNetwork <net>5__17; // 0xD0
	private NetworkedGrabbable <k>5__18; // 0xD8
	private Knife <kn>5__19; // 0xE0
	private float <t0>5__20; // 0xE8
	private Transform <right>5__21; // 0xF0
	private Behaviour[] <tracking>5__22; // 0xF8
	private Quaternion <keepRot>5__23; // 0x100
	private bool <touched>5__24; // 0x110
	private Rigidbody <rb>5__25; // 0x118
	private int <brokeNow>5__26; // 0x120
	private int <i>5__27; // 0x124
	[TupleElementNames(new[] { "code", "payload", "target" })]
	private ValueTuple<MapEventCode, byte[], int> <msg>5__28; // 0x128
	private List<Vector3> <a>5__29; // 0x140
	private byte[] <snap>5__30; // 0x148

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
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_Maps_MapEvents_StaticFields *pWVar4;
		MethodInfo *extraout_x1;
		Wardraft_Maps_IMapEventTransport_o *pWVar5;

		if ((4 < this.__1__state - 0x15U) && (this.__1__state != -3)) {
			return;
		}
		this.__1__state = -1;
		pWVar5 = this._keep_5__8;
		if ((Wardraft_Maps_MapEvents_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Maps_MapEvents_TypeInfo,method);
		}
		Wardraft_Maps_MapEvents.Transport = pWVar5;
		pWVar4 = Wardraft_Maps_MapEvents_TypeInfo.static_fields;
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

	private bool MoveNext()
	{
		Wardraft_Dev_GlassSelfTest_o *pWVar1;
		float *pfVar2;
		long lVar3;
		Il2CppType *pIVar4;
		System_Action_Bullet__Vector3__c *pSVar5;
		System_String_o *str1;
		float fVar6;
		float fVar7;
		float fVar8;
		Wardraft_Dev_GlassSelfTest__RunAll_d__27_o *pWVar9;
		bool bVar10;
		bool bVar11;
		byte bVar12;
		int iVar13;
		int iVar14;
		uint uVar15;
		UnityEngine_LayerMask_o UVar16;
		undefined8 uVar17;
		Wardraft_Dev_GlassSelfTest_c *pWVar18;
		System_Collections_IEnumerator_o *pSVar19;
		Wardraft_Maps_GlassShards_o *pWVar20;
		System_Collections_Generic_IEnumerable_Vector3__o *pSVar21;
		System_Collections_Generic_List_Vector3__o *pSVar22;
		UnityEngine_Rigidbody_o *pUVar23;
		System_Func_BreakableGlass__bool__o **ppSVar24;
		System_Func_BreakableGlass__int__o **ppSVar25;
		System_Collections_Generic_IEnumerable_T__o *values;
		UnityEngine_WaitForFixedUpdate_o *pUVar26;
		Wardraft_Weapons_Knife_o *pWVar27;
		System_Diagnostics_Stopwatch_o *__this_00;
		Wardraft_Combat_CombatNetwork_o *__this_01;
		Wardraft_Combat_SpawnPoint_o *x;
		System_Type_o *pSVar28;
		System_Reflection_FieldInfo_o *pSVar29;
		System_Func_int__bool__o **ppSVar30;
		Wardraft_Maps_MapBoundsGuard_o *pWVar31;
		UnityEngine_Behaviour_o *pUVar32;
		UnityEngine_SphereCollider_o *pUVar33;
		System_Collections_Generic_IEnumerable_ValueTuple_Vector3__Vector3__Vector3__bool___o *pSVar34;
		UnityEngine_AudioClip_o *pUVar35;
		UnityEngine_GameObject_o *__this_02;
		System_Func_MapOpening__bool__o **ppSVar36;
		System_Object_array *pSVar37;
		Il2CppObject *pIVar38;
		long lVar39;
		System_String_o *pSVar40;
		UnityEngine_Transform_o *pUVar41;
		System_Func_object__bool__o *pSVar42;
		System_Collections_Generic_IEnumerable_TSource__o *pSVar43;
		Il2CppObject *pIVar44;
		Il2CppObject *pIVar45;
		System_Byte_array *pSVar46;
		System_Func_ValueTuple_MapEventCode__byte____int___bool__o **ppSVar47;
		UnityEngine_Object_o *pUVar48;
		Wardraft_Maps_GlassSettings_o *pWVar49;
		System_Collections_Generic_HashSet_object__o *__this_03;
		System_Collections_Generic_List_ShardDef__o *source;
		System_Func_ShardDef__string__o **ppSVar50;
		System_Collections_Generic_IEnumerable_string__o *values_00;
		System_String_o *pSVar51;
		Wardraft_Dev_GlassSelfTest___c__DisplayClass27_2_o *pWVar52;
		UnityEngine_Component_o *pUVar53;
		System_Func_T__TResult__o *__this_04;
		System_Linq_IOrderedEnumerable_TSource__o *source_00;
		System_Action_T1__T2__o *pSVar54;
		System_Delegate_o *pSVar55;
		System_Action_Bullet__Vector3__o *pSVar56;
		System_Reflection_MethodInfo_o *left;
		System_Single_array *data;
		Wardraft_Dev_GlassSelfTest_FakeNet_o *__this_05;
		undefined8 uVar57;
		undefined8 extraout_x1;
		MethodInfo *method_00;
		MethodInfo *extraout_x1_00;
		MethodInfo *method_01;
		MethodInfo *method_02;
		MethodInfo *method_03;
		MethodInfo *method_04;
		MethodInfo *method_05;
		MethodInfo *method_06;
		MethodInfo *extraout_x1_01;
		MethodInfo *in_x2;
		MethodInfo *in_x3;
		MethodInfo *pMVar58;
		Wardraft_Interaction_Grabbable_o *pWVar59;
		Wardraft_Maps_BreakableGlass_o *pWVar60;
		UnityEngine_Vector3_StaticFields *pUVar61;
		Wardraft_Maps_MapOpening_o *pWVar62;
		ulonglong uVar63;
		System_Collections_Generic_List_ValueTuple_MapEventCode__byte____int___o *pSVar64;
		Wardraft_Weapons_Bullet_o *pWVar65;
		ulong uVar66;
		Wardraft_Dev_GlassSelfTest___c__DisplayClass27_1_o *pWVar67;
		ulong uVar68;
		UnityEngine_Transform_o *__this_06;
		Wardraft_Network_Items_ItemNetwork_o *pWVar69;
		System_Collections_Generic_List_SpawnPoint__o *source_01;
		GorillaLocomotion_Player_o *pGVar70;
		Wardraft_Network_Items_NetworkedGrabbable_o *pWVar71;
		Wardraft_Maps_MapDefinition_o *x_00;
		System_Collections_Generic_List_BreakableGlass__o **ppSVar72;
		UnityEngine_Behaviour_array *pUVar73;
		System_Text_StringBuilder_o *pSVar74;
		Wardraft_Weapons_Bullet_o **ppWVar75;
		Wardraft_Dev_GlassSelfTest___c__DisplayClass27_3_o *pWVar76;
		Wardraft_Maps_BreakableGlass_o **ppWVar77;
		Wardraft_Maps_MapBreakables_o *pWVar78;
		Wardraft_Maps_MapDefinition_o **ppWVar79;
		System_Func_BreakableGlass__int__o *pSVar80;
		Wardraft_Combat_CombatNetwork_o *pWVar81;
		System_Func_int__bool__o *__this_07;
		System_Collections_Generic_List_Vector3__o *pSVar82;
		Wardraft_Maps_BreakableGlass_array *pWVar83;
		System_Collections_Generic_List_BreakableGlass__o *pSVar84;
		System_Func_ValueTuple_MapEventCode__byte____int___bool__o *pSVar85;
		Wardraft_Dev_GlassSelfTest_o *pWVar86;
		System_Action_Bullet__Vector3__o **ppSVar87;
		Wardraft_Maps_MapBreakables_o **ppWVar88;
		System_Func_BreakableGlass__bool__o *pSVar89;
		Wardraft_Dev_GlassSelfTest___c__DisplayClass27_0_o *pWVar90;
		Wardraft_Dev_GlassSelfTest___c_o *pWVar91;
		System_Func_MapOpening__bool__o *__this_08;
		int iVar92;
		void **ppvVar93;
		int iVar94;
		UnityEngine_Component_c *x_01;
		void **ppvVar95;
		Wardraft_Audio_SoundSet_o *pWVar96;
		System_Func_ShardDef__string__o *__this_09;
		Wardraft_Dev_GlassSelfTest_o *__this_10;
		System_Text_StringBuilder_o **ppSVar97;
		float fVar98;
		float fVar99;
		float fVar100;
		double dVar101;
		undefined1 auVar102 [8];
		float fVar103;
		undefined4 uVar104;
		undefined4 uVar105;
		undefined4 uVar106;
		undefined4 uVar107;
		undefined4 uVar108;
		undefined4 uVar109;
		double dVar110;
		undefined4 uVar111;
		float fVar112;
		float fVar113;
		undefined4 uVar114;
		undefined4 uVar115;
		float fVar116;
		undefined4 uVar117;
		float fVar118;
		float fVar119;
		undefined4 uVar120;
		undefined4 uVar121;
		float fVar122;
		undefined1 auVar123 [16];
		UnityEngine_Vector3_o euler;
		UnityEngine_Vector3_o headPosition;
		UnityEngine_Vector3_o value;
		UnityEngine_Vector3_o value_00;
		UnityEngine_Vector3_o headPosition_00;
		UnityEngine_Vector3_o position;
		UnityEngine_Vector3_o value_01;
		UnityEngine_Vector3_o forward;
		UnityEngine_Vector3_o value_02;
		UnityEngine_Vector3_o forward_00;
		UnityEngine_Vector3_o euler_00;
		UnityEngine_Vector3_o headPosition_01;
		UnityEngine_Vector3_o UVar124;
		UnityEngine_Vector3_o forward_01;
		UnityEngine_Vector3_o position_00;
		UnityEngine_Vector3_o initialVelocity;
		UnityEngine_Vector3_o forward_02;
		UnityEngine_Vector3_o position_01;
		UnityEngine_Vector3_o initialVelocity_00;
		UnityEngine_Vector3_o position_02;
		UnityEngine_Vector3_o UVar125;
		UnityEngine_Vector3_o UVar126;
		UnityEngine_Vector3_o UVar127;
		UnityEngine_Vector3_o worldPoint;
		UnityEngine_Quaternion_o UVar128;
		UnityEngine_Vector3_o dir;
		int iStack_4c8;
		float fStack_4c0;
		float fStack_4bc;
		float fStack_4b8;
		float fStack_494;
		Wardraft_Maps_GlassBreakRecord_o WStack_458;
		Wardraft_Maps_GlassBreakRecord_o WStack_430;
		Wardraft_Maps_GlassBreakRecord_o WStack_408;
		Wardraft_Maps_GlassBreakRecord_o WStack_3e0;
		float fStack_3b4;
		float fStack_3b0;
		int iStack_3ac;
		int iStack_3a8;
		uint uStack_3a4;
		undefined1 auStack_3a0 [8];
		undefined8 uStack_398;
		undefined8 uStack_390;
		float fStack_388;
		float fStack_384;
		float fStack_380;
		byte bStack_37c;
		float fStack_374;
		Wardraft_Network_Items_ItemNetwork_SpawnOptions_o WStack_370;
		Wardraft_Network_Items_ItemNetwork_SpawnOptions_o WStack_338;
		float fStack_304;
		long lStack_300;
		Wardraft_Dev_GlassSelfTest__RunAll_d__27_o **ppWStack_2f8;
		Wardraft_Maps_GlassBreakRecord_o WStack_2f0;
		Wardraft_Maps_GlassBreakRecord_o WStack_2c0;
		Wardraft_Maps_GlassBreakRecord_o WStack_290;
		System_TimeSpan_o SStack_268;
		UnityEngine_RaycastHit_o UStack_260;
		undefined1 auStack_230 [8];
		System_Byte_array *pSStack_228;
		UnityEngine_Component_o *pUStack_220;
		Wardraft_Maps_GlassBreakRecord_o WStack_210;
		Wardraft_Maps_GlassBreakRecord_o WStack_1e0;
		Wardraft_Maps_GlassBreakRecord_o WStack_1b0;
		Wardraft_Maps_GlassBreakRecord_o WStack_180;
		uint uStack_154;
		Wardraft_Weapons_ShotContext_o WStack_150;
		Wardraft_Maps_GlassBreakRecord_o WStack_120;
		Wardraft_Weapons_ShotContext_o WStack_f0;
		Wardraft_Dev_GlassSelfTest__RunAll_d__27_o *pWStack_c8;
		System_Collections_Generic_List_T__o *pSStack_c0;
		System_Byte_array *pSStack_b8;
		undefined4 uStack_b0;
		undefined4 uStack_ac;
		long lStack_a8;

		auVar123._8_8_ = method;
		auVar123._0_8_ = this;
		lVar3 = tpidr_el0;
		lStack_a8 = *(long *)(lVar3 + 0x28);
		pWStack_c8 = this;
		uVar57 = auVar123._8_8_;
		uVar17 = auVar123._0_8_;
		ppWStack_2f8 = &pWStack_c8;
		WStack_f0.canDamage = false;
		WStack_f0._33_7_ = 0;
		WStack_120.timeMs = 0;
		WStack_120.actor = 0;
		WStack_150.canDamage = false;
		WStack_150._33_7_ = 0;
		uStack_154 = 0;
		WStack_180.timeMs = 0;
		WStack_180.actor = 0;
		WStack_1b0.timeMs = 0;
		WStack_1b0.actor = 0;
		WStack_1e0.timeMs = 0;
		WStack_1e0.actor = 0;
		WStack_210.timeMs = 0;
		WStack_210.actor = 0;
		pSStack_228 = 0x0;
		auStack_230 = (undefined1  [8])0x0;
		pUStack_220 = 0x0;
		SStack_268._ticks = 0;
		WStack_290.timeMs = 0;
		WStack_290.actor = 0;
		WStack_2c0.timeMs = 0;
		WStack_2c0.actor = 0;
		WStack_2f0.timeMs = 0;
		WStack_2f0.actor = 0;
		WStack_f0.gun = 0x0;
		WStack_f0.data = 0x0;
		WStack_f0.origin.y = 0.0;
		WStack_f0.origin.z = 0.0;
		WStack_f0.sequence = 0;
		WStack_f0._18_2_ = 0;
		WStack_f0.origin.x = 0.0;
		WStack_120.impact.x = 0.0;
		WStack_120.impact.y = 0.0;
		WStack_120.id = 0;
		WStack_120.cause = 0;
		WStack_120._5_3_ = 0;
		WStack_120.vec.z = 0.0;
		WStack_120.seed = 0;
		WStack_120.vec.x = 0.0;
		WStack_120.vec.y = 0.0;
		WStack_150.gun = 0x0;
		WStack_150.data = 0x0;
		WStack_150.origin.y = 0.0;
		WStack_150.origin.z = 0.0;
		WStack_150.sequence = 0;
		WStack_150._18_2_ = 0;
		WStack_150.origin.x = 0.0;
		WStack_180.impact.x = 0.0;
		WStack_180.impact.y = 0.0;
		WStack_180.id = 0;
		WStack_180.cause = 0;
		WStack_180._5_3_ = 0;
		WStack_180.vec.z = 0.0;
		WStack_180.seed = 0;
		WStack_180.vec.x = 0.0;
		WStack_180.vec.y = 0.0;
		WStack_1b0.impact.x = 0.0;
		WStack_1b0.impact.y = 0.0;
		WStack_1b0.id = 0;
		WStack_1b0.cause = 0;
		WStack_1b0._5_3_ = 0;
		WStack_1b0.vec.z = 0.0;
		WStack_1b0.seed = 0;
		WStack_1b0.vec.x = 0.0;
		WStack_1b0.vec.y = 0.0;
		WStack_1e0.impact.x = 0.0;
		WStack_1e0.impact.y = 0.0;
		WStack_1e0.id = 0;
		WStack_1e0.cause = 0;
		WStack_1e0._5_3_ = 0;
		WStack_1e0.vec.z = 0.0;
		WStack_1e0.seed = 0;
		WStack_1e0.vec.x = 0.0;
		WStack_1e0.vec.y = 0.0;
		WStack_210.impact.x = 0.0;
		WStack_210.impact.y = 0.0;
		WStack_210.id = 0;
		WStack_210.cause = 0;
		WStack_210._5_3_ = 0;
		WStack_210.vec.z = 0.0;
		WStack_210.seed = 0;
		WStack_210.vec.x = 0.0;
		WStack_210.vec.y = 0.0;
		UStack_260.m_UV.y = 0.0;
		UStack_260.m_Collider = 0;
		UStack_260.m_UV.x = 0.0;
		UStack_260.m_Point.z = 0.0;
		UStack_260.m_Normal.x = 0.0;
		UStack_260.m_Point.x = 0.0;
		UStack_260.m_Point.y = 0.0;
		UStack_260.m_FaceID = 0;
		UStack_260.m_Distance = 0.0;
		UStack_260.m_Normal.y = 0.0;
		UStack_260.m_Normal.z = 0.0;
		WStack_290.impact.x = 0.0;
		WStack_290.impact.y = 0.0;
		WStack_290.id = 0;
		WStack_290.cause = 0;
		WStack_290._5_3_ = 0;
		WStack_290.vec.z = 0.0;
		WStack_290.seed = 0;
		WStack_290.vec.x = 0.0;
		WStack_290.vec.y = 0.0;
		WStack_2c0.impact.x = 0.0;
		WStack_2c0.impact.y = 0.0;
		WStack_2c0.id = 0;
		WStack_2c0.cause = 0;
		WStack_2c0._5_3_ = 0;
		WStack_2c0.vec.z = 0.0;
		WStack_2c0.seed = 0;
		WStack_2c0.vec.x = 0.0;
		WStack_2c0.vec.y = 0.0;
		WStack_2f0.impact.x = 0.0;
		WStack_2f0.impact.y = 0.0;
		WStack_2f0.id = 0;
		WStack_2f0.cause = 0;
		WStack_2f0._5_3_ = 0;
		WStack_2f0.vec.z = 0.0;
		WStack_2f0.seed = 0;
		WStack_2f0.vec.x = 0.0;
		WStack_2f0.vec.y = 0.0;
		lStack_300 = 0;
		if (0x19 < (uint)pWStack_c8.__1__state) goto LAB_0294f448;
		__this_10 = pWStack_c8.__4__this;
		switch(pWStack_c8.__1__state) {
		case 0:
			pWStack_c8.__1__state = -1;
			pWVar90 =  func_0x02600c80(Wardraft_Dev_GlassSelfTest_<>c__DisplayClass27_0_TypeInfo);
			System_Object.ctor(pWVar90);
			pWStack_c8.__8__1 = pWVar90;
			func_0x026009b8(&pWStack_c8.__8__1,pWVar90);
			pWStack_c8.__8__1.__4__this = pWStack_c8.__4__this;
			func_0x026009b8();
			if ((Wardraft_Dev_GlassSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Dev_GlassSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar18 = Wardraft_Dev_GlassSelfTest_TypeInfo;
			Wardraft_Dev_GlassSelfTest._Running_k__BackingField = true;
			if ((pWVar18._2).cctor_finished == 0) {
				func_0x02600b6c();
				pWVar18 = Wardraft_Dev_GlassSelfTest_TypeInfo;
			}
			pWVar18.static_fields._Failures_k__BackingField = 0;
			pSVar74 = func_0x02600c80(System_Text_StringBuilder_TypeInfo);
			System_Text_StringBuilder.ctor(pSVar74,"[GlassSelfTest]\n");
			ppSVar97 = &__this_10.log;
			*ppSVar97 = pSVar74;
			func_0x026009b8(ppSVar97,pSVar74);
			pSVar74 = *ppSVar97;
			if ((Wardraft_Dev_WinterMapSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar19 = Wardraft_Dev_WinterMapSelfTest.EnsureWinter(pSVar74);
			pWStack_c8.__2__current = pSVar19;
			func_0x026009b8();
			bVar11 = true;
			pWStack_c8.__1__state = 1;
			goto LAB_02951044;
		case 1:
			pWStack_c8.__1__state = -1;
			if (__this_10 == null) {
				ThrowNullReferenceException(auVar123._0_8_,auVar123._8_8_);
			}
			ppWVar79 = &__this_10.map;
			*ppWVar79 = Wardraft_Maps_MapState._Current_k__BackingField;
			func_0x026009b8(ppWVar79);
			if ((Wardraft_Maps_MapBreakables_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Maps_MapBreakables_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			ppWVar88 = &__this_10.mb;
			*ppWVar88 = Wardraft_Maps_MapBreakables._Current_k__BackingField;
			func_0x026009b8(ppWVar88);
			x_00 = *ppWVar79;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar11 = UnityEngine_Object.op_Equality(x_00,null);
			if (!bVar11) {
				pWVar78 = *ppWVar88;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar11 = UnityEngine_Object.op_Equality(pWVar78,null);
				if (!bVar11) {
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pUVar48 =  UnityEngine_Object.FindObjectOfType<object>( Method_UnityEngine_Object_FindObjectOfType<NetworkDemoDriver>__);
					bVar11 = UnityEngine_Object.op_Inequality(pUVar48,null);
					if (bVar11) {
						UnityEngine_Behaviour.set_enabled(pUVar48,false);
					}
					pWVar31 =  UnityEngine_Component.GetComponent<object>(*ppWVar79,  Method_UnityEngine_Component_GetComponent<MapBoundsGuard>__);
					pWStack_c8._guard_5__2 = pWVar31;
					func_0x026009b8();
					pWStack_c8._loco_5__3 = GorillaLocomotion_Player._instance;
					func_0x026009b8();
					if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					if (Wardraft_Combat_CombatNetwork._Main_k__BackingField != null) {
						if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pWVar81 = Wardraft_Combat_CombatNetwork._Main_k__BackingField;
						bVar11 = Wardraft_Combat_CombatNetwork.get_LocalProtected(pWVar81);
						if (bVar11) {
							if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							pWVar81 = Wardraft_Combat_CombatNetwork._Main_k__BackingField;
							Wardraft_Combat_CombatNetwork.EndLocalProtection(pWVar81);
						}
					}
					__this_02 = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
					UnityEngine_GameObject.ctor(__this_02,"TestBullet");
					UnityEngine_GameObject.SetActive(__this_02,false);
					pWVar65 =  UnityEngine_GameObject.AddComponent<object>(__this_02,  Method_UnityEngine_GameObject_AddComponent<Bullet>__);
					ppWVar75 = &__this_10.bulletTemplate;
					*ppWVar75 = pWVar65;
					func_0x026009b8(ppWVar75);
					pWStack_c8._panes_5__4 = (*ppWVar88).glass;
					func_0x026009b8();
					pWVar83 = pWStack_c8._panes_5__4;
					if ((Wardraft_Dev_GlassSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pSVar89 = Wardraft_Dev_GlassSelfTest_<>c.__9__27_0;
					if (pSVar89 == null) {
						if ((Wardraft_Dev_GlassSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pWVar91 = Wardraft_Dev_GlassSelfTest_<>c.__9;
						pSVar89 =  func_0x02600c80(System_Func<BreakableGlass,_bool>_TypeInfo);
						System_Func<object,_bool>.ctor(pSVar89,pWVar91, (longlong)Method_Wardraft_Dev_GlassSelfTest_<>c_<RunAll>b__27_0__, 0x0);
						ppSVar24 = &Wardraft_Dev_GlassSelfTest_<>c.__9__27_0;
						*ppSVar24 = pSVar89;
						func_0x026009b8(ppSVar24,pSVar89);
					}
					fVar98 = (float)System_Linq_Enumerable.Count<object>(pWVar83, pSVar89,  Method_System_Linq_Enumerable_Count<BreakableGlass>__);
					pSVar37 = UnityEngine_Component.GetComponentsInChildren<object>(*ppWVar79,true,  Method_UnityEngine_Component_GetComponentsInChildren<MapOpening>__);
					if ((Wardraft_Dev_GlassSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					__this_08 = Wardraft_Dev_GlassSelfTest_<>c.__9__27_1;
					if (__this_08 == null) {
						if ((Wardraft_Dev_GlassSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pWVar91 = Wardraft_Dev_GlassSelfTest_<>c.__9;
						__this_08 =  func_0x02600c80(System_Func<MapOpening,_bool>_TypeInfo);
						System_Func<object,_bool>.ctor(__this_08,pWVar91, (longlong)Method_Wardraft_Dev_GlassSelfTest_<>c_<RunAll>b__27_1__, 0x0);
						ppSVar36 = &Wardraft_Dev_GlassSelfTest_<>c.__9__27_1;
						*ppSVar36 = __this_08;
						func_0x026009b8(ppSVar36,__this_08);
					}
					fVar113 = (float)System_Linq_Enumerable.Count<object>(pSVar37, __this_08,  Method_System_Linq_Enumerable_Count<MapOpening>__);
					uVar63 = pWStack_c8._panes_5__4.Length;
					auStack_3a0._0_4_ = (undefined4)uVar63;
					if ((uVar63 == 0) || (fVar98 != (float)auStack_3a0._0_4_)) {
						bVar11 = false;
					}
					else {
						bVar11 = fVar113 == fVar98;
					}
					pIVar38 = func_0x02600b74(int_TypeInfo,auStack_3a0);
					pSStack_c0 = CONCAT44(pSStack_c0._4_4_,fVar113);
					pIVar44 = func_0x02600b74(int_TypeInfo,&pSStack_c0);
					fStack_304 = fVar98;
					pIVar45 = func_0x02600b74(int_TypeInfo,&fStack_304);
					pSVar40 = System_String.Format("A. {0} panes for {1} windows; intact = solid Default-layer collider, surface Glass, opening closed ({2} ok)",pIVar38,pIVar44,pIVar45);
					Wardraft_Dev_GlassSelfTest.Check(__this_10,bVar11,pSVar40,pIVar45);
					pWVar90 = pWStack_c8.__8__1;
					pWVar83 = pWStack_c8._panes_5__4;
					pSVar42 =  func_0x02600c80(System_Func<BreakableGlass,_bool>_TypeInfo);
					System_Func<object,_bool>.ctor(pSVar42,pWVar90, (longlong)Method_Wardraft_Dev_GlassSelfTest_<>c__DisplayClass27_0_<RunAll>b__2__, 0x0);
					pSVar43 = System_Linq_Enumerable.Where<object>(pWVar83, pSVar42,  Method_System_Linq_Enumerable_Where<BreakableGlass>__);
					pSVar84 =  System_Linq_Enumerable.ToList<object>(pSVar43, Method_System_Linq_Enumerable_ToList<BreakableGlass>__);
					pWVar90.ground = pSVar84;
					func_0x026009b8(&pWVar90.ground);
					pWStack_c8.__8__1.next = 0;
					pWVar67 =  func_0x02600c80(Wardraft_Dev_GlassSelfTest_<>c__DisplayClass27_1_TypeInfo);
					System_Object.ctor(pWVar67);
					pWStack_c8.__8__2 = pWVar67;
					func_0x026009b8(&pWStack_c8.__8__2,pWVar67);
					pWVar60 = Wardraft_Dev_GlassSelfTest_<>c__DisplayClass27_0.<RunAll>g__Take_3(pWStack_c8.__8__1,method_04);
					pWStack_c8._g_5__10 = pWVar60;
					func_0x026009b8();
					pUVar41 = UnityEngine_Component.get_transform(pWStack_c8._g_5__10);
					UVar124 = UnityEngine_Transform.get_forward(pUVar41);
					pWVar60 = pWStack_c8._g_5__10;
					(pWStack_c8._n_5__11).x = UVar124.x;
					(pWStack_c8._n_5__11).y = UVar124.y;
					(pWStack_c8._n_5__11).z = UVar124.z;
					pUVar41 = UnityEngine_Component.get_transform(pWVar60);
					UVar124 = UnityEngine_Transform.get_position(pUVar41);
					fVar98 = (pWStack_c8._n_5__11).x;
					fVar113 = (pWStack_c8._n_5__11).y;
					fVar116 = (pWStack_c8._n_5__11).z;
					pWVar67 = pWStack_c8.__8__2;
					pUVar61 = UnityEngine_Vector3_TypeInfo.static_fields;
					fVar119 = (pUVar61.zeroVector).y;
					fVar122 = (pUVar61.zeroVector).z;
					(pWVar67.hitAt).x = (pUVar61.zeroVector).x;
					(pWVar67.hitAt).y = fVar119;
					(pWVar67.hitAt).z = fVar122;
					pWVar67 = pWStack_c8.__8__2;
					pWVar67.mine = 0x0;
					pWVar67.hitSomething = false;
					func_0x026009b8(&pWVar67.mine,0);
					pWVar67 = pWStack_c8.__8__2;
					pSVar54 =  func_0x02600c80(System_Action<Bullet,_Vector3>_TypeInfo);
					System_Action<object,_Vector3>.ctor(pSVar54,pWVar67, (longlong)Method_Wardraft_Dev_GlassSelfTest_<>c__DisplayClass27_1_<RunAll>b__11__,null);
					pWStack_c8._dev_5__12 = pSVar54;
					func_0x026009b8(&pWStack_c8._dev_5__12,pSVar54);
					if ((Wardraft_Weapons_Bullet_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pSVar55 = System_Delegate.Combine( Wardraft_Weapons_Bullet.DevHit, pWStack_c8._dev_5__12);
					pSVar5 = System_Action<Bullet,_Vector3>_TypeInfo;
					if (pSVar55 == null) {
						lVar39 = 0;
						ppSVar87 = &Wardraft_Weapons_Bullet.DevHit;
						*ppSVar87 = 0x0;
					}
					else {
						pSVar56 =  func_0x02600b70(pSVar55,System_Action<Bullet,_Vector3>_TypeInfo);
						if (pSVar56 == null) {
							ThrowInvalidCastException(pSVar55,pSVar5);
						}
						ppSVar87 = &Wardraft_Weapons_Bullet.DevHit;
						*ppSVar87 = pSVar56;
						pSVar5 = System_Action<Bullet,_Vector3>_TypeInfo;
						lVar39 = func_0x02600b70(pSVar55,System_Action<Bullet,_Vector3>_TypeInfo);
						if (lVar39 == 0) {
							ThrowInvalidCastException(pSVar55,pSVar5);
						}
					}
					func_0x026009b8(ppSVar87,lVar39);
					pWVar65 = *ppWVar75;
					pWVar67 = pWStack_c8.__8__2;
					forward_01.x = -(pWStack_c8._n_5__11).x;
					forward_01.y = -(pWStack_c8._n_5__11).y;
					forward_01.z = -(pWStack_c8._n_5__11).z;
					UVar128 = UnityEngine_Quaternion.LookRotation(forward_01);
					if ((Wardraft_Effects_PrefabPool_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					fVar98 = UVar124.x + fVar98 * 3.0;
					fVar113 = UVar124.y + fVar113 * 3.0;
					fVar116 = UVar124.z + fVar116 * 3.0;
					position_00.y = fVar113;
					position_00.x = fVar98;
					position_00.z = fVar116;
					pWVar65 =  Wardraft_Effects_PrefabPool.Spawn<object>(pWVar65,position_00,UVar128,4,  Method_Wardraft_Effects_PrefabPool_Spawn<Bullet>__);
					ppWVar75 = &pWVar67.mine;
					*ppWVar75 = pWVar65;
					func_0x026009b8(ppWVar75);
					WStack_150.gun = 0x0;
					WStack_150.data = 0x0;
					WStack_150.canDamage = true;
					WStack_150._33_7_ = 0;
					WStack_150._16_8_ = (ulong)(uint)fVar98 << 0x20;
					WStack_150.origin.z = fVar116;
					WStack_150.origin.y = fVar113;
					WStack_150.sequence = 0x1092;
					uVar57 = WStack_150._16_8_;
					WStack_f0.gun = 0x0;
					WStack_f0.data = 0x0;
					WStack_f0.origin.y = fVar113;
					WStack_f0.origin.z = fVar116;
					WStack_f0.sequence = 0x1092;
					WStack_f0._18_2_ = WStack_150._18_2_;
					WStack_f0.origin.x = WStack_150.origin.x;
					WStack_f0.canDamage = true;
					WStack_f0._33_7_ = 0;
					WStack_150._16_8_ = uVar57;
					pWVar65 = pWStack_c8.__8__2.mine;
					fVar116 = (pWStack_c8._n_5__11).x;
					fVar98 = (pWStack_c8._n_5__11).y;
					fVar113 = (pWStack_c8._n_5__11).z;
					if ((Wardraft_Combat_Hitbox_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					uVar15 = Wardraft_Combat_Hitbox.get_Layer();
					UVar16 = UnityEngine_LayerMask.op_Implicit(1 << (ulong)(uVar15 & 0x1f) | 1);
					initialVelocity.x = fVar116 * -380.0;
					initialVelocity.y = fVar98 * -380.0;
					initialVelocity.z = fVar113 * -380.0;
					in_x3 = 0x0;
					Wardraft_Weapons_Bullet.Launch(pWVar65,initialVelocity,2.0,UVar16,&WStack_f0);
					pWStack_c8._i_5__16 = 0;
					goto code_r0x029500a0;
				}
			}
			Wardraft_Dev_GlassSelfTest.Check(__this_10,false,"Map_Winter with MapBreakables not active",in_x3);
			Wardraft_Dev_GlassSelfTest.Finish(__this_10,method_00);
			goto LAB_0294f448;
		case 2:
			uStack_154 = pWStack_c8._i_5__16;
			pWStack_c8.__1__state = -1;
			pWStack_c8._i_5__16 = uStack_154 + 1;
			if ((int)(uStack_154 + 1) < 0x14) {
		code_r0x029500a0:
				if (pWStack_c8.__8__2.hitSomething == false) {
					pWStack_c8.__2__current = 0x0;
					func_0x026009b8(&pWStack_c8.__2__current,0);
					iVar13 = 2;
					break;
				}
			}
			if ((Wardraft_Weapons_Bullet_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar55 = System_Delegate.Remove( Wardraft_Weapons_Bullet.DevHit, pWStack_c8._dev_5__12);
			pSVar5 = System_Action<Bullet,_Vector3>_TypeInfo;
			if (pSVar55 == null) {
				lVar39 = 0;
				ppSVar87 = &Wardraft_Weapons_Bullet.DevHit;
				*ppSVar87 = 0x0;
			}
			else {
				pSVar56 =  func_0x02600b70(pSVar55,System_Action<Bullet,_Vector3>_TypeInfo);
				if (pSVar56 == null) {
					ThrowInvalidCastException(pSVar55,pSVar5);
				}
				ppSVar87 = &Wardraft_Weapons_Bullet.DevHit;
				*ppSVar87 = pSVar56;
				pSVar5 = System_Action<Bullet,_Vector3>_TypeInfo;
				lVar39 = func_0x02600b70(pSVar55,System_Action<Bullet,_Vector3>_TypeInfo);
				if (lVar39 == 0) {
					ThrowInvalidCastException(pSVar55,pSVar5);
				}
			}
			func_0x026009b8(ppSVar87,lVar39);
			pWVar67 = pWStack_c8.__8__2;
			fVar98 = (pWVar67.hitAt).x;
			fVar113 = (pWVar67.hitAt).y;
			fVar116 = (pWVar67.hitAt).z;
			pUVar41 = UnityEngine_Component.get_transform(pWStack_c8._g_5__10);
			UVar124 = UnityEngine_Transform.get_position(pUVar41);
			pWVar67 = pWStack_c8.__8__2;
			bVar12 = pWVar67.hitSomething & pWStack_c8._g_5__10._Broken_k__BackingField;
			fVar98 = ((fVar113 - UVar124.y) * -(pWStack_c8._n_5__11).y - (fVar98 - UVar124.x) * (pWStack_c8._n_5__11).x) - (fVar116 - UVar124.z) * (pWStack_c8._n_5__11).z;
			pWVar1 = 0x0;
			if (bVar12 != 0) {
				pWVar1 = __this_10;
			}
			bVar11 = false;
			pWVar86 = __this_10;
			if ((0.05 < fVar98) && (bVar12 != 0)) {
				pWVar65 = pWVar67.mine;
				pWVar86 = pWVar1;
				if ((pWVar65.shot).sequence == 0x1092) {
					bVar11 = (bool)((pWVar65.shot).canDamage & 1);
				}
				else {
					bVar11 = false;
				}
			}
			pSVar37 = func_0x02600adc(object___TypeInfo,4);
			auStack_3a0._0_4_ = pWStack_c8._g_5__10.id;
			pIVar38 = func_0x02600b74(int_TypeInfo,auStack_3a0);
			if ((pIVar38 != null) && (lVar39 = func_0x02600b70(pIVar38,(((pSVar37.obj).klass)._1).element_class), lVar39 == 0))
			{
				uVar57 = func_0x02600cac();
				FUN_02600b5c(uVar57,0);
			}
			pSVar37[0] = pIVar38;
			func_0x026009b8(pSVar37.m_Items,pIVar38);
			fStack_304 = (float)CONCAT31(fStack_304._1_3_,pWStack_c8._g_5__10._Broken_k__BackingField);
			pIVar38 = func_0x02600b74(bool_TypeInfo,&fStack_304);
			if ((pIVar38 != null) && (lVar39 = func_0x02600b70(pIVar38,(((pSVar37.obj).klass)._1).element_class), lVar39 == 0))
			{
				uVar57 = func_0x02600cac();
				FUN_02600b5c(uVar57,0);
			}
			pSVar37[1] = pIVar38;
			func_0x026009b8(pSVar37.m_Items + 1,pIVar38);
			pSStack_c0 = CONCAT44(pSStack_c0._4_4_,fVar98);
			pIVar38 = func_0x02600b74(float_TypeInfo,&pSStack_c0);
			if ((pIVar38 != null) && (lVar39 = func_0x02600b70(pIVar38,(((pSVar37.obj).klass)._1).element_class), lVar39 == 0))
			{
				uVar57 = func_0x02600cac();
				FUN_02600b5c(uVar57,0);
			}
			pSVar37[2] = pIVar38;
			func_0x026009b8(pSVar37.m_Items + 2,pIVar38);
			pWVar65 = pWStack_c8.__8__2.mine;
			fStack_374 = (float)(CONCAT31(fStack_374._1_3_,(pWVar65.shot).canDamage) & 0xffffff01);
			pIVar38 = func_0x02600b74(bool_TypeInfo,&fStack_374);
			if ((pIVar38 != null) && (lVar39 = func_0x02600b70(pIVar38,(((pSVar37.obj).klass)._1).element_class), lVar39 == 0))
			{
				uVar57 = func_0x02600cac();
				FUN_02600b5c(uVar57,0);
			}
			pSVar37[3] = pIVar38;
			func_0x026009b8(pSVar37.m_Items + 3,pIVar38);
			pSVar40 = System_String.Format("B. a bullet broke pane {0} ({1}) and flew on: it hit something {2:F2} m BEHIND the glass (same shot, can still damage: {3})",pSVar37);
			Wardraft_Dev_GlassSelfTest.Check(pWVar86,bVar11,pSVar40,in_x3);
			bVar11 = Wardraft_Maps_MapBreakables.TryGetRecord(__this_10.mb,pWStack_c8._g_5__10.id,&WStack_120);
			if ((bVar11) && (WStack_120.cause == 0)) {
				pWVar60 = pWStack_c8._g_5__10;
				if (pWVar60.opening.isOpen == false) {
					bVar11 = false;
				}
				else {
					bVar11 = UnityEngine_Collider.get_enabled(pWVar60._Collider_k__BackingField);
					bVar11 = (bool)(~bVar11 & 1);
				}
			}
			else {
				bVar11 = false;
			}
			auStack_3a0[0] = WStack_120.cause;
			pIVar38 = func_0x02600b74(Wardraft_Maps_BreakCause_TypeInfo,auStack_3a0);
			pWVar62 = pWStack_c8._g_5__10.opening;
			pSStack_c0 = CONCAT71(pSStack_c0._1_7_,pWVar62.isOpen);
			pIVar44 = func_0x02600b74(bool_TypeInfo,&pSStack_c0);
			pMVar58 = 0x0;
			pSVar40 = System_String.Format("B/G. the break is recorded (cause {0}); the opening is OPEN now ({1}), the pane's collider off",pIVar38,pIVar44);
			Wardraft_Dev_GlassSelfTest.Check(__this_10,bVar11,pSVar40,pMVar58);
			pWVar60 = Wardraft_Dev_GlassSelfTest_<>c__DisplayClass27_0.<RunAll>g__Take_3(pWStack_c8.__8__1,method_05);
			pWStack_c8._g2_5__13 = pWVar60;
			func_0x026009b8();
			pUVar41 = UnityEngine_Component.get_transform(pWStack_c8._g2_5__13);
			UVar124 = UnityEngine_Transform.get_forward(pUVar41);
			pWVar67 = pWStack_c8.__8__2;
			(pWStack_c8._n2_5__14).x = UVar124.x;
			(pWStack_c8._n2_5__14).y = UVar124.y;
			(pWStack_c8._n2_5__14).z = UVar124.z;
			pWVar67.hit2 = false;
			pUVar61 = UnityEngine_Vector3_TypeInfo.static_fields;
			fVar98 = (pUVar61.zeroVector).y;
			fVar113 = (pUVar61.zeroVector).z;
			(pWVar67.at2).x = (pUVar61.zeroVector).x;
			(pWVar67.at2).y = fVar98;
			(pWVar67.at2).z = fVar113;
			ppWVar75 = &pWStack_c8.__8__2.copy;
			*ppWVar75 = 0x0;
			func_0x026009b8(ppWVar75,0);
			pWVar67 = pWStack_c8.__8__2;
			pSVar54 = func_0x02600c80(System_Action<Bullet,_Vector3>_TypeInfo);
			System_Action<object,_Vector3>.ctor(pSVar54,pWVar67, (longlong)Method_Wardraft_Dev_GlassSelfTest_<>c__DisplayClass27_1_<RunAll>b__12__, 0x0);
			pWStack_c8._dev2_5__15 = pSVar54;
			func_0x026009b8(&pWStack_c8._dev2_5__15,pSVar54);
			if ((Wardraft_Weapons_Bullet_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar55 = System_Delegate.Combine( Wardraft_Weapons_Bullet.DevHit, pWStack_c8._dev2_5__15);
			pSVar5 = System_Action<Bullet,_Vector3>_TypeInfo;
			if (pSVar55 == null) {
				lVar39 = 0;
				ppSVar87 = &Wardraft_Weapons_Bullet.DevHit;
				*ppSVar87 = 0x0;
			}
			else {
				pSVar56 =  func_0x02600b70(pSVar55,System_Action<Bullet,_Vector3>_TypeInfo);
				if (pSVar56 == null) {
					ThrowInvalidCastException(pSVar55,pSVar5);
				}
				ppSVar87 = &Wardraft_Weapons_Bullet.DevHit;
				*ppSVar87 = pSVar56;
				pSVar5 = System_Action<Bullet,_Vector3>_TypeInfo;
				lVar39 = func_0x02600b70(pSVar55,System_Action<Bullet,_Vector3>_TypeInfo);
				if (lVar39 == 0) {
					ThrowInvalidCastException(pSVar55,pSVar5);
				}
			}
			func_0x026009b8(ppSVar87,lVar39);
			pWVar67 = pWStack_c8.__8__2;
			pWVar65 = __this_10.bulletTemplate;
			pUVar41 = UnityEngine_Component.get_transform(pWStack_c8._g2_5__13);
			UVar124 = UnityEngine_Transform.get_position(pUVar41);
			fVar116 = (pWStack_c8._n2_5__14).x;
			fVar98 = (pWStack_c8._n2_5__14).y;
			fVar113 = (pWStack_c8._n2_5__14).z;
			forward_02.x = -fVar116;
			forward_02.y = -fVar98;
			forward_02.z = -fVar113;
			UVar128 = UnityEngine_Quaternion.LookRotation(forward_02);
			if ((Wardraft_Effects_PrefabPool_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			position_01.x = UVar124.x + fVar116 * 3.0;
			position_01.y = UVar124.y + fVar98 * 3.0;
			position_01.z = UVar124.z + fVar113 * 3.0;
			pWVar65 =  Wardraft_Effects_PrefabPool.Spawn<object>(pWVar65,position_01,UVar128,4, Method_Wardraft_Effects_PrefabPool_Spawn<Bullet>__);
			ppWVar75 = &pWVar67.copy;
			*ppWVar75 = pWVar65;
			func_0x026009b8(ppWVar75);
			pWVar65 = pWStack_c8.__8__2.copy;
			fVar98 = (pWStack_c8._n2_5__14).x;
			fVar113 = (pWStack_c8._n2_5__14).y;
			fVar116 = (pWStack_c8._n2_5__14).z;
			UVar16 = UnityEngine_LayerMask.op_Implicit(1);
			WStack_150.canDamage = false;
			WStack_150._33_7_ = 0;
			WStack_150.gun = 0x0;
			WStack_150.data = 0x0;
			WStack_150.origin.y = 0.0;
			WStack_150.origin.z = 0.0;
			WStack_150.sequence = 0;
			WStack_150._18_2_ = 0;
			WStack_150.origin.x = 0.0;
			initialVelocity_00.x = fVar98 * -380.0;
			initialVelocity_00.y = fVar113 * -380.0;
			initialVelocity_00.z = fVar116 * -380.0;
			Wardraft_Weapons_Bullet.Launch(pWVar65,initialVelocity_00,2.0,UVar16,&WStack_150);
			pWStack_c8._i_5__16 = 0;
		code_r0x0295077c:
			if (pWStack_c8.__8__2.hit2 != false) goto code_r0x0295078c;
			pWStack_c8.__2__current = 0x0;
			func_0x026009b8(&pWStack_c8.__2__current,0);
			iVar13 = 3;
			break;
		case 3:
			uStack_154 = pWStack_c8._i_5__16;
			pWStack_c8.__1__state = -1;
			pWStack_c8._i_5__16 = uStack_154 + 1;
			if ((int)(uStack_154 + 1) < 0x14) goto code_r0x0295077c;
		code_r0x0295078c:
			if ((Wardraft_Weapons_Bullet_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar55 = System_Delegate.Remove( Wardraft_Weapons_Bullet.DevHit, pWStack_c8._dev2_5__15);
			pSVar5 = System_Action<Bullet,_Vector3>_TypeInfo;
			if (pSVar55 == null) {
				lVar39 = 0;
				ppSVar87 = &Wardraft_Weapons_Bullet.DevHit;
				*ppSVar87 = 0x0;
			}
			else {
				pSVar56 =  func_0x02600b70(pSVar55,System_Action<Bullet,_Vector3>_TypeInfo);
				if (pSVar56 == null) {
					ThrowInvalidCastException(pSVar55,pSVar5);
				}
				ppSVar87 = &Wardraft_Weapons_Bullet.DevHit;
				*ppSVar87 = pSVar56;
				pSVar5 = System_Action<Bullet,_Vector3>_TypeInfo;
				lVar39 = func_0x02600b70(pSVar55,System_Action<Bullet,_Vector3>_TypeInfo);
				if (lVar39 == 0) {
					ThrowInvalidCastException(pSVar55,pSVar5);
				}
			}
			func_0x026009b8(ppSVar87,lVar39);
			pWVar60 = pWStack_c8._g2_5__13;
			pWVar67 = pWStack_c8.__8__2;
			if ((pWVar67.hit2 & pWVar60._Broken_k__BackingField) == 0) {
				bVar11 = false;
			}
			else {
				fVar98 = (pWVar67.at2).x;
				fVar113 = (pWVar67.at2).y;
				fVar116 = (pWVar67.at2).z;
				pUVar41 = UnityEngine_Component.get_transform(pWVar60);
				UVar124 = UnityEngine_Transform.get_position(pUVar41);
				pWVar60 = pWStack_c8._g2_5__13;
				bVar11 = 0.05 < ((fVar113 - UVar124.y) * -(pWStack_c8._n2_5__14).y - (fVar98 - UVar124.x) * (pWStack_c8._n2_5__14).x) - (fVar116 - UVar124.z) * (pWStack_c8._n2_5__14).z;
			}
			auStack_3a0._0_4_ = pWVar60.id;
			pIVar38 = func_0x02600b74(int_TypeInfo,auStack_3a0);
			pSStack_c0 =  CONCAT71(pSStack_c0._1_7_,pWStack_c8._g2_5__13._Broken_k__BackingField);
			pIVar44 = func_0x02600b74(bool_TypeInfo,&pSStack_c0);
			fStack_304 = (float)CONCAT31(fStack_304._1_3_,pWStack_c8.__8__2.hit2);
			pIVar45 = func_0x02600b74(bool_TypeInfo,&fStack_304);
			pSVar40 = System_String.Format("B. another player's shot (visual copy) breaks pane {0} here at once (predicted) and flies on through it: broken {1}, through {2}",pIVar38,pIVar44,pIVar45);
			Wardraft_Dev_GlassSelfTest.Check(__this_10,bVar11,pSVar40,pIVar45);
			pWStack_c8.__8__2 = 0x0;
			func_0x026009b8(&pWStack_c8.__8__2,0);
			pWStack_c8._g_5__10 = 0x0;
			func_0x026009b8(&pWStack_c8._g_5__10,0);
			pWStack_c8._dev_5__12 = 0x0;
			(pWStack_c8._n_5__11).z = 0.0;
			(pWStack_c8._n_5__11).x = 0.0;
			(pWStack_c8._n_5__11).y = 0.0;
			func_0x026009b8(&pWStack_c8._dev_5__12,0);
			pWStack_c8._g2_5__13 = 0x0;
			func_0x026009b8(&pWStack_c8._g2_5__13,0);
			pWStack_c8._dev2_5__15 = 0x0;
			(pWStack_c8._n2_5__14).z = 0.0;
			(pWStack_c8._n2_5__14).x = 0.0;
			(pWStack_c8._n2_5__14).y = 0.0;
			func_0x026009b8(&pWStack_c8._dev2_5__15,0);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar37 = UnityEngine_Object.FindObjectsOfType<object>(Method_UnityEngine_Object_FindObjectsOfType<Knife>__);
			pWVar27 =  System_Linq_Enumerable.FirstOrDefault<object>(pSVar37, Method_System_Linq_Enumerable_FirstOrDefault<Knife>__);
			pWStack_c8._knife_5__5 = pWVar27;
			func_0x026009b8();
			pSVar37 = UnityEngine_Object.FindObjectsOfType<object>( Method_UnityEngine_Object_FindObjectsOfType<HandGrabber>__);
			pUVar48 =  System_Linq_Enumerable.FirstOrDefault<object>(pSVar37,  Method_System_Linq_Enumerable_FirstOrDefault<HandGrabber>__);
			pIVar4 = Wardraft_Weapons_Knife_var;
			if ((System_Type_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar28 = System_Type.GetTypeFromHandle((System_RuntimeTypeHandle_o)pIVar4);
			left = System_Type.GetMethod(pSVar28,"FindHits",0x24);
			bVar11 = UnityEngine_Object.op_Inequality(pWStack_c8._knife_5__5,null);
			if (bVar11) {
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar11 = UnityEngine_Object.op_Inequality(pUVar48,null);
				if ((bVar11) && (bVar11 = System_Reflection_MethodInfo.op_Inequality(left,null), bVar11)) {
					pWVar60 = Wardraft_Dev_GlassSelfTest_<>c__DisplayClass27_0.<RunAll>g__Take_3(pWStack_c8.__8__1,method_06);
					pWStack_c8._g2_5__13 = pWVar60;
					func_0x026009b8();
					pUVar41 = UnityEngine_Component.get_transform(pWStack_c8._g2_5__13);
					UVar124 = UnityEngine_Transform.get_forward(pUVar41);
					fVar116 = UVar124.z;
					fVar113 = UVar124.y;
					fVar98 = UVar124.x;
					pIVar38 = func_0x02600adc(UnityEngine_Vector3___TypeInfo,4);
					pIVar44 = func_0x02600adc(UnityEngine_Vector3___TypeInfo,4);
					uVar66 = 0;
					ppvVar95 = &pIVar38[2].monitor;
					ppvVar93 = &pIVar44[2].monitor;
					do {
						pUVar41 = UnityEngine_Component.get_transform(pWStack_c8._g2_5__13);
						UVar124 = UnityEngine_Transform.get_position(pUVar41);
						fVar122 = (float)(int)uVar66 * 0.04;
						fVar119 = fVar122 + 0.35;
						*(float *)&((ppvVar95 + -1)).klass = fVar98 * fVar119 + UVar124.x;
						*(float *)((long)ppvVar95 + -4) = fVar113 * fVar119 + UVar124.y;
						*(float *)ppvVar95 = fVar116 * fVar119 + UVar124.z;
						pUVar41 = UnityEngine_Component.get_transform(pWStack_c8._g2_5__13);
						UVar124 = UnityEngine_Transform.get_position(pUVar41);
						fVar122 = 0.15 - fVar122;
						*(float *)&((ppvVar93 + -1)).klass = UVar124.x - fVar98 * fVar122;
						*(float *)((long)ppvVar93 + -4) = UVar124.y - fVar113 * fVar122;
						*(float *)ppvVar93 = UVar124.z - fVar116 * fVar122;
						uVar66 = uVar66 + 1;
						ppvVar95 = (void **)((long)ppvVar95 + 0xc);
						ppvVar93 = (void **)((long)ppvVar93 + 0xc);
					} while (uVar66 != 4);
					pWVar27 = pWStack_c8._knife_5__5;
					pWStack_c8._i_5__16 = pWVar27._BreakablesHit_k__BackingField;
					pSVar37 = func_0x02600adc(object___TypeInfo,4);
					lVar39 = func_0x02600b70(pIVar38,(((pSVar37.obj).klass)._1).element_class);
					if (lVar39 == 0) {
						uVar57 = func_0x02600cac();
						FUN_02600b5c(uVar57,0);
					}
					pSVar37[0] = pIVar38;
					func_0x026009b8(pSVar37.m_Items,pIVar38);
					lVar39 = func_0x02600b70(pIVar44,(((pSVar37.obj).klass)._1).element_class);
					if (lVar39 == 0) {
						uVar57 = func_0x02600cac();
						FUN_02600b5c(uVar57,0);
					}
					pSVar37[1] = pIVar44;
					func_0x026009b8(pSVar37.m_Items + 1,pIVar44);
					auStack_3a0._4_4_ = fVar113 * -0.5;
					auStack_3a0._0_4_ = fVar98 * -0.5;
					uStack_398 = CONCAT44(uStack_398._4_4_,fVar116 * -0.5);
					pIVar38 = func_0x02600b74(UnityEngine_Vector3_TypeInfo,auStack_3a0);
					pSVar37[2] = pIVar38;
					func_0x026009b8(pSVar37.m_Items + 2,pIVar38);
					pSVar37[3] = pUVar48;
					func_0x026009b8(pSVar37.m_Items + 3,pUVar48);
					System_Reflection_MethodBase.Invoke(left,pWVar27,pSVar37);
					pWStack_c8.__2__current = 0x0;
					func_0x026009b8(&pWStack_c8.__2__current,0);
					iVar13 = 4;
					break;
				}
			}
			pWVar27 = pWStack_c8._knife_5__5;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar11 = UnityEngine_Object.op_Inequality(pWVar27,null);
			auStack_3a0[0] = bVar11;
			pIVar38 = func_0x02600b74(bool_TypeInfo,auStack_3a0);
			bVar11 = UnityEngine_Object.op_Inequality(pUVar48,null);
			pSStack_c0 = CONCAT71(pSStack_c0._1_7_,bVar11);
			pIVar44 = func_0x02600b74(bool_TypeInfo,&pSStack_c0);
			bVar11 = System_Reflection_MethodInfo.op_Inequality(left,null);
			fStack_304 = (float)CONCAT31(fStack_304._1_3_,bVar11);
			pIVar45 = func_0x02600b74(bool_TypeInfo,&fStack_304);
			pSVar40 = System_String.Format("C. knife test setup (knife {0}, hand {1}, FindHits {2})",pIVar38,pIVar44,pIVar45);
			Wardraft_Dev_GlassSelfTest.Check(__this_10,false,pSVar40,pIVar45);
			pMVar58 = extraout_x1_01;
			goto code_r0x02950e64;
		case 4:
			pWVar60 = pWStack_c8._g2_5__13;
			pWStack_c8.__1__state = -1;
			if (pWVar60 == null) {
				ThrowNullReferenceException(uVar17,uVar57);
			}
			if (pWVar60._Broken_k__BackingField == false) {
		code_r0x0294c8d0:
				bVar11 = false;
			}
			else {
				if (__this_10 == null) {
					ThrowNullReferenceException(uVar17,uVar57);
				}
				if (__this_10.mb == null) {
					ThrowNullReferenceException(0,uVar57);
				}
				bVar11 = Wardraft_Maps_MapBreakables.TryGetRecord(__this_10.mb,pWVar60.id,&WStack_180);
				if (!bVar11) goto code_r0x0294c8d0;
				if (WStack_180.cause == 1) {
					bVar11 = pWStack_c8._i_5__16 < pWStack_c8._knife_5__5._BreakablesHit_k__BackingField;
				}
				else {
					bVar11 = false;
				}
			}
			auStack_3a0._0_4_ = pWStack_c8._g2_5__13.id;
			pIVar38 = func_0x02600b74(int_TypeInfo,auStack_3a0);
			bVar10 = Wardraft_Maps_MapBreakables.TryGetRecord(__this_10.mb,pWStack_c8._g2_5__13.id,&WStack_1b0);
			pSVar40 = "C. a held knife stab through pane {0} breaks it (cause {1})";
			pSVar51 = "-";
			if (bVar10) {
				auStack_3a0 = (undefined1  [8])Wardraft_Maps_BreakCause_TypeInfo;
				uStack_390 = CONCAT71(uStack_390._1_7_,WStack_1b0.cause);
				uStack_398 = 0xffffffffffffffff;
				pSVar51 = System_Enum.ToString(auStack_3a0);
			}
			pMVar58 = 0x0;
			pSVar40 = System_String.Format(pSVar40,pIVar38,pSVar51);
			Wardraft_Dev_GlassSelfTest.Check(__this_10,bVar11,pSVar40,pMVar58);
			pWStack_c8._g2_5__13 = 0x0;
			func_0x026009b8(&pWStack_c8._g2_5__13,0);
			pMVar58 = extraout_x1_00;
		code_r0x02950e64:
			pWVar60 = Wardraft_Dev_GlassSelfTest_<>c__DisplayClass27_0.<RunAll>g__Take_3(pWStack_c8.__8__1,pMVar58);
			pWStack_c8._g2_5__13 = pWVar60;
			func_0x026009b8();
			pUVar41 = UnityEngine_Component.get_transform(pWStack_c8._g2_5__13);
			UVar124 = UnityEngine_Transform.get_forward(pUVar41);
			(pWStack_c8._n2_5__14).x = UVar124.x;
			(pWStack_c8._n2_5__14).y = UVar124.y;
			(pWStack_c8._n2_5__14).z = UVar124.z;
			pWStack_c8._net_5__17 = Wardraft_Network_Items_ItemNetwork._Main_k__BackingField;
			func_0x026009b8();
			pWVar9 = pWStack_c8;
			pWVar69 = pWStack_c8._net_5__17;
			if (pWVar69 == null) {
				pWVar71 = 0x0;
			}
			else {
				pUVar41 = UnityEngine_Component.get_transform(pWStack_c8._g2_5__13);
				UVar124 = UnityEngine_Transform.get_position(pUVar41);
				fVar98 = (pWStack_c8._n2_5__14).x;
				fVar116 = (pWStack_c8._n2_5__14).y;
				fVar113 = (pWStack_c8._n2_5__14).z;
				pUVar61 = UnityEngine_Vector3_TypeInfo.static_fields;
				fVar112 = (pUVar61.upVector).x;
				fVar119 = (pUVar61.upVector).y;
				fVar122 = (pUVar61.upVector).z;
				position_02.x = UVar124.x + fVar98 + fVar98 + fVar112 * 3.0;
				position_02.y = UVar124.y + fVar116 + fVar116 + fVar119 * 3.0;
				position_02.z = UVar124.z + fVar113 + fVar113 + fVar122 * 3.0;
				WStack_338.holdStill = false;
				WStack_338._1_3_ = 0;
				WStack_338.tag = 0;
				WStack_338.insertMag = 0x0;
				WStack_338.chambered = false;
				WStack_338._17_3_ = 0;
				WStack_338.rounds = -1;
				WStack_338.exactPose = false;
				WStack_338._25_7_ = 0;
				WStack_338.grabWith = 0x0;
				WStack_338.reserve = 0;
				WStack_338._44_4_ = 0;
				pWVar71 = Wardraft_Network_Items_ItemNetwork.Spawn(pWVar69,"Knife",position_02, UnityEngine_Quaternion.identityQuaternion, &WStack_338);
			}
			pWVar9._k_5__18 = pWVar71;
			func_0x026009b8(&pWVar9._k_5__18);
			pWStack_c8.__2__current = 0x0;
			func_0x026009b8(&pWStack_c8.__2__current,0);
			iVar13 = 5;
			break;
		case 5:
			pWStack_c8.__2__current = 0x0;
			pWStack_c8.__1__state = -1;
			func_0x026009b8(&pWStack_c8.__2__current,0);
			iVar13 = 6;
			break;
		case 6:
			pWStack_c8.__1__state = -1;
			pWVar71 = pWStack_c8._k_5__18;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar11 = UnityEngine_Object.op_Inequality(pWVar71,null);
			pWVar9 = pWStack_c8;
			if (bVar11) {
				pWVar27 =  UnityEngine_Component.GetComponent<object>(pWStack_c8._k_5__18, Method_UnityEngine_Component_GetComponent<Knife>__);
			}
			else {
				pWVar27 = 0x0;
			}
			pWVar9._kn_5__19 = pWVar27;
			func_0x026009b8(&pWVar9._kn_5__19);
			pWVar27 = pWStack_c8._kn_5__19;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar11 = UnityEngine_Object.op_Inequality(pWVar27,null);
			if (!bVar11) {
				Wardraft_Dev_GlassSelfTest.Check(__this_10,false,"D. could not spawn a loose knife",in_x3);
				goto code_r0x0294d61c;
			}
			pWVar59 = pWStack_c8._kn_5__19._Grabbable_k__BackingField;
			pUVar23 = pWVar59.body;
			UnityEngine_Rigidbody.set_isKinematic(pUVar23,false);
			pUVar41 = UnityEngine_Component.get_transform(pWStack_c8._g2_5__13);
			UVar124 = UnityEngine_Transform.get_position(pUVar41);
			value_01.x = UVar124.x + (pWStack_c8._n2_5__14).x * 1.6;
			value_01.y = UVar124.y + (pWStack_c8._n2_5__14).y * 1.6;
			value_01.z = UVar124.z + (pWStack_c8._n2_5__14).z * 1.6;
			UnityEngine_Rigidbody.set_position(pUVar23,value_01);
			pUVar41 = UnityEngine_Component.get_transform(pWStack_c8._kn_5__19);
			UVar124 = UnityEngine_Rigidbody.get_position(pUVar23);
			UnityEngine_Transform.set_position(pUVar41,UVar124);
			forward.x = -(pWStack_c8._n2_5__14).x;
			forward.y = -(pWStack_c8._n2_5__14).y;
			forward.z = -(pWStack_c8._n2_5__14).z;
			UVar128 = UnityEngine_Quaternion.LookRotation(forward);
			UnityEngine_Rigidbody.set_rotation(pUVar23,UVar128);
			pUVar41 = UnityEngine_Component.get_transform(pWStack_c8._kn_5__19);
			UVar128 = UnityEngine_Rigidbody.get_rotation(pUVar23);
			UnityEngine_Transform.set_rotation(pUVar41,UVar128);
			pIVar4 = Wardraft_Weapons_Knife_var;
			if ((System_Type_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar28 = System_Type.GetTypeFromHandle((System_RuntimeTypeHandle_o)pIVar4);
			pSVar29 =  (*(pSVar28.klass.vtable)._87_unknown.methodPtr) (pSVar28,"thrownBy",0x24, (pSVar28.klass.vtable)._87_unknown.method);
			pWVar27 = pWStack_c8._kn_5__19;
			auStack_3a0 = (undefined1  [8])((ulong)(uint)auStack_3a0._4_4_ << 0x20);
			pIVar38 = func_0x02600b74(int_TypeInfo,auStack_3a0);
			System_Reflection_FieldInfo.SetValue(pSVar29,pWVar27,pIVar38);
			pSVar28 = System_Type.GetTypeFromHandle((System_RuntimeTypeHandle_o)Wardraft_Weapons_Knife_var);
			pSVar29 =  (*(pSVar28.klass.vtable)._87_unknown.methodPtr) (pSVar28,"hasLastFixed",0x24, (pSVar28.klass.vtable)._87_unknown.method);
			pWVar27 = pWStack_c8._kn_5__19;
			pSStack_c0 = ((ulong)pSStack_c0 & 0xffffffffffffff00);
			pIVar38 = func_0x02600b74(bool_TypeInfo,&pSStack_c0);
			System_Reflection_FieldInfo.SetValue(pSVar29,pWVar27,pIVar38);
			uVar111 = (pWStack_c8._n2_5__14).x;
			uVar114 = (pWStack_c8._n2_5__14).y;
			fVar98 = (pWStack_c8._n2_5__14).z;
			uVar57 = NEON_fmov(0x41300000,4);
			pUVar61 = UnityEngine_Vector3_TypeInfo.static_fields;
			uVar106 = (pUVar61.upVector).x;
			uVar107 = (pUVar61.upVector).y;
			value_02.x = (float)uVar106 * 0.4 - (float)uVar111 * (float)uVar57;
			value_02.z = (pUVar61.upVector).z * 0.4 - fVar98 * 11.0;
			value_02.y = (float)uVar107 * 0.4 - (float)uVar114 * (float)((ulong)uVar57 >> 0x20);
			UnityEngine_Rigidbody.set_velocity(pUVar23,value_02);
			UnityEngine_Rigidbody.set_angularVelocity(pUVar23,UnityEngine_Vector3.zeroVector);
			fVar98 = UnityEngine_Time.get_time();
			pWStack_c8._t0_5__20 = fVar98;
			goto code_r0x0294d28c;
		case 7:
			pWStack_c8.__1__state = -1;
		code_r0x0294d28c:
			if ((pWStack_c8._g2_5__13._Broken_k__BackingField != false) || (fVar98 = UnityEngine_Time.get_time(), 1.0 <= fVar98 - pWStack_c8._t0_5__20)) {
				pIVar38 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
				UnityEngine_WaitForSeconds.ctor(pIVar38,0.25);
				pWStack_c8.__2__current = pIVar38;
				func_0x026009b8(&pWStack_c8.__2__current,pIVar38);
				iVar13 = 8;
			}
			else {
				pUVar26 =  func_0x02600c80(UnityEngine_WaitForFixedUpdate_TypeInfo);
				UnityEngine_WaitForFixedUpdate.ctor(pUVar26);
				pWStack_c8.__2__current = pUVar26;
				func_0x026009b8(&pWStack_c8.__2__current,pUVar26);
				iVar13 = 7;
			}
			break;
		case 8:
			pWStack_c8.__1__state = -1;
			if (pWStack_c8._kn_5__19 == null) {
				ThrowNullReferenceException(0,uVar57);
			}
			pUVar41 = UnityEngine_Component.get_transform(pWStack_c8._kn_5__19);
			UVar124 = UnityEngine_Transform.get_position(pUVar41);
			pUVar41 = UnityEngine_Component.get_transform(pWStack_c8._g2_5__13);
			UVar125 = UnityEngine_Transform.get_position(pUVar41);
			pWVar60 = pWStack_c8._g2_5__13;
			fVar98 = (pWStack_c8._n2_5__14).x;
			fVar113 = (pWStack_c8._n2_5__14).y;
			fVar116 = (pWStack_c8._n2_5__14).z;
			if (pWVar60._Broken_k__BackingField == false) {
		code_r0x0294c96c:
				bVar11 = false;
			}
			else {
				bVar11 = Wardraft_Maps_MapBreakables.TryGetRecord(__this_10.mb,pWVar60.id,&WStack_1e0);
				if (!bVar11) goto code_r0x0294c96c;
				bVar11 = WStack_1e0.cause == 2;
			}
			auStack_3a0._0_4_ = pWStack_c8._g2_5__13.id;
			pIVar38 = func_0x02600b74(int_TypeInfo,auStack_3a0);
			bVar10 = Wardraft_Maps_MapBreakables.TryGetRecord(__this_10.mb,pWStack_c8._g2_5__13.id,&WStack_210);
			pSVar40 = "D. a thrown knife (11 m/s) breaks pane {0} ({1}); the knife ended {2:F2} m past the pane (went on through)";
			pSVar51 = "intact";
			if (bVar10) {
				auStack_3a0 = (undefined1  [8])Wardraft_Maps_BreakCause_TypeInfo;
				uStack_390 = CONCAT71(uStack_390._1_7_,WStack_210.cause);
				uStack_398 = 0xffffffffffffffff;
				pSVar51 = System_Enum.ToString(auStack_3a0);
			}
			auStack_3a0._0_4_ = ((UVar124.y - UVar125.y) * -fVar113 - (UVar124.x - UVar125.x) * fVar98) - (UVar124.z - UVar125.z) * fVar116;
			pIVar44 = func_0x02600b74(float_TypeInfo,auStack_3a0);
			pSVar40 = System_String.Format(pSVar40,pIVar38,pSVar51,pIVar44);
			Wardraft_Dev_GlassSelfTest.Check(__this_10,bVar11,pSVar40,pIVar44);
			Wardraft_Network_Items_ItemNetwork.Despawn(pWStack_c8._net_5__17,pWStack_c8._k_5__18);
		code_r0x0294d61c:
			pWStack_c8._g2_5__13 = 0x0;
			func_0x026009b8(&pWStack_c8._g2_5__13,0);
			pWStack_c8._net_5__17 = 0x0;
			(pWStack_c8._n2_5__14).z = 0.0;
			(pWStack_c8._n2_5__14).x = 0.0;
			(pWStack_c8._n2_5__14).y = 0.0;
			func_0x026009b8(&pWStack_c8._net_5__17,0);
			pWStack_c8._k_5__18 = 0x0;
			func_0x026009b8(&pWStack_c8._k_5__18,0);
			pWStack_c8._kn_5__19 = 0x0;
			func_0x026009b8(&pWStack_c8._kn_5__19,0);
			pWVar60 = Wardraft_Dev_GlassSelfTest_<>c__DisplayClass27_0.<RunAll>g__Take_3(pWStack_c8.__8__1,method_01);
			pWStack_c8._g2_5__13 = pWVar60;
			func_0x026009b8();
			pUVar41 = UnityEngine_Component.get_transform(pWStack_c8._g2_5__13);
			UVar124 = UnityEngine_Transform.get_forward(pUVar41);
			pWVar31 = pWStack_c8._guard_5__2;
			(pWStack_c8._n2_5__14).x = UVar124.x;
			(pWStack_c8._n2_5__14).y = UVar124.y;
			(pWStack_c8._n2_5__14).z = UVar124.z;
			UnityEngine_Behaviour.set_enabled(pWVar31,false);
			pWStack_c8._right_5__21 = pWStack_c8._loco_5__3.rightHandTransform;
			func_0x026009b8();
			pUVar73 = func_0x02600adc(UnityEngine_Behaviour___TypeInfo,3);
			pUVar32 =  FUN_05461088(pWStack_c8._right_5__21,"XRController",0);
			if (pUVar32 == null) {
		code_r0x0294d780:
				pUVar32 = 0x0;
			}
			else {
				if ((byte)pUVar32.klass[0x130] < (byte)UnityEngine_Behaviour_TypeInfo[0x130]) goto code_r0x0294d780;
				if (*(UnityEngine_Behaviour_c **) (*(long *)(pUVar32.klass + 200) + (ulong)(byte)UnityEngine_Behaviour_TypeInfo[0x130] * 8 + -8) != UnityEngine_Behaviour_TypeInfo) {
					pUVar32 = 0x0;
				}
			}
			pUVar73[0] = pUVar32;
			func_0x026009b8();
			pUVar32 =  FUN_05461088(pWStack_c8._right_5__21,"QuestPoseMatch",0);
			if (pUVar32 == null) {
		code_r0x0294d830:
				pUVar32 = 0x0;
			}
			else {
				if ((byte)pUVar32.klass[0x130] < (byte)UnityEngine_Behaviour_TypeInfo[0x130]) goto code_r0x0294d830;
				if (*(UnityEngine_Behaviour_c **) (*(long *)(pUVar32.klass + 200) + (ulong)(byte)UnityEngine_Behaviour_TypeInfo[0x130] * 8 + -8) != UnityEngine_Behaviour_TypeInfo) {
					pUVar32 = 0x0;
				}
			}
			pUVar73[1] = pUVar32;
			func_0x026009b8();
			pUVar33 = pWStack_c8._loco_5__3.headCollider;
			pUVar32 = FUN_05461088(pUVar33,"TrackedPoseDriver",0);
			if (pUVar32 == null) {
		code_r0x0294d8ec:
				pUVar32 = 0x0;
			}
			else {
				if ((byte)pUVar32.klass[0x130] < (byte)UnityEngine_Behaviour_TypeInfo[0x130]) goto code_r0x0294d8ec;
				if (*(UnityEngine_Behaviour_c **) (*(long *)(pUVar32.klass + 200) + (ulong)(byte)UnityEngine_Behaviour_TypeInfo[0x130] * 8 + -8) != UnityEngine_Behaviour_TypeInfo) {
					pUVar32 = 0x0;
				}
			}
			pUVar73[2] = pUVar32;
			func_0x026009b8();
			pWStack_c8._tracking_5__22 = pUVar73;
			func_0x026009b8(&pWStack_c8._tracking_5__22,pUVar73);
			pUVar73 = pWStack_c8._tracking_5__22;
			uStack_154 = 0;
			uVar15 = (uint)pUVar73.Length;
			if (0 < (int)uVar15) {
				do {
					pUVar48 = pUVar73[(int)uStack_154];
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar11 = UnityEngine_Object.op_Inequality(pUVar48,null);
					if (bVar11) {
						UnityEngine_Behaviour.set_enabled(pUVar48,false);
					}
					uStack_154 = uStack_154 + 1;
					uVar15 = (uint)pUVar73.Length;
				} while ((int)uStack_154 < (int)uVar15);
			}
			UVar124 = UnityEngine_Transform.get_localPosition(pWStack_c8._right_5__21);
			pUVar41 = pWStack_c8._right_5__21;
			(pWStack_c8._n_5__11).x = UVar124.x;
			(pWStack_c8._n_5__11).y = UVar124.y;
			(pWStack_c8._n_5__11).z = UVar124.z;
			UVar128 = UnityEngine_Transform.get_localRotation(pUVar41);
			pWVar60 = pWStack_c8._g2_5__13;
			(pWStack_c8._keepRot_5__23).x = UVar128.x;
			(pWStack_c8._keepRot_5__23).y = UVar128.y;
			(pWStack_c8._keepRot_5__23).z = UVar128.z;
			(pWStack_c8._keepRot_5__23).w = UVar128.w;
			pUVar41 = UnityEngine_Component.get_transform(pWVar60);
			UVar124 = UnityEngine_Transform.get_position(pUVar41);
			uVar68._0_4_ = (pWStack_c8._n2_5__14).x;
			uVar68._4_4_ = (pWStack_c8._n2_5__14).y;
			fVar116 = (pWStack_c8._n2_5__14).z;
			uVar66 = uVar68;
			fVar98 = fVar116;
			fVar113 = (float)uVar68._4_4_;
			if (cRam0000000005e09137 == '\0') {
				func_0x02600a0c(&UnityEngine_Vector3_TypeInfo);
				cRam0000000005e09137 = '\x01';
				uVar66 = (ulong)(uint)(pWStack_c8._n2_5__14).x;
				fVar98 = (pWStack_c8._n2_5__14).z;
				fVar113 = (pWStack_c8._n2_5__14).y;
			}
			pGVar70 = pWStack_c8._loco_5__3;
			pUVar61 = UnityEngine_Vector3_TypeInfo.static_fields;
			uVar120 = (pUVar61.upVector).x;
			uVar121 = (pUVar61.upVector).y;
			fVar119 = (pUVar61.upVector).z;
			forward_00.x = (undefined4)uVar66;
			forward_00.y = fVar113;
			forward_00.z = fVar98;
			UVar128 = UnityEngine_Quaternion.LookRotation(forward_00);
			UVar125 = UnityEngine_Quaternion.Internal_ToEulerRad(UVar128);
			euler_00.y = UVar125.y * 57.29578;
			euler_00.x = UVar125.x * 57.29578;
			euler_00.z = UVar125.z * 57.29578;
			uVar105 = 0;
			uVar104 = 0;
			UVar125 = UnityEngine_Quaternion.Internal_MakePositive(euler_00);
			if ((Wardraft_Player_LocomotionTeleport_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UVar125.x,CONCAT44(uVar104,UVar125.y),CONCAT44(uVar105,UVar125.z));
			}
			uVar57 = NEON_fmov(0xbf400000,4);
			headPosition_01.x = UVar124.x + (float)(undefined4)uVar68 * (float)uVar57 + (float)uVar120 * 0.1;
			headPosition_01.z = UVar124.z + fVar116 * -0.75 + fVar119 * 0.1;
			headPosition_01.y = UVar124.y + (float)uVar68._4_4_ * (float)((ulong)uVar57 >> 0x20) + (float)uVar121 * 0.1;
			Wardraft_Player_LocomotionTeleport.TeleportHead(pGVar70,headPosition_01,UVar125.y);
			pWStack_c8.__2__current = 0x0;
			func_0x026009b8(&pWStack_c8.__2__current,0);
			iVar13 = 9;
			break;
		case 9:
			pWStack_c8.__2__current = 0x0;
			pWStack_c8.__1__state = -1;
			func_0x026009b8(&pWStack_c8.__2__current,0);
			iVar13 = 10;
			break;
		case 10:
			pWStack_c8._touched_5__24 = false;
			pWStack_c8.__1__state = -1;
			pWStack_c8._i_5__16 = 0;
		code_r0x0294c2d0:
			if (pWStack_c8._loco_5__3 == null) {
				ThrowNullReferenceException(uVar17,uVar57);
			}
			pUVar53 = pWStack_c8._loco_5__3.headCollider;
			if (pUVar53 == null) {
				ThrowNullReferenceException(0,uVar57);
			}
			__this_06 = pWStack_c8._right_5__21;
			pUVar41 = UnityEngine_Component.get_transform(pUVar53);
			UVar124 = UnityEngine_Transform.get_position(pUVar41);
			fVar113 = (float)pWStack_c8._i_5__16 / 12.0;
			uVar115 = (pWStack_c8._n2_5__14).x;
			uVar117 = (pWStack_c8._n2_5__14).y;
			fVar116 = (pWStack_c8._n2_5__14).z;
			fVar98 = fVar113 * 0.90000004 + 0.2;
			if (fVar113 < 0.0) {
				fVar98 = 0.2;
			}
			pUVar61 = UnityEngine_Vector3_TypeInfo.static_fields;
			uVar108 = (pUVar61.upVector).x;
			uVar109 = (pUVar61.upVector).y;
			value_00.x = UVar124.x + (float)uVar115 * fVar98 + (float)uVar108 * -0.1;
			value_00.z = UVar124.z + fVar116 * fVar98 + (pUVar61.upVector).z * -0.1;
			value_00.y = UVar124.y + (float)uVar117 * fVar98 + (float)uVar109 * -0.1;
			UnityEngine_Transform.set_position(__this_06,value_00);
			pWStack_c8.__2__current = 0x0;
			func_0x026009b8(&pWStack_c8.__2__current,0);
			iVar13 = 0xb;
			break;
		case 0xb:
			pWStack_c8.__1__state = -1;
			if (pWStack_c8._loco_5__3 == null) {
				ThrowNullReferenceException(uVar17,uVar57);
			}
			uStack_154 = pWStack_c8._i_5__16;
			bVar11 = (bool)(pWStack_c8._loco_5__3.wasRightHandTouching | pWStack_c8._touched_5__24);
			pWStack_c8._touched_5__24 = bVar11;
			pWStack_c8._i_5__16 = uStack_154 + 1;
			if ((int)(uStack_154 + 1) < 0xd) goto code_r0x0294c2d0;
			pWVar60 = pWStack_c8._g2_5__13;
			if (pWVar60 == null) {
				ThrowNullReferenceException(uVar17,uVar57);
			}
			bVar10 = pWVar60._Broken_k__BackingField;
			auStack_3a0._0_4_ = pWVar60.id;
			pIVar38 = func_0x02600b74(int_TypeInfo,auStack_3a0);
			pSStack_c0 =  CONCAT71(pSStack_c0._1_7_,pWStack_c8._touched_5__24);
			pIVar44 = func_0x02600b74(bool_TypeInfo,&pSStack_c0);
			fStack_304 = (float)(CONCAT31(fStack_304._1_3_,pWStack_c8._g2_5__13._Broken_k__BackingField) ^ 1);
			pIVar45 = func_0x02600b74(bool_TypeInfo,&fStack_304);
			pSVar40 = System_String.Format("F. a punch (hand driven 0.9 m into pane {0} in 12 frames): the hand TOUCHED it like a wall ({1}), intact ({2})",pIVar38,pIVar44,pIVar45);
			Wardraft_Dev_GlassSelfTest.Check(__this_10,(bVar11 & (bVar10 ^ 0xffU)) != 0,pSVar40,pIVar45);
			UnityEngine_Transform.set_localPosition(pWStack_c8._right_5__21,pWStack_c8._n_5__11);
			UnityEngine_Transform.set_localRotation(pWStack_c8._right_5__21,pWStack_c8._keepRot_5__23);
			pGVar70 = pWStack_c8._loco_5__3;
			pUVar41 = UnityEngine_Component.get_transform(pWStack_c8._g2_5__13);
			UVar124 = UnityEngine_Transform.get_position(pUVar41);
			fVar98 = (pWStack_c8._n2_5__14).x;
			fVar113 = (pWStack_c8._n2_5__14).y;
			fVar116 = (pWStack_c8._n2_5__14).z;
			UVar128 = UnityEngine_Quaternion.LookRotation(pWStack_c8._n2_5__14);
			UVar125 = UnityEngine_Quaternion.Internal_ToEulerRad(UVar128);
			euler.y = UVar125.y * 57.29578;
			euler.x = UVar125.x * 57.29578;
			euler.z = UVar125.z * 57.29578;
			uVar105 = 0;
			uVar104 = 0;
			UVar125 = UnityEngine_Quaternion.Internal_MakePositive(euler);
			if ((Wardraft_Player_LocomotionTeleport_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UVar125.x,CONCAT44(uVar104,UVar125.y),CONCAT44(uVar105,UVar125.z));
			}
			headPosition.x = UVar124.x - fVar98 * 1.2;
			headPosition.y = UVar124.y - fVar113 * 1.2;
			headPosition.z = UVar124.z - fVar116 * 1.2;
			Wardraft_Player_LocomotionTeleport.TeleportHead(pGVar70,headPosition,UVar125.y);
			pWStack_c8.__2__current = 0x0;
			func_0x026009b8(&pWStack_c8.__2__current,0);
			iVar13 = 0xc;
			break;
		case 0xc:
			pWStack_c8.__1__state = -1;
			if (pWStack_c8._loco_5__3 == null) {
				ThrowNullReferenceException(0,uVar57);
			}
			pUVar23 =  UnityEngine_Component.GetComponent<object>(pWStack_c8._loco_5__3,  Method_UnityEngine_Component_GetComponent<Rigidbody>__);
			pWStack_c8._rb_5__25 = pUVar23;
			func_0x026009b8(&pWStack_c8._rb_5__25);
			pWStack_c8._i_5__16 = 0;
			uVar57 = extraout_x1;
		code_r0x0294bfdc:
			if (pWStack_c8._rb_5__25 == null) {
				ThrowNullReferenceException(0,uVar57);
			}
			value.z = (pWStack_c8._n2_5__14).z * 7.0;
			value.y = (pWStack_c8._n2_5__14).y * 7.0;
			value.x = (pWStack_c8._n2_5__14).x * 7.0;
			UnityEngine_Rigidbody.set_velocity(pWStack_c8._rb_5__25,value);
		code_r0x0294c004:
			pUVar26 =  func_0x02600c80(UnityEngine_WaitForFixedUpdate_TypeInfo);
			UnityEngine_WaitForFixedUpdate.ctor(pUVar26);
			pWStack_c8.__2__current = pUVar26;
			func_0x026009b8(&pWStack_c8.__2__current,pUVar26);
			iVar13 = 0xd;
			break;
		case 0xd:
			uStack_154 = pWStack_c8._i_5__16;
			pWStack_c8.__1__state = -1;
			iVar13 = uStack_154 + 1;
			pWStack_c8._i_5__16 = iVar13;
			if (iVar13 < 0x19) {
				if (iVar13 < 3) goto code_r0x0294bfdc;
				goto code_r0x0294c004;
			}
			if (pWStack_c8._loco_5__3 == null) {
				ThrowNullReferenceException(uVar17,uVar57);
			}
			pUVar53 = pWStack_c8._loco_5__3.headCollider;
			if (pUVar53 == null) {
				ThrowNullReferenceException(0,uVar57);
			}
			pUVar41 = UnityEngine_Component.get_transform(pUVar53);
			UVar124 = UnityEngine_Transform.get_position(pUVar41);
			pUVar41 = UnityEngine_Component.get_transform(pWStack_c8._g2_5__13);
			UVar125 = UnityEngine_Transform.get_position(pUVar41);
			pWVar60 = pWStack_c8._g2_5__13;
			bVar11 = pWVar60._Broken_k__BackingField;
			fVar98 = (UVar124.z - UVar125.z) * (pWStack_c8._n2_5__14).z + (UVar124.x - UVar125.x) * (pWStack_c8._n2_5__14).x + (UVar124.y - UVar125.y) * (pWStack_c8._n2_5__14).y;
			auStack_3a0._0_4_ = pWVar60.id;
			pIVar38 = func_0x02600b74(int_TypeInfo,auStack_3a0);
			pSStack_c0 = CONCAT44(pSStack_c0._4_4_,fVar98);
			pIVar44 = func_0x02600b74(float_TypeInfo,&pSStack_c0);
			pMVar58 = 0x0;
			pSVar40 = System_String.Format("F. the body flung into pane {0} at 7 m/s: intact, the head stayed inside ({1:F2} m from the glass)",pIVar38,pIVar44);
			Wardraft_Dev_GlassSelfTest.Check(__this_10,fVar98 < 0.0 && bVar11 == false,pSVar40,pMVar58);
			pUVar73 = pWStack_c8._tracking_5__22;
			uStack_154 = 0;
			uVar15 = (uint)pUVar73.Length;
			if (0 < (int)uVar15) {
				do {
					pUVar48 = pUVar73[(int)uStack_154];
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar11 = UnityEngine_Object.op_Inequality(pUVar48,null);
					if (bVar11) {
						UnityEngine_Behaviour.set_enabled(pUVar48,true);
					}
					uStack_154 = uStack_154 + 1;
					uVar15 = (uint)pUVar73.Length;
				} while ((int)uStack_154 < (int)uVar15);
			}
			pSVar22 =  func_0x02600c80(System_Collections_Generic_List<Vector3>_TypeInfo);
			System_Collections_Generic_List<Vector3>.ctor(pSVar22,Method_System_Collections_Generic_List<Vector3>__ctor__);
			if ((Wardraft_Combat_SpawnPoint_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			x = Wardraft_Combat_SpawnPoint.PickFarthest(pSVar22,1);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar11 = UnityEngine_Object.op_Inequality(x,null);
			if (bVar11) {
				pGVar70 = pWStack_c8._loco_5__3;
				pUVar41 = UnityEngine_Component.get_transform(x);
				UVar124 = UnityEngine_Transform.get_position(pUVar41);
				pUVar61 = UnityEngine_Vector3_TypeInfo.static_fields;
				fVar116 = (pUVar61.upVector).x;
				fVar113 = (pUVar61.upVector).y;
				fVar98 = (pUVar61.upVector).z;
				if ((Wardraft_Player_LocomotionTeleport_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				headPosition_00.x = UVar124.x + fVar116 * 1.6;
				headPosition_00.y = UVar124.y + fVar113 * 1.6;
				headPosition_00.z = UVar124.z + fVar98 * 1.6;
				Wardraft_Player_LocomotionTeleport.TeleportHead(pGVar70,headPosition_00,0.0);
			}
			UnityEngine_Behaviour.set_enabled(pWStack_c8._guard_5__2,true);
			pWStack_c8._net_5__17 = Wardraft_Network_Items_ItemNetwork._Main_k__BackingField;
			func_0x026009b8();
			pWVar69 = pWStack_c8._net_5__17;
			pUVar41 = UnityEngine_Component.get_transform(pWStack_c8._g2_5__13);
			UVar124 = UnityEngine_Transform.get_position(pUVar41);
			fVar98 = (pWStack_c8._n2_5__14).x;
			fVar116 = (pWStack_c8._n2_5__14).y;
			fVar113 = (pWStack_c8._n2_5__14).z;
			pUVar61 = UnityEngine_Vector3_TypeInfo.static_fields;
			fVar119 = (pUVar61.upVector).x;
			fVar122 = (pUVar61.upVector).y;
			fVar112 = (pUVar61.upVector).z;
			pSStack_b8 = 0x0;
			pSStack_c0 = 0x0;
			uStack_b0 = 0;
			uStack_398 = 0x0;
			uStack_390 = 0x0;
			auStack_3a0 = (undefined1  [8])0x0;
			WStack_370.insertMag = 0x0;
			WStack_370.holdStill = false;
			WStack_370._1_3_ = 0;
			WStack_370.tag = 0;
			WStack_370.chambered = false;
			WStack_370._17_3_ = 0;
			WStack_370.rounds = -1;
			position.x = UVar124.x + fVar98 + fVar98 + fVar119 * 3.0;
			position.y = UVar124.y + fVar116 + fVar116 + fVar122 * 3.0;
			position.z = UVar124.z + fVar113 + fVar113 + fVar112 * 3.0;
			WStack_370.grabWith = 0x0;
			WStack_370.exactPose = false;
			WStack_370._25_7_ = 0;
			WStack_370.reserve = 0;
			WStack_370._44_4_ = 0;
			pWVar71 = Wardraft_Network_Items_ItemNetwork.Spawn(pWVar69,"Glock",position, UnityEngine_Quaternion.identityQuaternion, &WStack_370);
			pWStack_c8._k_5__18 = pWVar71;
			func_0x026009b8();
			pWStack_c8.__2__current = 0x0;
			func_0x026009b8(&pWStack_c8.__2__current,0);
			iVar13 = 0xe;
			break;
		case 0xe:
			pWStack_c8.__2__current = 0x0;
			pWStack_c8.__1__state = -1;
			func_0x026009b8(&pWStack_c8.__2__current,0);
			iVar13 = 0xf;
			break;
		case 0xf:
			pWStack_c8.__1__state = -1;
			pWVar71 = pWStack_c8._k_5__18;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar11 = UnityEngine_Object.op_Inequality(pWVar71,null);
			if (!bVar11) {
				Wardraft_Dev_GlassSelfTest.Check(__this_10,false,"F. could not spawn a Glock",in_x3);
				goto code_r0x0294ce9c;
			}
			pUVar23 =  UnityEngine_Component.GetComponent<object>(pWStack_c8._k_5__18,  Method_UnityEngine_Component_GetComponent<Rigidbody>__);
			UnityEngine_Rigidbody.set_isKinematic(pUVar23,false);
			pUVar41 = UnityEngine_Component.get_transform(pWStack_c8._g2_5__13);
			UVar124 = UnityEngine_Transform.get_position(pUVar41);
			UVar127.x = UVar124.x + (pWStack_c8._n2_5__14).x * 1.2;
			UVar127.y = UVar124.y + (pWStack_c8._n2_5__14).y * 1.2;
			UVar127.z = UVar124.z + (pWStack_c8._n2_5__14).z * 1.2;
			UnityEngine_Rigidbody.set_position(pUVar23,UVar127);
			pUVar41 = UnityEngine_Component.get_transform(pWStack_c8._k_5__18);
			UVar124 = UnityEngine_Rigidbody.get_position(pUVar23);
			UnityEngine_Transform.set_position(pUVar41,UVar124);
			UVar124.x = (pWStack_c8._n2_5__14).x * -12.0;
			UVar124.y = (pWStack_c8._n2_5__14).y * -12.0;
			UVar124.z = (pWStack_c8._n2_5__14).z * -12.0;
			UnityEngine_Rigidbody.set_velocity(pUVar23,UVar124);
			pIVar38 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
			UnityEngine_WaitForSeconds.ctor(pIVar38,0.6);
			pWStack_c8.__2__current = pIVar38;
			func_0x026009b8(&pWStack_c8.__2__current,pIVar38);
			iVar13 = 0x10;
			break;
		case 0x10:
			pWStack_c8.__1__state = -1;
			if (pWStack_c8._k_5__18 == null) {
				ThrowNullReferenceException(0,uVar57);
			}
			pUVar41 = UnityEngine_Component.get_transform(pWStack_c8._k_5__18);
			UVar124 = UnityEngine_Transform.get_position(pUVar41);
			pUVar41 = UnityEngine_Component.get_transform(pWStack_c8._g2_5__13);
			UVar125 = UnityEngine_Transform.get_position(pUVar41);
			pWVar60 = pWStack_c8._g2_5__13;
			bVar11 = pWVar60._Broken_k__BackingField;
			fVar98 = ((UVar124.y - UVar125.y) * -(pWStack_c8._n2_5__14).y - (UVar124.x - UVar125.x) * (pWStack_c8._n2_5__14).x) - (UVar124.z - UVar125.z) * (pWStack_c8._n2_5__14).z;
			auStack_3a0._0_4_ = pWVar60.id;
			pIVar38 = func_0x02600b74(int_TypeInfo,auStack_3a0);
			pSStack_c0 = CONCAT44(pSStack_c0._4_4_,fVar98);
			pIVar44 = func_0x02600b74(float_TypeInfo,&pSStack_c0);
			pMVar58 = 0x0;
			pSVar40 = System_String.Format("F. a gun thrown at pane {0} at 12 m/s bounces off ({1:F2} m: still outside), intact",pIVar38,pIVar44);
			Wardraft_Dev_GlassSelfTest.Check(__this_10,fVar98 < 0.0 && bVar11 == false,pSVar40,pMVar58);
			Wardraft_Network_Items_ItemNetwork.Despawn(pWStack_c8._net_5__17,pWStack_c8._k_5__18);
		code_r0x0294ce9c:
			pWStack_c8._g2_5__13 = 0x0;
			func_0x026009b8(&pWStack_c8._g2_5__13,0);
			pWStack_c8._right_5__21 = 0x0;
			(pWStack_c8._n2_5__14).z = 0.0;
			(pWStack_c8._n2_5__14).x = 0.0;
			(pWStack_c8._n2_5__14).y = 0.0;
			func_0x026009b8(&pWStack_c8._right_5__21,0);
			pWStack_c8._tracking_5__22 = 0x0;
			func_0x026009b8(&pWStack_c8._tracking_5__22,0);
			(pWStack_c8._n_5__11).z = 0.0;
			(pWStack_c8._n_5__11).x = 0.0;
			(pWStack_c8._n_5__11).y = 0.0;
			(pWStack_c8._keepRot_5__23).x = 0.0;
			(pWStack_c8._keepRot_5__23).y = 0.0;
			(pWStack_c8._keepRot_5__23).z = 0.0;
			(pWStack_c8._keepRot_5__23).w = 0.0;
			pWStack_c8._rb_5__25 = 0x0;
			func_0x026009b8(&pWStack_c8._rb_5__25,0);
			pWStack_c8._net_5__17 = 0x0;
			func_0x026009b8(&pWStack_c8._net_5__17,0);
			pWStack_c8._k_5__18 = 0x0;
			func_0x026009b8(&pWStack_c8._k_5__18,0);
			pWVar49 = Wardraft_Maps_GlassSettings.Get();
			fVar98 = pWVar49.maxFallSeconds;
			pIVar38 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
			UnityEngine_WaitForSeconds.ctor(pIVar38,fVar98 + 0.5);
			pWStack_c8.__2__current = pIVar38;
			func_0x026009b8(&pWStack_c8.__2__current,pIVar38);
			iVar13 = 0x11;
			break;
		case 0x11:
			pWStack_c8.__1__state = -1;
			pWVar83 = pWStack_c8._panes_5__4;
			if ((Wardraft_Dev_GlassSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Dev_GlassSelfTest_<>c_TypeInfo);
			}
			pWVar9 = pWStack_c8;
			pSVar89 = Wardraft_Dev_GlassSelfTest_<>c.__9__27_4;
			if (pSVar89 == null) {
				if ((Wardraft_Dev_GlassSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Dev_GlassSelfTest_<>c_TypeInfo);
				}
				pWVar91 = Wardraft_Dev_GlassSelfTest_<>c.__9;
				pSVar89 =  func_0x02600c80(System_Func<BreakableGlass,_bool>_TypeInfo);
				System_Func<object,_bool>.ctor(pSVar89,pWVar91, (longlong)Method_Wardraft_Dev_GlassSelfTest_<>c_<RunAll>b__27_4__, 0x0);
				ppSVar24 = &Wardraft_Dev_GlassSelfTest_<>c.__9__27_4;
				*ppSVar24 = pSVar89;
				func_0x026009b8(ppSVar24,pSVar89);
			}
			pSVar43 = System_Linq_Enumerable.Where<object>(pWVar83, pSVar89, Method_System_Linq_Enumerable_Where<BreakableGlass>__);
			pSVar84 =  System_Linq_Enumerable.ToList<object>(pSVar43, Method_System_Linq_Enumerable_ToList<BreakableGlass>__);
			ppSVar72 = &pWVar9._made_5__6;
			*ppSVar72 = pSVar84;
			func_0x026009b8(ppSVar72);
			pSVar84 = pWStack_c8._made_5__6;
			if ((Wardraft_Dev_GlassSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Dev_GlassSelfTest_<>c_TypeInfo);
			}
			pSVar80 = Wardraft_Dev_GlassSelfTest_<>c.__9__27_5;
			if (pSVar80 == null) {
				if ((Wardraft_Dev_GlassSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Dev_GlassSelfTest_<>c_TypeInfo);
				}
				pWVar91 = Wardraft_Dev_GlassSelfTest_<>c.__9;
				pSVar80 =  func_0x02600c80(System_Func<BreakableGlass,_int>_TypeInfo);
				System_Func<object,_int>.ctor(pSVar80,pWVar91, (longlong)Method_Wardraft_Dev_GlassSelfTest_<>c_<RunAll>b__27_5__, 0x0);
				ppSVar25 = &Wardraft_Dev_GlassSelfTest_<>c.__9__27_5;
				*ppSVar25 = pSVar80;
				func_0x026009b8(ppSVar25,pSVar80);
			}
			uVar57 = FUN_03177aec(pSVar84,pSVar80, Method_System_Linq_Enumerable_Select<BreakableGlass,_int>__);
			values =  FUN_03181ab8(uVar57,Method_System_Linq_Enumerable_ToList<int>__);
			if (*(int *)(values + 0x18) < 3) {
				bVar11 = false;
			}
			else {
				if ((Wardraft_Dev_GlassSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				__this_07 = Wardraft_Dev_GlassSelfTest_<>c.__9__27_6;
				if (__this_07 == null) {
					if ((Wardraft_Dev_GlassSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pWVar91 = Wardraft_Dev_GlassSelfTest_<>c.__9;
					__this_07 = func_0x02600c80(System_Func<int,_bool>_TypeInfo);
					System_Func<int,_bool>.ctor(__this_07,pWVar91, (longlong)Method_Wardraft_Dev_GlassSelfTest_<>c_<RunAll>b__27_6__, 0x0);
					ppSVar30 = &Wardraft_Dev_GlassSelfTest_<>c.__9__27_6;
					*ppSVar30 = __this_07;
					func_0x026009b8(ppSVar30,__this_07);
				}
				bVar12 = FUN_0314ecb0(values,__this_07,Method_System_Linq_Enumerable_All<int>__);
				bVar11 = (bool)(bVar12 & 1);
			}
			pSVar40 = System_String.Join<int>(", ",values, Method_System_String_Join<int>__);
			pMVar58 = 0x0;
			pSVar40 = System_String.Concat("G. pieces per pane: ",pSVar40," (14-32 each, varied sizes)");
			Wardraft_Dev_GlassSelfTest.Check(__this_10,bVar11,pSVar40,pMVar58);
			pSVar84 = pWStack_c8._made_5__6;
			if ((Wardraft_Dev_GlassSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Dev_GlassSelfTest_<>c_TypeInfo);
			}
			pWVar9 = pWStack_c8;
			pSVar80 = Wardraft_Dev_GlassSelfTest_<>c.__9__27_7;
			if (pSVar80 == null) {
				if ((Wardraft_Dev_GlassSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Dev_GlassSelfTest_<>c_TypeInfo);
				}
				pWVar91 = Wardraft_Dev_GlassSelfTest_<>c.__9;
				pSVar80 =  func_0x02600c80(System_Func<BreakableGlass,_int>_TypeInfo);
				System_Func<object,_int>.ctor(pSVar80,pWVar91, (longlong)Method_Wardraft_Dev_GlassSelfTest_<>c_<RunAll>b__27_7__, 0x0);
				ppSVar25 = &Wardraft_Dev_GlassSelfTest_<>c.__9__27_7;
				*ppSVar25 = pSVar80;
				func_0x026009b8(ppSVar25,pSVar80);
			}
			iVar13 = FUN_0317eab8(pSVar84,pSVar80,Method_System_Linq_Enumerable_Sum<BreakableGlass>__);
			pWVar9._steps0_5__7 = iVar13;
			pIVar38 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
			UnityEngine_WaitForSeconds.ctor(pIVar38,1.0);
			pWStack_c8.__2__current = pIVar38;
			func_0x026009b8(&pWStack_c8.__2__current,pIVar38);
			iVar13 = 0x12;
			break;
		case 0x12:
			pWStack_c8.__1__state = -1;
			pSVar84 = pWStack_c8._made_5__6;
			if ((Wardraft_Dev_GlassSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Dev_GlassSelfTest_<>c_TypeInfo);
			}
			pSVar80 = Wardraft_Dev_GlassSelfTest_<>c.__9__27_8;
			if (pSVar80 == null) {
				if ((Wardraft_Dev_GlassSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Dev_GlassSelfTest_<>c_TypeInfo);
				}
				pWVar91 = Wardraft_Dev_GlassSelfTest_<>c.__9;
				pSVar80 =  func_0x02600c80(System_Func<BreakableGlass,_int>_TypeInfo);
				in_x3 = 0x0;
				System_Func<object,_int>.ctor(pSVar80,pWVar91, (longlong)Method_Wardraft_Dev_GlassSelfTest_<>c_<RunAll>b__27_8__, 0x0);
				ppSVar25 = &Wardraft_Dev_GlassSelfTest_<>c.__9__27_8;
				*ppSVar25 = pSVar80;
				func_0x026009b8(ppSVar25,pSVar80);
			}
			iVar13 = FUN_0317eab8(pSVar84,pSVar80,Method_System_Linq_Enumerable_Sum<BreakableGlass>__);
			pSVar84 = pWStack_c8._made_5__6;
			if ((Wardraft_Dev_GlassSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Dev_GlassSelfTest_<>c_TypeInfo);
			}
			pSVar89 = Wardraft_Dev_GlassSelfTest_<>c.__9__27_9;
			if (pSVar89 == null) {
				if ((Wardraft_Dev_GlassSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Dev_GlassSelfTest_<>c_TypeInfo);
				}
				pWVar91 = Wardraft_Dev_GlassSelfTest_<>c.__9;
				pSVar89 =  func_0x02600c80(System_Func<BreakableGlass,_bool>_TypeInfo);
				in_x3 = 0x0;
				System_Func<object,_bool>.ctor(pSVar89,pWVar91, (longlong)Method_Wardraft_Dev_GlassSelfTest_<>c_<RunAll>b__27_9__, 0x0);
				ppSVar24 = &Wardraft_Dev_GlassSelfTest_<>c.__9__27_9;
				*ppSVar24 = pSVar89;
				func_0x026009b8(ppSVar24,pSVar89);
			}
			bVar11 = System_Linq_Enumerable.All<object>(pSVar84, pSVar89, Method_System_Linq_Enumerable_All<BreakableGlass>__);
			iVar14 = Wardraft_Maps_MapBreakables.get_FallingWindows(__this_10.mb);
			if (iVar14 == 0) {
				if (__this_10.mb._ActiveShards_k__BackingField != 0) goto code_r0x0294c214;
				bVar10 = iVar13 == pWStack_c8._steps0_5__7;
			}
			else {
		code_r0x0294c214:
				bVar10 = false;
			}
			if ((bVar11 & bVar10) == 0) {
				bVar10 = false;
			}
			else {
				pSVar84 = pWStack_c8._made_5__6;
				if ((Wardraft_Dev_GlassSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Dev_GlassSelfTest_<>c_TypeInfo);
				}
				pSVar89 = Wardraft_Dev_GlassSelfTest_<>c.__9__27_10;
				if (pSVar89 == null) {
					if ((Wardraft_Dev_GlassSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(Wardraft_Dev_GlassSelfTest_<>c_TypeInfo);
					}
					pWVar91 = Wardraft_Dev_GlassSelfTest_<>c.__9;
					pSVar89 =  func_0x02600c80(System_Func<BreakableGlass,_bool>_TypeInfo);
					in_x3 = 0x0;
					System_Func<object,_bool>.ctor(pSVar89,pWVar91, (longlong)Method_Wardraft_Dev_GlassSelfTest_<>c_<RunAll>b__27_10__, 0x0);
					ppSVar24 = &Wardraft_Dev_GlassSelfTest_<>c.__9__27_10;
					*ppSVar24 = pSVar89;
					func_0x026009b8(ppSVar24,pSVar89);
				}
				bVar10 = System_Linq_Enumerable.All<object>(pSVar84, pSVar89, Method_System_Linq_Enumerable_All<BreakableGlass>__);
			}
			pSVar37 = func_0x02600adc(object___TypeInfo,4);
			iVar14 = Wardraft_Maps_MapBreakables.get_FallingWindows(__this_10.mb);
			pSStack_c0 = CONCAT44(pSStack_c0._4_4_,iVar14);
			pIVar38 = func_0x02600b74(int_TypeInfo,&pSStack_c0);
			if ((pIVar38 != null) && (lVar39 = func_0x02600b70(pIVar38,(((pSVar37.obj).klass)._1).element_class), lVar39 == 0))
			{
				uVar57 = func_0x02600cac();
				FUN_02600b5c(uVar57,0);
			}
			pSVar37[0] = pIVar38;
			func_0x026009b8(pSVar37.m_Items,pIVar38);
			fStack_304 = (float)__this_10.mb._ActiveShards_k__BackingField;
			pIVar38 = func_0x02600b74(int_TypeInfo,&fStack_304);
			if ((pIVar38 != null) && (lVar39 = func_0x02600b70(pIVar38,(((pSVar37.obj).klass)._1).element_class), lVar39 == 0))
			{
				uVar57 = func_0x02600cac();
				FUN_02600b5c(uVar57,0);
			}
			pSVar37[1] = pIVar38;
			func_0x026009b8(pSVar37.m_Items + 1,pIVar38);
			fStack_374 = (float)(iVar13 - pWStack_c8._steps0_5__7);
			pIVar38 = func_0x02600b74(int_TypeInfo,&fStack_374);
			if ((pIVar38 != null) && (lVar39 = func_0x02600b70(pIVar38,(((pSVar37.obj).klass)._1).element_class), lVar39 == 0))
			{
				uVar57 = func_0x02600cac();
				FUN_02600b5c(uVar57,0);
			}
			pSVar37[2] = pIVar38;
			func_0x026009b8(pSVar37.m_Items + 2,pIVar38);
			uStack_3a4 = CONCAT31(uStack_3a4._1_3_,~bVar11) & 0xffffff01;
			pIVar38 = func_0x02600b74(bool_TypeInfo,&uStack_3a4);
			if ((pIVar38 != null) && (lVar39 = func_0x02600b70(pIVar38,(((pSVar37.obj).klass)._1).element_class), lVar39 == 0))
			{
				uVar57 = func_0x02600cac();
				FUN_02600b5c(uVar57,0);
			}
			pSVar37[3] = pIVar38;
			func_0x026009b8(pSVar37.m_Items + 3,pIVar38);
			pSVar40 = System_String.Format("G. every piece settled and FROZEN: falling windows {0}, active pieces {1}, simulation steps in the last second {2}, colliders / rigidbodies on pieces: {3}",pSVar37);
			Wardraft_Dev_GlassSelfTest.Check(__this_10,bVar10,pSVar40,in_x3);
			System_Collections_Generic_List<object>.GetEnumerator(auStack_3a0, pWStack_c8._made_5__6,  Method_System_Collections_Generic_List<BreakableGlass>_GetEnumerator__);
			fVar119 = 0.0;
			fStack_4c0 = 9.0;
			iStack_4c8 = 0;
			fStack_494 = 0.0;
			iVar14 = 0;
			iVar13 = 0;
			fStack_4bc = 0.0;
			pSStack_228 = uStack_398;
			auStack_230 = auStack_3a0;
			fVar113 = 0.0;
			fVar116 = 0.0;
			fVar98 = 0.0;
			fStack_4b8 = 0.15;
			pUStack_220 = uStack_390;
			while (bVar11 = System_Collections_Generic_List_Enumerator<object>.MoveNext(auStack_230,  Method_System_Collections_Generic_List_Enumerator<BreakableGlass>_MoveNext__), pUVar53 = pUStack_220, bVar11) {
				pSVar34 = Wardraft_Maps_GlassShards.get_Rests(pUStack_220[3].m_CachedPtr);
				lVar39 = FUN_03181944(pSVar34, Method_System_Linq_Enumerable_ToList<ValueTuple<Vector3,_Vector3,_Vector3,_bool>>__);
				pUVar41 = UnityEngine_Component.get_transform(pUVar53);
				UVar124 = UnityEngine_Transform.get_forward(pUVar41);
				if (0 < *(int *)(lVar39 + 0x18)) {
					iVar92 = 0;
					do {
						FUN_035b1eec(auStack_3a0,lVar39,iVar92, Method_System_Collections_Generic_List<ValueTuple<Vector3,_Vector3,_Vector3,_bool>>_get_Item__);
						bVar12 = bStack_37c;
						fVar8 = fStack_380;
						fVar7 = fStack_384;
						fVar6 = fStack_388;
						uVar104 = auStack_3a0._0_4_;
						uVar105 = auStack_3a0._4_4_;
						fVar122 = (float)uStack_398;
						fVar112 = uStack_398._4_4_;
						fVar100 = (float)uStack_390;
						fVar118 = uStack_390._4_4_;
						fVar98 = (float)((int)fVar98 + 1);
						if ((System_Math_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						fVar99 = SQRT((fVar118 * fVar118 + fVar112 * fVar112 + fVar100 * fVar100) * (fVar8 * fVar8 + fVar6 * fVar6 + fVar7 * fVar7));
						fVar103 = 0.0;
						if (1e-15 <= fVar99) {
							fVar99 = (fVar118 * fVar8 + fVar112 * fVar6 + fVar100 * fVar7) / fVar99;
							if (fVar99 < -1.0) {
								fVar99 = -1.0;
							}
							if ((System_Math_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							dVar101 = (double)FUN_05699c10((double)fVar99);
							fVar103 = (float)dVar101 * 57.29578;
						}
						if (180.0 - fVar103 <= fVar103) {
							fVar103 = 180.0 - fVar103;
						}
						if (fVar119 <= fVar103) {
							fVar119 = fVar103;
						}
						fVar116 = (float)((int)fVar116 + (uint)(fVar103 < 1.0));
						pUVar41 = UnityEngine_Component.get_transform(pUVar53);
						UVar125 = UnityEngine_Transform.get_position(pUVar41);
						x_01 = pUVar53[2].klass;
						fVar112 = UVar124.z * (fVar122 - UVar125.z) + UVar124.x * ((float)uVar104 - UVar125.x) + UVar124.y * ((float)uVar105 - UVar125.y);
						iVar13 = iVar13 + (uint)(0.0 < fVar112);
						iVar14 = iVar14 + (uint)(fVar112 <= 0.0);
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar11 = UnityEngine_Object.op_Inequality(x_01,null);
						fVar100 = fStack_4b8;
						if (bVar11) {
							fVar100 = *(float *)&((pUVar53[2].klass)._1).byval_arg.field_0xc * 0.5;
						}
						fStack_494 = (float)((int)fStack_494 + (uint)(ABS(fVar112) - fVar100 < 1.3));
						if ((bVar12 & 1) != 0) {
							pUVar61 = UnityEngine_Vector3_TypeInfo.static_fields;
							fVar118 = (pUVar61.upVector).x;
							fVar112 = (pUVar61.upVector).y;
							fVar100 = (pUVar61.upVector).z;
							if (cRam0000000005e09130 == '\0') {
								func_0x02600a0c(&UnityEngine_Vector3_TypeInfo);
								cRam0000000005e09130 = '\x01';
								pUVar61 = UnityEngine_Vector3_TypeInfo.static_fields;
							}
							UVar125 = pUVar61.downVector;
							if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							UVar126.x = (float)uVar104 + fVar118 * 0.3;
							UVar126.y = (float)uVar105 + fVar112 * 0.3;
							UVar126.z = fVar122 + fVar100 * 0.3;
							bVar11 = UnityEngine_Physics.Raycast(UVar126,UVar125,&UStack_260,1.0,1,1);
							if (bVar11) {
								fStack_4bc = (float)((int)fStack_4bc + 1);
								UVar125 = UnityEngine_RaycastHit.get_point(&UStack_260);
								fVar112 = (float)uVar105 - UVar125.y;
								if (fVar112 <= fStack_4c0) {
									fStack_4c0 = fVar112;
								}
								if (fVar112 < 0.0015) {
									iStack_4c8 = iStack_4c8 + 1;
								}
							}
						}
						if (iVar92 != 0) {
							iVar94 = 0;
							do {
								FUN_035b1eec(auStack_3a0,lVar39,iVar94, Method_System_Collections_Generic_List<ValueTuple<Vector3,_Vector3,_Vector3,_bool>>_get_Item__);
								if (((float)auStack_3a0._0_4_ - (float)uVar104) * ((float)auStack_3a0._0_4_ - (float)uVar104) + ((float)auStack_3a0._4_4_ - (float)uVar105) * ((float)auStack_3a0._4_4_ - (float)uVar105) + ((float)uStack_398 - fVar122) * ((float)uStack_398 - fVar122) < 0.0004) {
									FUN_035b1eec(auStack_3a0,lVar39,iVar94, Method_System_Collections_Generic_List<ValueTuple<Vector3,_Vector3,_Vector3,_bool>>_get_Item__);
									if (ABS((float)auStack_3a0._4_4_ - (float)uVar105) < 0.0003) {
										fVar113 = (float)((int)fVar113 + 1);
									}
								}
								iVar94 = iVar94 + 1;
							} while (iVar92 != iVar94);
						}
						iVar92 = iVar92 + 1;
					} while (iVar92 < *(int *)(lVar39 + 0x18));
				}
			}
			System_Collections_Generic_List_Enumerator<object>.Dispose(auStack_230,  Method_System_Collections_Generic_List_Enumerator<BreakableGlass>_Dispose__);
			bVar11 = false;
			if ((0x1e < (int)fVar98) && (fVar116 == fVar98)) {
				bVar11 = (float)(int)fVar116 * 0.95 <= (float)(int)fStack_4bc;
			}
			auStack_3a0._0_4_ = fVar98;
			pIVar38 = func_0x02600b74(int_TypeInfo,auStack_3a0);
			pSStack_c0 = CONCAT44(pSStack_c0._4_4_,fVar119);
			pIVar44 = func_0x02600b74(float_TypeInfo,&pSStack_c0);
			fStack_304 = fStack_4bc;
			pIVar45 = func_0x02600b74(int_TypeInfo,&fStack_304);
			pSVar40 = System_String.Format("G. ALL {0} pieces lie flat (worst tilt {1:F2} deg) on the ground / floor found under them ({2} on a surface)",pIVar38,pIVar44,pIVar45);
			Wardraft_Dev_GlassSelfTest.Check(__this_10,bVar11,pSVar40,pIVar45);
			bVar11 = false;
			if ((0 < iVar14) && (0 < iVar13)) {
				bVar11 = (float)(int)fVar98 * 0.75 <= (float)(int)fStack_494;
			}
			pSVar37 = func_0x02600adc(object___TypeInfo,4);
			auStack_3a0._0_4_ = iVar14;
			pIVar38 = func_0x02600b74(int_TypeInfo,auStack_3a0);
			if ((pIVar38 != null) && (lVar39 = func_0x02600b70(pIVar38,(((pSVar37.obj).klass)._1).element_class), lVar39 == 0))
			{
				uVar57 = func_0x02600cac();
				FUN_02600b5c(uVar57,0);
			}
			pSVar37[0] = pIVar38;
			func_0x026009b8(pSVar37.m_Items,pIVar38);
			pSStack_c0 = CONCAT44(pSStack_c0._4_4_,iVar13);
			pIVar38 = func_0x02600b74(int_TypeInfo,&pSStack_c0);
			if ((pIVar38 != null) && (lVar39 = func_0x02600b70(pIVar38,(((pSVar37.obj).klass)._1).element_class), lVar39 == 0))
			{
				uVar57 = func_0x02600cac();
				FUN_02600b5c(uVar57,0);
			}
			pSVar37[1] = pIVar38;
			func_0x026009b8(pSVar37.m_Items + 1,pIVar38);
			fStack_304 = fStack_494;
			pIVar38 = func_0x02600b74(int_TypeInfo,&fStack_304);
			if ((pIVar38 != null) && (lVar39 = func_0x02600b70(pIVar38,(((pSVar37.obj).klass)._1).element_class), lVar39 == 0))
			{
				uVar57 = func_0x02600cac();
				FUN_02600b5c(uVar57,0);
			}
			pSVar37[2] = pIVar38;
			func_0x026009b8(pSVar37.m_Items + 2,pIVar38);
			fStack_374 = fVar98;
			pIVar38 = func_0x02600b74(int_TypeInfo,&fStack_374);
			if ((pIVar38 != null) && (lVar39 = func_0x02600b70(pIVar38,(((pSVar37.obj).klass)._1).element_class), lVar39 == 0))
			{
				uVar57 = func_0x02600cac();
				FUN_02600b5c(uVar57,0);
			}
			pSVar37[3] = pIVar38;
			func_0x026009b8(pSVar37.m_Items + 3,pIVar38);
			pSVar40 = System_String.Format("G. pieces on BOTH sides of the wall: {0} inside / {1} outside, {2} of {3} within 1.3 m of the wall face",pSVar37);
			Wardraft_Dev_GlassSelfTest.Check(__this_10,bVar11,pSVar40,pIVar45);
			auStack_3a0._0_4_ = fStack_4c0 * 1000.0;
			pIVar38 = func_0x02600b74(float_TypeInfo,auStack_3a0);
			pSStack_c0 = CONCAT44(pSStack_c0._4_4_,iStack_4c8);
			pIVar44 = func_0x02600b74(int_TypeInfo,&pSStack_c0);
			fStack_304 = fVar113;
			pIVar45 = func_0x02600b74(int_TypeInfo,&fStack_304);
			pSVar40 = System_String.Format("G. no z-fighting / stacking: lowest piece {0:F1} mm over its surface, sunk {1}, coincident pairs {2}",pIVar38,pIVar44,pIVar45);
			Wardraft_Dev_GlassSelfTest.Check(__this_10,(iStack_4c8 == 0 && fVar113 == 0.0) && 0.0015 <= fStack_4c0,pSVar40, pIVar45);
			auStack_3a0._0_4_ = 0x40800000;
			pIVar38 = func_0x02600b74(float_TypeInfo,auStack_3a0);
			pSVar40 = System_String.Format("G. thin pieces like real window glass: {0:F0} mm thick, jagged outlines",pIVar38);
			Wardraft_Dev_GlassSelfTest.Check(__this_10,true,pSVar40,pIVar45);
			__this_03 =  func_0x02600c80(System_Collections_Generic_HashSet<string>_TypeInfo);
			System_Collections_Generic_HashSet<object>.ctor(__this_03, Method_System_Collections_Generic_HashSet<string>__ctor__);
			iVar13 = 1000;
			do {
				pWVar49 = Wardraft_Maps_GlassSettings.Get();
				uVar104 = 0;
				uVar105 = 0;
				source = Wardraft_Maps_GlassFracture.Build((UnityEngine_Vector2_o)0x3f8000003f99999a, (UnityEngine_Vector2_o)0xbd4ccccd3dcccccd,iVar13,false,pWVar49);
				uStack_154 = source._size;
				pSVar40 = System_Int32.ToString((int)&uStack_154);
				pSVar43 = System_Linq_Enumerable.Take<object>(source,4, Method_System_Linq_Enumerable_Take<ShardDef>__);
				if ((Wardraft_Dev_GlassSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				str1 = ":";
				pSVar51 = ",";
				__this_09 = Wardraft_Dev_GlassSelfTest_<>c.__9__27_13;
				if (__this_09 == null) {
					if ((Wardraft_Dev_GlassSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pWVar91 = Wardraft_Dev_GlassSelfTest_<>c.__9;
					__this_09 =  func_0x02600c80(System_Func<ShardDef,_string>_TypeInfo);
					System_Func<object,_object>.ctor(__this_09,pWVar91, (longlong)Method_Wardraft_Dev_GlassSelfTest_<>c_<RunAll>b__27_13__, 0x0);
					ppSVar50 = &Wardraft_Dev_GlassSelfTest_<>c.__9__27_13;
					*ppSVar50 = __this_09;
					func_0x026009b8(ppSVar50,__this_09);
				}
				values_00 =  System_Linq_Enumerable.Select<object,_object>(pSVar43,__this_09,  Method_System_Linq_Enumerable_Select<ShardDef,_string>__);
				pSVar51 = System_String.Join(pSVar51,values_00);
				pMVar58 = 0x0;
				pSVar40 = System_String.Concat(pSVar40,str1,pSVar51);
				System_Collections_Generic_HashSet<object>.Add(__this_03,pSVar40, Method_System_Collections_Generic_HashSet<string>_Add__);
				iVar13 = iVar13 + 7;
			} while (iVar13 != 0x412);
			iVar13 = __this_03._count;
			auStack_3a0._0_4_ = iVar13;
			pIVar38 = func_0x02600b74(int_TypeInfo,auStack_3a0);
			pSVar40 = System_String.Format("G. never the same break twice: 6 seeds at the same impact point -> {0} different patterns",pIVar38);
			Wardraft_Dev_GlassSelfTest.Check(__this_10,iVar13 == 6,pSVar40,pMVar58);
			pWVar52 =  func_0x02600c80(Wardraft_Dev_GlassSelfTest_<>c__DisplayClass27_2_TypeInfo);
			System_Object.ctor(pWVar52);
			pWStack_c8.__8__3 = pWVar52;
			func_0x026009b8(&pWStack_c8.__8__3,pWVar52);
			pWVar52 = pWStack_c8.__8__3;
			UVar124 = Wardraft_Dev_GlassSelfTest.BestBlastPoint(__this_10,6,&pWStack_c8._i_5__16,pMVar58);
			(pWVar52.blast).x = UVar124.x;
			(pWVar52.blast).y = UVar124.y;
			(pWVar52.blast).z = UVar124.z;
			pUVar53 = pWStack_c8._loco_5__3.headCollider;
			pUVar41 = UnityEngine_Component.get_transform(pUVar53);
			UVar124 = UnityEngine_Transform.get_position(pUVar41);
			if ((Wardraft_Combat_SpawnPoint_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UVar124.x,CONCAT44(uVar104,UVar124.y),CONCAT44(uVar105,UVar124.z));
			}
			source_01 = Wardraft_Combat_SpawnPoint.All;
			pWVar52 = pWStack_c8.__8__3;
			__this_04 =  func_0x02600c80(System_Func<SpawnPoint,_float>_TypeInfo);
			System_Func<object,_float>.ctor(__this_04,pWVar52, (longlong)Method_Wardraft_Dev_GlassSelfTest_<>c__DisplayClass27_2_<RunAll>b__14__, 0x0);
			source_00 = System_Linq_Enumerable.OrderByDescending<object,_float>(source_01, __this_04,  Method_System_Linq_Enumerable_OrderByDescending<SpawnPoint,_float>__);
			pUVar48 =  System_Linq_Enumerable.FirstOrDefault<object>(source_00,  Method_System_Linq_Enumerable_FirstOrDefault<SpawnPoint>__);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar11 = UnityEngine_Object.op_Inequality(pUVar48,null);
			if (bVar11) {
				pGVar70 = pWStack_c8._loco_5__3;
				pUVar41 = UnityEngine_Component.get_transform(pUVar48);
				UVar124 = UnityEngine_Transform.get_position(pUVar41);
				pUVar61 = UnityEngine_Vector3_TypeInfo.static_fields;
				fVar116 = (pUVar61.upVector).x;
				fVar113 = (pUVar61.upVector).y;
				fVar98 = (pUVar61.upVector).z;
				if ((Wardraft_Player_LocomotionTeleport_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				UVar125.x = UVar124.x + fVar116 * 1.6;
				UVar125.y = UVar124.y + fVar113 * 1.6;
				UVar125.z = UVar124.z + fVar98 * 1.6;
				Wardraft_Player_LocomotionTeleport.TeleportHead(pGVar70,UVar125,0.0);
			}
			pIVar38 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
			UnityEngine_WaitForSeconds.ctor(pIVar38,0.3);
			pWStack_c8.__2__current = pIVar38;
			func_0x026009b8(&pWStack_c8.__2__current,pIVar38);
			iVar13 = 0x13;
			break;
		case 0x13:
			pWStack_c8.__1__state = -1;
			pWVar83 = pWStack_c8._panes_5__4;
			if ((Wardraft_Dev_GlassSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Dev_GlassSelfTest_<>c_TypeInfo);
			}
			pSVar89 = Wardraft_Dev_GlassSelfTest_<>c.__9__27_15;
			if (pSVar89 == null) {
				if ((Wardraft_Dev_GlassSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Dev_GlassSelfTest_<>c_TypeInfo);
				}
				pWVar91 = Wardraft_Dev_GlassSelfTest_<>c.__9;
				pSVar89 =  func_0x02600c80(System_Func<BreakableGlass,_bool>_TypeInfo);
				System_Func<object,_bool>.ctor(pSVar89,pWVar91, (longlong)Method_Wardraft_Dev_GlassSelfTest_<>c_<RunAll>b__27_15__, 0x0);
				ppSVar24 = &Wardraft_Dev_GlassSelfTest_<>c.__9__27_15;
				*ppSVar24 = pSVar89;
				func_0x026009b8(ppSVar24,pSVar89);
			}
			iVar13 = System_Linq_Enumerable.Count<object>(pWVar83, pSVar89, Method_System_Linq_Enumerable_Count<BreakableGlass>__);
			if ((System_Diagnostics_Stopwatch_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			__this_00 = System_Diagnostics_Stopwatch.StartNew();
			if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			UVar124 = pWStack_c8.__8__3.blast;
			pWVar81 = Wardraft_Combat_CombatNetwork._Main_k__BackingField;
			if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			__this_01 = Wardraft_Combat_CombatNetwork._Main_k__BackingField;
			iVar14 = Wardraft_Combat_CombatNetwork.get_LocalActor(__this_01);
			Wardraft_Combat_CombatNetwork.Explode(pWVar81,UVar124,iVar14,60000);
			System_Diagnostics_Stopwatch.Stop(__this_00);
			SStack_268 = System_Diagnostics_Stopwatch.get_Elapsed(__this_00);
			if ((System_TimeSpan_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			dVar101 = System_TimeSpan.get_TotalMilliseconds(&SStack_268);
			if ((Wardraft_Dev_GlassSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Dev_GlassSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_Dev_GlassSelfTest._GrenadeBreakMs_k__BackingField = (float)dVar101;
			pWVar83 = pWStack_c8._panes_5__4;
			if ((Wardraft_Dev_GlassSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Dev_GlassSelfTest_<>c_TypeInfo);
			}
			pWVar9 = pWStack_c8;
			pSVar89 = Wardraft_Dev_GlassSelfTest_<>c.__9__27_16;
			if (pSVar89 == null) {
				if ((Wardraft_Dev_GlassSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Dev_GlassSelfTest_<>c_TypeInfo);
				}
				pWVar91 = Wardraft_Dev_GlassSelfTest_<>c.__9;
				pSVar89 =  func_0x02600c80(System_Func<BreakableGlass,_bool>_TypeInfo);
				System_Func<object,_bool>.ctor(pSVar89,pWVar91, (longlong)Method_Wardraft_Dev_GlassSelfTest_<>c_<RunAll>b__27_16__, 0x0);
				ppSVar24 = &Wardraft_Dev_GlassSelfTest_<>c.__9__27_16;
				*ppSVar24 = pSVar89;
				func_0x026009b8(ppSVar24,pSVar89);
			}
			iVar14 = System_Linq_Enumerable.Count<object>(pWVar83, pSVar89, Method_System_Linq_Enumerable_Count<BreakableGlass>__);
			pWVar9._brokeNow_5__26 = iVar14 - iVar13;
			iVar13 = pWStack_c8._brokeNow_5__26;
			if ((Wardraft_Dev_GlassSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Dev_GlassSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_Dev_GlassSelfTest._GrenadeBroke_k__BackingField = iVar13;
			pWStack_c8._t0_5__20 = 0.0;
			pWStack_c8._i_5__27 = 0;
		code_r0x0294c894:
			pWStack_c8.__2__current = 0x0;
			func_0x026009b8(&pWStack_c8.__2__current,0);
			iVar13 = 0x14;
			break;
		case 0x14:
			fVar98 = pWStack_c8._t0_5__20;
			pWStack_c8.__1__state = -1;
			fVar113 = UnityEngine_Time.get_unscaledDeltaTime();
			uStack_154 = pWStack_c8._i_5__27;
			if (fVar98 <= fVar113 * 1000.0) {
				fVar98 = fVar113 * 1000.0;
			}
			pWStack_c8._t0_5__20 = fVar98;
			pWStack_c8._i_5__27 = uStack_154 + 1;
			if ((int)(uStack_154 + 1) < 0x1e) goto code_r0x0294c894;
			pWVar49 = Wardraft_Maps_GlassSettings.Get();
			if (pWStack_c8._brokeNow_5__26 < 6) {
				bVar11 = false;
			}
			else {
				bVar11 = pWStack_c8._brokeNow_5__26 == pWStack_c8._i_5__16;
			}
			pSVar37 = func_0x02600adc(object___TypeInfo,4);
			pUVar41 = UnityEngine_Component.get_transform(__this_10.map);
			UVar124 = UnityEngine_Transform.InverseTransformPoint(pUVar41,pWStack_c8.__8__3.blast);
			auStack_3a0 = UVar124._0_8_;
			uStack_398._0_4_ = UVar124.z;
			pIVar38 = func_0x02600b74(UnityEngine_Vector3_TypeInfo,auStack_3a0);
			if ((pIVar38 != null) && (lVar39 = func_0x02600b70(pIVar38,(((pSVar37.obj).klass)._1).element_class), lVar39 == 0))
			{
				uVar57 = func_0x02600cac();
				FUN_02600b5c(uVar57,0);
			}
			pSVar37[0] = pIVar38;
			func_0x026009b8(pSVar37.m_Items,pIVar38);
			pSStack_c0 =  CONCAT44(pSStack_c0._4_4_,pWStack_c8._brokeNow_5__26);
			pIVar38 = func_0x02600b74(int_TypeInfo,&pSStack_c0);
			if ((pIVar38 != null) && (lVar39 = func_0x02600b70(pIVar38,(((pSVar37.obj).klass)._1).element_class), lVar39 == 0))
			{
				uVar57 = func_0x02600cac();
				FUN_02600b5c(uVar57,0);
			}
			pSVar37[1] = pIVar38;
			func_0x026009b8(pSVar37.m_Items + 1,pIVar38);
			fStack_304 = (float)pWStack_c8._i_5__16;
			pIVar38 = func_0x02600b74(int_TypeInfo,&fStack_304);
			if ((pIVar38 != null) && (lVar39 = func_0x02600b70(pIVar38,(((pSVar37.obj).klass)._1).element_class), lVar39 == 0))
			{
				uVar57 = func_0x02600cac();
				FUN_02600b5c(uVar57,0);
			}
			pSVar37[2] = pIVar38;
			func_0x026009b8(pSVar37.m_Items + 2,pIVar38);
			if ((Wardraft_Maps_MapBreakables_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			fStack_374 = Wardraft_Maps_MapBreakables.BlastRadius();
			pIVar38 = func_0x02600b74(float_TypeInfo,&fStack_374);
			if ((pIVar38 != null) && (lVar39 = func_0x02600b70(pIVar38,(((pSVar37.obj).klass)._1).element_class), lVar39 == 0))
			{
				uVar57 = func_0x02600cac();
				FUN_02600b5c(uVar57,0);
			}
			pSVar37[3] = pIVar38;
			func_0x026009b8(pSVar37.m_Items + 3,pIVar38);
			pSVar40 = System_String.Format("E. a grenade at {0:F1} broke {1} panes on ONE frame (expected {2} in range {3:F1} m with a line of sight)",pSVar37);
			Wardraft_Dev_GlassSelfTest.Check(__this_10,bVar11,pSVar40,in_x3);
			uVar15 = __this_10.mb._PeakActiveShards_k__BackingField;
			iVar13 = pWVar49.maxActiveShards;
			uStack_3a4 = uVar15;
			pIVar38 = func_0x02600b74(int_TypeInfo,&uStack_3a4);
			iStack_3a8 = pWVar49.maxActiveShards;
			pIVar44 = func_0x02600b74(int_TypeInfo,&iStack_3a8);
			pMVar58 = 0x0;
			pSVar40 = System_String.Format("E. falling pieces stay within the budget: peak {0} <= {1}",pIVar38,pIVar44);
			Wardraft_Dev_GlassSelfTest.Check(__this_10,(int)uVar15 <= iVar13,pSVar40,pMVar58);
			pSVar74 = __this_10.log;
			iStack_3ac = pWStack_c8._brokeNow_5__26;
			pIVar38 = func_0x02600b74(int_TypeInfo,&iStack_3ac);
			if ((Wardraft_Dev_GlassSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Dev_GlassSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			fStack_3b0 = Wardraft_Dev_GlassSelfTest._GrenadeBreakMs_k__BackingField;
			pIVar44 = func_0x02600b74(float_TypeInfo,&fStack_3b0);
			fStack_3b4 = pWStack_c8._t0_5__20;
			pIVar45 = func_0x02600b74(float_TypeInfo,&fStack_3b4);
			pSVar40 = System_String.Format("   grenade: Explode() incl. {0} pane breaks took {1:F2} ms (editor CPU); worst frame of the next 30 {2:F1} ms (editor, not the Quest: see WinterPerfProbe GlassGrenade)",pIVar38,pIVar44,pIVar45);
			System_Text_StringBuilder.AppendLine(pSVar74,pSVar40);
			pUVar48 = __this_10.mb._LastShatterVoice_k__BackingField;
			pWVar96 = pWVar49.shatter;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar11 = UnityEngine_Object.op_Inequality(pUVar48,null);
			fVar98 = 0.0;
			if (bVar11) {
				pUVar35 = UnityEngine_AudioSource.get_clip(pUVar48);
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar11 = UnityEngine_Object.op_Inequality(pUVar35,null);
				fVar98 = 0.0;
				if (bVar11) {
					pUVar35 = UnityEngine_AudioSource.get_clip(pUVar48);
					iVar13 = UnityEngine_AudioClip.get_samples(pUVar35);
					pUVar35 = UnityEngine_AudioSource.get_clip(pUVar48);
					iVar14 = UnityEngine_AudioClip.get_frequency(pUVar35);
					if ((System_Math_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					dVar110 = (double)((float)iVar14 * 0.6);
					dVar101 = (double)func_0x05699b50(dVar110,auStack_3a0);
					if (0.0 <= (float)iVar14 * 0.6) {
						if (dVar101 == 0.5) {
							dVar101 = 1.0;
							goto code_r0x029510e4;
						}
						auVar102 = (undefined1  [8])(long)(dVar110 + 0.5);
					}
					else if (dVar101 == -0.5) {
						dVar101 = -1.0;
		code_r0x029510e4:
						auVar102 = auStack_3a0;
						if (((long)(double)auStack_3a0 & 1U) != 0) {
							auVar102 = (undefined1  [8])((double)auStack_3a0 + dVar101);
						}
					}
					else {
						auVar102 = (undefined1  [8])(long)(dVar110 + -0.5);
					}
					iVar14 = -0x80000000;
					if ((double)auVar102 != INFINITY) {
						iVar14 = (int)(double)auVar102;
					}
					if (iVar14 <= iVar13) {
						iVar13 = iVar14;
					}
					pUVar35 = UnityEngine_AudioSource.get_clip(pUVar48);
					iVar14 = UnityEngine_AudioClip.get_channels(pUVar35);
					data = func_0x02600adc(float___TypeInfo,iVar14 * iVar13);
					pUVar35 = UnityEngine_AudioSource.get_clip(pUVar48);
					pIVar45 = 0x0;
					bVar11 = UnityEngine_AudioClip.GetData(pUVar35,data,0);
					uStack_154 = 0;
					if (data == null) {
						ThrowNullReferenceException(bVar11);
					}
					uVar66 = data.Length;
					iVar13 = (int)uVar66;
					if ((long)(uVar66 << 0x20) < 1) {
						fVar98 = 0.0;
					}
					else {
						uVar68 = 0;
						fVar98 = 0.0;
						do {
							pfVar2 = data.m_Items + uVar68;
							uVar68 = uVar68 + 1;
							uStack_154 = (uint)uVar68;
							fVar98 = fVar98 + *pfVar2 * *pfVar2;
						} while ((long)iVar13 != uVar68);
					}
					if (iVar13 < 2) {
						iVar13 = 1;
					}
					fVar98 = (float)func_0x05699bb0(SQRT(fVar98 / (float)iVar13) + 1e-06);
					fVar98 = fVar98 * 20.0;
				}
			}
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar11 = UnityEngine_Object.op_Inequality(pUVar48,null);
			if (bVar11) {
				iVar13 = UnityEngine_AudioSource.get_priority(pUVar48);
				if (iVar13 == 0) {
					bVar11 = UnityEngine_AudioSource.get_isPlaying(pUVar48);
					if (!bVar11) {
						bVar11 = false;
						goto code_r0x02951270;
					}
					if (3 < (int)pWVar96.clips.Length) {
						if (pWVar96.volume < 0.95) {
		code_r0x02951abc:
							bVar11 = false;
							goto code_r0x02951270;
						}
						if (5.0 <= pWVar96.minDistance) {
							if (pWVar96.maxDistance < 80.0) goto code_r0x02951abc;
							if (-16.0 < fVar98) {
								bVar11 = 0 < __this_10.mb._ShattersPlayed_k__BackingField;
								goto code_r0x02951270;
							}
						}
					}
				}
				bVar11 = false;
			}
			else {
				bVar11 = false;
			}
		code_r0x02951270:
			pSVar37 = func_0x02600adc(object___TypeInfo,7);
			auStack_3a0._0_4_ = (int)pWVar96.clips.Length;
			pIVar38 = func_0x02600b74(int_TypeInfo,auStack_3a0);
			if ((pIVar38 != null) && (lVar39 = func_0x02600b70(pIVar38,(((pSVar37.obj).klass)._1).element_class), lVar39 == 0))
			{
				uVar57 = func_0x02600cac();
				FUN_02600b5c(uVar57,0);
			}
			pSVar37[0] = pIVar38;
			func_0x026009b8(pSVar37.m_Items,pIVar38);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar10 = UnityEngine_Object.op_Inequality(pUVar48,null);
			pSVar40 = "E. window crash: {0} variations, own voice (priority {1}, playing {2}), volume {3:F2}, full to {4:F0} m, heard to {5:F0} m, clip loudness {6:F1} dBFS RMS (first 0.6 s)";
			if (bVar10) {
				iVar13 = UnityEngine_AudioSource.get_priority(pUVar48);
			}
			else {
				iVar13 = -1;
			}
			auStack_3a0._0_4_ = iVar13;
			pIVar38 = func_0x02600b74(int_TypeInfo,auStack_3a0);
			if ((pIVar38 != null) && (lVar39 = func_0x02600b70(pIVar38,(((pSVar37.obj).klass)._1).element_class), lVar39 == 0))
			{
				uVar57 = func_0x02600cac();
				FUN_02600b5c(uVar57,0);
			}
			pSVar37[1] = pIVar38;
			func_0x026009b8(pSVar37.m_Items + 1,pIVar38);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar10 = UnityEngine_Object.op_Inequality(pUVar48,null);
			if (bVar10) {
				bVar10 = UnityEngine_AudioSource.get_isPlaying(pUVar48);
			}
			else {
				bVar10 = false;
			}
			uStack_3a4 = CONCAT31(uStack_3a4._1_3_,bVar10);
			pIVar38 = func_0x02600b74(bool_TypeInfo,&uStack_3a4);
			if ((pIVar38 != null) && (lVar39 = func_0x02600b70(pIVar38,(((pSVar37.obj).klass)._1).element_class), lVar39 == 0))
			{
				uVar57 = func_0x02600cac();
				FUN_02600b5c(uVar57,0);
			}
			pSVar37[2] = pIVar38;
			func_0x026009b8(pSVar37.m_Items + 2,pIVar38);
			auStack_3a0._0_4_ = pWVar96.volume;
			pIVar38 = func_0x02600b74(float_TypeInfo,auStack_3a0);
			if ((pIVar38 != null) && (lVar39 = func_0x02600b70(pIVar38,(((pSVar37.obj).klass)._1).element_class), lVar39 == 0))
			{
				uVar57 = func_0x02600cac();
				FUN_02600b5c(uVar57,0);
			}
			pSVar37[3] = pIVar38;
			func_0x026009b8(pSVar37.m_Items + 3,pIVar38);
			pSStack_c0 =  CONCAT44(pSStack_c0._4_4_,pWVar96.minDistance);
			pIVar38 = func_0x02600b74(float_TypeInfo,&pSStack_c0);
			if ((pIVar38 != null) && (lVar39 = func_0x02600b70(pIVar38,(((pSVar37.obj).klass)._1).element_class), lVar39 == 0))
			{
				uVar57 = func_0x02600cac();
				FUN_02600b5c(uVar57,0);
			}
			pSVar37[4] = pIVar38;
			func_0x026009b8(pSVar37.m_Items + 4,pIVar38);
			fStack_304 = pWVar96.maxDistance;
			pIVar38 = func_0x02600b74(float_TypeInfo,&fStack_304);
			if ((pIVar38 != null) && (lVar39 = func_0x02600b70(pIVar38,(((pSVar37.obj).klass)._1).element_class), lVar39 == 0))
			{
				uVar57 = func_0x02600cac();
				FUN_02600b5c(uVar57,0);
			}
			pSVar37[5] = pIVar38;
			func_0x026009b8(pSVar37.m_Items + 5,pIVar38);
			fStack_374 = fVar98;
			pIVar38 = func_0x02600b74(float_TypeInfo,&fStack_374);
			if ((pIVar38 != null) && (lVar39 = func_0x02600b70(pIVar38,(((pSVar37.obj).klass)._1).element_class), lVar39 == 0))
			{
				uVar57 = func_0x02600cac();
				FUN_02600b5c(uVar57,0);
			}
			pSVar37[6] = pIVar38;
			func_0x026009b8(pSVar37.m_Items + 6,pIVar38);
			pSVar40 = System_String.Format(pSVar40,pSVar37);
			Wardraft_Dev_GlassSelfTest.Check(__this_10,bVar11,pSVar40,pIVar45);
			pWVar83 = pWStack_c8._panes_5__4;
			pWVar90 = pWStack_c8.__8__1;
			pSVar42 =  func_0x02600c80(System_Func<BreakableGlass,_bool>_TypeInfo);
			pMVar58 = 0x0;
			System_Func<object,_bool>.ctor(pSVar42,pWVar90, (longlong)Method_Wardraft_Dev_GlassSelfTest_<>c__DisplayClass27_0_<RunAll>b__17__, 0x0);
			pSVar43 = System_Linq_Enumerable.Where<object>(pWVar83, pSVar42, Method_System_Linq_Enumerable_Where<BreakableGlass>__);
			if ((Wardraft_Dev_GlassSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Dev_GlassSelfTest_<>c_TypeInfo);
			}
			pSVar89 = Wardraft_Dev_GlassSelfTest_<>c.__9__27_18;
			if (pSVar89 == null) {
				if ((Wardraft_Dev_GlassSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Dev_GlassSelfTest_<>c_TypeInfo);
				}
				pWVar91 = Wardraft_Dev_GlassSelfTest_<>c.__9;
				pSVar89 =  func_0x02600c80(System_Func<BreakableGlass,_bool>_TypeInfo);
				pMVar58 = 0x0;
				System_Func<object,_bool>.ctor(pSVar89,pWVar91, (longlong)Method_Wardraft_Dev_GlassSelfTest_<>c_<RunAll>b__27_18__, 0x0);
				ppSVar24 = &Wardraft_Dev_GlassSelfTest_<>c.__9__27_18;
				*ppSVar24 = pSVar89;
				func_0x026009b8(ppSVar24,pSVar89);
			}
			bVar11 = System_Linq_Enumerable.All<object>(pSVar43,pSVar89, Method_System_Linq_Enumerable_All<BreakableGlass>__);
			Wardraft_Dev_GlassSelfTest.Check(__this_10,bVar11,"E. blast breaks are recorded as blasts (pieces thrown outward from the blast)",pMVar58);
			pWStack_c8.__8__3 = 0x0;
			func_0x026009b8(&pWStack_c8.__8__3,0);
			if ((Wardraft_Maps_MapEvents_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWStack_c8._keep_5__8 = Wardraft_Maps_MapEvents.Transport;
			func_0x026009b8();
			auVar123 = func_0x02600c80(Wardraft_Dev_GlassSelfTest_FakeNet_TypeInfo);
			__this_05 = auVar123._0_8_;
			Wardraft_Dev_GlassSelfTest_FakeNet.ctor(__this_05,auVar123._8_8_);
			pWStack_c8._fake_5__9 = __this_05;
			func_0x026009b8(&pWStack_c8._fake_5__9,__this_05);
			Wardraft_Maps_MapEvents.Transport = pWStack_c8._fake_5__9;
			func_0x026009b8(Wardraft_Maps_MapEvents_TypeInfo.static_fields);
			pWStack_c8.__1__state = -3;
			pWVar76 =  func_0x02600c80(Wardraft_Dev_GlassSelfTest_<>c__DisplayClass27_3_TypeInfo);
			System_Object.ctor(pWVar76);
			pWStack_c8.__8__4 = pWVar76;
			func_0x026009b8(&pWStack_c8.__8__4,pWVar76);
			pSVar84 = pWStack_c8.__8__1.ground;
			if ((Wardraft_Dev_GlassSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar9 = pWStack_c8;
			pSVar89 = Wardraft_Dev_GlassSelfTest_<>c.__9__27_19;
			if (pSVar89 == null) {
				if ((Wardraft_Dev_GlassSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pWVar91 = Wardraft_Dev_GlassSelfTest_<>c.__9;
				pSVar89 =  func_0x02600c80(System_Func<BreakableGlass,_bool>_TypeInfo);
				System_Func<object,_bool>.ctor(pSVar89,pWVar91, (longlong)Method_Wardraft_Dev_GlassSelfTest_<>c_<RunAll>b__27_19__, 0x0);
				ppSVar24 = &Wardraft_Dev_GlassSelfTest_<>c.__9__27_19;
				*ppSVar24 = pSVar89;
				func_0x026009b8(ppSVar24,pSVar89);
			}
			pWVar60 =  System_Linq_Enumerable.First<object>(pSVar84, pSVar89, Method_System_Linq_Enumerable_First<BreakableGlass>__);
			ppWVar77 = &pWVar9._g2_5__13;
			*ppWVar77 = pWVar60;
			func_0x026009b8(ppWVar77);
			pWVar60 = pWStack_c8._g2_5__13;
			pWVar78 = __this_10.mb;
			pUVar41 = UnityEngine_Component.get_transform(pWVar60);
			UVar124 = UnityEngine_Transform.get_position(pUVar41);
			pUVar41 = UnityEngine_Component.get_transform(pWStack_c8._g2_5__13);
			UVar125 = UnityEngine_Transform.get_right(pUVar41);
			pUVar41 = UnityEngine_Component.get_transform(pWStack_c8._g2_5__13);
			UVar126 = UnityEngine_Transform.get_up(pUVar41);
			pUVar41 = UnityEngine_Component.get_transform(pWStack_c8._g2_5__13);
			UVar127 = UnityEngine_Transform.get_forward(pUVar41);
			dir.z = -UVar127.z;
			dir.y = -UVar127.y;
			worldPoint.y = (UVar124.y + UVar125.y * 0.2) - UVar126.y * 0.1;
			worldPoint.z = (UVar124.z + UVar125.z * 0.2) - UVar126.z * 0.1;
			dir.x = -UVar127.x;
			pMVar58 = 0x0;
			worldPoint.x = (UVar124.x + UVar125.x * 0.2) - UVar126.x * 0.1;
			Wardraft_Maps_MapBreakables.BreakGlassLocal(pWVar78,pWVar60,worldPoint,dir,0);
			pSVar64 = pWStack_c8._fake_5__9.sent;
			if ((Wardraft_Dev_GlassSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar9 = pWStack_c8;
			pSVar85 = Wardraft_Dev_GlassSelfTest_<>c.__9__27_20;
			if (pSVar85 == null) {
				if ((Wardraft_Dev_GlassSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pWVar91 = Wardraft_Dev_GlassSelfTest_<>c.__9;
				pSVar85 =  func_0x02600c80(System_Func<ValueTuple<MapEventCode,_byte[],_int>,_bool>_TypeInfo);
				pMVar58 = 0x0;
				FUN_04606d70(pSVar85,pWVar91,Method_Wardraft_Dev_GlassSelfTest_<>c_<RunAll>b__27_20__);
				ppSVar47 = &Wardraft_Dev_GlassSelfTest_<>c.__9__27_20;
				*ppSVar47 = pSVar85;
				func_0x026009b8(ppSVar47,pSVar85);
			}
			FUN_0316f604(&pSStack_c0,pSVar64,pSVar85, Method_System_Linq_Enumerable_LastOrDefault<ValueTuple<MapEventCode,_byte[],_int>>__);
			uStack_390 = CONCAT44(uStack_ac,uStack_b0);
			uStack_398 = pSStack_b8;
			auStack_3a0 = (undefined1  [8])pSStack_c0;
			*(UnityEngine_Component_o **)&(pWVar9._msg_5__28).Item3 = uStack_390;
			(pWVar9._msg_5__28).Item2 = pSStack_b8;
			*(System_Collections_Generic_List_T__o **)&pWVar9._msg_5__28 = pSStack_c0;
			func_0x026009b8(&(pWVar9._msg_5__28).Item2,0);
			pSVar40 = "H. a break sends ONE GlassBreak message to everybody ({0} bytes: id + point + direction + seed + time)";
			pSVar46 = (pWStack_c8._msg_5__28).Item2;
			if (pSVar46 == null) {
				bVar11 = false;
				uVar104 = 0;
			}
			else {
				uVar104 = (undefined4)pSVar46.Length;
				bVar11 = (pWStack_c8._msg_5__28).Item3 == 0;
			}
			auStack_3a0._0_4_ = uVar104;
			pIVar38 = func_0x02600b74(int_TypeInfo,auStack_3a0);
			pSVar40 = System_String.Format(pSVar40,pIVar38);
			Wardraft_Dev_GlassSelfTest.Check(__this_10,bVar11,pSVar40,pMVar58);
			pWVar49 = Wardraft_Maps_GlassSettings.Get();
			fVar98 = pWVar49.maxFallSeconds;
			pIVar38 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
			UnityEngine_WaitForSeconds.ctor(pIVar38,fVar98 + 0.4);
			pWStack_c8.__2__current = pIVar38;
			func_0x026009b8(&pWStack_c8.__2__current,pIVar38);
			iVar13 = 0x15;
			break;
		case 0x15:
			pWStack_c8.__1__state = -3;
			if (pWStack_c8._g2_5__13 == null) {
				ThrowNullReferenceException(uVar17,uVar57);
			}
			pWVar20 = pWStack_c8._g2_5__13.shards;
			if (pWVar20 == null) {
				ThrowNullReferenceException(0,uVar57);
			}
			pSVar21 = Wardraft_Maps_GlassShards.get_RestPositions(pWVar20);
			pSVar22 =  FUN_03181e1c(pSVar21,Method_System_Linq_Enumerable_ToList<Vector3>__);
			pWStack_c8._a_5__29 = pSVar22;
			func_0x026009b8(&pWStack_c8._a_5__29);
			pMVar58 = 0x0;
			Wardraft_Maps_MapBreakables.TryGetRecord(__this_10.mb,pWStack_c8._g2_5__13.id,&WStack_290);
			Wardraft_Maps_MapBreakables.ResetAll(__this_10.mb);
			pWVar60 = pWStack_c8._g2_5__13;
			if (pWVar60._Broken_k__BackingField == false) {
				bVar11 = UnityEngine_Collider.get_enabled(pWVar60._Collider_k__BackingField);
				if (bVar11) {
					pWVar62 = pWStack_c8._g2_5__13.opening;
					bVar12 = pWVar62.isOpen ^ 1;
				}
				else {
					bVar12 = 0;
				}
			}
			else {
				bVar12 = 0;
			}
			Wardraft_Dev_GlassSelfTest.Check(__this_10,bVar12 != 0,"H. (machine B: every pane whole, the opening closed again)",pMVar58);
			Wardraft_Maps_MapBreakables.OnMessage(__this_10.mb,2,0xab,(pWStack_c8._msg_5__28).Item2);
			pWVar49 = Wardraft_Maps_GlassSettings.Get();
			fVar98 = pWVar49.maxFallSeconds;
			pIVar38 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
			UnityEngine_WaitForSeconds.ctor(pIVar38,fVar98 + 0.4);
			pWStack_c8.__2__current = pIVar38;
			func_0x026009b8(&pWStack_c8.__2__current,pIVar38);
			iVar13 = 0x16;
			break;
		case 0x16:
			pWStack_c8.__1__state = -3;
			if (pWStack_c8._g2_5__13 == null) {
				ThrowNullReferenceException(uVar17,uVar57);
			}
			pWVar20 = pWStack_c8._g2_5__13.shards;
			if (pWVar20 == null) {
				ThrowNullReferenceException(0,uVar57);
			}
			pSVar21 = Wardraft_Maps_GlassShards.get_RestPositions(pWVar20);
			pSVar22 =  FUN_03181e1c(pSVar21,Method_System_Linq_Enumerable_ToList<Vector3>__);
			pSVar82 = pWStack_c8._a_5__29;
			if ((Wardraft_Dev_GlassSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			fVar98 = Wardraft_Dev_GlassSelfTest.Worst(pSVar82,pSVar22,in_x2);
			iVar13 = pWStack_c8._a_5__29._size;
			if (iVar13 < 6) {
				bVar11 = false;
			}
			else {
				if (iVar13 == pSVar22._size) {
					bVar11 = fVar98 < 0.001;
				}
				else {
					bVar11 = false;
				}
			}
			auStack_3a0._0_4_ = pSVar22._size;
			pIVar38 = func_0x02600b74(int_TypeInfo,auStack_3a0);
			pSStack_c0 =  CONCAT44(pSStack_c0._4_4_,pWStack_c8._a_5__29._size);
			pIVar44 = func_0x02600b74(int_TypeInfo,&pSStack_c0);
			fStack_304 = fVar98 * 1000.0;
			pIVar45 = func_0x02600b74(float_TypeInfo,&fStack_304);
			pSVar40 = System_String.Format("H. the receiver built the SAME break: {0} / {1} fallen pieces, same resting spots (worst {2:F2} mm)",pIVar38,pIVar44,pIVar45);
			Wardraft_Dev_GlassSelfTest.Check(__this_10,bVar11,pSVar40,pIVar45);
			pSVar46 = Wardraft_Maps_MapBreakables.TestSnapshot(__this_10.mb);
			pWStack_c8._snap_5__30 = pSVar46;
			func_0x026009b8(&pWStack_c8._snap_5__30);
			Wardraft_Maps_MapBreakables.ResetAll(__this_10.mb);
			Wardraft_Maps_MapBreakables.OnMessage(__this_10.mb,1,0xae,pWStack_c8._snap_5__30);
			pWStack_c8.__2__current = 0x0;
			func_0x026009b8(&pWStack_c8.__2__current,0);
			iVar13 = 0x17;
			break;
		case 0x17:
			pWStack_c8.__2__current = 0x0;
			pWStack_c8.__1__state = -3;
			func_0x026009b8(&pWStack_c8.__2__current,0);
			iVar13 = 0x18;
			break;
		case 0x18:
			pWStack_c8.__1__state = -3;
			pWStack_c8._brokeNow_5__26 = 0;
		code_r0x0294b990:
			if (__this_10 == null) {
				ThrowNullReferenceException(uVar17,uVar57);
			}
			if (__this_10.mb == null) {
				ThrowNullReferenceException(0,uVar57);
			}
			iVar13 = Wardraft_Maps_MapBreakables.get_SettleQueueCount(__this_10.mb);
			if (iVar13 < 1) goto code_r0x0294b9cc;
			pWStack_c8.__2__current = 0x0;
			func_0x026009b8(&pWStack_c8.__2__current,0);
			iVar13 = 0x19;
			break;
		case 0x19:
			uStack_154 = pWStack_c8._brokeNow_5__26;
			pWStack_c8.__1__state = -3;
			pWStack_c8._brokeNow_5__26 = uStack_154 + 1;
			if ((int)(uStack_154 + 1) < 0x3c) goto code_r0x0294b990;
		code_r0x0294b9cc:
			pWVar20 = pWStack_c8._g2_5__13.shards;
			if (pWVar20 == null) {
				pSVar22 =  func_0x02600c80(System_Collections_Generic_List<Vector3>_TypeInfo);
				System_Collections_Generic_List<Vector3>.ctor(pSVar22, Method_System_Collections_Generic_List<Vector3>__ctor__);
			}
			else {
				pSVar21 = Wardraft_Maps_GlassShards.get_RestPositions(pWVar20);
				pSVar22 =  FUN_03181e1c(pSVar21,Method_System_Linq_Enumerable_ToList<Vector3>__);
			}
			pSVar82 = pWStack_c8._a_5__29;
			if ((Wardraft_Dev_GlassSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			fVar98 = Wardraft_Dev_GlassSelfTest.Worst(pSVar82,pSVar22,in_x2);
			pWVar83 = __this_10.mb.glass;
			if ((Wardraft_Dev_GlassSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Dev_GlassSelfTest_<>c_TypeInfo);
			}
			pSVar89 = Wardraft_Dev_GlassSelfTest_<>c.__9__27_21;
			if (pSVar89 == null) {
				if ((Wardraft_Dev_GlassSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Dev_GlassSelfTest_<>c_TypeInfo);
				}
				pWVar91 = Wardraft_Dev_GlassSelfTest_<>c.__9;
				pSVar89 =  func_0x02600c80(System_Func<BreakableGlass,_bool>_TypeInfo);
				in_x3 = 0x0;
				System_Func<object,_bool>.ctor(pSVar89,pWVar91, (longlong)Method_Wardraft_Dev_GlassSelfTest_<>c_<RunAll>b__27_21__, 0x0);
				ppSVar24 = &Wardraft_Dev_GlassSelfTest_<>c.__9__27_21;
				*ppSVar24 = pSVar89;
				func_0x026009b8(ppSVar24,pSVar89);
			}
			iVar13 = System_Linq_Enumerable.Count<object>(pWVar83, pSVar89, Method_System_Linq_Enumerable_Count<BreakableGlass>__);
			pWVar60 = pWStack_c8._g2_5__13;
			if (pWVar60._Broken_k__BackingField == false) {
				bVar11 = false;
			}
			else if (pWVar60.shards == null) {
		code_r0x0294dcdc:
				bVar11 = false;
			}
			else {
				bVar11 = Wardraft_Maps_GlassShards.get_AllRest(pWVar60.shards);
				if (bVar11) {
					if (pSVar22._size != pWStack_c8._a_5__29._size) goto code_r0x0294dcdc;
					if (0.005 <= fVar98) {
						bVar11 = false;
					}
					else {
						iVar14 = Wardraft_Maps_MapBreakables.get_FallingWindows(__this_10.mb);
						if (iVar14 != 0) goto code_r0x0294dcdc;
						iVar14 = Wardraft_Maps_MapBreakables.get_BrokenCount(__this_10.mb);
						bVar11 = iVar13 == iVar14;
					}
				}
				else {
					bVar11 = false;
				}
			}
			pSVar37 = func_0x02600adc(object___TypeInfo,4);
			auStack_3a0._0_4_ = iVar13;
			pIVar38 = func_0x02600b74(int_TypeInfo,auStack_3a0);
			if ((pIVar38 != null) && (lVar39 = func_0x02600b70(pIVar38,(((pSVar37.obj).klass)._1).element_class), lVar39 == 0))
			{
				uVar57 = func_0x02600cac();
				FUN_02600b5c(uVar57,0);
			}
			pSVar37[0] = pIVar38;
			func_0x026009b8(pSVar37.m_Items,pIVar38);
			pSStack_c0 =  CONCAT44(pSStack_c0._4_4_,(int)pWStack_c8._snap_5__30.Length);
			pIVar38 = func_0x02600b74(int_TypeInfo,&pSStack_c0);
			if ((pIVar38 != null) && (lVar39 = func_0x02600b70(pIVar38,(((pSVar37.obj).klass)._1).element_class), lVar39 == 0))
			{
				uVar57 = func_0x02600cac();
				FUN_02600b5c(uVar57,0);
			}
			pSVar37[1] = pIVar38;
			func_0x026009b8(pSVar37.m_Items + 1,pIVar38);
			fStack_304 = (float)pSVar22._size;
			pIVar38 = func_0x02600b74(int_TypeInfo,&fStack_304);
			if ((pIVar38 != null) && (lVar39 = func_0x02600b70(pIVar38,(((pSVar37.obj).klass)._1).element_class), lVar39 == 0))
			{
				uVar57 = func_0x02600cac();
				FUN_02600b5c(uVar57,0);
			}
			pSVar37[2] = pIVar38;
			func_0x026009b8(pSVar37.m_Items + 2,pIVar38);
			fStack_374 = fVar98 * 1000.0;
			pIVar38 = func_0x02600b74(float_TypeInfo,&fStack_374);
			if ((pIVar38 != null) && (lVar39 = func_0x02600b70(pIVar38,(((pSVar37.obj).klass)._1).element_class), lVar39 == 0))
			{
				uVar57 = func_0x02600cac();
				FUN_02600b5c(uVar57,0);
			}
			pSVar37[3] = pIVar38;
			func_0x026009b8(pSVar37.m_Items + 3,pIVar38);
			pSVar40 = System_String.Format("H. late joiner: {0} panes broken from the snapshot ({1} bytes), pieces already lying where they fell ({2} fallen, worst {3:F2} mm), nothing falling",pSVar37);
			Wardraft_Dev_GlassSelfTest.Check(__this_10,bVar11,pSVar40,in_x3);
			pWVar76 = pWStack_c8.__8__4;
			pSVar84 = pWStack_c8.__8__1.ground;
			if ((Wardraft_Dev_GlassSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Dev_GlassSelfTest_<>c_TypeInfo);
			}
			pSVar89 = Wardraft_Dev_GlassSelfTest_<>c.__9__27_22;
			if (pSVar89 == null) {
				if ((Wardraft_Dev_GlassSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Dev_GlassSelfTest_<>c_TypeInfo);
				}
				pWVar91 = Wardraft_Dev_GlassSelfTest_<>c.__9;
				pSVar89 =  func_0x02600c80(System_Func<BreakableGlass,_bool>_TypeInfo);
				System_Func<object,_bool>.ctor(pSVar89,pWVar91, (longlong)Method_Wardraft_Dev_GlassSelfTest_<>c_<RunAll>b__27_22__, 0x0);
				ppSVar24 = &Wardraft_Dev_GlassSelfTest_<>c.__9__27_22;
				*ppSVar24 = pSVar89;
				func_0x026009b8(ppSVar24,pSVar89);
			}
			pWVar60 =  FUN_0316e368(pSVar84,pSVar89,Method_System_Linq_Enumerable_Last<BreakableGlass>__);
			ppWVar77 = &pWVar76.h;
			*ppWVar77 = pWVar60;
			func_0x026009b8(ppWVar77);
			pWVar60 = pWStack_c8.__8__4.h;
			iVar13 = pWVar60.id;
			pUVar41 = UnityEngine_Component.get_transform(pWVar60);
			UVar124 = UnityEngine_Transform.get_forward(pUVar41);
			if ((Wardraft_Maps_MapEvents_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			iVar14 = Wardraft_Maps_MapEvents.get_NowMs();
			fVar98 = -UVar124.x;
			fVar113 = -UVar124.y;
			fVar116 = -UVar124.z;
			WStack_3e0.seed = 0x6f;
			WStack_3e0.impact.y = 0.2;
			WStack_3e0.cause = 0;
			WStack_3e0._5_3_ = 0;
			WStack_3e0.impact.x = 0.3;
			WStack_3e0.actor = 1;
			WStack_3e0.id = iVar13;
			WStack_3e0.vec.x = fVar98;
			WStack_3e0.vec.y = fVar113;
			WStack_3e0.vec.z = fVar116;
			WStack_3e0.timeMs = iVar14;
			Wardraft_Maps_MapBreakables.TestApply(__this_10.mb,&WStack_3e0,true);
			WStack_408.impact.y = -0.2;
			WStack_408.seed = 0xde;
			WStack_408.cause = 0;
			WStack_408._5_3_ = 0;
			WStack_408.impact.x = -0.3;
			WStack_408.actor = 2;
			WStack_408.id = iVar13;
			WStack_408.vec.x = fVar98;
			WStack_408.vec.y = fVar113;
			WStack_408.vec.z = fVar116;
			WStack_408.timeMs = iVar14 + -0x28;
			Wardraft_Maps_MapBreakables.TestApply(__this_10.mb,&WStack_408,true);
			pWVar60 = pWStack_c8.__8__4.h;
			bVar11 = Wardraft_Maps_MapBreakables.TryGetRecord(__this_10.mb,pWVar60.id,&WStack_2c0);
			if (pWStack_c8.__8__1 == null) {
				ThrowNullReferenceException(bVar11);
			}
			pWVar76 = pWStack_c8.__8__4;
			pSVar84 = pWStack_c8.__8__1.ground;
			pSVar42 =  func_0x02600c80(System_Func<BreakableGlass,_bool>_TypeInfo);
			System_Func<object,_bool>.ctor(pSVar42,pWVar76, (longlong)Method_Wardraft_Dev_GlassSelfTest_<>c__DisplayClass27_3_<RunAll>b__23__, 0x0);
			pSVar43 = System_Linq_Enumerable.Where<object>(pSVar84, pSVar42, Method_System_Linq_Enumerable_Where<BreakableGlass>__);
			pIVar38 = System_Linq_Enumerable.Last<object>(pSVar43, Method_System_Linq_Enumerable_Last<BreakableGlass>__);
			WStack_458.id = *(int *)&pIVar38[2].klass;
			uStack_154 = WStack_458.id;
			WStack_430.cause = 0;
			WStack_430._5_3_ = 0;
			WStack_430.impact.x = -0.3;
			WStack_430.impact.y = -0.2;
			WStack_430.seed = 0xde;
			WStack_430.actor = 2;
			WStack_430.id = WStack_458.id;
			WStack_430.vec.x = fVar98;
			WStack_430.vec.y = fVar113;
			WStack_430.vec.z = fVar116;
			WStack_430.timeMs = iVar14 + -0x28;
			Wardraft_Maps_MapBreakables.TestApply(__this_10.mb,&WStack_430,true);
			WStack_458.cause = 0;
			WStack_458._5_3_ = 0;
			WStack_458.impact.x = 0.3;
			WStack_458.impact.y = 0.2;
			WStack_458.seed = 0x6f;
			WStack_458.actor = 1;
			WStack_458.vec.x = fVar98;
			WStack_458.vec.y = fVar113;
			WStack_458.vec.z = fVar116;
			WStack_458.timeMs = iVar14;
			Wardraft_Maps_MapBreakables.TestApply(__this_10.mb,&WStack_458,true);
			Wardraft_Maps_MapBreakables.TryGetRecord(__this_10.mb,*(int *)&pIVar38[2].klass,&WStack_2f0);
			bVar11 = WStack_2c0.seed == 0xde;
			bVar10 = WStack_2f0.seed == 0xde;
			auStack_3a0._0_4_ = WStack_2c0.seed;
			pIVar38 = func_0x02600b74(int_TypeInfo,auStack_3a0);
			pSStack_c0 = CONCAT44(pSStack_c0._4_4_,WStack_2f0.seed);
			pIVar44 = func_0x02600b74(int_TypeInfo,&pSStack_c0);
			fStack_304 = (float)__this_10.mb._Rebuilt_k__BackingField;
			pIVar45 = func_0x02600b74(int_TypeInfo,&fStack_304);
			pSVar40 = System_String.Format("H. two breaks of one pane at once (40 ms apart): both orders end with the earlier break (seeds {0} / {1}, rebuilt {2})",pIVar38,pIVar44,pIVar45);
			Wardraft_Dev_GlassSelfTest.Check(__this_10,bVar11 && bVar10,pSVar40,pIVar45);
			pSVar64 = pWStack_c8._fake_5__9.sent;
			if (pSVar64 == null)
			{
				ThrowNullReferenceException();
			}
			iVar13 = pSVar64._size;
			pSVar64._size = 0;
			pSVar64._version = pSVar64._version + 1;
			if (0 < iVar13) {
				System_Array.Clear(pSVar64._items,0,iVar13);
			}
			pWVar78 = __this_10.mb;
			pSVar46 = func_0x02600adc(byte___TypeInfo,0);
			Wardraft_Maps_MapBreakables.OnMessage(pWVar78,3,0xad,pSVar46);
			pSVar64 = pWStack_c8._fake_5__9.sent;
			if ((Wardraft_Dev_GlassSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Dev_GlassSelfTest_<>c_TypeInfo);
			}
			pSVar85 = Wardraft_Dev_GlassSelfTest_<>c.__9__27_24;
			if (pSVar85 == null) {
				if ((Wardraft_Dev_GlassSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Dev_GlassSelfTest_<>c_TypeInfo);
				}
				pWVar91 = Wardraft_Dev_GlassSelfTest_<>c.__9;
				pSVar85 =  func_0x02600c80(System_Func<ValueTuple<MapEventCode,_byte[],_int>,_bool>_TypeInfo);
				pSVar46 = 0x0;
				FUN_04606d70(pSVar85,pWVar91,Method_Wardraft_Dev_GlassSelfTest_<>c_<RunAll>b__27_24__);
				ppSVar47 = &Wardraft_Dev_GlassSelfTest_<>c.__9__27_24;
				*ppSVar47 = pSVar85;
				func_0x026009b8(ppSVar47,pSVar85);
			}
			bVar12 = FUN_031507f8(pSVar64,pSVar85, Method_System_Linq_Enumerable_Any<ValueTuple<MapEventCode,_byte[],_int>>__);
			Wardraft_Dev_GlassSelfTest.Check(__this_10,(bool)(bVar12 & 1),"H. the master answers a late joiner's state request with a snapshot sent to that player only",pSVar46);
			pWStack_c8.__8__4 = 0x0;
			func_0x026009b8(&pWStack_c8.__8__4,0);
			pWStack_c8._g2_5__13 = 0x0;
			func_0x026009b8(&pWStack_c8._g2_5__13,0);
			(pWStack_c8._msg_5__28).Item2 = 0x0;
			*(undefined8 *)&pWStack_c8._msg_5__28 = 0;
			pWStack_c8._a_5__29 = 0x0;
			*(undefined8 *)&(pWStack_c8._msg_5__28).Item3 = 0;
			func_0x026009b8(&pWStack_c8._a_5__29,0);
			pWStack_c8._snap_5__30 = 0x0;
			func_0x026009b8(&pWStack_c8._snap_5__30,0);
			Wardraft_Dev_GlassSelfTest_<RunAll>d__27.<>m__Finally1(pWStack_c8,method_02);
			pUVar48 =  UnityEngine_Component.get_gameObject(__this_10.bulletTemplate);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			UnityEngine_Object.Destroy(pUVar48);
			Wardraft_Dev_GlassSelfTest.Finish(__this_10,method_03);
		LAB_0294f448:
			bVar11 = false;
			goto LAB_02951044;
		}
		pWStack_c8.__1__state = iVar13;
		bVar11 = true;
		LAB_02951044:
		lVar39 = lStack_300;
		if (lStack_300 != 0) {
			func_0x022910dc(&ppWStack_2f8);
			FUN_025c48c0(lVar39);
		}
		if (*(long *)(lVar3 + 0x28) != lStack_a8) {
			FUN_05699c00();
		}
		return bVar11;
	}

	private void <>m__Finally1()
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_Maps_MapEvents_StaticFields *pWVar4;
		MethodInfo *extraout_x1;
		Wardraft_Maps_IMapEventTransport_o *pWVar5;

		this.__1__state = -1;
		pWVar5 = this._keep_5__8;
		if ((Wardraft_Maps_MapEvents_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Maps_MapEvents_TypeInfo,method);
		}
		Wardraft_Maps_MapEvents.Transport = pWVar5;
		pWVar4 = Wardraft_Maps_MapEvents_TypeInfo.static_fields;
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_GlassSelfTest_<RunAll>d__27_System_Collections_IEnumerator_Reset__);
		FUN_02600b5c(__this_00,uVar1);
	}

	[DebuggerHidden]
	private object System.Collections.IEnumerator.get_Current()
	{
		return this.__2__current;
	}
}

// Namespace: Wardraft.Dev
public class GlassSelfTest : MonoBehaviour // TypeDefIndex: 965
{
	// Fields
	[CompilerGenerated]
	private static bool <Running>k__BackingField; // 0x0
	[CompilerGenerated]
	private static string <LastReport>k__BackingField; // 0x8
	[CompilerGenerated]
	private static int <Failures>k__BackingField; // 0x10
	[CompilerGenerated]
	private static float <GrenadeBreakMs>k__BackingField; // 0x14
	[CompilerGenerated]
	private static int <GrenadeBroke>k__BackingField; // 0x18
	private StringBuilder log; // 0x20
	private MapBreakables mb; // 0x28
	private MapDefinition map; // 0x30
	private Bullet bulletTemplate; // 0x38
	private static readonly RaycastHit[] los; // 0x20

	// Properties
	public static bool Running { get; set; }
	public static string LastReport { get; set; }
	public static int Failures { get; set; }
	public static float GrenadeBreakMs { get; set; }
	public static int GrenadeBroke { get; set; }

	// Methods

	[CompilerGenerated]
	public static bool get_Running()
	{
		if ((Wardraft_Dev_GlassSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_GlassSelfTest._Running_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_Running(bool value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_GlassSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_GlassSelfTest_TypeInfo,method);
		}
		Wardraft_Dev_GlassSelfTest._Running_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public static string get_LastReport()
	{
		if ((Wardraft_Dev_GlassSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_GlassSelfTest._LastReport_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_LastReport(string value)
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		System_String_o **ppSVar4;
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_GlassSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_GlassSelfTest_TypeInfo,method);
		}
		ppSVar4 = &Wardraft_Dev_GlassSelfTest._LastReport_k__BackingField;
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
		if ((Wardraft_Dev_GlassSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_GlassSelfTest._Failures_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_Failures(int value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_GlassSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_GlassSelfTest_TypeInfo,method);
		}
		Wardraft_Dev_GlassSelfTest._Failures_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public static float get_GrenadeBreakMs()
	{
		if ((Wardraft_Dev_GlassSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_GlassSelfTest._GrenadeBreakMs_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_GrenadeBreakMs(float value)
	{
		if ((Wardraft_Dev_GlassSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		Wardraft_Dev_GlassSelfTest._GrenadeBreakMs_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public static int get_GrenadeBroke()
	{
		if ((Wardraft_Dev_GlassSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_GlassSelfTest._GrenadeBroke_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_GrenadeBroke(int value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_GlassSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_GlassSelfTest_TypeInfo,method);
		}
		Wardraft_Dev_GlassSelfTest._GrenadeBroke_k__BackingField = value;
		return;
	}

	[ContextMenu("Run")]
	public void Run()
	{
		bool bVar1;
		System_Collections_IEnumerator_o *pSVar2;
		ulong uVar3;
		undefined8 uVar4;
		undefined8 uVar5;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *method_00;

		if ((Wardraft_Dev_GlassSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_GlassSelfTest_TypeInfo,method);
			method = extraout_x1_00;
		}
		if ((Wardraft_Dev_GlassSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_GlassSelfTest_TypeInfo,method);
			method = extraout_x1_02;
		}
		if (Wardraft_Dev_GlassSelfTest._Running_k__BackingField == false) {
			if ((UnityEngine_Application_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Application_TypeInfo,method);
			}
			bVar1 = UnityEngine_Application.get_isPlaying();
			if (bVar1) {
				pSVar2 = Wardraft_Dev_GlassSelfTest.RunAll(this,method_00);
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
					uVar3 = (*pcRam0000000005e1aed0)(this);
					if ((uVar3 & 1) != 0) {
						if (pcRam0000000005e1aee0 == (code *)0x0) {
							pcRam0000000005e1aee0 = (code *)func_0x026009d0(&UNK_01178275 /* constant table: int[] {1953066581, 1735279993, 778399337, 1869508429} */);
						}
						(*pcRam0000000005e1aee0)(this,pSVar2);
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
		}
		return;
	}

	private void Check(bool ok, string line)
	{
		int iVar1;
		uint uVar2;
		ushort uVar3;
		int iVar4;
		System_String_o *pSVar5;
		System_String_o **ppSVar6;
		System_Text_StringBuilder_o *__this_00;
		System_Char_array *pSVar7;

		if (ok) {
			ppSVar6 = &"PASS ";
		}
		else {
			if ((Wardraft_Dev_GlassSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Dev_GlassSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			iVar1 = Wardraft_Dev_GlassSelfTest._Failures_k__BackingField;
			if ((Wardraft_Dev_GlassSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_Dev_GlassSelfTest._Failures_k__BackingField = iVar1 + 1;
			ppSVar6 = &"FAIL ";
		}
		__this_00 = this.log;
		pSVar5 = System_String.Concat(*ppSVar6,line);
		System_Text_StringBuilder.Append(__this_00,pSVar5);
		pSVar5 = FUN_04b97924(0);
		if (pSVar5 != null) {
			pSVar7 = __this_00.m_ChunkChars;
			uVar2 = __this_00.m_ChunkLength;
			iVar1 = pSVar5._stringLength;
			if ((int)(iVar1 + uVar2) < (int)pSVar7.Length) {
				if (iVar1 < 3) {
					if (0 < iVar1) {
						uVar3 = System_String.get_Chars(pSVar5,0);
						if ((uint)pSVar7.Length <= uVar2) {
		LAB_049bf2fc:
							ThrowIndexOutOfRangeException();
						}
						pSVar7[(int)uVar2] = uVar3;
						if (1 < iVar1) {
							uVar3 = System_String.get_Chars(pSVar5,1);
							if ((uint)pSVar7.Length <= uVar2 + 1) goto LAB_049bf2fc;
							pSVar7[(int)(uVar2 + 1)] = uVar3;
						}
					}
				}
				else {
					iVar4 = FUN_04a69330(0);
					if ((uint)pSVar7.Length <= uVar2) goto LAB_049bf2fc;
				}
				__this_00.m_ChunkLength = iVar1 + uVar2;
			}
			else {
				FUN_049bf300(__this_00,pSVar5);
			}
		}
		return;
	}

	[IteratorStateMachine(typeof(GlassSelfTest.<RunAll>d__27))]
	private IEnumerator RunAll()
	{
		System_Collections_IEnumerator_o *__this_00;
		MethodInfo *extraout_x1;

		__this_00 =  func_0x02600c80(Wardraft_Dev_GlassSelfTest_<RunAll>d__27_TypeInfo,method);
		System_Object.ctor(__this_00);
		*(undefined4 *)&__this_00.field_0x10 = 0;
		__this_00[1].monitor = this;
		func_0x026009b8(&__this_00[1].monitor,this);
		return __this_00;
	}

	private static float Worst(List<Vector3> a, List<Vector3> b)
	{
		int index;
		float fVar1;
		float fVar2;
		float fVar3;
		float fVar4;
		UnityEngine_Vector3_o UVar5;
		UnityEngine_Vector3_o UVar6;

		if ((a != null) && (b != null)) {
			fVar4 = 9.0;
			if (a._size == b._size) {
				if (a._size < 1) {
					fVar4 = 0.0;
				}
				else {
					index = 0;
					fVar4 = 0.0;
					do {
						UVar5 = System_Collections_Generic_List<Vector3>.get_Item(a,index, Method_System_Collections_Generic_List<Vector3>_get_Item__);
						UVar6 = System_Collections_Generic_List<Vector3>.get_Item(b,index, Method_System_Collections_Generic_List<Vector3>_get_Item__);
						if ((System_Math_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						fVar1 = UVar5.x - UVar6.x;
						fVar2 = UVar5.y - UVar6.y;
						fVar3 = UVar5.z - UVar6.z;
						fVar1 = SQRT(fVar3 * fVar3 + fVar1 * fVar1 + fVar2 * fVar2);
						index = index + 1;
						if (fVar4 <= fVar1) {
							fVar4 = fVar1;
						}
					} while (index < a._size);
				}
			}
			return fVar4;
		}
		ThrowNullReferenceException();
	}

	private Vector3 BestBlastPoint(int min, out int count)
	{
		uint uVar1;
		bool bVar2;
		UnityEngine_Transform_o *target;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *method_00;
		Wardraft_Maps_MapDefinition_o *pWVar3;
		UnityEngine_Vector3_StaticFields *pUVar4;
		uint uVar5;
		Wardraft_Maps_BreakableGlass_array *pWVar6;
		Wardraft_Maps_BreakableGlass_o *g;
		int iVar7;
		int iVar8;
		float fVar9;
		float fVar10;
		float fVar11;
		float fVar12;
		float fVar13;
		float fVar14;
		float fVar15;
		UnityEngine_Vector3_o origin;
		UnityEngine_Vector3_o UVar16;
		UnityEngine_Vector3_o from;
		UnityEngine_Vector3_o UVar17;
		float fStack_e8;
		float fStack_e4;
		float fStack_e0;
		Wardraft_Maps_PlayableArea_o WStack_c0;
		UnityEngine_Vector3_o blast;

		if ((Wardraft_Maps_MapBreakables_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		fVar9 = Wardraft_Maps_MapBreakables.BlastRadius();
		pWVar3 = this.map;
		if (pWVar3 == null) {
		LAB_02949a64:
			ThrowNullReferenceException();
		}
		fStack_e8 = (pWVar3.area).center.x;
		fStack_e4 = (pWVar3.area).center.y;
		fStack_e0 = (pWVar3.area).center.z;
		*count = 0;
		WStack_c0.ceiling = (pWVar3.area).ceiling;
		WStack_c0.tolerance = (pWVar3.area).tolerance;
		WStack_c0._16_8_ = *(undefined8 *)&(pWVar3.area).size.y;
		WStack_c0._8_8_ = *(undefined8 *)&(pWVar3.area).center.z;
		WStack_c0.center.x = (pWVar3.area).center.x;
		WStack_c0.center.y = (pWVar3.area).center.y;
		fVar10 = Wardraft_Maps_PlayableArea.get_MinX(&WStack_c0);
		fVar10 = fVar10 + 4.0;
		fVar11 = Wardraft_Maps_PlayableArea.get_MaxX(&WStack_c0);
		if (fVar10 < fVar11 + -4.0) {
			iVar8 = 0x7fffffff;
			do {
				fVar11 = Wardraft_Maps_PlayableArea.get_MinZ(&WStack_c0);
				fVar11 = fVar11 + 4.0;
				fVar12 = Wardraft_Maps_PlayableArea.get_MaxZ(&WStack_c0);
				if (fVar11 < fVar12 + -4.0) {
					do {
						fVar12 = WStack_c0.groundY;
						UVar16 = UnityEngine_Vector3.upVector;
						if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						fVar12 = fVar12 + 0.4;
						origin.y = fVar12;
						origin.x = fVar10;
						origin.z = fVar11;
						bVar2 = UnityEngine_Physics.Raycast(origin,UVar16,30.0,1,1);
						if (!bVar2) {
							if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							UVar16.y = fVar12;
							UVar16.x = fVar10;
							UVar16.z = fVar11;
							bVar2 = UnityEngine_Physics.CheckSphere(UVar16,0.35,1,1);
							if (!bVar2) {
								if ((this.mb == null) || (pWVar6 = this.mb.glass, pWVar6 == null)) goto LAB_02949a64;
								uVar1 = (uint)pWVar6.Length;
								if ((int)uVar1 < 1) {
									iVar7 = 0;
								}
								else {
									uVar5 = 0;
									iVar7 = 0;
									do {
										g = pWVar6[(int)uVar5];
										if (g == null) goto LAB_02949a64;
										if (g._Broken_k__BackingField == false) {
											if ((Wardraft_Maps_MapBreakables_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c();
											}
											blast.y = fVar12;
											blast.x = fVar10;
											blast.z = fVar11;
											UVar16 = Wardraft_Maps_MapBreakables.WindowMouth(g,blast);
											fVar13 = UVar16.x - fVar10;
											fVar14 = UVar16.y - fVar12;
											fVar15 = UVar16.z - fVar11;
											if (fVar15 * fVar15 + fVar13 * fVar13 + fVar14 * fVar14 <= fVar9 * fVar9) {
												pUVar4 = UnityEngine_Vector3_TypeInfo.static_fields;
												fVar13 = (pUVar4.upVector).x;
												fVar15 = (pUVar4.upVector).y;
												fVar14 = (pUVar4.upVector).z;
												target = UnityEngine_Component.get_transform(g);
												method_00 = extraout_x1;
												if ((Wardraft_Dev_GlassSelfTest_TypeInfo._2).cctor_finished == 0) {
													func_0x02600b6c(Wardraft_Dev_GlassSelfTest_TypeInfo);
													method_00 = extraout_x1_00;
												}
												from.x = fVar10 + fVar13 * 0.15;
												from.y = fVar12 + fVar15 * 0.15;
												from.z = fVar11 + fVar14 * 0.15;
												bVar2 = Wardraft_Dev_GlassSelfTest.Sees(from,UVar16,target,method_00);
												iVar7 = iVar7 + (uint)bVar2;
											}
										}
										uVar1 = (uint)pWVar6.Length;
										uVar5 = uVar5 + 1;
									} while ((int)uVar5 < (int)uVar1);
								}
								if ((min <= iVar7) && (iVar7 < iVar8)) {
									iVar8 = iVar7;
									fStack_e8 = fVar10;
									fStack_e4 = fVar12;
									fStack_e0 = fVar11;
								}
							}
						}
						fVar11 = fVar11 + 1.5;
						fVar12 = Wardraft_Maps_PlayableArea.get_MaxZ(&WStack_c0);
					} while (fVar11 < fVar12 + -4.0);
				}
				fVar10 = fVar10 + 1.5;
				fVar11 = Wardraft_Maps_PlayableArea.get_MaxX(&WStack_c0);
			} while (fVar10 < fVar11 + -4.0);
			if (iVar8 != 0x7fffffff) goto LAB_02949a20;
		}
		iVar8 = 0;
		LAB_02949a20:
		*count = iVar8;
		UVar17.y = fStack_e4;
		UVar17.x = fStack_e8;
		UVar17.z = fStack_e0;
		return UVar17;
	}

	private static bool Sees(Vector3 from, Vector3 to, Transform target)
	{
		float maxDistance;
		bool bVar1;
		bool bVar2;
		uint uVar3;
		UnityEngine_Collider_o *this;
		UnityEngine_Transform_o *__this_00;
		UnityEngine_Object_o *x;
		MethodInfo *extraout_x1;
		UnityEngine_RaycastHit_array *pUVar4;
		ulong uVar5;
		long lVar6;
		float fVar7;
		float fVar8;
		float fVar9;
		float fVar10;
		UnityEngine_Vector3_o direction;

		fVar9 = to.x - from.x;
		fVar7 = to.y - from.y;
		fVar8 = to.z - from.z;
		if ((System_Math_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		fVar10 = SQRT(fVar8 * fVar8 + fVar9 * fVar9 + fVar7 * fVar7);
		if ((Wardraft_Dev_GlassSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pUVar4 = Wardraft_Dev_GlassSelfTest.los;
		maxDistance = fVar10 + -0.03;
		if (fVar10 + -0.03 <= 0.0) {
			maxDistance = 0.0;
		}
		if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		direction.y = fVar7 / fVar10;
		direction.x = fVar9 / fVar10;
		direction.z = fVar8 / fVar10;
		uVar3 = UnityEngine_Physics.RaycastNonAlloc(from,direction,pUVar4,maxDistance,1,1);
		if ((int)uVar3 < 1) {
			bVar1 = false;
		}
		else {
			uVar5 = 0;
			bVar1 = true;
			lVar6 = 0x20;
			do {
				if ((Wardraft_Dev_GlassSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pUVar4 = Wardraft_Dev_GlassSelfTest.los;
				if (pUVar4 == null) {
		LAB_02949ce0:
					ThrowNullReferenceException();
				}
				this = UnityEngine_RaycastHit.get_collider(((long)pUVar4.m_Items + lVar6 + -0x20));
				if ((this == null) || (__this_00 = UnityEngine_Component.get_transform(this), __this_00 == null)) goto LAB_02949ce0;
				bVar2 = UnityEngine_Transform.IsChildOf(__this_00,target);
				if (!bVar2) {
					x =  UnityEngine_Component.GetComponent<object>(this,  Method_UnityEngine_Component_GetComponent<BreakableGlass>__);
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(UnityEngine_Object_TypeInfo);
					}
					bVar2 = UnityEngine_Object.op_Inequality(x,null);
					if (!bVar2) break;
				}
				uVar5 = uVar5 + 1;
				bVar1 = uVar5 < uVar3;
				lVar6 = lVar6 + 0x2c;
			} while (uVar3 != uVar5);
		}
		return (bool)(~bVar1 & 1);
	}

	private void Finish()
	{
		Il2CppObject *arg0;
		System_String_o *pSVar1;
		System_String_o **ppSVar2;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		System_Text_StringBuilder_o *pSVar3;
		int iStack_34;

		pSVar3 = this.log;
		if ((Wardraft_Dev_GlassSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_GlassSelfTest_TypeInfo,method);
			method = extraout_x1_00;
		}
		if ((Wardraft_Dev_GlassSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_GlassSelfTest_TypeInfo,method);
			method = extraout_x1_02;
		}
		pSVar1 = "ALL CHECKS PASSED.";
		if (Wardraft_Dev_GlassSelfTest._Failures_k__BackingField != 0) {
			if ((Wardraft_Dev_GlassSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Dev_GlassSelfTest_TypeInfo,method);
			}
			if ((Wardraft_Dev_GlassSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			iStack_34 = Wardraft_Dev_GlassSelfTest._Failures_k__BackingField;
			arg0 = func_0x02600b74(int_TypeInfo,&iStack_34);
			pSVar1 = System_String.Format("{0} CHECK(S) FAILED.",arg0);
		}
		if (pSVar3 != null) {
			System_Text_StringBuilder.AppendLine(pSVar3,pSVar1);
			pSVar3 = this.log;
			if (pSVar3 != null) {
				pSVar1 =  (*(pSVar3.klass.vtable)._3_ToString.methodPtr) (pSVar3,(pSVar3.klass.vtable)._3_ToString.method);
				if ((Wardraft_Dev_GlassSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Dev_GlassSelfTest_TypeInfo);
				}
				if ((Wardraft_Dev_GlassSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				ppSVar2 = &Wardraft_Dev_GlassSelfTest._LastReport_k__BackingField;
				*ppSVar2 = pSVar1;
				func_0x026009b8(ppSVar2,pSVar1);
				if ((Wardraft_Dev_GlassSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pSVar1 = Wardraft_Dev_GlassSelfTest._LastReport_k__BackingField;
				if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Debug_TypeInfo);
				}
				UnityEngine_Debug.Log(pSVar1);
				if ((Wardraft_Dev_GlassSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_Dev_GlassSelfTest._Running_k__BackingField = false;
				return;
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
		System_String_o **ppSVar4;

		ppSVar4 = &Wardraft_Dev_GlassSelfTest._LastReport_k__BackingField;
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

