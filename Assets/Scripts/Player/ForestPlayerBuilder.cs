using UnityEngine;

namespace CairoTerrain
{
    public static class ForestPlayerBuilder
    {
        public static ForestCharacterController CreatePlayer(
            Vector3 spawnPosition,
            float yawDegrees,
            Camera targetCamera)
        {
            GameObject playerObj = new GameObject("ForestPlayer");
            playerObj.tag = "Player";
            playerObj.transform.position = spawnPosition;
            playerObj.transform.rotation = Quaternion.Euler(0f, yawDegrees, 0f);

            CharacterController cc = playerObj.AddComponent<CharacterController>();
            cc.height = 1.8f;
            cc.radius = 0.35f;
            cc.center = new Vector3(0f, 0.9f, 0f);
            cc.slopeLimit = 48f;
            cc.stepOffset = 0.42f;
            cc.skinWidth = 0.06f;

            ForestCharacterController controller = playerObj.AddComponent<ForestCharacterController>();
            if (targetCamera != null)
            {
                controller.cameraTransform = targetCamera.transform;
            }

            // Build stylized character body rig (zero external assets required)
            Material tunicMat = MakeMaterial("Player_Tunic", new Color(0.22f, 0.44f, 0.30f), 0.15f);
            Material pantsMat = MakeMaterial("Player_Pants", new Color(0.24f, 0.21f, 0.18f), 0.12f);
            Material skinMat = MakeMaterial("Player_Skin", new Color(0.90f, 0.74f, 0.60f), 0.18f);
            Material hatMat = MakeMaterial("Player_Hat", new Color(0.45f, 0.27f, 0.15f), 0.16f);
            Material bootMat = MakeMaterial("Player_Boots", new Color(0.20f, 0.14f, 0.10f), 0.22f);
            Material packMat = MakeMaterial("Player_Backpack", new Color(0.55f, 0.36f, 0.20f), 0.15f);

            GameObject visualRoot = new GameObject("VisualRig");
            visualRoot.transform.SetParent(playerObj.transform, false);
            controller.visualRoot = visualRoot.transform;

            // Torso pivot
            GameObject torsoPivot = new GameObject("TorsoPivot");
            torsoPivot.transform.SetParent(visualRoot.transform, false);
            torsoPivot.transform.localPosition = new Vector3(0f, 0.84f, 0f);
            controller.torso = torsoPivot.transform;

            CreateLimbPart("Body", torsoPivot.transform, new Vector3(0f, 0.28f, 0f), new Vector3(0.48f, 0.58f, 0.28f), tunicMat, PrimitiveType.Cube);
            CreateLimbPart("Backpack", torsoPivot.transform, new Vector3(0f, 0.30f, -0.20f), new Vector3(0.36f, 0.42f, 0.16f), packMat, PrimitiveType.Cube);

            // Head + explorer hat
            GameObject headPivot = new GameObject("Head");
            headPivot.transform.SetParent(torsoPivot.transform, false);
            headPivot.transform.localPosition = new Vector3(0f, 0.72f, 0f);
            controller.head = headPivot.transform;

            CreateLimbPart("HeadSphere", headPivot.transform, Vector3.zero, new Vector3(0.34f, 0.36f, 0.34f), skinMat, PrimitiveType.Sphere);
            CreateLimbPart("HatBrim", headPivot.transform, new Vector3(0f, 0.14f, 0f), new Vector3(0.52f, 0.04f, 0.52f), hatMat, PrimitiveType.Cylinder);
            CreateLimbPart("HatCrown", headPivot.transform, new Vector3(0f, 0.22f, 0f), new Vector3(0.32f, 0.11f, 0.32f), hatMat, PrimitiveType.Cylinder);

            // Arms
            GameObject leftArmPivot = new GameObject("LeftArm");
            leftArmPivot.transform.SetParent(torsoPivot.transform, false);
            leftArmPivot.transform.localPosition = new Vector3(-0.33f, 0.50f, 0f);
            CreateLimbPart("ArmMesh", leftArmPivot.transform, new Vector3(0f, -0.26f, 0f), new Vector3(0.15f, 0.52f, 0.15f), tunicMat, PrimitiveType.Cube);
            CreateLimbPart("Hand", leftArmPivot.transform, new Vector3(0f, -0.54f, 0f), new Vector3(0.13f, 0.13f, 0.13f), skinMat, PrimitiveType.Sphere);
            controller.leftArm = leftArmPivot.transform;

            GameObject rightArmPivot = new GameObject("RightArm");
            rightArmPivot.transform.SetParent(torsoPivot.transform, false);
            rightArmPivot.transform.localPosition = new Vector3(0.33f, 0.50f, 0f);
            CreateLimbPart("ArmMesh", rightArmPivot.transform, new Vector3(0f, -0.26f, 0f), new Vector3(0.15f, 0.52f, 0.15f), tunicMat, PrimitiveType.Cube);
            CreateLimbPart("Hand", rightArmPivot.transform, new Vector3(0f, -0.54f, 0f), new Vector3(0.13f, 0.13f, 0.13f), skinMat, PrimitiveType.Sphere);
            controller.rightArm = rightArmPivot.transform;

            // Legs
            GameObject leftLegPivot = new GameObject("LeftLeg");
            leftLegPivot.transform.SetParent(visualRoot.transform, false);
            leftLegPivot.transform.localPosition = new Vector3(-0.14f, 0.84f, 0f);
            CreateLimbPart("LegMesh", leftLegPivot.transform, new Vector3(0f, -0.36f, 0f), new Vector3(0.18f, 0.72f, 0.18f), pantsMat, PrimitiveType.Cube);
            CreateLimbPart("Boot", leftLegPivot.transform, new Vector3(0f, -0.76f, 0.04f), new Vector3(0.19f, 0.14f, 0.28f), bootMat, PrimitiveType.Cube);
            controller.leftLeg = leftLegPivot.transform;

            GameObject rightLegPivot = new GameObject("RightLeg");
            rightLegPivot.transform.SetParent(visualRoot.transform, false);
            rightLegPivot.transform.localPosition = new Vector3(0.14f, 0.84f, 0f);
            CreateLimbPart("LegMesh", rightLegPivot.transform, new Vector3(0f, -0.36f, 0f), new Vector3(0.18f, 0.72f, 0.18f), pantsMat, PrimitiveType.Cube);
            CreateLimbPart("Boot", rightLegPivot.transform, new Vector3(0f, -0.76f, 0.04f), new Vector3(0.19f, 0.14f, 0.28f), bootMat, PrimitiveType.Cube);
            controller.rightLeg = rightLegPivot.transform;

            return controller;
        }

        private static GameObject CreateLimbPart(
            string name,
            Transform parent,
            Vector3 localPos,
            Vector3 scale,
            Material mat,
            PrimitiveType primitive)
        {
            GameObject part = GameObject.CreatePrimitive(primitive);
            part.name = name;
            part.transform.SetParent(parent, false);
            part.transform.localPosition = localPos;
            part.transform.localScale = scale;

            Collider col = part.GetComponent<Collider>();
            if (col != null)
            {
                if (Application.isPlaying)
                {
                    Object.Destroy(col);
                }
                else
                {
                    Object.DestroyImmediate(col);
                }
            }

            part.GetComponent<Renderer>().sharedMaterial = mat;
            return part;
        }

        private static Material MakeMaterial(string name, Color color, float smoothness)
        {
            Material mat = new Material(Shader.Find("Standard"));
            mat.name = name;
            mat.color = color;
            mat.SetFloat("_Glossiness", smoothness);
            mat.SetFloat("_Metallic", 0f);
            return mat;
        }
    }
}
