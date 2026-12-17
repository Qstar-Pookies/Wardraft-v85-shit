// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: Wardraft.CargoPlane
[DefaultExecutionOrder(900)]
public sealed class RemoteDiver : MonoBehaviour // TypeDefIndex: 323
{
	// Fields
	public Transform head; // 0x20
	public Transform leftHand; // 0x28
	public Transform rightHand; // 0x30
	private const float Step = 0.008333334;
	private const float Tau = 0.6;
	private const float SnapDistance = 6;
	private const int History = 256;
	private int startMs; // 0x38
	private Vector3 vel0; // 0x3C
	private Vector3 vel; // 0x48
	private Vector3 drop; // 0x54
	private float simT; // 0x60
	private bool active; // 0x64
	private bool anchored; // 0x65
	private Vector3 anchor; // 0x68
	private Vector3 anchorVel; // 0x74
	private readonly float[] histT; // 0x80
	private readonly Vector3[] histD; // 0x88
	private int histCount; // 0x90
	private int histNext; // 0x94
	private double smoothMs; // 0x98
	private bool clockInit; // 0xA0
	[CompilerGenerated]
	private Vector3 <LastShift>k__BackingField; // 0xA4
	[CompilerGenerated]
	private float <RenderDelay>k__BackingField; // 0xB0
	private Vector3 appliedShift; // 0xB4
	private Vector3 shownHead; // 0xC0
	private Vector3 shownLeft; // 0xCC
	private Vector3 shownRight; // 0xD8
	private bool applied; // 0xE4

	// Properties
	public Vector3 LastShift { get; set; }
	public Vector3 Drop { get; }
	public bool Diving { get; }
	public float RenderDelay { get; set; }

	// Methods

	[CompilerGenerated]
	public Vector3 get_LastShift()
	{
		return this._LastShift_k__BackingField;
	}

	[CompilerGenerated]
	private void set_LastShift(Vector3 value)
	{
		(this._LastShift_k__BackingField).x = value.x;
		(this._LastShift_k__BackingField).y = value.y;
		(this._LastShift_k__BackingField).z = value.z;
		return;
	}

	public Vector3 get_Drop()
	{
		return this.drop;
	}

	public bool get_Diving()
	{
		return this.active;
	}

	public void SetDive(int diveStartMs, Vector3 startVelocity)
	{
		float fVar1;
		float fVar2;
		UnityEngine_Vector3_c *pUVar3;
		MethodInfo *method_00;
		MethodInfo *extraout_x1;
		bool bVar4;
		UnityEngine_Vector3_StaticFields *pUVar5;
		float fVar6;

		method_00 = (ulong)(uint)diveStartMs;
		if (diveStartMs == 0) {
			bVar4 = false;
		}
		else {
			if ((this.active != false) && (this.startMs == diveStartMs)) {
				return;
			}
			(this.vel0).x = startVelocity.x;
			(this.vel0).y = startVelocity.y;
			(this.vel0).z = startVelocity.z;
			fVar2 = (this.vel0).x;
			fVar6 = (this.vel0).y;
			fVar1 = (this.vel0).z;
			this.startMs = diveStartMs;
			(this.vel).x = fVar2;
			(this.vel).y = fVar6;
			(this.vel).z = fVar1;
			pUVar3 = UnityEngine_Vector3_TypeInfo;
			pUVar5 = UnityEngine_Vector3_TypeInfo.static_fields;
			fVar1 = (pUVar5.zeroVector).x;
			fVar2 = (pUVar5.zeroVector).y;
			fVar6 = (pUVar5.zeroVector).z;
			this.simT = 0.0;
			this.histCount = 0;
			this.histNext = 0;
			(this.drop).x = fVar1;
			(this.drop).y = fVar2;
			(this.drop).z = fVar6;
			Wardraft_CargoPlane_RemoteDiver.Push(this,0.0,pUVar3.static_fields.zeroVector,method_00);
			bVar4 = true;
			this.anchored = false;
		}
		this.active = bVar4;
		return;
	}

	[CompilerGenerated]
	public float get_RenderDelay()
	{
		return this._RenderDelay_k__BackingField;
	}

	[CompilerGenerated]
	public void set_RenderDelay(float value)
	{
		this._RenderDelay_k__BackingField = value;
		return;
	}

