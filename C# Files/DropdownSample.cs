// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
public class DropdownSample : MonoBehaviour // TypeDefIndex: 20
{
	// Fields
	[SerializeField]
	private TextMeshProUGUI text; // 0x20
	[SerializeField]
	private TMP_Dropdown dropdownWithoutPlaceholder; // 0x28
	[SerializeField]
	private TMP_Dropdown dropdownWithPlaceholder; // 0x30

	// Methods

	public void OnButtonClick()
	{
		System_String_o *pSVar1;
		System_String_o *str3;
		TMPro_TextMeshProUGUI_o *pTVar2;
		int iStack_24;

		iStack_24 = 0;
		if (this.dropdownWithPlaceholder == null) goto LAB_026b2430;
		pTVar2 = this.text;
		pSVar1 = "Error: Please make a selection";
		if (-1 < this.dropdownWithPlaceholder.m_Value) {
			if (this.dropdownWithoutPlaceholder == null) goto LAB_026b2430;
			iStack_24 = this.dropdownWithoutPlaceholder.m_Value;
			pSVar1 = System_Int32.ToString((int)&iStack_24);
			if (this.dropdownWithPlaceholder == null) goto LAB_026b2430;
			iStack_24 = this.dropdownWithPlaceholder.m_Value;
			str3 = System_Int32.ToString((int)&iStack_24);
			pSVar1 = System_String.Concat("Selected values:\n",pSVar1," - ",str3);
		}
		if (pTVar2 != null) {
			(*(pTVar2.klass.vtable)._66_set_text.methodPtr) (pTVar2,pSVar1,(pTVar2.klass.vtable)._66_set_text.method);
			return;
		}
		LAB_026b2430:
		ThrowNullReferenceException();
	}

	public void .ctor()
	{
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return;
	}
}

