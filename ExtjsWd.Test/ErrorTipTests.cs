using ExtjsWd.Elements;
using NUnit.Framework;
using OpenQA.Selenium;

namespace ExtjsWd.Test
{
    [TestFixture]
    public class ErrorTipTests : WebDriverTest
    {
        [Test]
        public void ShouldHaveErrorTip_TipAppearsAfterTheImplicitWait_Passes()
        {
            AddErrorNotificationAfter(1500, "Contract niet gewijzigd");

            new TestComponent(Driver, 10).ShouldHaveErrorTip("Contract niet gewijzigd");
        }

        [Test]
        public void ShouldHaveErrorTip_TipIsAlreadyThere_Passes()
        {
            AddErrorNotificationAfter(0, "Contract niet gewijzigd");

            new TestComponent(Driver, 10).ShouldHaveErrorTip("niet gewijzigd");
        }

        [Test]
        public void ShouldHaveErrorTip_OnlyAnotherTip_FailsAndListsTheDisplayedTips()
        {
            AddErrorNotificationAfter(0, "Het veld is verplicht");

            var exception = Assert.Throws<AssertionException>(() => new TestComponent(Driver, 1).ShouldHaveErrorTip("Contract niet gewijzigd"));

            StringAssert.Contains("displayed instead: [Het veld is verplicht]", exception.Message);
        }

        private void AddErrorNotificationAfter(int milliseconds, string text)
        {
            ((IJavaScriptExecutor)Driver).ExecuteScript(@"
                var add = function (text) {
                    var el = document.createElement('div');
                    el.className = 'x-msg-error';
                    el.style.cssText = 'position: fixed; top: 0; left: 0; z-index: 99999;';
                    el.textContent = text;
                    document.body.appendChild(el);
                };
                if (arguments[0] === 0) add(arguments[1]); else setTimeout(add, arguments[0], arguments[1]);", milliseconds, text);
        }

        private class TestComponent : BaseContainerComponent
        {
            public TestComponent(IWebDriver driver, int timeoutInSeconds) : base(driver, timeoutInSeconds)
            {
            }

            public override void WaitUntilComponentLoaded()
            {
            }
        }
    }
}