	private void Push(float t, Vector3 d)
	{
		int iVar1;
		uint uVar2;
		System_Single_array *pSVar3;
		UnityEngine_Vector3_array *pUVar4;

		pSVar3 = this.histT;
		if (pSVar3 != null) {
			uVar2 = this.histNext;
			if (uVar2 < (uint)pSVar3.Length) {
				pSVar3[(int)uVar2] = t;
				pUVar4 = this.histD;
				if (pUVar4 == null) goto LAB_02cd981c;
				if (uVar2 < (uint)pUVar4.Length) {
					pUVar4[(int)uVar2].x = d.x;
					pUVar4[(int)uVar2].y = d.y;
					pUVar4[(int)uVar2].z = d.z;
					iVar1 = this.histNext;
					uVar2 = iVar1 + 0x100;
					if (-1 < iVar1 + 1) {
						uVar2 = iVar1 + 1;
					}
					this.histNext = (iVar1 + 1) - (uVar2 & 0xffffff00);
					if (this.histCount < 0x100) {
						this.histCount = this.histCount + 1;
					}
					return;
				}
			}
			ThrowIndexOutOfRangeException();
		}
		LAB_02cd981c:
		ThrowNullReferenceException();
	}

	private Vector3 DropAt(float t)
	{
		uint uVar1;
		UnityEngine_Vector3_StaticFields *pUVar2;
		uint uVar3;
		UnityEngine_Vector3_array *pUVar4;
		System_Single_array *pSVar5;
		int iVar6;
		uint uVar7;
		undefined4 uVar8;
		undefined4 uVar10;
		undefined8 uVar9;
		float fVar11;
		float fVar12;
		undefined4 uVar13;
		undefined4 uVar14;
		UnityEngine_Vector3_o UVar15;

		if ((t <= 0.0) || (this.histCount == 0)) {
			pUVar2 = UnityEngine_Vector3_TypeInfo.static_fields;
			uVar9._0_4_ = (pUVar2.zeroVector).x;
			uVar9._4_4_ = (pUVar2.zeroVector).y;
			fVar12 = (pUVar2.zeroVector).z;
		}
		else {
			if (this.simT <= t) {
				uVar9._0_4_ = (this.drop).x;
				uVar9._4_4_ = (this.drop).y;
				fVar12 = (this.drop).z;
				goto LAB_02cd9900;
			}
			iVar6 = this.histCount + -1;
			uVar1 = this.histNext + 0xff;
			uVar3 = this.histNext + 0x1fe;
			if (-1 < (int)uVar1) {
				uVar3 = uVar1;
			}
			uVar1 = uVar1 - (uVar3 & 0xffffff00);
			if (0 < iVar6) {
				pSVar5 = this.histT;
				if (pSVar5 == null) goto LAB_02cd99ec;
				uVar3 = uVar1;
				do {
					uVar1 = uVar3 + 0xff;
					uVar7 = uVar3 + 0x1fe;
					if (-1 < (int)uVar1) {
						uVar7 = uVar1;
					}
					uVar1 = uVar1 - (uVar7 & 0xffffff00);
					uVar7 = (uint)pSVar5.Length;
					if (uVar7 <= uVar1) goto LAB_02cd99e8;
					fVar12 = pSVar5[uVar1];
					if (fVar12 <= t) {
						if (uVar7 <= uVar3) goto LAB_02cd99e8;
						fVar11 = 0.0;
						if ((fVar12 != pSVar5[(int)uVar3]) && (fVar12 = (t - fVar12) / (pSVar5[(int)uVar3] - fVar12), 0.0 <= fVar12)) {
							fVar11 = fVar12;
						}
						pUVar4 = this.histD;
						if (pUVar4 == null) goto LAB_02cd99ec;
						uVar7 = (uint)pUVar4.Length;
						if ((uVar7 <= uVar1) || (uVar7 <= uVar3)) goto LAB_02cd99e8;
						uVar8 = pUVar4[uVar1].x;
						uVar10 = pUVar4[uVar1].y;
						fVar12 = pUVar4[uVar1].z;
						uVar13 = pUVar4[(int)uVar3].x;
						uVar14 = pUVar4[(int)uVar3].y;
						if (fVar11 <= 0.0) {
							fVar11 = 0.0;
						}
						uVar9 = CONCAT44((float)uVar10 + ((float)uVar14 - (float)uVar10) * fVar11, (float)uVar8 + ((float)uVar13 - (float)uVar8) * fVar11);
						fVar12 = fVar12 + fVar11 * (pUVar4[(int)uVar3].z - fVar12);
						goto LAB_02cd9900;
					}
					iVar6 = iVar6 + -1;
					uVar3 = uVar1;
				} while (iVar6 != 0);
			}
			pUVar4 = this.histD;
			if (pUVar4 == null) {
		LAB_02cd99ec:
				ThrowNullReferenceException();
			}
			if ((uint)pUVar4.Length <= uVar1) {
		LAB_02cd99e8:
				ThrowIndexOutOfRangeException();
			}
			uVar9._0_4_ = pUVar4[(int)uVar1].x;
			uVar9._4_4_ = pUVar4[(int)uVar1].y;
			fVar12 = pUVar4[(int)uVar1].z;
		}
		LAB_02cd9900:
		UVar15.z = fVar12;
		UVar15.x = (float)(int)uVar9;
		UVar15.y = (float)(int)((ulong)uVar9 >> 0x20);
		return UVar15;
	}

