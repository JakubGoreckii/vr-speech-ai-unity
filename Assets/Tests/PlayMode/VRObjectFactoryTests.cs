using NUnit.Framework;
using UnityEngine;

namespace Tests.PlayMode
{
    public class VRObjectFactoryTests
    {
        private string lastLog;

        [SetUp]
        public void Setup()
        {
            Application.logMessageReceived += HandleLog;
            lastLog = null;
        }

        [TearDown]
        public void Teardown()
        {
            Application.logMessageReceived -= HandleLog;
        }

        private void HandleLog(string condition, string stackTrace, LogType type)
        {
            lastLog = condition;
        }

        [Test]
        public void GenerateCube_CreatesCubeWithCorrectName()
        {
            VRObjectFactory.GenerateObject("cube");
            var obj = GameObject.Find("Generated cube");
            Assert.IsNotNull(obj);
            Assert.AreEqual("Generated cube", obj.name);
            Assert.IsTrue(obj.GetComponent<Rigidbody>() != null);
        }

        [Test]
        public void GenerateSphere_CreatesSphereWithGreenColor()
        {
            VRObjectFactory.GenerateObject("sphere");
            var obj = GameObject.Find("Generated sphere");
            Assert.IsNotNull(obj);
            Assert.AreEqual(Color.green, obj.GetComponent<Renderer>().material.color);
        }

        [Test]
        public void SelectObjectByIndex_ValidIndex_SelectsCorrectObject()
        {
            VRObjectFactory.GenerateObject("cube");
            VRObjectFactory.GenerateObject("sphere");
            VRObjectFactory.SelectObject(1);
            var names = VRObjectFactory.ListAllObjects();
            Assert.IsTrue(names[1].Contains("sphere"));
        }

        [Test]
        public void SelectObjectByName_InvalidName_LogsWarning()
        {
            VRObjectFactory.SelectObject("NonExisting");
            Assert.AreEqual("Object NonExisting not found in list", lastLog);
        }
    }
}