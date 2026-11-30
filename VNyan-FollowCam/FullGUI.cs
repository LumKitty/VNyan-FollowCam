using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEngine;
using static VNyan_FollowCam.Functions;
using static VNyan_FollowCam.VNyan_Handlers;

namespace VNyan_FollowCam {
    internal class FullGUI : MonoBehaviour {
        internal const string CloseTriggerName = "____bottom_right_gui";
        internal const string CloseTriggerValue = "uk.lum.followcam";
        private const int MinWidth = 426;
        private const int MaxWidth = 1920;
        private const int MinHeight = 512;
        private static int DWidth = MinWidth;
        private static int DHeight = MinHeight;
        internal static GameObject objGUI = new GameObject("FollowCam_GUI", typeof(FullGUI));

        //internal static CameraWrangler CurrentWrangler = new CameraWrangler(Camera.main.transform, _Settings.GlobalSettings.MainCameraSettingsFile, "Dummy - seeing this is bad!");
        internal static CameraWrangler CurrentWrangler => FollowCam.objCameras[CurrentCamera].Wrangler;
        internal static BasicCamera objCurrentCamera => FollowCam.objCameras[CurrentCamera];

        internal static bool IsActive => objGUI.activeSelf;
        internal static void SetActive(bool Active) { objGUI.SetActive(Active); }
        internal static void ToggleActive() { objGUI.SetActive(!objGUI.activeSelf); }

        internal static int BoneSelector = 0;
        internal static bool NewCameraCreator = false;

        internal string OffsetX = "";
        internal string OffsetY = "";
        internal string OffsetZ = "";
        internal string OffsetLerp = "";
        internal string OffsetMin = "";
        internal string OffsetMax = "";

        internal string LookAtOffsetX = "";
        internal string LookAtOffsetY = "";
        internal string LookAtOffsetZ = "";
        internal string LookAtLerp = "";
        internal string LookAtMin = "";
        internal string BoneMinDist = "";

        internal static string strCalculationFPS = _Settings.GlobalSettings.CalculationFPS.ToString();
        internal static int intCalculationFPS = _Settings.GlobalSettings.CalculationFPS;
        internal static int CurrentCamera = 0;
        
        internal string NewCameraName = "";
        internal int NewCameraWidth = 0;
        internal int NewCameraHeight = 0;
        internal float NewCameraFocalLength = 0;
        internal string strNewCameraFocalLength = "";

        private static GUIStyle ActivateButtonStyle = new GUIStyle();
        private static GUIStyle DeactivateButtonStyle = new GUIStyle();

        private readonly HumanBodyBones[] BoneSelectorList = {
            HumanBodyBones.Hips,
            HumanBodyBones.Spine,
            HumanBodyBones.Chest,
            HumanBodyBones.UpperChest,
            HumanBodyBones.Head,
            HumanBodyBones.LeftHand,
            HumanBodyBones.RightHand,
            HumanBodyBones.LeftFoot,
            HumanBodyBones.RightFoot,
        };
        
        void OnDisable() {
            if (FollowCam.objCameras.Count > 0) {
                //SettingsFile.Save(CurrentWrangler.SettingsFileName, CurrentWrangler);
                _Settings.GlobalSettings.MainCameraSettingsFile = FollowCam.objCameras[0].Wrangler.SettingsFileName;
                SettingsFile.SaveGlobal();
            }
        }
        void OnEnable() {
            if (FollowCam.objCameras.Count > 0) {
                BoneSelector = 0;
                ReloadTempStrings();
                VNyanInterface.VNyanInterface.VNyanTrigger.callTrigger(CloseTriggerName, 0, 0, 0, CloseTriggerValue, "", "");
            }
        }

