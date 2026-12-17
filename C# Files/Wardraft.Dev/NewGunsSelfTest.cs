// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
[DefaultMember("Item")]
private class NewGunsSelfTest.World // TypeDefIndex: 1322
{
	// Fields
	public string name; // 0x10
	public FakeItemServer.Client client; // 0x18
	public ItemNetwork core; // 0x20
	public Vector3 origin; // 0x28
	public Transform root; // 0x38
	public HandGrabber right; // 0x40
	public HandGrabber left; // 0x48
	public readonly Dictionary<int, NetworkedGrabbable> items; // 0x50

	// Properties
	public NetworkedGrabbable Item { get; }

	// Methods

	public NetworkedGrabbable get_Item(int id)
	{
		MethodInfo *pMVar1;
		uint uVar2;
		System_Collections_Generic_Dictionary_int__NetworkedGrabbable__o *pSVar3;
		Wardraft_Network_Items_NetworkedGrabbable_o *pWVar4;
		undefined8 uVar5;
		System_Collections_Generic_Dictionary_Entry_TKey__TValue__array *pSVar6;
		int iStack_24;

		pMVar1 = Method_System_Collections_Generic_Dictionary<int,_NetworkedGrabbable>_get_Item__;
		pSVar3 = this.items;
		uVar2 = FUN_04258e20(pSVar3,id, *(undefined8 *) (*(long *)(*(long *)(Method_System_Collections_Generic_Dictionary<int,_NetworkedGrabbable>_get_Item__ + 0x20) + 0xc0) + 0xf8));
		if ((int)uVar2 < 0) {
			iStack_24 = id;
			uVar5 = func_0x02600b74(*(undefined8 *)(*(long *)(*(long *)(pMVar1 + 0x20) + 0xc0) + 0x70), &iStack_24);
			FUN_04b71fa0(uVar5,0);
			pWVar4 = 0x0;
		}
		else {
			pSVar6 = pSVar3._entries;
			pWVar4 = pSVar6[uVar2].value;
		}
		return pWVar4;
	}

