// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: Wardraft.Network.Items
public sealed class NetWriter // TypeDefIndex: 462
{
	// Fields
	private byte[] buffer; // 0x10
	[CompilerGenerated]
	private int <Length>k__BackingField; // 0x18

	// Properties
	public int Length { get; set; }

	// Methods

	[CompilerGenerated]
	public int get_Length()
	{
		return this._Length_k__BackingField;
	}

	[CompilerGenerated]
	private void set_Length(int value)
	{
		this._Length_k__BackingField = value;
		return;
	}

	public void Clear()
	{
		this._Length_k__BackingField = 0;
		return;
	}

	private void Ensure(int extra)
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		MethodInfo *pMVar4;
		int iVar5;
		long lVar6;
		System_Byte_array *destinationArray;
		undefined8 uVar7;
		undefined8 uVar8;
		undefined8 uVar9;
		int iVar10;
		System_Byte_array **ppSVar11;
		System_Byte_array *pSVar12;

		ppSVar11 = &this.buffer;
		pSVar12 = *ppSVar11;
		iVar10 = (int)pSVar12.Length;
		iVar5 = this._Length_k__BackingField + extra;
		if (iVar5 <= iVar10) {
			return;
		}
		if ((System_Math_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			iVar10 = (int)pSVar12.Length;
		}
		iVar5 = System_Math.Max(iVar10 << 1,iVar5);
		pMVar4 = Method_System_Array_Resize<byte>__;
		if (*(long *)(Method_System_Array_Resize<byte>__ + 0x38) == 0) {
			func_0x025e3510(Method_System_Array_Resize<byte>__);
		}
		if (-1 < iVar5) {
			pSVar12 = *ppSVar11;
			if (pSVar12 == null) {
				lVar6 = *(long *)(*(long *)(pMVar4 + 0x38) + 8);
				if ((*(byte *)(lVar6 + 0x135) & 1) == 0) {
					lVar6 = func_0x025e34b4();
				}
				destinationArray = func_0x02600adc(lVar6,iVar5);
			}
			else {
				if ((int)pSVar12.Length == iVar5) {
					return;
				}
				lVar6 = *(long *)(*(long *)(pMVar4 + 0x38) + 8);
				if ((*(byte *)(lVar6 + 0x135) & 1) == 0) {
					lVar6 = func_0x025e34b4();
				}
				destinationArray = func_0x02600adc(lVar6,iVar5);
				iVar10 = (int)pSVar12.Length;
				if (iVar10 <= iVar5) {
					iVar5 = iVar10;
				}
				System_Array.Copy(pSVar12,0,destinationArray,0,iVar5);
			}
			*ppSVar11 = destinationArray;
			if (iRam0000000006032b30 != 0) {
				puVar1 = (ulong *)(((ulong)ppSVar11 >> 0x12 & 0x7fff) * 8 + 0x5e66b08);
				do {
					cVar2 = '\x01';
					bVar3 = (bool)ExclusiveMonitorPass(puVar1,0x10);
					if (bVar3) {
						*puVar1 = *puVar1 | 1L << ((ulong)ppSVar11 >> 0xc & 0x3f);
						cVar2 = ExclusiveMonitorsStatus();
					}
				} while (cVar2 != '\0');
			}
			return;
		}
		func_0x02600a20(&System_ArgumentOutOfRangeException_TypeInfo);
		uVar7 = func_0x02600c80();
		uVar8 = func_0x02600a20(&"newSize");
		uVar9 = func_0x02600a20(&"Non-negative number required.");
		FUN_04aa2428(uVar7,uVar8,uVar9,0);
		FUN_02600b5c(uVar7,pMVar4);
	}

	public void Byte(byte v)
	{
		uint uVar1;
		System_Byte_array *pSVar2;

		Wardraft_Network_Items_NetWriter.Ensure(this,1,method);
		uVar1 = this._Length_k__BackingField;
		pSVar2 = this.buffer;
		this._Length_k__BackingField = uVar1 + 1;
		if (uVar1 < (uint)pSVar2.Length) {
			pSVar2[(int)uVar1] = v;
			return;
		}
		ThrowIndexOutOfRangeException();
	}

