namespace MineSharp.Player;

using OpenTK.Windowing.Common.Input;
using OpenTK.Windowing.GraphicsLibraryFramework;

public class InputManager
{
    private KeyboardState keyboard;
    private MouseState mouse;
    private OpenTK.Mathematics.Vector2 lastMousePos;
    private bool firstUpdate = true;

    public bool Forward => keyboard.IsKeyDown(Keys.W);
    public bool Backward => keyboard.IsKeyDown(Keys.S);
    public bool Left => keyboard.IsKeyDown(Keys.A);
    public bool Right => keyboard.IsKeyDown(Keys.D);
    public bool Sprinting => keyboard.IsKeyDown(Keys.LeftControl);
    public bool Jump => keyboard.IsKeyDown(Keys.Space);

    private bool breakPressed;
    private bool placePressed;

    public bool BreakBlock => breakPressed;
    public bool PlaceBlock => placePressed;

    public float MouseDeltaX { get; private set; }
    public float MouseDeltaY { get; private set; }

    public int SlotChanged { get; private set; } = -1;

    public void Update(KeyboardState kb, MouseState ms)
    {
        keyboard = kb;
        mouse = ms;

        if (firstUpdate)
        {
            lastMousePos = ms.Position;
            firstUpdate = false;
        }

        MouseDeltaX = ms.Position.X - lastMousePos.X;
        MouseDeltaY = ms.Position.Y - lastMousePos.Y;
        lastMousePos = ms.Position;

        breakPressed = LastMouseButtonWasPressed(ms, MouseButton.Button1, ref _breakLatched);
        placePressed = LastMouseButtonWasPressed(ms, MouseButton.Button2, ref _placeLatched);

        SlotChanged = -1;
        if (keyboard.IsKeyDown(Keys.D1)) SlotChanged = 0;
        if (keyboard.IsKeyDown(Keys.D2)) SlotChanged = 1;
        if (keyboard.IsKeyDown(Keys.D3)) SlotChanged = 2;
        if (keyboard.IsKeyDown(Keys.D4)) SlotChanged = 3;
        if (keyboard.IsKeyDown(Keys.D5)) SlotChanged = 4;
        if (keyboard.IsKeyDown(Keys.D6)) SlotChanged = 5;
        if (keyboard.IsKeyDown(Keys.D7)) SlotChanged = 6;
        if (keyboard.IsKeyDown(Keys.D8)) SlotChanged = 7;
        if (keyboard.IsKeyDown(Keys.D9)) SlotChanged = 8;
    }

    private bool _breakLatched;
    private bool _placeLatched;

    private static bool LastMouseButtonWasPressed(MouseState ms, MouseButton button, ref bool latch)
    {
        bool down = ms.IsButtonDown(button);
        bool pressed = down && !latch;
        latch = down;
        return pressed;
    }
}
