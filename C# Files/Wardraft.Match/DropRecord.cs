// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: Wardraft.Match
public sealed class DropRecord // TypeDefIndex: 491
{
	// Fields
	public int id; // 0x10
	public int gun; // 0x14
	public int gun2; // 0x18
	public Vector2 planeFrom; // 0x1C
	public Vector2 planeTo; // 0x24
	public float altitude; // 0x2C
	public int planeStartMs; // 0x30
	public int releaseMs; // 0x34
	public Vector3 land; // 0x38
	public Vector3 landNormal; // 0x44
	public Vector3 chute; // 0x50
	public Vector3 chuteNormal; // 0x5C
	public float yaw; // 0x68
	public readonly List<int> holeMs; // 0x70
	public readonly List<Vector3> holeAt; // 0x78
	public int emptiedMs; // 0x80
	public bool itemsSpawned; // 0x84
	public const float RampDrop = 2.45;
	public const float TailBack = 12.5;
	private const float G = 9.81;
	public const float SlideTime = 1.2;
	public const float SlideFrom = 9;

	// Properties
	private float DropHeight { get; }
	public int LandMs { get; }
	public static float SlideEndSpeed { get; }
	public int PlaneEndMs { get; }

	// Methods

	public void Write(NetWriter w)
	{
		int v;
		System_Collections_Generic_List_int__o *__this_00;
		int iVar1;
		UnityEngine_Vector3_o v_00;

		if (w != null) {
			Wardraft_Network_Items_NetWriter.Int(w,this.id);
			Wardraft_Network_Items_NetWriter.Byte(w,(byte)this.gun);
			iVar1 = this.gun2;
			if (iVar1 < 0) {
				iVar1 = -1;
			}
			Wardraft_Network_Items_NetWriter.Byte(w,(byte)iVar1);
			Wardraft_Network_Items_NetWriter.Float(w,(this.planeFrom).x);
			Wardraft_Network_Items_NetWriter.Float(w,(this.planeFrom).y);
			Wardraft_Network_Items_NetWriter.Float(w,(this.planeTo).x);
			Wardraft_Network_Items_NetWriter.Float(w,(this.planeTo).y);
			Wardraft_Network_Items_NetWriter.Float(w,this.altitude);
			Wardraft_Network_Items_NetWriter.Int(w,this.planeStartMs);
			Wardraft_Network_Items_NetWriter.Int(w,this.releaseMs);
			Wardraft_Network_Items_NetWriter.Vector3(w,this.land);
			Wardraft_Network_Items_NetWriter.Direction(w,this.landNormal);
			Wardraft_Network_Items_NetWriter.Vector3(w,this.chute);
			Wardraft_Network_Items_NetWriter.Direction(w,this.chuteNormal);
			Wardraft_Network_Items_NetWriter.Float(w,this.yaw);
			Wardraft_Network_Items_NetWriter.Int(w,this.emptiedMs);
			Wardraft_Network_Items_NetWriter.Bool(w,this.itemsSpawned);
			if (this.holeMs != null) {
				Wardraft_Network_Items_NetWriter.Byte(w,(byte)this.holeMs._size);
				__this_00 = this.holeMs;
				if (__this_00 != null) {
					iVar1 = 0;
					do {
						if (__this_00._size <= iVar1) {
							return;
						}
						v = System_Collections_Generic_List<int>.get_Item(__this_00,iVar1,  Method_System_Collections_Generic_List<int>_get_Item__);
						Wardraft_Network_Items_NetWriter.Int(w,v);
						if (this.holeAt == null) break;
						v_00 = System_Collections_Generic_List<Vector3>.get_Item(this.holeAt,iVar1,  Method_System_Collections_Generic_List<Vector3>_get_Item__);
						Wardraft_Network_Items_NetWriter.Direction(w,v_00);
						__this_00 = this.holeMs;
						iVar1 = iVar1 + 1;
					} while (__this_00 != null);
				}
			}
		}
		ThrowNullReferenceException();
	}