	public void Bool(bool v)
	{
		uint uVar1;
		System_Byte_array *pSVar2;

		Wardraft_Network_Items_NetWriter.Ensure(this,1,method);
		uVar1 = this._Length_k__BackingField;
		pSVar2 = this.buffer;
		this._Length_k__BackingField = uVar1 + 1;
		if (pSVar2 != null) {
			if (uVar1 < (uint)pSVar2.Length) {
				pSVar2[(int)uVar1] = v;
				return;
			}
			ThrowIndexOutOfRangeException();
		}
		ThrowNullReferenceException();
	}

	public void UShort(ushort v)
	{
		uint uVar1;
		System_Byte_array *pSVar2;

		Wardraft_Network_Items_NetWriter.Ensure(this,2,method);
		uVar1 = this._Length_k__BackingField;
		pSVar2 = this.buffer;
		this._Length_k__BackingField = uVar1 + 1;
		if (pSVar2 != null) {
			if (uVar1 < (uint)pSVar2.Length) {
				pSVar2[(int)uVar1] = (byte)v;
				uVar1 = this._Length_k__BackingField;
				pSVar2 = this.buffer;
				this._Length_k__BackingField = uVar1 + 1;
				if (pSVar2 == null) goto LAB_0278ccf0;
				if (uVar1 < (uint)pSVar2.Length) {
					pSVar2[(int)uVar1] = (byte)((ushort)v >> 8);
					return;
				}
			}
			ThrowIndexOutOfRangeException();
		}
		LAB_0278ccf0:
		ThrowNullReferenceException();
	}

	public void Short(short v)
	{
		uint uVar1;
		System_Byte_array *pSVar2;

		Wardraft_Network_Items_NetWriter.Ensure(this,2,method);
		uVar1 = this._Length_k__BackingField;
		pSVar2 = this.buffer;
		this._Length_k__BackingField = uVar1 + 1;
		if (pSVar2 != null) {
			if (uVar1 < (uint)pSVar2.Length) {
				pSVar2[(int)uVar1] = (byte)v;
				uVar1 = this._Length_k__BackingField;
				pSVar2 = this.buffer;
				this._Length_k__BackingField = uVar1 + 1;
				if (pSVar2 == null) goto LAB_0278ccf0;
				if (uVar1 < (uint)pSVar2.Length) {
					pSVar2[(int)uVar1] = (byte)((ushort)v >> 8);
					return;
				}
			}
			ThrowIndexOutOfRangeException();
		}
		LAB_0278ccf0:
		ThrowNullReferenceException();
	}

	public void Int(int v)
	{
		uint uVar1;
		System_Byte_array *pSVar2;

		Wardraft_Network_Items_NetWriter.Ensure(this,4,method);
		uVar1 = this._Length_k__BackingField;
		pSVar2 = this.buffer;
		this._Length_k__BackingField = uVar1 + 1;
		if (pSVar2 != null) {
			if (uVar1 < (uint)pSVar2.Length) {
				pSVar2[(int)uVar1] = (byte)v;
				uVar1 = this._Length_k__BackingField;
				pSVar2 = this.buffer;
				this._Length_k__BackingField = uVar1 + 1;
				if (pSVar2 == null) goto LAB_0278cdcc;
				if (uVar1 < (uint)pSVar2.Length) {
					pSVar2[(int)uVar1] = (byte)((uint)v >> 8);
					uVar1 = this._Length_k__BackingField;
					pSVar2 = this.buffer;
					this._Length_k__BackingField = uVar1 + 1;
					if (pSVar2 == null) goto LAB_0278cdcc;
					if (uVar1 < (uint)pSVar2.Length) {
						pSVar2[(int)uVar1] = (byte)((uint)v >> 0x10);
						uVar1 = this._Length_k__BackingField;
						pSVar2 = this.buffer;
						this._Length_k__BackingField = uVar1 + 1;
						if (pSVar2 == null) goto LAB_0278cdcc;
						if (uVar1 < (uint)pSVar2.Length) {
							pSVar2[(int)uVar1] = (byte)((uint)v >> 0x18);
							return;
						}
					}
				}
			}
			ThrowIndexOutOfRangeException();
		}
		LAB_0278cdcc:
		ThrowNullReferenceException();
	}

