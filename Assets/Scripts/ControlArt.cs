using UnityEngine;
using Pad = FayoInput.Device;
using Action = FayoInput.Action;

// Shared drawing for controls, menu shortcuts and the three in-world button cues.
internal static class ControlArt
{
    private static readonly Color Ink = new Color32(31, 22, 52, 255);
    private static readonly Color Paper = new Color32(255, 246, 221, 255);
    private static readonly Color Gold = new Color32(255, 204, 115, 255);
    private static GUIStyle text;

    private static Rect Box(Vector2 c, float w, float h) => new Rect(c.x - w/2, c.y - h/2, w, h);

    private static void Fill(Vector2 c, float w, float h, float radius, Color color) =>
        GUI.DrawTexture(Box(c,w,h), Texture2D.whiteTexture, ScaleMode.StretchToFill, true, 0, color, 0, radius);

    private static void Dot(Vector2 c, float d, Color color) => Fill(c, d, d, d / 2, color);

    private static void Line(Vector2 a, Vector2 b, float thickness, Color tint)
    {
        var old = GUI.matrix;
        var mid = (a+b)/2;
        GUIUtility.RotateAroundPivot(Vector2.SignedAngle(Vector2.right,b-a), mid);
        Fill(mid, (b-a).magnitude + thickness, thickness, thickness/2, tint);
        GUI.matrix = old;
    }

    private static void Label(Vector2 c, string value, float size, Color color)
    {
        text ??= new GUIStyle(GUI.skin.label) { alignment = TextAnchor.MiddleCenter,
            fontStyle = FontStyle.Bold, padding = new RectOffset() };
        text.fontSize = Mathf.Max(1, Mathf.RoundToInt(size));
        text.normal.textColor = color;
        GUI.Label(Box(c, 18 * size, 1.65f * size), value, text);
    }

    private static void Key(Vector2 center, float h, string name, float width = 1f)
    {
        float w = h * width;
        Fill(center, w + 3, h + 3, .2f*h, Ink);
        Fill(center, w, h, .18f*h, new Color32(179,141,100,255));
        var top = center - Vector2.up * (.065f*h);
        Fill(top, w-.04f*h, .85f*h, .16f*h, Paper);
        if (name == "Left" || name == "Right")
        {
            float x = name == "Left" ? -1 : 1;
            var tip = top + new Vector2(.22f*x*h,0);
            Line(tip, top - new Vector2(.22f*x*h,0), .065f*h, Ink);
            Line(tip, top + new Vector2(.05f*x*h,.16f*h), .065f*h, Ink);
            Line(tip, top + new Vector2(.05f*x*h,-.16f*h), .065f*h, Ink);
        }
        else Label(top, name, (name.Length == 1 ? .57f : .45f) * h, Ink);
    }

    private static void Face(Vector2 c, float h, Pad pad, int index)
    {
        Dot(c,h,Ink);
        if (pad == Pad.Xbox)
        {
            var (letter, color) = index switch
            {
                0 => ("A", new Color32(135,234,130,255)),
                1 => ("B", new Color32(255,125,109,255)),
                2 => ("X", new Color32(108,192,255,255)),
                _ => ("Y", new Color32(255,214,78,255))
            };
            Label(c, letter, h*.66f, color);
            return;
        }

        float r = .21f*h, stroke = .067f*h;
        var a = new Vector2(r,r);
        var b = new Vector2(r,-r);
        if (index == 0)
        {
            var pink = new Color32(255,155,209,255);
            Fill(c,r*2.35f,r*2.35f,stroke,pink);
            Fill(c,r*2.35f-2*stroke,r*2.35f-2*stroke,0,Ink);
        }
        else if (index == 1)
        {
            var blue = new Color32(130,192,255,255);
            Line(c-a, c+a, stroke, blue);
            Line(c-b, c+b, stroke, blue);
        }
        else if (index == 2)
        {
            Dot(c, h*.57f, new Color32(255,119,124,255));
            Dot(c, h*.57f-2*stroke, Ink);
        }
        else
        {
            var mint = new Color32(97,238,198,255);
            var peak = c - Vector2.up*(1.28f*r);
            Line(c-b, c+a, stroke, mint);
            Line(peak, c-b, stroke, mint);
            Line(peak, c+a, stroke, mint);
        }
    }

