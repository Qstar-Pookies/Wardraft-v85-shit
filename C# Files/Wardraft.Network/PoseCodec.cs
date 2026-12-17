// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: Wardraft.Network
public static class PoseCodec // TypeDefIndex: 459
{
	// Fields
	public const float PosStep = 0.00048828125;
	private const float Range = 0.70710677;
	private const float Steps10 = 1022;
	private const float Steps20 = 1048574;
	public const float HoldStep = 0.0001;
	public const float HoldRange = 3.2767;

	// Methods

	public static int Q(float v)
	{
		int iVar1;
		double dVar2;
		double dVar3;
		double dStack_28;

		if ((System_Math_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		dVar3 = (double)(v * 2048.0);
		dVar2 = (double)func_0x05699b50(dVar3,&dStack_28);
		if (0.0 <= v * 2048.0) {
			if (dVar2 != 0.5) {
				dStack_28 = (double)(long)(dVar3 + 0.5);
				goto LAB_0278b618;
			}
			dVar2 = 1.0;
		}
		else {
			if (dVar2 != -0.5) {
				dStack_28 = (double)(long)(dVar3 + -0.5);
				goto LAB_0278b618;
			}
			dVar2 = -1.0;
		}
		if (((long)dStack_28 & 1U) != 0) {
			dStack_28 = dStack_28 + dVar2;
		}
		LAB_0278b618:
		iVar1 = -0x80000000;
		if (dStack_28 != INFINITY) {
			iVar1 = (int)dStack_28;
		}
		return iVar1;
	}

	public static float D(int q)
	{
		return (float)q * 0.00048828125;
	}

	public static int PackRotation(Quaternion q)
	{
		int iVar1;
		uint uVar2;
		MethodInfo *method_00;
		System_IndexOutOfRangeException_o *this;
		System_String_o *message;
		undefined8 uVar3;
		uint uVar4;
		uint uVar5;
		uint uVar6;
		float fVar7;
		double dVar8;
		float fVar9;
		double dVar10;
		float fVar11;
		UnityEngine_Vector4_o c;
		double dStack_58;

		c = Wardraft_Network_PoseCodec.Normalized(q,method);
		uVar2 = Wardraft_Network_PoseCodec.Biggest(c,method_00);
		fVar11 = c.x;
		switch(uVar2) {
		case 0:
			break;
		case 1:
			fVar11 = c.y;
			break;
		case 2:
			fVar11 = c.z;
			break;
		case 3:
			fVar11 = c.w;
			break;
		default:
		LAB_0278b85c:
			func_0x02600a20(&System_IndexOutOfRangeException_TypeInfo);
			this = func_0x02600c80();
			message = func_0x02600a20(&"Invalid Vector4 index!");
			System_IndexOutOfRangeException.ctor(this,message);
			uVar3 = func_0x02600a20(&Method_UnityEngine_Vector4_get_Item__);
			FUN_02600b5c(this,uVar3);
		}
		uVar5 = 0;
		uVar6 = 2;
		uVar4 = uVar2;
		do {
			if (uVar2 != uVar5) {
				fVar9 = c.x;
				switch(uVar5) {
				case 0:
					break;
				case 1:
					fVar9 = c.y;
					break;
				case 2:
					fVar9 = c.z;
					break;
				case 3:
					fVar9 = c.w;
					break;
				default:
					goto LAB_0278b85c;
				}
				fVar7 = -fVar9;
				if (0.0 <= fVar11) {
					fVar7 = fVar9;
				}
				fVar9 = fVar7;
				if (0.70710677 < fVar7) {
					fVar9 = 0.70710677;
				}
				fVar9 = ((fVar9 + 0.70710677) / 1.4142135) * 1022.0;
				if (fVar7 < -0.70710677) {
					fVar9 = 0.0;
				}
				if ((System_Math_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				dVar10 = (double)fVar9;
				dVar8 = (double)func_0x05699b50(dVar10,&dStack_58);
				if (0.0 <= fVar9) {
					if (dVar8 == 0.5) {
						dVar8 = 1.0;
						goto code_r0x0278b7d8;
					}
					dVar10 = (double)(long)(dVar10 + 0.5);
				}
				else if (dVar8 == -0.5) {
					dVar8 = -1.0;
		code_r0x0278b7d8:
					dVar10 = dStack_58;
					if (((long)dStack_58 & 1U) != 0) {
						dVar10 = dStack_58 + dVar8;
					}
				}
				else {
					dVar10 = (double)(long)(dVar10 + -0.5);
				}
				iVar1 = -0x80000000;
				if (dVar10 != INFINITY) {
					iVar1 = (int)dVar10;
				}
				uVar4 = iVar1 << (ulong)(uVar6 & 0x1f) | uVar4;
				uVar6 = uVar6 + 10;
			}
			uVar5 = uVar5 + 1;
			if (uVar5 == 4) {
				return uVar4;
			}
		} while( true );
	}

	public static Quaternion UnpackRotation(int value)
	{
		System_IndexOutOfRangeException_o *this;
		System_String_o *message;
		undefined8 uVar1;
		MethodInfo *extraout_x1;
		UnityEngine_Quaternion_StaticFields *pUVar2;
		uint uVar3;
		uint uVar4;
		UnityEngine_Vector4_StaticFields *pUVar5;
		float fVar6;
		float fVar7;
		float fVar8;
		float fVar9;
		float fVar10;
		float fVar11;
		float fVar12;
		UnityEngine_Quaternion_o UVar13;

		pUVar5 = UnityEngine_Vector4_TypeInfo.static_fields;
		uVar3 = 0;
		fVar10 = (pUVar5.zeroVector).x;
		fVar6 = (pUVar5.zeroVector).y;
		fVar7 = (pUVar5.zeroVector).z;
		fVar8 = (pUVar5.zeroVector).w;
		fVar9 = 0.0;
		uVar4 = 2;
		do {
			if ((value & 3U) != uVar3) {
				if (3 < uVar3) {
					func_0x02600a20(&System_IndexOutOfRangeException_TypeInfo,method);
					this = func_0x02600c80();
					message = func_0x02600a20(&"Invalid Vector4 index!");
					System_IndexOutOfRangeException.ctor(this,message);
					uVar1 = func_0x02600a20(&Method_UnityEngine_Vector4_set_Item__);
					FUN_02600b5c(this,uVar1);
				}
				fVar11 = (float)NEON_fminnm((float)((uint)value >> (ulong)(uVar4 & 0x1f) & 0x3ff),0x447f8000);
				fVar12 = (fVar11 / 1022.0 + fVar11 / 1022.0) * 0.70710677 + -0.70710677;
				fVar11 = fVar12;
				switch(uVar3) {
				case 1:
					fVar6 = fVar12;
					fVar11 = fVar10;
					break;
				case 2:
					fVar11 = fVar10;
					fVar7 = fVar12;
					break;
				case 3:
					fVar11 = fVar10;
					fVar8 = fVar12;
				}
				fVar9 = fVar9 + fVar12 * fVar12;
				uVar4 = uVar4 + 10;
				fVar10 = fVar11;
			}
			uVar3 = uVar3 + 1;
		} while (uVar3 != 4);
		fVar9 = 1.0 - fVar9;
		if (fVar9 <= 0.0) {
			fVar9 = 0.0;
		}
		fVar9 = SQRT(fVar9);
		fVar11 = fVar9;
		switch(value & 3U) {
		case 1:
			fVar6 = fVar9;
			fVar11 = fVar10;
			break;
		case 2:
			fVar11 = fVar10;
			fVar7 = fVar9;
			break;
		case 3:
			fVar11 = fVar10;
			fVar8 = fVar9;
		}
		if ((System_Math_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		fVar10 = SQRT(fVar8 * fVar8 + fVar7 * fVar7 + fVar11 * fVar11 + fVar6 * fVar6);
		if (1e-06 <= fVar10) {
			fVar11 = fVar11 / fVar10;
			fVar6 = fVar6 / fVar10;
			fVar7 = fVar7 / fVar10;
			fVar8 = fVar8 / fVar10;
		}
		else {
			pUVar2 = UnityEngine_Quaternion_TypeInfo.static_fields;
			fVar11 = (pUVar2.identityQuaternion).x;
			fVar6 = (pUVar2.identityQuaternion).y;
			fVar7 = (pUVar2.identityQuaternion).z;
			fVar8 = (pUVar2.identityQuaternion).w;
		}
		UVar13.y = fVar6;
		UVar13.x = fVar11;
		UVar13.w = fVar8;
		UVar13.z = fVar7;
		return UVar13;
	}

	public static long PackRotationFine(Quaternion q)
	{
		float fVar1;
		uint uVar2;
		MethodInfo *method_00;
		System_IndexOutOfRangeException_o *this;
		System_String_o *message;
		undefined8 uVar3;
		ulong uVar4;
		uint uVar5;
		ulong uVar6;
		float fVar7;
		double dVar8;
		double dVar9;
		float fVar10;
		UnityEngine_Vector4_o c;
		double dStack_38;

		c = Wardraft_Network_PoseCodec.Normalized(q,method);
		uVar2 = Wardraft_Network_PoseCodec.Biggest(c,method_00);
		if (uVar2 < 4) {
			uVar4 = (ulong)uVar2;
			fVar10 = c.x;
			switch(uVar4) {
			case 1:
				fVar10 = c.y;
				break;
			case 2:
				fVar10 = c.z;
				break;
			case 3:
				fVar10 = c.w;
			}
			uVar5 = 0;
			uVar6 = 2;
			do {
				if (uVar2 != uVar5) {
					fVar7 = c.x;
					switch(uVar5) {
					case 0:
						break;
					case 1:
						fVar7 = c.y;
						break;
					case 2:
						fVar7 = c.z;
						break;
					case 3:
						fVar7 = c.w;
						break;
					default:
						goto LAB_0278a70c;
					}
					fVar1 = -fVar7;
					if (0.0 <= fVar10) {
						fVar1 = fVar7;
					}
					fVar7 = fVar1;
					if (0.70710677 < fVar1) {
						fVar7 = 0.70710677;
					}
					if (fVar1 < -0.70710677) {
						fVar7 = -0.70710677;
					}
					if ((System_Math_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					dVar9 = (((double)fVar7 + 0.7071067690849304) / 1.4142135381698608) * 1048574.0;
					dVar8 = (double)func_0x05699b50(dVar9,&dStack_38);
					if (0.0 <= dVar9) {
						if (dVar8 == 0.5) {
							dVar8 = 1.0;
							goto code_r0x0278a690;
						}
						dVar9 = (double)(long)(dVar9 + 0.5);
					}
					else if (dVar8 == -0.5) {
						dVar8 = -1.0;
		code_r0x0278a690:
						dVar9 = dStack_38;
						if (((long)dStack_38 & 1U) != 0) {
							dVar9 = dStack_38 + dVar8;
						}
					}
					else {
						dVar9 = (double)(long)(dVar9 + -0.5);
					}
					uVar4 = (long)dVar9 << (uVar6 & 0x3f) | uVar4;
					uVar6 = (ulong)((int)uVar6 + 0x14);
				}
				uVar5 = uVar5 + 1;
				if (uVar5 == 4) {
					return uVar4;
				}
			} while( true );
		}
		LAB_0278a70c:
		func_0x02600a20(&System_IndexOutOfRangeException_TypeInfo);
		this = func_0x02600c80();
		message = func_0x02600a20(&"Invalid Vector4 index!");
		System_IndexOutOfRangeException.ctor(this,message);
		uVar3 = func_0x02600a20(&Method_UnityEngine_Vector4_get_Item__);
		FUN_02600b5c(this,uVar3);
	}

	public static Quaternion UnpackRotationFine(long value)
	{
		uint uVar1;
		ulonglong uVar2;
		System_IndexOutOfRangeException_o *this;
		System_String_o *message;
		undefined8 uVar3;
		MethodInfo *extraout_x1;
		UnityEngine_Vector4_StaticFields *pUVar4;
		UnityEngine_Quaternion_StaticFields *pUVar5;
		uint uVar6;
		ulong uVar7;
		float fVar8;
		float fVar9;
		float fVar10;
		float fVar11;
		float fVar12;
		float fVar13;
		float fVar14;
		UnityEngine_Quaternion_o UVar15;

		pUVar4 = UnityEngine_Vector4_TypeInfo.static_fields;
		uVar6 = 0;
		uVar1 = (uint)value & 3;
		fVar12 = (pUVar4.zeroVector).y;
		fVar13 = (pUVar4.zeroVector).z;
		fVar14 = (pUVar4.zeroVector).w;
		fVar9 = 0.0;
		uVar7 = 2;
		fVar10 = (pUVar4.zeroVector).x;
		do {
			fVar11 = fVar10;
			if (uVar1 != uVar6) {
				if ((System_Math_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				uVar2 = System_Math.Min((ulong)value >> (uVar7 & 0x3f) & 0xfffff,0xffffe);
				if (3 < uVar6) {
					func_0x02600a20(&System_IndexOutOfRangeException_TypeInfo);
					this = func_0x02600c80();
					message = func_0x02600a20(&"Invalid Vector4 index!");
					System_IndexOutOfRangeException.ctor(this,message);
					uVar3 = func_0x02600a20(&Method_UnityEngine_Vector4_set_Item__);
					FUN_02600b5c(this,uVar3);
				}
				fVar8 = (float)(((double)uVar2 / 1048574.0 + (double)uVar2 / 1048574.0) * 0.7071067690849304 + -0.7071067690849304);
				fVar11 = fVar8;
				switch(uVar6) {
				case 1:
					fVar12 = fVar8;
					fVar11 = fVar10;
					break;
				case 2:
					fVar11 = fVar10;
					fVar13 = fVar8;
					break;
				case 3:
					fVar11 = fVar10;
					fVar14 = fVar8;
				}
				fVar9 = fVar9 + fVar8 * fVar8;
				uVar7 = (ulong)((int)uVar7 + 0x14);
			}
			uVar6 = uVar6 + 1;
			fVar10 = fVar11;
			if (uVar6 == 4) {
				fVar9 = 1.0 - fVar9;
				if (fVar9 <= 0.0) {
					fVar9 = 0.0;
				}
				fVar9 = SQRT(fVar9);
				fVar10 = fVar9;
				switch(uVar1) {
				case 1:
					fVar10 = fVar11;
					fVar12 = fVar9;
					break;
				case 2:
					fVar10 = fVar11;
					fVar13 = fVar9;
					break;
				case 3:
					fVar14 = fVar9;
					fVar10 = fVar11;
				}
				if ((System_Math_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				fVar9 = SQRT(fVar14 * fVar14 + fVar13 * fVar13 + fVar10 * fVar10 + fVar12 * fVar12);
				if (1e-06 <= fVar9) {
					fVar10 = fVar10 / fVar9;
					fVar12 = fVar12 / fVar9;
					fVar13 = fVar13 / fVar9;
					fVar14 = fVar14 / fVar9;
				}
				else {
					pUVar5 = UnityEngine_Quaternion_TypeInfo.static_fields;
					fVar10 = (pUVar5.identityQuaternion).x;
					fVar12 = (pUVar5.identityQuaternion).y;
					fVar13 = (pUVar5.identityQuaternion).z;
					fVar14 = (pUVar5.identityQuaternion).w;
				}
				UVar15.y = fVar12;
				UVar15.x = fVar10;
				UVar15.w = fVar14;
				UVar15.z = fVar13;
				return UVar15;
			}
		} while( true );
	}

	public static short HoldQ(float v)
	{
		int iVar1;
		double dVar2;
		double dVar3;
		double dStack_28;

		if ((System_Math_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		dVar3 = (double)(v / 0.0001);
		dVar2 = (double)func_0x05699b50(dVar3,&dStack_28);
		if (0.0 <= v / 0.0001) {
			if (dVar2 != 0.5) {
				dStack_28 = (double)(long)(dVar3 + 0.5);
				goto LAB_0278cadc;
			}
			dVar2 = 1.0;
		}
		else {
			if (dVar2 != -0.5) {
				dStack_28 = (double)(long)(dVar3 + -0.5);
				goto LAB_0278cadc;
			}
			dVar2 = -1.0;
		}
		if (((long)dStack_28 & 1U) != 0) {
			dStack_28 = dStack_28 + dVar2;
		}
		LAB_0278cadc:
		iVar1 = -0x80000000;
		if (dStack_28 != INFINITY) {
			iVar1 = (int)dStack_28;
		}
		if (0x7ffe < iVar1) {
			iVar1 = 0x7fff;
		}
		if (iVar1 < -0x7ffe) {
			iVar1 = -0x7fff;
		}
		return (short)iVar1;
	}

	public static float HoldD(short q)
	{
		return (float)(int)q * 0.0001;
	}

	public static int PackXY(Vector3 p)
	{
		ushort uVar1;
		short sVar2;

		uVar1 = Wardraft_Network_PoseCodec.HoldQ(p.x,method);
		sVar2 = Wardraft_Network_PoseCodec.HoldQ(p.y,(ulong)uVar1);
		return CONCAT22(sVar2,uVar1);
	}

	public static int PackZAnchor(Vector3 p, byte anchor)
	{
		short sVar1;

		sVar1 = Wardraft_Network_PoseCodec.HoldQ(p.z,(ulong)anchor);
		return (uint)CONCAT12(anchor,sVar1);
	}

	public static Vector3 UnpackOffset(int xy, int za)
	{
		UnityEngine_Vector3_o UVar1;

		UVar1.x = (float)(int)(short)xy * 0.0001;
		UVar1.y = (float)(xy >> 0x10) * 0.0001;
		UVar1.z = (float)(int)(short)za * 0.0001;
		return UVar1;
	}

	public static byte AnchorOf(int za)
	{
		return (byte)((uint)za >> 0x10);
	}

	private static Vector4 Normalized(Quaternion q)
	{
		float fVar1;
		float fVar2;
		float fVar3;
		float fVar4;
		float fVar5;
		UnityEngine_Vector4_o UVar6;

		fVar5 = q.w;
		fVar3 = q.z;
		fVar2 = q.y;
		fVar1 = q.x;
		if ((System_Math_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		fVar4 = SQRT(fVar5 * fVar5 + fVar3 * fVar3 + fVar1 * fVar1 + fVar2 * fVar2);
		if (fVar4 <= 1e-06) {
			fVar5 = 1.0;
			fVar1 = 0.0;
			fVar2 = 0.0;
			fVar3 = 0.0;
		}
		else {
			fVar1 = fVar1 / fVar4;
			fVar2 = fVar2 / fVar4;
			fVar3 = fVar3 / fVar4;
			fVar5 = fVar5 / fVar4;
		}
		UVar6.y = fVar2;
		UVar6.x = fVar1;
		UVar6.w = fVar5;
		UVar6.z = fVar3;
		return UVar6;
	}

	private static int Biggest(Vector4 c)
	{
		int iVar1;
		int iVar2;
		System_IndexOutOfRangeException_o *this;
		System_String_o *message;
		undefined8 uVar3;
		int iVar4;
		float fVar5;
		float fVar6;

		iVar4 = 1;
		iVar2 = 0;
		while (((fVar5 = c.y, iVar4 == 1 || (fVar5 = c.w, iVar4 == 3)) || (fVar5 = c.z, iVar4 == 2))) {
			fVar6 = c.x;
			switch(iVar2) {
			case 0:
				break;
			case 1:
				fVar6 = c.y;
				break;
			case 2:
				fVar6 = c.z;
				break;
			case 3:
				fVar6 = c.w;
				break;
			default:
				goto LAB_0278c8f4;
			}
			iVar1 = iVar4;
			if (ABS(fVar5) <= ABS(fVar6)) {
				iVar1 = iVar2;
			}
			iVar4 = iVar4 + 1;
			iVar2 = iVar1;
			if (iVar4 == 4) {
				return iVar1;
			}
		}
		LAB_0278c8f4:
		func_0x02600a20(&System_IndexOutOfRangeException_TypeInfo);
		this = func_0x02600c80();
		message = func_0x02600a20(&"Invalid Vector4 index!");
		System_IndexOutOfRangeException.ctor(this,message);
		uVar3 = func_0x02600a20(&Method_UnityEngine_Vector4_get_Item__);
		FUN_02600b5c(this,uVar3);
	}

	private static Quaternion Renormalize(Vector4 c)
	{
		UnityEngine_Quaternion_StaticFields *pUVar1;
		float fVar2;
		float fVar3;
		float fVar4;
		float fVar5;
		float fVar6;
		UnityEngine_Quaternion_o UVar7;

		fVar6 = c.w;
		fVar4 = c.z;
		fVar3 = c.y;
		fVar2 = c.x;
		if ((System_Math_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		fVar5 = SQRT(fVar6 * fVar6 + fVar4 * fVar4 + fVar2 * fVar2 + fVar3 * fVar3);
		if (1e-06 <= fVar5) {
			fVar2 = fVar2 / fVar5;
			fVar3 = fVar3 / fVar5;
			fVar4 = fVar4 / fVar5;
			fVar6 = fVar6 / fVar5;
		}
		else {
			pUVar1 = UnityEngine_Quaternion_TypeInfo.static_fields;
			fVar2 = (pUVar1.identityQuaternion).x;
			fVar3 = (pUVar1.identityQuaternion).y;
			fVar4 = (pUVar1.identityQuaternion).z;
			fVar6 = (pUVar1.identityQuaternion).w;
		}
		UVar7.y = fVar3;
		UVar7.x = fVar2;
		UVar7.w = fVar6;
		UVar7.z = fVar4;
		return UVar7;
	}
}

