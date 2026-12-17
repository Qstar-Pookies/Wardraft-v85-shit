// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: Wardraft.Weapons
[RequireComponent(typeof(Magazine))]
public class MagazineRoundsDisplay : MonoBehaviour // TypeDefIndex: 123
{
	// Fields
	[SerializeField]
	[Tooltip("Visible round models, top round first.")]
	private GameObject[] rounds; // 0x20
	[Tooltip("Optional. The follower (plate under the rounds). Sits at the top when empty, pushed down by rounds.")]
	[SerializeField]
	private Transform follower; // 0x28
	[SerializeField]
	[Tooltip("How far each visible round pushes the follower down (meters).")]
	private float followerDropPerRound; // 0x30
	[SerializeField]
	[Tooltip("Rounds each visible model stands for (translucent mags: 25 visible pairs = 50 rounds). 1 = one model per round.")]
	[Min(1)]
	private int roundsPerVisual; // 0x34
	private Magazine magazine; // 0x38
	private Vector3 followerRest; // 0x40

	// Methods

	private void Awake()
	{
		bool bVar1;
		Wardraft_Weapons_Magazine_o *pWVar2;
		UnityEngine_Transform_o *x;
		UnityEngine_Vector3_o UVar3;

		pWVar2 =  UnityEngine_Component.GetComponent<object>(this, Method_UnityEngine_Component_GetComponent<Magazine>__);
		this.magazine = pWVar2;
		func_0x026009b8(&this.magazine,pWVar2);
		x = this.follower;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(x,null);
		if (bVar1) {
			UVar3 = UnityEngine_Transform.get_localPosition(this.follower);
			(this.followerRest).x = UVar3.x;
			(this.followerRest).y = UVar3.y;
			(this.followerRest).z = UVar3.z;
		}
		return;
	}

