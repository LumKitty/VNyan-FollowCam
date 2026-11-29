using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEngine;
using UnityEngine.TextCore.Text;
using VNyanInterface;
using static VNyan_FollowCam.Functions;

namespace VNyan_FollowCam {

    public enum CameraPosMode {
        Off = 0,
        Absolute = 1,
        Relative = 2
    }

    internal class SpoutCameraSettings {
        public string Name;
        public string SettingsFileName;
        public int Width;
        public int Height;
        public float FocalLength;
        public bool ShowAvatar;
        public bool ShowCObjects;
        public bool ShowWorld;
        public bool ShowSkyBox;
            
        [JsonConstructor]
        internal SpoutCameraSettings(string Name, string SettingsFileName, int Width = -1, int Height = -1, float FocalLength = -1, bool ShowAvatar = true, bool ShowCObjects = true, bool ShowWorld = true, bool ShowSkyBox = false) {
            this.Name = Name;
            this.SettingsFileName = SettingsFileName;
            if (Width == -1)       { this.Width = Screen.width;                  } else { this.Width = Width; }
            if (Height == -1)      { this.Height = Screen.height;                } else { this.Height = Height; }
            if (FocalLength == -1) { this.FocalLength = Camera.main.fieldOfView; } else { this.FocalLength = FocalLength; }
            this.ShowAvatar = ShowAvatar;
            this.ShowCObjects = ShowCObjects;
            this.ShowWorld = ShowWorld;
            this.ShowSkyBox = ShowSkyBox;
        }
    }

    internal class __GlobalSettings {
        internal static string SettingsFileName = VNyanInterface.VNyanInterface.VNyanSettings.getProfilePath() + "\\FollowCam.json";
        public string MainCameraSettingsFile = VNyanInterface.VNyanInterface.VNyanSettings.getProfilePath() + "\\FollowCam-MainCam.json";
        public int CalculationFPS = 60;
        public int LogLevel = 4;
        public List<SpoutCameraSettings> SpoutCameras = new List<SpoutCameraSettings>();
    }
    
    public class __Settings {
        [JsonIgnore] public HumanBodyBones BaseBone;
        [JsonIgnore] public HumanBodyBones LookAtBone;
        public string CameraBoneBase { get { return BaseBone.ToString();   } set { Enum.TryParse<HumanBodyBones>(value, out BaseBone); } }
        public string LookAt         { get { return LookAtBone.ToString(); } set { Enum.TryParse<HumanBodyBones>(value, out LookAtBone); } }

        [JsonIgnore] public Vector3 OffsetPosition = new Vector3();
        public float Offset_X { get { return OffsetPosition.x; } set { OffsetPosition.x = value; } }
        public float Offset_Y { get { return OffsetPosition.y; } set { OffsetPosition.y = value; } }
        public float Offset_Z { get { return OffsetPosition.z; } set { OffsetPosition.z = value; } }
        public bool StaticX;
        public bool StaticY;
        public bool StaticZ;
        public CameraPosMode OffsetMode = CameraPosMode.Relative;

        public float MovementLerp;
        
        public float MinMovementThreshold;
        public float MaxMovementChange;

        [JsonIgnore] public Vector3 LookAtOffsetPosition = new Vector3();
        public float LookAtOffset_X { get { return LookAtOffsetPosition.x; } set { LookAtOffsetPosition.x = value; } }
        public float LookAtOffset_Y { get { return LookAtOffsetPosition.y; } set { LookAtOffsetPosition.y = value; } }
        public float LookAtOffset_Z { get { return LookAtOffsetPosition.z; } set { LookAtOffsetPosition.z = value; } }
        public bool LookAtStaticX;
        public bool LookAtStaticY;
        public bool LookAtStaticZ;
        public CameraPosMode RotationMode = CameraPosMode.Relative;

        public float RotationLerp;
        public float MinRotationThreshold;
        public float MinDistanceFromBone;

        public float MaxMovementDistance; // Obsolete, remove before final release
        public float MaxRotation; // Obsolete, remove before final release
    }

    internal static class _Settings {
        //internal static __Settings Settings = new __Settings();
        internal static __GlobalSettings GlobalSettings = new __GlobalSettings();
    }

    internal static class SettingsFile {

