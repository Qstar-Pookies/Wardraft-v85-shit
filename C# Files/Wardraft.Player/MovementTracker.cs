// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: Wardraft.Player
public sealed class MovementTracker // TypeDefIndex: 229
{
	// Fields
	private const int Cap = 512;
	private readonly double[] ts; // 0x10
	private readonly float[] xs; // 0x18
	private readonly float[] ys; // 0x20
	private readonly float[] zs; // 0x28
	private int head; // 0x30
	private int count; // 0x34
	private double graceUntil; // 0x38
	private double lastT; // 0x40
	private double lastMoveT; // 0x48
	private double lastUpdateT; // 0x50
	private double airSince; // 0x58
	private float airLowY; // 0x60
	private float airStartX; // 0x64
	private float airStartZ; // 0x68
	private float airSide; // 0x6C
	private float lastStallLen; // 0x70
	private double lastStallEnd; // 0x78
	private double hoverSince; // 0x80
	private double lastLiveT; // 0x88
	private float hoverY; // 0x90
	private bool landed; // 0x94
	private double speedSince; // 0x98
	private double speedSum; // 0xA0
	private int speedN; // 0xA8
	private readonly double[] tpTimes; // 0xB0
	private int tpCount; // 0xB8
	private float tpLargest; // 0xBC
	[CompilerGenerated]
	private float <LastValue>k__BackingField; // 0xC0

	// Properties
	public float LastValue { get; set; }
	public int TeleportEvents { get; }

	// Methods

	[CompilerGenerated]
	public float get_LastValue()
	{
		return this._LastValue_k__BackingField;
	}

	[CompilerGenerated]
	private void set_LastValue(float value)
	{
		this._LastValue_k__BackingField = value;
		return;
	}

	public int get_TeleportEvents()
	{
		return this.tpCount;
	}

