// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
[CompilerGenerated]
private sealed class TextConsoleSimulator.<RevealCharacters>d__7 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 52
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public TMP_Text textComponent; // 0x20
	public TextConsoleSimulator <>4__this; // 0x28
	private TMP_TextInfo <textInfo>5__2; // 0x30
	private int <totalVisibleCharacters>5__3; // 0x38
	private int <visibleCount>5__4; // 0x3C

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	public void .ctor(int <>1__state)
	{
		System_Object.ctor(this);
		this.__1__state = __1__state;
		return;
	}

	[DebuggerHidden]
	private void System.IDisposable.Dispose()
	{
		return;
	}

	private bool MoveNext()
	{
		undefined1 auVar1 [16];
		undefined1 auVar2 [16];
		TMPro_TMP_Text_o *pTVar3;
		Il2CppObject *__this_00;
		ulong uVar4;
		int iVar5;
		TMPro_TMP_TextInfo_o **ppTVar6;
		TMPro_Examples_TextConsoleSimulator_o *pTVar7;
		undefined1 auVar8 [16];

		auVar8._8_8_ = method;
		auVar8._0_8_ = this;
		iVar5 = this.__1__state;
		pTVar7 = this.__4__this;
		if (iVar5 == 2) {
			this.__1__state = -1;
		LAB_026b7ea4:
			if (pTVar7 == null) goto LAB_026b7f70;
			if (pTVar7.hasTextChanged == false) {
				iVar5 = this._totalVisibleCharacters_5__3;
			}
			else {
				if (this._textInfo_5__2 == null) goto LAB_026b7f70;
				iVar5 = this._textInfo_5__2.characterCount;
				this._totalVisibleCharacters_5__3 = iVar5;
				pTVar7.hasTextChanged = false;
			}
			uVar4 = (ulong)(uint)this._visibleCount_5__4;
			if (iVar5 < this._visibleCount_5__4) {
				__this_00 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
				UnityEngine_WaitForSeconds.ctor(__this_00,1.0);
				this.__2__current = __this_00;
				func_0x026009b8(&this.__2__current,__this_00);
				iVar5 = 1;
				goto LAB_026b7f5c;
			}
		}
		else {
			if (iVar5 != 1) {
				if (iVar5 != 0) {
					return false;
				}
				pTVar3 = this.textComponent;
				this.__1__state = -1;
				auVar2._8_8_ = 0;
				auVar2._0_8_ = auVar8._8_8_;
				auVar8 = auVar2 << 0x40;
				if (pTVar3 == null) goto LAB_026b7f70;
				auVar8 = (*(pTVar3.klass.vtable)._106_ForceMeshUpdate.methodPtr) (pTVar3,0,0,(pTVar3.klass.vtable)._106_ForceMeshUpdate.method);
				if (this.textComponent == null) goto LAB_026b7f70;
				ppTVar6 = &this._textInfo_5__2;
				*ppTVar6 = *(TMPro_TMP_TextInfo_o **)&(this.textComponent.m_margin).z;
				auVar8 = func_0x026009b8(ppTVar6);
				if (*ppTVar6 == null) goto LAB_026b7f70;
				this._totalVisibleCharacters_5__3 = (*ppTVar6).characterCount;
				this._visibleCount_5__4 = 0;
				goto LAB_026b7ea4;
			}
			uVar4 = 0;
			this.__1__state = -1;
			this._visibleCount_5__4 = 0;
		}
		auVar1._8_8_ = 0;
		auVar1._0_8_ = uVar4;
		auVar8 = auVar1 << 0x40;
		if (this.textComponent != null) {
			TMPro_TMP_Text.set_maxVisibleCharacters(this.textComponent,(int)uVar4);
			this.__2__current = 0x0;
			this._visibleCount_5__4 = this._visibleCount_5__4 + 1;
			func_0x026009b8(&this.__2__current,0);
			iVar5 = 2;
		LAB_026b7f5c:
			this.__1__state = iVar5;
			return true;
		}
		LAB_026b7f70:
		ThrowNullReferenceException(auVar8._0_8_,auVar8._8_8_);
	}

	[DebuggerHidden]
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current()
	{
		return this.__2__current;
	}

	[DebuggerHidden]
	private void System.Collections.IEnumerator.Reset()
	{
		System_NotSupportedException_o *__this_00;
		undefined8 uVar1;

		func_0x02600a20(&System_NotSupportedException_TypeInfo);
		__this_00 = func_0x02600c80();
		System_NotSupportedException.ctor(__this_00);
		uVar1 = func_0x02600a20(& Method_TMPro_Examples_TextConsoleSimulator_<RevealCharacters>d__7_System_Collections_IEnumerator_Reset__);
		FUN_02600b5c(__this_00,uVar1);
	}

	[DebuggerHidden]
	private object System.Collections.IEnumerator.get_Current()
	{
		return this.__2__current;
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class TextConsoleSimulator.<RevealWords>d__8 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 53
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public TMP_Text textComponent; // 0x20
	private int <totalWordCount>5__2; // 0x28
	private int <totalVisibleCharacters>5__3; // 0x2C
	private int <counter>5__4; // 0x30
	private int <visibleCount>5__5; // 0x34

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	public void .ctor(int <>1__state)
	{
		System_Object.ctor(this);
		this.__1__state = __1__state;
		return;
	}

	[DebuggerHidden]
	private void System.IDisposable.Dispose()
	{
		return;
	}

	private bool MoveNext()
	{
		int iVar1;
		TMPro_TMP_Text_o *pTVar2;
		Il2CppObject *__this_00;
		int iVar3;
		int iVar4;
		int iVar5;
		long lVar6;
		undefined1 auVar7 [16];

		auVar7._8_8_ = method;
		auVar7._0_8_ = this;
		iVar5 = this.__1__state;
		if (iVar5 == 2) {
			iVar3 = this._counter_5__4;
			iVar5 = this._totalWordCount_5__2;
			this.__1__state = -1;
		LAB_026b8068:
			iVar4 = iVar5 + 1;
			iVar1 = 0;
			if (iVar4 != 0) {
				iVar1 = iVar3 / iVar4;
			}
			iVar3 = iVar3 - iVar1 * iVar4;
			iVar4 = 0;
			if (iVar3 == 0) {
		LAB_026b80dc:
				this._visibleCount_5__5 = iVar4;
			}
			else {
				if (iVar3 < iVar5) {
					if (((this.textComponent == null) || (lVar6 = *(long *)&(this.textComponent.m_margin).z, lVar6 == 0)) || (lVar6 = *(long *)(lVar6 + 0x40), lVar6 == 0)) goto LAB_026b818c;
					if (*(uint *)(lVar6 + 0x18) <= (uint)((long)iVar3 + -1)) {
						ThrowIndexOutOfRangeException(auVar7._0_8_,auVar7._8_8_);
					}
					iVar4 = *(int *)(lVar6 + ((long)iVar3 + -1) * 0x18 + 0x2c) + 1;
					goto LAB_026b80dc;
				}
				if (iVar3 == iVar5) {
					iVar4 = this._totalVisibleCharacters_5__3;
					goto LAB_026b80dc;
				}
			}
			if (this.textComponent == null) {
		LAB_026b818c:
				ThrowNullReferenceException();
			}
			TMPro_TMP_Text.set_maxVisibleCharacters(this.textComponent,this._visibleCount_5__5);
			if (this._totalVisibleCharacters_5__3 <= this._visibleCount_5__5) {
				__this_00 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
				UnityEngine_WaitForSeconds.ctor(__this_00,1.0);
				this.__2__current = __this_00;
				iVar5 = 1;
				goto LAB_026b8170;
			}
		}
		else {
			if (iVar5 != 1) {
				if (iVar5 != 0) {
					return false;
				}
				pTVar2 = this.textComponent;
				this.__1__state = -1;
				if (pTVar2 == null) goto LAB_026b818c;
				auVar7 = (*(pTVar2.klass.vtable)._106_ForceMeshUpdate.methodPtr) (pTVar2,0,0,(pTVar2.klass.vtable)._106_ForceMeshUpdate.method);
				if ((this.textComponent == null) || (lVar6 = *(long *)&(this.textComponent.m_margin).z, lVar6 == 0)) goto LAB_026b818c;
				iVar5 = *(int *)(lVar6 + 0x24);
				iVar3 = 0;
				this._totalWordCount_5__2 = iVar5;
				iVar4 = *(int *)(lVar6 + 0x18);
				this._counter_5__4 = 0;
				this._visibleCount_5__5 = 0;
				this._totalVisibleCharacters_5__3 = iVar4;
				goto LAB_026b8068;
			}
			this.__1__state = -1;
		}
		this._counter_5__4 = this._counter_5__4 + 1;
		__this_00 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
		UnityEngine_WaitForSeconds.ctor(__this_00,0.1);
		this.__2__current = __this_00;
		iVar5 = 2;
		LAB_026b8170:
		func_0x026009b8(&this.__2__current,__this_00);
		this.__1__state = iVar5;
		return true;
	}

	[DebuggerHidden]
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current()
	{
		return this.__2__current;
	}

	[DebuggerHidden]
	private void System.Collections.IEnumerator.Reset()
	{
		System_NotSupportedException_o *__this_00;
		undefined8 uVar1;

		func_0x02600a20(&System_NotSupportedException_TypeInfo);
		__this_00 = func_0x02600c80();
		System_NotSupportedException.ctor(__this_00);
		uVar1 = func_0x02600a20(& Method_TMPro_Examples_TextConsoleSimulator_<RevealWords>d__8_System_Collections_IEnumerator_Reset__);
		FUN_02600b5c(__this_00,uVar1);
	}

	[DebuggerHidden]
	private object System.Collections.IEnumerator.get_Current()
	{
		return this.__2__current;
	}
}

