[GlobalClass]

public partial class Player : CharacterBody3D {
    // stads
    [Export] public float Speed = 4.0f;
    [Export] public float CrouchSpeed = 2.0f;
    [Export] public float JumpVelocity = 1.25f;
    [Export] public float Gravity = 40.0f;
    [Export] public float MouseSensitivity = 0.0025f;
    [Export] public float StandCameraHeight = 0.4f;
    [Export] public float CrouchCameraHeight = 0.2f;
    [Export] public Node3D Head { get; set; }
    [Export] public Camera3D Camera { get; set; }
    [Export] public RayCast3D RayCast { get; set; }

    private float _yaw;
    private float _pitch;
    private bool _crouching;
    //mause controll
    public override void _Ready()
    {
        Head = GetNode<Node3D>("head");
        Camera = GetNode<Camera3D>("head/Camera3D");

        Input.MouseMode = Input.MouseModeEnum.Captured;

        _yaw = Rotation.Y;
        _pitch = 0.0f;

        Head.Rotation = Vector3.Zero;
        Camera.Rotation = Vector3.Zero;

        Head.Position = new Vector3(
            0.0f,
            StandCameraHeight,
            0.0f
        );
    }

    public override void _Input(InputEvent @event)
    {
        if (@event is InputEventKey key &&
          key.Keycode == Key.Escape &&
          key.Pressed &&
          !key.Echo)
        {
            Input.MouseMode = Input.MouseModeEnum.Visible;
        }
        if (@event is InputEventMouseMotion mouse)
        {
            _yaw -= mouse.Relative.X * MouseSensitivity;
            _pitch -= mouse.Relative.Y * MouseSensitivity;

            _pitch = Mathf.Clamp(
                _pitch,
                Mathf.DegToRad(-89.0f),
                Mathf.DegToRad(89.0f)
            );

            Rotation = new Vector3(
                0.0f,
                _yaw,
                0.0f
            );

            Camera.Rotation = new Vector3(
                _pitch,
                0.0f,
                0.0f
            );
        }
    }
    // pysics
    public override void _PhysicsProcess(double delta)
    {
        float dt = (float)delta;

        HandleMovement(dt);
        HandleCrouch(dt);
    }
    //W,A,S,D
    private void HandleMovement(float delta)
    {


        Vector3 direction = Vector3.Zero;

        if (Input.IsKeyPressed(Key.W))
            direction.Z -= 1.0f;

        if (Input.IsKeyPressed(Key.S))
            direction.Z += 1.0f;

        if (Input.IsKeyPressed(Key.A))
            direction.X -= 1.0f;

        if (Input.IsKeyPressed(Key.D))
            direction.X += 1.0f;

        direction = direction.Normalized();

        direction = GlobalTransform.Basis * direction;
        direction.Y = 0.0f;
        direction = direction.Normalized();

        float currentSpeed = _crouching
            ? CrouchSpeed
            : Speed;

        Velocity = new Vector3(
            direction.X * currentSpeed,
            Velocity.Y,
            direction.Z * currentSpeed
        );

        if (!IsOnFloor())
        {
            Velocity = new Vector3(
                Velocity.X,
                Velocity.Y - Gravity * delta,
                Velocity.Z
            );
        }
        else if (Velocity.Y < 0.0f)
        {
            Velocity = new Vector3(
                Velocity.X,
                0.0f,
                Velocity.Z
            );
        }
        if (Input.IsKeyPressed(Key.Space) && IsOnFloor())
        {
            Velocity = new Vector3(
                Velocity.X,
                JumpVelocity,
                Velocity.Z
            );
        }
        MoveAndSlide();
    }


    private void HandleCrouch(float delta)
    {
        _crouching = Input.IsKeyPressed(Key.Ctrl);

        float targetHeight = _crouching
            ? CrouchCameraHeight
            : StandCameraHeight;

        Vector3 position = Head.Position;

        position.Y = Mathf.Lerp(
            position.Y,
            targetHeight,
            10.0f * delta
        );

        Head.Position = position;
    }
    public override void _Process(double delta)
    {

        if (RayCast.IsColliding() && RayCast.GetCollider() is Chunck chunck)
        {

            Vector3 hitpoint = RayCast.GetCollisionPoint();
            Vector3 normal = RayCast.GetCollisionNormal();
            if (Input.IsActionJustPressed("Break"))
            {

                Vector3 world_pos = hitpoint - (normal * 0.01f);
                Vector3 local_pos = chunck.ToLocal(world_pos);

                Vector3I destroyPosition = new Vector3I(
                   (Mathf.FloorToInt(local_pos.X) % 32 + 32) % 32,
                   (Mathf.FloorToInt(local_pos.Y) % 128 + 128) % 128,
                   (Mathf.FloorToInt(local_pos.Z) % 32 + 32) % 32
                   );

                chunck.SetDestroyBlock(destroyPosition, BlockManager.Instance.Air);
            }
            if (Input.IsActionJustPressed("Place"))
            {
                GD.Print("is placing");
                chunck.SetPlaceBlock((Vector3I)(hitpoint - chunck.GlobalPosition + RayCast.GetCollisionNormal()), BlockManager.Instance.stone);
            }
        }
        else
        {

        }
    } 
}  