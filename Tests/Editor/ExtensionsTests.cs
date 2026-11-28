using NUnit.Framework;
using UnityEngine;
using Utilities.Extensions;
using Utilities.ThirdParty;

namespace Utilities.Tests
{
    public class ExtensionsTests
    {
        [Test]
        public void ToLayer_SingleLayerMask_ReturnsLayerIndex()
        {
            LayerMask mask = 1 << 9;
            Assert.That(mask.ToLayer(), Is.EqualTo(9));
        }

        [Test]
        public void ToLayer_EmptyMask_ReturnsMinusOne()
        {
            LayerMask mask = 0;
            Assert.That(mask.ToLayer(), Is.EqualTo(-1));
        }

        [Test]
        public void SetLocalY_ChangesOnlyY()
        {
            var go = new GameObject("t");
            try
            {
                go.transform.localPosition = new Vector3(1, 2, 3);
                go.transform.SetLocalY(5);
                Assert.That(go.transform.localPosition, Is.EqualTo(new Vector3(1, 5, 3)));
            }
            finally
            {
                Object.DestroyImmediate(go);
            }
        }

        [Test]
        public void SetHeight_MovesCenterToHalfHeight()
        {
            var go = new GameObject("cc", typeof(CharacterController));
            try
            {
                var cc = go.GetComponent<CharacterController>();
                cc.SetHeight(1.2f);
                Assert.That(cc.height, Is.EqualTo(1.2f).Within(1e-5f));
                Assert.That(cc.center.y, Is.EqualTo(0.6f).Within(1e-5f));
            }
            finally
            {
                Object.DestroyImmediate(go);
            }
        }

        [Test]
        public void FastNoiseLite_IsDeterministicForSeed()
        {
            var a = new FastNoiseLite(1337);
            var b = new FastNoiseLite(1337);
            Assert.That(a.GetNoise(10.5f, 3.25f), Is.EqualTo(b.GetNoise(10.5f, 3.25f)));
        }
    }
}