	public void .ctor(double now)
	{
		System_Double_array *pSVar1;
		System_Single_array *pSVar2;
		double dVar3;

		pSVar1 = func_0x02600adc(double___TypeInfo,0x200);
		this.ts = pSVar1;
		func_0x026009b8();
		pSVar2 = func_0x02600adc(float___TypeInfo,0x200);
		this.xs = pSVar2;
		func_0x026009b8();
		pSVar2 = func_0x02600adc(float___TypeInfo,0x200);
		this.ys = pSVar2;
		func_0x026009b8();
		pSVar2 = func_0x02600adc(float___TypeInfo,0x200);
		this.zs = pSVar2;
		func_0x026009b8();
		this.airSince = -1.0;
		this.lastLiveT = NAN;
		this.lastUpdateT = NAN;
		this.lastMoveT = NAN;
		this.lastT = NAN;
		this.graceUntil = -1.79769313486232e+308;
		this.hoverSince = -1.0;
		this.lastStallEnd = -1.79769313486232e+308;
		this.speedSince = -1.0;
		pSVar1 = func_0x02600adc(double___TypeInfo,8);
		this.tpTimes = pSVar1;
		func_0x026009b8();
		System_Object.ctor(this);
		this.head = 0;
		this.count = 0;
		dVar3 = this.graceUntil;
		if ((System_Math_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		dVar3 = System_Math.Max(dVar3,now + 6.0);
		this.graceUntil = dVar3;
		this.lastMoveT = NAN;
		this.lastT = NAN;
		this.airSince = -1.0;
		this.lastUpdateT = NAN;
		this.speedSum = 0.0;
		this.speedSince = -1.0;
		this.airSide = 0.0;
		this.speedN = 0;
		this.lastLiveT = NAN;
		this.hoverSince = -1.0;
		return;
	}

	public void Excuse(double now, float graceSeconds = 4, bool placed = False)
	{
		double dVar1;

		if (placed) {
			this.landed = false;
		}
		this.head = 0;
		this.count = 0;
		dVar1 = this.graceUntil;
		if ((System_Math_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		dVar1 = System_Math.Max(dVar1,(double)graceSeconds + now);
		this.graceUntil = dVar1;
		this.lastMoveT = NAN;
		this.lastT = NAN;
		this.airSince = -1.0;
		this.lastUpdateT = NAN;
		this.speedSum = 0.0;
		this.speedSince = -1.0;
		this.airSide = 0.0;
		this.speedN = 0;
		this.lastLiveT = NAN;
		this.hoverSince = -1.0;
		return;
	}

	private void Restart(double now, float grace)
	{
		MethodInfo *extraout_x1;
		double dVar1;

		this.head = 0;
		this.count = 0;
		dVar1 = this.graceUntil;
		if ((System_Math_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(System_Math_TypeInfo,method);
		}
		dVar1 = System_Math.Max(dVar1,(double)grace + now);
		this.graceUntil = dVar1;
		this.lastMoveT = NAN;
		this.lastT = NAN;
		this.airSince = -1.0;
		this.lastUpdateT = NAN;
		this.speedSum = 0.0;
		this.speedSince = -1.0;
		this.airSide = 0.0;
		this.speedN = 0;
		this.lastLiveT = NAN;
		this.hoverSince = -1.0;
		return;
	}

	public MoveKind Step(double t, float x, float y, float z, bool nearSurface)
	{
		bool bVar1;
		int iVar2;
		bool bVar3;
		uint uVar4;
		uint uVar5;
		bool bVar6;
		MethodInfo *pMVar7;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *method_00;
		MethodInfo *method_01;
		MethodInfo *method_02;
		MethodInfo *method_03;
		MethodInfo *method_04;
		System_Double_array *pSVar8;
		System_Single_array *pSVar9;
		System_Single_array *pSVar10;
		uint uVar11;
		int iVar12;
		float fVar13;
		float fVar14;
		double dVar15;
		double dVar16;
		double dVar17;
		float fVar18;

		pMVar7 = (ulong)nearSurface;
		method_04 = 0x0;
		dVar15 = this.lastT;
		if (((ulong)ABS(dVar15) < 0x7ff0000000000001) && ((t < dVar15 || (0.5 < t - dVar15)))) {
			Wardraft_Player_MovementTracker.Restart(this,t,0.0,pMVar7);
			pMVar7 = extraout_x1_00;
		}
		iVar12 = this.count;
		bVar1 = t < this.graceUntil;
		bVar3 = 0 < iVar12 && bVar1;
		if (iVar12 < 1) {
			this.lastMoveT = t;
		}
		else {
			iVar12 = iVar12 + this.head;
			uVar4 = iVar12 - 1;
			uVar11 = iVar12 + 0x1fe;
			if (-1 < (int)uVar4) {
				uVar11 = uVar4;
			}
			fVar13 = Wardraft_Player_MovementTracker.Dist(this,x,y,z,uVar4 - (uVar11 & 0xfffffe00),method_04);
			bVar6 = 0.002 < fVar13 && bVar3;
			pMVar7 = extraout_x1_01;
			if (fVar13 <= 0.002) {
				fVar13 = 0.0;
				goto LAB_02ba0670;
			}
			bVar1 = bVar3;
			if (((ulong)ABS(this.lastMoveT) < 0x7ff0000000000001) && (bVar1 = bVar6, 0.5 <= t - this.lastMoveT)) {
				this.airSince = -1.0;
			}
			this.lastMoveT = t;
			if ((ulong)ABS(this.lastUpdateT) < 0x7ff0000000000001) {
				fVar13 = (float)(t - this.lastUpdateT);
				this.lastUpdateT = t;
				if ((0.05 < fVar13) && ((this.lastStallLen <= fVar13 || (1.2000000476837158 < t - this.lastStallEnd)))) {
					this.lastStallLen = fVar13;
					this.lastStallEnd = t;
				}
				goto LAB_02ba0670;
			}
		}
		fVar13 = 0.0;
		this.lastUpdateT = t;
		LAB_02ba0670:
		Wardraft_Player_MovementTracker.Push(this,t,x,y,z,pMVar7);
		this.lastT = t;
		bVar3 = this.landed;
		if (nearSurface) {
			this.landed = true;
		}
		if (bVar1) {
			this.airSince = -1.0;
			this.speedSince = -1.0;
			this.hoverSince = -1.0;
			return 0;
		}
		if (this.count + -2 < 0) {
			fVar18 = 0.0;
			uVar11 = 0xffffffff;
		}
		else {
			iVar12 = this.count + -1;
			uVar11 = 0xffffffff;
			fVar18 = 0.0;
			do {
				pSVar8 = this.ts;
				iVar2 = iVar12 + this.head;
				uVar5 = iVar2 - 1;
				uVar4 = iVar2 + 0x1fe;
				if (-1 < (int)uVar5) {
					uVar4 = uVar5;
				}
				if (pSVar8 == null) goto LAB_02ba0ca8;
				uVar5 = uVar5 - (uVar4 & 0xfffffe00);
				if ((uint)pSVar8.Length <= uVar5) goto LAB_02ba0ca4;
				if (0.30000001192092896 < t - pSVar8[(int)uVar5]) break;
				fVar14 = Wardraft_Player_MovementTracker.Dist(this,x,y,z,uVar5,method_04);
				iVar12 = iVar12 + -1;
				if (fVar14 <= fVar18) {
					fVar14 = fVar18;
					uVar5 = uVar11;
				}
				uVar11 = uVar5;
				fVar18 = fVar14;
			} while (0 < iVar12);
		}
		if (t - this.lastStallEnd <= 1.2000000476837158) {
			fVar14 = this.lastStallLen;
			if ((System_Math_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			fVar13 = System_Math.Max(fVar13,fVar14);
		}
		if ((System_Math_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		fVar13 = System_Math.Max(20.0,(fVar13 + 0.3) * 25.0 + 5.0);
		if (((int)uVar11 < 0) || (fVar18 <= fVar13)) {
			if (-1 < this.count + -2) {
				pSVar8 = this.ts;
				if (pSVar8 == null) {
		LAB_02ba0ca8:
					ThrowNullReferenceException();
				}
				iVar12 = this.count + -1;
				do {
					iVar2 = this.head + iVar12;
					uVar4 = iVar2 - 1;
					uVar11 = iVar2 + 0x1fe;
					if (-1 < (int)uVar4) {
						uVar11 = uVar4;
					}
					uVar4 = uVar4 - (uVar11 & 0xfffffe00);
					if ((uint)pSVar8.Length <= uVar4) goto LAB_02ba0ca4;
					if (1.0 <= t - pSVar8[(int)uVar4]) {
						if (-1 < (int)uVar4) {
							pSVar9 = this.xs;
							if (pSVar9 == null) goto LAB_02ba0ca8;
							if ((uint)pSVar9.Length <= uVar4) goto LAB_02ba0ca4;
							pSVar10 = this.zs;
							if (pSVar10 == null) goto LAB_02ba0ca8;
							if ((uint)pSVar10.Length <= uVar4) goto LAB_02ba0ca4;
							dVar15 = pSVar8[uVar4];
							fVar18 = x - pSVar9[uVar4];
							fVar13 = z - pSVar10[uVar4];
							if ((System_Math_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							dVar15 = SQRT((double)(fVar18 * fVar18 + fVar13 * fVar13)) / (t - dVar15);
							if (dVar15 <= 25.0) {
								this.speedSince = -1.0;
							}
							else {
								dVar16 = this.speedSince;
								if (0.0 <= dVar16) {
									dVar17 = this.speedSum;
									iVar12 = this.speedN;
								}
								else {
									iVar12 = 0;
									dVar17 = 0.0;
									this.speedSince = t;
									dVar16 = t;
								}
								dVar15 = dVar15 + dVar17;
								this.speedSum = dVar15;
								this.speedN = iVar12 + 1;
								if (3.0 <= t - dVar16) {
									this.speedSince = -1.0;
									this._LastValue_k__BackingField = (float)(dVar15 / (double)(iVar12 + 1));
									return 2;
								}
							}
							if (this.ys == null) goto LAB_02ba0ca8;
							if ((uint)this.ys.Length <= uVar4) goto LAB_02ba0ca4;
							if ((System_Math_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							if (this.ts == null) goto LAB_02ba0ca8;
							if ((uint)this.ts.Length <= uVar4) {
		LAB_02ba0ca4:
								ThrowIndexOutOfRangeException();
							}
						}
						break;
					}
					iVar12 = iVar12 + -1;
				} while (0 < iVar12);
			}
			this.hoverSince = -1.0;
			if (nearSurface) {
				this.airSince = -1.0;
			}
			else if (0.0 <= this.airSince) {
				fVar13 = z - this.airStartZ;
				fVar18 = x - this.airStartX;
				if ((System_Math_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				fVar18 = SQRT(fVar18 * fVar18 + fVar13 * fVar13);
				fVar13 = this.airSide;
				if (this.airSide < fVar18) {
					this.airSide = fVar18;
					fVar13 = fVar18;
				}
				fVar18 = this.airLowY;
				if (y < this.airLowY) {
					this.airLowY = y;
					fVar18 = y;
				}
				dVar15 = t - this.airSince;
				if ((9.0 <= dVar15) && ((25.0 <= fVar13 || (6.0 <= y - fVar18)))) {
					this._LastValue_k__BackingField = (float)dVar15;
					this.airSince = -1.0;
					return 1;
				}
			}
			else {
				this.airSince = t;
				this.airLowY = y;
				this.airStartX = x;
				this.airStartZ = z;
				this.airSide = 0.0;
			}
		}
		else {
			if (bVar3 == false) {
				this.landed = false;
				Wardraft_Player_MovementTracker.Restart(this,t,0.0,method_00);
				Wardraft_Player_MovementTracker.Push(this,t,x,y,z,method_03);
				this.lastT = t;
				this.lastMoveT = t;
				this.lastUpdateT = t;
				return 0;
			}
			Wardraft_Player_MovementTracker.RecordTeleport(this,t,fVar18,method_00);
			Wardraft_Player_MovementTracker.Restart(this,t,0.0,method_01);
			Wardraft_Player_MovementTracker.Push(this,t,x,y,z,method_02);
			this.lastT = t;
			this.lastMoveT = t;
			this.lastUpdateT = t;
			if (1 < this.tpCount) {
				this._LastValue_k__BackingField = this.tpLargest;
				return 3;
			}
		}
		return 0;
	}

	public MoveKind Step(double t, float x, float y, float z, bool nearSurface, float heightAboveGround, bool liveMark, bool updated = False)
	{
		int iVar1;
		bool bVar2;
		uint uVar3;
		uint uVar4;
		bool bVar5;
		bool bVar6;
		int iVar7;
		MethodInfo *pMVar8;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *method_00;
		MethodInfo *method_01;
		MethodInfo *method_02;
		MethodInfo *method_03;
		MethodInfo *method_04;
		System_Double_array *pSVar9;
		byte bVar10;
		System_Single_array *pSVar11;
		System_Single_array *pSVar12;
		uint uVar13;
		float fVar14;
		float fVar15;
		double dVar16;
		double dVar17;
		double dVar18;
		float fVar19;

		method_04 = (ulong)liveMark;
		pMVar8 = (ulong)nearSurface;
		dVar16 = this.lastT;
		if (((ulong)ABS(dVar16) < 0x7ff0000000000001) && ((t < dVar16 || (0.5 < t - dVar16)))) {
			Wardraft_Player_MovementTracker.Restart(this,t,0.0,pMVar8);
			pMVar8 = extraout_x1_00;
		}
		iVar7 = this.count;
		bVar6 = t < this.graceUntil;
		bVar2 = 0 < iVar7 && bVar6;
		if (iVar7 < 1) {
			this.lastMoveT = t;
		LAB_02ba0668:
			fVar14 = 0.0;
			this.lastUpdateT = t;
		}
		else {
			iVar7 = iVar7 + this.head;
			uVar3 = iVar7 - 1;
			uVar13 = iVar7 + 0x1fe;
			if (-1 < (int)uVar3) {
				uVar13 = uVar3;
			}
			fVar14 = Wardraft_Player_MovementTracker.Dist(this,x,y,z,uVar3 - (uVar13 & 0xfffffe00),method_04);
			bVar5 = 0.002 < fVar14 && bVar2;
			pMVar8 = extraout_x1_01;
			if (fVar14 <= 0.002) {
				fVar14 = 0.0;
				if (updated) goto LAB_02ba0640;
			}
			else {
				bVar6 = bVar2;
				if (((ulong)ABS(this.lastMoveT) < 0x7ff0000000000001) && (bVar6 = bVar5, 0.5 <= t - this.lastMoveT)) {
					this.airSince = -1.0;
				}
				this.lastMoveT = t;
		LAB_02ba0640:
				if (0x7ff0000000000000 < (ulong)ABS(this.lastUpdateT)) goto LAB_02ba0668;
				fVar14 = (float)(t - this.lastUpdateT);
				this.lastUpdateT = t;
				if ((0.05 < fVar14) && ((this.lastStallLen <= fVar14 || (1.2000000476837158 < t - this.lastStallEnd)))) {
					this.lastStallLen = fVar14;
					this.lastStallEnd = t;
				}
			}
		}
		Wardraft_Player_MovementTracker.Push(this,t,x,y,z,pMVar8);
		this.lastT = t;
		if (liveMark) {
			this.lastLiveT = t;
		}
		bVar2 = this.landed;
		if (nearSurface) {
			this.landed = true;
		}
		if (bVar6) {
			this.airSince = -1.0;
			this.speedSince = -1.0;
			this.hoverSince = -1.0;
			return 0;
		}
		if (this.count + -2 < 0) {
			fVar19 = 0.0;
			uVar13 = 0xffffffff;
		}
		else {
			iVar7 = this.count + -1;
			uVar13 = 0xffffffff;
			fVar19 = 0.0;
			do {
				pSVar9 = this.ts;
				iVar1 = iVar7 + this.head;
				uVar4 = iVar1 - 1;
				uVar3 = iVar1 + 0x1fe;
				if (-1 < (int)uVar4) {
					uVar3 = uVar4;
				}
				if (pSVar9 == null) goto LAB_02ba0ca8;
				uVar4 = uVar4 - (uVar3 & 0xfffffe00);
				if ((uint)pSVar9.Length <= uVar4) goto LAB_02ba0ca4;
				if (0.30000001192092896 < t - pSVar9[(int)uVar4]) break;
				fVar15 = Wardraft_Player_MovementTracker.Dist(this,x,y,z,uVar4,method_04);
				iVar7 = iVar7 + -1;
				if (fVar15 <= fVar19) {
					fVar15 = fVar19;
					uVar4 = uVar13;
				}
				uVar13 = uVar4;
				fVar19 = fVar15;
			} while (0 < iVar7);
		}
		if (t - this.lastStallEnd <= 1.2000000476837158) {
			fVar15 = this.lastStallLen;
			if ((System_Math_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			fVar14 = System_Math.Max(fVar14,fVar15);
		}
		if ((System_Math_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		fVar14 = System_Math.Max(20.0,(fVar14 + 0.3) * 25.0 + 5.0);
		if ((-1 < (int)uVar13) && (fVar14 < fVar19)) {
			if (bVar2 == false) {
				this.landed = false;
				Wardraft_Player_MovementTracker.Restart(this,t,0.0,method_00);
				Wardraft_Player_MovementTracker.Push(this,t,x,y,z,method_03);
				this.lastT = t;
				this.lastMoveT = t;
				this.lastUpdateT = t;
				return 0;
			}
			Wardraft_Player_MovementTracker.RecordTeleport(this,t,fVar19,method_00);
			Wardraft_Player_MovementTracker.Restart(this,t,0.0,method_01);
			Wardraft_Player_MovementTracker.Push(this,t,x,y,z,method_02);
			this.lastT = t;
			this.lastMoveT = t;
			this.lastUpdateT = t;
			if (this.tpCount < 2) {
				return 0;
			}
			fVar14 = this.tpLargest;
			iVar7 = 3;
			goto LAB_02ba0c38;
		}
		if (-1 < this.count + -2) {
			pSVar9 = this.ts;
			if (pSVar9 == null) {
		LAB_02ba0ca8:
				ThrowNullReferenceException();
			}
			iVar7 = this.count + -1;
			do {
				iVar1 = this.head + iVar7;
				uVar3 = iVar1 - 1;
				uVar13 = iVar1 + 0x1fe;
				if (-1 < (int)uVar3) {
					uVar13 = uVar3;
				}
				uVar3 = uVar3 - (uVar13 & 0xfffffe00);
				if ((uint)pSVar9.Length <= uVar3) goto LAB_02ba0ca4;
				if (1.0 <= t - pSVar9[(int)uVar3]) {
					if (-1 < (int)uVar3) {
						pSVar11 = this.xs;
						if (pSVar11 == null) goto LAB_02ba0ca8;
						if ((uint)pSVar11.Length <= uVar3) goto LAB_02ba0ca4;
						pSVar12 = this.zs;
						if (pSVar12 == null) goto LAB_02ba0ca8;
						if ((uint)pSVar12.Length <= uVar3) goto LAB_02ba0ca4;
						dVar16 = pSVar9[uVar3];
						fVar19 = x - pSVar11[uVar3];
						fVar14 = z - pSVar12[uVar3];
						if ((System_Math_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						dVar16 = SQRT((double)(fVar19 * fVar19 + fVar14 * fVar14)) / (t - dVar16);
						if (dVar16 <= 25.0) {
							this.speedSince = -1.0;
						}
						else {
							dVar17 = this.speedSince;
							if (0.0 <= dVar17) {
								dVar18 = this.speedSum;
								iVar7 = this.speedN;
							}
							else {
								iVar7 = 0;
								dVar18 = 0.0;
								this.speedSince = t;
								dVar17 = t;
							}
							dVar16 = dVar16 + dVar18;
							this.speedSum = dVar16;
							this.speedN = iVar7 + 1;
							if (3.0 <= t - dVar17) {
								this.speedSince = -1.0;
								this._LastValue_k__BackingField = (float)(dVar16 / (double)(iVar7 + 1));
								return 2;
							}
						}
						pSVar11 = this.ys;
						if (pSVar11 == null) goto LAB_02ba0ca8;
						if ((uint)pSVar11.Length <= uVar3) goto LAB_02ba0ca4;
						fVar14 = pSVar11[uVar3];
						if ((System_Math_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pSVar9 = this.ts;
						if (pSVar9 == null) goto LAB_02ba0ca8;
						if ((uint)pSVar9.Length <= uVar3) {
		LAB_02ba0ca4:
							ThrowIndexOutOfRangeException();
						}
						bVar6 = (double)ABS(y - fVar14) <= (t - pSVar9[uVar3]) * 0.5;
						goto joined_r0x02ba0acc;
					}
					break;
				}
				iVar7 = iVar7 + -1;
			} while (0 < iVar7);
		}
		bVar6 = false;
		joined_r0x02ba0acc:
		if (nearSurface) {
			bVar10 = 0;
		}
		else {
			bVar10 = this.landed;
		}
		if ((((heightAboveGround < 4.0) || ((bVar10 & bVar6) == 0)) || (0x7ff0000000000000 < (ulong)ABS(this.lastLiveT))) || (2.5 < t - this.lastLiveT)) {
			bVar6 = false;
			this.hoverSince = -1.0;
		}
		else {
			if (0.0 <= this.hoverSince) {
				fVar14 = this.hoverY;
				if ((System_Math_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if (ABS(y - fVar14) <= 3.0) {
					if (15.0 <= t - this.hoverSince) {
						bVar6 = true;
					}
					else {
						bVar6 = false;
					}
					goto LAB_02ba0b14;
				}
			}
			bVar6 = false;
			this.hoverSince = t;
			this.hoverY = y;
		}
		LAB_02ba0b14:
		if (nearSurface) {
			this.airSince = -1.0;
		}
		else if (0.0 <= this.airSince) {
			fVar14 = z - this.airStartZ;
			fVar19 = x - this.airStartX;
			if ((System_Math_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			fVar19 = SQRT(fVar19 * fVar19 + fVar14 * fVar14);
			fVar14 = this.airSide;
			if (this.airSide < fVar19) {
				this.airSide = fVar19;
				fVar14 = fVar19;
			}
			fVar19 = this.airLowY;
			if (y < this.airLowY) {
				this.airLowY = y;
				fVar19 = y;
			}
			dVar16 = t - this.airSince;
			if ((9.0 <= dVar16) && ((25.0 <= fVar14 || (6.0 <= y - fVar19)))) {
				this._LastValue_k__BackingField = (float)dVar16;
				this.airSince = -1.0;
				return 1;
			}
		}
		else {
			this.airSince = t;
			this.airLowY = y;
			this.airStartX = x;
			this.airStartZ = z;
			this.airSide = 0.0;
		}
		if (!bVar6) {
			return 0;
		}
		dVar16 = this.hoverSince;
		this.hoverSince = -1.0;
		iVar7 = 4;
		fVar14 = (float)(t - dVar16);
		LAB_02ba0c38:
		this._LastValue_k__BackingField = fVar14;
		return iVar7;
	}

	private void RecordTeleport(double t, float jump)
	{
		long lVar1;
		int iVar2;
		System_Double_array *sourceArray;
		uint uVar3;
		ulong uVar4;
		ulong uVar5;

		iVar2 = this.tpCount;
		sourceArray = this.tpTimes;
		if (iVar2 < 1) {
			uVar3 = 0;
			this.tpCount = 0;
			if (sourceArray == null) goto LAB_02ba0ff8;
		}
		else {
			if (sourceArray == null) goto LAB_02ba0ff8;
			uVar5 = sourceArray.Length;
			uVar4 = 0;
			uVar3 = 0;
			do {
				if ((uVar5 & 0xffffffff) <= uVar4) goto LAB_02ba0ff4;
				if (t - sourceArray[uVar4] <= 120.0) {
					if ((uint)uVar5 <= uVar3) goto LAB_02ba0ff4;
					lVar1 = (long)(int)uVar3;
					uVar3 = uVar3 + 1;
					sourceArray[lVar1] = sourceArray[uVar4];
				}
				uVar4 = uVar4 + 1;
			} while ((long)uVar4 < (long)iVar2);
			this.tpCount = uVar3;
		}
		if (uVar3 == (uint)sourceArray.Length) {
			System_Array.Copy(sourceArray,1,sourceArray,0,uVar3 - 1);
			sourceArray = this.tpTimes;
			if (sourceArray == null) {
		LAB_02ba0ff8:
				ThrowNullReferenceException();
			}
			uVar3 = this.tpCount - 1;
		}
		else {
			this.tpCount = uVar3 + 1;
		}
		if (uVar3 < (uint)sourceArray.Length) {
			sourceArray[(int)uVar3] = t;
			if (this.tpLargest < jump) {
				this.tpLargest = jump;
			}
			return;
		}
		LAB_02ba0ff4:
		ThrowIndexOutOfRangeException();
	}

	private bool TeleportConfirmed(double t)
	{
		return 1 < this.tpCount;
	}

	private void Push(double t, float x, float y, float z)
	{
		uint uVar1;
		uint uVar2;
		uint uVar3;
		System_Double_array *pSVar4;
		int iVar5;
		int iVar6;
		System_Single_array *pSVar7;

		uVar3 = this.head;
		iVar5 = this.count;
		if (iVar5 == 0x200) {
			uVar1 = uVar3 + 0x200;
			if (-1 < (int)(uVar3 + 1)) {
				uVar1 = uVar3 + 1;
			}
			uVar3 = (uVar3 + 1) - (uVar1 & 0xfffffe00);
			this.head = uVar3;
			iVar6 = uVar3 + 0x1ff;
			iVar5 = 0x200;
		}
		else {
			iVar6 = iVar5 + uVar3;
			iVar5 = iVar5 + 1;
			this.count = iVar5;
		}
		pSVar4 = this.ts;
		if (pSVar4 == null) {
		LAB_02ba0ef0:
			ThrowNullReferenceException();
		}
		uVar1 = (uint)pSVar4.Length;
		uVar2 = iVar6 % 0x200;
		if (uVar2 < uVar1) {
			pSVar4[(int)uVar2] = t;
			pSVar7 = this.xs;
			if (pSVar7 == null) goto LAB_02ba0ef0;
			if (uVar2 < (uint)pSVar7.Length) {
				pSVar7[(int)uVar2] = x;
				pSVar7 = this.ys;
				if (pSVar7 == null) goto LAB_02ba0ef0;
				if (uVar2 < (uint)pSVar7.Length) {
					pSVar7[(int)uVar2] = y;
					pSVar7 = this.zs;
					if (pSVar7 == null) goto LAB_02ba0ef0;
					if (uVar2 < (uint)pSVar7.Length) {
						pSVar7[(int)uVar2] = z;
						if (2 < iVar5) {
							iVar5 = iVar5 + 1;
							do {
								if (uVar1 <= uVar3) goto LAB_02ba0eec;
								if (t - pSVar4[(int)uVar3] <= 2.0) {
									return;
								}
								uVar2 = uVar3 + 0x200;
								if (-1 < (int)(uVar3 + 1)) {
									uVar2 = uVar3 + 1;
								}
								iVar6 = iVar5 + -2;
								iVar5 = iVar5 + -1;
								uVar3 = (uVar3 + 1) - (uVar2 & 0xfffffe00);
								this.head = uVar3;
								this.count = iVar6;
							} while (3 < iVar5);
						}
						return;
					}
				}
			}
		}
		LAB_02ba0eec:
		ThrowIndexOutOfRangeException();
	}

	private int Index(int i)
	{
		return (this.head + i) % 0x200;
	}

	private float Dist(float x, float y, float z, int k)
	{
		System_Single_array *pSVar1;
		System_Single_array *pSVar2;
		System_Single_array *pSVar3;
		float fVar4;
		float fVar5;
		float fVar6;

		pSVar1 = this.xs;
		if (pSVar1 != null) {
			if ((uint)k < (uint)pSVar1.Length) {
				pSVar2 = this.ys;
				if (pSVar2 == null) goto LAB_02ba0db8;
				if ((uint)k < (uint)pSVar2.Length) {
					pSVar3 = this.zs;
					if (pSVar3 == null) goto LAB_02ba0db8;
					if ((uint)k < (uint)pSVar3.Length) {
						fVar5 = x - pSVar1[k];
						fVar6 = y - pSVar2[k];
						fVar4 = z - pSVar3[k];
						if ((System_Math_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						return SQRT(fVar5 * fVar5 + fVar6 * fVar6 + fVar4 * fVar4);
					}
				}
			}
			ThrowIndexOutOfRangeException();
		}
		LAB_02ba0db8:
		ThrowNullReferenceException();
	}
}

