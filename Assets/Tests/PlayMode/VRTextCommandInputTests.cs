using NUnit.Framework;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.TestTools;

namespace Tests
{
    public class VRTextCommandInputTests
    {
        private GameObject go;
        private VRTextCommandInput input;

        [SetUp]
        public void Setup()
        {
            go = new GameObject();
            input = go.AddComponent<VRTextCommandInput>();
            input.commandInput = new GameObject().AddComponent<TMP_InputField>();
            input.sendButton = new GameObject().AddComponent<Button>();
        }

        [Test]
        public void ToggleInputField_TogglesActiveState()
        {
            input.commandInput.gameObject.SetActive(true);
            input.sendButton.gameObject.SetActive(true);

            input.ToggleInputField();
            Assert.IsFalse(input.commandInput.gameObject.activeSelf);
            Assert.IsFalse(input.sendButton.gameObject.activeSelf);
        }

        [Test]
        public void ToggleInputField_WithStateParameter_SetsCorrectState()
        {
            input.ToggleInputField(false);
            Assert.IsFalse(input.commandInput.gameObject.activeSelf);
            Assert.IsFalse(input.sendButton.gameObject.activeSelf);
        }
    }
}