	private void Unapply()
	{
		bool bVar1;
		MethodInfo *extraout_x1;
		UnityEngine_Transform_o *pUVar2;
		float fVar3;
		float fVar4;
		float fVar5;
		UnityEngine_Vector3_o UVar6;
		UnityEngine_Vector3_o value;
		UnityEngine_Vector3_o value_00;
		float fStack_30;
		float fStack_2c;
		float fStack_28;

		if (this.applied != false) {
			this.applied = false;
			pUVar2 = this.head;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
			}
			bVar1 = UnityEngine_Object.op_Inequality(pUVar2,null);
			if (bVar1) {
				if (this.head == null) goto LAB_02cd9c30;
				UVar6 = UnityEngine_Transform.get_position(this.head);
				fVar3 = UVar6.x - (this.shownHead).x;
				fVar4 = UVar6.y - (this.shownHead).y;
				fVar5 = UVar6.z - (this.shownHead).z;
				if (fVar3 * fVar3 + fVar4 * fVar4 + fVar5 * fVar5 < 1e-10) {
					pUVar2 = this.head;
					if (pUVar2 == null) goto LAB_02cd9c30;
					UVar6 = UnityEngine_Transform.get_position(pUVar2);
					value.x = UVar6.x - (this.appliedShift).x;
					value.y = UVar6.y - (this.appliedShift).y;
					value.z = UVar6.z - (this.appliedShift).z;
					UnityEngine_Transform.set_position(pUVar2,value);
				}
			}
			pUVar2 = this.leftHand;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Inequality(pUVar2,null);
			if (bVar1) {
				if (this.leftHand == null) goto LAB_02cd9c30;
				UVar6 = UnityEngine_Transform.get_position(this.leftHand);
				fVar3 = UVar6.x - (this.shownLeft).x;
				fVar4 = UVar6.y - (this.shownLeft).y;
				fVar5 = UVar6.z - (this.shownLeft).z;
				if (fVar3 * fVar3 + fVar4 * fVar4 + fVar5 * fVar5 < 1e-10) {
					pUVar2 = this.leftHand;
					if (pUVar2 == null) goto LAB_02cd9c30;
					UVar6 = UnityEngine_Transform.get_position(pUVar2);
					value_00.x = UVar6.x - (this.appliedShift).x;
					value_00.y = UVar6.y - (this.appliedShift).y;
					value_00.z = UVar6.z - (this.appliedShift).z;
					UnityEngine_Transform.set_position(pUVar2,value_00);
				}
			}
			pUVar2 = this.rightHand;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Inequality(pUVar2,null);
			if (bVar1) {
				if (this.rightHand != null) {
					UVar6 = UnityEngine_Transform.get_position(this.rightHand);
					fVar3 = UVar6.x - (this.shownRight).x;
					fVar4 = UVar6.y - (this.shownRight).y;
					fVar5 = UVar6.z - (this.shownRight).z;
					if (1e-10 <= fVar3 * fVar3 + fVar4 * fVar4 + fVar5 * fVar5) {
						return;
					}
					pUVar2 = this.rightHand;
					if (pUVar2 != null) {
						UVar6 = UnityEngine_Transform.get_position(pUVar2);
						fStack_30 = UVar6.x - (this.appliedShift).x;
						fStack_2c = UVar6.y - (this.appliedShift).y;
						fStack_28 = UVar6.z - (this.appliedShift).z;
						if (pcRam0000000005e1b328 == (code *)0x0) {
							pcRam0000000005e1b328 = (code *)func_0x026009d0(&UNK_011700ad /* constant table: int[] {1953066581, 1735279993, 778399337, 1851880020} */,0);
						}
						(*pcRam0000000005e1b328)(pUVar2,&fStack_30);
						return;
					}
				}
		LAB_02cd9c30:
				ThrowNullReferenceException();
			}
		}
		return;
	}

	private void LateUpdate()
	{
		bool bVar1;
		int iVar2;
		MethodInfo *extraout_x1;
		MethodInfo *method_00;
		MethodInfo *method_01;
		UnityEngine_Vector3_StaticFields *pUVar3;
		UnityEngine_Transform_o *pUVar4;
		Wardraft_CargoPlane_SkyDive_o *__this_00;
		float fVar5;
		float fVar6;
		float fVar7;
		undefined4 uVar8;
		undefined4 uVar9;
		float fVar10;
		undefined4 uVar11;
		undefined4 uVar12;
		float fVar13;
		undefined4 uVar14;
		undefined4 uVar15;
		float fVar16;
		float fVar17;
		double dVar18;
		float fVar19;
		double dVar20;
		float fVar21;
		float fVar22;
		float fVar23;
		float fVar24;
		UnityEngine_Vector3_o UVar25;
		UnityEngine_Vector3_o UVar26;
		UnityEngine_Vector3_o value;
		UnityEngine_Vector3_o value_00;

		Wardraft_CargoPlane_RemoteDiver.Unapply(this,method);
		bVar1 = this.active;
		pUVar3 = UnityEngine_Vector3_TypeInfo.static_fields;
		fVar5 = (pUVar3.zeroVector).y;
		fVar7 = (pUVar3.zeroVector).z;
		(this._LastShift_k__BackingField).x = (pUVar3.zeroVector).x;
		(this._LastShift_k__BackingField).y = fVar5;
		(this._LastShift_k__BackingField).z = fVar7;
		if (bVar1 == false) {
			return;
		}
		pUVar4 = this.head;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Equality(pUVar4,null);
		if (bVar1) {
			return;
		}
		if ((Wardraft_CargoPlane_SkyDive_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_CargoPlane_SkyDive_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		__this_00 = Wardraft_CargoPlane_SkyDive._Main_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar1 = UnityEngine_Object.op_Equality(__this_00,null);
		if (bVar1) {
			return;
		}
		iVar2 = Wardraft_CargoPlane_PlaneEvents.get_NowMs();
		dVar18 = (double)iVar2;
		if (this.clockInit == false) {
		LAB_02cd9dd8:
			this.smoothMs = dVar18;
			this.clockInit = true;
		}
		else {
			dVar20 = this.smoothMs;
			if ((System_Math_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if (250.0 < ABS(dVar18 - dVar20)) goto LAB_02cd9dd8;
			dVar20 = this.smoothMs;
			fVar5 = UnityEngine_Time.get_unscaledDeltaTime();
			dVar20 = dVar20 + (double)fVar5 * 1000.0;
			dVar18 = dVar20 + (dVar18 - dVar20) * 0.03;
			this.smoothMs = dVar18;
		}
		fVar5 = (float)((dVar18 - (double)this.startMs) / 1000.0);
		if (fVar5 <= 0.0) {
			fVar5 = 0.0;
		}
		if (40.0 < fVar5) {
			this.active = false;
			return;
		}
		if (__this_00 == null) goto LAB_02cda3a0;
		fVar19 = __this_00.gravity;
		fVar21 = __this_00.terminalSpeed;
		fVar7 = Wardraft_CargoPlane_SkyDive.get_FlightSpeedNow(__this_00);
		if (this.simT + 0.008333334 <= fVar5) {
			iVar2 = 0x7d1;
			do {
				iVar2 = iVar2 + -1;
				if (iVar2 == 0) break;
				fVar24 = (this.drop).x;
				fVar23 = (this.drop).y;
				fVar22 = (this.drop).z;
				if ((Wardraft_CargoPlane_SkyDive_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				UVar25 = Wardraft_CargoPlane_SkyDive.FallStep(&this.vel,0.008333334,fVar19,fVar21,fVar7);
				fVar24 = fVar24 + UVar25.x;
				fVar23 = fVar23 + UVar25.y;
				UVar25.z = fVar22 + UVar25.z;
				fVar22 = this.simT + 0.008333334;
				(this.drop).x = fVar24;
				(this.drop).y = fVar23;
				(this.drop).z = UVar25.z;
				this.simT = fVar22;
				UVar25.y = fVar23;
				UVar25.x = fVar24;
				Wardraft_CargoPlane_RemoteDiver.Push(this,fVar22,UVar25,method_00);
			} while (this.simT + 0.008333334 <= fVar5);
		}
		fVar7 = this._RenderDelay_k__BackingField;
		if (this._RenderDelay_k__BackingField < 0.0) {
			fVar7 = 0.0;
		}
		if (this.head == null) goto LAB_02cda3a0;
		fVar19 = fVar5 - fVar7;
		if (fVar5 - fVar7 <= 0.0) {
			fVar19 = 0.0;
		}
		UVar25 = UnityEngine_Transform.get_position(this.head);
		UVar26 = Wardraft_CargoPlane_RemoteDiver.DropAt(this,fVar19,method_01);
		fVar19 = UVar25.z - UVar26.z;
		fVar23 = UVar25.x - UVar26.x;
		fVar21 = UVar25.y - UVar26.y;
		fVar7 = UnityEngine_Time.get_deltaTime();
		if (this.anchored == false) {
		LAB_02cd9fac:
			(this.anchor).x = fVar23;
			(this.anchor).y = fVar21;
			(this.anchor).z = fVar19;
			pUVar3 = UnityEngine_Vector3_TypeInfo.static_fields;
			fVar7 = (pUVar3.zeroVector).x;
			fVar19 = (pUVar3.zeroVector).y;
			fVar21 = (pUVar3.zeroVector).z;
			this.anchored = true;
			(this.anchorVel).x = fVar7;
			(this.anchorVel).y = fVar19;
			(this.anchorVel).z = fVar21;
		}
		else {
			fVar22 = (this.anchor).x;
			fVar10 = (this.anchor).y;
			fVar24 = (this.anchor).z;
			fVar13 = fVar23 - fVar22;
			fVar16 = fVar21 - fVar10;
			fVar17 = fVar19 - fVar24;
			if (36.0 < fVar13 * fVar13 + fVar16 * fVar16 + fVar17 * fVar17) goto LAB_02cd9fac;
			fVar13 = (this.anchorVel).x;
			fVar16 = (this.anchorVel).y;
			fVar17 = (this.anchorVel).z;
			if (fVar7 <= 0.0001) {
				fVar7 = 0.0001;
			}
			fVar22 = fVar22 + fVar7 * fVar13;
			fVar24 = fVar24 + fVar7 * fVar17;
			fVar10 = fVar10 + fVar7 * fVar16;
			fVar19 = fVar19 - fVar24;
			fVar23 = fVar23 - fVar22;
			fVar21 = fVar21 - fVar10;
			fVar6 = (float)func_0x05699b80(fVar7 / -0.6);
			fVar6 = 1.0 - fVar6;
			fVar7 = ((fVar6 * fVar6) / (2.0 - fVar6)) / fVar7;
			(this.anchor).x = fVar22 + fVar6 * fVar23;
			(this.anchor).y = fVar10 + fVar6 * fVar21;
			fVar13 = fVar13 + fVar7 * fVar23;
			fVar16 = fVar16 + fVar7 * fVar21;
			(this.anchor).z = fVar24 + fVar6 * fVar19;
			(this.anchorVel).x = fVar13;
			fVar17 = fVar17 + fVar7 * fVar19;
			fVar7 = fVar13 * fVar13 + fVar16 * fVar16 + fVar17 * fVar17;
			(this.anchorVel).y = fVar16;
			(this.anchorVel).z = fVar17;
			if (2025.0 < fVar7) {
				if ((System_Math_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				fVar7 = SQRT(fVar7);
				if (fVar7 <= 1e-05) {
					pUVar3 = UnityEngine_Vector3_TypeInfo.static_fields;
					fVar13 = (pUVar3.zeroVector).x;
					fVar16 = (pUVar3.zeroVector).y;
					fVar17 = (pUVar3.zeroVector).z;
				}
				else {
					fVar13 = fVar13 / fVar7;
					fVar16 = fVar16 / fVar7;
					fVar17 = fVar17 / fVar7;
				}
				(this.anchorVel).x = fVar13 * 45.0;
				(this.anchorVel).y = fVar16 * 45.0;
				(this.anchorVel).z = fVar17 * 45.0;
			}
		}
		uVar14 = (this.vel).x;
		uVar15 = (this.vel).y;
		fVar7 = (fVar5 - this.simT) / 0.008333334;
		uVar8 = (this.drop).x;
		uVar9 = (this.drop).y;
		uVar11 = (this.anchor).x;
		uVar12 = (this.anchor).y;
		fVar5 = fVar7 * 0.008333334;
		if (fVar7 < 0.0) {
			fVar5 = 0.0;
		}
		pUVar4 = this.head;
		fVar7 = ((float)uVar11 + (float)uVar8 + (float)uVar14 * fVar5) - UVar25.x;
		fVar19 = ((float)uVar12 + (float)uVar9 + (float)uVar15 * fVar5) - UVar25.y;
		fVar5 = ((this.drop).z + (this.vel).z * fVar5 + (this.anchor).z) - UVar25.z;
		(this._LastShift_k__BackingField).x = fVar7;
		(this._LastShift_k__BackingField).y = fVar19;
		(this._LastShift_k__BackingField).z = fVar5;
		if (pUVar4 != null) {
			UVar25 = UnityEngine_Transform.get_position(pUVar4);
			UVar26.z = fVar5 + UVar25.z;
			UVar26.x = fVar7 + UVar25.x;
			UVar26.y = fVar19 + UVar25.y;
			UnityEngine_Transform.set_position(pUVar4,UVar26);
			pUVar4 = this.leftHand;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Inequality(pUVar4,null);
			if (bVar1) {
				pUVar4 = this.leftHand;
				if (pUVar4 == null) goto LAB_02cda3a0;
				UVar25 = UnityEngine_Transform.get_position(pUVar4);
				value.y = fVar19 + UVar25.y;
				value.z = fVar5 + UVar25.z;
				value.x = fVar7 + UVar25.x;
				UnityEngine_Transform.set_position(pUVar4,value);
			}
			pUVar4 = this.rightHand;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Inequality(pUVar4,null);
			if (bVar1) {
				pUVar4 = this.rightHand;
				if (pUVar4 == null) goto LAB_02cda3a0;
				UVar25 = UnityEngine_Transform.get_position(pUVar4);
				value_00.y = fVar19 + UVar25.y;
				value_00.z = fVar5 + UVar25.z;
				value_00.x = fVar7 + UVar25.x;
				UnityEngine_Transform.set_position(pUVar4,value_00);
			}
			pUVar4 = this.head;
			(this.appliedShift).z = fVar5;
			this.applied = true;
			(this.appliedShift).x = fVar7;
			(this.appliedShift).y = fVar19;
			if (pUVar4 != null) {
				UVar25 = UnityEngine_Transform.get_position(pUVar4);
				(this.shownHead).x = UVar25.x;
				(this.shownHead).y = UVar25.y;
				(this.shownHead).z = UVar25.z;
				pUVar4 = this.leftHand;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar1 = UnityEngine_Object.op_Inequality(pUVar4,null);
				if (bVar1) {
					if (this.leftHand == null) goto LAB_02cda3a0;
					UVar25 = UnityEngine_Transform.get_position(this.leftHand);
					(this.shownLeft).x = UVar25.x;
					(this.shownLeft).y = UVar25.y;
					(this.shownLeft).z = UVar25.z;
				}
				pUVar4 = this.rightHand;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar1 = UnityEngine_Object.op_Inequality(pUVar4,null);
				if (bVar1) {
					if (this.rightHand == null) goto LAB_02cda3a0;
					UVar25 = UnityEngine_Transform.get_position(this.rightHand);
					(this.shownRight).x = UVar25.x;
					(this.shownRight).y = UVar25.y;
					(this.shownRight).z = UVar25.z;
				}
				return;
			}
		}
		LAB_02cda3a0:
		ThrowNullReferenceException();
	}

	public void .ctor()
	{
		System_Single_array *pSVar1;
		UnityEngine_Vector3_array *pUVar2;

		pSVar1 = func_0x02600adc(float___TypeInfo,0x100);
		this.histT = pSVar1;
		func_0x026009b8();
		pUVar2 = func_0x02600adc(UnityEngine_Vector3___TypeInfo,0x100);
		this.histD = pUVar2;
		func_0x026009b8();
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return;
	}
}

