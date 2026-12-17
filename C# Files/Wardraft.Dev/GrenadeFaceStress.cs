// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
[CompilerGenerated]
private struct GrenadeFaceStress.<>c__DisplayClass0_0 // TypeDefIndex: 994
{
	// Fields
	public Random rng; // 0x0
}

// Namespace: Wardraft.Dev
public static class GrenadeFaceStress // TypeDefIndex: 995
{
	// Methods

	public static ValueTuple<string, int> Run(int n, int seed)
	{
		UnityEngine_Vector3_o *pUVar1;
		UnityEngine_Mesh_o **ppUVar2;
		System_Array_o kind;
		System_ValueTuple_string__int__o SVar3;
		bool bVar4;
		byte bVar5;
		uint uVar6;
		uint uVar7;
		int iVar8;
		undefined4 uVar9;
		int iVar10;
		int iVar11;
		Wardraft_Combat_Gore_GoreSettings_o *s;
		Wardraft_Combat_Gore_GoreHeadAsset_o *a;
		System_Random_o *this;
		long lVar12;
		UnityEngine_Object_o *pUVar13;
		System_Text_StringBuilder_o *__this_00;
		UnityEngine_Transform_o *pUVar14;
		ulonglong uVar15;
		Il2CppObject *pIVar16;
		Il2CppObject *pIVar17;
		System_String_o *pSVar18;
		ulonglong uVar19;
		System_String_o *pSVar20;
		ulonglong uVar21;
		System_Array_o *array;
		System_Collections_Generic_HashSet_object__o *__this_01;
		System_Collections_Generic_List_Mesh__o *outList;
		System_Collections_Generic_List_Mesh__o *outList_00;
		System_String_array *values;
		System_Object_array *args;
		long lVar22;
		Il2CppObject *arg2;
		undefined8 uVar23;
		Wardraft_Combat_Gore_HeadGore_StaticFields *pWVar24;
		UnityEngine_Vector3_StaticFields *pUVar25;
		ulong uVar26;
		ulong uVar27;
		UnityEngine_Mesh_array *pUVar28;
		UnityEngine_Mesh_o **ppUVar29;
		ulong uVar30;
		int iVar31;
		void *pvVar32;
		float fVar33;
		float fVar34;
		double dVar35;
		double dVar36;
		double dVar37;
		double dVar38;
		double dVar39;
		double dVar40;
		ulong uVar42;
		float fVar43;
		float fVar44;
		float fVar45;
		float fVar46;
		float fVar47;
		UnityEngine_Vector3_o UVar48;
		UnityEngine_Vector3_o blast;
		UnityEngine_Vector3_o UVar49;
		UnityEngine_Vector3_o blastPoint;
		UnityEngine_Vector3_o blastPoint_00;
		UnityEngine_Vector3_o blast_00;
		UnityEngine_Quaternion_o rotation;
		UnityEngine_Vector3_o headLocalDir;
		UnityEngine_Vector3_o headLocalDir_00;
		UnityEngine_Vector3_o headLocalDir_01;
		UnityEngine_Vector3_o headLocalDir_02;
		UnityEngine_Vector3_o headLocalDir_03;
		UnityEngine_Vector3_o headLocalDir_04;
		UnityEngine_Vector3_o headLocalPoint;
		UnityEngine_Vector3_o headLocalPoint_00;
		UnityEngine_Vector3_o headLocalPoint_01;
		UnityEngine_Vector3_o headLocalPoint_02;
		UnityEngine_Vector3_o headLocalPoint_03;
		UnityEngine_Vector3_o headLocalPoint_04;
		int iStack_1a4;
		int iStack_194;
		undefined8 uStack_190;
		undefined8 uStack_178;
		int iStack_170;
		int iStack_14c;
		int iStack_148;
		int iStack_144;
		int iStack_140;
		int iStack_13c;
		int iStack_138;
		int iStack_134;
		int iStack_130;
		int iStack_12c;
		int iStack_128;
		int iStack_124;
		undefined4 uStack_120;
		undefined4 uStack_11c;
		undefined4 uStack_118;
		undefined4 uStack_114;
		undefined4 uStack_110;
		int iStack_10c;
		System_Collections_Generic_List_Enumerator_T__o SStack_108;
		System_Collections_Generic_List_Enumerator_T__o SStack_f0;
		Wardraft_Combat_Gore_GoreHit_o WStack_d8;
		Wardraft_Combat_Gore_GoreHit_o WStack_d0;
		Wardraft_Combat_Gore_GoreHit_o WStack_c8;
		Wardraft_Combat_Gore_GoreHit_o WStack_c0;
		System_Random_o *pSStack_b8;
		System_ValueTuple_object__int__o SStack_b0;
		float fVar41;

		WStack_c0.kind = 0;
		WStack_c0.energy = 0;
		WStack_c0.px = 0;
		WStack_c0.py = 0;
		WStack_c0.pz = 0;
		WStack_c0.dx = 0;
		WStack_c0.dy = 0;
		WStack_c0.dz = 0;
		WStack_d0.kind = 0;
		WStack_d0.energy = 0;
		WStack_d0.px = 0;
		WStack_d0.py = 0;
		WStack_d0.pz = 0;
		WStack_d0.dx = 0;
		WStack_d0.dy = 0;
		WStack_d0.dz = 0;
		WStack_c8.kind = 0;
		WStack_c8.energy = 0;
		WStack_c8.px = 0;
		WStack_c8.py = 0;
		WStack_c8.pz = 0;
		WStack_c8.dx = 0;
		WStack_c8.dy = 0;
		WStack_c8.dz = 0;
		SStack_f0._current = 0x0;
		WStack_d8.kind = 0;
		WStack_d8.energy = 0;
		WStack_d8.px = 0;
		WStack_d8.py = 0;
		WStack_d8.pz = 0;
		WStack_d8.dx = 0;
		WStack_d8.dy = 0;
		WStack_d8.dz = 0;
		SStack_f0._list = 0x0;
		SStack_f0._index = 0;
		SStack_f0._version = 0;
		s = Wardraft_Combat_Gore_GoreSettings.Get();
		a = Wardraft_Combat_Gore_GoreHeadAsset.Get();
		this = func_0x02600c80(System_Random_TypeInfo);
		System_Random.ctor(this,seed);
		pSStack_b8 = this;
		func_0x026009b8(&pSStack_b8,this);
		lVar12 = func_0x02600adc(int___TypeInfo,4);
		pUVar13 = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
		UnityEngine_GameObject.ctor(pUVar13,"[GrenadeFaceStressHead]");
		__this_00 = func_0x02600c80(System_Text_StringBuilder_TypeInfo);
		System_Text_StringBuilder.ctor(__this_00);
		if (n < 1) {
			uStack_190 = 0;
			iStack_14c = 0;
			iVar31 = 0;
			iStack_1a4 = 0;
			iStack_194 = 0;
			iStack_170 = 0;
			uStack_178 = 0;
		}
		else {
			uStack_178 = 0;
			iStack_170 = 0;
			uStack_190 = 0;
			iStack_194 = 0;
			iStack_1a4 = 0;
			iVar31 = 0;
			do {
				pUVar14 = UnityEngine_GameObject.get_transform(pUVar13);
				dVar35 = (double)(*(pSStack_b8.klass.vtable)._8_NextDouble.methodPtr) (pSStack_b8,(pSStack_b8.klass.vtable)._8_NextDouble.method);
				dVar36 = (double)(*(pSStack_b8.klass.vtable)._8_NextDouble.methodPtr) (pSStack_b8,(pSStack_b8.klass.vtable)._8_NextDouble.method);
				dVar37 = (double)(*(pSStack_b8.klass.vtable)._8_NextDouble.methodPtr) (pSStack_b8,(pSStack_b8.klass.vtable)._8_NextDouble.method);
				dVar38 = (double)(*(pSStack_b8.klass.vtable)._8_NextDouble.methodPtr) (pSStack_b8,(pSStack_b8.klass.vtable)._8_NextDouble.method);
				dVar39 = (double)(*(pSStack_b8.klass.vtable)._8_NextDouble.methodPtr) (pSStack_b8,(pSStack_b8.klass.vtable)._8_NextDouble.method);
				dVar40 = (double)(*(pSStack_b8.klass.vtable)._8_NextDouble.methodPtr) (pSStack_b8,(pSStack_b8.klass.vtable)._8_NextDouble.method);
				UVar48.x = (float)dVar38 * 360.0 * 0.017453292;
				UVar48.y = (float)dVar39 * 360.0 * 0.017453292;
				UVar48.z = (float)dVar40 * 360.0 * 0.017453292;
				rotation = UnityEngine_Quaternion.Internal_FromEulerRad(UVar48);
				UVar49.x = (float)dVar35 * 50.0;
				UVar49.y = (float)dVar36 * 5.0;
				UVar49.z = (float)dVar37 * 50.0;
				UnityEngine_Transform.SetPositionAndRotation(pUVar14,UVar49,rotation);
				pUVar14 = UnityEngine_GameObject.get_transform(pUVar13);
				if ((Wardraft_Combat_Gore_HeadGore_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pWVar24 = Wardraft_Combat_Gore_HeadGore_TypeInfo.static_fields;
				UVar48 = UnityEngine_Transform.TransformPoint(pUVar14,(pWVar24.Center).x,(pWVar24.Center).y,(pWVar24.Center).z);
				fVar41 = UVar48.z;
				fVar47 = UVar48.y;
				fVar43 = fVar47;
				fVar44 = fVar41;
				fVar33 = (float)Wardraft_Dev_GrenadeFaceStress.<Run>g__Sphere_0_1(&pSStack_b8);
				dVar35 = (double)(*(pSStack_b8.klass.vtable)._8_NextDouble.methodPtr) (pSStack_b8,(pSStack_b8.klass.vtable)._8_NextDouble.method);
				if ((Wardraft_Combat_Gore_GoreSystem_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				fVar34 = (float)dVar35 * 9.0 + 0.3;
				fVar33 = UVar48.x + fVar33 * fVar34;
				fVar44 = fVar41 + fVar44 * fVar34;
				fVar43 = fVar47 + fVar43 * fVar34;
				blast.y = fVar43;
				blast.x = fVar33;
				blast.z = fVar44;
				uVar26 = (ulong)(uint)fVar44;
				uVar30 = (ulong)(uint)fVar43;
				WStack_c0 = Wardraft_Combat_Gore_GoreSystem.BlastHit(pUVar14,blast);
				bVar4 = Wardraft_Combat_Gore_GoreHit.get_Valid(&WStack_c0);
				if (bVar4) {
					dVar35 = (double)(*(pSStack_b8.klass.vtable)._8_NextDouble.methodPtr) (pSStack_b8,(pSStack_b8.klass.vtable)._8_NextDouble.method);
					uVar30 = 0x3e99999a;
					if ((float)dVar35 < 0.3) {
						bVar5 = WStack_c0.energy;
						dVar35 = (double)(*(pSStack_b8.klass.vtable)._8_NextDouble.methodPtr) (pSStack_b8,(pSStack_b8.klass.vtable)._8_NextDouble.method);
						if ((System_Math_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						dVar37 = (double)((float)bVar5 * (float)dVar35);
						dVar36 = (double)func_0x05699b50(dVar37,&SStack_108);
						if (0.0 <= (float)bVar5 * (float)dVar35) {
							if (dVar36 == 0.5) {
								dVar35 = 1.0;
								goto LAB_0296c37c;
							}
							dVar36 = (double)(long)(dVar37 + 0.5);
						}
						else if (dVar36 == -0.5) {
							dVar35 = -1.0;
		LAB_0296c37c:
							dVar36 = (double)CONCAT44(SStack_108._list._4_4_,(uint)SStack_108._list);
							if (((long)dVar36 & 1U) != 0) {
								dVar36 = dVar36 + dVar35;
							}
						}
						else {
							dVar36 = (double)(long)(dVar37 + -0.5);
						}
						uVar30 = 0;
						bVar5 = 0;
						if (dVar36 != INFINITY) {
							bVar5 = (byte)(int)dVar36;
						}
						WStack_c0.energy = bVar5;
					}
				}
				if ((Wardraft_Combat_Gore_HeadGore_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				uVar15 = Wardraft_Combat_Gore_HeadGore.Apply(0,&WStack_c0,s);
				if ((Wardraft_Combat_Gore_GrenadeFace_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				uVar6 = Wardraft_Combat_Gore_GrenadeFace.SideOfMask(uVar15);
				bVar4 = Wardraft_Combat_Gore_GrenadeFace.OverThreshold(&WStack_c0,s);
				if (bVar4) {
					uStack_178 = CONCAT44(uStack_178._4_4_ + 1,(int)uStack_178);
					if (uVar6 - 1 < 3) {
						lVar22 = lVar12 + (ulong)uVar6 * 4;
						*(int *)(lVar22 + 0x20) = *(int *)(lVar22 + 0x20) + 1;
						UVar49 = Wardraft_Combat_Gore_GoreHit.get_Direction(&WStack_c0);
						if ((Wardraft_Combat_Gore_GrenadeFace_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						uVar7 = Wardraft_Combat_Gore_GrenadeFace.SideFor(UVar49);
						iVar10 = uStack_190._4_4_;
						if (uVar6 != uVar7) {
							iVar10 = uStack_190._4_4_ + 1;
						}
						uStack_190 = CONCAT44(iVar10,(int)uStack_190);
						blastPoint.y = fVar43;
						blastPoint.x = fVar33;
						blastPoint.z = fVar44;
						uVar26 = (ulong)(uint)fVar44;
						uVar30 = (ulong)(uint)fVar43;
						bVar5 = Wardraft_Combat_Gore_HalfFace.SideFor(pUVar14,blastPoint);
						if ((uVar6 != bVar5) && (iStack_194 = iStack_194 + 1, iStack_194 < 8)) {
							blastPoint_00.y = fVar43;
							blastPoint_00.x = fVar33;
							blastPoint_00.z = fVar44;
							uVar26 = (ulong)(uint)fVar44;
							uVar30 = (ulong)(uint)fVar43;
							bVar5 = Wardraft_Combat_Gore_HalfFace.SideFor(pUVar14,blastPoint_00);
							iStack_10c = CONCAT31(iStack_10c._1_3_,bVar5);
							pIVar16 =  func_0x02600b74(Wardraft_Combat_Gore_HalfFaceSide_TypeInfo,&iStack_10c);
							SStack_108._list._0_4_ = uVar6;
							pIVar17 = func_0x02600b74(int_TypeInfo,&SStack_108);
							pSVar18 = System_String.Format("  byte {0} vs mask {1}",pIVar16,pIVar17);
							System_Text_StringBuilder.AppendLine(__this_00,pSVar18);
						}
						if ((Wardraft_Combat_Gore_GrenadeFace_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						uVar7 = Wardraft_Combat_Gore_GrenadeFace.DrawSide(uVar15,0);
						if (uVar7 == uVar6) {
							if ((Wardraft_Combat_Gore_GrenadeFace_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							uVar7 = Wardraft_Combat_Gore_GrenadeFace.DrawSide(uVar15,uVar6);
							if (uVar7 != uVar6) goto LAB_0296c5c4;
						}
						else {
		LAB_0296c5c4:
							iStack_170 = iStack_170 + 1;
						}
						iVar8 = (*(pSStack_b8.klass.vtable)._7_Next.methodPtr) (pSStack_b8,3,(pSStack_b8.klass.vtable)._7_Next.method);
						iVar8 = iVar8 + 1;
						uVar19 = uVar15;
						if (0 < iVar8) {
							do {
								uVar9 = (*(pSStack_b8.klass.vtable)._7_Next.methodPtr) (pSStack_b8,7,(pSStack_b8.klass.vtable)._7_Next.method);
								fVar44 = (float)uVar26;
								fVar43 = (float)uVar30;
								switch(uVar9) {
								case 0:
									fVar33 = (float)Wardraft_Dev_GrenadeFaceStress.<Run>g__Sphere_0_1(&pSStack_b8);
									dVar35 = (double)(*(pSStack_b8.klass.vtable)._8_NextDouble.methodPtr) (pSStack_b8, (pSStack_b8.klass.vtable)._8_NextDouble.method);
									if ((Wardraft_Combat_Gore_GoreSystem_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									fVar34 = (float)dVar35 * 6.0 + 0.3;
									blast_00.x = UVar48.x + fVar33 * fVar34;
									blast_00.y = fVar47 + fVar43 * fVar34;
									blast_00.z = fVar41 + fVar44 * fVar34;
									uVar26 = (ulong)(uint)blast_00.z;
									uVar30 = (ulong)(uint)blast_00.y;
									WStack_c8 = Wardraft_Combat_Gore_GoreSystem.BlastHit(pUVar14,blast_00);
									break;
								case 1:
									dVar35 = (double)(*(pSStack_b8.klass.vtable)._8_NextDouble.methodPtr) (pSStack_b8, (pSStack_b8.klass.vtable)._8_NextDouble.method);
									if ((Wardraft_Combat_Gore_HeadGore_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									pWVar24 = Wardraft_Combat_Gore_HeadGore_TypeInfo.static_fields;
									fVar44 = (pWVar24.Center).x;
									fVar34 = (pWVar24.Center).y;
									fVar33 = (pWVar24.Center).z;
									fVar43 = (float)Wardraft_Dev_GrenadeFaceStress.<Run>g__Sphere_0_1(&pSStack_b8);
									uVar27 = uVar30;
									uVar42 = uVar26;
									uVar9 = Wardraft_Dev_GrenadeFaceStress.<Run>g__Sphere_0_1(&pSStack_b8);
									headLocalPoint_01.z = fVar33 + (float)uVar26 * 0.12;
									headLocalPoint_01.y = fVar34 + (float)uVar30 * 0.12;
									headLocalPoint_01.x = fVar44 + fVar43 * 0.12;
									headLocalDir_01.y = (undefined4)uVar27;
									headLocalDir_01.x = (float)uVar9;
									headLocalDir_01.z = (float)uVar42;
									uVar26 = (ulong)(uint)headLocalPoint_01.y;
									uVar30 = (ulong)(uint)headLocalPoint_01.x;
									WStack_c8 = Wardraft_Combat_Gore_GoreHit.Make(1,(float)dVar35 * 255.0,headLocalPoint_01,headLocalDir_01);
									break;
								case 2:
									dVar35 = (double)(*(pSStack_b8.klass.vtable)._8_NextDouble.methodPtr) (pSStack_b8, (pSStack_b8.klass.vtable)._8_NextDouble.method);
									if ((Wardraft_Combat_Gore_HeadGore_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									pWVar24 = Wardraft_Combat_Gore_HeadGore_TypeInfo.static_fields;
									fVar44 = (pWVar24.Center).x;
									fVar34 = (pWVar24.Center).y;
									fVar33 = (pWVar24.Center).z;
									fVar43 = (float)Wardraft_Dev_GrenadeFaceStress.<Run>g__Sphere_0_1(&pSStack_b8);
									uVar27 = uVar30;
									uVar42 = uVar26;
									uVar9 = Wardraft_Dev_GrenadeFaceStress.<Run>g__Sphere_0_1(&pSStack_b8);
									headLocalPoint.z = fVar33 + (float)uVar26 * 0.12;
									headLocalPoint.y = fVar34 + (float)uVar30 * 0.12;
									headLocalPoint.x = fVar44 + fVar43 * 0.12;
									headLocalDir.y = (undefined4)uVar27;
									headLocalDir.x = (float)uVar9;
									headLocalDir.z = (float)uVar42;
									uVar26 = (ulong)(uint)headLocalPoint.y;
									uVar30 = (ulong)(uint)headLocalPoint.x;
									WStack_c8 = Wardraft_Combat_Gore_GoreHit.Make(6,(float)dVar35 * 255.0,headLocalPoint,headLocalDir);
									break;
								case 3:
									if ((Wardraft_Combat_Gore_HeadGore_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									pWVar24 = Wardraft_Combat_Gore_HeadGore_TypeInfo.static_fields;
									fVar44 = (pWVar24.Center).x;
									fVar33 = (pWVar24.Center).y;
									fVar34 = (pWVar24.Center).z;
									fVar43 = (float)Wardraft_Dev_GrenadeFaceStress.<Run>g__Sphere_0_1(&pSStack_b8);
									uVar27 = uVar30;
									uVar42 = uVar26;
									uVar9 = Wardraft_Dev_GrenadeFaceStress.<Run>g__Sphere_0_1(&pSStack_b8);
									headLocalPoint_00.z = fVar34 + (float)uVar26 * 0.1;
									headLocalPoint_00.y = fVar33 + (float)uVar30 * 0.1;
									headLocalPoint_00.x = fVar44 + fVar43 * 0.1;
									headLocalDir_00.y = (undefined4)uVar27;
									headLocalDir_00.x = (float)uVar9;
									headLocalDir_00.z = (float)uVar42;
									uVar26 = (ulong)(uint)headLocalPoint_00.y;
									uVar30 = (ulong)(uint)headLocalPoint_00.x;
									WStack_c8 = Wardraft_Combat_Gore_GoreHit.Make(2,40.0,headLocalPoint_00,headLocalDir_00);
									break;
								case 4:
									if ((Wardraft_Combat_Gore_HeadGore_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									pUVar1 = &Wardraft_Combat_Gore_HeadGore.Center;
									fVar44 = pUVar1.x;
									fVar43 = (Wardraft_Combat_Gore_HeadGore.Center).y;
									UVar49 = *pUVar1;
									uVar26 = (ulong)(uint)fVar43;
									uVar30 = (ulong)(uint)fVar44;
									WStack_c8 = Wardraft_Combat_Gore_GoreHit.Make(5,255.0,UVar49, UnityEngine_Vector3.downVector);
									break;
								case 5:
									pUVar25 = UnityEngine_Vector3_TypeInfo.static_fields;
									fVar44 = (pUVar25.zeroVector).x;
									fVar43 = (pUVar25.zeroVector).y;
									UVar49 = pUVar25.zeroVector;
									if (cRam0000000005e091e6 == '\0') {
										func_0x02600a0c(&UnityEngine_Vector3_TypeInfo);
										cRam0000000005e091e6 = '\x01';
										pUVar25 = UnityEngine_Vector3_TypeInfo.static_fields;
									}
									uVar26 = (ulong)(uint)fVar43;
									uVar30 = (ulong)(uint)fVar44;
									WStack_c8 = Wardraft_Combat_Gore_GoreHit.Make(3,255.0,UVar49,pUVar25.rightVector);
									break;
								default:
									if ((Wardraft_Combat_Gore_HeadGore_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									pWVar24 = Wardraft_Combat_Gore_HeadGore_TypeInfo.static_fields;
									fVar43 = (pWVar24.Center).x;
									fVar44 = (pWVar24.Center).y;
									fVar33 = (pWVar24.Center).z;
									pUVar25 = UnityEngine_Vector3_TypeInfo.static_fields;
									fVar46 = (pUVar25.backVector).x;
									fVar45 = (pUVar25.backVector).y;
									fVar34 = (pUVar25.backVector).z;
									if (cRam0000000005e09133 == '\0') {
										func_0x02600a0c(&UnityEngine_Vector3_TypeInfo);
										cRam0000000005e09133 = '\x01';
										pUVar25 = UnityEngine_Vector3_TypeInfo.static_fields;
									}
									headLocalPoint_02.x = fVar43 + fVar46 * 0.11;
									headLocalPoint_02.y = fVar44 + fVar45 * 0.11;
									headLocalPoint_02.z = fVar33 + fVar34 * 0.11;
									uVar26 = (ulong)(uint)headLocalPoint_02.y;
									uVar30 = (ulong)(uint)headLocalPoint_02.x;
									WStack_c8 = Wardraft_Combat_Gore_GoreHit.Make(1,255.0,headLocalPoint_02,pUVar25.forwardVector);
								}
								if ((Wardraft_Combat_Gore_HeadGore_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								uVar19 = Wardraft_Combat_Gore_HeadGore.Apply(uVar19,&WStack_c8,s);
								iVar8 = iVar8 + -1;
							} while (iVar8 != 0);
							if ((uVar19 != uVar15) && (iStack_1a4 = iStack_1a4 + 1, iStack_1a4 < 8)) {
								if ((Wardraft_Combat_Gore_HeadGore_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								pSVar18 = Wardraft_Combat_Gore_HeadGore.Describe(uVar15);
								pSVar20 = Wardraft_Combat_Gore_HeadGore.Describe(uVar19);
								pSVar18 = System_String.Concat("  a later hit changed ",pSVar18," -> ",pSVar20);
								System_Text_StringBuilder.AppendLine(__this_00,pSVar18);
							}
						}
						dVar35 = (double)(*(pSStack_b8.klass.vtable)._8_NextDouble.methodPtr) (pSStack_b8,(pSStack_b8.klass.vtable)._8_NextDouble.method);
						if ((Wardraft_Combat_Gore_HeadGore_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pWVar24 = Wardraft_Combat_Gore_HeadGore_TypeInfo.static_fields;
						fVar44 = (pWVar24.Center).x;
						fVar33 = (pWVar24.Center).y;
						fVar47 = (pWVar24.Center).z;
						fVar43 = (float)Wardraft_Dev_GrenadeFaceStress.<Run>g__Sphere_0_1(&pSStack_b8);
						uVar27 = uVar30;
						uVar42 = uVar26;
						uVar9 = Wardraft_Dev_GrenadeFaceStress.<Run>g__Sphere_0_1(&pSStack_b8);
						headLocalPoint_03.z = fVar47 + (float)uVar26 * 0.12;
						headLocalPoint_03.y = fVar33 + (float)uVar30 * 0.12;
						headLocalPoint_03.x = fVar44 + fVar43 * 0.12;
						headLocalDir_02.y = (undefined4)uVar27;
						headLocalDir_02.x = (float)uVar9;
						headLocalDir_02.z = (float)uVar42;
						uVar26 = (ulong)(uint)headLocalPoint_03.y;
						uVar30 = (ulong)(uint)headLocalPoint_03.x;
						WStack_d0 = Wardraft_Combat_Gore_GoreHit.Make(1,(float)dVar35 * 255.0,headLocalPoint_03,headLocalDir_02);
						uVar19 = Wardraft_Combat_Gore_HeadGore.Apply(0,&WStack_d0,s);
						uVar21 = Wardraft_Combat_Gore_HeadGore.Merge(uVar19,uVar15);
						if (uVar21 == uVar15) {
							if ((Wardraft_Combat_Gore_HeadGore_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							uVar19 = Wardraft_Combat_Gore_HeadGore.Merge(uVar15,uVar19);
							if (uVar19 == uVar15) goto LAB_0296cc90;
						}
						uStack_190 = CONCAT44(iVar10,(int)uStack_190 + 1);
					}
					else {
						iStack_170 = iStack_170 + 1;
						if (iStack_170 < 8) {
							if ((Wardraft_Combat_Gore_HeadGore_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							pSVar18 = Wardraft_Combat_Gore_HeadGore.Describe(uVar15);
							pSVar18 = System_String.Concat("  over the threshold, no face-off: ",pSVar18);
							System_Text_StringBuilder.AppendLine(__this_00,pSVar18);
						}
					}
				}
				else {
					uStack_178 = CONCAT44(uStack_178._4_4_,(int)uStack_178 + 1);
					if ((uVar15 != 0) && (iStack_170 = iStack_170 + 1, iStack_170 < 8)) {
						if ((Wardraft_Combat_Gore_HeadGore_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pSVar18 = Wardraft_Combat_Gore_HeadGore.Describe(uVar15);
						pSVar18 = System_String.Concat("  under the threshold but mask ",pSVar18);
						System_Text_StringBuilder.AppendLine(__this_00,pSVar18);
					}
				}
		LAB_0296cc90:
				iVar31 = iVar31 + 1;
			} while (iVar31 != n);
			iVar31 = n + 3;
			if (-1 < n) {
				iVar31 = n;
			}
			if (n < 4) {
				iStack_14c = 0;
			}
			else {
				iStack_14c = 0;
				iVar31 = iVar31 >> 2;
				do {
					array = func_0x02600adc(Wardraft_Combat_Gore_GoreKind___TypeInfo,4);
					System_Runtime_CompilerServices_RuntimeHelpers.InitializeArray(array, _Field_<PrivateImplementationDetails>_96B5F3E79317EB6CC6E484A5943906FD81FAC5AB33C0155AE8FC062BCB8FC34F);
					uVar6 = (*(pSStack_b8.klass.vtable)._7_Next.methodPtr) (pSStack_b8,*(undefined4 *)(array + 0x18), (pSStack_b8.klass.vtable)._7_Next.method);
					kind = array[(long)(int)uVar6 + 0x20];
					dVar35 = (double)(*(pSStack_b8.klass.vtable)._8_NextDouble.methodPtr) (pSStack_b8,(pSStack_b8.klass.vtable)._8_NextDouble.method);
					if ((Wardraft_Combat_Gore_HeadGore_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pWVar24 = Wardraft_Combat_Gore_HeadGore_TypeInfo.static_fields;
					fVar47 = (pWVar24.Center).x;
					fVar44 = (pWVar24.Center).y;
					fVar33 = (pWVar24.Center).z;
					fVar43 = (float)Wardraft_Dev_GrenadeFaceStress.<Run>g__Sphere_0_1(&pSStack_b8);
					uVar27 = uVar30;
					uVar42 = uVar26;
					uVar9 = Wardraft_Dev_GrenadeFaceStress.<Run>g__Sphere_0_1(&pSStack_b8);
					headLocalPoint_04.z = fVar33 + (float)uVar26 * 0.12;
					headLocalPoint_04.x = fVar47 + fVar43 * 0.12;
					headLocalPoint_04.y = fVar44 + (float)uVar30 * 0.12;
					headLocalDir_03.y = (undefined4)uVar27;
					headLocalDir_03.x = (float)uVar9;
					headLocalDir_03.z = (float)uVar42;
					uVar26 = (ulong)(uint)headLocalPoint_04.y;
					uVar30 = (ulong)(uint)headLocalPoint_04.x;
					WStack_d0 = Wardraft_Combat_Gore_GoreHit.Make((byte)kind,(float)dVar35 * 195.0 + 60.0,headLocalPoint_04, headLocalDir_03);
					uVar15 = Wardraft_Combat_Gore_HeadGore.Apply(0,&WStack_d0,s);
					if (uVar15 != 0) {
						dVar35 = (double)(*(pSStack_b8.klass.vtable)._8_NextDouble.methodPtr) (pSStack_b8,(pSStack_b8.klass.vtable)._8_NextDouble.method);
						if ((Wardraft_Combat_Gore_HeadGore_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						uVar23 = 0x3f000000;
						fVar43 = Wardraft_Combat_Gore_HeadGore.BlastEnergy((float)dVar35 * 6.0 + 0.5,s);
						pUVar1 = &Wardraft_Combat_Gore_HeadGore.Center;
						fVar44 = pUVar1.x;
						fVar33 = (Wardraft_Combat_Gore_HeadGore.Center).y;
						UVar48 = *pUVar1;
						uVar9 = Wardraft_Dev_GrenadeFaceStress.<Run>g__Sphere_0_1(&pSStack_b8);
						headLocalDir_04.y = (undefined4)uVar23;
						headLocalDir_04.x = (float)uVar9;
						headLocalDir_04.z = (float)uVar26;
						uVar26 = (ulong)(uint)fVar33;
						uVar30 = (ulong)(uint)fVar44;
						WStack_d8 = Wardraft_Combat_Gore_GoreHit.Make(4,fVar43,UVar48,headLocalDir_04);
						uVar19 = Wardraft_Combat_Gore_HeadGore.Apply(uVar15,&WStack_d8,s);
						if ((uVar19 != uVar15) && (iStack_14c = iStack_14c + 1, iStack_14c < 8)) {
							SStack_108._list._0_4_ = CONCAT31(SStack_108._list._1_3_,kind);
							pIVar16 =  func_0x02600b74(Wardraft_Combat_Gore_GoreKind_TypeInfo,&SStack_108);
							if ((Wardraft_Combat_Gore_HeadGore_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							pSVar18 = Wardraft_Combat_Gore_HeadGore.Describe(uVar15);
							pSVar20 = Wardraft_Combat_Gore_HeadGore.Describe(uVar19);
							pSVar18 = System_String.Format("  {0} then grenade changed {1} -> {2}",pIVar16,pSVar18, pSVar20);
							System_Text_StringBuilder.AppendLine(__this_00,pSVar18);
						}
						if ((Wardraft_Combat_Gore_GrenadeFace_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						iVar10 = Wardraft_Combat_Gore_GrenadeFace.DrawSide(uVar19,0);
						if (iVar10 != 0) {
							iStack_14c = iStack_14c + 1;
						}
					}
					iVar31 = iVar31 + -1;
				} while (iVar31 != 0);
			}
			if (n < 1) {
				iVar31 = 0;
			}
			else {
				iVar31 = 0;
				iVar10 = 0;
				do {
					uVar15 = 0;
					iVar8 = 0;
					do {
						bVar5 = (*(pSStack_b8.klass.vtable)._7_Next.methodPtr) (pSStack_b8,3,(pSStack_b8.klass.vtable)._7_Next.method);
						if ((Wardraft_Combat_Gore_HeadGore_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						uVar15 = Wardraft_Combat_Gore_HeadGore.WithState(uVar15,iVar8,bVar5);
						iVar8 = iVar8 + 1;
					} while (iVar8 != 0x12);
					iVar8 = (*(pSStack_b8.klass.vtable)._7_Next.methodPtr) (pSStack_b8,4,(pSStack_b8.klass.vtable)._7_Next.method);
					uVar30 = uVar15 | 0x1000000000;
					if (iVar8 != 0) {
						uVar30 = uVar15;
					}
					if ((Wardraft_Combat_Gore_GrenadeFace_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(Wardraft_Combat_Gore_GrenadeFace_TypeInfo);
					}
					iVar8 = Wardraft_Combat_Gore_GrenadeFace.DrawSide(uVar30 | 0xe000000000,0);
					if (2 < iVar8 - 1U) {
						iVar31 = iVar31 + 1;
					}
					iVar8 = (*(pSStack_b8.klass.vtable)._7_Next.methodPtr) (pSStack_b8,3,(pSStack_b8.klass.vtable)._7_Next.method);
					iVar11 = (*(pSStack_b8.klass.vtable)._7_Next.methodPtr) (pSStack_b8,6,(pSStack_b8.klass.vtable)._7_Next.method);
					if ((Wardraft_Combat_Gore_GrenadeFace_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					iVar11 = Wardraft_Combat_Gore_GrenadeFace.DrawSide(uVar30 | (ulong)(iVar11 + 1) << 0x25,iVar8 + 1);
					iVar10 = iVar10 + 1;
					if (iVar11 != iVar8 + 1) {
						iVar31 = iVar31 + 1;
					}
				} while (iVar10 != n);
			}
		}
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		UnityEngine_Object.DestroyImmediate(pUVar13);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar4 = UnityEngine_Object.op_Inequality(a,null);
		if (bVar4) {
			__this_01 =  func_0x02600c80(System_Collections_Generic_HashSet<Mesh>_TypeInfo);
			System_Collections_Generic_HashSet<object>.ctor(__this_01, Method_System_Collections_Generic_HashSet<Mesh>__ctor__);
			pSVar20 = func_0x02600adc(UnityEngine_Mesh_____TypeInfo,6);
			pSVar18 = pSVar20;
			if ((a == null) || (pSVar20 == null)) goto LAB_0296dd3c;
			if (*(int *)&pSVar20[1].klass == 0) goto LAB_0296dd34;
			pSVar20[1].monitor = a.gone;
			func_0x026009b8(&pSVar20[1].monitor);
			if (*(uint *)&pSVar20[1].klass < 2) goto LAB_0296dd34;
			*(UnityEngine_Mesh_array **)&pSVar20[1]._stringLength = a.damaged;
			func_0x026009b8(&pSVar20[1]._stringLength);
			if (*(uint *)&pSVar20[1].klass < 3) goto LAB_0296dd34;
			pSVar20[2].klass = a.damagedAlt;
			func_0x026009b8(pSVar20 + 2);
			if (*(uint *)&pSVar20[1].klass < 4) goto LAB_0296dd34;
			pSVar20[2].monitor = a.fringe;
			func_0x026009b8(&pSVar20[2].monitor);
			if (*(uint *)&pSVar20[1].klass < 5) goto LAB_0296dd34;
			*(UnityEngine_Mesh_array **)&pSVar20[2]._stringLength = a.sliced;
			func_0x026009b8(&pSVar20[2]._stringLength);
			if (*(uint *)&pSVar20[1].klass < 6) goto LAB_0296dd34;
			pSVar20[3].klass = a.slicedGone;
			func_0x026009b8(pSVar20 + 3);
			if (0 < (int)pSVar20[1].klass) {
				uVar30 = 0;
				uVar26 = (ulong)pSVar20[1].klass & 0xffffffff;
				do {
					if (uVar26 <= uVar30) goto LAB_0296dd34;
					pvVar32 = (&pSVar20[1].monitor)[uVar30];
					if ((pvVar32 != (void *)0x0) && (0 < (int)*(ulong *)((long)pvVar32 + 0x18))) {
						uVar26 = 0;
						uVar27 = *(ulong *)((long)pvVar32 + 0x18) & 0xffffffff;
						do {
							if (uVar27 <= uVar26) goto LAB_0296dd34;
							pUVar13 = *(UnityEngine_Object_o **)((long)pvVar32 + uVar26 * 8 + 0x20);
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							bVar4 = UnityEngine_Object.op_Inequality(pUVar13,null);
							if (bVar4) {
								pSVar18 = 0x1;
								if (__this_01 == null) goto LAB_0296dd3c;
								System_Collections_Generic_HashSet<object>.Add(__this_01,pUVar13, Method_System_Collections_Generic_HashSet<Mesh>_Add__);
							}
							uVar27 = (ulong)*(uint *)((long)pvVar32 + 0x18);
							uVar26 = uVar26 + 1;
						} while ((long)uVar26 < (long)(int)*(uint *)((long)pvVar32 + 0x18));
						uVar26 = (ulong)*(uint *)&pSVar20[1].klass;
					}
					uVar30 = uVar30 + 1;
				} while ((long)uVar30 < (long)(int)uVar26);
			}
			pUVar13 = a.popped;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar4 = UnityEngine_Object.op_Inequality(pUVar13,null);
			if (bVar4) {
				pSVar18 = 0x1;
				if (__this_01 == null) goto LAB_0296dd3c;
				System_Collections_Generic_HashSet<object>.Add(__this_01,a.popped, Method_System_Collections_Generic_HashSet<Mesh>_Add__);
			}
			ppUVar2 = &a.faceNeckSleeve;
			iStack_148 = 0;
			iVar10 = 0;
			uVar30 = 1;
			do {
				outList =  func_0x02600c80(System_Collections_Generic_List<Mesh>_TypeInfo);
				System_Collections_Generic_List<object>.ctor(outList, Method_System_Collections_Generic_List<Mesh>__ctor__);
				if ((Wardraft_Combat_Gore_GoreHeadView_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				uVar6 = (uint)uVar30;
				uVar7 = Wardraft_Combat_Gore_GoreHeadView.CollectPieces(a,0,uVar6,outList);
				pSVar18 = (ulong)uVar7;
				if (outList == null) goto LAB_0296dd3c;
				System_Collections_Generic_List<object>.GetEnumerator(&SStack_108,outList, Method_System_Collections_Generic_List<Mesh>_GetEnumerator__);
				SStack_f0._list =  CONCAT44(SStack_108._list._4_4_,(uint)SStack_108._list);
				SStack_f0._index = SStack_108._index;
				SStack_f0._version = SStack_108._version;
				SStack_f0._current = SStack_108._current;
				while (bVar4 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_f0,  Method_System_Collections_Generic_List_Enumerator<Mesh>_MoveNext__), pIVar16 = SStack_f0._current, bVar4) {
					bVar4 = System_Collections_Generic_HashSet<object>.Contains(__this_01,SStack_f0._current,  Method_System_Collections_Generic_HashSet<Mesh>_Contains__);
					if (bVar4) {
						iStack_148 = iStack_148 + 1;
						SStack_108._list._0_4_ = uVar6;
						pIVar17 = func_0x02600b74(int_TypeInfo,&SStack_108);
						pSVar18 = UnityEngine_Object.get_name(pIVar16);
						pSVar18 = System_String.Format("  side {0} draws {1}",pIVar17,pSVar18);
						System_Text_StringBuilder.AppendLine(__this_00,pSVar18);
					}
				}
				System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_f0,  Method_System_Collections_Generic_List_Enumerator<Mesh>_Dispose__);
				pUVar28 = a.faceSleeve;
				if (outList._size < 0x14) {
					iVar10 = iVar10 + 1;
				}
				ppUVar29 = ppUVar2;
				if ((pUVar28 != null) && (uVar7 = (uint)pUVar28.Length, (long)uVar30 < (long)(int)uVar7)) {
					if (uVar7 <= uVar30) goto LAB_0296dd34;
					pUVar13 = pUVar28[uVar30];
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar4 = UnityEngine_Object.op_Inequality(pUVar13,null);
					if (bVar4) {
						pUVar28 = a.faceSleeve;
						pSVar18 = 0x1;
						if (pUVar28 == null) goto LAB_0296dd3c;
						if ((uint)pUVar28.Length <= uVar30) goto LAB_0296dd34;
						ppUVar29 = pUVar28.m_Items + uVar30;
					}
				}
				pUVar13 = *ppUVar29;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar4 = UnityEngine_Object.op_Inequality(pUVar13,null);
				if (bVar4) {
					bVar4 = System_Collections_Generic_List<object>.Contains(outList, pUVar13,  Method_System_Collections_Generic_List<Mesh>_Contains__);
					iVar10 = iVar10 + (~(uint)bVar4 & 1);
				}
				pUVar28 = a.faceSeal;
				if ((pUVar28 != null) && (uVar7 = (uint)pUVar28.Length, (long)uVar30 < (long)(int)uVar7)) {
					if (uVar7 <= uVar30) goto LAB_0296dd34;
					pUVar13 = pUVar28[uVar30];
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar4 = UnityEngine_Object.op_Inequality(pUVar13,null);
					if (bVar4) {
						pUVar28 = a.faceSeal;
						pSVar18 = 0x1;
						if (pUVar28 == null) goto LAB_0296dd3c;
						if ((uint)pUVar28.Length <= uVar30) goto LAB_0296dd34;
						bVar4 = System_Collections_Generic_List<object>.Contains(outList, pUVar28[uVar30],  Method_System_Collections_Generic_List<Mesh>_Contains__);
						iVar10 = iVar10 + (~(uint)bVar4 & 1);
					}
				}
				outList_00 =  func_0x02600c80(System_Collections_Generic_List<Mesh>_TypeInfo);
				System_Collections_Generic_List<object>.ctor(outList_00, Method_System_Collections_Generic_List<Mesh>__ctor__);
				if ((Wardraft_Combat_Gore_HeadGore_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				uVar26 = Wardraft_Combat_Gore_HeadGore.AllGone;
				if ((Wardraft_Combat_Gore_GoreHeadView_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Combat_Gore_GoreHeadView_TypeInfo);
				}
				uVar6 = Wardraft_Combat_Gore_GoreHeadView.CollectPieces(a,uVar26 | 0x1000000000,uVar6,outList_00);
				pSVar18 = (ulong)uVar6;
				if (outList_00 == null) goto LAB_0296dd3c;
				uVar30 = uVar30 + 1;
				if (outList_00._size != outList._size) {
					iVar10 = iVar10 + 1;
				}
			} while (uVar30 != 4);
		}
		else {
			iVar10 = 0;
			iStack_148 = 0;
		}
		values = func_0x02600adc(string___TypeInfo,10);
		SStack_108._list._0_4_ = n;
		pIVar16 = func_0x02600b74(int_TypeInfo,&SStack_108);
		iStack_10c = seed;
		pIVar17 = func_0x02600b74(int_TypeInfo,&iStack_10c);
		pSVar18 = System_String.Format("=== GRENADE FACE-OFF STRESS (logic, {0} random blasts, seed {1}) ===\n",pIVar16,pIVar17);
		if (values != null) {
			if ((int)values.Length == 0) goto LAB_0296dd34;
			values[0] = pSVar18;
			func_0x026009b8();
			args = func_0x02600adc(object___TypeInfo,5);
			uStack_110 = uStack_178._4_4_;
			pSVar18 = func_0x02600b74(int_TypeInfo,&uStack_110);
			if (args != null) {
				if ((pSVar18 != null) && (lVar22 = func_0x02600b70(pSVar18,(((args.obj).klass)._1).element_class), lVar22 == 0)) goto LAB_0296ddb4;
				if ((int)args.Length != 0) {
					args[0] = pSVar18;
					pSVar18 = func_0x026009b8(args.m_Items,pSVar18);
					if (lVar12 == 0) goto LAB_0296dd3c;
					if (3 < *(uint *)(lVar12 + 0x18)) {
						uStack_114 = *(undefined4 *)(lVar12 + 0x2c);
						pIVar16 = func_0x02600b74(int_TypeInfo,&uStack_114);
						if ((pIVar16 != null) && (lVar22 = func_0x02600b70(pIVar16,(((args.obj).klass)._1).element_class), lVar22 == 0)) goto LAB_0296ddb4;
						if (1 < (uint)args.Length) {
							args[1] = pIVar16;
							func_0x026009b8(args.m_Items + 1,pIVar16);
							if (1 < *(uint *)(lVar12 + 0x18)) {
								uStack_118 = *(undefined4 *)(lVar12 + 0x24);
								pIVar16 = func_0x02600b74(int_TypeInfo,&uStack_118);
								if ((pIVar16 != null) && (lVar22 = func_0x02600b70(pIVar16,(((args.obj).klass)._1).element_class), lVar22 == 0)) goto LAB_0296ddb4;
								if (2 < (uint)args.Length) {
									args[2] = pIVar16;
									func_0x026009b8(args.m_Items + 2,pIVar16);
									if (2 < *(uint *)(lVar12 + 0x18)) {
										uStack_11c = *(undefined4 *)(lVar12 + 0x28);
										pIVar16 = func_0x02600b74(int_TypeInfo,&uStack_11c);
										if ((pIVar16 != null) && (lVar12 = func_0x02600b70(pIVar16,(((args.obj).klass)._1).element_class), lVar12 == 0)) {
		LAB_0296ddb4:
											uVar23 = func_0x02600cac();
											FUN_02600b5c(uVar23,0);
										}
										if (3 < (uint)args.Length) {
											args[3] = pIVar16;
											func_0x026009b8(args.m_Items + 3,pIVar16);
											uStack_120 = (int)uStack_178;
											pIVar16 = func_0x02600b74(int_TypeInfo,&uStack_120);
											if ((pIVar16 != null) && (lVar12 = func_0x02600b70(pIVar16,(((args.obj).klass)._1).element_class), lVar12 == 0)) goto LAB_0296ddb4;
											if (4 < (uint)args.Length) {
												args[4] = pIVar16;
												func_0x026009b8(args.m_Items + 4,pIVar16);
												pSVar18 = System_String.Format("face-offs {0} (FRONT {1}, LEFT {2}, RIGHT {3}), under the threshold {4} (head untouched)\n",args);
												if (1 < (uint)values.Length) {
													values[1] = pSVar18;
													func_0x026009b8(values.m_Items + 1,pSVar18);
													iStack_124 = iStack_170;
													pIVar16 = func_0x02600b74(int_TypeInfo,&iStack_124);
													iStack_128 = uStack_190._4_4_;
													pIVar17 = func_0x02600b74(int_TypeInfo,&iStack_128);
													iStack_12c = iStack_194;
													arg2 = func_0x02600b74(int_TypeInfo,&iStack_12c);
													pSVar18 = System_String.Format("outcomes outside the 3: {0}\nside different from the rule: {1}\nsurvivor byte vs kill mask different: {2}\n",pIVar16,pIVar17,arg2);
													if (2 < (uint)values.Length) {
														values[2] = pSVar18;
														func_0x026009b8(values.m_Items + 2,pSVar18);
														iStack_130 = iStack_1a4;
														pIVar16 = func_0x02600b74(int_TypeInfo,&iStack_130);
														pSVar18 = System_String.Format("later hits (1-3 of grenade / bullet / big bullet / shotgun / knife / door / neck slice) that changed a face-off: {0}\n",pIVar16);
														if (3 < (uint)values.Length) {
															values[3] = pSVar18;
															func_0x026009b8(values.m_Items + 3,pSVar18);
															iStack_134 = (int)uStack_190;
															pIVar16 = func_0x02600b74(int_TypeInfo,&iStack_134);
															pSVar18 = System_String.Format("prediction races (Merge both ways) that broke a face-off: {0}\n",pIVar16);
															if (4 < (uint)values.Length) {
																values[4] = pSVar18;
																func_0x026009b8(values.m_Items + 4,pSVar18);
																iStack_138 = iStack_14c;
																pIVar16 = func_0x02600b74(int_TypeInfo,&iStack_138);
																pSVar18 = System_String.Format("bullet / knife / door / shotgun-broken heads that a grenade then changed or faced off (mix): {0}\n",pIVar16);
																if (5 < (uint)values.Length) {
																	values[5] = pSVar18;
																	func_0x026009b8(values.m_Items + 5,pSVar18);
																	iStack_13c = iVar31;
																	pIVar16 = func_0x02600b74(int_TypeInfo,&iStack_13c);
																	pSVar18 = System_String.Format("garbage blast-first masks / half-face bytes drawn as something else: {0}\n",pIVar16);
																	if (6 < (uint)values.Length) {
																		values[6] = pSVar18;
																		func_0x026009b8(values.m_Items + 6,pSVar18);
																		iStack_140 = iStack_148;
																		pIVar16 =  func_0x02600b74(int_TypeInfo,&iStack_140);
																		iStack_144 = iVar10;
																		pIVar17 =  func_0x02600b74(int_TypeInfo,&iStack_144);
																		pSVar18 = System_String.Format("crater / pulp / popped pieces drawn on a face-off: {0}; incomplete face-off piece lists: {1}\n",pIVar16,pIVar17);
																		if (7 < (uint)values.Length) {
																			values[7] = pSVar18;
																			uVar6 = iStack_14c + (int)uStack_190 + iVar31 + iStack_1a4 + iStack_194 + uStack_190._4_4_ + iStack_170 + iVar10 + iStack_148;
																			func_0x026009b8();
																			pSVar18 = "ALL 0 = PASS\n";
																			if (uVar6 != 0) {
																				SStack_108._list._0_4_ = uVar6;
																				pIVar16 =  func_0x02600b74(int_TypeInfo,&SStack_108);
																				pSVar18 = System_String.Format("FAIL ({0})\n",pIVar16);
																			}
																			if (8 < (uint)values.Length) {
																				values[8] = pSVar18;
																				func_0x026009b8();
																				if (__this_00 == null) {
																					pSVar18 = 0x0;
																				}
																				else {
																					pSVar18 =  (*(__this_00.klass.vtable)._3_ToString.methodPtr)(__this_00, (__this_00.klass.vtable)._3_ToString.method);
																				}
																				if (9 < (uint)values.Length) {
																					values[9] = pSVar18;
																					func_0x026009b8();
																					pSVar18 = System_String.Concat(values);
																					SStack_b0.Item1 = 0x0;
																					SStack_b0.Item2 = 0;
																					SStack_b0._12_4_ = 0;
																					System_ValueTuple<object,_int>.ctor(&SStack_b0,pSVar18,uVar6,  Method_System_ValueTuple<string,_int>__ctor__);
																					SVar3.Item2 = SStack_b0.Item2;
																					SVar3._12_4_ = SStack_b0._12_4_;
																					SVar3.Item1 = SStack_b0.Item1;
																					return SVar3;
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
		LAB_0296dd34:
				ThrowIndexOutOfRangeException();
			}
		}
		LAB_0296dd3c:
		ThrowNullReferenceException(pSVar18);
	}

	[CompilerGenerated]
	internal static float <Run>g__R|0_0(ref GrenadeFaceStress.<>c__DisplayClass0_0 )
	{
		double dVar1;

		param_1 = (long *)*param_1;
		if (param_1 != (long *)0x0) {
			dVar1 = (double)(**(code **)(*param_1 + 0x1b8))(param_1,*(undefined8 *)(*param_1 + 0x1c0));
			return (float)dVar1;
		}
		ThrowNullReferenceException();
	}

	[CompilerGenerated]
	internal static Vector3 <Run>g__Sphere|0_1(ref GrenadeFaceStress.<>c__DisplayClass0_0 )
	{
		double dVar1;
		double dVar2;
		double dVar3;
		long *plVar4;
		float fVar5;
		float fVar6;
		float fVar7;

		while (plVar4 = (long *)*param_1, plVar4 != (long *)0x0) {
			dVar3 = (double)(**(code **)(*plVar4 + 0x1b8))(plVar4,*(undefined8 *)(*plVar4 + 0x1c0));
			plVar4 = (long *)*param_1;
			if (plVar4 == (long *)0x0) break;
			dVar1 = (double)(**(code **)(*plVar4 + 0x1b8))(plVar4,*(undefined8 *)(*plVar4 + 0x1c0));
			plVar4 = (long *)*param_1;
			if (plVar4 == (long *)0x0) break;
			dVar2 = (double)(**(code **)(*plVar4 + 0x1b8))(plVar4,*(undefined8 *)(*plVar4 + 0x1c0));
			fVar6 = (float)dVar3 + (float)dVar3 + -1.0;
			fVar5 = (float)dVar1 + (float)dVar1 + -1.0;
			fVar7 = (float)dVar2 + (float)dVar2 + -1.0;
			fVar5 = fVar6 * fVar6 + fVar5 * fVar5 + fVar7 * fVar7;
			if ((0.01 < fVar5) && (fVar5 <= 1.0)) {
				if ((System_Math_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if (SQRT(fVar5) <= 1e-05) {
					fVar6 = (UnityEngine_Vector3.zeroVector).x;
				}
				else {
					fVar6 = fVar6 / SQRT(fVar5);
				}
				return fVar6;
			}
		}
		ThrowNullReferenceException();
	}
}

