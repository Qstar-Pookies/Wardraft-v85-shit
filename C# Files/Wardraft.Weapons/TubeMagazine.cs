// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: Wardraft.Weapons
public class TubeMagazine : MonoBehaviour // TypeDefIndex: 150
{
	// Fields
	[SerializeField]
	[Tooltip("Shells it holds (870-style 12 ga, short tube: 6).")]
	private int capacity; // 0x20
	[SerializeField]
	private int startingRounds; // 0x24
	[SerializeField]
	[Tooltip("Shell items of this type can be loaded.")]
	private MagazineType acceptedType; // 0x28
	[Tooltip("The loading port: a shell's pivot brought this close gets loaded. Blue arrow = the way it's pushed in.")]
	[SerializeField]
	private Transform loadingPort; // 0x30
	[SerializeField]
	private float loadDistance; // 0x38
	[Tooltip("Seconds the shell takes to slide into the port.")]
	[SerializeField]
	private float loadDuration; // 0x3C
	[SerializeField]
	[Tooltip("Shortest time between two loaded shells.")]
	private float loadCooldown; // 0x40
	[SerializeField]
	[Range(0, 1)]
	private float loadHapticStrength; // 0x44
	[CompilerGenerated]
	private int <Rounds>k__BackingField; // 0x48
	[CompilerGenerated]
	private Action<Magazine> ShellLoaded; // 0x50
	[CompilerGenerated]
	private Action RoundsChanged; // 0x58
	public Func<Magazine, bool> ConsumeShell; // 0x60
	private Grabbable gun; // 0x68
	private Magazine loading; // 0x70
	private float loadTimer; // 0x78
	private float nextLoadTime; // 0x7C
	private Vector3 loadStartPosition; // 0x80
	private Quaternion loadStartRotation; // 0x8C

	// Properties
	public int Capacity { get; }
	public int Rounds { get; set; }
	public bool IsEmpty { get; }
	public bool IsFull { get; }
	public MagazineType AcceptedType { get; }
	public Transform LoadingPort { get; }

	// Methods

	public int get_Capacity()
	{
		return this.capacity;
	}

	[CompilerGenerated]
	public int get_Rounds()
	{
		return this._Rounds_k__BackingField;
	}

	[CompilerGenerated]
	private void set_Rounds(int value)
	{
		this._Rounds_k__BackingField = value;
		return;
	}

	public bool get_IsEmpty()
	{
		return this._Rounds_k__BackingField < 1;
	}

	public bool get_IsFull()
	{
		return this.capacity <= this._Rounds_k__BackingField;
	}

	public MagazineType get_AcceptedType()
	{
		return this.acceptedType;
	}

	public Transform get_LoadingPort()
	{
		return this.loadingPort;
	}

	[CompilerGenerated]
	public void add_ShellLoaded(Action<Magazine> value)
	{
		System_Action_Magazine__c *pSVar1;
		bool bVar2;
		System_Delegate_o *pSVar3;
		long lVar4;
		System_Action_Magazine__o *pSVar5;
		System_Action_Magazine__o *a;

		a = this.ShellLoaded;
		do {
			pSVar3 = System_Delegate.Combine(a,value);
			pSVar1 = System_Action<Magazine>_TypeInfo;
			if (pSVar3 == null) {
				lVar4 = 0;
			}
			else {
				lVar4 = func_0x02600b70(pSVar3,System_Action<Magazine>_TypeInfo);
				if (lVar4 == 0) {
					ThrowInvalidCastException(pSVar3,pSVar1);
				}
			}
			pSVar5 = func_0x025c3720(&this.ShellLoaded,lVar4,a);
			bVar2 = a != pSVar5;
			a = pSVar5;
		} while (bVar2);
		return;
	}

