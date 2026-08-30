using System;
using BepInEx;
using HarmonyLib;
using UnityEngine;
using UnityEngine.Rendering;

namespace ThirdMonke
{
    [BepInPlugin("com.voidsplan.thirdmonke", "Third Monke!", "1.0.0")]
    public class Plugin : BaseUnityPlugin
    {
        private void Awake()
        {
            try
            {
                Harmony harmony = new Harmony("com.voidsplan.thirdmonke");
                harmony.PatchAll(typeof(Plugin).Assembly);
                base.Logger.LogInfo("Third Monke loaded");
            }
            catch (Exception arg)
            {
                base.Logger.LogError(string.Format("Error loading Third Monke: {0}", arg));
            }
        }
        private void OnEnable()
        {
            RenderPipelineManager.beginCameraRendering += this.OnBeginCamera;
            RenderPipelineManager.endCameraRendering += this.OnEndCamera;
        }
        private void OnDisable()
        {
            RenderPipelineManager.beginCameraRendering -= this.OnBeginCamera;
            RenderPipelineManager.endCameraRendering -= this.OnEndCamera;
            bool flag = this.leftDot != null;
            if (flag)
            {
                UnityEngine.Object.Destroy(this.leftDot);
            }
            bool flag2 = this.rightDot != null;
            if (flag2)
            {
                UnityEngine.Object.Destroy(this.rightDot);
            }
        }
        private void Update()
        {
            this.UpdateDots();
        }
        private void UpdateDots()
        {
            bool flag = Plugin.ThirdPersonActive && Plugin.ShowHandDots;
            bool flag2 = flag;
            if (flag2)
            {
                try
                {
                    GorillaTagger instance = GorillaTagger.Instance;
                    bool flag3 = instance != null && instance.leftHandTransform != null && instance.rightHandTransform != null;
                    if (flag3)
                    {
                        bool flag4 = this.leftDot == null;
                        if (flag4)
                        {
                            this.leftDot = GameObject.CreatePrimitive(0);
                            this.leftDot.name = "ThirdMonke_LeftHandDot";
                            Collider component = this.leftDot.GetComponent<Collider>();
                            bool flag5 = component != null;
                            if (flag5)
                            {
                                UnityEngine.Object.Destroy(component);
                            }
                            this.leftDot.GetComponent<Renderer>().material = Plugin.GetHandDotMaterial();
                            this.leftDot.transform.localScale = new Vector3(0.06f, 0.06f, 0.06f);
                            UnityEngine.Object.DontDestroyOnLoad(this.leftDot);
                        }
                        bool flag6 = this.rightDot == null;
                        if (flag6)
                        {
                            this.rightDot = GameObject.CreatePrimitive(0);
                            this.rightDot.name = "ThirdMonke_RightHandDot";
                            Collider component2 = this.rightDot.GetComponent<Collider>();
                            bool flag7 = component2 != null;
                            if (flag7)
                            {
                                UnityEngine.Object.Destroy(component2);
                            }
                            this.rightDot.GetComponent<Renderer>().material = Plugin.GetHandDotMaterial();
                            this.rightDot.transform.localScale = new Vector3(0.06f, 0.06f, 0.06f);
                            UnityEngine.Object.DontDestroyOnLoad(this.rightDot);
                        }
                        this.leftDot.SetActive(true);
                        this.rightDot.SetActive(true);
                        this.leftDot.transform.position = instance.leftHandTransform.position;
                        this.rightDot.transform.position = instance.rightHandTransform.position;
                    }
                }
                catch (Exception arg)
                {
                    Debug.LogError(string.Format("Third Monke UpdateDots Error: {0}", arg));
                }
            }
            else
            {
                bool flag8 = this.leftDot != null && this.leftDot.activeSelf;
                if (flag8)
                {
                    this.leftDot.SetActive(false);
                }
                bool flag9 = this.rightDot != null && this.rightDot.activeSelf;
                if (flag9)
                {
                    this.rightDot.SetActive(false);
                }
            }
        }
        public static Material GetHandDotMaterial()
        {
            bool flag = Plugin.handDotMat == null;
            if (flag)
            {
                Shader shader = Shader.Find("GUI/Text Shader");
                bool flag2 = shader == null;
                if (flag2)
                {
                    shader = Shader.Find("Hidden/Internal-Colored");
                }
                Plugin.handDotMat = new Material(shader);
                Plugin.handDotMat.color = Color.white;
            }
            return Plugin.handDotMat;
        }
        private void OnBeginCamera(ScriptableRenderContext context, Camera camera)
        {
            bool flag = !Plugin.ThirdPersonActive;
            if (!flag)
            {
                try
                {
                    GorillaTagger instance = GorillaTagger.Instance;
                    bool flag2 = instance == null || instance.mainCamera == null;
                    if (!flag2)
                    {
                        bool flag3 = camera.gameObject == instance.mainCamera;
                        if (flag3)
                        {
                            this.originalCamPos = camera.transform.position;
                            this.originalCamRot = camera.transform.rotation;
                            this.originalCullingMask = camera.cullingMask;
                            this.hasOriginalPos = true;
                            camera.cullingMask = -1;
                            Vector3 vector = this.originalCamPos;
                            Quaternion quaternion = this.originalCamRot;
                            Vector3 vector2 = -Vector3.forward * Plugin.CameraDistance + Vector3.right * Plugin.ShoulderOffset + Vector3.up * (Plugin.CameraDistance * 0.15f);
                            Vector3 vector3 = vector + quaternion * vector2;
                            Quaternion rotation = quaternion;
                            Vector3 vector4 = vector3 - vector;
                            float magnitude = vector4.magnitude;
                            bool flag4 = magnitude > 0.05f;
                            if (flag4)
                            {
                                int num = -1311489;
                                RaycastHit[] array = Physics.RaycastAll(vector, vector4.normalized, magnitude, num);
                                RaycastHit raycastHit = default(RaycastHit);
                                float num2 = float.MaxValue;
                                bool flag5 = false;
                                foreach (RaycastHit raycastHit2 in array)
                                {
                                    bool flag6 = raycastHit2.transform.IsChildOf(instance.transform);
                                    if (!flag6)
                                    {
                                        bool flag7 = instance.offlineVRRig != null && raycastHit2.transform.IsChildOf(instance.offlineVRRig.transform);
                                        if (!flag7)
                                        {
                                            bool isTrigger = raycastHit2.collider.isTrigger;
                                            if (!isTrigger)
                                            {
                                                bool flag8 = raycastHit2.distance < num2;
                                                if (flag8)
                                                {
                                                    num2 = raycastHit2.distance;
                                                    raycastHit = raycastHit2;
                                                    flag5 = true;
                                                }
                                            }
                                        }
                                    }
                                }
                                bool flag9 = flag5;
                                if (flag9)
                                {
                                    vector3 = raycastHit.point - vector4.normalized * 0.15f;
                                }
                            }
                            camera.transform.position = vector3;
                            camera.transform.rotation = rotation;
                        }
                    }
                }
                catch (Exception arg)
                {
                    Debug.LogError(string.Format("Third Monke OnBeginCamera Error: {0}", arg));
                }
            }
        }
        private void OnEndCamera(ScriptableRenderContext context, Camera camera)
        {
            bool flag = !Plugin.ThirdPersonActive || !this.hasOriginalPos;
            if (!flag)
            {
                try
                {
                    GorillaTagger instance = GorillaTagger.Instance;
                    bool flag2 = instance == null || instance.mainCamera == null;
                    if (!flag2)
                    {
                        bool flag3 = camera.gameObject == instance.mainCamera;
                        if (flag3)
                        {
                            camera.transform.position = this.originalCamPos;
                            camera.transform.rotation = this.originalCamRot;
                            camera.cullingMask = this.originalCullingMask;
                            this.hasOriginalPos = false;
                        }
                    }
                }
                catch (Exception arg)
                {
                    Debug.LogError(string.Format("Third Monke OnEndCamera Error: {0}", arg));
                }
            }
        }
        private GUIStyle GetWindowStyle()
        {
            bool flag = this.windowStyle == null;
            if (flag)
            {
                Texture2D texture2D = new Texture2D(1, 1);
                texture2D.SetPixel(0, 0, new Color(0.12f, 0.12f, 0.12f, 0.9f));
                texture2D.Apply();
                this.windowStyle = new GUIStyle();
                this.windowStyle.normal.background = texture2D;
            }
            return this.windowStyle;
        }
        private GUIStyle GetTitleStyle()
        {
            bool flag = this.titleStyle == null;
            if (flag)
            {
                this.titleStyle = new GUIStyle();
                this.titleStyle.fontSize = 15;
                this.titleStyle.fontStyle = FontStyle.Bold;
                this.titleStyle.normal.textColor = new Color(0.2f, 0.8f, 1f);
                this.titleStyle.alignment = TextAnchor.MiddleCenter;
                this.titleStyle.richText = true;
            }
            return this.titleStyle;
        }
        private GUIStyle GetToggleStyle()
        {
            bool flag = this.toggleStyle == null;
            if (flag)
            {
                this.toggleStyle = new GUIStyle(GUI.skin.toggle);
                this.toggleStyle.fontSize = 12;
                this.toggleStyle.fontStyle = FontStyle.Bold;
                this.toggleStyle.normal.textColor = Color.white;
                this.toggleStyle.onNormal.textColor = Color.green;
                this.toggleStyle.richText = true;
            }
            return this.toggleStyle;
        }
        private GUIStyle GetTextStyle()
        {
            bool flag = this.textStyle == null;
            if (flag)
            {
                this.textStyle = new GUIStyle();
                this.textStyle.fontSize = 12;
                this.textStyle.normal.textColor = Color.white;
                this.textStyle.richText = true;
            }
            return this.textStyle;
        }
        private GUIStyle GetButtonStyle()
        {
            bool flag = this.buttonStyle == null;
            if (flag)
            {
                this.buttonStyle = new GUIStyle(GUI.skin.button);
                this.buttonStyle.fontSize = 11;
                this.buttonStyle.fontStyle = FontStyle.Bold;
                this.buttonStyle.normal.textColor = Color.white;
                this.buttonStyle.richText = true;
            }
            return this.buttonStyle;
        }
        private void OnGUI()
        {
            int num = 320;
            int num2 = 245;
            Rect rect = new Rect(20f, Screen.height - num2 - 20f, num, num2);
            GUI.Box(rect, "", this.GetWindowStyle());
            GUILayout.BeginArea(new Rect(rect.x + 15f, rect.y + 12f, (float)(num - 30), (float)(num2 - 24)));
            GUILayout.Label("<b>THIRD MONKE</b> v1.0.0", this.GetTitleStyle(), Array.Empty<GUILayoutOption>());
            GUILayout.Space(8f);
            Plugin.ThirdPersonActive = GUILayout.Toggle(Plugin.ThirdPersonActive, "  Enable Third Monke!", this.GetToggleStyle(), Array.Empty<GUILayoutOption>());
            GUILayout.Space(8f);
            bool thirdPersonActive = Plugin.ThirdPersonActive;
            if (thirdPersonActive)
            {
                Plugin.ShowHandDots = GUILayout.Toggle(Plugin.ShowHandDots, "Dumb Dots", this.GetToggleStyle(), Array.Empty<GUILayoutOption>());
                GUILayout.Space(8f);
                GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
                GUILayout.Label(string.Format("Shoulder Offset: <b>{0:F2}</b>", Plugin.ShoulderOffset), this.GetTextStyle(), new GUILayoutOption[]
                {
                    GUILayout.Width(130f)
                });
                Plugin.ShoulderOffset = GUILayout.HorizontalSlider(Plugin.ShoulderOffset, -1f, 1f, new GUILayoutOption[]
                {
                    GUILayout.Width(150f)
                });
                GUILayout.EndHorizontal();
                GUILayout.Space(8f);
                GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
                GUILayout.Label(string.Format("Distance: <b>{0:F2}m</b>", Plugin.CameraDistance), this.GetTextStyle(), new GUILayoutOption[]
                {
                    GUILayout.Width(130f)
                });
                Plugin.CameraDistance = GUILayout.HorizontalSlider(Plugin.CameraDistance, 0.4f, 4f, new GUILayoutOption[]
                {
                    GUILayout.Width(150f)
                });
                GUILayout.EndHorizontal();
            }
            else
            {
                GUILayout.Label("Enable Third Monke to configure settings.", this.GetTextStyle(), Array.Empty<GUILayoutOption>());
            }
            GUILayout.Space(10f);
            GUI.backgroundColor = new Color(0.35f, 0.45f, 0.9f);
            bool flag = GUILayout.Button("Mod Made By voids-plan (opens youtube)", this.GetButtonStyle(), new GUILayoutOption[]
            {
                GUILayout.Height(28f)
            });
            if (flag)
            {
                Application.OpenURL("https://www.youtube.com/@voids-plan");
            }
            GUI.backgroundColor = Color.white;
            GUILayout.EndArea();
        }
        public static bool ShouldShowRenderer(Renderer r, VRRig rig)
        {
            bool flag = r == null;
            bool result;
            if (flag)
            {
                result = false;
            }
            else
            {
                bool flag2 = r == rig.mainSkin;
                if (flag2)
                {
                    result = true;
                }
                else
                {
                    string name = r.name;
                    bool flag3 = name.Contains("Phantom") || name.Contains("Collider") || name.Contains("Trigger") || name.Contains("Bounds") || name.Contains("Gaze") || name.Contains("Eye") || name.Contains("Target");
                    if (flag3)
                    {
                        result = false;
                    }
                    else
                    {
                        bool flag4 = name.EndsWith("_new");
                        if (flag4)
                        {
                            result = true;
                        }
                        else
                        {
                            Transform transform = r.transform;
                            while (transform != null && transform != rig.transform)
                            {
                                string name2 = transform.name;
                                bool flag5 = name2.Contains("Cosmetics") || name2.Contains("Friendship") || name2.Contains("friendship") || name2.Contains("Anchor") || name2.Contains("body_new");
                                if (flag5)
                                {
                                    return true;
                                }
                                transform = transform.parent;
                            }
                            result = false;
                        }
                    }
                }
            }
            return result;
        }
        public static bool ThirdPersonActive = false;
        public static bool ShowHandDots = false;
        public static float CameraDistance = 1.5f;
        public static float ShoulderOffset = 0f;
        private GameObject leftDot;
        private GameObject rightDot;
        private static Material handDotMat;
        private Vector3 originalCamPos;
        private Quaternion originalCamRot;
        private int originalCullingMask;
        private bool hasOriginalPos = false;
        private GUIStyle windowStyle;
        private GUIStyle titleStyle;
        private GUIStyle toggleStyle;
        private GUIStyle textStyle;
        private GUIStyle buttonStyle;
    }
}
