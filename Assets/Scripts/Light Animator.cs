using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering.Universal;

public class LightAnimator : MonoBehaviour
{
    public AnimatedLight[] lights;
    private void Update()
    {
        foreach (AnimatedLight light in lights)
        {
            light.animate(Time.deltaTime);
        }
    }

    [System.Serializable]
    public class AnimatedLight
    {
        static public bool editorPreview = true;

        public Light2D light;

        public bool loop;

        public bool animateIntensity;
        public float intensityStart = 8f;
        public float intensityEnd = 0f;
        public float intensityDuration = 0.5f;
        public AnimationCurve intensityCurve = AnimationCurve.EaseInOut(0f, 1f, 1f, 0f);
        public bool perlinIntensity;
        public float perlinIntensitySpeed = 1f;
        public bool fadeIn;
        public float fadeInDuration = 0.5f;
        public bool fadeOut;
        public float fadeOutDuration = 0.5f;

        public bool animateRange;
        public float rangeStartInner = 8f;
        public float rangeEndInner = 0f;

        public float rangeStartOuter = 8f;
        public float rangeEndOuter = 0f;
        public float rangeDuration = 0.5f;
        public AnimationCurve rangeCurve = AnimationCurve.EaseInOut(0f, 1f, 1f, 0f);
        public bool perlinRange;
        public float perlinRangeSpeed = 1f;

        public bool animateColor;
        public Gradient colorGradient;
        public float colorDuration = 0.5f;
        public AnimationCurve colorCurve = AnimationCurve.EaseInOut(0f, 1f, 1f, 0f);
        public bool perlinColor;
        public float perlinColorSpeed = 1f;

        public void animate(float time)
        {
#if UNITY_EDITOR
            if (!editorPreview && !EditorApplication.isPlaying)
            {
                return;
            }
#endif

            if (light != null)
            {
                if (animateIntensity)
                {
                    float delta = loop ? Mathf.Clamp01((time % intensityDuration) / intensityDuration) : Mathf.Clamp01(time / intensityDuration);
                    delta = perlinIntensity ? Mathf.PerlinNoise(Time.time * perlinIntensitySpeed, 0f) : intensityCurve.Evaluate(delta);
                    light.intensity = Mathf.LerpUnclamped(intensityEnd, intensityStart, delta);

                    if (fadeIn && time < fadeInDuration)
                    {
                        light.intensity *= Mathf.Clamp01(time / fadeInDuration);
                    }
                }

                if (animateRange)
                {
                    float delta = loop ? Mathf.Clamp01((time % rangeDuration) / rangeDuration) : Mathf.Clamp01(time / rangeDuration);
                    delta = perlinRange ? Mathf.PerlinNoise(Time.time * perlinRangeSpeed, 10f) : rangeCurve.Evaluate(delta);
                    light.pointLightInnerRadius = Mathf.LerpUnclamped(rangeEndInner, rangeStartInner, delta);
                    light.pointLightOuterRadius = Mathf.LerpUnclamped(rangeEndOuter, rangeStartOuter, delta);

                }

                if (animateColor)
                {
                    float delta = loop ? Mathf.Clamp01((time % colorDuration) / colorDuration) : Mathf.Clamp01(time / colorDuration);
                    delta = perlinColor ? Mathf.PerlinNoise(Time.time * perlinColorSpeed, 0f) : colorCurve.Evaluate(delta);
                    light.color = colorGradient.Evaluate(delta);
                }
            }
        }

        public void animateFadeOut(float time)
        {
            if (fadeOut && light != null)
            {
                light.intensity *= 1.0f - Mathf.Clamp01(time / fadeOutDuration);
            }
        }

        public void reset()
        {
            if (light != null)
            {
                if (animateIntensity)
                {
                    light.intensity = (fadeIn || fadeOut) ? 0 : intensityEnd;
                }

                if (animateRange)
                {
                    light.pointLightInnerRadius = rangeEndInner;
                    light.pointLightOuterRadius = rangeEndOuter;
                }

                if (animateColor)
                {
                    light.color = colorGradient.Evaluate(1f);
                }
            }
        }

        #region Animated Light Property Drawer
#if UNITY_EDITOR
        [CustomPropertyDrawer(typeof(AnimatedLight))]
        public class AnimatedLightDrawer : PropertyDrawer
        {
            SerializedProperty light;

            SerializedProperty loop;

            SerializedProperty animateIntensity;
            SerializedProperty intensityStart;
            SerializedProperty intensityEnd;
            SerializedProperty intensityDuration;
            SerializedProperty intensityCurve;
            SerializedProperty perlinIntensity;
            SerializedProperty perlinIntensitySpeed;
            SerializedProperty fadeIn;
            SerializedProperty fadeInDuration;
            SerializedProperty fadeOut;
            SerializedProperty fadeOutDuration;

