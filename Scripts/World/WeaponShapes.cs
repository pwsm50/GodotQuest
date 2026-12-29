using Godot;

namespace CampCheck.World;

/// <summary>
/// The solid little things that epic weapons shed, made of code. A mesh holds several kinds, numbered in UV2.X, of which each
/// particle shows one (weapon_shape.gdshader). All are about one unit tall.
/// </summary>
internal static class WeaponShapes
{
    internal const int NoteKinds = 4, LeafKinds = 1, DropKinds = 1, StoneKinds = 3;
    private static readonly Dictionary<string, ArrayMesh> Made = new();

    internal static ArrayMesh Notes => Get("notes", form =>
    {
        // An eighth note.
        Head(form, -.12f, -.36f);
        Box(form, new(.075f, .08f, 0), new(.028f, .46f, .035f));
        Tube(form, [new(.08f, .5f, 0), new(.12f, .34f, 0), new(.27f, .2f, 0), new(.31f, .02f, 0), new(.25f, -.12f, 0)], [.05f, .06f, .05f, .035f, .012f]);
        // Two that share a beam, and two that share a double one.
        for (int beams = 1; beams <= 2; beams++)
        {
            form.Kind++;
            Head(form, -.36f, -.4f);
            Head(form, .22f, -.3f);
            Box(form, new(-.165f, .02f, 0), new(.028f, .44f, .035f));
            Box(form, new(.415f, .12f, 0), new(.028f, .44f, .035f));
            for (int i = 0; i < beams; i++) Slab(form, new(-.19f, .44f - i * .19f, 0), new(.44f, .54f - i * .19f, 0), .055f, .04f);
        }
        // A treble clef.
        form.Kind++;
        var line = new Vector3[56];
        var thick = new float[line.Length];
        Vector2[] way = [new(.02f, -.1f), new(.12f, -.02f), new(.06f, .1f), new(-.1f, .06f), new(-.17f, -.1f), new(-.04f, -.25f), new(.16f, -.2f), new(.22f, -.02f), new(.12f, .14f), new(-.05f, .28f), new(-.08f, .46f), new(.02f, .58f), new(.1f, .48f), new(.04f, .2f), new(.08f, -.2f), new(.11f, -.44f), new(.02f, -.56f), new(-.1f, -.5f), new(-.08f, -.42f)];
        for (int i = 0; i < line.Length; i++)
        {
            float at = i / (line.Length - 1f) * (way.Length - 1.001f);
            int k = (int)at;
            var p = way[k].CubicInterpolate(way[k + 1], way[Math.Max(k - 1, 0)], way[Math.Min(k + 2, way.Length - 1)], at - k);
            // Where the line crosses itself, one part passes before the other.
            line[i] = new(p.X, p.Y, .05f * MathF.Sin(at * .7f));
            thick[i] = .026f + .022f * MathF.Abs(MathF.Sin(at * .9f + .4f));
        }
        Tube(form, line, thick);
        Ball(form, new(-.075f, -.46f, line[^1].Z), new(.065f, .065f, .05f), 0);
    });

    internal static ArrayMesh Leaves => Get("leaves", form =>
    {
        // Half the outline of a maple leaf, from the stalk to the tip.
        Vector2[] half = [new(.02f, -.3f), new(.2f, -.36f), new(.17f, -.25f), new(.42f, -.2f), new(.36f, -.08f), new(.5f, .08f), new(.3f, .08f), new(.34f, .24f), new(.17f, .16f), new(.13f, .34f), new(0, .5f)];
        foreach (int side in new[] { 1, -1 })
            for (int i = 0; i + 1 < half.Length; i++)
            {
                Vector3 a = Bent(half[i], side), b = Bent(half[i + 1], side), middle = Bent(new(0, Mathf.Lerp(-.28f, .4f, i / (half.Length - 1f))), side), next = Bent(new(0, Mathf.Lerp(-.28f, .4f, (i + 1f) / (half.Length - 1f))), side);
                form.Flat(middle, a, b);
                form.Flat(middle, b, next);
            }
        Tube(form, [new(0, -.28f, .02f), new(.02f, -.42f, .05f), new(.06f, -.54f, .12f)], [.02f, .016f, .012f]);

        static Vector3 Bent(Vector2 p, int side) => new(p.X * side, p.Y, .55f * p.X * p.X + .35f * p.Y * p.Y + .16f * MathF.Abs(p.X));
    });

    internal static ArrayMesh Drops => Get("drops", form =>
    {
        const int Rings = 9, Around = 10;
        for (int r = 0; r <= Rings; r++)
            for (int a = 0; a <= Around; a++)
            {
                float t = r / (float)Rings * MathF.PI, round = a / (float)Around * Mathf.Tau;
                // Round below and drawn out to a point above.
                float wide = .34f * MathF.Sin(t) * MathF.Pow(MathF.Sin(t / 2f), 1.4f);
                Vector3 p = new(wide * MathF.Cos(round), .5f * MathF.Cos(t), wide * MathF.Sin(round));
                form.Add(p, new Vector3(p.X, (p.Y + .16f) * .7f, p.Z).Normalized());
            }
        form.Grid(Rings, Around);
    });