        void ReloadTempStrings() {
            OffsetX = CurrentWrangler.Settings.OffsetPosition.x.ToString();
            OffsetY = CurrentWrangler.Settings.OffsetPosition.y.ToString();
            OffsetZ = CurrentWrangler.Settings.OffsetPosition.z.ToString();
            OffsetLerp = CurrentWrangler.Settings.MovementLerp.ToString();
            OffsetMin = CurrentWrangler.Settings.MinMovementThreshold.ToString();
            OffsetMax = CurrentWrangler.Settings.MaxMovementChange.ToString();
            LookAtOffsetX = CurrentWrangler.Settings.LookAtOffsetPosition.x.ToString();
            LookAtOffsetY = CurrentWrangler.Settings.LookAtOffsetPosition.y.ToString();
            LookAtOffsetZ = CurrentWrangler.Settings.LookAtOffsetPosition.z.ToString();
            LookAtLerp = CurrentWrangler.Settings.RotationLerp.ToString();
            LookAtMin = CurrentWrangler.Settings.MinRotationThreshold.ToString();
            BoneMinDist = CurrentWrangler.Settings.MinDistanceFromBone.ToString();
            strCalculationFPS = _Settings.GlobalSettings.CalculationFPS.ToString();
            intCalculationFPS = _Settings.GlobalSettings.CalculationFPS;
        }

        static string IntTextField(string Input, out int RealValue, GUILayoutOption LayoutOption) {
            string Result = GUILayout.TextField(Input, 12, LayoutOption);
            int.TryParse(Result, out RealValue);
            return Result;
        }

        static void IntTextField2(ref int RealValue, GUILayoutOption LayoutOption, int Min = 1, int Max = int.MaxValue) {
            string Result = GUILayout.TextField(RealValue.ToString(), 12, LayoutOption);
            if (int.TryParse(Result, out RealValue)) {
                if (RealValue < Min) {
                    RealValue = Min;
                } else if (RealValue > Max) {
                    RealValue = Max;
                }
            } else {
                if (Min < 0) {
                    RealValue = 0;
                } else {
                    RealValue = Min;
                }
            }
        }

        static string FloatTextField(string Input, out float RealValue) {
            string Result = GUILayout.TextField(Input, 12, GUILayout.Width(90));
            float.TryParse(Result, out RealValue);
            return Result;
        }

        static void FloatTextField2(ref float RealValue, float Min = float.MinValue, float Max = float.MaxValue) {
            string Result = GUILayout.TextField(RealValue.ToString(), 12, GUILayout.Width(90));
            if (float.TryParse(Result, out RealValue)) {
                if (RealValue < Min) {
                    RealValue = Min;
                } else if (RealValue > Max) {
                    RealValue = Max;
                }
            } else {
                if (Min < 0) {
                    RealValue = 0;
                } else {
                    RealValue = Min;
                }
            }
        }
        static void FloatSlider(ref string Input, ref float RealValue, float Min, float Max) {
            float TempFloat = GUILayout.HorizontalSlider(RealValue, Min, Max);
            if (TempFloat != RealValue) {
                RealValue = TempFloat;
                Input = RealValue.ToString();
            }
        }