	[CompilerGenerated]
	public void remove_ShellLoaded(Action<Magazine> value)
	{
		System_Action_Magazine__c *pSVar1;
		bool bVar2;
		System_Delegate_o *pSVar3;
		long lVar4;
		System_Action_Magazine__o *pSVar5;
		System_Action_Magazine__o *source;

		source = this.ShellLoaded;
		do {
			pSVar3 = System_Delegate.Remove(source,value);
			pSVar1 = System_Action<Magazine>_TypeInfo;
			if (pSVar3 == null) {
				lVar4 = 0;
			}
			else {
				lVar4 = func_0x02600b70(pSVar3,System_Action<Magazine>_TypeInfo);
				if (lVar4 == 0) {
					ThrowInvalidCastException(pSVar3,pSVar1);
				}
			}
			pSVar5 = func_0x025c3720(&this.ShellLoaded,lVar4,source);
			bVar2 = source != pSVar5;
			source = pSVar5;
		} while (bVar2);
		return;
	}

	[CompilerGenerated]
	public void add_RoundsChanged(Action value)
	{
		bool bVar1;
		System_Delegate_o *pSVar2;
		System_Action_o *pSVar3;
		System_Action_o *a;

		a = this.RoundsChanged;
		while ((pSVar2 = System_Delegate.Combine(a,value), pSVar2 == 0x0 || (pSVar2.klass == System_Action_TypeInfo))) {
			pSVar3 = func_0x025c3720(&this.RoundsChanged,pSVar2,a);
			bVar1 = a == pSVar3;
			a = pSVar3;
			if (bVar1) {
				return;
			}
		}
		ThrowInvalidCastException(pSVar2);
	}

	[CompilerGenerated]
	public void remove_RoundsChanged(Action value)
	{
		bool bVar1;
		System_Delegate_o *pSVar2;
		System_Action_o *pSVar3;
		System_Action_o *source;

		source = this.RoundsChanged;
		while ((pSVar2 = System_Delegate.Remove(source,value), pSVar2 == 0x0 || (pSVar2.klass == System_Action_TypeInfo))) {
			pSVar3 = func_0x025c3720(&this.RoundsChanged,pSVar2,source);
			bVar1 = source == pSVar3;
			source = pSVar3;
			if (bVar1) {
				return;
			}
		}
		ThrowInvalidCastException(pSVar2);
	}

	private void Awake()
	{
		int iVar1;
		int iVar2;
		int iVar3;
		Wardraft_Interaction_Grabbable_o *pWVar4;

		pWVar4 =  UnityEngine_Component.GetComponentInParent<object>(this,  Method_UnityEngine_Component_GetComponentInParent<Grabbable>__);
		this.gun = pWVar4;
		func_0x026009b8(&this.gun,pWVar4);
		iVar3 = this.startingRounds;
		iVar1 = this.capacity;
		if (iVar3 <= this.capacity) {
			iVar1 = iVar3;
		}
		iVar2 = 0;
		if (-1 < iVar3) {
			iVar2 = iVar1;
		}
		this._Rounds_k__BackingField = iVar2;
		return;
	}

