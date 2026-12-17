// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: Wardraft.Network.Items
public struct NetReader // TypeDefIndex: 463
{
	// Fields
	private readonly byte[] data; // 0x0
	private int position; // 0x8
	private bool failed; // 0xC

	// Properties
	public bool HasMore { get; }
	public bool Failed { get; }

	// Methods

	public void .ctor(byte[] data)
	{
		MethodInfo *pMVar1;
		long lVar2;

		pMVar1 = Method_System_Array_Empty<byte>__;
		if (data == null) {
			lVar2 = *(long *)(Method_System_Array_Empty<byte>__ + 0x38);
			if (lVar2 == 0) {
				func_0x025e3510(Method_System_Array_Empty<byte>__);
				lVar2 = *(long *)(pMVar1 + 0x38);
			}
			lVar2 = *(long *)(lVar2 + 0x10);
			if ((*(byte *)(lVar2 + 0x135) & 1) == 0) {
				lVar2 = func_0x025e34b4();
			}
			if (*(int *)(lVar2 + 0xe0) == 0) {
				func_0x02600b6c();
			}
			lVar2 = *(long *)(*(long *)(pMVar1 + 0x38) + 0x10);
			if ((*(byte *)(lVar2 + 0x135) & 1) == 0) {
				lVar2 = func_0x025e34b4();
			}
			data = **(undefined8 **)(lVar2 + 0xb8);
		}
		this.data = data;
		func_0x026009b8(this,data);
		this.position = 0;
		this.failed = false;
		return;
	}

	public bool get_HasMore()
	{
		if (this.data != null) {
			return this.position < (int)this.data.Length;
		}
		ThrowNullReferenceException();
	}

	public bool get_Failed()
	{
		return this.failed;
	}

	public byte Byte()
	{
		uint uVar1;
		uint uVar2;
		byte bVar3;
		System_Byte_array *pSVar4;

		pSVar4 = this.data;
		uVar2 = this.position;
		uVar1 = (uint)pSVar4.Length;
		if ((int)uVar2 < (int)uVar1) {
			this.position = uVar2 + 1;
			bVar3 = pSVar4[(int)uVar2];
		}
		else {
			bVar3 = 0;
			this.failed = true;
		}
		return bVar3;
	}

	public bool Bool()
	{
		byte bVar1;

		bVar1 = Wardraft_Network_Items_NetReader.Byte(this,method);
		return bVar1 != 0;
	}

	public ushort UShort()
	{
		byte bVar1;
		byte bVar2;
		MethodInfo *method_00;

		bVar1 = Wardraft_Network_Items_NetReader.Byte(this,method);
		bVar2 = Wardraft_Network_Items_NetReader.Byte(this,method_00);
		return CONCAT11(bVar2,bVar1);
	}

	public short Short()
	{
		byte bVar1;
		byte bVar2;
		MethodInfo *method_00;

		bVar1 = Wardraft_Network_Items_NetReader.Byte(this,method);
		bVar2 = Wardraft_Network_Items_NetReader.Byte(this,method_00);
		return CONCAT11(bVar2,bVar1);
	}

	public int Int()
	{
		byte bVar1;
		byte bVar2;
		byte bVar3;
		byte bVar4;
		MethodInfo *method_00;
		MethodInfo *method_01;
		MethodInfo *method_02;

		bVar1 = Wardraft_Network_Items_NetReader.Byte(this,method);
		bVar2 = Wardraft_Network_Items_NetReader.Byte(this,method_00);
		bVar3 = Wardraft_Network_Items_NetReader.Byte(this,method_01);
		bVar4 = Wardraft_Network_Items_NetReader.Byte(this,method_02);
		return CONCAT13(bVar4,CONCAT12(bVar3,CONCAT11(bVar2,bVar1)));
	}

	public float Float()
	{
		float fVar1;

		fVar1 = (float)Wardraft_Network_Items_NetReader.Int(this,method);
		return fVar1;
	}

	public int ItemId()
	{
		bool bVar1;
		byte bVar2;
		MethodInfo *extraout_x1;
		uint uVar3;
		uint uVar4;

		uVar3 = 0;
		uVar4 = 0;
		while( true ) {
			bVar2 = Wardraft_Network_Items_NetReader.Byte(this,method);
			if (this.failed != false) {
				return 0;
			}
			uVar3 = (bVar2 & 0x7f) << (ulong)(uVar4 & 0x1f) | uVar3;
			if (-1 < (char)bVar2) break;
			bVar1 = 0x1b < uVar4;
			uVar4 = uVar4 + 7;
			method = extraout_x1;
			if (bVar1) {
				this.failed = true;
				return 0;
			}
		}
		return uVar3 & ((int)uVar3 >> 0x1f ^ 0xffffffffU);
	}

