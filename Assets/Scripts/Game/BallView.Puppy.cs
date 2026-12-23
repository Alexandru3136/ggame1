using System.Collections.Generic;
using CatConveyor.Machine;
using UnityEngine;
using static CatConveyor.Game.Shapes;

namespace CatConveyor.Game
{
    // The puppy riding the belt (GameSession.PuppyStay): a tan ball the size of a cat's, with hanging ears and a muzzle,
    // turned to the camera, and over its head an arc of dots, one for each basket it still stays for.
    public sealed partial class BallView
    {
        private static readonly Color Tan = new Color(.87f, .66f, .42f), Brown = new Color(.45f, .28f, .17f), Cream = new Color(1f, .95f, .86f),
            Ink = new Color(.16f, .13f, .2f), Tongue = new Color(1f, .5f, .58f);
        private const float DotRadius = .74f, DotStep = 27f; // In the ball's units, and degrees along the arc.

        private readonly List<GameObject> puppyDots = new List<GameObject>();
        private GameObject puppy;
        private Transform puppyLook;

        private void RidePuppy(MachineDriver driver)
        {
            var stay = driver.Session.PuppyStay;
            if (stay == 0)
            {
                if (puppy != null) Motion.PopOut(puppy);
                puppy = null;
                return;
            }
            if (puppy == null) BuildPuppy(stay);
            puppy.transform.localPosition = World(driver.SlotPoint(driver.Session.PuppySlot), BeltY);
            var view = Camera.main;
            if (view != null) puppyLook.rotation = view.transform.rotation;
            for (var i = 0; i < puppyDots.Count; i++) puppyDots[i].SetActive(i < stay);
        }

        private void ForgetPuppy()
        {
            if (puppy != null) Destroy(puppy);
            puppy = null;
        }

        // The look's -z points at the camera, as a cat ball's.
        private void BuildPuppy(int stay)
        {
            puppy = Make(PrimitiveType.Sphere, transform, Vector3.zero, Vector3.one * Size, Tan);
            puppy.name = "Puppy";
            puppyLook = new GameObject("Look").transform;
            puppyLook.SetParent(puppy.transform, false);
            foreach (var side in new[] { -1, 1 })
            {
                var ear = Make(PrimitiveType.Sphere, puppyLook, new Vector3(side * .43f, .1f, -.16f), new Vector3(.24f, .56f, .2f), Brown);
                ear.transform.localRotation = Quaternion.Euler(0, 0, side * 14);
                Make(PrimitiveType.Sphere, puppyLook, new Vector3(side * .17f, .12f, -.46f), new Vector3(.12f, .15f, .08f), Ink);
            }
            Make(PrimitiveType.Sphere, puppyLook, new Vector3(0, -.24f, -.47f), new Vector3(.14f, .2f, .1f), Tongue);
            Make(PrimitiveType.Sphere, puppyLook, new Vector3(0, -.11f, -.43f), new Vector3(.42f, .28f, .24f), Cream);
            Make(PrimitiveType.Sphere, puppyLook, new Vector3(0, -.04f, -.55f), new Vector3(.17f, .12f, .1f), Ink);
            puppyDots.Clear();
            for (var i = 0; i < stay; i++)
            {
                var angle = (90 + ((stay - 1) / 2f - i) * DotStep) * Mathf.Deg2Rad;
                var at = new Vector3(DotRadius * Mathf.Cos(angle), DotRadius * Mathf.Sin(angle), -.3f);
                var dot = Make(PrimitiveType.Sphere, puppyLook, at, new Vector3(.24f, .24f, .08f), Ink);
                Make(PrimitiveType.Sphere, dot.transform, new Vector3(0, 0, -.4f), new Vector3(.66f, .66f, .66f), Color.white);
                puppyDots.Add(dot);
            }
        }
    }
}