	public Gun Gun(int id)
	{
		MethodInfo *pMVar1;
		Il2CppObject *pIVar2;
		System_Type_o *pSVar3;
		long lVar4;
		System_RuntimeTypeHandle_o handle;
		undefined8 uStack_28;

		if ((this.items != null) && (pIVar2 = System_Collections_Generic_Dictionary<int,_object>.get_Item(this.items,id,  Method_System_Collections_Generic_Dictionary<int,_NetworkedGrabbable>_get_Item__), pMVar1 = Method_UnityEngine_Component_GetComponent<Gun>__, pIVar2 != null)) {
			lVar4 = *(long *)(Method_UnityEngine_Component_GetComponent<Gun>__ + 0x38);
			if (lVar4 == 0) {
				func_0x02600a0c(&System_Type_TypeInfo);
				lVar4 = *(long *)(pMVar1 + 0x38);
				if (lVar4 == 0) {
					func_0x025e3510(pMVar1);
					lVar4 = *(long *)(pMVar1 + 0x38);
				}
			}
			uStack_28 = 0;
			handle.value = *(longlong *)(lVar4 + 8);
			if ((System_Type_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar3 = System_Type.GetTypeFromHandle(handle);
			FUN_05460f28(pIVar2,pSVar3,&uStack_28,0);
			return 0x0;
		}
		ThrowNullReferenceException();
	}

	public Magazine Mag(int id)
	{
		MethodInfo *pMVar1;
		bool bVar2;
		UnityEngine_Object_o *x;
		Il2CppObject *pIVar3;
		System_Type_o *pSVar4;
		long lVar5;
		System_RuntimeTypeHandle_o handle;
		undefined8 uStack_28;

		if (this.items != null) {
			x =  System_Collections_Generic_Dictionary<int,_object>.get_Item(this.items,id,  Method_System_Collections_Generic_Dictionary<int,_NetworkedGrabbable>_get_Item__);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar2 = UnityEngine_Object.op_Inequality(x,null);
			if (!bVar2) {
				return 0x0;
			}
			if ((this.items != null) && (pIVar3 = System_Collections_Generic_Dictionary<int,_object>.get_Item(this.items,id, Method_System_Collections_Generic_Dictionary<int,_NetworkedGrabbable>_get_Item__), pMVar1 = Method_UnityEngine_Component_GetComponent<Magazine>__, pIVar3 != null)) {
				lVar5 = *(long *)(Method_UnityEngine_Component_GetComponent<Magazine>__ + 0x38);
				if (lVar5 == 0) {
					func_0x02600a0c(&System_Type_TypeInfo);
					lVar5 = *(long *)(pMVar1 + 0x38);
					if (lVar5 == 0) {
						func_0x025e3510(pMVar1);
						lVar5 = *(long *)(pMVar1 + 0x38);
					}
				}
				uStack_28 = 0;
				handle.value = *(longlong *)(lVar5 + 8);
				if ((System_Type_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pSVar4 = System_Type.GetTypeFromHandle(handle);
				FUN_05460f28(pIVar3,pSVar4,&uStack_28,0);
				return 0x0;
			}
		}
		ThrowNullReferenceException();
	}

	public void .ctor()
	{
		System_Collections_Generic_Dictionary_int__NetworkedGrabbable__o *__this_00;
		MethodInfo *extraout_x1;

		__this_00 =  func_0x02600c80(System_Collections_Generic_Dictionary<int,_NetworkedGrabbable>_TypeInfo,method);
		System_Collections_Generic_Dictionary<int,_object>.ctor(__this_00,  Method_System_Collections_Generic_Dictionary<int,_NetworkedGrabbable>__ctor__);
		this.items = __this_00;
		func_0x026009b8(&this.items,__this_00);
		return;
	}
}

// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class NewGunsSelfTest.<>c // TypeDefIndex: 1323
{
	// Fields
	public static readonly NewGunsSelfTest.<>c <>9; // 0x0
	public static Func<int, bool, Transform> <>9__34_0; // 0x8

	// Methods

	private static void .cctor()
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_Dev_NewGunsSelfTest___c_o *this;
		Wardraft_Dev_NewGunsSelfTest___c_StaticFields *pWVar4;

		this =  func_0x02600c80(Wardraft_Dev_NewGunsSelfTest_<>c_TypeInfo);
		System_Object.ctor(this);
		Wardraft_Dev_NewGunsSelfTest_<>c.__9 = this;
		pWVar4 = Wardraft_Dev_NewGunsSelfTest_<>c_TypeInfo.static_fields;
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

	internal Transform <MakeWorld>b__34_0(int a, bool left)
	{
		return 0x0;
	}
}

// Namespace: 
[CompilerGenerated]
private struct NewGunsSelfTest.<>c__DisplayClass34_0 // TypeDefIndex: 1324
{
	// Fields
	public ItemPrefabLibrary lib; // 0x0
	public NewGunsSelfTest.World w; // 0x8
}

// Namespace: 
[CompilerGenerated]
private sealed class NewGunsSelfTest.<>c__DisplayClass48_0 // TypeDefIndex: 1325
{
	// Fields
	public int shots; // 0x10

	// Methods

	public void .ctor()
	{
		return;
	}

	internal void <WrenReload>g__F|0(ShotInfo s)
	{
		this.shots = this.shots + 1;
		return;
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class NewGunsSelfTest.<>c__DisplayClass49_0 // TypeDefIndex: 1326
{
	// Fields
	public int shots; // 0x10

	// Methods

	public void .ctor()
	{
		return;
	}

	internal void <HornetTest>g__F|0(ShotInfo s)
	{
		this.shots = this.shots + 1;
		return;
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class NewGunsSelfTest.<>c__DisplayClass50_0 // TypeDefIndex: 1327
{
	// Fields
	public int shots; // 0x10

	// Methods

	public void .ctor()
	{
		return;
	}

	internal void <OspreyTest>g__F|0(ShotInfo s)
	{
		this.shots = this.shots + 1;
		return;
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class NewGunsSelfTest.<>c__DisplayClass51_0 // TypeDefIndex: 1328
{
	// Fields
	public int shots; // 0x10
	public int clicks; // 0x14

	// Methods

	public void .ctor()
	{
		return;
	}

	internal void <BadgerTest>g__F|0(ShotInfo s)
	{
		this.shots = this.shots + 1;
		return;
	}

	internal void <BadgerTest>g__C|1()
	{
		this.clicks = this.clicks + 1;
		return;
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class NewGunsSelfTest.<>c__DisplayClass51_1 // TypeDefIndex: 1329
{
	// Fields
	public int fired; // 0x10
	public StringBuilder seq; // 0x18
	public int firstClick; // 0x20

	// Methods

	public void .ctor()
	{
		return;
	}

	internal void <BadgerTest>g__F2|2(ShotInfo s)
	{
		int iVar1;
		uint uVar2;
		System_String_o *__this_00;
		ushort uVar3;
		int iVar4;
		System_Text_StringBuilder_o *pSVar5;
		Wardraft_Weapons_ShotInfo_o *extraout_x1;
		System_Char_array *pSVar6;

		pSVar5 = this.seq;
		this.fired = this.fired + 1;
		__this_00 = "B";
		if (pSVar5 == null) {
			ThrowNullReferenceException(0,s);
		}
		if ("B" != null) {
			pSVar6 = pSVar5.m_ChunkChars;
			if (pSVar6 == null) {
				ThrowNullReferenceException(pSVar5,"B",0);
			}
			uVar2 = pSVar5.m_ChunkLength;
			iVar1 = "B"._stringLength;
			if ((int)(iVar1 + uVar2) < (int)pSVar6.Length) {
				if (iVar1 < 3) {
					if (0 < iVar1) {
						uVar3 = System_String.get_Chars("B",0);
						if ((uint)pSVar6.Length <= uVar2) {
		LAB_049bf2fc:
							ThrowIndexOutOfRangeException();
						}
						pSVar6[(int)uVar2] = uVar3;
						if (1 < iVar1) {
							uVar3 = System_String.get_Chars(__this_00,1);
							if ((uint)pSVar6.Length <= uVar2 + 1) goto LAB_049bf2fc;
							pSVar6[(int)(uVar2 + 1)] = uVar3;
						}
					}
				}
				else {
					iVar4 = FUN_04a69330(0);
					if ((uint)pSVar6.Length <= uVar2) goto LAB_049bf2fc;
				}
				pSVar5.m_ChunkLength = iVar1 + uVar2;
			}
			else {
				FUN_049bf300(pSVar5,"B");
			}
		}
		return;
	}

	internal void <BadgerTest>g__C2|3()
	{
		MethodInfo *extraout_x1;

		if (this.seq != null) {
			System_Text_StringBuilder.Append(this.seq,"c");
			if (this.firstClick < 0) {
				this.firstClick = this.fired;
			}
			return;
		}
		ThrowNullReferenceException(0,method);
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class NewGunsSelfTest.<BadgerTest>d__51 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 1330
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public NewGunsSelfTest <>4__this; // 0x20
	public NewGunsSelfTest.World A; // 0x28
	public NewGunsSelfTest.World B; // 0x30
	private NewGunsSelfTest.<>c__DisplayClass51_0 <>8__1; // 0x38
	private NewGunsSelfTest.<>c__DisplayClass51_1 <>8__2; // 0x40
	private Gun <gun>5__2; // 0x48
	private Revolver <rev>5__3; // 0x50
	private float <t0>5__4; // 0x58
	private int <landed>5__5; // 0x5C
	private int <pulls>5__6; // 0x60
	private int <firedOn>5__7; // 0x64
	private ValueTuple<int, int>[] <>7__wrap7; // 0x68
	private int <>7__wrap8; // 0x70
	private int <ch>5__10; // 0x74
	private Magazine <round>5__11; // 0x78
	private float[] <>7__wrap11; // 0x80
	private float <gap>5__13; // 0x88
	private int <before>5__14; // 0x8C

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
		uint uVar1;
		Il2CppType *handle;
		byte bVar2;
		bool bVar3;
		bool ok;
		ushort uVar4;
		ushort uVar5;
		ushort uVar6;
		int iVar7;
		int iVar8;
		UnityEngine_Transform_o *pUVar9;
		Wardraft_Dev_NewGunsSelfTest_World_o *__this_00;
		Wardraft_Network_Items_NetworkedGrabbable_o *item;
		UnityEngine_Transform_o *pUVar10;
		System_Text_StringBuilder_o *pSVar11;
		System_Type_o *__this_01;
		System_Reflection_MethodInfo_o *__this_02;
		System_Object_array *pSVar12;
		long lVar13;
		System_Collections_IEnumerator_o *pSVar14;
		System_Action_ShotInfo__o *pSVar15;
		System_Action_o *pSVar16;
		Il2CppObject *pIVar17;
		Il2CppObject *pIVar18;
		Il2CppObject *arg2;
		System_String_o *pSVar19;
		Wardraft_Dev_NewGunsSelfTest_o *__this_03;
		Wardraft_Weapons_Magazine_o *pWVar20;
		System_Collections_Generic_Dictionary_int__NetworkedGrabbable__o *pSVar21;
		UnityEngine_Object_o *x;
		UnityEngine_Component_o *__this_04;
		UnityEngine_GameObject_o *__this_05;
		undefined8 uVar22;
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
		MethodInfo *extraout_x1_09;
		MethodInfo *extraout_x1_10;
		MethodInfo *extraout_x1_11;
		MethodInfo *extraout_x1_12;
		MethodInfo *extraout_x1_13;
		MethodInfo *extraout_x1_14;
		MethodInfo *extraout_x1_15;
		MethodInfo *extraout_x1_16;
		System_ValueTuple_int__int__o SVar23;
		MethodInfo *extraout_x1_17;
		MethodInfo *extraout_x1_18;
		MethodInfo *in_x2;
		MethodInfo *in_x3;
		MethodInfo *pMVar24;
		uint uVar25;
		UnityEngine_Vector3_StaticFields *pUVar26;
		Wardraft_Weapons_GunData_o *pWVar27;
		System_ValueTuple_int__int__array *pSVar28;
		System_Single_array *pSVar29;
		Wardraft_Dev_NewGunsSelfTest_o *__this_06;
		System_Text_StringBuilder_o **ppSVar30;
		Wardraft_Weapons_Revolver_o *pWVar31;
		Wardraft_Interaction_HandGrabber_o *pWVar32;
		Wardraft_Weapons_Magazine_o **ppWVar33;
		Wardraft_Weapons_Revolver_o **ppWVar34;
		System_Reflection_PropertyInfo_o *pSVar35;
		Wardraft_Weapons_Gun_o *pWVar36;
		Wardraft_Dev_NewGunsSelfTest___c__DisplayClass51_1_o **ppWVar37;
		Wardraft_Interaction_Grabbable_o *g;
		Wardraft_Weapons_Gun_o **ppWVar38;
		Wardraft_Dev_NewGunsSelfTest___c__DisplayClass51_0_o *pWVar39;
		Wardraft_Network_Items_ItemNetwork_o *__this_07;
		Wardraft_Dev_NewGunsSelfTest___c__DisplayClass51_1_o *pWVar40;
		float fVar41;
		float fVar42;
		float in_s2;
		UnityEngine_Vector3_o UVar43;
		UnityEngine_Quaternion_o value;
		System_ValueTuple_int__int__o SStack_80;
		float fStack_78;
		undefined1 auStack_74 [4];
		System_ValueTuple_int__int__o SStack_70;
		float fStack_64;

		if (0x20 < (uint)this.__1__state) {
			return false;
		}
		__this_06 = this.__4__this;
		switch(this.__1__state) {
		case 0:
			this.__1__state = -1;
			pWVar39 =  func_0x02600c80(Wardraft_Dev_NewGunsSelfTest_<>c__DisplayClass51_0_TypeInfo);
			System_Object.ctor(pWVar39);
			this.__8__1 = pWVar39;
			func_0x026009b8(&this.__8__1,pWVar39);
			if ((__this_06 != null) && (__this_06.report != null)) {
				pMVar24 = 0x0;
				System_Text_StringBuilder.AppendLine(__this_06.report,"Badger revolver");
				if (this.A != null) {
					pWVar36 = Wardraft_Dev_NewGunsSelfTest_World.Gun(this.A,0x30,pMVar24);
					ppWVar38 = &this._gun_5__2;
					*ppWVar38 = pWVar36;
					func_0x026009b8(ppWVar38,pWVar36);
					if (*ppWVar38 != null) {
						ppWVar34 = &this._rev_5__3;
						*ppWVar34 = (*ppWVar38).revolver;
						func_0x026009b8(ppWVar34);
						if (this._gun_5__2 != null) {
							iVar8 = Wardraft_Combat_WeaponDamage.Compute(this._gun_5__2.data,0,1,5.0);
							if (*ppWVar38 != null) {
								iVar7 = Wardraft_Combat_WeaponDamage.Compute((*ppWVar38).data,1,0,5.0);
								pWVar31 = *ppWVar34;
								if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c(UnityEngine_Object_TypeInfo);
								}
								bVar3 = UnityEngine_Object.op_Inequality(pWVar31,null);
								ok = false;
								if ((bVar3) && (iVar8 == 0x4e)) {
									if (iVar7 < 100) {
										ok = false;
									}
									else {
										if ((*ppWVar38 == null) || (pWVar27 = (*ppWVar38).data, pWVar27 == null)) break;
										ok = System_String.op_Equality(pWVar27.pouchItemKey,"BadgerRound");
									}
								}
								SStack_80.Item1 = iVar8;
								pIVar17 = func_0x02600b74(int_TypeInfo,&SStack_80);
								SStack_70.Item1 = iVar7;
								pIVar18 = func_0x02600b74(int_TypeInfo,&SStack_70);
								pMVar24 = 0x0;
								pSVar19 = System_String.Format("revolver, Siege {0} body / head kill ({1}), pouch gives single rounds",pIVar17,pIVar18);
								if (__this_06 != null) {
									Wardraft_Dev_NewGunsSelfTest.Check(__this_06,ok,pSVar19,pMVar24);
									pWVar31 = *ppWVar34;
									if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									bVar3 = UnityEngine_Object.op_Equality(pWVar31,null);
									if (bVar3) {
										return false;
									}
									if (*ppWVar34 != null) {
										Wardraft_Weapons_Revolver.SetAll(*ppWVar34,0);
										pSVar14 = Wardraft_Dev_NewGunsSelfTest.GrabGun(__this_06,this.A,0x30,pMVar24);
										this.__2__current = pSVar14;
										func_0x026009b8(&this.__2__current,pSVar14);
										this.__1__state = 1;
										return true;
									}
								}
							}
						}
					}
				}
			}
			break;
		case 1:
			this.__1__state = -1;
			if (this.A == null) break;
			pWVar32 = this.A.right;
			if ((Wardraft_Dev_NewGunsSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				method = extraout_x1_00;
			}
			pSVar14 = Wardraft_Dev_NewGunsSelfTest.Press(pWVar32,method);
			this.__2__current = pSVar14;
			func_0x026009b8(&this.__2__current,pSVar14);
			iVar8 = 2;
			goto code_r0x02a8e3c4;
		case 2:
			this.__1__state = -1;
			pIVar17 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
			UnityEngine_WaitForSeconds.ctor(pIVar17,0.3);
			this.__2__current = pIVar17;
			func_0x026009b8(&this.__2__current,pIVar17);
			iVar8 = 3;
			goto code_r0x02a8d91c;
		case 3:
			this.__1__state = -1;
			if ((this._gun_5__2 == null) || (pUVar10 = UnityEngine_Component.get_transform(this._gun_5__2), pUVar10 == null)) break;
			pUVar10 = UnityEngine_Transform.Find(pUVar10,"Crane");
			if (this._rev_5__3 == null) break;
			if (this._rev_5__3._IsOpen_k__BackingField == false) {
				if (pUVar10 == null) break;
				bVar3 = false;
			}
			else {
				if (pUVar10 == null) break;
				FUN_0546cd4c(pUVar10,0);
				fVar42 = (80.0 - in_s2) + (float)(int)((80.0 - in_s2) / 360.0) * -360.0;
				if (fVar42 < 0.0) {
					fVar42 = 0.0;
				}
				in_s2 = fVar42 + -360.0;
				fVar41 = in_s2;
				if (fVar42 <= 180.0) {
					fVar41 = fVar42;
				}
				bVar3 = ABS(fVar41) < 5.0;
			}
			FUN_0546cd4c(pUVar10,0);
			fStack_64 = in_s2;
			pIVar17 = func_0x02600b74(float_TypeInfo,&fStack_64);
			pSVar19 = System_String.Format("A/X swings the cylinder out ({0:F0} deg)",pIVar17);
			if (__this_06 == null) break;
			Wardraft_Dev_NewGunsSelfTest.Check(__this_06,bVar3,pSVar19,in_x3);
			pSVar28 =  func_0x02600adc(System_ValueTuple<int,_int>___TypeInfo,2);
			SStack_80.Item1 = 0;
			SStack_80.Item2 = 0;
			System_ValueTuple<int,_int>.ctor(&SStack_80,0x31,0,Method_System_ValueTuple<int,_int>__ctor__);
			if (pSVar28 == null) break;
			if ((int)pSVar28.Length == 0) goto code_r0x02a8e434;
			in_x2 = 0x3;
			pSVar28[0] = SStack_80;
			SStack_70.Item1 = 0;
			SStack_70.Item2 = 0;
			in_x3 = Method_System_ValueTuple<int,_int>__ctor__;
			System_ValueTuple<int,_int>.ctor(&SStack_70,0x32,3,Method_System_ValueTuple<int,_int>__ctor__);
			if ((uint)pSVar28.Length < 2) goto code_r0x02a8e434;
			pSVar28[1] = SStack_70;
			this.__7__wrap7 = pSVar28;
			func_0x026009b8(&this.__7__wrap7,pSVar28);
			uVar25 = 0;
			this.__7__wrap8 = 0;
			goto code_r0x02a8de64;
		case 4:
			this.__1__state = -1;
			if (this._round_5__11 != null) {
				pUVar10 = UnityEngine_Component.get_transform(this._round_5__11);
				if (this._gun_5__2 != null) {
					pUVar9 = UnityEngine_Component.get_transform(this._gun_5__2);
					SStack_80.Item1 = this._ch_5__10;
					pIVar17 = func_0x02600b74(int_TypeInfo,&SStack_80);
					pSVar19 = System_String.Format("Crane/Cylinder/Mouth_{0}",pIVar17);
					if (((pUVar9 != null) && (pUVar9 = UnityEngine_Transform.Find(pUVar9,pSVar19), pUVar9 != null)) && (UVar43 = UnityEngine_Transform.get_position(pUVar9), pUVar10 != null)) {
						UnityEngine_Transform.set_position(pUVar10,UVar43);
						pIVar17 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
						UnityEngine_WaitForSeconds.ctor(pIVar17,0.3);
						this.__2__current = pIVar17;
						func_0x026009b8(&this.__2__current,pIVar17);
						iVar8 = 5;
						goto code_r0x02a8e3c4;
					}
				}
			}
			break;
		case 5:
			this._round_5__11 = 0x0;
			this.__1__state = -1;
			func_0x026009b8(&this._round_5__11,0);
			uVar25 = this.__7__wrap8 + 1;
			this.__7__wrap8 = uVar25;
		code_r0x02a8de64:
			pSVar28 = this.__7__wrap7;
			if (pSVar28 != null) {
				uVar1 = (uint)pSVar28.Length;
				if ((int)uVar25 < (int)uVar1) {
					if (uVar1 <= uVar25) {
		code_r0x02a8e434:
						ThrowIndexOutOfRangeException();
					}
					SVar23 = pSVar28[(int)uVar25];
					this._ch_5__10 = SVar23.Item2;
					if (this.A != null) {
						pWVar20 = Wardraft_Dev_NewGunsSelfTest_World.Mag(this.A,SVar23.Item1,in_x2);
						ppWVar33 = &this._round_5__11;
						*ppWVar33 = pWVar20;
						func_0x026009b8(ppWVar33,pWVar20);
						if ((this.A != null) && (*ppWVar33 != null)) {
							pWVar32 = this.A.left;
							g = (*ppWVar33)._Grabbable_k__BackingField;
							if ((Wardraft_Dev_NewGunsSelfTest_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							pSVar14 = Wardraft_Dev_NewGunsSelfTest.Grab(pWVar32,g,in_x2);
							this.__2__current = pSVar14;
							func_0x026009b8(&this.__2__current,pSVar14);
							iVar8 = 4;
		code_r0x02a8e3c4:
							this.__1__state = iVar8;
							return true;
						}
					}
				}
				else {
					this.__7__wrap7 = 0x0;
					func_0x026009b8(&this.__7__wrap7,0);
					if (this._rev_5__3 != null) {
						bVar2 = Wardraft_Weapons_Revolver.get_Item(this._rev_5__3,0);
						bVar3 = false;
						if (bVar2 == 1) {
							if (this._rev_5__3 == null) break;
							bVar2 = Wardraft_Weapons_Revolver.get_Item(this._rev_5__3,3);
							if (bVar2 == 1) {
								if (this._rev_5__3 == null) break;
								iVar8 = Wardraft_Weapons_Revolver.get_LoadedCount(this._rev_5__3);
								bVar3 = iVar8 == 2;
							}
							else {
								bVar3 = false;
							}
						}
						if (this._rev_5__3 != null) {
							iVar8 = Wardraft_Weapons_Revolver.get_LoadedCount(this._rev_5__3);
							SStack_80.Item1 = iVar8;
							pIVar17 = func_0x02600b74(int_TypeInfo,&SStack_80);
							pSVar19 = System_String.Format("two rounds loaded by hand (partial load, {0} in)",pIVar17);
							if (__this_06 != null) {
								Wardraft_Dev_NewGunsSelfTest.Check(__this_06,bVar3,pSVar19,in_x3);
								if ((this.A != null) && (pSVar21 = this.A.items, pSVar21 != null)) {
									x =  System_Collections_Generic_Dictionary<int,_object>.get_Item(pSVar21,0x31,  Method_System_Collections_Generic_Dictionary<int,_NetworkedGrabbable>_get_Item__);
									if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c(UnityEngine_Object_TypeInfo);
									}
									bVar3 = UnityEngine_Object.op_Equality(x,null);
									if (bVar3) {
										bVar3 = true;
									}
									else {
										if ((((this.A == null) || (pSVar21 = this.A.items, pSVar21 == null)) || (__this_04 =  System_Collections_Generic_Dictionary<int,_object>.get_Item(pSVar21,0x31,  Method_System_Collections_Generic_Dictionary<int,_NetworkedGrabbable>_get_Item__), __this_04 == null)) || (__this_05 = UnityEngine_Component.get_gameObject(__this_04), __this_05 == null)) break;
										bVar3 = UnityEngine_GameObject.get_activeInHierarchy(__this_05);
										bVar3 = !bVar3;
									}
									Wardraft_Dev_NewGunsSelfTest.Check(__this_06,bVar3,"a loaded round item is used up",in_x3);
									pIVar17 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
									UnityEngine_WaitForSeconds.ctor(pIVar17,0.3);
									this.__2__current = pIVar17;
									func_0x026009b8(&this.__2__current,pIVar17);
									iVar8 = 6;
									goto code_r0x02a8e3c4;
								}
							}
						}
					}
				}
			}
			break;
		case 6:
			this.__1__state = -1;
			if (((this.B != null) && (pWVar36 = Wardraft_Dev_NewGunsSelfTest_World.Gun(this.B,0x30,in_x2), pWVar36 != null)) && (this.B != null)) {
				pWVar31 = pWVar36.revolver;
				pWVar36 = Wardraft_Dev_NewGunsSelfTest_World.Gun(this.B,0x30,in_x2);
				if ((pWVar36 != null) && (UnityEngine_Component.GetComponent<object>(pWVar36, Method_UnityEngine_Component_GetComponent<NetworkedGun>__), pWVar31 != null)) {
					uVar5 = Wardraft_Weapons_Revolver.PackState(pWVar31);
					if (this._rev_5__3 != null) {
						uVar6 = Wardraft_Weapons_Revolver.PackState(this._rev_5__3);
						pSVar12 = func_0x02600adc(object___TypeInfo,4);
						if (this._rev_5__3 != null) {
							uVar4 = Wardraft_Weapons_Revolver.PackState(this._rev_5__3);
							SStack_80.Item1._0_2_ = uVar4;
							pIVar17 = func_0x02600b74(ushort_TypeInfo,&SStack_80);
							if (pSVar12 != null) {
								if ((pIVar17 != null) && (lVar13 = func_0x02600b70(pIVar17,(((pSVar12.obj).klass)._1).element_class), lVar13 == 0)) {
		code_r0x02a8e438:
									uVar22 = func_0x02600cac();
									FUN_02600b5c(uVar22,0);
								}
								if ((int)pSVar12.Length != 0) {
									pSVar12[0] = pIVar17;
									func_0x026009b8(pSVar12.m_Items,pIVar17);
									uVar4 = Wardraft_Weapons_Revolver.PackState(pWVar31);
									SStack_70.Item1._0_2_ = uVar4;
									pIVar17 = func_0x02600b74(ushort_TypeInfo,&SStack_70);
									if ((pIVar17 != null) && (lVar13 = func_0x02600b70(pIVar17,(((pSVar12.obj).klass)._1).element_class), lVar13 == 0)) goto code_r0x02a8e438;
									if (1 < (uint)pSVar12.Length) {
										pSVar12[1] = pIVar17;
										func_0x026009b8(pSVar12.m_Items + 1,pIVar17);
										if ((this.B != null) && (pWVar36 = Wardraft_Dev_NewGunsSelfTest_World.Gun(this.B,0x30,in_x2), pWVar36 != null)) {
											fStack_64 = (float)CONCAT31(fStack_64._1_3_, pWVar36._IsAuthority_k__BackingField);
											pIVar17 = func_0x02600b74(bool_TypeInfo,&fStack_64);
											if ((pIVar17 != null) && (lVar13 = func_0x02600b70(pIVar17,(((pSVar12.obj).klass)._1).element_class), lVar13 == 0)) goto code_r0x02a8e438;
											if ((uint)pSVar12.Length < 3) goto code_r0x02a8e434;
											pSVar12[2] = pIVar17;
											func_0x026009b8(pSVar12.m_Items + 2,pIVar17);
											__this_00 = this.A;
											if (__this_00 != null) {
												__this_07 = __this_00.core;
												item = Wardraft_Dev_NewGunsSelfTest_World.get_Item(__this_00,0x30,in_x2);
												if (__this_07 != null) {
													auStack_74[0] = Wardraft_Network_Items_ItemNetwork.IsMine(__this_07,item);
													pIVar17 = func_0x02600b74(bool_TypeInfo,auStack_74);
													if ((pIVar17 != null) && (lVar13 = func_0x02600b70(pIVar17,(((pSVar12.obj).klass)._1). element_class), lVar13 == 0)) goto code_r0x02a8e438;
													if ((uint)pSVar12.Length < 4) goto code_r0x02a8e434;
													pSVar12[3] = pIVar17;
													func_0x026009b8(pSVar12.m_Items + 3,pIVar17);
													pSVar19 = System_String.Format("player B sees the open cylinder + the loaded chambers (A {0:X4}, B {1:X4}, B authority {2}, A owner {3})",pSVar12);
													if (__this_06 != null) {
														Wardraft_Dev_NewGunsSelfTest.Check(__this_06,uVar5 == uVar6,pSVar19,in_x3);
														if (this.A != null) {
															pWVar32 = this.A.right;
															pMVar24 = extraout_x1_01;
															if ((Wardraft_Dev_NewGunsSelfTest_TypeInfo._2).cctor_finished == 0) {
																func_0x02600b6c();
																pMVar24 = extraout_x1_02;
															}
															pSVar14 = Wardraft_Dev_NewGunsSelfTest.Press(pWVar32,pMVar24);
															this.__2__current = pSVar14;
															func_0x026009b8(&this.__2__current,pSVar14);
															iVar8 = 7;
															goto code_r0x02a8e3c4;
														}
													}
												}
											}
										}
										break;
									}
								}
								goto code_r0x02a8e434;
							}
						}
					}
				}
			}
			break;
		case 7:
			this.__1__state = -1;
			pIVar17 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
			UnityEngine_WaitForSeconds.ctor(pIVar17,0.3);
			this.__2__current = pIVar17;
			func_0x026009b8(&this.__2__current,pIVar17);
			iVar8 = 8;
			goto code_r0x02a8d91c;
		case 8:
			this.__1__state = -1;
			if ((this._rev_5__3 == null) || (__this_06 == null)) break;
			Wardraft_Dev_NewGunsSelfTest.Check(__this_06,this._rev_5__3._IsOpen_k__BackingField == false,"A/X closes it", in_x3);
			pWVar39 = this.__8__1;
			if (pWVar39 == null) break;
			pWVar39.shots = 0;
			pWVar39.clicks = 0;
			pWVar36 = this._gun_5__2;
			pSVar15 = func_0x02600c80(System_Action<ShotInfo>_TypeInfo);
			System_Action<ShotInfo>.ctor(pSVar15,pWVar39, (longlong) Method_Wardraft_Dev_NewGunsSelfTest_<>c__DisplayClass51_0_<BadgerTest>g__F_0__, 0x0);
			if (pWVar36 == null) break;
			Wardraft_Weapons_Gun.add_Fired(pWVar36,pSVar15);
			pWVar36 = this._gun_5__2;
			pWVar39 = this.__8__1;
			pSVar16 = func_0x02600c80(System_Action_TypeInfo);
			System_Action.ctor(pSVar16,pWVar39, (longlong) Method_Wardraft_Dev_NewGunsSelfTest_<>c__DisplayClass51_0_<BadgerTest>g__C_1__);
			if (pWVar36 == null) break;
			Wardraft_Weapons_Gun.add_DryFired(pWVar36,pSVar16);
			if (this._rev_5__3 == null) break;
			Wardraft_Weapons_Revolver.SetCurrent(this._rev_5__3,5);
			this.__7__wrap8 = 0;
			method = extraout_x1_03;
			goto code_r0x02a8cf08;
		case 9:
			this.__1__state = -1;
			pIVar17 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
			UnityEngine_WaitForSeconds.ctor(pIVar17,0.55);
			this.__2__current = pIVar17;
			func_0x026009b8(&this.__2__current,pIVar17);
			iVar8 = 10;
			goto code_r0x02a8d91c;
		case 10:
			this.__1__state = -1;
			iVar8 = this.__7__wrap8 + 1;
			this.__7__wrap8 = iVar8;
			if (5 < iVar8) {
				pWVar36 = this._gun_5__2;
				pWVar39 = this.__8__1;
				pSVar15 = func_0x02600c80(System_Action<ShotInfo>_TypeInfo);
				System_Action<ShotInfo>.ctor(pSVar15,pWVar39, (longlong) Method_Wardraft_Dev_NewGunsSelfTest_<>c__DisplayClass51_0_<BadgerTest>g__F_0__, 0x0);
				if (pWVar36 != null) {
					Wardraft_Weapons_Gun.remove_Fired(pWVar36,pSVar15);
					pWVar36 = this._gun_5__2;
					pWVar39 = this.__8__1;
					pSVar16 = func_0x02600c80(System_Action_TypeInfo);
					System_Action.ctor(pSVar16,pWVar39, (longlong) Method_Wardraft_Dev_NewGunsSelfTest_<>c__DisplayClass51_0_<BadgerTest>g__C_1__);
					if (pWVar36 != null) {
						Wardraft_Weapons_Gun.remove_DryFired(pWVar36,pSVar16);
						pWVar39 = this.__8__1;
						if (pWVar39 != null) {
							if (pWVar39.shots == 2) {
								bVar3 = pWVar39.clicks == 4;
							}
							else {
								bVar3 = false;
							}
							SStack_80.Item1 = pWVar39.shots;
							pIVar17 = func_0x02600b74(int_TypeInfo,&SStack_80);
							if (this.__8__1 != null) {
								SStack_70.Item1 = this.__8__1.clicks;
								pIVar18 = func_0x02600b74(int_TypeInfo,&SStack_70);
								pMVar24 = 0x0;
								pSVar19 = System_String.Format("6 pulls: the 2 loaded chambers fire, 4 click ({0} shots, {1} clicks)",pIVar17,pIVar18);
								if (__this_06 != null) {
									Wardraft_Dev_NewGunsSelfTest.Check(__this_06,bVar3,pSVar19,pMVar24);
									pIVar17 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
									UnityEngine_WaitForSeconds.ctor(pIVar17,0.4);
									this.__2__current = pIVar17;
									func_0x026009b8(&this.__2__current,pIVar17);
									iVar8 = 0xb;
									goto code_r0x02a8e3c4;
								}
							}
						}
					}
				}
				break;
			}
		code_r0x02a8cf08:
			if (this.A == null) break;
			pWVar32 = this.A.right;
			if ((Wardraft_Dev_NewGunsSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				method = extraout_x1_04;
			}
			pSVar14 = Wardraft_Dev_NewGunsSelfTest.Pull(pWVar32,method);
			this.__2__current = pSVar14;
			func_0x026009b8(&this.__2__current,pSVar14);
			iVar8 = 9;
			goto code_r0x02a8e3c4;
		case 0xb:
			this.__1__state = -1;
			if (((this.B != null) && (pWVar36 = Wardraft_Dev_NewGunsSelfTest_World.Gun(this.B,0x30,in_x2), pWVar36 != null)) && (pWVar36.revolver != null)) {
				uVar5 = Wardraft_Weapons_Revolver.PackState(pWVar36.revolver);
				if ((this._rev_5__3 != null) && (uVar6 = Wardraft_Weapons_Revolver.PackState(this._rev_5__3), __this_06 != null)) {
					Wardraft_Dev_NewGunsSelfTest.Check(__this_06,uVar5 == uVar6,"player B's cylinder matches after the shots",in_x3);
					if (this.A != null) {
						pWVar32 = this.A.right;
						pMVar24 = extraout_x1_05;
						if ((Wardraft_Dev_NewGunsSelfTest_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
							pMVar24 = extraout_x1_06;
						}
						pSVar14 = Wardraft_Dev_NewGunsSelfTest.Press(pWVar32,pMVar24);
						this.__2__current = pSVar14;
						func_0x026009b8(&this.__2__current,pSVar14);
						iVar8 = 0xc;
						goto code_r0x02a8e3c4;
					}
				}
			}
			break;
		case 0xc:
			this.__1__state = -1;
			pIVar17 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
			UnityEngine_WaitForSeconds.ctor(pIVar17,0.3);
			this.__2__current = pIVar17;
			func_0x026009b8(&this.__2__current,pIVar17);
			iVar8 = 0xd;
			goto code_r0x02a8d91c;
		case 0xd:
			this.__1__state = -1;
			if ((this.A != null) && (pWVar32 = this.A.right, pWVar32 != null)) {
				pUVar10 = UnityEngine_Component.get_transform(pWVar32);
				value = UnityEngine_Quaternion.Internal_FromEulerRad((UnityEngine_Vector3_o)ZEXT412(0xbfb2b8c2));
				if (pUVar10 != null) {
					UnityEngine_Transform.set_rotation(pUVar10,value);
					pIVar17 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
					UnityEngine_WaitForSeconds.ctor(pIVar17,0.3);
					this.__2__current = pIVar17;
					func_0x026009b8(&this.__2__current,pIVar17);
					iVar8 = 0xe;
					goto code_r0x02a8e3c4;
				}
			}
			break;
		case 0xe:
			this.__1__state = -1;
			if (this._rev_5__3 != null) {
				bVar2 = Wardraft_Weapons_Revolver.get_Item(this._rev_5__3,0);
				bVar3 = false;
				if (bVar2 == 0) {
					if (this._rev_5__3 == null) break;
					bVar2 = Wardraft_Weapons_Revolver.get_Item(this._rev_5__3,3);
					bVar3 = bVar2 == 0;
				}
				if (__this_06 != null) {
					Wardraft_Dev_NewGunsSelfTest.Check(__this_06,bVar3,"muzzle up with the cylinder open dumps the spent cases",in_x3);
					if ((this.A != null) && (pWVar32 = this.A.right, pWVar32 != null)) {
						pUVar10 = UnityEngine_Component.get_transform(pWVar32);
						if (pUVar10 != null) {
							UnityEngine_Transform.set_rotation(pUVar10,UnityEngine_Quaternion.identityQuaternion);
							pIVar17 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
							UnityEngine_WaitForSeconds.ctor(pIVar17,0.2);
							this.__2__current = pIVar17;
							func_0x026009b8(&this.__2__current,pIVar17);
							iVar8 = 0xf;
							goto code_r0x02a8e3c4;
						}
					}
				}
			}
			break;
		case 0xf:
			this.__1__state = -1;
			if ((Wardraft_Dev_NewGunsSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((this.A != null) && (this._gun_5__2 != null)) {
				pWVar32 = this.A.right;
				pSVar35 = Wardraft_Dev_NewGunsSelfTest.AngularProperty;
				pUVar10 = UnityEngine_Component.get_transform(this._gun_5__2);
				if (pUVar10 != null) {
					UVar43 = UnityEngine_Transform.get_forward(pUVar10);
					fStack_78 = UVar43.z * 8.0;
					SStack_80.Item2 = (int)(UVar43.y * 8.0);
					SStack_80.Item1 = (int)(UVar43.x * 8.0);
					pIVar17 = func_0x02600b74(UnityEngine_Vector3_TypeInfo,&SStack_80);
					if (pSVar35 != null) {
						System_Reflection_PropertyInfo.SetValue(pSVar35,pWVar32,pIVar17);
						this.__2__current = 0x0;
						func_0x026009b8(&this.__2__current,0);
						iVar8 = 0x10;
						goto code_r0x02a8e3c4;
					}
				}
			}
			break;
		case 0x10:
			this.__1__state = -1;
			if ((Wardraft_Dev_NewGunsSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if (this.A != null) {
				pWVar32 = this.A.right;
				pSVar35 = Wardraft_Dev_NewGunsSelfTest.AngularProperty;
				pUVar26 = UnityEngine_Vector3_TypeInfo.static_fields;
				SStack_80.Item1 = (int)(pUVar26.zeroVector).x;
				SStack_80.Item2 = (int)(pUVar26.zeroVector).y;
				fStack_78 = (pUVar26.zeroVector).z;
				pIVar17 = func_0x02600b74(UnityEngine_Vector3_TypeInfo,&SStack_80);
				if (pSVar35 != null) {
					System_Reflection_PropertyInfo.SetValue(pSVar35,pWVar32,pIVar17);
					this.__2__current = 0x0;
					func_0x026009b8(&this.__2__current,0);
					iVar8 = 0x11;
					goto code_r0x02a8e3c4;
				}
			}
			break;
		case 0x11:
			this.__1__state = -1;
			if ((this._rev_5__3 == null) || (__this_06 == null)) break;
			Wardraft_Dev_NewGunsSelfTest.Check(__this_06,this._rev_5__3._IsOpen_k__BackingField == false,"a roll flick closes the cylinder", in_x3);
			pSVar29 = func_0x02600adc(float___TypeInfo,3);
			System_Runtime_CompilerServices_RuntimeHelpers.InitializeArray(pSVar29, _Field_<PrivateImplementationDetails>_868DA71DF2AB21EE00F6F3BDD26D2CABF14F44652AC7FAD2B9936098F613CC21);
			this.__7__wrap11 = pSVar29;
			func_0x026009b8(&this.__7__wrap11,pSVar29);
			uVar25 = 0;
			this.__7__wrap8 = 0;
			goto code_r0x02a8dfe4;
		case 0x12:
			this.__1__state = -1;
			pIVar17 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
			UnityEngine_WaitForSeconds.ctor(pIVar17,0.3);
			this.__2__current = pIVar17;
			func_0x026009b8(&this.__2__current,pIVar17);
			iVar8 = 0x13;
			goto code_r0x02a8d91c;
		case 0x13:
			this.__1__state = -1;
			if (this._rev_5__3 != null) {
				Wardraft_Weapons_Revolver.SetAll(this._rev_5__3,1);
				if (this._rev_5__3 != null) {
					Wardraft_Weapons_Revolver.SetCurrent(this._rev_5__3,5);
					if (this.A != null) {
						pWVar32 = this.A.right;
						pMVar24 = extraout_x1_07;
						if ((Wardraft_Dev_NewGunsSelfTest_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
							pMVar24 = extraout_x1_08;
						}
						pSVar14 = Wardraft_Dev_NewGunsSelfTest.Press(pWVar32,pMVar24);
						this.__2__current = pSVar14;
						func_0x026009b8(&this.__2__current,pSVar14);
						iVar8 = 0x14;
						goto code_r0x02a8e3c4;
					}
				}
			}
			break;
		case 0x14:
			this.__1__state = -1;
			pIVar17 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
			UnityEngine_WaitForSeconds.ctor(pIVar17,0.4);
			this.__2__current = pIVar17;
			func_0x026009b8(&this.__2__current,pIVar17);
			iVar8 = 0x15;
			goto code_r0x02a8d91c;
		case 0x15:
			this.__1__state = -1;
			pWVar40 = this.__8__2;
			pSVar11 = func_0x02600c80(System_Text_StringBuilder_TypeInfo);
			System_Text_StringBuilder.ctor(pSVar11);
			if (pWVar40 == null) break;
			ppSVar30 = &pWVar40.seq;
			*ppSVar30 = pSVar11;
			func_0x026009b8(ppSVar30,pSVar11);
			pWVar40 = this.__8__2;
			if (pWVar40 == null) break;
			pWVar40.fired = 0;
			pWVar40.firstClick = -1;
			pWVar36 = this._gun_5__2;
			pSVar15 = func_0x02600c80(System_Action<ShotInfo>_TypeInfo);
			System_Action<ShotInfo>.ctor(pSVar15,pWVar40, (longlong) Method_Wardraft_Dev_NewGunsSelfTest_<>c__DisplayClass51_1_<BadgerTest>g__F2_2__, 0x0);
			if (pWVar36 == null) break;
			Wardraft_Weapons_Gun.add_Fired(pWVar36,pSVar15);
			pWVar40 = this.__8__2;
			pWVar36 = this._gun_5__2;
			pSVar16 = func_0x02600c80(System_Action_TypeInfo);
			System_Action.ctor(pSVar16,pWVar40, (longlong) Method_Wardraft_Dev_NewGunsSelfTest_<>c__DisplayClass51_1_<BadgerTest>g__C2_3__);
			if (pWVar36 == null) break;
			Wardraft_Weapons_Gun.add_DryFired(pWVar36,pSVar16);
			this._ch_5__10 = 0;
		code_r0x02a8d628:
			if ((this.__8__2 == null) || (pSVar11 = this.__8__2.seq, pSVar11 == null)) break;
			iVar8 = System_Text_StringBuilder.get_Length(pSVar11);
			this._before_5__14 = iVar8;
			if (this.A == null) break;
			pWVar32 = this.A.right;
			pMVar24 = extraout_x1_09;
			if ((Wardraft_Dev_NewGunsSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pMVar24 = extraout_x1_10;
			}
			pSVar14 = Wardraft_Dev_NewGunsSelfTest.Pull(pWVar32,pMVar24);
			this.__2__current = pSVar14;
			func_0x026009b8(&this.__2__current,pSVar14);
			iVar8 = 0x16;
			goto code_r0x02a8e3c4;
		case 0x16:
			this.__1__state = -1;
			if ((this.__8__2 != null) && (pSVar11 = this.__8__2.seq, pSVar11 != null)) {
				iVar8 = System_Text_StringBuilder.get_Length(pSVar11);
				if (iVar8 == this._before_5__14) {
					if ((this.__8__2 == null) || (pSVar11 = this.__8__2.seq, pSVar11 == null)) break;
					System_Text_StringBuilder.Append(pSVar11,"-");
				}
				fVar42 = this._gap_5__13;
				pIVar17 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
				UnityEngine_WaitForSeconds.ctor(pIVar17,fVar42);
				this.__2__current = pIVar17;
				func_0x026009b8(&this.__2__current,pIVar17);
				iVar8 = 0x17;
				goto code_r0x02a8e3c4;
			}
			break;
		case 0x17:
			this.__1__state = -1;
			iVar8 = this._ch_5__10 + 1;
			this._ch_5__10 = iVar8;
			if (iVar8 < 0xe) goto code_r0x02a8d628;
			ppWVar37 = &this.__8__2;
			pWVar40 = *ppWVar37;
			pWVar36 = this._gun_5__2;
			pSVar15 = func_0x02600c80(System_Action<ShotInfo>_TypeInfo);
			System_Action<ShotInfo>.ctor(pSVar15,pWVar40, (longlong) Method_Wardraft_Dev_NewGunsSelfTest_<>c__DisplayClass51_1_<BadgerTest>g__F2_2__, 0x0);
			if (pWVar36 == null) break;
			Wardraft_Weapons_Gun.remove_Fired(pWVar36,pSVar15);
			pWVar40 = this.__8__2;
			pWVar36 = this._gun_5__2;
			pSVar16 = func_0x02600c80(System_Action_TypeInfo);
			System_Action.ctor(pSVar16,pWVar40, (longlong) Method_Wardraft_Dev_NewGunsSelfTest_<>c__DisplayClass51_1_<BadgerTest>g__C2_3__);
			if (pWVar36 == null) break;
			Wardraft_Weapons_Gun.remove_DryFired(pWVar36,pSVar16);
			if (((*ppWVar37 == null) || (pSVar11 = (*ppWVar37).seq, pSVar11 == null)) || (pSVar19 =  (*(pSVar11.klass.vtable)._3_ToString.methodPtr) (pSVar11,(pSVar11.klass.vtable)._3_ToString.method), pSVar19 == null)) break;
			pSVar19 = System_String.Replace(pSVar19,"-","");
			pWVar40 = *ppWVar37;
			if (pWVar40 == null) break;
			if (pWVar40.fired == 6) {
				if ((pWVar40.firstClick < 0) || (pWVar40.firstClick == 6)) {
					if (pSVar19 == null) break;
					bVar3 = System_String.StartsWith(pSVar19,"BBBBBB");
					if (!bVar3) goto code_r0x02a8df70;
					if (0.4 <= this._gap_5__13) {
						if (((*ppWVar37 == null) || (pSVar11 = (*ppWVar37).seq, pSVar11 == null)) || (pSVar19 =  (*(pSVar11.klass.vtable)._3_ToString.methodPtr) (pSVar11,(pSVar11.klass.vtable)._3_ToString.method), pSVar19 == null)) break;
						bVar3 = System_String.StartsWith(pSVar19,"BBBBBB");
					}
					else {
						bVar3 = true;
					}
				}
				else {
					bVar3 = false;
				}
			}
			else {
		code_r0x02a8df70:
				bVar3 = false;
			}
			SStack_80.Item1 = (int)this._gap_5__13;
			pIVar17 = func_0x02600b74(float_TypeInfo,&SStack_80);
			if (this.__8__2 == null) break;
			pMVar24 = 0x0;
			pSVar19 = System_String.Format("full load, pulls {0:F2} s apart: 6 shots in a row (sequence {1} : B shot, c click, - nothing)",pIVar17,this.__8__2.seq);
			if (__this_06 == null) break;
			Wardraft_Dev_NewGunsSelfTest.Check(__this_06,bVar3,pSVar19,pMVar24);
			this.__8__2 = 0x0;
			func_0x026009b8(ppWVar37,0);
			uVar25 = this.__7__wrap8 + 1;
			this.__7__wrap8 = uVar25;
		code_r0x02a8dfe4:
			pSVar29 = this.__7__wrap11;
			if (pSVar29 == null) break;
			uVar1 = (uint)pSVar29.Length;
			if ((int)uVar25 < (int)uVar1) {
				if (uVar25 < uVar1) {
					this._gap_5__13 = pSVar29[(int)uVar25];
					pWVar40 =  func_0x02600c80(Wardraft_Dev_NewGunsSelfTest_<>c__DisplayClass51_1_TypeInfo);
					System_Object.ctor(pWVar40);
					this.__8__2 = pWVar40;
					func_0x026009b8(&this.__8__2,pWVar40);
					if (this.A == null) break;
					pWVar32 = this.A.right;
					pMVar24 = extraout_x1_17;
					if ((Wardraft_Dev_NewGunsSelfTest_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
						pMVar24 = extraout_x1_18;
					}
					pSVar14 = Wardraft_Dev_NewGunsSelfTest.Press(pWVar32,pMVar24);
					this.__2__current = pSVar14;
					func_0x026009b8(&this.__2__current,pSVar14);
					iVar8 = 0x12;
					goto code_r0x02a8e3c4;
				}
				goto code_r0x02a8e434;
			}
			this.__7__wrap11 = 0x0;
			func_0x026009b8(&this.__7__wrap11,0);
			pIVar17 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
			UnityEngine_WaitForSeconds.ctor(pIVar17,0.6);
			this.__2__current = pIVar17;
			func_0x026009b8(&this.__2__current,pIVar17);
			iVar8 = 0x18;
			goto code_r0x02a8e3c4;
		case 0x18:
			this.__1__state = -1;
			if (this.A != null) {
				pWVar32 = this.A.right;
				if ((Wardraft_Dev_NewGunsSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					method = extraout_x1_11;
				}
				pSVar14 = Wardraft_Dev_NewGunsSelfTest.Press(pWVar32,method);
				this.__2__current = pSVar14;
				func_0x026009b8(&this.__2__current,pSVar14);
				iVar8 = 0x19;
				goto code_r0x02a8e3c4;
			}
			break;
		case 0x19:
			this.__1__state = -1;
			pIVar17 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
			UnityEngine_WaitForSeconds.ctor(pIVar17,0.3);
			this.__2__current = pIVar17;
			func_0x026009b8(&this.__2__current,pIVar17);
			iVar8 = 0x1a;
			goto code_r0x02a8d91c;
		case 0x1a:
			this.__1__state = -1;
			if (this._rev_5__3 == null) break;
			Wardraft_Weapons_Revolver.SetAll(this._rev_5__3,0);
			if (this._rev_5__3 == null) break;
			Wardraft_Weapons_Revolver.SetChamber(this._rev_5__3,2,1);
			handle = Wardraft_Weapons_Revolver_var;
			if ((System_Type_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			__this_01 = System_Type.GetTypeFromHandle((System_RuntimeTypeHandle_o)handle);
			if (__this_01 == null) break;
			__this_02 = System_Type.GetMethod(__this_01,"StartSpin",0x24);
			pWVar31 = this._rev_5__3;
			pSVar12 = func_0x02600adc(object___TypeInfo,1);
			SStack_80.Item1 = 0x44c80000;
			pIVar17 = func_0x02600b74(float_TypeInfo,&SStack_80);
			if (pSVar12 == null) break;
			if ((pIVar17 != null) && (lVar13 = func_0x02600b70(pIVar17,(((pSVar12.obj).klass)._1).element_class), lVar13 == 0)) goto code_r0x02a8e438;
			if ((int)pSVar12.Length == 0) goto code_r0x02a8e434;
			pSVar12[0] = pIVar17;
			func_0x026009b8(pSVar12.m_Items,pIVar17);
			if (__this_02 == null) break;
			System_Reflection_MethodBase.Invoke(__this_02,pWVar31,pSVar12);
			fVar42 = UnityEngine_Time.get_time();
			this._t0_5__4 = fVar42;
			goto code_r0x02a8d840;
		case 0x1b:
			this.__1__state = -1;
		code_r0x02a8d840:
			if (this._rev_5__3 == null) break;
			bVar3 = Wardraft_Weapons_Revolver.get_Spinning(this._rev_5__3);
			pMVar24 = extraout_x1_12;
			if ((!bVar3) || (fVar42 = UnityEngine_Time.get_time(), pMVar24 = extraout_x1_13, 4.0 <= fVar42 - this._t0_5__4)) {
				if (this._rev_5__3 != null) {
					this._landed_5__5 = this._rev_5__3._Current_k__BackingField;
					if (this.A != null) {
						pWVar32 = this.A.right;
						if ((Wardraft_Dev_NewGunsSelfTest_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
							pMVar24 = extraout_x1_14;
						}
						pSVar14 = Wardraft_Dev_NewGunsSelfTest.Press(pWVar32,pMVar24);
						this.__2__current = pSVar14;
						func_0x026009b8(&this.__2__current,pSVar14);
						iVar8 = 0x1c;
						goto code_r0x02a8e3c4;
					}
				}
				break;
			}
			this.__2__current = 0x0;
			func_0x026009b8(&this.__2__current,0);
			iVar8 = 0x1b;
			goto code_r0x02a8e3c4;
		case 0x1c:
			this.__1__state = -1;
			pIVar17 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
			UnityEngine_WaitForSeconds.ctor(pIVar17,0.3);
			this.__2__current = pIVar17;
			func_0x026009b8(&this.__2__current,pIVar17);
			iVar8 = 0x1d;
		code_r0x02a8d91c:
			this.__1__state = iVar8;
			return true;
		case 0x1d:
			pWVar39 = this.__8__1;
			this.__1__state = -1;
			if (pWVar39 == null) break;
			pWVar39.shots = 0;
			this._pulls_5__6 = 0;
			pWVar36 = this._gun_5__2;
			pSVar15 = func_0x02600c80(System_Action<ShotInfo>_TypeInfo);
			System_Action<ShotInfo>.ctor(pSVar15,pWVar39, (longlong) Method_Wardraft_Dev_NewGunsSelfTest_<>c__DisplayClass51_0_<BadgerTest>g__F_0__, 0x0);
			if (pWVar36 == null) break;
			Wardraft_Weapons_Gun.add_Fired(pWVar36,pSVar15);
			this._firedOn_5__7 = -1;
			method = extraout_x1_15;
			goto code_r0x02a8da04;
		case 0x1e:
			this.__1__state = -1;
			iVar8 = this._pulls_5__6 + 1;
			this._pulls_5__6 = iVar8;
			if (this.__8__1 != null) {
				if ((this.__8__1.shots == 1) && (this._firedOn_5__7 < 0)) {
					this._firedOn_5__7 = iVar8;
				}
				pIVar17 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
				UnityEngine_WaitForSeconds.ctor(pIVar17,0.55);
				this.__2__current = pIVar17;
				func_0x026009b8(&this.__2__current,pIVar17);
				iVar8 = 0x1f;
				goto code_r0x02a8e3c4;
			}
			break;
		case 0x1f:
			this.__1__state = -1;
		code_r0x02a8da04:
			if (5 < this._pulls_5__6) {
				pWVar36 = this._gun_5__2;
				pWVar39 = this.__8__1;
				pSVar15 = func_0x02600c80(System_Action<ShotInfo>_TypeInfo);
				System_Action<ShotInfo>.ctor(pSVar15,pWVar39, (longlong) Method_Wardraft_Dev_NewGunsSelfTest_<>c__DisplayClass51_0_<BadgerTest>g__F_0__, 0x0);
				if (pWVar36 != null) {
					Wardraft_Weapons_Gun.remove_Fired(pWVar36,pSVar15);
					if (this._rev_5__3 != null) {
						bVar3 = Wardraft_Weapons_Revolver.get_Spinning(this._rev_5__3);
						if (bVar3) {
							bVar3 = false;
						}
						else {
							if (this.__8__1 == null) break;
							bVar3 = this.__8__1.shots == 1;
						}
						SStack_80.Item1 = this._landed_5__5;
						pIVar17 = func_0x02600b74(int_TypeInfo,&SStack_80);
						if (this.__8__1 != null) {
							SStack_70.Item1 = this.__8__1.shots;
							pIVar18 = func_0x02600b74(int_TypeInfo,&SStack_70);
							fStack_64 = (float)this._firedOn_5__7;
							arg2 = func_0x02600b74(int_TypeInfo,&fStack_64);
							pSVar19 = System_String.Format("Russian roulette: spin landed on chamber {0}; 6 pulls = exactly {1} shot (on pull {2})",pIVar17,pIVar18,arg2);
							if (__this_06 != null) {
								Wardraft_Dev_NewGunsSelfTest.Check(__this_06,bVar3,pSVar19,arg2);
								Wardraft_Dev_NewGunsSelfTest.Drop(__this_03,this.A,0x30,arg2);
								this.__2__current = 0x0;
								func_0x026009b8(&this.__2__current,0);
								iVar8 = 0x20;
								goto code_r0x02a8e3c4;
							}
						}
					}
				}
				break;
			}
			if (this.A == null) break;
			pWVar32 = this.A.right;
			if ((Wardraft_Dev_NewGunsSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				method = extraout_x1_16;
			}
			pSVar14 = Wardraft_Dev_NewGunsSelfTest.Pull(pWVar32,method);
			this.__2__current = pSVar14;
			func_0x026009b8(&this.__2__current,pSVar14);
			iVar8 = 0x1e;
			goto code_r0x02a8e3c4;
		case 0x20:
			this.__1__state = -1;
			return false;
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_NewGunsSelfTest_<BadgerTest>d__51_System_Collections_IEnumerator_Reset__);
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
private sealed class NewGunsSelfTest.<Grab>d__41 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 1331
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public HandGrabber hand; // 0x20
	public Grabbable g; // 0x28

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
		UnityEngine_Transform_o *__this_00;
		Wardraft_Interaction_Grabbable_o *__this_01;
		int iVar2;
		UnityEngine_Transform_o *pUVar3;
		UnityEngine_Vector3_o value;

		iVar2 = this.__1__state;
		bVar1 = false;
		if (iVar2 == 2) {
			iVar2 = -1;
		}
		else {
			if (iVar2 == 1) {
				this.__1__state = -1;
				if (this.g == null) goto LAB_02a8e5bc;
				Wardraft_Interaction_Grabbable.BeginInteract(this.g,this.hand);
				iVar2 = 2;
			}
			else {
				if (iVar2 != 0) {
					return false;
				}
				this.__1__state = -1;
				if (this.hand == null) {
		LAB_02a8e5bc:
					ThrowNullReferenceException();
				}
				__this_00 = UnityEngine_Component.get_transform(this.hand);
				if (this.g == null) goto LAB_02a8e5bc;
				pUVar3 = this.g.snapPoint;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar1 = UnityEngine_Object.op_Inequality(pUVar3,null);
				__this_01 = this.g;
				if (__this_01 == null) goto LAB_02a8e5bc;
				if (bVar1) {
					pUVar3 = __this_01.snapPoint;
				}
				else {
					pUVar3 = UnityEngine_Component.get_transform(__this_01);
				}
				if ((pUVar3 == null) || (value = UnityEngine_Transform.get_position(pUVar3), __this_00 == null)) goto LAB_02a8e5bc;
				UnityEngine_Transform.set_position(__this_00,value);
				iVar2 = 1;
			}
			this.__2__current = 0x0;
			func_0x026009b8(&this.__2__current,0);
			bVar1 = true;
		}
		this.__1__state = iVar2;
		return bVar1;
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_NewGunsSelfTest_<Grab>d__41_System_Collections_IEnumerator_Reset__);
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
private sealed class NewGunsSelfTest.<GrabGun>d__42 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 1332
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public NewGunsSelfTest.World w; // 0x20
	public int id; // 0x28
	public NewGunsSelfTest <>4__this; // 0x30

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
		Wardraft_Dev_NewGunsSelfTest_World_o *__this_00;
		Wardraft_Network_Items_NetworkedGrabbable_o *pWVar2;
		System_Collections_IEnumerator_o *__this_01;
		UnityEngine_Transform_o *pUVar3;
		MethodInfo *in_x2;
		UnityEngine_Vector3_StaticFields *pUVar4;
		Wardraft_Interaction_HandGrabber_o *pWVar5;
		UnityEngine_Transform_o *__this_02;
		int iVar6;
		Wardraft_Interaction_Grabbable_o *g;
		Wardraft_Dev_NewGunsSelfTest_o *pWVar7;
		UnityEngine_Vector3_o UVar8;
		UnityEngine_Vector3_o value;

		iVar6 = this.__1__state;
		bVar1 = false;
		if (iVar6 == 2) {
			iVar6 = -1;
		}
		else {
			if (iVar6 == 1) {
				pWVar7 = this.__4__this;
				this.__1__state = -1;
				if (((this.w == null) || (pWVar5 = this.w.right, pWVar5 == null)) || (pUVar3 = UnityEngine_Component.get_transform(pWVar5), pUVar3 == null)) goto LAB_02a8e894;
				UVar8 = UnityEngine_Transform.get_position(pUVar3);
				pUVar4 = UnityEngine_Vector3_TypeInfo.static_fields;
				value.x = UVar8.x + (pUVar4.upVector).x * 1.2;
				value.y = UVar8.y + (pUVar4.upVector).y * 1.2;
				value.z = UVar8.z + (pUVar4.upVector).z * 1.2;
				UnityEngine_Transform.set_position(pUVar3,value);
				if ((this.w == null) || (pWVar5 = this.w.right, pWVar5 == null)) goto LAB_02a8e894;
				pUVar3 = UnityEngine_Component.get_transform(pWVar5);
				if (((pUVar3 == null) || (UnityEngine_Transform.set_rotation(pUVar3,UnityEngine_Quaternion.identityQuaternion), pWVar7 == null)) || ((this.w == 0x0 || (pWVar5 = this.w.right, pWVar5 == null)))) goto LAB_02a8e894;
				__this_02 = pWVar7.head;
				pUVar3 = UnityEngine_Component.get_transform(pWVar5);
				if (__this_02 == null) goto LAB_02a8e894;
				UnityEngine_Transform.SetParent(__this_02,pUVar3,false);
				if (pWVar7.head == null) goto LAB_02a8e894;
				UVar8.z = -0.45;
				UVar8.x = -0.15;
				UVar8.y = 0.28;
				UnityEngine_Transform.set_localPosition(pWVar7.head,UVar8);
				__this_01 =  func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
				UnityEngine_WaitForSeconds.ctor(__this_01,0.15);
				this.__2__current = __this_01;
				iVar6 = 2;
			}
			else {
				if (iVar6 != 0) {
					return false;
				}
				__this_00 = this.w;
				this.__1__state = -1;
				if (__this_00 == null) {
		LAB_02a8e894:
					ThrowNullReferenceException();
				}
				pWVar5 = __this_00.right;
				pWVar2 = Wardraft_Dev_NewGunsSelfTest_World.get_Item(__this_00,this.id,in_x2);
				if (pWVar2 == null) goto LAB_02a8e894;
				g = pWVar2._Grabbable_k__BackingField;
				if ((Wardraft_Dev_NewGunsSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Dev_NewGunsSelfTest_TypeInfo);
				}
				__this_01 = Wardraft_Dev_NewGunsSelfTest.Grab(pWVar5,g,in_x2);
				this.__2__current = __this_01;
				iVar6 = 1;
			}
			func_0x026009b8(&this.__2__current,__this_01);
			bVar1 = true;
		}
		this.__1__state = iVar6;
		return bVar1;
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_NewGunsSelfTest_<GrabGun>d__42_System_Collections_IEnumerator_Reset__);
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
private sealed class NewGunsSelfTest.<HornetTest>d__49 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 1333
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public NewGunsSelfTest <>4__this; // 0x20
	public NewGunsSelfTest.World w; // 0x28
	private NewGunsSelfTest.<>c__DisplayClass49_0 <>8__1; // 0x30
	private Gun <gun>5__2; // 0x38
	private Magazine <mag>5__3; // 0x40
	private Rigidbody <rb>5__4; // 0x48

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
		float fVar1;
		bool bVar2;
		int iVar3;
		int iVar4;
		int iVar5;
		System_Action_ShotInfo__o *pSVar6;
		UnityEngine_Rigidbody_o *pUVar7;
		System_Collections_IEnumerator_o *pSVar8;
		UnityEngine_Transform_o *pUVar9;
		System_Object_array *args;
		long lVar10;
		Il2CppObject *pIVar11;
		System_String_o *pSVar12;
		Wardraft_Dev_NewGunsSelfTest_o *__this_00;
		undefined8 uVar13;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *extraout_x1_03;
		MethodInfo *extraout_x1_04;
		MethodInfo *in_x3;
		MethodInfo *pMVar14;
		Wardraft_Weapons_GunData_o *pWVar15;
		Wardraft_Weapons_MagazineWell_o *pWVar16;
		Wardraft_Dev_NewGunsSelfTest_o *__this_01;
		Wardraft_Weapons_Gun_o *pWVar17;
		Wardraft_Interaction_HandGrabber_o *pWVar18;
		Wardraft_Dev_NewGunsSelfTest___c__DisplayClass49_0_o *pWVar19;
		Wardraft_Weapons_Magazine_o *pWVar20;
		Wardraft_Weapons_Magazine_o *y;
		Wardraft_Weapons_Magazine_o **ppWVar21;
		Wardraft_Weapons_Gun_o **ppWVar22;
		UnityEngine_Vector3_o UVar23;
		UnityEngine_Vector3_o UVar24;
		int iStack_8c;
		int iStack_88;
		int iStack_84;
		float fStack_78;
		float fStack_74;

		if (7 < (uint)this.__1__state) {
			return false;
		}
		__this_01 = this.__4__this;
		switch(this.__1__state) {
		case 0:
			this.__1__state = -1;
			pWVar19 =  func_0x02600c80(Wardraft_Dev_NewGunsSelfTest_<>c__DisplayClass49_0_TypeInfo);
			System_Object.ctor(pWVar19);
			this.__8__1 = pWVar19;
			func_0x026009b8(&this.__8__1,pWVar19);
			if ((__this_01 == null) || (__this_01.report == null)) break;
			pMVar14 = 0x0;
			System_Text_StringBuilder.AppendLine(__this_01.report,"Hornet 50");
			if (this.w == null) break;
			pWVar17 = Wardraft_Dev_NewGunsSelfTest_World.Gun(this.w,0x2c,pMVar14);
			ppWVar22 = &this._gun_5__2;
			*ppWVar22 = pWVar17;
			func_0x026009b8(ppWVar22,pWVar17);
			if (this.w == null) break;
			pWVar20 = Wardraft_Dev_NewGunsSelfTest_World.Mag(this.w,0x2d,pMVar14);
			ppWVar21 = &this._mag_5__3;
			*ppWVar21 = pWVar20;
			func_0x026009b8(ppWVar21,pWVar20);
			if (this._gun_5__2 == null) break;
			iVar3 = Wardraft_Combat_WeaponDamage.Compute(this._gun_5__2.data,0,1,5.0);
			if (*ppWVar22 == null) break;
			iVar4 = Wardraft_Combat_WeaponDamage.Compute((*ppWVar22).data,0,1,40.0);
			if (*ppWVar22 == null) break;
			pMVar14 = 0x0;
			iVar5 = Wardraft_Combat_WeaponDamage.Compute((*ppWVar22).data,1,0,40.0);
			if (*ppWVar21 == null) break;
			if ((*ppWVar21).capacity == 0x4b) {
				if ((*ppWVar22 == null) || (pWVar15 = (*ppWVar22).data, pWVar15 == null)) break;
				if (pWVar15.roundsPerMinute != 970.0) goto code_r0x02a8ef84;
				if (iVar3 == 0x16) {
					bVar2 = iVar4 == 0xd && 99 < iVar5;
				}
				else {
					bVar2 = false;
				}
			}
			else {
		code_r0x02a8ef84:
				bVar2 = false;
			}
			args = func_0x02600adc(object___TypeInfo,5);
			if (*ppWVar21 != null) {
				fStack_74 = (float)(*ppWVar21).capacity;
				pIVar11 = func_0x02600b74(int_TypeInfo,&fStack_74);
				if (args != null) {
					if ((pIVar11 != null) && (lVar10 = func_0x02600b70(pIVar11,(((args.obj).klass)._1).element_class), lVar10 == 0)) goto code_r0x02a8f2ac;
					if ((int)args.Length == 0) goto code_r0x02a8f2a8;
					args[0] = pIVar11;
					func_0x026009b8(args.m_Items,pIVar11);
					if ((*ppWVar22 == null) || (pWVar15 = (*ppWVar22).data, pWVar15 == null)) break;
					fStack_78 = pWVar15.roundsPerMinute;
					pIVar11 = func_0x02600b74(float_TypeInfo,&fStack_78);
					if ((pIVar11 != null) && (lVar10 = func_0x02600b70(pIVar11,(((args.obj).klass)._1).element_class), lVar10 == 0))
					{
		code_r0x02a8f2ac:
						uVar13 = func_0x02600cac();
						FUN_02600b5c(uVar13,0);
					}
					if (1 < (uint)args.Length) {
						args[1] = pIVar11;
						func_0x026009b8(args.m_Items + 1,pIVar11);
						iStack_84 = iVar3;
						pIVar11 = func_0x02600b74(int_TypeInfo,&iStack_84);
						if ((pIVar11 != null) && (lVar10 = func_0x02600b70(pIVar11,(((args.obj).klass)._1).element_class), lVar10 == 0)) goto code_r0x02a8f2ac;
						if (2 < (uint)args.Length) {
							args[2] = pIVar11;
							func_0x026009b8(args.m_Items + 2,pIVar11);
							iStack_88 = iVar4;
							pIVar11 = func_0x02600b74(int_TypeInfo,&iStack_88);
							if ((pIVar11 != null) && (lVar10 = func_0x02600b70(pIVar11,(((args.obj).klass)._1).element_class), lVar10 == 0)) goto code_r0x02a8f2ac;
							if (3 < (uint)args.Length) {
								args[3] = pIVar11;
								func_0x026009b8(args.m_Items + 3,pIVar11);
								iStack_8c = iVar5;
								pIVar11 = func_0x02600b74(int_TypeInfo,&iStack_8c);
								if ((pIVar11 != null) && (lVar10 = func_0x02600b70(pIVar11,(((args.obj).klass)._1).element_class), lVar10 == 0)) goto code_r0x02a8f2ac;
								if (4 < (uint)args.Length) {
									args[4] = pIVar11;
									func_0x026009b8(args.m_Items + 4,pIVar11);
									pSVar12 = System_String.Format("data: {0} rds, {1} rpm, Siege body {2} (5 m) / {3} (40 m), head {4}",args);
									if (__this_01 != null) {
										Wardraft_Dev_NewGunsSelfTest.Check(__this_01,bVar2,pSVar12,pMVar14);
										pSVar8 = Wardraft_Dev_NewGunsSelfTest.GrabGun(__this_01,this.w,0x2c,pMVar14);
										this.__2__current = pSVar8;
										func_0x026009b8(&this.__2__current,pSVar8);
										this.__1__state = 1;
										return true;
									}
									break;
								}
							}
						}
					}
		code_r0x02a8f2a8:
					ThrowIndexOutOfRangeException();
				}
			}
			break;
		case 1:
			this.__1__state = -1;
			if (this.w != null) {
				pWVar18 = this.w.left;
				pWVar17 = this._gun_5__2;
				pWVar20 = this._mag_5__3;
				if ((Wardraft_Dev_NewGunsSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pSVar8 = Wardraft_Dev_NewGunsSelfTest.Insert(pWVar18,pWVar17,pWVar20,in_x3);
				this.__2__current = pSVar8;
				func_0x026009b8(&this.__2__current,pSVar8);
				iVar3 = 2;
		code_r0x02a8f26c:
				this.__1__state = iVar3;
				return true;
			}
			break;
		case 2:
			this.__1__state = -1;
			if ((this._gun_5__2 != null) && (pWVar16 = this._gun_5__2.magazineWell, pWVar16 != null)) {
				pWVar20 = pWVar16._Current_k__BackingField;
				y = this._mag_5__3;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar2 = UnityEngine_Object.op_Equality(pWVar20,y);
				if (__this_01 != null) {
					pSVar12 = "the top mag seats";
					Wardraft_Dev_NewGunsSelfTest.Check(__this_01,bVar2,"the top mag seats",in_x3);
					if (this.w != null) {
						pWVar18 = this.w.left;
						pWVar17 = this._gun_5__2;
						if ((Wardraft_Dev_NewGunsSelfTest_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pSVar8 = Wardraft_Dev_NewGunsSelfTest.Rack(pWVar18,pWVar17,0.06,pSVar12);
						this.__2__current = pSVar8;
						func_0x026009b8(&this.__2__current,pSVar8);
						iVar3 = 3;
						goto code_r0x02a8f26c;
					}
				}
			}
			break;
		case 3:
			pWVar19 = this.__8__1;
			this.__1__state = -1;
			if (pWVar19 != null) {
				pWVar19.shots = 0;
				pWVar17 = this._gun_5__2;
				pSVar6 = func_0x02600c80(System_Action<ShotInfo>_TypeInfo);
				System_Action<ShotInfo>.ctor(pSVar6,pWVar19, (longlong) Method_Wardraft_Dev_NewGunsSelfTest_<>c__DisplayClass49_0_<HornetTest>g__F_0__, 0x0);
				if (pWVar17 != null) {
					Wardraft_Weapons_Gun.add_Fired(pWVar17,pSVar6);
					if (this.w != null) {
						pWVar18 = this.w.right;
						pMVar14 = extraout_x1_00;
						if ((Wardraft_Dev_NewGunsSelfTest_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
							pMVar14 = extraout_x1_01;
						}
						Wardraft_Dev_NewGunsSelfTest.Trigger(pWVar18,1.0,pMVar14);
						pIVar11 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
						UnityEngine_WaitForSeconds.ctor(pIVar11,0.5);
						this.__2__current = pIVar11;
						func_0x026009b8(&this.__2__current,pIVar11);
						iVar3 = 4;
						goto code_r0x02a8f26c;
					}
				}
			}
			break;
		case 4:
			this.__1__state = -1;
			if (this.w != null) {
				pWVar18 = this.w.right;
				if ((Wardraft_Dev_NewGunsSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					method = extraout_x1_02;
				}
				Wardraft_Dev_NewGunsSelfTest.Trigger(pWVar18,0.0,method);
				pIVar11 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
				UnityEngine_WaitForSeconds.ctor(pIVar11,0.1);
				this.__2__current = pIVar11;
				func_0x026009b8(&this.__2__current,pIVar11);
				iVar3 = 5;
				goto code_r0x02a8f26c;
			}
			break;
		case 5:
			this.__1__state = -1;
			pWVar19 = this.__8__1;
			pWVar17 = this._gun_5__2;
			pSVar6 = func_0x02600c80(System_Action<ShotInfo>_TypeInfo);
			pMVar14 = 0x0;
			System_Action<ShotInfo>.ctor(pSVar6,pWVar19, (longlong) Method_Wardraft_Dev_NewGunsSelfTest_<>c__DisplayClass49_0_<HornetTest>g__F_0__, 0x0);
			if (pWVar17 != null) {
				Wardraft_Weapons_Gun.remove_Fired(pWVar17,pSVar6);
				if (this.__8__1 != null) {
					fVar1 = (float)this.__8__1.shots;
					fStack_74 = fVar1;
					pIVar11 = func_0x02600b74(int_TypeInfo,&fStack_74);
					pSVar12 = System_String.Format("full auto ~970 rpm ({0} shots in 0.5 s)",pIVar11);
					if (__this_01 != null) {
						Wardraft_Dev_NewGunsSelfTest.Check(__this_01,(int)fVar1 - 7U < 4,pSVar12,pMVar14);
						if (this._mag_5__3 != null) {
							pUVar7 =  UnityEngine_Component.GetComponent<object>(this._mag_5__3,  Method_UnityEngine_Component_GetComponent<Rigidbody>__);
							this._rb_5__4 = pUVar7;
							func_0x026009b8(&this._rb_5__4,pUVar7);
							if (this.w != null) {
								pWVar18 = this.w.right;
								pMVar14 = extraout_x1_03;
								if ((Wardraft_Dev_NewGunsSelfTest_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
									pMVar14 = extraout_x1_04;
								}
								pSVar8 = Wardraft_Dev_NewGunsSelfTest.Press(pWVar18,pMVar14);
								this.__2__current = pSVar8;
								func_0x026009b8(&this.__2__current,pSVar8);
								iVar3 = 6;
								goto code_r0x02a8f26c;
							}
						}
					}
				}
			}
			break;
		case 6:
			this.__1__state = -1;
			if ((this._gun_5__2 != null) && (pWVar16 = this._gun_5__2.magazineWell, pWVar16 != null)) {
				pWVar20 = pWVar16._Current_k__BackingField;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar2 = UnityEngine_Object.op_Equality(pWVar20,null);
				if (bVar2) {
					if (this._rb_5__4 == null) break;
					UVar23 = UnityEngine_Rigidbody.get_velocity(this._rb_5__4);
					if ((this._gun_5__2 == null) || (pUVar9 = UnityEngine_Component.get_transform(this._gun_5__2), pUVar9 == null)) break;
					UVar24 = UnityEngine_Transform.get_up(pUVar9);
					bVar2 = 0.3 < UVar23.z * UVar24.z + UVar23.x * UVar24.x + UVar23.y * UVar24.y;
				}
				else {
					bVar2 = false;
				}
				if (this._rb_5__4 != null) {
					UVar23 = UnityEngine_Rigidbody.get_velocity(this._rb_5__4);
					if ((this._gun_5__2 != null) && (pUVar9 = UnityEngine_Component.get_transform(this._gun_5__2), pUVar9 != null)) {
						UVar24 = UnityEngine_Transform.get_up(pUVar9);
						fStack_74 = UVar23.z * UVar24.z + UVar23.x * UVar24.x + UVar23.y * UVar24.y;
						pIVar11 = func_0x02600b74(float_TypeInfo,&fStack_74);
						pSVar12 = System_String.Format("A/X pops the mag UP off the receiver (v.up {0:F2} m/s)",pIVar11);
						if (__this_01 != null) {
							Wardraft_Dev_NewGunsSelfTest.Check(__this_01,bVar2,pSVar12,in_x3);
							Wardraft_Dev_NewGunsSelfTest.Drop(__this_00,this.w,0x2c,in_x3);
							pIVar11 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
							UnityEngine_WaitForSeconds.ctor(pIVar11,0.3);
							this.__2__current = pIVar11;
							func_0x026009b8(&this.__2__current,pIVar11);
							iVar3 = 7;
							goto code_r0x02a8f26c;
						}
					}
				}
			}
			break;
		case 7:
			this.__1__state = -1;
			return false;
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_NewGunsSelfTest_<HornetTest>d__49_System_Collections_IEnumerator_Reset__);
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
private sealed class NewGunsSelfTest.<Insert>d__46 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 1334
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public HandGrabber hand; // 0x20
	public Magazine mag; // 0x28
	public Gun gun; // 0x30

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
		System_Collections_IEnumerator_o *__this_00;
		UnityEngine_Transform_o *__this_01;
		UnityEngine_Transform_o *__this_02;
		MethodInfo *extraout_x1;
		MethodInfo *in_x2;
		Wardraft_Weapons_MagazineWell_o *pWVar2;
		Wardraft_Interaction_HandGrabber_o *hand;
		int iVar3;
		Wardraft_Interaction_Grabbable_o *g;
		UnityEngine_Vector3_o value;

		iVar3 = this.__1__state;
		bVar1 = false;
		if (iVar3 == 2) {
			iVar3 = -1;
		}
		else {
			if (iVar3 == 1) {
				this.__1__state = -1;
				if (this.mag == null) {
		LAB_02a8f448:
					ThrowNullReferenceException();
				}
				__this_01 = UnityEngine_Component.get_transform(this.mag);
				if ((((this.gun == null) || (pWVar2 = this.gun.magazineWell, pWVar2 == null)) || (__this_02 = pWVar2.socket, __this_02 == null)) || (value = UnityEngine_Transform.get_position(__this_02), __this_01 == null)) goto LAB_02a8f448;
				UnityEngine_Transform.set_position(__this_01,value);
				__this_00 =  func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
				UnityEngine_WaitForSeconds.ctor(__this_00,0.4);
				this.__2__current = __this_00;
				iVar3 = 2;
			}
			else {
				if (iVar3 != 0) {
					return false;
				}
				this.__1__state = -1;
				if (this.mag == null) goto LAB_02a8f448;
				hand = this.hand;
				g = this.mag._Grabbable_k__BackingField;
				if ((Wardraft_Dev_NewGunsSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Dev_NewGunsSelfTest_TypeInfo,method);
				}
				__this_00 = Wardraft_Dev_NewGunsSelfTest.Grab(hand,g,in_x2);
				this.__2__current = __this_00;
				iVar3 = 1;
			}
			func_0x026009b8(&this.__2__current,__this_00);
			bVar1 = true;
		}
		this.__1__state = iVar3;
		return bVar1;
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_NewGunsSelfTest_<Insert>d__46_System_Collections_IEnumerator_Reset__);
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
private sealed class NewGunsSelfTest.<OspreyTest>d__50 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 1335
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public NewGunsSelfTest <>4__this; // 0x20
	public NewGunsSelfTest.World w; // 0x28
	private NewGunsSelfTest.<>c__DisplayClass50_0 <>8__1; // 0x30
	private Gun <gun>5__2; // 0x38
	private ScopeView <scope>5__3; // 0x40
	private OpticZero <zero>5__4; // 0x48
	private Transform <lens>5__5; // 0x50
	private Transform <eye>5__6; // 0x58
	private float <apparent>5__7; // 0x60
	private Vector3 <f>5__8; // 0x64
	private Vector3 <rgt>5__9; // 0x70
	private Vector3 <up>5__10; // 0x7C
	private int <on>5__11; // 0x88
	private int <n>5__12; // 0x8C
	private float <worstMag>5__13; // 0x90
	private float[] <>7__wrap13; // 0x98
	private int <>7__wrap14; // 0xA0
	private float <back>5__16; // 0xA4
	private Vector2[] <>7__wrap16; // 0xA8
	private int <>7__wrap17; // 0xB0
	private Vector2 <o>5__19; // 0xB4
	private float[] <>7__wrap19; // 0xC0
	private int <>7__wrap20; // 0xC8
	private Camera <eyeCam>5__22; // 0xD0
	private RenderTexture <ert>5__23; // 0xD8
	private GameObject <wall>5__24; // 0xE0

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
		uint uVar1;
		bool bVar2;
		bool bVar3;
		Wardraft_Dev_NewGunsSelfTest_World_o *__this_00;
		Wardraft_Weapons_Magazine_o *pWVar4;
		System_Collections_IEnumerator_o *pSVar5;
		System_Action_ShotInfo__o *pSVar6;
		UnityEngine_Transform_o *pUVar7;
		Il2CppObject *arg2;
		Il2CppObject *pIVar8;
		Il2CppObject *pIVar9;
		System_String_o *pSVar10;
		System_Single_array **ppSVar11;
		UnityEngine_GameObject_o *pUVar12;
		UnityEngine_Transform_o *pUVar13;
		Wardraft_Dev_NewGunsSelfTest_o *__this_01;
		Wardraft_Weapons_Gun_o *pWVar14;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *extraout_x1_03;
		MethodInfo *extraout_x1_04;
		MethodInfo *method_00;
		MethodInfo *in_x2;
		Il2CppObject *in_x3;
		MethodInfo *method_01;
		MethodInfo *pMVar15;
		int iVar16;
		uint uVar17;
		Wardraft_Weapons_ScopeView_o *pWVar18;
		Wardraft_Weapons_OpticZero_o *pWVar19;
		UnityEngine_Vector3_StaticFields *pUVar20;
		System_Single_array *pSVar21;
		UnityEngine_Vector2_array *pUVar22;
		Wardraft_Dev_NewGunsSelfTest_o *__this_02;
		Wardraft_Interaction_HandGrabber_o *pWVar23;
		Wardraft_Weapons_ScopeView_o **ppWVar24;
		UnityEngine_Camera_o **ppUVar25;
		UnityEngine_GameObject_o **ppUVar26;
		Wardraft_Dev_NewGunsSelfTest___c__DisplayClass50_0_o *pWVar27;
		UnityEngine_Transform_o **ppUVar28;
		UnityEngine_Camera_o *pUVar29;
		UnityEngine_RenderTexture_o **ppUVar30;
		UnityEngine_Object_o *pUVar31;
		UnityEngine_RenderTexture_o *pUVar32;
		Wardraft_Weapons_Gun_o **ppWVar33;
		Wardraft_Weapons_GunData_o *data;
		float fVar34;
		float fVar35;
		double dVar36;
		float fVar37;
		undefined4 uVar38;
		undefined4 uVar39;
		undefined4 uVar40;
		float fVar41;
		float fVar42;
		float fVar43;
		float fVar44;
		float fVar45;
		float fVar46;
		float fVar47;
		float fVar48;
		undefined4 uVar49;
		undefined4 uVar50;
		undefined4 uVar51;
		undefined4 uVar52;
		UnityEngine_Vector3_o position;
		UnityEngine_Vector3_o UVar53;
		UnityEngine_Vector3_o UVar54;
		UnityEngine_Vector3_o UVar55;
		UnityEngine_Vector3_o value;
		UnityEngine_Vector3_o value_00;
		UnityEngine_Vector3_o euler;
		UnityEngine_Color_o UVar56;
		UnityEngine_Color_o UVar57;
		UnityEngine_Quaternion_o UVar58;
		float fStack_b8;
		float fStack_b4;
		float fStack_b0;
		float fStack_ac;
		float fStack_a8;
		float fStack_a4;
		float fStack_a0;
		float fStack_9c;
		float fStack_98;
		float fStack_94;

		if (0xe < (uint)this.__1__state) {
			return false;
		}
		__this_02 = this.__4__this;
		switch(this.__1__state) {
		case 0:
			this.__1__state = -1;
			pWVar27 =  func_0x02600c80(Wardraft_Dev_NewGunsSelfTest_<>c__DisplayClass50_0_TypeInfo);
			System_Object.ctor(pWVar27);
			this.__8__1 = pWVar27;
			func_0x026009b8(&this.__8__1,pWVar27);
			if ((__this_02 == null) || (__this_02.report == null)) break;
			pMVar15 = 0x0;
			System_Text_StringBuilder.AppendLine(__this_02.report,"Osprey 50");
			if (this.w == null) break;
			pWVar14 = Wardraft_Dev_NewGunsSelfTest_World.Gun(this.w,0x2e,pMVar15);
			ppWVar33 = &this._gun_5__2;
			*ppWVar33 = pWVar14;
			func_0x026009b8(ppWVar33,pWVar14);
			if (*ppWVar33 == null) break;
			data = (*ppWVar33).data;
			fVar48 = (float)Wardraft_Combat_WeaponDamage.Compute(data,0,1,400.0);
			fVar35 = (float)Wardraft_Combat_WeaponDamage.Compute(data,1,0,400.0);
			pMVar15 = 0x7;
			method_01 = 0x0;
			fVar37 = (float)Wardraft_Combat_WeaponDamage.Compute(data,0,7,5.0);
			if (data == null) break;
			if (data.actionType == 2) {
				if (*ppWVar33 == null) break;
				bVar3 = Wardraft_Weapons_Gun.get_IsBoltAction(*ppWVar33);
				if (!bVar3) goto code_r0x02a90574;
				if ((this.w == null) || (pWVar4 = Wardraft_Dev_NewGunsSelfTest_World.Mag(this.w,0x2f,pMVar15), pWVar4 == null)) break;
				bVar3 = pWVar4.capacity == 8;
			}
			else {
		code_r0x02a90574:
				bVar3 = false;
			}
			if ((this.w != null) && (pWVar4 = Wardraft_Dev_NewGunsSelfTest_World.Mag(this.w,0x2f,pMVar15), pWVar4 != null)) {
				fStack_a8 = (float)pWVar4.capacity;
				pIVar8 = func_0x02600b74(int_TypeInfo,&fStack_a8);
				pSVar10 = System_String.Format("bolt action, 8 rds ({0})",pIVar8);
				Wardraft_Dev_NewGunsSelfTest.Check(__this_02,bVar3,pSVar10,method_01);
				fStack_a8 = fVar48;
				pIVar8 = func_0x02600b74(int_TypeInfo,&fStack_a8);
				fStack_b8 = fVar35;
				pIVar9 = func_0x02600b74(int_TypeInfo,&fStack_b8);
				fStack_94 = fVar37;
				arg2 = func_0x02600b74(int_TypeInfo,&fStack_94);
				pSVar10 = System_String.Format("kills with a body ({0}) or head ({1}) hit at 400 m; a hand hit does {2} (60% of 135)",pIVar8,pIVar9,arg2);
				Wardraft_Dev_NewGunsSelfTest.Check(__this_02,99 < (int)fVar48 && (99 < (int)fVar35 && fVar37 == 1.13505e-43),pSVar10, arg2);
				pSVar5 = Wardraft_Dev_NewGunsSelfTest.GrabGun(__this_02,this.w,0x2e,arg2);
				this.__2__current = pSVar5;
				func_0x026009b8(&this.__2__current,pSVar5);
				this.__1__state = 1;
				return true;
			}
			break;
		case 1:
			__this_00 = this.w;
			this.__1__state = -1;
			if (__this_00 != null) {
				pWVar23 = __this_00.left;
				pWVar14 = this._gun_5__2;
				pWVar4 = Wardraft_Dev_NewGunsSelfTest_World.Mag(__this_00,0x2f,in_x2);
				if ((Wardraft_Dev_NewGunsSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Dev_NewGunsSelfTest_TypeInfo);
				}
				pSVar5 = Wardraft_Dev_NewGunsSelfTest.Insert(pWVar23,pWVar14,pWVar4,in_x3);
				this.__2__current = pSVar5;
				func_0x026009b8(&this.__2__current,pSVar5);
				iVar16 = 2;
				goto code_r0x02a90d84;
			}
			break;
		case 2:
			this.__1__state = -1;
			if (this.w != null) {
				pWVar23 = this.w.left;
				pWVar14 = this._gun_5__2;
				if ((Wardraft_Dev_NewGunsSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pSVar5 = Wardraft_Dev_NewGunsSelfTest.Rack(pWVar23,pWVar14,0.1,in_x2);
				this.__2__current = pSVar5;
				func_0x026009b8(&this.__2__current,pSVar5);
				iVar16 = 3;
				goto code_r0x02a90d84;
			}
			break;
		case 3:
			pWVar27 = this.__8__1;
			this.__1__state = -1;
			if (pWVar27 != null) {
				pWVar27.shots = 0;
				pWVar14 = this._gun_5__2;
				pSVar6 = func_0x02600c80(System_Action<ShotInfo>_TypeInfo);
				System_Action<ShotInfo>.ctor(pSVar6,pWVar27, (longlong) Method_Wardraft_Dev_NewGunsSelfTest_<>c__DisplayClass50_0_<OspreyTest>g__F_0__, 0x0);
				if (pWVar14 != null) {
					Wardraft_Weapons_Gun.add_Fired(pWVar14,pSVar6);
					if (this.w != null) {
						pWVar23 = this.w.right;
						pMVar15 = extraout_x1_00;
						if ((Wardraft_Dev_NewGunsSelfTest_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
							pMVar15 = extraout_x1_01;
						}
						Wardraft_Dev_NewGunsSelfTest.Trigger(pWVar23,1.0,pMVar15);
						pIVar8 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
						UnityEngine_WaitForSeconds.ctor(pIVar8,1.5);
						this.__2__current = pIVar8;
						func_0x026009b8(&this.__2__current,pIVar8);
						iVar16 = 4;
						goto code_r0x02a90d84;
					}
				}
			}
			break;
		case 4:
			this.__1__state = -1;
			if (this.w != null) {
				pWVar23 = this.w.right;
				if ((Wardraft_Dev_NewGunsSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					method = extraout_x1_02;
				}
				Wardraft_Dev_NewGunsSelfTest.Trigger(pWVar23,0.0,method);
				pIVar8 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
				UnityEngine_WaitForSeconds.ctor(pIVar8,0.1);
				this.__2__current = pIVar8;
				func_0x026009b8(&this.__2__current,pIVar8);
				iVar16 = 5;
				goto code_r0x02a90d84;
			}
			break;
		case 5:
			this.__1__state = -1;
			pWVar27 = this.__8__1;
			pWVar14 = this._gun_5__2;
			pSVar6 = func_0x02600c80(System_Action<ShotInfo>_TypeInfo);
			pMVar15 = 0x0;
			System_Action<ShotInfo>.ctor(pSVar6,pWVar27, (longlong) Method_Wardraft_Dev_NewGunsSelfTest_<>c__DisplayClass50_0_<OspreyTest>g__F_0__, 0x0);
			if (pWVar14 != null) {
				Wardraft_Weapons_Gun.remove_Fired(pWVar14,pSVar6);
				if (this.__8__1 != null) {
					fVar48 = (float)this.__8__1.shots;
					fStack_a8 = fVar48;
					pIVar8 = func_0x02600b74(int_TypeInfo,&fStack_a8);
					pSVar10 = System_String.Format("semi: holding the trigger 1.5 s fires once ({0})",pIVar8);
					if (__this_02 != null) {
						Wardraft_Dev_NewGunsSelfTest.Check(__this_02,fVar48 == 1.4013e-45,pSVar10,pMVar15);
						if (this._gun_5__2 != null) {
							pWVar18 =  UnityEngine_Component.GetComponent<object>(this._gun_5__2,  Method_UnityEngine_Component_GetComponent<ScopeView>__);
							ppWVar24 = &this._scope_5__3;
							*ppWVar24 = pWVar18;
							func_0x026009b8(ppWVar24,pWVar18);
							if (this._gun_5__2 != null) {
								pWVar19 =  UnityEngine_Component.GetComponent<object>(this._gun_5__2,  Method_UnityEngine_Component_GetComponent<OpticZero>__);
								this._zero_5__4 = pWVar19;
								func_0x026009b8(&this._zero_5__4,pWVar19);
								if ((this._gun_5__2 != null) && (pUVar7 = UnityEngine_Component.get_transform(this._gun_5__2), pUVar7 != null)) {
									pUVar7 = UnityEngine_Transform.Find(pUVar7,"ScopeLens");
									this._lens_5__5 = pUVar7;
									func_0x026009b8();
									pUVar12 =  func_0x02600c80(UnityEngine_GameObject_TypeInfo);
									UnityEngine_GameObject.ctor(pUVar12,"__ScopeEye");
									if (pUVar12 != null) {
										pUVar7 = UnityEngine_GameObject.get_transform(pUVar12);
										ppUVar28 = &this._eye_5__6;
										*ppUVar28 = pUVar7;
										func_0x026009b8(ppUVar28,pUVar7);
										if (this._lens_5__5 != null) {
											pUVar7 = *ppUVar28;
											UVar54 = UnityEngine_Transform.get_position(this._lens_5__5);
											if ((this._gun_5__2 != null) && (pUVar13 = UnityEngine_Component.get_transform(this._gun_5__2), pUVar13 != null)) {
												UVar55 = UnityEngine_Transform.get_forward(pUVar13);
												if ((this._gun_5__2 != null) && ((pUVar13 = UnityEngine_Component.get_transform(this._gun_5__2), pUVar13 != 0x0 && (UVar58 = UnityEngine_Transform.get_rotation(pUVar13), pUVar7 != null)))) {
													position.x = UVar54.x - UVar55.x * 0.5;
													position.y = UVar54.y - UVar55.y * 0.5;
													position.z = UVar54.z - UVar55.z * 0.5;
													UnityEngine_Transform.SetPositionAndRotation(pUVar7,position,UVar58);
													pWVar18 = *ppWVar24;
													if ((Wardraft_Weapons_ScopeView_TypeInfo._2).cctor_finished == 0) {
														func_0x02600b6c();
													}
													ppWVar24 = &Wardraft_Weapons_ScopeView.TestOnly;
													*ppWVar24 = pWVar18;
													func_0x026009b8(ppWVar24,pWVar18);
													Wardraft_Weapons_ScopeView.TestEye = this._eye_5__6;
													func_0x026009b8();
													this.__2__current = 0x0;
													func_0x026009b8(&this.__2__current,0);
													iVar16 = 6;
													goto code_r0x02a90d84;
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
		case 6:
			this.__2__current = 0x0;
			this.__1__state = -1;
			func_0x026009b8(&this.__2__current,0);
			iVar16 = 7;
			goto code_r0x02a90d84;
		case 7:
			pWVar18 = this._scope_5__3;
			this.__1__state = -1;
			if (pWVar18 != null) {
				if (pWVar18._AtEye_k__BackingField == false) {
					bVar3 = pWVar18._AimWeight_k__BackingField == 0.0;
				}
				else {
					bVar3 = false;
				}
				fStack_b8 = (float)CONCAT31(fStack_b8._1_3_,pWVar18._AtEye_k__BackingField);
				pIVar8 = func_0x02600b74(bool_TypeInfo,&fStack_b8);
				if (this._scope_5__3 != null) {
					fStack_a8 = this._scope_5__3._AimWeight_k__BackingField;
					pIVar9 = func_0x02600b74(float_TypeInfo,&fStack_a8);
					pMVar15 = 0x0;
					pSVar10 = System_String.Format("eye 50 cm away = NOT scoped (at eye {0}, aim weight {1:F2}; the picture itself stays on while held by design, 2026-11-18)",pIVar8,pIVar9);
					if (__this_02 != null) {
						Wardraft_Dev_NewGunsSelfTest.Check(__this_02,bVar3,pSVar10,pMVar15);
						if (this._lens_5__5 != null) {
							pUVar7 = this._eye_5__6;
							UVar54 = UnityEngine_Transform.get_position(this._lens_5__5);
							if ((this._gun_5__2 != null) && (pUVar13 = UnityEngine_Component.get_transform(this._gun_5__2), pUVar13 != null)) {
								UVar55 = UnityEngine_Transform.get_forward(pUVar13);
								if (pUVar7 != null) {
									value.z = UVar54.z - UVar55.z * 0.07;
									value.y = UVar54.y - UVar55.y * 0.07;
									value.x = UVar54.x - UVar55.x * 0.07;
									UnityEngine_Transform.set_position(pUVar7,value);
									this.__2__current = 0x0;
									func_0x026009b8(&this.__2__current,0);
									iVar16 = 8;
									goto code_r0x02a90d84;
								}
							}
						}
					}
				}
			}
			break;
		case 8:
			this.__2__current = 0x0;
			this.__1__state = -1;
			func_0x026009b8(&this.__2__current,0);
			iVar16 = 9;
			goto code_r0x02a90d84;
		case 9:
			pWVar18 = this._scope_5__3;
			this.__1__state = -1;
			this._apparent_5__7 = 19.455156;
			if (pWVar18 != null) {
				if ((pWVar18._AtEye_k__BackingField == false) || (pWVar18._Active_k__BackingField == false))
				{
					bVar3 = false;
				}
				else {
					pUVar29 = pWVar18.cam;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar3 = UnityEngine_Object.op_Inequality(pUVar29,null);
					if (bVar3) {
						if (this._scope_5__3 == null) break;
						bVar3 = 0 < this._scope_5__3._RenderedFrames_k__BackingField;
					}
					else {
						bVar3 = false;
					}
				}
				if (__this_02 != null) {
					Wardraft_Dev_NewGunsSelfTest.Check(__this_02,bVar3,"scoped at the eye (7 cm behind the eyepiece): picture rendered",in_x3);
					if ((this._gun_5__2 != null) && (pUVar7 = UnityEngine_Component.get_transform(this._gun_5__2), pUVar7 != null)) {
						UVar54 = UnityEngine_Transform.get_forward(pUVar7);
						pWVar14 = this._gun_5__2;
						(this._f_5__8).x = UVar54.x;
						(this._f_5__8).y = UVar54.y;
						(this._f_5__8).z = UVar54.z;
						if ((pWVar14 != null) && (pUVar7 = UnityEngine_Component.get_transform(pWVar14), pUVar7 != null)) {
							UVar54 = UnityEngine_Transform.get_right(pUVar7);
							pWVar14 = this._gun_5__2;
							(this._rgt_5__9).x = UVar54.x;
							(this._rgt_5__9).y = UVar54.y;
							(this._rgt_5__9).z = UVar54.z;
							if ((pWVar14 != null) && (pUVar7 = UnityEngine_Component.get_transform(pWVar14), pUVar7 != null)) {
								UVar54 = UnityEngine_Transform.get_up(pUVar7);
								(this._up_5__10).x = UVar54.x;
								(this._up_5__10).y = UVar54.y;
								(this._up_5__10).z = UVar54.z;
								this._on_5__11 = 0;
								this._n_5__12 = 0;
								this._worstMag_5__13 = 0.0;
								pSVar21 = func_0x02600adc(float___TypeInfo,3);
								System_Runtime_CompilerServices_RuntimeHelpers.InitializeArray(pSVar21, _Field_<PrivateImplementationDetails>_26F237E8CA5D737D822B3B4ECA3A2294F08F21F5A15A3FABD840A14A9AE98EBF);
								this.__7__wrap13 = pSVar21;
								func_0x026009b8(&this.__7__wrap13,pSVar21);
								uVar17 = 0;
								this.__7__wrap14 = 0;
								while( true ) {
									pSVar21 = this.__7__wrap13;
									if (pSVar21 == null) break;
									uVar1 = (uint)pSVar21.Length;
									if ((int)uVar1 <= (int)uVar17) {
										this.__7__wrap13 = 0x0;
										func_0x026009b8(&this.__7__wrap13,0);
										fVar48 = (float)this._on_5__11;
										fVar35 = (float)this._n_5__12;
										fStack_a8 = fVar48;
										pIVar8 = func_0x02600b74(int_TypeInfo,&fStack_a8);
										fStack_b8 = (float)this._n_5__12;
										pIVar9 = func_0x02600b74(int_TypeInfo,&fStack_b8);
										pMVar15 = 0x0;
										pSVar10 = System_String.Format("eye box: scope ON at {0}/{1} eye positions 4-18 cm behind, up to 4.5 cm off the axis (both eyes = centre +-32 mm), head turned up to 20 deg",pIVar8,pIVar9);
										if (__this_02 != null) {
											Wardraft_Dev_NewGunsSelfTest.Check(__this_02,fVar48 == fVar35,pSVar10,pMVar15);
											if (this._scope_5__3 != null) {
												fVar48 = this._worstMag_5__13;
												fStack_94 = this._scope_5__3.magnification;
												pIVar8 = func_0x02600b74(float_TypeInfo,&fStack_94);
												fStack_98 = this._worstMag_5__13 * 100.0;
												pIVar9 = func_0x02600b74(float_TypeInfo,&fStack_98);
												pMVar15 = 0x0;
												pSVar10 = System_String.Format("true zoom: {0:F1}x within {1:F1}% at every eye position (4-18 cm behind the eyepiece)",pIVar8,pIVar9);
												Wardraft_Dev_NewGunsSelfTest.Check(__this_02,fVar48 < 0.03,pSVar10,pMVar15);
												if (this._lens_5__5 != null) {
													pUVar7 = this._eye_5__6;
													UVar54 = UnityEngine_Transform.get_position(this._lens_5__5);
													if (this._gun_5__2 != null) {
														fVar48 = (this._f_5__8).x;
														fVar35 = (this._f_5__8).y;
														fVar37 = (this._f_5__8).z;
														pUVar13 = UnityEngine_Component.get_transform(this._gun_5__2);
														if ((pUVar13 != null) && (UVar58 = UnityEngine_Transform.get_rotation(pUVar13), pUVar7 != null)) {
															UVar55.x = UVar54.x - fVar48 * 0.07;
															UVar55.y = UVar54.y - fVar35 * 0.07;
															UVar55.z = UVar54.z - fVar37 * 0.07;
															UnityEngine_Transform.SetPositionAndRotation(pUVar7,UVar55,UVar58);
															this.__2__current = 0x0;
															func_0x026009b8(&this.__2__current,0);
															iVar16 = 0xb;
															goto code_r0x02a90d84;
														}
													}
												}
											}
										}
										break;
									}
									if (uVar1 <= uVar17) goto code_r0x02a912a8;
									this._back_5__16 = pSVar21[(int)uVar17];
									pUVar22 =  func_0x02600adc(UnityEngine_Vector2___TypeInfo,6);
									if (pUVar22 == null) break;
									uVar17 = (uint)pUVar22.Length;
									if (((((uVar17 == 0) || (pUVar22[0] = UnityEngine_Vector2.zeroVector, uVar17 == 1)) || (pUVar22[1].x = 0.032, pUVar22[1].y = 0.0, uVar17 < 3)) || ((pUVar22[2].x = -0.032, pUVar22[2].y = 0.0, uVar17 == 3 || (pUVar22[3].x = 0.03, pUVar22[3].y = 0.03, uVar17 < 5)))) || (pUVar22[4].x = -0.04, pUVar22[4].y = -0.02, uVar17 == 5)) goto code_r0x02a912a8;
									pUVar22[5].x = 0.0;
									pUVar22[5].y = 0.045;
									this.__7__wrap16 = pUVar22;
									func_0x026009b8(&this.__7__wrap16,pUVar22);
									uVar17 = 0;
									this.__7__wrap17 = 0;
									while( true ) {
										pUVar22 = this.__7__wrap16;
										if (pUVar22 == null) goto code_r0x02a912ac;
										uVar1 = (uint)pUVar22.Length;
										if ((int)uVar1 <= (int)uVar17) break;
										if (uVar1 <= uVar17) goto code_r0x02a912a8;
										this._o_5__19 = pUVar22[(int)uVar17];
										pSVar21 = func_0x02600adc(float___TypeInfo,3);
										if (pSVar21 == null) goto code_r0x02a912ac;
										uVar17 = (uint)pSVar21.Length;
										if ((uVar17 < 2) || (pSVar21[1] = 12.0, uVar17 == 2)) goto code_r0x02a912a8;
										pSVar21[2] = -20.0;
										this.__7__wrap19 = pSVar21;
										func_0x026009b8(&this.__7__wrap19);
										uVar17 = 0;
										this.__7__wrap20 = 0;
		code_r0x02a90f0c:
										pSVar21 = this.__7__wrap19;
										if (pSVar21 == null) goto code_r0x02a912ac;
										uVar1 = (uint)pSVar21.Length;
										if ((int)uVar17 < (int)uVar1) {
											if (uVar1 <= uVar17) goto code_r0x02a912a8;
											if (this._lens_5__5 == null) goto code_r0x02a912ac;
											fVar48 = pSVar21[(int)uVar17];
											pUVar7 = this._eye_5__6;
											UVar54 = UnityEngine_Transform.get_position(this._lens_5__5);
											if (pUVar7 == null) goto code_r0x02a912ac;
											fVar35 = this._back_5__16;
											uVar49 = (this._f_5__8).x;
											uVar51 = (this._f_5__8).y;
											fVar37 = (this._o_5__19).x;
											fVar41 = (this._o_5__19).y;
											uVar38 = (this._rgt_5__9).x;
											uVar40 = (this._rgt_5__9).y;
											uVar50 = (this._up_5__10).x;
											uVar52 = (this._up_5__10).y;
											value_00.x = (UVar54.x - (float)uVar49 * fVar35) + (float)uVar38 * fVar37 + (float)uVar50 * fVar41;
											value_00.z = (UVar54.z - fVar35 * (this._f_5__8).z) + fVar37 * (this._rgt_5__9).z + fVar41 * (this._up_5__10).z;
											value_00.y = (UVar54.y - (float)uVar51 * fVar35) + (float)uVar40 * fVar37 + (float)uVar52 * fVar41;
											UnityEngine_Transform.set_position(pUVar7,value_00);
											if (this._gun_5__2 == null) goto code_r0x02a912ac;
											pUVar13 = this._eye_5__6;
											pUVar7 = UnityEngine_Component.get_transform(this._gun_5__2);
											if (pUVar7 == null) goto code_r0x02a912ac;
											UVar58 = UnityEngine_Transform.get_rotation(pUVar7);
											fVar46 = UVar58.w;
											fVar44 = UVar58.z;
											fVar37 = UVar58.y;
											fVar35 = UVar58.x;
											euler.x = fVar48 * 0.017453292;
											euler.y = fVar48 * 0.5 * 0.017453292;
											euler.z = 0.0;
											UVar58 = UnityEngine_Quaternion.Internal_FromEulerRad(euler);
											fVar34 = UVar58.w;
											fVar47 = UVar58.z;
											fVar41 = UVar58.y;
											fVar48 = UVar58.x;
											if (pUVar13 == null) goto code_r0x02a912ac;
											UVar58.w = ((fVar46 * fVar34 - fVar35 * fVar48) - fVar37 * fVar41) - fVar44 * fVar47;
											UVar58.z = (fVar35 * fVar41 + fVar46 * fVar47 + fVar44 * fVar34) - fVar37 * fVar48;
											UVar58.y = (fVar44 * fVar48 + fVar46 * fVar41 + fVar37 * fVar34) - fVar35 * fVar47;
											UVar58.x = (fVar37 * fVar47 + fVar46 * fVar48 + fVar35 * fVar34) - fVar44 * fVar41;
											UnityEngine_Transform.set_rotation(pUVar13,UVar58);
											this.__2__current = 0x0;
											func_0x026009b8(&this.__2__current,0);
											iVar16 = 10;
											goto code_r0x02a90d84;
										}
										this.__7__wrap19 = 0x0;
										func_0x026009b8(&this.__7__wrap19,0);
										iVar16 = this.__7__wrap17;
										(this._o_5__19).x = 0.0;
										(this._o_5__19).y = 0.0;
										uVar17 = iVar16 + 1;
										this.__7__wrap17 = uVar17;
									}
									this.__7__wrap16 = 0x0;
									func_0x026009b8(&this.__7__wrap16,0);
									uVar17 = this.__7__wrap14 + 1;
									this.__7__wrap14 = uVar17;
								}
							}
						}
					}
				}
			}
			break;
		case 10:
			pWVar18 = this._scope_5__3;
			this.__1__state = -1;
			this._n_5__12 = this._n_5__12 + 1;
			if (pWVar18 != null) {
				if (pWVar18._AtEye_k__BackingField != false) {
					this._on_5__11 = this._on_5__11 + 1;
				}
				pUVar29 = pWVar18.cam;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar3 = UnityEngine_Object.op_Inequality(pUVar29,null);
				if (!bVar3) {
		code_r0x02a8fea0:
					uVar17 = this.__7__wrap20 + 1;
					this.__7__wrap20 = uVar17;
					goto code_r0x02a90f0c;
				}
				if (this._scope_5__3 != null) {
					if (this._scope_5__3._AtEye_k__BackingField == false) goto code_r0x02a8fea0;
					if (this._lens_5__5 != null) {
						UVar54 = UnityEngine_Transform.get_position(this._lens_5__5);
						if (this._eye_5__6 != null) {
							UVar55 = UnityEngine_Transform.get_position(this._eye_5__6);
							if ((this._gun_5__2 != null) && (pUVar7 = UnityEngine_Component.get_transform(this._gun_5__2), pUVar7 != null)) {
								UVar53 = UnityEngine_Transform.get_forward(pUVar7);
								pWVar18 = this._scope_5__3;
								if ((pWVar18 != null) && (pWVar18.cam != null)) {
									fVar35 = pWVar18.lensRadius;
									fVar48 = UnityEngine_Camera.get_fieldOfView(pWVar18.cam);
									pWVar18 = this._scope_5__3;
									if (pWVar18 != null) {
										fVar41 = this._worstMag_5__13;
										fVar37 = (UVar54.z - UVar55.z) * UVar53.z + (UVar54.x - UVar55.x) * UVar53.x + (UVar54.y - UVar55.y) * UVar53.y;
										if (fVar37 <= 0.035) {
											fVar37 = 0.035;
										}
										fVar35 = (float)func_0x05699be0(fVar35 / fVar37);
										fVar48 = ABS((((fVar35 + fVar35) * 57.29578) / fVar48) / pWVar18.magnification + -1.0);
										if (fVar41 <= fVar48) {
											fVar41 = fVar48;
										}
										this._worstMag_5__13 = fVar41;
										goto code_r0x02a8fea0;
									}
								}
							}
						}
					}
				}
			}
			break;
		case 0xb:
			pWVar18 = this._scope_5__3;
			this.__1__state = -1;
			*(undefined8 *)&(this._f_5__8).z = 0;
			(this._f_5__8).x = 0.0;
			(this._f_5__8).y = 0.0;
			(this._up_5__10).x = 0.0;
			(this._up_5__10).y = 0.0;
			(this._rgt_5__9).y = 0.0;
			(this._rgt_5__9).z = 0.0;
			(this._up_5__10).z = 0.0;
			if (pWVar18 == null) break;
			pUVar29 = pWVar18.cam;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar3 = UnityEngine_Object.op_Inequality(pUVar29,null);
			if (bVar3) {
				if ((this._scope_5__3 == null) || (pUVar29 = this._scope_5__3.cam, pUVar29 == null)) break;
				fVar48 = this._apparent_5__7;
				fStack_a8 = UnityEngine_Camera.get_fieldOfView(pUVar29);
				fStack_a8 = fVar48 / fStack_a8;
				bVar2 = 4.0 <= fStack_a8;
				bVar3 = fStack_a8 <= 6.0;
				pIVar8 = func_0x02600b74(float_TypeInfo,&fStack_a8);
				fStack_b8 = this._apparent_5__7;
				pIVar9 = func_0x02600b74(float_TypeInfo,&fStack_b8);
				if ((this._scope_5__3 == null) || (pUVar29 = this._scope_5__3.cam, pUVar29 == null)) break;
				fStack_94 = UnityEngine_Camera.get_fieldOfView(pUVar29);
				in_x3 = func_0x02600b74(float_TypeInfo,&fStack_94);
				pSVar10 = System_String.Format("magnification {0:F1}x (eyepiece {1:F1} deg seen at the eye / camera FOV {2:F2} deg)",pIVar8,pIVar9,in_x3);
				if (__this_02 == null) break;
				Wardraft_Dev_NewGunsSelfTest.Check(__this_02,bVar2 && bVar3,pSVar10,in_x3);
			}
			if (this._scope_5__3 == null) break;
			pUVar29 = this._scope_5__3.cam;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar3 = UnityEngine_Object.op_Inequality(pUVar29,null);
			if (bVar3) {
				if ((this._eye_5__6 != null) && (pUVar12 = UnityEngine_Component.get_gameObject(this._eye_5__6), pUVar12 != null)) {
					pUVar29 =  UnityEngine_GameObject.AddComponent<object>(pUVar12, Method_UnityEngine_GameObject_AddComponent<Camera>__);
					ppUVar25 = &this._eyeCam_5__22;
					*ppUVar25 = pUVar29;
					func_0x026009b8(ppUVar25,pUVar29);
					if (*ppUVar25 != null) {
						UnityEngine_Camera.set_fieldOfView(*ppUVar25,60.0);
						if (*ppUVar25 != null) {
							UnityEngine_Camera.set_nearClipPlane(*ppUVar25,0.01);
							if (*ppUVar25 != null) {
								UnityEngine_Behaviour.set_enabled(*ppUVar25,false);
								pUVar32 =  func_0x02600c80(UnityEngine_RenderTexture_TypeInfo);
								UnityEngine_RenderTexture.ctor(pUVar32,0x200,0x200,0x10);
								this._ert_5__23 = pUVar32;
								func_0x026009b8(&this._ert_5__23,pUVar32);
								if (this._eyeCam_5__22 != null) {
									UnityEngine_Camera.set_targetTexture(this._eyeCam_5__22,this._ert_5__23);
									this.__2__current = 0x0;
									func_0x026009b8(&this.__2__current,0);
									iVar16 = 0xc;
									goto code_r0x02a90d84;
								}
							}
						}
					}
				}
				break;
			}
			goto code_r0x02a90398;
		case 0xc:
			this.__1__state = -1;
			if ((this._scope_5__3 == null) || (pUVar29 = this._scope_5__3.cam, pUVar29 == null)) break;
			UnityEngine_Camera.Render(pUVar29);
			ppUVar25 = &this._eyeCam_5__22;
			if (*ppUVar25 == null) break;
			UnityEngine_Camera.Render(*ppUVar25);
			if (this._lens_5__5 == null) break;
			uVar39 = 0;
			UVar54 = UnityEngine_Transform.TransformPoint(this._lens_5__5,0.0053999997,0.0053999997,0.0);
			if (*ppUVar25 == null) break;
			UVar54 = UnityEngine_Camera.WorldToViewportPoint(*ppUVar25,UVar54);
			ppUVar30 = &this._ert_5__23;
			pUVar32 = *ppUVar30;
			pMVar15 = extraout_x1_03;
			if ((Wardraft_Dev_NewGunsSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UVar54.x,CONCAT44(uVar39,UVar54.y),UVar54.z);
				pMVar15 = extraout_x1_04;
			}
			UVar56 = Wardraft_Dev_NewGunsSelfTest.ReadPixel(pUVar32,UVar54.x,UVar54.y,pMVar15);
			if ((this._scope_5__3 == null) || (pUVar29 = this._scope_5__3.cam, pUVar29 == null)) break;
			pUVar32 = UnityEngine_Camera.get_targetTexture(pUVar29);
			UVar57 = Wardraft_Dev_NewGunsSelfTest.ReadPixel(pUVar32,0.725,0.725,method_00);
			fVar37 = UVar57.b;
			fVar35 = UVar57.g;
			fVar48 = UVar57.r;
			if ((Wardraft_Weapons_ScopeView_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			fVar44 = 1.0;
			fVar41 = Wardraft_Weapons_ScopeView.ScopeGain;
			if (fVar41 <= 1.0) {
				fVar41 = 1.0;
			}
			fVar46 = UnityEngine_Mathf.GammaToLinearSpace(fVar48);
			fVar34 = UnityEngine_Mathf.GammaToLinearSpace(fVar35);
			fVar42 = UnityEngine_Mathf.GammaToLinearSpace(fVar37);
			fVar47 = fVar46 * fVar41;
			if (1.0 < fVar46 * fVar41) {
				fVar47 = fVar44;
			}
			fVar46 = fVar34 * fVar41;
			if (1.0 < fVar34 * fVar41) {
				fVar46 = fVar44;
			}
			fVar34 = fVar41 * fVar42;
			if (1.0 < fVar41 * fVar42) {
				fVar34 = fVar44;
			}
			fVar41 = (float)FUN_054547e8(fVar47,0);
			fVar44 = (float)FUN_054547e8(fVar46,0);
			fVar47 = (float)FUN_054547e8(fVar34,0);
			fVar41 = ABS(UVar56.r - fVar41) + ABS(UVar56.g - fVar44) + ABS(UVar56.b - fVar47);
			fStack_a8 = UVar56.r;
			fStack_a4 = UVar56.g;
			fStack_a0 = UVar56.b;
			fStack_9c = UVar56.a;
			pIVar8 = func_0x02600b74(UnityEngine_Color_TypeInfo,&fStack_a8);
			fStack_b8 = fVar48;
			fStack_b4 = fVar35;
			fStack_b0 = fVar37;
			fStack_ac = UVar57.a;
			pIVar9 = func_0x02600b74(UnityEngine_Color_TypeInfo,&fStack_b8);
			fStack_94 = fVar41;
			in_x3 = func_0x02600b74(float_TypeInfo,&fStack_94);
			pSVar10 = System_String.Format("the eye sees the scope picture on the eyepiece (eye pixel {0} vs scope pixel {1}, diff {2:F2})",pIVar8,pIVar9,in_x3);
			if (__this_02 == null) break;
			Wardraft_Dev_NewGunsSelfTest.Check(__this_02,0.02 < fVar37 + fVar48 + fVar35 && fVar41 < 0.2,pSVar10,in_x3);
			if (*ppUVar25 == null) break;
			UnityEngine_Camera.set_targetTexture(*ppUVar25,null);
			if (*ppUVar30 == null) break;
			UnityEngine_RenderTexture.Release(*ppUVar30);
			pUVar29 = *ppUVar25;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			UnityEngine_Object.Destroy(pUVar29);
			*ppUVar25 = 0x0;
			func_0x026009b8(ppUVar25,0);
			*ppUVar30 = 0x0;
			func_0x026009b8(ppUVar30,0);
		code_r0x02a90398:
			pSVar21 = func_0x02600adc(float___TypeInfo,4);
			System_Runtime_CompilerServices_RuntimeHelpers.InitializeArray(pSVar21, _Field_<PrivateImplementationDetails>_5FA07948ABF69F7768B0A37C28E250CD246802E3186CCC648D3A83B988C0ECF8);
			this.__7__wrap13 = pSVar21;
			func_0x026009b8(&this.__7__wrap13,pSVar21);
			uVar17 = 0;
			this._n_5__12 = 0;
		code_r0x02a90948:
			ppSVar11 = &this.__7__wrap13;
			pSVar21 = *ppSVar11;
			if (pSVar21 != null) {
				uVar1 = (uint)pSVar21.Length;
				if ((int)uVar17 < (int)uVar1) {
					if (uVar1 <= uVar17) {
		code_r0x02a912a8:
						ThrowIndexOutOfRangeException();
					}
					this._worstMag_5__13 = pSVar21[(int)uVar17];
					pUVar12 = UnityEngine_GameObject.CreatePrimitive(3);
					ppUVar26 = &this._wall_5__24;
					*ppUVar26 = pUVar12;
					func_0x026009b8(ppUVar26,pUVar12);
					if (*ppUVar26 != null) {
						pUVar7 = UnityEngine_GameObject.get_transform(*ppUVar26);
						if ((this._gun_5__2 != null) && (pUVar13 = this._gun_5__2.muzzle, pUVar13 != null)) {
							UVar54 = UnityEngine_Transform.get_position(pUVar13);
							if ((this._gun_5__2 != null) && (pUVar13 = UnityEngine_Component.get_transform(this._gun_5__2), pUVar13 != null)) {
								UVar55 = UnityEngine_Transform.get_forward(pUVar13);
								if (pUVar7 != null) {
									fVar48 = this._worstMag_5__13;
									UVar53.z = UVar54.z + UVar55.z * fVar48;
									UVar53.y = UVar54.y + UVar55.y * fVar48;
									UVar53.x = UVar54.x + UVar55.x * fVar48;
									UnityEngine_Transform.set_position(pUVar7,UVar53);
									if (*ppUVar26 != null) {
										pUVar7 = UnityEngine_GameObject.get_transform(*ppUVar26);
										if (((this._gun_5__2 != null) && (pUVar13 = UnityEngine_Component.get_transform(this._gun_5__2), pUVar13 != null)) && (UVar58 = UnityEngine_Transform.get_rotation(pUVar13), pUVar7 != null)) {
											UnityEngine_Transform.set_rotation(pUVar7,UVar58);
											if ((*ppUVar26 != null) && (pUVar7 = UnityEngine_GameObject.get_transform(*ppUVar26), pUVar7 != null)) {
												UVar54.z = 0.5;
												UVar54.x = 40.0;
												UVar54.y = 40.0;
												UnityEngine_Transform.set_localScale(pUVar7,UVar54);
												if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
													func_0x02600b6c();
												}
												UnityEngine_Physics.SyncTransforms();
												pIVar8 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
												UnityEngine_WaitForSeconds.ctor(pIVar8,0.5);
												this.__2__current = pIVar8;
												func_0x026009b8(&this.__2__current,pIVar8);
												iVar16 = 0xd;
												goto code_r0x02a90d84;
											}
										}
									}
								}
							}
						}
					}
				}
				else {
					*ppSVar11 = 0x0;
					func_0x026009b8(ppSVar11,0);
					if ((Wardraft_Weapons_ScopeView_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					ppUVar28 = &Wardraft_Weapons_ScopeView.TestEye;
					*ppUVar28 = 0x0;
					func_0x026009b8(ppUVar28,0);
					ppWVar24 = &Wardraft_Weapons_ScopeView.TestOnly;
					*ppWVar24 = 0x0;
					func_0x026009b8(ppWVar24,0);
					if (this._eye_5__6 != null) {
						pUVar31 =  UnityEngine_Component.get_gameObject(this._eye_5__6);
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(UnityEngine_Object_TypeInfo);
						}
						UnityEngine_Object.Destroy(pUVar31);
						if (__this_02 != null) {
							Wardraft_Dev_NewGunsSelfTest.Drop(__this_01,this.w,0x2e,in_x3);
							pIVar8 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
							UnityEngine_WaitForSeconds.ctor(pIVar8,0.3);
							this.__2__current = pIVar8;
							func_0x026009b8(&this.__2__current,pIVar8);
							iVar16 = 0xe;
		code_r0x02a90d84:
							this.__1__state = iVar16;
							return true;
						}
					}
				}
			}
			break;
		case 0xd:
			this.__1__state = -1;
			if (this._zero_5__4 == null) break;
			Wardraft_Weapons_OpticZero.Predict(this._zero_5__4,0.008333334);
			if (this._scope_5__3 == null) break;
			pUVar29 = this._scope_5__3.cam;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar3 = UnityEngine_Object.op_Inequality(pUVar29,null);
			if (bVar3) {
				if ((pUVar29 == null) || (pUVar7 = UnityEngine_Component.get_transform(pUVar29), pUVar7 == null)) break;
				UVar54 = UnityEngine_Transform.get_forward(pUVar7);
				fVar41 = UVar54.z;
				fVar37 = UVar54.y;
				fVar35 = UVar54.x;
				pWVar19 = this._zero_5__4;
				if (pWVar19 == null) break;
				fVar44 = (pWVar19._TargetWorld_k__BackingField).x;
				fVar46 = (pWVar19._TargetWorld_k__BackingField).y;
				fVar47 = (pWVar19._TargetWorld_k__BackingField).z;
				pUVar7 = UnityEngine_Component.get_transform(pUVar29);
				if (pUVar7 == null) break;
				UVar54 = UnityEngine_Transform.get_position(pUVar7);
				fVar44 = fVar44 - UVar54.x;
				fVar46 = fVar46 - UVar54.y;
				fVar47 = fVar47 - UVar54.z;
				if ((System_Math_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				fVar34 = SQRT((fVar41 * fVar41 + fVar35 * fVar35 + fVar37 * fVar37) * (fVar47 * fVar47 + fVar44 * fVar44 + fVar46 * fVar46));
				fVar48 = 0.0;
				if (1e-15 <= fVar34) {
					fVar34 = (fVar41 * fVar47 + fVar35 * fVar44 + fVar37 * fVar46) / fVar34;
					if (fVar34 < -1.0) {
						fVar34 = -1.0;
					}
					if ((System_Math_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					dVar36 = (double)FUN_05699c10((double)fVar34);
					fVar48 = (float)dVar36 * 57.29578;
				}
			}
			else {
				fVar48 = 99.0;
			}
			fVar35 = (float)func_0x05699b60(fVar48 * 0.017453292);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar3 = UnityEngine_Object.op_Inequality(pUVar29,null);
			if (bVar3) {
				if ((pUVar29 == null) || (pUVar7 = UnityEngine_Component.get_transform(pUVar29), pUVar7 == null)) break;
				UVar54 = UnityEngine_Transform.get_position(pUVar7);
				fVar44 = UVar54.z;
				fVar41 = UVar54.y;
				fVar37 = UVar54.x;
			}
			else {
				pUVar20 = UnityEngine_Vector3_TypeInfo.static_fields;
				fVar37 = (pUVar20.zeroVector).x;
				fVar41 = (pUVar20.zeroVector).y;
				fVar44 = (pUVar20.zeroVector).z;
			}
			pWVar19 = this._zero_5__4;
			if (pWVar19 == null) break;
			fVar46 = (pWVar19._TargetWorld_k__BackingField).x;
			fVar34 = (pWVar19._TargetWorld_k__BackingField).y;
			fVar47 = (pWVar19._TargetWorld_k__BackingField).z;
			if ((System_Math_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if (0.02 <= fVar48) {
				fStack_a8 = this._worstMag_5__13;
				bVar3 = false;
			}
			else {
				if ((this._gun_5__2 == null) || (pUVar7 = this._gun_5__2.muzzle, pUVar7 == null)) break;
				UVar54 = UnityEngine_Transform.get_position(pUVar7);
				pWVar19 = this._zero_5__4;
				if (pWVar19 == null) break;
				fVar45 = (pWVar19._TargetWorld_k__BackingField).x;
				fVar42 = (pWVar19._TargetWorld_k__BackingField).y;
				fVar43 = (pWVar19._TargetWorld_k__BackingField).z;
				fVar45 = UVar54.x - fVar45;
				fVar42 = UVar54.y - fVar42;
				fVar43 = UVar54.z - fVar43;
				if ((System_Math_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				fStack_a8 = this._worstMag_5__13;
				bVar3 = ABS(SQRT(fVar43 * fVar43 + fVar45 * fVar45 + fVar42 * fVar42) - fStack_a8) < 0.6;
			}
			fVar37 = fVar37 - fVar46;
			fVar41 = fVar41 - fVar34;
			fVar44 = fVar44 - fVar47;
			pIVar8 = func_0x02600b74(float_TypeInfo,&fStack_a8);
			fStack_b8 = fVar48;
			pIVar9 = func_0x02600b74(float_TypeInfo,&fStack_b8);
			fStack_94 = fVar35 * SQRT(fVar44 * fVar44 + fVar37 * fVar37 + fVar41 * fVar41) * 100.0;
			in_x3 = func_0x02600b74(float_TypeInfo,&fStack_94);
			pSVar10 = System_String.Format("{0:F0} m: crosshair on the impact (angle {1:F3} deg = {2:F1} cm on the wall)",pIVar8,pIVar9,in_x3);
			if (__this_02 == null) break;
			Wardraft_Dev_NewGunsSelfTest.Check(__this_02,bVar3,pSVar10,in_x3);
			pUVar31 = this._wall_5__24;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			UnityEngine_Object.Destroy(pUVar31);
			this._wall_5__24 = 0x0;
			func_0x026009b8(&this._wall_5__24,0);
			uVar17 = this._n_5__12 + 1;
			this._n_5__12 = uVar17;
			goto code_r0x02a90948;
		case 0xe:
			this.__1__state = -1;
			return false;
		}
		code_r0x02a912ac:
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_NewGunsSelfTest_<OspreyTest>d__50_System_Collections_IEnumerator_Reset__);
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
private sealed class NewGunsSelfTest.<Press>d__40 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 1336
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public HandGrabber h; // 0x20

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
		Il2CppObject *pIVar2;
		MethodInfo *extraout_x1;
		bool bVar3;
		Wardraft_Interaction_HandGrabber_o *pWVar4;
		System_Reflection_PropertyInfo_o *pSVar5;
		undefined1 auStack_28 [4];
		undefined1 auStack_24 [4];

		iVar1 = this.__1__state;
		if (iVar1 == 2) {
			bVar3 = false;
			this.__1__state = -1;
		}
		else if (iVar1 == 1) {
			this.__1__state = -1;
			if ((Wardraft_Dev_NewGunsSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Dev_NewGunsSelfTest_TypeInfo,method);
			}
			pWVar4 = this.h;
			pSVar5 = Wardraft_Dev_NewGunsSelfTest.PrimaryProperty;
			auStack_28[0] = 0;
			pIVar2 = func_0x02600b74(bool_TypeInfo,auStack_28);
			if (pSVar5 == null) {
		LAB_02a91474:
				ThrowNullReferenceException();
			}
			System_Reflection_PropertyInfo.SetValue(pSVar5,pWVar4,pIVar2);
			this.__2__current = 0x0;
			func_0x026009b8(&this.__2__current,0);
			this.__1__state = 2;
			bVar3 = true;
		}
		else if (iVar1 == 0) {
			this.__1__state = -1;
			if ((Wardraft_Dev_NewGunsSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Dev_NewGunsSelfTest_TypeInfo,method);
			}
			pWVar4 = this.h;
			bVar3 = true;
			pSVar5 = Wardraft_Dev_NewGunsSelfTest.PrimaryProperty;
			auStack_24[0] = 1;
			pIVar2 = func_0x02600b74(bool_TypeInfo,auStack_24);
			if (pSVar5 == null) goto LAB_02a91474;
			System_Reflection_PropertyInfo.SetValue(pSVar5,pWVar4,pIVar2);
			this.__2__current = 0x0;
			func_0x026009b8(&this.__2__current,0);
			this.__1__state = 1;
		}
		else {
			bVar3 = false;
		}
		return bVar3;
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_NewGunsSelfTest_<Press>d__40_System_Collections_IEnumerator_Reset__);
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
private sealed class NewGunsSelfTest.<Pull>d__39 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 1337
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public HandGrabber h; // 0x20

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
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		int iVar2;
		Wardraft_Interaction_HandGrabber_o *pWVar3;

		bVar1 = false;
		iVar2 = -1;
		switch(this.__1__state) {
		case 0:
			this.__1__state = -1;
			pWVar3 = this.h;
			if ((Wardraft_Dev_NewGunsSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				method = extraout_x1_00;
			}
			Wardraft_Dev_NewGunsSelfTest.Trigger(pWVar3,1.0,method);
			iVar2 = 1;
			break;
		case 1:
			this.__1__state = -1;
			iVar2 = 2;
			break;
		case 2:
			this.__1__state = -1;
			pWVar3 = this.h;
			if ((Wardraft_Dev_NewGunsSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				method = extraout_x1_01;
			}
			Wardraft_Dev_NewGunsSelfTest.Trigger(pWVar3,0.0,method);
			iVar2 = 3;
			break;
		case 3:
			iVar2 = 4;
			this.__1__state = -1;
			break;
		case 4:
			goto code_r0x02a915bc;
		default:
			return false;
		}
		this.__2__current = 0x0;
		func_0x026009b8(&this.__2__current,0);
		bVar1 = true;
		code_r0x02a915bc:
		this.__1__state = iVar2;
		return bVar1;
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_NewGunsSelfTest_<Pull>d__39_System_Collections_IEnumerator_Reset__);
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
private sealed class NewGunsSelfTest.<Rack>d__45 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 1338
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public Gun gun; // 0x20
	public HandGrabber hand; // 0x28
	public float back; // 0x30
	private GunSlide <slide>5__2; // 0x38
	private int <i>5__3; // 0x40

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
		Il2CppObject *__this_00;
		UnityEngine_Transform_o *pUVar2;
		UnityEngine_Transform_o *pUVar3;
		MethodInfo *extraout_x1;
		int iVar4;
		Wardraft_Weapons_GunSlide_o **ppWVar5;
		Wardraft_Weapons_GunSlide_o *pWVar6;
		Wardraft_Interaction_HandGrabber_o *releasingHand;
		float fVar7;
		UnityEngine_Vector3_o value;
		UnityEngine_Vector3_o UVar8;
		UnityEngine_Vector3_o UVar9;
		UnityEngine_Vector3_o value_00;

		switch(this.__1__state) {
		case 0:
			this.__1__state = -1;
			if (this.gun != null) {
				ppWVar5 = &this._slide_5__2;
				*ppWVar5 = this.gun.slide;
				func_0x026009b8(ppWVar5);
				pWVar6 = *ppWVar5;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar1 = UnityEngine_Object.op_Equality(pWVar6,null);
				if (bVar1) {
					return false;
				}
				if (this.hand != null) {
					pUVar2 = UnityEngine_Component.get_transform(this.hand);
					if (((*ppWVar5 != null) && (pUVar3 = UnityEngine_Component.get_transform(*ppWVar5), pUVar3 != null)) && (UVar8 = UnityEngine_Transform.get_position(pUVar3), pUVar2 != null)) {
						UnityEngine_Transform.set_position(pUVar2,UVar8);
						if (*ppWVar5 != null) {
							Wardraft_Weapons_GunSlide.BeginInteract(*ppWVar5,this.hand);
							this.__2__current = 0x0;
							func_0x026009b8(&this.__2__current,0);
							this.__1__state = 1;
							return true;
						}
					}
				}
			}
			goto code_r0x02a91990;
		case 1:
			this.__1__state = -1;
			this._i_5__3 = 0;
			break;
		case 2:
			this.__1__state = -1;
			iVar4 = this._i_5__3 + 1;
			this._i_5__3 = iVar4;
			if (9 < iVar4) {
				this._i_5__3 = 0;
				goto code_r0x02a918d8;
			}
			break;
		case 3:
			this.__1__state = -1;
			iVar4 = this._i_5__3 + 1;
			this._i_5__3 = iVar4;
			if (9 < iVar4) {
				pWVar6 = this._slide_5__2;
				releasingHand = this.hand;
				if (pWVar6 == null) goto code_r0x02a91990;
				Wardraft_Weapons_GunSlide.EndInteract(pWVar6,releasingHand,UnityEngine_Vector3.zeroVector, UnityEngine_Vector3.zeroVector);
				__this_00 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
				UnityEngine_WaitForSeconds.ctor(__this_00,0.15);
				this.__2__current = __this_00;
				func_0x026009b8(&this.__2__current,__this_00);
				iVar4 = 4;
				goto code_r0x02a91970;
			}
		code_r0x02a918d8:
			if ((this.hand != null) && (pUVar2 = UnityEngine_Component.get_transform(this.hand), pUVar2 != null)) {
				UVar8 = UnityEngine_Transform.get_position(pUVar2);
				if ((this.gun == null) || (pUVar3 = UnityEngine_Component.get_transform(this.gun), pUVar3 == null)) goto code_r0x02a91990;
				UVar9 = UnityEngine_Transform.get_forward(pUVar3);
				fVar7 = (this.back + 0.03) / 10.0;
				value_00.x = UVar8.x + UVar9.x * fVar7;
				value_00.y = UVar8.y + UVar9.y * fVar7;
				value_00.z = UVar8.z + UVar9.z * fVar7;
				UnityEngine_Transform.set_position(pUVar2,value_00);
				this.__2__current = 0x0;
				func_0x026009b8(&this.__2__current,0);
				iVar4 = 3;
				goto code_r0x02a91970;
			}
			goto code_r0x02a91990;
		case 4:
			this.__1__state = -1;
			return false;
		default:
			return false;
		}
		if ((this.hand != null) && (pUVar2 = UnityEngine_Component.get_transform(this.hand), pUVar2 != null)) {
			UVar8 = UnityEngine_Transform.get_position(pUVar2);
			if ((this.gun != null) && (pUVar3 = UnityEngine_Component.get_transform(this.gun), pUVar3 != null)) {
				UVar9 = UnityEngine_Transform.get_forward(pUVar3);
				fVar7 = this.back / 10.0;
				value.x = UVar8.x - UVar9.x * fVar7;
				value.y = UVar8.y - UVar9.y * fVar7;
				value.z = UVar8.z - UVar9.z * fVar7;
				UnityEngine_Transform.set_position(pUVar2,value);
				this.__2__current = 0x0;
				func_0x026009b8(&this.__2__current,0);
				iVar4 = 2;
		code_r0x02a91970:
				this.__1__state = iVar4;
				return true;
			}
		}
		code_r0x02a91990:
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_NewGunsSelfTest_<Rack>d__45_System_Collections_IEnumerator_Reset__);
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
private sealed class NewGunsSelfTest.<Test>d__47 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 1339
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public NewGunsSelfTest <>4__this; // 0x20
	private NetworkDemoDriver <nd>5__2; // 0x28
	private NewGunsSelfTest.World <A>5__3; // 0x30
	private NewGunsSelfTest.World <B>5__4; // 0x38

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
		Il2CppObject *x;
		bool bVar1;
		Wardraft_Dev_FakeItemServer_o *__this_00;
		UnityEngine_GameObject_o *__this_01;
		Wardraft_Dev_NewGunsSelfTest_World_o *pWVar2;
		System_Collections_IEnumerator_o *pSVar3;
		System_Collections_Generic_Dictionary_ValueCollection_TKey__TValue__o *__this_02;
		UnityEngine_Object_o *pUVar4;
		UnityEngine_Component_o *__this_03;
		Il2CppObject *pIVar5;
		System_String_o *pSVar6;
		Wardraft_Dev_NewGunsSelfTest_c *pWVar7;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *in_x2;
		MethodInfo *in_x3;
		int iVar8;
		System_Collections_Generic_List_NewGunsSelfTest_World__o *pSVar9;
		System_Text_StringBuilder_o *pSVar10;
		Wardraft_Dev_NewGunsSelfTest_o *__this_04;
		Wardraft_Dev_NetworkDemoDriver_o **ppWVar11;
		UnityEngine_Transform_o **ppUVar12;
		UnityEngine_Transform_o *pUVar13;
		Wardraft_Dev_NetworkDemoDriver_o *pWVar14;
		UnityEngine_Transform_o *x_00;
		UnityEngine_Vector3_o origin;
		UnityEngine_Vector3_o origin_00;
		System_Collections_Generic_Dictionary_ValueCollection_Enumerator_TKey__TValue__o SStack_c8;
		System_Collections_Generic_Dictionary_ValueCollection_Enumerator_TKey__TValue__o SStack_b0;
		System_Collections_Generic_List_Enumerator_T__o SStack_90;

		SStack_90._list = 0x0;
		SStack_90._index = 0;
		SStack_90._version = 0;
		SStack_90._current = 0x0;
		SStack_b0._dictionary = 0x0;
		SStack_b0._index = 0;
		SStack_b0._version = 0;
		SStack_b0._currentValue = 0x0;
		if ((uint)this.__1__state < 9) {
			__this_04 = this.__4__this;
			switch(this.__1__state) {
			case 0:
				this.__1__state = -1;
				if ((Wardraft_Dev_NewGunsSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Dev_NewGunsSelfTest_TypeInfo,method);
					method = extraout_x1_00;
				}
				if ((Wardraft_Dev_NewGunsSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Dev_NewGunsSelfTest_TypeInfo,method);
				}
				Wardraft_Dev_NewGunsSelfTest._Running_k__BackingField = true;
				if (__this_04 != null) {
					__this_04.failures = 0;
					pSVar10 = func_0x02600c80(System_Text_StringBuilder_TypeInfo);
					System_Text_StringBuilder.ctor(pSVar10,"=== New guns self-test (Wren reload, Hornet 50, Osprey 50, Badger) ===\n");
					__this_04.report = pSVar10;
					func_0x026009b8(&__this_04.report,pSVar10);
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pWVar14 =  UnityEngine_Object.FindObjectOfType<object>( Method_UnityEngine_Object_FindObjectOfType<NetworkDemoDriver>__);
					ppWVar11 = &this._nd_5__2;
					*ppWVar11 = pWVar14;
					func_0x026009b8(ppWVar11,pWVar14);
					bVar1 = UnityEngine_Object.op_Inequality(*ppWVar11,null);
					if (bVar1) {
						if (*ppWVar11 == null) goto code_r0x02a92538;
						UnityEngine_Behaviour.set_enabled(*ppWVar11,false);
					}
					__this_00 =  func_0x02600c80(Wardraft_Dev_FakeItemServer_TypeInfo);
					Wardraft_Dev_FakeItemServer.ctor(__this_00);
					__this_04.server = __this_00;
					func_0x026009b8(&__this_04.server,__this_00);
					__this_01 = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
					UnityEngine_GameObject.ctor(__this_01,"__NewGunsTestHead");
					if (__this_01 != null) {
						pUVar13 = UnityEngine_GameObject.get_transform(__this_01);
						ppUVar12 = &__this_04.head;
						*ppUVar12 = pUVar13;
						func_0x026009b8(ppUVar12,pUVar13);
						Wardraft_Weapons_LocalPlayerHead.Override = *ppUVar12;
						func_0x026009b8(Wardraft_Weapons_LocalPlayerHead_TypeInfo.static_fields);
						origin.z = 7000.0;
						origin.x = -7000.0;
						origin.y = 300.0;
						pWVar2 = Wardraft_Dev_NewGunsSelfTest.MakeWorld(__this_04,"A",1,origin,in_x3);
						this._A_5__3 = pWVar2;
						func_0x026009b8();
						origin_00.z = 7100.0;
						origin_00.x = -7000.0;
						origin_00.y = 300.0;
						pWVar2 = Wardraft_Dev_NewGunsSelfTest.MakeWorld(__this_04,"B",2,origin_00,in_x3);
						this._B_5__4 = pWVar2;
						func_0x026009b8();
						pIVar5 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
						UnityEngine_WaitForSeconds.ctor(pIVar5,1.0);
						this.__2__current = pIVar5;
						func_0x026009b8(&this.__2__current,pIVar5);
						this.__1__state = 1;
						return true;
					}
				}
		code_r0x02a92538:
				ThrowNullReferenceException();
			case 1:
				this.__1__state = -1;
				if (__this_04 == null) goto code_r0x02a92538;
				pSVar3 = Wardraft_Dev_NewGunsSelfTest.WrenReload(__this_04,this._A_5__3,in_x2);
				this.__2__current = pSVar3;
				func_0x026009b8(&this.__2__current,pSVar3);
				iVar8 = 2;
				break;
			case 2:
				this.__1__state = -1;
				if (__this_04 == null) goto code_r0x02a92538;
				pSVar3 = Wardraft_Dev_NewGunsSelfTest.HornetTest(__this_04,this._A_5__3,in_x2);
				this.__2__current = pSVar3;
				func_0x026009b8(&this.__2__current,pSVar3);
				iVar8 = 3;
				break;
			case 3:
				this.__1__state = -1;
				if (__this_04 == null) goto code_r0x02a92538;
				pSVar3 = Wardraft_Dev_NewGunsSelfTest.OspreyTest(__this_04,this._A_5__3,in_x2);
				this.__2__current = pSVar3;
				func_0x026009b8(&this.__2__current,pSVar3);
				iVar8 = 4;
				break;
			case 4:
				this.__1__state = -1;
				if (((__this_04 == null) || (this._A_5__3 == null)) || (__this_04.server == null)) goto code_r0x02a92538;
				Wardraft_Dev_FakeItemServer.Join(__this_04.server,this._A_5__3.client);
				pIVar5 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
				UnityEngine_WaitForSeconds.ctor(pIVar5,0.2);
				this.__2__current = pIVar5;
				func_0x026009b8(&this.__2__current,pIVar5);
				iVar8 = 5;
				break;
			case 5:
				this.__1__state = -1;
				if (((__this_04 == null) || (this._B_5__4 == null)) || (__this_04.server == null)) goto code_r0x02a92538;
				Wardraft_Dev_FakeItemServer.Join(__this_04.server,this._B_5__4.client);
				pIVar5 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
				UnityEngine_WaitForSeconds.ctor(pIVar5,0.8);
				this.__2__current = pIVar5;
				func_0x026009b8(&this.__2__current,pIVar5);
				iVar8 = 6;
				break;
			case 6:
				this.__1__state = -1;
				if (__this_04 == null) goto code_r0x02a92538;
				pSVar3 = Wardraft_Dev_NewGunsSelfTest.BadgerTest(__this_04,this._A_5__3,this._B_5__4,in_x3);
				this.__2__current = pSVar3;
				func_0x026009b8(&this.__2__current,pSVar3);
				iVar8 = 7;
				break;
			case 7:
				this.__1__state = -1;
				if (((__this_04 == null) || (this._B_5__4 == null)) || (__this_04.server == null)) goto code_r0x02a92538;
				Wardraft_Dev_FakeItemServer.Leave(__this_04.server,this._B_5__4.client);
				if ((this._A_5__3 == null) || (__this_04.server == null)) goto code_r0x02a92538;
				Wardraft_Dev_FakeItemServer.Leave(__this_04.server,this._A_5__3.client);
				this.__2__current = 0x0;
				func_0x026009b8(&this.__2__current,0);
				iVar8 = 8;
				break;
			case 8:
				this.__1__state = -1;
				if ((__this_04 == null) || (__this_04.worlds == null)) goto code_r0x02a92538;
				System_Collections_Generic_List<object>.GetEnumerator(&SStack_c8, __this_04.worlds,  Method_System_Collections_Generic_List<NewGunsSelfTest_World>_GetEnumerator__);
				SStack_90._list =  CONCAT44(SStack_c8._dictionary._4_4_,(int)SStack_c8._dictionary);
				SStack_90._index = SStack_c8._index;
				SStack_90._version = SStack_c8._version;
				SStack_90._current = SStack_c8._currentValue;
				while (bVar1 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_90,  Method_System_Collections_Generic_List_Enumerator<NewGunsSelfTest_World>_MoveNext__), pIVar5 = SStack_90._current, bVar1) {
					__this_02 = System_Collections_Generic_Dictionary<int,_object>.get_Values((((long)SStack_90._current + 0x48)).monitor,  Method_System_Collections_Generic_Dictionary<int,_NetworkedGrabbable>_get_Values__);
					System_Collections_Generic_Dictionary_ValueCollection<int,_object>.GetEnumerator(&SStack_c8,__this_02,  Method_System_Collections_Generic_Dictionary_ValueCollection<int,_NetworkedGrabbable>_GetEnumerator__);
					SStack_b0._dictionary =  CONCAT44(SStack_c8._dictionary._4_4_,(int)SStack_c8._dictionary);
					SStack_b0._index = SStack_c8._index;
					SStack_b0._version = SStack_c8._version;
					SStack_b0._currentValue = SStack_c8._currentValue;
					while (bVar1 = System_Collections_Generic_Dictionary_ValueCollection_Enumerator<int,_object>.MoveNext(&SStack_b0,  Method_System_Collections_Generic_Dictionary_ValueCollection_Enumerator<int,_NetworkedGrabbable>_MoveNext__), x = SStack_b0._currentValue, bVar1) {
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar1 = UnityEngine_Object.op_Inequality(x,null);
						if (bVar1) {
							pUVar4 =  UnityEngine_Component.get_gameObject(x);
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							UnityEngine_Object.Destroy(pUVar4);
						}
					}
					System_Collections_Generic_Dictionary_ValueCollection_Enumerator<int,_object>.Dispose(&SStack_b0,  Method_System_Collections_Generic_Dictionary_ValueCollection_Enumerator<int,_NetworkedGrabbable>_Dispose__);
					pUVar4 = (((long)pIVar5 + 0x30)).monitor;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar1 = UnityEngine_Object.op_Inequality(pUVar4,null);
					if (bVar1) {
						__this_03 = (((long)pIVar5 + 0x30)).monitor;
						pUVar4 =  UnityEngine_Component.get_gameObject(__this_03);
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						UnityEngine_Object.Destroy(pUVar4);
					}
				}
				System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_90,  Method_System_Collections_Generic_List_Enumerator<NewGunsSelfTest_World>_Dispose__);
				pSVar9 = __this_04.worlds;
				if (pSVar9 == null) goto code_r0x02a92538;
				iVar8 = pSVar9._size;
				pSVar9._size = 0;
				pSVar9._version = pSVar9._version + 1;
				if (0 < iVar8) {
					System_Array.Clear(pSVar9._items,0,iVar8);
				}
				__this_04.server = 0x0;
				func_0x026009b8(&__this_04.server,0);
				if ((Wardraft_Weapons_ScopeView_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				ppUVar12 = &Wardraft_Weapons_ScopeView.TestEye;
				*ppUVar12 = 0x0;
				func_0x026009b8(ppUVar12,0);
				pUVar13 = __this_04.head;
				x_00 = Wardraft_Weapons_LocalPlayerHead.Override;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar1 = UnityEngine_Object.op_Equality(x_00,pUVar13);
				if (bVar1) {
					Wardraft_Weapons_LocalPlayerHead.Override = 0x0;
					func_0x026009b8(Wardraft_Weapons_LocalPlayerHead_TypeInfo.static_fields,0);
				}
				pUVar13 = __this_04.head;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar1 = UnityEngine_Object.op_Inequality(pUVar13,null);
				if (bVar1) {
					if (__this_04.head == null) goto code_r0x02a92538;
					pUVar4 =  UnityEngine_Component.get_gameObject(__this_04.head);
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(UnityEngine_Object_TypeInfo);
					}
					UnityEngine_Object.Destroy(pUVar4);
				}
				pWVar14 = this._nd_5__2;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar1 = UnityEngine_Object.op_Inequality(pWVar14,null);
				if (bVar1) {
					if (this._nd_5__2 == null) goto code_r0x02a92538;
					UnityEngine_Behaviour.set_enabled(this._nd_5__2,true);
				}
				pSVar10 = __this_04.report;
				pSVar6 = "ALL PASSED";
				if (__this_04.failures != 0) {
					SStack_c8._dictionary._0_4_ = __this_04.failures;
					pIVar5 = func_0x02600b74(int_TypeInfo,&SStack_c8);
					pSVar6 = System_String.Format("{0} FAILED",pIVar5);
				}
				if (pSVar10 == null) goto code_r0x02a92538;
				System_Text_StringBuilder.AppendLine(pSVar10,pSVar6);
				pSVar10 = __this_04.report;
				if (pSVar10 == null) goto code_r0x02a92538;
				pSVar6 =  (*(pSVar10.klass.vtable)._3_ToString.methodPtr) (pSVar10,(pSVar10.klass.vtable)._3_ToString.method);
				if ((Wardraft_Dev_NewGunsSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Dev_NewGunsSelfTest_TypeInfo);
				}
				if ((Wardraft_Dev_NewGunsSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_Dev_NewGunsSelfTest._LastReport_k__BackingField = pSVar6;
				func_0x026009b8(Wardraft_Dev_NewGunsSelfTest_TypeInfo.static_fields,pSVar6);
				iVar8 = __this_04.failures;
				if ((Wardraft_Dev_NewGunsSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pWVar7 = Wardraft_Dev_NewGunsSelfTest_TypeInfo;
				Wardraft_Dev_NewGunsSelfTest._Failures_k__BackingField = iVar8;
				if ((pWVar7._2).cctor_finished == 0) {
					func_0x02600b6c();
					pWVar7 = Wardraft_Dev_NewGunsSelfTest_TypeInfo;
				}
				pWVar7.static_fields._Running_k__BackingField = false;
				if ((pWVar7._2).cctor_finished == 0) {
					func_0x02600b6c();
					pWVar7 = Wardraft_Dev_NewGunsSelfTest_TypeInfo;
				}
				pSVar6 = pWVar7.static_fields._LastReport_k__BackingField;
				if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Debug_TypeInfo);
				}
				UnityEngine_Debug.Log(pSVar6);
				goto LAB_02a92510;
			}
			this.__1__state = iVar8;
			bVar1 = true;
		}
		else {
		LAB_02a92510:
			bVar1 = false;
		}
		return bVar1;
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_NewGunsSelfTest_<Test>d__47_System_Collections_IEnumerator_Reset__);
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
private sealed class NewGunsSelfTest.<WrenReload>d__48 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 1340
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public NewGunsSelfTest <>4__this; // 0x20
	public NewGunsSelfTest.World w; // 0x28
	private NewGunsSelfTest.<>c__DisplayClass48_0 <>8__1; // 0x30
	private Gun <gun>5__2; // 0x38
	private Magazine <m1>5__3; // 0x40
	private float <y0>5__4; // 0x48
	private int <r0>5__5; // 0x4C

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
		System_Action_ShotInfo__o *pSVar2;
		UnityEngine_Transform_o *pUVar3;
		Wardraft_Dev_NewGunsSelfTest_World_o *pWVar4;
		System_Collections_IEnumerator_o *pSVar5;
		Il2CppObject *pIVar6;
		Il2CppObject *arg1;
		Wardraft_Weapons_Magazine_o *pWVar7;
		Il2CppObject *arg2;
		System_String_o *pSVar8;
		Wardraft_Dev_NewGunsSelfTest_o *__this_00;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *extraout_x1_03;
		MethodInfo *extraout_x1_04;
		MethodInfo *in_x2;
		MethodInfo *pMVar9;
		MethodInfo *in_x3;
		int iVar10;
		Wardraft_Weapons_MagazineWell_o *pWVar11;
		Wardraft_Dev_NewGunsSelfTest___c__DisplayClass48_0_o *pWVar12;
		Wardraft_Dev_NewGunsSelfTest_o *__this_01;
		Wardraft_Weapons_Magazine_o **ppWVar13;
		Wardraft_Weapons_Gun_o *pWVar14;
		Wardraft_Interaction_HandGrabber_o *pWVar15;
		Wardraft_Weapons_Magazine_o *pWVar16;
		float fVar17;
		UnityEngine_Vector3_o UVar18;
		UnityEngine_Vector3_o UVar19;
		int iStack_54;
		int iStack_38;
		float fStack_34;

		if (9 < (uint)this.__1__state) {
			return false;
		}
		__this_01 = this.__4__this;
		switch(this.__1__state) {
		case 0:
			this.__1__state = -1;
			pWVar12 =  func_0x02600c80(Wardraft_Dev_NewGunsSelfTest_<>c__DisplayClass48_0_TypeInfo);
			System_Object.ctor(pWVar12);
			this.__8__1 = pWVar12;
			func_0x026009b8(&this.__8__1,pWVar12);
			if ((__this_01 != null) && (__this_01.report != null)) {
				pMVar9 = 0x0;
				System_Text_StringBuilder.AppendLine(__this_01.report,"Wren PDW reload");
				if (this.w != null) {
					pWVar14 = Wardraft_Dev_NewGunsSelfTest_World.Gun(this.w,0x29,pMVar9);
					this._gun_5__2 = pWVar14;
					func_0x026009b8();
					pSVar5 = Wardraft_Dev_NewGunsSelfTest.GrabGun(__this_01,this.w,0x29,in_x3);
					this.__2__current = pSVar5;
					func_0x026009b8(&this.__2__current,pSVar5);
					this.__1__state = 1;
					return true;
				}
			}
			break;
		case 1:
			pWVar4 = this.w;
			this.__1__state = -1;
			if (pWVar4 != null) {
				pWVar15 = pWVar4.left;
				pWVar14 = this._gun_5__2;
				pWVar7 = Wardraft_Dev_NewGunsSelfTest_World.Mag(pWVar4,0x2a,in_x2);
				if ((Wardraft_Dev_NewGunsSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Dev_NewGunsSelfTest_TypeInfo);
				}
				pSVar5 = Wardraft_Dev_NewGunsSelfTest.Insert(pWVar15,pWVar14,pWVar7,in_x3);
				this.__2__current = pSVar5;
				func_0x026009b8(&this.__2__current,pSVar5);
				iVar10 = 2;
		code_r0x02a92f04:
				this.__1__state = iVar10;
				return true;
			}
			break;
		case 2:
			this.__1__state = -1;
			if (((this._gun_5__2 != null) && (pWVar11 = this._gun_5__2.magazineWell, pWVar11 != null)) && (this.w != null)) {
				pWVar16 = pWVar11._Current_k__BackingField;
				pWVar7 = Wardraft_Dev_NewGunsSelfTest_World.Mag(this.w,0x2a,in_x2);
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Object_TypeInfo);
				}
				bVar1 = UnityEngine_Object.op_Equality(pWVar16,pWVar7);
				if (__this_01 != null) {
					pSVar8 = "mag 1 seats";
					Wardraft_Dev_NewGunsSelfTest.Check(__this_01,bVar1,"mag 1 seats",in_x3);
					if (this.w != null) {
						pWVar15 = this.w.left;
						pWVar14 = this._gun_5__2;
						if ((Wardraft_Dev_NewGunsSelfTest_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pSVar5 = Wardraft_Dev_NewGunsSelfTest.Rack(pWVar15,pWVar14,0.06,pSVar8);
						this.__2__current = pSVar5;
						func_0x026009b8(&this.__2__current,pSVar5);
						iVar10 = 3;
						goto code_r0x02a92f04;
					}
				}
			}
			break;
		case 3:
			this.__1__state = -1;
			if ((this._gun_5__2 != null) && (__this_01 != null)) {
				pSVar8 = "charging handle chambers a round";
				Wardraft_Dev_NewGunsSelfTest.Check(__this_01,this._gun_5__2._HasRoundChambered_k__BackingField, "charging handle chambers a round",in_x3);
				if (this.w != null) {
					pWVar7 = Wardraft_Dev_NewGunsSelfTest_World.Mag(this.w,0x2a,pSVar8);
					ppWVar13 = &this._m1_5__3;
					*ppWVar13 = pWVar7;
					func_0x026009b8(ppWVar13,pWVar7);
					if ((*ppWVar13 != null) && (pUVar3 = UnityEngine_Component.get_transform(*ppWVar13), pUVar3 != null)) {
						UVar18 = UnityEngine_Transform.get_position(pUVar3);
						this._y0_5__4 = UVar18.y;
						if (this.w != null) {
							pWVar15 = this.w.right;
							pMVar9 = extraout_x1_00;
							if ((Wardraft_Dev_NewGunsSelfTest_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c(UVar18.x,UVar18.y,UVar18.z);
								pMVar9 = extraout_x1_01;
							}
							pSVar5 = Wardraft_Dev_NewGunsSelfTest.Press(pWVar15,pMVar9);
							this.__2__current = pSVar5;
							func_0x026009b8(&this.__2__current,pSVar5);
							iVar10 = 4;
							goto code_r0x02a92f04;
						}
					}
				}
			}
			break;
		case 4:
			this.__1__state = -1;
			pIVar6 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
			UnityEngine_WaitForSeconds.ctor(pIVar6,0.35);
			this.__2__current = pIVar6;
			func_0x026009b8(&this.__2__current,pIVar6);
			this.__1__state = 5;
			return true;
		case 5:
			this.__1__state = -1;
			if ((this._gun_5__2 != null) && (pWVar11 = this._gun_5__2.magazineWell, pWVar11 != null)) {
				pWVar7 = pWVar11._Current_k__BackingField;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar1 = UnityEngine_Object.op_Equality(pWVar7,null);
				if (bVar1) {
					if (this._m1_5__3 == null) break;
					pWVar11 = this._m1_5__3._InsertedInto_k__BackingField;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar1 = UnityEngine_Object.op_Equality(pWVar11,null);
				}
				else {
					bVar1 = false;
				}
				if (__this_01 != null) {
					Wardraft_Dev_NewGunsSelfTest.Check(__this_01,bVar1,"A/X (primary) on the gun hand releases the mag",in_x3);
					if ((this._m1_5__3 != null) && (pUVar3 = UnityEngine_Component.get_transform(this._m1_5__3), pUVar3 != null)) {
						UVar18 = UnityEngine_Transform.get_position(pUVar3);
						if (this._m1_5__3 != null) {
							fVar17 = this._y0_5__4;
							pUVar3 = UnityEngine_Component.get_transform(this._m1_5__3);
							if (pUVar3 != null) {
								UVar19 = UnityEngine_Transform.get_position(pUVar3);
								fStack_34 = fVar17 - UVar19.y;
								pIVar6 =  func_0x02600b74(fStack_34,UVar19.y,UVar19.z,float_TypeInfo,&fStack_34);
								pSVar8 = System_String.Format("the released mag falls ({0:F2} m down after 0.35 s)",pIVar6);
								Wardraft_Dev_NewGunsSelfTest.Check(__this_01,UVar18.y < fVar17 + -0.15,pSVar8,in_x3);
								pWVar4 = this.w;
								if (pWVar4 != null) {
									pWVar15 = pWVar4.left;
									pWVar14 = this._gun_5__2;
									pWVar7 = Wardraft_Dev_NewGunsSelfTest_World.Mag(pWVar4,0x2b,pSVar8);
									if ((Wardraft_Dev_NewGunsSelfTest_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c(Wardraft_Dev_NewGunsSelfTest_TypeInfo);
									}
									pSVar5 = Wardraft_Dev_NewGunsSelfTest.Insert(pWVar15,pWVar14,pWVar7,in_x3);
									this.__2__current = pSVar5;
									func_0x026009b8(&this.__2__current,pSVar5);
									iVar10 = 6;
									goto code_r0x02a92f04;
								}
							}
						}
					}
				}
			}
			break;
		case 6:
			this.__1__state = -1;
			if (((this._gun_5__2 != null) && (pWVar11 = this._gun_5__2.magazineWell, pWVar11 != null)) && (this.w != null)) {
				pWVar16 = pWVar11._Current_k__BackingField;
				pWVar7 = Wardraft_Dev_NewGunsSelfTest_World.Mag(this.w,0x2b,in_x2);
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Object_TypeInfo);
				}
				bVar1 = UnityEngine_Object.op_Equality(pWVar16,pWVar7);
				if (__this_01 != null) {
					pSVar8 = "a new mag goes in and seats";
					Wardraft_Dev_NewGunsSelfTest.Check(__this_01,bVar1,"a new mag goes in and seats",in_x3);
					if ((this.w != null) && (pWVar7 = Wardraft_Dev_NewGunsSelfTest_World.Mag(this.w,0x2b,pSVar8), pWVar7 != null)) {
						pWVar12 = this.__8__1;
						this._r0_5__5 = pWVar7._Rounds_k__BackingField;
						if (pWVar12 != null) {
							pWVar12.shots = 0;
							pWVar14 = this._gun_5__2;
							pSVar2 = func_0x02600c80(System_Action<ShotInfo>_TypeInfo);
							System_Action<ShotInfo>.ctor(pSVar2,pWVar12, (longlong) Method_Wardraft_Dev_NewGunsSelfTest_<>c__DisplayClass48_0_<WrenReload>g__F_0__,null);
							if (pWVar14 != null) {
								Wardraft_Weapons_Gun.add_Fired(pWVar14,pSVar2);
								if (this.w != null) {
									pWVar15 = this.w.right;
									pMVar9 = extraout_x1_02;
									if ((Wardraft_Dev_NewGunsSelfTest_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
										pMVar9 = extraout_x1_03;
									}
									Wardraft_Dev_NewGunsSelfTest.Trigger(pWVar15,1.0,pMVar9);
									pIVar6 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
									UnityEngine_WaitForSeconds.ctor(pIVar6,0.25);
									this.__2__current = pIVar6;
									func_0x026009b8(&this.__2__current,pIVar6);
									iVar10 = 7;
									goto code_r0x02a92f04;
								}
							}
						}
					}
				}
			}
			break;
		case 7:
			this.__1__state = -1;
			if (this.w != null) {
				pWVar15 = this.w.right;
				if ((Wardraft_Dev_NewGunsSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					method = extraout_x1_04;
				}
				Wardraft_Dev_NewGunsSelfTest.Trigger(pWVar15,0.0,method);
				pIVar6 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
				UnityEngine_WaitForSeconds.ctor(pIVar6,0.2);
				this.__2__current = pIVar6;
				func_0x026009b8(&this.__2__current,pIVar6);
				iVar10 = 8;
				goto code_r0x02a92f04;
			}
			break;
		case 8:
			this.__1__state = -1;
			pWVar12 = this.__8__1;
			pWVar14 = this._gun_5__2;
			pSVar2 = func_0x02600c80(System_Action<ShotInfo>_TypeInfo);
			System_Action<ShotInfo>.ctor(pSVar2,pWVar12, (longlong) Method_Wardraft_Dev_NewGunsSelfTest_<>c__DisplayClass48_0_<WrenReload>g__F_0__, 0x0);
			if (pWVar14 != null) {
				pMVar9 = 0x0;
				Wardraft_Weapons_Gun.remove_Fired(pWVar14,pSVar2);
				pWVar12 = this.__8__1;
				if (pWVar12 != null) {
					if (pWVar12.shots < 2) {
						bVar1 = false;
					}
					else {
						if ((this.w == null) || (pWVar7 = Wardraft_Dev_NewGunsSelfTest_World.Mag(this.w,0x2b,pMVar9), pWVar7 == null)) break;
						pWVar12 = this.__8__1;
						bVar1 = pWVar7._Rounds_k__BackingField < this._r0_5__5;
						if (pWVar12 == null) break;
					}
					fStack_34 = (float)pWVar12.shots;
					pIVar6 = func_0x02600b74(int_TypeInfo,&fStack_34);
					iStack_38 = this._r0_5__5;
					arg1 = func_0x02600b74(int_TypeInfo,&iStack_38);
					if ((this.w != null) && (pWVar7 = Wardraft_Dev_NewGunsSelfTest_World.Mag(this.w,0x2b,pMVar9), pWVar7 != null)) {
						iStack_54 = pWVar7._Rounds_k__BackingField;
						arg2 = func_0x02600b74(int_TypeInfo,&iStack_54);
						pSVar8 = System_String.Format("fires from the new mag ({0} shots, mag {1} -> {2})",pIVar6,arg1,arg2);
						if (__this_01 != null) {
							Wardraft_Dev_NewGunsSelfTest.Check(__this_01,bVar1,pSVar8,arg2);
							Wardraft_Dev_NewGunsSelfTest.Drop(__this_00,this.w,0x29,arg2);
							pIVar6 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
							UnityEngine_WaitForSeconds.ctor(pIVar6,0.2);
							this.__2__current = pIVar6;
							func_0x026009b8(&this.__2__current,pIVar6);
							iVar10 = 9;
							goto code_r0x02a92f04;
						}
					}
				}
			}
			break;
		case 9:
			this.__1__state = -1;
			return false;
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_NewGunsSelfTest_<WrenReload>d__48_System_Collections_IEnumerator_Reset__);
		FUN_02600b5c(__this_00,uVar1);
	}

	[DebuggerHidden]
	private object System.Collections.IEnumerator.get_Current()
	{
		return this.__2__current;
	}
}

// Namespace: Wardraft.Dev
public class NewGunsSelfTest : MonoBehaviour // TypeDefIndex: 1341
{
	// Fields
	[CompilerGenerated]
	private static string <LastReport>k__BackingField; // 0x0
	[CompilerGenerated]
	private static bool <Running>k__BackingField; // 0x8
	[CompilerGenerated]
	private static int <Failures>k__BackingField; // 0xC
	private static readonly PropertyInfo TriggerProperty; // 0x10
	private static readonly PropertyInfo PrimaryProperty; // 0x18
	private static readonly PropertyInfo AngularProperty; // 0x20
	private static readonly FieldInfo HandNodeField; // 0x28
	private const int Wren = 41;
	private const int WrenM1 = 42;
	private const int WrenM2 = 43;
	private const int Hornet = 44;
	private const int HornetM = 45;
	private const int Osprey = 46;
	private const int OspreyM = 47;
	private const int Badger = 48;
	private const int R1 = 49;
	private const int R2 = 50;
	private StringBuilder report; // 0x20
	private int failures; // 0x28
	private readonly List<NewGunsSelfTest.World> worlds; // 0x30
	private FakeItemServer server; // 0x38
	private Transform head; // 0x40

	// Properties
	public static string LastReport { get; set; }
	public static bool Running { get; set; }
	public static int Failures { get; set; }

	// Methods

	[CompilerGenerated]
	public static string get_LastReport()
	{
		if ((Wardraft_Dev_NewGunsSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_NewGunsSelfTest._LastReport_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_LastReport(string value)
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_Dev_NewGunsSelfTest_StaticFields *pWVar4;
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_NewGunsSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_NewGunsSelfTest_TypeInfo,method);
		}
		Wardraft_Dev_NewGunsSelfTest._LastReport_k__BackingField = value;
		pWVar4 = Wardraft_Dev_NewGunsSelfTest_TypeInfo.static_fields;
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
		if ((Wardraft_Dev_NewGunsSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_NewGunsSelfTest._Running_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_Running(bool value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_NewGunsSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_NewGunsSelfTest_TypeInfo,method);
		}
		Wardraft_Dev_NewGunsSelfTest._Running_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public static int get_Failures()
	{
		if ((Wardraft_Dev_NewGunsSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_NewGunsSelfTest._Failures_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_Failures(int value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_NewGunsSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_NewGunsSelfTest_TypeInfo,method);
		}
		Wardraft_Dev_NewGunsSelfTest._Failures_k__BackingField = value;
		return;
	}

	[ContextMenu("Run Test")]
	public void Run()
	{
		System_Collections_IEnumerator_o *pSVar1;
		ulong uVar2;
		undefined8 uVar3;
		undefined8 uVar4;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;

		if ((Wardraft_Dev_NewGunsSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			method = extraout_x1_00;
		}
		if ((Wardraft_Dev_NewGunsSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			method = extraout_x1_02;
		}
		if (Wardraft_Dev_NewGunsSelfTest._Running_k__BackingField != false) {
			return;
		}
		pSVar1 = Wardraft_Dev_NewGunsSelfTest.Test(this,method);
		if (pSVar1 == null) {
			func_0x02600a20(&System_NullReferenceException_TypeInfo,0,0);
			uVar3 = func_0x02600c80();
			uVar4 = func_0x02600a20(&"routine is null");
			FUN_04b526d4(uVar3,uVar4,0);
		}
		else {
			if (pcRam0000000005e1aed0 == (code *)0x0) {
				pcRam0000000005e1aed0 = (code *)func_0x026009d0(&UNK_0116cc75 /* constant table: int[] {1953066581, 1735279993, 778399337, 1869508429} */);
			}
			uVar2 = (*pcRam0000000005e1aed0)(this);
			if ((uVar2 & 1) != 0) {
				if (pcRam0000000005e1aee0 == (code *)0x0) {
					pcRam0000000005e1aee0 = (code *)func_0x026009d0(&UNK_01178275 /* constant table: int[] {1953066581, 1735279993, 778399337, 1869508429} */);
				}
				(*pcRam0000000005e1aee0)(this,pSVar1);
				return;
			}
			func_0x02600a20(&System_ArgumentException_TypeInfo);
			uVar3 = func_0x02600c80();
			uVar4 = func_0x02600a20(&"Coroutines can only be stopped on a MonoBehaviour");
			FUN_04aa56bc(uVar3,uVar4,0);
		}
		uVar4 = func_0x02600a20(&Method_UnityEngine_MonoBehaviour_StartCoroutine__);
		FUN_02600b5c(uVar3,uVar4);
	}

	private void Check(bool ok, string what)
	{
		ulong *puVar1;
		System_String_o **ppSVar2;
		char cVar3;
		bool bVar4;
		System_String_o *pSVar5;
		Wardraft_Dev_NewGunsSelfTest_StaticFields *pWVar6;
		System_Text_StringBuilder_o *pSVar7;

		ppSVar2 = &"  PASS  ";
		if (!ok) {
			ppSVar2 = &"  FAIL  ";
		}
		pSVar7 = this.report;
		pSVar5 = System_String.Concat(*ppSVar2,what);
		if (pSVar7 != null) {
			System_Text_StringBuilder.AppendLine(pSVar7,pSVar5);
			if (!ok) {
				this.failures = this.failures + 1;
			}
			pSVar7 = this.report;
			if (pSVar7 != null) {
				pSVar5 =  (*(pSVar7.klass.vtable)._3_ToString.methodPtr) (pSVar7,(pSVar7.klass.vtable)._3_ToString.method);
				if ((Wardraft_Dev_NewGunsSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Dev_NewGunsSelfTest_TypeInfo);
				}
				if ((Wardraft_Dev_NewGunsSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_Dev_NewGunsSelfTest._LastReport_k__BackingField = pSVar5;
				pWVar6 = Wardraft_Dev_NewGunsSelfTest_TypeInfo.static_fields;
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

	private NewGunsSelfTest.World MakeWorld(string name, int actor, Vector3 origin)
	{
		uint uVar1;
		Wardraft_Dev_NewGunsSelfTest_World_o *pWVar2;
		System_String_o *pSVar3;
		UnityEngine_GameObject_o *pUVar4;
		UnityEngine_Transform_o *pUVar5;
		Wardraft_Interaction_HandGrabber_o *pWVar6;
		Wardraft_Dev_FakeItemServer_Client_o *pWVar7;
		Wardraft_Network_Items_ItemNetwork_o *__this_00;
		System_Func_int__bool__Transform__o **ppSVar8;
		System_Collections_Generic_List_NewGunsSelfTest_World__o *__this_01;
		MethodInfo *pMVar9;
		Wardraft_Dev_NewGunsSelfTest_World_array *pWVar10;
		System_Func_int__bool__Transform__o *__this_02;
		UnityEngine_Transform_o **ppUVar11;
		Wardraft_Interaction_HandGrabber_o **ppWVar12;
		Wardraft_Dev_FakeItemServer_Client_o **ppWVar13;
		Wardraft_Dev_NewGunsSelfTest___c_o *object;
		UnityEngine_Vector3_o value;
		undefined1 auVar14 [16];
		Wardraft_Network_Items_ItemPrefabLibrary_o *pWStack_a0;
		Wardraft_Dev_NewGunsSelfTest_World_o *pWStack_98;

		pWStack_a0 = 0x0;
		auVar14 = func_0x02600c80(Wardraft_Dev_NewGunsSelfTest_World_TypeInfo);
		pWVar2 = auVar14._0_8_;
		Wardraft_Dev_NewGunsSelfTest_World.ctor(pWVar2,auVar14._8_8_);
		if (pWVar2 != null) {
			pWVar2.name = name;
			func_0x026009b8(&pWVar2.name,name);
			(pWVar2.origin).x = origin.x;
			(pWVar2.origin).y = origin.y;
			(pWVar2.origin).z = origin.z;
			pWStack_98 = pWVar2;
			func_0x026009b8(&pWStack_98,pWVar2);
			pWVar2 = pWStack_98;
			pSVar3 = System_String.Concat("__NewGunsTest_",name);
			pUVar4 = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
			UnityEngine_GameObject.ctor(pUVar4,pSVar3);
			if ((pUVar4 != null) && (pUVar5 = UnityEngine_GameObject.get_transform(pUVar4), pWVar2 != null)) {
				ppUVar11 = &pWVar2.root;
				*ppUVar11 = pUVar5;
				func_0x026009b8(ppUVar11,pUVar5);
				if ((pWStack_98 != null) && (pWStack_98.root != null)) {
					UnityEngine_Transform.set_position(pWStack_98.root,origin);
					pUVar4 = UnityEngine_GameObject.CreatePrimitive(3);
					if (pUVar4 != null) {
						pUVar5 = UnityEngine_GameObject.get_transform(pUVar4);
						if ((pWStack_98 != null) && (pUVar5 != null)) {
							pMVar9 = 0x0;
							UnityEngine_Transform.SetParent(pUVar5,pWStack_98.root,false);
							pUVar5 = UnityEngine_GameObject.get_transform(pUVar4);
							if (pUVar5 != null) {
								UnityEngine_Transform.set_localPosition(pUVar5,(UnityEngine_Vector3_o)ZEXT812(0xbf00000000000000));
								pUVar5 = UnityEngine_GameObject.get_transform(pUVar4);
								if (pUVar5 != null) {
									value.z = 30.0;
									value.x = 30.0;
									value.y = 1.0;
									UnityEngine_Transform.set_localScale(pUVar5,value);
									pWVar2 = pWStack_98;
									if ((Wardraft_Dev_NewGunsSelfTest_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									pWVar6 = Wardraft_Dev_NewGunsSelfTest.FakeHand(pWVar2,"RightHand",5, (UnityEngine_Vector3_o)ZEXT812(0x3f99999a3e99999a),pMVar9);
									if (pWVar2 != null) {
										pWVar2.right = pWVar6;
										func_0x026009b8(&pWVar2.right,pWVar6);
										pWVar2 = pWStack_98;
										pWVar6 = Wardraft_Dev_NewGunsSelfTest.FakeHand(pWStack_98,"LeftHand",4, (UnityEngine_Vector3_o)ZEXT812(0x3f99999abe99999a),pMVar9);
										if (pWVar2 != null) {
											ppWVar12 = &pWVar2.left;
											*ppWVar12 = pWVar6;
											func_0x026009b8(ppWVar12,pWVar6);
											pWVar2 = pWStack_98;
											if (this.server != null) {
												pWVar7 = Wardraft_Dev_FakeItemServer.AddClient(this.server,actor);
												if (pWVar2 != null) {
													ppWVar13 = &pWVar2.client;
													*ppWVar13 = pWVar7;
													func_0x026009b8(ppWVar13,pWVar7);
													pWVar2 = pWStack_98;
													if (pWStack_98 != null) {
														pWVar7 = pWStack_98.client;
														pSVar3 = System_String.Concat("NewGunsNet-",name);
														__this_00 =  func_0x02600c80(Wardraft_Network_Items_ItemNetwork_TypeInfo);
														Wardraft_Network_Items_ItemNetwork.ctor(__this_00,pWVar7, pSVar3);
														if (__this_00 != null) {
															(__this_00._WorldOrigin_k__BackingField).x = origin.x;
															(__this_00._WorldOrigin_k__BackingField).y = origin.y;
															(__this_00._WorldOrigin_k__BackingField).z = origin.z;
															pWVar2.core = __this_00;
															func_0x026009b8(&pWVar2.core,__this_00);
															if ((pWStack_98 != null) && (pWStack_98.client != null))
															{
																pWStack_98.client.Core = pWStack_98.core;
																func_0x026009b8();
																if (pWStack_98 != null) {
																	pWVar7 = pWStack_98.client;
																	if ((Wardraft_Dev_NewGunsSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
																		func_0x02600b6c();
																	}
																	__this_02 = Wardraft_Dev_NewGunsSelfTest_<>c_TypeInfo.static_fields .__9__34_0;
																	if (__this_02 == null) {
																		if ((Wardraft_Dev_NewGunsSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
																			func_0x02600b6c();
																		}
																		object = Wardraft_Dev_NewGunsSelfTest_<>c_TypeInfo.static_fields .__9;
																		__this_02 =  func_0x02600c80(System_Func<int,_bool,_Transform>_TypeInfo);
																		System_Func<int,_bool,_object>.ctor(__this_02, object, (longlong) Method_Wardraft_Dev_NewGunsSelfTest_<>c_<MakeWorld>b__34_0__,null);
																		ppSVar8 = &Wardraft_Dev_NewGunsSelfTest_<>c_TypeInfo. static_fields.__9__34_0;
																		*ppSVar8 = __this_02;
																		func_0x026009b8(ppSVar8,__this_02);
																	}
																	if (pWVar7 != null) {
																		ppSVar8 = &pWVar7.HandLookup;
																		*ppSVar8 = __this_02;
																		func_0x026009b8(ppSVar8,__this_02);
																		pWStack_a0 = Wardraft_Network_Items_ItemPrefabLibrary.Get();
																		func_0x026009b8(&pWStack_a0,pWStack_a0);
																		if ((Wardraft_Dev_NewGunsSelfTest_TypeInfo._2).cctor_finished == 0) {
																			func_0x02600b6c();
																		}
																		Wardraft_Dev_NewGunsSelfTest.<MakeWorld>g__S_34_1(0,0x3dcccccd,0,"WrenPDW",0x29,&pWStack_a0);
																		Wardraft_Dev_NewGunsSelfTest.<MakeWorld>g__S_34_1(0,0x3dcccccd,0x3f800000,"WrenPDWMag",0x2a, &pWStack_a0);
																		Wardraft_Dev_NewGunsSelfTest.<MakeWorld>g__S_34_1(0x3e99999a,0x3dcccccd,0x3f800000,"WrenPDWMag", 0x2b,&pWStack_a0);
																		Wardraft_Dev_NewGunsSelfTest.<MakeWorld>g__S_34_1(0x40000000,0x3dcccccd,0,"Hornet50",0x2c, &pWStack_a0);
																		Wardraft_Dev_NewGunsSelfTest.<MakeWorld>g__S_34_1(0x40000000,0x3dcccccd,0x3f800000,"Hornet50Mag", 0x2d,&pWStack_a0);
																		Wardraft_Dev_NewGunsSelfTest.<MakeWorld>g__S_34_1(0x40800000,0x3dcccccd,0,"Osprey50",0x2e, &pWStack_a0);
																		Wardraft_Dev_NewGunsSelfTest.<MakeWorld>g__S_34_1(0x40800000,0x3dcccccd,0x3fc00000,"Osprey50Mag", 0x2f,&pWStack_a0);
																		Wardraft_Dev_NewGunsSelfTest.<MakeWorld>g__S_34_1(0x40c00000,0x3dcccccd,0,"Badger",0x30, &pWStack_a0);
																		Wardraft_Dev_NewGunsSelfTest.<MakeWorld>g__S_34_1(0x40c00000,0x3dcccccd,0x3f800000,"BadgerRound", 0x31,&pWStack_a0);
																		Wardraft_Dev_NewGunsSelfTest.<MakeWorld>g__S_34_1(0x40c66666,0x3dcccccd,0x3f800000,"BadgerRound", 0x32,&pWStack_a0);
																		pMVar9 = Method_System_Collections_Generic_List<NewGunsSelfTest_World>_Add__;
																		__this_01 = this.worlds;
																		if (__this_01 !=  0x0) {
																			pWVar10 = __this_01._items;
																			__this_01._version = __this_01._version + 1;
																			if (pWVar10 != null)
																			{
																				uVar1 = __this_01._size;
																				if (uVar1 < (uint)pWVar10.Length) {
																					__this_01._size = uVar1 + 1;
																					pWVar10[(int)uVar1] = pWStack_98;
																					func_0x026009b8(pWVar10.m_Items + (int)uVar1);
																				}
																				else {
																					System_Collections_Generic_List<object>.AddWithResize( __this_01,pWStack_98, *(MethodInfo_3555838 **) (*(long *)(*(long *)(pMVar9 + 0x20) + 0xc0) + 0x70));
																				}
																				return pWStack_98;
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
		ThrowNullReferenceException();
	}

	private static HandGrabber FakeHand(NewGunsSelfTest.World w, string name, XRNode node, Vector3 local)
	{
		UnityEngine_GameObject_o *this;
		UnityEngine_Transform_o *pUVar1;
		Wardraft_Interaction_HandGrabber_o *__this_00;
		Il2CppObject *value;
		System_Reflection_FieldInfo_o *__this_01;
		int iStack_44;

		this = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
		UnityEngine_GameObject.ctor(this,name);
		if (((this != null) && (pUVar1 = UnityEngine_GameObject.get_transform(this), w != null)) && (pUVar1 != null)) {
			UnityEngine_Transform.SetParent(pUVar1,w.root,false);
			pUVar1 = UnityEngine_GameObject.get_transform(this);
			if (pUVar1 != null) {
				UnityEngine_Transform.set_localPosition(pUVar1,local);
				__this_00 =  UnityEngine_GameObject.AddComponent<object>(this, Method_UnityEngine_GameObject_AddComponent<HandGrabber>__);
				if ((Wardraft_Dev_NewGunsSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Dev_NewGunsSelfTest_TypeInfo);
				}
				__this_01 = Wardraft_Dev_NewGunsSelfTest.HandNodeField;
				iStack_44 = node;
				value = func_0x02600b74(UnityEngine_XR_XRNode_TypeInfo,&iStack_44);
				if ((__this_01 != null) && (System_Reflection_FieldInfo.SetValue(__this_01,__this_00,value), __this_00 != null)) {
					UnityEngine_Behaviour.set_enabled(__this_00,false);
					return __this_00;
				}
			}
		}
		ThrowNullReferenceException();
	}

	private void Update()
	{
		System_Collections_Generic_List_ValueTuple_float__int__Action___o *__this_00;
		Wardraft_Dev_FakeItemServer_o *pWVar1;
		Il2CppObject *pIVar2;
		int index;
		int index_00;
		float fVar3;
		System_ValueTuple_float__int__object__o SVar4;
		System_ValueTuple_float__int__object__o SVar5;

		pWVar1 = this.server;
		if (pWVar1 == null) {
			return;
		}
		fVar3 = UnityEngine_Time.get_time();
		__this_00 = pWVar1.pending;
		if (__this_00 != null) {
			index_00 = 0;
			index = -1;
			do {
				while (__this_00._size <= index_00) {
					if (index < 0) {
						return;
					}
					SVar4 = System_Collections_Generic_List<ValueTuple<float,_int,_object>>.get_Item(__this_00,index,  Method_System_Collections_Generic_List<ValueTuple<float,_int,_Action>>_get_Item__);
					pIVar2 = SVar4.Item3;
					if ((pWVar1.pending == null) || (System_Collections_Generic_List<ValueTuple<float,_int,_object>>.RemoveAt(pWVar1.pending,index,  Method_System_Collections_Generic_List<ValueTuple<float,_int,_Action>>_RemoveAt__), pIVar2 == null)) goto LAB_0292ccec;
					(*pIVar2[1].monitor)(pIVar2[4].klass,pIVar2[2].monitor);
					__this_00 = pWVar1.pending;
					index_00 = 0;
					index = -1;
					if (__this_00 == null) goto LAB_0292ccec;
				}
				SVar4 = System_Collections_Generic_List<ValueTuple<float,_int,_object>>.get_Item(__this_00,index_00,  Method_System_Collections_Generic_List<ValueTuple<float,_int,_Action>>_get_Item__);
				if (SVar4.Item1 <= fVar3) {
					if (-1 < index) {
						if (pWVar1.pending == null) break;
						SVar4 = System_Collections_Generic_List<ValueTuple<float,_int,_object>>.get_Item(pWVar1.pending,index_00,  Method_System_Collections_Generic_List<ValueTuple<float,_int,_Action>>_get_Item__);
						if (pWVar1.pending == null) break;
						SVar5 = System_Collections_Generic_List<ValueTuple<float,_int,_object>>.get_Item(pWVar1.pending,index,  Method_System_Collections_Generic_List<ValueTuple<float,_int,_Action>>_get_Item__);
						if (SVar5.Item2 <= SVar4.Item2) goto LAB_0292cc90;
					}
					index = index_00;
				}
		LAB_0292cc90:
				__this_00 = pWVar1.pending;
				index_00 = index_00 + 1;
			} while (__this_00 != null);
		}
		LAB_0292ccec:
		ThrowNullReferenceException();
	}

	private void LateUpdate()
	{
		bool bVar1;
		MethodInfo *extraout_x1;
		Il2CppClass *__this_00;
		float deltaTime;
		System_Collections_Generic_List_Enumerator_T__o SStack_38;

		SStack_38._list = 0x0;
		SStack_38._index = 0;
		SStack_38._version = 0;
		SStack_38._current = 0x0;
		if (this.server != null) {
			if (this.worlds == null) {
				ThrowNullReferenceException(0,method);
			}
			System_Collections_Generic_List<object>.GetEnumerator(&SStack_38,this.worlds,  Method_System_Collections_Generic_List<NewGunsSelfTest_World>_GetEnumerator__);
			while( true ) {
				bVar1 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_38,  Method_System_Collections_Generic_List_Enumerator<NewGunsSelfTest_World>_MoveNext__);
				if (!bVar1) break;
				__this_00 = SStack_38._current[2].klass;
				deltaTime = UnityEngine_Time.get_deltaTime();
				Wardraft_Network_Items_ItemNetwork.Tick(__this_00,deltaTime);
			}
			System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_38,  Method_System_Collections_Generic_List_Enumerator<NewGunsSelfTest_World>_Dispose__);
		}
		return;
	}

	private static void Trigger(HandGrabber h, float v)
	{
		Il2CppObject *value;
		MethodInfo *extraout_x1;
		System_Reflection_PropertyInfo_o *this;
		float fStack_24;

		if ((Wardraft_Dev_NewGunsSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_NewGunsSelfTest_TypeInfo,method);
		}
		this = Wardraft_Dev_NewGunsSelfTest.TriggerProperty;
		fStack_24 = v;
		value = func_0x02600b74(float_TypeInfo,&fStack_24);
		if (this != null) {
			System_Reflection_PropertyInfo.SetValue(this,h,value);
			return;
		}
		ThrowNullReferenceException();
	}

	[IteratorStateMachine(typeof(NewGunsSelfTest.<Pull>d__39))]
	private static IEnumerator Pull(HandGrabber h)
	{
		System_Collections_IEnumerator_o *this;
		MethodInfo *extraout_x1;

		this =  func_0x02600c80(Wardraft_Dev_NewGunsSelfTest_<Pull>d__39_TypeInfo,method);
		System_Object.ctor(this);
		*(undefined4 *)&this.field_0x10 = 0;
		this[1].monitor = h;
		func_0x026009b8(&this[1].monitor,h);
		return this;
	}

	[IteratorStateMachine(typeof(NewGunsSelfTest.<Press>d__40))]
	private static IEnumerator Press(HandGrabber h)
	{
		System_Collections_IEnumerator_o *this;
		MethodInfo *extraout_x1;

		this =  func_0x02600c80(Wardraft_Dev_NewGunsSelfTest_<Press>d__40_TypeInfo,method);
		System_Object.ctor(this);
		*(undefined4 *)&this.field_0x10 = 0;
		this[1].monitor = h;
		func_0x026009b8(&this[1].monitor,h);
		return this;
	}

	[IteratorStateMachine(typeof(NewGunsSelfTest.<Grab>d__41))]
	private static IEnumerator Grab(HandGrabber hand, Grabbable g)
	{
		System_Collections_IEnumerator_o *this;

		this =  func_0x02600c80(Wardraft_Dev_NewGunsSelfTest_<Grab>d__41_TypeInfo);
		System_Object.ctor(this);
		*(undefined4 *)&this.field_0x10 = 0;
		this[1].monitor = hand;
		func_0x026009b8(&this[1].monitor,hand);
		*(Wardraft_Interaction_Grabbable_o **)&this[1].field_0x10 = g;
		func_0x026009b8(&this[1].field_0x10,g);
		return this;
	}

	[IteratorStateMachine(typeof(NewGunsSelfTest.<GrabGun>d__42))]
	private IEnumerator GrabGun(NewGunsSelfTest.World w, int id)
	{
		System_Collections_IEnumerator_o *__this_00;

		__this_00 =  func_0x02600c80(Wardraft_Dev_NewGunsSelfTest_<GrabGun>d__42_TypeInfo);
		System_Object.ctor(__this_00);
		*(undefined4 *)&__this_00.field_0x10 = 0;
		__this_00[2].klass = this;
		func_0x026009b8(__this_00 + 2,this);
		__this_00[1].monitor = w;
		func_0x026009b8(&__this_00[1].monitor,w);
		*(int *)&__this_00[1].field_0x10 = id;
		return __this_00;
	}

	private void Drop(NewGunsSelfTest.World w, int id)
	{
		UnityEngine_Vector3_o value;
		UnityEngine_Vector3_o value_00;
		bool bVar1;
		UnityEngine_Transform_o *pUVar2;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *pMVar3;
		System_Action_HandGrabber__o *pSVar4;
		Wardraft_Interaction_Grabbable_o *__this_00;
		Wardraft_Interaction_HandGrabber_o *y;
		Wardraft_Interaction_HandGrabber_o *x;

		if (((w == null) || (this =  Wardraft_Dev_NewGunsSelfTest_World.get_Item(w,id,(ulong)(uint)id), this == null)) || (__this_00 = (this). _Grabbable_k__BackingField, __this_00 == null))
		{
			ThrowNullReferenceException(this);
		}
		bVar1 = Wardraft_Interaction_Grabbable.get_IsHeld(__this_00);
		if (!bVar1) {
			return;
		}
		y = __this_00._Holder_k__BackingField;
		value_00 = UnityEngine_Vector3.zeroVector;
		value = UnityEngine_Vector3.zeroVector;
		x = __this_00._Holder_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(x,y);
		if (bVar1) {
			return;
		}
		__this_00._Holder_k__BackingField = 0x0;
		func_0x026009b8(&__this_00._Holder_k__BackingField,0);
		pUVar2 = UnityEngine_Component.get_transform(__this_00);
		if (pUVar2 != null) {
			pMVar3 = 0x1;
			UnityEngine_Transform.SetParent(pUVar2,__this_00.originalParent,true);
			Wardraft_Interaction_Grabbable.SetPhysicsActive(__this_00,true,pMVar3);
			if (__this_00._SimulatePhysics_k__BackingField != false) {
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pMVar3 = 0x0;
				bVar1 = UnityEngine_Object.op_Inequality(y,null);
				pUVar2 = 0x0;
				if (bVar1) {
					if (y == null) goto LAB_028675d0;
					pUVar2 = UnityEngine_Component.get_transform(y);
				}
				if ((Wardraft_Interaction_ItemPlacement_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_Interaction_ItemPlacement.ResolveRelease(__this_00,pUVar2,pMVar3);
			}
			if (__this_00.body != null) {
				bVar1 = UnityEngine_Rigidbody.get_isKinematic(__this_00.body);
				pMVar3 = extraout_x1;
				if (!bVar1) {
					if (__this_00.body == null) goto LAB_028675d0;
					UnityEngine_Rigidbody.set_velocity(__this_00.body,value);
					if (__this_00.body == null) goto LAB_028675d0;
					UnityEngine_Rigidbody.set_angularVelocity(__this_00.body,value_00);
					pMVar3 = extraout_x1_00;
				}
				if (__this_00.guard != null) {
					Wardraft_Interaction_ItemWorldGuard.MarkValid(__this_00.guard,pMVar3);
					pSVar4 = __this_00.Released;
					if (pSVar4 == null) {
						return;
					}
					(*(code *)pSVar4.invoke_impl)(pSVar4.method_code,y,pSVar4.method);
					return;
				}
			}
		}
		LAB_028675d0:
		ThrowNullReferenceException();
	}

	private static Color ReadPixel(RenderTexture rt, float u, float v)
	{
		int iVar1;
		int iVar2;
		int iVar3;
		int iVar4;
		UnityEngine_RenderTexture_o *value;
		UnityEngine_Texture2D_o *this;
		float fVar5;
		float fVar6;
		float fVar7;
		UnityEngine_Rect_o source;
		UnityEngine_Color_o UVar8;

		value = UnityEngine_RenderTexture.get_active();
		UnityEngine_RenderTexture.set_active(rt);
		this = func_0x02600c80(UnityEngine_Texture2D_TypeInfo);
		UnityEngine_Texture2D.ctor(this,1,1,4,false);
		if (rt != null) {
			iVar1 = (*(rt.klass.vtable)._4_get_width.methodPtr) (rt,(rt.klass.vtable)._4_get_width.method);
			iVar2 = (*(rt.klass.vtable)._4_get_width.methodPtr) (rt,(rt.klass.vtable)._4_get_width.method);
			iVar3 = (*(rt.klass.vtable)._6_get_height.methodPtr) (rt,(rt.klass.vtable)._6_get_height.method);
			iVar4 = (*(rt.klass.vtable)._6_get_height.methodPtr) (rt,(rt.klass.vtable)._6_get_height.method);
			if (this != null) {
				fVar6 = (float)iVar3 * v;
				fVar5 = (float)iVar1 * u;
				fVar7 = (float)(iVar4 + -1);
				if (fVar6 <= (float)(iVar4 + -1)) {
					fVar7 = fVar6;
				}
				if (fVar6 < 0.0) {
					fVar7 = 0.0;
				}
				fVar6 = (float)(iVar2 + -1);
				if (fVar5 <= (float)(iVar2 + -1)) {
					fVar6 = fVar5;
				}
				if (fVar5 < 0.0) {
					fVar6 = 0.0;
				}
				source.m_YMin = fVar7;
				source.m_XMin = fVar6;
				source.m_Width = 1.0;
				source.m_Height = 1.0;
				UnityEngine_Texture2D.ReadPixels(this,source,0,0);
				UnityEngine_Texture2D.Apply(this);
				UnityEngine_RenderTexture.set_active(value);
				UVar8 = UnityEngine_Texture2D.GetPixel(this,0,0);
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				UnityEngine_Object.Destroy(this);
				return UVar8;
			}
		}
		ThrowNullReferenceException();
	}

	[IteratorStateMachine(typeof(NewGunsSelfTest.<Rack>d__45))]
	private static IEnumerator Rack(HandGrabber hand, Gun gun, float back)
	{
		System_Collections_IEnumerator_o *this;

		this =  func_0x02600c80(Wardraft_Dev_NewGunsSelfTest_<Rack>d__45_TypeInfo);
		System_Object.ctor(this);
		*(undefined4 *)&this.field_0x10 = 0;
		*(Wardraft_Interaction_HandGrabber_o **)&this[1].field_0x10 = hand;
		func_0x026009b8(&this[1].field_0x10,hand);
		this[1].monitor = gun;
		func_0x026009b8(&this[1].monitor,gun);
		*(float *)&this[2].klass = back;
		return this;
	}

	[IteratorStateMachine(typeof(NewGunsSelfTest.<Insert>d__46))]
	private static IEnumerator Insert(HandGrabber hand, Gun gun, Magazine mag)
	{
		System_Collections_IEnumerator_o *this;

		this =  func_0x02600c80(Wardraft_Dev_NewGunsSelfTest_<Insert>d__46_TypeInfo);
		System_Object.ctor(this);
		*(undefined4 *)&this.field_0x10 = 0;
		this[1].monitor = hand;
		func_0x026009b8(&this[1].monitor,hand);
		this[2].klass = gun;
		func_0x026009b8(this + 2,gun);
		*(Wardraft_Weapons_Magazine_o **)&this[1].field_0x10 = mag;
		func_0x026009b8(&this[1].field_0x10,mag);
		return this;
	}

	[IteratorStateMachine(typeof(NewGunsSelfTest.<Test>d__47))]
	private IEnumerator Test()
	{
		System_Collections_IEnumerator_o *__this_00;
		MethodInfo *extraout_x1;

		__this_00 =  func_0x02600c80(Wardraft_Dev_NewGunsSelfTest_<Test>d__47_TypeInfo,method);
		System_Object.ctor(__this_00);
		*(undefined4 *)&__this_00.field_0x10 = 0;
		__this_00[1].monitor = this;
		func_0x026009b8(&__this_00[1].monitor,this);
		return __this_00;
	}

	[IteratorStateMachine(typeof(NewGunsSelfTest.<WrenReload>d__48))]
	private IEnumerator WrenReload(NewGunsSelfTest.World w)
	{
		System_Collections_IEnumerator_o *__this_00;

		__this_00 =  func_0x02600c80(Wardraft_Dev_NewGunsSelfTest_<WrenReload>d__48_TypeInfo);
		System_Object.ctor(__this_00);
		*(undefined4 *)&__this_00.field_0x10 = 0;
		__this_00[1].monitor = this;
		func_0x026009b8(&__this_00[1].monitor,this);
		*(Wardraft_Dev_NewGunsSelfTest_World_o **)&__this_00[1].field_0x10 = w;
		func_0x026009b8(&__this_00[1].field_0x10,w);
		return __this_00;
	}

	[IteratorStateMachine(typeof(NewGunsSelfTest.<HornetTest>d__49))]
	private IEnumerator HornetTest(NewGunsSelfTest.World w)
	{
		System_Collections_IEnumerator_o *__this_00;

		__this_00 =  func_0x02600c80(Wardraft_Dev_NewGunsSelfTest_<HornetTest>d__49_TypeInfo);
		System_Object.ctor(__this_00);
		*(undefined4 *)&__this_00.field_0x10 = 0;
		__this_00[1].monitor = this;
		func_0x026009b8(&__this_00[1].monitor,this);
		*(Wardraft_Dev_NewGunsSelfTest_World_o **)&__this_00[1].field_0x10 = w;
		func_0x026009b8(&__this_00[1].field_0x10,w);
		return __this_00;
	}

	[IteratorStateMachine(typeof(NewGunsSelfTest.<OspreyTest>d__50))]
	private IEnumerator OspreyTest(NewGunsSelfTest.World w)
	{
		System_Collections_IEnumerator_o *__this_00;

		__this_00 =  func_0x02600c80(Wardraft_Dev_NewGunsSelfTest_<OspreyTest>d__50_TypeInfo);
		System_Object.ctor(__this_00);
		*(undefined4 *)&__this_00.field_0x10 = 0;
		__this_00[1].monitor = this;
		func_0x026009b8(&__this_00[1].monitor,this);
		*(Wardraft_Dev_NewGunsSelfTest_World_o **)&__this_00[1].field_0x10 = w;
		func_0x026009b8(&__this_00[1].field_0x10,w);
		return __this_00;
	}

	[IteratorStateMachine(typeof(NewGunsSelfTest.<BadgerTest>d__51))]
	private IEnumerator BadgerTest(NewGunsSelfTest.World A, NewGunsSelfTest.World B)
	{
		System_Collections_IEnumerator_o *__this_00;

		__this_00 =  func_0x02600c80(Wardraft_Dev_NewGunsSelfTest_<BadgerTest>d__51_TypeInfo);
		System_Object.ctor(__this_00);
		*(undefined4 *)&__this_00.field_0x10 = 0;
		__this_00[1].monitor = this;
		func_0x026009b8(&__this_00[1].monitor,this);
		*(Wardraft_Dev_NewGunsSelfTest_World_o **)&__this_00[1].field_0x10 = A;
		func_0x026009b8(&__this_00[1].field_0x10,A);
		__this_00[2].klass = B;
		func_0x026009b8(__this_00 + 2,B);
		return __this_00;
	}

	public void .ctor()
	{
		System_Collections_Generic_List_NewGunsSelfTest_World__o *__this_00;
		MethodInfo *extraout_x1;

		__this_00 =  func_0x02600c80(System_Collections_Generic_List<NewGunsSelfTest_World>_TypeInfo,method);
		System_Collections_Generic_List<object>.ctor(__this_00,  Method_System_Collections_Generic_List<NewGunsSelfTest_World>__ctor__);
		this.worlds = __this_00;
		func_0x026009b8(&this.worlds,__this_00);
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
		Wardraft_Dev_NewGunsSelfTest_StaticFields *pWVar4;

		Wardraft_Dev_NewGunsSelfTest._LastReport_k__BackingField = "";
		pWVar4 = Wardraft_Dev_NewGunsSelfTest_TypeInfo.static_fields;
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
	internal static void <MakeWorld>g__S|34_1(string key, int id, Vector3 p, ref NewGunsSelfTest.<>c__DisplayClass34_0 )
	{
		UnityEngine_Quaternion_o rotation;
		int index;
		UnityEngine_GameObject_o *original;
		UnityEngine_Object_o *this;
		Il2CppObject *arg2;
		System_String_o *value;
		Wardraft_Network_Items_NetworkedGrabbable_o *item;
		Wardraft_Network_Items_ItemNetwork_o *__this_00;
		System_Collections_Generic_Dictionary_int__object__o *__this_01;
		long lVar1;
		Wardraft_Network_Items_ItemPrefabLibrary_o *__this_02;
		Il2CppObject *arg0;
		float fVar2;
		float fVar3;
		float fVar4;
		UnityEngine_Vector3_o position;
		int iStack_34;

		__this_02 = *param_6;
		if (__this_02 != null) {
			index = Wardraft_Network_Items_ItemPrefabLibrary.IndexOf(__this_02,param_4);
			original = Wardraft_Network_Items_ItemPrefabLibrary.Prefab(__this_02,index);
			lVar1 = param_6[1];
			if (lVar1 != 0) {
				fVar3 = *(float *)(lVar1 + 0x28);
				fVar2 = *(float *)(lVar1 + 0x2c);
				fVar4 = *(float *)(lVar1 + 0x30);
				rotation = UnityEngine_Quaternion.identityQuaternion;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				position.y = param_2 + fVar2;
				position.x = param_1 + fVar3;
				position.z = param_3 + fVar4;
				this =  UnityEngine_Object.Instantiate<object>(original,position,rotation, Method_UnityEngine_Object_Instantiate<GameObject>__);
				if (param_6[1] != 0) {
					arg0 = *(Il2CppObject **)(param_6[1] + 0x10);
					iStack_34 = param_5;
					arg2 = func_0x02600b74(int_TypeInfo,&iStack_34);
					value = System_String.Format("{0}_{1}_{2}",arg0,param_4,arg2);
					if (this != null) {
						UnityEngine_Object.set_name(this,value);
						item =  UnityEngine_GameObject.GetComponent<object>(this,  Method_UnityEngine_GameObject_GetComponent<NetworkedGrabbable>__);
						if (item != null) {
							item.itemId = param_5;
							if ((param_6[1] != 0) && (__this_00 = *(Wardraft_Network_Items_ItemNetwork_o **)(param_6[1] + 0x20), __this_00 != null)) {
								Wardraft_Network_Items_ItemNetwork.Register(__this_00,item);
								if ((param_6[1] != 0) && (__this_01 = *(System_Collections_Generic_Dictionary_int__object__o **) (param_6[1] + 0x50), __this_01 != null)) {
									System_Collections_Generic_Dictionary<int,_object>.set_Item(__this_01,param_5,item,  Method_System_Collections_Generic_Dictionary<int,_NetworkedGrabbable>_set_Item__);
									return;
								}
							}
						}
					}
				}
			}
		}
		ThrowNullReferenceException();
	}
}