            SerializedProperty animateRange;
            SerializedProperty rangeStartInner;
            SerializedProperty rangeEndInner;
            SerializedProperty rangeStartOuter;
            SerializedProperty rangeEndOuter;
            SerializedProperty rangeDuration;
            SerializedProperty rangeCurve;
            SerializedProperty perlinRange;
            SerializedProperty perlinRangeSpeed;

            SerializedProperty animateColor;
            SerializedProperty colorGradient;
            SerializedProperty colorDuration;
            SerializedProperty colorCurve;
            SerializedProperty perlinColor;
            SerializedProperty perlinColorSpeed;

            void fetchProperties(SerializedProperty property)
            {
                light = property.FindPropertyRelative("light");

                loop = property.FindPropertyRelative("loop");

                animateIntensity = property.FindPropertyRelative("animateIntensity");
                intensityStart = property.FindPropertyRelative("intensityStart");
                intensityEnd = property.FindPropertyRelative("intensityEnd");
                intensityDuration = property.FindPropertyRelative("intensityDuration");
                intensityCurve = property.FindPropertyRelative("intensityCurve");
                perlinIntensity = property.FindPropertyRelative("perlinIntensity");
                perlinIntensitySpeed = property.FindPropertyRelative("perlinIntensitySpeed");
                fadeIn = property.FindPropertyRelative("fadeIn");
                fadeInDuration = property.FindPropertyRelative("fadeInDuration");
                fadeOut = property.FindPropertyRelative("fadeOut");
                fadeOutDuration = property.FindPropertyRelative("fadeOutDuration");

                animateRange = property.FindPropertyRelative("animateRange");
                rangeStartInner = property.FindPropertyRelative("rangeStartInner");
                rangeEndInner = property.FindPropertyRelative("rangeEndInner");
                rangeStartOuter = property.FindPropertyRelative("rangeStartOuter");
                rangeEndOuter = property.FindPropertyRelative("rangeEndOuter");
                rangeDuration = property.FindPropertyRelative("rangeDuration");
                rangeCurve = property.FindPropertyRelative("rangeCurve");
                perlinRange = property.FindPropertyRelative("perlinRange");
                perlinRangeSpeed = property.FindPropertyRelative("perlinRangeSpeed");

                animateColor = property.FindPropertyRelative("animateColor");
                colorGradient = property.FindPropertyRelative("colorGradient");
                colorDuration = property.FindPropertyRelative("colorDuration");
                colorCurve = property.FindPropertyRelative("colorCurve");
                perlinColor = property.FindPropertyRelative("perlinColor");
                perlinColorSpeed = property.FindPropertyRelative("perlinColorSpeed");
            }

            static GUIContent[] ModePopupLabels = new GUIContent[] { new GUIContent("Curve"), new GUIContent("Perlin Noise") };
            static GUIContent IntensityModeLabel = new GUIContent("Intensity Mode");
            static GUIContent RangeModeLabel = new GUIContent("Range Mode");
            static GUIContent ColorModeLabel = new GUIContent("Color Mode");

            const float INDENT_WIDTH = 15f;
            const float PADDING = 4f;

            void startIndent(ref Rect rect)
            {
                EditorGUIUtility.labelWidth -= INDENT_WIDTH;
                rect.xMin += INDENT_WIDTH;
            }

            void endIndent(ref Rect rect)
            {
                EditorGUIUtility.labelWidth += INDENT_WIDTH;
                rect.xMin -= INDENT_WIDTH;
            }