	private void Update()
	{
		int iVar1;
		ushort uVar2;
		ushort uVar3;
		bool bVar4;
		int iVar5;
		VirtualInvokeData *pVVar6;
		Wardraft_Weapons_Magazine_o *__this_00;
		UnityEngine_Transform_o *pUVar7;
		ulong uVar8;
		UnityEngine_GameObject_o *pUVar9;
		MethodInfo *extraout_x1;
		System_Collections_Generic_List_Magazine__c *pSVar10;
		UnityEngine_Vector3_StaticFields *pUVar11;
		System_Action_Magazine__o *pSVar12;
		System_Func_Magazine__bool__o *pSVar13;
		System_Action_o *pSVar14;
		int *piVar15;
		Wardraft_Weapons_Magazine_o *pWVar16;
		Wardraft_Interaction_Grabbable_o *pWVar17;
		Wardraft_Weapons_Magazine_o **ppWVar18;
		System_Collections_Generic_List_Magazine__o *pSVar19;
		int iVar20;
		UnityEngine_Object_o *x;
		Wardraft_Weapons_MagazineWell_o *x_00;
		Wardraft_Interaction_HandGrabber_o *pWVar21;
		UnityEngine_Object_o *y;
		Wardraft_Interaction_HandGrabber_o *y_00;
		float fVar22;
		float fVar23;
		undefined4 uVar24;
		undefined4 uVar25;
		float fVar26;
		undefined4 uVar27;
		undefined4 uVar28;
		undefined4 uVar29;
		undefined4 uVar30;
		float fVar31;
		float fVar32;
		UnityEngine_Vector3_o UVar33;
		UnityEngine_Vector3_o UVar34;
		UnityEngine_Quaternion_o UVar35;

		pWVar16 = this.loading;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar4 = UnityEngine_Object.op_Inequality(pWVar16,null);
		if (bVar4) {
			fVar26 = this.loadTimer;
			fVar22 = UnityEngine_Time.get_deltaTime();
			fVar26 = fVar26 + fVar22;
			this.loadTimer = fVar26;
			fVar22 = 1.0;
			if (0.0 < this.loadDuration) {
				fVar26 = fVar26 / this.loadDuration;
				fVar22 = 0.0;
				if ((0.0 <= fVar26) && (fVar22 = fVar26, 1.0 < fVar26)) {
					fVar22 = 1.0;
				}
			}
			fVar23 = fVar22 + fVar22;
			fVar26 = fVar23;
			if (1.0 < fVar23) {
				fVar26 = 1.0;
			}
			fVar31 = fVar22 + -0.5 + fVar22 + -0.5;
			if (fVar23 < 0.0) {
				fVar26 = 0.0;
			}
			fVar23 = fVar31;
			if (1.0 < fVar31) {
				fVar23 = 1.0;
			}
			fVar23 = fVar23 * 0.06;
			if (fVar31 < 0.0) {
				fVar23 = 0.0;
			}
			pUVar11 = UnityEngine_Vector3_TypeInfo.static_fields;
			uVar27 = (pUVar11.forwardVector).x;
			uVar28 = (pUVar11.forwardVector).y;
			fVar31 = (pUVar11.forwardVector).z;
			ppWVar18 = &this.loading;
			if (*ppWVar18 != null) {
				pUVar7 = UnityEngine_Component.get_transform(*ppWVar18);
				uVar29 = (this.loadStartPosition).x;
				uVar30 = (this.loadStartPosition).y;
				fVar32 = (this.loadStartPosition).z;
				if (pUVar7 != null) {
					pUVar11 = UnityEngine_Vector3_TypeInfo.static_fields;
					uVar24 = (pUVar11.zeroVector).x;
					uVar25 = (pUVar11.zeroVector).y;
					UVar33.x = (float)uVar27 * fVar23 + (float)uVar29 + ((float)uVar24 - (float)uVar29) * fVar26;
					UVar33.z = fVar23 * fVar31 + fVar32 + fVar26 * ((pUVar11.zeroVector).z - fVar32);
					UVar33.y = (float)uVar28 * fVar23 + (float)uVar30 + ((float)uVar25 - (float)uVar30) * fVar26;
					UnityEngine_Transform.set_localPosition(pUVar7,UVar33);
					if (*ppWVar18 != null) {
						pUVar7 = UnityEngine_Component.get_transform(*ppWVar18);
						UVar35 = this.loadStartRotation;
						UVar35 = UnityEngine_Quaternion.Slerp(UVar35,UnityEngine_Quaternion. identityQuaternion,fVar26);
						if (pUVar7 != null) {
							UnityEngine_Transform.set_localRotation(pUVar7,UVar35);
							if (fVar22 < 1.0) {
								return;
							}
							pWVar16 = this.loading;
							this.loading = 0x0;
							func_0x026009b8(ppWVar18,0);
							fVar22 = UnityEngine_Time.get_time();
							this.nextLoadTime = fVar22 + this.loadCooldown;
							if (pWVar16 != null) {
								Wardraft_Weapons_Magazine.SetRounds(pWVar16,0);
								iVar5 = this._Rounds_k__BackingField;
								iVar20 = this.capacity;
								if (iVar5 + 1 <= iVar20) {
									iVar20 = iVar5 + 1;
								}
								iVar1 = 0;
								if (-1 < iVar5 + 1) {
									iVar1 = iVar20;
								}
								if (iVar1 != iVar5) {
									pSVar14 = this.RoundsChanged;
									this._Rounds_k__BackingField = iVar1;
									if (pSVar14 != null) {
										(*(code *)pSVar14.invoke_impl)(pSVar14.method_code,pSVar14.method);
									}
								}
								pSVar12 = this.ShellLoaded;
								if (pSVar12 != null) {
									(*(code *)pSVar12.invoke_impl)(pSVar12.method_code,pWVar16,pSVar12.method);
								}
								if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								bVar4 = UnityEngine_Object.op_Inequality(pWVar16,null);
								if (!bVar4) {
									return;
								}
								pSVar13 = this.ConsumeShell;
								if ((pSVar13 != null) && (uVar8 = (*(code *)pSVar13.invoke_impl) (pSVar13.method_code,pWVar16,pSVar13.method), (uVar8 & 1) != 0)) {
									return;
								}
								pUVar9 = UnityEngine_Component.get_gameObject(pWVar16);
								if (pUVar9 != null) {
									UnityEngine_GameObject.SetActive(pUVar9,false);
									pUVar9 = UnityEngine_Component.get_gameObject(pWVar16);
									if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c(UnityEngine_Object_TypeInfo);
									}
									if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									if (pcRam0000000005e1af70 == (code *)0x0) {
										pcRam0000000005e1af70 = (code *)func_0x026009d0(&UNK_0117b31e /* constant table: int[] {1953066581, 1735279993, 778399337, 1701470799} */);
									}
									(*pcRam0000000005e1af70)(0,pUVar9);
									return;
								}
							}
						}
					}
				}
			}
			ThrowNullReferenceException();
		}
		if ((this.capacity <= this._Rounds_k__BackingField) || (fVar22 = UnityEngine_Time.get_time(), fVar22 < this.nextLoadTime)) {
			return;
		}
		pUVar7 = this.loadingPort;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar4 = UnityEngine_Object.op_Equality(pUVar7,null);
		if (bVar4) {
			return;
		}
		pWVar17 = this.gun;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar4 = UnityEngine_Object.op_Inequality(pWVar17,null);
		if (bVar4) {
			pWVar17 = this.gun;
			if (pWVar17 == null) goto LAB_028d0610;
			if (pWVar17._HeldElsewhere_k__BackingField != false) {
				return;
			}
			if (pWVar17._IsStowed_k__BackingField != false) {
				return;
			}
		}
		fVar22 = this.loadDistance;
		if ((Wardraft_Weapons_Magazine_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Weapons_Magazine_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pSVar19 = Wardraft_Weapons_Magazine.all;
		if (pSVar19 != null) {
			pWVar16 = 0x0;
			iVar20 = 0;
			do {
				pSVar10 = pSVar19.klass;
				uVar2._0_1_ = (pSVar10._2).rank;
				uVar2._1_1_ = (pSVar10._2).minimumAlignment;
				uVar8 = (ulong)uVar2;
				if (uVar8 != 0) {
					piVar15 = &((pSVar10._1).interfaceOffsets).offset;
					do {
						if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar15 + -2)).interfaceType == System_Collections_Generic_IReadOnlyCollection<Magazine>_TypeInfo) {
							pVVar6 = &(pSVar10.vtable)._0_Equals + *piVar15;
							goto LAB_028d038c;
						}
						uVar8 = uVar8 - 1;
						piVar15 = piVar15 + 4;
					} while (uVar8 != 0);
				}
				pVVar6 = (VirtualInvokeData *) func_0x025e35b8(pSVar19, System_Collections_Generic_IReadOnlyCollection<Magazine>_TypeInfo,0);
		LAB_028d038c:
				iVar5 = (*pVVar6.methodPtr)(pSVar19,pVVar6.method);
				if (iVar5 <= iVar20) {
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar4 = UnityEngine_Object.op_Inequality(pWVar16,null);
					if (!bVar4) {
						return;
					}
					if ((pWVar16 != null) && (pWVar16._Grabbable_k__BackingField != null)) {
						pWVar21 = pWVar16._Grabbable_k__BackingField._Holder_k__BackingField;
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar4 = UnityEngine_Object.op_Inequality(pWVar21,null);
						if (bVar4) {
							if (pWVar21 == null) goto LAB_028d0aac;
							Wardraft_Interaction_HandGrabber.Haptic(pWVar21,this.loadHapticStrength,0.04);
						}
						if (pWVar16._Grabbable_k__BackingField != null) {
							Wardraft_Interaction_Grabbable.AttachTo(pWVar16._Grabbable_k__BackingField,this.loadingPort,true);
							this.loading = pWVar16;
							func_0x026009b8(&this.loading,pWVar16);
							this.loadTimer = 0.0;
							pUVar7 = UnityEngine_Component.get_transform(pWVar16);
							if (pUVar7 != null) {
								UVar33 = UnityEngine_Transform.get_localPosition(pUVar7);
								(this.loadStartPosition).x = UVar33.x;
								(this.loadStartPosition).y = UVar33.y;
								(this.loadStartPosition).z = UVar33.z;
								pUVar7 = UnityEngine_Component.get_transform(pWVar16);
								if (pUVar7 != null) {
									UVar35 = UnityEngine_Transform.get_localRotation(pUVar7);
									(this.loadStartRotation).x = UVar35.x;
									(this.loadStartRotation).y = UVar35.y;
									(this.loadStartRotation).z = UVar35.z;
									(this.loadStartRotation).w = UVar35.w;
									return;
								}
							}
						}
					}
		LAB_028d0aac:
					ThrowNullReferenceException();
				}
				pSVar10 = pSVar19.klass;
				uVar3._0_1_ = (pSVar10._2).rank;
				uVar3._1_1_ = (pSVar10._2).minimumAlignment;
				uVar8 = (ulong)uVar3;
				if (uVar8 != 0) {
					piVar15 = &((pSVar10._1).interfaceOffsets).offset;
					do {
						if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar15 + -2)).interfaceType == System_Collections_Generic_IReadOnlyList<Magazine>_TypeInfo) {
							pVVar6 = &(pSVar10.vtable)._0_Equals + *piVar15;
							goto LAB_028d03ec;
						}
						uVar8 = uVar8 - 1;
						piVar15 = piVar15 + 4;
					} while (uVar8 != 0);
				}
				pVVar6 = (VirtualInvokeData *) func_0x025e35b8(pSVar19,System_Collections_Generic_IReadOnlyList<Magazine>_TypeInfo,0);
		LAB_028d03ec:
				__this_00 = (*pVVar6.methodPtr)(pSVar19,iVar20,pVVar6.method);
				if (__this_00 == null) break;
				x = __this_00.type;
				y = this.acceptedType;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar4 = UnityEngine_Object.op_Inequality(x,y);
				if (!bVar4) {
					x_00 = __this_00._InsertedInto_k__BackingField;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar4 = UnityEngine_Object.op_Inequality(x_00,null);
					if ((!bVar4) && (bVar4 = Wardraft_Weapons_Magazine.get_IsEmpty(__this_00), !bVar4)) {
						if (__this_00._Grabbable_k__BackingField == null) break;
						bVar4 = Wardraft_Interaction_Grabbable.get_IsHeld(__this_00._Grabbable_k__BackingField);
						if (bVar4) {
							pWVar17 = this.gun;
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							bVar4 = UnityEngine_Object.op_Inequality(pWVar17,null);
							if (bVar4) {
								if ((__this_00._Grabbable_k__BackingField == null) || (this.gun == null)) break;
								pWVar21 = __this_00._Grabbable_k__BackingField._Holder_k__BackingField;
								y_00 = this.gun._Holder_k__BackingField;
								if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								bVar4 = UnityEngine_Object.op_Equality(pWVar21,y_00);
								if (bVar4) goto LAB_028d0584;
							}
							pUVar7 = UnityEngine_Component.get_transform(__this_00);
							if (pUVar7 == null) break;
							UVar33 = UnityEngine_Transform.get_position(pUVar7);
							if (this.loadingPort == null) break;
							UVar34 = UnityEngine_Transform.get_position(this.loadingPort);
							if ((System_Math_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							fVar26 = UVar33.x - UVar34.x;
							fVar23 = UVar33.y - UVar34.y;
							fVar31 = UVar33.z - UVar34.z;
							fVar26 = SQRT(fVar31 * fVar31 + fVar26 * fVar26 + fVar23 * fVar23);
							if (fVar26 <= fVar22) {
								pWVar16 = __this_00;
								fVar22 = fVar26;
							}
						}
					}
				}
		LAB_028d0584:
				iVar20 = iVar20 + 1;
			} while( true );
		}
		LAB_028d0610:
		ThrowNullReferenceException();
	}

	private void BeginLoad(Magazine shell)
	{
		bool bVar1;
		UnityEngine_Transform_o *pUVar2;
		Wardraft_Interaction_HandGrabber_o *__this_00;
		UnityEngine_Vector3_o UVar3;
		UnityEngine_Quaternion_o UVar4;

		if ((shell != null) && (shell._Grabbable_k__BackingField != null)) {
			__this_00 = shell._Grabbable_k__BackingField._Holder_k__BackingField;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Inequality(__this_00,null);
			if (bVar1) {
				if (__this_00 == null) goto LAB_028d0aac;
				Wardraft_Interaction_HandGrabber.Haptic(__this_00,this.loadHapticStrength,0.04);
			}
			if (shell._Grabbable_k__BackingField != null) {
				Wardraft_Interaction_Grabbable.AttachTo(shell._Grabbable_k__BackingField,this.loadingPort,true);
				this.loading = shell;
				func_0x026009b8(&this.loading,shell);
				this.loadTimer = 0.0;
				pUVar2 = UnityEngine_Component.get_transform(shell);
				if (pUVar2 != null) {
					UVar3 = UnityEngine_Transform.get_localPosition(pUVar2);
					(this.loadStartPosition).x = UVar3.x;
					(this.loadStartPosition).y = UVar3.y;
					(this.loadStartPosition).z = UVar3.z;
					pUVar2 = UnityEngine_Component.get_transform(shell);
					if (pUVar2 != null) {
						UVar4 = UnityEngine_Transform.get_localRotation(pUVar2);
						(this.loadStartRotation).x = UVar4.x;
						(this.loadStartRotation).y = UVar4.y;
						(this.loadStartRotation).z = UVar4.z;
						(this.loadStartRotation).w = UVar4.w;
						return;
					}
				}
			}
		}
		LAB_028d0aac:
		ThrowNullReferenceException();
	}

	private void AnimateLoad()
	{
		int iVar1;
		int iVar2;
		int iVar3;
		bool bVar4;
		UnityEngine_Transform_o *pUVar5;
		ulong uVar6;
		UnityEngine_GameObject_o *pUVar7;
		UnityEngine_Vector3_StaticFields *pUVar8;
		System_Action_Magazine__o *pSVar9;
		System_Func_Magazine__bool__o *pSVar10;
		System_Action_o *pSVar11;
		Wardraft_Weapons_Magazine_o **ppWVar12;
		Wardraft_Weapons_Magazine_o *__this_00;
		float fVar13;
		float fVar14;
		undefined4 uVar15;
		undefined4 uVar16;
		float fVar17;
		undefined4 uVar18;
		undefined4 uVar19;
		undefined4 uVar20;
		undefined4 uVar21;
		float fVar22;
		float fVar23;
		UnityEngine_Vector3_o value;
		UnityEngine_Quaternion_o UVar24;

		fVar17 = this.loadTimer;
		fVar13 = UnityEngine_Time.get_deltaTime();
		fVar17 = fVar17 + fVar13;
		this.loadTimer = fVar17;
		fVar13 = 1.0;
		if (0.0 < this.loadDuration) {
			fVar17 = fVar17 / this.loadDuration;
			fVar13 = 0.0;
			if ((0.0 <= fVar17) && (fVar13 = fVar17, 1.0 < fVar17)) {
				fVar13 = 1.0;
			}
		}
		fVar14 = fVar13 + fVar13;
		fVar17 = fVar14;
		if (1.0 < fVar14) {
			fVar17 = 1.0;
		}
		fVar22 = fVar13 + -0.5 + fVar13 + -0.5;
		if (fVar14 < 0.0) {
			fVar17 = 0.0;
		}
		fVar14 = fVar22;
		if (1.0 < fVar22) {
			fVar14 = 1.0;
		}
		fVar14 = fVar14 * 0.06;
		if (fVar22 < 0.0) {
			fVar14 = 0.0;
		}
		pUVar8 = UnityEngine_Vector3_TypeInfo.static_fields;
		uVar18 = (pUVar8.forwardVector).x;
		uVar19 = (pUVar8.forwardVector).y;
		fVar22 = (pUVar8.forwardVector).z;
		ppWVar12 = &this.loading;
		if (*ppWVar12 != null) {
			pUVar5 = UnityEngine_Component.get_transform(*ppWVar12);
			uVar20 = (this.loadStartPosition).x;
			uVar21 = (this.loadStartPosition).y;
			fVar23 = (this.loadStartPosition).z;
			if (pUVar5 != null) {
				pUVar8 = UnityEngine_Vector3_TypeInfo.static_fields;
				uVar15 = (pUVar8.zeroVector).x;
				uVar16 = (pUVar8.zeroVector).y;
				value.x = (float)uVar18 * fVar14 + (float)uVar20 + ((float)uVar15 - (float)uVar20) * fVar17;
				value.z = fVar14 * fVar22 + fVar23 + fVar17 * ((pUVar8.zeroVector).z - fVar23);
				value.y = (float)uVar19 * fVar14 + (float)uVar21 + ((float)uVar16 - (float)uVar21) * fVar17;
				UnityEngine_Transform.set_localPosition(pUVar5,value);
				if (*ppWVar12 != null) {
					pUVar5 = UnityEngine_Component.get_transform(*ppWVar12);
					UVar24 = this.loadStartRotation;
					UVar24 = UnityEngine_Quaternion.Slerp(UVar24,UnityEngine_Quaternion. identityQuaternion,fVar17);
					if (pUVar5 != null) {
						UnityEngine_Transform.set_localRotation(pUVar5,UVar24);
						if (fVar13 < 1.0) {
							return;
						}
						__this_00 = this.loading;
						this.loading = 0x0;
						func_0x026009b8(ppWVar12,0);
						fVar13 = UnityEngine_Time.get_time();
						this.nextLoadTime = fVar13 + this.loadCooldown;
						if (__this_00 != null) {
							Wardraft_Weapons_Magazine.SetRounds(__this_00,0);
							iVar2 = this._Rounds_k__BackingField;
							iVar3 = this.capacity;
							if (iVar2 + 1 <= iVar3) {
								iVar3 = iVar2 + 1;
							}
							iVar1 = 0;
							if (-1 < iVar2 + 1) {
								iVar1 = iVar3;
							}
							if (iVar1 != iVar2) {
								pSVar11 = this.RoundsChanged;
								this._Rounds_k__BackingField = iVar1;
								if (pSVar11 != null) {
									(*(code *)pSVar11.invoke_impl)(pSVar11.method_code,pSVar11.method);
								}
							}
							pSVar9 = this.ShellLoaded;
							if (pSVar9 != null) {
								(*(code *)pSVar9.invoke_impl)(pSVar9.method_code,__this_00,pSVar9.method);
							}
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							bVar4 = UnityEngine_Object.op_Inequality(__this_00,null);
							if (!bVar4) {
								return;
							}
							pSVar10 = this.ConsumeShell;
							if ((pSVar10 != null) && (uVar6 = (*(code *)pSVar10.invoke_impl) (pSVar10.method_code,__this_00,pSVar10.method), (uVar6 & 1) != 0)) {
								return;
							}
							pUVar7 = UnityEngine_Component.get_gameObject(__this_00);
							if (pUVar7 != null) {
								UnityEngine_GameObject.SetActive(pUVar7,false);
								pUVar7 = UnityEngine_Component.get_gameObject(__this_00);
								if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c(UnityEngine_Object_TypeInfo);
								}
								if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								if (pcRam0000000005e1af70 == (code *)0x0) {
									pcRam0000000005e1af70 = (code *)func_0x026009d0(&UNK_0117b31e /* constant table: int[] {1953066581, 1735279993, 778399337, 1701470799} */);
								}
								(*pcRam0000000005e1af70)(0,pUVar7);
								return;
							}
						}
					}
				}
			}
		}
		ThrowNullReferenceException();
	}

	public bool TryTakeRound()
	{
		int iVar1;
		int iVar2;
		System_Action_o *pSVar3;

		iVar2 = this._Rounds_k__BackingField;
		if (0 < iVar2) {
			iVar1 = this.capacity;
			if (iVar2 + -1 <= this.capacity) {
				iVar1 = iVar2 + -1;
			}
			if (iVar1 != iVar2) {
				pSVar3 = this.RoundsChanged;
				this._Rounds_k__BackingField = iVar1;
				if (pSVar3 != null) {
					(*(code *)pSVar3.invoke_impl)(pSVar3.method_code,pSVar3.method);
				}
			}
		}
		return 0 < iVar2;
	}

	public void SetRounds(int rounds)
	{
		int iVar1;
		int iVar2;
		System_Action_o *pSVar3;

		iVar1 = this.capacity;
		if (rounds <= this.capacity) {
			iVar1 = rounds;
		}
		iVar2 = 0;
		if (-1 < rounds) {
			iVar2 = iVar1;
		}
		if (iVar2 != this._Rounds_k__BackingField) {
			pSVar3 = this.RoundsChanged;
			this._Rounds_k__BackingField = iVar2;
			if (pSVar3 != null) {
				(*(code *)pSVar3.invoke_impl)(pSVar3.method_code,pSVar3.method);
				return;
			}
		}
		return;
	}

	private void OnDrawGizmosSelected()
	{
		bool bVar1;
		MethodInfo *extraout_x1;
		UnityEngine_Transform_o *x;
		UnityEngine_Vector3_o center;
		UnityEngine_Color_o value;

		x = this.loadingPort;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Equality(x,null);
		if (bVar1) {
			return;
		}
		value.b = 0.2;
		value.a = 1.0;
		value.r = 1.0;
		value.g = 0.3;
		UnityEngine_Gizmos.set_color(value);
		if (this.loadingPort != null) {
			center = UnityEngine_Transform.get_position(this.loadingPort);
			UnityEngine_Gizmos.DrawWireSphere(center,this.loadDistance);
			if (this.loadingPort != null) {
				UnityEngine_Transform.get_position(this.loadingPort);
				if (this.loadingPort != null) {
					UnityEngine_Transform.get_position(this.loadingPort);
					if (this.loadingPort != null) {
						UnityEngine_Transform.get_forward(this.loadingPort);
						if (pcRam0000000005e19ea8 == (code *)0x0) {
							pcRam0000000005e19ea8 = (code *)func_0x026009d0(&UNK_0115c2e0 /* constant table: int[] {1953066581, 1735279993, 778399337, 1836738887} */);
						}
						(*pcRam0000000005e19ea8)(&stack0xffffffffffffffe0,&stack0xffffffffffffffd0);
						return;
					}
				}
			}
		}
		ThrowNullReferenceException();
	}

	public void .ctor()
	{
		this.capacity = 6;
		this.loadCooldown = 0.25;
		this.loadHapticStrength = 0.3;
		this.loadDistance = 0.07;
		this.loadDuration = 0.12;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return;
	}
}