        void OnGUI() {
            try { 
                GUILayout.BeginArea(new Rect(Screen.width - DWidth, Screen.height - DHeight, DWidth, DHeight));
                GUILayout.FlexibleSpace(); // Force bottom alignment
                if (NewCameraCreator) {
                    GUILayout.BeginHorizontal();
                    GUILayout.Label("Name: ");
                    NewCameraName = GUILayout.TextField(NewCameraName,GUILayout.Width(300));
                    GUILayout.FlexibleSpace();
                    GUILayout.EndHorizontal();

                    GUILayout.BeginHorizontal();
                    GUILayout.Label("Width: ");
                    IntTextField2(ref NewCameraWidth, GUILayout.Width(34), 1, 99999);
                    GUILayout.Label("Height: ");
                    IntTextField2(ref NewCameraHeight, GUILayout.Width(34), 1, 99999);
                    GUILayout.FlexibleSpace();
                    GUILayout.EndHorizontal();

                    GUILayout.BeginHorizontal();
                    {
                        GUILayout.Label($"Focal Length: ");
                        strNewCameraFocalLength = FloatTextField(strNewCameraFocalLength, out NewCameraFocalLength);
                        GUILayout.FlexibleSpace();
                    }
                    GUILayout.EndHorizontal();
                    FloatSlider(ref strNewCameraFocalLength, ref NewCameraFocalLength, 0, 100);
                    
                    GUILayout.BeginHorizontal();
                    if (GUILayout.Button("OK")) {
                        int result = FollowCam.CreateSpoutCamera(NewCameraName, CurrentWrangler.SettingsFileName, NewCameraWidth, NewCameraHeight, NewCameraFocalLength);
                        if (result > 0) { CurrentCamera = result; }
                        NewCameraCreator = false;
                    }
                    if (GUILayout.Button("Cancel")) {
                        NewCameraCreator = false;
                    }
                    GUILayout.EndHorizontal();
                    GUILayout.FlexibleSpace();
                    GUILayout.EndArea();
                    return;
                }

                if (BoneSelector == 0) {

                    GameObject AvatarObject = (GameObject)VNyanInterface.VNyanInterface.VNyanAvatar.getAvatarObject();
                    Animator AvatarAnimator = AvatarObject.GetComponent<Animator>();
                    Transform BaseBoneTransform = AvatarAnimator.GetBoneTransform((HumanBodyBones)CurrentWrangler.Settings.BaseBone);
                    //Transform LookAtBoneTransform = AvatarAnimator.GetBoneTransform((HumanBodyBones)Settings.LookAtBone);

                    GUILayout.BeginHorizontal();
                    if (GUILayout.Button("+")) {
                        NewCameraFocalLength = objCurrentCamera.FocalLength;
                        strNewCameraFocalLength = NewCameraFocalLength.ToString();
                        NewCameraWidth = objCurrentCamera.Width;
                        NewCameraHeight = objCurrentCamera.Height;
                        NewCameraCreator = true;
                    }
                    if (GUILayout.Button("<") && (CurrentCamera > 0)) { CurrentCamera--; ReloadTempStrings(); }
                    if (GUILayout.Button(">") && (CurrentCamera < FollowCam.objCameras.Count - 1)) { CurrentCamera++; ReloadTempStrings(); }
                    GUILayout.Label($"{CurrentCamera}/{FollowCam.objCameras.Count - 1}: {CurrentWrangler.Name}");
                    if (CurrentCamera > 0) {
                        if (GUILayout.Button("-")) {
                            objCurrentCamera.Disable();
                            FollowCam.objCameras.RemoveAt(CurrentCamera);
                            CurrentCamera--;
                        }
                    }
                        GUILayout.FlexibleSpace();
                    //NewCameraName = GUILayout.TextField(NewCameraName, GUILayout.MinWidth(50));
                    
                    if (GUILayout.Button(" X ")) { SetActive(false); }
                    GUILayout.EndHorizontal();

                    Log("GUI: TitleBar", 69);

                    GUILayout.BeginHorizontal();
                    GUILayout.Label($"Size: {objCurrentCamera.Width}x{objCurrentCamera.Height} - FocalLength: {objCurrentCamera.FocalLength}");
                    GUILayout.FlexibleSpace();
                    if (String.IsNullOrEmpty(CurrentWrangler.SettingsFileName)) {
                        GUILayout.Label("FollowCam config");
                    } else {
                        GUILayout.Label(System.IO.Path.GetFileName(CurrentWrangler.SettingsFileName));
                    }
                    
                    GUILayout.EndHorizontal();

                    Log("GUI: Activate/Deactivate", 69);
                    GUILayout.BeginHorizontal();
                    ActivateButtonStyle = new GUIStyle("button");
                    DeactivateButtonStyle = new GUIStyle("button");
                    if (CurrentWrangler.Enabled) {
                        ActivateButtonStyle.normal.textColor = new Color(1, 0.5f, 0.5f);
                        ActivateButtonStyle.hover.textColor = ActivateButtonStyle.normal.textColor;
                        ActivateButtonStyle.active.textColor = ActivateButtonStyle.normal.textColor;
                        ActivateButtonStyle.focused.textColor = ActivateButtonStyle.normal.textColor;
                    } else {
                        DeactivateButtonStyle.normal.textColor = new Color(1, 0.5f, 0.5f);
                        DeactivateButtonStyle.hover.textColor = DeactivateButtonStyle.normal.textColor;
                        DeactivateButtonStyle.active.textColor = DeactivateButtonStyle.normal.textColor;
                        DeactivateButtonStyle.focused.textColor = DeactivateButtonStyle.normal.textColor;
                    }
                    if (GUILayout.Button("Enable", ActivateButtonStyle)) { objCurrentCamera.Enable(); }
                    if (GUILayout.Button("Disable", DeactivateButtonStyle)) { objCurrentCamera.Disable(); }
                    GUILayout.Label("CamFPS");
                    strCalculationFPS = IntTextField(strCalculationFPS, out intCalculationFPS, GUILayout.Width(34));
                    if (intCalculationFPS != _Settings.GlobalSettings.CalculationFPS) {
                        if (intCalculationFPS > FollowCam.MaxFPS) {
                            intCalculationFPS = FollowCam.MaxFPS;
                            strCalculationFPS = intCalculationFPS.ToString();
                        } else if (intCalculationFPS <= 0) {
                            intCalculationFPS = 1;
                            strCalculationFPS = intCalculationFPS.ToString();
                        }
                        if (intCalculationFPS != _Settings.GlobalSettings.CalculationFPS) {
                            _Settings.GlobalSettings.CalculationFPS = intCalculationFPS;
                            FollowCam.NewFPS();
                        }
                    }


                    Log("GUI: Load/Save", 69);
                    GUILayout.FlexibleSpace();
                    if (!String.IsNullOrEmpty(CurrentWrangler.SettingsFileName)) {
                        if (GUILayout.Button("QLoad")) {
                            SettingsFile.Load(CurrentWrangler.SettingsFileName, CurrentWrangler);
                            ReloadTempStrings();
                        }
                        if (GUILayout.Button("QSave")) {
                            SettingsFile.Save(CurrentWrangler.SettingsFileName, CurrentWrangler);
                            ReloadTempStrings();
                        }
                    }

                    if (GUILayout.Button("Load")) {
                        string Result = VNyanInterface.VNyanInterface.VNyanUI.openLoadFileDialog("Load Follow Cam profile", new[] { "json" });
                        if (!string.IsNullOrEmpty(Result)) {
                            SettingsFile.Load(Result, CurrentWrangler);
                            ReloadTempStrings();
                        }
                    }

                    if (GUILayout.Button("Save")) {
                        string Result = VNyanInterface.VNyanInterface.VNyanUI.openSaveFileDialog("Save Follow Cam profile as...", new[] { "json" });
                        if (!string.IsNullOrEmpty(Result)) {
                            SettingsFile.Save(Result, CurrentWrangler);
                        }
                    }

                    GUILayout.EndHorizontal();

                    GUILayout.BeginHorizontal();
                    {
                        GUILayout.BeginVertical();
                        {
                            Log("GUI: Camera Offset", 69);
                            GUILayout.BeginHorizontal();
                            {
                                GUILayout.Label("Camera Offset");
                                if (GUILayout.Button(CurrentWrangler.Settings.BaseBone.ToString())) { BoneSelector = 1; }
                                GUILayout.FlexibleSpace();
                            }
                            GUILayout.EndHorizontal();

                            GUILayout.BeginHorizontal();
                            {
                                GUILayout.Label($"X: ");
                                OffsetX = FloatTextField(OffsetX, out CurrentWrangler.Settings.OffsetPosition.x);
                                CurrentWrangler.Settings.StaticX = GUILayout.Toggle(CurrentWrangler.Settings.StaticX, "Static");
                                GUILayout.FlexibleSpace();
                            }
                            GUILayout.EndHorizontal();
                            FloatSlider(ref OffsetX, ref CurrentWrangler.Settings.OffsetPosition.x, -10, 10);
                            //Settings.OffsetPosition.x = GUILayout.HorizontalSlider(Settings.OffsetPosition.x, -10, 10);
                            GUILayout.BeginHorizontal();
                            {
                                GUILayout.Label($"Y: ");
                                OffsetY = FloatTextField(OffsetY, out CurrentWrangler.Settings.OffsetPosition.y);
                                CurrentWrangler.Settings.StaticY = GUILayout.Toggle(CurrentWrangler.Settings.StaticY, "Static");
                                GUILayout.FlexibleSpace();
                            }
                            GUILayout.EndHorizontal();
                            FloatSlider(ref OffsetY, ref CurrentWrangler.Settings.OffsetPosition.y, -10, 10);
                            //Settings.OffsetPosition.y = GUILayout.HorizontalSlider(Settings.OffsetPosition.y, -10, 10);
                            GUILayout.BeginHorizontal();
                            {
                                GUILayout.Label($"Z: ");
                                OffsetZ = FloatTextField(OffsetZ, out CurrentWrangler.Settings.OffsetPosition.z);
                                CurrentWrangler.Settings.StaticZ = GUILayout.Toggle(CurrentWrangler.Settings.StaticZ, "Static");
                                GUILayout.FlexibleSpace();
                            }
                            GUILayout.EndHorizontal();
                            FloatSlider(ref OffsetZ, ref CurrentWrangler.Settings.OffsetPosition.z, -10, 10);
                            //Settings.OffsetPosition.z = GUILayout.HorizontalSlider(Settings.OffsetPosition.z, -10, 10);

                            GUILayout.BeginHorizontal();
                            {
                                if (GUILayout.Toggle((CurrentWrangler.Settings.OffsetMode == CameraPosMode.Off), "Off")) { CurrentWrangler.Settings.OffsetMode = CameraPosMode.Off; }
                                if (GUILayout.Toggle((CurrentWrangler.Settings.OffsetMode == CameraPosMode.Absolute), "Absolute")) { CurrentWrangler.Settings.OffsetMode = CameraPosMode.Absolute; }
                                if (GUILayout.Toggle((CurrentWrangler.Settings.OffsetMode == CameraPosMode.Relative), "Relative")) { CurrentWrangler.Settings.OffsetMode = CameraPosMode.Relative; }
                            }
                            GUILayout.EndHorizontal();

                            Log("GUI: Camera Thresholds", 69);
                            GUILayout.BeginHorizontal();
                            {
                                GUILayout.Label($"Movement Lerp: ");
                                OffsetLerp = FloatTextField(OffsetLerp, out CurrentWrangler.Settings.MovementLerp);
                                GUILayout.FlexibleSpace();
                            }
                            GUILayout.EndHorizontal();

                            FloatSlider(ref OffsetLerp, ref CurrentWrangler.Settings.MovementLerp, 0, 3f);
                            //Settings.MaxMovementDistance = GUILayout.HorizontalSlider(Settings.MaxMovementDistance, 0, 0.01f);

                            GUILayout.BeginHorizontal();
                            {
                                GUILayout.Label($"Min Move Thresh: ");
                                OffsetMin = FloatTextField(OffsetMin, out CurrentWrangler.Settings.MinMovementThreshold);
                                GUILayout.FlexibleSpace();
                            }
                            GUILayout.EndHorizontal();
                            FloatSlider(ref OffsetMin, ref CurrentWrangler.Settings.MinMovementThreshold, 0, 1);
                            //Settings.MinMovementThreshold = GUILayout.HorizontalSlider(Settings.MinMovementThreshold, 0, 1);

                            GUILayout.BeginHorizontal();
                            {
                                GUILayout.Label($"Max Move Change: ");
                                OffsetMax = FloatTextField(OffsetMax, out CurrentWrangler.Settings.MaxMovementChange);
                                GUILayout.FlexibleSpace();
                            }
                            GUILayout.EndHorizontal();
                            FloatSlider(ref OffsetMax, ref CurrentWrangler.Settings.MaxMovementChange, 0, 1);


                            Log("GUI: Camera status", 69);
                            GUILayout.Label($"MChg: {CurrentWrangler.Persist_PrevMoveAmount.ToString()}");
                            GUILayout.Label($"FCam: {CurrentWrangler.CurrentCamera.position.ToString()}");
                            GUILayout.BeginHorizontal();
                            {
                                GUILayout.Label($"VCam: {CurrentWrangler.CurrentCamera.position.ToString()}");
                                if (!CurrentWrangler.Enabled) {
                                    if (GUILayout.Button("Copy")) {
                                        Transform CopyBaseBoneTransform = AvatarAnimator.GetBoneTransform((HumanBodyBones)CurrentWrangler.Settings.BaseBone);
                                        if (CurrentWrangler.Settings.StaticX) {
                                            CurrentWrangler.Settings.Offset_X = CurrentWrangler.CurrentCamera.position.x;
                                        } else {
                                            CurrentWrangler.Settings.Offset_X = CurrentWrangler.CurrentCamera.position.x - CopyBaseBoneTransform.position.x;
                                        }
                                        if (CurrentWrangler.Settings.StaticY) {
                                            CurrentWrangler.Settings.Offset_Y = CurrentWrangler.CurrentCamera.position.y;
                                        } else {
                                            CurrentWrangler.Settings.Offset_Y = CurrentWrangler.CurrentCamera.position.y - CopyBaseBoneTransform.position.y;
                                        }
                                        if (CurrentWrangler.Settings.StaticZ) {
                                            CurrentWrangler.Settings.Offset_Z = CurrentWrangler.CurrentCamera.position.z;
                                        } else {
                                            CurrentWrangler.Settings.Offset_Z = CurrentWrangler.CurrentCamera.position.z - CopyBaseBoneTransform.position.z;
                                        }
                                        ReloadTempStrings();
                                    }
                                }
                                GUILayout.FlexibleSpace();
                            }
                            GUILayout.EndHorizontal();
                            GUILayout.Label($"Trg: {CurrentWrangler.CurrentCamera.position.ToString()}");
                            GUILayout.Label($"Bone: {BaseBoneTransform.position.ToString()}");
                        }
                        GUILayout.EndVertical();
                        GUILayout.BeginVertical();
                        {
                            GUILayout.BeginHorizontal();
                            {
                                GUILayout.Label("Look at bone");
                                if (GUILayout.Button(CurrentWrangler.Settings.LookAtBone.ToString())) { BoneSelector = 2; }
                                GUILayout.FlexibleSpace();
                            }
                            GUILayout.EndHorizontal();
                            GUILayout.BeginHorizontal();
                            {
                                GUILayout.Label($"X: ");
                                LookAtOffsetX = FloatTextField(LookAtOffsetX, out CurrentWrangler.Settings.LookAtOffsetPosition.x);
                                CurrentWrangler.Settings.LookAtStaticX = GUILayout.Toggle(CurrentWrangler.Settings.LookAtStaticX, "Static");
                                GUILayout.FlexibleSpace();
                            }
                            GUILayout.EndHorizontal();
                            FloatSlider(ref LookAtOffsetX, ref CurrentWrangler.Settings.LookAtOffsetPosition.x, -10, 10);
                            //Settings.LookAtOffsetPosition.x = GUILayout.HorizontalSlider(Settings.LookAtOffsetPosition.x, -10, 10);
                            GUILayout.BeginHorizontal();
                            {
                                GUILayout.Label($"Y: ");
                                LookAtOffsetY = FloatTextField(LookAtOffsetY, out CurrentWrangler.Settings.LookAtOffsetPosition.y);
                                CurrentWrangler.Settings.LookAtStaticY = GUILayout.Toggle(CurrentWrangler.Settings.LookAtStaticY, "Static");
                                GUILayout.FlexibleSpace();
                            }
                            GUILayout.EndHorizontal();
                            FloatSlider(ref LookAtOffsetY, ref CurrentWrangler.Settings.LookAtOffsetPosition.y, -10, 10);
                            //Settings.LookAtOffsetPosition.y = GUILayout.HorizontalSlider(Settings.LookAtOffsetPosition.y, -10, 10);
                            GUILayout.BeginHorizontal();
                            {
                                GUILayout.Label($"Z: ");
                                LookAtOffsetZ = FloatTextField(LookAtOffsetZ, out CurrentWrangler.Settings.LookAtOffsetPosition.z);
                                CurrentWrangler.Settings.LookAtStaticZ = GUILayout.Toggle(CurrentWrangler.Settings.LookAtStaticZ, "Static");
                                GUILayout.FlexibleSpace();
                            }
                            GUILayout.EndHorizontal();
                            FloatSlider(ref LookAtOffsetZ, ref CurrentWrangler.Settings.LookAtOffsetPosition.z, -10, 10);
                            //Settings.LookAtOffsetPosition.z = GUILayout.HorizontalSlider(Settings.LookAtOffsetPosition.z, -10, 10);
                            GUILayout.BeginHorizontal();
                            {
                                if (GUILayout.Toggle((CurrentWrangler.Settings.RotationMode == CameraPosMode.Off), "Off")) { CurrentWrangler.Settings.RotationMode = CameraPosMode.Off; }
                                if (GUILayout.Toggle((CurrentWrangler.Settings.RotationMode == CameraPosMode.Absolute), "Absolute")) { CurrentWrangler.Settings.RotationMode = CameraPosMode.Absolute; }
                                if (GUILayout.Toggle((CurrentWrangler.Settings.RotationMode == CameraPosMode.Relative), "Relative")) { CurrentWrangler.Settings.RotationMode = CameraPosMode.Relative; }
                            }
                            GUILayout.EndHorizontal();
                            GUILayout.BeginHorizontal();
                            {
                                GUILayout.Label($"Rotation Lerp: ");
                                LookAtLerp = FloatTextField(LookAtLerp, out CurrentWrangler.Settings.RotationLerp);
                                GUILayout.FlexibleSpace();
                            }
                            GUILayout.EndHorizontal();
                            FloatSlider(ref LookAtLerp, ref CurrentWrangler.Settings.RotationLerp, 0, 6f);
                            //Settings.MaxRotation = GUILayout.HorizontalSlider(Settings.MaxRotation, 0, 1);

                            GUILayout.BeginHorizontal();
                            {
                                GUILayout.Label($"Min rotation thresh: ");
                                LookAtMin = FloatTextField(LookAtMin, out CurrentWrangler.Settings.MinRotationThreshold);
                                GUILayout.FlexibleSpace();
                            }
                            GUILayout.EndHorizontal();
                            FloatSlider(ref LookAtMin, ref CurrentWrangler.Settings.MinRotationThreshold, 0, 360);
                            //Settings.MinRotationThreshold = GUILayout.HorizontalSlider(Settings.MinRotationThreshold, 0, 360);

                            GUILayout.BeginHorizontal();
                            {
                                GUILayout.Label($"Min Bone Dist: ");
                                BoneMinDist = FloatTextField(BoneMinDist, out CurrentWrangler.Settings.MinDistanceFromBone);
                                GUILayout.FlexibleSpace();
                            }
                            GUILayout.EndHorizontal();
                            FloatSlider(ref BoneMinDist, ref CurrentWrangler.Settings.MinDistanceFromBone, 0, 10);

                            GUILayout.Label(CurrentWrangler.Persist_PrevRotAmount.ToString());
                            GUILayout.Label(CurrentWrangler.CurrentCamera.rotation.eulerAngles.ToString());
                            GUILayout.BeginHorizontal();
                            {

                                GUILayout.Label(CurrentWrangler.CurrentCamera.rotation.eulerAngles.ToString());
                                if (!CurrentWrangler.Enabled) {
                                    if (GUILayout.Button("Copy")) {
                                        Transform LookAtBoneTransform = AvatarAnimator.GetBoneTransform((HumanBodyBones)CurrentWrangler.Settings.LookAtBone);
                                        float BoneZ = LookAtBoneTransform.position.z;
                                        float HitPoint;
                                        Ray CameraRay = new Ray(CurrentWrangler.CurrentCamera.position, CurrentWrangler.CurrentCamera.forward);
                                        Plane CollisionPlane = new Plane(new Vector3(0, 0, BoneZ), new Vector3(1, 1, BoneZ), new Vector3(0, 1, BoneZ));
                                        CollisionPlane.Raycast(CameraRay, out HitPoint);
                                        Vector3 GlobalLookAtPos = CameraRay.GetPoint(HitPoint);
                                        if (CurrentWrangler.Settings.LookAtStaticX) {
                                            CurrentWrangler.Settings.LookAtOffset_X = GlobalLookAtPos.x;
                                        } else {
                                            CurrentWrangler.Settings.LookAtOffset_X = GlobalLookAtPos.x - LookAtBoneTransform.position.x;
                                        }
                                        if (CurrentWrangler.Settings.LookAtStaticY) {
                                            CurrentWrangler.Settings.LookAtOffset_Y = GlobalLookAtPos.y;
                                        } else {
                                            CurrentWrangler.Settings.LookAtOffset_Y = GlobalLookAtPos.y - LookAtBoneTransform.position.y;
                                        }
                                        ReloadTempStrings();
                                    }
                                    GUILayout.FlexibleSpace();
                                }
                            }
                            GUILayout.EndHorizontal();
                            GUILayout.Label("");
                            GUILayout.Label(CurrentWrangler.Persist_LookAtTrgPos.ToString());

                        }
                        GUILayout.EndVertical();
                        
                    }
                    GUILayout.EndHorizontal();
                    GUILayout.BeginHorizontal();
                    DWidth = (int)GUILayout.HorizontalSlider((float)DWidth, MinWidth, MaxWidth, GUILayout.MaxWidth(200));
                    GUILayout.FlexibleSpace();
                    GUILayout.Label($"FollowCam v{VNyan_Handlers.strVersion}        ");
                    GUILayout.EndHorizontal();

                } else {
                    GUILayout.BeginHorizontal();
                    GUILayout.Label("Select a bone");
                    GUILayout.FlexibleSpace();
                    if (GUILayout.Button(" X ")) { BoneSelector = 0; }
                    GUILayout.EndHorizontal();

                    foreach (HumanBodyBones Bone in BoneSelectorList) {
                        if (GUILayout.Button(Bone.ToString())) {
                            switch (BoneSelector) {
                                case 1:
                                    CurrentWrangler.Settings.BaseBone = Bone;
                                    break;
                                case 2:
                                    CurrentWrangler.Settings.LookAtBone = Bone;
                                    break;
                            }
                            BoneSelector = 0;
                        }
                    }
                    GUILayout.FlexibleSpace();
                }

                GUILayout.EndArea();
            } catch (Exception ex) {
                Log(ex.ToString());
            }
        }
    }
}