	public void Float(float v)
	{
		uint uVar1;
		MethodInfo *in_x2;
		System_Byte_array *pSVar2;

		Wardraft_Network_Items_NetWriter.Ensure(this,4,in_x2);
		uVar1 = this._Length_k__BackingField;
		pSVar2 = this.buffer;
		this._Length_k__BackingField = uVar1 + 1;
		if (pSVar2 != null) {
			if (uVar1 < (uint)pSVar2.Length) {
				pSVar2[(int)uVar1] = SUB41(v,0);
				uVar1 = this._Length_k__BackingField;
				pSVar2 = this.buffer;
				this._Length_k__BackingField = uVar1 + 1;
				if (pSVar2 == null) goto LAB_0278cdcc;
				if (uVar1 < (uint)pSVar2.Length) {
					pSVar2[(int)uVar1] = (byte)((uint)v >> 8);
					uVar1 = this._Length_k__BackingField;
					pSVar2 = this.buffer;
					this._Length_k__BackingField = uVar1 + 1;
					if (pSVar2 == null) goto LAB_0278cdcc;
					if (uVar1 < (uint)pSVar2.Length) {
						pSVar2[(int)uVar1] = (byte)((uint)v >> 0x10);
						uVar1 = this._Length_k__BackingField;
						pSVar2 = this.buffer;
						this._Length_k__BackingField = uVar1 + 1;
						if (pSVar2 == null) goto LAB_0278cdcc;
						if (uVar1 < (uint)pSVar2.Length) {
							pSVar2[(int)uVar1] = (byte)((uint)v >> 0x18);
							return;
						}
					}
				}
			}
			ThrowIndexOutOfRangeException();
		}
		LAB_0278cdcc:
		ThrowNullReferenceException();
	}