	public static DropRecord Read(ref NetReader r)
	{
		uint uVar1;
		MethodInfo *pMVar2;
		byte bVar3;
		bool bVar4;
		int iVar5;
		uint uVar6;
		Wardraft_Match_DropRecord_o *this;
		MethodInfo *extraout_x1;
		System_Int32_array *pSVar7;
		UnityEngine_Vector3_array *pUVar8;
		System_Collections_Generic_List_int__o *__this_00;
		System_Collections_Generic_List_Vector3__o *__this_01;
		float fVar9;
		float fVar10;
		UnityEngine_Vector3_o UVar11;
		undefined1 auVar12 [16];

		auVar12 = func_0x02600c80(Wardraft_Match_DropRecord_TypeInfo,method);
		this = auVar12._0_8_;
		Wardraft_Match_DropRecord.ctor(this,auVar12._8_8_);
		iVar5 = Wardraft_Network_Items_NetReader.Int(r);
		if (this == null) {
		LAB_027afa74:
			ThrowNullReferenceException();
		}
		this.id = iVar5;
		bVar3 = Wardraft_Network_Items_NetReader.Byte(r);
		this.gun = (uint)bVar3;
		bVar3 = Wardraft_Network_Items_NetReader.Byte(r);
		uVar6 = (uint)bVar3;
		if (uVar6 == 0xff) {
			uVar6 = 0xffffffff;
		}
		this.gun2 = uVar6;
		fVar9 = Wardraft_Network_Items_NetReader.Float(r);
		fVar10 = Wardraft_Network_Items_NetReader.Float(r);
		(this.planeFrom).x = fVar9;
		(this.planeFrom).y = fVar10;
		fVar9 = Wardraft_Network_Items_NetReader.Float(r);
		fVar10 = Wardraft_Network_Items_NetReader.Float(r);
		(this.planeTo).x = fVar9;
		(this.planeTo).y = fVar10;
		fVar9 = Wardraft_Network_Items_NetReader.Float(r);
		this.altitude = fVar9;
		iVar5 = Wardraft_Network_Items_NetReader.Int(r);
		this.planeStartMs = iVar5;
		iVar5 = Wardraft_Network_Items_NetReader.Int(r);
		this.releaseMs = iVar5;
		UVar11 = Wardraft_Network_Items_NetReader.Vector3(r);
		(this.land).x = UVar11.x;
		(this.land).y = UVar11.y;
		(this.land).z = UVar11.z;
		UVar11 = Wardraft_Network_Items_NetReader.Direction(r);
		(this.landNormal).x = UVar11.x;
		(this.landNormal).y = UVar11.y;
		(this.landNormal).z = UVar11.z;
		UVar11 = Wardraft_Network_Items_NetReader.Vector3(r);
		(this.chute).x = UVar11.x;
		(this.chute).y = UVar11.y;
		(this.chute).z = UVar11.z;
		UVar11 = Wardraft_Network_Items_NetReader.Direction(r);
		(this.chuteNormal).x = UVar11.x;
		(this.chuteNormal).y = UVar11.y;
		(this.chuteNormal).z = UVar11.z;
		fVar9 = Wardraft_Network_Items_NetReader.Float(r);
		this.yaw = fVar9;
		iVar5 = Wardraft_Network_Items_NetReader.Int(r);
		this.emptiedMs = iVar5;
		bVar4 = Wardraft_Network_Items_NetReader.Bool(r);
		this.itemsSpawned = bVar4;
		bVar3 = Wardraft_Network_Items_NetReader.Byte(r);
		uVar6 = (uint)bVar3;
		if (bVar3 != 0) {
			do {
				__this_00 = this.holeMs;
				iVar5 = Wardraft_Network_Items_NetReader.Int(r);
				pMVar2 = Method_System_Collections_Generic_List<int>_Add__;
				if (__this_00 == null) goto LAB_027afa74;
				pSVar7 = __this_00._items;
				__this_00._version = __this_00._version + 1;
				if (pSVar7 == null) goto LAB_027afa74;
				uVar1 = __this_00._size;
				if (uVar1 < (uint)pSVar7.Length) {
					__this_00._size = uVar1 + 1;
					pSVar7[(int)uVar1] = iVar5;
				}
				else {
					System_Collections_Generic_List<int>.AddWithResize(__this_00,iVar5, *(MethodInfo_34F3304 **)(*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70));
				}
				__this_01 = this.holeAt;
				UVar11 = Wardraft_Network_Items_NetReader.Direction(r);
				pMVar2 = Method_System_Collections_Generic_List<Vector3>_Add__;
				if (__this_01 == null) goto LAB_027afa74;
				pUVar8 = __this_01._items;
				__this_01._version = __this_01._version + 1;
				if (pUVar8 == null) goto LAB_027afa74;
				uVar1 = __this_01._size;
				if (uVar1 < (uint)pUVar8.Length) {
					__this_01._size = uVar1 + 1;
					pUVar8[(int)uVar1].x = UVar11.x;
					pUVar8[(int)uVar1].y = UVar11.y;
					pUVar8[(int)uVar1].z = UVar11.z;
				}
				else {
					System_Collections_Generic_List<Vector3>.AddWithResize(__this_01,UVar11, *(MethodInfo_35CCB3C **)(*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70));
				}
				uVar6 = uVar6 - 1;
			} while (uVar6 != 0);
		}
		if (r.failed != false) {
			this = 0x0;
		}
		return this;
	}

