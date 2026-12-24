using UnityEngine;
using UnityEngine.Rendering;

namespace CatConveyor.Game
{
    /// <summary>
    /// The mockup's cat ball: a glossy shell in the cat's color with a dark outline, and a "look"
    /// that always faces the camera, holding the face and two ears. With the color-blind option,
    /// a symbol sits on its lower right, also facing the camera, even where the face is hidden.
    /// </summary>
    public static class CatBall
    {
        // Sizes in the ball's own units, where its radius is .5 (Unity's sphere), scaled from the mockup.
        /// <summary>The size of a menu's face sticker, in the ball's units; <see cref="FaceSprites.OnBall"/> is scaled to it.</summary>
        public const float FaceSize = .8f;
        private const float FaceOut = .51f, Outline = 1.07f, MarkSize = .4f;
        private static readonly Vector3 MarkAt = new Vector3(.27f, -.27f, -.55f);
        private static readonly Vector3 EarAt = new Vector3(.235f, .31f, -.045f), EarSize = new Vector3(.136f, .242f, .098f);
        // The pink inside, in the ear's units: narrower, and pushed toward the camera so it shows.
        private static readonly Vector3 InnerAt = new Vector3(0, .09f, -.6f), InnerSize = new Vector3(.58f, .69f, .46f);
        private const float EarTilt = 28.6f; // Degrees, outward.
        private static readonly Color Pink = new Color(1f, .604f, .702f);

        /// <summary>A ball of <paramref name="size"/> world units across, its face hidden until <see cref="Show"/>.</summary>
        public static GameObject Make(Transform parent, Vector3 position, float size, Color shell)
        {
            var ball = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            Object.Destroy(ball.GetComponent<Collider>());
            ball.transform.SetParent(parent, false);
            ball.transform.localPosition = position;
            ball.transform.localScale = Vector3.one * size;
            ball.GetComponent<Renderer>().sharedMaterial = Palette.Glossy(shell);

            var look = new GameObject("Look").transform;
            look.SetParent(ball.transform, false);
            var face = new GameObject("Face", typeof(SpriteRenderer)).transform;
            face.SetParent(look, false);
            face.localPosition = new Vector3(0, 0, -FaceOut); // The look's -z points at the camera.
            face.localScale = Vector3.one * FaceSize;
            foreach (var side in new[] { -1, 1 }) Ear(look, side, shell);
            look.gameObject.SetActive(false);
            var pivot = new GameObject("Mark").transform;
            pivot.SetParent(ball.transform, false);
            var mark = new GameObject("Symbol", typeof(SpriteRenderer)).transform;
            mark.SetParent(pivot, false);
            mark.localPosition = MarkAt;
            mark.localScale = Vector3.one * MarkSize;

            if (Palette.Outline != null)
            {
                var rim = new GameObject("Outline", typeof(MeshFilter), typeof(MeshRenderer));
                rim.transform.SetParent(ball.transform, false);
                rim.transform.localScale = Vector3.one * Outline;
                rim.GetComponent<MeshFilter>().sharedMesh = ball.GetComponent<MeshFilter>().sharedMesh;
                var renderer = rim.GetComponent<MeshRenderer>();
                renderer.sharedMaterial = Palette.Outline;
                renderer.shadowCastingMode = ShadowCastingMode.Off;
            }
            return ball;
        }

        /// <summary>Makes a ball that rolls: its face wraps over it (<see cref="FaceCap"/>) and its gloss stays still over it.</summary>
        public static void Wrap(GameObject ball)
        {
            var cap = FaceCap.Add(Look(ball));
            if (cap == null) return;
            Face(ball).enabled = false;
            var gloss = new GameObject("Gloss", typeof(SpriteRenderer)).transform;
            gloss.SetParent(ball.transform.GetChild(1), false); // The pivot that always faces the camera.
            gloss.localPosition = new Vector3(0, 0, -.62f);
            gloss.localScale = Vector3.one * FaceSize;
            var shine = gloss.GetComponent<SpriteRenderer>();
            shine.sprite = FaceSprites.Gloss;
            shine.sortingOrder = 1; // Over the face.
        }

        /// <summary>Shows a face on a ball, squeezed to <paramref name="height"/> in a blink, and turns its gloss to the camera.</summary>
        public static void Wear(GameObject ball, Sprite face, float height, Quaternion camera)
        {
            var flat = Face(ball);
            var cap = flat.transform.parent.GetComponentInChildren<FaceCap>();
            if (cap != null)
            {
                cap.Show(face, height);
                ball.transform.GetChild(1).rotation = camera;
                return;
            }
            flat.transform.localScale = new Vector3(1, height, 1) * FaceSize;
            flat.sprite = face;
        }

        /// <summary>The face, to set its sprite.</summary>
        public static SpriteRenderer Face(GameObject ball) => Look(ball).GetChild(0).GetComponent<SpriteRenderer>();

        /// <summary>Shows or hides the face and ears (hidden on a masked cat until it is on the belt).</summary>
        public static void Show(GameObject ball, bool face) => Look(ball).gameObject.SetActive(face);

        /// <summary>Takes the solid ears off, for a face that has its own drawn on: four draws fewer a ball.</summary>
        public static void NoEars(GameObject ball)
        {
            for (var i = 1; i < Look(ball).childCount; i++) Look(ball).GetChild(i).gameObject.SetActive(false);
        }

        /// <summary>Turns the face and ears toward the camera.</summary>
        public static void TurnTo(GameObject ball, Camera view) => Look(ball).rotation = view.transform.rotation;

        /// <summary>Sets the color-blind symbol (null for none) and turns it to <paramref name="facing"/>, the camera's rotation.</summary>
        public static void Mark(GameObject ball, Sprite symbol, Quaternion facing)
        {
            var pivot = ball.transform.GetChild(1);
            pivot.rotation = facing;
            pivot.GetChild(0).GetComponent<SpriteRenderer>().sprite = symbol;
        }

        private static Transform Look(GameObject ball) => ball.transform.GetChild(0);

        private static void Ear(Transform look, int side, Color shell)
        {
            var ear = Cone("Ear", look, Palette.Glossy(shell));
            ear.localPosition = new Vector3(side * EarAt.x, EarAt.y, EarAt.z);
            ear.localRotation = Quaternion.Euler(0, 0, -side * EarTilt);
            ear.localScale = EarSize;
            var inner = Cone("Inner", ear, Palette.Glossy(Pink));
            inner.localPosition = InnerAt;
            inner.localScale = InnerSize;
        }

        private static Transform Cone(string name, Transform parent, Material material)
        {
            var go = new GameObject(name, typeof(MeshFilter), typeof(MeshRenderer));
            go.transform.SetParent(parent, false);
            go.GetComponent<MeshFilter>().sharedMesh = Shapes.Cone;
            var renderer = go.GetComponent<MeshRenderer>();
            renderer.sharedMaterial = material;
            renderer.shadowCastingMode = ShadowCastingMode.Off; // Too small to matter; saves a draw per ear.
            return go.transform;
        }
    }
}