            public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
            {
                fetchProperties(property);

                Rect rect = EditorGUI.IndentedRect(position);

                //Rect lineRect = rect;
                //lineRect.height = 1;
                //lineRect.y -= 2;
                //EditorGUI.DrawRect(lineRect, Color.gray);

                if (Event.current.type == EventType.Repaint)
                {
                    EditorStyles.helpBox.Draw(rect, GUIContent.none, 0);
                }

                EditorGUIUtility.labelWidth -= INDENT_WIDTH;

                rect.height = EditorGUIUtility.singleLineHeight;
                rect.xMax -= PADDING;
                rect.y += PADDING;
                float propSpace = EditorGUIUtility.singleLineHeight + EditorGUIUtility.standardVerticalSpacing;

                EditorGUI.PropertyField(rect, light); rect.y += propSpace;
                EditorGUI.PropertyField(rect, loop); rect.y += propSpace;

                EditorGUI.PropertyField(rect, animateIntensity); rect.y += propSpace;
                if (animateIntensity.boolValue)
                {
                    startIndent(ref rect);
                    {

                        EditorGUI.PropertyField(rect, intensityStart); rect.y += propSpace;
                        EditorGUI.PropertyField(rect, intensityEnd); rect.y += propSpace;

                        int val = EditorGUI.Popup(rect, IntensityModeLabel, perlinIntensity.boolValue ? 1 : 0, ModePopupLabels); rect.y += propSpace;
                        if (val == 1 && !perlinIntensity.boolValue)
                        {
                            perlinIntensity.boolValue = true;
                        }
                        else if (val == 0 && perlinIntensity.boolValue)
                        {
                            perlinIntensity.boolValue = false;
                        }

                        startIndent(ref rect);
                        {
                            if (perlinIntensity.boolValue)
                            {
                                EditorGUI.PropertyField(rect, perlinIntensitySpeed); rect.y += propSpace;
                            }
                            else
                            {
                                EditorGUI.PropertyField(rect, intensityDuration); rect.y += propSpace;
                                EditorGUI.PropertyField(rect, intensityCurve); rect.y += propSpace;
                            }
                        }
                        endIndent(ref rect);

                        EditorGUI.PropertyField(rect, fadeIn); rect.y += propSpace;
                        if (fadeIn.boolValue)
                        {
                            startIndent(ref rect);
                            EditorGUI.PropertyField(rect, fadeInDuration); rect.y += propSpace;
                            endIndent(ref rect);
                        }

                        EditorGUI.PropertyField(rect, fadeOut); rect.y += propSpace;
                        if (fadeOut.boolValue)
                        {
                            startIndent(ref rect);
                            EditorGUI.PropertyField(rect, fadeOutDuration); rect.y += propSpace;
                            endIndent(ref rect);
                        }

                    }
                    endIndent(ref rect);
                }

                EditorGUI.PropertyField(rect, animateRange); rect.y += propSpace;
                if (animateRange.boolValue)
                {
                    startIndent(ref rect);
                    {
                        EditorGUI.PropertyField(rect, rangeStartInner); rect.y += propSpace;
                        EditorGUI.PropertyField(rect, rangeEndInner); rect.y += propSpace;
                        EditorGUI.PropertyField(rect, rangeStartOuter); rect.y += propSpace;
                        EditorGUI.PropertyField(rect, rangeEndOuter); rect.y += propSpace;

                        int val = EditorGUI.Popup(rect, RangeModeLabel, perlinRange.boolValue ? 1 : 0, ModePopupLabels); rect.y += propSpace;
                        if (val == 1 && !perlinRange.boolValue)
                        {
                            perlinRange.boolValue = true;
                        }
                        else if (val == 0 && perlinRange.boolValue)
                        {
                            perlinRange.boolValue = false;
                        }

                        startIndent(ref rect);
                        {
                            if (perlinRange.boolValue)
                            {
                                EditorGUI.PropertyField(rect, perlinRangeSpeed); rect.y += propSpace;
                            }
                            else
                            {
                                EditorGUI.PropertyField(rect, rangeDuration); rect.y += propSpace;
                                EditorGUI.PropertyField(rect, rangeCurve); rect.y += propSpace;
                            }
                        }
                        endIndent(ref rect);
                    }
                    endIndent(ref rect);
                }

                EditorGUI.PropertyField(rect, animateColor); rect.y += propSpace;
                if (animateColor.boolValue)
                {
                    startIndent(ref rect);
                    {

                        EditorGUI.PropertyField(rect, colorGradient); rect.y += propSpace;

                        int val = EditorGUI.Popup(rect, ColorModeLabel, perlinColor.boolValue ? 1 : 0, ModePopupLabels); rect.y += propSpace;
                        if (val == 1 && !perlinColor.boolValue)
                        {
                            perlinColor.boolValue = true;
                        }
                        else if (val == 0 && perlinColor.boolValue)
                        {
                            perlinColor.boolValue = false;
                        }

                        startIndent(ref rect);
                        {

                            if (perlinColor.boolValue)
                            {
                                EditorGUI.PropertyField(rect, perlinColorSpeed); rect.y += propSpace;
                            }
                            else
                            {
                                EditorGUI.PropertyField(rect, colorDuration); rect.y += propSpace;
                                EditorGUI.PropertyField(rect, colorCurve); rect.y += propSpace;
                            }
                        }
                        endIndent(ref rect);
                    }
                    endIndent(ref rect);
                }

                EditorGUIUtility.labelWidth += INDENT_WIDTH;

                if (GUI.changed)
                {
                    property.serializedObject.ApplyModifiedProperties();
                }
            }

            public override float GetPropertyHeight(SerializedProperty property, GUIContent label)
            {
                fetchProperties(property);

                float propSpace = EditorGUIUtility.singleLineHeight + EditorGUIUtility.standardVerticalSpacing;
                int count = 5;

                if (animateIntensity.boolValue)
                {
                    count += 3;
                    count += perlinIntensity.boolValue ? 1 : 2;
                    count += 1;
                    count += fadeIn.boolValue ? 1 : 0;
                    count += 1;
                    count += fadeOut.boolValue ? 1 : 0;
                }

                if (animateRange.boolValue)
                {
                    count += 3;
                    count += perlinRange.boolValue ? 1 : 2;
                }

                if (animateColor.boolValue)
                {
                    count += 2;
                    count += perlinColor.boolValue ? 1 : 2;
                }

                return count * propSpace + PADDING * 2;
            }
        }
#endif
        #endregion

    }
}