	public static float Speed(int holes)
	{
		Wardraft_Match_DeathmatchSettings_o *pWVar1;
		float fVar2;
		float fVar3;

		pWVar1 = Wardraft_Match_DeathmatchSettings.Get((ulong)(uint)holes);
		if (pWVar1 != null) {
			fVar2 = pWVar1.chuteDescentSpeed + pWVar1.chuteHoleSpeed * (float)holes;
			fVar3 = pWVar1.chuteMaxSpeed;
			if (fVar2 <= pWVar1.chuteMaxSpeed) {
				fVar3 = fVar2;
			}
			return fVar3;
		}
		ThrowNullReferenceException();
	}

	public static float Fallen(float t)
	{
		Wardraft_Match_DeathmatchSettings_o *pWVar1;
		MethodInfo *method_00;
		float fVar2;
		float fVar3;
		float fVar4;
		float fVar5;
		float fVar6;

		pWVar1 = Wardraft_Match_DeathmatchSettings.Get(method);
		fVar2 = pWVar1.freeFall;
		fVar6 = pWVar1.chuteOpenTime;
		if (fVar2 <= 0.0) {
			fVar2 = 0.0;
		}
		fVar3 = Wardraft_Match_DropRecord.Speed(0,method_00);
		if (t <= fVar2) {
			fVar2 = t * 4.905 * t;
		}
		else {
			fVar5 = fVar2 * 9.81;
			fVar4 = t - fVar2;
			fVar2 = fVar2 * fVar2 * 4.905;
			if (fVar4 <= fVar6) {
				fVar2 = fVar2 + fVar5 * fVar4 + fVar4 * fVar4 * (((fVar3 - fVar5) * 0.5) / fVar6);
			}
			else {
				fVar2 = fVar3 * (fVar4 - fVar6) + fVar2 + fVar6 * (fVar3 + fVar5) * 0.5;
			}
		}
		return fVar2;
	}

	public static float TimeToFall(float h)
	{
		Wardraft_Match_DeathmatchSettings_o *pWVar1;
		MethodInfo *method_00;
		float fVar2;
		float fVar3;
		float fVar4;
		float fVar5;
		float fVar6;
		float fVar7;

		pWVar1 = Wardraft_Match_DeathmatchSettings.Get(method);
		fVar2 = pWVar1.freeFall;
		fVar7 = pWVar1.chuteOpenTime;
		if (fVar2 <= 0.0) {
			fVar2 = 0.0;
		}
		fVar3 = Wardraft_Match_DropRecord.Speed(0,method_00);
		fVar5 = fVar2 * fVar2 * 4.905;
		if (h <= fVar5) {
			if (h <= 0.0) {
				h = 0.0;
			}
			fVar2 = SQRT((h + h) / 9.81);
		}
		else {
			fVar4 = fVar2 * 9.81;
			fVar6 = fVar7 * (fVar3 + fVar4) * 0.5;
			if (h <= fVar5 + fVar6) {
				fVar7 = ((fVar3 - fVar4) * 0.5) / fVar7;
				if (1e-05 <= ABS(fVar7)) {
					fVar3 = fVar4 * fVar4 + (h - fVar5) * fVar7 * 4.0;
					if (fVar3 <= 0.0) {
						fVar3 = 0.0;
					}
					fVar4 = (SQRT(fVar3) - fVar4) / (fVar7 + fVar7);
				}
				else {
					fVar4 = (h - fVar5) / fVar4;
				}
				fVar2 = fVar2 + fVar4;
			}
			else {
				fVar2 = fVar2 + fVar7 + ((h - fVar5) - fVar6) / fVar3;
			}
		}
		return fVar2;
	}