// Namespace: TMPro.Examples
public class TextConsoleSimulator : MonoBehaviour // TypeDefIndex: 54
{
	// Fields
	private TMP_Text m_TextComponent; // 0x20
	private bool hasTextChanged; // 0x28

	// Methods

	private void Awake()
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		UnityEngine_GameObject_o *__this_00;
		TMPro_TMP_Text_o *pTVar4;
		TMPro_TMP_Text_o **ppTVar5;

		__this_00 = UnityEngine_Component.get_gameObject(this);
		if (__this_00 != null) {
			pTVar4 =  UnityEngine_GameObject.GetComponent<object>(__this_00, Method_UnityEngine_GameObject_GetComponent<TMP_Text>__);
			ppTVar5 = &this.m_TextComponent;
			*ppTVar5 = pTVar4;
			if (iRam0000000006032b30 != 0) {
				puVar1 = (ulong *)(((ulong)ppTVar5 >> 0x12 & 0x7fff) * 8 + 0x5e66b08);
				do {
					cVar2 = '\x01';
					bVar3 = (bool)ExclusiveMonitorPass(puVar1,0x10);
					if (bVar3) {
						*puVar1 = *puVar1 | 1L << ((ulong)ppTVar5 >> 0xc & 0x3f);
						cVar2 = ExclusiveMonitorsStatus();
					}
				} while (cVar2 != '\0');
			}
			return;
		}
		ThrowNullReferenceException();
	}

	private void Start()
	{
		System_Collections_IEnumerator_o *pSVar1;
		ulong uVar2;
		undefined8 uVar3;
		undefined8 uVar4;
		MethodInfo *in_x2;

		pSVar1 = TMPro_Examples_TextConsoleSimulator.RevealCharacters(this,this.m_TextComponent,in_x2);
		if (pSVar1 == null) {
			func_0x02600a20(&System_NullReferenceException_TypeInfo,0,0);
			uVar3 = func_0x02600c80();
			uVar4 = func_0x02600a20(&"routine is null");
			FUN_04b526d4(uVar3,uVar4,0);
		}
		else {
			if (pcRam0000000005e1aed0 == (code *)0x0) {
				pcRam0000000005e1aed0 = (code *)func_0x026009d0(&UNK_0116cc75 /* constant table: int[] {1953066581, 1735279993, 778399337, 1869508429} */);
			}
			uVar2 = (*pcRam0000000005e1aed0)(this);
			if ((uVar2 & 1) != 0) {
				if (pcRam0000000005e1aee0 == (code *)0x0) {
					pcRam0000000005e1aee0 = (code *)func_0x026009d0(&UNK_01178275 /* constant table: int[] {1953066581, 1735279993, 778399337, 1869508429} */);
				}
				(*pcRam0000000005e1aee0)(this,pSVar1);
				return;
			}
			func_0x02600a20(&System_ArgumentException_TypeInfo);
			uVar3 = func_0x02600c80();
			uVar4 = func_0x02600a20(&"Coroutines can only be stopped on a MonoBehaviour");
			FUN_04aa56bc(uVar3,uVar4,0);
		}
		uVar4 = func_0x02600a20(&Method_UnityEngine_MonoBehaviour_StartCoroutine__);
		FUN_02600b5c(uVar3,uVar4);
	}

	private void OnEnable()
	{
		uint uVar1;
		MethodInfo *pMVar2;
		bool bVar3;
		uint uVar4;
		System_Action_object__o *__this_00;
		undefined8 *puVar5;
		undefined8 uVar6;
		MethodInfo *extraout_x1;
		long lVar7;
		long lVar8;
		uint uVar9;
		long lVar10;
		undefined8 uVar11;
		long lVar12;
		ulong uVar13;
		int *piVar14;
		uint uVar15;
		TMPro_FastAction_Object__o *pTVar16;
		long lVar17;
		long *plVar18;
		long lVar19;
		int *piVar20;
		int iVar21;

		if ((TMPro_TMPro_EventManager_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(TMPro_TMPro_EventManager_TypeInfo,method);
		}
		pTVar16 = TMPro_TMPro_EventManager.TEXT_CHANGED_EVENT;
		__this_00 = func_0x02600c80(System_Action<Object>_TypeInfo);
		System_Action<object>.ctor(__this_00,this, (longlong)Method_TMPro_Examples_TextConsoleSimulator_ON_TEXT_CHANGED__, 0x0);
		pMVar2 = Method_TMPro_FastAction<Object>_Add__;
		if (*(System_Collections_Generic_Dictionary_object__object__o **)(pTVar16 + 0x18) == null) {
		LAB_045ec030:
			ThrowNullReferenceException();
		}
		bVar3 = System_Collections_Generic_Dictionary<object,_object>.ContainsKey(*(System_Collections_Generic_Dictionary_object__object__o **)(pTVar16 + 0x18), __this_00, *(MethodInfo_4229CF8 **) (*(long *)(*(long *)(Method_TMPro_FastAction<Object>_Add__ + 0x20) + 0xc0) + 0x18));
		if (bVar3) {
			return;
		}
		if (*(long *)(pTVar16 + 0x10) == 0) goto LAB_045ec030;
		lVar17 = *(long *)(pTVar16 + 0x18);
		uVar6 = FUN_034aa6e8(*(long *)(pTVar16 + 0x10),__this_00, *(undefined8 *)(*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x28));
		if (lVar17 == 0) goto LAB_045ec030;
		lVar8 = *(long *)(*(long *)(*(long *)(*(long *)(*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x38) + 0x20) + 0xc0) + 0x100);
		if (__this_00 == null) {
			FUN_04b6142c(5);
		}
		*(int *)(lVar17 + 0x2c) = *(int *)(lVar17 + 0x2c) + 1;
		if (*(long *)(lVar17 + 0x10) == 0) {
			FUN_0432a4a8(lVar17,0,*(undefined8 *)(*(long *)(*(long *)(lVar8 + 0x20) + 0xc0) + 0x10));
		}
		plVar18 = *(long **)(lVar17 + 0x30);
		lVar19 = *(long *)(lVar17 + 0x18);
		if (plVar18 == (long *)0x0) {
			if (__this_00 == null) goto LAB_0432a9fc;
			uVar4 = (**(code **)(__this_00.klass + 0x158)) (__this_00,*(undefined8 *)(__this_00.klass + 0x160));
		}
		else {
			lVar7 = *(long *)(*(long *)(*(long *)(lVar8 + 0x20) + 0xc0) + 8);
			if ((*(byte *)(lVar7 + 0x135) & 1) == 0) {
				lVar7 = func_0x025e34b4(lVar7);
			}
			lVar10 = *plVar18;
			uVar13 = (ulong)*(ushort *)(lVar10 + 0x12e);
			if (uVar13 != 0) {
				piVar20 = (int *)(*(long *)(lVar10 + 0xb0) + 8);
				do {
					if (*(long *)(piVar20 + -2) == lVar7) {
						puVar5 = (undefined8 *)(lVar10 + (long)(*piVar20 + 1) * 0x10 + 0x138);
						goto LAB_0432a680;
					}
					uVar13 = uVar13 - 1;
					piVar20 = piVar20 + 4;
				} while (uVar13 != 0);
			}
			puVar5 = (undefined8 *)func_0x025e35b8(plVar18,lVar7,1);
		LAB_0432a680:
			uVar4 = (*(code *)*puVar5)(plVar18,__this_00,puVar5[1]);
		}
		lVar7 = *(long *)(lVar17 + 0x10);
		if (lVar7 == 0) goto LAB_0432a9fc;
		uVar15 = *(uint *)(lVar7 + 0x18);
		uVar4 = uVar4 & 0x7fffffff;
		iVar21 = 0;
		if (uVar15 != 0) {
			iVar21 = (int)uVar4 / (int)uVar15;
		}
		uVar9 = uVar4 - iVar21 * uVar15;
		if (uVar9 < uVar15) {
			piVar20 = (int *)(lVar7 + (ulong)uVar9 * 4 + 0x20);
			uVar15 = *piVar20 - 1;
			if (plVar18 == (long *)0x0) {
				plVar18 = (long *)func_0x02d31dc0(*(undefined8 *) (*(long *)(*(long *)(lVar8 + 0x20) + 0xc0) + 0x18));
				if (lVar19 == 0) goto LAB_0432a9fc;
				uVar11 = *(undefined8 *)(lVar19 + 0x18);
				uVar9 = (uint)uVar11;
				if (uVar15 < uVar9) {
					iVar21 = 0;
					do {
						uVar9 = (uint)uVar11;
						lVar7 = (long)(int)uVar15;
						if (*(uint *)(lVar19 + (long)(int)uVar15 * 0x18 + 0x20) == uVar4) {
							if (plVar18 == (long *)0x0) goto LAB_0432a9fc;
							uVar13 = (**(code **)(*plVar18 + 0x1b8)) (plVar18,*(undefined8 *)(lVar19 + lVar7 * 0x18 + 0x28),__this_00, *(undefined8 *)(*plVar18 + 0x1c0));
							if ((uVar13 & 1) != 0) {
								if (*(uint *)(lVar19 + 0x18) <= uVar15) goto LAB_0432a9f8;
								puVar5 = (undefined8 *)(lVar19 + lVar7 * 0x18 + 0x30);
								*puVar5 = uVar6;
								goto LAB_0432a9dc;
							}
							uVar9 = *(uint *)(lVar19 + 0x18);
						}
						if (uVar9 <= uVar15) goto LAB_0432a9f8;
						uVar15 = *(uint *)(lVar19 + lVar7 * 0x18 + 0x24);
						if ((int)uVar9 <= iVar21) {
							FUN_04b72008(0);
						}
						uVar11 = *(undefined8 *)(lVar19 + 0x18);
						iVar21 = iVar21 + 1;
						uVar9 = (uint)uVar11;
					} while (uVar15 < uVar9);
				}
			}
			else {
				if (lVar19 == 0) goto LAB_0432a9fc;
				uVar11 = *(undefined8 *)(lVar19 + 0x18);
				uVar9 = (uint)uVar11;
				if (uVar15 < uVar9) {
					iVar21 = 0;
					do {
						uVar9 = (uint)uVar11;
						lVar7 = (long)(int)uVar15;
						if (*(uint *)(lVar19 + (long)(int)uVar15 * 0x18 + 0x20) == uVar4) {
							lVar10 = *(long *)(*(long *)(*(long *)(lVar8 + 0x20) + 0xc0) + 8);
							uVar11 = *(undefined8 *)(lVar19 + lVar7 * 0x18 + 0x28);
							if ((*(byte *)(lVar10 + 0x135) & 1) == 0) {
								lVar10 = func_0x025e34b4(lVar10);
							}
							lVar12 = *plVar18;
							uVar13 = (ulong)*(ushort *)(lVar12 + 0x12e);
							if (uVar13 != 0) {
								piVar14 = (int *)(*(long *)(lVar12 + 0xb0) + 8);
								do {
									if (*(long *)(piVar14 + -2) == lVar10) {
										puVar5 = (undefined8 *)(lVar12 + (long)*piVar14 * 0x10 + 0x138);
										goto LAB_0432a768;
									}
									uVar13 = uVar13 - 1;
									piVar14 = piVar14 + 4;
								} while (uVar13 != 0);
							}
							puVar5 = (undefined8 *)func_0x025e35b8(plVar18,lVar10,0);
		LAB_0432a768:
							uVar13 = (*(code *)*puVar5)(plVar18,uVar11,__this_00,puVar5[1]);
							if ((uVar13 & 1) != 0) {
								if (uVar15 < *(uint *)(lVar19 + 0x18)) {
									puVar5 = (undefined8 *)(lVar19 + lVar7 * 0x18 + 0x30);
									*puVar5 = uVar6;
		LAB_0432a9dc:
									func_0x026009b8(puVar5,uVar6);
									return;
								}
								goto LAB_0432a9f8;
							}
							uVar9 = *(uint *)(lVar19 + 0x18);
						}
						if (uVar9 <= uVar15) goto LAB_0432a9f8;
						uVar15 = *(uint *)(lVar19 + lVar7 * 0x18 + 0x24);
						if ((int)uVar9 <= iVar21) {
							FUN_04b72008(0);
						}
						uVar11 = *(undefined8 *)(lVar19 + 0x18);
						iVar21 = iVar21 + 1;
						uVar9 = (uint)uVar11;
					} while (uVar15 < uVar9);
				}
			}
			if (*(int *)(lVar17 + 0x28) < 1) {
				uVar15 = *(uint *)(lVar17 + 0x20);
				if (uVar15 == uVar9) {
					FUN_0432adb4(lVar17,*(undefined8 *)(*(long *)(*(long *)(lVar8 + 0x20) + 0xc0) + 0x1a0));
					lVar8 = *(long *)(lVar17 + 0x10);
					*(uint *)(lVar17 + 0x20) = uVar15 + 1;
					if (lVar8 == 0) goto LAB_0432a9fc;
					uVar9 = *(uint *)(lVar8 + 0x18);
					iVar21 = 0;
					if (uVar9 != 0) {
						iVar21 = (int)uVar4 / (int)uVar9;
					}
					uVar1 = uVar4 - iVar21 * uVar9;
					if (uVar9 <= uVar1) goto LAB_0432a9f8;
					lVar19 = *(long *)(lVar17 + 0x18);
					piVar20 = (int *)(lVar8 + (ulong)uVar1 * 4 + 0x20);
				}
				else {
					lVar19 = *(long *)(lVar17 + 0x18);
					*(uint *)(lVar17 + 0x20) = uVar15 + 1;
				}
				if (lVar19 == 0) {
		LAB_0432a9fc:
					ThrowNullReferenceException();
				}
				if (*(uint *)(lVar19 + 0x18) <= uVar15) goto LAB_0432a9f8;
				lVar8 = (long)(int)uVar15;
			}
			else {
				*(int *)(lVar17 + 0x28) = *(int *)(lVar17 + 0x28) + -1;
				uVar15 = *(uint *)(lVar17 + 0x24);
				if (*(uint *)(lVar19 + 0x18) <= uVar15) goto LAB_0432a9f8;
				lVar8 = (long)(int)uVar15;
				*(undefined4 *)(lVar17 + 0x24) = *(undefined4 *)(lVar19 + lVar8 * 0x18 + 0x24);
			}
			lVar19 = lVar19 + lVar8 * 0x18;
			*(uint *)(lVar19 + 0x20) = uVar4;
			*(int *)(lVar19 + 0x24) = *piVar20 + -1;
			*(undefined8 *)(lVar19 + 0x28) = __this_00;
			func_0x026009b8((undefined8 *)(lVar19 + 0x28),__this_00);
			*(undefined8 *)(lVar19 + 0x30) = uVar6;
			func_0x026009b8((undefined8 *)(lVar19 + 0x30),uVar6);
			*piVar20 = uVar15 + 1;
			return;
		}
		LAB_0432a9f8:
		ThrowIndexOutOfRangeException();
	}

	private void OnDisable()
	{
		MethodInfo *pMVar1;
		bool bVar2;
		System_Action_object__o *__this_00;
		MethodInfo *extraout_x1;
		TMPro_FastAction_Object__o *pTVar3;
		Il2CppObject *pIStack_28;

		if ((TMPro_TMPro_EventManager_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(TMPro_TMPro_EventManager_TypeInfo,method);
		}
		pTVar3 = TMPro_TMPro_EventManager.TEXT_CHANGED_EVENT;
		__this_00 = func_0x02600c80(System_Action<Object>_TypeInfo);
		System_Action<object>.ctor(__this_00,this, (longlong)Method_TMPro_Examples_TextConsoleSimulator_ON_TEXT_CHANGED__, 0x0);
		pMVar1 = Method_TMPro_FastAction<Object>_Remove__;
		if (pTVar3 != null) {
			pIStack_28 = 0x0;
			if (*(System_Collections_Generic_Dictionary_object__object__o **)(pTVar3 + 0x18) != null) {
				bVar2 = System_Collections_Generic_Dictionary<object,_object>.TryGetValue(*(System_Collections_Generic_Dictionary_object__object__o **) (pTVar3 + 0x18),__this_00,&pIStack_28, *(MethodInfo_422B638 **) (*(long *)(*(long *)(Method_TMPro_FastAction<Object>_Remove__ + 0x20) + 0xc0) + 0x40));
				if (!bVar2) {
					return;
				}
				if (*(System_Collections_Generic_Dictionary_object__object__o **)(pTVar3 + 0x18) != null) {
					System_Collections_Generic_Dictionary<object,_object>.Remove(*(System_Collections_Generic_Dictionary_object__object__o **)(pTVar3 + 0x18), __this_00, *(MethodInfo_422B000 **)(*(long *)(*(long *)(pMVar1 + 0x20) + 0xc0) + 0x50));
					if (*(long *)(pTVar3 + 0x10) != 0) {
						FUN_034aabc4(*(long *)(pTVar3 + 0x10),pIStack_28, *(undefined8 *)(*(long *)(*(long *)(pMVar1 + 0x20) + 0xc0) + 0x58));
						return;
					}
				}
			}
			ThrowNullReferenceException();
		}
		ThrowNullReferenceException();
	}

	private void ON_TEXT_CHANGED(Object obj)
	{
		this.hasTextChanged = true;
		return;
	}

	[IteratorStateMachine(typeof(TextConsoleSimulator.<RevealCharacters>d__7))]
	private IEnumerator RevealCharacters(TMP_Text textComponent)
	{
		System_Collections_IEnumerator_o *__this_00;

		__this_00 =  func_0x02600c80(TMPro_Examples_TextConsoleSimulator_<RevealCharacters>d__7_TypeInfo);
		System_Object.ctor(__this_00);
		*(undefined4 *)&__this_00.field_0x10 = 0;
		*(TMPro_Examples_TextConsoleSimulator_o **)&__this_00[1].field_0x10 = this;
		func_0x026009b8(&__this_00[1].field_0x10,this);
		__this_00[1].monitor = textComponent;
		func_0x026009b8(&__this_00[1].monitor,textComponent);
		return __this_00;
	}

	[IteratorStateMachine(typeof(TextConsoleSimulator.<RevealWords>d__8))]
	private IEnumerator RevealWords(TMP_Text textComponent)
	{
		System_Collections_IEnumerator_o *__this_00;

		__this_00 =  func_0x02600c80(TMPro_Examples_TextConsoleSimulator_<RevealWords>d__8_TypeInfo);
		System_Object.ctor(__this_00);
		*(undefined4 *)&__this_00.field_0x10 = 0;
		__this_00[1].monitor = textComponent;
		func_0x026009b8(&__this_00[1].monitor,textComponent);
		return __this_00;
	}

	public void .ctor()
	{
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return;
	}
}

