// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: Photon.VR.Saving
public class PhotonVRValueSaver : MonoBehaviour // TypeDefIndex: 1977
{
	// Methods

	public static void SaveDictionary(string location, Dictionary<string, string> value)
	{
		Il2CppObject *pIVar1;
		bool bVar2;
		System_Collections_Generic_Dictionary_KeyCollection_TKey__TValue__o *values;
		System_String_o *pSVar3;
		System_String_o *value_00;
		System_Collections_Generic_Dictionary_Enumerator_TKey__TValue__o SStack_70;

		SStack_70._getEnumeratorRetType = 0;
		SStack_70._36_4_ = 0;
		SStack_70._version = 0;
		SStack_70._index = 0;
		SStack_70._dictionary = 0x0;
		SStack_70._current.value = 0x0;
		SStack_70._current.key = 0x0;
		if (value != null) {
			values = System_Collections_Generic_Dictionary<object,_object>.get_Keys(value,  Method_System_Collections_Generic_Dictionary<string,_string>_get_Keys__);
			pSVar3 = System_String.Join(",", values);
			UnityEngine_PlayerPrefs.SetString(location,pSVar3);
			System_Collections_Generic_Dictionary<object,_object>.GetEnumerator(&SStack_70,value,  Method_System_Collections_Generic_Dictionary<string,_string>_GetEnumerator__);
			while( true ) {
				bVar2 = System_Collections_Generic_Dictionary_Enumerator<object,_object>.MoveNext( &SStack_70,  Method_System_Collections_Generic_Dictionary_Enumerator<string,_string>_MoveNext__);
				pIVar1 = SStack_70._current.value;
				if (!bVar2) {
					System_Collections_Generic_Dictionary_Enumerator<object,_object>.Dispose(&SStack_70,  Method_System_Collections_Generic_Dictionary_Enumerator<string,_string>_Dispose__);
					return;
				}
				pSVar3 = System_String.Concat(location,SStack_70._current.key);
				if (pIVar1 == null) break;
				value_00 =  (*pIVar1.klass.vtable[3].methodPtr)(pIVar1,pIVar1.klass.vtable[3].method);
				UnityEngine_PlayerPrefs.SetString(pSVar3,value_00);
			}
			ThrowNullReferenceException();
		}
		ThrowNullReferenceException();
	}

	public static Dictionary<string, string> GetDictionary(string location)
	{
		uint uVar1;
		System_String_o *pSVar2;
		System_String_array *pSVar3;
		System_Collections_Generic_Dictionary_string__string__o *this;
		ulong uVar4;
		System_String_o *str1;
		ulong uVar5;

		pSVar2 = UnityEngine_PlayerPrefs.GetString(location);
		if (pSVar2 != null) {
			pSVar3 = System_String.Split(pSVar2,0x2c,0);
			this =  func_0x02600c80(System_Collections_Generic_Dictionary<string,_string>_TypeInfo);
			System_Collections_Generic_Dictionary<object,_object>.ctor(this,  Method_System_Collections_Generic_Dictionary<string,_string>__ctor__);
			if (pSVar3 != null) {
				if (0 < (int)pSVar3.Length) {
					uVar5 = 0;
					uVar4 = pSVar3.Length & 0xffffffff;
					do {
						str1 = pSVar3[uVar5];
						pSVar2 = System_String.Concat(location,str1);
						pSVar2 = UnityEngine_PlayerPrefs.GetString(pSVar2);
						if (this == null) goto LAB_02c973a0;
						System_Collections_Generic_Dictionary<object,_object>.set_Item(this, str1,pSVar2,  Method_System_Collections_Generic_Dictionary<string,_string>_set_Item__);
						uVar1 = (uint)pSVar3.Length;
						uVar4 = (ulong)uVar1;
						uVar5 = uVar5 + 1;
					} while ((long)uVar5 < (long)(int)uVar1);
				}
				return this;
			}
		}
		LAB_02c973a0:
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