        internal static bool Load(string FileName, CameraWrangler CurrentWrangler, bool UpdateLastProfile = true) {
            try {
                if (File.Exists(FileName)) {
                    Log($"Loading {FileName}");
                    __Settings? TempSettings = JsonConvert.DeserializeObject<__Settings>(File.ReadAllText(FileName));
                    if (TempSettings != null) {
                        bool GUIStatus = FullGUI.IsActive;
                        if (GUIStatus) { FullGUI.SetActive(false); }
                        if (TempSettings.MovementLerp == 0) { TempSettings.MovementLerp = TempSettings.MaxMovementDistance * 60; } // Obsolete, remove before final release
                        if (TempSettings.RotationLerp == 0) { TempSettings.RotationLerp = TempSettings.MaxRotation * 60; } // Obsolete, remove before final release
                        CurrentWrangler.Settings = TempSettings;
                        if (UpdateLastProfile) { CurrentWrangler.SettingsFileName = FileName; }
                        FullGUI.SetActive(GUIStatus);
                        return true;
                    } else {
                        Log($"Invalid settings file: {FileName}");
                    }
                } else {
                    Log($"Could not find {FileName}");
                }
                return false;
            } catch (Exception ex) {
                Log(ex.ToString());
                return false;
            }
        }
        internal static void Save(string FileName, CameraWrangler CurrentWrangler, bool UpdateLastProfile = true) {
            try {
                Log($"Saving to {FileName}");
                File.WriteAllText(FileName, JsonConvert.SerializeObject(CurrentWrangler.Settings, Formatting.Indented));
                if (UpdateLastProfile) { CurrentWrangler.SettingsFileName = FileName; }
            } catch (Exception ex) {
                Log(ex.ToString());
            }
        }

        internal static void SaveGlobal() {
            try {
                _Settings.GlobalSettings.SpoutCameras.Clear();
                for(int n=1; n<FollowCam.objCameras.Count; n++) { // Again, yes 1 is correct, as 0 is main camera
                    _Settings.GlobalSettings.SpoutCameras.Add(new SpoutCameraSettings(
                        FollowCam.objCameras[n].Wrangler.Name, 
                        FollowCam.objCameras[n].Wrangler.SettingsFileName,
                        FollowCam.objCameras[n].Width,
                        FollowCam.objCameras[n].Height,
                        FollowCam.objCameras[n].FocalLength,
                        FollowCam.objCameras[n].ShowAvatar,
                        FollowCam.objCameras[n].ShowCObject,
                        FollowCam.objCameras[n].ShowWorld,
                        FollowCam.objCameras[n].ShowSkyBox
                    ));
                }
                Log($"Saving to {__GlobalSettings.SettingsFileName}");
                File.WriteAllText(__GlobalSettings.SettingsFileName, JsonConvert.SerializeObject(_Settings.GlobalSettings, Formatting.Indented));
            } catch (Exception ex) {
                Log(ex.ToString());
            }
        }

        internal static bool LoadGlobal() {
            try {
                if (File.Exists(__GlobalSettings.SettingsFileName)) {
                    Log($"Loading {__GlobalSettings.SettingsFileName}");
                    __GlobalSettings? TempSettings = JsonConvert.DeserializeObject<__GlobalSettings>(File.ReadAllText(__GlobalSettings.SettingsFileName));
                    if (TempSettings != null) {
                        _Settings.GlobalSettings = TempSettings;
                        
                    } else {
                        Log($"Invalid settings file: {__GlobalSettings.SettingsFileName}");
                    }
                } else {
                    Log($"Could not find {__GlobalSettings.SettingsFileName}");
                }
                return false;
            } catch (Exception ex) {
                Log(ex.ToString());
                return false;
            }
        }

        // internal SpoutCamera(string SettingsFileName, string SourceName, int Width = -1, int Height = -1, float FocalLength = -1, bool ShowAvatar = true, bool ShowCObject = true, bool ShowWorld = true, bool ShowSkyBox = false) {
        internal static void CreateCamerasFromGlobal() {
            foreach (SpoutCameraSettings SCS in _Settings.GlobalSettings.SpoutCameras) {
                FollowCam.objCameras.Add(new SpoutCamera(SCS.SettingsFileName, SCS.Name, SCS.Width, SCS.Height, SCS.FocalLength, SCS.ShowAvatar, SCS.ShowCObjects, SCS.ShowWorld, SCS.ShowSkyBox));
                Log($"Created Spout2 camera {SCS.Name}");
            }
        }
    }
}
