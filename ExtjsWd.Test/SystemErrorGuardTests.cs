using ExtjsWd.Elements;
using NUnit.Framework;
using OpenQA.Selenium;
using System;
using System.Diagnostics;

namespace ExtjsWd.Test
{
    [TestFixture]
    public class SystemErrorGuardTests : WebDriverTest
    {
        private const string _InView = "position: fixed; top: 0; left: 0; z-index: 99999;";

        [Test]
        public void WaitUntil_NoErrorOnScreen_DoesNotPayTheImplicitWait()
        {
            var component = new TestComponent(Driver);
            component.WaitUntil(1, driver => true);

            var stopwatch = Stopwatch.StartNew();
            for (var i = 0; i < 5; i++)
            {
                component.WaitUntil(1, driver => true);
            }
            stopwatch.Stop();

            // 5 polls met de implicit wait van 500 ms duren minstens 2,5 s.
            Assert.Less(stopwatch.ElapsedMilliseconds, 1000);
        }

        [Test]
        public void WaitUntil_VisibleSystemError_Throws()
        {
            AddErrorNotification("Systeem fout: er liep iets mis", _InView);

            var component = new TestComponent(Driver);

            Assert.Throws<ArgumentException>(() => component.WaitUntil(1, driver => true));
        }

        [Test]
        public void WaitUntil_HiddenSystemError_DoesNotThrow()
        {
            AddErrorNotification("Systeem fout: er liep iets mis", _InView + "display: none;");

            var component = new TestComponent(Driver);

            Assert.IsTrue(component.WaitUntil(1, driver => true));
        }

        [Test]
        public void WaitUntil_VisibleFunctionalError_DoesNotThrow()
        {
            AddErrorNotification("Het veld is verplicht", _InView);

            var component = new TestComponent(Driver);

            Assert.IsTrue(component.WaitUntil(1, driver => true));
        }

        private void AddErrorNotification(string text, string style)
        {
            ((IJavaScriptExecutor)Driver).ExecuteScript(@"
                var el = document.createElement('div');
                el.className = 'x-msg-error';
                el.style.cssText = arguments[1];
                el.textContent = arguments[0];
                document.body.appendChild(el);", text, style);
        }

        private class TestComponent : BaseContainerComponent
        {
            public TestComponent(IWebDriver driver) : base(driver)
            {
            }

            public override void WaitUntilComponentLoaded()
            {
            }
        }
    }
}