    internal static void Button(Vector2 c, float h, Pad pad, Action action)
    {
        var original = GUI.color;
        GUI.color = Color.white;
        if (FayoInput.IsKeyboard(pad))
        {
            switch (action)
            {
                case Action.Jump: Key(c,h,"Space",2.4f); break;
#if UNITY_WEBGL && !UNITY_EDITOR
                case Action.Light: Key(c,h,"J",1.65f); break;
                case Action.Heavy: Key(c,h,"K",1.65f); break;
                case Action.Pause: Key(c,h,"P",1.65f); break;
#else
                case Action.Light: Key(c,h,pad == Pad.Mac ? "control" : "L Ctrl",2f); break;
                case Action.Heavy: Key(c,h,pad == Pad.Mac ? "option" : "L Alt",2f); break;
                case Action.Pause: Key(c,h,"Esc",1.65f); break;
#endif
                case Action.Grab: Key(c,h,"E"); break;
                case Action.Dash: Key(c,h,"L Shift",2.35f); break;
                case Action.Select: Key(c,h,pad == Pad.Mac ? "return" : "Enter",2.1f); break;
                case Action.Retry: Key(c,h,"R"); break;
            }
        }
        else
        {
            int index = FayoInput.ButtonIndex(pad, action);
            if (index < 4) Face(c,h,pad,index);
            else if (action == Action.Pause && pad == Pad.Xbox)
            {
                Dot(c,h,Ink);
                for (int i=-1;i<=1;i++) Fill(c+Vector2.up*(i*.15f*h),h*.46f,h*.058f,1,Paper);
            }
            else
            {
                string name = index == 4 ? (pad == Pad.Xbox ? "LB" : "L1") : "Options";
                Key(c,h,name,name.Length > 4 ? 2.45f : 1.6f);
            }
        }
        GUI.color = original;
    }

    private static void Controller(Vector2 center, float s, Pad pad, Texture2D playStation)
    {
        bool ps = pad == Pad.PlayStation;
        Vector2 At(float x, float y) => center + new Vector2(x, y)*s;
        if (ps)
        {
            GUI.color = Paper;
            GUI.DrawTexture(Box(center,340*s,340*s),playStation);
            GUI.color = Color.white;
        }
        else
        {
            // Offset sticks, rounded grips and a four-way pad.
            Line(At(-88,-28),At(-115,68),47*s,Paper);
            Line(At(88,-28),At(115,68),47*s,Paper);
            Fill(At(0,-10),252*s,112*s,52*s,Paper);
            Fill(At(0,-45),150*s,53*s,20*s,Paper);
            Dot(At(0,-43),26*s,Ink);
            Label(At(0,-43),"X",16*s,Paper);
            Dot(At(-85,-20),47*s,Ink);
            Dot(At(-85,-20),34*s,new Color32(76,65,91,255));
            Dot(At(39,20),46*s,Ink);
            Dot(At(39,20),33*s,new Color32(76,65,91,255));
            Fill(At(-39,20),36*s,12*s,2*s,Ink);
            Fill(At(-39,20),12*s,36*s,2*s,Ink);
            Dot(At(-23,-14),13*s,Ink);
            Button(At(23,-14),16*s,pad,Action.Pause);
        }
        float y = ps ? -27 : -20;
        Face(At(86,y-17),18*s,pad,3);
        Face(At(86,y+17),18*s,pad,ps ? 1 : 0);
        Face(At(69,y),18*s,pad,ps ? 0 : 2);
        Face(At(103,y),18*s,pad,ps ? 2 : 1);
    }

    private static float Scale => Mathf.Min(Screen.width / 820f, Screen.height / 720f);
    internal static Rect Tab(int index) => Box(new Vector2(Screen.width/2f + (index-1.5f)*156*Scale,
        Screen.height/2f - 222*Scale), 146*Scale, 37*Scale);

