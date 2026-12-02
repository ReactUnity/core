using System;
using System.Collections.Generic;
using Yoga;
using ReactUnity.Styling;
using ReactUnity.Types;
using TMPro;
using UnityEngine;
using UnityEngine.UIElements;

namespace ReactUnity.UIToolkit
{
    public static class StylingHelpers
    {
        public static Dictionary<TextAlignmentOptions, TextAnchor> TextAlignMap = new Dictionary<TextAlignmentOptions, TextAnchor>() {
            { TextAlignmentOptions.TopLeft, TextAnchor.UpperLeft },
            { TextAlignmentOptions.Top, TextAnchor.UpperCenter },
            { TextAlignmentOptions.TopRight, TextAnchor.UpperRight },
            { TextAlignmentOptions.TopJustified, TextAnchor.UpperCenter },
            { TextAlignmentOptions.TopFlush, TextAnchor.UpperCenter },
            { TextAlignmentOptions.TopGeoAligned, TextAnchor.UpperCenter },
            { TextAlignmentOptions.Left, TextAnchor.MiddleLeft },
            { TextAlignmentOptions.Center, TextAnchor.MiddleCenter },
            { TextAlignmentOptions.Right, TextAnchor.MiddleRight },
            { TextAlignmentOptions.Justified, TextAnchor.MiddleCenter },
            { TextAlignmentOptions.Flush, TextAnchor.MiddleCenter },
            { TextAlignmentOptions.CenterGeoAligned, TextAnchor.MiddleCenter },
            { TextAlignmentOptions.BottomLeft, TextAnchor.LowerLeft },
            { TextAlignmentOptions.Bottom, TextAnchor.LowerCenter },
            { TextAlignmentOptions.BottomRight, TextAnchor.LowerRight },
            { TextAlignmentOptions.BottomJustified, TextAnchor.LowerCenter },
            { TextAlignmentOptions.BottomFlush, TextAnchor.LowerCenter },
            { TextAlignmentOptions.BottomGeoAligned, TextAnchor.LowerCenter },
            { TextAlignmentOptions.BaselineLeft, TextAnchor.MiddleLeft },
            { TextAlignmentOptions.Baseline, TextAnchor.MiddleCenter },
            { TextAlignmentOptions.BaselineRight, TextAnchor.MiddleRight },
            { TextAlignmentOptions.BaselineJustified, TextAnchor.MiddleCenter },
            { TextAlignmentOptions.BaselineFlush, TextAnchor.MiddleCenter },
            { TextAlignmentOptions.BaselineGeoAligned, TextAnchor.MiddleCenter },
            { TextAlignmentOptions.MidlineLeft, TextAnchor.MiddleLeft },
            { TextAlignmentOptions.Midline, TextAnchor.MiddleCenter },
            { TextAlignmentOptions.MidlineRight, TextAnchor.MiddleRight },
            { TextAlignmentOptions.MidlineJustified, TextAnchor.MiddleCenter },
            { TextAlignmentOptions.MidlineFlush, TextAnchor.MiddleCenter },
            { TextAlignmentOptions.MidlineGeoAligned, TextAnchor.MiddleCenter },
            { TextAlignmentOptions.CaplineLeft, TextAnchor.MiddleLeft },
            { TextAlignmentOptions.Capline, TextAnchor.MiddleCenter },
            { TextAlignmentOptions.CaplineRight, TextAnchor.MiddleRight },
            { TextAlignmentOptions.CaplineJustified, TextAnchor.MiddleCenter },
            { TextAlignmentOptions.CaplineFlush, TextAnchor.MiddleCenter },
            { TextAlignmentOptions.CaplineGeoAligned, TextAnchor.MiddleCenter },
            { TextAlignmentOptions.Converted, TextAnchor.UpperLeft },
        };

        public static StyleLength YogaValueToStyleLength(YogaValue value)
        {
            if (value.Unit == YogaUnit.Auto) return new StyleLength(StyleKeyword.Auto);
            if (value.Unit == YogaUnit.Undefined) return new StyleLength(StyleKeyword.Null);
            if (float.IsNaN(value.Value)) return new StyleLength(StyleKeyword.Null);
            if (value.Unit == YogaUnit.Percent) return new StyleLength(new Length(value.Value, LengthUnit.Percent));
            if (value.Unit == YogaUnit.Point) return new StyleLength(new Length(value.Value, LengthUnit.Pixel));
            return new StyleLength(StyleKeyword.Initial);
        }


