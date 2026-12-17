// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: Wardraft.Weapons
public class GunBoltVisual : MonoBehaviour // TypeDefIndex: 107
{
	// Fields
	[SerializeField]
	private Gun gun; // 0x20
	[Tooltip("How far the bolt moves back (meters).")]
	[SerializeField]
	private float travel; // 0x28
	[Tooltip("Charging handle travel / bolt travel: how much of the bolt's travel one unit of handle pull gives.")]
	[SerializeField]
	private float handleFollow; // 0x2C
	private Vector3 rest; // 0x30
	private float cycleTime; // 0x3C
	private float offset; // 0x40

	// Methods

	private void Awake()
	{
		UnityEngine_Transform_o *__this_00;
		UnityEngine_Vector3_o UVar1;

		__this_00 = UnityEngine_Component.get_transform(this);
		if (__this_00 != null) {
			UVar1 = UnityEngine_Transform.get_localPosition(__this_00);
			(this.rest).x = UVar1.x;
			(this.rest).y = UVar1.y;
			(this.rest).z = UVar1.z;
			return;
		}
		ThrowNullReferenceException();
	}

	private void OnEnable()
	{
		bool bVar1;
		System_Delegate_o *pSVar2;
		System_Action_o *pSVar3;
		System_Action_o *__this_00;
		MethodInfo *extraout_x1;
		System_Action_o **ppSVar4;
		Wardraft_Weapons_Gun_o *pWVar5;
		System_Action_o *a;

		pWVar5 = this.gun;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Inequality(pWVar5,null);
		if (bVar1) {
			pWVar5 = this.gun;
			__this_00 = func_0x02600c80(System_Action_TypeInfo);
			System_Action.ctor(__this_00,this, (longlong)Method_Wardraft_Weapons_GunBoltVisual_PlayCycle__);
			ppSVar4 = &pWVar5.ShotPlayed;
			a = *ppSVar4;
			while ((pSVar2 = System_Delegate.Combine(a,__this_00), pSVar2 == 0x0 || (pSVar2.klass == System_Action_TypeInfo))) {
				pSVar3 = func_0x025c3720(ppSVar4,pSVar2,a);
				bVar1 = a == pSVar3;
				a = pSVar3;
				if (bVar1) {
					return;
				}
			}
			ThrowInvalidCastException(pSVar2);
		}
		return;
	}

	private void OnDisable()
	{
		bool bVar1;
		System_Delegate_o *pSVar2;
		System_Action_o *pSVar3;
		System_Action_o *__this_00;
		MethodInfo *extraout_x1;
		System_Action_o **ppSVar4;
		Wardraft_Weapons_Gun_o *pWVar5;
		System_Action_o *source;

		pWVar5 = this.gun;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Inequality(pWVar5,null);
		if (bVar1) {
			pWVar5 = this.gun;
			__this_00 = func_0x02600c80(System_Action_TypeInfo);
			System_Action.ctor(__this_00,this, (longlong)Method_Wardraft_Weapons_GunBoltVisual_PlayCycle__);
			ppSVar4 = &pWVar5.ShotPlayed;
			source = *ppSVar4;
			while ((pSVar2 = System_Delegate.Remove(source,__this_00), pSVar2 == 0x0 || (pSVar2.klass == System_Action_TypeInfo))) {
				pSVar3 = func_0x025c3720(ppSVar4,pSVar2,source);
				bVar1 = source == pSVar3;
				source = pSVar3;
				if (bVar1) {
					return;
				}
			}
			ThrowInvalidCastException(pSVar2);
		}
		return;
	}

	public void PlayCycle()
	{
		this.cycleTime = 0.0;
		return;
	}

	private void Update()
	{
		bool bVar1;
		UnityEngine_Transform_o *pUVar2;
		MethodInfo *extraout_x1;
		Wardraft_Weapons_Gun_o *pWVar3;
		Wardraft_Weapons_GunData_o *pWVar4;
		Wardraft_Weapons_GunSlide_o *pWVar5;
		float fVar6;
		float fVar7;
		float fVar8;
		float fVar9;

		pWVar3 = this.gun;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Inequality(pWVar3,null);
		fVar6 = 0.05;
		if (bVar1) {
			if (this.gun == null) goto LAB_027c7cac;
			pWVar4 = this.gun.data;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Inequality(pWVar4,null);
			if (bVar1) {
				if ((this.gun == null) || (pWVar4 = this.gun.data, pWVar4 == null)) goto LAB_027c7cac;
				fVar6 = pWVar4.actionCycleTime;
				if (fVar6 <= 0.02) {
					fVar6 = 0.02;
				}
			}
		}
		fVar9 = this.cycleTime;
		fVar7 = 0.0;
		if (0.0 <= fVar9) {
			fVar7 = UnityEngine_Time.get_deltaTime();
			fVar9 = fVar9 + fVar7;
			fVar6 = fVar9 / fVar6;
			this.cycleTime = fVar9;
			if (0.35 <= fVar6) {
				fVar9 = (fVar6 + -0.35) / -0.65 + 1.0;
				fVar7 = 0.0;
				if ((0.0 <= fVar9) && (fVar7 = fVar9, 1.0 < fVar9)) {
					fVar7 = 1.0;
				}
			}
			else {
				fVar7 = fVar6 / 0.35;
			}
			if (1.0 <= fVar6) {
				this.cycleTime = -1.0;
			}
		}
		pWVar3 = this.gun;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(pWVar3,null);
		if (bVar1) {
			if (this.gun == null) goto LAB_027c7cac;
			bVar1 = Wardraft_Weapons_Gun.get_SlideLockedBack(this.gun);
			if (bVar1) {
				fVar7 = 1.0;
				this.cycleTime = -1.0;
			}
		}
		pWVar3 = this.gun;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(pWVar3,null);
		if (bVar1) {
			if (this.gun == null) goto LAB_027c7cac;
			pWVar5 = this.gun.slide;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Inequality(pWVar5,null);
			if (bVar1) {
				if ((this.gun == null) || (pWVar5 = this.gun.slide, pWVar5 == null)) goto LAB_027c7cac;
				fVar6 = 0.0;
				if (0.0 < pWVar5.travel) {
					fVar6 = pWVar5.offset / pWVar5.travel;
				}
				fVar6 = fVar6 * this.handleFollow;
				if (fVar7 <= fVar6) {
					fVar7 = fVar6;
				}
			}
		}
		fVar8 = this.offset;
		fVar9 = UnityEngine_Time.get_deltaTime();
		fVar6 = fVar9 * 40.0;
		if (fVar7 - fVar8 < 0.0) {
			fVar6 = -(fVar9 * 40.0);
		}
		fVar6 = fVar8 + fVar6;
		if (ABS(fVar7 - fVar8) <= fVar9 * 40.0) {
			fVar6 = fVar7;
		}
		this.offset = fVar6;
		if (0.0 <= this.cycleTime) {
			this.offset = fVar7;
		}
		pUVar2 = UnityEngine_Component.get_transform(this);
		if (pUVar2 != null) {
			if (pcRam0000000005e1b338 == (code *)0x0) {
				pcRam0000000005e1b338 = (code *)func_0x026009d0(&UNK_011700f0 /* constant table: int[] {1953066581, 1735279993, 778399337, 1851880020} */,0);
			}
			(*pcRam0000000005e1b338)(pUVar2,&stack0xffffffffffffffd0);
			return;
		}
		LAB_027c7cac:
		ThrowNullReferenceException();
	}

	public void .ctor()
	{
		this.cycleTime = -1.0;
		this.travel = 0.08;
		this.handleFollow = 1.0;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return;
	}
}

