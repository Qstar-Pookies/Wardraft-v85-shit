// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
public enum ObjectSpin.MotionType // TypeDefIndex: 43
{
	// Fields
	public int value__; // 0x0
	public const ObjectSpin.MotionType Rotation = 0;
	public const ObjectSpin.MotionType BackAndForth = 1;
	public const ObjectSpin.MotionType Translation = 2;
}

// Namespace: TMPro.Examples
public class ObjectSpin : MonoBehaviour // TypeDefIndex: 44
{
	// Fields
	public float SpinSpeed; // 0x20
	public int RotationRange; // 0x24
	private Transform m_transform; // 0x28
	private float m_time; // 0x30
	private Vector3 m_prevPOS; // 0x34
	private Vector3 m_initial_Rotation; // 0x40
	private Vector3 m_initial_Position; // 0x4C
	private Color32 m_lightColor; // 0x58
	private int frames; // 0x5C
	public ObjectSpin.MotionType Motion; // 0x60

	// Methods

	private void Awake()
	{
		bool bVar1;
		int iVar2;
		UnityEngine_Transform_o *pUVar3;
		UnityEngine_Light_o *__this_00;
		UnityEngine_Transform_o **ppUVar4;
		float fVar5;
		float fVar6;
		float fVar7;
		float fVar8;
		UnityEngine_Quaternion_o rotation;
		UnityEngine_Color_o UVar9;
		UnityEngine_Vector3_o UVar10;
		UnityEngine_Vector3_o euler;

		pUVar3 = UnityEngine_Component.get_transform(this);
		ppUVar4 = &this.m_transform;
		*ppUVar4 = pUVar3;
		func_0x026009b8(ppUVar4,pUVar3);
		if (*ppUVar4 != null) {
			rotation = UnityEngine_Transform.get_rotation(*ppUVar4);
			UVar10 = UnityEngine_Quaternion.Internal_ToEulerRad(rotation);
			euler.x = UVar10.x * 57.29578;
			euler.y = UVar10.y * 57.29578;
			euler.z = UVar10.z * 57.29578;
			UVar10 = UnityEngine_Quaternion.Internal_MakePositive(euler);
			pUVar3 = this.m_transform;
			(this.m_initial_Rotation).x = UVar10.x;
			(this.m_initial_Rotation).y = UVar10.y;
			(this.m_initial_Rotation).z = UVar10.z;
			if (pUVar3 != null) {
				UVar10 = UnityEngine_Transform.get_position(pUVar3);
				(this.m_initial_Position).x = UVar10.x;
				(this.m_initial_Position).y = UVar10.y;
				(this.m_initial_Position).z = UVar10.z;
				__this_00 =  UnityEngine_Component.GetComponent<object>(this,  Method_UnityEngine_Component_GetComponent<Light>__);
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Object_TypeInfo);
				}
				bVar1 = UnityEngine_Object.op_Inequality(__this_00,null);
				if (bVar1) {
					if (__this_00 == null) goto LAB_026b6354;
					UVar9 = UnityEngine_Light.get_color(__this_00);
					fVar8 = UVar9.a;
					fVar7 = UVar9.b;
					fVar6 = UVar9.g;
					fVar5 = UVar9.r;
				}
				else {
					fVar8 = 1.0;
					fVar5 = 0.0;
					fVar6 = 0.0;
					fVar7 = 0.0;
				}
				iVar2 = func_0x026bdcf4(fVar5,fVar6,fVar7,fVar8,0);
				(this.m_lightColor).rgba = iVar2;
				return;
			}
		}
		LAB_026b6354:
		ThrowNullReferenceException();
	}

	private void Update()
	{
		int iVar1;
		undefined1 auVar2 [12];
		MethodInfo *method_00;
		UnityEngine_Transform_o *pUVar3;
		float fVar4;
		float fVar5;
		float fVar6;
		float fVar7;
		float fVar8;
		UnityEngine_Vector3_o euler;
		UnityEngine_Vector3_o UVar9;

		iVar1 = this.frames;
		if (iVar1 == 0) {
			pUVar3 = this.m_transform;
			fVar6 = this.SpinSpeed;
			fVar4 = UnityEngine_Time.get_deltaTime();
			if (pUVar3 != null) {
				auVar2._4_8_ = 0;
				auVar2._0_4_ = fVar6 * fVar4 * 0.017453292;
				UnityEngine_Quaternion.Internal_FromEulerRad((UnityEngine_Vector3_o)(auVar2 << 0x20));
				UnityEngine_Transform.get_localRotation(pUVar3,method_00);
				if (pcRam0000000005e1b358 == (code *)0x0) {
					pcRam0000000005e1b358 = (code *)func_0x026009d0(&UNK_0117696c /* constant table: int[] {1953066581, 1735279993, 778399337, 1851880020} */);
				}
				(*pcRam0000000005e1b358)(pUVar3,&stack0xffffffffffffffd0);
				return;
			}
		}
		else {
			fVar6 = this.m_time;
			fVar7 = this.SpinSpeed;
			fVar4 = UnityEngine_Time.get_deltaTime();
			pUVar3 = this.m_transform;
			fVar6 = fVar6 + fVar7 * fVar4;
			this.m_time = fVar6;
			if (iVar1 == 1) {
				fVar6 = (this.m_initial_Rotation).x;
				fVar4 = (float)func_0x05699af0();
				euler.x = fVar6 * 0.017453292;
				euler.y = ((this.m_initial_Rotation).y + fVar4 * (float)this.RotationRange) * 0.017453292;
				euler.z = (this.m_initial_Rotation).z * 0.017453292;
				UnityEngine_Quaternion.Internal_FromEulerRad(euler);
				if (pUVar3 != null) {
					if (pcRam0000000005e1b348 == (code *)0x0) {
						pcRam0000000005e1b348 = (code *)func_0x026009d0(&UNK_0118d6df /* constant table: int[] {1953066581, 1735279993, 778399337, 1851880020} */,0);
					}
					(*pcRam0000000005e1b348)(pUVar3,&stack0xffffffffffffffd0);
					return;
				}
			}
			else if (pUVar3 != null) {
				fVar5 = (this.m_initial_Position).y;
				fVar7 = (this.m_initial_Position).z;
				fVar8 = (this.m_initial_Position).x;
				fVar4 = (float)func_0x05699b00(fVar6 * 0.95);
				UVar9.x = fVar4 * 15.0 + fVar8;
				UVar9.y = fVar5 + 0.0;
				UVar9.z = fVar7 + 10.0;
				UnityEngine_Transform.set_position(pUVar3,UVar9);
				if (this.m_transform != null) {
					UVar9 = UnityEngine_Transform.get_position(this.m_transform);
					iVar1 = *(int *)&(this.m_lightColor).r;
					(this.m_prevPOS).x = UVar9.x;
					(this.m_prevPOS).y = UVar9.y;
					(this.m_prevPOS).z = UVar9.z;
					*(int *)&(this.m_lightColor).r = iVar1 + 1;
					return;
				}
			}
		}
		ThrowNullReferenceException();
	}

	public void .ctor()
	{
		this.SpinSpeed = 5.0;
		this.RotationRange = 0xf;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return;
	}
}

