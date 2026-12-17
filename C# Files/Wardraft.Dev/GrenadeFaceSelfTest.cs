// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
[CompilerGenerated]
private struct GrenadeFaceSelfTest.<>c__DisplayClass16_0 // TypeDefIndex: 991
{
	// Fields
	public GoreHeadAsset a; // 0x0
}

// Namespace: 
[CompilerGenerated]
private sealed class GrenadeFaceSelfTest.<Test>d__16 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 992
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public GrenadeFaceSelfTest <>4__this; // 0x20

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
		System_String_o **ppSVar1;
		undefined4 uVar2;
		undefined4 uVar3;
		undefined4 uVar4;
		undefined8 uVar5;
		Wardraft_Combat_Gore_GoreHeadAsset_o *pWVar6;
		bool bVar7;
		byte bVar8;
		bool bVar9;
		uint side;
		int iVar10;
		int iVar11;
		undefined4 uVar12;
		uint uVar13;
		System_Text_StringBuilder_o *pSVar14;
		Wardraft_Combat_Gore_GoreSettings_o *s;
		UnityEngine_GameObject_o *__this_00;
		UnityEngine_Transform_o *__this_01;
		long lVar15;
		ulonglong uVar16;
		System_Object_array *args;
		long lVar17;
		Il2CppObject *pIVar18;
		System_String_o *pSVar19;
		UnityEngine_Object_o *pUVar20;
		System_Collections_Generic_List_Mesh__o *outList;
		Wardraft_Dev_GrenadeFaceSelfTest_c *pWVar21;
		undefined8 uVar22;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *pMVar23;
		ulong uVar24;
		long lVar25;
		ulong uVar26;
		Wardraft_Combat_Gore_HeadGore_StaticFields *pWVar27;
		UnityEngine_Vector3_StaticFields *pUVar28;
		Wardraft_Dev_GrenadeFaceSelfTest_o *__this_02;
		UnityEngine_Mesh_array *pUVar29;
		ulong uVar30;
		System_String_o *pSVar31;
		UnityEngine_Object_o *x;
		Il2CppObject *pIVar32;
		float fVar33;
		float fVar34;
		float fVar35;
		float fVar36;
		float fVar37;
		float fVar38;
		float fVar39;
		float fVar40;
		UnityEngine_Quaternion_o rotation;
		UnityEngine_Vector3_o item2;
		UnityEngine_Vector3_o item2_00;
		UnityEngine_Vector3_o item2_01;
		UnityEngine_Vector3_o item2_02;
		UnityEngine_Vector3_o item2_03;
		UnityEngine_Vector3_o item2_04;
		UnityEngine_Vector3_o UVar41;
		UnityEngine_Vector3_o UVar42;
		UnityEngine_Vector3_o blast;
		UnityEngine_Vector3_o blastPoint;
		UnityEngine_Vector3_o blastPoint_00;
		UnityEngine_Vector3_o blast_00;
		System_ValueTuple_string__int__o SVar43;
		System_ValueTuple_object__Vector3__int__o SStack_258;
		Il2CppObject *pIStack_240;
		UnityEngine_Vector3_o UStack_238;
		int iStack_22c;
		System_ValueTuple_object__Vector3__int__o SStack_228;
		Il2CppObject *pIStack_210;
		UnityEngine_Vector3_o UStack_208;
		int iStack_1fc;
		System_ValueTuple_object__Vector3__int__o SStack_1f8;
		Il2CppObject *pIStack_1e0;
		UnityEngine_Vector3_o UStack_1d8;
		int iStack_1cc;
		System_ValueTuple_object__Vector3__int__o SStack_1c8;
		Il2CppObject *pIStack_1b0;
		UnityEngine_Vector3_o UStack_1a8;
		int iStack_19c;
		System_ValueTuple_object__Vector3__int__o SStack_198;
		Il2CppObject *pIStack_180;
		UnityEngine_Vector3_o UStack_178;
		int iStack_16c;
		System_ValueTuple_object__Vector3__int__o SStack_168;
		Il2CppObject *pIStack_150;
		UnityEngine_Vector3_o UStack_148;
		int iStack_13c;
		System_ValueTuple_object__Vector3__int__o SStack_138;
		Il2CppObject *pIStack_120;
		UnityEngine_Vector3_o UStack_118;
		int iStack_10c;
		System_ValueTuple_object__Vector3__int__o SStack_108;
		Il2CppObject *pIStack_f0;
		UnityEngine_Vector3_o aUStack_e8 [2];
		undefined1 auStack_d0 [8];
		undefined1 auStack_c8 [16];
		Wardraft_Combat_Gore_GoreHit_o WStack_b8;
		Wardraft_Combat_Gore_GoreHit_o WStack_b0;
		Wardraft_Combat_Gore_GoreHeadAsset_o *pWStack_a8;

		pWStack_a8 = 0x0;
		WStack_b8.kind = 0;
		WStack_b8.energy = 0;
		WStack_b8.px = 0;
		WStack_b8.py = 0;
		WStack_b8.pz = 0;
		WStack_b8.dx = 0;
		WStack_b8.dy = 0;
		WStack_b8.dz = 0;
		WStack_b0.kind = 0;
		WStack_b0.energy = 0;
		WStack_b0.px = 0;
		WStack_b0.py = 0;
		WStack_b0.pz = 0;
		WStack_b0.dx = 0;
		WStack_b0.dy = 0;
		WStack_b0.dz = 0;
		__this_02 = this.__4__this;
		if (this.__1__state == 1) {
			this.__1__state = -1;
			s = Wardraft_Combat_Gore_GoreSettings.Get();
			__this_00 = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
			UnityEngine_GameObject.ctor(__this_00,"[GrenadeFaceTestHead]");
			if (__this_00 != null) {
				__this_01 = UnityEngine_GameObject.get_transform(__this_00);
				rotation = UnityEngine_Quaternion.Internal_FromEulerRad((UnityEngine_Vector3_o)(ZEXT412(0x3f25514d) << 0x20));
				UVar41.z = -2.0;
				UVar41.x = 3.0;
				UVar41.y = 1.6;
				UnityEngine_Transform.SetPositionAndRotation(__this_01,UVar41,rotation);
				lVar15 = func_0x02600adc(System_ValueTuple<string,_Vector3,_int>___TypeInfo,9);
				auStack_d0 = (undefined1  [8])0x0;
				auStack_c8._0_4_ = 0.0;
				auStack_c8._4_4_ = 0.0;
				auStack_c8._8_4_ = 0.0;
				auStack_c8._12_4_ = 0.0;
				UVar42.z = -1.0;
				UVar42.x = 0.0;
				UVar42.y = -0.3;
				System_ValueTuple<object,_Vector3,_int>.ctor(auStack_d0, "front",UVar42,3, Method_System_ValueTuple<string,_Vector3,_int>__ctor__);
				aUStack_e8[0].x = (float)auStack_c8._0_4_;
				aUStack_e8[0].y = (float)auStack_c8._4_4_;
				pIStack_f0 = auStack_d0;
				aUStack_e8[0].z = (float)auStack_c8._8_4_;
				aUStack_e8[1].x = (float)auStack_c8._12_4_;
				*(undefined8 *)(lVar15 + 0x30) = auStack_c8._8_8_;
				*(undefined8 *)(lVar15 + 0x28) = auStack_c8._0_8_;
				*(undefined1 (*) [8])(lVar15 + 0x20) = auStack_d0;
				func_0x026009b8(lVar15 + 0x20,0);
				SStack_108.Item1 = 0x0;
				SStack_108.Item2.x = 0.0;
				SStack_108.Item2.y = 0.0;
				SStack_108.Item2.z = 0.0;
				SStack_108.Item3 = 0;
				System_ValueTuple<object,_Vector3,_int>.ctor(&SStack_108,"left", (UnityEngine_Vector3_o)ZEXT812(0xbe99999a3f800000),1, Method_System_ValueTuple<string,_Vector3,_int>__ctor__);
				UStack_118.x = SStack_108.Item2.x;
				UStack_118.y = SStack_108.Item2.y;
				pIStack_120 = SStack_108.Item1;
				UStack_118.z = SStack_108.Item2.z;
				iStack_10c = SStack_108.Item3;
				*(undefined8 *)(lVar15 + 0x48) = SStack_108._16_8_;
				*(undefined8 *)(lVar15 + 0x40) = SStack_108.Item2._0_8_;
				*(Il2CppObject **)(lVar15 + 0x38) = SStack_108.Item1;
				func_0x026009b8(lVar15 + 0x38,0);
				SStack_138.Item1 = 0x0;
				SStack_138.Item2.x = 0.0;
				SStack_138.Item2.y = 0.0;
				SStack_138.Item2.z = 0.0;
				SStack_138.Item3 = 0;
				System_ValueTuple<object,_Vector3,_int>.ctor(&SStack_138,"right", (UnityEngine_Vector3_o)ZEXT812(0xbe99999abf800000),2, Method_System_ValueTuple<string,_Vector3,_int>__ctor__);
				UStack_148.x = SStack_138.Item2.x;
				UStack_148.y = SStack_138.Item2.y;
				pIStack_150 = SStack_138.Item1;
				UStack_148.z = SStack_138.Item2.z;
				iStack_13c = SStack_138.Item3;
				*(undefined8 *)(lVar15 + 0x60) = SStack_138._16_8_;
				*(undefined8 *)(lVar15 + 0x58) = SStack_138.Item2._0_8_;
				*(Il2CppObject **)(lVar15 + 0x50) = SStack_138.Item1;
				func_0x026009b8(lVar15 + 0x50,0);
				SStack_168.Item1 = 0x0;
				SStack_168.Item2.x = 0.0;
				SStack_168.Item2.y = 0.0;
				SStack_168.Item2.z = 0.0;
				SStack_168.Item3 = 0;
				item2.z = 1.0;
				item2.x = 0.6;
				item2.y = -0.3;
				System_ValueTuple<object,_Vector3,_int>.ctor(&SStack_168,"behind-left",item2,1, Method_System_ValueTuple<string,_Vector3,_int>__ctor__);
				UStack_178.x = SStack_168.Item2.x;
				UStack_178.y = SStack_168.Item2.y;
				pIStack_180 = SStack_168.Item1;
				UStack_178.z = SStack_168.Item2.z;
				iStack_16c = SStack_168.Item3;
				*(undefined8 *)(lVar15 + 0x78) = SStack_168._16_8_;
				*(undefined8 *)(lVar15 + 0x70) = SStack_168.Item2._0_8_;
				*(Il2CppObject **)(lVar15 + 0x68) = SStack_168.Item1;
				func_0x026009b8(lVar15 + 0x68,0);
				SStack_198.Item1 = 0x0;
				SStack_198.Item2.x = 0.0;
				SStack_198.Item2.y = 0.0;
				SStack_198.Item2.z = 0.0;
				SStack_198.Item3 = 0;
				item2_00.z = 1.0;
				item2_00.x = -0.6;
				item2_00.y = -0.3;
				System_ValueTuple<object,_Vector3,_int>.ctor(&SStack_198,"behind-right",item2_00,2, Method_System_ValueTuple<string,_Vector3,_int>__ctor__);
				UStack_1a8.x = SStack_198.Item2.x;
				UStack_1a8.y = SStack_198.Item2.y;
				pIStack_1b0 = SStack_198.Item1;
				UStack_1a8.z = SStack_198.Item2.z;
				iStack_19c = SStack_198.Item3;
				*(undefined8 *)(lVar15 + 0x90) = SStack_198._16_8_;
				*(undefined8 *)(lVar15 + 0x88) = SStack_198.Item2._0_8_;
				*(Il2CppObject **)(lVar15 + 0x80) = SStack_198.Item1;
				func_0x026009b8(lVar15 + 0x80,0);
				SStack_1c8.Item1 = 0x0;
				SStack_1c8.Item2.x = 0.0;
				SStack_1c8.Item2.y = 0.0;
				SStack_1c8.Item2.z = 0.0;
				SStack_1c8.Item3 = 0;
				item2_01.z = -0.1;
				item2_01.x = 0.05;
				item2_01.y = 1.0;
				System_ValueTuple<object,_Vector3,_int>.ctor(&SStack_1c8,"above",item2_01,3, Method_System_ValueTuple<string,_Vector3,_int>__ctor__);
				UStack_1d8.x = SStack_1c8.Item2.x;
				UStack_1d8.y = SStack_1c8.Item2.y;
				pIStack_1e0 = SStack_1c8.Item1;
				UStack_1d8.z = SStack_1c8.Item2.z;
				iStack_1cc = SStack_1c8.Item3;
				*(undefined8 *)(lVar15 + 0xa8) = SStack_1c8._16_8_;
				*(undefined8 *)(lVar15 + 0xa0) = SStack_1c8.Item2._0_8_;
				*(Il2CppObject **)(lVar15 + 0x98) = SStack_1c8.Item1;
				func_0x026009b8(lVar15 + 0x98,0);
				SStack_1f8.Item1 = 0x0;
				SStack_1f8.Item2.x = 0.0;
				SStack_1f8.Item2.y = 0.0;
				SStack_1f8.Item2.z = 0.0;
				SStack_1f8.Item3 = 0;
				item2_02.z = -0.1;
				item2_02.x = 0.05;
				item2_02.y = -1.0;
				System_ValueTuple<object,_Vector3,_int>.ctor(&SStack_1f8,"below",item2_02,3, Method_System_ValueTuple<string,_Vector3,_int>__ctor__);
				UStack_208.x = SStack_1f8.Item2.x;
				UStack_208.y = SStack_1f8.Item2.y;
				pIStack_210 = SStack_1f8.Item1;
				UStack_208.z = SStack_1f8.Item2.z;
				iStack_1fc = SStack_1f8.Item3;
				*(undefined8 *)(lVar15 + 0xc0) = SStack_1f8._16_8_;
				*(undefined8 *)(lVar15 + 0xb8) = SStack_1f8.Item2._0_8_;
				*(Il2CppObject **)(lVar15 + 0xb0) = SStack_1f8.Item1;
				func_0x026009b8(lVar15 + 0xb0,0);
				SStack_228.Item1 = 0x0;
				SStack_228.Item2.x = 0.0;
				SStack_228.Item2.y = 0.0;
				SStack_228.Item2.z = 0.0;
				SStack_228.Item3 = 0;
				item2_03.z = -0.87;
				item2_03.x = 0.5;
				item2_03.y = 0.0;
				System_ValueTuple<object,_Vector3,_int>.ctor(&SStack_228,"front-left 30 deg",item2_03,3, Method_System_ValueTuple<string,_Vector3,_int>__ctor__);
				UStack_238.x = SStack_228.Item2.x;
				UStack_238.y = SStack_228.Item2.y;
				pIStack_240 = SStack_228.Item1;
				UStack_238.z = SStack_228.Item2.z;
				iStack_22c = SStack_228.Item3;
				*(undefined8 *)(lVar15 + 0xd8) = SStack_228._16_8_;
				*(undefined8 *)(lVar15 + 0xd0) = SStack_228.Item2._0_8_;
				*(Il2CppObject **)(lVar15 + 200) = SStack_228.Item1;
				func_0x026009b8(lVar15 + 200,0);
				SStack_258.Item1 = 0x0;
				SStack_258.Item2.x = 0.0;
				SStack_258.Item2.y = 0.0;
				SStack_258.Item2.z = 0.0;
				SStack_258.Item3 = 0;
				item2_04.z = -0.5;
				item2_04.x = 0.87;
				item2_04.y = 0.0;
				System_ValueTuple<object,_Vector3,_int>.ctor(&SStack_258,"front-left 60 deg",item2_04,1, Method_System_ValueTuple<string,_Vector3,_int>__ctor__);
				*(undefined8 *)(lVar15 + 0xf0) = SStack_258._16_8_;
				*(undefined8 *)(lVar15 + 0xe8) = SStack_258.Item2._0_8_;
				*(Il2CppObject **)(lVar15 + 0xe0) = SStack_258.Item1;
				func_0x026009b8(lVar15 + 0xe0,0);
				if (0 < (int)*(ulong *)(lVar15 + 0x18)) {
					uVar30 = 0;
					uVar24 = *(ulong *)(lVar15 + 0x18) & 0xffffffff;
					do {
						lVar25 = lVar15 + uVar30 * 0x18;
						pIVar32 = *(Il2CppObject **)(lVar25 + 0x20);
						fVar36 = *(float *)(lVar25 + 0x28);
						fVar37 = *(float *)(lVar25 + 0x2c);
						fVar38 = *(float *)(lVar25 + 0x30);
						uVar13 = *(uint *)(lVar25 + 0x34);
						lVar25 = func_0x02600adc(float___TypeInfo,2);
						iVar10 = (int)*(ulong *)(lVar25 + 0x18);
						*(undefined4 *)(lVar25 + 0x20) = 0x40200000;
						*(undefined4 *)(lVar25 + 0x24) = 0x40a00000;
						if (0 < iVar10) {
							fVar40 = SQRT(fVar38 * fVar38 + fVar36 * fVar36 + fVar37 * fVar37);
							uVar24 = 0;
							uVar26 = *(ulong *)(lVar25 + 0x18) & 0xffffffff;
							do {
								fVar39 = *(float *)(lVar25 + 0x20 + uVar24 * 4);
								if ((Wardraft_Combat_Gore_HeadGore_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								pWVar27 = Wardraft_Combat_Gore_HeadGore_TypeInfo.static_fields;
								UVar41 = UnityEngine_Transform.TransformPoint(__this_01,(pWVar27.Center).x,(pWVar27.Center).y, (pWVar27.Center).z);
								if ((System_Math_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								fVar33 = fVar36 / fVar40;
								fVar35 = fVar38 / fVar40;
								fVar34 = fVar37 / fVar40;
								if (fVar40 <= 1e-05) {
									pUVar28 = UnityEngine_Vector3_TypeInfo.static_fields;
									fVar33 = (pUVar28.zeroVector).x;
									fVar34 = (pUVar28.zeroVector).y;
									fVar35 = (pUVar28.zeroVector).z;
								}
								UVar42 = UnityEngine_Transform.TransformDirection(__this_01,fVar33,fVar34,fVar35);
								if ((Wardraft_Combat_Gore_GoreSystem_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								fVar33 = UVar41.x + fVar39 * UVar42.x;
								fVar35 = UVar41.y + fVar39 * UVar42.y;
								fVar34 = UVar41.z + fVar39 * UVar42.z;
								blast.y = fVar35;
								blast.x = fVar33;
								blast.z = fVar34;
								WStack_b0 = Wardraft_Combat_Gore_GoreSystem.BlastHit(__this_01,blast);
								pMVar23 = 0x0;
								uVar16 = Wardraft_Combat_Gore_HeadGore.Apply(0,&WStack_b0,s);
								if ((Wardraft_Combat_Gore_GrenadeFace_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								side = Wardraft_Combat_Gore_GrenadeFace.SideOfMask(uVar16);
								if (side == uVar13) {
									blastPoint.y = fVar35;
									blastPoint.x = fVar33;
									blastPoint.z = fVar34;
									bVar8 = Wardraft_Combat_Gore_HalfFace.SideFor(__this_01,blastPoint);
									bVar7 = uVar13 == bVar8;
								}
								else {
									bVar7 = false;
								}
								args = func_0x02600adc(object___TypeInfo,6);
								args[0] = pIVar32;
								func_0x026009b8(args.m_Items,pIVar32);
								auStack_d0._0_4_ = fVar39;
								pIVar18 = func_0x02600b74(float_TypeInfo,auStack_d0);
								args[1] = pIVar18;
								func_0x026009b8(args.m_Items + 1,pIVar18);
								pSVar19 = "grenade {0} at {1} m ({2}) -> {3} (want {4}; the survivor byte says {5})";
								ppSVar1 = &"a kill";
								if (4.0 <= fVar39) {
									ppSVar1 = &"survivable";
								}
								pSVar31 = *ppSVar1;
								args[2] = pSVar31;
								func_0x026009b8(args.m_Items + 2,pSVar31);
								if ((Wardraft_Combat_Gore_GrenadeFace_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								pSVar31 = Wardraft_Combat_Gore_GrenadeFace.Name(side);
								args[3] = pSVar31;
								func_0x026009b8(args.m_Items + 3,pSVar31);
								pSVar31 = Wardraft_Combat_Gore_GrenadeFace.Name(uVar13);
								args[4] = pSVar31;
								func_0x026009b8(args.m_Items + 4,pSVar31);
								blastPoint_00.y = fVar35;
								blastPoint_00.x = fVar33;
								blastPoint_00.z = fVar34;
								bVar8 = Wardraft_Combat_Gore_HalfFace.SideFor(__this_01,blastPoint_00);
								auStack_d0[0] = bVar8;
								pIVar18 =  func_0x02600b74(Wardraft_Combat_Gore_HalfFaceSide_TypeInfo,auStack_d0);
								args[5] = pIVar18;
								func_0x026009b8(args.m_Items + 5,pIVar18);
								pSVar19 = System_String.Format(pSVar19,args);
								Wardraft_Dev_GrenadeFaceSelfTest.Check(__this_02,bVar7,pSVar19,pMVar23);
								uVar26 = (ulong)*(uint *)(lVar25 + 0x18);
								uVar24 = uVar24 + 1;
							} while ((long)uVar24 < (long)(int)*(uint *)(lVar25 + 0x18));
						}
						uVar24 = (ulong)*(uint *)(lVar15 + 0x18);
						uVar30 = uVar30 + 1;
					} while ((long)uVar30 < (long)(int)*(uint *)(lVar15 + 0x18));
				}
				UVar41 = UnityEngine_Transform.get_position(__this_01);
				pUVar28 = UnityEngine_Vector3_TypeInfo.static_fields;
				fVar38 = (pUVar28.forwardVector).x;
				fVar37 = (pUVar28.forwardVector).y;
				fVar36 = (pUVar28.forwardVector).z;
				if ((Wardraft_Combat_Gore_GoreSystem_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				blast_00.x = UVar41.x + fVar38 * 8.5;
				blast_00.y = UVar41.y + fVar37 * 8.5;
				blast_00.z = UVar41.z + fVar36 * 8.5;
				WStack_b8 = Wardraft_Combat_Gore_GoreSystem.BlastHit(__this_01,blast_00);
				if ((Wardraft_Combat_Gore_HeadGore_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pMVar23 = 0x0;
				uVar16 = Wardraft_Combat_Gore_HeadGore.Apply(0,&WStack_b8,s);
				Wardraft_Dev_GrenadeFaceSelfTest.Check(__this_02,uVar16 == 0,"a grenade 8.5 m away: the head stays whole",pMVar23);
				if (__this_01 != null) {
					pUVar20 =  UnityEngine_Component.get_gameObject(__this_01);
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(UnityEngine_Object_TypeInfo);
					}
					UnityEngine_Object.Destroy(pUVar20);
					SVar43 = Wardraft_Dev_GrenadeFaceStress.Run(5000,0x1092);
					if (__this_02 != null) {
						Wardraft_Dev_GrenadeFaceSelfTest.Check(__this_02,SVar43.Item2 == 0,"stress (5000 random blasts, later hits, races, garbage masks, drawn pieces): every count 0",pMVar23);
						if (SVar43.Item2 != 0) {
							if (__this_02.r == null) goto LAB_0296bc2c;
							System_Text_StringBuilder.AppendLine(__this_02.r,SVar43.Item1);
						}
						pWStack_a8 = Wardraft_Combat_Gore_GoreHeadAsset.Get();
						func_0x026009b8(&pWStack_a8,pWStack_a8);
						pWVar6 = pWStack_a8;
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar7 = UnityEngine_Object.op_Inequality(pWVar6,null);
						if (bVar7) {
							if ((Wardraft_Dev_GrenadeFaceSelfTest_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							iVar10 = Wardraft_Dev_GrenadeFaceSelfTest.<Test>g__TrisOf_16_0(1,&pWStack_a8);
							iVar11 = Wardraft_Dev_GrenadeFaceSelfTest.<Test>g__TrisOf_16_0(2,&pWStack_a8);
							bVar7 = iVar10 == iVar11;
						}
						else {
							bVar7 = false;
						}
						if ((Wardraft_Dev_GrenadeFaceSelfTest_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						uVar12 = Wardraft_Dev_GrenadeFaceSelfTest.<Test>g__TrisOf_16_0(1,&pWStack_a8);
						auStack_d0._0_4_ = uVar12;
						pIVar32 = func_0x02600b74(int_TypeInfo,auStack_d0);
						uVar12 = Wardraft_Dev_GrenadeFaceSelfTest.<Test>g__TrisOf_16_0(2,&pWStack_a8);
						SStack_108.Item1 = CONCAT44(SStack_108.Item1._4_4_,uVar12);
						pIVar18 = func_0x02600b74(int_TypeInfo,&SStack_108);
						pMVar23 = 0x0;
						pSVar19 = System_String.Format("the LEFT face-off has exactly the RIGHT one's triangles (left {0} / right {1})",pIVar32,pIVar18);
						Wardraft_Dev_GrenadeFaceSelfTest.Check(__this_02,bVar7,pSVar19,pMVar23);
						uVar30 = 0;
						do {
							if ((pWStack_a8 == null) || (pUVar29 = pWStack_a8.halfLeft, pUVar29 == null)) goto LAB_0296bc2c;
							if ((uint)pUVar29.Length <= uVar30) goto LAB_0296bafc;
							pUVar20 = pUVar29[uVar30];
							pUVar29 = pWStack_a8.halfRight;
							if ((Wardraft_Combat_Gore_GrenadeFace_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							iVar10 = (int)uVar30;
							uVar13 = Wardraft_Combat_Gore_GrenadeFace.Mirror(iVar10);
							if (pUVar29 == null) goto LAB_0296bc2c;
							if ((uint)pUVar29.Length <= uVar13) goto LAB_0296bafc;
							x = pUVar29[(int)uVar13];
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c(UnityEngine_Object_TypeInfo);
							}
							bVar7 = UnityEngine_Object.op_Equality(pUVar20,null);
							bVar9 = UnityEngine_Object.op_Equality(x,null);
							if (bVar7 == bVar9) {
								if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								bVar7 = UnityEngine_Object.op_Equality(pUVar20,null);
								if (!bVar7) {
									if ((pUVar20 != null) && (UnityEngine_Mesh.get_bounds(auStack_d0,pUVar20), uVar22 = auStack_c8._8_8_, x != null)) {
										uVar12 = auStack_d0._0_4_;
										uVar2 = auStack_d0._4_4_;
										uVar3 = auStack_c8._0_4_;
										uVar4 = auStack_c8._4_4_;
										UnityEngine_Mesh.get_bounds(auStack_d0,x);
										uVar5 = auStack_c8._8_8_;
										if ((ABS((float)uVar12 + (float)auStack_d0._0_4_) < 0.0001) && ((ABS((float)uVar2 - (float)auStack_d0._4_4_) < 0.0001 && (ABS((float)uVar3 - (float)auStack_c8._0_4_) < 0.0001)))) {
											uVar12 = auStack_c8._4_4_;
											if ((System_Math_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c();
											}
											fVar37 = (float)uVar22;
											fVar38 = SUB84(uVar22,4);
											fVar40 = (float)uVar5;
											fVar39 = SUB84(uVar5,4);
											fVar36 = ((float)uVar4 + (float)uVar4) - ((float)uVar12 + (float)uVar12);
											fVar37 = (fVar37 + fVar37) - (fVar40 + fVar40);
											fVar38 = (fVar38 + fVar38) - (fVar39 + fVar39);
											if (SQRT(fVar36 * fVar36 + fVar37 * fVar37 + fVar38 * fVar38) < 0.0001) goto LAB_0296b628;
										}
										auStack_d0._0_4_ = iVar10;
										pIVar32 = func_0x02600b74(int_TypeInfo,auStack_d0);
										pSVar19 = "region {0}: the left piece is not the mirrored right piece";
										goto LAB_0296b608;
									}
									goto LAB_0296bc2c;
								}
							}
							else {
								auStack_d0._0_4_ = iVar10;
								pIVar32 = func_0x02600b74(int_TypeInfo,auStack_d0);
								pSVar19 = "region {0}: left / right pieces do not pair";
		LAB_0296b608:
								pSVar19 = System_String.Format(pSVar19,pIVar32);
								Wardraft_Dev_GrenadeFaceSelfTest.Check(__this_02,false,pSVar19,pMVar23);
							}
		LAB_0296b628:
							uVar30 = uVar30 + 1;
						} while (uVar30 != 0x12);
						Wardraft_Dev_GrenadeFaceSelfTest.Check(__this_02,true,"every left piece = the mirrored right piece (bounds)",pMVar23);
						lVar15 = 0;
						do {
							outList =  func_0x02600c80(System_Collections_Generic_List<Mesh>_TypeInfo);
							System_Collections_Generic_List<object>.ctor(outList, Method_System_Collections_Generic_List<Mesh>__ctor__);
							pWVar6 = pWStack_a8;
							if ((Wardraft_Combat_Gore_GoreHeadView_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							uVar30 = lVar15 + 1;
							Wardraft_Combat_Gore_GoreHeadView.CollectPieces(pWVar6,0,(int)uVar30,outList);
							if (pWStack_a8 == null) goto LAB_0296bc2c;
							pUVar29 = pWStack_a8.faceSleeve;
							if (pUVar29 == null) {
		LAB_0296b740:
								bVar7 = false;
							}
							else {
								if ((uint)pUVar29.Length <= uVar30) {
		LAB_0296bafc:
									ThrowIndexOutOfRangeException();
								}
								pUVar20 = pUVar29[lVar15 + 1];
								if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								bVar7 = UnityEngine_Object.op_Inequality(pUVar20,null);
								if (!bVar7) goto LAB_0296b740;
								if ((pWStack_a8 == null) || (pUVar29 = pWStack_a8.faceSleeve, pUVar29 == null)) goto LAB_0296bc2c;
								if ((uint)pUVar29.Length <= uVar30) goto LAB_0296bafc;
								if (outList == null) goto LAB_0296bc2c;
								bVar7 = System_Collections_Generic_List<object>.Contains(outList, pUVar29[lVar15 + 1],  Method_System_Collections_Generic_List<Mesh>_Contains__);
							}
							if (pWStack_a8 == null) goto LAB_0296bc2c;
							pUVar29 = pWStack_a8.faceSeal;
							bVar9 = false;
							if (pUVar29 != null) {
								if ((uint)pUVar29.Length <= uVar30) goto LAB_0296bafc;
								pUVar20 = pUVar29[lVar15 + 1];
								if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								bVar9 = UnityEngine_Object.op_Inequality(pUVar20,null);
								if (bVar9) {
									if ((pWStack_a8 == null) || (pUVar29 = pWStack_a8.faceSeal, pUVar29 == null)) goto LAB_0296bc2c;
									if ((uint)pUVar29.Length <= uVar30) goto LAB_0296bafc;
									if (outList == null) goto LAB_0296bc2c;
									bVar9 = System_Collections_Generic_List<object>.Contains(outList, pUVar29[lVar15 + 1],  Method_System_Collections_Generic_List<Mesh>_Contains__);
								}
								else {
									bVar9 = false;
								}
							}
							if ((bVar9 & bVar7) == 0) {
		LAB_0296b814:
								bVar7 = false;
							}
							else {
								if ((pWStack_a8 == null) || (outList == null)) goto LAB_0296bc2c;
								bVar7 = System_Collections_Generic_List<object>.Contains(outList, pWStack_a8.innerPlug,  Method_System_Collections_Generic_List<Mesh>_Contains__);
								if (!bVar7) goto LAB_0296b814;
								if (pWStack_a8 == null) goto LAB_0296bc2c;
								bVar7 = System_Collections_Generic_List<object>.Contains(outList, pWStack_a8.collarSeal,  Method_System_Collections_Generic_List<Mesh>_Contains__);
							}
							if ((Wardraft_Combat_Gore_GrenadeFace_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							pSVar19 = Wardraft_Combat_Gore_GrenadeFace.Name((int)uVar30);
							if (outList == null) goto LAB_0296bc2c;
							auStack_d0._0_4_ = outList._size;
							pIVar32 = func_0x02600b74(int_TypeInfo,auStack_d0);
							pMVar23 = 0x0;
							pSVar19 = System_String.Format("{0}: draws its neck sleeve, seal, inner plug and collar seal ({1} pieces)",pSVar19,pIVar32);
							Wardraft_Dev_GrenadeFaceSelfTest.Check(__this_02,bVar7,pSVar19,pMVar23);
							lVar15 = lVar15 + 1;
						} while (lVar15 != 3);
						pSVar14 = __this_02.r;
						pSVar19 = "ALL PASSED";
						if (__this_02.failures != 0) {
							auStack_d0._0_4_ = __this_02.failures;
							pIVar32 = func_0x02600b74(int_TypeInfo,auStack_d0);
							pSVar19 = System_String.Format("{0} FAILED",pIVar32);
						}
						if (pSVar14 != null) {
							System_Text_StringBuilder.AppendLine(pSVar14,pSVar19);
							pSVar14 = __this_02.r;
							if (pSVar14 != null) {
								pSVar19 =  (*(pSVar14.klass.vtable)._3_ToString.methodPtr) (pSVar14,(pSVar14.klass.vtable)._3_ToString.method);
								if ((Wardraft_Dev_GrenadeFaceSelfTest_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c(Wardraft_Dev_GrenadeFaceSelfTest_TypeInfo);
								}
								if ((Wardraft_Dev_GrenadeFaceSelfTest_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								Wardraft_Dev_GrenadeFaceSelfTest._LastReport_k__BackingField = pSVar19;
								func_0x026009b8(Wardraft_Dev_GrenadeFaceSelfTest_TypeInfo.static_fields,pSVar19);
								iVar10 = __this_02.failures;
								if ((Wardraft_Dev_GrenadeFaceSelfTest_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								pWVar21 = Wardraft_Dev_GrenadeFaceSelfTest_TypeInfo;
								Wardraft_Dev_GrenadeFaceSelfTest._Failures_k__BackingField = iVar10;
								if ((pWVar21._2).cctor_finished == 0) {
									func_0x02600b6c();
									pWVar21 = Wardraft_Dev_GrenadeFaceSelfTest_TypeInfo;
								}
								pWVar21.static_fields._Running_k__BackingField = false;
								if ((pWVar21._2).cctor_finished == 0) {
									func_0x02600b6c();
									pWVar21 = Wardraft_Dev_GrenadeFaceSelfTest_TypeInfo;
								}
								pSVar19 = pWVar21.static_fields._LastReport_k__BackingField;
								if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c(UnityEngine_Debug_TypeInfo);
								}
								UnityEngine_Debug.Log(pSVar19);
								return false;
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
			this.__1__state = -1;
			if ((Wardraft_Dev_GrenadeFaceSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Dev_GrenadeFaceSelfTest_TypeInfo,method);
				method = extraout_x1_00;
			}
			if ((Wardraft_Dev_GrenadeFaceSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Dev_GrenadeFaceSelfTest_TypeInfo,method);
			}
			Wardraft_Dev_GrenadeFaceSelfTest._Running_k__BackingField = true;
			if (__this_02 != null) {
				__this_02.failures = 0;
				pSVar14 = func_0x02600c80(System_Text_StringBuilder_TypeInfo);
				System_Text_StringBuilder.ctor(pSVar14,"=== part 5 grenade face-off self-test ===\n");
				__this_02.r = pSVar14;
				func_0x026009b8(&__this_02.r,pSVar14);
				this.__2__current = 0x0;
				func_0x026009b8(&this.__2__current,0);
				this.__1__state = 1;
				return true;
			}
		}
		LAB_0296bc2c:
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_GrenadeFaceSelfTest_<Test>d__16_System_Collections_IEnumerator_Reset__);
		FUN_02600b5c(__this_00,uVar1);
	}

	[DebuggerHidden]
	private object System.Collections.IEnumerator.get_Current()
	{
		return this.__2__current;
	}
}

// Namespace: Wardraft.Dev
public class GrenadeFaceSelfTest : MonoBehaviour // TypeDefIndex: 993
{
	// Fields
	[CompilerGenerated]
	private static string <LastReport>k__BackingField; // 0x0
	[CompilerGenerated]
	private static int <Failures>k__BackingField; // 0x8
	[CompilerGenerated]
	private static bool <Running>k__BackingField; // 0xC
	private StringBuilder r; // 0x20
	private int failures; // 0x28

	// Properties
	public static string LastReport { get; set; }
	public static int Failures { get; set; }
	public static bool Running { get; set; }

	// Methods

	[CompilerGenerated]
	public static string get_LastReport()
	{
		if ((Wardraft_Dev_GrenadeFaceSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_GrenadeFaceSelfTest._LastReport_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_LastReport(string value)
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_Dev_GrenadeFaceSelfTest_StaticFields *pWVar4;
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_GrenadeFaceSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_GrenadeFaceSelfTest_TypeInfo,method);
		}
		Wardraft_Dev_GrenadeFaceSelfTest._LastReport_k__BackingField = value;
		pWVar4 = Wardraft_Dev_GrenadeFaceSelfTest_TypeInfo.static_fields;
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
		if ((Wardraft_Dev_GrenadeFaceSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_GrenadeFaceSelfTest._Failures_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_Failures(int value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_GrenadeFaceSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_GrenadeFaceSelfTest_TypeInfo,method);
		}
		Wardraft_Dev_GrenadeFaceSelfTest._Failures_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public static bool get_Running()
	{
		if ((Wardraft_Dev_GrenadeFaceSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_GrenadeFaceSelfTest._Running_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_Running(bool value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_GrenadeFaceSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_GrenadeFaceSelfTest_TypeInfo,method);
		}
		Wardraft_Dev_GrenadeFaceSelfTest._Running_k__BackingField = value;
		return;
	}

	private void Check(bool ok, string what)
	{
		ulong *puVar1;
		System_String_o **ppSVar2;
		char cVar3;
		bool bVar4;
		System_String_o *pSVar5;
		Wardraft_Dev_GrenadeFaceSelfTest_StaticFields *pWVar6;
		System_Text_StringBuilder_o *pSVar7;

		ppSVar2 = &"  PASS  ";
		if (!ok) {
			ppSVar2 = &"  FAIL  ";
		}
		pSVar7 = this.r;
		pSVar5 = System_String.Concat(*ppSVar2,what);
		if (pSVar7 != null) {
			System_Text_StringBuilder.AppendLine(pSVar7,pSVar5);
			if (!ok) {
				this.failures = this.failures + 1;
			}
			pSVar7 = this.r;
			if (pSVar7 != null) {
				pSVar5 =  (*(pSVar7.klass.vtable)._3_ToString.methodPtr) (pSVar7,(pSVar7.klass.vtable)._3_ToString.method);
				if ((Wardraft_Dev_GrenadeFaceSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Dev_GrenadeFaceSelfTest_TypeInfo);
				}
				if ((Wardraft_Dev_GrenadeFaceSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_Dev_GrenadeFaceSelfTest._LastReport_k__BackingField = pSVar5;
				pWVar6 = Wardraft_Dev_GrenadeFaceSelfTest_TypeInfo.static_fields;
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

		if ((Wardraft_Dev_GrenadeFaceSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			method = extraout_x1_00;
		}
		if ((Wardraft_Dev_GrenadeFaceSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			method = extraout_x1_02;
		}
		if (Wardraft_Dev_GrenadeFaceSelfTest._Running_k__BackingField != false) {
			return;
		}
		pSVar1 = Wardraft_Dev_GrenadeFaceSelfTest.Test(this,method);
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

	[IteratorStateMachine(typeof(GrenadeFaceSelfTest.<Test>d__16))]
	private IEnumerator Test()
	{
		System_Collections_IEnumerator_o *__this_00;
		MethodInfo *extraout_x1;

		__this_00 =  func_0x02600c80(Wardraft_Dev_GrenadeFaceSelfTest_<Test>d__16_TypeInfo,method);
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
		Wardraft_Dev_GrenadeFaceSelfTest_StaticFields *pWVar4;

		Wardraft_Dev_GrenadeFaceSelfTest._LastReport_k__BackingField = "";
		pWVar4 = Wardraft_Dev_GrenadeFaceSelfTest_TypeInfo.static_fields;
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
	internal static int <Test>g__TrisOf|16_0(int side, ref GrenadeFaceSelfTest.<>c__DisplayClass16_0 )
	{
		bool bVar1;
		int iVar2;
		uint uVar3;
		int iVar4;
		UnityEngine_Mesh_array *pUVar5;
		int iVar6;
		ulong uVar7;
		UnityEngine_Object_o *pUVar8;

		if ((*param_2 != null) && (pUVar5 = Wardraft_Combat_Gore_GoreHeadAsset.HalfFacePieces(*param_2,param_1), pUVar5 != null)) {
			uVar7 = 0;
			iVar6 = 0;
			do {
				if ((uint)pUVar5.Length <= uVar7) {
		LAB_0296a4c4:
					ThrowIndexOutOfRangeException();
				}
				pUVar8 = pUVar5[uVar7];
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar1 = UnityEngine_Object.op_Inequality(pUVar8,null);
				if (bVar1) {
					if ((uint)pUVar5.Length <= uVar7) goto LAB_0296a4c4;
					pUVar8 = pUVar5[uVar7];
				}
				else {
					if (*param_2 == null) break;
					pUVar8 =  Wardraft_Combat_Gore_GoreHeadAsset.FaceIntactPiece(*param_2,param_1,(int)uVar7);
				}
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar1 = UnityEngine_Object.op_Inequality(pUVar8,null);
				if (bVar1) {
					if (pUVar8 == null) break;
					iVar2 = UnityEngine_Mesh.get_subMeshCount(pUVar8);
					if (0 < iVar2) {
						iVar2 = 0;
						do {
							uVar3 = UnityEngine_Mesh.GetIndexCount(pUVar8,iVar2);
							iVar6 = (int)uVar3 / 3 + iVar6;
							iVar2 = iVar2 + 1;
							iVar4 = UnityEngine_Mesh.get_subMeshCount(pUVar8);
						} while (iVar2 < iVar4);
					}
				}
				uVar7 = uVar7 + 1;
				if (uVar7 == 0x12) {
					return iVar6;
				}
			} while( true );
		}
		ThrowNullReferenceException();
	}
}

