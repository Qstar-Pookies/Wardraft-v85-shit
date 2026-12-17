// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
private struct RemoteHeldRecoil.Entry // TypeDefIndex: 141
{
	// Fields
	public int frame; // 0x0
	public bool left; // 0x4
	public Matrix4x4 delta; // 0x8
}

// Namespace: Wardraft.Weapons
public static class RemoteHeldRecoil // TypeDefIndex: 142
{
	// Fields
	private static readonly Dictionary<int, RemoteHeldRecoil.Entry> byActor; // 0x0

	// Methods

	public static void Publish(int actor, bool left, Matrix4x4 delta)
	{
		long lVar1;
		MethodInfo *method_00;
		int iVar2;
		System_Collections_Generic_Dictionary_int__RemoteHeldRecoil_Entry__o *this;
		undefined8 uVar3;
		undefined8 uVar4;
		undefined8 uVar5;
		undefined4 uVar6;
		undefined4 uVar7;
		undefined8 uVar8;
		undefined8 uVar9;
		undefined8 uVar10;
		undefined8 uVar11;
		Wardraft_Weapons_RemoteHeldRecoil_Entry_o WStack_130;
		undefined1 auStack_e4 [68];
		undefined3 uStack_a0;
		undefined5 uStack_9d;
		undefined3 uStack_98;
		undefined5 uStack_95;
		undefined3 uStack_90;
		undefined5 uStack_8d;
		undefined3 uStack_88;
		undefined5 uStack_85;
		undefined3 uStack_80;
		undefined5 uStack_7d;
		undefined3 uStack_78;
		undefined5 uStack_75;
		undefined3 uStack_70;
		undefined5 uStack_6d;
		undefined3 uStack_68;
		undefined4 uStack_65;
		undefined4 uStack_61;
		long lStack_58;

		lVar1 = tpidr_el0;
		lStack_58 = *(long *)(lVar1 + 0x28);
		if (actor != 0) {
			if ((Wardraft_Weapons_RemoteHeldRecoil_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			this = Wardraft_Weapons_RemoteHeldRecoil.byActor;
			uStack_78 = 0;
			uStack_75 = 0;
			uStack_80 = 0;
			uStack_7d = 0;
			uStack_68 = 0;
			uStack_65 = 0;
			uStack_61 = 0;
			uStack_70 = 0;
			uStack_6d = 0;
			uStack_98 = 0;
			uStack_95 = 0;
			uStack_a0 = 0;
			uStack_9d = 0;
			uStack_88 = 0;
			uStack_85 = 0;
			uStack_90 = 0;
			uStack_8d = 0;
			iVar2 = UnityEngine_Time.get_frameCount();
			uVar4._0_4_ = delta.m20;
			uVar4._4_4_ = delta.m30;
			uVar3._0_4_ = delta.m00;
			uVar3._4_4_ = delta.m10;
			uVar11._0_4_ = delta.m21;
			uVar11._4_4_ = delta.m31;
			uVar10._0_4_ = delta.m01;
			uVar10._4_4_ = delta.m11;
			uVar9._0_4_ = delta.m22;
			uVar9._4_4_ = delta.m32;
			uVar8._0_4_ = delta.m02;
			uVar8._4_4_ = delta.m12;
			uVar6 = delta.m23;
			uVar7 = delta.m33;
			uVar5._0_4_ = delta.m03;
			uVar5._4_4_ = delta.m13;
			uStack_95 = (undefined5)uVar4;
			uStack_90 = (undefined3)((uint)uVar4._4_4_ >> 8);
			uStack_9d = (undefined5)uVar3;
			uStack_98 = (undefined3)((uint)uVar3._4_4_ >> 8);
			uStack_6d = (undefined5)uVar5;
			uStack_68 = (undefined3)((uint)uVar5._4_4_ >> 8);
			uStack_75 = (undefined5)uVar9;
			uStack_70 = (undefined3)((uint)uVar9._4_4_ >> 8);
			uStack_7d = (undefined5)uVar8;
			uStack_78 = (undefined3)((uint)uVar8._4_4_ >> 8);
			uStack_85 = (undefined5)uVar11;
			uStack_80 = (undefined3)((uint)uVar11._4_4_ >> 8);
			uStack_8d = (undefined5)uVar10;
			uStack_88 = (undefined3)((uint)uVar10._4_4_ >> 8);
			uStack_65 = uVar6;
			uStack_61 = uVar7;
			func_0x05699ae0(auStack_e4,&uStack_a0,0x43);
			method_00 = Method_System_Collections_Generic_Dictionary<int,_RemoteHeldRecoil_Entry>_set_Item__;
			WStack_130.frame = iVar2;
			WStack_130.left = left;
			func_0x05699ae0((ulong)&WStack_130 | 5,auStack_e4,0x43);
			System_Collections_Generic_Dictionary<int,_RemoteHeldRecoil_Entry>.set_Item(this,actor,&WStack_130,method_00);
		}
		if (*(long *)(lVar1 + 0x28) == lStack_58) {
			return;
		}
		FUN_05699c00();
	}

	public static bool TryGet(int actor, bool hand, bool anchoredToOtherHand, out Matrix4x4 delta)
	{
		float fVar1;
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
		int iVar16;
		bool bVar17;
		int iVar18;
		System_Collections_Generic_Dictionary_int__RemoteHeldRecoil_Entry__o *this;
		UnityEngine_Matrix4x4_StaticFields *pUVar19;
		undefined1 auStack_d8 [8];
		undefined8 uStack_d0;
		undefined8 uStack_c8;
		undefined8 uStack_c0;
		undefined8 uStack_b8;
		undefined8 uStack_b0;
		undefined8 uStack_a8;
		undefined8 uStack_a0;
		undefined8 uStack_98;
		Wardraft_Weapons_RemoteHeldRecoil_Entry_o WStack_90;

		WStack_90.delta.m23 = 0.0;
		WStack_90.delta.m33 = 0.0;
		WStack_90.delta.m02 = 0.0;
		WStack_90.delta.m12 = 0.0;
		WStack_90.delta.m21 = 0.0;
		WStack_90.delta.m31 = 0.0;
		WStack_90.delta.m03 = 0.0;
		WStack_90.delta.m13 = 0.0;
		WStack_90.delta.m22 = 0.0;
		WStack_90.delta.m32 = 0.0;
		WStack_90.delta.m00 = 0.0;
		WStack_90.delta.m10 = 0.0;
		WStack_90.frame = 0;
		WStack_90.left = false;
		WStack_90._5_3_ = 0;
		WStack_90.delta.m01 = 0.0;
		WStack_90.delta.m11 = 0.0;
		WStack_90.delta.m20 = 0.0;
		WStack_90.delta.m30 = 0.0;
		pUVar19 = UnityEngine_Matrix4x4_TypeInfo.static_fields;
		fVar5 = (pUVar19.identityMatrix).m32;
		fVar6 = (pUVar19.identityMatrix).m02;
		fVar7 = (pUVar19.identityMatrix).m12;
		fVar1 = (pUVar19.identityMatrix).m23;
		fVar2 = (pUVar19.identityMatrix).m33;
		fVar3 = (pUVar19.identityMatrix).m03;
		fVar4 = (pUVar19.identityMatrix).m13;
		fVar12 = (pUVar19.identityMatrix).m20;
		fVar13 = (pUVar19.identityMatrix).m30;
		fVar14 = (pUVar19.identityMatrix).m00;
		fVar15 = (pUVar19.identityMatrix).m10;
		fVar8 = (pUVar19.identityMatrix).m21;
		fVar9 = (pUVar19.identityMatrix).m31;
		fVar10 = (pUVar19.identityMatrix).m01;
		fVar11 = (pUVar19.identityMatrix).m11;
		delta.m22 = (pUVar19.identityMatrix).m22;
		delta.m32 = fVar5;
		delta.m02 = fVar6;
		delta.m12 = fVar7;
		delta.m23 = fVar1;
		delta.m33 = fVar2;
		delta.m03 = fVar3;
		delta.m13 = fVar4;
		delta.m20 = fVar12;
		delta.m30 = fVar13;
		delta.m00 = fVar14;
		delta.m10 = fVar15;
		delta.m21 = fVar8;
		delta.m31 = fVar9;
		delta.m01 = fVar10;
		delta.m11 = fVar11;
		if ((Wardraft_Weapons_RemoteHeldRecoil_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		this = Wardraft_Weapons_RemoteHeldRecoil.byActor;
		if (this != null) {
			bVar17 = System_Collections_Generic_Dictionary<int,_RemoteHeldRecoil_Entry>.TryGetValue(this,actor,&WStack_90,  Method_System_Collections_Generic_Dictionary<int,_RemoteHeldRecoil_Entry>_TryGetValue__);
			if (((bVar17) && (iVar16 = WStack_90.frame, iVar18 = UnityEngine_Time.get_frameCount(), iVar16 == iVar18)) && ((((WStack_90._0_8_ & 0x100000000) == 0) != hand || (anchoredToOtherHand)))) {
				func_0x05699ae0(auStack_d8,&WStack_90,0x48);
				bVar17 = true;
				delta.m22 = (float)(undefined4)uStack_a8;
				delta.m32 = (float)uStack_a8._4_4_;
				delta.m02 = (float)(undefined4)uStack_b0;
				delta.m12 = (float)uStack_b0._4_4_;
				delta.m23 = (float)(undefined4)uStack_98;
				delta.m33 = (float)uStack_98._4_4_;
				delta.m03 = (float)(undefined4)uStack_a0;
				delta.m13 = (float)uStack_a0._4_4_;
				delta.m20 = (float)(undefined4)uStack_c8;
				delta.m30 = (float)uStack_c8._4_4_;
				delta.m00 = (float)(undefined4)uStack_d0;
				delta.m10 = (float)uStack_d0._4_4_;
				delta.m21 = (float)(undefined4)uStack_b8;
				delta.m31 = (float)uStack_b8._4_4_;
				delta.m01 = (float)(undefined4)uStack_c0;
				delta.m11 = (float)uStack_c0._4_4_;
			}
			else {
				bVar17 = false;
			}
			return bVar17;
		}
		ThrowNullReferenceException();
	}

	public static void Clear()
	{
		int length;
		System_Collections_Generic_Dictionary_int__RemoteHeldRecoil_Entry__o *pSVar1;
		System_Array_o *array;

		if ((Wardraft_Weapons_RemoteHeldRecoil_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pSVar1 = Wardraft_Weapons_RemoteHeldRecoil.byActor;
		if (pSVar1 != null) {
			length = *(int *)(pSVar1 + 0x20);
			if (0 < length) {
				array = *(System_Array_o **)(pSVar1 + 0x10);
				if (array == null) {
					ThrowNullReferenceException(0, Method_System_Collections_Generic_Dictionary<int,_RemoteHeldRecoil_Entry>_Clear__);
				}
				System_Array.Clear(array,0,*(int *)(array + 0x18));
				*(undefined8 *)(pSVar1 + 0x20) = 0xffffffff00000000;
				*(undefined4 *)(pSVar1 + 0x28) = 0;
				System_Array.Clear(*(System_Array_o **)(pSVar1 + 0x18),0,length);
			}
			*(int *)(pSVar1 + 0x2c) = *(int *)(pSVar1 + 0x2c) + 1;
			return;
		}
		ThrowNullReferenceException();
	}

	private static void .cctor()
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		System_Collections_Generic_Dictionary_int__RemoteHeldRecoil_Entry__o *this;
		Wardraft_Weapons_RemoteHeldRecoil_StaticFields *pWVar4;

		this =  func_0x02600c80(System_Collections_Generic_Dictionary<int,_RemoteHeldRecoil_Entry>_TypeInfo);
		System_Collections_Generic_Dictionary<int,_RemoteHeldRecoil_Entry>.ctor(this, Method_System_Collections_Generic_Dictionary<int,_RemoteHeldRecoil_Entry>__ctor__);
		Wardraft_Weapons_RemoteHeldRecoil.byActor = this;
		pWVar4 = Wardraft_Weapons_RemoteHeldRecoil_TypeInfo.static_fields;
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