	private void OnEnable()
	{
		uint uVar1;
		bool bVar2;
		System_Action_o *__this_00;
		MethodInfo *extraout_x1;
		MethodInfo *method_00;
		UnityEngine_GameObject_array *pUVar3;
		Wardraft_Weapons_Magazine_o *__this_01;
		UnityEngine_Object_o *x;
		UnityEngine_Transform_o *pUVar4;
		ulong uVar5;

		__this_01 = this.magazine;
		__this_00 = func_0x02600c80(System_Action_TypeInfo,method);
		method_00 = Method_Wardraft_Weapons_MagazineRoundsDisplay_Refresh__;
		System_Action.ctor(__this_00,this, (longlong)Method_Wardraft_Weapons_MagazineRoundsDisplay_Refresh__);
		Wardraft_Weapons_Magazine.add_RoundsChanged(__this_01,__this_00,method_00);
		pUVar3 = this.rounds;
		if (pUVar3 != null) {
			uVar5 = 0;
			do {
				uVar1 = (uint)pUVar3.Length;
				if ((long)(int)uVar1 <= (long)uVar5) {
					pUVar4 = this.follower;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar2 = UnityEngine_Object.op_Inequality(pUVar4,null);
					if (!bVar2) {
						return;
					}
					pUVar4 = this.follower;
					if (this.magazine != null) {
						if ((System_Math_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						if ((this.rounds != null) && (pUVar4 != null)) {
							if (pcRam0000000005e1b338 == (code *)0x0) {
								pcRam0000000005e1b338 = (code *)func_0x026009d0(&UNK_011700f0 /* constant table: int[] {1953066581, 1735279993, 778399337, 1851880020} */,0);
							}
							(*pcRam0000000005e1b338)(pUVar4,&stack0xffffffffffffffd0);
							return;
						}
					}
					break;
				}
				if (uVar1 <= uVar5) {
		LAB_027cf034:
					ThrowIndexOutOfRangeException();
				}
				x = pUVar3[uVar5];
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar2 = UnityEngine_Object.op_Inequality(x,null);
				if (bVar2) {
					pUVar3 = this.rounds;
					if (pUVar3 == null) break;
					if ((uint)pUVar3.Length <= uVar5) goto LAB_027cf034;
					if ((this.magazine == null) || (pUVar3[uVar5] == null)) break;
					UnityEngine_GameObject.SetActive(pUVar3[uVar5], this.roundsPerVisual * (int)uVar5 < this.magazine._Rounds_k__BackingField);
				}
				pUVar3 = this.rounds;
				uVar5 = uVar5 + 1;
			} while (pUVar3 != null);
		}
		ThrowNullReferenceException();
	}

	private void Start()
	{
		uint uVar1;
		bool bVar2;
		UnityEngine_GameObject_array *pUVar3;
		UnityEngine_Object_o *x;
		UnityEngine_Transform_o *pUVar4;
		ulong uVar5;

		pUVar3 = this.rounds;
		if (pUVar3 != null) {
			uVar5 = 0;
			do {
				uVar1 = (uint)pUVar3.Length;
				if ((long)(int)uVar1 <= (long)uVar5) {
					pUVar4 = this.follower;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar2 = UnityEngine_Object.op_Inequality(pUVar4,null);
					if (!bVar2) {
						return;
					}
					pUVar4 = this.follower;
					if (this.magazine != null) {
						if ((System_Math_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						if ((this.rounds != null) && (pUVar4 != null)) {
							if (pcRam0000000005e1b338 == (code *)0x0) {
								pcRam0000000005e1b338 = (code *)func_0x026009d0(&UNK_011700f0 /* constant table: int[] {1953066581, 1735279993, 778399337, 1851880020} */,0);
							}
							(*pcRam0000000005e1b338)(pUVar4,&stack0xffffffffffffffd0);
							return;
						}
					}
					break;
				}
				if (uVar1 <= uVar5) {
		LAB_027cf034:
					ThrowIndexOutOfRangeException();
				}
				x = pUVar3[uVar5];
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar2 = UnityEngine_Object.op_Inequality(x,null);
				if (bVar2) {
					pUVar3 = this.rounds;
					if (pUVar3 == null) break;
					if ((uint)pUVar3.Length <= uVar5) goto LAB_027cf034;
					if ((this.magazine == null) || (pUVar3[uVar5] == null)) break;
					UnityEngine_GameObject.SetActive(pUVar3[uVar5], this.roundsPerVisual * (int)uVar5 < this.magazine._Rounds_k__BackingField);
				}
				pUVar3 = this.rounds;
				uVar5 = uVar5 + 1;
			} while (pUVar3 != null);
		}
		ThrowNullReferenceException();
	}

	private void OnDisable()
	{
		bool bVar1;
		System_Delegate_o *pSVar2;
		System_Action_o *pSVar3;
		System_Action_o *__this_00;
		MethodInfo *extraout_x1;
		System_Action_o **ppSVar4;
		Wardraft_Weapons_Magazine_o *pWVar5;
		System_Action_o *source;

		pWVar5 = this.magazine;
		__this_00 = func_0x02600c80(System_Action_TypeInfo,method);
		System_Action.ctor(__this_00,this, (longlong)Method_Wardraft_Weapons_MagazineRoundsDisplay_Refresh__);
		if (pWVar5 != null) {
			ppSVar4 = &pWVar5.RoundsChanged;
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
		ThrowNullReferenceException();
	}

	private void Refresh()
	{
		uint uVar1;
		bool bVar2;
		UnityEngine_GameObject_array *pUVar3;
		UnityEngine_Object_o *x;
		UnityEngine_Transform_o *pUVar4;
		ulong uVar5;

		pUVar3 = this.rounds;
		if (pUVar3 != null) {
			uVar5 = 0;
			do {
				uVar1 = (uint)pUVar3.Length;
				if ((long)(int)uVar1 <= (long)uVar5) {
					pUVar4 = this.follower;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar2 = UnityEngine_Object.op_Inequality(pUVar4,null);
					if (!bVar2) {
						return;
					}
					pUVar4 = this.follower;
					if (this.magazine != null) {
						if ((System_Math_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						if ((this.rounds != null) && (pUVar4 != null)) {
							if (pcRam0000000005e1b338 == (code *)0x0) {
								pcRam0000000005e1b338 = (code *)func_0x026009d0(&UNK_011700f0 /* constant table: int[] {1953066581, 1735279993, 778399337, 1851880020} */,0);
							}
							(*pcRam0000000005e1b338)(pUVar4,&stack0xffffffffffffffd0);
							return;
						}
					}
					break;
				}
				if (uVar1 <= uVar5) {
		LAB_027cf034:
					ThrowIndexOutOfRangeException();
				}
				x = pUVar3[uVar5];
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar2 = UnityEngine_Object.op_Inequality(x,null);
				if (bVar2) {
					pUVar3 = this.rounds;
					if (pUVar3 == null) break;
					if ((uint)pUVar3.Length <= uVar5) goto LAB_027cf034;
					if ((this.magazine == null) || (pUVar3[uVar5] == null)) break;
					UnityEngine_GameObject.SetActive(pUVar3[uVar5], this.roundsPerVisual * (int)uVar5 < this.magazine._Rounds_k__BackingField);
				}
				pUVar3 = this.rounds;
				uVar5 = uVar5 + 1;
			} while (pUVar3 != null);
		}
		ThrowNullReferenceException();
	}

	public void .ctor()
	{
		this.followerDropPerRound = 0.005;
		this.roundsPerVisual = 1;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return;
	}
}

