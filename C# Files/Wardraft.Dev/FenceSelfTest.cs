// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class FenceSelfTest.<>c // TypeDefIndex: 921
{
	// Fields
	public static readonly FenceSelfTest.<>c <>9; // 0x0
	public static Func<Collider, bool> <>9__21_11; // 0x8
	public static Func<BarbedWireZone, Bounds> <>9__21_0; // 0x10
	public static Func<Collider, bool> <>9__21_1; // 0x18
	public static Func<Collider, Bounds> <>9__21_2; // 0x20
	public static Func<Collider, bool> <>9__21_6; // 0x28
	public static Func<float, float, float> <>9__21_7; // 0x30
	public static Func<float, bool> <>9__21_8; // 0x38
	public static Func<float, string> <>9__21_9; // 0x40
	public static Func<float, string> <>9__21_10; // 0x48
	public static Func<MeshRenderer, bool> <>9__22_0; // 0x50
	public static Func<Transform, bool> <>9__22_1; // 0x58
	public static Func<Transform, GameObject> <>9__22_2; // 0x60
	public static Func<Transform, bool> <>9__22_3; // 0x68
	public static Func<Transform, GameObject> <>9__22_4; // 0x70

	// Methods

	private static void .cctor()
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_Dev_FenceSelfTest___c_o *this;
		Wardraft_Dev_FenceSelfTest___c_StaticFields *pWVar4;

		this =  func_0x02600c80(Wardraft_Dev_FenceSelfTest_<>c_TypeInfo);
		System_Object.ctor(this);
		Wardraft_Dev_FenceSelfTest_<>c.__9 = this;
		pWVar4 = Wardraft_Dev_FenceSelfTest_<>c_TypeInfo.static_fields;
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

	internal bool <RunAll>b__21_11(Collider c)
	{
		ushort *puVar1;
		ushort *puVar2;
		bool bVar3;
		System_String_o *pSVar4;
		long lVar5;
		undefined8 uVar6;
		ulong uVar7;
		ulong uVar8;
		long lVar9;

		if (c == null) {
			ThrowNullReferenceException(this);
		}
		pSVar4 = UnityEngine_Object.get_name(c);
		if (pSVar4 == "OuterWall_Fence_N") {
			return true;
		}
		if (pSVar4 != null) {
			if ("OuterWall_Fence_N" == null) {
				return false;
			}
			if (pSVar4._stringLength != "OuterWall_Fence_N"._stringLength) {
				return false;
			}
			puVar1 = &pSVar4._firstChar;
			puVar2 = &"OuterWall_Fence_N"._firstChar;
			lVar9 = (long)pSVar4._stringLength << 1;
			if (puVar1 != puVar2) {
				lVar5 = FUN_04b9ca54(0,0,lVar9,0);
				uVar6 = FUN_04b9ca60(lVar9,0);
				uVar7 = FUN_04b9ca6c(uVar6,0);
				if (7 < uVar7) {
					lVar9 = FUN_04b9ca80(uVar6,8,0);
					while( true ) {
						uVar7 = FUN_04b9ca6c(lVar9,0);
						uVar8 = FUN_04b9ca6c(lVar5,0);
						if (uVar7 <= uVar8) {
							return *(long *)((long)puVar1 + lVar9) == *(long *)((long)puVar2 + lVar9);
						}
						uVar7 = FUN_04bab9fc(*(undefined8 *)((long)puVar1 + lVar5), *(undefined8 *)((long)puVar2 + lVar5),0);
						if ((uVar7 & 1) != 0) break;
						lVar5 = FUN_04b9ca78(lVar5,8,0);
					}
					return false;
				}
				uVar7 = FUN_04b9ca6c(uVar6,0);
				uVar8 = FUN_04b9ca6c(lVar5,0);
				if (uVar8 < uVar7) {
					do {
						bVar3 = *(char *)((long)puVar1 + lVar5) == *(char *)((long)puVar2 + lVar5);
						if (!bVar3) {
							return bVar3;
						}
						lVar5 = FUN_04b9ca78(lVar5,1,0);
						uVar7 = FUN_04b9ca6c(uVar6,0);
						uVar8 = FUN_04b9ca6c(lVar5,0);
					} while (uVar8 < uVar7);
					return bVar3;
				}
			}
			return true;
		}
		return false;
	}

	internal Bounds <RunAll>b__21_0(BarbedWireZone z)
	{
		UnityEngine_Collider_o *__this_00;
		UnityEngine_Bounds_o UStack_38;

		if ((z != null) && (__this_00 =  UnityEngine_Component.GetComponent<object>(z,  Method_UnityEngine_Component_GetComponent<Collider>__), this = 0x0, __this_00 != null))
		{
			UnityEngine_Collider.get_bounds(&UStack_38,__this_00);
			(__return_storage_ptr__.m_Extents).y = UStack_38.m_Extents.y;
			(__return_storage_ptr__.m_Extents).z = UStack_38.m_Extents.z;
			*(undefined8 *)&(__return_storage_ptr__.m_Center).z = UStack_38._8_8_;
			(__return_storage_ptr__.m_Center).x = UStack_38.m_Center.x;
			(__return_storage_ptr__.m_Center).y = UStack_38.m_Center.y;
			return;
		}
		ThrowNullReferenceException(this);
	}

	internal bool <RunAll>b__21_1(Collider c)
	{
		System_String_o *pSVar1;
		undefined1 uVar2;
		System_String_o *pSVar3;
		long *plVar4;
		undefined8 uVar5;
		undefined8 uVar6;

		if (c != null) {
			pSVar3 = UnityEngine_Object.get_name(c);
			pSVar1 = "Barrier_";
			this = 0x0;
			if (pSVar3 != null) {
				if ("Barrier_" == null) {
					func_0x02600a20(&System_ArgumentNullException_TypeInfo,0,0);
					uVar5 = func_0x02600c80();
					uVar6 = func_0x02600a20(&"value");
					FUN_04a9ebd0(uVar5,uVar6,0);
					uVar6 = func_0x02600a20(&Method_System_String_StartsWith__);
					FUN_02600b5c(uVar5,uVar6);
				}
				if (pSVar1 == null) {
					func_0x02600a20(&System_ArgumentNullException_TypeInfo);
					uVar5 = func_0x02600c80();
					uVar6 = func_0x02600a20(&"value");
					FUN_04a9ebd0(uVar5,uVar6,0);
					uVar6 = func_0x02600a20(&Method_System_String_StartsWith__);
					FUN_02600b5c(uVar5,uVar6);
				}
				if ((pSVar3 == pSVar1) || (pSVar1._stringLength == 0)) {
					return true;
				}
				if ((System_Globalization_CultureInfo_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				plVar4 = (long *)FUN_04b03eb8(0);
				if ((plVar4 != (long *)0x0) && (plVar4 = (long *)(**(code **)(*plVar4 + 0x1f8))(plVar4,*(undefined8 *)(*plVar4 + 0x200)), plVar4 != (long *)0x0)) {
					uVar2 = (**(code **)(*plVar4 + 0x1c8)) (plVar4,pSVar3,pSVar1,0,*(undefined8 *)(*plVar4 + 0x1d0));
					return (bool)uVar2;
				}
				ThrowNullReferenceException();
			}
		}
		ThrowNullReferenceException(this);
	}

	internal Bounds <RunAll>b__21_2(Collider c)
	{
		UnityEngine_Bounds_o UStack_28;

		if (c != null) {
			UnityEngine_Collider.get_bounds(&UStack_28,c);
			(__return_storage_ptr__.m_Extents).y = UStack_28.m_Extents.y;
			(__return_storage_ptr__.m_Extents).z = UStack_28.m_Extents.z;
			*(undefined8 *)&(__return_storage_ptr__.m_Center).z = UStack_28._8_8_;
			(__return_storage_ptr__.m_Center).x = UStack_28.m_Center.x;
			(__return_storage_ptr__.m_Center).y = UStack_28.m_Center.y;
			return;
		}
		ThrowNullReferenceException();
	}

	internal bool <RunAll>b__21_6(Collider c)
	{
		System_String_o *pSVar1;
		undefined1 uVar2;
		System_String_o *pSVar3;
		long *plVar4;
		undefined8 uVar5;
		undefined8 uVar6;

		if (c != null) {
			pSVar3 = UnityEngine_Object.get_name(c);
			pSVar1 = "OuterWall_Fence";
			this = 0x0;
			if (pSVar3 != null) {
				if ("OuterWall_Fence" == null) {
					func_0x02600a20(&System_ArgumentNullException_TypeInfo,0,0);
					uVar5 = func_0x02600c80();
					uVar6 = func_0x02600a20(&"value");
					FUN_04a9ebd0(uVar5,uVar6,0);
					uVar6 = func_0x02600a20(&Method_System_String_StartsWith__);
					FUN_02600b5c(uVar5,uVar6);
				}
				if (pSVar1 == null) {
					func_0x02600a20(&System_ArgumentNullException_TypeInfo);
					uVar5 = func_0x02600c80();
					uVar6 = func_0x02600a20(&"value");
					FUN_04a9ebd0(uVar5,uVar6,0);
					uVar6 = func_0x02600a20(&Method_System_String_StartsWith__);
					FUN_02600b5c(uVar5,uVar6);
				}
				if ((pSVar3 == pSVar1) || (pSVar1._stringLength == 0)) {
					return true;
				}
				if ((System_Globalization_CultureInfo_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				plVar4 = (long *)FUN_04b03eb8(0);
				if ((plVar4 != (long *)0x0) && (plVar4 = (long *)(**(code **)(*plVar4 + 0x1f8))(plVar4,*(undefined8 *)(*plVar4 + 0x200)), plVar4 != (long *)0x0)) {
					uVar2 = (**(code **)(*plVar4 + 0x1c8)) (plVar4,pSVar3,pSVar1,0,*(undefined8 *)(*plVar4 + 0x1d0));
					return (bool)uVar2;
				}
				ThrowNullReferenceException();
			}
		}
		ThrowNullReferenceException(this);
	}

	internal float <RunAll>b__21_7(float a, float b)
	{
		return ABS(a - b);
	}

	internal bool <RunAll>b__21_8(float r)
	{
		return 0.3 < r;
	}

	internal string <RunAll>b__21_9(float r)
	{
		System_String_o *pSVar1;
		float fStack_14;

		fStack_14 = r;
		pSVar1 = System_Single.ToString(r,&fStack_14,"F2");
		return pSVar1;
	}

	internal string <RunAll>b__21_10(float r)
	{
		System_String_o *pSVar1;
		float fStack_14;

		fStack_14 = r;
		pSVar1 = System_Single.ToString(r,&fStack_14,"F2");
		return pSVar1;
	}

	internal bool <FenceLooks>b__22_0(MeshRenderer r)
	{
		ushort *puVar1;
		ushort *puVar2;
		bool bVar3;
		System_String_o *pSVar4;
		long lVar5;
		undefined8 uVar6;
		ulong uVar7;
		ulong uVar8;
		long lVar9;

		if (r == null) {
			ThrowNullReferenceException(this);
		}
		pSVar4 = UnityEngine_Object.get_name(r);
		if (pSVar4 == "OuterWall_Fence_E") {
			return true;
		}
		if (pSVar4 != null) {
			if ("OuterWall_Fence_E" == null) {
				return false;
			}
			if (pSVar4._stringLength != "OuterWall_Fence_E"._stringLength) {
				return false;
			}
			puVar1 = &pSVar4._firstChar;
			puVar2 = &"OuterWall_Fence_E"._firstChar;
			lVar9 = (long)pSVar4._stringLength << 1;
			if (puVar1 != puVar2) {
				lVar5 = FUN_04b9ca54(0,0,lVar9,0);
				uVar6 = FUN_04b9ca60(lVar9,0);
				uVar7 = FUN_04b9ca6c(uVar6,0);
				if (7 < uVar7) {
					lVar9 = FUN_04b9ca80(uVar6,8,0);
					while( true ) {
						uVar7 = FUN_04b9ca6c(lVar9,0);
						uVar8 = FUN_04b9ca6c(lVar5,0);
						if (uVar7 <= uVar8) {
							return *(long *)((long)puVar1 + lVar9) == *(long *)((long)puVar2 + lVar9);
						}
						uVar7 = FUN_04bab9fc(*(undefined8 *)((long)puVar1 + lVar5), *(undefined8 *)((long)puVar2 + lVar5),0);
						if ((uVar7 & 1) != 0) break;
						lVar5 = FUN_04b9ca78(lVar5,8,0);
					}
					return false;
				}
				uVar7 = FUN_04b9ca6c(uVar6,0);
				uVar8 = FUN_04b9ca6c(lVar5,0);
				if (uVar8 < uVar7) {
					do {
						bVar3 = *(char *)((long)puVar1 + lVar5) == *(char *)((long)puVar2 + lVar5);
						if (!bVar3) {
							return bVar3;
						}
						lVar5 = FUN_04b9ca78(lVar5,1,0);
						uVar7 = FUN_04b9ca6c(uVar6,0);
						uVar8 = FUN_04b9ca6c(lVar5,0);
					} while (uVar8 < uVar7);
					return bVar3;
				}
			}
			return true;
		}
		return false;
	}

	internal bool <FenceLooks>b__22_1(Transform t)
	{
		System_String_o *pSVar1;
		undefined1 uVar2;
		System_String_o *pSVar3;
		long *plVar4;
		undefined8 uVar5;
		undefined8 uVar6;

		if (t != null) {
			pSVar3 = UnityEngine_Object.get_name(t);
			pSVar1 = "Coil_BarbedWire_E_";
			this = 0x0;
			if (pSVar3 != null) {
				if ("Coil_BarbedWire_E_" == null) {
					func_0x02600a20(&System_ArgumentNullException_TypeInfo,0,0);
					uVar5 = func_0x02600c80();
					uVar6 = func_0x02600a20(&"value");
					FUN_04a9ebd0(uVar5,uVar6,0);
					uVar6 = func_0x02600a20(&Method_System_String_StartsWith__);
					FUN_02600b5c(uVar5,uVar6);
				}
				if (pSVar1 == null) {
					func_0x02600a20(&System_ArgumentNullException_TypeInfo);
					uVar5 = func_0x02600c80();
					uVar6 = func_0x02600a20(&"value");
					FUN_04a9ebd0(uVar5,uVar6,0);
					uVar6 = func_0x02600a20(&Method_System_String_StartsWith__);
					FUN_02600b5c(uVar5,uVar6);
				}
				if ((pSVar3 == pSVar1) || (pSVar1._stringLength == 0)) {
					return true;
				}
				if ((System_Globalization_CultureInfo_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				plVar4 = (long *)FUN_04b03eb8(0);
				if ((plVar4 != (long *)0x0) && (plVar4 = (long *)(**(code **)(*plVar4 + 0x1f8))(plVar4,*(undefined8 *)(*plVar4 + 0x200)), plVar4 != (long *)0x0)) {
					uVar2 = (**(code **)(*plVar4 + 0x1c8)) (plVar4,pSVar3,pSVar1,0,*(undefined8 *)(*plVar4 + 0x1d0));
					return (bool)uVar2;
				}
				ThrowNullReferenceException();
			}
		}
		ThrowNullReferenceException(this);
	}

	internal GameObject <FenceLooks>b__22_2(Transform t)
	{
		UnityEngine_GameObject_o *pUVar1;

		if (t != null) {
			if (pcRam0000000005e1ad50 == (code *)0x0) {
				pcRam0000000005e1ad50 = (code *)func_0x026009d0(&UNK_0117b29f /* constant table: int[] {1953066581, 1735279993, 778399337, 1886220099} */);
			}
			pUVar1 = (*pcRam0000000005e1ad50)(t);
			return pUVar1;
		}
		ThrowNullReferenceException();
	}

	internal bool <FenceLooks>b__22_3(Transform t)
	{
		ushort *puVar1;
		ushort *puVar2;
		bool bVar3;
		System_String_o *pSVar4;
		long lVar5;
		undefined8 uVar6;
		ulong uVar7;
		ulong uVar8;
		long lVar9;

		if (t == null) {
			ThrowNullReferenceException(this);
		}
		pSVar4 = UnityEngine_Object.get_name(t);
		if (pSVar4 == "Coil_BarbedWire_Arm_E") {
			return true;
		}
		if (pSVar4 != null) {
			if ("Coil_BarbedWire_Arm_E" == null) {
				return false;
			}
			if (pSVar4._stringLength != "Coil_BarbedWire_Arm_E"._stringLength) {
				return false;
			}
			puVar1 = &pSVar4._firstChar;
			puVar2 = &"Coil_BarbedWire_Arm_E"._firstChar;
			lVar9 = (long)pSVar4._stringLength << 1;
			if (puVar1 != puVar2) {
				lVar5 = FUN_04b9ca54(0,0,lVar9,0);
				uVar6 = FUN_04b9ca60(lVar9,0);
				uVar7 = FUN_04b9ca6c(uVar6,0);
				if (7 < uVar7) {
					lVar9 = FUN_04b9ca80(uVar6,8,0);
					while( true ) {
						uVar7 = FUN_04b9ca6c(lVar9,0);
						uVar8 = FUN_04b9ca6c(lVar5,0);
						if (uVar7 <= uVar8) {
							return *(long *)((long)puVar1 + lVar9) == *(long *)((long)puVar2 + lVar9);
						}
						uVar7 = FUN_04bab9fc(*(undefined8 *)((long)puVar1 + lVar5), *(undefined8 *)((long)puVar2 + lVar5),0);
						if ((uVar7 & 1) != 0) break;
						lVar5 = FUN_04b9ca78(lVar5,8,0);
					}
					return false;
				}
				uVar7 = FUN_04b9ca6c(uVar6,0);
				uVar8 = FUN_04b9ca6c(lVar5,0);
				if (uVar8 < uVar7) {
					do {
						bVar3 = *(char *)((long)puVar1 + lVar5) == *(char *)((long)puVar2 + lVar5);
						if (!bVar3) {
							return bVar3;
						}
						lVar5 = FUN_04b9ca78(lVar5,1,0);
						uVar7 = FUN_04b9ca6c(uVar6,0);
						uVar8 = FUN_04b9ca6c(lVar5,0);
					} while (uVar8 < uVar7);
					return bVar3;
				}
			}
			return true;
		}
		return false;
	}

	internal GameObject <FenceLooks>b__22_4(Transform t)
	{
		UnityEngine_GameObject_o *pUVar1;

		if (t != null) {
			if (pcRam0000000005e1ad50 == (code *)0x0) {
				pcRam0000000005e1ad50 = (code *)func_0x026009d0(&UNK_0117b29f /* constant table: int[] {1953066581, 1735279993, 778399337, 1886220099} */);
			}
			pUVar1 = (*pcRam0000000005e1ad50)(t);
			return pUVar1;
		}
		ThrowNullReferenceException();
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class FenceSelfTest.<>c__DisplayClass21_0 // TypeDefIndex: 922
{
	// Fields
	public PlayableArea A; // 0x10
	public float top; // 0x30

	// Methods

	public void .ctor()
	{
		return;
	}

	internal bool <RunAll>b__3(Bounds b)
	{
		return ABS((((b.m_Center).y - (b.m_Extents).y) - (this.A).groundY) - (this.top + -0.075)) < 0.02;
	}

	internal bool <RunAll>b__4(Bounds b)
	{
		return ABS((((b.m_Center).y - (b.m_Extents).y) - (this.A).groundY) - this.top) < 0.02;
	}

	internal string <RunAll>b__5(Bounds b)
	{
		System_String_o *pSVar1;
		float fStack_24;

		fStack_24 = ((b.m_Center).y - (b.m_Extents).y) - (this.A).groundY;
		pSVar1 = System_Single.ToString(fStack_24,&fStack_24,"F2");
		return pSVar1;
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class FenceSelfTest.<>c__DisplayClass21_1 // TypeDefIndex: 923
{
	// Fields
	public float rf; // 0x10
	public float ro; // 0x14

	// Methods

	public void .ctor()
	{
		return;
	}

	internal void <RunAll>b__12(float r)
	{
		this.rf = r;
		return;
	}

	internal void <RunAll>b__13(float r)
	{
		this.ro = r;
		return;
	}
}

// Namespace: 
[CompilerGenerated]
private struct FenceSelfTest.<>c__DisplayClass22_0 // TypeDefIndex: 924
{
	// Fields
	public Camera cam; // 0x0
	public RenderTexture rt; // 0x8
	public Texture2D tex; // 0x10
	public MapDefinition map; // 0x18
	public Color[] full; // 0x20
	public Color[] noFence; // 0x28
	public Color[] solid; // 0x30
}

// Namespace: 
[CompilerGenerated]
private sealed class FenceSelfTest.<>c__DisplayClass25_0 // TypeDefIndex: 925
{
	// Fields
	public float best; // 0x10
	public FenceSelfTest <>4__this; // 0x18
	public Action <>9__0; // 0x20
	public Action <>9__1; // 0x28

	// Methods

	public void .ctor()
	{
		return;
	}

	internal void <Climb>b__0()
	{
		UnityEngine_Transform_o *__this_00;
		float fVar1;
		UnityEngine_Vector3_o UVar2;

		if ((this.__4__this != null) && (__this_00 = this.__4__this.head, __this_00 != null)) {
			fVar1 = this.best;
			UVar2 = UnityEngine_Transform.get_position(__this_00);
			if (fVar1 <= UVar2.y) {
				fVar1 = UVar2.y;
			}
			this.best = fVar1;
			return;
		}
		ThrowNullReferenceException();
	}

	internal void <Climb>b__1()
	{
		UnityEngine_Transform_o *__this_00;
		float fVar1;
		UnityEngine_Vector3_o UVar2;

		if ((this.__4__this != null) && (__this_00 = this.__4__this.head, __this_00 != null)) {
			fVar1 = this.best;
			UVar2 = UnityEngine_Transform.get_position(__this_00);
			if (fVar1 <= UVar2.y) {
				fVar1 = UVar2.y;
			}
			this.best = fVar1;
			return;
		}
		ThrowNullReferenceException();
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class FenceSelfTest.<Climb>d__25 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 926
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public FenceSelfTest <>4__this; // 0x20
	public Vector3 ground; // 0x28
	public Vector3 toWall; // 0x34
	private FenceSelfTest.<>c__DisplayClass25_0 <>8__1; // 0x40
	public Action<float> rise; // 0x48
	private float <y0>5__2; // 0x50
	private Vector3 <side>5__3; // 0x54
	private int <i>5__4; // 0x60
	private Transform <hand>5__5; // 0x68
	private float <sx>5__6; // 0x70
	private float <d>5__7; // 0x74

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
		long lVar1;
		bool bVar2;
		System_Collections_IEnumerator_o *pSVar3;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *method_00;
		MethodInfo *method_01;
		MethodInfo *in_x3;
		int iVar4;
		uint uVar5;
		UnityEngine_Vector3_StaticFields *pUVar6;
		System_Action_float__o *pSVar7;
		Wardraft_Dev_FenceSelfTest_o *__this_00;
		UnityEngine_Rigidbody_o *__this_01;
		UnityEngine_Transform_o *pUVar8;
		Wardraft_Dev_FenceSelfTest___c__DisplayClass25_0_o **ppWVar9;
		GorillaLocomotion_Player_o *player;
		UnityEngine_Transform_o **ppUVar10;
		Wardraft_Dev_FenceSelfTest___c__DisplayClass25_0_o *pWVar11;
		UnityEngine_Transform_o *y;
		System_Action_o *pSVar12;
		undefined4 uVar13;
		undefined8 in_d1;
		undefined4 uVar14;
		undefined4 uVar15;
		float fVar16;
		undefined4 uVar17;
		undefined8 in_d2;
		undefined4 uVar18;
		undefined4 uVar19;
		float fVar20;
		float fVar21;
		undefined4 uVar22;
		undefined4 uVar23;
		undefined4 uVar24;
		undefined4 uVar25;
		undefined4 uVar26;
		undefined4 uVar27;
		undefined4 uVar28;
		undefined4 uVar29;
		float fVar30;
		undefined4 uVar31;
		undefined4 uVar32;
		undefined4 uVar33;
		float fVar34;
		undefined4 uVar35;
		undefined4 uVar36;
		undefined4 uVar37;
		undefined4 uVar38;
		undefined4 uVar39;
		undefined4 uVar40;
		undefined4 uVar41;
		float fVar42;
		undefined4 uVar43;
		undefined4 uVar44;
		UnityEngine_Vector3_o targetOffset;
		UnityEngine_Vector3_o UVar45;
		UnityEngine_Vector3_o targetOffset_00;
		UnityEngine_Vector3_o value;
		UnityEngine_Vector3_o UVar46;

		uVar15 = (undefined4)((ulong)in_d1 >> 0x20);
		uVar18 = (undefined4)((ulong)in_d2 >> 0x20);
		if (8 < (uint)this.__1__state) {
			return false;
		}
		__this_00 = this.__4__this;
		switch(this.__1__state) {
		case 0:
			this.__1__state = -1;
			pWVar11 =  func_0x02600c80(Wardraft_Dev_FenceSelfTest_<>c__DisplayClass25_0_TypeInfo);
			System_Object.ctor(pWVar11);
			ppWVar9 = &this.__8__1;
			*ppWVar9 = pWVar11;
			func_0x026009b8(ppWVar9,pWVar11);
			if (*ppWVar9 == null) goto code_r0x029325d8;
			(*ppWVar9).__4__this = this.__4__this;
			func_0x026009b8();
			uVar33 = (this.ground).x;
			uVar35 = (this.ground).y;
			fVar34 = (this.ground).z;
			method_00 = extraout_x1_00;
			if (__this_00 == null) goto code_r0x029325d8;
			pUVar6 = UnityEngine_Vector3_TypeInfo.static_fields;
			uVar13 = (pUVar6.upVector).x;
			uVar14 = (pUVar6.upVector).y;
			fVar16 = (pUVar6.upVector).z;
			UVar46.y = (float)uVar35 + (float)uVar14 * 0.6;
			UVar46.x = (float)uVar33 + (float)uVar13 * 0.6;
			Wardraft_Dev_FenceSelfTest.HandsHome(__this_00,method_00);
			player = __this_00.loco;
			fVar42 = (float)func_0x05699b90((this.toWall).x,(this.toWall).z);
			if ((Wardraft_Player_LocomotionTeleport_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			UVar46.z = fVar34 + fVar16 * 0.6;
			Wardraft_Player_LocomotionTeleport.TeleportHead(player,UVar46,fVar42 * 57.29578);
			if (__this_00.rb == null) goto code_r0x029325d8;
			bVar2 = UnityEngine_Rigidbody.get_isKinematic(__this_00.rb);
			if (!bVar2) {
				__this_01 = __this_00.rb;
				if (__this_01 == null) goto code_r0x029325d8;
				UnityEngine_Rigidbody.set_velocity(__this_01,UnityEngine_Vector3.zeroVector);
			}
			this._i_5__4 = 0;
			goto code_r0x02931e18;
		case 1:
			iVar4 = this._i_5__4;
			this.__1__state = -1;
			if (iVar4 < 0x15) {
		code_r0x02931e08:
				this._i_5__4 = iVar4 + 1;
				if (iVar4 + 1 < 200) {
		code_r0x02931e18:
					this.__2__current = 0x0;
					func_0x026009b8(&this.__2__current,0);
					this.__1__state = 1;
					return true;
				}
			}
			else {
				if ((__this_00 == null) || (__this_00.rb == null)) goto code_r0x029325d8;
				UVar46 = UnityEngine_Rigidbody.get_velocity(__this_00.rb);
				if (0.02 <= ABS(UVar46.y)) {
					iVar4 = this._i_5__4;
					goto code_r0x02931e08;
				}
			}
			this._i_5__4 = 0;
			break;
		case 2:
			this.__1__state = -1;
			iVar4 = this._i_5__4 + 1;
			this._i_5__4 = iVar4;
			if (9 < iVar4) {
				if ((__this_00 == null) || (__this_00.head == null)) goto code_r0x029325d8;
				UVar46 = UnityEngine_Transform.get_position(__this_00.head);
				fVar34 = UVar46.y;
				this._y0_5__2 = fVar34;
				if (this.__8__1 == null) goto code_r0x029325d8;
				this.__8__1.best = fVar34;
				fVar34 = (this.toWall).y;
				fVar42 = (this.toWall).z;
				fVar21 = (this.toWall).x;
				uVar5 = 0;
				pUVar6 = UnityEngine_Vector3_TypeInfo.static_fields;
				fVar16 = (pUVar6.upVector).y;
				fVar20 = (pUVar6.upVector).z;
				fVar30 = (pUVar6.upVector).x;
				this._i_5__4 = 0;
				(this._side_5__3).x = fVar16 * fVar42 - fVar20 * fVar34;
				(this._side_5__3).y = fVar20 * fVar21 - fVar30 * fVar42;
				(this._side_5__3).z = fVar30 * fVar34 - fVar16 * fVar21;
				goto code_r0x02932294;
			}
			break;
		case 3:
			this.__1__state = -1;
			this._d_5__7 = 0.15;
		code_r0x02931f30:
			if (__this_00 == null) goto code_r0x029325d8;
			pUVar8 = this._hand_5__5;
			y = __this_00.right;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
			}
			bVar2 = UnityEngine_Object.op_Equality(pUVar8,y);
			if (__this_00.loco == null) goto code_r0x029325d8;
			lVar1 = 0xf8;
			if (bVar2) {
				lVar1 = 0xf9;
			}
			if (*(char *)((long)&__this_00.loco.klass + lVar1) == '\0') {
				if (__this_00.head == null) goto code_r0x029325d8;
				pUVar8 = this._hand_5__5;
				UVar46 = UnityEngine_Transform.get_position(__this_00.head);
				uVar37 = (this._side_5__3).x;
				uVar39 = (this._side_5__3).y;
				fVar42 = (this._side_5__3).z;
				fVar34 = this._sx_5__6;
				if (pUVar8 == null) goto code_r0x029325d8;
				fVar16 = this._d_5__7;
				uVar25 = (this.toWall).x;
				uVar29 = (this.toWall).y;
				pUVar6 = UnityEngine_Vector3_TypeInfo.static_fields;
				uVar17 = (pUVar6.downVector).x;
				uVar19 = (pUVar6.downVector).y;
				UVar45.x = UVar46.x + (float)uVar37 * fVar34 + (float)uVar17 * 0.05 + (float)uVar25 * fVar16;
				UVar45.z = UVar46.z + fVar42 * fVar34 + (pUVar6.downVector).z * 0.05 + fVar16 * (this.toWall).z;
				UVar45.y = UVar46.y + (float)uVar39 * fVar34 + (float)uVar19 * 0.05 + (float)uVar29 * fVar16;
				UnityEngine_Transform.set_position(pUVar8,UVar45);
				this.__2__current = 0x0;
				func_0x026009b8(&this.__2__current,0);
				iVar4 = 4;
				goto code_r0x0293257c;
			}
			goto code_r0x02931f80;
		case 4:
			fVar34 = this._d_5__7 + 0.012;
			this.__1__state = -1;
			this._d_5__7 = fVar34;
			if (fVar34 < 1.3) goto code_r0x02931f30;
		code_r0x02931f80:
			pUVar8 = this._hand_5__5;
			if (pUVar8 == null) {
		code_r0x029325d8:
				ThrowNullReferenceException();
			}
			UVar46 = UnityEngine_Transform.get_position(pUVar8);
			if ((__this_00 == null) || (__this_00.head == null)) goto code_r0x029325d8;
			UVar45 = UnityEngine_Transform.get_position(__this_00.head);
			uVar40 = (this.toWall).x;
			uVar43 = (this.toWall).y;
			fVar34 = (this.toWall).z;
			pWVar11 = this.__8__1;
			if (pWVar11 == null) goto code_r0x029325d8;
			pUVar6 = UnityEngine_Vector3_TypeInfo.static_fields;
			uVar22 = (pUVar6.downVector).x;
			uVar26 = (pUVar6.downVector).y;
			fVar42 = (pUVar6.downVector).z;
			pSVar12 = pWVar11.__9__0;
			targetOffset.x = (UVar46.x - UVar45.x) + (float)uVar40 * 0.1 + (float)uVar22 * 0.35;
			targetOffset.y = (UVar46.y - UVar45.y) + (float)uVar43 * 0.1 + (float)uVar26 * 0.35;
			if (pSVar12 == null) {
				pSVar12 = func_0x02600c80(System_Action_TypeInfo);
				in_x3 = 0x0;
				System_Action.ctor(pSVar12,pWVar11, (longlong)Method_Wardraft_Dev_FenceSelfTest_<>c__DisplayClass25_0_<Climb>b__0__);
				pWVar11.__9__0 = pSVar12;
				func_0x026009b8(&pWVar11.__9__0,pSVar12);
			}
			targetOffset.z = (UVar46.z - UVar45.z) + fVar34 * 0.1 + fVar42 * 0.35;
			pSVar3 = Wardraft_Dev_FenceSelfTest.MoveHand(__this_00,pUVar8,targetOffset,0.3,pSVar12,in_x3);
			this.__2__current = pSVar3;
			func_0x026009b8(&this.__2__current,pSVar3);
			iVar4 = 5;
			goto code_r0x0293257c;
		case 5:
			pUVar8 = this._hand_5__5;
			this.__1__state = -1;
			if (pUVar8 == null) goto code_r0x029325d8;
			UVar46 = UnityEngine_Transform.get_position(pUVar8);
			if ((__this_00 == null) || (__this_00.head == null)) goto code_r0x029325d8;
			UVar45 = UnityEngine_Transform.get_position(__this_00.head);
			uVar41 = (this.toWall).x;
			uVar44 = (this.toWall).y;
			fVar34 = (this.toWall).z;
			pWVar11 = this.__8__1;
			if (pWVar11 == null) goto code_r0x029325d8;
			pUVar6 = UnityEngine_Vector3_TypeInfo.static_fields;
			uVar23 = (pUVar6.upVector).x;
			uVar27 = (pUVar6.upVector).y;
			fVar42 = (pUVar6.upVector).z;
			pSVar12 = pWVar11.__9__1;
			targetOffset_00.x = (UVar46.x - UVar45.x) + (float)uVar41 * -0.15 + (float)uVar23 * 0.3;
			targetOffset_00.y = (UVar46.y - UVar45.y) + (float)uVar44 * -0.15 + (float)uVar27 * 0.3;
			if (pSVar12 == null) {
				pSVar12 = func_0x02600c80(System_Action_TypeInfo);
				in_x3 = 0x0;
				System_Action.ctor(pSVar12,pWVar11, (longlong)Method_Wardraft_Dev_FenceSelfTest_<>c__DisplayClass25_0_<Climb>b__1__);
				pWVar11.__9__1 = pSVar12;
				func_0x026009b8(&pWVar11.__9__1,pSVar12);
			}
			targetOffset_00.z = (UVar46.z - UVar45.z) + fVar34 * -0.15 + fVar42 * 0.3;
			pSVar3 = Wardraft_Dev_FenceSelfTest.MoveHand(__this_00,pUVar8,targetOffset_00,0.12,pSVar12,in_x3);
			this.__2__current = pSVar3;
			func_0x026009b8(&this.__2__current,pSVar3);
			iVar4 = 6;
			goto code_r0x0293257c;
		case 6:
			this._hand_5__5 = 0x0;
			this.__1__state = -1;
			func_0x026009b8(&this._hand_5__5,0);
			uVar5 = this._i_5__4 + 1;
			this._i_5__4 = uVar5;
			if (3 < (int)uVar5) {
				this._i_5__4 = 0;
		code_r0x02932568:
				this.__2__current = 0x0;
				func_0x026009b8(&this.__2__current,0);
				iVar4 = 7;
				goto code_r0x0293257c;
			}
			if (__this_00 == null) goto code_r0x029325d8;
		code_r0x02932294:
			lVar1 = 0x40;
			if ((uVar5 & 1) != 0) {
				lVar1 = 0x38;
			}
			ppUVar10 = &this._hand_5__5;
			*ppUVar10 = *(UnityEngine_Transform_o **)((long)&__this_00.klass + lVar1);
			func_0x026009b8(ppUVar10);
			this._sx_5__6 = *(float *)(&UNK_01156738 /* constant table: float[] {-0.22, 0.22, 0.02, -0.02} or int[] {-1100920914, 1046562734, 1017370378, -1130113270} */ + (ulong)((this._i_5__4 & 1U) == 0) * 4);
			if (__this_00.head != null) {
				pUVar8 = *ppUVar10;
				UVar46 = UnityEngine_Transform.get_position(__this_00.head);
				uVar36 = (this._side_5__3).x;
				uVar38 = (this._side_5__3).y;
				fVar42 = (this._side_5__3).z;
				fVar34 = this._sx_5__6;
				if (pUVar8 == null) goto code_r0x029325d8;
				uVar24 = (this.toWall).x;
				uVar28 = (this.toWall).y;
				pUVar6 = UnityEngine_Vector3_TypeInfo.static_fields;
				uVar31 = (pUVar6.downVector).x;
				uVar32 = (pUVar6.downVector).y;
				value.x = UVar46.x + (float)uVar36 * fVar34 + (float)uVar31 * 0.05 + (float)uVar24 * 0.15;
				value.z = UVar46.z + fVar42 * fVar34 + (pUVar6.downVector).z * 0.05 + (this.toWall).z * 0.15;
				value.y = UVar46.y + (float)uVar38 * fVar34 + (float)uVar32 * 0.05 + (float)uVar28 * 0.15;
				UnityEngine_Transform.set_position(pUVar8,value);
				this.__2__current = 0x0;
				func_0x026009b8(&this.__2__current,0);
				iVar4 = 3;
				goto code_r0x0293257c;
			}
			goto code_r0x029325d8;
		case 7:
			pWVar11 = this.__8__1;
			this.__1__state = -1;
			if (((pWVar11 == null) || (__this_00 == null)) || (__this_00.head == null)) goto code_r0x029325d8;
			fVar34 = pWVar11.best;
			UVar46 = UnityEngine_Transform.get_position(__this_00.head);
			if (fVar34 <= UVar46.y) {
				fVar34 = UVar46.y;
			}
			pWVar11.best = fVar34;
			iVar4 = this._i_5__4 + 1;
			this._i_5__4 = iVar4;
			if (iVar4 < 6) goto code_r0x02932568;
			Wardraft_Dev_FenceSelfTest.HandsHome(__this_00,method_01);
			this._i_5__4 = 0;
			goto code_r0x02932444;
		case 8:
			this.__1__state = -1;
			iVar4 = this._i_5__4 + 1;
			this._i_5__4 = iVar4;
			if (0x27 < iVar4) {
				if ((this.__8__1 != null) && (pSVar7 = this.rise, pSVar7 != null)) {
					(*(code *)pSVar7.invoke_impl) (this.__8__1.best - this._y0_5__2,pSVar7.method_code,pSVar7.method);
					return false;
				}
				goto code_r0x029325d8;
			}
		code_r0x02932444:
			this.__2__current = 0x0;
			func_0x026009b8(&this.__2__current,0);
			iVar4 = 8;
			goto code_r0x0293257c;
		}
		this.__2__current = 0x0;
		func_0x026009b8(&this.__2__current,0);
		iVar4 = 2;
		code_r0x0293257c:
		this.__1__state = iVar4;
		return true;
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_FenceSelfTest_<Climb>d__25_System_Collections_IEnumerator_Reset__);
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
private sealed class FenceSelfTest.<FenceLooks>d__22 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 927
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public MapDefinition map; // 0x20
	private FenceSelfTest.<>c__DisplayClass22_0 <>8__1; // 0x28
	public float top; // 0x60
	public FenceSelfTest <>4__this; // 0x68
	private PlayableArea <A>5__2; // 0x70
	private MeshRenderer <fence>5__3; // 0x90
	private List<GameObject> <wireBays>5__4; // 0x98
	private List<GameObject> <arms>5__5; // 0xA0
	private GameObject <go>5__6; // 0xA8
	private Vector3 <eyeL>5__7; // 0xB0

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
		MethodInfo *pMVar2;
		bool bVar3;
		int iVar4;
		Wardraft_Maps_MapDefinition_o *pWVar5;
		System_Object_array *pSVar6;
		System_Func_MeshRenderer__bool__o **ppSVar7;
		UnityEngine_MeshRenderer_o *pUVar8;
		System_Func_Transform__bool__o **ppSVar9;
		System_Collections_Generic_IEnumerable_TSource__o *pSVar10;
		System_Func_Transform__GameObject__o **ppSVar11;
		System_Collections_Generic_IEnumerable_TResult__o *pSVar12;
		System_Collections_Generic_List_GameObject__o *pSVar13;
		UnityEngine_GameObject_o *pUVar14;
		UnityEngine_Camera_o *pUVar15;
		UnityEngine_RenderTexture_o *pUVar16;
		UnityEngine_RenderTexture_o **ppUVar17;
		UnityEngine_Texture2D_o *__this_00;
		UnityEngine_Transform_o *pUVar18;
		UnityEngine_Transform_o *pUVar19;
		UnityEngine_Color_array *pUVar20;
		UnityEngine_MaterialPropertyBlock_o *__this_01;
		undefined8 *puVar21;
		long *plVar22;
		System_Collections_Generic_List_object__o *__this_02;
		System_Array_o *array;
		undefined8 uVar23;
		UnityEngine_Vector2Int_o c;
		Il2CppObject *arg0;
		Il2CppObject *arg1;
		System_String_o *pSVar24;
		System_String_o **ppSVar25;
		MethodInfo *extraout_x1;
		Il2CppObject *arg2;
		MethodInfo *in_x4;
		long lVar26;
		ulong uVar27;
		ulong uVar28;
		int *piVar29;
		Wardraft_Maps_MapDefinition_o **ppWVar30;
		UnityEngine_GameObject_o **ppUVar31;
		System_Func_MeshRenderer__bool__o *__this_03;
		System_Func_Transform__bool__o *pSVar32;
		System_Func_Transform__GameObject__o *pSVar33;
		Wardraft_Dev_FenceSelfTest___c__DisplayClass22_0_o *pWVar34;
		UnityEngine_Color_array **ppUVar35;
		Wardraft_Dev_FenceSelfTest___c_o *pWVar36;
		UnityEngine_Texture2D_o **ppUVar37;
		UnityEngine_Camera_o *pUVar38;
		Wardraft_Dev_FenceSelfTest_o *__this_04;
		UnityEngine_Color_array *a;
		float fVar39;
		double dVar40;
		float fVar41;
		float fVar43;
		float fVar44;
		float fVar45;
		double dVar46;
		float fVar47;
		float fVar48;
		UnityEngine_Vector3_o value;
		UnityEngine_Color_o value_00;
		UnityEngine_Quaternion_o UVar49;
		float fStack_b0;
		float fStack_ac;
		float fStack_a8;
		undefined4 uStack_a4;
		float fVar42;

		if (this.__1__state == 1) {
			this.__1__state = -1;
			__this_04 = this.__4__this;
			pWVar34 = &this.__8__1;
			if ((Wardraft_Dev_FenceSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Dev_FenceSelfTest_TypeInfo,method);
			}
			pUVar20 =  Wardraft_Dev_FenceSelfTest.<FenceLooks>g__Shot_22_5(pWVar34);
			ppUVar35 = &(this.__8__1).full;
			*ppUVar35 = pUVar20;
			func_0x026009b8(ppUVar35,pUVar20);
			if (this._fence_5__3 != null) {
				UnityEngine_Renderer.set_enabled(this._fence_5__3,false);
				pUVar20 =  Wardraft_Dev_FenceSelfTest.<FenceLooks>g__Shot_22_5(pWVar34);
				ppUVar35 = &(this.__8__1).noFence;
				*ppUVar35 = pUVar20;
				func_0x026009b8(ppUVar35,pUVar20);
				if (this._fence_5__3 != null) {
					UnityEngine_Renderer.set_enabled(this._fence_5__3,true);
					__this_01 =  func_0x02600c80(UnityEngine_MaterialPropertyBlock_TypeInfo);
					UnityEngine_MaterialPropertyBlock.ctor(__this_01);
					if (__this_01 != null) {
						UnityEngine_MaterialPropertyBlock.SetFloat(__this_01,"_Cutoff",-1.0);
						UnityEngine_MaterialPropertyBlock.SetFloat(__this_01,"_FarGain",1000.0);
						UnityEngine_MaterialPropertyBlock.SetFloat(__this_01,"_FarMax",1.0);
						if (this._fence_5__3 != null) {
							UnityEngine_Renderer.SetPropertyBlock(this._fence_5__3,__this_01,0);
							pUVar20 =  Wardraft_Dev_FenceSelfTest.<FenceLooks>g__Shot_22_5(pWVar34);
							ppUVar35 = &(this.__8__1).solid;
							*ppUVar35 = pUVar20;
							func_0x026009b8(ppUVar35);
							if (this._fence_5__3 != null) {
								arg2 = 0x0;
								UnityEngine_Renderer.SetPropertyBlock(this._fence_5__3, 0x0,0);
								pSVar10 = System_Linq_Enumerable.Concat<object>( this._wireBays_5__4,  this._arms_5__5,  Method_System_Linq_Enumerable_Concat<GameObject>__);
								if (pSVar10 != null) {
									lVar26 = *(long *)pSVar10;
									uVar28 = (ulong)*(ushort *)(lVar26 + 0x12e);
									if (uVar28 != 0) {
										piVar29 = (int *)(*(long *)(lVar26 + 0xb0) + 8);
										do {
											if (*(System_Collections_Generic_IEnumerable_GameObject__c **)(piVar29 + -2) == System_Collections_Generic_IEnumerable<GameObject>_TypeInfo) {
												puVar21 = (undefined8 *)(lVar26 + (long)*piVar29 * 0x10 + 0x138);
												goto LAB_0293315c;
											}
											uVar28 = uVar28 - 1;
											piVar29 = piVar29 + 4;
										} while (uVar28 != 0);
									}
									puVar21 = (undefined8 *) func_0x025e35b8(pSVar10, System_Collections_Generic_IEnumerable<GameObject>_TypeInfo,0);
		LAB_0293315c:
									plVar22 = (long *)(*(code *)*puVar21)(pSVar10,puVar21[1]);
									do {
										lVar26 = *plVar22;
										uVar28 = (ulong)*(ushort *)(lVar26 + 0x12e);
										if (uVar28 != 0) {
											piVar29 = (int *)(*(long *)(lVar26 + 0xb0) + 8);
											do {
												if (*(System_Collections_IEnumerator_c **)(piVar29 + -2) == System_Collections_IEnumerator_TypeInfo) {
													puVar21 = (undefined8 *)(lVar26 + (long)*piVar29 * 0x10 + 0x138);
													goto LAB_029331cc;
												}
												uVar28 = uVar28 - 1;
												piVar29 = piVar29 + 4;
											} while (uVar28 != 0);
										}
										puVar21 = (undefined8 *) func_0x025e35b8(plVar22,System_Collections_IEnumerator_TypeInfo,0);
		LAB_029331cc:
										uVar28 = (*(code *)*puVar21)(plVar22,puVar21[1]);
										if ((uVar28 & 1) == 0) {
											if (plVar22 == (long *)0x0) goto LAB_029332b4;
											lVar26 = *plVar22;
											uVar28 = (ulong)*(ushort *)(lVar26 + 0x12e);
											if (uVar28 == 0) goto LAB_0293328c;
											piVar29 = (int *)(*(long *)(lVar26 + 0xb0) + 8);
											goto LAB_02933274;
										}
										lVar26 = *plVar22;
										uVar28 = (ulong)*(ushort *)(lVar26 + 0x12e);
										if (uVar28 != 0) {
											piVar29 = (int *)(*(long *)(lVar26 + 0xb0) + 8);
											do {
												if (*(System_Collections_Generic_IEnumerator_GameObject__c **)(piVar29 + -2) == System_Collections_Generic_IEnumerator<GameObject>_TypeInfo) {
													puVar21 = (undefined8 *)(lVar26 + (long)*piVar29 * 0x10 + 0x138);
													goto LAB_02933228;
												}
												uVar28 = uVar28 - 1;
												piVar29 = piVar29 + 4;
											} while (uVar28 != 0);
										}
										puVar21 = (undefined8 *) func_0x025e35b8(plVar22, System_Collections_Generic_IEnumerator<GameObject>_TypeInfo,0);
		LAB_02933228:
										pUVar14 = (*(code *)*puVar21)(plVar22,puVar21[1]);
										UnityEngine_GameObject.SetActive(pUVar14,false);
									} while( true );
								}
							}
						}
					}
				}
			}
		}
		else {
			if (this.__1__state != 0) {
				return false;
			}
			ppWVar30 = &(this.__8__1).map;
			*ppWVar30 = this.map;
			this.__1__state = -1;
			func_0x026009b8(ppWVar30);
			pWVar5 = *ppWVar30;
			if (pWVar5 != null) {
				fVar44 = (pWVar5.area).ceiling;
				fVar47 = (pWVar5.area).tolerance;
				uVar23 = *(undefined8 *)&(pWVar5.area).size.y;
				fVar48 = (pWVar5.area).center.x;
				fVar45 = (pWVar5.area).center.y;
				*(undefined8 *)&(this._A_5__2).center.z = *(undefined8 *)&(pWVar5.area).center.z;
				(this._A_5__2).center.x = fVar48;
				(this._A_5__2).center.y = fVar45;
				(this._A_5__2).ceiling = fVar44;
				(this._A_5__2).tolerance = fVar47;
				*(undefined8 *)&(this._A_5__2).size.y = uVar23;
				pSVar6 = UnityEngine_Component.GetComponentsInChildren<object>(pWVar5,true,  Method_UnityEngine_Component_GetComponentsInChildren<MeshRenderer>__);
				if ((Wardraft_Dev_FenceSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Dev_FenceSelfTest_<>c_TypeInfo);
				}
				__this_03 = Wardraft_Dev_FenceSelfTest_<>c.__9__22_0;
				if (__this_03 == null) {
					if ((Wardraft_Dev_FenceSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(Wardraft_Dev_FenceSelfTest_<>c_TypeInfo);
					}
					pWVar36 = Wardraft_Dev_FenceSelfTest_<>c.__9;
					__this_03 =  func_0x02600c80(System_Func<MeshRenderer,_bool>_TypeInfo);
					System_Func<object,_bool>.ctor(__this_03,pWVar36, (longlong)Method_Wardraft_Dev_FenceSelfTest_<>c_<FenceLooks>b__22_0__, 0x0);
					ppSVar7 = &Wardraft_Dev_FenceSelfTest_<>c.__9__22_0;
					*ppSVar7 = __this_03;
					func_0x026009b8(ppSVar7,__this_03);
				}
				pUVar8 =  System_Linq_Enumerable.First<object>(pSVar6, __this_03, Method_System_Linq_Enumerable_First<MeshRenderer>__);
				this._fence_5__3 = pUVar8;
				func_0x026009b8(&this._fence_5__3,pUVar8);
				pWVar5 = (this.__8__1).map;
				if (pWVar5 != null) {
					pSVar6 = UnityEngine_Component.GetComponentsInChildren<object>(pWVar5,true,  Method_UnityEngine_Component_GetComponentsInChildren<Transform>__);
					if ((Wardraft_Dev_FenceSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(Wardraft_Dev_FenceSelfTest_<>c_TypeInfo);
					}
					pSVar32 = Wardraft_Dev_FenceSelfTest_<>c.__9__22_1;
					if (pSVar32 == null) {
						if ((Wardraft_Dev_FenceSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(Wardraft_Dev_FenceSelfTest_<>c_TypeInfo);
						}
						pWVar36 = Wardraft_Dev_FenceSelfTest_<>c.__9;
						pSVar32 =  func_0x02600c80(System_Func<Transform,_bool>_TypeInfo);
						System_Func<object,_bool>.ctor(pSVar32,pWVar36, (longlong)Method_Wardraft_Dev_FenceSelfTest_<>c_<FenceLooks>b__22_1__, 0x0);
						ppSVar9 = &Wardraft_Dev_FenceSelfTest_<>c.__9__22_1;
						*ppSVar9 = pSVar32;
						func_0x026009b8(ppSVar9,pSVar32);
					}
					pSVar10 = System_Linq_Enumerable.Where<object>(pSVar6, pSVar32, Method_System_Linq_Enumerable_Where<Transform>__);
					if ((Wardraft_Dev_FenceSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(Wardraft_Dev_FenceSelfTest_<>c_TypeInfo);
					}
					pSVar33 = Wardraft_Dev_FenceSelfTest_<>c.__9__22_2;
					if (pSVar33 == null) {
						if ((Wardraft_Dev_FenceSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(Wardraft_Dev_FenceSelfTest_<>c_TypeInfo);
						}
						pWVar36 = Wardraft_Dev_FenceSelfTest_<>c.__9;
						pSVar33 =  func_0x02600c80(System_Func<Transform,_GameObject>_TypeInfo);
						System_Func<object,_object>.ctor(pSVar33,pWVar36, (longlong)Method_Wardraft_Dev_FenceSelfTest_<>c_<FenceLooks>b__22_2__, 0x0);
						ppSVar11 = &Wardraft_Dev_FenceSelfTest_<>c.__9__22_2;
						*ppSVar11 = pSVar33;
						func_0x026009b8(ppSVar11,pSVar33);
					}
					pSVar12 = System_Linq_Enumerable.Select<object,_object>(pSVar10,pSVar33,  Method_System_Linq_Enumerable_Select<Transform,_GameObject>__);
					pSVar13 =  System_Linq_Enumerable.ToList<object>(pSVar12,  Method_System_Linq_Enumerable_ToList<GameObject>__);
					this._wireBays_5__4 = pSVar13;
					func_0x026009b8(&this._wireBays_5__4,pSVar13);
					pWVar5 = (this.__8__1).map;
					if (pWVar5 != null) {
						pSVar6 = UnityEngine_Component.GetComponentsInChildren<object>(pWVar5,true,  Method_UnityEngine_Component_GetComponentsInChildren<Transform>__);
						if ((Wardraft_Dev_FenceSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(Wardraft_Dev_FenceSelfTest_<>c_TypeInfo);
						}
						pSVar32 = Wardraft_Dev_FenceSelfTest_<>c.__9__22_3;
						if (pSVar32 == null) {
							if ((Wardraft_Dev_FenceSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c(Wardraft_Dev_FenceSelfTest_<>c_TypeInfo);
							}
							pWVar36 = Wardraft_Dev_FenceSelfTest_<>c.__9;
							pSVar32 =  func_0x02600c80(System_Func<Transform,_bool>_TypeInfo);
							System_Func<object,_bool>.ctor(pSVar32,pWVar36, (longlong)Method_Wardraft_Dev_FenceSelfTest_<>c_<FenceLooks>b__22_3__, 0x0);
							ppSVar9 = &Wardraft_Dev_FenceSelfTest_<>c.__9__22_3;
							*ppSVar9 = pSVar32;
							func_0x026009b8(ppSVar9,pSVar32);
						}
						pSVar10 = System_Linq_Enumerable.Where<object>(pSVar6, pSVar32,  Method_System_Linq_Enumerable_Where<Transform>__);
						if ((Wardraft_Dev_FenceSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(Wardraft_Dev_FenceSelfTest_<>c_TypeInfo);
						}
						pSVar33 = Wardraft_Dev_FenceSelfTest_<>c.__9__22_4;
						if (pSVar33 == null) {
							if ((Wardraft_Dev_FenceSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c(Wardraft_Dev_FenceSelfTest_<>c_TypeInfo);
							}
							pWVar36 = Wardraft_Dev_FenceSelfTest_<>c.__9;
							pSVar33 =  func_0x02600c80(System_Func<Transform,_GameObject>_TypeInfo);
							System_Func<object,_object>.ctor(pSVar33,pWVar36, (longlong)Method_Wardraft_Dev_FenceSelfTest_<>c_<FenceLooks>b__22_4__, 0x0);
							ppSVar11 = &Wardraft_Dev_FenceSelfTest_<>c.__9__22_4;
							*ppSVar11 = pSVar33;
							func_0x026009b8(ppSVar11,pSVar33);
						}
						pSVar12 = System_Linq_Enumerable.Select<object,_object>(pSVar10,pSVar33,  Method_System_Linq_Enumerable_Select<Transform,_GameObject>__);
						pSVar13 =  System_Linq_Enumerable.ToList<object>(pSVar12,  Method_System_Linq_Enumerable_ToList<GameObject>__);
						this._arms_5__5 = pSVar13;
						func_0x026009b8();
						pUVar14 = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
						UnityEngine_GameObject.ctor(pUVar14,"FenceLookCam");
						ppUVar31 = &this._go_5__6;
						*ppUVar31 = pUVar14;
						func_0x026009b8(ppUVar31,pUVar14);
						if (*ppUVar31 != null) {
							pWVar34 = &this.__8__1;
							pUVar15 =  UnityEngine_GameObject.AddComponent<object>(*ppUVar31,  Method_UnityEngine_GameObject_AddComponent<Camera>__);
							pWVar34.cam = pUVar15;
							func_0x026009b8(pWVar34,pUVar15);
							if (pWVar34.cam != null) {
								UnityEngine_Behaviour.set_enabled(pWVar34.cam,false);
								if (pWVar34.cam != null) {
									UnityEngine_Camera.set_stereoTargetEye(pWVar34.cam,0);
									if (pWVar34.cam != null) {
										UnityEngine_Camera.set_fieldOfView(pWVar34.cam,90.0);
										if (pWVar34.cam != null) {
											UnityEngine_Camera.set_nearClipPlane(pWVar34.cam,0.05);
											if (pWVar34.cam != null) {
												UnityEngine_Camera.set_farClipPlane(pWVar34.cam,130.0);
												pUVar15 = UnityEngine_Camera.get_main();
												if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
													func_0x02600b6c(UnityEngine_Object_TypeInfo);
												}
												bVar3 = UnityEngine_Object.op_Inequality(pUVar15,null);
												if (bVar3) {
													if (pUVar15 == null) goto LAB_02933990;
													pUVar38 = pWVar34.cam;
													iVar4 = UnityEngine_Camera.get_clearFlags(pUVar15);
													if (pUVar38 == null) goto LAB_02933990;
													UnityEngine_Camera.set_clearFlags(pUVar38,iVar4);
													pUVar38 = pWVar34.cam;
													value_00 = UnityEngine_Camera.get_backgroundColor(pUVar15);
													if (pUVar38 == null) goto LAB_02933990;
													UnityEngine_Camera.set_backgroundColor(pUVar38,value_00);
													pUVar38 = pWVar34.cam;
													iVar4 = UnityEngine_Camera.get_cullingMask(pUVar15);
													if (pUVar38 == null) goto LAB_02933990;
													UnityEngine_Camera.set_cullingMask(pUVar38,iVar4);
												}
												pUVar16 =  func_0x02600c80(UnityEngine_RenderTexture_TypeInfo);
												UnityEngine_RenderTexture.ctor(pUVar16,0x640,900,0x18);
												if (pUVar16 != null) {
													UnityEngine_RenderTexture.set_antiAliasing(pUVar16,4);
													ppUVar17 = &(this.__8__1).rt;
													*ppUVar17 = pUVar16;
													func_0x026009b8(ppUVar17,pUVar16);
													__this_00 =  func_0x02600c80(UnityEngine_Texture2D_TypeInfo);
													UnityEngine_Texture2D.ctor(__this_00,0x640,900,3,false);
													ppUVar37 = &(this.__8__1).tex;
													*ppUVar37 = __this_00;
													func_0x026009b8(ppUVar37,__this_00);
													pUVar14 = this._go_5__6;
													(this._eyeL_5__7).x = (this._A_5__2).size.x * 0.5 + -8.0;
													(this._eyeL_5__7).y = 1.7;
													(this._eyeL_5__7).z = -45.0;
													if (pUVar14 != null) {
														pUVar18 = UnityEngine_GameObject.get_transform(pUVar14);
														if (((*ppWVar30 != null) && (pUVar19 = UnityEngine_Component.get_transform(*ppWVar30), pUVar19 != null)) && (value = UnityEngine_Transform.TransformPoint(pUVar19,(this._eyeL_5__7).x, (this._eyeL_5__7).y,(this._eyeL_5__7).z), pUVar18 != null)) {
															UnityEngine_Transform.set_position(pUVar18,value);
															if (*ppUVar31 != null) {
																pUVar18 = UnityEngine_GameObject.get_transform(*ppUVar31);
																if ((*ppWVar30 != null) && (pUVar19 = UnityEngine_Component.get_transform(*ppWVar30), pUVar19 != null)) {
																	UVar49 = UnityEngine_Transform.get_rotation(pUVar19);
																	fVar42 = UVar49.w;
																	fVar39 = UVar49.z;
																	fVar48 = UVar49.y;
																	fVar44 = UVar49.x;
																	UVar49 = UnityEngine_Quaternion.Internal_FromEulerRad((UnityEngine_Vector3_o) ZEXT812(0x3ec49809bd8efa35));
																	fVar43 = UVar49.w;
																	fVar41 = UVar49.z;
																	fVar45 = UVar49.y;
																	fVar47 = UVar49.x;
																	if (pUVar18 != null) {
																		UVar49.w = ((fVar42 * fVar43 - fVar44 * fVar47) - fVar48 * fVar45) - fVar39 * fVar41;
																		UVar49.z = (fVar44 * fVar45 + fVar42 * fVar41 + fVar39 * fVar43) - fVar48 * fVar47;
																		UVar49.y = (fVar39 * fVar47 + fVar42 * fVar45 + fVar48 * fVar43) - fVar44 * fVar41;
																		UVar49.x = (fVar48 * fVar41 + fVar42 * fVar47 + fVar44 * fVar43) - fVar39 * fVar45;
																		UnityEngine_Transform.set_rotation(pUVar18,UVar49);
																		this.__2__current = 0x0;
																		func_0x026009b8(&this.__2__current,0);
																		this.__1__state = 1;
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
		}
		goto LAB_02933990;
		while( true ) {
			uVar28 = uVar28 - 1;
			piVar29 = piVar29 + 4;
			if (uVar28 == 0) break;
		LAB_02933274:
			if (*(System_IDisposable_c **)(piVar29 + -2) == System_IDisposable_TypeInfo) {
				puVar21 = (undefined8 *)(lVar26 + (long)*piVar29 * 0x10 + 0x138);
				goto LAB_029332a8;
			}
		}
		LAB_0293328c:
		puVar21 = (undefined8 *)func_0x025e35b8(plVar22,System_IDisposable_TypeInfo,0);
		LAB_029332a8:
		(*(code *)*puVar21)(plVar22,puVar21[1]);
		LAB_029332b4:
		if ((Wardraft_Dev_FenceSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pUVar20 = Wardraft_Dev_FenceSelfTest.<FenceLooks>g__Shot_22_5(pWVar34);
		pSVar10 = System_Linq_Enumerable.Concat<object>(this._wireBays_5__4, this._arms_5__5, Method_System_Linq_Enumerable_Concat<GameObject>__);
		if (pSVar10 != null) {
			lVar26 = *(long *)pSVar10;
			uVar28 = (ulong)*(ushort *)(lVar26 + 0x12e);
			if (uVar28 != 0) {
				piVar29 = (int *)(*(long *)(lVar26 + 0xb0) + 8);
				do {
					if (*(System_Collections_Generic_IEnumerable_GameObject__c **)(piVar29 + -2) == System_Collections_Generic_IEnumerable<GameObject>_TypeInfo) {
						puVar21 = (undefined8 *)(lVar26 + (long)*piVar29 * 0x10 + 0x138);
						goto LAB_02933348;
					}
					uVar28 = uVar28 - 1;
					piVar29 = piVar29 + 4;
				} while (uVar28 != 0);
			}
			puVar21 = (undefined8 *) func_0x025e35b8(pSVar10,System_Collections_Generic_IEnumerable<GameObject>_TypeInfo,0);
		LAB_02933348:
			plVar22 = (long *)(*(code *)*puVar21)(pSVar10,puVar21[1]);
			do {
				lVar26 = *plVar22;
				uVar28 = (ulong)*(ushort *)(lVar26 + 0x12e);
				if (uVar28 != 0) {
					piVar29 = (int *)(*(long *)(lVar26 + 0xb0) + 8);
					do {
						if (*(System_Collections_IEnumerator_c **)(piVar29 + -2) == System_Collections_IEnumerator_TypeInfo) {
							puVar21 = (undefined8 *)(lVar26 + (long)*piVar29 * 0x10 + 0x138);
							goto LAB_029333b8;
						}
						uVar28 = uVar28 - 1;
						piVar29 = piVar29 + 4;
					} while (uVar28 != 0);
				}
				puVar21 = (undefined8 *)func_0x025e35b8(plVar22,System_Collections_IEnumerator_TypeInfo,0);
		LAB_029333b8:
				uVar28 = (*(code *)*puVar21)(plVar22,puVar21[1]);
				if ((uVar28 & 1) == 0) {
					if (plVar22 == (long *)0x0) goto LAB_029334a0;
					lVar26 = *plVar22;
					uVar28 = (ulong)*(ushort *)(lVar26 + 0x12e);
					if (uVar28 == 0) goto LAB_02933478;
					piVar29 = (int *)(*(long *)(lVar26 + 0xb0) + 8);
					goto LAB_02933460;
				}
				lVar26 = *plVar22;
				uVar28 = (ulong)*(ushort *)(lVar26 + 0x12e);
				if (uVar28 != 0) {
					piVar29 = (int *)(*(long *)(lVar26 + 0xb0) + 8);
					do {
						if (*(System_Collections_Generic_IEnumerator_GameObject__c **)(piVar29 + -2) == System_Collections_Generic_IEnumerator<GameObject>_TypeInfo) {
							puVar21 = (undefined8 *)(lVar26 + (long)*piVar29 * 0x10 + 0x138);
							goto LAB_02933414;
						}
						uVar28 = uVar28 - 1;
						piVar29 = piVar29 + 4;
					} while (uVar28 != 0);
				}
				puVar21 = (undefined8 *) func_0x025e35b8(plVar22,System_Collections_Generic_IEnumerator<GameObject>_TypeInfo, 0);
		LAB_02933414:
				pUVar14 = (*(code *)*puVar21)(plVar22,puVar21[1]);
				UnityEngine_GameObject.SetActive(pUVar14,true);
			} while( true );
		}
		goto LAB_02933990;
		while( true ) {
			uVar28 = uVar28 - 1;
			piVar29 = piVar29 + 4;
			if (uVar28 == 0) break;
		LAB_02933460:
			if (*(System_IDisposable_c **)(piVar29 + -2) == System_IDisposable_TypeInfo) {
				puVar21 = (undefined8 *)(lVar26 + (long)*piVar29 * 0x10 + 0x138);
				goto LAB_02933494;
			}
		}
		LAB_02933478:
		puVar21 = (undefined8 *)func_0x025e35b8(plVar22,System_IDisposable_TypeInfo,0);
		LAB_02933494:
		(*(code *)*puVar21)(plVar22,puVar21[1]);
		LAB_029334a0:
		pUVar15 = (this.__8__1).cam;
		if (pUVar15 != null) {
			UnityEngine_Camera.set_targetTexture(pUVar15,(this.__8__1).rt);
			__this_02 =  func_0x02600c80(System_Collections_Generic_List<string>_TypeInfo);
			System_Collections_Generic_List<object>.ctor(__this_02, Method_System_Collections_Generic_List<string>__ctor__);
			array = func_0x02600adc(float___TypeInfo,4);
			System_Runtime_CompilerServices_RuntimeHelpers.InitializeArray(array, _Field_<PrivateImplementationDetails>_9B3891874E1185127F5463325B3419410E0385144017E79FF2B0DC997D09A132);
			if (array != null) {
				if ((int)*(ulong *)(array + 0x18) < 1) {
					bVar3 = true;
				}
				else {
					uVar28 = 0;
					uVar27 = *(ulong *)(array + 0x18) & 0xffffffff;
					bVar3 = true;
					do {
						fVar47 = (this._eyeL_5__7).z;
						fVar44 = *(float *)(array + uVar28 * 4 + 0x20);
						if ((System_Math_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						dVar46 = (double)(90.0 / fVar44);
						dVar40 = (double)func_0x05699b50(dVar46,&fStack_a8);
						if (0.0 <= 90.0 / fVar44) {
							if (dVar40 == 0.5) {
								dVar40 = 1.0;
								goto LAB_02933644;
							}
							dVar46 = (double)(long)(dVar46 + 0.5);
						}
						else if (dVar40 == -0.5) {
							dVar40 = -1.0;
		LAB_02933644:
							dVar46 = (double)CONCAT44(uStack_a4,fStack_a8);
							if (((long)dVar46 & 1U) != 0) {
								dVar46 = dVar46 + dVar40;
							}
						}
						else {
							dVar46 = (double)(long)(dVar46 + -0.5);
						}
						iVar4 = -0x80000000;
						if (dVar46 != INFINITY) {
							iVar4 = (int)dVar46;
						}
						fVar45 = (this._A_5__2).size.x;
						fVar48 = (this._A_5__2).size.y;
						if (0xb < iVar4) {
							iVar4 = 0xc;
						}
						if (iVar4 < 3) {
							iVar4 = 2;
						}
						if ((Wardraft_Dev_FenceSelfTest_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						fVar48 = fVar48 * 0.5;
						fVar39 = fVar45 / 34.0;
						fVar48 = fVar39 * 0.4 + (fVar39 * (float)(int)((fVar44 + fVar47 + fVar48) / fVar39) - fVar48);
						uVar23 = Wardraft_Dev_FenceSelfTest.<FenceLooks>g__Px_22_6(fVar45 * 0.5 + 0.006,0x40266666,fVar48,pWVar34);
						fVar47 = (float)Wardraft_Dev_FenceSelfTest.<FenceLooks>g__Opacity_22_8(uVar23,iVar4,pWVar34);
						a = (this.__8__1).full;
						c = (UnityEngine_Vector2Int_o) Wardraft_Dev_FenceSelfTest.<FenceLooks>g__Px_22_6((this._A_5__2).size.x * 0.5 + 0.12,this.top + 0.3,fVar48,pWVar34);
						fVar48 = Wardraft_Dev_FenceSelfTest.<FenceLooks>g__Changed_22_9(a,pUVar20,c,iVar4,in_x4);
						fStack_a8 = fVar44;
						arg0 = func_0x02600b74(float_TypeInfo,&fStack_a8);
						fStack_ac = fVar47 * 100.0;
						arg1 = func_0x02600b74(float_TypeInfo,&fStack_ac);
						fStack_b0 = fVar48 * 100.0;
						arg2 = func_0x02600b74(float_TypeInfo,&fStack_b0);
						in_x4 = 0x0;
						pSVar24 = System_String.Format("{0:F0} m: chain-link {1:F0}% as opaque as a solid wall, wire {2:F0}% of its patch",arg0,arg1,arg2);
						pMVar2 = Method_System_Collections_Generic_List<string>_Add__;
						if (__this_02 == null) goto LAB_02933990;
						pSVar6 = __this_02._items;
						__this_02._version = __this_02._version + 1;
						if (pSVar6 == null) goto LAB_02933990;
						uVar1 = __this_02._size;
						if (uVar1 < (uint)pSVar6.Length) {
							__this_02._size = uVar1 + 1;
							pSVar6[(int)uVar1] = pSVar24;
							func_0x026009b8();
						}
						else {
							System_Collections_Generic_List<object>.AddWithResize(__this_02,pSVar24, *(MethodInfo_3555838 **)(*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70));
						}
						uVar27 = (ulong)*(uint *)(array + 0x18);
						uVar28 = uVar28 + 1;
						bVar3 = (bool)(bVar3 & ((0.04 < fVar47 && fVar47 < 0.85) && 0.03 < fVar48));
					} while ((long)uVar28 < (long)(int)*(uint *)(array + 0x18));
				}
				if (pWVar34.cam != null) {
					UnityEngine_Camera.set_targetTexture(pWVar34.cam,null);
					pSVar24 = System_String.Join("; ", __this_02);
					pSVar24 = System_String.Concat("7. the fence looks the same at every distance (see-through chain-link 4-85% of a solid wall + razor wire on top): ",pSVar24);
					if (__this_04 != null) {
						Wardraft_Dev_FenceSelfTest.Check(__this_04,bVar3,pSVar24,arg2);
						pSVar24 = System_String.Join("; ",  __this_02);
						if ((Wardraft_Dev_FenceSelfTest_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(Wardraft_Dev_FenceSelfTest_TypeInfo);
						}
						ppSVar25 = &Wardraft_Dev_FenceSelfTest.LastFenceLook;
						*ppSVar25 = pSVar24;
						func_0x026009b8(ppSVar25,pSVar24);
						pUVar16 = (this.__8__1).rt;
						if (pUVar16 != null) {
							UnityEngine_RenderTexture.Release(pUVar16);
							pUVar16 = (this.__8__1).rt;
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							UnityEngine_Object.Destroy(pUVar16);
							UnityEngine_Object.Destroy((this.__8__1).tex);
							UnityEngine_Object.Destroy(this._go_5__6);
							return false;
						}
					}
				}
			}
		}
		LAB_02933990:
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_FenceSelfTest_<FenceLooks>d__22_System_Collections_IEnumerator_Reset__);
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
private sealed class FenceSelfTest.<MoveHand>d__26 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 928
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public Transform hand; // 0x20
	public FenceSelfTest <>4__this; // 0x28
	public float seconds; // 0x30
	public Vector3 targetOffset; // 0x34
	public Action each; // 0x40
	private Vector3 <from>5__2; // 0x48
	private float <t>5__3; // 0x54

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
		System_Action_o *pSVar1;
		Wardraft_Dev_FenceSelfTest_o *pWVar2;
		UnityEngine_Transform_o *__this_00;
		float fVar3;
		float fVar4;
		undefined4 uVar5;
		undefined4 uVar6;
		undefined4 uVar7;
		undefined4 uVar8;
		UnityEngine_Vector3_o UVar9;
		UnityEngine_Vector3_o UVar10;

		pWVar2 = this.__4__this;
		if (this.__1__state == 1) {
			pSVar1 = this.each;
			this.__1__state = -1;
			if (pSVar1 == null) goto LAB_02933d1c;
			(*(code *)pSVar1.invoke_impl)(pSVar1.method_code,pSVar1.method);
			fVar4 = this._t_5__3;
			if (1.0 <= fVar4) {
				return false;
			}
		}
		else {
			if (this.__1__state != 0) {
				return false;
			}
			this.__1__state = -1;
			if (this.hand == null) goto LAB_02933d1c;
			UVar9 = UnityEngine_Transform.get_position(this.hand);
			if ((pWVar2 == null) || (pWVar2.head == null)) goto LAB_02933d1c;
			UVar10 = UnityEngine_Transform.get_position(pWVar2.head);
			fVar4 = 0.0;
			this._t_5__3 = 0.0;
			(this._from_5__2).x = UVar9.x - UVar10.x;
			(this._from_5__2).y = UVar9.y - UVar10.y;
			(this._from_5__2).z = UVar9.z - UVar10.z;
		}
		fVar3 = UnityEngine_Time.get_deltaTime();
		fVar4 = fVar4 + fVar3 / this.seconds;
		if (1.0 < fVar4) {
			fVar4 = 1.0;
		}
		this._t_5__3 = fVar4;
		if ((pWVar2 != null) && (pWVar2.head != null)) {
			__this_00 = this.hand;
			UVar9 = UnityEngine_Transform.get_position(pWVar2.head);
			fVar4 = this._t_5__3;
			if (fVar4 < 0.0) {
				fVar4 = 0.0;
			}
			if (__this_00 != null) {
				uVar5 = (this._from_5__2).x;
				uVar6 = (this._from_5__2).y;
				fVar3 = (this._from_5__2).z;
				uVar7 = (this.targetOffset).x;
				uVar8 = (this.targetOffset).y;
				UVar10.x = UVar9.x + (float)uVar5 + ((float)uVar7 - (float)uVar5) * fVar4;
				UVar10.z = UVar9.z + fVar3 + fVar4 * ((this.targetOffset).z - fVar3);
				UVar10.y = UVar9.y + (float)uVar6 + ((float)uVar8 - (float)uVar6) * fVar4;
				UnityEngine_Transform.set_position(__this_00,UVar10);
				this.__2__current = 0x0;
				func_0x026009b8(&this.__2__current,0);
				this.__1__state = 1;
				return true;
			}
		}
		LAB_02933d1c:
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_FenceSelfTest_<MoveHand>d__26_System_Collections_IEnumerator_Reset__);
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
private sealed class FenceSelfTest.<RunAll>d__21 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 929
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public FenceSelfTest <>4__this; // 0x20
	private FenceSelfTest.<>c__DisplayClass21_0 <>8__1; // 0x28
	private FenceSelfTest.<>c__DisplayClass21_1 <>8__2; // 0x30
	private MapDefinition <map>5__2; // 0x38
	private BoundaryBarrierZone <zone>5__3; // 0x40
	private BarbedWireHazard <hazard>5__4; // 0x48
	private MapBoundsGuard <guard>5__5; // 0x50
	private Behaviour[] <tracking>5__6; // 0x58
	private int <oldT>5__7; // 0x60
	private int <oldV>5__8; // 0x64
	private Vector3 <cOrigin>5__9; // 0x68
	private GameObject <floor>5__10; // 0x78
	private GameObject <old>5__11; // 0x80
	private List<float> <fenceRise>5__12; // 0x88
	private List<float> <oldRise>5__13; // 0x90
	private CombatNetwork <core>5__14; // 0x98
	private Vector3 <hp>5__15; // 0xA0
	private int <ticks0>5__16; // 0xAC
	private int <hp0>5__17; // 0xB0
	private float <t>5__18; // 0xB4
	private Vector3 <lowHead>5__19; // 0xB8
	private int <pb0>5__20; // 0xC4
	private bool <notAtOld>5__21; // 0xC8
	private int <r0>5__22; // 0xCC
	private float <tw>5__23; // 0xD0
	private int <rep>5__24; // 0xD4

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
		System_Collections_Generic_List_float__o *pSVar2;
		bool bVar3;
		bool bVar4;
		byte bVar5;
		int iVar6;
		int iVar7;
		Wardraft_Dev_FenceSelfTest_c *pWVar8;
		System_Text_StringBuilder_o *pSVar9;
		System_Object_array *pSVar10;
		System_Func_BarbedWireZone__Bounds__o **ppSVar11;
		undefined8 uVar12;
		long lVar13;
		System_Collections_Generic_List_float__o *pSVar14;
		Wardraft_Maps_BoundaryBarrierZone_o *pWVar15;
		UnityEngine_Rigidbody_o *pUVar16;
		UnityEngine_Component_o *__this_00;
		Wardraft_Combat_CombatNetwork_o *pWVar17;
		Il2CppObject *pIVar18;
		Il2CppObject *pIVar19;
		Il2CppObject *pIVar20;
		System_String_o *pSVar21;
		System_Func_Collider__bool__o **ppSVar22;
		System_Collections_Generic_IEnumerable_TSource__o *pSVar23;
		System_Func_Collider__Bounds__o **ppSVar24;
		undefined8 uVar25;
		long lVar26;
		UnityEngine_Behaviour_o *pUVar27;
		UnityEngine_PhysicMaterial_o *value;
		UnityEngine_GameObject_o *pUVar28;
		UnityEngine_Collider_o *pUVar29;
		System_Action_float__o *pSVar30;
		System_Collections_IEnumerator_o *pSVar31;
		UnityEngine_Object_o *x;
		UnityEngine_Object_o *x_00;
		Wardraft_Audio_SurfaceAudio_o *__this_01;
		Wardraft_Audio_SurfaceAudio_Entry_o *pWVar32;
		System_String_o *pSVar33;
		System_Func_float__float__float__o **ppSVar34;
		System_Collections_Generic_IEnumerable_float__o *source;
		System_Func_float__bool__o **ppSVar35;
		System_Func_float__string__o **ppSVar36;
		System_Collections_Generic_IEnumerable_string__o *pSVar37;
		System_String_o *pSVar38;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *method_00;
		MethodInfo *in_x3;
		MethodInfo *pMVar39;
		uint uVar40;
		Wardraft_Dev_FenceSelfTest___c__DisplayClass21_1_o *pWVar41;
		Wardraft_Maps_MapBoundsGuard_o *pWVar42;
		Wardraft_Dev_FenceSelfTest___c__DisplayClass21_0_o *pWVar43;
		ulong uVar44;
		UnityEngine_AudioClip_array *pUVar45;
		Wardraft_Audio_SoundSet_o *pWVar46;
		Wardraft_Maps_BarbedWireHazard_o *pWVar47;
		UnityEngine_Vector3_StaticFields *pUVar48;
		System_Single_array *pSVar49;
		UnityEngine_Behaviour_array *pUVar50;
		UnityEngine_Transform_o *pUVar51;
		Wardraft_Maps_BoundaryBarrierZone_o **ppWVar52;
		ulong uVar53;
		int iVar54;
		Wardraft_Maps_MapDefinition_o **ppWVar55;
		Wardraft_Dev_FenceSelfTest___c__DisplayClass21_1_o **ppWVar56;
		GorillaLocomotion_Player_o *pGVar57;
		UnityEngine_Object_o *pUVar58;
		Wardraft_Maps_MapDefinition_o *pWVar59;
		System_Func_BarbedWireZone__Bounds__o *pSVar60;
		UnityEngine_Behaviour_array **ppUVar61;
		UnityEngine_GameObject_o **ppUVar62;
		System_Func_float__bool__o *__this_02;
		System_Func_Collider__bool__o *pSVar63;
		GorillaLocomotion_Player_o **ppGVar64;
		System_Func_float__float__float__o *__this_03;
		System_Func_Collider__Bounds__o *pSVar65;
		Wardraft_Dev_FenceSelfTest_o *__this_04;
		System_Text_StringBuilder_o **ppSVar66;
		Wardraft_Dev_FenceSelfTest___c_o *pWVar67;
		System_Func_float__string__o *pSVar68;
		int iVar69;
		float fVar70;
		float fVar71;
		float fVar72;
		float fVar73;
		float fVar74;
		float fVar75;
		undefined4 uVar76;
		undefined4 uVar77;
		float fVar78;
		undefined4 uVar79;
		undefined4 uVar80;
		float fVar81;
		float fVar82;
		float fVar83;
		float fVar84;
		float fVar85;
		float fVar86;
		float fVar87;
		float fVar88;
		int iVar89;
		UnityEngine_Vector3_o ground;
		UnityEngine_Vector3_o value_00;
		UnityEngine_Vector3_o headPosition;
		UnityEngine_Vector3_o UVar90;
		UnityEngine_Vector3_o origin;
		UnityEngine_Vector3_o UVar91;
		UnityEngine_Vector3_o origin_00;
		UnityEngine_Vector3_o value_01;
		UnityEngine_Vector3_o value_02;
		UnityEngine_Vector3_o value_03;
		UnityEngine_Vector3_o value_04;
		UnityEngine_Vector3_o ground_00;
		UnityEngine_Vector3_o UVar92;
		UnityEngine_Vector3_o palm;
		UnityEngine_Vector3_o headPosition_00;
		UnityEngine_Vector3_o value_05;
		UnityEngine_Vector3_o value_06;
		float fStack_1b0;
		int iStack_1ac;
		float fStack_18c;
		undefined8 uStack_180;
		undefined8 uStack_178;
		int iStack_16c;
		int iStack_168;
		float fStack_164;
		undefined8 uStack_160;
		undefined8 uStack_158;
		undefined8 uStack_150;
		undefined8 uStack_148;
		UnityEngine_Collider_o *pUStack_140;
		int iStack_134;
		UnityEngine_RaycastHit_o UStack_130;
		UnityEngine_RaycastHit_o UStack_100;
		UnityEngine_RaycastHit_o UStack_d0;

		iStack_134 = 0;
		UStack_d0.m_UV.y = 0.0;
		UStack_d0.m_Collider = 0;
		UStack_d0.m_UV.x = 0.0;
		UStack_d0.m_Point.z = 0.0;
		UStack_d0.m_Normal.x = 0.0;
		UStack_d0.m_Point.x = 0.0;
		UStack_d0.m_Point.y = 0.0;
		UStack_d0.m_FaceID = 0;
		UStack_d0.m_Distance = 0.0;
		UStack_d0.m_Normal.y = 0.0;
		UStack_d0.m_Normal.z = 0.0;
		UStack_100.m_UV.y = 0.0;
		UStack_100.m_Collider = 0;
		UStack_100.m_UV.x = 0.0;
		UStack_100.m_FaceID = 0;
		UStack_100.m_Distance = 0.0;
		UStack_100.m_Normal.y = 0.0;
		UStack_100.m_Normal.z = 0.0;
		UStack_100.m_Point.z = 0.0;
		UStack_100.m_Normal.x = 0.0;
		UStack_100.m_Point.x = 0.0;
		UStack_100.m_Point.y = 0.0;
		UStack_130.m_UV.y = 0.0;
		UStack_130.m_Collider = 0;
		UStack_130.m_UV.x = 0.0;
		UStack_130.m_Point.z = 0.0;
		UStack_130.m_Normal.x = 0.0;
		UStack_130.m_Point.x = 0.0;
		UStack_130.m_Point.y = 0.0;
		UStack_130.m_FaceID = 0;
		UStack_130.m_Distance = 0.0;
		UStack_130.m_Normal.y = 0.0;
		UStack_130.m_Normal.z = 0.0;
		pUStack_140 = 0x0;
		if (10 < (uint)this.__1__state) {
			return false;
		}
		__this_04 = this.__4__this;
		switch(this.__1__state) {
		case 0:
			this.__1__state = -1;
			pWVar43 =  func_0x02600c80(Wardraft_Dev_FenceSelfTest_<>c__DisplayClass21_0_TypeInfo);
			System_Object.ctor(pWVar43);
			this.__8__1 = pWVar43;
			func_0x026009b8(&this.__8__1,pWVar43);
			if ((Wardraft_Dev_FenceSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Dev_FenceSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar8 = Wardraft_Dev_FenceSelfTest_TypeInfo;
			Wardraft_Dev_FenceSelfTest._Running_k__BackingField = true;
			if ((pWVar8._2).cctor_finished == 0) {
				func_0x02600b6c();
				pWVar8 = Wardraft_Dev_FenceSelfTest_TypeInfo;
			}
			pWVar8.static_fields._Failures_k__BackingField = 0;
			pSVar9 = func_0x02600c80(System_Text_StringBuilder_TypeInfo);
			System_Text_StringBuilder.ctor(pSVar9,"[FenceSelfTest]\n");
			if (__this_04 != null) {
				ppSVar66 = &__this_04.log;
				*ppSVar66 = pSVar9;
				func_0x026009b8(ppSVar66,pSVar9);
				pSVar9 = *ppSVar66;
				if ((Wardraft_Dev_WinterMapSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pSVar31 = Wardraft_Dev_WinterMapSelfTest.EnsureWinter(pSVar9);
				this.__2__current = pSVar31;
				func_0x026009b8(&this.__2__current,pSVar31);
				this.__1__state = 1;
				return true;
			}
			goto code_r0x029374c8;
		case 1:
			this.__1__state = -1;
			ppWVar55 = &this._map_5__2;
			*ppWVar55 = Wardraft_Maps_MapState._Current_k__BackingField;
			func_0x026009b8(ppWVar55);
			pWVar59 = *ppWVar55;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar3 = UnityEngine_Object.op_Equality(pWVar59,null);
			if (bVar3) {
				if (__this_04 == null) goto code_r0x029374c8;
				Wardraft_Dev_FenceSelfTest.Check(__this_04,false,"Map_Winter not active",in_x3);
				pMVar39 = extraout_x1_00;
				goto code_r0x0293515c;
			}
			pWVar59 = this._map_5__2;
			if (pWVar59 == null) goto code_r0x029374c8;
			pWVar43 = this.__8__1;
			uStack_148._0_4_ = (pWVar59.area).ceiling;
			uStack_148._4_4_ = (pWVar59.area).tolerance;
			uStack_150 = *(undefined8 *)&(pWVar59.area).size.y;
			uStack_158 = *(undefined8 *)&(pWVar59.area).center.z;
			uStack_160._0_4_ = (pWVar59.area).center.x;
			uStack_160._4_4_ = (pWVar59.area).center.y;
			if (pWVar43 == null) goto code_r0x029374c8;
			*(undefined8 *)&(pWVar43.A).center.z = uStack_158;
			(pWVar43.A).center.x = (float)(undefined4)uStack_160;
			(pWVar43.A).center.y = (float)uStack_160._4_4_;
			(pWVar43.A).ceiling = (float)(undefined4)uStack_148;
			(pWVar43.A).tolerance = (float)uStack_148._4_4_;
			*(undefined8 *)&(pWVar43.A).size.y = uStack_150;
			if (*ppWVar55 == null) goto code_r0x029374c8;
			pWVar15 =  UnityEngine_Component.GetComponentInChildren<object>(*ppWVar55,  Method_UnityEngine_Component_GetComponentInChildren<BoundaryBarrierZone>__);
			ppWVar52 = &this._zone_5__3;
			*ppWVar52 = pWVar15;
			func_0x026009b8(ppWVar52,pWVar15);
			if (this._map_5__2 == null) goto code_r0x029374c8;
			pWVar47 =  UnityEngine_Component.GetComponentInChildren<object>(this._map_5__2,  Method_UnityEngine_Component_GetComponentInChildren<BarbedWireHazard>__);
			this._hazard_5__4 = pWVar47;
			func_0x026009b8(&this._hazard_5__4,pWVar47);
			if (this._map_5__2 == null) goto code_r0x029374c8;
			pWVar42 =  UnityEngine_Component.GetComponent<object>(this._map_5__2,  Method_UnityEngine_Component_GetComponent<MapBoundsGuard>__);
			this._guard_5__5 = pWVar42;
			func_0x026009b8(&this._guard_5__5,pWVar42);
			if ((this._zone_5__3 == null) || (pWVar43 = this.__8__1, pWVar43 == null)) goto code_r0x029374c8;
			pWVar43.top = this._zone_5__3.wallTopY - (pWVar43.A).groundY;
			if (__this_04 == null) goto code_r0x029374c8;
			ppGVar64 = &__this_04.loco;
			*ppGVar64 = GorillaLocomotion_Player._instance;
			func_0x026009b8(ppGVar64);
			if (*ppGVar64 == null) goto code_r0x029374c8;
			pUVar16 =  UnityEngine_Component.GetComponent<object>(*ppGVar64,  Method_UnityEngine_Component_GetComponent<Rigidbody>__);
			__this_04.rb = pUVar16;
			func_0x026009b8(&__this_04.rb,pUVar16);
			if ((__this_04.loco == null) || (__this_00 = __this_04.loco.headCollider, __this_00 == null)) goto code_r0x029374c8;
			pUVar51 = UnityEngine_Component.get_transform(__this_00);
			__this_04.head = pUVar51;
			func_0x026009b8(&__this_04.head,pUVar51);
			if (__this_04.loco == null) goto code_r0x029374c8;
			__this_04.left = __this_04.loco.leftHandTransform;
			func_0x026009b8(&__this_04.left);
			if (__this_04.loco == null) goto code_r0x029374c8;
			__this_04.right = __this_04.loco.rightHandTransform;
			func_0x026009b8();
			if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar17 = Wardraft_Combat_CombatNetwork._Main_k__BackingField;
			if (pWVar17 == null) goto code_r0x029374c8;
			bVar3 = Wardraft_Combat_CombatNetwork.get_LocalProtected(pWVar17);
			if (bVar3) {
				if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pWVar17 = Wardraft_Combat_CombatNetwork._Main_k__BackingField;
				if (pWVar17 == null) goto code_r0x029374c8;
				Wardraft_Combat_CombatNetwork.EndLocalProtection(pWVar17);
			}
			lVar13 = func_0x02600adc(UnityEngine_Vector3___TypeInfo,4);
			if (lVar13 == 0) goto code_r0x029374c8;
			uVar53 = *(ulong *)(lVar13 + 0x18);
			if ((int)uVar53 == 0) goto code_r0x029374cc;
			fVar70 = (UnityEngine_Vector3.forwardVector).z;
			*(undefined8 *)(lVar13 + 0x20) = *(undefined8 *)&UnityEngine_Vector3.forwardVector;
			*(float *)(lVar13 + 0x28) = fVar70;
			if (cRam0000000005e09255 == '\0') {
				func_0x02600a0c(&UnityEngine_Vector3_TypeInfo);
				cRam0000000005e09255 = '\x01';
				uVar53 = *(ulong *)(lVar13 + 0x18);
			}
			uVar40 = (uint)uVar53;
			if (uVar40 < 2) goto code_r0x029374cc;
			fVar70 = (UnityEngine_Vector3.backVector).z;
			*(undefined8 *)(lVar13 + 0x2c) = *(undefined8 *)&UnityEngine_Vector3.backVector;
			*(float *)(lVar13 + 0x34) = fVar70;
			if (cRam0000000005e091e6 == '\0') {
				func_0x02600a0c(&UnityEngine_Vector3_TypeInfo);
				cRam0000000005e091e6 = '\x01';
				uVar53 = *(ulong *)(lVar13 + 0x18);
				uVar40 = (uint)uVar53;
			}
			if (uVar40 < 3) goto code_r0x029374cc;
			fVar70 = (UnityEngine_Vector3.rightVector).z;
			*(undefined8 *)(lVar13 + 0x38) = *(undefined8 *)&UnityEngine_Vector3.rightVector;
			*(float *)(lVar13 + 0x40) = fVar70;
			if (cRam0000000005e091e5 == '\0') {
				func_0x02600a0c(&UnityEngine_Vector3_TypeInfo);
				cRam0000000005e091e5 = '\x01';
				uVar53 = *(ulong *)(lVar13 + 0x18);
				uVar40 = (uint)uVar53;
			}
			uVar53 = uVar53 & 0xffffffff;
			if (uVar40 < 4) goto code_r0x029374cc;
			fVar70 = (UnityEngine_Vector3.leftVector).z;
			*(undefined8 *)(lVar13 + 0x44) = *(undefined8 *)&UnityEngine_Vector3.leftVector;
			*(float *)(lVar13 + 0x4c) = fVar70;
			if ((int)uVar40 < 1) {
				iVar89 = 0;
				iVar54 = 0;
				iVar69 = 0;
				iStack_1ac = 0;
		code_r0x02936368:
				bVar3 = iVar89 == 0;
				fVar70 = 0.0;
			}
			else {
				iStack_1ac = 0;
				fStack_1b0 = 0.1;
				uVar44 = 0;
				iVar69 = 0;
				iVar54 = 0;
				fVar70 = 0.0;
				iVar89 = 0;
				do {
					if (uVar53 <= uVar44) goto code_r0x029374cc;
					lVar26 = lVar13 + uVar44 * 0xc;
					pUVar1 = (lVar26 + 0x20);
					fVar81 = pUVar1.x;
					fVar78 = *(float *)(lVar26 + 0x24);
					fVar84 = *(float *)(lVar26 + 0x28);
					UVar92 = *pUVar1;
					UVar90 = *pUVar1;
					iVar7 = 0;
					pUVar48 = UnityEngine_Vector3_TypeInfo.static_fields;
					fVar71 = (pUVar48.upVector).y;
					fVar73 = (pUVar48.upVector).z;
					fVar74 = (pUVar48.upVector).x;
					do {
						pWVar43 = this.__8__1;
						if (pWVar43 == null) goto code_r0x029374c8;
						fVar72 = (float)iVar7 * 10.0 + -45.0;
						fVar86 = fStack_1b0;
						while( true ) {
							fVar82 = pWVar43.top;
							fVar75 = (pWVar43.A).size.x * 0.5 + -1.0;
							fVar85 = (fVar84 * fVar71 - fVar78 * fVar73) * fVar72 + (pWVar43.A).center.x + fVar81 * fVar75;
							fVar75 = (fVar78 * fVar74 - fVar81 * fVar71) * fVar72 + (pWVar43.A).center.z + fVar84 * fVar75;
							if (fVar82 + -0.05 <= fVar86) break;
							if (cRam0000000005e09137 == '\0') {
								func_0x02600a0c(&UnityEngine_Vector3_TypeInfo);
								cRam0000000005e09137 = '\x01';
								pWVar43 = this.__8__1;
								if (pWVar43 == null) goto code_r0x029374c8;
							}
							fVar82 = (pWVar43.A).center.y;
							fVar83 = (pWVar43.A).groundY;
							fVar87 = (UnityEngine_Vector3.upVector).z;
							fVar88 = (UnityEngine_Vector3.upVector).x;
							if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							fVar82 = fVar86 - (fVar82 - fVar83);
							origin.x = fVar85 + fVar88 * fVar82;
							origin.z = fVar75 + fVar87 * fVar82;
							origin.y = fVar86 + fVar83;
							bVar3 = UnityEngine_Physics.Raycast(origin,UVar90,&UStack_100,2.0,1,1);
							if (bVar3) {
								pUVar58 =  UnityEngine_RaycastHit.get_collider(&UStack_100);
								if ((pUVar58 == null) || (pSVar21 = UnityEngine_Object.get_name(pUVar58), pSVar21 == null)) goto code_r0x029374c8;
								bVar3 = System_String.StartsWith(pSVar21,"OuterWall_");
								if (!bVar3) goto code_r0x02935550;
								pWVar43 = this.__8__1;
								if (pWVar43 == null) goto code_r0x029374c8;
								UVar91 = UnityEngine_RaycastHit.get_point(&UStack_100);
								fVar75 = Wardraft_Maps_PlayableArea.DistanceToWall(&pWVar43.A,UVar91);
								pUVar29 = UnityEngine_RaycastHit.get_collider(&UStack_100);
								if (pUVar29 == null) goto code_r0x029374c8;
								pUVar58 = FUN_054af994(pUVar29,0);
								if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c(UnityEngine_Object_TypeInfo);
								}
								iVar54 = iVar54 + (uint)(ABS(fVar75) < 0.001);
								bVar3 = UnityEngine_Object.op_Equality(pUVar58,null);
								if (bVar3) {
		code_r0x02935544:
									iVar89 = iVar89 + 1;
								}
								else {
									if (pUVar58 == null) goto code_r0x029374c8;
									fVar75 = (float)FUN_054adf2c(pUVar58,0);
									if ((0.0 < fVar75) || (fVar75 = (float)FUN_054adfb4(pUVar58,0), 0.0 < fVar75)) goto code_r0x02935544;
									pUVar29 = UnityEngine_RaycastHit.get_collider(&UStack_100);
									if ((pUVar29 == null) || (pUVar28 = UnityEngine_Component.get_gameObject(pUVar29), pUVar28 == null)) goto code_r0x029374c8;
									iVar6 = UnityEngine_GameObject.get_layer(pUVar28);
									if (iVar6 != 0) goto code_r0x02935544;
								}
							}
							else {
		code_r0x02935550:
								fVar70 = (float)((int)fVar70 + 1);
							}
							pWVar43 = this.__8__1;
							iVar69 = iVar69 + 1;
							fVar86 = fVar86 + 0.3;
							if (pWVar43 == null) goto code_r0x029374c8;
						}
						fVar86 = (pWVar43.A).groundY;
						if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						origin_00.y = fVar82 + fVar86 + 0.12;
						in_x3 = 0x0;
						origin_00.x = fVar85;
						origin_00.z = fVar75;
						bVar3 = UnityEngine_Physics.Raycast(origin_00,UVar92,&UStack_d0,2.0,1,1);
						if (bVar3) {
							pUVar58 =  UnityEngine_RaycastHit.get_collider(&UStack_d0);
							if ((pUVar58 == null) || (pSVar21 = UnityEngine_Object.get_name(pUVar58), pSVar21 == null)) goto code_r0x029374c8;
							bVar3 = System_String.StartsWith(pSVar21,"OuterWall_");
							iStack_1ac = iStack_1ac + (uint)bVar3;
						}
						iVar7 = iVar7 + 1;
					} while (iVar7 != 10);
					uVar53 = (ulong)*(uint *)(lVar13 + 0x18);
					uVar44 = uVar44 + 1;
				} while ((long)uVar44 < (long)(int)*(uint *)(lVar13 + 0x18));
				if (fVar70 == 0.0) {
					if (iVar69 == iVar54) goto code_r0x02936368;
					fVar70 = 0.0;
					bVar3 = false;
				}
				else {
					bVar3 = false;
				}
			}
			pSVar10 = func_0x02600adc(object___TypeInfo,4);
			uStack_160 = CONCAT44(uStack_160._4_4_,iVar69);
			pIVar18 = func_0x02600b74(int_TypeInfo,&uStack_160);
			if (pSVar10 == null) goto code_r0x029374c8;
			if ((pIVar18 != null) && (lVar13 = func_0x02600b70(pIVar18,(((pSVar10.obj).klass)._1).element_class), lVar13 == 0)) goto code_r0x029374d0;
			if ((int)pSVar10.Length == 0) goto code_r0x029374cc;
			pSVar10[0] = pIVar18;
			func_0x026009b8(pSVar10.m_Items,pIVar18);
			uStack_178 = CONCAT44(uStack_178._4_4_,iVar54);
			pIVar18 = func_0x02600b74(int_TypeInfo,&uStack_178);
			if ((pIVar18 != null) && (lVar13 = func_0x02600b70(pIVar18,(((pSVar10.obj).klass)._1).element_class), lVar13 == 0)) goto code_r0x029374d0;
			if ((uint)pSVar10.Length < 2) goto code_r0x029374cc;
			pSVar10[1] = pIVar18;
			func_0x026009b8(pSVar10.m_Items + 1,pIVar18);
			fStack_164 = fVar70;
			pIVar18 = func_0x02600b74(int_TypeInfo,&fStack_164);
			if ((pIVar18 != null) && (lVar13 = func_0x02600b70(pIVar18,(((pSVar10.obj).klass)._1).element_class), lVar13 == 0)) goto code_r0x029374d0;
			if ((uint)pSVar10.Length < 3) goto code_r0x029374cc;
			pSVar10[2] = pIVar18;
			func_0x026009b8(pSVar10.m_Items + 2,pIVar18);
			iStack_168 = iVar89;
			pIVar18 = func_0x02600b74(int_TypeInfo,&iStack_168);
			if ((pIVar18 != null) && (lVar13 = func_0x02600b70(pIVar18,(((pSVar10.obj).klass)._1).element_class), lVar13 == 0)) goto code_r0x029374d0;
			if ((uint)pSVar10.Length < 4) goto code_r0x029374cc;
			pSVar10[3] = pIVar18;
			func_0x026009b8(pSVar10.m_Items + 3,pIVar18);
			pSVar21 = System_String.Format("1. {0} rays from 0.1 m to the top on 40 spots: every one hits the fence ON the old wall's inner plane ({1}), no gaps ({2}), frictionless Default layer ({3} wrong)",pSVar10);
			Wardraft_Dev_FenceSelfTest.Check(__this_04,bVar3,pSVar21,in_x3);
			iStack_16c = iStack_1ac;
			pIVar18 = func_0x02600b74(int_TypeInfo,&iStack_16c);
			pSVar21 = System_String.Format("1. just over the top nothing solid ({0})",pIVar18);
			Wardraft_Dev_FenceSelfTest.Check(__this_04,iStack_1ac == 0,pSVar21,in_x3);
			if (*ppWVar55 == null) goto code_r0x029374c8;
			pSVar10 = UnityEngine_Component.GetComponentsInChildren<object>(*ppWVar55,  Method_UnityEngine_Component_GetComponentsInChildren<Collider>__);
			if ((Wardraft_Dev_FenceSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Dev_FenceSelfTest_<>c_TypeInfo);
			}
			pSVar63 = Wardraft_Dev_FenceSelfTest_<>c.__9__21_11;
			if (pSVar63 == null) {
				if ((Wardraft_Dev_FenceSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Dev_FenceSelfTest_<>c_TypeInfo);
				}
				pWVar67 = Wardraft_Dev_FenceSelfTest_<>c.__9;
				pSVar63 =  func_0x02600c80(System_Func<Collider,_bool>_TypeInfo);
				in_x3 = 0x0;
				System_Func<object,_bool>.ctor(pSVar63,pWVar67, (longlong)Method_Wardraft_Dev_FenceSelfTest_<>c_<RunAll>b__21_11__, 0x0);
				ppSVar22 = &Wardraft_Dev_FenceSelfTest_<>c.__9__21_11;
				*ppSVar22 = pSVar63;
				func_0x026009b8(ppSVar22,pSVar63);
			}
			pUVar58 =  System_Linq_Enumerable.First<object>(pSVar10, pSVar63, Method_System_Linq_Enumerable_First<Collider>__);
			if (pUVar58 == null) goto code_r0x029374c8;
			x =  UnityEngine_Component.GetComponent<object>(pUVar58,  Method_UnityEngine_Component_GetComponent<ZonedImpactSurface>__);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar3 = UnityEngine_Object.op_Inequality(x,null);
			fStack_18c = 0.0;
			if (bVar3) {
				if ((x == null) || (lVar13 = x[1].m_CachedPtr, lVar13 == 0)) goto code_r0x029374c8;
				uVar40 = *(uint *)(lVar13 + 0x18);
				if (2 < (int)uVar40) {
					if (uVar40 <= uVar40 >> 1) goto code_r0x029374cc;
					fStack_18c = *(float *)(lVar13 + (ulong)(uVar40 >> 1) * 0x18 + 0x20);
				}
			}
			uStack_180 = 0;
			iVar54 = 0;
			iVar89 = 0;
			iVar69 = 0;
			do {
				if (this.__8__1 == null) goto code_r0x029374c8;
				fVar70 = (this.__8__1.A).size.x / 34.0;
				fVar78 = fStack_18c + fVar70 * (float)(iVar69 + -6);
				lVar13 = func_0x02600adc(System_ValueTuple<float,_SurfaceType>___TypeInfo,2);
				uStack_160 = 0;
				FUN_03cb6e48(fVar70 * 0.35 + fVar78,&uStack_160,9, Method_System_ValueTuple<float,_SurfaceType>__ctor__);
				if (lVar13 == 0) goto code_r0x029374c8;
				if (*(int *)(lVar13 + 0x18) == 0) goto code_r0x029374cc;
				*(undefined8 *)(lVar13 + 0x20) = uStack_160;
				uStack_178 = 0;
				FUN_03cb6e48(fVar78,&uStack_178,3,Method_System_ValueTuple<float,_SurfaceType>__ctor__);
				uVar40 = (uint)*(ulong *)(lVar13 + 0x18);
				if (uVar40 < 2) goto code_r0x029374cc;
				*(undefined8 *)(lVar13 + 0x28) = uStack_178;
				if (0 < (int)uVar40) {
					uVar53 = 0;
					uVar44 = *(ulong *)(lVar13 + 0x18) & 0xffffffff;
					do {
						if (uVar44 <= uVar53) goto code_r0x029374cc;
						uVar12 = *(undefined8 *)(lVar13 + 0x20 + uVar53 * 8);
						pUVar51 = UnityEngine_Component.get_transform(pUVar58);
						if (pUVar51 == null) goto code_r0x029374c8;
						UVar90 = UnityEngine_Transform.TransformPoint(pUVar51,(float)uVar12,2.5,-0.6);
						pUVar51 = UnityEngine_Component.get_transform(pUVar58);
						if (pUVar51 == null) goto code_r0x029374c8;
						UVar92 = UnityEngine_Transform.get_forward(pUVar51);
						if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						in_x3 = 0x0;
						bVar3 = UnityEngine_Physics.Raycast(UVar90,UVar92,&UStack_130,1.0,1,1);
						if (bVar3) {
							x_00 =  UnityEngine_RaycastHit.get_collider(&UStack_130);
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c(UnityEngine_Object_TypeInfo);
							}
							bVar3 = UnityEngine_Object.op_Inequality(x_00,pUVar58);
							if (bVar3) goto code_r0x029368a4;
							pUVar29 = UnityEngine_RaycastHit.get_collider(&UStack_130);
							UVar90 = UnityEngine_RaycastHit.get_point(&UStack_130);
							iVar7 = Wardraft_Effects_ImpactSurface.At(pUVar29,UVar90,4);
							iVar6 = (int)((ulong)uVar12 >> 0x20);
							if (iVar7 == iVar6) {
								if (iVar6 == 9) {
									uStack_180 = CONCAT44(uStack_180._4_4_,(int)uStack_180 + 1);
		code_r0x02936918:
									UVar90 = UnityEngine_RaycastHit.get_point(&UStack_130);
									pUVar51 = UnityEngine_Component.get_transform(pUVar58);
									if (pUVar51 == null) goto code_r0x029374c8;
									UVar92 = UnityEngine_Transform.get_forward(pUVar51);
									if ((Wardraft_Player_HandTapSounds_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									palm.x = UVar90.x - UVar92.x * 0.025;
									palm.y = UVar90.y - UVar92.y * 0.025;
									palm.z = UVar90.z - UVar92.z * 0.025;
									in_x3 = 0x0;
									bVar3 = Wardraft_Player_HandTapSounds.TryContactSurface(palm,0.0175,0.012,1,&iStack_134,&pUStack_140);
									iVar54 = iVar54 + (uint)(bVar3 && iStack_134 == 9);
								}
								else {
									uStack_180 = CONCAT44((int)uStack_180._4_4_ + 1,(int)uStack_180);
								}
							}
							else {
								iVar89 = iVar89 + 1;
								if (iVar6 == 9) goto code_r0x02936918;
							}
						}
						else {
		code_r0x029368a4:
							iVar89 = iVar89 + 1;
						}
						uVar44 = (ulong)*(uint *)(lVar13 + 0x18);
						uVar53 = uVar53 + 1;
					} while ((long)uVar53 < (long)(int)*(uint *)(lVar13 + 0x18));
				}
				iVar69 = iVar69 + 1;
			} while (iVar69 != 0xc);
			if ((Wardraft_Audio_SurfaceAudio_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			__this_01 = Wardraft_Audio_SurfaceAudio.Get();
			if (__this_01 == null) goto code_r0x029374c8;
			pWVar32 = Wardraft_Audio_SurfaceAudio.Find(__this_01,9);
			if ((pWVar32 == null) || (pWVar32.surface != 9)) {
		code_r0x02936ac8:
				bVar3 = false;
			}
			else {
				if ((pWVar32.tap == null) || (pUVar45 = pWVar32.tap.clips, pUVar45 == null)) goto code_r0x029374c8;
				if ((int)pUVar45.Length != 1) goto code_r0x02936ac8;
				if (pUVar45[0] == null) goto code_r0x029374c8;
				pSVar21 = UnityEngine_Object.get_name(pUVar45[0]);
				bVar3 = System_String.op_Equality(pSVar21,"ChainLink_Hit");
				if (!bVar3) goto code_r0x02936ac8;
				if ((pWVar32.impact == null) || (pUVar45 = pWVar32.impact.clips, pUVar45 == null)) goto code_r0x029374c8;
				if ((int)pUVar45.Length != 1) goto code_r0x02936ac8;
				pWVar46 = pWVar32.tap;
				if (pWVar46 == null) goto code_r0x029374c8;
				if ((0.001 <= ABS(pWVar46.pitchRandom + -0.08)) || (pWVar46.volumeRandom <= 0.0)) goto code_r0x02936ac8;
				bVar3 = pWVar46.volumeRandom <= 0.16;
			}
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar4 = UnityEngine_Object.op_Inequality(x,null);
			if ((bVar4) && ((int)uStack_180 == 0xc)) {
				if (uStack_180._4_4_ == 1.68156e-44) {
					if (iVar89 != 0) goto code_r0x02936b30;
					bVar4 = iVar54 == 0xc;
				}
				else {
					bVar4 = false;
				}
			}
			else {
		code_r0x02936b30:
				bVar4 = false;
			}
			pSVar10 = func_0x02600adc(object___TypeInfo,5);
			uStack_160 = CONCAT44(uStack_160._4_4_,(int)uStack_180);
			pIVar18 = func_0x02600b74(int_TypeInfo,&uStack_160);
			if (pSVar10 == null) goto code_r0x029374c8;
			if ((pIVar18 != null) && (lVar13 = func_0x02600b70(pIVar18,(((pSVar10.obj).klass)._1).element_class), lVar13 == 0))
			{
		code_r0x029374d0:
				uVar12 = func_0x02600cac();
				FUN_02600b5c(uVar12,0);
			}
			if ((int)pSVar10.Length == 0) {
		code_r0x029374cc:
				ThrowIndexOutOfRangeException();
			}
			pSVar10[0] = pIVar18;
			func_0x026009b8(pSVar10.m_Items,pIVar18);
			uStack_178 = CONCAT44(uStack_178._4_4_,iVar54);
			pIVar18 = func_0x02600b74(int_TypeInfo,&uStack_178);
			if ((pIVar18 != null) && (lVar13 = func_0x02600b70(pIVar18,(((pSVar10.obj).klass)._1).element_class), lVar13 == 0)) goto code_r0x029374d0;
			if ((uint)pSVar10.Length < 2) goto code_r0x029374cc;
			pSVar10[1] = pIVar18;
			func_0x026009b8(pSVar10.m_Items + 1,pIVar18);
			fStack_164 = uStack_180._4_4_;
			pIVar18 = func_0x02600b74(int_TypeInfo,&fStack_164);
			if ((pIVar18 != null) && (lVar13 = func_0x02600b70(pIVar18,(((pSVar10.obj).klass)._1).element_class), lVar13 == 0)) goto code_r0x029374d0;
			if ((uint)pSVar10.Length < 3) goto code_r0x029374cc;
			pSVar10[2] = pIVar18;
			func_0x026009b8(pSVar10.m_Items + 2,pIVar18);
			pSVar21 = "6. surfaces: chain-link = ChainLink at {0}/12 spots (hand taps {1}/12), posts = Metal at {2}/12; the ChainLink sound = ONE clip ({3}) +-{4:F0}% pitch";
			pSVar33 = "-";
			if (pWVar32 != null) {
				if ((pWVar32.tap == null) || (pUVar45 = pWVar32.tap.clips, pUVar45 == null)) goto code_r0x029374c8;
				if (pUVar45.Length != 0) {
					if ((int)pUVar45.Length == 0) goto code_r0x029374cc;
					if (pUVar45[0] == null) goto code_r0x029374c8;
					pSVar33 = UnityEngine_Object.get_name(pUVar45[0]);
				}
			}
			if ((pSVar33 != null) && (lVar13 = func_0x02600b70(pSVar33,(((pSVar10.obj).klass)._1).element_class), lVar13 == 0)) goto code_r0x029374d0;
			if ((uint)pSVar10.Length < 4) goto code_r0x029374cc;
			pSVar10[3] = pSVar33;
			func_0x026009b8(pSVar10.m_Items + 3,pSVar33);
			if (pWVar32 == null) {
				fVar70 = 0.0;
			}
			else {
				if (pWVar32.tap == null) goto code_r0x029374c8;
				fVar70 = pWVar32.tap.pitchRandom * 100.0;
			}
			uStack_160 = CONCAT44(uStack_160._4_4_,fVar70);
			pIVar18 = func_0x02600b74(float_TypeInfo,&uStack_160);
			if ((pIVar18 != null) && (lVar13 = func_0x02600b70(pIVar18,(((pSVar10.obj).klass)._1).element_class), lVar13 == 0)) goto code_r0x029374d0;
			if ((uint)pSVar10.Length < 5) goto code_r0x029374cc;
			pSVar10[4] = pIVar18;
			func_0x026009b8(pSVar10.m_Items + 4,pIVar18);
			pSVar21 = System_String.Format(pSVar21,pSVar10);
			if (__this_04 != null) {
				Wardraft_Dev_FenceSelfTest.Check(__this_04,(bool)(bVar4 & bVar3),pSVar21,in_x3);
				if ((*ppWVar52 != null) && (this.__8__1 != null)) {
					pSVar31 = Wardraft_Dev_FenceSelfTest.FenceLooks(__this_04,*ppWVar55,(*ppWVar52).wallTopY - (this.__8__1.A).groundY,pSVar21);
					this.__2__current = pSVar31;
					func_0x026009b8(&this.__2__current,pSVar31);
					this.__1__state = 2;
					return true;
				}
			}
			goto code_r0x029374c8;
		case 2:
			this.__1__state = -1;
			if (this._map_5__2 == null) goto code_r0x029374c8;
			pSVar10 = UnityEngine_Component.GetComponentsInChildren<object>(this._map_5__2,  Method_UnityEngine_Component_GetComponentsInChildren<BarbedWireZone>__);
			if ((Wardraft_Dev_FenceSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Dev_FenceSelfTest_<>c_TypeInfo);
			}
			pSVar60 = Wardraft_Dev_FenceSelfTest_<>c.__9__21_0;
			if (pSVar60 == null) {
				if ((Wardraft_Dev_FenceSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Dev_FenceSelfTest_<>c_TypeInfo);
				}
				pWVar67 = Wardraft_Dev_FenceSelfTest_<>c.__9;
				pSVar60 =  func_0x02600c80(System_Func<BarbedWireZone,_Bounds>_TypeInfo);
				FUN_0460e190(pSVar60,pWVar67,Method_Wardraft_Dev_FenceSelfTest_<>c_<RunAll>b__21_0__,0);
				ppSVar11 = &Wardraft_Dev_FenceSelfTest_<>c.__9__21_0;
				*ppSVar11 = pSVar60;
				func_0x026009b8(ppSVar11,pSVar60);
			}
			uVar12 = FUN_031777f8(pSVar10,pSVar60, Method_System_Linq_Enumerable_Select<BarbedWireZone,_Bounds>__);
			lVar13 = FUN_031819c0(uVar12,Method_System_Linq_Enumerable_ToList<Bounds>__);
			if (this._map_5__2 == null) goto code_r0x029374c8;
			pSVar10 = UnityEngine_Component.GetComponentsInChildren<object>(this._map_5__2,  Method_UnityEngine_Component_GetComponentsInChildren<Collider>__);
			if ((Wardraft_Dev_FenceSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Dev_FenceSelfTest_<>c_TypeInfo);
			}
			pSVar63 = Wardraft_Dev_FenceSelfTest_<>c.__9__21_1;
			if (pSVar63 == null) {
				if ((Wardraft_Dev_FenceSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Dev_FenceSelfTest_<>c_TypeInfo);
				}
				pWVar67 = Wardraft_Dev_FenceSelfTest_<>c.__9;
				pSVar63 =  func_0x02600c80(System_Func<Collider,_bool>_TypeInfo);
				System_Func<object,_bool>.ctor(pSVar63,pWVar67, (longlong)Method_Wardraft_Dev_FenceSelfTest_<>c_<RunAll>b__21_1__, 0x0);
				ppSVar22 = &Wardraft_Dev_FenceSelfTest_<>c.__9__21_1;
				*ppSVar22 = pSVar63;
				func_0x026009b8(ppSVar22,pSVar63);
			}
			pSVar23 = System_Linq_Enumerable.Where<object>(pSVar10, pSVar63, Method_System_Linq_Enumerable_Where<Collider>__);
			if ((Wardraft_Dev_FenceSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Dev_FenceSelfTest_<>c_TypeInfo);
			}
			pSVar65 = Wardraft_Dev_FenceSelfTest_<>c.__9__21_2;
			if (pSVar65 == null) {
				if ((Wardraft_Dev_FenceSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Dev_FenceSelfTest_<>c_TypeInfo);
				}
				pWVar67 = Wardraft_Dev_FenceSelfTest_<>c.__9;
				pSVar65 =  func_0x02600c80(System_Func<Collider,_Bounds>_TypeInfo);
				FUN_0460e190(pSVar65,pWVar67,Method_Wardraft_Dev_FenceSelfTest_<>c_<RunAll>b__21_2__,0);
				ppSVar24 = &Wardraft_Dev_FenceSelfTest_<>c.__9__21_2;
				*ppSVar24 = pSVar65;
				func_0x026009b8(ppSVar24,pSVar65);
			}
			uVar12 = FUN_031777f8(pSVar23,pSVar65,Method_System_Linq_Enumerable_Select<Collider,_Bounds>__);
			uVar12 = FUN_031819c0(uVar12,Method_System_Linq_Enumerable_ToList<Bounds>__);
			pWVar43 = this.__8__1;
			if (pWVar43 == null) goto code_r0x029374c8;
			fVar70 = pWVar43.top * 0.25;
			if (1.3 <= fVar70) {
				if (fVar70 <= 1.5) {
					if (lVar13 == 0) goto code_r0x029374c8;
					if (*(int *)(lVar13 + 0x18) == 4) {
						uVar25 = func_0x02600c80(System_Func<Bounds,_bool>_TypeInfo);
						FUN_046080c8(uVar25,pWVar43, Method_Wardraft_Dev_FenceSelfTest_<>c__DisplayClass21_0_<RunAll>b__3__,0);
						uVar53 = FUN_0314e62c(lVar13,uVar25,Method_System_Linq_Enumerable_All<Bounds>__);
						if ((uVar53 & 1) == 0) goto code_r0x02935784;
						pWVar43 = this.__8__1;
						uVar25 = func_0x02600c80(System_Func<Bounds,_bool>_TypeInfo);
						FUN_046080c8(uVar25,pWVar43, Method_Wardraft_Dev_FenceSelfTest_<>c__DisplayClass21_0_<RunAll>b__4__,0);
						bVar5 = FUN_0314e62c(uVar12,uVar25,Method_System_Linq_Enumerable_All<Bounds>__);
						bVar3 = (bool)(bVar5 & 1);
					}
					else {
						bVar3 = false;
					}
				}
				else {
					bVar3 = false;
				}
			}
			else {
		code_r0x02935784:
				bVar3 = false;
			}
			pSVar10 = func_0x02600adc(object___TypeInfo,4);
			uStack_160 = CONCAT44(uStack_160._4_4_,0x40800000);
			pIVar18 = func_0x02600b74(float_TypeInfo,&uStack_160);
			if (pSVar10 == null) goto code_r0x029374c8;
			if ((pIVar18 != null) && (lVar26 = func_0x02600b70(pIVar18,(((pSVar10.obj).klass)._1).element_class), lVar26 == 0)) goto code_r0x029374d0;
			if ((int)pSVar10.Length == 0) goto code_r0x029374cc;
			pSVar10[0] = pIVar18;
			func_0x026009b8(pSVar10.m_Items,pIVar18);
			if (this.__8__1 == null) goto code_r0x029374c8;
			uStack_178 = CONCAT44(uStack_178._4_4_,this.__8__1.top);
			pIVar18 = func_0x02600b74(float_TypeInfo,&uStack_178);
			if ((pIVar18 != null) && (lVar26 = func_0x02600b70(pIVar18,(((pSVar10.obj).klass)._1).element_class), lVar26 == 0)) goto code_r0x029374d0;
			if ((uint)pSVar10.Length < 2) goto code_r0x029374cc;
			pSVar10[1] = pIVar18;
			func_0x026009b8(pSVar10.m_Items + 1,pIVar18);
			fStack_164 = fVar70;
			pIVar18 = func_0x02600b74(float_TypeInfo,&fStack_164);
			if ((pIVar18 != null) && (lVar26 = func_0x02600b70(pIVar18,(((pSVar10.obj).klass)._1).element_class), lVar26 == 0)) goto code_r0x029374d0;
			if ((uint)pSVar10.Length < 3) goto code_r0x029374cc;
			pSVar10[2] = pIVar18;
			func_0x026009b8(pSVar10.m_Items + 2,pIVar18);
			pWVar43 = this.__8__1;
			uVar12 = func_0x02600c80(System_Func<Bounds,_string>_TypeInfo);
			pMVar39 = 0x0;
			FUN_046085f4(uVar12,pWVar43, Method_Wardraft_Dev_FenceSelfTest_<>c__DisplayClass21_0_<RunAll>b__5__);
			pSVar37 =  FUN_031747d8(lVar13,uVar12,Method_System_Linq_Enumerable_Select<Bounds,_string>__);
			pSVar21 = System_String.Join(", ",pSVar37);
			if ((pSVar21 != null) && (lVar13 = func_0x02600b70(pSVar21,(((pSVar10.obj).klass)._1).element_class), lVar13 == 0)) goto code_r0x029374d0;
			if ((uint)pSVar10.Length < 4) goto code_r0x029374cc;
			pSVar10[3] = pSVar21;
			func_0x026009b8(pSVar10.m_Items + 3,pSVar21);
			pSVar21 = System_String.Format("2. fence height {0:F1} m -> {1:F1} m (x{2:F2}); the 4 wire zones start at the new top ({3}), the barriers too",pSVar10);
			if (__this_04 == null) goto code_r0x029374c8;
			Wardraft_Dev_FenceSelfTest.Check(__this_04,bVar3,pSVar21,pMVar39);
			pUVar50 = func_0x02600adc(UnityEngine_Behaviour___TypeInfo,5);
			if (((__this_04 == null) || (__this_04.left == null)) || (pUVar27 = FUN_05461088(__this_04.left,"XRController",0), pUVar50 == null)) goto code_r0x029374c8;
			if (pUVar27 == null) {
		code_r0x02935ad4:
				pUVar27 = 0x0;
			}
			else {
				if ((((byte)UnityEngine_Behaviour_TypeInfo[0x130] <= (byte)pUVar27.klass[0x130]) && (*(UnityEngine_Behaviour_c **) (*(long *)(pUVar27.klass + 200) + (ulong)(byte)UnityEngine_Behaviour_TypeInfo[0x130] * 8 + -8) == UnityEngine_Behaviour_TypeInfo)) && (lVar13 = func_0x02600b70(pUVar27,(((pUVar50.obj).klass)._1).element_class), lVar13 == 0)) goto code_r0x029374d0;
				if ((byte)pUVar27.klass[0x130] < (byte)UnityEngine_Behaviour_TypeInfo[0x130]) goto code_r0x02935ad4;
				if (*(UnityEngine_Behaviour_c **) (*(long *)(pUVar27.klass + 200) + (ulong)(byte)UnityEngine_Behaviour_TypeInfo[0x130] * 8 + -8) != UnityEngine_Behaviour_TypeInfo) {
					pUVar27 = 0x0;
				}
			}
			if ((int)pUVar50.Length == 0) goto code_r0x029374cc;
			pUVar50[0] = pUVar27;
			func_0x026009b8();
			if (__this_04.right == null) goto code_r0x029374c8;
			pUVar27 = FUN_05461088(__this_04.right,"XRController",0);
			if (pUVar27 == null) {
		code_r0x02935b78:
				pUVar27 = 0x0;
			}
			else {
				if ((((byte)UnityEngine_Behaviour_TypeInfo[0x130] <= (byte)pUVar27.klass[0x130]) && (*(UnityEngine_Behaviour_c **) (*(long *)(pUVar27.klass + 200) + (ulong)(byte)UnityEngine_Behaviour_TypeInfo[0x130] * 8 + -8) == UnityEngine_Behaviour_TypeInfo)) && (lVar13 = func_0x02600b70(pUVar27,(((pUVar50.obj).klass)._1).element_class), lVar13 == 0)) goto code_r0x029374d0;
				if ((byte)pUVar27.klass[0x130] < (byte)UnityEngine_Behaviour_TypeInfo[0x130]) goto code_r0x02935b78;
				if (*(UnityEngine_Behaviour_c **) (*(long *)(pUVar27.klass + 200) + (ulong)(byte)UnityEngine_Behaviour_TypeInfo[0x130] * 8 + -8) != UnityEngine_Behaviour_TypeInfo) {
					pUVar27 = 0x0;
				}
			}
			if ((uint)pUVar50.Length < 2) goto code_r0x029374cc;
			pUVar50[1] = pUVar27;
			func_0x026009b8();
			if (__this_04.head == null) goto code_r0x029374c8;
			pUVar27 = FUN_05461088(__this_04.head,"TrackedPoseDriver",0);
			if (pUVar27 == null) {
		code_r0x02935c28:
				pUVar27 = 0x0;
			}
			else {
				if ((((byte)UnityEngine_Behaviour_TypeInfo[0x130] <= (byte)pUVar27.klass[0x130]) && (*(UnityEngine_Behaviour_c **) (*(long *)(pUVar27.klass + 200) + (ulong)(byte)UnityEngine_Behaviour_TypeInfo[0x130] * 8 + -8) == UnityEngine_Behaviour_TypeInfo)) && (lVar13 = func_0x02600b70(pUVar27,(((pUVar50.obj).klass)._1).element_class), lVar13 == 0)) goto code_r0x029374d0;
				if ((byte)pUVar27.klass[0x130] < (byte)UnityEngine_Behaviour_TypeInfo[0x130]) goto code_r0x02935c28;
				if (*(UnityEngine_Behaviour_c **) (*(long *)(pUVar27.klass + 200) + (ulong)(byte)UnityEngine_Behaviour_TypeInfo[0x130] * 8 + -8) != UnityEngine_Behaviour_TypeInfo) {
					pUVar27 = 0x0;
				}
			}
			if ((uint)pUVar50.Length < 3) goto code_r0x029374cc;
			pUVar50[2] = pUVar27;
			func_0x026009b8();
			if (__this_04.left == null) goto code_r0x029374c8;
			pUVar27 = FUN_05461088(__this_04.left,"QuestPoseMatch",0);
			if (pUVar27 == null) {
		code_r0x02935cd8:
				pUVar27 = 0x0;
			}
			else {
				if ((((byte)UnityEngine_Behaviour_TypeInfo[0x130] <= (byte)pUVar27.klass[0x130]) && (*(UnityEngine_Behaviour_c **) (*(long *)(pUVar27.klass + 200) + (ulong)(byte)UnityEngine_Behaviour_TypeInfo[0x130] * 8 + -8) == UnityEngine_Behaviour_TypeInfo)) && (lVar13 = func_0x02600b70(pUVar27,(((pUVar50.obj).klass)._1).element_class), lVar13 == 0)) goto code_r0x029374d0;
				if ((byte)pUVar27.klass[0x130] < (byte)UnityEngine_Behaviour_TypeInfo[0x130]) goto code_r0x02935cd8;
				if (*(UnityEngine_Behaviour_c **) (*(long *)(pUVar27.klass + 200) + (ulong)(byte)UnityEngine_Behaviour_TypeInfo[0x130] * 8 + -8) != UnityEngine_Behaviour_TypeInfo) {
					pUVar27 = 0x0;
				}
			}
			if ((uint)pUVar50.Length < 4) goto code_r0x029374cc;
			pUVar50[3] = pUVar27;
			func_0x026009b8();
			if (__this_04.right == null) goto code_r0x029374c8;
			pUVar27 = FUN_05461088(__this_04.right,"QuestPoseMatch",0);
			if (pUVar27 == null) {
		code_r0x02935d80:
				pUVar27 = 0x0;
			}
			else {
				if ((((byte)UnityEngine_Behaviour_TypeInfo[0x130] <= (byte)pUVar27.klass[0x130]) && (*(UnityEngine_Behaviour_c **) (*(long *)(pUVar27.klass + 200) + (ulong)(byte)UnityEngine_Behaviour_TypeInfo[0x130] * 8 + -8) == UnityEngine_Behaviour_TypeInfo)) && (lVar13 = func_0x02600b70(pUVar27,(((pUVar50.obj).klass)._1).element_class), lVar13 == 0)) goto code_r0x029374d0;
				if ((byte)pUVar27.klass[0x130] < (byte)UnityEngine_Behaviour_TypeInfo[0x130]) goto code_r0x02935d80;
				if (*(UnityEngine_Behaviour_c **) (*(long *)(pUVar27.klass + 200) + (ulong)(byte)UnityEngine_Behaviour_TypeInfo[0x130] * 8 + -8) != UnityEngine_Behaviour_TypeInfo) {
					pUVar27 = 0x0;
				}
			}
			if ((uint)pUVar50.Length < 5) goto code_r0x029374cc;
			pUVar50[4] = pUVar27;
			func_0x026009b8();
			ppUVar61 = &this._tracking_5__6;
			*ppUVar61 = pUVar50;
			func_0x026009b8(ppUVar61,pUVar50);
			pUVar50 = *ppUVar61;
			if (pUVar50 == null) goto code_r0x029374c8;
			if (0 < (int)pUVar50.Length) {
				uVar53 = 0;
				uVar44 = pUVar50.Length & 0xffffffff;
				do {
					if (uVar44 <= uVar53) goto code_r0x029374cc;
					pUVar58 = pUVar50[uVar53];
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar3 = UnityEngine_Object.op_Inequality(pUVar58,null);
					if (bVar3) {
						if (pUVar58 == null) goto code_r0x029374c8;
						UnityEngine_Behaviour.set_enabled(pUVar58,false);
					}
					uVar40 = (uint)pUVar50.Length;
					uVar44 = (ulong)uVar40;
					uVar53 = uVar53 + 1;
				} while ((long)uVar53 < (long)(int)uVar40);
			}
			pUVar51 = __this_04.head;
			if (pUVar51 == null) goto code_r0x029374c8;
			UnityEngine_Transform.set_localPosition(pUVar51,UnityEngine_Vector3.zeroVector);
			pUVar51 = __this_04.head;
			if (pUVar51 == null) goto code_r0x029374c8;
			UnityEngine_Transform.set_localRotation(pUVar51,UnityEngine_Quaternion.identityQuaternion);
			if (this._guard_5__5 == null) goto code_r0x029374c8;
			UnityEngine_Behaviour.set_enabled(this._guard_5__5,false);
			if (this._hazard_5__4 == null) goto code_r0x029374c8;
			UnityEngine_Behaviour.set_enabled(this._hazard_5__4,false);
			if ((UnityEngine_Application_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			iVar89 = UnityEngine_Application.get_targetFrameRate();
			this._oldT_5__7 = iVar89;
			iVar89 = UnityEngine_QualitySettings.get_vSyncCount();
			this._oldV_5__8 = iVar89;
			UnityEngine_QualitySettings.set_vSyncCount(0);
			UnityEngine_Application.set_targetFrameRate(0x5a);
			if (this._map_5__2 == null) goto code_r0x029374c8;
			pSVar10 = UnityEngine_Component.GetComponentsInChildren<object>(this._map_5__2,  Method_UnityEngine_Component_GetComponentsInChildren<Collider>__);
			if ((Wardraft_Dev_FenceSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Dev_FenceSelfTest_<>c_TypeInfo);
			}
			pSVar63 = Wardraft_Dev_FenceSelfTest_<>c.__9__21_6;
			if (pSVar63 == null) {
				if ((Wardraft_Dev_FenceSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Dev_FenceSelfTest_<>c_TypeInfo);
				}
				pWVar67 = Wardraft_Dev_FenceSelfTest_<>c.__9;
				pSVar63 =  func_0x02600c80(System_Func<Collider,_bool>_TypeInfo);
				System_Func<object,_bool>.ctor(pSVar63,pWVar67, (longlong)Method_Wardraft_Dev_FenceSelfTest_<>c_<RunAll>b__21_6__, 0x0);
				ppSVar22 = &Wardraft_Dev_FenceSelfTest_<>c.__9__21_6;
				*ppSVar22 = pSVar63;
				func_0x026009b8(ppSVar22,pSVar63);
			}
			pIVar18 = System_Linq_Enumerable.First<object>(pSVar10, pSVar63, Method_System_Linq_Enumerable_First<Collider>__);
			if (pIVar18 == null) goto code_r0x029374c8;
			value = FUN_054af994(pIVar18,0);
			if ((this._map_5__2 == null) || (pUVar51 = UnityEngine_Component.get_transform(this._map_5__2), pUVar51 == null)) goto code_r0x029374c8;
			UVar90 = UnityEngine_Transform.get_position(pUVar51);
			(this._cOrigin_5__9).x = UVar90.x + 400.0;
			(this._cOrigin_5__9).y = UVar90.y + 0.0;
			(this._cOrigin_5__9).z = UVar90.z + 0.0;
			pUVar28 = UnityEngine_GameObject.CreatePrimitive(3);
			ppUVar62 = &this._floor_5__10;
			*ppUVar62 = pUVar28;
			func_0x026009b8(ppUVar62,pUVar28);
			if (*ppUVar62 == null) goto code_r0x029374c8;
			UnityEngine_Object.set_name(*ppUVar62,"TestFloor");
			if ((*ppUVar62 == null) || (pUVar51 = UnityEngine_GameObject.get_transform(*ppUVar62), pUVar51 == null)) goto code_r0x029374c8;
			value_01.z = (this._cOrigin_5__9).z + 0.0;
			value_01.y = (this._cOrigin_5__9).y + -0.5;
			value_01.x = (this._cOrigin_5__9).x + 0.0;
			UnityEngine_Transform.set_position(pUVar51,value_01);
			if ((this._floor_5__10 == null) || (pUVar51 = UnityEngine_GameObject.get_transform(this._floor_5__10), pUVar51 == null)) goto code_r0x029374c8;
			value_02.z = 40.0;
			value_02.x = 40.0;
			value_02.y = 1.0;
			UnityEngine_Transform.set_localScale(pUVar51,value_02);
			pUVar28 = UnityEngine_GameObject.CreatePrimitive(3);
			ppUVar62 = &this._old_5__11;
			*ppUVar62 = pUVar28;
			func_0x026009b8(ppUVar62,pUVar28);
			if (*ppUVar62 == null) goto code_r0x029374c8;
			UnityEngine_Object.set_name(*ppUVar62,"OldWallCopy");
			if ((*ppUVar62 == null) || (pUVar51 = UnityEngine_GameObject.get_transform(*ppUVar62), pUVar51 == null)) goto code_r0x029374c8;
			value_03.z = (this._cOrigin_5__9).z + 10.5;
			value_03.y = (this._cOrigin_5__9).y + 2.0;
			value_03.x = (this._cOrigin_5__9).x + 0.0;
			UnityEngine_Transform.set_position(pUVar51,value_03);
			if ((this._old_5__11 == null) || (pUVar51 = UnityEngine_GameObject.get_transform(this._old_5__11), pUVar51 == null)) goto code_r0x029374c8;
			value_04.z = 1.0;
			value_04.x = 30.0;
			value_04.y = 4.0;
			UnityEngine_Transform.set_localScale(pUVar51,value_04);
			if ((*ppUVar62 == null) || (pUVar29 =  UnityEngine_GameObject.GetComponent<object>(*ppUVar62,  Method_UnityEngine_GameObject_GetComponent<Collider>__), pUVar29 == null)) goto code_r0x029374c8;
			UnityEngine_Collider.set_sharedMaterial(pUVar29,value);
			if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			UnityEngine_Physics.SyncTransforms();
			pSVar14 =  func_0x02600c80(System_Collections_Generic_List<float>_TypeInfo);
			System_Collections_Generic_List<float>.ctor(pSVar14,Method_System_Collections_Generic_List<float>__ctor__);
			this._fenceRise_5__12 = pSVar14;
			func_0x026009b8(&this._fenceRise_5__12,pSVar14);
			pSVar14 =  func_0x02600c80(System_Collections_Generic_List<float>_TypeInfo);
			System_Collections_Generic_List<float>.ctor(pSVar14,Method_System_Collections_Generic_List<float>__ctor__);
			this._oldRise_5__13 = pSVar14;
			func_0x026009b8(&this._oldRise_5__13,pSVar14);
			this._rep_5__24 = 0;
			break;
		case 3:
			this.__1__state = -1;
			fVar70 = (this._cOrigin_5__9).x;
			fVar78 = (this._cOrigin_5__9).y;
			fVar81 = (this._cOrigin_5__9).z;
			iVar89 = this._rep_5__24;
			pWVar41 = this.__8__2;
			UVar90 = UnityEngine_Vector3.forwardVector;
			pSVar30 = func_0x02600c80(System_Action<float>_TypeInfo);
			pMVar39 = Method_Wardraft_Dev_FenceSelfTest_<>c__DisplayClass21_1_<RunAll>b__13__;
			FUN_0443463c(pSVar30,pWVar41, Method_Wardraft_Dev_FenceSelfTest_<>c__DisplayClass21_1_<RunAll>b__13__,0);
			if (__this_04 == null) goto code_r0x029374c8;
			ground.x = fVar70 + (float)iVar89 * 8.0 + -8.0;
			ground.y = fVar78 + 0.0;
			ground.z = fVar81 + 9.55;
			pSVar31 = Wardraft_Dev_FenceSelfTest.Climb(__this_04,ground,UVar90,pSVar30,pMVar39);
			this.__2__current = pSVar31;
			func_0x026009b8(&this.__2__current,pSVar31);
			iVar89 = 4;
			goto code_r0x02937478;
		case 4:
			ppWVar56 = &this.__8__2;
			pWVar41 = *ppWVar56;
			this.__1__state = -1;
			pMVar39 = Method_System_Collections_Generic_List<float>_Add__;
			if ((pWVar41 == null) || (pSVar14 = this._fenceRise_5__12, pSVar14 == null)) goto code_r0x029374c8;
			fVar70 = pWVar41.rf;
			pSVar49 = pSVar14._items;
			pSVar14._version = pSVar14._version + 1;
			if (pSVar49 == null) goto code_r0x029374c8;
			uVar40 = pSVar14._size;
			if (uVar40 < (uint)pSVar49.Length) {
				pSVar14._size = uVar40 + 1;
				pSVar49[(int)uVar40] = fVar70;
			}
			else {
				System_Collections_Generic_List<float>.AddWithResize(pSVar14,fVar70, *(MethodInfo_359477C **)(*(long *)(*(long *)(pMVar39 + 0x20) + 0xc0) + 0x70));
				pWVar41 = *ppWVar56;
				if (pWVar41 == null) goto code_r0x029374c8;
			}
			pMVar39 = Method_System_Collections_Generic_List<float>_Add__;
			pSVar14 = this._oldRise_5__13;
			if (pSVar14 == null) goto code_r0x029374c8;
			fVar70 = pWVar41.ro;
			pSVar49 = pSVar14._items;
			pSVar14._version = pSVar14._version + 1;
			if (pSVar49 == null) goto code_r0x029374c8;
			uVar40 = pSVar14._size;
			if (uVar40 < (uint)pSVar49.Length) {
				pSVar14._size = uVar40 + 1;
				pSVar49[(int)uVar40] = fVar70;
			}
			else {
				System_Collections_Generic_List<float>.AddWithResize(pSVar14,fVar70, *(MethodInfo_359477C **)(*(long *)(*(long *)(pMVar39 + 0x20) + 0xc0) + 0x70));
			}
			this.__8__2 = 0x0;
			func_0x026009b8(ppWVar56,0);
			iVar89 = this._rep_5__24 + 1;
			this._rep_5__24 = iVar89;
			if (2 < iVar89) {
				pSVar14 = this._fenceRise_5__12;
				pSVar2 = this._oldRise_5__13;
				if ((Wardraft_Dev_FenceSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				__this_03 = Wardraft_Dev_FenceSelfTest_<>c.__9__21_7;
				if (__this_03 == null) {
					if ((Wardraft_Dev_FenceSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pWVar67 = Wardraft_Dev_FenceSelfTest_<>c.__9;
					__this_03 =  func_0x02600c80(System_Func<float,_float,_float>_TypeInfo);
					System_Func<float,_float,_float>.ctor(__this_03,pWVar67, (longlong)Method_Wardraft_Dev_FenceSelfTest_<>c_<RunAll>b__21_7__, 0x0);
					ppSVar34 = &Wardraft_Dev_FenceSelfTest_<>c.__9__21_7;
					*ppSVar34 = __this_03;
					func_0x026009b8(ppSVar34,__this_03);
				}
				source =  FUN_031842dc(pSVar14,pSVar2,__this_03, Method_System_Linq_Enumerable_Zip<float,_float,_float>__);
				fVar70 = System_Linq_Enumerable.Max(source);
				pSVar14 = this._fenceRise_5__12;
				if ((Wardraft_Dev_FenceSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				__this_02 = Wardraft_Dev_FenceSelfTest_<>c.__9__21_8;
				if (__this_02 == null) {
					if ((Wardraft_Dev_FenceSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pWVar67 = Wardraft_Dev_FenceSelfTest_<>c.__9;
					__this_02 = func_0x02600c80(System_Func<float,_bool>_TypeInfo);
					System_Func<float,_bool>.ctor(__this_02,pWVar67, (longlong)Method_Wardraft_Dev_FenceSelfTest_<>c_<RunAll>b__21_8__, 0x0);
					ppSVar35 = &Wardraft_Dev_FenceSelfTest_<>c.__9__21_8;
					*ppSVar35 = __this_02;
					func_0x026009b8(ppSVar35,__this_02);
				}
				bVar5 = FUN_0314f308(pSVar14,__this_02,Method_System_Linq_Enumerable_All<float>__);
				pSVar14 = this._fenceRise_5__12;
				if ((Wardraft_Dev_FenceSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pSVar33 = "3. 4 climbing strokes: fence {0} m vs the old wall {1} m (worst difference {2:F1} cm)";
				pSVar21 = " / ";
				pSVar68 = Wardraft_Dev_FenceSelfTest_<>c.__9__21_9;
				if (pSVar68 == null) {
					if ((Wardraft_Dev_FenceSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pWVar67 = Wardraft_Dev_FenceSelfTest_<>c.__9;
					pSVar68 =  func_0x02600c80(System_Func<float,_string>_TypeInfo);
					FUN_0463af34(pSVar68,pWVar67,Method_Wardraft_Dev_FenceSelfTest_<>c_<RunAll>b__21_9__,0);
					ppSVar36 = &Wardraft_Dev_FenceSelfTest_<>c.__9__21_9;
					*ppSVar36 = pSVar68;
					func_0x026009b8(ppSVar36,pSVar68);
				}
				pSVar37 =  FUN_03178f98(pSVar14,pSVar68,Method_System_Linq_Enumerable_Select<float,_string>__);
				pSVar21 = System_String.Join(pSVar21,pSVar37);
				pSVar14 = this._oldRise_5__13;
				if ((Wardraft_Dev_FenceSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Dev_FenceSelfTest_<>c_TypeInfo);
				}
				pSVar38 = " / ";
				pSVar68 = Wardraft_Dev_FenceSelfTest_<>c.__9__21_10;
				if (pSVar68 == null) {
					if ((Wardraft_Dev_FenceSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(Wardraft_Dev_FenceSelfTest_<>c_TypeInfo);
					}
					pWVar67 = Wardraft_Dev_FenceSelfTest_<>c.__9;
					pSVar68 =  func_0x02600c80(System_Func<float,_string>_TypeInfo);
					FUN_0463af34(pSVar68,pWVar67,Method_Wardraft_Dev_FenceSelfTest_<>c_<RunAll>b__21_10__,0);
					ppSVar36 = &Wardraft_Dev_FenceSelfTest_<>c.__9__21_10;
					*ppSVar36 = pSVar68;
					func_0x026009b8(ppSVar36,pSVar68);
				}
				pSVar37 =  FUN_03178f98(pSVar14,pSVar68,Method_System_Linq_Enumerable_Select<float,_string>__);
				pSVar38 = System_String.Join(pSVar38,pSVar37);
				uStack_160 = CONCAT44(uStack_160._4_4_,fVar70 * 100.0);
				pIVar18 = func_0x02600b74(float_TypeInfo,&uStack_160);
				pSVar21 = System_String.Format(pSVar33,pSVar21,pSVar38,pIVar18);
				if (__this_04 == null) goto code_r0x029374c8;
				Wardraft_Dev_FenceSelfTest.Check(__this_04,(bool)(fVar70 < 0.04 & bVar5),pSVar21,pIVar18);
				pUVar58 = this._floor_5__10;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				UnityEngine_Object.Destroy(pUVar58);
				UnityEngine_Object.Destroy(this._old_5__11);
				Wardraft_Dev_FenceSelfTest.HandsHome(__this_04,method_00);
				if (this._hazard_5__4 == null) goto code_r0x029374c8;
				UnityEngine_Behaviour.set_enabled(this._hazard_5__4,true);
				if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				this._core_5__14 = Wardraft_Combat_CombatNetwork._Main_k__BackingField;
				func_0x026009b8(&this._core_5__14);
				pWVar43 = this.__8__1;
				if (pWVar43 == null) goto code_r0x029374c8;
				fVar78 = (pWVar43.A).center.x;
				fVar81 = (pWVar43.A).groundY;
				fVar84 = pWVar43.top;
				fVar70 = Wardraft_Maps_PlayableArea.get_MaxZ(&pWVar43.A);
				fVar78 = fVar78 + 7.0;
				fVar81 = fVar81 + fVar84 + -0.3;
				(this._hp_5__15).x = fVar78;
				(this._hp_5__15).y = fVar81;
				(this._hp_5__15).z = fVar70 + -0.9;
				pGVar57 = __this_04.loco;
				if ((Wardraft_Player_LocomotionTeleport_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				headPosition_00.y = fVar81;
				headPosition_00.x = fVar78;
				headPosition_00.z = fVar70 + -0.9;
				Wardraft_Player_LocomotionTeleport.TeleportHead(pGVar57,headPosition_00,0.0);
				Wardraft_Player_LocomotionTeleport.SetFrozen(__this_04.loco,true);
				if (this._hazard_5__4 == null) goto code_r0x029374c8;
				this._ticks0_5__16 = this._hazard_5__4._Ticks_k__BackingField;
				if (this._core_5__14 == null) goto code_r0x029374c8;
				this._hp0_5__17 = this._core_5__14._LocalHealth_k__BackingField;
				fVar70 = UnityEngine_Time.get_time();
				this._t_5__18 = fVar70;
				goto code_r0x02937210;
			}
			break;
		case 5:
			this.__1__state = -1;
		code_r0x02937210:
			fVar70 = UnityEngine_Time.get_time();
			if (fVar70 - this._t_5__18 < 0.3) {
				if (((__this_04 != null) && (__this_04.loco != null)) && (pWVar43 = this.__8__1, pWVar43 != null)) {
					pUVar51 = __this_04.loco.rightHandFollower;
					fVar78 = (this._hp_5__15).x;
					fVar81 = (pWVar43.A).groundY;
					fVar84 = pWVar43.top;
					fVar70 = Wardraft_Maps_PlayableArea.get_MaxZ(&pWVar43.A);
					if (pUVar51 == null) goto code_r0x029374c8;
					value_05.z = fVar70 + 0.2;
					value_05.y = fVar81 + fVar84 + 0.25;
					value_05.x = fVar78;
					UnityEngine_Transform.set_position(pUVar51,value_05);
					this.__2__current = 0x0;
					func_0x026009b8(&this.__2__current,0);
					iVar89 = 5;
					goto code_r0x02937478;
				}
				goto code_r0x029374c8;
			}
			pWVar47 = this._hazard_5__4;
			if (pWVar47 == null) goto code_r0x029374c8;
			if (pWVar47._Ticks_k__BackingField - this._ticks0_5__16 == 1) {
				if (this._core_5__14 == null) goto code_r0x029374c8;
				if (this._hp0_5__17 - this._core_5__14._LocalHealth_k__BackingField != 10) goto code_r0x029372fc;
				bVar3 = System_String.op_Equality(pWVar47._LastPart_k__BackingField,"right hand");
			}
			else {
		code_r0x029372fc:
				bVar3 = false;
			}
			if (this.__8__1 != null) {
				uStack_160 = CONCAT44(uStack_160._4_4_,this.__8__1.top + 0.25);
				pIVar18 = func_0x02600b74(float_TypeInfo,&uStack_160);
				if (this._hazard_5__4 == null) goto code_r0x029374c8;
				uStack_178 = CONCAT44(uStack_178._4_4_, this._hazard_5__4._Ticks_k__BackingField - this._ticks0_5__16);
				pIVar19 = func_0x02600b74(int_TypeInfo,&uStack_178);
				if (this._core_5__14 == null) goto code_r0x029374c8;
				fStack_164 = (float)(this._hp0_5__17 - this._core_5__14._LocalHealth_k__BackingField);
				pIVar20 = func_0x02600b74(int_TypeInfo,&fStack_164);
				pSVar21 = System_String.Format("4. hand in the wire at the NEW top ({0:F2} m): {1} tick, {2} damage, cause BarbedWire",pIVar18,pIVar19,pIVar20);
				if (__this_04 == null) goto code_r0x029374c8;
				Wardraft_Dev_FenceSelfTest.Check(__this_04,bVar3,pSVar21,pIVar20);
				if (__this_04.loco == null) goto code_r0x029374c8;
				pUVar51 = __this_04.loco.rightHandFollower;
				uVar79 = (this._hp_5__15).x;
				uVar80 = (this._hp_5__15).y;
				fVar70 = (this._hp_5__15).z;
				if (pUVar51 == null) goto code_r0x029374c8;
				pUVar48 = UnityEngine_Vector3_TypeInfo.static_fields;
				uVar76 = (pUVar48.backVector).x;
				uVar77 = (pUVar48.backVector).y;
				value_06.z = fVar70 + (pUVar48.backVector).z * 0.4;
				value_06.x = (float)uVar79 + (float)uVar76 * 0.4;
				value_06.y = (float)uVar80 + (float)uVar77 * 0.4;
				UnityEngine_Transform.set_position(pUVar51,value_06);
				pIVar18 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
				UnityEngine_WaitForSeconds.ctor(pIVar18,0.6);
				this.__2__current = pIVar18;
				func_0x026009b8(&this.__2__current,pIVar18);
				iVar89 = 6;
				goto code_r0x02937478;
			}
			goto code_r0x029374c8;
		case 6:
			this.__1__state = -1;
			if (__this_04 == null) goto code_r0x029374c8;
			pGVar57 = __this_04.loco;
			if ((Wardraft_Player_LocomotionTeleport_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Player_LocomotionTeleport_TypeInfo,method);
			}
			Wardraft_Player_LocomotionTeleport.SetFrozen(pGVar57,false);
			pWVar43 = this.__8__1;
			if (pWVar43 == null) goto code_r0x029374c8;
			fVar78 = (pWVar43.A).center.x;
			fVar81 = (pWVar43.A).groundY;
			fVar70 = Wardraft_Maps_PlayableArea.get_MaxZ(&pWVar43.A);
			fVar78 = fVar78 + -7.0;
			UVar91.y = fVar81 + 4.0 + -0.3;
			UVar91.z = fVar70 + -0.9;
			(this._lowHead_5__19).x = fVar78;
			(this._lowHead_5__19).y = UVar91.y;
			(this._lowHead_5__19).z = UVar91.z;
			UVar91.x = fVar78;
			Wardraft_Player_LocomotionTeleport.TeleportHead(__this_04.loco,UVar91,0.0);
			Wardraft_Player_LocomotionTeleport.SetFrozen(__this_04.loco,true);
			if (this._hazard_5__4 == null) goto code_r0x029374c8;
			this._ticks0_5__16 = this._hazard_5__4._Ticks_k__BackingField;
			if (this._core_5__14 == null) goto code_r0x029374c8;
			this._hp0_5__17 = this._core_5__14._LocalHealth_k__BackingField;
			fVar70 = UnityEngine_Time.get_time();
			this._t_5__18 = fVar70;
			goto code_r0x0293477c;
		case 7:
			this.__1__state = -1;
		code_r0x0293477c:
			fVar70 = UnityEngine_Time.get_time();
			if (fVar70 - this._t_5__18 < 0.8) {
				if (((__this_04 == null) || (__this_04.loco == null)) || (pWVar43 = this.__8__1, pWVar43 == null)) goto code_r0x029374c8;
				pUVar51 = __this_04.loco.rightHandFollower;
				fVar78 = (this._lowHead_5__19).x;
				fVar81 = (pWVar43.A).groundY;
				fVar70 = Wardraft_Maps_PlayableArea.get_MaxZ(&pWVar43.A);
				if (pUVar51 == null) goto code_r0x029374c8;
				value_00.z = fVar70 + -0.01;
				value_00.y = fVar81 + 4.0 + 0.25;
				value_00.x = fVar78;
				UnityEngine_Transform.set_position(pUVar51,value_00);
				this.__2__current = 0x0;
				func_0x026009b8(&this.__2__current,0);
				iVar89 = 7;
				goto code_r0x02937478;
			}
			if (this._hazard_5__4 != null) {
				if (this._hazard_5__4._Ticks_k__BackingField == this._ticks0_5__16) {
					if (this._core_5__14 == null) goto code_r0x029374c8;
					bVar3 = this._core_5__14._LocalHealth_k__BackingField == this._hp0_5__17;
				}
				else {
					bVar3 = false;
				}
				uStack_160 = CONCAT44(uStack_160._4_4_,0x40880000);
				pIVar18 = func_0x02600b74(float_TypeInfo,&uStack_160);
				if (this._hazard_5__4 != null) {
					uStack_178 = CONCAT44(uStack_178._4_4_, this._hazard_5__4._Ticks_k__BackingField - this._ticks0_5__16);
					pIVar19 = func_0x02600b74(int_TypeInfo,&uStack_178);
					pMVar39 = 0x0;
					pSVar21 = System_String.Format("4. hand on the fence at the OLD top height ({0:F2} m): no wire there ({1} ticks)",pIVar18,pIVar19);
					if (__this_04 != null) {
						Wardraft_Dev_FenceSelfTest.Check(__this_04,bVar3,pSVar21,pMVar39);
						pGVar57 = __this_04.loco;
						if ((Wardraft_Player_LocomotionTeleport_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						Wardraft_Player_LocomotionTeleport.SetFrozen(pGVar57,false);
						if (this._hazard_5__4 != null) {
							UnityEngine_Behaviour.set_enabled(this._hazard_5__4,false);
							if (this._zone_5__3 != null) {
								pWVar43 = this.__8__1;
								this._pb0_5__20 = this._zone_5__3._PutBacks_k__BackingField;
								if (pWVar43 != null) {
									pGVar57 = __this_04.loco;
									fVar78 = (pWVar43.A).center.x;
									fVar81 = (pWVar43.A).groundY;
									fVar70 = Wardraft_Maps_PlayableArea.get_MaxZ(&pWVar43.A);
									headPosition.y = fVar81 + 4.0 + 0.2;
									headPosition.z = fVar70 + -0.2;
									headPosition.x = fVar78 + 3.0;
									Wardraft_Player_LocomotionTeleport.TeleportHead(pGVar57,headPosition,0.0);
									this._rep_5__24 = 0;
		code_r0x02934df4:
									this.__2__current = 0x0;
									func_0x026009b8(&this.__2__current,0);
									iVar89 = 8;
									goto code_r0x02937478;
								}
							}
						}
					}
				}
			}
			goto code_r0x029374c8;
		case 8:
			this.__1__state = -1;
			iVar89 = this._rep_5__24 + 1;
			this._rep_5__24 = iVar89;
			if (2 < iVar89) {
				if (((this._zone_5__3 == null) || (this._notAtOld_5__21 = this._zone_5__3._PutBacks_k__BackingField == this._pb0_5__20, __this_04 == null)) || (pWVar43 = this.__8__1, pWVar43 == null)) goto code_r0x029374c8;
				pGVar57 = __this_04.loco;
				fVar78 = (pWVar43.A).center.x;
				fVar81 = (pWVar43.A).groundY;
				fVar84 = pWVar43.top;
				fVar70 = Wardraft_Maps_PlayableArea.get_MaxZ(&pWVar43.A);
				if ((Wardraft_Player_LocomotionTeleport_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				UVar92.y = fVar81 + fVar84 + -0.2;
				UVar92.x = fVar78 + 3.0;
				UVar92.z = fVar70 + -0.2;
				Wardraft_Player_LocomotionTeleport.TeleportHead(pGVar57,UVar92,0.0);
				this._rep_5__24 = 0;
		code_r0x029348e0:
				this.__2__current = 0x0;
				func_0x026009b8(&this.__2__current,0);
				iVar89 = 9;
				goto code_r0x02937478;
			}
			goto code_r0x02934df4;
		case 9:
			this.__1__state = -1;
			iVar89 = this._rep_5__24 + 1;
			this._rep_5__24 = iVar89;
			if (iVar89 < 3) goto code_r0x029348e0;
			if (this._zone_5__3 == null) goto code_r0x029374c8;
			if (this._pb0_5__20 < this._zone_5__3._PutBacks_k__BackingField) {
				pWVar43 = this.__8__1;
				if (((pWVar43 == null) || (__this_04 == null)) || (__this_04.head == null)) goto code_r0x029374c8;
				UVar90 = UnityEngine_Transform.get_position(__this_04.head);
				fVar70 = Wardraft_Maps_PlayableArea.DistanceToWall(&pWVar43.A,UVar90);
				bVar3 = 0.75 <= fVar70;
			}
			else {
				bVar3 = false;
			}
			bVar4 = this._notAtOld_5__21;
			uStack_178 = CONCAT71(uStack_178._1_7_,bVar4);
			pIVar18 = func_0x02600b74(bool_TypeInfo,&uStack_178);
			fStack_164 = (float)CONCAT31(fStack_164._1_3_,bVar3);
			pIVar19 = func_0x02600b74(bool_TypeInfo,&fStack_164);
			pWVar43 = this.__8__1;
			if (((pWVar43 == null) || (__this_04 == null)) || (__this_04.head == null)) goto code_r0x029374c8;
			UVar90 = UnityEngine_Transform.get_position(__this_04.head);
			fVar70 = Wardraft_Maps_PlayableArea.DistanceToWall(&pWVar43.A,UVar90);
			uStack_160 = CONCAT44(uStack_160._4_4_,fVar70);
			pIVar20 = func_0x02600b74(float_TypeInfo,&uStack_160);
			pSVar21 = System_String.Format("5. barrier zone: a head at the old top (4.2 m) by the fence is left alone ({0}); near the NEW top it is put back inside ({1}, {2:F2} m from the face)",pIVar18,pIVar19,pIVar20);
			Wardraft_Dev_FenceSelfTest.Check(__this_04,(bool)(bVar4 & bVar3),pSVar21,pIVar20);
			if (this._guard_5__5 == null) goto code_r0x029374c8;
			UnityEngine_Behaviour.set_enabled(this._guard_5__5,true);
			if (this._guard_5__5 == null) goto code_r0x029374c8;
			pWVar43 = this.__8__1;
			this._r0_5__22 = this._guard_5__5._Rescues_k__BackingField;
			if (pWVar43 == null) goto code_r0x029374c8;
			pGVar57 = __this_04.loco;
			fVar78 = (pWVar43.A).center.x;
			fVar81 = (pWVar43.A).groundY;
			fVar70 = Wardraft_Maps_PlayableArea.get_MaxZ(&pWVar43.A);
			if ((Wardraft_Player_LocomotionTeleport_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			UVar90.y = fVar81 + 2.0;
			UVar90.x = fVar78;
			UVar90.z = fVar70 + 3.0;
			Wardraft_Player_LocomotionTeleport.TeleportHead(pGVar57,UVar90,0.0);
			fVar70 = UnityEngine_Time.get_time();
			this._tw_5__23 = fVar70;
			goto code_r0x02934fbc;
		case 10:
			this.__1__state = -1;
		code_r0x02934fbc:
			pWVar42 = this._guard_5__5;
			if (pWVar42 == null) goto code_r0x029374c8;
			if (pWVar42._Rescues_k__BackingField == this._r0_5__22) {
				fVar70 = UnityEngine_Time.get_time();
				if (fVar70 - this._tw_5__23 < 1.0) {
					this.__2__current = 0x0;
					func_0x026009b8(&this.__2__current,0);
					iVar89 = 10;
					goto code_r0x02937478;
				}
				pWVar42 = this._guard_5__5;
				if (pWVar42 == null) goto code_r0x029374c8;
			}
			if (this._r0_5__22 < pWVar42._Rescues_k__BackingField) {
				pWVar43 = this.__8__1;
				if (((pWVar43 == null) || (__this_04 == null)) || (__this_04.head == null)) goto code_r0x029374c8;
				UVar90 = UnityEngine_Transform.get_position(__this_04.head);
				bVar3 = Wardraft_Maps_PlayableArea.IsEscaped(&pWVar43.A,UVar90);
				pWVar42 = this._guard_5__5;
				if (pWVar42 == null) goto code_r0x029374c8;
				bVar3 = !bVar3;
			}
			else {
				bVar3 = false;
			}
			pMVar39 = 0x0;
			pSVar21 = System_String.Concat("5. escape net: a head 3 m outside the fence is put back on a spawn (",pWVar42._LastReason_k__BackingField, ")");
			if (__this_04 != null) {
				Wardraft_Dev_FenceSelfTest.Check(__this_04,bVar3,pSVar21,pMVar39);
				if (this._hazard_5__4 != null) {
					UnityEngine_Behaviour.set_enabled(this._hazard_5__4,true);
					pUVar50 = this._tracking_5__6;
					if (pUVar50 != null) {
						if (0 < (int)pUVar50.Length) {
							uVar53 = 0;
							uVar44 = pUVar50.Length & 0xffffffff;
							do {
								if (uVar44 <= uVar53) goto code_r0x029374cc;
								pUVar58 = pUVar50[uVar53];
								if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								bVar3 = UnityEngine_Object.op_Inequality(pUVar58,null);
								if (bVar3) {
									if (pUVar58 == null) goto code_r0x029374c8;
									UnityEngine_Behaviour.set_enabled(pUVar58,true);
								}
								uVar40 = (uint)pUVar50.Length;
								uVar44 = (ulong)uVar40;
								uVar53 = uVar53 + 1;
							} while ((long)uVar53 < (long)(int)uVar40);
						}
						UnityEngine_QualitySettings.set_vSyncCount(this._oldV_5__8);
						iVar89 = this._oldT_5__7;
						if ((UnityEngine_Application_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						UnityEngine_Application.set_targetFrameRate(iVar89);
						pMVar39 = extraout_x1_01;
		code_r0x0293515c:
						Wardraft_Dev_FenceSelfTest.Finish(__this_04,pMVar39);
						return false;
					}
				}
			}
			goto code_r0x029374c8;
		}
		pWVar41 =  func_0x02600c80(Wardraft_Dev_FenceSelfTest_<>c__DisplayClass21_1_TypeInfo);
		System_Object.ctor(pWVar41);
		ppWVar56 = &this.__8__2;
		*ppWVar56 = pWVar41;
		func_0x026009b8(ppWVar56,pWVar41);
		pWVar41 = *ppWVar56;
		if (pWVar41 != null) {
			pWVar41.rf = 0.0;
			pWVar41.ro = 0.0;
			pWVar43 = this.__8__1;
			if (pWVar43 != null) {
				fVar70 = (pWVar43.A).center.x;
				fVar78 = (pWVar43.A).center.y;
				fVar81 = (pWVar43.A).center.z;
				fVar84 = (pWVar43.A).size.y;
				iVar89 = this._rep_5__24;
				if (cRam0000000005e09133 == '\0') {
					func_0x02600a0c(&UnityEngine_Vector3_TypeInfo);
					cRam0000000005e09133 = '\x01';
					pWVar41 = *ppWVar56;
				}
				UVar90 = UnityEngine_Vector3.forwardVector;
				pSVar30 = func_0x02600c80(System_Action<float>_TypeInfo);
				pMVar39 = Method_Wardraft_Dev_FenceSelfTest_<>c__DisplayClass21_1_<RunAll>b__12__;
				FUN_0443463c(pSVar30,pWVar41, Method_Wardraft_Dev_FenceSelfTest_<>c__DisplayClass21_1_<RunAll>b__12__,0);
				if (__this_04 != null) {
					ground_00.x = fVar70 + (float)iVar89 * 15.0 + -20.0;
					ground_00.y = fVar78 + 0.0;
					ground_00.z = fVar81 + fVar84 * 0.5 + -0.45;
					pSVar31 = Wardraft_Dev_FenceSelfTest.Climb(__this_04,ground_00,UVar90,pSVar30,pMVar39);
					this.__2__current = pSVar31;
					func_0x026009b8(&this.__2__current,pSVar31);
					iVar89 = 3;
		code_r0x02937478:
					this.__1__state = iVar89;
					return true;
				}
			}
		}
		code_r0x029374c8:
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_FenceSelfTest_<RunAll>d__21_System_Collections_IEnumerator_Reset__);
		FUN_02600b5c(__this_00,uVar1);
	}

	[DebuggerHidden]
	private object System.Collections.IEnumerator.get_Current()
	{
		return this.__2__current;
	}
}

// Namespace: Wardraft.Dev
public class FenceSelfTest : MonoBehaviour // TypeDefIndex: 930
{
	// Fields
	[CompilerGenerated]
	private static bool <Running>k__BackingField; // 0x0
	[CompilerGenerated]
	private static string <LastReport>k__BackingField; // 0x8
	[CompilerGenerated]
	private static int <Failures>k__BackingField; // 0x10
	public const float OldTop = 4;
	private StringBuilder log; // 0x20
	private Player loco; // 0x28
	private Transform head; // 0x30
	private Transform left; // 0x38
	private Transform right; // 0x40
	private Rigidbody rb; // 0x48
	public static string LastFenceLook; // 0x18
	private const float CoilOutL = 0.12;

	// Properties
	public static bool Running { get; set; }
	public static string LastReport { get; set; }
	public static int Failures { get; set; }

	// Methods

	[CompilerGenerated]
	public static bool get_Running()
	{
		if ((Wardraft_Dev_FenceSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_FenceSelfTest._Running_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_Running(bool value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_FenceSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_FenceSelfTest_TypeInfo,method);
		}
		Wardraft_Dev_FenceSelfTest._Running_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public static string get_LastReport()
	{
		if ((Wardraft_Dev_FenceSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_FenceSelfTest._LastReport_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_LastReport(string value)
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		System_String_o **ppSVar4;
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_FenceSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_FenceSelfTest_TypeInfo,method);
		}
		ppSVar4 = &Wardraft_Dev_FenceSelfTest._LastReport_k__BackingField;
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
		if ((Wardraft_Dev_FenceSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_FenceSelfTest._Failures_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_Failures(int value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_FenceSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_FenceSelfTest_TypeInfo,method);
		}
		Wardraft_Dev_FenceSelfTest._Failures_k__BackingField = value;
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

		if ((Wardraft_Dev_FenceSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_FenceSelfTest_TypeInfo,method);
			method = extraout_x1_00;
		}
		if ((Wardraft_Dev_FenceSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_FenceSelfTest_TypeInfo,method);
			method = extraout_x1_02;
		}
		if (Wardraft_Dev_FenceSelfTest._Running_k__BackingField == false) {
			if ((UnityEngine_Application_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Application_TypeInfo,method);
			}
			bVar1 = UnityEngine_Application.get_isPlaying();
			if (bVar1) {
				pSVar2 = Wardraft_Dev_FenceSelfTest.RunAll(this,method_00);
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
			if ((Wardraft_Dev_FenceSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Dev_FenceSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			iVar1 = Wardraft_Dev_FenceSelfTest._Failures_k__BackingField;
			if ((Wardraft_Dev_FenceSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_Dev_FenceSelfTest._Failures_k__BackingField = iVar1 + 1;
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

	[IteratorStateMachine(typeof(FenceSelfTest.<RunAll>d__21))]
	private IEnumerator RunAll()
	{
		System_Collections_IEnumerator_o *__this_00;
		MethodInfo *extraout_x1;

		__this_00 =  func_0x02600c80(Wardraft_Dev_FenceSelfTest_<RunAll>d__21_TypeInfo,method);
		System_Object.ctor(__this_00);
		*(undefined4 *)&__this_00.field_0x10 = 0;
		__this_00[1].monitor = this;
		func_0x026009b8(&__this_00[1].monitor,this);
		return __this_00;
	}

	[IteratorStateMachine(typeof(FenceSelfTest.<FenceLooks>d__22))]
	private IEnumerator FenceLooks(MapDefinition map, float top)
	{
		System_Collections_IEnumerator_o *__this_00;

		__this_00 =  func_0x02600c80(Wardraft_Dev_FenceSelfTest_<FenceLooks>d__22_TypeInfo);
		System_Object.ctor(__this_00);
		*(undefined4 *)&__this_00.field_0x10 = 0;
		__this_00[4].monitor = this;
		func_0x026009b8(&__this_00[4].monitor,this);
		__this_00[1].monitor = map;
		func_0x026009b8(&__this_00[1].monitor,map);
		*(float *)&__this_00[4].klass = top;
		return __this_00;
	}

	[IteratorStateMachine(typeof(FenceSelfTest.<Climb>d__25))]
	private IEnumerator Climb(Vector3 ground, Vector3 toWall, Action<float> rise)
	{
		System_Collections_IEnumerator_o *__this_00;

		__this_00 =  func_0x02600c80(Wardraft_Dev_FenceSelfTest_<Climb>d__25_TypeInfo);
		System_Object.ctor(__this_00);
		*(undefined4 *)&__this_00.field_0x10 = 0;
		__this_00[1].monitor = this;
		func_0x026009b8(&__this_00[1].monitor,this);
		*(float *)&__this_00[1].field_0x10 = ground.x;
		*(float *)&__this_00[1].field_0x14 = ground.y;
		*(float *)&__this_00[2].klass = ground.z;
		*(float *)((long)&__this_00[2].klass + 4) = toWall.x;
		*(float *)&__this_00[2].monitor = toWall.y;
		*(float *)((long)&__this_00[2].monitor + 4) = toWall.z;
		__this_00[3].klass = rise;
		func_0x026009b8(__this_00 + 3,rise);
		return __this_00;
	}

	[IteratorStateMachine(typeof(FenceSelfTest.<MoveHand>d__26))]
	private IEnumerator MoveHand(Transform hand, Vector3 targetOffset, float seconds, Action each)
	{
		System_Collections_IEnumerator_o *__this_00;

		__this_00 =  func_0x02600c80(Wardraft_Dev_FenceSelfTest_<MoveHand>d__26_TypeInfo);
		System_Object.ctor(__this_00);
		*(undefined4 *)&__this_00.field_0x10 = 0;
		*(Wardraft_Dev_FenceSelfTest_o **)&__this_00[1].field_0x10 = this;
		func_0x026009b8(&__this_00[1].field_0x10,this);
		__this_00[1].monitor = hand;
		func_0x026009b8(&__this_00[1].monitor,hand);
		*(float *)&__this_00[2].monitor = targetOffset.y;
		*(float *)((long)&__this_00[2].monitor + 4) = targetOffset.z;
		*(float *)&__this_00[2].klass = seconds;
		*(float *)((long)&__this_00[2].klass + 4) = targetOffset.x;
		*(System_Action_o **)&__this_00[2].field_0x10 = each;
		func_0x026009b8(&__this_00[2].field_0x10,each);
		return __this_00;
	}

	private void HandsHome()
	{
		UnityEngine_Vector3_StaticFields *pUVar1;
		UnityEngine_Transform_o *pUVar2;
		float fVar3;
		float fVar4;
		float fVar5;
		float fVar6;
		float fVar7;
		float fVar8;
		float fVar9;
		float fVar10;
		UnityEngine_Vector3_o UVar11;
		UnityEngine_Vector3_o value;

		if (this.head != null) {
			UVar11 = UnityEngine_Transform.get_forward(this.head);
			fVar7 = UVar11.z;
			fVar6 = UVar11.y;
			fVar5 = UVar11.x;
			pUVar1 = UnityEngine_Vector3_TypeInfo.static_fields;
			fVar10 = (pUVar1.upVector).x;
			fVar9 = (pUVar1.upVector).y;
			fVar8 = (pUVar1.upVector).z;
			fVar3 = fVar8 * fVar8 + fVar10 * fVar10 + fVar9 * fVar9;
			if (UnityEngine_Mathf.Epsilon <= fVar3) {
				fVar4 = fVar7 * fVar8 + fVar5 * fVar10 + fVar6 * fVar9;
				fVar5 = fVar5 - (fVar10 * fVar4) / fVar3;
				fVar6 = fVar6 - (fVar9 * fVar4) / fVar3;
				fVar7 = fVar7 - (fVar8 * fVar4) / fVar3;
			}
			if ((System_Math_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			fVar8 = SQRT(fVar7 * fVar7 + fVar5 * fVar5 + fVar6 * fVar6);
			if (fVar8 <= 1e-05) {
				pUVar1 = UnityEngine_Vector3_TypeInfo.static_fields;
				fVar5 = (pUVar1.zeroVector).x;
				fVar6 = (pUVar1.zeroVector).y;
				fVar7 = (pUVar1.zeroVector).z;
			}
			else {
				fVar5 = fVar5 / fVar8;
				fVar6 = fVar6 / fVar8;
				fVar7 = fVar7 / fVar8;
			}
			if (this.head != null) {
				pUVar2 = this.left;
				pUVar1 = UnityEngine_Vector3_TypeInfo.static_fields;
				fVar8 = (pUVar1.upVector).x;
				fVar9 = (pUVar1.upVector).y;
				fVar10 = (pUVar1.upVector).z;
				UVar11 = UnityEngine_Transform.get_position(this.head);
				if (pUVar2 != null) {
					pUVar1 = UnityEngine_Vector3_TypeInfo.static_fields;
					value.z = fVar7 * 0.1 + (UVar11.z - (fVar6 * fVar8 - fVar5 * fVar9) * 0.3) + (pUVar1.upVector).z * 0.2;
					value.y = fVar6 * 0.1 + (UVar11.y - (fVar5 * fVar10 - fVar7 * fVar8) * 0.3) + (pUVar1.upVector).y * 0.2;
					value.x = fVar5 * 0.1 + (UVar11.x - (fVar7 * fVar9 - fVar6 * fVar10) * 0.3) + (pUVar1.upVector).x * 0.2;
					UnityEngine_Transform.set_position(pUVar2,value);
					if (this.head != null) {
						pUVar2 = this.right;
						UnityEngine_Transform.get_position(this.head);
						if (pUVar2 != null) {
							if (pcRam0000000005e1b328 == (code *)0x0) {
								pcRam0000000005e1b328 = (code *)func_0x026009d0(&UNK_011700ad /* constant table: int[] {1953066581, 1735279993, 778399337, 1851880020} */,0);
							}
							(*pcRam0000000005e1b328)(pUVar2,&stack0xffffffffffffffd0);
							return;
						}
					}
				}
			}
		}
		ThrowNullReferenceException();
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
		if ((Wardraft_Dev_FenceSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_FenceSelfTest_TypeInfo,method);
			method = extraout_x1_00;
		}
		if ((Wardraft_Dev_FenceSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_FenceSelfTest_TypeInfo,method);
			method = extraout_x1_02;
		}
		pSVar1 = "ALL CHECKS PASSED.";
		if (Wardraft_Dev_FenceSelfTest._Failures_k__BackingField != 0) {
			if ((Wardraft_Dev_FenceSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Dev_FenceSelfTest_TypeInfo,method);
			}
			if ((Wardraft_Dev_FenceSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			iStack_34 = Wardraft_Dev_FenceSelfTest._Failures_k__BackingField;
			arg0 = func_0x02600b74(int_TypeInfo,&iStack_34);
			pSVar1 = System_String.Format("{0} CHECK(S) FAILED.",arg0);
		}
		if (pSVar3 != null) {
			System_Text_StringBuilder.AppendLine(pSVar3,pSVar1);
			pSVar3 = this.log;
			if (pSVar3 != null) {
				pSVar1 =  (*(pSVar3.klass.vtable)._3_ToString.methodPtr) (pSVar3,(pSVar3.klass.vtable)._3_ToString.method);
				if ((Wardraft_Dev_FenceSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Dev_FenceSelfTest_TypeInfo);
				}
				if ((Wardraft_Dev_FenceSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				ppSVar2 = &Wardraft_Dev_FenceSelfTest._LastReport_k__BackingField;
				*ppSVar2 = pSVar1;
				func_0x026009b8(ppSVar2,pSVar1);
				if ((Wardraft_Dev_FenceSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pSVar1 = Wardraft_Dev_FenceSelfTest._LastReport_k__BackingField;
				if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Debug_TypeInfo);
				}
				UnityEngine_Debug.Log(pSVar1);
				if ((Wardraft_Dev_FenceSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_Dev_FenceSelfTest._Running_k__BackingField = false;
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

		ppSVar4 = &Wardraft_Dev_FenceSelfTest._LastReport_k__BackingField;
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

	[CompilerGenerated]
	internal static Color[] <FenceLooks>g__Shot|22_5(ref FenceSelfTest.<>c__DisplayClass22_0 )
	{
		int iVar1;
		int iVar2;
		long *plVar3;

		if (*param_1 != null) {
			UnityEngine_Camera.set_targetTexture(*param_1,param_1[1]);
			if (*param_1 != null) {
				UnityEngine_Camera.Render(*param_1);
				if (*param_1 != null) {
					UnityEngine_Camera.set_targetTexture(*param_1,null);
					UnityEngine_RenderTexture.set_active(param_1[1]);
					if (param_1[2] != null) {
						UnityEngine_Texture2D.ReadPixels(param_1[2], (UnityEngine_Rect_o)(ZEXT816(0x4461000044c80000) << 0x40),0,0);
						if (param_1[2] != null) {
							UnityEngine_Texture2D.Apply(param_1[2]);
							UnityEngine_RenderTexture.set_active(null);
							plVar3 = (long *)param_1[2];
							if (plVar3 != (long *)0x0) {
								iVar1 = (**(code **)(*plVar3 + 0x178))(plVar3,*(undefined8 *)(*plVar3 + 0x180));
								iVar2 = (**(code **)(*plVar3 + 0x198))(plVar3,*(undefined8 *)(*plVar3 + 0x1a0));
								if (pcRam0000000005e1a850 == (code *)0x0) {
									pcRam0000000005e1a850 = (code *)func_0x026009d0(&UNK_0116b2b7 /* constant table: int[] {1953066581, 1735279993, 778399337, 1954047316} */);
								}
								if (iVar2 < 2) {
									iVar2 = 1;
								}
								if (iVar1 < 2) {
									iVar1 = 1;
								}
								(*pcRam0000000005e1a850)(plVar3,0,0,iVar1,iVar2,0);
								return;
							}
						}
					}
				}
			}
		}
		ThrowNullReferenceException();
	}

	[CompilerGenerated]
	internal static Vector2Int <FenceLooks>g__Px|22_6(Vector3 local, ref FenceSelfTest.<>c__DisplayClass22_0 )
	{
		ulong uVar1;
		ulong uVar2;
		UnityEngine_Transform_o *this;
		UnityEngine_Camera_o *__this_00;
		float fVar3;
		double dVar4;
		float fVar5;
		undefined4 uVar6;
		undefined4 uVar7;
		double dVar8;
		double dVar9;
		UnityEngine_Vector3_o UVar10;
		double dStack_38;

		if (param_4[3] == null) {
		LAB_02931210:
			ThrowNullReferenceException();
		}
		__this_00 = *param_4;
		this = UnityEngine_Component.get_transform(param_4[3]);
		if (this == null) goto LAB_02931210;
		UVar10 = UnityEngine_Transform.TransformPoint(this,param_1,(float)param_2,(float)param_3);
		uVar7 = (undefined4)((ulong)param_3 >> 0x20);
		uVar6 = (undefined4)((ulong)param_2 >> 0x20);
		if (__this_00 == null) goto LAB_02931210;
		UVar10 = UnityEngine_Camera.WorldToScreenPoint(__this_00,UVar10);
		fVar5 = UVar10.y;
		fVar3 = UVar10.x;
		if ((System_Math_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		dVar9 = (double)fVar3;
		dVar4 = (double)func_0x05699b50(dVar9,&dStack_38);
		if (0.0 <= fVar3) {
			if (dVar4 == 0.5) {
				dVar4 = 1.0;
				goto LAB_02931108;
			}
			dVar9 = (double)(long)(dVar9 + 0.5);
		}
		else if (dVar4 == -0.5) {
			dVar4 = -1.0;
		LAB_02931108:
			dVar9 = dStack_38;
			if (((long)dStack_38 & 1U) != 0) {
				dVar9 = dStack_38 + dVar4;
			}
		}
		else {
			dVar9 = (double)(long)(dVar9 + -0.5);
		}
		if ((System_Math_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		dVar8 = (double)fVar5;
		dVar4 = (double)func_0x05699b50(dVar8,&dStack_38);
		if (0.0 <= fVar5) {
			if (dVar4 != 0.5) {
				dStack_38 = (double)(long)(dVar8 + 0.5);
				goto LAB_029311c8;
			}
			dVar4 = 1.0;
		}
		else {
			if (dVar4 != -0.5) {
				dStack_38 = (double)(long)(dVar8 + -0.5);
				goto LAB_029311c8;
			}
			dVar4 = -1.0;
		}
		if (((long)dStack_38 & 1U) != 0) {
			dStack_38 = dStack_38 + dVar4;
		}
		LAB_029311c8:
		uVar1 = 0x8000000000000000;
		if (dStack_38 != INFINITY) {
			uVar1 = (ulong)(uint)(int)dStack_38 << 0x20;
		}
		uVar2 = 0x80000000;
		if (dVar9 != INFINITY) {
			uVar2 = (ulong)(uint)(int)dVar9;
		}
		return uVar1 | uVar2;
	}

	[CompilerGenerated]
	internal static float <FenceLooks>g__Diff|22_7(Color p, Color q)
	{
		return ABS(p.b - q.b) + ABS(p.r - q.r) + ABS(p.g - q.g);
	}

	[CompilerGenerated]
	internal static float <FenceLooks>g__Opacity|22_8(Vector2Int c, int half, ref FenceSelfTest.<>c__DisplayClass22_0 )
	{
		uint uVar1;
		float fVar2;
		float fVar3;
		uint uVar4;
		long lVar5;
		long lVar6;
		uint uVar7;
		int iVar8;
		ulong uVar9;
		uint uVar10;
		int iVar11;
		undefined8 uVar12;
		undefined8 uVar13;
		float fVar14;
		float fVar15;
		float fVar16;
		float fVar17;
		float fVar18;
		float fVar19;
		float fStack_54;

		iVar11 = (int)((ulong)param_1 >> 0x20);
		uVar10 = iVar11 - param_2;
		fStack_54 = -1.0;
		if ((int)uVar10 <= iVar11 + param_2) {
			iVar8 = (int)param_1;
			fVar3 = 0.0;
			uVar1 = iVar8 + iVar11 * 0x640 + param_2 * -0x641;
			fVar2 = 0.0;
			uVar4 = iVar8 - param_2;
			uVar7 = uVar1;
			do {
				for (; (int)uVar4 <= iVar8 + param_2; uVar4 = uVar4 + 1) {
					uVar9 = (ulong)uVar1;
					if ((((int)uVar10 < 900) && ((int)uVar4 < 0x640)) && (-1 < (int)(uVar4 | uVar10))) {
						lVar5 = *(long *)(param_3 + 0x20);
						if (lVar5 == 0) {
		LAB_02931420:
							ThrowNullReferenceException();
						}
						if (*(uint *)(lVar5 + 0x18) <= uVar1) {
		LAB_02931424:
							ThrowIndexOutOfRangeException();
						}
						lVar6 = *(long *)(param_3 + 0x28);
						if (lVar6 == 0) goto LAB_02931420;
						if (*(uint *)(lVar6 + 0x18) <= uVar1) goto LAB_02931424;
						lVar5 = lVar5 + uVar9 * 0x10;
						lVar6 = lVar6 + uVar9 * 0x10;
						fVar17 = *(float *)(lVar5 + 0x20);
						fVar16 = *(float *)(lVar5 + 0x24);
						fVar15 = *(float *)(lVar5 + 0x28);
						fVar14 = *(float *)(lVar6 + 0x20);
						fVar18 = *(float *)(lVar6 + 0x24);
						fVar19 = *(float *)(lVar6 + 0x28);
						if ((Wardraft_Dev_FenceSelfTest_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						lVar5 = *(long *)(param_3 + 0x30);
						if (lVar5 == 0) goto LAB_02931420;
						if (*(uint *)(lVar5 + 0x18) <= uVar1) goto LAB_02931424;
						lVar6 = *(long *)(param_3 + 0x28);
						if (lVar6 == 0) goto LAB_02931420;
						if (*(uint *)(lVar6 + 0x18) <= uVar1) goto LAB_02931424;
						lVar5 = lVar5 + uVar9 * 0x10;
						lVar6 = lVar6 + uVar9 * 0x10;
						uVar12 = *(undefined8 *)(lVar5 + 0x20);
						uVar13 = *(undefined8 *)(lVar6 + 0x20);
						fVar3 = fVar3 + ABS(fVar15 - fVar19) + ABS(fVar17 - fVar14) + ABS(fVar16 - fVar18);
						fVar2 = fVar2 + ABS(*(float *)(lVar5 + 0x28) - *(float *)(lVar6 + 0x28)) + ABS((float)uVar12 - (float)uVar13) + ABS((float)((ulong)uVar12 >> 0x20) - (float)((ulong)uVar13 >> 0x20));
					}
					uVar1 = uVar1 + 1;
				}
				uVar10 = uVar10 + 1;
				uVar1 = uVar7 + 0x640;
				uVar4 = iVar8 - param_2;
				uVar7 = uVar1;
			} while ((int)uVar10 <= iVar11 + param_2);
			if (0.0001 < fVar2) {
				fStack_54 = fVar3 / fVar2;
			}
		}
		return fStack_54;
	}

	[CompilerGenerated]
	internal static float <FenceLooks>g__Changed|22_9(Color[] a, Color[] b, Vector2Int c, int half)
	{
		uint uVar1;
		uint uVar2;
		uint uVar3;
		int iVar4;
		int iVar5;
		int iVar6;
		uint uVar7;
		int iVar8;
		float fVar9;
		undefined4 uVar10;
		undefined4 uVar11;
		float fVar12;
		undefined4 uVar13;
		undefined4 uVar14;

		iVar8 = c.m_Y;
		uVar7 = iVar8 - half;
		fVar9 = -1.0;
		if ((int)uVar7 <= iVar8 + half) {
			iVar4 = c.m_X;
			iVar5 = 0;
			iVar6 = 0;
			uVar1 = iVar4 + iVar8 * 0x640 + half * -0x641;
			uVar2 = iVar4 - half;
			uVar3 = uVar1;
			do {
				for (; (int)uVar2 <= iVar4 + half; uVar2 = uVar2 + 1) {
					if ((((int)uVar7 < 900) && ((int)uVar2 < 0x640)) && (-1 < (int)(uVar2 | uVar7))) {
						if (a == null) {
		LAB_029315c8:
							ThrowNullReferenceException();
						}
						if ((uint)a.Length <= uVar1) {
		LAB_029315cc:
							ThrowIndexOutOfRangeException();
						}
						if (b == null) goto LAB_029315c8;
						if ((uint)b.Length <= uVar1) goto LAB_029315cc;
						uVar10 = a[(int)uVar1].r;
						uVar11 = a[(int)uVar1].g;
						fVar9 = a[(int)uVar1].b;
						uVar13 = b[(int)uVar1].r;
						uVar14 = b[(int)uVar1].g;
						fVar12 = b[(int)uVar1].b;
						if ((Wardraft_Dev_FenceSelfTest_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						iVar5 = iVar5 + 1;
						if (0.012 < ABS(fVar9 - fVar12) + ABS((float)uVar10 - (float)uVar13) + ABS((float)uVar11 - (float)uVar14)) {
							iVar6 = iVar6 + 1;
						}
					}
					uVar1 = uVar1 + 1;
				}
				uVar7 = uVar7 + 1;
				uVar1 = uVar3 + 0x640;
				uVar2 = iVar4 - half;
				uVar3 = uVar1;
			} while ((int)uVar7 <= iVar8 + half);
			fVar9 = -1.0;
			if (0 < iVar5) {
				fVar9 = (float)iVar6 / (float)iVar5;
			}
		}
		return fVar9;
	}
}

