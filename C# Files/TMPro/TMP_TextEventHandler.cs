// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
[Serializable]
public class TMP_TextEventHandler.CharacterSelectionEvent : UnityEvent<char, int> // TypeDefIndex: 27
{
	// Methods

	public void .ctor()
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		System_Object_array **ppSVar4;

		ppSVar4 = &this.m_InvokeArray;
		*ppSVar4 = 0x0;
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
}

// Namespace: 
[Serializable]
public class TMP_TextEventHandler.SpriteSelectionEvent : UnityEvent<char, int> // TypeDefIndex: 28
{
	// Methods

	public void .ctor()
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		System_Object_array **ppSVar4;

		ppSVar4 = &this.m_InvokeArray;
		*ppSVar4 = 0x0;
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
}

// Namespace: 
[Serializable]
public class TMP_TextEventHandler.WordSelectionEvent : UnityEvent<string, int, int> // TypeDefIndex: 29
{
	// Methods

	public void .ctor()
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		System_Object_array **ppSVar4;

		ppSVar4 = &this.m_InvokeArray;
		*ppSVar4 = 0x0;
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
}

// Namespace: 
[Serializable]
public class TMP_TextEventHandler.LineSelectionEvent : UnityEvent<string, int, int> // TypeDefIndex: 30
{
	// Methods

	public void .ctor()
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		System_Object_array **ppSVar4;

		ppSVar4 = &this.m_InvokeArray;
		*ppSVar4 = 0x0;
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
}

// Namespace: 
[Serializable]
public class TMP_TextEventHandler.LinkSelectionEvent : UnityEvent<string, string, int> // TypeDefIndex: 31
{
	// Methods

	public void .ctor()
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		System_Object_array **ppSVar4;

		ppSVar4 = &this.m_InvokeArray;
		*ppSVar4 = 0x0;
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
}

// Namespace: TMPro
public class TMP_TextEventHandler : MonoBehaviour, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler // TypeDefIndex: 32
{
	// Fields
	[SerializeField]
	private TMP_TextEventHandler.CharacterSelectionEvent m_OnCharacterSelection; // 0x20
	[SerializeField]
	private TMP_TextEventHandler.SpriteSelectionEvent m_OnSpriteSelection; // 0x28
	[SerializeField]
	private TMP_TextEventHandler.WordSelectionEvent m_OnWordSelection; // 0x30
	[SerializeField]
	private TMP_TextEventHandler.LineSelectionEvent m_OnLineSelection; // 0x38
	[SerializeField]
	private TMP_TextEventHandler.LinkSelectionEvent m_OnLinkSelection; // 0x40
	private TMP_Text m_TextComponent; // 0x48
	private Camera m_Camera; // 0x50
	private Canvas m_Canvas; // 0x58
	private int m_selectedLink; // 0x60
	private int m_lastCharIndex; // 0x64
	private int m_lastWordIndex; // 0x68
	private int m_lastLineIndex; // 0x6C

	// Properties
	public TMP_TextEventHandler.CharacterSelectionEvent onCharacterSelection { get; set; }
	public TMP_TextEventHandler.SpriteSelectionEvent onSpriteSelection { get; set; }
	public TMP_TextEventHandler.WordSelectionEvent onWordSelection { get; set; }
	public TMP_TextEventHandler.LineSelectionEvent onLineSelection { get; set; }
	public TMP_TextEventHandler.LinkSelectionEvent onLinkSelection { get; set; }

	// Methods

	public TMP_TextEventHandler.CharacterSelectionEvent get_onCharacterSelection()
	{
		return this.m_OnCharacterSelection;
	}

	public void set_onCharacterSelection(TMP_TextEventHandler.CharacterSelectionEvent value)
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		TMPro_TMP_TextEventHandler_CharacterSelectionEvent_o **ppTVar4;

