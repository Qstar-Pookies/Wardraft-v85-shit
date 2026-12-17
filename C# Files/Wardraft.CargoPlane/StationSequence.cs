// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: Wardraft.CargoPlane
public sealed class StationSequence // TypeDefIndex: 347
{
	// Fields
	public const float DeploySeconds = 1.4;
	public const float CollapseSeconds = 0.85;
	public const float UiRetractSeconds = 0.38;
	public const float GunOutAt = 0.06;
	public const float GunOutSeconds = 0.46;
	public const float RingsOutAt = 0.28;
	public const float RingsOutSeconds = 0.47;
	public const float ConeOutAt = 0.45;
	public const float ConeOutSeconds = 0.4;
	public const float PowerAt = 0;
	public const float ConeAt = 0;
	public const float RingsAt = 0.02;
	public const float GunAt = 0.08;
	public const float Panel0At = 0.4;
	public const float PanelStep = 0.09;
	public const float StatsAt = 0.72;
	public const float RowAt = 0.84;
	public const float PanelSeconds = 0.26;
	public const float RowSeconds = 0.45;
	public const float StatsSeconds = 0.28;
	[CompilerGenerated]
	private StationPhase <Phase>k__BackingField; // 0x10
	[CompilerGenerated]
	private float <T>k__BackingField; // 0x14
	[CompilerGenerated]
	private float <DeployTime>k__BackingField; // 0x18
	[CompilerGenerated]
	private float <CollapseFrom>k__BackingField; // 0x1C
	[CompilerGenerated]
	private float <CollapseT>k__BackingField; // 0x20
	[CompilerGenerated]
	private string <LastCloseWhy>k__BackingField; // 0x28
	[CompilerGenerated]
	private int <Opens>k__BackingField; // 0x30
	[CompilerGenerated]
	private int <Closes>k__BackingField; // 0x34
	[CompilerGenerated]
	private Action<StationPhase> Changed; // 0x38
	private float outScale; // 0x40
	public float OpenHoldSeconds; // 0x44
	private float hold; // 0x48
	public const float UiPartSeconds = 0.3;
	public const float UiStagger = 0.025;

	// Properties
	public StationPhase Phase { get; set; }
	public float T { get; set; }
	public float DeployTime { get; set; }
	public float Deploy01 { get; }
	public float CollapseFrom { get; set; }
	public float CollapseT { get; set; }
	public float GunOut { get; }
	public float RingsOut { get; }
	public float ConeOut { get; }
	public string LastCloseWhy { get; set; }
	public int Opens { get; set; }
	public int Closes { get; set; }
	public float HoldLeft { get; }

	// Methods

	public static float PanelAt(int k)
	{
		return (float)k * 0.09 + 0.4;
	}

	[CompilerGenerated]
	public StationPhase get_Phase()
	{
		return this._Phase_k__BackingField;
	}

