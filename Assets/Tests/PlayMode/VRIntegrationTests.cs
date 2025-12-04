using NUnit.Framework;
using UnityEngine;

namespace Tests.PlayMode
{
    public class VRIntegrationTests
    {
        [Test]
        public void HandleVoiceCommand_GenerateAndSelectObject_WorksTogether()
        {
            VRInteractionActions.HandleVoiceCommand("generate cube");
            VRInteractionActions.HandleVoiceCommand("generate sphere");
            VRInteractionActions.HandleVoiceCommand("select 1");

            var obj = GameObject.Find("Generated sphere");
            Assert.IsNotNull(obj);
            Assert.AreEqual("Generated sphere", obj.name);
        }

        [Test]
        public void HandleVoiceCommand_MoveObjectLeft_ObjectPositionChanges()
        {
            VRInteractionActions.HandleVoiceCommand("generate cube");
            var obj = GameObject.Find("Generated cube");
            var initialPos = obj.transform.position;

            VRInteractionActions.HandleVoiceCommand("move left");
            Assert.AreNotEqual(initialPos, obj.transform.position);
            Assert.Less(obj.transform.position.x, initialPos.x);
        }
    }
}