	public Vector3 Vector3()
	{
		int iVar1;
		int iVar2;
		float fVar3;
		MethodInfo *method_00;
		MethodInfo *method_01;
		UnityEngine_Vector3_o UVar4;

		iVar1 = Wardraft_Network_Items_NetReader.Int(this,method);
		iVar2 = Wardraft_Network_Items_NetReader.Int(this,method_00);
		fVar3 = (float)Wardraft_Network_Items_NetReader.Int(this,method_01);
		UVar4.y = (float)iVar2;
		UVar4.x = (float)iVar1;
		UVar4.z = fVar3;
		return UVar4;
	}

	public Vector3 Direction()
	{
		byte bVar1;
		byte bVar2;
		byte bVar3;
		byte bVar4;
		byte bVar5;
		byte bVar6;
		MethodInfo *method_00;
		MethodInfo *method_01;
		MethodInfo *method_02;
		MethodInfo *method_03;
		MethodInfo *method_04;
		UnityEngine_Vector3_StaticFields *pUVar7;
		float fVar8;
		float fVar9;
		float fVar10;
		float fVar11;
		UnityEngine_Vector3_o UVar12;

		bVar1 = Wardraft_Network_Items_NetReader.Byte(this,method);
		bVar2 = Wardraft_Network_Items_NetReader.Byte(this,method_00);
		bVar3 = Wardraft_Network_Items_NetReader.Byte(this,method_01);
		bVar4 = Wardraft_Network_Items_NetReader.Byte(this,method_02);
		bVar5 = Wardraft_Network_Items_NetReader.Byte(this,method_03);
		bVar6 = Wardraft_Network_Items_NetReader.Byte(this,method_04);
		fVar10 = (float)(int)CONCAT11(bVar2,bVar1) / 32767.0;
		fVar9 = (float)(int)CONCAT11(bVar4,bVar3) / 32767.0;
		fVar8 = (float)(int)CONCAT11(bVar6,bVar5) / 32767.0;
		fVar11 = fVar10 * fVar10 + fVar9 * fVar9 + fVar8 * fVar8;
		if (fVar11 <= 1e-08) {
			pUVar7 = UnityEngine_Vector3_TypeInfo.static_fields;
			fVar10 = (pUVar7.forwardVector).x;
			fVar9 = (pUVar7.forwardVector).y;
			fVar8 = (pUVar7.forwardVector).z;
		}
		else {
			if ((System_Math_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			fVar11 = SQRT(fVar11);
			if (fVar11 <= 1e-05) {
				pUVar7 = UnityEngine_Vector3_TypeInfo.static_fields;
				fVar10 = (pUVar7.zeroVector).x;
				fVar9 = (pUVar7.zeroVector).y;
				fVar8 = (pUVar7.zeroVector).z;
			}
			else {
				fVar10 = fVar10 / fVar11;
				fVar9 = fVar9 / fVar11;
				fVar8 = fVar8 / fVar11;
			}
		}
		UVar12.y = fVar9;
		UVar12.x = fVar10;
		UVar12.z = fVar8;
		return UVar12;
	}

	public Quaternion Rotation()
	{
		byte bVar1;
		byte bVar2;
		byte bVar3;
		byte bVar4;
		byte bVar5;
		byte bVar6;
		byte bVar7;
		byte bVar8;
		MethodInfo *method_00;
		MethodInfo *method_01;
		MethodInfo *method_02;
		MethodInfo *method_03;
		MethodInfo *method_04;
		MethodInfo *method_05;
		MethodInfo *method_06;
		UnityEngine_Quaternion_StaticFields *pUVar9;
		float fVar10;
		float fVar11;
		float fVar12;
		float fVar13;
		float fVar14;
		UnityEngine_Quaternion_o UVar15;

		bVar1 = Wardraft_Network_Items_NetReader.Byte(this,method);
		bVar2 = Wardraft_Network_Items_NetReader.Byte(this,method_00);
		bVar3 = Wardraft_Network_Items_NetReader.Byte(this,method_01);
		bVar4 = Wardraft_Network_Items_NetReader.Byte(this,method_02);
		bVar5 = Wardraft_Network_Items_NetReader.Byte(this,method_03);
		bVar6 = Wardraft_Network_Items_NetReader.Byte(this,method_04);
		bVar7 = Wardraft_Network_Items_NetReader.Byte(this,method_05);
		bVar8 = Wardraft_Network_Items_NetReader.Byte(this,method_06);
		fVar10 = (float)(int)CONCAT11(bVar2,bVar1) / 32767.0;
		fVar11 = (float)(int)CONCAT11(bVar4,bVar3) / 32767.0;
		fVar12 = (float)(int)CONCAT11(bVar6,bVar5) / 32767.0;
		fVar13 = (float)(int)CONCAT11(bVar8,bVar7) / 32767.0;
		fVar14 = SQRT(fVar10 * fVar10 + fVar11 * fVar11 + fVar12 * fVar12 + fVar13 * fVar13);
		if (fVar14 <= 1e-06) {
			pUVar9 = UnityEngine_Quaternion_TypeInfo.static_fields;
			fVar10 = (pUVar9.identityQuaternion).x;
			fVar11 = (pUVar9.identityQuaternion).y;
			fVar12 = (pUVar9.identityQuaternion).z;
			fVar13 = (pUVar9.identityQuaternion).w;
		}
		else {
			fVar10 = fVar10 / fVar14;
			fVar11 = fVar11 / fVar14;
			fVar12 = fVar12 / fVar14;
			fVar13 = fVar13 / fVar14;
		}
		UVar15.y = fVar11;
		UVar15.x = fVar10;
		UVar15.w = fVar13;
		UVar15.z = fVar12;
		return UVar15;
	}

	public string ShortString()
	{
		long lVar1;
		int iVar2;
		byte bVar3;
		long lVar4;
		System_String_o *pSVar5;
		MethodInfo *extraout_x1;
		ulong uVar6;
		System_Byte_array *pSVar7;
		uint uVar8;

		bVar3 = Wardraft_Network_Items_NetReader.Byte(this,method);
		if ((bVar3 == 0) || (this.failed != false)) {
			return "";
		}
		if (this.data != null) {
			iVar2 = (int)this.data.Length;
			if (iVar2 < (int)(this.position + (uint)bVar3)) {
				this.failed = true;
				this.position = iVar2;
				return "";
			}
			lVar4 = func_0x02600adc(char_.TypeInfo,(uint)bVar3);
			pSVar7 = this.data;
			iVar2 = this.position;
			uVar6 = 0;
			while( true ) {
				uVar8 = iVar2 + (int)uVar6;
				this.position = uVar8 + 1;
				if (pSVar7 == null) break;
				if ((uint)pSVar7.Length <= uVar8) {
		LAB_0278dc6c:
					ThrowIndexOutOfRangeException();
				}
				if (lVar4 == 0) break;
				if (*(uint *)(lVar4 + 0x18) <= uVar6) goto LAB_0278dc6c;
				*(ushort *)(lVar4 + 0x20 + uVar6 * 2) = (ushort)pSVar7[(int)uVar8];
				uVar6 = uVar6 + 1;
				if (bVar3 == uVar6) {
					if ((lVar4 == 0) || (*(long *)(lVar4 + 0x18) == 0)) {
						pSVar5 = string.Empty;
					}
					else {
						pSVar5 = func_0x026167fc();
						lVar1 = 0;
						if (*(int *)(lVar4 + 0x18) != 0) {
							lVar1 = lVar4 + 0x20;
						}
						FUN_04b7d82c(&pSVar5._firstChar,lVar1,*(int *)(lVar4 + 0x18) << 1,0);
					}
					return pSVar5;
				}
			}
		}
		ThrowNullReferenceException();
	}

	public Vector3 SmallVector()
	{
		byte bVar1;
		byte bVar2;
		byte bVar3;
		byte bVar4;
		byte bVar5;
		byte bVar6;
		MethodInfo *method_00;
		MethodInfo *method_01;
		MethodInfo *method_02;
		MethodInfo *method_03;
		MethodInfo *method_04;
		UnityEngine_Vector3_o UVar7;

		bVar1 = Wardraft_Network_Items_NetReader.Byte(this,method);
		bVar2 = Wardraft_Network_Items_NetReader.Byte(this,method_00);
		bVar3 = Wardraft_Network_Items_NetReader.Byte(this,method_01);
		bVar4 = Wardraft_Network_Items_NetReader.Byte(this,method_02);
		bVar5 = Wardraft_Network_Items_NetReader.Byte(this,method_03);
		bVar6 = Wardraft_Network_Items_NetReader.Byte(this,method_04);
		UVar7.x = (float)(int)CONCAT11(bVar2,bVar1) / 4000.0;
		UVar7.y = (float)(int)CONCAT11(bVar4,bVar3) / 4000.0;
		UVar7.z = (float)(int)CONCAT11(bVar6,bVar5) / 4000.0;
		return UVar7;
	}

	public Vector3 Velocity()
	{
		byte bVar1;
		byte bVar2;
		byte bVar3;
		byte bVar4;
		byte bVar5;
		byte bVar6;
		MethodInfo *method_00;
		MethodInfo *method_01;
		MethodInfo *method_02;
		MethodInfo *method_03;
		MethodInfo *method_04;
		UnityEngine_Vector3_o UVar7;

		bVar1 = Wardraft_Network_Items_NetReader.Byte(this,method);
		bVar2 = Wardraft_Network_Items_NetReader.Byte(this,method_00);
		bVar3 = Wardraft_Network_Items_NetReader.Byte(this,method_01);
		bVar4 = Wardraft_Network_Items_NetReader.Byte(this,method_02);
		bVar5 = Wardraft_Network_Items_NetReader.Byte(this,method_03);
		bVar6 = Wardraft_Network_Items_NetReader.Byte(this,method_04);
		UVar7.x = (float)(int)CONCAT11(bVar2,bVar1) / 100.0;
		UVar7.y = (float)(int)CONCAT11(bVar4,bVar3) / 100.0;
		UVar7.z = (float)(int)CONCAT11(bVar6,bVar5) / 100.0;
		return UVar7;
	}
}