    internal static ArrayMesh Stones => Get("stones", form =>
    {
        var random = new Random(11);
        for (; form.Kind < StoneKinds; form.Kind++)
        {
            Vector3 Corner(float x, float y, float z) => new Vector3(x, y, z) * (.6f + .55f * (float)random.NextDouble()) * .5f;
            Vector3 top = Corner(.2f, 1, 0), low = Corner(-.2f, -1, .1f);
            var belt = Enumerable.Range(0, 5).Select(i => Corner(MathF.Cos(i * 1.2566f), .3f * MathF.Sin(i * 2.3f), MathF.Sin(i * 1.2566f))).ToArray();
            for (int i = 0; i < belt.Length; i++)
            {
                form.Flat(top, belt[(i + 1) % belt.Length], belt[i]);
                form.Flat(low, belt[i], belt[(i + 1) % belt.Length]);
            }
        }
    });

    private static ArrayMesh Get(string name, Action<Form> shape)
    {
        if (Made.TryGetValue(name, out var mesh)) return mesh;
        var form = new Form();
        shape(form);
        return Made[name] = form.Finish();
    }

    /// <summary>The oval, tilted head of a note.</summary>
    private static void Head(Form form, float x, float y) => Ball(form, new(x, y, 0), new(.215f, .15f, .1f), .42f);

    private static void Ball(Form form, Vector3 at, Vector3 size, float tilt)
    {
        const int Rings = 7, Around = 12;
        var turn = new Basis(Vector3.Back, tilt);
        for (int r = 0; r <= Rings; r++)
            for (int a = 0; a <= Around; a++)
            {
                float t = r / (float)Rings * MathF.PI, round = a / (float)Around * Mathf.Tau;
                Vector3 n = new(MathF.Sin(t) * MathF.Cos(round), MathF.Cos(t), MathF.Sin(t) * MathF.Sin(round));
                form.Add(at + turn * (n * size), (turn * (n / size)).Normalized());
            }
        form.Grid(Rings, Around);
    }

    private static void Box(Form form, Vector3 middle, Vector3 half) => Slab(form, middle - Vector3.Right * half.X, middle + Vector3.Right * half.X, half.Y, half.Z);

    /// <summary>A bar from one point to another whose ends stand upright.</summary>
    private static void Slab(Form form, Vector3 from, Vector3 to, float tall, float deep)
    {
        Vector3 P(int x, int y, int z) => (x == 0 ? from : to) + new Vector3(0, y * tall, z * deep);
        void Quad(Vector3 a, Vector3 b, Vector3 c, Vector3 d) { form.Flat(a, b, c); form.Flat(a, c, d); }
        Quad(P(0, -1, 1), P(1, -1, 1), P(1, 1, 1), P(0, 1, 1));
        Quad(P(1, -1, -1), P(0, -1, -1), P(0, 1, -1), P(1, 1, -1));
        Quad(P(0, 1, 1), P(1, 1, 1), P(1, 1, -1), P(0, 1, -1));
        Quad(P(0, -1, -1), P(1, -1, -1), P(1, -1, 1), P(0, -1, 1));
        Quad(P(1, -1, 1), P(1, -1, -1), P(1, 1, -1), P(1, 1, 1));
        Quad(P(0, -1, -1), P(0, -1, 1), P(0, 1, 1), P(0, 1, -1));
    }

    private static void Tube(Form form, Vector3[] line, float[] thick)
    {
        const int Around = 7;
        for (int i = 0; i < line.Length; i++)
        {
            var way = (line[Math.Min(i + 1, line.Length - 1)] - line[Math.Max(i - 1, 0)]).Normalized();
            Vector3 side = way.Cross(Vector3.Back).Normalized(), front = side.Cross(way);
            for (int a = 0; a <= Around; a++)
            {
                var n = side * MathF.Cos(a * Mathf.Tau / Around) + front * MathF.Sin(a * Mathf.Tau / Around);
                form.Add(line[i] + n * thick[i], n);
            }
        }
        form.Grid(line.Length - 1, Around);
    }

    private sealed class Form
    {
        private readonly List<Vector3> _points = new(), _normals = new();
        private readonly List<Vector2> _kinds = new();
        private readonly List<int> _corners = new();
        internal int Kind;

        internal void Add(Vector3 point, Vector3 normal)
        {
            _points.Add(point);
            _normals.Add(normal);
            _kinds.Add(new(Kind, 0));
        }

        internal void Flat(Vector3 a, Vector3 b, Vector3 c)
        {
            var normal = (b - a).Cross(c - a).Normalized();
            foreach (var p in new[] { a, b, c }) { _corners.Add(_points.Count); Add(p, normal); }
        }

        /// <summary>Joins the last points, which form rows of <paramref name="across"/> + 1.</summary>
        internal void Grid(int rows, int across)
        {
            int first = _points.Count - (rows + 1) * (across + 1);
            for (int r = 0; r < rows; r++)
                for (int a = 0; a < across; a++)
                {
                    int i = first + r * (across + 1) + a, below = i + across + 1;
                    _corners.AddRange([i, i + 1, below, i + 1, below + 1, below]);
                }
        }

        internal ArrayMesh Finish()
        {
            using var arrays = new Godot.Collections.Array();
            arrays.Resize((int)Mesh.ArrayType.Max);
            arrays[(int)Mesh.ArrayType.Vertex] = _points.ToArray();
            arrays[(int)Mesh.ArrayType.Normal] = _normals.ToArray();
            arrays[(int)Mesh.ArrayType.TexUV2] = _kinds.ToArray();
            arrays[(int)Mesh.ArrayType.Index] = _corners.ToArray();
            var mesh = new ArrayMesh();
            mesh.AddSurfaceFromArrays(Mesh.PrimitiveType.Triangles, arrays);
            return mesh;
        }
    }
}