        public static YogaValue StyleLengthToYogaValue(StyleLength value)
        {
            if (value.keyword == StyleKeyword.Auto) return YogaValue.Auto();
            if (value.keyword == StyleKeyword.Null || value.keyword == StyleKeyword.None || value.keyword == StyleKeyword.Initial)
                return YogaValue.Undefined();
            if (value.value.unit == LengthUnit.Percent) return YogaValue.Percent(value.value.value);
            if (value.value.unit == LengthUnit.Pixel) return YogaValue.Point(value.value.value);
            return YogaValue.Undefined();
        }

        public static ScaleMode ObjectFitToScaleMode(ObjectFit value)
        {
            return value == ObjectFit.Cover ? ScaleMode.ScaleAndCrop :
                value == ObjectFit.Contain ? ScaleMode.ScaleToFit :
                value == ObjectFit.ScaleDown ? ScaleMode.ScaleToFit :
                value == ObjectFit.Fill ? ScaleMode.StretchToFill :
                ScaleMode.ScaleToFit;
        }

        public static float NormalizeFloat(float value)
        {
            if (float.IsNaN(value)) return 0;
            return value;
        }

        public static FontStyle ConvertFontStyle(FontStyles style, FontWeight weight)
        {
            var fs = FontStyle.Normal;
            if ((style & FontStyles.Bold) > 0 || weight == FontWeight.Bold) fs = fs | FontStyle.Bold;
            if ((style & FontStyles.Italic) > 0) fs = fs | FontStyle.Italic;

            return fs;
        }

        public static object GetStyleValue<T>(NodeStyle style, StyleProperty<T> prop)
        {
            if (style.HasValue(prop)) return style.GetStyleValue<T>(prop);
            else return StyleKeyword.Null;
        }

        public static StyleColor GetStyleColor(NodeStyle style, StyleProperty<Color> prop)
        {
            if (style.HasValue(prop)) return style.GetStyleValue<Color>(prop);
            else return StyleKeyword.Null;
        }

        public static StyleFloat GetStyleFloat(NodeStyle style, StyleProperty<float> prop)
        {
            if (style.HasValue(prop)) return style.GetStyleValue<float>(prop);
            else return StyleKeyword.Null;
        }

        public static StyleFloat GetStyleFloatDouble(NodeStyle style, StyleProperty<float> prop, StyleProperty<float> prop2)
        {
            if (style.HasValue(prop)) return style.GetStyleValue<float>(prop);
            if (style.HasValue(prop2)) return style.GetStyleValue<float>(prop2);
            else return StyleKeyword.Null;
        }

        public static StyleLength GetStyleLength(NodeStyle style, StyleProperty<YogaValue> prop)
        {
            if (style.HasValue(prop)) return YogaValueToStyleLength(style.GetStyleValue<YogaValue>(prop));
            else return StyleKeyword.Null;
        }

        public static StyleLength GetStyleLengthDouble(NodeStyle style, StyleProperty<YogaValue> prop, StyleProperty<YogaValue> prop2)
        {
            if (style.HasValue(prop)) return YogaValueToStyleLength(style.GetStyleValue<YogaValue>(prop));
            if (style.HasValue(prop2)) return YogaValueToStyleLength(style.GetStyleValue<YogaValue>(prop2));
            else return StyleKeyword.Null;
        }

        public static StyleLength GetStyleLengthTriple(NodeStyle style, StyleProperty<YogaValue> prop, StyleProperty<YogaValue> prop2, StyleProperty<YogaValue> prop3)
        {
            if (style.HasValue(prop)) return YogaValueToStyleLength(style.GetStyleValue<YogaValue>(prop));
            if (style.HasValue(prop2)) return YogaValueToStyleLength(style.GetStyleValue<YogaValue>(prop2));
            if (style.HasValue(prop3)) return YogaValueToStyleLength(style.GetStyleValue<YogaValue>(prop3));
            else return StyleKeyword.Null;
        }

        public static StyleFloat GetStyleFloatTriple(NodeStyle style, StyleProperty<float> prop, StyleProperty<float> prop2, StyleProperty<float> prop3)
        {
            if (style.HasValue(prop)) return style.GetStyleValue<float>(prop);
            if (style.HasValue(prop2)) return style.GetStyleValue<float>(prop2);
            if (style.HasValue(prop3)) return style.GetStyleValue<float>(prop3);
            else return StyleKeyword.Null;
        }

        public static StyleEnum<T> GetStyleEnum<T>(NodeStyle style, StyleProperty<T> prop) where T : struct, IConvertible
        {
            if (style.HasValue(prop)) return style.GetStyleValue<T>(prop);
            else return StyleKeyword.Null;
        }

        public static StyleEnum<T> GetStyleEnumCustom<T>(NodeStyle style, IStyleProperty prop) where T : struct, IConvertible
        {
            if (style.HasValue(prop)) return style.GetStyleValue<T>(prop);
            else return StyleKeyword.Null;
        }

