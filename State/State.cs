namespace Entities;

public struct Point
{
    public int X;
    public int Y;
}

/// <summary>
/// Entity is a fat struct with intrusive indexes for array navigation
/// </summary>
public struct EntityItem
{
    public EntityItem(int index)
    {
        I = index;
    }

    public int I;
    public Point Pos;
}

public struct XorShift32
{
    private uint _state;

    public XorShift32(uint seed)
        => _state = seed == 0 ? 0xCAFEBABE : seed;

    public uint NextUInt()
    {
        uint x = _state;
        x ^= x << 13;
        x ^= x >> 17;
        x ^= x << 5;
        _state = x;
        return x;
    }
}

public struct RandomWalker
{
    private XorShift32 _rng;

    public RandomWalker(uint seed)
        => _rng = new XorShift32(seed);

    public void Step(ref EntityItem e)
    {
        int dir = (int)(_rng.NextUInt() & 3); // 0..3

        switch (dir)
        {
            case 0: e.Pos.Y -= 1; break;
            case 1: e.Pos.X += 1; break;
            case 2: e.Pos.Y += 1; break;
            default: e.Pos.X -= 1; break;
        }
    }
}