    internal static void Draw(Pad pad, Texture2D playStation)
    {
        var original = GUI.color;
        GUI.color = Color.white;
        float s = Scale;
        Vector2 At(float x, float y) => new Vector2(Screen.width/2f + x*s, Screen.height/2f + y*s);
        GUI.color = Paper;
        GUI.DrawTexture(Box(At(0,-290), 360*s, 54*s), MenuLettering.Get("How to Play"), ScaleMode.ScaleToFit);
        GUI.color = Color.white;
        for (int i=0;i<FayoInput.PageCount;i++)
        {
            var tab = Tab(i);
            bool active = (int)pad == i;
            Fill(tab.center,tab.width,tab.height,tab.height/2,active ? Gold : Ink);
            string name = (Pad)i switch
            {
                Pad.Keyboard => "Windows", Pad.Mac => "Mac", Pad.PlayStation => "PlayStation", _ => "Xbox"
            };
            Label(tab.center, name, 18*s, active ? Ink : Paper);
        }

        bool keyboard = FayoInput.IsKeyboard(pad);
        if (!keyboard) Controller(At(0,-100),s*.9f,pad,playStation);
        float start = keyboard ? -143 : 17;
        float step = keyboard ? 94 : 57;
        void Binding(int col, int row, string label, Action action)
        {
            var point = At(col == 0 ? -355 : 48, start+step*row);
            float h = (keyboard ? 40 : 37)*s;
            var button = point + Vector2.right*54*s;
            if (action == Action.Move)
            {
                if (keyboard)
                {
                    Key(button + new Vector2(-19,-18)*s,30*s,"A");
                    Key(button + new Vector2(19,-18)*s,30*s,"D");
                    Key(button + new Vector2(-19,18)*s,30*s,"Left");
                    Key(button + new Vector2(19,18)*s,30*s,"Right");
                }
                else
                {
                    Dot(button,h,Ink);
                    Label(button,"L",22*s,Paper);
                }
            }
            else if (action == Action.Release)
            {
                Button(button - Vector2.right*(keyboard ? 27 : 22)*s,keyboard ? 30*s : h,pad,Action.Jump);
                Button(button + Vector2.right*(keyboard ? 36 : 22)*s,keyboard ? 30*s : h,pad,Action.Grab);
            }
            else Button(button,h,pad,action);
            text.alignment = TextAnchor.MiddleLeft;
            text.fontSize = Mathf.Max(1, Mathf.RoundToInt(20*s));
            text.normal.textColor = Paper;
            GUI.Label(new Rect(point.x+118*s,point.y-19*s,236*s,38*s),label,text);
            text.alignment = TextAnchor.MiddleCenter;
        }
        Binding(0,0,"Move",Action.Move);
        Binding(0,1,"Jump / double jump",Action.Jump);
        Binding(0,2,"Dash",Action.Dash);
        Binding(0,3,"Pause",Action.Pause);
        Binding(1,0,"Light attack",Action.Light);
        Binding(1,1,"Heavy attack",Action.Heavy);
        Binding(1,2,"Grab / push",Action.Grab);
        Binding(1,3,"Release swing",Action.Release);
        GUI.color = original;
    }

    internal static void DrawFooter(bool paused, float s, float endingCenter = 0f)
    {
        var original = GUI.color;
        GUI.color = Color.white;
        var center = new Vector2(endingCenter > 0 ? endingCenter : Screen.width/2f, Screen.height/2f + 270*s);
        var pad = FayoInput.Current;
        if (paused || FayoInput.IsKeyboard(pad))
        {
            Button(center-Vector2.right*168*s,32*s,pad,paused ? Action.Pause : Action.Retry);
            Label(center-Vector2.right*80*s,paused ? "Resume" : endingCenter > 0 ? "Replay" : "Retry",19*s,Gold);
            center.x += 105*s;
        }
        Button(center - Vector2.right*45*s,32*s,pad,Action.Select);
        Label(center + Vector2.right*35*s,"Select",19*s,Gold);
        GUI.color = original;
    }
}