        // Matched by name: YogaJustify starts with Auto, so a numeric cast is off by one, and
        // SpaceEvenly only exists in newer editors.
        static readonly Dictionary<YogaJustify, Justify> JustifyMap = BuildJustifyMap();

        static Dictionary<YogaJustify, Justify> BuildJustifyMap()
        {
            var map = new Dictionary<YogaJustify, Justify>();
            foreach (YogaJustify value in Enum.GetValues(typeof(YogaJustify)))
                if (Enum.TryParse(value.ToString(), out Justify justify)) map[value] = justify;
            map[YogaJustify.Start] = Justify.FlexStart;
            map[YogaJustify.End] = Justify.FlexEnd;
            if (!map.ContainsKey(YogaJustify.SpaceEvenly)) map[YogaJustify.SpaceEvenly] = Justify.SpaceAround;
            return map;
        }

        public static StyleEnum<Justify> GetStyleJustify(NodeStyle style, StyleProperty<YogaJustify> prop)
        {
            if (!style.HasValue(prop)) return StyleKeyword.Null;
            return JustifyMap.TryGetValue(style.GetStyleValue<YogaJustify>(prop), out var justify) ? justify : Justify.FlexStart;
        }

        public static StyleEnum<T> GetStyleBoolToEnum<T>(NodeStyle style, StyleProperty<bool> prop, T trueValue, T falseValue) where T : struct, IConvertible
        {
            if (style.HasValue(prop)) return style.GetStyleValue<bool>(prop) ? trueValue : falseValue;
            else return StyleKeyword.Null;
        }

        // Both of these ask for a physical corner or edge, which a logical declaration may stand in
        // for -- so the property that answers is whichever one ResolveLogical hands back.
        public static StyleLength GetStyleBorderRadius(NodeStyle style, StyleProperty<YogaValue2> prop)
        {
            var resolved = style.ResolveLogical(prop);
            if (style.HasValue(resolved)) return YogaValueToStyleLength(style.GetStyleValue<YogaValue2>(resolved).X);
            else return StyleKeyword.Null;
        }

        public static StyleColor GetStyleBorderColor(NodeStyle style, StyleProperty<Color> prop)
        {
            var resolved = style.ResolveLogical(prop);
            if (style.HasValue(resolved)) return style.GetStyleValue<Color>(resolved);
            else return StyleKeyword.Null;
        }

#if UNITY_2022_3_OR_NEWER
        public static StyleBackgroundPosition GetStyleBackgroundPosition(NodeStyle style, ValueListStyleProperty<YogaValue> prop)
        {
            if (style.HasValue(prop))
            {
                var val = YogaValueToStyleLength(style.GetStyleValue(prop).Get(0, YogaValue.Auto()));
                return new BackgroundPosition(BackgroundPositionKeyword.Center, val.value);
            }
            else return StyleKeyword.Null;
        }

        public static StyleBackgroundSize GetStyleBackgroundSize(NodeStyle style, ValueListStyleProperty<Types.BackgroundSize> prop)
        {
            if (!style.HasValue(prop)) return StyleKeyword.Null;

            var val = style.GetStyleValue(prop).Get(0, Types.BackgroundSize.Auto);
            if (val.IsCustom) return new UnityEngine.UIElements.BackgroundSize(YogaValueToStyleLength(val.Value.X).value, YogaValueToStyleLength(val.Value.Y).value);
            else return new UnityEngine.UIElements.BackgroundSize(
                val.Keyword == BackgroundSizeKeyword.Cover ? BackgroundSizeType.Cover : BackgroundSizeType.Contain);
        }

        public static StyleBackgroundRepeat GetStyleBackgroundRepeat(NodeStyle style, ValueListStyleProperty<Types.BackgroundRepeat> propX, ValueListStyleProperty<Types.BackgroundRepeat> propY)
        {
            if (!(style.HasValue(propX) || style.HasValue(propY))) return StyleKeyword.Null;

            var valX = style.GetStyleValue(propX).Get(0, Types.BackgroundRepeat.Repeat);
            var valY = style.GetStyleValue(propY).Get(0, Types.BackgroundRepeat.Repeat);

            Repeat convertRepeat(Types.BackgroundRepeat val)
            {
                return val == Types.BackgroundRepeat.NoRepeat ? Repeat.NoRepeat :
                    val == Types.BackgroundRepeat.Round ? Repeat.Round :
                    val == Types.BackgroundRepeat.Space ? Repeat.Space :
                    Repeat.Repeat;
            }

            return new UnityEngine.UIElements.BackgroundRepeat(convertRepeat(valX), convertRepeat(valY));
        }
#endif
    }
}
