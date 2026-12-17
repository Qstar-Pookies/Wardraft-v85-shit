// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: Wardraft.Combat.Gore
public struct GoreHit // TypeDefIndex: 1748
{
	// Fields
	public GoreKind kind; // 0x0
	public byte energy; // 0x1
	public sbyte px; // 0x2
	public sbyte py; // 0x3
	public sbyte pz; // 0x4
	public sbyte dx; // 0x5
	public sbyte dy; // 0x6
	public sbyte dz; // 0x7
	public const int WireBytes = 8;

	// Properties
	public bool Valid { get; }
	public Vector3 Point { get; }
	public Vector3 Direction { get; }

	// Methods

	public bool get_Valid()
	{
		return this.kind != 0;
	}

	public Vector3 get_Point()
	{
		UnityEngine_Vector3_o UVar1;

		UVar1.x = (float)(int)this.px * 0.002;
		UVar1.y = (float)(int)this.py * 0.002;
		UVar1.z = (float)(int)this.pz * 0.002;
		return UVar1;
	}

	public Vector3 get_Direction()
	{
		MethodInfo *extraout_x1;
		UnityEngine_Vector3_StaticFields *pUVar1;
		float fVar2;
		float fVar3;
		float fVar4;
		float fVar5;
		UnityEngine_Vector3_o UVar6;

		fVar2 = (float)(int)this.dx;
		fVar3 = (float)(int)this.dy;
		fVar4 = (float)(int)this.dz;
		fVar5 = fVar2 * fVar2 + fVar3 * fVar3 + fVar4 * fVar4;
		if (fVar5 <= 1.0) {
			pUVar1 = UnityEngine_Vector3_TypeInfo.static_fields;
			fVar2 = (pUVar1.forwardVector).x;
			fVar3 = (pUVar1.forwardVector).y;
			fVar4 = (pUVar1.forwardVector).z;
		}
		else {
			if ((System_Math_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(System_Math_TypeInfo,method);
			}
			fVar5 = SQRT(fVar5);
			if (fVar5 <= 1e-05) {
				pUVar1 = UnityEngine_Vector3_TypeInfo.static_fields;
				fVar2 = (pUVar1.zeroVector).x;
				fVar3 = (pUVar1.zeroVector).y;
				fVar4 = (pUVar1.zeroVector).z;
			}
			else {
				fVar2 = fVar2 / fVar5;
				fVar3 = fVar3 / fVar5;
				fVar4 = fVar4 / fVar5;
			}
		}
		UVar6.y = fVar3;
		UVar6.x = fVar2;
		UVar6.z = fVar4;
		return UVar6;
	}

	public static GoreHit Make(GoreKind kind, float energy, Vector3 headLocalPoint, Vector3 headLocalDir)
	{
		uint uVar1;
		byte bVar2;
		byte bVar3;
		byte bVar4;
		byte bVar5;
		byte bVar6;
		byte bVar7;
		MethodInfo *method_00;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *extraout_x1_03;
		UnityEngine_Vector3_StaticFields *pUVar8;
		double extraout_d0;
		double dVar9;
		float fVar10;
		float fVar11;
		float fVar12;
		float fVar13;
		double dStack_88;

		fVar10 = headLocalDir.z;
		fVar11 = headLocalDir.y;
		fVar13 = headLocalDir.x;
		fVar12 = fVar10 * fVar10 + fVar13 * fVar13 + fVar11 * fVar11;
		if (fVar12 <= 1e-08) {
			pUVar8 = UnityEngine_Vector3_TypeInfo.static_fields;
			fVar13 = (pUVar8.forwardVector).x;
			fVar11 = (pUVar8.forwardVector).y;
			fVar10 = (pUVar8.forwardVector).z;
		}
		else {
			if ((System_Math_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(System_Math_TypeInfo,method);
				method = extraout_x1_00;
			}
			fVar12 = SQRT(fVar12);
			if (fVar12 <= 1e-05) {
				pUVar8 = UnityEngine_Vector3_TypeInfo.static_fields;
				fVar13 = (pUVar8.zeroVector).x;
				fVar11 = (pUVar8.zeroVector).y;
				fVar10 = (pUVar8.zeroVector).z;
			}
			else {
				fVar13 = fVar13 / fVar12;
				fVar11 = fVar11 / fVar12;
				fVar10 = fVar10 / fVar12;
			}
		}
		if ((System_Math_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(System_Math_TypeInfo,method);
		}
		dVar9 = (double)energy;
		method_00 = func_0x05699b50(dVar9,&dStack_88);
		if (0.0 <= energy) {
			if (extraout_d0 != 0.5) {
				dStack_88 = (double)(long)(dVar9 + 0.5);
				goto LAB_02c4a4f0;
			}
			dVar9 = 1.0;
		}
		else {
			if (extraout_d0 != -0.5) {
				dStack_88 = (double)(long)(dVar9 + -0.5);
				goto LAB_02c4a4f0;
			}
			dVar9 = -1.0;
		}
		if (((long)dStack_88 & 1U) != 0) {
			dStack_88 = dStack_88 + dVar9;
		}
		LAB_02c4a4f0:
		uVar1 = 0x80000000;
		if (dStack_88 != INFINITY) {
			uVar1 = (int)dStack_88;
		}
		if (0xfe < (int)uVar1) {
			uVar1 = 0xff;
		}
		bVar2 = Wardraft_Combat_Gore_GoreHit.Q(headLocalPoint.x / 0.002,method_00);
		bVar3 = Wardraft_Combat_Gore_GoreHit.Q(headLocalPoint.y / 0.002,(ulong)bVar2);
		bVar4 = Wardraft_Combat_Gore_GoreHit.Q(headLocalPoint.z / 0.002,(ulong)bVar3);
		bVar5 = Wardraft_Combat_Gore_GoreHit.Q(fVar13 * 127.0,(ulong)bVar4);
		bVar6 = Wardraft_Combat_Gore_GoreHit.Q(fVar11 * 127.0,(ulong)bVar5);
		bVar7 = Wardraft_Combat_Gore_GoreHit.Q(fVar10 * 127.0,(ulong)bVar6);
		return (Wardraft_Combat_Gore_GoreHit_o) ((ulong)kind | (long)(ulong)bVar2 << 0x10 | (long)(ulong)bVar3 << 0x18 | (long)(ulong)bVar4 << 0x20 | (long)(ulong)bVar5 << 0x28 | (long)(ulong)bVar6 << 0x30 | (ulong)bVar7 << 0x38 | (ulong)((uVar1 & ((int)uVar1 >> 0x1f ^ 0xffffffffU) & 0xff) << 8));
	}

	private static sbyte Q(float v)
	{
		int iVar1;
		double dVar2;
		double dVar3;
		double dStack_28;

		if ((System_Math_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		dVar3 = (double)v;
		dVar2 = (double)func_0x05699b50(dVar3,&dStack_28);
		if (0.0 <= v) {
			if (dVar2 != 0.5) {
				dStack_28 = (double)(long)(dVar3 + 0.5);
				goto LAB_02c4b2cc;
			}
			dVar2 = 1.0;
		}
		else {
			if (dVar2 != -0.5) {
				dStack_28 = (double)(long)(dVar3 + -0.5);
				goto LAB_02c4b2cc;
			}
			dVar2 = -1.0;
		}
		if (((long)dStack_28 & 1U) != 0) {
			dStack_28 = dStack_28 + dVar2;
		}
		LAB_02c4b2cc:
		iVar1 = -0x80000000;
		if (dStack_28 != INFINITY) {
			iVar1 = (int)dStack_28;
		}
		if (0x7e < iVar1) {
			iVar1 = 0x7f;
		}
		if (iVar1 < -0x7e) {
			iVar1 = -0x7f;
		}
		return (sbyte)iVar1;
	}

	public void Write(NetWriter w)
	{
		byte bVar1;
		uint uVar2;
		System_Byte_array *pSVar3;

		Wardraft_Network_Items_NetWriter.Byte(w,this.kind);
		Wardraft_Network_Items_NetWriter.Byte(w,this.energy);
		Wardraft_Network_Items_NetWriter.Byte(w,this.px);
		Wardraft_Network_Items_NetWriter.Byte(w,this.py);
		Wardraft_Network_Items_NetWriter.Byte(w,this.pz);
		Wardraft_Network_Items_NetWriter.Byte(w,this.dx);
		Wardraft_Network_Items_NetWriter.Byte(w,this.dy);
		bVar1 = this.dz;
		Wardraft_Network_Items_NetWriter.Ensure(w,1);
		uVar2 = w._Length_k__BackingField;
		pSVar3 = w.buffer;
		w._Length_k__BackingField = uVar2 + 1;
		if (pSVar3 != null) {
			if (uVar2 < (uint)pSVar3.Length) {
				pSVar3[(int)uVar2] = bVar1;
				return;
			}
			ThrowIndexOutOfRangeException();
		}
		ThrowNullReferenceException();
	}

	public static GoreHit Read(ref NetReader r)
	{
		byte bVar1;
		byte bVar2;
		byte bVar3;
		byte bVar4;
		byte bVar5;
		byte bVar6;
		byte bVar7;
		Wardraft_Combat_Gore_GoreHit_o WVar8;

		WVar8.kind = Wardraft_Network_Items_NetReader.Byte(r);
		bVar1 = Wardraft_Network_Items_NetReader.Byte(r);
		bVar2 = Wardraft_Network_Items_NetReader.Byte(r);
		bVar3 = Wardraft_Network_Items_NetReader.Byte(r);
		bVar4 = Wardraft_Network_Items_NetReader.Byte(r);
		bVar5 = Wardraft_Network_Items_NetReader.Byte(r);
		bVar6 = Wardraft_Network_Items_NetReader.Byte(r);
		bVar7 = Wardraft_Network_Items_NetReader.Byte(r);
		WVar8.energy = bVar1;
		WVar8.px = bVar2;
		WVar8.py = bVar3;
		WVar8.pz = bVar4;
		WVar8.dx = bVar5;
		WVar8.dy = bVar6;
		WVar8.dz = bVar7;
		return WVar8;
	}

	public override string ToString()
	{
		System_Object_array *args;
		Il2CppObject *pIVar1;
		long lVar2;
		System_String_o *pSVar3;
		undefined8 uVar4;
		sbyte asStack_48 [4];
		sbyte asStack_44 [4];
		sbyte asStack_40 [4];
		sbyte asStack_3c [4];
		sbyte asStack_38 [4];
		sbyte asStack_34 [4];
		byte abStack_28 [4];
		byte abStack_24 [4];

		args = func_0x02600adc(object___TypeInfo,8);
		abStack_24[0] = this.kind;
		pIVar1 = func_0x02600b74(Wardraft_Combat_Gore_GoreKind_TypeInfo,abStack_24);
		if ((pIVar1 != null) && (lVar2 = func_0x02600b70(pIVar1,(((args.obj).klass)._1).element_class), lVar2 == 0)) {
		LAB_02c4b7b0:
			uVar4 = func_0x02600cac();
			FUN_02600b5c(uVar4,0);
		}
		if ((int)args.Length != 0) {
			args[0] = pIVar1;
			func_0x026009b8(args.m_Items,pIVar1);
			abStack_28[0] = this.energy;
			pIVar1 = func_0x02600b74(byte_TypeInfo,abStack_28);
			if ((pIVar1 != null) && (lVar2 = func_0x02600b70(pIVar1,(((args.obj).klass)._1).element_class), lVar2 == 0)) goto LAB_02c4b7b0;
			if (1 < (uint)args.Length) {
				args[1] = pIVar1;
				func_0x026009b8(args.m_Items + 1,pIVar1);
				asStack_34[0] = this.px;
				pIVar1 = func_0x02600b74(sbyte_TypeInfo,asStack_34);
				if ((pIVar1 != null) && (lVar2 = func_0x02600b70(pIVar1,(((args.obj).klass)._1).element_class), lVar2 == 0)) goto LAB_02c4b7b0;
				if (2 < (uint)args.Length) {
					args[2] = pIVar1;
					func_0x026009b8(args.m_Items + 2,pIVar1);
					asStack_38[0] = this.py;
					pIVar1 = func_0x02600b74(sbyte_TypeInfo,asStack_38);
					if ((pIVar1 != null) && (lVar2 = func_0x02600b70(pIVar1,(((args.obj).klass)._1).element_class), lVar2 == 0)) goto LAB_02c4b7b0;
					if (3 < (uint)args.Length) {
						args[3] = pIVar1;
						func_0x026009b8(args.m_Items + 3,pIVar1);
						asStack_3c[0] = this.pz;
						pIVar1 = func_0x02600b74(sbyte_TypeInfo,asStack_3c);
						if ((pIVar1 != null) && (lVar2 = func_0x02600b70(pIVar1,(((args.obj).klass)._1).element_class), lVar2 == 0)) goto LAB_02c4b7b0;
						if (4 < (uint)args.Length) {
							args[4] = pIVar1;
							func_0x026009b8(args.m_Items + 4,pIVar1);
							asStack_40[0] = this.dx;
							pIVar1 = func_0x02600b74(sbyte_TypeInfo,asStack_40);
							if ((pIVar1 != null) && (lVar2 = func_0x02600b70(pIVar1,(((args.obj).klass)._1).element_class), lVar2 == 0)) goto LAB_02c4b7b0;
							if (5 < (uint)args.Length) {
								args[5] = pIVar1;
								func_0x026009b8(args.m_Items + 5,pIVar1);
								asStack_44[0] = this.dy;
								pIVar1 = func_0x02600b74(sbyte_TypeInfo,asStack_44);
								if ((pIVar1 != null) && (lVar2 = func_0x02600b70(pIVar1,(((args.obj).klass)._1).element_class), lVar2 == 0)) goto LAB_02c4b7b0;
								if (6 < (uint)args.Length) {
									args[6] = pIVar1;
									func_0x026009b8(args.m_Items + 6,pIVar1);
									asStack_48[0] = this.dz;
									pIVar1 = func_0x02600b74(sbyte_TypeInfo,asStack_48);
									if ((pIVar1 != null) && (lVar2 = func_0x02600b70(pIVar1,(((args.obj).klass)._1).element_class), lVar2 == 0)) goto LAB_02c4b7b0;
									if (7 < (uint)args.Length) {
										args[7] = pIVar1;
										func_0x026009b8(args.m_Items + 7,pIVar1);
										pSVar3 = System_String.Format("{0} E{1} p({2},{3},{4}) d({5},{6},{7})",args);
										return pSVar3;
									}
								}
							}
						}
					}
				}
			}
		}
		ThrowIndexOutOfRangeException();
	}
}

