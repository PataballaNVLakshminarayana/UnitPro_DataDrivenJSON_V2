using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using NUnit.Framework;
using NUnit.Framework.Internal.Execution;
using System.Collections.Generic;

namespace UnitPro_DataDrivenJSON_V2
{
    [TestFixture]
    public class DataDrivenJSON_V2
    {
        private static IWebDriver _driver;
        [SetUp]
        public void DriverInit()
        {
            _driver = new ChromeDriver();
            _driver.Navigate().GoToUrl("https://adactinhotelapp.com/");
            _driver.Manage().Window.Maximize();
        }
        private static IEnumerable<LoginDetails> GetTestData()
        {
            return GetJsonData.GetLoginDetails();
        }
        [Test,TestCaseSource(nameof(GetTestData))]
        public void TC_LoginPass(LoginDetails data)
        {
            _driver.FindElement(By.Id("username")).SendKeys(data.Username);
            _driver.FindElement(By.Id("password")).SendKeys(data.Password);
            _driver.FindElement(By.Id("login")).Click();
        }
        [TearDown]
        public void DriverQuit()
        {
            if(_driver !=null)
            {
                _driver.Quit();
                _driver = null;
            }
        }
    }
}