		ppTVar4 = &this.m_OnCharacterSelection;
		*ppTVar4 = value;
		if (iRam0000000006032b30 != 0) {
			puVar1 = (ulong *)(((ulong)ppTVar4 >> 0x12 & 0x7fff) * 8 + 0x5e66b08);
			do {
				cVar2 = '\x01';
				bVar3 = (bool)ExclusiveMonitorPass(puVar1,0x10);
				if (bVar3) {
					*puVar1 = *puVar1 | 1L << ((ulong)ppTVar4 >> 0xc & 0x3f);
					cVar2 = ExclusiveMonitorsStatus();
				}
			} while (cVar2 != '\0');
		}
		return;
	}

	public TMP_TextEventHandler.SpriteSelectionEvent get_onSpriteSelection()
	{
		return this.m_OnSpriteSelection;
	}

	public void set_onSpriteSelection(TMP_TextEventHandler.SpriteSelectionEvent value)
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		TMPro_TMP_TextEventHandler_SpriteSelectionEvent_o **ppTVar4;

		ppTVar4 = &this.m_OnSpriteSelection;
		*ppTVar4 = value;
		if (iRam0000000006032b30 != 0) {
			puVar1 = (ulong *)(((ulong)ppTVar4 >> 0x12 & 0x7fff) * 8 + 0x5e66b08);
			do {
				cVar2 = '\x01';
				bVar3 = (bool)ExclusiveMonitorPass(puVar1,0x10);
				if (bVar3) {
					*puVar1 = *puVar1 | 1L << ((ulong)ppTVar4 >> 0xc & 0x3f);
					cVar2 = ExclusiveMonitorsStatus();
				}
			} while (cVar2 != '\0');
		}
		return;
	}

	public TMP_TextEventHandler.WordSelectionEvent get_onWordSelection()
	{
		return this.m_OnWordSelection;
	}

	public void set_onWordSelection(TMP_TextEventHandler.WordSelectionEvent value)
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		TMPro_TMP_TextEventHandler_WordSelectionEvent_o **ppTVar4;

		ppTVar4 = &this.m_OnWordSelection;
		*ppTVar4 = value;
		if (iRam0000000006032b30 != 0) {
			puVar1 = (ulong *)(((ulong)ppTVar4 >> 0x12 & 0x7fff) * 8 + 0x5e66b08);
			do {
				cVar2 = '\x01';
				bVar3 = (bool)ExclusiveMonitorPass(puVar1,0x10);
				if (bVar3) {
					*puVar1 = *puVar1 | 1L << ((ulong)ppTVar4 >> 0xc & 0x3f);
					cVar2 = ExclusiveMonitorsStatus();
				}
			} while (cVar2 != '\0');
		}
		return;
	}

	public TMP_TextEventHandler.LineSelectionEvent get_onLineSelection()
	{
		return this.m_OnLineSelection;
	}

	public void set_onLineSelection(TMP_TextEventHandler.LineSelectionEvent value)
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		TMPro_TMP_TextEventHandler_LineSelectionEvent_o **ppTVar4;

		ppTVar4 = &this.m_OnLineSelection;
		*ppTVar4 = value;
		if (iRam0000000006032b30 != 0) {
			puVar1 = (ulong *)(((ulong)ppTVar4 >> 0x12 & 0x7fff) * 8 + 0x5e66b08);
			do {
				cVar2 = '\x01';
				bVar3 = (bool)ExclusiveMonitorPass(puVar1,0x10);
				if (bVar3) {
					*puVar1 = *puVar1 | 1L << ((ulong)ppTVar4 >> 0xc & 0x3f);
					cVar2 = ExclusiveMonitorsStatus();
				}
			} while (cVar2 != '\0');
		}
		return;
	}

	public TMP_TextEventHandler.LinkSelectionEvent get_onLinkSelection()
	{
		return this.m_OnLinkSelection;
	}

	public void set_onLinkSelection(TMP_TextEventHandler.LinkSelectionEvent value)
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		TMPro_TMP_TextEventHandler_LinkSelectionEvent_o **ppTVar4;

		ppTVar4 = &this.m_OnLinkSelection;
		*ppTVar4 = value;
		if (iRam0000000006032b30 != 0) {
			puVar1 = (ulong *)(((ulong)ppTVar4 >> 0x12 & 0x7fff) * 8 + 0x5e66b08);
			do {
				cVar2 = '\x01';
				bVar3 = (bool)ExclusiveMonitorPass(puVar1,0x10);
				if (bVar3) {
					*puVar1 = *puVar1 | 1L << ((ulong)ppTVar4 >> 0xc & 0x3f);
					cVar2 = ExclusiveMonitorsStatus();
				}
			} while (cVar2 != '\0');
		}
		return;
	}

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

	private void LateUpdate()
	{
		ushort *puVar1;
		int iVar2;
		bool bVar3;
		uint uVar4;
		UnityEngine_RectTransform_o *rectTransform;
		System_String_o *pSVar5;
		System_Char_array *val;
		System_String_o *linkText;
		MethodInfo *method_00;
		MethodInfo *in_x4;
		long lVar6;
		ulong uVar7;
		long lVar8;
		uint uVar9;
		uint uVar10;
		TMPro_TMP_Text_o *pTVar11;
		UnityEngine_Camera_o *pUVar12;
		UnityEngine_Vector3_o UVar13;
		TMPro_TMP_LinkInfo_o TStack_90;
		TMPro_TMP_WordInfo_o TStack_60;

		TStack_60.textComponent = 0x0;
		TStack_60.firstCharacterIndex = 0;
		TStack_60.lastCharacterIndex = 0;
		TStack_60.characterCount = 0;
		TStack_60._20_4_ = 0;
		TStack_90.linkID = 0x0;
		TStack_90.hashCode = 0;
		TStack_90.linkIdFirstCharacterIndex = 0;
		TStack_90.textComponent = 0x0;
		TStack_90.linkTextLength = 0;
		TStack_90._28_4_ = 0;
		TStack_90.linkIdLength = 0;
		TStack_90.linkTextfirstCharacterIndex = 0;
		if (this.m_TextComponent != null) {
			rectTransform = TMPro_TMP_Text.get_rectTransform(this.m_TextComponent);
			UVar13 = UnityEngine_Input.get_mousePosition();
			pUVar12 = this.m_Camera;
			if ((TMPro_TMP_TextUtilities_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar3 = TMPro_TMP_TextUtilities.IsIntersectingRectTransform(rectTransform,UVar13,pUVar12);
			if (bVar3) {
				pTVar11 = this.m_TextComponent;
				UVar13 = UnityEngine_Input.get_mousePosition();
				pUVar12 = this.m_Camera;
				if ((TMPro_TMP_TextUtilities_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				method_00 = 0x0;
				uVar4 = TMPro_TMP_TextUtilities.FindIntersectingCharacter(pTVar11,UVar13,pUVar12,true);
				if ((uVar4 != 0xffffffff) && (uVar4 != this.m_lastCharIndex)) {
					this.m_lastCharIndex = uVar4;
					if ((this.m_TextComponent == null) || ((lVar6 = *(long *)&(this.m_TextComponent.m_margin).z, lVar6 == 0 || (lVar6 = *(long *)(lVar6 + 0x38), lVar6 == 0)))) goto LAB_026b3564;
					if (*(uint *)(lVar6 + 0x18) <= uVar4) goto LAB_026b3568;
					lVar6 = lVar6 + (long)(int)uVar4 * 0x178;
					iVar2 = *(int *)(lVar6 + 0x2c);
					puVar1 = (ushort *)(lVar6 + 0x20);
					if (iVar2 == 1) {
						TMPro_TMP_TextEventHandler.SendOnSpriteSelection(this,*puVar1,uVar4,method_00);
					}
					else if (iVar2 == 0) {
						TMPro_TMP_TextEventHandler.SendOnCharacterSelection(this,*puVar1,uVar4,method_00);
					}
				}
				pTVar11 = this.m_TextComponent;
				UVar13 = UnityEngine_Input.get_mousePosition();
				pUVar12 = this.m_Camera;
				if ((TMPro_TMP_TextUtilities_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				uVar4 = TMPro_TMP_TextUtilities.FindIntersectingWord(pTVar11,UVar13,pUVar12);
				if ((uVar4 != 0xffffffff) && (uVar4 != this.m_lastWordIndex)) {
					this.m_lastWordIndex = uVar4;
					if ((this.m_TextComponent == null) || ((lVar6 = *(long *)&(this.m_TextComponent.m_margin).z, lVar6 == 0 || (lVar6 = *(long *)(lVar6 + 0x40), lVar6 == 0)))) goto LAB_026b3564;
					if (*(uint *)(lVar6 + 0x18) <= uVar4) goto LAB_026b3568;
					lVar6 = lVar6 + (long)(int)uVar4 * 0x18;
					TStack_60._16_8_ = *(undefined8 *)(lVar6 + 0x30);
					TStack_60._8_8_ = *(undefined8 *)(lVar6 + 0x28);
					TStack_60.textComponent = *(TMPro_TMP_Text_o **)(lVar6 + 0x20);
					pSVar5 = TMPro_TMP_WordInfo.GetWord(&TStack_60);
					TMPro_TMP_TextEventHandler.SendOnWordSelection(this,pSVar5,TStack_60.firstCharacterIndex,TStack_60.characterCount,in_x4);
				}
				pTVar11 = this.m_TextComponent;
				UVar13 = UnityEngine_Input.get_mousePosition();
				pUVar12 = this.m_Camera;
				if ((TMPro_TMP_TextUtilities_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				uVar4 = TMPro_TMP_TextUtilities.FindIntersectingLine(pTVar11,UVar13,pUVar12);
				if ((uVar4 != 0xffffffff) && (uVar4 != this.m_lastLineIndex)) {
					this.m_lastLineIndex = uVar4;
					if ((this.m_TextComponent == null) || ((lVar6 = *(long *)&(this.m_TextComponent.m_margin).z, lVar6 == 0 || (lVar6 = *(long *)(lVar6 + 0x50), lVar6 == 0)))) goto LAB_026b3564;
					if (*(uint *)(lVar6 + 0x18) <= uVar4) goto LAB_026b3568;
					lVar6 = lVar6 + (long)(int)uVar4 * 0x5c;
					uVar4 = *(uint *)(lVar6 + 0x24);
					iVar2 = *(int *)(lVar6 + 0x34);
					val = func_0x02600adc(char_.TypeInfo,(ulong)uVar4);
					if (0 < (int)uVar4) {
						if (this.m_TextComponent == null) goto LAB_026b3564;
						lVar6 = *(long *)&(this.m_TextComponent.m_margin).z;
						uVar7 = 0;
						do {
							if ((lVar6 == 0) || (lVar8 = *(long *)(lVar6 + 0x38), lVar8 == 0)) goto LAB_026b3564;
							uVar10 = (uint)*(undefined8 *)(lVar8 + 0x18);
							if ((long)(int)uVar10 <= (long)uVar7) break;
							uVar9 = iVar2 + (int)uVar7;
							if (uVar10 <= uVar9) goto LAB_026b3568;
							if (val == null) goto LAB_026b3564;
							if ((uint)val.Length <= uVar7) goto LAB_026b3568;
							val[uVar7] = *(ushort *)(lVar8 + (long)(int)uVar9 * 0x178 + 0x20);
							uVar7 = uVar7 + 1;
						} while (uVar4 != uVar7);
					}
					pSVar5 = System_String.CreateString(0x0,val);
					TMPro_TMP_TextEventHandler.SendOnLineSelection(this,pSVar5,iVar2,uVar4,in_x4);
				}
				pTVar11 = this.m_TextComponent;
				UVar13 = UnityEngine_Input.get_mousePosition();
				pUVar12 = this.m_Camera;
				if ((TMPro_TMP_TextUtilities_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				uVar4 = TMPro_TMP_TextUtilities.FindIntersectingLink(pTVar11,UVar13,pUVar12);
				if ((uVar4 != 0xffffffff) && (uVar4 != this.m_selectedLink)) {
					this.m_selectedLink = uVar4;
					if ((this.m_TextComponent == null) || ((lVar6 = *(long *)&(this.m_TextComponent.m_margin).z, lVar6 == 0 || (lVar6 = *(long *)(lVar6 + 0x48), lVar6 == 0)))) goto LAB_026b3564;
					if (*(uint *)(lVar6 + 0x18) <= uVar4) {
		LAB_026b3568:
						ThrowIndexOutOfRangeException();
					}
					lVar6 = lVar6 + (long)(int)uVar4 * 0x28;
					TStack_90.linkID = *(System_Char_array **)(lVar6 + 0x40);
					TStack_90._8_8_ = *(undefined8 *)(lVar6 + 0x28);
					TStack_90.textComponent = *(TMPro_TMP_Text_o **)(lVar6 + 0x20);
					TStack_90._24_8_ = *(undefined8 *)(lVar6 + 0x38);
					TStack_90._16_8_ = *(undefined8 *)(lVar6 + 0x30);
					pSVar5 = TMPro_TMP_LinkInfo.GetLinkID(&TStack_90);
					linkText = TMPro_TMP_LinkInfo.GetLinkText(&TStack_90);
					TMPro_TMP_TextEventHandler.SendOnLinkSelection(this,pSVar5,linkText,uVar4,in_x4);
				}
			}
			else {
				this.m_selectedLink = -1;
				this.m_lastCharIndex = -1;
				this.m_lastWordIndex = -1;
				this.m_lastLineIndex = -1;
			}
			return;
		}
		LAB_026b3564:
		ThrowNullReferenceException();
	}

	public void OnPointerEnter(PointerEventData eventData)
	{
		return;
	}

	public void OnPointerExit(PointerEventData eventData)
	{
		return;
	}

	private void SendOnCharacterSelection(char character, int characterIndex)
	{
		System_Object_array **ppSVar1;
		byte bVar2;
		MethodInfo *pMVar3;
		TMPro_TMP_TextEventHandler_CharacterSelectionEvent_o *pTVar4;
		System_Collections_Generic_List_object__o *__this_00;
		Il2CppObject *pIVar5;
		Il2CppObject *pIVar6;
		long lVar7;
		undefined8 uVar8;
		Il2CppClass *pIVar9;
		int index;
		System_Object_array *pSVar10;
		int iStack_68;
		ushort auStack_64 [2];

		pMVar3 = Method_UnityEngine_Events_UnityEvent<char,_int>_Invoke__;
		pTVar4 = this.m_OnCharacterSelection;
		if (pTVar4 == null) {
			return;
		}
		if ((pTVar4 != null) && (__this_00 = FUN_054720fc(pTVar4,0), __this_00 != null)) {
			if (0 < __this_00._size) {
				index = 0;
				ppSVar1 = &pTVar4.m_InvokeArray;
				do {
					pIVar5 = System_Collections_Generic_List<object>.get_Item(__this_00,index,  Method_System_Collections_Generic_List<BaseInvokableCall>_get_Item__);
					pIVar9 = *(Il2CppClass **)(*(long *)(*(long *)(pMVar3 + 0x20) + 0xc0) + 0x30);
					if (((pIVar9._2).field_0x6d & 1) == 0) {
						pIVar9 = func_0x025e34b4(pIVar9);
					}
					if (pIVar5 == null) {
		LAB_03bed6ec:
						pIVar5 = System_Collections_Generic_List<object>.get_Item(__this_00,index,  Method_System_Collections_Generic_List<BaseInvokableCall>_get_Item__);
						if (pIVar5 != null) {
							if (((byte)UnityEngine_Events_InvokableCall_TypeInfo[0x130] <= (pIVar5.klass._2).naturalAligment) && ((pIVar5.klass._2).typeHierarchy [(ulong)(byte)UnityEngine_Events_InvokableCall_TypeInfo[0x130] - 1] == UnityEngine_Events_InvokableCall_TypeInfo)) {
								FUN_054705cc(pIVar5,0);
								goto LAB_03bed830;
							}
						}
						pIVar5 = System_Collections_Generic_List<object>.get_Item(__this_00,index,  Method_System_Collections_Generic_List<BaseInvokableCall>_get_Item__);
						pSVar10 = *ppSVar1;
						if (pSVar10 == null) {
							pSVar10 = func_0x02600adc(object___TypeInfo,2);
							*ppSVar1 = pSVar10;
							func_0x026009b8(ppSVar1,pSVar10);
							pSVar10 = *ppSVar1;
						}
						auStack_64[0] = character;
						pIVar6 =  func_0x02600b74(*(undefined8 *) (*(long *)(*(long *)(pMVar3 + 0x20) + 0xc0) + 0x48),auStack_64);
						if (pSVar10 == null) goto LAB_03bed890;
						if ((pIVar6 != null) && (lVar7 = func_0x02600b70(pIVar6,(((pSVar10.obj).klass)._1).element_class), lVar7 == 0)) {
		LAB_03bed898:
							uVar8 = func_0x02600cac();
							FUN_02600b5c(uVar8,0);
						}
						if ((int)pSVar10.Length == 0) {
		LAB_03bed894:
							ThrowIndexOutOfRangeException();
						}
						pSVar10[0] = pIVar6;
						func_0x026009b8(pSVar10.m_Items,pIVar6);
						pSVar10 = *ppSVar1;
						iStack_68 = characterIndex;
						pIVar6 =  func_0x02600b74(*(undefined8 *) (*(long *)(*(long *)(pMVar3 + 0x20) + 0xc0) + 0x50),&iStack_68);
						if (pSVar10 == null) goto LAB_03bed890;
						if ((pIVar6 != null) && (lVar7 = func_0x02600b70(pIVar6,(((pSVar10.obj).klass)._1).element_class), lVar7 == 0)) goto LAB_03bed898;
						if ((uint)pSVar10.Length < 2) goto LAB_03bed894;
						pSVar10[1] = pIVar6;
						func_0x026009b8(pSVar10.m_Items + 1,pIVar6);
						if (pIVar5 == null) goto LAB_03bed890;
						(*pIVar5.klass.vtable[4].methodPtr)(pIVar5,*ppSVar1,pIVar5.klass.vtable[4].method);
					}
					else {
						bVar2 = (pIVar9._2).naturalAligment;
						if (((pIVar5.klass._2).naturalAligment < bVar2) || ((pIVar5.klass._2).typeHierarchy[(ulong)bVar2 - 1] != pIVar9)) goto LAB_03bed6ec;
						FUN_0478f7e4(pIVar5,character,characterIndex, *(undefined8 *)(*(long *)(*(long *)(pMVar3 + 0x20) + 0xc0) + 0x58));
					}
		LAB_03bed830:
					index = index + 1;
				} while (index < __this_00._size);
			}
			return;
		}
		LAB_03bed890:
		ThrowNullReferenceException();
	}

	private void SendOnSpriteSelection(char character, int characterIndex)
	{
		System_Object_array **ppSVar1;
		byte bVar2;
		MethodInfo *pMVar3;
		TMPro_TMP_TextEventHandler_SpriteSelectionEvent_o *pTVar4;
		System_Collections_Generic_List_object__o *__this_00;
		Il2CppObject *pIVar5;
		Il2CppObject *pIVar6;
		long lVar7;
		undefined8 uVar8;
		Il2CppClass *pIVar9;
		int index;
		System_Object_array *pSVar10;
		int iStack_68;
		ushort auStack_64 [2];

		pMVar3 = Method_UnityEngine_Events_UnityEvent<char,_int>_Invoke__;
		pTVar4 = this.m_OnSpriteSelection;
		if (pTVar4 == null) {
			return;
		}
		if ((pTVar4 != null) && (__this_00 = FUN_054720fc(pTVar4,0), __this_00 != null)) {
			if (0 < __this_00._size) {
				index = 0;
				ppSVar1 = &pTVar4.m_InvokeArray;
				do {
					pIVar5 = System_Collections_Generic_List<object>.get_Item(__this_00,index,  Method_System_Collections_Generic_List<BaseInvokableCall>_get_Item__);
					pIVar9 = *(Il2CppClass **)(*(long *)(*(long *)(pMVar3 + 0x20) + 0xc0) + 0x30);
					if (((pIVar9._2).field_0x6d & 1) == 0) {
						pIVar9 = func_0x025e34b4(pIVar9);
					}
					if (pIVar5 == null) {
		LAB_03bed6ec:
						pIVar5 = System_Collections_Generic_List<object>.get_Item(__this_00,index,  Method_System_Collections_Generic_List<BaseInvokableCall>_get_Item__);
						if (pIVar5 != null) {
							if (((byte)UnityEngine_Events_InvokableCall_TypeInfo[0x130] <= (pIVar5.klass._2).naturalAligment) && ((pIVar5.klass._2).typeHierarchy [(ulong)(byte)UnityEngine_Events_InvokableCall_TypeInfo[0x130] - 1] == UnityEngine_Events_InvokableCall_TypeInfo)) {
								FUN_054705cc(pIVar5,0);
								goto LAB_03bed830;
							}
						}
						pIVar5 = System_Collections_Generic_List<object>.get_Item(__this_00,index,  Method_System_Collections_Generic_List<BaseInvokableCall>_get_Item__);
						pSVar10 = *ppSVar1;
						if (pSVar10 == null) {
							pSVar10 = func_0x02600adc(object___TypeInfo,2);
							*ppSVar1 = pSVar10;
							func_0x026009b8(ppSVar1,pSVar10);
							pSVar10 = *ppSVar1;
						}
						auStack_64[0] = character;
						pIVar6 =  func_0x02600b74(*(undefined8 *) (*(long *)(*(long *)(pMVar3 + 0x20) + 0xc0) + 0x48),auStack_64);
						if (pSVar10 == null) goto LAB_03bed890;
						if ((pIVar6 != null) && (lVar7 = func_0x02600b70(pIVar6,(((pSVar10.obj).klass)._1).element_class), lVar7 == 0)) {
		LAB_03bed898:
							uVar8 = func_0x02600cac();
							FUN_02600b5c(uVar8,0);
						}
						if ((int)pSVar10.Length == 0) {
		LAB_03bed894:
							ThrowIndexOutOfRangeException();
						}
						pSVar10[0] = pIVar6;
						func_0x026009b8(pSVar10.m_Items,pIVar6);
						pSVar10 = *ppSVar1;
						iStack_68 = characterIndex;
						pIVar6 =  func_0x02600b74(*(undefined8 *) (*(long *)(*(long *)(pMVar3 + 0x20) + 0xc0) + 0x50),&iStack_68);
						if (pSVar10 == null) goto LAB_03bed890;
						if ((pIVar6 != null) && (lVar7 = func_0x02600b70(pIVar6,(((pSVar10.obj).klass)._1).element_class), lVar7 == 0)) goto LAB_03bed898;
						if ((uint)pSVar10.Length < 2) goto LAB_03bed894;
						pSVar10[1] = pIVar6;
						func_0x026009b8(pSVar10.m_Items + 1,pIVar6);
						if (pIVar5 == null) goto LAB_03bed890;
						(*pIVar5.klass.vtable[4].methodPtr)(pIVar5,*ppSVar1,pIVar5.klass.vtable[4].method);
					}
					else {
						bVar2 = (pIVar9._2).naturalAligment;
						if (((pIVar5.klass._2).naturalAligment < bVar2) || ((pIVar5.klass._2).typeHierarchy[(ulong)bVar2 - 1] != pIVar9)) goto LAB_03bed6ec;
						FUN_0478f7e4(pIVar5,character,characterIndex, *(undefined8 *)(*(long *)(*(long *)(pMVar3 + 0x20) + 0xc0) + 0x58));
					}
		LAB_03bed830:
					index = index + 1;
				} while (index < __this_00._size);
			}
			return;
		}
		LAB_03bed890:
		ThrowNullReferenceException();
	}

	private void SendOnWordSelection(string word, int charIndex, int length)
	{
		System_Object_array **ppSVar1;
		byte bVar2;
		MethodInfo *pMVar3;
		TMPro_TMP_TextEventHandler_WordSelectionEvent_o *pTVar4;
		System_Collections_Generic_List_object__o *__this_00;
		Il2CppObject *pIVar5;
		long lVar6;
		Il2CppObject *pIVar7;
		undefined8 uVar8;
		Il2CppClass *pIVar9;
		int index;
		System_Object_array *pSVar10;
		int iStack_68;
		int iStack_64;

		pMVar3 = Method_UnityEngine_Events_UnityEvent<string,_int,_int>_Invoke__;
		pTVar4 = this.m_OnWordSelection;
		if (pTVar4 == null) {
			return;
		}
		if ((pTVar4 != null) && (__this_00 = FUN_054720fc(pTVar4,0), __this_00 != null)) {
			if (0 < __this_00._size) {
				index = 0;
				ppSVar1 = &pTVar4.m_InvokeArray;
				do {
					pIVar5 = System_Collections_Generic_List<object>.get_Item(__this_00,index,  Method_System_Collections_Generic_List<BaseInvokableCall>_get_Item__);
					pIVar9 = *(Il2CppClass **)(*(long *)(*(long *)(pMVar3 + 0x20) + 0xc0) + 0x38);
					if (((pIVar9._2).field_0x6d & 1) == 0) {
						pIVar9 = func_0x025e34b4(pIVar9);
					}
					if (pIVar5 == null) {
		LAB_03beff00:
						pIVar5 = System_Collections_Generic_List<object>.get_Item(__this_00,index,  Method_System_Collections_Generic_List<BaseInvokableCall>_get_Item__);
						if (pIVar5 != null) {
							if (((byte)UnityEngine_Events_InvokableCall_TypeInfo[0x130] <= (pIVar5.klass._2).naturalAligment) && ((pIVar5.klass._2).typeHierarchy [(ulong)(byte)UnityEngine_Events_InvokableCall_TypeInfo[0x130] - 1] == UnityEngine_Events_InvokableCall_TypeInfo)) {
								FUN_054705cc(pIVar5,0);
								goto LAB_03bf0088;
							}
						}
						pIVar5 = System_Collections_Generic_List<object>.get_Item(__this_00,index,  Method_System_Collections_Generic_List<BaseInvokableCall>_get_Item__);
						pSVar10 = *ppSVar1;
						if (pSVar10 == null) {
							pSVar10 = func_0x02600adc(object___TypeInfo,3);
							*ppSVar1 = pSVar10;
							func_0x026009b8(ppSVar1,pSVar10);
							pSVar10 = *ppSVar1;
						}
						if (pSVar10 == null) goto LAB_03bf00ec;
						if ((word != null) && (lVar6 = func_0x02600b70(word,(((pSVar10.obj).klass)._1).element_class), lVar6 == 0))
						{
		LAB_03bf00f4:
							uVar8 = func_0x02600cac();
							FUN_02600b5c(uVar8,0);
						}
						if ((int)pSVar10.Length == 0) {
		LAB_03bf00f0:
							ThrowIndexOutOfRangeException();
						}
						pSVar10[0] = word;
						func_0x026009b8(pSVar10.m_Items,word);
						pSVar10 = *ppSVar1;
						iStack_64 = charIndex;
						pIVar7 =  func_0x02600b74(*(undefined8 *) (*(long *)(*(long *)(pMVar3 + 0x20) + 0xc0) + 0x58),&iStack_64);
						if (pSVar10 == null) goto LAB_03bf00ec;
						if ((pIVar7 != null) && (lVar6 = func_0x02600b70(pIVar7,(((pSVar10.obj).klass)._1).element_class), lVar6 == 0)) goto LAB_03bf00f4;
						if ((uint)pSVar10.Length < 2) goto LAB_03bf00f0;
						pSVar10[1] = pIVar7;
						func_0x026009b8(pSVar10.m_Items + 1,pIVar7);
						pSVar10 = *ppSVar1;
						iStack_68 = length;
						pIVar7 =  func_0x02600b74(*(undefined8 *) (*(long *)(*(long *)(pMVar3 + 0x20) + 0xc0) + 0x60),&iStack_68);
						if (pSVar10 == null) goto LAB_03bf00ec;
						if ((pIVar7 != null) && (lVar6 = func_0x02600b70(pIVar7,(((pSVar10.obj).klass)._1).element_class), lVar6 == 0)) goto LAB_03bf00f4;
						if ((uint)pSVar10.Length < 3) goto LAB_03bf00f0;
						pSVar10[2] = pIVar7;
						func_0x026009b8(pSVar10.m_Items + 2,pIVar7);
						if (pIVar5 == null) goto LAB_03bf00ec;
						(*pIVar5.klass.vtable[4].methodPtr)(pIVar5,*ppSVar1,pIVar5.klass.vtable[4].method);
					}
					else {
						bVar2 = (pIVar9._2).naturalAligment;
						if (((pIVar5.klass._2).naturalAligment < bVar2) || ((pIVar5.klass._2).typeHierarchy[(ulong)bVar2 - 1] != pIVar9)) goto LAB_03beff00;
						FUN_04791d6c(pIVar5,word,charIndex,length, *(undefined8 *)(*(long *)(*(long *)(pMVar3 + 0x20) + 0xc0) + 0x68));
					}
		LAB_03bf0088:
					index = index + 1;
				} while (index < __this_00._size);
			}
			return;
		}
		LAB_03bf00ec:
		ThrowNullReferenceException();
	}

	private void SendOnLineSelection(string line, int charIndex, int length)
	{
		System_Object_array **ppSVar1;
		byte bVar2;
		MethodInfo *pMVar3;
		TMPro_TMP_TextEventHandler_LineSelectionEvent_o *pTVar4;
		System_Collections_Generic_List_object__o *__this_00;
		Il2CppObject *pIVar5;
		long lVar6;
		Il2CppObject *pIVar7;
		undefined8 uVar8;
		Il2CppClass *pIVar9;
		int index;
		System_Object_array *pSVar10;
		int iStack_68;
		int iStack_64;

		pMVar3 = Method_UnityEngine_Events_UnityEvent<string,_int,_int>_Invoke__;
		pTVar4 = this.m_OnLineSelection;
		if (pTVar4 == null) {
			return;
		}
		if ((pTVar4 != null) && (__this_00 = FUN_054720fc(pTVar4,0), __this_00 != null)) {
			if (0 < __this_00._size) {
				index = 0;
				ppSVar1 = &pTVar4.m_InvokeArray;
				do {
					pIVar5 = System_Collections_Generic_List<object>.get_Item(__this_00,index,  Method_System_Collections_Generic_List<BaseInvokableCall>_get_Item__);
					pIVar9 = *(Il2CppClass **)(*(long *)(*(long *)(pMVar3 + 0x20) + 0xc0) + 0x38);
					if (((pIVar9._2).field_0x6d & 1) == 0) {
						pIVar9 = func_0x025e34b4(pIVar9);
					}
					if (pIVar5 == null) {
		LAB_03beff00:
						pIVar5 = System_Collections_Generic_List<object>.get_Item(__this_00,index,  Method_System_Collections_Generic_List<BaseInvokableCall>_get_Item__);
						if (pIVar5 != null) {
							if (((byte)UnityEngine_Events_InvokableCall_TypeInfo[0x130] <= (pIVar5.klass._2).naturalAligment) && ((pIVar5.klass._2).typeHierarchy [(ulong)(byte)UnityEngine_Events_InvokableCall_TypeInfo[0x130] - 1] == UnityEngine_Events_InvokableCall_TypeInfo)) {
								FUN_054705cc(pIVar5,0);
								goto LAB_03bf0088;
							}
						}
						pIVar5 = System_Collections_Generic_List<object>.get_Item(__this_00,index,  Method_System_Collections_Generic_List<BaseInvokableCall>_get_Item__);
						pSVar10 = *ppSVar1;
						if (pSVar10 == null) {
							pSVar10 = func_0x02600adc(object___TypeInfo,3);
							*ppSVar1 = pSVar10;
							func_0x026009b8(ppSVar1,pSVar10);
							pSVar10 = *ppSVar1;
						}
						if (pSVar10 == null) goto LAB_03bf00ec;
						if ((line != null) && (lVar6 = func_0x02600b70(line,(((pSVar10.obj).klass)._1).element_class), lVar6 == 0))
						{
		LAB_03bf00f4:
							uVar8 = func_0x02600cac();
							FUN_02600b5c(uVar8,0);
						}
						if ((int)pSVar10.Length == 0) {
		LAB_03bf00f0:
							ThrowIndexOutOfRangeException();
						}
						pSVar10[0] = line;
						func_0x026009b8(pSVar10.m_Items,line);
						pSVar10 = *ppSVar1;
						iStack_64 = charIndex;
						pIVar7 =  func_0x02600b74(*(undefined8 *) (*(long *)(*(long *)(pMVar3 + 0x20) + 0xc0) + 0x58),&iStack_64);
						if (pSVar10 == null) goto LAB_03bf00ec;
						if ((pIVar7 != null) && (lVar6 = func_0x02600b70(pIVar7,(((pSVar10.obj).klass)._1).element_class), lVar6 == 0)) goto LAB_03bf00f4;
						if ((uint)pSVar10.Length < 2) goto LAB_03bf00f0;
						pSVar10[1] = pIVar7;
						func_0x026009b8(pSVar10.m_Items + 1,pIVar7);
						pSVar10 = *ppSVar1;
						iStack_68 = length;
						pIVar7 =  func_0x02600b74(*(undefined8 *) (*(long *)(*(long *)(pMVar3 + 0x20) + 0xc0) + 0x60),&iStack_68);
						if (pSVar10 == null) goto LAB_03bf00ec;
						if ((pIVar7 != null) && (lVar6 = func_0x02600b70(pIVar7,(((pSVar10.obj).klass)._1).element_class), lVar6 == 0)) goto LAB_03bf00f4;
						if ((uint)pSVar10.Length < 3) goto LAB_03bf00f0;
						pSVar10[2] = pIVar7;
						func_0x026009b8(pSVar10.m_Items + 2,pIVar7);
						if (pIVar5 == null) goto LAB_03bf00ec;
						(*pIVar5.klass.vtable[4].methodPtr)(pIVar5,*ppSVar1,pIVar5.klass.vtable[4].method);
					}
					else {
						bVar2 = (pIVar9._2).naturalAligment;
						if (((pIVar5.klass._2).naturalAligment < bVar2) || ((pIVar5.klass._2).typeHierarchy[(ulong)bVar2 - 1] != pIVar9)) goto LAB_03beff00;
						FUN_04791d6c(pIVar5,line,charIndex,length, *(undefined8 *)(*(long *)(*(long *)(pMVar3 + 0x20) + 0xc0) + 0x68));
					}
		LAB_03bf0088:
					index = index + 1;
				} while (index < __this_00._size);
			}
			return;
		}
		LAB_03bf00ec:
		ThrowNullReferenceException();
	}

	private void SendOnLinkSelection(string linkID, string linkText, int linkIndex)
	{
		System_Object_array **ppSVar1;
		byte bVar2;
		MethodInfo *pMVar3;
		TMPro_TMP_TextEventHandler_LinkSelectionEvent_o *pTVar4;
		System_Collections_Generic_List_object__o *__this_00;
		Il2CppObject *pIVar5;
		long lVar6;
		Il2CppObject *pIVar7;
		undefined8 uVar8;
		Il2CppClass *pIVar9;
		int index;
		System_Object_array *pSVar10;
		int iStack_64;

		pMVar3 = Method_UnityEngine_Events_UnityEvent<string,_string,_int>_Invoke__;
		pTVar4 = this.m_OnLinkSelection;
		if (pTVar4 == null) {
			return;
		}
		if ((pTVar4 != null) && (__this_00 = FUN_054720fc(pTVar4,0), __this_00 != null)) {
			if (0 < __this_00._size) {
				index = 0;
				ppSVar1 = &pTVar4.m_InvokeArray;
				do {
					pIVar5 = System_Collections_Generic_List<object>.get_Item(__this_00,index,  Method_System_Collections_Generic_List<BaseInvokableCall>_get_Item__);
					pIVar9 = *(Il2CppClass **)(*(long *)(*(long *)(pMVar3 + 0x20) + 0xc0) + 0x38);
					if (((pIVar9._2).field_0x6d & 1) == 0) {
						pIVar9 = func_0x025e34b4(pIVar9);
					}
					if (pIVar5 == null) {
		LAB_03bf0b94:
						pIVar5 = System_Collections_Generic_List<object>.get_Item(__this_00,index,  Method_System_Collections_Generic_List<BaseInvokableCall>_get_Item__);
						if (pIVar5 != null) {
							if (((byte)UnityEngine_Events_InvokableCall_TypeInfo[0x130] <= (pIVar5.klass._2).naturalAligment) && ((pIVar5.klass._2).typeHierarchy [(ulong)(byte)UnityEngine_Events_InvokableCall_TypeInfo[0x130] - 1] == UnityEngine_Events_InvokableCall_TypeInfo)) {
								FUN_054705cc(pIVar5,0);
								goto LAB_03bf0d00;
							}
						}
						pIVar5 = System_Collections_Generic_List<object>.get_Item(__this_00,index,  Method_System_Collections_Generic_List<BaseInvokableCall>_get_Item__);
						pSVar10 = *ppSVar1;
						if (pSVar10 == null) {
							pSVar10 = func_0x02600adc(object___TypeInfo,3);
							*ppSVar1 = pSVar10;
							func_0x026009b8(ppSVar1,pSVar10);
							pSVar10 = *ppSVar1;
						}
						if (pSVar10 == null) goto LAB_03bf0d64;
						if ((linkID != null) && (lVar6 = func_0x02600b70(linkID,(((pSVar10.obj).klass)._1).element_class), lVar6 == 0)) {
		LAB_03bf0d6c:
							uVar8 = func_0x02600cac();
							FUN_02600b5c(uVar8,0);
						}
						if ((int)pSVar10.Length == 0) {
		LAB_03bf0d68:
							ThrowIndexOutOfRangeException();
						}
						pSVar10[0] = linkID;
						func_0x026009b8(pSVar10.m_Items,linkID);
						pSVar10 = *ppSVar1;
						if (pSVar10 == null) goto LAB_03bf0d64;
						if ((linkText != null) && (lVar6 = func_0x02600b70(linkText,(((pSVar10.obj).klass)._1).element_class), lVar6 == 0)) goto LAB_03bf0d6c;
						if ((uint)pSVar10.Length < 2) goto LAB_03bf0d68;
						pSVar10[1] = linkText;
						func_0x026009b8(pSVar10.m_Items + 1,linkText);
						pSVar10 = *ppSVar1;
						iStack_64 = linkIndex;
						pIVar7 =  func_0x02600b74(*(undefined8 *) (*(long *)(*(long *)(pMVar3 + 0x20) + 0xc0) + 0x60),&iStack_64);
						if (pSVar10 == null) goto LAB_03bf0d64;
						if ((pIVar7 != null) && (lVar6 = func_0x02600b70(pIVar7,(((pSVar10.obj).klass)._1).element_class), lVar6 == 0)) goto LAB_03bf0d6c;
						if ((uint)pSVar10.Length < 3) goto LAB_03bf0d68;
						pSVar10[2] = pIVar7;
						func_0x026009b8(pSVar10.m_Items + 2,pIVar7);
						if (pIVar5 == null) goto LAB_03bf0d64;
						(*pIVar5.klass.vtable[4].methodPtr)(pIVar5,*ppSVar1,pIVar5.klass.vtable[4].method);
					}
					else {
						bVar2 = (pIVar9._2).naturalAligment;
						if (((pIVar5.klass._2).naturalAligment < bVar2) || ((pIVar5.klass._2).typeHierarchy[(ulong)bVar2 - 1] != pIVar9)) goto LAB_03bf0b94;
						FUN_04792920(pIVar5,linkID,linkText,linkIndex, *(undefined8 *)(*(long *)(*(long *)(pMVar3 + 0x20) + 0xc0) + 0x68));
					}
		LAB_03bf0d00:
					index = index + 1;
				} while (index < __this_00._size);
			}
			return;
		}
		LAB_03bf0d64:
		ThrowNullReferenceException();
	}

	public void .ctor()
	{
		TMPro_TMP_TextEventHandler_CharacterSelectionEvent_o *__this_00;
		TMPro_TMP_TextEventHandler_SpriteSelectionEvent_o *__this_01;
		TMPro_TMP_TextEventHandler_WordSelectionEvent_o *__this_02;
		TMPro_TMP_TextEventHandler_LineSelectionEvent_o *__this_03;
		TMPro_TMP_TextEventHandler_LinkSelectionEvent_o *__this_04;
		MethodInfo *extraout_x1;
		undefined1 auVar1 [16];

		auVar1 = func_0x02600c80(TMPro_TMP_TextEventHandler_CharacterSelectionEvent_TypeInfo,method);
		__this_00 = auVar1._0_8_;
		TMPro_TMP_TextEventHandler_CharacterSelectionEvent.ctor(__this_00,auVar1._8_8_);
		this.m_OnCharacterSelection = __this_00;
		func_0x026009b8(&this.m_OnCharacterSelection,__this_00);
		auVar1 = func_0x02600c80(TMPro_TMP_TextEventHandler_SpriteSelectionEvent_TypeInfo);
		__this_01 = auVar1._0_8_;
		TMPro_TMP_TextEventHandler_SpriteSelectionEvent.ctor(__this_01,auVar1._8_8_);
		this.m_OnSpriteSelection = __this_01;
		func_0x026009b8(&this.m_OnSpriteSelection,__this_01);
		auVar1 = func_0x02600c80(TMPro_TMP_TextEventHandler_WordSelectionEvent_TypeInfo);
		__this_02 = auVar1._0_8_;
		TMPro_TMP_TextEventHandler_WordSelectionEvent.ctor(__this_02,auVar1._8_8_);
		this.m_OnWordSelection = __this_02;
		func_0x026009b8(&this.m_OnWordSelection,__this_02);
		auVar1 = func_0x02600c80(TMPro_TMP_TextEventHandler_LineSelectionEvent_TypeInfo);
		__this_03 = auVar1._0_8_;
		TMPro_TMP_TextEventHandler_LineSelectionEvent.ctor(__this_03,auVar1._8_8_);
		this.m_OnLineSelection = __this_03;
		func_0x026009b8(&this.m_OnLineSelection,__this_03);
		auVar1 = func_0x02600c80(TMPro_TMP_TextEventHandler_LinkSelectionEvent_TypeInfo);
		__this_04 = auVar1._0_8_;
		TMPro_TMP_TextEventHandler_LinkSelectionEvent.ctor(__this_04,auVar1._8_8_);
		this.m_OnLinkSelection = __this_04;
		func_0x026009b8(&this.m_OnLinkSelection,__this_04);
		this.m_selectedLink = -1;
		this.m_lastCharIndex = -1;
		this.m_lastWordIndex = -1;
		this.m_lastLineIndex = -1;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return;
	}
}

