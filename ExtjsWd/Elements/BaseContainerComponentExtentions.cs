using NUnit.Framework;
using OpenQA.Selenium;
using System;
using System.Linq;
using System.Threading;

namespace ExtjsWd.Elements
{
    public static class BaseContainerComponentExtentions
    {
        public static T ShouldDisplayInfoNotification<T>(this T callee, string text) where T : BaseContainerComponent
        {
            callee.WaitUntil(x => FindTextInAllInfos(callee, text));
            return callee;
        }

        public static T ShouldDisplaySuccessNotification<T>(this T callee, string text) where T : BaseContainerComponent
        {
            callee.WaitUntil(x => callee.NotificationSuccess.Text.Contains(text));
            return callee;
        }

        public static T ShouldDisplayWarningNotification<T>(this T callee, string text) where T : BaseContainerComponent
        {
            callee.WaitUntil(x => FindTextInAllWarnings(callee, text));
            return callee;
        }

        // WHY? De fouttip verschijnt pas wanneer het antwoord van de server verwerkt is. Eén keer lezen slaagde alleen
        // zolang de wachtstappen ervoor traag genoeg waren.
        public static T ShouldHaveErrorTip<T>(this T callee, string containingText) where T : BaseContainerComponent
        {
            try
            {
                callee.WaitUntil(x => HasErrorTipContaining(callee, containingText));
            }
            catch (WebDriverTimeoutException)
            {
                var errors = callee.NotificationErrorsAsText();
                Assert.Fail("Expected error tip with text containing '" + containingText + "' to be present! - displayed instead: [" + string.Join(",", errors) + "]");
            }
            return callee;
        }

        public static T ShouldHaveNoErrorTip<T>(this T callee, string containingText) where T : BaseContainerComponent
        {
            var errors = callee.NotificationErrorsAsText();
            var filtered = errors.Where(error => error.Contains(containingText));
            Assert.IsFalse(filtered.Any(), "Expected no error tip with text containing '" + containingText + "' to be present! - displayed instead: [" + string.Join(",", errors) + "]");
            return callee;
        }

        public static T ShouldHaveNoErrorTip<T>(this T callee) where T : BaseContainerComponent
        {
            if (callee.NotificationError != null)
            {
                Console.WriteLine("-------------------------------------------------------------------------------------------------");
                Console.WriteLine(callee.NotificationError.Text);
            }
            Assert.IsNull(callee.NotificationError, "Expected no error notification to show!");
            return callee;
        }

        public static T ShouldHaveNoWarningNotification<T>(this T callee, string containingText) where T : BaseContainerComponent
        {
            var warnings = callee.NotificationWarningsAsText();
            var filtered = warnings.Where(warn => warn.Contains(containingText));
            Assert.IsFalse(filtered.Any(),
                "Expected no warning notification with text containing '" + containingText +
                "' to be present! - displayed instead: [" + string.Join(",", warnings) + "]");
            return callee;
        }

        public static T ShouldHaveNoWarningNotification<T>(this T callee) where T : BaseContainerComponent
        {
            var warnings = callee.NotificationWarningsAsText();
            Assert.IsFalse(warnings.Any(), string.Format("Expected no warning notifications to be present, but found {0}: \n{1}", warnings.Count, string.Join(",\n", warnings)));
            return callee;
        }

        public static T WaitForSomeMiliTime<T>(this T callingObject, int timeOutInMiliSeconds)
        {
            Thread.Sleep(timeOutInMiliSeconds);
            return callingObject;
        }

        public static T WaitForSomeTime<T>(this T callingObject, int timeOutInSeconds)
        {
            Thread.Sleep(timeOutInSeconds * 1000);
            return callingObject;
        }

        public static T WaitUntilAjaxLoadingDone<T>(this T callee) where T : BaseContainerComponent
        {
            return WaitUntilAjaxLoadingDone(callee, 30);
        }

        public static T WaitUntilAjaxLoadingDone<T>(this T callee, int timeoutSeconds) where T : BaseContainerComponent
        {
            callee.WaitUntil(timeoutSeconds, x => AreAllAjaxRequestsDone(callee));
            return callee;
        }

        private static bool AreAllAjaxRequestsDone<T>(T callee)
        {
            if (ScenarioFixture.Instance.AjaxRequestsBusy != 0) return false;
            callee.WaitForSomeMiliTime(150);
            return ScenarioFixture.Instance.AjaxRequestsBusy == 0;
        }

        public static T WaitUntilExtLoadingDone<T>(this T callee) where T : BaseContainerComponent
        {
            callee.Wait(30).UntilNotDisplayed(By.CssSelector(".x-mask-msg"));
            return callee;
        }

        public static T WaitUntilExtLoadingDone<T>(this T callee, int timeoutSeconds) where T : BaseContainerComponent
        {
            callee.Wait(timeoutSeconds).UntilNotDisplayed(By.CssSelector(".x-mask-msg"));
            return callee;
        }

        private static bool HasErrorTipContaining(BaseContainerComponent callee, string text)
        {
            try
            {
                return callee.NotificationErrorsAsText().Any(error => error.Contains(text));
            }
            catch (StaleElementReferenceException)
            {
                return false;
            }
        }

        private static bool FindTextInAllInfos(BaseContainerComponent callee, string text)
        {
            return callee.NotificationInfos.Any(warning => warning.Text.Contains(text));
        }

        private static bool FindTextInAllWarnings(BaseContainerComponent callee, string text)
        {
            return callee.NotificationWarnings.Any(warning => warning.Text.Contains(text));
        }
    }
}