	[CompilerGenerated]
	private void set_Phase(StationPhase value)
	{
		this._Phase_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public float get_T()
	{
		return this._T_k__BackingField;
	}

	[CompilerGenerated]
	private void set_T(float value)
	{
		this._T_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public float get_DeployTime()
	{
		return this._DeployTime_k__BackingField;
	}

	[CompilerGenerated]
	private void set_DeployTime(float value)
	{
		this._DeployTime_k__BackingField = value;
		return;
	}

	public float get_Deploy01()
	{
		return this._DeployTime_k__BackingField / 1.4;
	}

	[CompilerGenerated]
	public float get_CollapseFrom()
	{
		return this._CollapseFrom_k__BackingField;
	}

	[CompilerGenerated]
	private void set_CollapseFrom(float value)
	{
		this._CollapseFrom_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public float get_CollapseT()
	{
		return this._CollapseT_k__BackingField;
	}

	[CompilerGenerated]
	private void set_CollapseT(float value)
	{
		this._CollapseT_k__BackingField = value;
		return;
	}

	public float get_GunOut()
	{
		float fVar1;
		float fVar2;

		fVar1 = 1.0;
		if (this._Phase_k__BackingField == 3) {
			fVar1 = 1.0;
			fVar2 = (this._CollapseT_k__BackingField + -0.06) / 0.46;
			if ((0.0 < fVar2) && (fVar1 = 0.0, fVar2 < 1.0)) {
				fVar1 = 1.0 - fVar2 * fVar2 * (3.0 - (fVar2 + fVar2));
			}
			fVar1 = fVar1 * this.outScale;
		}
		return fVar1;
	}

	public float get_RingsOut()
	{
		float fVar1;
		float fVar2;

		fVar1 = 1.0;
		if (this._Phase_k__BackingField == 3) {
			fVar1 = 1.0;
			fVar2 = (this._CollapseT_k__BackingField + -0.28) / 0.47;
			if ((0.0 < fVar2) && (fVar1 = 0.0, fVar2 < 1.0)) {
				fVar1 = 1.0 - fVar2 * fVar2 * (3.0 - (fVar2 + fVar2));
			}
			fVar1 = fVar1 * this.outScale;
		}
		return fVar1;
	}

	public float get_ConeOut()
	{
		float fVar1;
		float fVar2;

		fVar1 = 1.0;
		if (this._Phase_k__BackingField == 3) {
			fVar1 = 1.0;
			fVar2 = (this._CollapseT_k__BackingField + -0.45) / 0.4;
			if ((0.0 < fVar2) && (fVar1 = 0.0, fVar2 < 1.0)) {
				fVar1 = 1.0 - fVar2 * fVar2 * (3.0 - (fVar2 + fVar2));
			}
			fVar1 = fVar1 * this.outScale;
		}
		return fVar1;
	}

	[CompilerGenerated]
	public string get_LastCloseWhy()
	{
		return this._LastCloseWhy_k__BackingField;
	}

	[CompilerGenerated]
	private void set_LastCloseWhy(string value)
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		System_String_o **ppSVar4;

		ppSVar4 = &this._LastCloseWhy_k__BackingField;
		*ppSVar4 = value;
		if (iRam0000000006032b30 != 0) {
			puVar1 = (ulong *)(((ulong)ppSVar4 >> 0x12 & 0x7fff) * 8 + 0x5e66b08);
			do {
				cVar2 = '\x01';
				bVar3 = (bool)ExclusiveMonitorPass(puVar1,0x10);
				if (bVar3) {
					*puVar1 = *puVar1 | 1L << ((ulong)ppSVar4 >> 0xc & 0x3f);
					cVar2 = ExclusiveMonitorsStatus();
				}
			} while (cVar2 != '\0');
		}
		return;
	}

	[CompilerGenerated]
	public int get_Opens()
	{
		return this._Opens_k__BackingField;
	}

	[CompilerGenerated]
	private void set_Opens(int value)
	{
		this._Opens_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public int get_Closes()
	{
		return this._Closes_k__BackingField;
	}

	[CompilerGenerated]
	private void set_Closes(int value)
	{
		this._Closes_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public void add_Changed(Action<StationPhase> value)
	{
		System_Action_StationPhase__c *pSVar1;
		bool bVar2;
		System_Delegate_o *pSVar3;
		long lVar4;
		System_Action_StationPhase__o *pSVar5;
		System_Action_StationPhase__o *a;

		a = this.Changed;
		do {
			pSVar3 = System_Delegate.Combine(a,value);
			pSVar1 = System_Action<StationPhase>_TypeInfo;
			if (pSVar3 == null) {
				lVar4 = 0;
			}
			else {
				lVar4 = func_0x02600b70(pSVar3,System_Action<StationPhase>_TypeInfo);
				if (lVar4 == 0) {
					ThrowInvalidCastException(pSVar3,pSVar1);
				}
			}
			pSVar5 = func_0x025c3720(&this.Changed,lVar4,a);
			bVar2 = a != pSVar5;
			a = pSVar5;
		} while (bVar2);
		return;
	}

	[CompilerGenerated]
	public void remove_Changed(Action<StationPhase> value)
	{
		System_Action_StationPhase__c *pSVar1;
		bool bVar2;
		System_Delegate_o *pSVar3;
		long lVar4;
		System_Action_StationPhase__o *pSVar5;
		System_Action_StationPhase__o *source;

		source = this.Changed;
		do {
			pSVar3 = System_Delegate.Remove(source,value);
			pSVar1 = System_Action<StationPhase>_TypeInfo;
			if (pSVar3 == null) {
				lVar4 = 0;
			}
			else {
				lVar4 = func_0x02600b70(pSVar3,System_Action<StationPhase>_TypeInfo);
				if (lVar4 == 0) {
					ThrowInvalidCastException(pSVar3,pSVar1);
				}
			}
			pSVar5 = func_0x025c3720(&this.Changed,lVar4,source);
			bVar2 = source != pSVar5;
			source = pSVar5;
		} while (bVar2);
		return;
	}

	public float get_HoldLeft()
	{
		return this.hold;
	}

	public static float UiOut(float closeT, int order)
	{
		float fVar1;
		float fVar2;

		fVar2 = (closeT + (float)order * -0.025) / 0.3;
		fVar1 = 1.0;
		if ((0.0 < fVar2) && (fVar1 = 0.0, fVar2 < 1.0)) {
			fVar1 = 1.0 - fVar2 * fVar2 * (3.0 - (fVar2 + fVar2));
		}
		return fVar1;
	}

	private static float Out(float t, float at, float len)
	{
		float fVar1;
		float fVar2;

		fVar2 = (t - at) / len;
		fVar1 = 1.0;
		if ((0.0 < fVar2) && (fVar1 = 0.0, fVar2 < 1.0)) {
			fVar1 = 1.0 - fVar2 * fVar2 * (3.0 - (fVar2 + fVar2));
		}
		return fVar1;
	}

	public bool OpenNow()
	{
		int iVar1;
		System_Action_StationPhase__o *pSVar2;
		float fVar3;

		if (this._Phase_k__BackingField == 3) {
			iVar1 = this._Opens_k__BackingField;
			fVar3 = 0.0;
		}
		else {
			if (this._Phase_k__BackingField != 0) {
				return false;
			}
			iVar1 = this._Opens_k__BackingField;
			fVar3 = this.OpenHoldSeconds;
			this._DeployTime_k__BackingField = 0.0;
		}
		this._Opens_k__BackingField = iVar1 + 1;
		pSVar2 = this.Changed;
		this.hold = fVar3;
		this._Phase_k__BackingField = 1;
		this._T_k__BackingField = 0.0;
		if (pSVar2 != null) {
			(*(code *)pSVar2.invoke_impl)(pSVar2.method_code,1,pSVar2.method);
		}
		return true;
	}

	public bool Close(string why = "button")
	{
		bool bVar1;
		System_Action_StationPhase__o *pSVar2;

		if (this._Phase_k__BackingField - 1U < 2) {
			this._LastCloseWhy_k__BackingField = why;
			this._Closes_k__BackingField = this._Closes_k__BackingField + 1;
			func_0x026009b8(&this._LastCloseWhy_k__BackingField);
			pSVar2 = this.Changed;
			this._CollapseT_k__BackingField = 0.0;
			this.outScale = 1.0;
			this._CollapseFrom_k__BackingField = this._DeployTime_k__BackingField;
			this._Phase_k__BackingField = 3;
			this._T_k__BackingField = 0.0;
			if (pSVar2 != null) {
				(*(code *)pSVar2.invoke_impl)(pSVar2.method_code,3,pSVar2.method);
			}
			bVar1 = true;
		}
		else {
			bVar1 = false;
		}
		return bVar1;
	}

	public void Tick(float dt, bool inZone)
	{
		longlong lVar1;
		undefined8 uVar2;
		longlong lVar3;
		code *UNRECOVERED_JUMPTABLE;
		System_Action_StationPhase__o *pSVar4;
		float fVar5;

		this._T_k__BackingField = this._T_k__BackingField + dt;
		if (!inZone) {
			Wardraft_CargoPlane_StationSequence.Close(this,"left the zone",method);
		}
		if (this._Phase_k__BackingField == 3) {
			fVar5 = this._CollapseT_k__BackingField + dt;
			this._CollapseT_k__BackingField = fVar5;
			if ((System_Math_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			fVar5 = System_Math.Min(1.0,fVar5 / 0.38);
			this._DeployTime_k__BackingField = this._CollapseFrom_k__BackingField * (1.0 - fVar5 * fVar5 * (3.0 - (fVar5 + fVar5)));
			if (0.85 <= this._CollapseT_k__BackingField) {
				pSVar4 = this.Changed;
				this._DeployTime_k__BackingField = 0.0;
				this._Phase_k__BackingField = 0;
				this._T_k__BackingField = 0.0;
				if (pSVar4 != null) {
					UNRECOVERED_JUMPTABLE = (code *)pSVar4.invoke_impl;
					lVar1 = pSVar4.method_code;
					lVar3 = pSVar4.method;
					uVar2 = 0;
		LAB_026f3128:
					(*UNRECOVERED_JUMPTABLE)(lVar1,uVar2,lVar3);
					return;
				}
			}
		}
		else if (this._Phase_k__BackingField == 1) {
			if (this.hold <= 0.0) {
				fVar5 = this._DeployTime_k__BackingField;
				if ((System_Math_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				fVar5 = System_Math.Min(1.4,fVar5 + dt);
				this._DeployTime_k__BackingField = fVar5;
				if (1.4 <= fVar5) {
					pSVar4 = this.Changed;
					this._Phase_k__BackingField = 2;
					this._T_k__BackingField = 0.0;
					if (pSVar4 != null) {
						UNRECOVERED_JUMPTABLE = (code *)pSVar4.invoke_impl;
						lVar1 = pSVar4.method_code;
						lVar3 = pSVar4.method;
						uVar2 = 2;
						goto LAB_026f3128;
					}
				}
			}
			else {
				this.hold = this.hold - dt;
			}
		}
		return;
	}

	private void Set(StationPhase p)
	{
		System_Action_StationPhase__o *pSVar1;

		pSVar1 = this.Changed;
		this._Phase_k__BackingField = p;
		this._T_k__BackingField = 0.0;
		if (pSVar1 != null) {
			(*(code *)pSVar1.invoke_impl)(pSVar1.method_code,p,pSVar1.method);
			return;
		}
		return;
	}

	public void TestDeployNow()
	{
		System_Action_StationPhase__o *pSVar1;

		pSVar1 = this.Changed;
		this._Phase_k__BackingField = 2;
		this._T_k__BackingField = 0.0;
		this._DeployTime_k__BackingField = 1.4;
		if (pSVar1 != null) {
			(*(code *)pSVar1.invoke_impl)(pSVar1.method_code,2,pSVar1.method);
			return;
		}
		return;
	}

	public void .ctor()
	{
		this._LastCloseWhy_k__BackingField = "";
		func_0x026009b8();
		this.outScale = 1.0;
		return;
	}
}

