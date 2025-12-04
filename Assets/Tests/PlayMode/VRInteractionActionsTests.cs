using NUnit.Framework;
using UnityEngine;

namespace Tests.PlayMode
{
    public class VRInteractionActionsTests
    {
        private string lastLog;

        [SetUp]
        public void Setup()
        {
            // Podpinamy handler przed każdym testem
            Application.logMessageReceived += HandleLog;
            lastLog = null;
        }

        [TearDown]
        public void Teardown()
        {
            // Odpinamy handler po każdym teście
            Application.logMessageReceived -= HandleLog;
        }

        private void HandleLog(string condition, string stackTrace, LogType type)
        {
            // Zapisujemy ostatni komunikat logu
            lastLog = condition;
        }

        [Test]
        public void HandleVoiceCommand_HelpCommand_LogsSupportedCommands()
        {
            VRInteractionActions.HandleVoiceCommand("help");

            Assert.AreEqual(
                "Supported commands:\n - generate <type>\n - select <index|name>\n - move left\n - move right\n - move up\n - move down\n - menu\n - reset\n - help\n - commands\n - objects",
                lastLog);
        }

        [Test]
        public void HandleVoiceCommand_GenerateCube_CreatesCube()
        {
            VRInteractionActions.HandleVoiceCommand("generate cube");
            var obj = GameObject.Find("Generated cube");
            Assert.IsNotNull(obj);
        }

        [Test]
        public void HandleVoiceCommand_UnknownCommand_LogsUnknown()
        {
            VRInteractionActions.HandleVoiceCommand("fly away");
            Assert.AreEqual("Unknown command: fly away", lastLog);
        }

        [Test]
        public void ToggleMenu_CreatesMenuIfNotExists()
        {
            VRInteractionActions.ToggleMenu();
            var menu = GameObject.Find("VRMenu");
            Assert.IsNotNull(menu);
            Assert.AreEqual(Color.blue, menu.GetComponent<Renderer>().material.color);
        }
    }
}