	public void ItemId(int v)
	{
		byte bVar1;
		uint uVar2;
		MethodInfo *method_00;

		if ((System_Math_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		method_00 = 0x0;
		uVar2 = System_Math.Max(0,v);
		do {
			bVar1 = (byte)uVar2;
			uVar2 = uVar2 >> 7;
			Wardraft_Network_Items_NetWriter.Byte(this,bVar1 & 0x7f | (uVar2 != 0) << 7,method_00);
		} while (uVar2 != 0);
		return;
	}

	public void Vector3(Vector3 v)
	{
		uint uVar1;
		MethodInfo *in_x2;
		System_Byte_array *pSVar2;

		Wardraft_Network_Items_NetWriter.Int(this,(int)v.x,in_x2);
		Wardraft_Network_Items_NetWriter.Int(this,(int)v.y,in_x2);
		Wardraft_Network_Items_NetWriter.Ensure(this,4,in_x2);
		uVar1 = this._Length_k__BackingField;
		pSVar2 = this.buffer;
		this._Length_k__BackingField = uVar1 + 1;
		if (pSVar2 != null) {
			if (uVar1 < (uint)pSVar2.Length) {
				pSVar2[(int)uVar1] = v.z._0_1_;
				uVar1 = this._Length_k__BackingField;
				pSVar2 = this.buffer;
				this._Length_k__BackingField = uVar1 + 1;
				if (pSVar2 == null) goto LAB_0278cdcc;
				if (uVar1 < (uint)pSVar2.Length) {
					pSVar2[(int)uVar1] = v.z._1_1_;
					uVar1 = this._Length_k__BackingField;
					pSVar2 = this.buffer;
					this._Length_k__BackingField = uVar1 + 1;
					if (pSVar2 == null) goto LAB_0278cdcc;
					if (uVar1 < (uint)pSVar2.Length) {
						pSVar2[(int)uVar1] = v.z._2_1_;
						uVar1 = this._Length_k__BackingField;
						pSVar2 = this.buffer;
						this._Length_k__BackingField = uVar1 + 1;
						if (pSVar2 == null) goto LAB_0278cdcc;
						if (uVar1 < (uint)pSVar2.Length) {
							pSVar2[(int)uVar1] = v.z._3_1_;
							return;
						}
					}
				}
			}
			ThrowIndexOutOfRangeException();
		}
		LAB_0278cdcc:
		ThrowNullReferenceException();
	}

	public void Direction(Vector3 v)
	{
		uint uVar1;
		short sVar2;
		System_Math_c *method_00;
		MethodInfo *method_01;
		MethodInfo *method_02;
		MethodInfo *extraout_x1;
		MethodInfo *in_x2;
		UnityEngine_Vector3_StaticFields *pUVar3;
		System_Byte_array *pSVar4;
		float fVar5;
		float fVar6;
		float fVar7;
		float fVar8;

		fVar6 = v.z;
		fVar7 = v.y;
		fVar5 = v.x;
		fVar8 = fVar6 * fVar6 + fVar5 * fVar5 + fVar7 * fVar7;
		if (fVar8 <= 1e-08) {
			method_00 = this;
			pUVar3 = UnityEngine_Vector3_TypeInfo.static_fields;
			fVar5 = (pUVar3.forwardVector).x;
			fVar7 = (pUVar3.forwardVector).y;
			fVar6 = (pUVar3.forwardVector).z;
		}
		else {
			method_00 = System_Math_TypeInfo;
			if ((System_Math_TypeInfo._2).cctor_finished == 0) {
				method_00 = func_0x02600b6c(System_Math_TypeInfo,method);
			}
			fVar8 = SQRT(fVar8);
			if (fVar8 <= 1e-05) {
				pUVar3 = UnityEngine_Vector3_TypeInfo.static_fields;
				fVar5 = (pUVar3.zeroVector).x;
				fVar7 = (pUVar3.zeroVector).y;
				fVar6 = (pUVar3.zeroVector).z;
			}
			else {
				fVar5 = fVar5 / fVar8;
				fVar7 = fVar7 / fVar8;
				fVar6 = fVar6 / fVar8;
			}
		}
		sVar2 = Wardraft_Network_Items_NetWriter.ToShort(fVar5,method_00);
		Wardraft_Network_Items_NetWriter.UShort(this,sVar2,in_x2);
		sVar2 = Wardraft_Network_Items_NetWriter.ToShort(fVar7,method_01);
		Wardraft_Network_Items_NetWriter.UShort(this,sVar2,in_x2);
		sVar2 = Wardraft_Network_Items_NetWriter.ToShort(fVar6,method_02);
		Wardraft_Network_Items_NetWriter.Ensure(this,2,in_x2);
		uVar1 = this._Length_k__BackingField;
		pSVar4 = this.buffer;
		this._Length_k__BackingField = uVar1 + 1;
		if (pSVar4 != null) {
			if (uVar1 < (uint)pSVar4.Length) {
				pSVar4[(int)uVar1] = (byte)sVar2;
				uVar1 = this._Length_k__BackingField;
				pSVar4 = this.buffer;
				this._Length_k__BackingField = uVar1 + 1;
				if (pSVar4 == null) goto LAB_0278ccf0;
				if (uVar1 < (uint)pSVar4.Length) {
					pSVar4[(int)uVar1] = (byte)((ushort)sVar2 >> 8);
					return;
				}
			}
			ThrowIndexOutOfRangeException();
		}
		LAB_0278ccf0:
		ThrowNullReferenceException();
	}

	public void Rotation(Quaternion q)
	{
		uint uVar1;
		short sVar2;
		MethodInfo *method_00;
		MethodInfo *method_01;
		MethodInfo *method_02;
		MethodInfo *method_03;
		MethodInfo *in_x2;
		System_Byte_array *pSVar3;
		float v;
		float v_00;
		float v_01;
		float v_02;
		UnityEngine_Quaternion_o UVar4;

		UVar4 = Wardraft_Network_Items_NetWriter.Normalize(q,this);
		v_00 = UVar4.w;
		v_01 = UVar4.z;
		v_02 = UVar4.y;
		v = UVar4.x;
		if (v_00 < 0.0) {
			v = -v;
			v_02 = -v_02;
			v_01 = -v_01;
			v_00 = -v_00;
		}
		sVar2 = Wardraft_Network_Items_NetWriter.ToShort(v,method_00);
		Wardraft_Network_Items_NetWriter.UShort(this,sVar2,in_x2);
		sVar2 = Wardraft_Network_Items_NetWriter.ToShort(v_02,method_01);
		Wardraft_Network_Items_NetWriter.UShort(this,sVar2,in_x2);
		sVar2 = Wardraft_Network_Items_NetWriter.ToShort(v_01,method_02);
		Wardraft_Network_Items_NetWriter.UShort(this,sVar2,in_x2);
		sVar2 = Wardraft_Network_Items_NetWriter.ToShort(v_00,method_03);
		Wardraft_Network_Items_NetWriter.Ensure(this,2,in_x2);
		uVar1 = this._Length_k__BackingField;
		pSVar3 = this.buffer;
		this._Length_k__BackingField = uVar1 + 1;
		if (pSVar3 != null) {
			if (uVar1 < (uint)pSVar3.Length) {
				pSVar3[(int)uVar1] = (byte)sVar2;
				uVar1 = this._Length_k__BackingField;
				pSVar3 = this.buffer;
				this._Length_k__BackingField = uVar1 + 1;
				if (pSVar3 == null) goto LAB_0278ccf0;
				if (uVar1 < (uint)pSVar3.Length) {
					pSVar3[(int)uVar1] = (byte)((ushort)sVar2 >> 8);
					return;
				}
			}
			ThrowIndexOutOfRangeException();
		}
		LAB_0278ccf0:
		ThrowNullReferenceException();
	}

	public void SmallVector(Vector3 v)
	{
		uint uVar1;
		short sVar2;
		MethodInfo *method_00;
		MethodInfo *method_01;
		MethodInfo *in_x2;
		System_Byte_array *pSVar3;

		sVar2 = Wardraft_Network_Items_NetWriter.Clamp16(v.x * 4000.0,this);
		Wardraft_Network_Items_NetWriter.UShort(this,sVar2,in_x2);
		sVar2 = Wardraft_Network_Items_NetWriter.Clamp16(v.y * 4000.0,method_00);
		Wardraft_Network_Items_NetWriter.UShort(this,sVar2,in_x2);
		sVar2 = Wardraft_Network_Items_NetWriter.Clamp16(v.z * 4000.0,method_01);
		Wardraft_Network_Items_NetWriter.Ensure(this,2,in_x2);
		uVar1 = this._Length_k__BackingField;
		pSVar3 = this.buffer;
		this._Length_k__BackingField = uVar1 + 1;
		if (pSVar3 != null) {
			if (uVar1 < (uint)pSVar3.Length) {
				pSVar3[(int)uVar1] = (byte)sVar2;
				uVar1 = this._Length_k__BackingField;
				pSVar3 = this.buffer;
				this._Length_k__BackingField = uVar1 + 1;
				if (pSVar3 == null) goto LAB_0278ccf0;
				if (uVar1 < (uint)pSVar3.Length) {
					pSVar3[(int)uVar1] = (byte)((ushort)sVar2 >> 8);
					return;
				}
			}
			ThrowIndexOutOfRangeException();
		}
		LAB_0278ccf0:
		ThrowNullReferenceException();
	}

	public void Velocity(Vector3 v)
	{
		uint uVar1;
		short sVar2;
		MethodInfo *method_00;
		MethodInfo *method_01;
		MethodInfo *in_x2;
		System_Byte_array *pSVar3;

		sVar2 = Wardraft_Network_Items_NetWriter.Clamp16(v.x * 100.0,this);
		Wardraft_Network_Items_NetWriter.UShort(this,sVar2,in_x2);
		sVar2 = Wardraft_Network_Items_NetWriter.Clamp16(v.y * 100.0,method_00);
		Wardraft_Network_Items_NetWriter.UShort(this,sVar2,in_x2);
		sVar2 = Wardraft_Network_Items_NetWriter.Clamp16(v.z * 100.0,method_01);
		Wardraft_Network_Items_NetWriter.Ensure(this,2,in_x2);
		uVar1 = this._Length_k__BackingField;
		pSVar3 = this.buffer;
		this._Length_k__BackingField = uVar1 + 1;
		if (pSVar3 != null) {
			if (uVar1 < (uint)pSVar3.Length) {
				pSVar3[(int)uVar1] = (byte)sVar2;
				uVar1 = this._Length_k__BackingField;
				pSVar3 = this.buffer;
				this._Length_k__BackingField = uVar1 + 1;
				if (pSVar3 == null) goto LAB_0278ccf0;
				if (uVar1 < (uint)pSVar3.Length) {
					pSVar3[(int)uVar1] = (byte)((ushort)sVar2 >> 8);
					return;
				}
			}
			ThrowIndexOutOfRangeException();
		}
		LAB_0278ccf0:
		ThrowNullReferenceException();
	}

	public void ShortString(string s)
	{
		System_String_o *__this_00;
		uint uVar1;
		ushort uVar2;
		int iVar3;
		MethodInfo *method_00;
		System_Byte_array *pSVar4;
		int index;

		__this_00 = "";
		if (s != null) {
			__this_00 = s;
		}
		if (__this_00 != null) {
			iVar3 = __this_00._stringLength;
			if ((System_Math_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			method_00 = 0x0;
			iVar3 = System_Math.Min(iVar3,0x30);
			Wardraft_Network_Items_NetWriter.Byte(this,(byte)iVar3,method_00);
			Wardraft_Network_Items_NetWriter.Ensure(this,iVar3,method_00);
			if (0 < iVar3) {
				index = 0;
				do {
					uVar2 = System_String.get_Chars(__this_00,index);
					uVar1 = this._Length_k__BackingField;
					pSVar4 = this.buffer;
					this._Length_k__BackingField = uVar1 + 1;
					if (0x7f < uVar2) {
						uVar2 = 0x3f;
					}
					if (pSVar4 == null) goto LAB_0278d4ec;
					index = index + 1;
					pSVar4[(int)uVar1] = (byte)uVar2;
				} while (iVar3 != index);
			}
			return;
		}
		LAB_0278d4ec:
		ThrowNullReferenceException();
	}

	public byte[] ToArray()
	{
		System_Byte_array *dst;

		dst = func_0x02600adc(byte___TypeInfo,this._Length_k__BackingField);
		System_Buffer.BlockCopy(this.buffer,0,dst,0, this._Length_k__BackingField);
		return dst;
	}

	private static short ToShort(float v)
	{
		short sVar1;
		double dVar2;
		double dVar3;
		float fVar4;
		double dStack_28;

		fVar4 = v * 32767.0;
		if (v < -1.0) {
			fVar4 = -32767.0;
		}
		if ((System_Math_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		dVar3 = (double)fVar4;
		dVar2 = (double)func_0x05699b50(dVar3,&dStack_28);
		if (0.0 <= fVar4) {
			if (dVar2 != 0.5) {
				dStack_28 = (double)(long)(dVar3 + 0.5);
				goto LAB_0278d0dc;
			}
			dVar2 = 1.0;
		}
		else {
			if (dVar2 != -0.5) {
				dStack_28 = (double)(long)(dVar3 + -0.5);
				goto LAB_0278d0dc;
			}
			dVar2 = -1.0;
		}
		if (((long)dStack_28 & 1U) != 0) {
			dStack_28 = dStack_28 + dVar2;
		}
		LAB_0278d0dc:
		sVar1 = 0;
		if (dStack_28 != INFINITY) {
			sVar1 = (short)(int)dStack_28;
		}
		return sVar1;
	}

	private static short Clamp16(float v)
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
				goto LAB_0278d334;
			}
			dVar2 = 1.0;
		}
		else {
			if (dVar2 != -0.5) {
				dStack_28 = (double)(long)(dVar3 + -0.5);
				goto LAB_0278d334;
			}
			dVar2 = -1.0;
		}
		if (((long)dStack_28 & 1U) != 0) {
			dStack_28 = dStack_28 + dVar2;
		}
		LAB_0278d334:
		iVar1 = -0x80000000;
		if (dStack_28 != INFINITY) {
			iVar1 = (int)dStack_28;
		}
		if (0x7ffe < iVar1) {
			iVar1 = 0x7fff;
		}
		if (iVar1 < -0x7fff) {
			iVar1 = -0x8000;
		}
		return (short)iVar1;
	}

	private static Quaternion Normalize(Quaternion q)
	{
		UnityEngine_Quaternion_StaticFields *pUVar1;
		float fVar2;
		float fVar3;
		float fVar4;
		float fVar5;
		float fVar6;
		UnityEngine_Quaternion_o UVar7;

		fVar5 = q.w;
		fVar4 = q.z;
		fVar3 = q.y;
		fVar2 = q.x;
		fVar6 = SQRT(fVar5 * fVar5 + fVar4 * fVar4 + fVar2 * fVar2 + fVar3 * fVar3);
		if (fVar6 <= 1e-06) {
			pUVar1 = UnityEngine_Quaternion_TypeInfo.static_fields;
			fVar2 = (pUVar1.identityQuaternion).x;
			fVar3 = (pUVar1.identityQuaternion).y;
			fVar4 = (pUVar1.identityQuaternion).z;
			fVar5 = (pUVar1.identityQuaternion).w;
		}
		else {
			fVar2 = fVar2 / fVar6;
			fVar3 = fVar3 / fVar6;
			fVar4 = fVar4 / fVar6;
			fVar5 = fVar5 / fVar6;
		}
		UVar7.y = fVar3;
		UVar7.x = fVar2;
		UVar7.w = fVar5;
		UVar7.z = fVar4;
		return UVar7;
	}

	public void .ctor()
	{
		System_Byte_array *pSVar1;

		pSVar1 = func_0x02600adc(byte___TypeInfo,0x100);
		this.buffer = pSVar1;
		func_0x026009b8();
		return;
	}
}