	private float get_DropHeight()
	{
		float fVar1;

		fVar1 = (this.altitude + -2.45) - (this.land).y;
		if (fVar1 <= 0.5) {
			fVar1 = 0.5;
		}
		return fVar1;
	}

	public float HeightAt(int nowMs)
	{
		float fVar1;
		float fVar2;

		fVar1 = (this.altitude + -2.45) - (this.land).y;
		if (fVar1 <= 0.5) {
			fVar1 = 0.5;
		}
		if (this.releaseMs < nowMs) {
			fVar2 = Wardraft_Match_DropRecord.Fallen((float)(nowMs - this.releaseMs) / 1000.0,this);
			fVar1 = fVar1 - fVar2;
		}
		return fVar1;
	}

	public int get_LandMs()
	{
		int iVar1;
		int iVar2;
		float fVar3;

		iVar2 = this.releaseMs;
		fVar3 = (this.altitude + -2.45) - (this.land).y;
		if (fVar3 <= 0.5) {
			fVar3 = 0.5;
		}
		fVar3 = Wardraft_Match_DropRecord.TimeToFall(fVar3,this);
		if ((System_Math_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		iVar1 = -0x80000000;
		if ((float)(int)(fVar3 * 1000.0) != INFINITY) {
			iVar1 = (int)(fVar3 * 1000.0);
		}
		return iVar1 + iVar2;
	}

	public static float get_SlideEndSpeed()
	{
		return 5.833333;
	}

	public Vector3 DriftAt(float t)
	{
		Wardraft_Match_DeathmatchSettings_o *pWVar1;
		System_Math_c *method_00;
		float fVar2;
		float fVar3;
		float fVar4;
		float fVar5;
		float fVar6;
		UnityEngine_Vector3_o UVar7;

		pWVar1 = Wardraft_Match_DeathmatchSettings.Get(this);
		fVar3 = (this.planeTo).x;
		fVar4 = (this.planeTo).y;
		fVar5 = (this.planeFrom).x;
		fVar6 = (this.planeFrom).y;
		fVar3 = fVar3 - fVar5;
		fVar4 = fVar4 - fVar6;
		method_00 = System_Math_TypeInfo;
		if ((System_Math_TypeInfo._2).cctor_finished == 0) {
			method_00 = func_0x02600b6c();
		}
		fVar5 = SQRT(fVar3 * fVar3 + fVar4 * fVar4);
		if (fVar5 <= 1e-05) {
			fVar3 = (UnityEngine_Vector2.zeroVector).x;
			fVar4 = (UnityEngine_Vector2.zeroVector).y;
		}
		else {
			fVar3 = fVar3 / fVar5;
			fVar4 = fVar4 / fVar5;
		}
		fVar5 = pWVar1.planeSpeed + -5.833333;
		if (t <= 0.0) {
			t = 0.0;
		}
		if (fVar5 <= 1.0) {
			fVar5 = 1.0;
		}
		fVar6 = (this.altitude + -2.45) - (this.land).y;
		if (fVar6 <= 0.5) {
			fVar6 = 0.5;
		}
		fVar6 = Wardraft_Match_DropRecord.TimeToFall(fVar6,method_00);
		fVar2 = (float)func_0x05699b80(t * (fVar5 / -12.5));
		fVar5 = (float)func_0x05699b80((fVar5 / -12.5) * fVar6);
		fVar6 = t / fVar6;
		if (1.0 < fVar6) {
			fVar6 = 1.0;
		}
		fVar5 = (fVar2 - fVar5 * fVar6) * 12.5;
		UVar7.y = fVar5 * 0.0;
		UVar7.x = fVar5 * -fVar3;
		UVar7.z = fVar5 * -fVar4;
		return UVar7;
	}

	public bool Landed(int nowMs)
	{
		int iVar1;

		iVar1 = Wardraft_Match_DropRecord.get_LandMs(this,(ulong)(uint)nowMs);
		return (bool)((byte)~(byte)((uint)(nowMs - iVar1) >> 0x18) >> 7);
	}

	public void AddHole(int ms, Vector3 at)
	{
		return;
	}

	public Vector3 PlanePos(int nowMs)
	{
		int iVar1;
		Wardraft_Match_DeathmatchSettings_o *pWVar2;
		float fVar3;
		float fVar4;
		float fVar5;
		float fVar6;
		UnityEngine_Vector3_o UVar7;

		pWVar2 = Wardraft_Match_DeathmatchSettings.Get(this);
		iVar1 = this.planeStartMs;
		fVar3 = (this.planeTo).x;
		fVar5 = (this.planeTo).y;
		fVar4 = (this.planeFrom).x;
		fVar6 = (this.planeFrom).y;
		fVar3 = fVar3 - fVar4;
		fVar5 = fVar5 - fVar6;
		if ((System_Math_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		fVar4 = SQRT(fVar3 * fVar3 + fVar5 * fVar5);
		if (fVar4 <= 1e-05) {
			fVar3 = (UnityEngine_Vector2.zeroVector).x;
			fVar5 = (UnityEngine_Vector2.zeroVector).y;
		}
		else {
			fVar3 = fVar3 / fVar4;
			fVar5 = fVar5 / fVar4;
		}
		if (pWVar2 != null) {
			fVar4 = ((float)(nowMs - iVar1) / 1000.0) * pWVar2.planeSpeed;
			UVar7.y = this.altitude;
			UVar7.x = (this.planeFrom).x + fVar3 * fVar4;
			UVar7.z = (this.planeFrom).y + fVar5 * fVar4;
			return UVar7;
		}
		ThrowNullReferenceException();
	}

	public int get_PlaneEndMs()
	{
		int iVar1;
		int iVar2;
		Wardraft_Match_DeathmatchSettings_o *pWVar3;
		float fVar4;
		UnityEngine_Vector2_o UVar5;
		float fVar6;
		UnityEngine_Vector2_o UVar7;
		float fVar8;

		pWVar3 = Wardraft_Match_DeathmatchSettings.Get(this);
		iVar2 = this.planeStartMs;
		UVar5 = this.planeTo;
		UVar7 = this.planeFrom;
		if ((System_Math_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if (pWVar3 != null) {
			fVar8 = pWVar3.planeSpeed;
			fVar4 = UVar5.x - UVar7.x;
			fVar6 = UVar5.y - UVar7.y;
			if ((System_Math_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			fVar8 = (SQRT(fVar4 * fVar4 + fVar6 * fVar6) / fVar8) * 1000.0;
			iVar1 = -0x80000000;
			if ((float)(int)fVar8 != INFINITY) {
				iVar1 = (int)fVar8;
			}
			return iVar1 + iVar2;
		}
		ThrowNullReferenceException();
	}

	public void .ctor()
	{
		System_Collections_Generic_List_int__o *__this_00;
		System_Collections_Generic_List_Vector3__o *__this_01;
		MethodInfo *extraout_x1;

		this.gun2 = -1;
		__this_00 =  func_0x02600c80(System_Collections_Generic_List<int>_TypeInfo,method);
		System_Collections_Generic_List<int>.ctor(__this_00,Method_System_Collections_Generic_List<int>__ctor__);
		this.holeMs = __this_00;
		func_0x026009b8(&this.holeMs,__this_00);
		__this_01 =  func_0x02600c80(System_Collections_Generic_List<Vector3>_TypeInfo);
		System_Collections_Generic_List<Vector3>.ctor(__this_01,Method_System_Collections_Generic_List<Vector3>__ctor__);
		this.holeAt = __this_01;
		func_0x026009b8(&this.holeAt,__this_01);
		return;
	}
}

